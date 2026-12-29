"""Segunda tanda de armas del hangar. Se modelan alrededor del anclaje del antebrazo, con el frente a -Y."""
from math import cos, sin, tau
from piezas_base import *


def build_blades():
    """Cuchillas Gemelas: dos hojas curvas sobre el puño."""
    col, root = fresh("cuchillas_gemelas")
    arm = Part("Cuchillas", root)
    arm.loft("Metal", [((0, 0.13, 0.02), 0.060, 0.050), ((0, 0.0, 0.03), 0.090, 0.070), ((0, -0.12, 0.02), 0.075, 0.055)])
    arm.loft("Equipo", [((0, 0.06, 0.105), 0.030, 0.012), ((0, -0.08, 0.098), 0.030, 0.012)])
    for s in (-1, 1):
        x = 0.070 * s
        arm.loft("Oscuro", [((x, -0.02, 0.02), 0.022, 0.045), ((x, -0.15, 0.02), 0.020, 0.040)])
        arm.plate("Cuerpo", [(x, -0.10, 0.065), (x, -0.32, 0.095), (x, -0.56, 0.030), (x, -0.36, 0.005), (x, -0.10, -0.030)], 0.022)
        arm.plate("Luz", [(x, -0.14, -0.018), (x, -0.36, 0.012), (x, -0.55, 0.030), (x, -0.36, -0.012), (x, -0.14, -0.044)], 0.012)
    arm.build(col, 0.004)
    return root


def build_scatter():
    """Dispersor: escopeta corta de cuatro bocas."""
    col, root = fresh("dispersor")
    gun = Part("Dispersor", root)
    gun.loft("Metal", [((0, 0.15, 0.02), 0.060, 0.060), ((0, 0.02, 0.03), 0.095, 0.090), ((0, -0.12, 0.03), 0.105, 0.095)])
    gun.loft("Equipo", [((0, 0.08, 0.128), 0.034, 0.012), ((0, -0.08, 0.130), 0.034, 0.012)])
    for x, z in ((-0.052, -0.018), (0.052, -0.018), (-0.052, 0.082), (0.052, 0.082)):
        gun.tube("Oscuro", (x, -0.10, z), (x * 1.25, -0.30, z + (z - 0.032) * 0.2), 0.044, 0.050, 8)
        gun.tube("LuzRival", (x * 1.25, -0.296, z + (z - 0.032) * 0.2), (x * 1.26, -0.308, z + (z - 0.032) * 0.2), 0.034, 0.030, 8)
    gun.loft("Cuerpo", [((0, -0.17, 0.032), 0.120, 0.110), ((0, -0.22, 0.032), 0.125, 0.115)])
    for s in (-1, 1):
        for y in (0.07, 0.02, -0.03):
            gun.tube("Chatarra", (0.090 * s, y, 0.03), (0.125 * s, y, 0.03), 0.018, sides=8)
    gun.build(col, 0.004)
    return root


def build_hook():
    """Gancho Magnético: imán en herradura sobre un carretel de cable."""
    col, root = fresh("gancho_magnetico")
    gun = Part("Gancho", root)
    gun.loft("Metal", [((0, 0.15, 0.02), 0.055, 0.050), ((0, 0.0, 0.02), 0.080, 0.065), ((0, -0.15, 0.02), 0.060, 0.050)])
    gun.tube("Chatarra", (-0.075, 0.03, 0.12), (0.075, 0.03, 0.12), 0.070, sides=12)
    for s in (-1, 1):
        gun.tube("Cuerpo", (0.075 * s, 0.03, 0.12), (0.095 * s, 0.03, 0.12), 0.092, 0.086, 10)
        gun.tube("Equipo", (0.093 * s, 0.03, 0.12), (0.104 * s, 0.03, 0.12), 0.040, sides=8)
    gun.tube("Oscuro", (0, -0.13, 0.02), (0, -0.26, 0.02), 0.030, 0.034, 8)
    bow = [(0.0, -0.26), (0.095, -0.29), (0.130, -0.37), (0.110, -0.46)]
    for s in (-1, 1):
        for (x1, y1), (x2, y2) in zip(bow, bow[1:]):
            gun.loft("Equipo", [((x1 * s, y1, 0.02), 0.030, 0.036), ((x2 * s, y2, 0.02), 0.030, 0.036)], side=(0, 0, 1))
        gun.loft("Luz", [((0.110 * s, -0.455, 0.02), 0.034, 0.034), ((0.100 * s, -0.515, 0.02), 0.028, 0.028)], side=(0, 0, 1))
    gun.build(col, 0.004)
    return root


def build_rifle():
    """Rifle Vigía: caño finísimo y largo con mira grande."""
    col, root = fresh("rifle_vigia")
    gun = Part("Rifle", root)
    gun.loft("Cuerpo", [((0, 0.19, 0.01), 0.036, 0.055), ((0, 0.04, 0.03), 0.060, 0.068), ((0, -0.16, 0.03), 0.045, 0.048)])
    gun.tube("Oscuro", (0, -0.14, 0.035), (0, -0.70, 0.035), 0.021, 0.016, 8)
    gun.loft("Metal", [((0, -0.15, -0.004), 0.018, 0.016), ((0, -0.42, 0.004), 0.014, 0.012)])
    gun.tube("Equipo", (0, -0.36, 0.035), (0, -0.41, 0.035), 0.028, 0.028, 8)
    gun.loft("Metal", [((0, -0.65, 0.035), 0.034, 0.024), ((0, -0.73, 0.035), 0.034, 0.024)])
    gun.tube("Oscuro", (0, 0.10, 0.145), (0, -0.10, 0.145), 0.032, 0.040, 10)
    gun.tube("Luz", (0, -0.098, 0.145), (0, -0.108, 0.145), 0.032, 0.028, 10)
    for y in (0.05, -0.05):
        gun.loft("Metal", [((0, y, 0.085), 0.014, 0.014), ((0, y, 0.125), 0.014, 0.014)])
    gun.build(col, 0.004)
    return root


def build_prism():
    """Haz Prisma: cristal largo sostenido por tres garras."""
    col, root = fresh("haz_prisma")
    gun = Part("Prisma", root)
    gun.loft("Metal", [((0, 0.15, 0.03), 0.055, 0.055), ((0, 0.02, 0.03), 0.090, 0.090), ((0, -0.10, 0.03), 0.075, 0.075)])
    gun.tube("Equipo", (0, -0.06, 0.03), (0, -0.10, 0.03), 0.098, 0.092, 6)
    gun.tube("Plasma", (0, -0.10, 0.03), (0, -0.22, 0.03), 0.030, 0.058, 6)
    gun.tube("Plasma", (0, -0.22, 0.03), (0, -0.50, 0.03), 0.058, 0.006, 6)
    for i in range(3):
        a = tau * (i + 0.25) / 3
        d = lambda r, y: (r * cos(a), y, 0.03 + r * sin(a))
        gun.loft("Cuerpo", [(d(0.075, -0.06), 0.024, 0.018), (d(0.118, -0.20), 0.020, 0.016), (d(0.082, -0.36), 0.012, 0.010)], side=(-sin(a), 0, cos(a)))
        gun.loft("Luz", [(d(0.134, -0.17), 0.008, 0.005), (d(0.134, -0.23), 0.008, 0.005)], side=(-sin(a), 0, cos(a)))
    gun.build(col, 0.004)
    return root


def build_leech():
    """Sanguijuela: tres colmillos y un tanque lleno de luz."""
    col, root = fresh("sanguijuela")
    gun = Part("Sanguijuela", root)
    gun.loft("Metal", [((0, 0.14, 0.0), 0.055, 0.045), ((0, 0.0, 0.01), 0.085, 0.065), ((0, -0.16, 0.01), 0.070, 0.055)])
    gun.tube("Plasma", (0, 0.10, 0.125), (0, -0.08, 0.125), 0.052, 0.052, 10)
    for y1, y2 in ((0.13, 0.095), (0.015, -0.005), (-0.075, -0.11)):
        gun.tube("Oscuro", (0, y1, 0.125), (0, y2, 0.125), 0.062, 0.062, 10)
    gun.tube("Equipo", (0, -0.15, 0.01), (0, -0.19, 0.01), 0.082, 0.076, 8)
    for i in range(3):
        a = tau * (i + 0.75) / 3
        d = lambda r, y: Vector((r * cos(a), y, 0.01 + r * sin(a)))
        gun.tube("Cuerpo", d(0.060, -0.17), d(0.105, -0.29), 0.024, 0.020, 6)
        gun.tube("Cuerpo", d(0.105, -0.28), d(0.030, -0.45), 0.021, 0.003, 6)
    gun.tube("Plasma", (0, -0.19, 0.01), (0, -0.25, 0.01), 0.040, 0.018, 8)
    for s in (-1, 1):
        gun.tube("Chatarra", (0.050 * s, -0.09, 0.115), (0.075 * s, -0.16, 0.035), 0.011, 0.011, 6)
    gun.build(col, 0.004)
    return root


def build_executor():
    """Ejecutor: revólver enorme de caño cuadrado."""
    col, root = fresh("ejecutor")
    gun = Part("Ejecutor", root)
    gun.loft("Metal", [((0, 0.17, 0.0), 0.050, 0.055), ((0, 0.06, 0.03), 0.070, 0.085)])
    gun.tube("Oscuro", (0, 0.06, 0.03), (0, -0.10, 0.03), 0.112, 0.112, 6)
    for i in range(6):
        a = tau * (i + 0.5) / 6
        gun.tube("Chatarra", (0.078 * cos(a), -0.095, 0.03 + 0.078 * sin(a)), (0.078 * cos(a), -0.112, 0.03 + 0.078 * sin(a)), 0.022, 0.020, 8)
    gun.loft("Cuerpo", [((0, -0.11, 0.075), 0.056, 0.070), ((0, -0.46, 0.075), 0.050, 0.062)], cut=0.15)
    gun.loft("Metal", [((0, -0.11, -0.025), 0.034, 0.028), ((0, -0.38, -0.018), 0.028, 0.022)])
    gun.loft("Equipo", [((0, -0.14, 0.150), 0.024, 0.012), ((0, -0.42, 0.142), 0.020, 0.012)])
    gun.tube("Oscuro", (0, -0.455, 0.075), (0, -0.485, 0.075), 0.040, 0.040, 8)
    gun.tube("LuzRival", (0, -0.480, 0.075), (0, -0.490, 0.075), 0.028, 0.024, 8)
    gun.build(col, 0.004)
    return root


def build_solar():
    """Cañón Solar: esfera de luz dentro de un aro con rayos."""
    col, root = fresh("canon_solar")
    gun = Part("Solar", root)
    gun.loft("Metal", [((0, 0.17, 0.03), 0.070, 0.070), ((0, 0.04, 0.04), 0.115, 0.110), ((0, -0.08, 0.04), 0.085, 0.080)])
    gun.loft("Cuerpo", [((0, 0.10, 0.150), 0.070, 0.030), ((0, -0.02, 0.165), 0.085, 0.034), ((0, -0.10, 0.130), 0.060, 0.022)])
    gun.loft("Equipo", [((0, 0.07, 0.186), 0.030, 0.010), ((0, -0.05, 0.196), 0.030, 0.010)])
    c = Vector((0, -0.24, 0.04))
    rings = [(-0.095, 0.030), (-0.060, 0.076), (0.0, 0.097), (0.060, 0.076), (0.095, 0.030)]
    for (y1, r1), (y2, r2) in zip(rings, rings[1:]):
        gun.tube("Chatarra", c + Vector((0, y1, 0)), c + Vector((0, y2, 0)), r1, r2, 10)
    for i in range(8):
        a, b = tau * i / 8, tau * (i + 1) / 8
        p = lambda t, r: c + Vector((r * cos(t), 0, r * sin(t)))
        gun.tube("Equipo" if i % 2 else "Cuerpo", p(a, 0.165), p(b, 0.165), 0.024, 0.024, 6)
        gun.tube("Metal", p(a, 0.170), p(a, 0.245 if i % 2 == 0 else 0.215), 0.020, 0.003, 5)
    for s in (-1, 1):
        gun.tube("Metal", (0.070 * s, -0.05, 0.04), (0.150 * s, -0.22, 0.04), 0.022, 0.018, 6)
    gun.build(col, 0.004)
    return root


BUILDERS = [build_blades, build_scatter, build_hook, build_rifle, build_prism, build_leech, build_executor, build_solar]


# ---------- Una por robot, y cuatro más ----------

def build_comet():
    """Filo Cometa: hoja larga de luz con alerones, como una estela."""
    col, root = fresh("filo_cometa")
    arm = Part("Filo", root)
    arm.loft("Cuerpo", [((0, 0.18, 0.05), 0.030, 0.035), ((0, 0.02, 0.03), 0.075, 0.060), ((0, -0.13, 0.03), 0.050, 0.045)])
    arm.plate("Metal", [(0, -0.08, 0.085), (0, -0.40, 0.080), (0, -0.70, 0.020), (0, -0.40, -0.020), (0, -0.08, -0.025)], 0.024)
    arm.plate("Luz", [(0, -0.10, 0.012), (0, -0.42, 0.006), (0, -0.71, 0.018), (0, -0.42, -0.045), (0, -0.10, -0.055)], 0.014)
    for s in (-1, 1):
        arm.plate("Equipo", [(0.060 * s, -0.02, 0.05), (0.100 * s, 0.14, 0.10), (0.150 * s, 0.30, 0.13), (0.085 * s, 0.13, 0.04)], 0.016, axis=(0.3 * s, 0, 1))
    arm.build(col, 0.004)
    return root


def build_siege():
    """Cañón de Asedio: caño grueso con un escudo adelante."""
    col, root = fresh("canon_asedio")
    gun = Part("Asedio", root)
    gun.loft("Metal", [((0, 0.18, 0.03), 0.080, 0.080), ((0, 0.04, 0.04), 0.120, 0.110), ((0, -0.12, 0.04), 0.095, 0.090)])
    gun.tube("Oscuro", (0, -0.10, 0.04), (0, -0.52, 0.04), 0.062, 0.058, 10)
    for y in (-0.36, -0.52):
        gun.tube("Cuerpo", (0, y + 0.03, 0.04), (0, y - 0.03, 0.04), 0.082, 0.082, 8)
    gun.tube("LuzRival", (0, -0.545, 0.04), (0, -0.556, 0.04), 0.044, 0.040, 8)
    for s in (-1, 1):
        gun.plate("Blindaje", [(0.035 * s, -0.20, 0.20), (0.150 * s, -0.17, 0.17), (0.170 * s, -0.17, -0.04), (0.110 * s, -0.20, -0.13), (0.035 * s, -0.20, -0.11)], 0.028, axis=(0, 1, 0))
        gun.loft("Equipo", [((0.110 * s, -0.215, 0.10), 0.014, 0.012), ((0.115 * s, -0.215, -0.02), 0.014, 0.012)])
        gun.tube("Chatarra", (0.105 * s, 0.09, 0.09), (0.105 * s, -0.06, 0.09), 0.024, sides=8)
    gun.build(col, 0.004)
    return root


def build_star_lance():
    """Lanza Estelar: aguja de tres aros con una estrella en la punta."""
    col, root = fresh("lanza_estelar")
    gun = Part("Lanza", root)
    gun.loft("Cuerpo", [((0, 0.20, 0.03), 0.030, 0.040), ((0, 0.02, 0.03), 0.060, 0.065), ((0, -0.14, 0.03), 0.036, 0.036)])
    gun.tube("Metal", (0, -0.12, 0.03), (0, -0.62, 0.03), 0.020, 0.012, 8)
    for y, r in ((-0.22, 0.080), (-0.34, 0.064), (-0.46, 0.048)):
        for i in range(8):
            a, b = tau * i / 8, tau * (i + 1) / 8
            gun.tube("Equipo", (r * cos(a), y, 0.03 + r * sin(a)), (r * cos(b), y, 0.03 + r * sin(b)), 0.010, 0.010, 5)
        for a in (0.0, tau / 2):
            gun.tube("Metal", (0, y, 0.03), (r * cos(a), y, 0.03 + r * sin(a)), 0.007, 0.007, 5)
    for i in range(4):
        a = tau * i / 4
        gun.tube("Luz", (0, -0.64, 0.03), (0.062 * cos(a), -0.64, 0.03 + 0.062 * sin(a)), 0.018, 0.002, 4)
    gun.tube("Luz", (0, -0.60, 0.03), (0, -0.74, 0.03), 0.018, 0.002, 6)
    gun.build(col, 0.004)
    return root


def build_fist():
    """Puño Demoledor: maza hidráulica enorme con pistones."""
    col, root = fresh("puno_demoledor")
    arm = Part("Puno", root)
    arm.loft("Metal", [((0, 0.15, 0.03), 0.065, 0.065), ((0, 0.0, 0.03), 0.090, 0.085), ((0, -0.10, 0.03), 0.070, 0.065)])
    for x, z in ((-0.065, -0.03), (0.065, -0.03), (-0.065, 0.09), (0.065, 0.09)):
        arm.tube("Chatarra", (x, 0.04, z), (x, -0.20, z), 0.020, 0.020, 8)
    arm.loft("Blindaje", [((0, -0.17, 0.03), 0.130, 0.120), ((0, -0.27, 0.03), 0.165, 0.150), ((0, -0.40, 0.03), 0.140, 0.125)], cut=0.25)
    arm.loft("Equipo", [((0, -0.22, 0.175), 0.060, 0.012), ((0, -0.32, 0.178), 0.060, 0.012)])
    for x in (-0.075, 0.0, 0.075):
        for z in (-0.03, 0.09):
            arm.tube("Metal", (x, -0.39, z), (x, -0.47, z), 0.036, 0.010, 6)
    arm.build(col, 0.004)
    return root


def build_queen():
    """Baliza Reina: panal con una antena que coordina a la colonia."""
    col, root = fresh("baliza_reina")
    gun = Part("Baliza", root)
    gun.loft("Metal", [((0, 0.15, 0.02), 0.055, 0.050), ((0, 0.0, 0.03), 0.080, 0.075), ((0, -0.12, 0.03), 0.065, 0.060)])
    for i in range(7):
        a = tau * i / 6
        x, z = (0, 0.03) if i == 6 else (0.086 * cos(a), 0.03 + 0.086 * sin(a))
        gun.tube("Cuerpo" if i % 2 else "Equipo", (x, -0.12, z), (x, -0.27, z), 0.047, 0.047, 6)
        gun.tube("Luz" if i == 6 else "Chatarra", (x, -0.268, z), (x, -0.285, z), 0.034, 0.030, 6)
    for s in (-1, 1):
        gun.tube("Metal", (0.030 * s, 0.06, 0.09), (0.085 * s, 0.02, 0.28), 0.010, 0.006, 6)
        gun.tube("Luz", (0.085 * s, 0.02, 0.275), (0.092 * s, 0.015, 0.305), 0.018, 0.012, 6)
    gun.build(col, 0.004)
    return root


def build_hammer():
    """Martillo de Chatarra: bloque de piezas soldadas con una tolva llena."""
    col, root = fresh("martillo_chatarra")
    gun = Part("Martillo", root)
    gun.loft("Metal", [((0, 0.16, 0.02), 0.060, 0.055), ((0, 0.0, 0.03), 0.085, 0.070), ((0, -0.14, 0.03), 0.070, 0.060)])
    gun.loft("Oscuro", [((0, 0.02, 0.09), 0.055, 0.075), ((0, 0.02, 0.19), 0.090, 0.110)])
    for x, y, z, r in ((-0.04, 0.05, 0.205, 0.040), (0.045, 0.02, 0.210, 0.044), (-0.01, -0.04, 0.205, 0.038), (0.0, 0.03, 0.240, 0.034)):
        gun.tube("Chatarra", (x - r * 0.5, y, z), (x + r * 0.5, y + r * 0.5, z + 0.02), r, r * 0.8, 6)
    gun.tube("Oscuro", (0, -0.13, 0.03), (0, -0.30, 0.03), 0.042, 0.042, 8)
    gun.loft("Metal", [((0, -0.28, -0.12), 0.075, 0.065), ((0, -0.28, 0.18), 0.075, 0.065)], cut=0.2)
    for z in (-0.13, 0.19):
        gun.loft("Chatarra", [((0, -0.28, z - 0.025), 0.092, 0.080), ((0, -0.28, z + 0.025), 0.092, 0.080)], cut=0.2)
    gun.loft("Equipo", [((0, -0.348, -0.03), 0.030, 0.012), ((0, -0.348, 0.09), 0.030, 0.012)])
    gun.build(col, 0.004)
    return root


def build_grenades():
    """Lanzagranadas: tambor redondo bajo un caño corto."""
    col, root = fresh("lanzagranadas")
    gun = Part("Lanzagranadas", root)
    gun.loft("Metal", [((0, 0.15, 0.04), 0.045, 0.050), ((0, -0.12, 0.05), 0.055, 0.055)])
    gun.tube("Cuerpo", (0, 0.05, -0.02), (0, -0.09, -0.02), 0.100, 0.100, 10)
    for i in range(6):
        a = tau * i / 6
        gun.tube("LuzRival", (0.062 * cos(a), -0.085, -0.02 + 0.062 * sin(a)), (0.062 * cos(a), -0.102, -0.02 + 0.062 * sin(a)), 0.022, 0.018, 8)
    gun.tube("Oscuro", (0, -0.10, 0.055), (0, -0.33, 0.085), 0.046, 0.050, 10)
    gun.tube("Equipo", (0, -0.28, 0.079), (0, -0.33, 0.085), 0.058, 0.058, 10)
    gun.build(col, 0.004)
    return root


def build_acid():
    """Rociador Ácido: dos tanques y una boquilla ancha."""
    col, root = fresh("rociador_acido")
    gun = Part("Rociador", root)
    gun.loft("Metal", [((0, 0.14, 0.0), 0.055, 0.045), ((0, -0.02, 0.01), 0.080, 0.060), ((0, -0.14, 0.01), 0.055, 0.045)])
    for s in (-1, 1):
        gun.tube("Chatarra", (0.052 * s, 0.13, 0.115), (0.052 * s, -0.06, 0.115), 0.048, 0.048, 10)
        for y in (0.13, -0.06):
            gun.tube("Oscuro", (0.052 * s, y + 0.015, 0.115), (0.052 * s, y - 0.015, 0.115), 0.054, 0.054, 10)
        gun.tube("Equipo", (0.052 * s, -0.07, 0.115), (0.025 * s, -0.17, 0.035), 0.014, 0.014, 6)
    gun.tube("Oscuro", (0, -0.13, 0.01), (0, -0.30, 0.01), 0.032, 0.028, 8)
    gun.loft("Cuerpo", [((0, -0.28, 0.01), 0.035, 0.030), ((0, -0.42, 0.01), 0.110, 0.036)])
    gun.loft("Chatarra", [((0, -0.418, 0.01), 0.092, 0.022), ((0, -0.432, 0.01), 0.092, 0.018)])
    gun.build(col, 0.004)
    return root


def build_cryo():
    """Criocañón: cristales de hielo alrededor de una boca de luz."""
    col, root = fresh("criocanon")
    gun = Part("Crio", root)
    gun.loft("Cuerpo", [((0, 0.16, 0.03), 0.060, 0.060), ((0, 0.02, 0.03), 0.095, 0.090), ((0, -0.14, 0.03), 0.080, 0.075)])
    for y in (0.06, 0.0, -0.06):
        gun.loft("Oscuro", [((0, y + 0.012, 0.03), 0.105, 0.100), ((0, y - 0.012, 0.03), 0.105, 0.100)])
    gun.tube("Metal", (0, -0.13, 0.03), (0, -0.28, 0.03), 0.060, 0.070, 8)
    gun.tube("Luz", (0, -0.275, 0.03), (0, -0.295, 0.03), 0.052, 0.044, 8)
    for i in range(6):
        a = tau * (i + 0.5) / 6
        d = lambda r, y: Vector((r * cos(a), y, 0.03 + r * sin(a)))
        gun.tube("Luz" if i % 2 else "Equipo", d(0.070, -0.18), d(0.125, -0.40 - 0.05 * (i % 2)), 0.026, 0.002, 5)
    gun.build(col, 0.004)
    return root


def build_heavy_rail():
    """Riel Pesado: cuatro rieles larguísimos con bobinas."""
    col, root = fresh("riel_pesado")
    gun = Part("Riel_pesado", root)
    gun.loft("Metal", [((0, 0.22, 0.04), 0.070, 0.080), ((0, 0.06, 0.05), 0.120, 0.125), ((0, -0.14, 0.05), 0.110, 0.115)])
    gun.loft("Equipo", [((0, 0.10, 0.180), 0.036, 0.012), ((0, -0.10, 0.172), 0.036, 0.012)])
    for x in (-0.048, 0.048):
        for z in (0.0, 0.10):
            gun.loft("Cuerpo", [((x, -0.12, z), 0.026, 0.026), ((x, -0.70, z), 0.018, 0.018)])
    gun.tube("Luz", (0, -0.12, 0.05), (0, -0.64, 0.05), 0.020, 0.012, 6)
    for y in (-0.24, -0.38, -0.52):
        gun.loft("Oscuro", [((0, y + 0.024, 0.05), 0.092, 0.098), ((0, y - 0.024, 0.05), 0.088, 0.094)])
        gun.loft("Chatarra", [((0, y + 0.006, 0.05), 0.096, 0.102), ((0, y - 0.006, 0.05), 0.096, 0.102)])
    gun.build(col, 0.004)
    return root


BUILDERS += [build_comet, build_siege, build_star_lance, build_fist, build_queen, build_hammer, build_grenades, build_acid, build_cryo, build_heavy_rail]
