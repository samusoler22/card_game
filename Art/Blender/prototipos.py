"""Los diez principales de la segunda tanda. Las partes Forma1_* y Forma2_* se muestran según el modo del turno;
Ala_*, Cola, Turbina y Pata_* las mueve Unity."""
from math import cos, sin, tau
from piezas_base import *
from robots import mirror, stock

SIDES = ((-1, "D"), (1, "I"))


def legs(col, hips, x, z, b=1.0, lean=0.06, claw=False):
    """Piernas de dos segmentos con sus anclajes. b es el grosor; lean, cuánto adelanta la rodilla."""
    kz = z * 0.55
    for s, tag in SIDES:
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(x, 0, z))
        thigh.tube("Metal", p(x - 0.045 * b, 0, z), p(x + 0.055 * b, 0, z), 0.048 * b)
        thigh.loft("Oscuro", [(p(x + 0.01, 0, z), 0.032 * b, 0.040 * b), (p(x + 0.045, -lean, kz), 0.026 * b, 0.032 * b)])
        thigh.loft("Cuerpo", [(p(x + 0.02, -0.02, z + 0.03), 0.038 * b, 0.052 * b), (p(x + 0.045, -lean * 0.8, (z + kz) / 2), 0.044 * b, 0.052 * b), (p(x + 0.050, -lean - 0.02, kz + 0.02), 0.026 * b, 0.026 * b)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(x + 0.045, -lean, kz))
        shin.tube("Metal", p(x + 0.005, -lean, kz), p(x + 0.090, -lean, kz), 0.036 * b)
        shin.loft("Oscuro", [(p(x + 0.045, -lean, kz), 0.024 * b, 0.030 * b), (p(x + 0.055, 0.04, 0.10), 0.018 * b, 0.022 * b)])
        shin.loft("Cuerpo", [(p(x + 0.048, -lean - 0.045 * b, kz + 0.02), 0.028 * b, 0.022 * b), (p(x + 0.052, -lean, kz * 0.68), 0.044 * b, 0.046 * b), (p(x + 0.056, 0.03, 0.12), 0.024 * b, 0.026 * b)])
        shin.loft("Equipo", [(p(x + 0.049, -lean - 0.062 * b, kz - 0.01), 0.014 * b, 0.008), (p(x + 0.052, -lean - 0.045 * b, kz * 0.70), 0.018 * b, 0.008)])
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(x + 0.055, 0.04, 0.09))
        foot.tube("Metal", p(x + 0.020, 0.04, 0.09), p(x + 0.090, 0.04, 0.09), 0.028 * b)
        if claw:
            for dx in (-0.055, 0, 0.055):
                foot.loft("Metal", [(p(x + 0.055 + dx * 0.3, 0.03, 0.075), 0.018, 0.024), (p(x + 0.055 + dx, -0.10, 0.026), 0.014, 0.018), (p(x + 0.055 + dx * 1.2, -0.17, 0.008), 0.005, 0.006)])
            foot.loft("Metal", [(p(x + 0.055, 0.05, 0.07), 0.016, 0.020), (p(x + 0.055, 0.16, 0.012), 0.008, 0.010)])
        else:
            foot.loft("Cuerpo", [(p(x + 0.055, 0.10, 0.045), 0.036 * b, 0.034), (p(x + 0.056, -0.04, 0.045), 0.044 * b, 0.040), (p(x + 0.058, -0.16, 0.018), 0.032 * b, 0.016)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(x + 0.053, 0.03, kz * 0.62 + 0.03), (0.95 * b, 0.95, 0.85))


def arms(col, torso, x, z, b=1.0, drop=0.22, guns=True, size=0.98):
    """Brazos con antebrazo al frente. Devuelve brazos y antebrazos para agregarles cosas."""
    made = {}
    for s, tag in SIDES:
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(x, 0, z))
        arm.tube("Metal", p(x - 0.055 * b, 0, z), p(x + 0.045 * b, 0, z), 0.046 * b)
        arm.loft("Cuerpo", [(p(x + 0.045 * b, 0, z - 0.085 * b), 0.032 * b, 0.050 * b), (p(x + 0.055 * b, 0, z), 0.046 * b, 0.072 * b), (p(x + 0.035 * b, 0, z + 0.065 * b), 0.030 * b, 0.050 * b)])
        arm.loft("Oscuro", [(p(x + 0.045 * b, 0, z - 0.04), 0.026 * b, 0.030 * b), (p(x + 0.055 * b, 0.03, z - drop), 0.022 * b, 0.026 * b)])
        arm = arm.build(col)
        ex = x + 0.055 * b
        fore = Part("Antebrazo_" + tag, arm, p(ex, 0.03, z - drop))
        fore.tube("Metal", p(ex - 0.038 * b, 0.03, z - drop), p(ex + 0.038 * b, 0.03, z - drop), 0.034 * b)
        fore.loft("Cuerpo", [(p(ex, 0.075, z - drop + 0.012), 0.022 * b, 0.026 * b), (p(ex, -0.03, z - drop), 0.036 * b, 0.040 * b), (p(ex, -0.15, z - drop - 0.020), 0.030 * b, 0.034 * b)])
        fore.loft("Oscuro", [(p(ex, -0.14, z - drop - 0.018), 0.026 * b, 0.028 * b), (p(ex, -0.21, z - drop - 0.030), 0.024 * b, 0.024 * b)])
        fore = fore.build(col)
        made[tag] = (arm, fore, p, ex, z - drop)
        if s < 0 and guns:
            stock(col, fore, p(ex, -0.06, z - drop + 0.045 * b))
            anchor("Ancla_Arma", col, fore, p(ex, -0.12, z - drop - 0.010), (size, size, size))
    return made


def pelvis(col, root, z, b=1.0):
    hips = Part("Cadera", root, (0, 0, z))
    hips.loft("Oscuro", [((0, 0, z - 0.07), 0.055 * b, 0.050 * b), ((0, 0, z), 0.100 * b, 0.075 * b), ((0, 0, z + 0.07), 0.070 * b, 0.060 * b)])
    hips.loft("Cuerpo", [((0, -0.060 * b, z + 0.05), 0.055 * b, 0.020), ((0, -0.078 * b, z - 0.03), 0.042 * b, 0.022), ((0, -0.050 * b, z - 0.11), 0.018 * b, 0.012)])
    return hips.build(col)


def build_janus():
    """Jano: máscara doble. En defensa cierra escudos; en ataque saca cuchillas y cuernos."""
    col, root = fresh("jano")
    hips = pelvis(col, root, 0.54, 1.1)
    legs(col, hips, 0.12, 0.54, 1.15)
    torso = Part("Torso", hips, (0, 0, 0.61))
    torso.loft("Oscuro", [((0, 0, 0.58), 0.065, 0.060), ((0, 0, 0.70), 0.120, 0.085), ((0, 0, 0.90), 0.170, 0.105), ((0, 0, 0.97), 0.110, 0.080)])
    # Medio pecho claro y medio del bando: dos caras hasta en la coraza.
    torso.loft("Cuerpo", [((-0.055, -0.085, 0.66), 0.040, 0.030), ((-0.080, -0.118, 0.80), 0.075, 0.036), ((-0.080, -0.090, 0.94), 0.070, 0.036)])
    torso.loft("Equipo", [((0.055, -0.085, 0.66), 0.040, 0.030), ((0.080, -0.118, 0.80), 0.075, 0.036), ((0.080, -0.090, 0.94), 0.070, 0.036)])
    torso.loft("Luz", [((0, -0.140, 0.70), 0.007, 0.010), ((0, -0.160, 0.80), 0.007, 0.010), ((0, -0.130, 0.92), 0.007, 0.010)])
    torso = torso.build(col)
    head = Part("Cabeza", torso, (0, 0, 0.98))
    head.tube("Metal", (0, 0, 0.95), (0, 0, 1.02), 0.036)
    head.loft("Oscuro", [((0, 0.070, 1.085), 0.052, 0.058), ((0, -0.070, 1.085), 0.052, 0.058)])
    for y, mat in ((-0.088, "Cuerpo"), (0.088, "Equipo")):
        head.plate(mat, [(-0.060, y, 1.135), (0, y * 1.12, 1.165), (0.060, y, 1.135), (0.050, y, 1.055), (0, y * 1.30, 1.005), (-0.050, y, 1.055)], 0.030, 0.8, axis=(0, 1, 0))
        head.loft("Luz", [((-0.034, y * 1.24, 1.098), 0.013, 0.006), ((-0.012, y * 1.30, 1.090), 0.011, 0.005)], side=(0, 0, 1))
        head.loft("Luz", [((0.034, y * 1.24, 1.098), 0.013, 0.006), ((0.012, y * 1.30, 1.090), 0.011, 0.005)], side=(0, 0, 1))
    head = head.build(col)
    made = arms(col, torso, 0.200, 0.88, 1.1)
    for s, tag in SIDES:
        arm, fore, p, ex, ez = made[tag]
        shield = Part("Forma1_Escudo_" + tag, fore, p(ex + 0.050, -0.06, ez))
        shield.plate("Cuerpo", [p(ex + 0.030, -0.30, ez + 0.10), p(ex + 0.055, -0.22, ez + 0.25), p(ex + 0.075, 0.08, ez + 0.25), p(ex + 0.080, 0.13, ez), p(ex + 0.060, 0.02, ez - 0.27), p(ex + 0.035, -0.20, ez - 0.20)], 0.045, 0.86, axis=(s, -0.25, 0))
        shield.plate("Equipo", [p(ex + 0.052, -0.21, ez + 0.07), p(ex + 0.080, -0.14, ez + 0.17), p(ex + 0.092, 0.04, ez + 0.17), p(ex + 0.090, 0.05, ez - 0.02), p(ex + 0.062, -0.10, ez - 0.14)], 0.040, 0.9, axis=(s, -0.25, 0))
        shield.build(col)
        blade = Part("Forma2_Hoja_" + tag, fore, p(ex + 0.040, 0.02, ez))
        blade.loft("Metal", [(p(ex + 0.045, 0.07, ez), 0.014, 0.034), (p(ex + 0.050, -0.10, ez), 0.014, 0.036)])
        blade.plate("Cuerpo", [p(ex + 0.050, -0.06, ez + 0.040), p(ex + 0.055, -0.36, ez + 0.050), p(ex + 0.045, -0.56, ez - 0.045), p(ex + 0.055, -0.32, ez - 0.045), p(ex + 0.050, -0.06, ez - 0.040)], 0.022, 0.75)
        blade.plate("Luz", [p(ex + 0.052, -0.10, ez - 0.036), p(ex + 0.055, -0.32, ez - 0.040), p(ex + 0.045, -0.555, ez - 0.047), p(ex + 0.054, -0.32, ez - 0.058), p(ex + 0.052, -0.10, ez - 0.054)], 0.012, 0.9)
        blade.build(col)
        horn = Part("Forma2_Cuerno_" + tag, head, p(0.045, 0, 1.13))
        horn.tube("Metal", p(0.040, 0, 1.12), p(0.095, 0.01, 1.19), 0.020, 0.017, 7)
        horn.tube("Equipo", p(0.092, 0.01, 1.187), p(0.100, -0.03, 1.33), 0.017, 0.003, 7)
        horn.build(col)
        guard = Part("Forma1_Hombro_" + tag, arm, p(0.250, 0, 0.90))
        guard.loft("Cuerpo", [(p(0.285, 0, 0.84), 0.030, 0.095), (p(0.300, 0, 0.93), 0.040, 0.110), (p(0.250, 0, 1.03), 0.035, 0.080)])
        guard.build(col)
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.78), (0.95, 1.08, 1.0))
    return root


def build_goshawk():
    """Azor: ave de caza. En vuelo abre las alas; posado, despliega un cañón largo sobre el lomo."""
    col, root = fresh("azor")
    hips = pelvis(col, root, 0.52, 0.85)
    legs(col, hips, 0.095, 0.52, 0.85, -0.05, claw=True)
    torso = Part("Torso", hips, (0, 0, 0.58))
    torso.loft("Oscuro", [((0, 0.03, 0.56), 0.055, 0.060), ((0, 0.01, 0.72), 0.105, 0.095), ((0, -0.04, 0.90), 0.115, 0.095), ((0, -0.05, 0.98), 0.070, 0.060)])
    torso.loft("Cuerpo", [((0, -0.055, 0.60), 0.045, 0.030), ((0, -0.115, 0.76), 0.095, 0.045), ((0, -0.135, 0.92), 0.085, 0.040)])
    torso.plate("Equipo", [(0, -0.09, 0.62), (0, -0.195, 0.78), (0, -0.185, 0.90), (0, -0.10, 0.96)], 0.030, 0.7)
    for s in (-1, 1):
        p = mirror(s)
        torso.tube("Metal", p(0.060, 0.07, 0.86), p(0.065, 0.20, 0.80), 0.042, 0.036, 8)
        torso.tube("Luz", p(0.065, 0.195, 0.802), p(0.065, 0.208, 0.797), 0.026, 0.024, 8)
    torso = torso.build(col)
    tail = Part("Cola", torso, (0, 0.09, 0.64))
    for a in (-0.5, 0, 0.5):
        tail.plate("Cuerpo", [(a * 0.05, 0.07, 0.66), (a * 0.14 - 0.03, 0.24, 0.60), (a * 0.20, 0.36, 0.54), (a * 0.14 + 0.03, 0.24, 0.60)], 0.018, 0.8, axis=(0, 0.35, 1))
    tail.build(col)
    head = Part("Cabeza", torso, (0, -0.05, 0.99))
    head.tube("Metal", (0, -0.05, 0.96), (0, -0.07, 1.03), 0.032)
    head.loft("Cuerpo", [((0, 0.080, 1.090), 0.026, 0.024), ((0, -0.030, 1.095), 0.056, 0.050), ((0, -0.115, 1.075), 0.044, 0.038)])
    head.loft("Metal", [((0, -0.105, 1.070), 0.030, 0.026), ((0, -0.175, 1.050), 0.018, 0.018), ((0, -0.200, 1.010), 0.005, 0.008)])
    for s in (-1, 1):
        head.loft("Luz", [((0.040 * s, -0.110, 1.092), 0.006, 0.009), ((0.053 * s, -0.060, 1.103), 0.006, 0.009)], side=(0, 0, 1))
    head.plate("Equipo", [(0, -0.05, 1.138), (0, 0.04, 1.150), (0, 0.17, 1.165), (0, 0.08, 1.105)], 0.020)
    head.build(col)
    arms(col, torso, 0.155, 0.80, 0.80, 0.18)
    for s, tag in SIDES:
        p = mirror(s)
        # Una sola ala por lado que se pliega contra la espalda; las plumas largas solo están en vuelo.
        wing = Part("Ala_" + tag, torso, p(0.09, 0.08, 0.93))
        wing.tube("Metal", p(0.07, 0.07, 0.92), p(0.16, 0.10, 0.97), 0.030, 0.026, 8)
        wing.loft("Cuerpo", [(p(0.12, 0.09, 0.95), 0.030, 0.022), (p(0.25, 0.10, 1.02), 0.034, 0.024), (p(0.34, 0.12, 1.00), 0.022, 0.018)], side=(0, 1, 0))
        wing = wing.build(col)
        for name, n in (("Forma1_Plumas_", 5), ("Forma2_Plumas_", 3)):
            feathers = Part(name + tag, wing, p(0.20, 0.10, 0.98))
            for i in range(n):
                t = i / (n - 1)
                if n == 5:
                    a, b = p(0.14 + 0.20 * t, 0.10, 0.99), p(0.24 + 0.40 * t, 0.30 + 0.08 * (1 - t), 0.84 + 0.16 * t)
                else:
                    a, b = p(0.15 + 0.10 * t, 0.12, 0.98), p(0.16 + 0.10 * t, 0.20, 0.58 + 0.06 * t)
                a, b = Vector(a), Vector(b)
                wide = Vector(p(0.052, -0.026, 0.020)) if n == 5 else Vector((0.034, 0, 0))
                feathers.plate("Cuerpo" if i % 2 == 0 else "Equipo", [a - wide * 0.6, a + (b - a) * 0.6 - wide, b, a + (b - a) * 0.6 + wide, a + wide * 0.6], 0.016, 0.85, axis=(0, 0.2, 1) if n == 5 else (0, 1, 0.2))
            feathers.build(col)
    rifle = Part("Forma2_Rifle", torso, (0.0, 0.06, 1.00))
    rifle.loft("Metal", [((0.115, 0.22, 1.12), 0.034, 0.040), ((0.115, -0.05, 1.12), 0.038, 0.044), ((0.115, -0.16, 1.12), 0.026, 0.030)])
    rifle.tube("Oscuro", (0.115, -0.15, 1.12), (0.115, -0.66, 1.12), 0.017, 0.014)
    rifle.tube("Metal", (0.115, -0.60, 1.12), (0.115, -0.68, 1.12), 0.026, 0.026, 8)
    rifle.tube("Luz", (0.115, -0.670, 1.12), (0.115, -0.688, 1.12), 0.016, 0.014, 8)
    rifle.tube("Equipo", (0.115, 0.03, 1.185), (0.115, -0.12, 1.185), 0.022, 0.026, 8)
    rifle.tube("Metal", (0.075, 0.08, 0.98), (0.110, 0.05, 1.10), 0.022)
    rifle.build(col)
    anchor("Ancla_Armadura", col, torso, (0, -0.03, 0.79), (0.72, 0.95, 0.95))
    sockets(col, torso, ((0, -0.180, 0.79), (0.72, 0.95, 0.95), (0, 0, 0)))
    return root


def build_submarine():
    """Náutilo: casco de submarino con torreta, periscopio, hélice y dos brazos cortos de tubo."""
    col, root = fresh("nautilo")
    hull = Part("Torso", root, (0, 0, 0.58))
    hull.loft("Cuerpo", [((0, -0.40, 0.55), 0.050, 0.045), ((0, -0.33, 0.56), 0.125, 0.115), ((0, -0.12, 0.58), 0.185, 0.175), ((0, 0.12, 0.58), 0.180, 0.170), ((0, 0.32, 0.60), 0.100, 0.095), ((0, 0.42, 0.61), 0.045, 0.045)], cut=0.75)
    hull.loft("Oscuro", [((0, -0.36, 0.470), 0.060, 0.030), ((0, -0.12, 0.425), 0.120, 0.045), ((0, 0.14, 0.430), 0.115, 0.045), ((0, 0.32, 0.510), 0.050, 0.030)])
    for y in (-0.21, 0.02, 0.22):
        w = 0.197 if y < 0.1 else 0.166
        hull.loft("Metal", [((0, y - 0.014, 0.58), w, w * 0.94), ((0, y + 0.014, 0.58), w, w * 0.94)], cut=0.75)
    for s in (-1, 1):
        hull.tube("Metal", (0.060 * s, -0.345, 0.600), (0.066 * s, -0.385, 0.605), 0.046, 0.044)
        hull.tube("Luz", (0.066 * s, -0.375, 0.604), (0.067 * s, -0.392, 0.606), 0.032, 0.026)
        hull.loft("Equipo", [((0.186 * s, -0.17, 0.60), 0.006, 0.020), ((0.190 * s, 0.17, 0.60), 0.006, 0.020)], side=(0, 0, 1))
        hull.plate("Equipo", [(0.05 * s, 0.30, 0.61), (0.24 * s, 0.40, 0.62), (0.24 * s, 0.47, 0.62), (0.03 * s, 0.42, 0.61)], 0.020, 0.85, axis=(0, 0, 1))
    hull.plate("Equipo", [(0, 0.29, 0.66), (0, 0.41, 0.85), (0, 0.48, 0.85), (0, 0.42, 0.62)], 0.020, 0.85)
    hull.loft("Cuerpo", [((0, 0.02, 0.72), 0.085, 0.140), ((0, 0.03, 0.86), 0.066, 0.110), ((0, 0.04, 0.90), 0.050, 0.090)], side=(1, 0, 0))
    hull.loft("Luz", [((0, -0.112, 0.80), 0.040, 0.007), ((0, -0.105, 0.825), 0.036, 0.007)])
    hull = hull.build(col)
    scope = Part("Cabeza", hull, (0, 0.05, 0.90))
    scope.tube("Metal", (0, 0.05, 0.88), (0, 0.05, 1.12), 0.020, 0.017)
    scope.loft("Oscuro", [((0, 0.09, 1.13), 0.028, 0.026), ((0, -0.03, 1.13), 0.032, 0.030)])
    scope.tube("Luz", (0, -0.025, 1.13), (0, -0.042, 1.13), 0.021, 0.019, 8)
    scope.tube("Metal", (0.045, 0.10, 0.88), (0.045, 0.10, 1.04), 0.008, 0.005, 6)
    scope.build(col)
    screw = Part("Turbina", hull, (0, 0.45, 0.61))
    screw.tube("Metal", (0, 0.40, 0.61), (0, 0.50, 0.61), 0.030, 0.014, 8)
    for i in range(4):
        a = tau * i / 4
        u, v = Vector((cos(a), 0, sin(a))), Vector((-sin(a), 0, cos(a)))
        c = Vector((0, 0.455, 0.61))
        screw.plate("Metal", [c + u * 0.02, c + u * 0.08 + v * 0.045, c + u * 0.125 + v * 0.02, c + u * 0.11 - v * 0.025], 0.012, 0.85, axis=(0, 1, 0))
    screw.build(col)
    for s, tag in SIDES:
        p = mirror(s)
        arm = Part("Brazo_" + tag, hull, p(0.19, -0.05, 0.52))
        arm.tube("Metal", p(0.15, -0.05, 0.53), p(0.235, -0.05, 0.50), 0.045)
        arm.loft("Cuerpo", [(p(0.25, 0.09, 0.49), 0.035, 0.038), (p(0.255, -0.05, 0.49), 0.052, 0.054), (p(0.25, -0.20, 0.485), 0.040, 0.042)])
        arm.tube("Oscuro", p(0.25, -0.19, 0.485), p(0.25, -0.27, 0.482), 0.034, 0.034, 8)
        arm = arm.build(col)
        if s < 0:
            stock(col, arm, p(0.255, -0.10, 0.550))
            anchor("Ancla_Arma", col, arm, p(0.255, -0.15, 0.500), (1.0, 1.0, 1.0))
        # Tanques de lastre que hacen de patines.
        skid = Part("Pie_" + tag, hull, p(0.13, 0.02, 0.40))
        skid.tube("Oscuro", p(0.09, 0.02, 0.45), p(0.16, 0.0, 0.205), 0.026)
        skid = skid.build(col)
        # El patín se guarda cuando hay unas piernas puestas.
        shoe = Part("Pierna_serie_" + tag, skid, p(0.155, 0.02, 0.24))
        shoe.loft("Cuerpo", [(p(0.155, -0.22, 0.24), 0.022, 0.018), (p(0.160, -0.12, 0.235), 0.044, 0.042), (p(0.160, 0.15, 0.235), 0.044, 0.042), (p(0.155, 0.25, 0.245), 0.022, 0.020)], cut=0.6)
        shoe.loft("Equipo", [(p(0.160, -0.08, 0.279), 0.018, 0.006), (p(0.160, 0.12, 0.279), 0.018, 0.006)])
        shoe.build(col)
        anchor("Ancla_Pierna_" + tag, col, skid, p(0.160, 0.0, 0.250), (0.95, 0.95, 0.90))
    anchor("Ancla_Armadura", col, hull, (0, -0.03, 0.62), (0.98, 1.55, 0.85))
    # El peto va sobre la proa, las hombreras abrazan el casco y la espalda queda en la cubierta de popa.
    sockets(col, hull, ((0, -0.235, 0.705), (0.90, 0.85, 0.85), (-66, 0, 0)), ((0.150, 0.0, 0.690), (0.90, 1.25, 0.90), (0, 18, 0)), ((0, 0.235, 0.700), (0.72, 0.72, 0.72), (78, 0, 0)))
    return root


def build_reaper():
    """Parca: capucha, costillas encendidas, manto que no toca el piso y una guadaña."""
    col, root = fresh("parca")
    torso = Part("Torso", root, (0, 0, 0.66))
    torso.loft("Oscuro", [((0, 0.01, 0.60), 0.050, 0.045), ((0, 0.01, 0.74), 0.060, 0.050), ((0, 0.01, 0.94), 0.115, 0.075), ((0, 0.01, 1.01), 0.080, 0.060)])
    torso.loft("Metal", [((0, 0.055, 0.60), 0.018, 0.024), ((0, 0.070, 0.98), 0.022, 0.026)])
    for i in range(4):
        z, w = 0.72 + i * 0.065, 0.075 + i * 0.013
        for s in (-1, 1):
            torso.tube("Cuerpo", (w * s, 0.03, z + 0.018), (w * 0.82 * s, -0.075, z), 0.013, 0.012, 6)
            torso.tube("Cuerpo", (w * 0.82 * s, -0.073, z), (0.018 * s, -0.105, z - 0.012), 0.012, 0.008, 6)
    torso.loft("Luz", [((0, -0.055, 0.76), 0.022, 0.018), ((0, -0.070, 0.86), 0.034, 0.024), ((0, -0.055, 0.94), 0.022, 0.018)])
    torso.loft("Cuerpo", [((0, 0.02, 1.00), 0.145, 0.085), ((0, 0.03, 1.05), 0.085, 0.066)])
    torso = torso.build(col)
    cloak = Part("Cola", torso, (0, 0.03, 0.66))
    n = 9
    for i in range(n):
        a = tau * (0.08 + 0.84 * i / (n - 1)) - tau / 4
        out, side = Vector((cos(a), sin(a) * 0.80, 0)), Vector((-sin(a), cos(a), 0))
        low = 0.12 + 0.075 * (i % 2)
        top, mid, end = Vector((0, 0.03, 0.72)) + out * 0.075, Vector((0, 0.03, 0.42)) + out * 0.155, Vector((0, 0.05, low)) + out * 0.215
        cloak.plate("Equipo" if i == n // 2 else "Oscuro" if i % 2 else "Cuerpo", [top - side * 0.030, mid - side * 0.068, end - side * 0.022, end + side * 0.022 + Vector((0, 0, 0.05)), mid + side * 0.068, top + side * 0.030], 0.020, 0.9, axis=out)
    cloak = cloak.build(col)
    head = Part("Cabeza", torso, (0, 0, 1.05))
    head.loft("Oscuro", [((0, -0.020, 1.045), 0.045, 0.045), ((0, -0.030, 1.13), 0.055, 0.055), ((0, -0.010, 1.19), 0.040, 0.040)])
    for s in (-1, 1):
        head.plate("Cuerpo", [(0.012 * s, -0.115, 1.235), (0.078 * s, -0.105, 1.150), (0.074 * s, -0.080, 1.040), (0.092 * s, 0.050, 1.030), (0.070 * s, 0.090, 1.170), (0.010 * s, 0.040, 1.270)], 0.026, 0.92, axis=(s, 0.1, 0.35))
        head.loft("Luz", [((0.016 * s, -0.086, 1.118), 0.009, 0.006), ((0.040 * s, -0.080, 1.132), 0.010, 0.006)], side=(0, 0, 1))
    head.plate("Cuerpo", [(0, -0.120, 1.245), (0, 0.03, 1.285), (0, 0.17, 1.205), (0, 0.10, 1.080), (0, 0.06, 1.210)], 0.050, 0.6)
    head.build(col)
    made = arms(col, torso, 0.170, 0.95, 0.82, 0.21)
    arm, fore, p, ex, ez = made["I"]
    scythe = Part("Guadana", fore, p(ex, -0.18, ez))
    x = ex + 0.012
    scythe.tube("Metal", (x - 0.02, -0.10, 0.16), (x + 0.06, -0.21, 1.36), 0.014, 0.014, 7)
    scythe.tube("Equipo", (x + 0.022, -0.158, 0.78), (x + 0.029, -0.167, 0.88), 0.020, 0.020, 7)
    scythe.loft("Oscuro", [((x + 0.02, -0.21, 1.355), 0.018, 0.032), ((x + 0.13, -0.21, 1.36), 0.018, 0.030)], side=(0, 1, 0))
    # La hoja se abre hacia afuera, para no tapar la capucha.
    scythe.plate("Cuerpo", [(x + 0.03, -0.21, 1.395), (x + 0.20, -0.215, 1.425), (x + 0.36, -0.22, 1.34), (x + 0.47, -0.225, 1.13), (x + 0.34, -0.22, 1.255), (x + 0.20, -0.215, 1.325), (x + 0.03, -0.21, 1.335)], 0.022, 0.88, axis=(0, 1, 0))
    scythe.plate("Luz", [(x + 0.06, -0.21, 1.334), (x + 0.20, -0.215, 1.324), (x + 0.34, -0.22, 1.254), (x + 0.475, -0.225, 1.115), (x + 0.33, -0.22, 1.232), (x + 0.20, -0.215, 1.300), (x + 0.06, -0.21, 1.312)], 0.012, 0.96, axis=(0, 1, 0))
    scythe.build(col)
    for s, tag in SIDES:
        anchor("Ancla_Pierna_" + tag, col, cloak, (0.085 * s, 0.02, 0.20), (0.78, 0.85, 0.78))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.85), (0.72, 0.85, 0.95))
    return root


def build_fish():
    """Piraña: casi toda mandíbula. Nada en el aire con la cola y las aletas."""
    col, root = fresh("pirana")
    body = Part("Torso", root, (0, 0, 0.62))
    body.loft("Cuerpo", [((0, -0.28, 0.72), 0.080, 0.075), ((0, -0.14, 0.71), 0.125, 0.165), ((0, 0.04, 0.67), 0.120, 0.200), ((0, 0.20, 0.63), 0.075, 0.130), ((0, 0.31, 0.62), 0.040, 0.060)], cut=0.7)
    body.loft("Oscuro", [((0, -0.10, 0.50), 0.090, 0.060), ((0, 0.06, 0.47), 0.080, 0.050), ((0, 0.20, 0.52), 0.045, 0.040)])
    for i, y in enumerate((-0.06, 0.05, 0.15)):
        for s in (-1, 1):
            body.plate("Metal", [(0.128 * s, y - 0.045, 0.76), (0.130 * s, y + 0.02, 0.78), (0.122 * s, y + 0.055, 0.67), (0.126 * s, y + 0.01, 0.56), (0.126 * s, y - 0.03, 0.60)], 0.014, 0.8)
    for s in (-1, 1):
        body.tube("Metal", (0.095 * s, -0.215, 0.765), (0.125 * s, -0.225, 0.772), 0.044, 0.040, 8)
        body.tube("Luz", (0.118 * s, -0.223, 0.770), (0.135 * s, -0.228, 0.774), 0.027, 0.022, 8)
    # Mandíbula superior con dientes.
    body.loft("Oscuro", [((0, -0.22, 0.655), 0.095, 0.030), ((0, -0.345, 0.670), 0.060, 0.024)])
    for i in range(6):
        t = (i - 2.5) / 2.5
        x, y = 0.082 * t, -0.355 + 0.10 * t * t
        body.tube("Metal", (x, y, 0.665), (x, y - 0.012, 0.590), 0.016, 0.002, 5)
    body.plate("Equipo", [(0, -0.10, 0.85), (0, -0.02, 1.06), (0, 0.06, 1.00), (0, 0.11, 1.04), (0, 0.17, 0.93), (0, 0.23, 0.95), (0, 0.24, 0.73)], 0.022, 0.86)
    body.plate("Equipo", [(0, 0.10, 0.49), (0, 0.20, 0.33), (0, 0.25, 0.37), (0, 0.24, 0.53)], 0.020, 0.86)
    body = body.build(col)
    jaw = Part("Cabeza", body, (0, -0.12, 0.56))
    jaw.loft("Cuerpo", [((0, -0.10, 0.535), 0.085, 0.045), ((0, -0.24, 0.500), 0.092, 0.042), ((0, -0.385, 0.525), 0.055, 0.030)])
    for i in range(7):
        t = (i - 3) / 3
        x, y = 0.080 * t, -0.390 + 0.13 * t * t
        jaw.tube("Metal", (x, y, 0.535), (x, y - 0.010, 0.625), 0.017, 0.002, 5)
    jaw.loft("Equipo", [((0, -0.18, 0.464), 0.040, 0.008), ((0, -0.33, 0.482), 0.030, 0.008)])
    jaw.build(col)
    tail = Part("Cola", body, (0, 0.30, 0.62))
    tail.tube("Metal", (0, 0.28, 0.62), (0, 0.37, 0.62), 0.036, 0.026, 8)
    tail.plate("Cuerpo", [(0, 0.35, 0.655), (0, 0.50, 0.86), (0, 0.56, 0.84), (0, 0.46, 0.62), (0, 0.55, 0.42), (0, 0.49, 0.40), (0, 0.35, 0.585)], 0.024, 0.86)
    tail.loft("Luz", [((0, 0.375, 0.62), 0.016, 0.012), ((0, 0.445, 0.62), 0.016, 0.008)])
    tail.build(col)
    for s, tag in SIDES:
        p = mirror(s)
        fin = Part("Ala_" + tag, body, p(0.12, -0.02, 0.56))
        fin.tube("Metal", p(0.09, -0.02, 0.57), p(0.16, -0.02, 0.55), 0.034, 0.028, 8)
        fin.plate("Equipo", [p(0.13, -0.08, 0.555), p(0.32, 0.03, 0.50), p(0.34, 0.12, 0.49), p(0.24, 0.10, 0.52), p(0.14, 0.06, 0.55)], 0.020, 0.88, axis=(0.3 * s, 0, 1))
        fin.build(col)
        pod = Part("Pie_" + tag, body, p(0.085, 0.02, 0.46))
        pod.tube("Oscuro", p(0.06, 0.02, 0.50), p(0.110, 0.0, 0.315), 0.024)
        pod = pod.build(col)
        shoe = Part("Pierna_serie_" + tag, pod, p(0.110, 0.02, 0.34))
        shoe.loft("Cuerpo", [(p(0.110, -0.10, 0.34), 0.020, 0.018), (p(0.112, 0.00, 0.335), 0.034, 0.034), (p(0.110, 0.13, 0.345), 0.022, 0.022)])
        shoe.tube("Luz", p(0.110, 0.125, 0.345), p(0.110, 0.140, 0.346), 0.016, 0.014, 8)
        shoe.build(col)
        anchor("Ancla_Pierna_" + tag, col, pod, p(0.110, 0.0, 0.345), (0.80, 0.85, 0.80))
    mount = Part("Brazo_D", body, (-0.13, 0.0, 0.70))
    mount.tube("Metal", (-0.10, 0.0, 0.66), (-0.21, 0.0, 0.65), 0.030)
    mount.loft("Oscuro", [((-0.225, 0.06, 0.65), 0.024, 0.028), ((-0.225, -0.10, 0.645), 0.026, 0.030)])
    mount = mount.build(col)
    stock(col, mount, (-0.225, -0.07, 0.675))
    anchor("Ancla_Arma", col, mount, (-0.230, -0.09, 0.650), (0.85, 0.85, 0.85))
    anchor("Ancla_Armadura", col, body, (0, 0.03, 0.70), (0.66, 1.30, 0.85))
    # El peto es una frente blindada y las hombreras, escamas a los lados de la aleta.
    sockets(col, body, ((0, -0.205, 0.835), (0.66, 0.70, 0.62), (-62, 0, 0)), ((0.110, 0.05, 0.800), (0.68, 0.95, 0.72), (0, 28, 0)), ((0, 0.150, 0.790), (0.58, 0.58, 0.58), (72, 0, 0)))
    return root


def build_phoenix():
    """Brasa: ave de fuego erguida. Alas y cresta de placas encendidas."""
    col, root = fresh("brasa")
    hips = pelvis(col, root, 0.56, 0.85)
    legs(col, hips, 0.090, 0.56, 0.85, 0.07, claw=True)
    torso = Part("Torso", hips, (0, 0, 0.63))
    torso.loft("Oscuro", [((0, 0, 0.60), 0.050, 0.050), ((0, 0, 0.74), 0.080, 0.070), ((0, 0, 0.92), 0.125, 0.085), ((0, 0, 0.99), 0.080, 0.060)])
    for s in (-1, 1):
        p = mirror(s)
        torso.plate("Cuerpo", [p(0.010, -0.085, 0.68), p(0.075, -0.080, 0.78), p(0.115, -0.070, 0.93), p(0.060, -0.075, 1.00), p(0.030, -0.110, 0.88)], 0.040, 0.8, axis=(0.3 * s, 1, 0))
    # Corazón de brasa: es lo que lo hace volver.
    torso.tube("Metal", (0, -0.070, 0.86), (0, -0.100, 0.86), 0.050, 0.046, 8)
    torso.tube("Chatarra", (0, -0.092, 0.86), (0, -0.112, 0.86), 0.032, 0.022, 8)
    torso = torso.build(col)
    head = Part("Cabeza", torso, (0, 0, 1.00))
    head.tube("Metal", (0, 0, 0.97), (0, -0.01, 1.05), 0.030)
    head.loft("Cuerpo", [((0, 0.070, 1.110), 0.024, 0.024), ((0, -0.010, 1.110), 0.050, 0.046), ((0, -0.085, 1.095), 0.036, 0.032)])
    head.loft("Metal", [((0, -0.080, 1.092), 0.024, 0.022), ((0, -0.170, 1.065), 0.005, 0.006)])
    for s in (-1, 1):
        head.loft("Luz", [((0.034 * s, -0.085, 1.108), 0.006, 0.008), ((0.047 * s, -0.040, 1.118), 0.006, 0.008)], side=(0, 0, 1))
    for i, (y, z) in enumerate(((0.05, 1.33), (0.14, 1.28), (0.20, 1.20))):
        head.plate("Chatarra" if i % 2 == 0 else "Equipo", [(0, -0.03 + i * 0.035, 1.145), (0, y - 0.035, z - 0.06), (0, y + 0.02, z), (0, y + 0.015, z - 0.09), (0, 0.03 + i * 0.030, 1.130)], 0.018, 0.8)
    head.build(col)
    arms(col, torso, 0.165, 0.90, 0.80, 0.20)
    for s, tag in SIDES:
        p = mirror(s)
        wing = Part("Ala_" + tag, torso, p(0.07, 0.09, 0.93))
        wing.tube("Metal", p(0.05, 0.07, 0.92), p(0.15, 0.13, 1.02), 0.028, 0.024, 8)
        wing.loft("Cuerpo", [(p(0.12, 0.12, 0.99), 0.026, 0.024), (p(0.25, 0.15, 1.16), 0.030, 0.024), (p(0.36, 0.17, 1.24), 0.016, 0.016)], side=(0, 1, 0))
        for i in range(6):
            t = i / 5
            a = Vector(p(0.13 + 0.22 * t, 0.135 + 0.03 * t, 1.00 + 0.22 * t))
            b = Vector(p(0.19 + 0.34 * t, 0.24 - 0.02 * t, 0.62 + 0.42 * t))
            along = (b - a)
            wide = Vector(p(0.034, 0, -0.012))
            wing.plate("Chatarra" if i % 2 else "Equipo", [a - wide * 0.7, a + along * 0.55 - wide, b, a + along * 0.55 + wide, a + wide * 0.7], 0.016, 0.85, axis=(0, 1, 0.25))
        wing.build(col)
    tail = Part("Cola", hips, (0, 0.07, 0.56))
    for a, mat in ((-1, "Equipo"), (0, "Chatarra"), (1, "Equipo")):
        tail.plate(mat, [(a * 0.02 - 0.018, 0.06, 0.58), (a * 0.08 - 0.030, 0.22, 0.42), (a * 0.14, 0.36, 0.20 + abs(a) * 0.05), (a * 0.08 + 0.030, 0.22, 0.42), (a * 0.02 + 0.018, 0.06, 0.58)], 0.016, 0.88, axis=(0, 1, 0.6))
    tail.build(col)
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.82), (0.74, 0.88, 0.95))
    return root


def build_lion():
    """Nemea: león de caza en cuatro patas, con melena de placas, colmillos y el arma sobre el lomo."""
    col, root = fresh("nemea")
    body = Part("Torso", root, (0, 0, 0.56))
    body.loft("Oscuro", [((0, -0.30, 0.62), 0.085, 0.085), ((0, -0.10, 0.60), 0.105, 0.105), ((0, 0.12, 0.57), 0.080, 0.080), ((0, 0.30, 0.58), 0.090, 0.085)])
    body.loft("Cuerpo", [((0, -0.30, 0.69), 0.080, 0.050), ((0, -0.12, 0.70), 0.110, 0.050), ((0, 0.02, 0.665), 0.080, 0.040)])
    body.loft("Cuerpo", [((0, 0.10, 0.645), 0.075, 0.036), ((0, 0.25, 0.660), 0.095, 0.045), ((0, 0.36, 0.620), 0.050, 0.035)])
    body.loft("Equipo", [((0, -0.20, 0.752), 0.022, 0.008), ((0, 0.02, 0.708), 0.018, 0.008)])
    for s in (-1, 1):
        body.plate("Cuerpo", [(0.108 * s, -0.24, 0.62), (0.112 * s, -0.05, 0.62), (0.090 * s, 0.05, 0.56), (0.096 * s, -0.12, 0.50), (0.096 * s, -0.24, 0.52)], 0.022, 0.85)
        body.tube("Metal", (0.050 * s, 0.09, 0.700), (0.056 * s, 0.24, 0.745), 0.026, 0.030, 8)
        body.tube("Luz", (0.056 * s, 0.235, 0.744), (0.0565 * s, 0.250, 0.749), 0.020, 0.018, 8)
    body = body.build(col)
    head = Part("Cabeza", body, (0, -0.30, 0.70))
    head.tube("Metal", (0, -0.27, 0.66), (0, -0.37, 0.78), 0.060, 0.050)
    head.loft("Cuerpo", [((0, -0.330, 0.830), 0.066, 0.056), ((0, -0.430, 0.835), 0.060, 0.050), ((0, -0.545, 0.800), 0.036, 0.030)])
    head.loft("Oscuro", [((0, -0.40, 0.765), 0.044, 0.022), ((0, -0.535, 0.752), 0.030, 0.016)])
    head.loft("Metal", [((0, -0.545, 0.822), 0.018, 0.012), ((0, -0.562, 0.810), 0.014, 0.012)])
    for s in (-1, 1):
        head.loft("Luz", [((0.026 * s, -0.488, 0.852), 0.007, 0.008), ((0.052 * s, -0.440, 0.866), 0.007, 0.008)], side=(0, 0, 1))
        head.tube("Metal", (0.026 * s, -0.525, 0.785), (0.026 * s, -0.530, 0.722), 0.010, 0.002, 5)
        head.plate("Cuerpo", [(0.040 * s, -0.36, 0.880), (0.070 * s, -0.34, 0.945), (0.082 * s, -0.32, 0.870)], 0.020, 0.8, axis=(0, 1, 0))
    # Melena: dos coronas de placas inclinadas hacia atrás; la de atrás, más grande.
    for row, (y, inner, outer, n) in enumerate(((-0.350, 0.070, 0.205, 11), (-0.290, 0.085, 0.265, 10))):
        c = Vector((0, y, 0.800))
        for i in range(n):
            a = tau * (i - (n - 1) / 2) / (n + 1.6) + tau / 4
            out, side, back = Vector((cos(a), 0, sin(a))), Vector((-sin(a), 0, cos(a))), Vector((0, 1, 0))
            half = (outer - inner) * 0.36
            mid = c + out * (inner + (outer - inner) * 0.45) + back * 0.035
            head.plate("Equipo" if (i + row) % 2 == 0 else "Cuerpo", [c + out * inner - side * half * 0.8, mid - side * half, c + out * outer + back * 0.105, mid + side * half, c + out * inner + side * half * 0.8], 0.024, 0.88, axis=back - out * 0.35)
    head.build(col)
    for s, side in SIDES:
        p = mirror(s)
        for y, tag, rear in ((-0.24, "A", 0), (0.26, "T", 1)):
            leg = Part(f"Pata_{tag}{side}", body, p(0.11, y, 0.58))
            leg.tube("Metal", p(0.075, y, 0.58), p(0.155, y, 0.58), 0.052)
            k = 0.045 if rear else 0.055
            leg.loft("Cuerpo", [(p(0.145, y - 0.01, 0.64), 0.034, 0.066), (p(0.160, y - 0.01 if rear else y + 0.02, 0.52), 0.044, 0.078 if rear else 0.064), (p(0.155, y - 0.06 if rear else y + k, 0.36), 0.026, 0.034)])
            leg.loft("Oscuro", [(p(0.152, y - 0.06 if rear else y + k, 0.38), 0.022, 0.026), (p(0.155, y + 0.07 if rear else y - 0.01, 0.20), 0.018, 0.022), (p(0.158, y + 0.03 if rear else y - 0.02, 0.07), 0.018, 0.020)])
            leg.loft("Cuerpo", [(p(0.157, y + 0.045 if rear else y - 0.015, 0.25), 0.026, 0.028), (p(0.159, y + 0.040 if rear else y - 0.025, 0.10), 0.030, 0.032)])
            for dx in (-0.024, 0.006, 0.036):
                leg.loft("Metal", [(p(0.155 + dx, y - 0.01 + rear * 0.03, 0.040), 0.013, 0.026), (p(0.155 + dx, y - 0.085 + rear * 0.03, 0.026), 0.012, 0.022), (p(0.155 + dx, y - 0.130 + rear * 0.03, 0.006), 0.004, 0.005)])
            leg = leg.build(col)
            anchor("Ancla_Pierna_" + ("T" if rear else "") + side, col, leg, p(0.160, y + (0.055 if rear else 0.0), 0.215), (0.85, 0.80, 0.82))
    tail = Part("Cola", body, (0, 0.34, 0.62))
    tail.tube("Metal", (0, 0.33, 0.62), (0, 0.46, 0.70), 0.020, 0.016, 7)
    tail.tube("Metal", (0, 0.45, 0.695), (0, 0.54, 0.84), 0.016, 0.012, 7)
    tail.loft("Equipo", [((0, 0.53, 0.82), 0.016, 0.016), ((0, 0.565, 0.895), 0.030, 0.030), ((0, 0.575, 0.97), 0.006, 0.006)])
    tail.build(col)
    gun = Part("Brazo_D", body, (0, 0.23, 0.80))
    gun.tube("Metal", (0, 0.22, 0.66), (0, 0.24, 0.90), 0.038)
    gun.loft("Oscuro", [((0, 0.33, 0.905), 0.040, 0.030), ((0, 0.14, 0.905), 0.040, 0.030)])
    gun = gun.build(col)
    stock(col, gun, (0, 0.23, 0.960))
    anchor("Ancla_Arma", col, gun, (0, 0.22, 0.965), (0.80, 0.80, 0.80))
    anchor("Ancla_Armadura", col, body, (0, -0.05, 0.62), (0.74, 1.35, 0.72))
    # El peto cuelga bajo la melena; las hombreras van en las ancas, donde se ven.
    sockets(col, body, ((0, -0.375, 0.590), (0.70, 0.75, 0.72), (12, 0, 0)), ((0.165, 0.255, 0.665), (0.80, 0.95, 0.85), (0, 12, 0)), ((0, 0.060, 0.700), (0.60, 0.60, 0.60), (80, 0, 0)))
    return root


def build_weaver():
    """Tejedora: araña con torso. Seis patas altas, abdomen con hilera y muchos ojos."""
    col, root = fresh("tejedora")
    body = Part("Cadera", root, (0, 0.02, 0.48))
    body.loft("Oscuro", [((0, -0.10, 0.48), 0.080, 0.060), ((0, 0.05, 0.48), 0.105, 0.070), ((0, 0.14, 0.50), 0.060, 0.050)])
    body.loft("Cuerpo", [((0, -0.10, 0.535), 0.070, 0.030), ((0, 0.04, 0.545), 0.090, 0.030)])
    body = body.build(col)
    belly = Part("Cola", body, (0, 0.13, 0.50))
    belly.loft("Cuerpo", [((0, 0.13, 0.51), 0.050, 0.050), ((0, 0.22, 0.56), 0.130, 0.120), ((0, 0.36, 0.60), 0.150, 0.140), ((0, 0.49, 0.59), 0.085, 0.080), ((0, 0.54, 0.575), 0.030, 0.030)], cut=0.75)
    belly.loft("Equipo", [((0, 0.26, 0.705), 0.026, 0.010), ((0, 0.35, 0.745), 0.056, 0.010), ((0, 0.44, 0.712), 0.024, 0.010)])
    belly.tube("Metal", (0, 0.52, 0.575), (0, 0.58, 0.560), 0.030, 0.022, 8)
    belly.tube("Luz", (0, 0.573, 0.562), (0, 0.590, 0.557), 0.015, 0.010, 8)
    belly.build(col)
    for s, side in SIDES:
        p = mirror(s)
        for tag, y0, y1, reach in (("A", -0.08, -0.33, 0.36), ("M", 0.02, 0.03, 0.44), ("T", 0.10, 0.36, 0.36)):
            leg = Part(f"Pata_{tag}{side}", body, p(0.09, y0, 0.50))
            hip, knee, tip = Vector(p(0.09, y0, 0.50)), Vector(p(0.09 + (reach - 0.09) * 0.55, y0 + (y1 - y0) * 0.55, 0.76)), Vector(p(reach, y1, 0.0))
            shin = knee + (tip - knee) * 0.55
            leg.tube("Metal", hip, hip + (knee - hip) * 0.2, 0.034, 0.030, 8)
            leg.tube("Oscuro", hip, knee, 0.020, 0.018, 7)
            leg.tube("Cuerpo", hip + (knee - hip) * 0.25, hip + (knee - hip) * 0.9, 0.028, 0.034, 6)
            leg.tube("Metal", knee + (hip - knee) * 0.06, knee + (tip - knee) * 0.06, 0.030, 0.030, 8)
            leg.tube("Cuerpo", knee, shin, 0.030, 0.022, 6)
            leg.tube("Equipo", shin, shin + (tip - knee) * 0.06, 0.024, 0.022, 6)
            leg.tube("Oscuro", shin, tip, 0.017, 0.003, 6)
            leg = leg.build(col)
            anchor("Ancla_Pierna_" + ("" if tag == "M" else tag) + side, col, leg, knee + (tip - knee) * 0.76, (0.62, 0.62, 0.66))
    torso = Part("Torso", body, (0, -0.06, 0.55))
    torso.loft("Oscuro", [((0, -0.06, 0.53), 0.050, 0.045), ((0, -0.07, 0.68), 0.065, 0.055), ((0, -0.08, 0.86), 0.110, 0.075), ((0, -0.08, 0.92), 0.070, 0.055)])
    torso.loft("Cuerpo", [((0, -0.125, 0.64), 0.036, 0.022), ((0, -0.155, 0.76), 0.080, 0.030), ((0, -0.140, 0.89), 0.085, 0.030)])
    torso.loft("Equipo", [((0, -0.180, 0.72), 0.014, 0.008), ((0, -0.186, 0.77), 0.034, 0.008), ((0, -0.180, 0.82), 0.014, 0.008)])
    torso = torso.build(col)
    head = Part("Cabeza", torso, (0, -0.08, 0.93))
    head.tube("Metal", (0, -0.08, 0.90), (0, -0.09, 0.97), 0.030)
    head.loft("Cuerpo", [((0, 0.000, 1.035), 0.040, 0.034), ((0, -0.090, 1.030), 0.066, 0.052), ((0, -0.165, 1.010), 0.046, 0.036)])
    for s in (-1, 1):
        for x, y, z, r in ((0.024, -0.196, 1.025, 0.013), (0.050, -0.170, 1.044, 0.011), (0.030, -0.170, 1.062, 0.009), (0.060, -0.125, 1.064, 0.009)):
            d = Vector((x * 0.6, -0.02, 0.010)).normalized()
            at = Vector((x, y, z))
            m = lambda v: Vector((v.x * s, v.y, v.z))
            head.tube("Luz", m(at - d * 0.02), m(at + d * 0.010), r, r * 0.7, 6)
        head.tube("Metal", (0.026 * s, -0.175, 0.990), (0.034 * s, -0.205, 0.945), 0.014, 0.011, 6)
        head.tube("Metal", (0.034 * s, -0.203, 0.948), (0.012 * s, -0.215, 0.895), 0.011, 0.002, 6)
    head.build(col)
    arms(col, torso, 0.150, 0.84, 0.75, 0.18, size=0.78)
    anchor("Ancla_Armadura", col, torso, (0, -0.075, 0.76), (0.66, 0.80, 0.85))
    return root


def build_orbit():
    """Órbita: núcleo pesado con dos aros que giran, lunas sueltas y brazos cortos."""
    col, root = fresh("orbita")
    hips = pelvis(col, root, 0.44, 1.15)
    legs(col, hips, 0.125, 0.44, 1.2, 0.05)
    torso = Part("Torso", hips, (0, 0, 0.51))
    c = Vector((0, 0, 0.78))
    from math import pi
    def ball(mat, r, n=6, lo=0.0, hi=1.0, sides=12):
        for i in range(n):
            a, b = pi * (lo + (hi - lo) * i / n), pi * (lo + (hi - lo) * (i + 1) / n)
            torso.tube(mat, c - Vector((0, 0, cos(a) * r)), c - Vector((0, 0, cos(b) * r)), max(0.012, sin(a) * r), max(0.012, sin(b) * r), sides)
    torso.tube("Oscuro", (0, 0, 0.48), (0, 0, 0.60), 0.070, 0.085, 10)
    ball("Oscuro", 0.185)
    ball("Cuerpo", 0.205, 3, 0.10, 0.42)
    ball("Cuerpo", 0.205, 3, 0.60, 0.96)
    torso.tube("Metal", (0, -0.165, 0.78), (0, -0.205, 0.78), 0.085, 0.078, 12)
    torso.tube("Plasma", (0, -0.195, 0.78), (0, -0.215, 0.78), 0.056, 0.030, 12)
    torso = torso.build(col)
    for name, r, z, n in (("Aro_Mayor", 0.36, 0.775, 3), ("Aro_Menor", 0.27, 0.93, 2)):
        ring = Part(name, torso, (0, 0, z))
        ring.ring("Metal", (0, 0, z), r, 0.024, 0.012, 24)
        ring.ring("Luz", (0, 0, z), r + 0.004, 0.008, 0.005, 24)
        for i in range(n):
            a = tau * i / n
            at = Vector((cos(a) * r, sin(a) * r, z))
            s = 0.042 if r > 0.3 else 0.030
            ring.tube("Cuerpo", at - Vector((0, 0, s)), at, s * 0.45, s, 7)
            ring.tube("Equipo", at, at + Vector((0, 0, s)), s, s * 0.45, 7)
        ring.build(col)
    head = Part("Cabeza", torso, (0, 0, 0.97))
    head.tube("Metal", (0, 0, 0.95), (0, 0, 1.02), 0.036)
    head.loft("Cuerpo", [((0, 0.050, 1.060), 0.044, 0.036), ((0, -0.030, 1.065), 0.064, 0.048), ((0, -0.090, 1.055), 0.050, 0.038)])
    head.tube("Oscuro", (0, -0.080, 1.058), (0, -0.112, 1.056), 0.036, 0.034, 10)
    head.tube("Luz", (0, -0.106, 1.056), (0, -0.118, 1.056), 0.022, 0.016, 10)
    for s in (-1, 1):
        head.tube("Metal", (0.050 * s, 0.0, 1.08), (0.105 * s, 0.03, 1.19), 0.011, 0.006, 6)
        head.tube("Luz", (0.103 * s, 0.029, 1.185), (0.110 * s, 0.032, 1.200), 0.014, 0.012, 6)
    head.build(col)
    arms(col, torso, 0.235, 0.74, 1.05, 0.17)
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.74), (1.02, 1.30, 0.95))
    # Todo queda adentro de los aros, pegado a la esfera.
    sockets(col, torso, ((0, -0.205, 0.775), (0.80, 0.70, 0.80), (0, 0, 0)), ((0.178, 0, 0.880), (0.72, 1.0, 0.70), (0, 20, 0)), ((0, 0.185, 0.800), (0.75, 0.75, 0.75), (0, 0, 0)))
    return root


def build_echo():
    """Eco: parlantes gemelos en los hombros, ondas concéntricas en el pecho y auriculares."""
    col, root = fresh("eco")
    hips = pelvis(col, root, 0.54, 0.95)
    legs(col, hips, 0.105, 0.54, 0.95)
    torso = Part("Torso", hips, (0, 0, 0.61))
    torso.loft("Oscuro", [((0, 0, 0.58), 0.060, 0.055), ((0, 0, 0.70), 0.105, 0.080), ((0, 0, 0.90), 0.150, 0.100), ((0, 0, 0.97), 0.095, 0.070)])
    torso.loft("Cuerpo", [((0, -0.070, 0.63), 0.060, 0.028), ((0, -0.100, 0.72), 0.100, 0.032), ((0, -0.095, 0.93), 0.125, 0.034)])
    for r, d, mat in ((0.085, 0.128, "Metal"), (0.062, 0.140, "Luz"), (0.052, 0.146, "Oscuro"), (0.030, 0.154, "Luz")):
        torso.tube(mat, (0, -0.10, 0.83), (0, -d, 0.83), r, r * 0.94, 14)
    torso = torso.build(col)
    head = Part("Cabeza", torso, (0, 0, 0.98))
    head.tube("Metal", (0, 0, 0.95), (0, 0, 1.02), 0.032)
    head.loft("Cuerpo", [((0, 0.060, 1.070), 0.050, 0.048), ((0, -0.030, 1.072), 0.060, 0.056), ((0, -0.085, 1.060), 0.046, 0.044)])
    head.loft("Oscuro", [((0, -0.088, 1.074), 0.044, 0.020), ((0, -0.100, 1.072), 0.040, 0.017)])
    for i, h in enumerate((0.006, 0.014, 0.010, 0.016, 0.007)):
        head.loft("Luz", [(((i - 2) * 0.014, -0.100, 1.073 - h), 0.004, 0.004), (((i - 2) * 0.014, -0.100, 1.073 + h), 0.004, 0.004)])
    for s in (-1, 1):
        head.tube("Metal", (0.052 * s, 0.0, 1.070), (0.082 * s, 0.0, 1.070), 0.044, 0.040, 10)
        head.tube("Equipo", (0.080 * s, 0.0, 1.070), (0.090 * s, 0.0, 1.070), 0.030, 0.026, 10)
        head.loft("Metal", [((0.066 * s, 0.0, 1.105), 0.010, 0.014), ((0.040 * s, 0.0, 1.150), 0.010, 0.014), ((0, 0.0, 1.162), 0.008, 0.014)], side=(0, 0, 1))
    head.build(col)
    arms(col, torso, 0.190, 0.86, 0.92, 0.21)
    for s in (-1, 1):
        # Dos bocinas iguales por lado: cada disparo tiene su réplica.
        tag = "D" if s < 0 else "I"
        horn = Part("Bocina_" + tag, torso, (0.17 * s, 0.05, 1.02))
        horn.tube("Metal", (0.13 * s, 0.04, 0.94), (0.18 * s, 0.06, 1.05), 0.024)
        for z, r in ((1.06, 0.088), (1.235, 0.066)):
            at = Vector((0.205 * s, 0, z))
            horn.tube("Cuerpo", at + Vector((0, 0.13, 0)), at + Vector((0, 0.02, 0)), r * 0.55, r * 0.75, 10)
            horn.tube("Cuerpo", at + Vector((0, 0.02, 0)), at + Vector((0, -0.075, 0)), r * 0.75, r * 1.08, 10)
            horn.tube("Oscuro", at + Vector((0, -0.070, 0)), at + Vector((0, -0.081, 0)), r * 0.94, r * 0.92, 10)
            horn.tube("Equipo", at + Vector((0, -0.078, 0)), at + Vector((0, -0.088, 0)), r * 0.62, r * 0.56, 10)
            horn.tube("Luz", at + Vector((0, -0.086, 0)), at + Vector((0, -0.098, 0)), r * 0.28, r * 0.20, 10)
        horn.build(col)
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.78), (0.86, 1.05, 0.98))
    sockets(col, torso, ((0, -0.172, 0.78), (0.86, 1.05, 0.98), (0, 0, 0)))
    return root


BUILDERS = [build_janus, build_goshawk, build_submarine, build_reaper, build_fish, build_phoenix, build_lion, build_weaver, build_orbit, build_echo]
