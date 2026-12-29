"""Piezas del hangar que faltaban. Cada una se modela alrededor de su anclaje y sirve en los dos robots."""
from math import cos, sin, tau
from piezas_base import *


def build_rail():
    """Cañón Riel: dos rieles largos con la carga corriendo en el medio."""
    col, root = fresh("canon_riel")
    gun = Part("Riel", root)
    gun.loft("Metal", [((0, 0.16, 0.03), 0.045, 0.055), ((0, 0.06, 0.03), 0.082, 0.095), ((0, -0.12, 0.03), 0.078, 0.090)])
    gun.loft("Equipo", [((0, 0.08, 0.130), 0.028, 0.012), ((0, -0.08, 0.126), 0.028, 0.012)])
    for z in (-0.022, 0.082):
        gun.loft("Cuerpo", [((0, -0.10, z), 0.040, 0.026), ((0, -0.42, z), 0.030, 0.020), ((0, -0.52, z), 0.018, 0.012)])
    gun.loft("Luz", [((0, -0.10, 0.03), 0.012, 0.016), ((0, -0.46, 0.03), 0.010, 0.010)])
    for y in (-0.19, -0.29, -0.39):
        gun.loft("Oscuro", [((0, y + 0.018, 0.03), 0.048, 0.078), ((0, y - 0.018, 0.03), 0.046, 0.074)])
    for s in (-1, 1):
        gun.tube("Metal", (0.075 * s, 0.10, -0.01), (0.075 * s, -0.10, -0.01), 0.022, sides=8)
        gun.tube("Luz", (0.075 * s, -0.095, -0.01), (0.075 * s, -0.106, -0.01), 0.014, sides=8)
    gun.build(col)
    return root


def build_mortar():
    """Mortero Nova: tubo corto y ancho que apunta al cielo."""
    col, root = fresh("mortero_nova")
    gun = Part("Mortero", root)
    gun.loft("Metal", [((0, 0.14, -0.01), 0.060, 0.050), ((0, 0.0, 0.0), 0.095, 0.085), ((0, -0.13, -0.01), 0.080, 0.070)])
    base, tip = Vector((0, 0.09, 0.03)), Vector((0, -0.17, 0.31))
    at = lambda t: base + (tip - base) * t
    gun.tube("Oscuro", at(0), at(0.9), 0.078, 0.088, 10)
    gun.tube("Cuerpo", at(0.12), at(0.42), 0.098, 0.102, 10)
    gun.tube("Cuerpo", at(0.78), at(1), 0.106, 0.112, 10)
    gun.tube("Equipo", at(0.52), at(0.62), 0.100, 0.100, 10)
    gun.tube("Oscuro", at(0.99), at(1.02), 0.086, 0.086, 10)
    gun.tube("Chatarra", at(1.0), at(1.035), 0.064, 0.058, 10)
    for s in (-1, 1):
        gun.plate("Metal", [(0.105 * s, 0.10, -0.02), (0.105 * s, 0.05, 0.16), (0.105 * s, -0.07, 0.14), (0.105 * s, -0.10, -0.03)], 0.028)
        gun.tube("Equipo", (0.105 * s, 0.0, 0.085), (0.130 * s, 0.0, 0.085), 0.030, sides=8)
    gun.build(col)
    return root


def emitter(part, s, x=0.27):
    """Hombrera que proyecta un panel de luz separado del cuerpo."""
    p = lambda a, y, z: (a * s, y, z)
    part.loft("Cuerpo", [(p(0.17, 0, 0.165), 0.045, 0.085), (p(x, 0, 0.165), 0.040, 0.095), (p(x + 0.05, 0, 0.11), 0.022, 0.070)], side=(0, 0, 1))
    part.tube("Metal", p(x, 0, 0.195), p(x, 0, 0.225), 0.050, 0.040, 6)
    part.tube("Luz", p(x, 0, 0.222), p(x, 0, 0.236), 0.030, 0.026, 6)
    outer = [p(0.405, -0.15, 0.10), p(0.395, -0.10, 0.23), p(0.395, 0.10, 0.23), p(0.405, 0.15, 0.10), p(0.415, 0.09, -0.07), p(0.415, -0.09, -0.07)]
    middle = sum((Vector(v) for v in outer), Vector()) / 6
    part.plate("Luz", outer, 0.010, 0.97)
    part.plate("Equipo", [middle + (Vector(v) - middle) * 0.86 for v in outer], 0.022, 0.95)


def build_phase():
    """Escudo de Fase: núcleo hexagonal en el pecho y paneles de luz a los costados."""
    col, root = fresh("escudo_fase")
    shield = Part("Escudo", root)
    shield.loft("Cuerpo", [((0, -0.125, -0.09), 0.050, 0.020), ((0, -0.150, 0.02), 0.120, 0.028), ((0, -0.115, 0.105), 0.100, 0.026)])
    shield.tube("Metal", (0, -0.165, 0.02), (0, -0.195, 0.02), 0.072, 0.060, 6)
    shield.tube("Luz", (0, -0.190, 0.02), (0, -0.204, 0.02), 0.044, 0.038, 6)
    for s in (-1, 1):
        emitter(shield, s)
    shield.build(col)
    return split(root)


def build_mixed():
    """Placa Mixta: un hombro de blindaje, el otro emisor, y un módulo de reparación al frente."""
    col, root = fresh("placa_mixta")
    armor = Part("Placa", root)
    armor.loft("Blindaje", [((0, -0.130, -0.11), 0.050, 0.020), ((0, -0.155, 0.02), 0.135, 0.030), ((0, -0.115, 0.110), 0.115, 0.028)])
    armor.loft("Oscuro", [((0, -0.180, -0.045), 0.055, 0.016), ((0, -0.192, 0.075), 0.055, 0.016)])
    armor.loft("Luz", [((-0.036, -0.208, 0.018), 0.008, 0.012), ((0.036, -0.208, 0.018), 0.008, 0.012)], side=(0, 1, 0))
    armor.loft("Luz", [((0, -0.206, -0.018), 0.012, 0.009), ((0, -0.210, 0.054), 0.012, 0.009)])
    armor.loft("Blindaje", [((-0.17, 0, 0.180), 0.055, 0.115), ((-0.30, 0, 0.150), 0.030, 0.140), ((-0.375, 0, 0.03), 0.016, 0.105)], side=(0, 0, 1))
    armor.loft("Metal", [((-0.25, 0, 0.212), 0.016, 0.070), ((-0.345, 0, 0.145), 0.016, 0.090)], side=(0, 0, 1))
    emitter(armor, 1)
    armor.build(col)
    return split(root)


def build_tracks():
    """Oruga de una pierna: envuelve el pie."""
    col, root = fresh("orugas")
    track = Part("Oruga", root)
    c, floor = -0.07, -0.25
    side = lambda x, grow=0.0: [(x, c - 0.16 - grow, floor - grow * 0), (x, c - 0.235 - grow, floor + 0.075), (x, c - 0.17 - grow, floor + 0.150 + grow),
                                (x, c + 0.15 + grow, floor + 0.165 + grow), (x, c + 0.225 + grow, floor + 0.090), (x, c + 0.16 + grow, floor)]
    track.plate("Oscuro", side(0), 0.130, 0.92)
    # Dientes de la cinta, arriba y en las puntas.
    for i in range(6):
        y = c - 0.13 + i * 0.052
        track.loft("Metal", [((-0.058, y, floor + 0.158), 0.013, 0.012), ((0.058, y, floor + 0.158), 0.013, 0.012)], side=(0, 1, 0))
    for s in (-1, 1):
        for y, r in ((-0.145, 0.048), (0.0, 0.040), (0.135, 0.048)):
            track.tube("Metal", (0.050 * s, c + y, floor + 0.078), (0.074 * s, c + y, floor + 0.078), r, r * 0.8, 8)
        track.loft("Equipo", [((0.071 * s, c - 0.10, floor + 0.128), 0.007, 0.012), ((0.071 * s, c + 0.10, floor + 0.135), 0.007, 0.012)])
    track.loft("Cuerpo", [((0, c - 0.03, floor + 0.165), 0.060, 0.090), ((0, c + 0.04, floor + 0.26), 0.045, 0.050)])
    track.build(col)
    return root


def build_jumpers():
    """Saltadora de una pierna: ballesta curva con amortiguador, como la pata de un grillo."""
    col, root = fresh("saltadoras")
    jump = Part("Saltadora", root)
    curve = [(0.02, 0.13), (0.13, 0.17), (0.20, 0.08), (0.17, -0.04), (0.08, -0.14), (0.05, -0.235)]
    for (y1, z1), (y2, z2) in zip(curve, curve[1:]):
        jump.loft("Cuerpo", [((0, y1, z1), 0.034, 0.017), ((0, y2, z2), 0.034, 0.017)], cut=0.5)
    for y, z in curve[1:-1]:
        jump.tube("Metal", (-0.040, y, z), (0.040, y, z), 0.026, sides=8)
    jump.tube("Oscuro", (0, 0.03, 0.08), (0, 0.10, -0.03), 0.026, sides=8)
    jump.tube("Luz", (0, 0.09, -0.015), (0, 0.145, -0.075), 0.014, sides=8)
    for s in (-1, 1):
        jump.plate("Equipo", [(0.042 * s, 0.10, 0.19), (0.042 * s, 0.25, 0.20), (0.042 * s, 0.24, 0.06), (0.042 * s, 0.17, 0.08)], 0.016)
        jump.loft("Metal", [((0.030 * s, 0.07, -0.225), 0.016, 0.020), ((0.040 * s, 0.17, -0.240), 0.010, 0.010)])
    jump.build(col)
    return root


def build_mine():
    """Mina: disco bajo con púas y un ojo de luz."""
    col, root = fresh("mina")
    mine = Part("Mina", root)
    mine.tube("Oscuro", (0, 0, 0.0), (0, 0, 0.05), 0.20, 0.17, 8)
    mine.tube("Metal", (0, 0, 0.05), (0, 0, 0.10), 0.14, 0.09, 8)
    mine.ring("Luz", (0, 0, 0.055), 0.165, 0.018, 0.008, 16)
    mine.tube("Luz", (0, 0, 0.095), (0, 0, 0.125), 0.055, 0.035, 8)
    for i in range(4):
        a = tau * (i + 0.5) / 4
        mine.loft("Equipo", [((0.13 * cos(a), 0.13 * sin(a), 0.05), 0.028, 0.022), ((0.25 * cos(a), 0.25 * sin(a), 0.012), 0.012, 0.010)], side=(-sin(a), cos(a), 0))
    mine.build(col)
    return root


def dressed(robot, weapon, armor, legs):
    """Robot con piezas puestas, solo para revisar en Blender."""
    root = robot()
    slots = {o.name.split(".")[0]: o for o in root.children_recursive}
    for piece, names in ((weapon, ["Ancla_Arma"]), (armor, ["Ancla_Armadura"]), (legs, ["Ancla_Pierna_D", "Ancla_Pierna_I"])):
        for name in names:
            made = piece()
            for child in list(made.children):
                child.name = child.name + name
                for user in list(child.users_collection): user.objects.unlink(child)
                bpy.context.scene.collection.objects.link(child)
                child.parent, child.location = slots[name], (0, 0, 0)
    bpy.data.objects.remove(slots["Arma_serie"], do_unlink=True)
    return root


def preview(robot, combo):
    import vanta, bastion
    sets = [(build_rail, build_phase, build_jumpers), (build_mortar, build_mixed, build_tracks), (vanta.build_plasma, vanta.build_armor, vanta.build_thruster)]
    return dressed({"v": vanta.build, "b": bastion.build}[robot], *sets[combo])


v0, v1 = lambda: preview("v", 0), lambda: preview("v", 1)
b0, b1, b2 = lambda: preview("b", 0), lambda: preview("b", 1), lambda: preview("b", 2)
