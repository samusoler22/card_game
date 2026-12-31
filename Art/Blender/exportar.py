"""Rehace todos los modelos, los exporta a Unity y guarda dos archivos: robots_main.blend, con los principales
y los retirados, e items.blend, con las piezas del hangar, las tropas, las trampas y el escenario.
Uso: Blender -b --factory-startup --python Art/Blender/exportar.py -- [modelo ...]
Con nombres solo exporta esos, para no tocar los archivos de los demás.
Los de historial.py quedan en robots_main.blend pero nunca se exportan."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.dont_write_bytecode = True
import bpy
from mathutils import Matrix
import arena, armas, bastion, colibri, equipo, escenarios, historial, piezas, prototipos, refuerzos, robots, tropas, vanta

OUT = os.path.join(HERE, "..", "..", "Game", "Assets", "Art", "Models")
# Cada archivo de Blender con sus colecciones; cada colección es una fila.
FILES = {
    "robots_main": {
        "Robots Main": [vanta.build, bastion.build, robots.build_needle, robots.build_ram, robots.build_hive, robots.build_forge, *prototipos.BUILDERS],
        "Historial": historial.BUILDERS,
    },
    "items": {
        "Armas": [piezas.build_rail, vanta.build_plasma, piezas.build_mortar, *armas.BUILDERS],
        "Armaduras": [vanta.build_armor, piezas.build_phase, piezas.build_mixed, *equipo.ARMORS],
        "Piernas": [vanta.build_thruster, piezas.build_tracks, piezas.build_jumpers, *equipo.LEGS],
        "Tropas": [colibri.build, tropas.build_lynx, tropas.build_wall, tropas.build_scrapper, tropas.build_nurse, tropas.build_beacon, tropas.build_turret, *refuerzos.BUILDERS[:-2]],
        "Trampas": [piezas.build_mine, *refuerzos.BUILDERS[-2:]],
        "Escenario": [arena.build_tile, arena.build_wall_a, arena.build_wall_b, arena.build_depot, *escenarios.BUILDERS, arena.build_table],
    },
}
RETIRED = "Historial"


def turn(root):
    """Media vuelta horneada: en Unity el frente es +Z. Aplicarla dos veces deja todo como estaba."""
    half = Matrix.Rotation(3.141592653589793, 4, "Z")
    for obj in root.children_recursive:
        obj.location = half @ obj.location
        if obj.type == "EMPTY":
            obj.rotation_euler = (half @ obj.rotation_euler.to_matrix().to_4x4() @ half).to_euler()
        if obj.type == "MESH":
            obj.data.transform(half)


def export(root):
    """Exporta un modelo a Unity y lo deja otra vez mirando como en Blender."""
    turn(root)
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action="DESELECT")
    for obj in [root, *root.children_recursive]:
        obj.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, root.name + ".fbx"), use_selection=True, object_types={"EMPTY", "MESH"},
                             axis_forward="Y", axis_up="Z", apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", bake_anim=False)
    print("EXPORTADO", root.name)
    turn(root)


def clear():
    """Escena vacía, para que un archivo no arrastre lo del otro."""
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj)
    for collection in list(bpy.data.collections):
        bpy.data.collections.remove(collection)
    bpy.data.orphans_purge(do_recursive=True)


ONLY = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
os.makedirs(OUT, exist_ok=True)
for file, groups in FILES.items():
    clear()
    scene = bpy.context.scene.collection
    for row, (title, builders) in enumerate(groups.items()):
        group = bpy.data.collections.new(title)
        scene.children.link(group)
        for i, build in enumerate(builders):
            root = build()
            if title != RETIRED and (not ONLY or root.name in ONLY):
                export(root)
            # Blender no repite nombres: se liberan para que el próximo modelo no exporte "Torso.001".
            for obj in root.children_recursive:
                obj.name = root.name + "/" + obj.name
            # La mesa es mucho más grande que el resto: va detrás de todo.
            root.location = (0, row * 2.5 + 7, 0) if root.name == "mesa" else (i * 1.2, row * 2.5, 0)
            model = bpy.data.collections[root.name]
            scene.children.unlink(model)
            group.children.link(model)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, file + ".blend"))
