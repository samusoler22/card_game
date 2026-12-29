"""Herramientas de modelado low poly. Frente = -Y, arriba = +Z, 1 unidad = 1 casilla."""
import bpy, bmesh
from math import radians
from mathutils import Vector

# Nombre: (color, emisión). Unity reemplaza "Equipo" y "Luz" por el color del bando.
MATERIALS = {
    "Cuerpo": ((0.72, 0.76, 0.82), 0), "Oscuro": ((0.055, 0.07, 0.10), 0), "Metal": ((0.26, 0.31, 0.38), 0),
    "Equipo": ((0.035, 0.42, 0.66), 0), "Luz": ((0.10, 0.80, 1.0), 6), "Plasma": ((0.48, 0.25, 1.0), 6),
    "Chatarra": ((0.95, 0.55, 0.08), 2.5), "Blindaje": ((0.42, 0.40, 0.34), 0),
    "LuzRival": ((1.0, 0.32, 0.06), 6), "Linea": ((0.20, 0.50, 0.75), 1.2),
    "Piso": ((0.035, 0.06, 0.12), 0), "Obstaculo": ((0.16, 0.20, 0.28), 0),
}


def material(name):
    mat = bpy.data.materials.get(name)
    if mat:
        return mat
    color, glow = MATERIALS[name]
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1)
    if mat.node_tree is None:
        mat.use_nodes = True
    bsdf = next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Roughness"].default_value = 0.55
    if glow:
        bsdf.inputs["Emission Color"].default_value = (*color, 1)
        bsdf.inputs["Emission Strength"].default_value = glow
    return mat


class Part:
    """Una pieza rígida: varias formas unidas en un solo objeto, con su punto de giro."""

    def __init__(self, name, parent=None, pivot=(0, 0, 0)):
        self.name, self.parent, self.pivot = name, parent, Vector(pivot)
        self.bm, self.slots = bmesh.new(), []

    def _slot(self, mat):
        if mat not in self.slots:
            self.slots.append(mat)
        return self.slots.index(mat)

    def _skin(self, rings, mat):
        verts = [[self.bm.verts.new(p) for p in ring] for ring in rings]
        faces, n = [], len(rings[0])
        for a, b in zip(verts, verts[1:]):
            faces += [self.bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i])) for i in range(n)]
        faces += [self.bm.faces.new(verts[0][::-1]), self.bm.faces.new(verts[-1])]
        for face in faces:
            face.material_index = self._slot(mat)
        bmesh.ops.recalc_face_normals(self.bm, faces=faces)
        return self

    def loft(self, mat, points, side=(1, 0, 0), cut=0.3):
        """Bloque que pasa por los puntos (posición, medio ancho, medio alto), con esquinas cortadas."""
        first, last = Vector(points[0][0]), Vector(points[-1][0])
        axis = (last - first).normalized()
        side = Vector(side)
        side = (side - axis * side.dot(axis)).normalized()
        up = axis.cross(side)
        rings = []
        for center, w, h in points:
            c = min(w, h) * cut
            shape = [(w, h - c), (w - c, h), (c - w, h), (-w, h - c), (-w, c - h), (c - w, -h), (w - c, -h), (w, c - h)]
            rings.append([Vector(center) + side * x + up * y for x, y in shape])
        return self._skin(rings, mat)

    def plate(self, mat, outline, thickness, edge=0.6, axis=(1, 0, 0)):
        """Placa plana: contorno 3D con espesor y filo más angosto hacia los bordes."""
        axis, pts = Vector(axis).normalized(), [Vector(p) for p in outline]
        middle = sum(pts, Vector()) / len(pts)
        thin = [middle + (p - middle) * edge for p in pts]
        return self._skin([[p + axis * thickness / 2 for p in thin], pts, [p - axis * thickness / 2 for p in thin]], mat)

    def tube(self, mat, start, end, r1, r2=None, sides=10):
        start, end = Vector(start), Vector(end)
        r2 = r1 if r2 is None else r2
        axis = (end - start).normalized()
        side = axis.orthogonal().normalized()
        up = axis.cross(side)
        from math import cos, sin, tau
        ring = lambda c, r: [c + (side * cos(tau * i / sides) + up * sin(tau * i / sides)) * r for i in range(sides)]
        return self._skin([ring(start, r1), ring(end, r2)], mat)

    def ring(self, mat, center, radius, width, height, sides=16, start=0.0):
        """Aro horizontal."""
        from math import cos, sin, tau
        center = Vector(center)
        slot, loops = self._slot(mat), []
        for i in range(sides):
            a = tau * (i + start) / sides
            out = Vector((cos(a), sin(a), 0))
            loops.append([self.bm.verts.new(center + out * r + Vector((0, 0, z))) for r, z in
                          ((radius - width, -height), (radius, -height), (radius, height), (radius - width, height))])
        faces = [self.bm.faces.new((a[j], b[j], b[(j + 1) % 4], a[(j + 1) % 4])) for a, b in zip(loops, loops[1:] + loops[:1]) for j in range(4)]
        for face in faces:
            face.material_index = slot
        bmesh.ops.recalc_face_normals(self.bm, faces=faces)
        return self

    def build(self, collection, bevel=0.006):
        for vert in self.bm.verts:
            vert.co -= self.pivot
        if bevel:
            sharp = [e for e in self.bm.edges if e.is_manifold and e.calc_face_angle(0) > 0.5]
            bmesh.ops.bevel(self.bm, geom=sharp, offset=bevel, segments=1, affect="EDGES", clamp_overlap=True, material=-1)
        mesh = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(mesh)
        self.bm.free()
        for slot in self.slots:
            mesh.materials.append(material(slot))
        obj = bpy.data.objects.new(self.name, mesh)
        collection.objects.link(obj)
        place(obj, self.parent, self.pivot)
        return obj


def place(obj, parent, world):
    """Ubica en coordenadas del modelo, aunque tenga padre. Solo los anclajes llevan escala o rotación."""
    obj.parent = parent
    obj["pivote"] = list(world)
    base = Vector(parent["pivote"]) if parent else Vector()
    obj.location = Vector(world) - base


def anchor(name, collection, parent=None, at=(0, 0, 0), scale=(1, 1, 1), turn=(0, 0, 0)):
    """Punto de enganche. La escala agranda lo que se cuelgue de él, para robots más anchos; turn lo inclina, en grados."""
    obj = bpy.data.objects.new(name, None)
    obj.empty_display_size = 0.06
    collection.objects.link(obj)
    place(obj, parent, Vector(at))
    obj.scale = scale
    obj.rotation_euler = [radians(v) for v in turn]
    return obj


# Dónde se apoya cada parte de una armadura sobre un torso humano.
MOUNTS = {"Pecho": (0, -0.135, 0), "Hombro_D": (-0.255, 0, 0.165), "Hombro_I": (0.255, 0, 0.165), "Espalda": (0, 0.12, 0.05)}


def sockets(collection, parent, chest=None, shoulder=None, back=None):
    """Lugares propios para las partes de una armadura, cada uno (posición, escala, inclinación).
    El hombro se da del lado izquierdo y se refleja. Lo que no se define queda donde iría en un torso humano."""
    spots = {"Pecho": chest, "Espalda": back}
    if shoulder:
        (x, y, z), scale, (a, b, c) = shoulder
        spots["Hombro_I"] = shoulder
        spots["Hombro_D"] = ((-x, y, z), scale, (a, -b, -c))
    for name, spot in spots.items():
        if spot:
            anchor("Ancla_" + name, collection, parent, *spot)


def split(root, back=0.11):
    """Separa una armadura en pecho, hombros y espalda, para que cada robot ubique cada parte en su cuerpo."""
    source, = root.children
    whole = bmesh.new()
    whole.from_mesh(source.data)
    groups, seen = {}, set()
    for first in whole.verts:
        if first in seen:
            continue
        island, stack = [], [first]
        seen.add(first)
        while stack:
            vert = stack.pop()
            island.append(vert)
            for edge in vert.link_edges:
                other = edge.other_vert(vert)
                if other not in seen:
                    seen.add(other)
                    stack.append(other)
        x, y, z = sum((v.co for v in island), Vector()) / len(island)
        if y > back and (abs(x) < 0.23 or y > back + 0.04):
            name = "Espalda"
        elif abs(x) > 0.15 or abs(x) > 0.09 and z > 0.13:
            name = "Hombro_I" if x > 0 else "Hombro_D"
        else:
            name = "Pecho"
        groups.setdefault(name, set()).update(v.index for v in island)
    whole.free()
    for name, keep in groups.items():
        bm = bmesh.new()
        bm.from_mesh(source.data)
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.index not in keep], context="VERTS")
        for vert in bm.verts:
            vert.co -= Vector(MOUNTS[name])
        mesh = bpy.data.meshes.new(name)
        bm.to_mesh(mesh)
        bm.free()
        for mat in source.data.materials:
            mesh.materials.append(mat)
        obj = bpy.data.objects.new(name, mesh)
        source.users_collection[0].objects.link(obj)
        place(obj, root, MOUNTS[name])
    bpy.data.objects.remove(source)
    return root


def fresh(name):
    """Colección vacía con ese nombre; borra la versión anterior del mismo modelo."""
    old = bpy.data.collections.get(name)
    if old:
        for obj in list(old.objects):
            bpy.data.objects.remove(obj, do_unlink=True)
        bpy.data.collections.remove(old)
    collection = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(collection)
    root = anchor(name, collection)
    return collection, root
