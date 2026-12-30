"""Ilustraciones de las cartas que no tienen modelo propio, con los robots reales y los colores del juego.
Uso: Blender -b --factory-startup --python Art/Blender/cartas.py -- [carta ...]   (sin nombres, todas)
     con "hoja=archivo.png" además junta lo hecho en una sola imagen para revisar."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.dont_write_bytecode = True
import bpy, random
from math import cos, sin, tau, radians, pi
from mathutils import Euler, Vector
import bastion, colibri, piezas, piezas_base, refuerzos, tropas, vanta
from piezas_base import Part

OUT = os.environ.get("CARTAS_SALIDA") or os.path.join(HERE, "..", "..", "Game", "Assets", "Art", "Cards")
SIZE = (480, 256)


def rgb(text):
    """Color del juego (sRGB) a los valores lineales de Blender."""
    return tuple(((v / 12.92) if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4) for v in (int(text[i:i + 2], 16) / 255 for i in (0, 2, 4)))


MINE, RIVAL, SCRAP, BAD, GOOD = rgb("35C9E8"), rgb("FF8A3D"), rgb("F2C94C"), rgb("FF5D5D"), rgb("5BD68A")
BALLISTIC, ENERGY, WHITE, ART = rgb("D9DEE6"), rgb("B78BFF"), (1, 1, 1), rgb("0E1826")
FIRE = rgb("FFB45A")
# Los mismos de Arte.asset: (color, brillo).
PAINTS = {"Cuerpo": (rgb("D5DCE8"), 0), "Oscuro": (rgb("2A3348"), 0), "Metal": (rgb("75839B"), 0), "Equipo": (MINE, 0.12), "Luz": (MINE, 1.6),
          "Plasma": (rgb("A06BFF"), 1.6), "Chatarra": (rgb("F2B632"), 0.8), "Blindaje": (rgb("B9A583"), 0), "LuzRival": (RIVAL, 1.6),
          "Linea": (rgb("3D7FB8"), 0.5), "Piso": (rgb("22304A"), 0), "Obstaculo": (rgb("55637F"), 0)}


# ---------- Materiales ----------

def nodes(mat):
    if mat.node_tree is None:
        mat.use_nodes = True
    mat.node_tree.nodes.clear()
    return mat.node_tree


def toon(mat, color, glow):
    """Tres tonos planos y borde claro, como el sombreado del juego."""
    tree = nodes(mat)
    new, link = tree.nodes.new, tree.links.new
    diffuse, to_rgb, ramp = new("ShaderNodeBsdfDiffuse"), new("ShaderNodeShaderToRGB"), new("ShaderNodeValToRGB")
    diffuse.inputs[0].default_value = (1, 1, 1, 1)
    ramp.color_ramp.interpolation = "CONSTANT"
    stops = ramp.color_ramp.elements
    stops[0].position, stops[0].color = 0, (0.10, 0.12, 0.26, 1)
    stops[1].position, stops[1].color = 0.22, (0.42, 0.45, 0.64, 1)
    lit = stops.new(0.55)
    lit.color = (1, 1, 1, 1)
    mix, rim, layer, out, emit = new("ShaderNodeMix"), new("ShaderNodeMix"), new("ShaderNodeLayerWeight"), new("ShaderNodeOutputMaterial"), new("ShaderNodeEmission")
    mix.data_type = rim.data_type = "RGBA"
    mix.blend_type, rim.blend_type = "MULTIPLY", "ADD"
    find = lambda sockets, name: next(s for s in sockets if s.name == name and s.type == "RGBA")
    mix.inputs[0].default_value = 1
    find(mix.inputs, "B").default_value = (*color, 1)
    link(diffuse.outputs[0], to_rgb.inputs[0])
    link(to_rgb.outputs[0], ramp.inputs[0])
    link(ramp.outputs[0], find(mix.inputs, "A"))
    edge = new("ShaderNodeMath")
    edge.operation = "MULTIPLY"
    edge.inputs[1].default_value = 0.35
    layer.inputs[0].default_value = 0.25
    power = new("ShaderNodeMath")
    power.operation = "POWER"
    power.inputs[1].default_value = 2
    link(layer.outputs["Facing"], power.inputs[0])
    link(power.outputs[0], edge.inputs[0])
    link(edge.outputs[0], rim.inputs[0])
    link(find(mix.outputs, "Result"), find(rim.inputs, "A"))
    find(rim.inputs, "B").default_value = (*[0.35 + c * 0.5 for c in color], 1)
    link(find(rim.outputs, "Result"), emit.inputs[0])
    emit.inputs[1].default_value = 1 + glow
    link(emit.outputs[0], out.inputs[0])


def light(color, strength=1.6, alpha=1.0, halo=False):
    """Luz pura; con alpha es translúcida y con halo se apaga hacia los bordes de su plano."""
    mat = bpy.data.materials.new("efecto")
    tree = nodes(mat)
    new, link = tree.nodes.new, tree.links.new
    out, emit = new("ShaderNodeOutputMaterial"), new("ShaderNodeEmission")
    emit.inputs[0].default_value, emit.inputs[1].default_value = (*color, 1), strength
    if alpha >= 1 and not halo:
        link(emit.outputs[0], out.inputs[0])
        return mat
    mat.surface_render_method = "BLENDED"
    mix, clear = new("ShaderNodeMixShader"), new("ShaderNodeBsdfTransparent")
    mix.inputs[0].default_value = alpha
    if halo:
        coord, length, fade = new("ShaderNodeTexCoord"), new("ShaderNodeVectorMath"), new("ShaderNodeMapRange")
        length.operation = "LENGTH"
        fade.interpolation_type = "SMOOTHERSTEP"
        fade.inputs[1].default_value, fade.inputs[2].default_value = 1, 0
        fade.inputs[3].default_value, fade.inputs[4].default_value = 0, alpha
        link(coord.outputs["Object"], length.inputs[0])
        link(length.outputs["Value"], fade.inputs[0])
        link(fade.outputs[0], mix.inputs[0])
    link(clear.outputs[0], mix.inputs[1])
    link(emit.outputs[0], mix.inputs[2])
    link(mix.outputs[0], out.inputs[0])
    return mat


# ---------- Formas ----------

def mesh(name, verts, faces, mat):
    data = bpy.data.meshes.new(name)
    data.from_pydata([tuple(v) for v in verts], [], faces)
    data.materials.append(mat)
    obj = bpy.data.objects.new(name, data)
    obj.visible_shadow = False
    bpy.context.scene.collection.objects.link(obj)
    return obj


def shape(draw, mat=None, bevel=0.006):
    """Forma suelta hecha con las mismas herramientas que los modelos."""
    part = Part("forma")
    draw(part)
    obj = part.build(bpy.context.scene.collection, bevel)
    if mat:
        obj.data.materials.clear()
        obj.data.materials.append(mat)
        obj.visible_shadow = False
        for face in obj.data.polygons:
            face.material_index = 0
    return obj


def beam(a, b, r, mat, r2=None, sides=8):
    return shape(lambda p: p.tube("Metal", a, b, r, r2, sides), mat, 0)


def facing(obj, at):
    obj.location = at
    obj.rotation_euler = bpy.context.scene.camera.rotation_euler
    return obj


def halo(at, size, color, alpha=0.8, strength=1.4):
    obj = facing(mesh("halo", [(-1, -1, 0), (1, -1, 0), (1, 1, 0), (-1, 1, 0)], [(0, 1, 2, 3)], light(color, strength, alpha, True)), Vector(at))
    obj.scale = (size, size, size)
    return obj


def star(at, r, color, points=8, inner=0.34, turn=0.2, strength=1.5):
    """Destello con puntas, de cara a la cámara."""
    rng = random.Random(points)
    pts = [(0, 0, 0)] + [(cos(turn + pi * i / points) * d, sin(turn + pi * i / points) * d, 0) for i in range(points * 2)
                         for d in [r * (rng.uniform(0.75, 1.1) if i % 2 == 0 else inner)]]
    return facing(mesh("estrella", pts, [(0, i + 1, (i + 1) % (points * 2) + 1) for i in range(points * 2)], light(color, strength)), Vector(at))


def hoop(at, r, width, mat, axis=None, sides=40, start=0.0, end=1.0):
    """Aro plano; sin eje mira a la cámara."""
    n = max(2, int(sides * (end - start)))
    pts = [(cos(tau * (start + (end - start) * i / n)) * d, sin(tau * (start + (end - start) * i / n)) * d, 0) for i in range(n + 1) for d in (r - width, r)]
    obj = mesh("aro", pts, [(2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2) for i in range(n)], mat)
    if axis is None:
        return facing(obj, Vector(at))
    obj.location, obj.rotation_euler = at, Vector(axis).to_track_quat("Z", "Y").to_euler()
    return obj


def flat(at, outline, mat):
    """Figura plana de cara a la cámara."""
    return facing(mesh("figura", [(x, y, 0) for x, y in outline], [tuple(range(len(outline)))], mat), Vector(at))


def hexagon(r, turn=0.0):
    return [(cos(tau * i / 6 + turn) * r, sin(tau * i / 6 + turn) * r) for i in range(6)]


def chevron(at, w, mat, flip=1):
    h, t = w * 0.55, w * 0.42
    pts = [(-w, 0), (0, h), (w, 0), (w, t), (0, h + t), (-w, t)]
    return facing(mesh("galon", [(x, y * flip, 0) for x, y in pts], [(0, 1, 4, 5), (1, 2, 3, 4)], mat), Vector(at))


def bolt(a, b, width, mat, bends=6, spread=0.12, seed=1):
    """Rayo quebrado."""
    rng, a, b = random.Random(seed), Vector(a), Vector(b)
    pts = [a.lerp(b, i / bends) + (Vector([rng.uniform(-spread, spread) for _ in range(3)]) if 0 < i < bends else Vector()) for i in range(bends + 1)]
    for p, q in zip(pts, pts[1:]):
        beam(p, q + (q - p).normalized() * width * 0.5, width, mat, sides=5)


def sparks(at, count, near, far, color, size=0.02, seed=3, up=False):
    rng, mat = random.Random(seed), light(color, 1.8)
    for _ in range(count):
        d = Vector([rng.gauss(0, 1) for _ in range(3)]).normalized()
        if up:
            d.z = abs(d.z)
        p = Vector(at) + d * rng.uniform(near, far)
        s = size * rng.uniform(0.5, 1.3)
        beam(p, p + d * s * 4, s, mat, s * 0.2, 4)


# ---------- Escena ----------

def model(build, at=(0, 0, 0), turn=0.0, pose=None, scale=1.0):
    root = build()
    parts = {o.name.split(".")[0]: o for o in root.children_recursive}
    for name, angles in (pose or {}).items():
        parts[name].rotation_euler = Euler([radians(a) for a in angles])
    # Sin esto, pedir otra vez el mismo modelo borraría el anterior.
    root.users_collection[0].name = "listo"
    root.location, root.rotation_euler, root.scale = at, (0, 0, radians(turn)), (scale,) * 3
    for obj in root.children_recursive:
        obj.name = "listo/" + obj.name
    bpy.context.view_layer.update()
    return parts


def spot(obj, at=(0, 0, 0)):
    bpy.context.view_layer.update()
    return obj.matrix_world @ Vector(at)


def recolor(parts, mat):
    for obj in parts.values():
        if obj.type == "MESH":
            obj.data = obj.data.copy()
            for i in range(len(obj.data.materials)):
                obj.data.materials[i] = mat


def stage(color, eye, target, lens=60, tint=0.10):
    """Vacía la escena, pone la cámara, la luz del juego y el fondo teñido con el color de la carta."""
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    for col in list(bpy.data.collections):
        bpy.data.collections.remove(col)
    for mat in list(bpy.data.materials):
        bpy.data.materials.remove(mat)
    for name, (paint, glow) in PAINTS.items():
        toon(bpy.data.materials.new(name), paint, glow)
    scene = bpy.context.scene
    camera = bpy.data.objects.new("camara", bpy.data.cameras.new("camara"))
    scene.collection.objects.link(camera)
    scene.camera = camera
    camera.data.lens = lens * 0.80
    eye, target = Vector(eye), Vector(target)
    camera.location, camera.rotation_euler = eye, (target - eye).to_track_quat("-Z", "Y").to_euler()
    sun = bpy.data.objects.new("sol", bpy.data.lights.new("sol", "SUN"))
    sun.data.energy, sun.data.angle = 3.1, 0.02
    back = (eye - target).normalized()
    side = back.cross(Vector((0, 0, 1))).normalized()
    # Entra de arriba y de la izquierda, vista desde la cámara.
    sun.rotation_euler = (back * 0.9 + side * 0.75 + Vector((0, 0, 0.9))).to_track_quat("Z", "Y").to_euler()
    scene.collection.objects.link(sun)
    world = bpy.data.worlds.get("fondo") or bpy.data.worlds.new("fondo")
    scene.world = world
    if world.node_tree is None:
        world.use_nodes = True
    ground = next(n for n in world.node_tree.nodes if n.type == "BACKGROUND")
    ground.inputs[0].default_value = (*[a * (1 - tint) + c * tint * 0.55 for a, c in zip(ART, color)], 1)
    ground.inputs[1].default_value = 1
    bpy.context.view_layer.update()
    # Resplandor de fondo, bien atrás.
    far = target - back * 6
    halo(far, 3.6, color, 0.20, 0.7)


CARDS = {}


def card(function):
    CARDS[function.__name__] = function
    return function


AIMING = {"Brazo_D": (-8, 0, 0), "Brazo_I": (18, 0, -10), "Torso": (4, 0, 0), "Muslo_D": (-14, 0, 0), "Muslo_I": (16, 0, 0), "Canilla_I": (14, 0, 0)}


def muzzle(parts, forward=0.28):
    return spot(parts["Arma_serie"], (0, -forward, -0.01))


@card
def rafaga():
    stage(BALLISTIC, (-2.6, -2.5, 1.0), (-0.35, -0.72, 0.85), 62)
    robot = model(vanta.build, pose=AIMING)
    tip = muzzle(robot)
    halo(tip, 0.34, FIRE, 0.9)
    star(tip + Vector((0, -0.06, 0)), 0.21, FIRE, 7)
    star(tip + Vector((-0.02, -0.08, 0)), 0.10, WHITE, 6)
    for i, y in enumerate((-0.42, -0.78, -1.14)):
        a = tip + Vector((0, y, 0.03 * (i - 1)))
        beam(a, a + Vector((0, -0.20, 0)), 0.026, light(WHITE, 1.4), 0.014)
        beam(a + Vector((0, 0.26, 0)), a, 0.004, light(FIRE, 1.4), 0.020)


@card
def granada():
    stage(BALLISTIC, (0.2, -3.2, 2.3), (0, 0, 0.42), 62)
    tile, hot = light(FIRE, 0.75), light(FIRE, 0.35)
    for x, y in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
        shape(lambda p: p.loft("Metal", [((x * 0.72, y * 0.72, -0.05), 0.33, 0.33), ((x * 0.72, y * 0.72, 0), 0.33, 0.33)], cut=0.15), tile if x == y == 0 else hot)
    body = shape(lambda p: (p.tube("Oscuro", (0, 0, -0.17), (0, 0, 0.17), 0.20, 0.20, 10), p.tube("Metal", (0, 0, 0.17), (0, 0, 0.25), 0.17, 0.10, 10),
                            p.tube("Metal", (0, 0, -0.25), (0, 0, -0.17), 0.10, 0.17, 10), p.tube("LuzRival", (0, 0, -0.035), (0, 0, 0.035), 0.212, 0.212, 10),
                            p.tube("Metal", (0, 0, 0.25), (0, 0, 0.33), 0.06, 0.06, 8), p.loft("Cuerpo", [((0.02, 0, 0.35), 0.05, 0.03), ((0.20, 0, 0.30), 0.04, 0.02), ((0.27, 0, 0.14), 0.03, 0.02)], side=(0, 1, 0))))
    body.location, body.rotation_euler, body.scale = (0.12, -0.1, 0.62), (0.3, 0.55, 0), (1.05,) * 3
    trail = light(WHITE, 1.1)
    for i in range(7):
        t = i / 7
        beam((-0.30 - t * 1.05, 0, 0.78 + 0.22 * sin(t * 3)), (-0.39 - t * 1.05, 0, 0.78 + 0.22 * sin(t * 3 + 0.26)), 0.040 * (1 - t * 0.7), trail)


@card
def golpe_piston():
    stage(BALLISTIC, (3.0, -1.5, 0.85), (0.25, -0.50, 0.62), 60)
    robot = model(bastion.build, pose={"Brazo_I": (-10, 0, 0), "Brazo_D": (28, 0, 0), "Torso": (12, 0, -12), "Muslo_I": (-26, 0, 0), "Muslo_D": (24, 0, 0), "Pie_I": (26, 0, 0)})
    fist = spot(robot["Antebrazo_I"], (0, -0.34, -0.06))
    hit = fist + Vector((-0.12, -0.16, 0))
    halo(hit, 0.70, FIRE, 0.85)
    star(hit, 0.52, FIRE, 9, 0.42)
    star(hit + Vector((0.02, 0, 0)), 0.30, WHITE, 8, 0.42)
    sparks(hit, 14, 0.40, 0.70, FIRE, 0.018)
    for i in range(3):
        z = fist.z - 0.16 + 0.15 * i
        beam((0.75, 0.10, z), (0.75, 0.55 + 0.12 * (i % 2), z), 0.018, light(WHITE, 1.1), 0.003)


@card
def misil_cazador():
    stage(BALLISTIC, (0, -3.4, 0.4), (0, 0, 0), 62)
    d = Vector((0.93, -0.12, 0.34)).normalized()
    at = lambda t: d * t + Vector((-0.10, 0, -0.03))
    fin = d.cross(Vector((0, 1, 0))).normalized()
    shape(lambda p: (p.tube("Cuerpo", at(-0.42), at(0.30), 0.125, 0.125, 10), p.tube("LuzRival", at(0.30), at(0.36), 0.128, 0.118, 10), p.tube("Metal", at(0.36), at(0.62), 0.115, 0.012, 10),
                     p.tube("Oscuro", at(-0.52), at(-0.42), 0.09, 0.115, 10), p.tube("Equipo", at(-0.12), at(-0.04), 0.129, 0.129, 10)))
    for s in (-1, 1):
        shape(lambda p: p.plate("Equipo", [at(-0.18) + fin * 0.11 * s, at(-0.44) + fin * 0.32 * s, at(-0.56) + fin * 0.32 * s, at(-0.46) + fin * 0.10 * s], 0.03, axis=(0, 1, 0)))
    beam(at(-0.52), at(-1.15), 0.10, light(FIRE, 1.5), 0.012)
    beam(at(-0.50) + Vector((0, -0.08, 0)), at(-0.85) + Vector((0, -0.08, 0)), 0.055, light(WHITE, 1.3), 0.01)
    halo(at(-0.62), 0.5, FIRE, 0.75)
    aim = at(0.86) + Vector((0.12, 0.3, 0.06))
    red = light(BAD, 1.4)
    hoop(aim, 0.30, 0.035, red)
    for i in range(4):
        a = tau * i / 4
        flat(aim, [(cos(a) * r - sin(a) * w, sin(a) * r + cos(a) * w) for r, w in ((0.20, -0.018), (0.42, -0.018), (0.42, 0.018), (0.20, 0.018))], red)


@card
def lanza_termica():
    stage(ENERGY, (-2.3, -2.7, 1.05), (-0.30, -0.78, 0.82), 58)
    robot = model(vanta.build, pose=AIMING)
    tip = muzzle(robot)
    end = tip + Vector((0, -4, 0))
    # Las capas de afuera son translúcidas para que se vea el centro blanco.
    beam(tip, end, 0.120, light(ENERGY, 1.0, 0.40), sides=12)
    beam(tip, end, 0.080, light(ENERGY, 1.6, 0.55), sides=12)
    beam(tip, end, 0.036, light(WHITE, 1.4), sides=12)
    halo(tip, 0.55, ENERGY, 0.9)
    star(tip, 0.24, WHITE, 8, 0.4)
    for y in (-0.35, -0.75, -1.15):
        hoop(tip + Vector((0, y, 0)), 0.20 - y * 0.03, 0.018, light(ENERGY, 1.4), axis=(0, 1, 0))


@card
def sobrecarga():
    stage(ENERGY, (0, -3.4, 1.2), (0, 0, 0.52), 62)
    shape(lambda p: p.loft("Piso", [((0, 0, -0.06), 0.62, 0.62), ((0, 0, 0), 0.60, 0.60)], cut=0.15))
    hoop((0, 0, 0.01), 0.55, 0.05, light(ENERGY, 1.4), axis=(0, 0, 1), sides=6)
    core = Vector((0, 0, 0.62))
    halo(core + Vector((0, 0.3, 0)), 1.15, ENERGY, 0.95, 1.5)
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=0.30, location=core)
    bpy.context.object.data.materials.append(light(ENERGY, 1.7))
    bpy.context.object.visible_shadow = False
    halo(core + Vector((0, -0.32, 0)), 0.27, WHITE, 1.0, 1.6)
    ray = light(WHITE, 1.3)
    for i, end in enumerate(((-1.05, 0, 1.05), (1.05, -0.1, 0.98), (-0.95, -0.2, 0.30), (0.98, 0, 0.22), (0.15, -0.1, 1.25), (-0.25, -0.3, 0.0), (0.33, -0.2, 0.0))):
        a = core + (Vector(end) - core).normalized() * 0.26
        bolt(a, end, 0.016, ray, seed=i + 2, spread=0.07)
    hoop(core, 0.50, 0.025, light(ENERGY, 1.5), axis=(0.35, -0.5, 1))


@card
def impulso():
    stage(MINE, (-3.3, -0.55, 0.95), (0, -0.05, 0.78), 60)
    robot = model(vanta.build, pose={"Cadera": (24, 0, 0), "Cabeza": (-20, 0, 0), "Brazo_D": (48, 0, 0), "Brazo_I": (40, 0, 0), "Muslo_D": (-52, 0, 0), "Muslo_I": (34, 0, 0), "Canilla_D": (38, 0, 0), "Canilla_I": (32, 0, 0)})
    rng, near, soft = random.Random(5), light(MINE, 1.5), light(MINE, 1.0, 0.45)
    for i in range(17):
        z, x, y = rng.uniform(0.12, 1.5), rng.uniform(-0.2, 0.7), rng.uniform(0.32, 0.8)
        beam((x, y, z), (x, y + rng.uniform(0.5, 1.4), z), 0.014 if i % 3 else 0.028, near if i % 3 == 0 else soft, 0.003, 5)
    for s in ("D", "I"):
        foot = spot(robot["Pie_" + s])
        halo(foot + Vector((0, 0.12, 0)), 0.30, MINE, 0.9)
        beam(foot + Vector((0, 0.10, 0)), foot + Vector((0, 0.62, -0.05)), 0.065, near, 0.004)


@card
def placas_emergencia():
    stage(MINE, (-1.3, -3.0, 1.05), (0, -0.2, 0.72), 58)
    model(bastion.build, turn=-8)
    for x, z, y, tilt in ((-0.62, 0.62, -0.42, -28), (0.02, 0.36, -0.66, 0), (0.62, 0.62, -0.42, 28)):
        plate = shape(lambda p: (p.loft("Blindaje", [((0, 0, -0.30), 0.13, 0.03), ((0, -0.03, -0.12), 0.24, 0.04), ((0, -0.03, 0.18), 0.24, 0.04), ((0, 0, 0.28), 0.17, 0.03)]),
                                 p.loft("Equipo", [((0, -0.075, -0.06), 0.09, 0.012), ((0, -0.075, 0.12), 0.09, 0.012)])))
        plate.location, plate.rotation_euler, plate.scale = (x, y, z), (0, 0, radians(tilt)), (0.8,) * 3
        glow = shape(lambda p: p.loft("Metal", [((0, 0, -0.36), 0.17, 0.012), ((0, 0, -0.14), 0.285, 0.012), ((0, 0, 0.21), 0.285, 0.012), ((0, 0, 0.34), 0.20, 0.012)]), light(MINE, 1.3))
        glow.location, glow.rotation_euler, glow.scale = (x, y + 0.05, z), (0, 0, radians(tilt)), (0.8,) * 3


@card
def barrera():
    stage(MINE, (-0.9, -3.3, 1.0), (0, 0, 0.72), 58)
    model(vanta.build, turn=-14)
    glass, edge = light(MINE, 0.9, 0.24), light(MINE, 1.6)
    r = 0.215
    for row in range(-2, 3):
        for col in range(-3, 4):
            x, z = col * r * 1.5, row * r * 1.732 + (r * 0.866 if col % 2 else 0)
            if (x / 0.95) ** 2 + (z / 0.66) ** 2 > 1:
                continue
            depth = -0.95 + 0.42 * (x * x + z * z)
            pts = [Vector((x + px * 0.94, depth + 0.42 * (2 * x * px + 2 * z * pz), 0.74 + z + pz * 0.94)) for px, pz in hexagon(r)]
            mesh("panel", pts, [tuple(range(6))], glass)
            for a, b in zip(pts, pts[1:] + pts[:1]):
                beam(a, b, 0.009, edge, sides=4)


@card
def senuelo():
    stage(MINE, (-0.5, -3.7, 1.15), (0, 0, 0.74), 60)
    model(vanta.build, at=(0.62, 0.55, 0), turn=-10, scale=0.92)
    ghost = model(vanta.build, at=(-0.42, -0.35, 0), turn=-10)
    recolor(ghost, light(MINE, 1.0, 0.30))
    for i in range(7):
        z = 0.12 + i * 0.21
        hoop((-0.42, -0.35, z), 0.34, 0.012, light(MINE, 1.4, 0.8), axis=(0, 0, 1))
    hoop((-0.42, -0.35, 0.02), 0.46, 0.06, light(MINE, 1.5), axis=(0, 0, 1))
    aim = Vector((-0.42, -0.75, 0.86))
    hoop(aim, 0.24, 0.028, light(BAD, 1.5))
    for i in range(4):
        a = tau * i / 4
        flat(aim, [(cos(a) * r - sin(a) * w, sin(a) * r + cos(a) * w) for r, w in ((0.16, -0.014), (0.33, -0.014), (0.33, 0.014), (0.16, 0.014))], light(BAD, 1.5))


@card
def reparacion():
    stage(GOOD, (-1.2, -2.9, 1.15), (0.02, -0.1, 0.92), 60)
    model(vanta.build, turn=8, pose={"Cabeza": (6, 0, -14)})
    nurse = model(tropas.build_nurse, at=(-0.74, -0.30, 0.72), turn=62, scale=0.85)
    wound = Vector((-0.10, -0.20, 0.90))
    source = Vector((-0.50, -0.32, 1.02))
    beam(source, wound, 0.020, light(GOOD, 1.7), 0.045)
    halo(wound, 0.36, GOOD, 0.95)
    star(wound, 0.12, WHITE, 6, 0.4)
    sparks(wound, 10, 0.12, 0.34, GOOD, 0.014, up=True)
    for x, z, s in ((0.55, 1.12, 0.17), (0.82, 0.78, 0.10), (0.42, 0.66, 0.075)):
        t = s * 0.34
        flat((x, -0.5, z), [(-t, -s), (t, -s), (t, -t), (s, -t), (s, t), (t, t), (t, s), (-t, s), (-t, t), (-s, t), (-s, -t), (-t, -t)], light(GOOD, 1.4))


@card
def municion_perforante():
    stage(SCRAP, (-0.9, -3.2, 0.9), (0.06, 0, 0.02), 60)
    for z, x0 in ((0, 0.30),):
        shape(lambda p: p.loft("Blindaje", [((x0, 0, -0.62), 0.07, 0.50), ((x0, 0, 0.62), 0.07, 0.50)], cut=0.3))
        shape(lambda p: p.loft("Metal", [((x0 + 0.24, 0, -0.62), 0.05, 0.46), ((x0 + 0.24, 0, 0.62), 0.05, 0.46)], cut=0.3))
    shape(lambda p: (p.tube("Chatarra", (-0.86, -0.1, 0), (-0.20, -0.1, 0), 0.135, 0.135, 12), p.tube("Metal", (-0.20, -0.1, 0), (0.02, -0.1, 0), 0.13, 0.115, 12)))
    shape(lambda p: (p.tube("Cuerpo", (0.42, -0.1, 0), (0.70, -0.1, 0), 0.115, 0.095, 12), p.tube("Cuerpo", (0.70, -0.1, 0), (1.10, -0.1, 0), 0.095, 0.004, 12)))
    hit = Vector((0.15, -0.35, 0))
    halo(hit, 0.62, SCRAP, 0.9)
    star(hit, 0.34, SCRAP, 9, 0.4)
    star(hit + Vector((0, -0.05, 0)), 0.17, WHITE, 7, 0.4)
    sparks(hit, 14, 0.30, 0.62, SCRAP, 0.018)


@card
def sobremarcha():
    stage(SCRAP, (-2.3, -2.4, 1.0), (0.05, -0.62, 0.86), 62)
    robot = model(vanta.build, pose=AIMING)
    hot = light(SCRAP, 1.5)
    gun = robot["Arma_serie"]
    gun.data = gun.data.copy()
    for i in range(len(gun.data.materials)):
        if gun.data.materials[i].name == "Metal":
            gun.data.materials[i] = hot
    halo(spot(gun, (0, -0.22, 0)), 0.36, SCRAP, 0.85)
    sparks(muzzle(robot), 9, 0.05, 0.26, SCRAP, 0.012, up=True)
    # Galones que suben, en el espacio libre a la derecha.
    for i in range(3):
        chevron((0.10, -1.15, 0.52 + i * 0.23), 0.20, light(SCRAP, 0.6 + 0.45 * i))


@card
def modulo_combate():
    stage(SCRAP, (-1.6, -2.7, 1.15), (0, 0, 0.62), 54)
    model(tropas.build_lynx, turn=14, scale=1.05)
    chip = shape(lambda p: (p.loft("Oscuro", [((0, 0, -0.03), 0.17, 0.17), ((0, 0, 0.03), 0.17, 0.17)], cut=0.2), p.loft("Chatarra", [((0, 0, 0.03), 0.09, 0.09), ((0, 0, 0.05), 0.08, 0.08)], cut=0.2),
                            [p.loft("Chatarra", [((sx * (0.17 if not v else o), sx * (0.17 if v else 0) + (o if not v else 0), 0), 0.018, 0.012), ((sx * (0.24 if not v else 0) + (o if v else 0), sx * (0.24 if v else 0) + (o if not v else 0), 0), 0.018, 0.012)] if not v else
                                    [((o, sx * 0.17, 0), 0.018, 0.012), ((o, sx * 0.24, 0), 0.018, 0.012)], side=(0, 0, 1)) for v in (0, 1) for sx in (-1, 1) for o in (-0.09, 0, 0.09)]))
    chip.location, chip.rotation_euler, chip.scale = (0, -0.05, 1.04), (radians(62), 0, radians(-28)), (1.05,) * 3
    halo((0.05, 0.25, 1.10), 0.55, SCRAP, 0.9)
    beam((0, 0, 0.45), (0, 0, 0.95), 0.10, light(SCRAP, 1.0, 0.35), 0.22, 12)
    for i in range(3):
        hoop((0, 0, 0.52 + 0.14 * i), 0.16 + 0.05 * i, 0.014, light(SCRAP, 1.5), axis=(0, 0, 1))


@card
def corrosion():
    stage(BAD, (-0.7, -2.6, 1.15), (0, -0.2, 0.74), 62)
    robot = model(bastion.build, turn=-10, pose={"Cabeza": (14, 0, 0), "Torso": (10, 0, 0)})
    acid, dark = light(BAD, 1.3), light(rgb("7A1F2B"), 0.8)
    rng = random.Random(11)
    # Manchas pegadas al frente del cuerpo, con hilos que caen.
    for x, z, r in ((-0.37, 0.90, 0.10), (-0.12, 0.78, 0.075), (0.15, 0.86, 0.09), (0.40, 0.82, 0.095), (0.03, 0.60, 0.06)):
        y = -0.36
        outline = [(cos(tau * i / 9) * r * rng.uniform(0.75, 1.15), sin(tau * i / 9) * r * 0.8 * rng.uniform(0.75, 1.15)) for i in range(9)]
        flat((x, y, z), outline, acid)
        flat((x, y - 0.02, z + r * 0.1), [(a * 0.55, b * 0.5) for a, b in outline], dark)
        for dx in (-0.5, 0.15, 0.6):
            drop = rng.uniform(0.10, 0.26)
            beam((x + dx * r, y, z), (x + dx * r, y, z - drop), 0.016, acid, 0.010, 6)
            beam((x + dx * r, y, z - drop + 0.02), (x + dx * r, y, z - drop - 0.035), 0.012, acid, 0.026, 6)
    halo((0, 0.5, 0.8), 1.0, BAD, 0.6)
    for i in range(7):
        x = rng.uniform(-0.7, 0.7)
        hoop((x, -0.5, rng.uniform(1.12, 1.4)), rng.uniform(0.025, 0.05), 0.012, acid)


@card
def interferencia():
    stage(BAD, (-0.5, -2.6, 1.20), (0.20, 0, 1.08), 66)
    model(vanta.build, turn=-4)
    red, soft = light(BAD, 1.5), light(BAD, 1.1, 0.5)
    rng = random.Random(4)
    # Imagen cortada sobre el robot.
    for z in (1.36, 1.20, 1.03, 0.90, 0.78):
        x, w, h = rng.uniform(-0.25, 0.10), rng.uniform(0.14, 0.30), rng.choice((0.010, 0.018))
        flat((x, -0.5, z), [(-w, -h), (w, -h), (w, h), (-w, h)], red)
        flat((x + 0.22, -0.5, z - 0.035), [(-w * 0.5, -h), (w * 0.5, -h), (w * 0.5, h), (-w * 0.5, h)], soft)
    # Señal tachada.
    base = Vector((0.68, -0.3, 0.92))
    flat(base, [(cos(tau * i / 12) * 0.035, sin(tau * i / 12) * 0.035) for i in range(12)], light(WHITE, 1.1))
    for i in range(3):
        hoop(base, 0.13 + 0.10 * i, 0.034, light(WHITE, 1.1), start=0.125, end=0.375)
    a, w = 0.21, 0.026
    flat(base + Vector((0, -0.05, 0.14)), [(-a - w, a - w), (-a + w, a + w), (a + w, -a + w), (a - w, -a - w)], red)
    flat(base + Vector((0, -0.05, 0.14)), [(a + w, a - w), (a - w, a + w), (-a - w, -a + w), (-a + w, -a - w)], red)


@card
def pulso_emp():
    stage(BAD, (-1.1, -3.1, 1.55), (0, 0, 0.40), 58)
    model(vanta.build, turn=-20, scale=0.80, pose={"Cadera": (16, 0, 0), "Torso": (16, 0, 0), "Cabeza": (24, 0, 0), "Brazo_D": (22, 0, 0), "Brazo_I": (24, 0, 0), "Muslo_D": (-50, 0, 0), "Muslo_I": (-30, 0, 0), "Canilla_D": (58, 0, 0), "Canilla_I": (58, 0, 0)})
    for r, w, a in ((0.55, 0.06, 1.0), (0.88, 0.05, 0.8), (1.25, 0.04, 0.55)):
        hoop((0, 0, 0.10), r, w, light(BAD, 1.5, a), axis=(0, 0, 1), sides=48)
    ray = light(rgb("FFC2B8"), 1.3)
    for i in range(6):
        a = tau * i / 6 + 0.4
        bolt((cos(a) * 0.55, sin(a) * 0.55 - 0.05, 0.10), (cos(a) * 0.16, sin(a) * 0.16 - 0.15, 0.55 + 0.12 * (i % 3)), 0.013, ray, 5, 0.06, i)
    halo((0, 0.4, 0.45), 0.95, BAD, 0.6)


# ---------- Segunda tanda ----------

def target_mark(at, r, color):
    """Mira: aro con cuatro marcas."""
    mat = light(color, 1.5)
    hoop(at, r, r * 0.12, mat)
    for i in range(4):
        a = tau * i / 4
        flat(at, [(cos(a) * d - sin(a) * w, sin(a) * d + cos(a) * w) for d, w in ((r * 0.65, -r * 0.06), (r * 1.4, -r * 0.06), (r * 1.4, r * 0.06), (r * 0.65, r * 0.06))], mat)


def cross(at, s, color=GOOD):
    t = s * 0.34
    flat(at, [(-t, -s), (t, -s), (t, -t), (s, -t), (s, t), (t, t), (t, s), (-t, s), (-t, t), (-s, t), (-s, -t), (-t, -t)], light(color, 1.4))


def tiles(color, spots, size=0.72):
    """Casillas marcadas en el piso: la primera es la elegida."""
    for i, (x, y) in enumerate(spots):
        shape(lambda p: p.loft("Metal", [((x * size, y * size, -0.05), size * 0.46, size * 0.46), ((x * size, y * size, 0), size * 0.46, size * 0.46)], cut=0.15), light(color, 0.75 if i == 0 else 0.35))


PLUS = ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1))
KNEEL = {"Cadera": (16, 0, 0), "Torso": (18, 0, 0), "Cabeza": (26, 0, 0), "Brazo_D": (22, 0, 0), "Brazo_I": (24, 0, 0), "Muslo_D": (-50, 0, 0), "Muslo_I": (-30, 0, 0), "Canilla_D": (58, 0, 0), "Canilla_I": (58, 0, 0)}


@card
def aguijon():
    stage(BALLISTIC, (0, -3.4, 0.4), (0, 0, 0), 62)
    d = Vector((0.95, 0, 0.20)).normalized()
    up = Vector((-d.z, 0, d.x))
    for x, z, k in ((0.28, 0.0, 1.0), (-0.12, 0.34, 0.55), (0.05, -0.34, 0.55)):
        at = lambda t, h=0.0: Vector((x, 0, z)) + (d * t + up * h) * k
        shape(lambda p: (p.tube("Metal", at(-0.10), at(0.72), 0.050 * k, 0.003, 8), p.tube("Oscuro", at(-0.36), at(-0.10), 0.060 * k, 0.055 * k, 8), p.tube("LuzRival", at(-0.16), at(-0.10), 0.066 * k, 0.066 * k, 8),
                         [p.plate("Equipo", [at(-0.20, 0.05 * s), at(-0.44, 0.17 * s), at(-0.50, 0.17 * s), at(-0.36, 0.04 * s)], 0.02 * k, axis=(0, 1, 0)) for s in (-1, 1)]))
        beam(at(-0.40), at(-1.35), 0.030 * k, light(WHITE, 1.2), 0.003)
        halo(at(-0.42), 0.26 * k, FIRE, 0.8)


@card
def arpon():
    stage(BALLISTIC, (0, -3.4, 0.5), (0, 0, 0), 62)
    d = Vector((0.96, 0, 0.16)).normalized()
    up = Vector((-d.z, 0, d.x))
    at = lambda t, h=0.0: d * t + up * h
    shape(lambda p: (p.tube("Metal", at(-0.45), at(0.50), 0.050, 0.050, 8), p.tube("Equipo", at(-0.10), at(0.02), 0.066, 0.066, 8), p.tube("Oscuro", at(-0.52), at(-0.42), 0.072, 0.072, 8),
                     p.plate("Cuerpo", [at(1.05), at(0.62, 0.20), at(0.44, 0.33), at(0.50, 0.06), at(0.50, -0.06), at(0.44, -0.33), at(0.62, -0.20)], 0.07, axis=(0, 1, 0))))
    # Cadena que tira hacia atrás.
    chain = light(SCRAP, 1.0)
    for i in range(8):
        link = hoop(at(-0.60 - i * 0.125, 0.03 * sin(i * 1.3)), 0.080, 0.026, chain, axis=(0, 1, 0) if i % 2 else (0, 0.45, 1))
        link.scale = (1.0, 0.75, 1)
    for i in range(3):
        a = at(0.50 - i * 0.26, 0.40)
        flat(a, [(0.10, -0.09), (-0.02, 0), (0.10, 0.09), (0.02, 0.09), (-0.10, 0), (0.02, -0.09)], light(FIRE, 1.5 - i * 0.35))


@card
def dardo_tungsteno():
    stage(BALLISTIC, (-1.5, -3.0, 0.7), (0.05, 0, 0), 60)
    for i, x in enumerate((-0.28, 0.12, 0.52)):
        mesh("panel", [(x, py, pz) for py, pz in hexagon(0.62, 0.52)], [tuple(range(6))], light(MINE, 1.0, 0.28))
        pts = [Vector((x, py, pz)) for py, pz in hexagon(0.62, 0.52)]
        for a, b in zip(pts, pts[1:] + pts[:1]):
            beam(a, b, 0.012, light(MINE, 1.5), sides=4)
        hoop((x - 0.01, 0, 0), 0.20, 0.05, light(FIRE, 1.6), axis=(1, 0, 0))
    shape(lambda p: (p.tube("Oscuro", (-0.55, 0, 0), (0.55, 0, 0), 0.075, 0.075, 10), p.tube("Metal", (0.55, 0, 0), (1.05, 0, 0), 0.075, 0.004, 10), p.tube("Chatarra", (0.46, 0, 0), (0.55, 0, 0), 0.082, 0.082, 10)))
    beam((-0.55, 0, 0), (-1.6, 0, 0), 0.055, light(FIRE, 1.4), 0.004)
    sparks((0.52, -0.1, 0), 12, 0.22, 0.5, FIRE, 0.015)


@card
def cuchilla_plasma():
    stage(ENERGY, (-2.7, -2.3, 1.1), (-0.30, -0.80, 0.86), 58)
    robot = model(vanta.build, pose={**AIMING, "Torso": (10, 0, 0)})
    grip = muzzle(robot, 0.16)
    blade = lambda k: [grip + Vector((0, y, z * k)) for y, z in ((0.02, -0.05), (-0.70, -0.07), (-1.02, 0.10), (-0.62, 0.10), (0.02, 0.06))]
    shape(lambda p: p.plate("Metal", blade(1.7), 0.016, axis=(1, 0, 0)), light(ENERGY, 1.5), 0)
    shape(lambda p: p.plate("Metal", blade(0.75), 0.034, 0.92, axis=(1, 0, 0)), light(WHITE, 1.5), 0)
    halo(grip, 0.36, ENERGY, 0.9)
    # Estela del tajo, delante del robot.
    for w, a in ((0.30, 0.28), (0.13, 0.7), (0.035, 1.0)):
        hoop(grip + Vector((0.04, 0.10, 0)), 1.10, w, light(WHITE if w < 0.05 else ENERGY, 1.5, a), axis=(1, 0, 0), start=0.36, end=0.56, sides=90)
    sparks(grip + Vector((0, -1.0, 0.1)), 10, 0.05, 0.30, ENERGY, 0.014)


@card
def granada_ionica():
    stage(ENERGY, (0.2, -3.2, 2.3), (0, 0, 0.42), 62)
    tiles(ENERGY, PLUS)
    core = Vector((0, -0.05, 0.62))
    halo(core + Vector((0, 0.35, 0)), 0.85, ENERGY, 0.9)
    shape(lambda p: (p.tube("Plasma", core + Vector((0, 0, -0.12)), core + Vector((0, 0, 0.12)), 0.17, 0.17, 10), p.tube("Oscuro", core + Vector((0, 0, 0.12)), core + Vector((0, 0, 0.24)), 0.19, 0.11, 10),
                     p.tube("Oscuro", core + Vector((0, 0, -0.24)), core + Vector((0, 0, -0.12)), 0.11, 0.19, 10), p.tube("Metal", core + Vector((0, 0, 0.24)), core + Vector((0, 0, 0.32)), 0.06, 0.05, 8),
                     [p.tube("Metal", core + Vector((cos(a) * 0.19, sin(a) * 0.19, -0.14)), core + Vector((cos(a) * 0.19, sin(a) * 0.19, 0.14)), 0.022, 0.022, 6) for a in (0.3, 1.87, 3.44, 5.01)]))
    for x, y in PLUS[1:]:
        bolt(core + Vector((x * 0.18, y * 0.18, -0.05)), (x * 0.72, y * 0.72, 0.02), 0.014, light(WHITE, 1.4), 6, 0.07, 5 + x * 2 + y)
    hoop(core, 0.42, 0.022, light(ENERGY, 1.5), axis=(0.3, -0.4, 1))


@card
def sifon():
    stage(ENERGY, (0, -3.6, 1.1), (0, 0, 0.72), 58)
    model(vanta.build, at=(-0.80, 0, 0), turn=70, pose={"Brazo_D": (-10, 0, 0)}, scale=0.95)
    model(bastion.build, at=(0.88, 0.1, 0), turn=-62, pose=dict(Torso=(14, 0, 0), Cabeza=(18, 0, 0)), scale=0.95)
    a, b = Vector((0.52, -0.30, 0.86)), Vector((-0.55, -0.30, 0.92))
    halo(a, 0.46, ENERGY, 0.95)
    halo(b, 0.42, GOOD, 0.95)
    for strand in range(3):
        last = None
        for i in range(25):
            t = i / 24
            p = a.lerp(b, t) + Vector((0, cos(t * 9 + strand * tau / 3), sin(t * 9 + strand * tau / 3))) * 0.11 * sin(pi * t)
            color = tuple(e * (1 - t) + g * t for e, g in zip(ENERGY, GOOD))
            if last:
                beam(last, p, 0.017, light(color, 1.6), sides=5)
            last = p
    star(a, 0.15, WHITE, 7, 0.4)
    cross(b + Vector((0.02, -0.2, 0.34)), 0.085)


@card
def golpe_gracia():
    stage(BALLISTIC, (-2.2, -2.7, 1.35), (0.05, -0.35, 0.62), 56)
    robot = model(vanta.build, at=(-0.15, 0.55, 0), turn=22, pose=AIMING, scale=0.95)
    fallen = model(bastion.build, at=(0.42, -0.95, -0.06), turn=195, pose=KNEEL, scale=0.80)
    chest = spot(fallen["Torso"], (0, 0, 0.10))
    tip = muzzle(robot)
    beam(tip, tip.lerp(chest, 0.8), 0.030, light(WHITE, 1.4), 0.012)
    halo(tip, 0.30, FIRE, 0.9)
    star(tip, 0.16, FIRE, 7)
    target_mark(chest + Vector((-0.42, -0.30, 0.16)), 0.24, BAD)
    sparks(chest, 10, 0.20, 0.45, FIRE, 0.014, up=True)


@card
def rayo_perforador():
    stage(ENERGY, (-1.5, -3.0, 1.0), (0.05, 0, 0.42), 60)
    for x in (-0.25, 0.42):
        shape(lambda p: p.loft("Obstaculo", [((x, 0, 0), 0.15, 0.42), ((x, 0, 0.92), 0.13, 0.40)], cut=0.2))
        shape(lambda p: p.loft("Metal", [((x, 0, 0.92), 0.14, 0.41), ((x, 0, 0.97), 0.12, 0.38)], cut=0.2))
        for side, r in ((-0.165, 0.19), (0.165, 0.15)):
            hoop((x + side, 0, 0.50), r, 0.055, light(FIRE, 1.6), axis=(1, 0, 0))
    a, b = (-1.9, 0, 0.50), (2.4, 0, 0.50)
    beam(a, b, 0.115, light(ENERGY, 1.0, 0.40), sides=12)
    beam(a, b, 0.075, light(ENERGY, 1.6, 0.6), sides=12)
    beam(a, b, 0.034, light(WHITE, 1.5), sides=12)
    for x in (-0.44, 0.24):
        halo((x, -0.12, 0.50), 0.34, ENERGY, 0.9)
        sparks((x, -0.1, 0.50), 9, 0.15, 0.42, ENERGY, 0.016, seed=int(x * 10) + 9)


@card
def bombardeo():
    stage(BALLISTIC, (0.3, -3.5, 1.7), (0, 0, 0.62), 56)
    tiles(FIRE, PLUS)
    for i, (x, y, z) in enumerate(((0, 0, 0.62), (0.76, 0.02, 1.02), (-0.76, 0.05, 0.86), (0.36, 0.7, 1.40), (-0.40, 0.6, 1.36))):
        at = lambda t: Vector((x - t * 0.22, y, z + t))
        shape(lambda p: (p.tube("Metal", at(-0.20), at(-0.02), 0.008, 0.075, 8), p.tube("LuzRival", at(-0.02), at(0.02), 0.080, 0.080, 8), p.tube("Cuerpo", at(0.02), at(0.22), 0.078, 0.078, 8), p.tube("Oscuro", at(0.22), at(0.28), 0.078, 0.050, 8),
                         [p.plate("Equipo", [at(0.14) + Vector((0.07 * s, 0, 0)), at(0.30) + Vector((0.16 * s, 0, 0)), at(0.36) + Vector((0.16 * s, 0, 0)), at(0.27) + Vector((0.05 * s, 0, 0))], 0.02, axis=(0, 1, 0)) for s in (-1, 1)]))
        beam(at(0.28), at(0.85), 0.050, light(FIRE, 1.3), 0.004)
        halo(at(0.34), 0.20, FIRE, 0.8)
    halo((0, -0.2, 0.06), 0.55, FIRE, 0.7)


@card
def fortificar():
    stage(MINE, (-1.0, -3.3, 1.15), (0, -0.1, 0.70), 56)
    model(bastion.build, turn=-8, scale=0.95)
    # Muro de placas al frente y escudo arriba.
    for i, x in enumerate((-0.86, -0.43, 0.0, 0.43, 0.86)):
        y = -0.80 + 0.35 * x * x
        part = shape(lambda p: (p.loft("Blindaje", [((0, 0, 0), 0.185, 0.05), ((0, 0, 0.34), 0.185, 0.05), ((0, 0, 0.44), 0.13, 0.04)], cut=0.2), p.loft("Equipo", [((0, -0.055, 0.12), 0.10, 0.012), ((0, -0.055, 0.30), 0.10, 0.012)])))
        part.location, part.rotation_euler = (x, y, 0), (0, 0, radians(30 * x))
    glass, edge = light(MINE, 0.9, 0.20), light(MINE, 1.6)
    for x, z in ((-0.62, 0.92), (0.0, 1.0), (0.62, 0.92), (-0.31, 0.72), (0.31, 0.72)):
        pts = [Vector((x + px, -0.72 + 0.3 * x * x, z + pz)) for px, pz in hexagon(0.20)]
        mesh("panel", pts, [tuple(range(6))], glass)
        for a, b in zip(pts, pts[1:] + pts[:1]):
            beam(a, b, 0.010, edge, sides=4)


@card
def estabilizadores():
    stage(MINE, (-1.3, -3.0, 0.9), (0, 0, 0.42), 58)
    robot = model(bastion.build, turn=-14, scale=0.85, pose={"Muslo_D": (-22, 0, 0), "Muslo_I": (-22, 0, 0), "Canilla_D": (44, 0, 0), "Canilla_I": (44, 0, 0), "Pie_D": (-22, 0, 0), "Pie_I": (-22, 0, 0)})
    for i in range(6):
        a = tau * (i + 0.5) / 6
        out = Vector((cos(a), sin(a), 0))
        shape(lambda p: (p.loft("Metal", [(out * 0.42 + Vector((0, 0, 0.34)), 0.035, 0.035), (out * 0.72 + Vector((0, 0, 0.26)), 0.030, 0.030)], side=(-sin(a), cos(a), 0)), p.tube("Equipo", out * 0.74 + Vector((0, 0, 0.32)), out * 0.74 + Vector((0, 0, 0.14)), 0.050, 0.050, 8),
                         p.tube("Metal", out * 0.74 + Vector((0, 0, 0.14)), out * 0.74 + Vector((0, 0, -0.02)), 0.044, 0.004, 8)))
        hoop(out * 0.74 + Vector((0, 0, 0.01)), 0.13, 0.028, light(MINE, 1.6), axis=(0, 0, 1))
    hoop((0, 0, 0.005), 1.05, 0.035, light(MINE, 1.5), axis=(0, 0, 1), sides=60)
    hoop((0, 0, 0.005), 0.56, 0.020, light(MINE, 1.3, 0.8), axis=(0, 0, 1), sides=48)


@card
def espinas():
    stage(MINE, (-1.0, -3.2, 1.15), (0, -0.05, 0.74), 56)
    model(bastion.build, turn=-10, scale=0.95)
    core = Vector((0, 0, 0.72))
    rng = random.Random(8)
    for i in range(16):
        a = tau * i / 16 + 0.1
        d = Vector((cos(a), -0.35 + rng.uniform(-0.15, 0.15), sin(a) * 0.85)).normalized()
        start, end = core + d * 0.62, core + d * (1.0 + 0.16 * (i % 2))
        shape(lambda p: p.tube("Metal", start, end, 0.050, 0.002, 6))
        beam(start - d * 0.02, start + d * 0.05, 0.062, light(MINE, 1.6), 0.054, 6)
    hoop(core + Vector((0, -0.25, 0)), 0.66, 0.022, light(MINE, 1.5, 0.9))
    hit = core + Vector((-0.66, -0.55, 0.20))
    star(hit, 0.17, FIRE, 7)
    beam(hit, hit + Vector((-0.75, -0.1, 0.24)), 0.022, light(FIRE, 1.5), 0.003)


@card
def reparacion_campo():
    stage(GOOD, (-0.6, -3.5, 1.4), (0, 0, 0.60), 54)
    model(vanta.build, at=(0, 0.45, 0), turn=-6, scale=0.92)
    model(tropas.build_lynx, at=(-0.88, 0, 0), turn=20)
    model(colibri.build, at=(0.86, -0.1, 0.15), turn=-24, scale=1.05)
    for x, y, r in ((0, 0.45, 0.46), (-0.88, 0, 0.42), (0.86, -0.1, 0.36)):
        hoop((x, y, 0.02), r, 0.045, light(GOOD, 1.5), axis=(0, 0, 1))
        beam((x, y, 0.02), (x, y, 0.9), r * 0.92, light(GOOD, 0.8, 0.10), r * 0.80, 20)
    for x, y, z, s in ((0.36, -0.2, 1.28, 0.12), (-0.88, -0.4, 1.0, 0.10), (0.92, -0.5, 1.02, 0.09), (-0.36, -0.2, 0.96, 0.06), (0.42, -0.4, 0.62, 0.05)):
        cross((x, y, z), s)


@card
def regeneracion():
    stage(GOOD, (-0.7, -3.2, 1.1), (0, 0, 0.78), 60)
    model(vanta.build, turn=-10)
    glow = light(GOOD, 1.6)
    # Dos hilos que suben en espiral alrededor del robot.
    for strand in range(2):
        last = None
        for i in range(61):
            t = i / 60
            a = t * tau * 1.75 + strand * pi
            p = Vector((cos(a) * (0.62 - 0.14 * t), sin(a) * (0.62 - 0.14 * t), 0.05 + 1.45 * t))
            if last:
                beam(last, p, 0.017, glow, sides=5)
            last = p
    # Cuatro marcas, una por turno.
    for i in range(4):
        cross((0.66, -0.5, 0.34 + 0.27 * i), 0.055 + 0.018 * i)
    halo((0, 0.4, 0.8), 0.9, GOOD, 0.45)


@card
def reciclaje():
    stage(SCRAP, (0, -3.2, 0.9), (0, 0, 0.30), 60)
    rng = random.Random(12)
    for i in range(26):
        a, r = rng.uniform(0, tau), 0.44 * rng.random() ** 0.6
        at = Vector((cos(a) * r, sin(a) * r * 0.7, max(0, 0.42 - r * 0.9) * rng.random()))
        piece = shape(lambda p: p.tube(rng.choice(("Chatarra", "Metal", "Chatarra", "Oscuro")), (-0.08, 0, 0), (0.08, 0, 0), rng.uniform(0.04, 0.09), rng.uniform(0.04, 0.09), 6))
        piece.location, piece.rotation_euler = at, [rng.uniform(0, tau) for _ in range(3)]
    # Engranaje.
    gear = [(cos(tau * i / 32) * (0.22 if i % 4 < 2 else 0.165), sin(tau * i / 32) * (0.22 if i % 4 < 2 else 0.165)) for i in range(32)]
    flat((0, -0.55, 0.36), gear, light(SCRAP, 1.3))
    flat((0, -0.57, 0.36), [(cos(tau * i / 12) * 0.075, sin(tau * i / 12) * 0.075) for i in range(12)], light(ART, 1))
    for i in range(3):
        start = i / 3 + 0.04
        hoop((0, -0.62, 0.36), 0.66, 0.085, light(SCRAP, 1.5), start=start, end=start + 0.24, sides=80)
        a = tau * (start + 0.24)
        c, along, out = Vector((cos(a) * 0.617, sin(a) * 0.617)), Vector((-sin(a), cos(a))), Vector((cos(a), sin(a)))
        flat((0, -0.62, 0.36), [tuple(c + out * 0.13), tuple(c + along * 0.20), tuple(c - out * 0.13)], light(SCRAP, 1.5))


@card
def suministros():
    stage(SCRAP, (-0.9, -3.3, 1.2), (0, 0, 0.62), 58)
    shape(lambda p: (p.loft("Oscuro", [((0, 0, 0), 0.52, 0.34), ((0, 0, 0.40), 0.52, 0.34)], cut=0.12), p.loft("Chatarra", [((-0.30, 0, -0.01), 0.05, 0.355), ((-0.30, 0, 0.41), 0.05, 0.355)]), p.loft("Chatarra", [((0.30, 0, -0.01), 0.05, 0.355), ((0.30, 0, 0.41), 0.05, 0.355)]),
                     p.loft("Equipo", [((0, -0.345, 0.12), 0.12, 0.012), ((0, -0.345, 0.28), 0.12, 0.012)])))
    lid = shape(lambda p: p.loft("Metal", [((0, 0, 0), 0.54, 0.36), ((0, 0, 0.06), 0.50, 0.32)], cut=0.12))
    lid.location, lid.rotation_euler = (0, 0.42, 0.62), (radians(-68), 0, 0)
    halo((0, 0.05, 0.50), 0.72, SCRAP, 0.9)
    # Dos cartas que salen de la caja.
    for x, z, tilt, color in ((-0.24, 0.92, 0.22, MINE), (0.24, 0.98, -0.20, RIVAL)):
        for w, h, mat, y in ((0.185, 0.26, light(color, 1.4), 0), (0.160, 0.235, light(ART, 1.2), -0.02), (0.125, 0.09, light(color, 0.9), -0.04)):
            lift = 0.09 if w < 0.15 else 0
            pts = [(-w, -h + lift), (w, -h + lift), (w, h + lift), (-w, h + lift)]
            flat((x, -0.12 + y, z), [(px * cos(tilt) - py * sin(tilt), px * sin(tilt) + py * cos(tilt)) for px, py in pts], mat)
    sparks((0, 0, 0.60), 12, 0.25, 0.70, SCRAP, 0.013, up=True)


@card
def orden_ataque():
    stage(SCRAP, (-2.6, -2.7, 1.45), (0.05, -0.42, 0.42), 50)
    for x, y, build, s in ((0, -0.45, refuerzos.build_mastiff, 1.15), (-0.62, 0.25, tropas.build_lynx, 1.0), (0.66, 0.15, colibri.build, 1.0)):
        model(build, at=(x, y, 0), turn=0, scale=s)
        beam((x, y + 0.45, 0.05), (x, y + 1.3, 0.05), 0.05, light(SCRAP, 1.2), 0.004)
    # Flechas en el piso, hacia adelante.
    for i in range(3):
        y, w, t = -0.95 - i * 0.27, 0.24, 0.12
        mesh("flecha", [(-w, y, 0.01), (0, y - 0.16, 0.01), (w, y, 0.01), (w, y + t, 0.01), (0, y - 0.16 + t, 0.01), (-w, y + t, 0.01)], [(0, 1, 4, 5), (1, 2, 3, 4)], light(SCRAP, 1.6 - 0.35 * i))
    pole = Vector((-0.05, 0.62, 0))
    shape(lambda p: p.tube("Metal", pole, pole + Vector((0, 0, 1.25)), 0.022, 0.018, 8))
    mesh("bandera", [pole + Vector(v) for v in ((0, 0, 1.22), (0.05, 0.55, 1.10), (0, 0.40, 0.98), (0.05, 0.55, 0.84), (0, 0, 0.80))], [(0, 1, 2, 3, 4)], light(SCRAP, 1.3))


@card
def sabotaje():
    stage(BAD, (-1.9, -2.5, 1.0), (-0.12, -0.62, 0.84), 66)
    robot = model(vanta.build, pose=AIMING)
    tip = muzzle(robot)
    gun = spot(robot["Arma_serie"], (0, -0.10, 0))
    # Chispazos del arma y humo que sale por el cañón.
    halo(gun, 0.36, BAD, 0.9)
    ray = light(rgb("FFC2B8"), 1.4)
    for i in range(5):
        a = tau * i / 5 + 0.3
        bolt(gun, gun + Vector((cos(a) * 0.12, cos(a) * -0.22, sin(a) * 0.30)), 0.010, ray, 4, 0.05, i + 1)
    for i in range(4):
        halo(tip + Vector((0.02 * i, -0.06 - 0.07 * i, 0.08 + 0.13 * i)), 0.13 + 0.035 * i, rgb("8A94A8"), 0.75 - 0.12 * i, 0.8)
    for i in range(3):
        chevron((-0.06, -1.06, 1.10 - i * 0.22), 0.15, light(BAD, 0.7 + 0.4 * i), -1)


def main():
    wanted = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    sheet = next((w[5:] for w in wanted if w.startswith("hoja=")), None)
    names = [w for w in wanted if not w.startswith("hoja=")] or list(CARDS)
    scene = bpy.context.scene
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x, scene.render.resolution_y, scene.render.resolution_percentage = *SIZE, 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"
    scene.eevee.taa_render_samples = 32
    os.makedirs(OUT, exist_ok=True)
    for name in names:
        CARDS[name]()
        scene.render.filepath = os.path.join(OUT, name + ".png")
        bpy.ops.render.render(write_still=True)
        print("LISTO", name)
    if sheet:
        import numpy as np
        cols, rows = 3, -(-len(names) // 3)
        w, h = SIZE
        page = np.ones((rows * h, cols * w, 4), dtype=np.float32)
        for i, name in enumerate(names):
            image = bpy.data.images.load(os.path.join(OUT, name + ".png"))
            pixels = np.empty(w * h * 4, dtype=np.float32)
            image.pixels.foreach_get(pixels)
            y, x = (rows - 1 - i // cols) * h, (i % cols) * w
            page[y:y + h, x:x + w] = pixels.reshape(h, w, 4)
        out = bpy.data.images.new("hoja", cols * w, rows * h)
        out.pixels.foreach_set(page.ravel())
        out.filepath_raw, out.file_format = sheet, "PNG"
        out.save()


main()
