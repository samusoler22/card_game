"""Modelos retirados. Quedan en robots_main.blend, en la colección Historial, y no se exportan a Unity: no son jugables.
Para guardar otro: copiar acá su función con otro nombre, darle a la colección el nombre viejo más _v1 y sumarla a BUILDERS."""
from piezas_base import *
from robots import mirror


def build_needle_v1():
    """Aguja: alta y angosta, un solo ojo grande y una antena de puntería al costado."""
    col, root = fresh("aguja_v1")
    hips = Part("Cadera", root, (0, 0, 0.66))
    hips.loft("Oscuro", [((0, 0, 0.59), 0.040, 0.045), ((0, 0, 0.66), 0.085, 0.060), ((0, 0, 0.72), 0.050, 0.050)])
    hips.loft("Cuerpo", [((0, -0.060, 0.71), 0.050, 0.018), ((0, -0.075, 0.62), 0.040, 0.020), ((0, -0.050, 0.55), 0.020, 0.012)])
    hips = hips.build(col)
    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.10, 0, 0.66))
        thigh.tube("Metal", p(0.07, 0, 0.66), p(0.15, 0, 0.66), 0.042)
        thigh.loft("Oscuro", [(p(0.115, 0, 0.66), 0.026, 0.034), (p(0.135, -0.07, 0.38), 0.020, 0.026)])
        thigh.loft("Cuerpo", [(p(0.125, -0.030, 0.62), 0.030, 0.036), (p(0.138, -0.070, 0.50), 0.034, 0.038), (p(0.138, -0.095, 0.41), 0.022, 0.020)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.135, -0.07, 0.38))
        shin.tube("Metal", p(0.100, -0.07, 0.38), p(0.170, -0.07, 0.38), 0.034)
        shin.loft("Oscuro", [(p(0.135, -0.065, 0.38), 0.020, 0.024), (p(0.145, 0.03, 0.10), 0.016, 0.020)])
        shin.loft("Cuerpo", [(p(0.137, -0.105, 0.40), 0.022, 0.016), (p(0.141, -0.060, 0.28), 0.036, 0.034), (p(0.145, 0.005, 0.12), 0.020, 0.022)])
        shin.loft("Equipo", [(p(0.139, -0.112, 0.33), 0.012, 0.008), (p(0.142, -0.078, 0.22), 0.010, 0.008)])
        shin = shin.build(col)
        # Pie de trípode: tres apoyos finos, para disparar firme.
        foot = Part("Pie_" + tag, shin, p(0.145, 0.03, 0.09))
        foot.tube("Metal", p(0.120, 0.03, 0.09), p(0.170, 0.03, 0.09), 0.026)
        foot.loft("Cuerpo", [(p(0.145, 0.03, 0.085), 0.026, 0.028), (p(0.120, -0.15, 0.014), 0.014, 0.012)])
        foot.loft("Cuerpo", [(p(0.150, 0.03, 0.085), 0.026, 0.028), (p(0.215, -0.10, 0.014), 0.014, 0.012)])
        foot.loft("Oscuro", [(p(0.145, 0.03, 0.080), 0.022, 0.024), (p(0.150, 0.19, 0.014), 0.014, 0.012)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.145, 0.03, 0.23), (0.9, 0.9, 1.0))

    torso = Part("Torso", hips, (0, 0, 0.72))
    torso.loft("Oscuro", [((0, 0, 0.69), 0.045, 0.045), ((0, 0, 0.84), 0.070, 0.060), ((0, 0.01, 1.04), 0.130, 0.080), ((0, 0.01, 1.10), 0.090, 0.060)])
    torso.loft("Cuerpo", [((0, -0.060, 0.80), 0.035, 0.020), ((0, -0.095, 0.95), 0.090, 0.030), ((0, -0.070, 1.08), 0.100, 0.030)])
    torso.loft("Luz", [((0, -0.128, 0.93), 0.008, 0.010), ((0, -0.118, 1.02), 0.008, 0.010)])
    for s in (-1, 1):
        p = mirror(s)
        torso.loft("Equipo", [(p(0.060, -0.122, 0.96), 0.014, 0.008), (p(0.070, -0.100, 1.05), 0.014, 0.008)])
        torso.loft("Cuerpo", [(p(0.085, 0.02, 1.09), 0.060, 0.060), (p(0.090, 0.03, 1.125), 0.035, 0.040)])
    # Capa angosta de placas: contrapeso que alarga la figura hacia abajo.
    torso.plate("Cuerpo", [(-0.090, 0.10, 1.06), (0.090, 0.10, 1.06), (0.060, 0.22, 0.66), (0, 0.25, 0.52), (-0.060, 0.22, 0.66)], 0.030, axis=(0, 1, 0.3))
    torso.plate("Equipo", [(-0.028, 0.125, 1.00), (0.028, 0.125, 1.00), (0.018, 0.245, 0.62), (-0.018, 0.245, 0.62)], 0.030, 0.8, axis=(0, 1, 0.3))
    torso.tube("Metal", (0.115, 0.09, 0.98), (0.150, 0.13, 1.56), 0.014, 0.006, 6)
    torso.tube("Luz", (0.1495, 0.1295, 1.55), (0.152, 0.132, 1.60), 0.012, 0.008, 6)
    torso.tube("Equipo", (0.128, 0.105, 1.20), (0.134, 0.112, 1.30), 0.022, 0.022, 6)
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, 0, 1.10))
    head.tube("Metal", (0, 0, 1.08), (0, -0.005, 1.16), 0.028)
    head.loft("Cuerpo", [((0, 0.13, 1.225), 0.030, 0.026), ((0, 0.02, 1.215), 0.058, 0.052), ((0, -0.08, 1.200), 0.056, 0.050)])
    head.tube("Oscuro", (0, -0.07, 1.200), (0, -0.155, 1.195), 0.050, 0.044)
    head.tube("Metal", (0, -0.125, 1.197), (0, -0.165, 1.195), 0.052, 0.050)
    head.tube("Luz", (0, -0.150, 1.195), (0, -0.172, 1.194), 0.032, 0.026)
    head.plate("Equipo", [(0, -0.05, 1.262), (0, 0.04, 1.275), (0, 0.18, 1.300), (0, 0.10, 1.245)], 0.022)
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(0.165, 0, 1.03))
        arm.tube("Metal", p(0.12, 0, 1.03), p(0.21, 0, 1.03), 0.036)
        arm.loft("Cuerpo", [(p(0.195, 0, 1.085), 0.030, 0.042), (p(0.215, 0, 1.03), 0.034, 0.050), (p(0.225, 0.01, 0.93), 0.014, 0.024)])
        arm.loft("Oscuro", [(p(0.205, 0, 1.00), 0.020, 0.024), (p(0.225, 0.04, 0.82), 0.016, 0.020)])
        arm = arm.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.225, 0.04, 0.81))
        fore.tube("Metal", p(0.195, 0.04, 0.81), p(0.255, 0.04, 0.81), 0.027)
        fore.loft("Oscuro", [(p(0.225, 0.03, 0.81), 0.018, 0.022), (p(0.225, -0.19, 0.78), 0.016, 0.020)])
        fore.loft("Cuerpo", [(p(0.230, 0.07, 0.83), 0.016, 0.018), (p(0.232, -0.03, 0.815), 0.027, 0.034), (p(0.228, -0.16, 0.790), 0.018, 0.022)])
        fore = fore.build(col)
        if s < 0:
            gun = Part("Arma_serie", fore, p(0.225, -0.10, 0.79))
            gun.loft("Metal", [(p(0.225, -0.06, 0.800), 0.024, 0.030), (p(0.225, -0.24, 0.785), 0.020, 0.024)])
            gun.tube("Oscuro", p(0.225, -0.23, 0.786), p(0.225, -0.50, 0.780), 0.011)
            gun.tube("Luz", p(0.225, -0.490, 0.780), p(0.225, -0.508, 0.780), 0.009)
            gun.build(col)
            anchor("Ancla_Arma", col, fore, p(0.225, -0.10, 0.79), (0.95, 0.95, 0.95))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.98), (0.72, 0.85, 1.0))
    return root


BUILDERS = [build_needle_v1]
