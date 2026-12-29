"""Vanta: triángulo invertido, piernas largas, aleta en la espalda y visor de una línea."""
from piezas_base import *


def build():
    col, root = fresh("vanta")
    hips = Part("Cadera", root, (0, 0, 0.60))
    hips.loft("Oscuro", [((0, 0, 0.54), 0.05, 0.05), ((0, 0, 0.60), 0.10, 0.07), ((0, 0.01, 0.66), 0.07, 0.06)])
    hips.loft("Cuerpo", [((0, -0.07, 0.65), 0.05, 0.02), ((0, -0.09, 0.56), 0.035, 0.02), ((0, -0.05, 0.48), 0.012, 0.012)])
    hips = hips.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        thigh = Part("Muslo_" + tag, hips, p(0.12, 0, 0.60))
        thigh.tube("Metal", p(0.09, 0, 0.60), p(0.17, 0, 0.60), 0.048)
        thigh.loft("Oscuro", [(p(0.13, 0, 0.62), 0.040, 0.05), (p(0.155, -0.12, 0.38), 0.028, 0.035)])
        thigh.loft("Equipo", [(p(0.160, -0.165, 0.425), 0.026, 0.012), (p(0.157, -0.168, 0.350), 0.016, 0.010)])
        thigh.loft("Cuerpo", [(p(0.165, -0.02, 0.64), 0.030, 0.055), (p(0.185, -0.08, 0.52), 0.034, 0.070), (p(0.180, -0.15, 0.38), 0.020, 0.030)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.155, -0.12, 0.38))
        shin.tube("Metal", p(0.115, -0.12, 0.38), p(0.195, -0.12, 0.38), 0.038)
        shin.loft("Oscuro", [(p(0.155, -0.11, 0.38), 0.026, 0.032), (p(0.165, 0.07, 0.13), 0.020, 0.024)])
        shin.loft("Cuerpo", [(p(0.158, -0.16, 0.42), 0.018, 0.018), (p(0.162, -0.09, 0.33), 0.044, 0.050), (p(0.168, 0.05, 0.14), 0.024, 0.026)])
        shin.plate("Equipo", [p(0.163, 0.00, 0.33), p(0.165, 0.09, 0.30), p(0.170, 0.17, 0.36), p(0.170, 0.10, 0.16), p(0.168, 0.05, 0.16)], 0.026)
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.165, 0.07, 0.12))
        foot.tube("Metal", p(0.135, 0.07, 0.12), p(0.195, 0.07, 0.12), 0.028)
        foot.loft("Cuerpo", [(p(0.165, 0.09, 0.09), 0.026, 0.040), (p(0.167, -0.03, 0.045), 0.046, 0.040), (p(0.170, -0.17, 0.018), 0.020, 0.014)])
        foot.loft("Oscuro", [(p(0.165, 0.08, 0.06), 0.022, 0.026), (p(0.165, 0.17, 0.018), 0.016, 0.014)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.168, 0.07, 0.25))

    torso = Part("Torso", hips, (0, 0.01, 0.66))
    torso.loft("Oscuro", [((0, 0.01, 0.63), 0.055, 0.050), ((0, 0.0, 0.76), 0.085, 0.070)])
    torso.loft("Oscuro", [((0, 0.0, 0.74), 0.09, 0.075), ((0, -0.01, 0.95), 0.20, 0.105), ((0, 0.01, 1.01), 0.15, 0.085)])
    for s in (-1, 1):
        p = lambda x, y, z: (x * s, y, z)
        torso.loft("Cuerpo", [(p(0.045, -0.085, 0.72), 0.022, 0.022), (p(0.095, -0.120, 0.90), 0.070, 0.036), (p(0.115, -0.070, 1.01), 0.070, 0.036)])
        torso.loft("Cuerpo", [(p(0.10, 0.02, 1.015), 0.075, 0.075), (p(0.13, 0.05, 1.045), 0.045, 0.050)])
        torso.plate("Equipo", [p(0.065, 0.10, 0.98), p(0.12, 0.10, 0.97), p(0.33, 0.30, 1.20), p(0.36, 0.40, 1.22), p(0.10, 0.17, 0.90)], 0.028, axis=(0.55 * s, -0.75, 0.6))
        torso.tube("Metal", p(0.085, 0.10, 0.86), p(0.095, 0.19, 0.80), 0.040, 0.030, 8)
        torso.tube("Luz", p(0.095, 0.188, 0.801), p(0.097, 0.200, 0.794), 0.024, 0.020, 8)
    torso.loft("Luz", [((0, -0.128, 0.945), 0.020, 0.012), ((0, -0.118, 0.84), 0.012, 0.012)])
    torso.plate("Cuerpo", [(0, 0.07, 1.02), (0, 0.20, 1.10), (0, 0.46, 1.42), (0, 0.40, 1.16), (0, 0.22, 0.88), (0, 0.10, 0.84)], 0.050)
    for s in (-1, 1):
        torso.loft("Equipo", [((0.115 * s, -0.045, 1.062), 0.020, 0.010), ((0.100 * s, 0.060, 1.095), 0.020, 0.010)])
    torso.plate("Equipo", [(0, 0.20, 1.115), (0, 0.47, 1.45), (0, 0.44, 1.30), (0, 0.25, 1.05)], 0.066, 0.8)
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, -0.01, 1.02))
    head.tube("Metal", (0, 0.0, 1.00), (0, -0.01, 1.06), 0.040)
    head.loft("Cuerpo", [((0, -0.14, 1.075), 0.034, 0.030), ((0, -0.04, 1.115), 0.066, 0.062), ((0, 0.10, 1.150), 0.030, 0.030)])
    head.loft("Oscuro", [((0, -0.150, 1.098), 0.045, 0.022), ((0, -0.07, 1.110), 0.069, 0.026)])
    head.loft("Luz", [((-0.045, -0.155, 1.100), 0.008, 0.008), ((0.045, -0.155, 1.100), 0.008, 0.008)], side=(0, 1, 0))
    head.plate("Equipo", [(0, -0.09, 1.165), (0, 0.02, 1.185), (0, 0.20, 1.225), (0, 0.10, 1.140)], 0.026)
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        arm = Part("Brazo_" + tag, torso, p(0.22, 0.0, 0.95))
        arm.tube("Metal", p(0.17, 0, 0.95), p(0.26, 0, 0.95), 0.045)
        arm.loft("Cuerpo", [(p(0.235, 0.0, 1.015), 0.035, 0.055), (p(0.285, 0.0, 0.96), 0.046, 0.068), (p(0.300, 0.02, 0.86), 0.018, 0.030)])
        arm.loft("Equipo", [(p(0.262, -0.050, 1.024), 0.014, 0.012), (p(0.262, 0.050, 1.024), 0.014, 0.012)])
        arm.loft("Oscuro", [(p(0.265, 0, 0.93), 0.026, 0.030), (p(0.290, 0.05, 0.77), 0.022, 0.026)])
        arm = arm.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.290, 0.05, 0.76))
        fore.tube("Metal", p(0.255, 0.05, 0.76), p(0.325, 0.05, 0.76), 0.032)
        fore.loft("Oscuro", [(p(0.29, 0.04, 0.76), 0.024, 0.028), (p(0.29, -0.16, 0.73), 0.022, 0.026)])
        fore.loft("Metal", [(p(0.300, 0.10, 0.79), 0.018, 0.020), (p(0.305, -0.01, 0.775), 0.036, 0.042), (p(0.298, -0.14, 0.745), 0.022, 0.026)])
        fore = fore.build(col)
        if s < 0:
            gun = Part("Arma_serie", fore, p(0.29, -0.10, 0.74))
            gun.loft("Metal", [(p(0.29, -0.10, 0.735), 0.030, 0.034), (p(0.29, -0.24, 0.730), 0.024, 0.026)])
            gun.tube("Oscuro", p(0.29, -0.23, 0.730), p(0.29, -0.36, 0.728), 0.015)
            gun.tube("Luz", p(0.29, -0.352, 0.728), p(0.29, -0.366, 0.728), 0.010)
            gun.build(col)
            anchor("Ancla_Arma", col, fore, p(0.29, -0.10, 0.74))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.90))
    return root


def build_plasma():
    """Enjambre de Plasma: racimo de cinco celdas violetas sobre el antebrazo."""
    from math import cos, sin, tau
    col, root = fresh("enjambre_plasma")
    gun = Part("Enjambre", root)
    gun.loft("Metal", [((0, 0.12, 0.02), 0.045, 0.050), ((0, 0.02, 0.03), 0.095, 0.095), ((0, -0.13, 0.03), 0.105, 0.105), ((0, -0.17, 0.03), 0.085, 0.085)], cut=0.6)
    gun.loft("Oscuro", [((0, -0.16, 0.03), 0.078, 0.078), ((0, -0.185, 0.03), 0.074, 0.074)], cut=0.6)
    for i in range(5):
        x, z = 0.046 * cos(tau * i / 5 + tau / 4), 0.03 + 0.046 * sin(tau * i / 5 + tau / 4)
        gun.tube("Metal", (x, -0.17, z), (x, -0.215, z), 0.022, 0.020, 8)
        gun.tube("Plasma", (x, -0.205, z), (x, -0.222, z), 0.015, 0.012, 8)
    gun.loft("Plasma", [((0, 0.06, 0.112), 0.022, 0.014), ((0, -0.11, 0.138), 0.022, 0.010)])
    for s in (-1, 1):
        gun.plate("Equipo", [(0.10 * s, -0.14, 0.03), (0.10 * s, -0.10, 0.10), (0.11 * s, 0.10, 0.14), (0.09 * s, 0.05, 0.02)], 0.030)
    gun.build(col)
    return root


def build_armor():
    """Blindaje Compuesto: peto y hombreras de placas superpuestas."""
    col, root = fresh("blindaje_compuesto")
    armor = Part("Blindaje", root)
    armor.loft("Blindaje", [((0, -0.135, -0.12), 0.055, 0.022), ((0, -0.165, 0.02), 0.150, 0.034), ((0, -0.115, 0.115), 0.130, 0.030)])
    armor.loft("Metal", [((0, -0.172, -0.05), 0.050, 0.030), ((0, -0.195, 0.03), 0.080, 0.026), ((0, -0.165, 0.085), 0.060, 0.022)])
    armor.loft("Luz", [((-0.045, -0.222, 0.03), 0.007, 0.007), ((0.045, -0.222, 0.03), 0.007, 0.007)], side=(0, 1, 0))
    for s in (-1, 1):
        p = lambda x, y, z: (x * s, y, z)
        armor.loft("Blindaje", [(p(0.17, 0, 0.175), 0.060, 0.120), (p(0.31, 0, 0.140), 0.030, 0.150), (p(0.385, 0, 0.02), 0.016, 0.115)], side=(0, 0, 1))
        armor.loft("Metal", [(p(0.25, 0, 0.205), 0.018, 0.075), (p(0.355, 0, 0.135), 0.018, 0.100)], side=(0, 0, 1))
        armor.loft("Equipo", [(p(0.300, -0.055, 0.196), 0.010, 0.016), (p(0.300, 0.055, 0.196), 0.010, 0.016)])
        armor.loft("Blindaje", [(p(0.13, 0.115, 0.09), 0.060, 0.022), (p(0.10, 0.125, -0.10), 0.035, 0.018)])
    armor.build(col)
    return split(root)


def build_thruster():
    """Propulsor de una pierna; en el juego se coloca uno en cada una."""
    col, root = fresh("propulsores")
    jet = Part("Propulsor", root)
    jet.loft("Metal", [((0, 0.04, 0.13), 0.030, 0.034), ((0, 0.075, 0.03), 0.056, 0.060), ((0, 0.085, -0.07), 0.046, 0.050)])
    jet.loft("Equipo", [((0, 0.125, 0.12), 0.018, 0.012), ((0, 0.142, 0.03), 0.034, 0.014), ((0, 0.135, -0.04), 0.022, 0.010)])
    jet.tube("Oscuro", (0, 0.088, -0.06), (0, 0.100, -0.125), 0.036, 0.050)
    jet.tube("Luz", (0, 0.099, -0.115), (0, 0.102, -0.131), 0.038, 0.034)
    for s in (-1, 1):
        jet.plate("Cuerpo", [(0.045 * s, 0.05, 0.08), (0.055 * s, 0.16, 0.14), (0.060 * s, 0.20, 0.05), (0.050 * s, 0.10, -0.05)], 0.022)
    jet.build(col)
    return root


def build_equipped():
    """Vanta con las tres piezas puestas, solo para revisar en Blender."""
    root = build()
    bpy.context.view_layer.update()
    objects = bpy.data.objects
    def wear(piece, slot):
        for child in list(piece.children):
            child.parent = objects[slot]
            child.location = (0, 0, 0)
        return piece
    wear(build_plasma(), "Ancla_Arma")
    wear(build_armor(), "Ancla_Armadura")
    for slot in ("Ancla_Pierna_D", "Ancla_Pierna_I"):
        piece = build_thruster()
        for child in list(piece.children):
            child.name = "Propulsor_" + slot
            for user in list(child.users_collection): user.objects.unlink(child)
            bpy.context.scene.collection.objects.link(child)
        wear(piece, slot)
    bpy.data.objects.remove(objects["Arma_serie"], do_unlink=True)
    return root
