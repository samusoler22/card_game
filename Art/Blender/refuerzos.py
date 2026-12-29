"""Segunda tanda de tropas y minas. Misma regla que tropas.py: una silueta por función, frente a -Y."""
from math import cos, sin, tau
from piezas_base import *


def spin(i, n, turn=0.0):
    """Dirección y tangente de la parte i de n alrededor del eje vertical."""
    a = tau * (i + turn) / n
    return Vector((cos(a), sin(a), 0)), (-sin(a), cos(a), 0)


def build_wasp():
    """Avispa: dron mínimo con cuatro alas finas y aguijón."""
    col, root = fresh("avispa")
    body = Part("Fuselaje", root, (0, 0, 0.48))
    body.loft("Cuerpo", [((0, -0.17, 0.485), 0.028, 0.026), ((0, -0.09, 0.500), 0.050, 0.046), ((0, -0.02, 0.500), 0.030, 0.030)], cut=0.5)
    for i, (y, r) in enumerate(((0.05, 0.050), (0.12, 0.046), (0.185, 0.034))):
        body.tube("Equipo" if i % 2 == 0 else "Oscuro", (0, y - 0.035, 0.492 - i * 0.014), (0, y + 0.030, 0.480 - i * 0.018), r, r * 0.86, 8)
    body.tube("Plasma", (0, 0.205, 0.442), (0, 0.300, 0.395), 0.016, 0.003, 6)
    for s in (-1, 1):
        body.loft("Luz", [((0.030 * s, -0.150, 0.505), 0.014, 0.014), ((0.044 * s, -0.112, 0.512), 0.012, 0.014)])
        body.tube("Metal", (0.015 * s, -0.16, 0.520), (0.045 * s, -0.24, 0.560), 0.005, 0.003, 5)
        body.tube("Oscuro", (0.030 * s, -0.06, 0.460), (0.075 * s, -0.10, 0.385), 0.009, 0.004, 5)
    body.tube("Metal", (0, -0.05, 0.53), (0, -0.05, 0.56), 0.022, 0.016, 8)
    body = body.build(col, 0.003)
    for tag, y, z, turn in (("D", -0.05, 0.572, 0.10), ("I", -0.05, 0.588, 0.35)):
        wing = Part("Helice_" + tag, body, (0, y, z))
        c = Vector((0, y, z))
        for i in range(2):
            out, across = spin(i, 2, turn)
            across = Vector(across)
            wing.plate("Equipo", [c + out * 0.01 - across * 0.01, c + out * 0.16 - across * 0.035, c + out * 0.27, c + out * 0.16 + across * 0.025, c + out * 0.01 + across * 0.01], 0.006, axis=(0, 0, 1))
        wing.build(col, 0)
    return root


def legs(col, body, spots, r=0.030, paint="Cuerpo"):
    """Patas que trotan. Cada una: nombre, apoyo en el cuerpo y pie."""
    for tag, hip, foot in spots:
        hip, foot = Vector(hip), Vector(foot)
        knee = (hip + foot) / 2 + Vector((0.035 if hip.x > 0 else -0.035, 0.050, 0.030))
        leg = Part("Pata_" + tag, body, hip)
        leg.tube("Metal", hip - Vector((0.03, 0, 0)), hip + Vector((0.03, 0, 0)), r * 1.25, sides=8)
        leg.loft(paint, [(hip, r, r * 1.35), (knee, r * 0.85, r * 1.10)])
        leg.loft("Oscuro", [(knee, r * 0.65, r * 0.75), (foot + Vector((0, 0.01, 0.03)), r * 0.45, r * 0.55)])
        leg.loft("Metal", [(foot + Vector((0, 0.02, 0.022)), r * 0.9, r * 0.75), (foot + Vector((0, -0.07, 0.010)), r * 0.6, 0.010)])
        leg.build(col, 0.004)


def build_mastiff():
    """Mastín: perro de presa, pecho enorme y mandíbula de prensa."""
    col, root = fresh("mastin")
    body = Part("Lomo", root, (0, 0, 0.30))
    body.loft("Oscuro", [((0, -0.20, 0.32), 0.090, 0.085), ((0, 0.05, 0.30), 0.070, 0.060), ((0, 0.23, 0.30), 0.055, 0.050)])
    body.loft("Cuerpo", [((0, -0.27, 0.330), 0.095, 0.080), ((0, -0.15, 0.375), 0.150, 0.095), ((0, 0.00, 0.350), 0.090, 0.060)])
    body.loft("Cuerpo", [((0, 0.08, 0.335), 0.075, 0.050), ((0, 0.18, 0.335), 0.095, 0.060), ((0, 0.27, 0.320), 0.040, 0.030)])
    for i in range(4):
        y = -0.20 + i * 0.12
        body.plate("Equipo", [(0, y - 0.03, 0.44 - i * 0.020), (0, y + 0.05, 0.53 - i * 0.026), (0, y + 0.05, 0.42 - i * 0.020)], 0.028)
    body.loft("Metal", [((0, 0.27, 0.33), 0.018, 0.018), ((0, 0.38, 0.42), 0.010, 0.010)])
    body = body.build(col, 0.004)
    head = Part("Cabeza", body, (0, -0.27, 0.36))
    head.loft("Cuerpo", [((0, -0.27, 0.375), 0.070, 0.062), ((0, -0.36, 0.385), 0.088, 0.060), ((0, -0.47, 0.365), 0.062, 0.034)])
    # Prensa: mandíbula de metal más ancha que la cabeza.
    head.loft("Metal", [((0, -0.30, 0.300), 0.080, 0.030), ((0, -0.42, 0.285), 0.092, 0.028), ((0, -0.52, 0.290), 0.070, 0.022)])
    for s in (-1, 1):
        for y in (-0.42, -0.47, -0.51):
            head.tube("Chatarra", (0.062 * s, y, 0.300), (0.062 * s, y, 0.345), 0.012, 0.002, 5)
        head.loft("Luz", [((0.052 * s, -0.430, 0.402), 0.012, 0.008), ((0.080 * s, -0.375, 0.412), 0.012, 0.008)])
        head.plate("Equipo", [(0.055 * s, -0.33, 0.43), (0.090 * s, -0.27, 0.50), (0.080 * s, -0.25, 0.41)], 0.020)
    head.build(col, 0.004)
    legs(col, body, [("AD", (-0.135, -0.17, 0.31), (-0.150, -0.18, 0)), ("AI", (0.135, -0.17, 0.31), (0.150, -0.18, 0)),
                     ("TD", (-0.090, 0.18, 0.29), (-0.105, 0.20, 0)), ("TI", (0.090, 0.18, 0.29), (0.105, 0.20, 0))], 0.036)
    return root


def build_hawk():
    """Halcón: tirador de dos patas, con un cañón más largo que él y alas plegadas."""
    col, root = fresh("halcon")
    body = Part("Cuerpo_halcon", root, (0, 0, 0.42))
    body.loft("Oscuro", [((0, 0.02, 0.36), 0.050, 0.050), ((0, 0.02, 0.44), 0.075, 0.080), ((0, 0.02, 0.54), 0.050, 0.060)])
    body.loft("Cuerpo", [((0, -0.055, 0.40), 0.045, 0.024), ((0, -0.075, 0.47), 0.070, 0.030), ((0, -0.045, 0.56), 0.045, 0.028)])
    for s in (-1, 1):
        body.plate("Cuerpo", [(0.080 * s, -0.04, 0.55), (0.100 * s, 0.10, 0.57), (0.120 * s, 0.30, 0.40), (0.115 * s, 0.24, 0.32), (0.095 * s, 0.02, 0.40)], 0.026)
        body.plate("Equipo", [(0.100 * s, 0.08, 0.53), (0.128 * s, 0.33, 0.36), (0.122 * s, 0.25, 0.32), (0.100 * s, 0.05, 0.45)], 0.030, 0.75)
    body = body.build(col, 0.004)
    head = Part("Cabeza", body, (0, -0.02, 0.57))
    head.loft("Cuerpo", [((0, 0.05, 0.610), 0.034, 0.030), ((0, -0.03, 0.625), 0.050, 0.044), ((0, -0.10, 0.605), 0.026, 0.024)])
    head.plate("Chatarra", [(0, -0.09, 0.625), (0, -0.165, 0.585), (0, -0.095, 0.585)], 0.026)
    for s in (-1, 1):
        head.loft("Luz", [((0.038 * s, -0.075, 0.632), 0.009, 0.010), ((0.052 * s, -0.030, 0.638), 0.009, 0.010)])
    head.plate("Equipo", [(0, -0.02, 0.665), (0, 0.14, 0.705), (0, 0.06, 0.630)], 0.018)
    head.build(col, 0.004)
    gun = Part("Canon", body, (0, 0, 0.36))
    gun.loft("Metal", [((0, 0.13, 0.335), 0.030, 0.036), ((0, -0.03, 0.335), 0.036, 0.040), ((0, -0.15, 0.335), 0.026, 0.028)])
    gun.tube("Oscuro", (0, -0.14, 0.335), (0, -0.56, 0.335), 0.016, 0.013, 8)
    gun.tube("Equipo", (0, -0.25, 0.335), (0, -0.31, 0.335), 0.022, 0.022, 8)
    gun.tube("Cuerpo", (0, -0.52, 0.335), (0, -0.58, 0.335), 0.024, 0.024, 6)
    gun.tube("Luz", (0, -0.578, 0.335), (0, -0.590, 0.335), 0.012, 0.010, 6)
    gun = gun.build(col, 0.004)
    anchor("Ancla_Arma", col, gun, (0, -0.36, 0.335))
    legs(col, body, [("AD", (-0.070, 0.03, 0.38), (-0.110, 0.00, 0)), ("AI", (0.070, 0.03, 0.38), (0.110, 0.00, 0))], 0.026)
    return root


def build_colossus():
    """Coloso: torre blindada sobre cuatro patas gruesas, casi del tamaño de un principal."""
    col, root = fresh("coloso")
    body = Part("Casco_coloso", root, (0, 0, 0.46))
    body.loft("Oscuro", [((0, 0, 0.36), 0.17, 0.19), ((0, 0, 0.48), 0.23, 0.25), ((0, 0, 0.60), 0.17, 0.19)])
    body.loft("Cuerpo", [((0, -0.20, 0.40), 0.13, 0.05), ((0, -0.27, 0.49), 0.18, 0.06), ((0, -0.21, 0.61), 0.14, 0.05)])
    body.loft("Cuerpo", [((0, 0.20, 0.42), 0.13, 0.05), ((0, 0.25, 0.50), 0.16, 0.05), ((0, 0.19, 0.60), 0.12, 0.05)])
    for s in (-1, 1):
        body.loft("Cuerpo", [((0.21 * s, 0, 0.40), 0.05, 0.15), ((0.265 * s, 0, 0.50), 0.05, 0.18), ((0.19 * s, 0, 0.61), 0.05, 0.13)])
        body.loft("Equipo", [((0.318 * s, -0.09, 0.50), 0.008, 0.040), ((0.318 * s, 0.09, 0.50), 0.008, 0.040)])
        body.tube("Metal", (0.09 * s, 0.24, 0.54), (0.10 * s, 0.30, 0.78), 0.036, 0.032, 8)
        body.tube("Luz", (0.10 * s, 0.299, 0.775), (0.1005 * s, 0.301, 0.790), 0.022, 0.018, 8)
    body.loft("Luz", [((-0.075, -0.333, 0.515), 0.010, 0.016), ((0.075, -0.333, 0.515), 0.010, 0.016)], side=(0, 1, 0))
    body = body.build(col)
    tower = Part("Cabeza", body, (0, 0, 0.60))
    tower.tube("Metal", (0, 0, 0.58), (0, 0, 0.65), 0.13, 0.12, 10)
    tower.loft("Cuerpo", [((0, 0.13, 0.70), 0.10, 0.050), ((0, 0.00, 0.72), 0.15, 0.075), ((0, -0.13, 0.70), 0.11, 0.050)])
    tower.loft("Equipo", [((0, 0.06, 0.795), 0.05, 0.010), ((0, -0.06, 0.795), 0.05, 0.010)])
    for s in (-1, 1):
        tower.tube("Metal", (0.065 * s, -0.12, 0.70), (0.065 * s, -0.24, 0.70), 0.042, 0.036, 8)
        tower.tube("Oscuro", (0.065 * s, -0.22, 0.70), (0.065 * s, -0.40, 0.70), 0.026, 0.026, 8)
        tower.tube("Cuerpo", (0.065 * s, -0.37, 0.70), (0.065 * s, -0.43, 0.70), 0.034, 0.034, 8)
    tower = tower.build(col)
    anchor("Ancla_Arma", col, tower, (0, -0.20, 0.70))
    legs(col, body, [("AD", (-0.23, -0.19, 0.42), (-0.30, -0.25, 0)), ("AI", (0.23, -0.19, 0.42), (0.30, -0.25, 0)),
                     ("TD", (-0.23, 0.19, 0.42), (-0.30, 0.22, 0)), ("TI", (0.23, 0.19, 0.42), (0.30, 0.22, 0))], 0.062)
    return root


def build_squire():
    """Escudero: guardián bajo que lleva dos escudos más grandes que él."""
    col, root = fresh("escudero")
    body = Part("Tronco", root, (0, 0, 0.24))
    body.tube("Oscuro", (0, 0, 0.13), (0, 0, 0.22), 0.080, 0.100, 8)
    body.tube("Cuerpo", (0, 0, 0.22), (0, 0, 0.40), 0.110, 0.085, 8)
    body.tube("Equipo", (0, 0, 0.29), (0, 0, 0.32), 0.110, 0.106, 8)
    body = body.build(col)
    head = Part("Cabeza", body, (0, 0, 0.41))
    head.tube("Cuerpo", (0, 0, 0.41), (0, 0, 0.50), 0.075, 0.050, 8)
    head.loft("Luz", [((-0.035, -0.070, 0.450), 0.008, 0.008), ((0.035, -0.070, 0.450), 0.008, 0.008)], side=(0, 1, 0))
    head.plate("Equipo", [(0, -0.04, 0.50), (0, 0.02, 0.60), (0, 0.10, 0.57), (0, 0.05, 0.49)], 0.022)
    head.build(col, 0.004)
    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        arm = Part("Brazo_" + tag, body, p(0.10, 0, 0.33))
        arm.tube("Metal", p(0.09, 0, 0.33), p(0.19, -0.06, 0.31), 0.028, 0.024, 8)
        arm.loft("Metal", [(p(0.215, -0.09, 0.07), 0.030, 0.060), (p(0.225, -0.10, 0.30), 0.034, 0.140), (p(0.205, -0.08, 0.54), 0.028, 0.090)])
        arm.loft("Cuerpo", [(p(0.240, -0.10, 0.10), 0.024, 0.045), (p(0.252, -0.11, 0.30), 0.026, 0.112), (p(0.230, -0.09, 0.50), 0.022, 0.070)])
        arm.loft("Luz", [(p(0.276, -0.11, 0.22), 0.006, 0.012), (p(0.276, -0.11, 0.38), 0.006, 0.012)])
        arm.loft("Equipo", [(p(0.274, -0.19, 0.30), 0.008, 0.016), (p(0.274, -0.03, 0.30), 0.008, 0.016)])
        arm.build(col)
        for y, side in ((-0.08, "A"), (0.10, "T")):
            wheel = Part(f"Rueda_{side}{tag}", body, p(0.075, y, 0.075))
            wheel.tube("Oscuro", p(0.045, y, 0.075), p(0.105, y, 0.075), 0.075, sides=10)
            wheel.tube("Metal", p(0.102, y, 0.075), p(0.114, y, 0.075), 0.042, 0.034, 5)
            wheel.build(col)
    return root


def build_dome():
    """Domo: proyector de escudo, una cúpula de gajos sobre un plato."""
    col, root = fresh("domo")
    base = Part("Base", root)
    base.tube("Oscuro", (0, 0, 0), (0, 0, 0.06), 0.27, 0.24, 12)
    base.tube("Cuerpo", (0, 0, 0.06), (0, 0, 0.13), 0.22, 0.17, 12)
    base.ring("Luz", (0, 0, 0.072), 0.240, 0.016, 0.007, 24)
    base.tube("Metal", (0, 0, 0.13), (0, 0, 0.24), 0.060, 0.045, 8)
    base.tube("Plasma", (0, 0, 0.24), (0, 0, 0.32), 0.060, 0.070, 6)
    base.tube("Plasma", (0, 0, 0.32), (0, 0, 0.40), 0.070, 0.010, 6)
    base = base.build(col)
    shell = Part("Aro_domo", base, (0, 0, 0.13))
    for i in range(6):
        out, side = spin(i, 6)
        up = Vector((0, 0, 1))
        shell.loft("Cuerpo", [(out * 0.215 + up * 0.15, 0.034, 0.014), (out * 0.225 + up * 0.28, 0.046, 0.016), (out * 0.150 + up * 0.43, 0.034, 0.014), (out * 0.050 + up * 0.505, 0.014, 0.012)], side=side)
        shell.loft("Equipo", [(out * 0.236 + up * 0.22, 0.016, 0.008), (out * 0.232 + up * 0.32, 0.016, 0.008)], side=side)
    shell.ring("Metal", (0, 0, 0.29), 0.222, 0.016, 0.012, 24)
    shell.tube("Luz", (0, 0, 0.495), (0, 0, 0.535), 0.034, 0.020, 8)
    shell.build(col)
    return root


def build_detonator():
    """Detonador: bomba con ruedas, púas y mecha encendida."""
    col, root = fresh("detonador")
    body = Part("Bomba", root, (0, 0, 0.23))
    rings = [(0.075, 0.075), (0.125, 0.145), (0.20, 0.178), (0.27, 0.178), (0.345, 0.145), (0.395, 0.075)]
    for i, ((z1, r1), (z2, r2)) in enumerate(zip(rings, rings[1:])):
        body.tube("LuzRival" if i == 2 else "Oscuro", (0, 0, z1), (0, 0, z2), r1 if i != 2 else 0.170, r2 if i != 2 else 0.170, 12)
    body.ring("Metal", (0, 0, 0.192), 0.190, 0.030, 0.014, 16)
    body.ring("Metal", (0, 0, 0.278), 0.190, 0.030, 0.014, 16)
    for i in range(8):
        out, _ = spin(i, 8, 0.5)
        body.tube("Metal", out * 0.165 + Vector((0, 0, 0.235)), out * 0.250 + Vector((0, 0, 0.235)), 0.022, 0.003, 6)
    body.tube("Metal", (0, 0, 0.385), (0, 0, 0.440), 0.052, 0.040, 8)
    body.tube("Chatarra", (0, 0, 0.435), (0.030, 0.020, 0.500), 0.010, 0.008, 6)
    body.tube("LuzRival", (0.028, 0.018, 0.495), (0.042, 0.028, 0.535), 0.020, 0.004, 6)
    for s in (-1, 1):
        body.loft("Luz", [((0.030 * s, -0.142, 0.325), 0.012, 0.012), ((0.075 * s, -0.128, 0.345), 0.012, 0.012)])
    body = body.build(col, 0.004)
    for s, tag in ((-1, "D"), (1, "I")):
        for y, side in ((-0.11, "A"), (0.11, "T")):
            wheel = Part(f"Rueda_{side}{tag}", body, (0.135 * s, y, 0.065))
            wheel.tube("Equipo", (0.105 * s, y, 0.065), (0.160 * s, y, 0.065), 0.065, sides=8)
            wheel.tube("Metal", (0.156 * s, y, 0.065), (0.170 * s, y, 0.065), 0.034, 0.028, 5)
            wheel.build(col, 0.004)
    return root


def build_tesla():
    """Tesla: bobina de anillos con una esfera de plasma arriba."""
    col, root = fresh("tesla")
    base = Part("Base", root)
    base.tube("Oscuro", (0, 0, 0), (0, 0, 0.07), 0.22, 0.18, 8)
    base.tube("Cuerpo", (0, 0, 0.07), (0, 0, 0.16), 0.15, 0.10, 8)
    base.tube("Metal", (0, 0, 0.16), (0, 0, 0.58), 0.050, 0.034, 8)
    for i in range(5):
        z, r = 0.20 + i * 0.075, 0.135 - i * 0.017
        base.ring("Chatarra" if i % 2 == 0 else "Equipo", (0, 0, z), r, r - 0.030, 0.014, 16)
    for i in range(3):
        out, side = spin(i, 3, 0.25)
        base.loft("Cuerpo", [(out * 0.13 + Vector((0, 0, 0.09)), 0.034, 0.030), (out * 0.29 + Vector((0, 0, 0.016)), 0.026, 0.014)], side=side)
        # Garras que sostienen la esfera.
        base.loft("Metal", [(out * 0.035 + Vector((0, 0, 0.55)), 0.012, 0.010), (out * 0.110 + Vector((0, 0, 0.62)), 0.012, 0.010), (out * 0.095 + Vector((0, 0, 0.72)), 0.008, 0.006)], side=side)
    rings = [(0.585, 0.030), (0.615, 0.066), (0.655, 0.078), (0.695, 0.066), (0.725, 0.030)]
    for (z1, r1), (z2, r2) in zip(rings, rings[1:]):
        base.tube("Plasma", (0, 0, z1), (0, 0, z2), r1, r2, 10)
    base = base.build(col, 0.004)
    halo = Part("Aro_tesla", base, (0, 0, 0.655))
    halo.ring("Luz", (0, 0, 0.655), 0.165, 0.012, 0.006, 24)
    for i in range(3):
        out, side = spin(i, 3)
        halo.loft("Metal", [(out * 0.150 + Vector((0, 0, 0.655)), 0.014, 0.014), (out * 0.195 + Vector((0, 0, 0.655)), 0.008, 0.008)], side=side)
    halo.build(col, 0.004)
    anchor("Ancla_Arma", col, base, (0, 0, 0.655))
    return root


def build_raider():
    """Saqueador: buggy bajo con torreta y botín atado atrás."""
    col, root = fresh("saqueador")
    body = Part("Chasis", root, (0, 0, 0.15))
    body.loft("Oscuro", [((0, -0.27, 0.13), 0.090, 0.030), ((0, 0.00, 0.15), 0.120, 0.045), ((0, 0.24, 0.15), 0.110, 0.045)])
    body.loft("Cuerpo", [((0, -0.32, 0.135), 0.060, 0.022), ((0, -0.16, 0.190), 0.110, 0.045), ((0, -0.02, 0.250), 0.095, 0.050), ((0, 0.06, 0.225), 0.105, 0.050)])
    body.loft("Oscuro", [((0, -0.115, 0.248), 0.080, 0.020), ((0, -0.045, 0.292), 0.070, 0.018)])
    # Jaula y paragolpes con dientes.
    for s in (-1, 1):
        body.tube("Metal", (0.105 * s, -0.10, 0.20), (0.085 * s, 0.02, 0.35), 0.012, 0.012, 6)
        body.tube("Metal", (0.085 * s, 0.02, 0.35), (0.110 * s, 0.23, 0.20), 0.012, 0.012, 6)
        body.loft("Luz", [((0.050 * s, -0.300, 0.165), 0.014, 0.010), ((0.080 * s, -0.270, 0.180), 0.014, 0.010)])
    body.tube("Metal", (-0.085, 0.02, 0.35), (0.085, 0.02, 0.35), 0.012, 0.012, 6)
    for x in (-0.075, -0.025, 0.025, 0.075):
        body.tube("Metal", (x, -0.315, 0.105), (x * 1.15, -0.395, 0.085), 0.018, 0.003, 5)
    body.loft("Equipo", [((0, 0.13, 0.225), 0.100, 0.045), ((0, 0.25, 0.235), 0.090, 0.050)], cut=0.2)
    for x, y, z, r in ((-0.045, 0.16, 0.295, 0.044), (0.045, 0.20, 0.300, 0.046), (0, 0.24, 0.310, 0.036)):
        body.tube("Chatarra", (x - r * 0.6, y, z - 0.015), (x + r * 0.6, y + r * 0.4, z + 0.020), r, r * 0.8, 6)
    body = body.build(col, 0.004)
    gun = Part("Canon", body, (0, 0.02, 0.38))
    gun.tube("Metal", (0, 0.02, 0.345), (0, 0.02, 0.385), 0.034, 0.030, 8)
    gun.loft("Metal", [((0, 0.09, 0.405), 0.026, 0.026), ((0, -0.05, 0.405), 0.032, 0.030)])
    for s in (-1, 1):
        gun.tube("Oscuro", (0.016 * s, -0.04, 0.405), (0.016 * s, -0.20, 0.405), 0.011, 0.011, 6)
        gun.tube("Luz", (0.016 * s, -0.196, 0.405), (0.016 * s, -0.206, 0.405), 0.008, 0.008, 6)
    gun = gun.build(col, 0.004)
    anchor("Ancla_Arma", col, gun, (0, 0, 0.405))
    for s, side in ((-1, "D"), (1, "I")):
        for y, tag, r in ((-0.19, "A", 0.085), (0.19, "T", 0.105)):
            wheel = Part(f"Rueda_{tag}{side}", body, (0.165 * s, y, r))
            wheel.tube("Oscuro", (0.125 * s, y, r), (0.215 * s, y, r), r, sides=10)
            wheel.tube("Chatarra", (0.210 * s, y, r), (0.226 * s, y, r), r * 0.55, r * 0.42, 6)
            wheel.build(col, 0.004)
    return root


def build_generator():
    """Generador: reactor vertical con núcleo de luz entre dos platos."""
    col, root = fresh("generador")
    base = Part("Base", root)
    base.loft("Oscuro", [((0, 0, 0), 0.23, 0.23), ((0, 0, 0.07), 0.21, 0.21)], cut=0.5)
    base.loft("Cuerpo", [((0, 0, 0.07), 0.18, 0.18), ((0, 0, 0.16), 0.14, 0.14)], cut=0.5)
    base.tube("Luz", (0, 0, 0.16), (0, 0, 0.44), 0.075, 0.075, 8)
    base.loft("Cuerpo", [((0, 0, 0.44), 0.13, 0.13), ((0, 0, 0.51), 0.15, 0.15), ((0, 0, 0.55), 0.10, 0.10)], cut=0.5)
    base.tube("Metal", (0, 0, 0.55), (0, 0, 0.60), 0.050, 0.040, 8)
    for i in range(4):
        out, side = spin(i, 4, 0.5)
        up = Vector((0, 0, 1))
        base.loft("Metal", [(out * 0.155 + up * 0.13, 0.024, 0.018), (out * 0.170 + up * 0.30, 0.020, 0.016), (out * 0.150 + up * 0.47, 0.024, 0.018)], side=side)
        base.loft("Equipo", [(out * 0.190 + up * 0.25, 0.010, 0.006), (out * 0.190 + up * 0.36, 0.010, 0.006)], side=side)
    # Cables al piso.
    for s in (-1, 1):
        base.tube("Chatarra", (0.13 * s, -0.10, 0.10), (0.24 * s, -0.20, 0.018), 0.016, 0.016, 6)
        base.tube("Metal", (0.225 * s, -0.185, 0.018), (0.285 * s, -0.240, 0.018), 0.026, 0.022, 6)
    base = base.build(col, 0.004)
    halo = Part("Aro_generador", base, (0, 0, 0.30))
    halo.ring("Equipo", (0, 0, 0.30), 0.128, 0.020, 0.012, 16)
    for i in range(3):
        out, side = spin(i, 3)
        halo.loft("Metal", [(out * 0.105 + Vector((0, 0, 0.30)), 0.022, 0.026), (out * 0.140 + Vector((0, 0, 0.30)), 0.016, 0.018)], side=side)
    halo.build(col, 0.004)
    return root


def build_heavy_mine():
    """Mina Pesada: tambor ancho con cuatro cargas."""
    col, root = fresh("mina_pesada")
    mine = Part("Mina_pesada", root)
    mine.tube("Oscuro", (0, 0, 0), (0, 0, 0.07), 0.27, 0.24, 8)
    mine.tube("Blindaje", (0, 0, 0.07), (0, 0, 0.14), 0.20, 0.15, 8)
    mine.tube("Metal", (0, 0, 0.14), (0, 0, 0.18), 0.09, 0.07, 8)
    mine.tube("Luz", (0, 0, 0.175), (0, 0, 0.205), 0.050, 0.035, 8)
    mine.ring("Luz", (0, 0, 0.078), 0.235, 0.018, 0.008, 16)
    for i in range(4):
        out, side = spin(i, 4, 0.5)
        mine.tube("Equipo", out * 0.21 + Vector((0, 0, 0.05)), out * 0.21 + Vector((0, 0, 0.17)), 0.045, 0.038, 8)
        mine.loft("Metal", [(out * 0.25 + Vector((0, 0, 0.035)), 0.030, 0.026), (out * 0.36 + Vector((0, 0, 0.012)), 0.018, 0.010)], side=side)
    mine.build(col)
    return root


def build_snare():
    """Cepo: mandíbula abierta con dientes hacia adentro."""
    col, root = fresh("cepo")
    trap = Part("Cepo", root)
    trap.tube("Oscuro", (0, 0, 0), (0, 0, 0.035), 0.16, 0.14, 10)
    trap.tube("Luz", (0, 0, 0.035), (0, 0, 0.055), 0.070, 0.055, 8)
    trap.ring("Metal", (0, 0, 0.045), 0.285, 0.030, 0.022, 20)
    for i in range(12):
        out, side = spin(i, 12, 0.5)
        trap.loft("Metal", [(out * 0.270 + Vector((0, 0, 0.055)), 0.024, 0.014), (out * 0.225 + Vector((0, 0, 0.165)), 0.004, 0.004)], side=side)
    for s in (-1, 1):
        trap.loft("Equipo", [((0.20 * s, 0, 0.022), 0.030, 0.016), ((0.35 * s, 0, 0.022), 0.034, 0.018)], side=(0, 1, 0))
        trap.tube("Metal", (0.32 * s, -0.045, 0.045), (0.32 * s, 0.045, 0.045), 0.030, 0.030, 8)
    trap.build(col, 0.004)
    return root


BUILDERS = [build_wasp, build_mastiff, build_hawk, build_colossus, build_squire, build_dome, build_detonator, build_tesla, build_raider, build_generator, build_heavy_mine, build_snare]
