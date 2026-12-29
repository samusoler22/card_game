"""Rehace todos los modelos, los exporta a Unity y guarda muestra.blend.
Uso: Blender -b --factory-startup --python Art/Blender/exportar.py -- [modelo ...]
Con nombres solo exporta esos, para no tocar los archivos de los demás."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.dont_write_bytecode = True
import bpy
from mathutils import Matrix
import arena, armas, bastion, colibri, equipo, piezas, prototipos, refuerzos, robots, tropas, vanta

OUT = os.path.join(HERE, "..", "..", "Game", "Assets", "Art", "Models")
BUILDERS = [vanta.build, vanta.build_plasma, vanta.build_armor, vanta.build_thruster, colibri.build,
            bastion.build, robots.build_needle, robots.build_ram, robots.build_hive, robots.build_forge, piezas.build_rail, piezas.build_mortar, piezas.build_phase, piezas.build_mixed, piezas.build_tracks, piezas.build_jumpers,
            tropas.build_lynx, tropas.build_wall, tropas.build_scrapper, tropas.build_nurse, tropas.build_beacon, tropas.build_turret, piezas.build_mine,
            *refuerzos.BUILDERS,
            *armas.BUILDERS,
            *equipo.BUILDERS,
            *prototipos.BUILDERS,
            arena.build_table, arena.build_tile, arena.build_wall_a, arena.build_wall_b, arena.build_depot]

def turn(root):
    """Media vuelta horneada: en Unity el frente es +Z. Aplicarla dos veces deja todo como estaba."""
    half = Matrix.Rotation(3.141592653589793, 4, "Z")
    for obj in root.children_recursive:
        obj.location = half @ obj.location
        if obj.type == "EMPTY":
            obj.rotation_euler = (half @ obj.rotation_euler.to_matrix().to_4x4() @ half).to_euler()
        if obj.type == "MESH":
            obj.data.transform(half)


ONLY = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
os.makedirs(OUT, exist_ok=True)
for obj in list(bpy.data.objects):
    bpy.data.objects.remove(obj)
x = 0.0
for build in BUILDERS:
    root = build()
    turn(root)
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action="DESELECT")
    for obj in [root, *root.children_recursive]:
        obj.select_set(True)
    if not ONLY or root.name in ONLY:
        bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, root.name + ".fbx"), use_selection=True, object_types={"EMPTY", "MESH"},
                                 axis_forward="Y", axis_up="Z", apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", bake_anim=False)
        print("EXPORTADO", root.name)
    # Blender no repite nombres: se liberan para que el próximo modelo no exporte "Torso.001".
    for obj in root.children_recursive:
        obj.name = root.name + "/" + obj.name
    turn(root)
    # En el .blend quedan uno al lado del otro.
    if root.name == "mesa":
        root.location = (0, 9, 0)
    else:
        root.location = (x, 0, 0)
        x += 1.2
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "muestra.blend"))
