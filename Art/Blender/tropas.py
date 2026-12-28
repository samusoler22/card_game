"""Tropas: cerca de la mitad de un principal, una silueta distinta para cada función."""
from math import cos, sin, tau
from piezas_base import *


def build_lynx():
    """Lince: cuadrúpedo bajo con cañón en el lomo."""
    col, root = fresh("lince")
    body = Part("Cuerpo_lince", root, (0, 0, 0.30))
    body.loft("Oscuro", [((0, -0.24, 0.30), 0.055, 0.050), ((0, 0.0, 0.30), 0.075, 0.065), ((0, 0.24, 0.31), 0.050, 0.045)])
    body.loft("Cuerpo", [((0, -0.27, 0.335), 0.060, 0.040), ((0, -0.13, 0.355), 0.115, 0.060), ((0, 0.0, 0.345), 0.075, 0.045)])
    body.loft("Cuerpo", [((0, 0.05, 0.345), 0.070, 0.040), ((0, 0.17, 0.350), 0.100, 0.055), ((0, 0.29, 0.345), 0.040, 0.028)])
    body.plate("Equipo", [(0, 0.24, 0.37), (0, 0.42, 0.50), (0, 0.46, 0.49), (0, 0.29, 0.33)], 0.026)
    body = body.build(col, 0.004)
    head = Part("Cabeza", body, (0, -0.26, 0.35))
    head.loft("Cuerpo", [((0, -0.25, 0.360), 0.050, 0.045), ((0, -0.33, 0.360), 0.062, 0.048), ((0, -0.44, 0.330), 0.026, 0.020)])
    head.loft("Oscuro", [((0, -0.32, 0.325), 0.045, 0.022), ((0, -0.42, 0.308), 0.022, 0.012)])
    for s in (-1, 1):
        head.loft("Luz", [((0.040 * s, -0.395, 0.362), 0.010, 0.007), ((0.060 * s, -0.345, 0.374), 0.010, 0.007)])
        head.plate("Equipo", [(0.040 * s, -0.31, 0.39), (0.058 * s, -0.26, 0.48), (0.060 * s, -0.24, 0.40)], 0.018)
    head.build(col, 0.004)
    gun = Part("Canon", body, (0, 0.04, 0.42))
    gun.tube("Metal", (0, 0.04, 0.37), (0, 0.04, 0.43), 0.050, 0.042, 8)
    gun.loft("Metal", [((0, 0.17, 0.455), 0.040, 0.034), ((0, 0.04, 0.460), 0.056, 0.046), ((0, -0.08, 0.460), 0.040, 0.034)])
    gun.tube("Oscuro", (0, -0.07, 0.460), (0, -0.30, 0.465), 0.022, 0.018, 8)
    gun.tube("Cuerpo", (0, -0.25, 0.464), (0, -0.31, 0.465), 0.028, 0.028, 8)
    gun.tube("Plasma", (0, -0.305, 0.465), (0, -0.318, 0.465), 0.018, 0.016, 8)
    gun.loft("Plasma", [((0, 0.12, 0.494), 0.014, 0.008), ((0, -0.04, 0.505), 0.014, 0.008)])
    gun = gun.build(col, 0.004)
    anchor("Ancla_Arma", col, gun, (0, -0.10, 0.460))
    for s, side in ((-1, "D"), (1, "I")):
        for y, tag, bend in ((-0.15, "A", 0.055), (0.18, "T", 0.075)):
            p = lambda x, dy, z: (x * s, y + dy, z)
            leg = Part(f"Pata_{tag}{side}", body, p(0.10, 0, 0.31))
            leg.tube("Metal", p(0.06, 0, 0.31), p(0.135, 0, 0.31), 0.034, sides=8)
            leg.loft("Cuerpo", [(p(0.128, -0.01, 0.34), 0.022, 0.040), (p(0.145, bend * 0.5, 0.25), 0.026, 0.038), (p(0.145, bend, 0.18), 0.016, 0.022)])
            leg.loft("Oscuro", [(p(0.143, bend, 0.19), 0.015, 0.018), (p(0.150, -0.015, 0.04), 0.012, 0.014)])
            leg.loft("Metal", [(p(0.150, 0.01, 0.030), 0.024, 0.026), (p(0.152, -0.075, 0.012), 0.016, 0.012)])
            leg.build(col, 0.004)
    return root


def build_wall():
    """Muralla: placa ancha con patas de anclaje."""
    col, root = fresh("muralla")
    wall = Part("Placa_muralla", root)
    wall.loft("Oscuro", [((0, 0.02, 0.05), 0.36, 0.055), ((0, 0.02, 0.62), 0.34, 0.045)])
    wall.loft("Cuerpo", [((0, -0.055, 0.08), 0.155, 0.040), ((0, -0.085, 0.36), 0.165, 0.045), ((0, -0.050, 0.70), 0.130, 0.035)])
    for s in (-1, 1):
        p = lambda x, y, z: (x * s, y, z)
        wall.loft("Cuerpo", [(p(0.300, -0.035, 0.06), 0.115, 0.038), (p(0.305, -0.055, 0.34), 0.125, 0.042), (p(0.270, -0.030, 0.63), 0.095, 0.034)])
        wall.loft("Equipo", [(p(0.305, -0.103, 0.44), 0.060, 0.010), (p(0.295, -0.092, 0.50), 0.055, 0.010)])
        wall.loft("Luz", [(p(0.181, -0.085, 0.16), 0.008, 0.012), (p(0.178, -0.085, 0.56), 0.008, 0.012)])
        # Puntales traseros y garras en el piso.
        wall.loft("Metal", [(p(0.24, 0.05, 0.46), 0.034, 0.028), (p(0.26, 0.28, 0.05), 0.030, 0.026)])
        wall.loft("Metal", [(p(0.26, 0.22, 0.030), 0.050, 0.030), (p(0.26, 0.36, 0.012), 0.032, 0.012)])
        wall.loft("Metal", [(p(0.30, -0.06, 0.035), 0.060, 0.034), (p(0.30, -0.20, 0.012), 0.036, 0.012)])
        wall.tube("Oscuro", p(0.26, 0.20, 0.0), p(0.26, 0.20, 0.09), 0.022, sides=6)
    wall.loft("Luz", [((-0.05, -0.133, 0.40), 0.008, 0.014), ((0.05, -0.133, 0.40), 0.008, 0.014)], side=(0, 1, 0))
    wall.loft("Metal", [((0, 0.09, 0.20), 0.13, 0.045), ((0, 0.10, 0.44), 0.11, 0.040)])
    wall.build(col)
    return root


def build_scrapper():
    """Chatarrero: caja con ruedas, una grúa y la carga a la vista."""
    col, root = fresh("chatarrero")
    body = Part("Caja", root, (0, 0, 0.14))
    body.loft("Oscuro", [((0, -0.24, 0.14), 0.13, 0.045), ((0, 0.24, 0.14), 0.13, 0.045)])
    body.loft("Cuerpo", [((0, 0.05, 0.17), 0.155, 0.195), ((0, 0.05, 0.36), 0.190, 0.220)], cut=0.2)
    body.loft("Oscuro", [((0, 0.05, 0.350), 0.160, 0.190), ((0, 0.05, 0.366), 0.160, 0.190)], cut=0.2)
    body.loft("Cuerpo", [((0, -0.17, 0.17), 0.12, 0.09), ((0, -0.20, 0.27), 0.105, 0.065), ((0, -0.18, 0.33), 0.075, 0.040)])
    body.loft("Luz", [((-0.055, -0.266, 0.265), 0.008, 0.013), ((0.055, -0.266, 0.265), 0.008, 0.013)], side=(0, 1, 0))
    for s in (-1, 1):
        body.loft("Equipo", [((0.180 * s, -0.08, 0.28), 0.010, 0.026), ((0.180 * s, 0.19, 0.28), 0.010, 0.026)])
    for x, y, z, r in ((-0.07, 0.10, 0.385, 0.060), (0.06, 0.16, 0.380, 0.050), (0.05, 0.02, 0.390, 0.055), (-0.06, -0.03, 0.375, 0.045)):
        body.tube("Chatarra", (x - r * 0.6, y, z - 0.02), (x + r * 0.6, y + r * 0.5, z + 0.03), r, r * 0.8, 6)
    body = body.build(col)
    for s, side in ((-1, "D"), (1, "I")):
        for y, tag in ((-0.17, "A"), (0.17, "T")):
            wheel = Part(f"Rueda_{tag}{side}", body, (0.175 * s, y, 0.095))
            wheel.tube("Oscuro", (0.135 * s, y, 0.095), (0.215 * s, y, 0.095), 0.095, sides=10)
            wheel.tube("Metal", (0.210 * s, y, 0.095), (0.226 * s, y, 0.095), 0.055, 0.045, 5)
            wheel.build(col)
    crane = Part("Grua", body, (0, 0.24, 0.36))
    crane.tube("Metal", (0, 0.24, 0.32), (0, 0.24, 0.42), 0.055, 0.045, 8)
    crane.loft("Chatarra", [((0, 0.24, 0.40), 0.028, 0.034), ((0, 0.20, 0.68), 0.022, 0.026)])
    crane.tube("Metal", (-0.040, 0.20, 0.68), (0.040, 0.20, 0.68), 0.036, sides=8)
    crane.loft("Chatarra", [((0, 0.21, 0.68), 0.022, 0.026), ((0, -0.10, 0.74), 0.016, 0.018)])
    crane.tube("Oscuro", (0, -0.09, 0.73), (0, -0.09, 0.62), 0.007, sides=6)
    crane.tube("Metal", (0, -0.09, 0.63), (0, -0.09, 0.59), 0.026, 0.034, 6)
    for i in range(3):
        a = tau * i / 3
        crane.loft("Metal", [((0.030 * cos(a), -0.09 + 0.030 * sin(a), 0.60), 0.010, 0.008), ((0.050 * cos(a), -0.09 + 0.050 * sin(a), 0.55), 0.009, 0.007),
                             ((0.015 * cos(a), -0.09 + 0.015 * sin(a), 0.515), 0.005, 0.004)], side=(-sin(a), cos(a), 0))
    crane.build(col)
    return root


def build_nurse():
    """Nodriza: dron redondo con brazos de soldadura."""
    col, root = fresh("nodriza")
    body = Part("Casco", root, (0, 0, 0.48))
    body.tube("Cuerpo", (0, 0, 0.50), (0, 0, 0.60), 0.215, 0.150, 12)
    body.tube("Cuerpo", (0, 0, 0.60), (0, 0, 0.645), 0.150, 0.070, 12)
    body.tube("Oscuro", (0, 0, 0.455), (0, 0, 0.50), 0.200, 0.205, 12)
    body.tube("Cuerpo", (0, 0, 0.37), (0, 0, 0.455), 0.110, 0.205, 12)
    body.tube("Metal", (0, 0, 0.335), (0, 0, 0.37), 0.075, 0.095, 12)
    body.tube("Luz", (0, 0, 0.325), (0, 0, 0.337), 0.050, 0.055, 12)
    body.loft("Oscuro", [((0, -0.175, 0.480), 0.085, 0.042), ((0, -0.232, 0.480), 0.065, 0.030)])
    body.tube("Luz", (0, -0.228, 0.480), (0, -0.242, 0.480), 0.024, 0.020, 8)
    # Cruz de reparación, legible desde arriba.
    body.loft("Luz", [((-0.060, 0, 0.648), 0.020, 0.008), ((0.060, 0, 0.648), 0.020, 0.008)], side=(0, 1, 0))
    body.loft("Luz", [((0, -0.060, 0.648), 0.020, 0.008), ((0, 0.060, 0.648), 0.020, 0.008)])
    body = body.build(col)
    halo = Part("Aro_nodriza", body, (0, 0, 0.478))
    halo.ring("Equipo", (0, 0, 0.478), 0.265, 0.022, 0.012, 20)
    for i in range(3):
        a = tau * (i + 0.25) / 3
        halo.loft("Metal", [((0.19 * cos(a), 0.19 * sin(a), 0.478), 0.020, 0.010), ((0.285 * cos(a), 0.285 * sin(a), 0.478), 0.026, 0.020)], side=(-sin(a), cos(a), 0))
    halo.build(col)
    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        arm = Part("Brazo_" + tag, body, p(0.12, -0.08, 0.40))
        arm.tube("Metal", p(0.12, -0.08, 0.40), p(0.20, -0.17, 0.33), 0.022, 0.018, 8)
        arm.tube("Oscuro", p(0.20, -0.17, 0.355), p(0.20, -0.17, 0.305), 0.028, sides=8)
        arm.tube("Metal", p(0.20, -0.17, 0.33), p(0.12, -0.30, 0.29), 0.017, 0.013, 8)
        arm.tube("Chatarra", p(0.122, -0.297, 0.291), p(0.105, -0.325, 0.282), 0.012, 0.005, 6)
        arm.build(col, 0.004)
    return root


def build_beacon():
    """Faro: antena alta con anillo de luz."""
    col, root = fresh("faro")
    mast = Part("Mastil", root)
    mast.tube("Oscuro", (0, 0, 0.0), (0, 0, 0.06), 0.17, 0.14, 8)
    mast.tube("Cuerpo", (0, 0, 0.06), (0, 0, 0.17), 0.105, 0.060, 8)
    for i in range(3):
        a = tau * (i + 0.25) / 3
        d = lambda r, z: (r * cos(a), r * sin(a), z)
        mast.loft("Cuerpo", [(d(0.10, 0.085), 0.034, 0.030), (d(0.30, 0.018), 0.026, 0.016)], side=(-sin(a), cos(a), 0))
        mast.loft("Equipo", [(d(0.145, 0.105), 0.014, 0.006), (d(0.25, 0.062), 0.012, 0.006)], side=(-sin(a), cos(a), 0))
    mast.tube("Metal", (0, 0, 0.16), (0, 0, 0.66), 0.034, 0.022, 8)
    for z in (0.28, 0.40, 0.52):
        mast.tube("Equipo", (0, 0, z), (0, 0, z + 0.022), 0.046, 0.046, 8)
    mast.tube("Oscuro", (0, 0, 0.63), (0, 0, 0.68), 0.040, 0.060, 8)
    mast.tube("Luz", (0, 0, 0.69), (0, 0, 0.76), 0.055, 0.055, 6)
    mast.tube("Luz", (0, 0, 0.76), (0, 0, 0.84), 0.055, 0.008, 6)
    mast = mast.build(col)
    halo = Part("Aro_faro", mast, (0, 0, 0.74))
    halo.ring("Luz", (0, 0, 0.74), 0.205, 0.018, 0.010, 24)
    halo.ring("Metal", (0, 0, 0.74), 0.186, 0.014, 0.018, 24)
    for i in range(3):
        a = tau * i / 3
        halo.loft("Cuerpo", [((0.18 * cos(a), 0.18 * sin(a), 0.74), 0.030, 0.026), ((0.245 * cos(a), 0.245 * sin(a), 0.74), 0.020, 0.016)], side=(-sin(a), cos(a), 0))
    halo.build(col)
    return root


def build_turret():
    """Torreta: esfera sobre base fija con el cañón hacia arriba."""
    col, root = fresh("torreta")
    base = Part("Base", root)
    base.tube("Oscuro", (0, 0, 0.0), (0, 0, 0.07), 0.25, 0.21, 8)
    base.tube("Cuerpo", (0, 0, 0.07), (0, 0, 0.15), 0.19, 0.13, 8)
    base.tube("Metal", (0, 0, 0.15), (0, 0, 0.23), 0.095, 0.085, 10)
    base.ring("Luz", (0, 0, 0.082), 0.205, 0.014, 0.006, 16)
    for i in range(4):
        a = tau * (i + 0.5) / 4
        base.loft("Metal", [((0.20 * cos(a), 0.20 * sin(a), 0.045), 0.045, 0.040), ((0.33 * cos(a), 0.33 * sin(a), 0.012), 0.028, 0.012)], side=(-sin(a), cos(a), 0))
    base = base.build(col)
    ball = Part("Canon", base, (0, 0, 0.36))
    rings = [(0.215, 0.075), (0.265, 0.135), (0.33, 0.165), (0.39, 0.165), (0.455, 0.135), (0.505, 0.075)]
    for i, ((z1, r1), (z2, r2)) in enumerate(zip(rings, rings[1:])):
        ball.tube("Equipo" if i == 2 else "Cuerpo", (0, 0, z1), (0, 0, z2), r1, r2, 12)
    ball.loft("Oscuro", [((0, -0.140, 0.345), 0.055, 0.035), ((0, -0.180, 0.345), 0.045, 0.025)])
    ball.tube("Luz", (0, -0.176, 0.345), (0, -0.188, 0.345), 0.018, 0.015, 8)
    start, tip = Vector((0, -0.05, 0.42)), Vector((0, -0.27, 0.78))
    at = lambda t: start + (tip - start) * t
    ball.tube("Metal", at(0.02), at(0.40), 0.072, 0.056, 8)
    ball.tube("Oscuro", at(0.38), at(0.95), 0.036, 0.032, 8)
    ball.tube("Equipo", at(0.52), at(0.60), 0.044, 0.044, 8)
    ball.tube("Cuerpo", at(0.84), at(1), 0.048, 0.052, 8)
    ball.tube("Luz", at(0.99), at(1.02), 0.032, 0.028, 8)
    for s in (-1, 1):
        ball.tube("Metal", (0.13 * s, 0, 0.36), (0.195 * s, 0, 0.36), 0.060, 0.048, 8)
    ball = ball.build(col)
    anchor("Ancla_Arma", col, ball, tip)
    return root
