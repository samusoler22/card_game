"""Segunda tanda de armaduras y piernas. Cada una se modela alrededor de su anclaje y sirve en todos los robots.
Las piernas son de un solo lado: el juego pone una en cada pierna."""
from math import cos, sin, tau
from piezas_base import *

ARMORS, LEGS = [], []


def armor(name, part="Armadura", back=0.11):
    """Registra una armadura: la función recibe la pieza vacía y le agrega formas."""
    def wrap(shape):
        def build():
            col, root = fresh(name)
            p = Part(part, root)
            shape(p)
            p.build(col, 0.004)
            return split(root, back)
        build.__doc__ = shape.__doc__
        ARMORS.append(build)
        return build
    return wrap


def legs(name, part="Pierna"):
    def wrap(shape):
        def build():
            col, root = fresh(name)
            p = Part(part, root)
            shape(p)
            p.build(col, 0.004)
            return root
        build.__doc__ = shape.__doc__
        LEGS.append(build)
        return build
    return wrap


# ---------- Formas compartidas ----------

def chest(p, mat, w=0.14, h=0.115, y=-0.150, d=0.030):
    """Peto que envuelve el frente del torso."""
    p.loft(mat, [((0, y + 0.030, -h), w * 0.42, d * 0.7), ((0, y, 0.02), w, d), ((0, y + 0.040, h * 0.95), w * 0.85, d * 0.9)])


def pad(p, s, mat, reach=0.375, deep=0.125, thick=0.045, drop=0.03):
    """Hombrera que baja por el costado."""
    q = lambda x, z: (x * s, 0, z)
    p.loft(mat, [(q(0.17, 0.175), thick, deep * 0.9), (q(reach - 0.075, 0.150), thick * 0.65, deep), (q(reach, drop), thick * 0.35, deep * 0.78)], side=(0, 0, 1))


def stub(p, s, mat="Metal"):
    """Hombro corto donde se apoya algo más grande."""
    p.loft(mat, [((0.17 * s, 0, 0.165), 0.040, 0.075), ((0.28 * s, 0, 0.165), 0.036, 0.080)], side=(0, 0, 1))


def spike(p, mat, base, tip, r=0.026):
    p.tube(mat, base, tip, r, r * 0.12, 6)


def gem(p, mat, y, z, r=0.040, x=0.0, sides=6):
    """Núcleo de luz sobre el pecho."""
    p.tube("Metal", (x, y, z), (x, y - 0.026, z), r * 1.5, r * 1.3, sides)
    p.tube(mat, (x, y - 0.022, z), (x, y - 0.036, z), r, r * 0.85, sides)


def cuff(p, mat, z, r=0.070, h=0.030, y=0.02):
    """Abrazadera alrededor de la canilla."""
    p.tube(mat, (0, y, z - h), (0, y, z + h), r, r, 8)


def sole(p, mat, front=-0.24, back=0.12, w=0.070, z=-0.235, h=0.022):
    p.loft(mat, [((0, back, z), w * 0.8, h), ((0, -0.05, z), w, h), ((0, front, z - 0.004), w * 0.7, h * 0.7)])


def shin(p, mat, w=0.055, top=0.13, low=-0.13, y=-0.065, d=0.020):
    """Canillera al frente."""
    p.loft(mat, [((0, y + 0.012, low), w * 0.7, d * 0.8), ((0, y - 0.012, 0.03), w, d), ((0, y + 0.006, top), w * 0.75, d * 0.8)])


# ---------- Armaduras ----------

@armor("chaleco_ligero")
def vest(p):
    """Chaleco de dos placas chicas con correas, sin hombreras."""
    for s in (-1, 1):
        p.loft("Blindaje", [((0.058 * s, -0.130, -0.09), 0.040, 0.018), ((0.066 * s, -0.150, 0.02), 0.056, 0.022), ((0.062 * s, -0.115, 0.10), 0.048, 0.018)])
        p.loft("Oscuro", [((0.105 * s, -0.10, 0.125), 0.024, 0.012), ((0.115 * s, 0.0, 0.200), 0.024, 0.012), ((0.105 * s, 0.10, 0.125), 0.024, 0.012)])
    p.loft("Equipo", [((0, -0.150, -0.02), 0.014, 0.012), ((0, -0.155, 0.05), 0.014, 0.012)])


@armor("malla_aislante")
def mesh_vest(p):
    """Malla de bandas horizontales con hilos de luz."""
    for i, z in enumerate((-0.085, -0.030, 0.025, 0.080)):
        w = (0.085, 0.120, 0.140, 0.130)[i]
        p.loft("Oscuro", [((-w, -0.095, z), 0.018, 0.016), ((0, -0.150, z), 0.018, 0.018), ((w, -0.095, z), 0.018, 0.016)], side=(0, 0, 1))
        if i < 3:
            p.loft("Luz", [((-w * 0.8, -0.115, z + 0.028), 0.005, 0.006), ((0, -0.150, z + 0.028), 0.005, 0.006), ((w * 0.8, -0.115, z + 0.028), 0.005, 0.006)], side=(0, 0, 1))
    for s in (-1, 1):
        p.ring("Metal", (0.235 * s, 0, 0.190), 0.085, 0.022, 0.012, 12)
        p.ring("Luz", (0.235 * s, 0, 0.190), 0.060, 0.012, 0.007, 12)


@armor("placas_reactivas")
def reactive(p):
    """Grilla de bloques explosivos sobre el pecho y los hombros."""
    chest(p, "Metal", 0.135, 0.11, -0.135, 0.022)
    for x in (-0.078, 0.0, 0.078):
        for z in (-0.045, 0.030):
            p.loft("Blindaje", [((x, -0.150, z), 0.032, 0.030), ((x, -0.196, z), 0.027, 0.025)])
    for s in (-1, 1):
        stub(p, s)
        for y in (-0.062, 0.0, 0.062):
            p.loft("Blindaje", [((0.265 * s, y, 0.195), 0.045, 0.026), ((0.275 * s, y, 0.240), 0.038, 0.022)])
            p.loft("Chatarra", [((0.275 * s, y, 0.238), 0.012, 0.010), ((0.276 * s, y, 0.247), 0.010, 0.008)])


@armor("coraza_espinas")
def spines(p):
    """Una fila de púas en cada hombro."""
    chest(p, "Blindaje", 0.13, 0.11)
    for s in (-1, 1):
        pad(p, s, "Metal", 0.360, 0.110)
        for y in (-0.075, 0.0, 0.075):
            spike(p, "Cuerpo", (0.285 * s, y, 0.180), (0.390 * s, y * 1.2, 0.300))


@armor("coraza_recolectora")
def collector(p):
    """Tolva de chatarra en la espalda y dos cajas en los hombros."""
    chest(p, "Cuerpo", 0.12, 0.10)
    gem(p, "Chatarra", -0.172, 0.02, 0.034)
    p.loft("Metal", [((0, 0.17, -0.10), 0.070, 0.045), ((0, 0.18, 0.08), 0.115, 0.075), ((0, 0.18, 0.22), 0.140, 0.095)])
    p.loft("Chatarra", [((0, 0.18, 0.215), 0.110, 0.070), ((0, 0.18, 0.245), 0.070, 0.045)])
    for s in (-1, 1):
        stub(p, s)
        p.loft("Equipo", [((0.265 * s, 0, 0.180), 0.055, 0.070), ((0.265 * s, 0, 0.245), 0.050, 0.064)], side=(1, 0, 0))


@armor("coraza_titan")
def titan(p):
    """La más maciza: peto enorme, hombreras dobles y cuello alto."""
    chest(p, "Blindaje", 0.175, 0.140, -0.170, 0.050)
    p.loft("Metal", [((0, -0.222, -0.05), 0.070, 0.024), ((0, -0.232, 0.05), 0.110, 0.026)])
    p.loft("Blindaje", [((0, 0.140, -0.11), 0.110, 0.030), ((0, 0.155, 0.12), 0.160, 0.034)])
    for s in (-1, 1):
        pad(p, s, "Blindaje", 0.435, 0.170, 0.075, -0.02)
        pad(p, s, "Metal", 0.340, 0.120, 0.105, 0.150)
        p.loft("Equipo", [((0.335 * s, -0.150, 0.150), 0.040, 0.010), ((0.405 * s, -0.130, 0.060), 0.030, 0.010)])
        p.plate("Blindaje", [(0.125 * s, -0.10, 0.13), (0.150 * s, -0.09, 0.27), (0.150 * s, 0.09, 0.29), (0.125 * s, 0.11, 0.13)], 0.030)


@armor("manto_prisma")
def prism(p):
    """Capa de cristales que caen de los hombros."""
    chest(p, "Cuerpo", 0.115, 0.10)
    p.loft("Plasma", [((0, -0.172, -0.050), 0.018, 0.010), ((0, -0.196, 0.02), 0.045, 0.018), ((0, -0.172, 0.085), 0.018, 0.010)])
    for s in (-1, 1):
        stub(p, s, "Cuerpo")
        for i, (y, low) in enumerate(((-0.105, 0.00), (0.0, -0.09), (0.105, -0.16))):
            p.plate("Plasma", [(0.300 * s, y, 0.230), (0.345 * s, y - 0.045, 0.130), (0.385 * s, y, low), (0.345 * s, y + 0.045, 0.130)], 0.026, 0.45)
    for x in (-0.11, 0.0, 0.11):
        p.plate("Plasma", [(x, 0.140, 0.180), (x - 0.045, 0.165, 0.05), (x, 0.205, -0.20), (x + 0.045, 0.165, 0.05)], 0.022, 0.45, axis=(0, 1, 0.2))


@armor("armadura_fenix")
def phoenix(p):
    """Alas de fuego recogidas detrás de los hombros."""
    chest(p, "Blindaje", 0.125, 0.11)
    p.plate("LuzRival", [(0, -0.190, -0.07), (-0.050, -0.190, 0.05), (0, -0.192, 0.020), (0.050, -0.190, 0.05)], 0.016, 0.8, axis=(0, 1, 0))
    for s in (-1, 1):
        pad(p, s, "Blindaje", 0.330, 0.095)
        for i in range(3):
            x, z = 0.150 + i * 0.070, 0.420 - i * 0.090
            p.plate("LuzRival" if i % 2 == 0 else "Chatarra", [((0.110 + i * 0.02) * s, 0.120, 0.080), ((x + 0.02) * s, 0.150, z * 0.62), ((x + 0.110) * s, 0.200, z), ((x + 0.085) * s, 0.165, z * 0.48)], 0.018, 0.7, axis=(0, 1, 0))


@armor("reactor_portatil")
def reactor(p):
    """Mochila con un anillo de energía girando alrededor de un núcleo."""
    chest(p, "Metal", 0.110, 0.095)
    gem(p, "Luz", -0.165, 0.02, 0.030)
    p.loft("Cuerpo", [((0, 0.140, -0.09), 0.080, 0.040), ((0, 0.155, 0.10), 0.100, 0.050)])
    center = Vector((0, 0.245, 0.120))
    p.tube("Luz", center + Vector((0, -0.060, 0)), center + Vector((0, 0.045, 0)), 0.060, 0.050, 10)
    for i in range(10):
        a, b = tau * i / 10, tau * (i + 1) / 10
        at = lambda t: center + Vector((cos(t), 0, sin(t))) * 0.150
        p.loft("Equipo" if i % 5 else "Metal", [(at(a), 0.026, 0.018), (at(b), 0.026, 0.018)], side=(0, 1, 0))
    for s in (-1, 1):
        stub(p, s, "Cuerpo")
        p.tube("Oscuro", (0.110 * s, 0.170, 0.100), (0.255 * s, 0.030, 0.205), 0.018, sides=6)


@armor("erizo")
def hedgehog(p):
    """Cubierto de púas largas por el frente, los hombros y la espalda."""
    chest(p, "Oscuro", 0.140, 0.115, -0.150, 0.034)
    for x, z in ((-0.085, 0.045), (0.085, 0.045), (0, -0.015), (0, 0.085)):
        spike(p, "Cuerpo", (x, -0.170, z), (x * 1.5, -0.300, z + 0.02), 0.028)
    for s in (-1, 1):
        pad(p, s, "Oscuro", 0.375, 0.130, 0.055)
        for y, z, out in ((-0.085, 0.175, 0.46), (0.085, 0.175, 0.46), (0.0, 0.200, 0.42), (0.0, 0.080, 0.50)):
            spike(p, "Cuerpo", (0.310 * s, y, z), (out * s, y * 1.9, z + (0.150 if z > 0.19 else 0.05)), 0.030)
        for z in (0.0, 0.110):
            spike(p, "Metal", (0.075 * s, 0.120, z), (0.130 * s, 0.280, z + 0.09), 0.028)


@armor("nucleo_vital")
def core(p):
    """Corazón verde agua protegido por costillas."""
    p.tube("Luz", (0, -0.120, 0.01), (0, -0.185, 0.01), 0.075, 0.055, 12)
    for s in (-1, 1):
        for z, w in ((-0.075, 0.110), (0.010, 0.140), (0.095, 0.125)):
            p.loft("Cuerpo", [((w * s, -0.075, z), 0.014, 0.014), ((w * 0.8 * s, -0.165, z), 0.014, 0.014), ((0.030 * s, -0.215, z), 0.011, 0.011)], side=(0, 0, 1))
        stub(p, s, "Cuerpo")
        p.tube("Metal", (0.265 * s, 0, 0.185), (0.265 * s, 0, 0.225), 0.075, 0.062, 8)
        # Cruz de reparación en cada hombro.
        p.loft("Luz", [((0.265 * s - 0.045, 0, 0.232), 0.015, 0.010), ((0.265 * s + 0.045, 0, 0.232), 0.015, 0.010)], side=(0, 1, 0))
        p.loft("Luz", [((0.265 * s, -0.045, 0.232), 0.015, 0.010), ((0.265 * s, 0.045, 0.232), 0.015, 0.010)])
        p.tube("Luz", (0.060 * s, -0.150, 0.0), (0.210 * s, -0.050, 0.150), 0.011, sides=6)


@armor("egida")
def aegis(p):
    """Armadura ceremonial: disco grande al frente y un aro de luz en la espalda."""
    chest(p, "Cuerpo", 0.150, 0.125, -0.150, 0.036)
    p.tube("Blindaje", (0, -0.180, 0.02), (0, -0.215, 0.02), 0.115, 0.095, 12)
    p.tube("Chatarra", (0, -0.210, 0.02), (0, -0.226, 0.02), 0.075, 0.062, 12)
    p.tube("Luz", (0, -0.222, 0.02), (0, -0.240, 0.02), 0.038, 0.030, 8)
    for s in (-1, 1):
        pad(p, s, "Cuerpo", 0.395, 0.145, 0.060)
        pad(p, s, "Chatarra", 0.330, 0.150, 0.018, 0.140)
        p.plate("Cuerpo", [(0.250 * s, -0.02, 0.20), (0.330 * s, 0.03, 0.37), (0.300 * s, 0.09, 0.24)], 0.028)
    center = Vector((0, 0.165, 0.230))
    for i in range(12):
        at = lambda t: center + Vector((cos(t), 0, sin(t))) * 0.200
        p.loft("Luz", [(at(tau * i / 12), 0.012, 0.012), (at(tau * (i + 1) / 12), 0.012, 0.012)], side=(0, 1, 0))
    p.loft("Metal", [((0, 0.120, 0.0), 0.040, 0.026), ((0, 0.160, 0.060), 0.030, 0.022)])


@armor("velo_estela", back=9)  # sus alerones salen de los hombros
def veil(p):
    """Alerones finos hacia atrás que dejan una estela."""
    p.loft("Cuerpo", [((0, -0.120, -0.09), 0.030, 0.016), ((0, -0.165, 0.02), 0.090, 0.022), ((0, -0.110, 0.105), 0.120, 0.018)])
    p.plate("Luz", [(0, -0.186, -0.06), (-0.045, -0.180, 0.055), (0, -0.190, 0.025), (0.045, -0.180, 0.055)], 0.012, 0.8, axis=(0, 1, 0))
    for s in (-1, 1):
        stub(p, s, "Cuerpo")
        for i, z in enumerate((0.235, 0.170, 0.105)):
            back = 0.420 - i * 0.080
            p.plate("Equipo" if i == 1 else "Cuerpo", [(0.270 * s, -0.080, z - 0.02), (0.335 * s, 0.060, z + 0.02), (0.380 * s, back, z + 0.075 - i * 0.02), (0.280 * s, 0.130, z)], 0.018, 0.85, axis=(0.25 * s, 0, 1))
            p.plate("Luz", [(0.345 * s, 0.120, z + 0.022), (0.384 * s, back + 0.015, z + 0.074 - i * 0.02), (0.330 * s, 0.190, z + 0.016)], 0.012, 0.9, axis=(0.25 * s, 0, 1))


@armor("muro_andante")
def wall(p):
    """Dos escudos torre colgados de los hombros."""
    chest(p, "Blindaje", 0.120, 0.10)
    for s in (-1, 1):
        stub(p, s)
        p.loft("Metal", [((0.275 * s, 0, 0.150), 0.030, 0.045), ((0.400 * s, -0.030, 0.080), 0.026, 0.040)], side=(0, 0, 1))
        out = lambda y, z: (0.420 * s, y, z)
        p.plate("Blindaje", [out(-0.200, 0.200), out(-0.120, 0.290), out(0.100, 0.290), out(0.160, 0.200), out(0.160, -0.230), out(-0.020, -0.310), out(-0.200, -0.230)], 0.050, 0.94)
        far = lambda y, z: (0.450 * s, y, z)
        p.plate("Metal", [far(-0.150, 0.170), far(0.110, 0.170), far(0.110, 0.060), far(-0.150, 0.060)], 0.020, 0.94)
        p.plate("Equipo", [far(-0.050, 0.010), far(0.010, 0.010), far(0.010, -0.220), far(-0.050, -0.220)], 0.020, 0.94)


@armor("visor_tactico")
def visor(p):
    """Telémetro en un hombro y antena en el otro."""
    chest(p, "Metal", 0.115, 0.10)
    for x in (-0.045, 0.0, 0.045):
        p.tube("Luz", (x, -0.176, 0.045), (x, -0.188, 0.045), 0.013, sides=8)
    stub(p, 1)
    stub(p, -1)
    p.loft("Cuerpo", [((0.255, 0.090, 0.235), 0.040, 0.040), ((0.255, -0.060, 0.235), 0.055, 0.050)])
    p.tube("Oscuro", (0.255, -0.050, 0.235), (0.255, -0.170, 0.235), 0.050, 0.060, 10)
    p.tube("LuzRival", (0.255, -0.166, 0.235), (0.255, -0.178, 0.235), 0.044, 0.038, 10)
    p.tube("Oscuro", (0.255, 0.030, 0.300), (0.255, -0.080, 0.300), 0.022, sides=8)
    p.tube("Metal", (-0.255, 0.030, 0.180), (-0.255, 0.050, 0.440), 0.014, 0.008, 6)
    for z in (0.300, 0.360, 0.420):
        p.loft("Equipo", [((-0.255 - 0.060, 0.045, z), 0.008, 0.008), ((-0.255 + 0.060, 0.045, z), 0.008, 0.008)], side=(0, 1, 0))
    p.tube("LuzRival", (-0.255, 0.050, 0.435), (-0.255, 0.052, 0.465), 0.018, 0.010, 6)


@armor("carcasa_choque")
def shell(p):
    """Paragolpes en cuña con dos cuernos hacia adelante."""
    p.loft("Blindaje", [((-0.170, -0.120, 0.0), 0.080, 0.026), ((0, -0.230, 0.0), 0.095, 0.036), ((0.170, -0.120, 0.0), 0.080, 0.026)], side=(0, 0, 1))
    for z in (-0.050, 0.050):
        p.loft("Chatarra", [((-0.150, -0.160, z), 0.012, 0.014), ((0, -0.268, z), 0.012, 0.014), ((0.150, -0.160, z), 0.012, 0.014)], side=(0, 0, 1))
    for s in (-1, 1):
        pad(p, s, "Blindaje", 0.380, 0.120, 0.060)
        p.tube("Cuerpo", (0.275 * s, -0.070, 0.180), (0.300 * s, -0.220, 0.200), 0.048, 0.034, 8)
        p.tube("Cuerpo", (0.300 * s, -0.215, 0.200), (0.250 * s, -0.360, 0.270), 0.034, 0.005, 8)
        p.tube("Metal", (0.274 * s, -0.080, 0.180), (0.280 * s, -0.115, 0.185), 0.056, 0.054, 8)


@armor("manto_colonia")
def colony(p):
    """Panal en la espalda con celdas encendidas."""
    chest(p, "Cuerpo", 0.110, 0.10)
    gem(p, "Chatarra", -0.170, 0.02, 0.032)
    r = 0.062
    cells = [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1)]
    for i, (cx, cz) in enumerate(cells):
        x, z = cx * r * 1.80, 0.100 + cz * r * 2.0 - (r if cx else 0)
        p.tube("Oscuro", (x, 0.110, z), (x * 1.1, 0.215, z), r, r * 1.05, 6)
        p.tube("Chatarra" if i % 3 != 1 else "Luz", (x * 1.1, 0.205, z), (x * 1.1, 0.222, z), r * 0.74, r * 0.66, 6)
    for s in (-1, 1):
        stub(p, s, "Cuerpo")
        p.tube("Oscuro", (0.270 * s, 0, 0.180), (0.270 * s, 0, 0.250), 0.070, 0.064, 6)
        p.tube("Chatarra", (0.270 * s, 0, 0.246), (0.270 * s, 0, 0.260), 0.046, 0.040, 6)


@armor("chapa_soldada")
def welded(p):
    """Chapas distintas atornilladas como salieron."""
    p.loft("Blindaje", [((-0.050, -0.130, -0.10), 0.055, 0.020), ((-0.060, -0.160, 0.085), 0.075, 0.026)])
    p.loft("Metal", [((0.055, -0.150, -0.055), 0.070, 0.022), ((0.075, -0.165, 0.105), 0.060, 0.024)], side=(1, 0, 0.25))
    for x, z in ((-0.115, 0.07), (-0.02, 0.07), (0.03, -0.03), (0.11, 0.08), (-0.075, -0.07)):
        p.tube("Chatarra", (x, -0.170, z), (x, -0.200, z), 0.013, sides=6)
    p.loft("Metal", [((-0.17, 0, 0.180), 0.050, 0.110), ((-0.310, 0, 0.175), 0.045, 0.130), ((-0.375, 0, 0.060), 0.020, 0.100)], side=(0, 0, 1))
    p.loft("Chatarra", [((-0.250, -0.090, 0.232), 0.024, 0.008), ((-0.250, 0.090, 0.232), 0.024, 0.008)])
    # El otro hombro es un engranaje.
    stub(p, 1)
    p.tube("Blindaje", (0.265, 0, 0.170), (0.350, 0, 0.170), 0.105, 0.105, 10)
    p.tube("Oscuro", (0.345, 0, 0.170), (0.358, 0, 0.170), 0.045, 0.045, 8)
    for i in range(8):
        a = tau * i / 8
        p.loft("Blindaje", [((0.308, 0.095 * cos(a), 0.170 + 0.095 * sin(a)), 0.036, 0.022), ((0.308, 0.138 * cos(a), 0.170 + 0.138 * sin(a)), 0.032, 0.016)], side=(1, 0, 0))


# ---------- Piernas ----------

@legs("piernas_blindadas")
def greaves(p):
    """Canillera gruesa con rodillera."""
    shin(p, "Blindaje", 0.068, 0.10, -0.16, -0.070, 0.028)
    p.loft("Blindaje", [((0, -0.060, 0.105), 0.050, 0.030), ((0, -0.095, 0.155), 0.058, 0.034), ((0, -0.055, 0.205), 0.036, 0.022)])
    p.loft("Metal", [((0, -0.112, -0.05), 0.026, 0.010), ((0, -0.118, 0.06), 0.034, 0.010)])
    cuff(p, "Oscuro", -0.10, 0.066, 0.016)


@legs("piernas_aisladas")
def insulated(p):
    """Tres anillos aislantes con luz entre ellos."""
    for z in (-0.120, -0.030, 0.060):
        cuff(p, "Cuerpo", z, 0.078, 0.022)
        p.ring("Luz", (0, 0.02, z + 0.044), 0.074, 0.014, 0.008, 12)
    shin(p, "Oscuro", 0.036, 0.13, -0.16, -0.066, 0.016)


@legs("barreminas")
def sweeper(p):
    """Rastrillo con discos delante del pie."""
    shin(p, "Metal", 0.048, 0.08, -0.12)
    for s in (-1, 1):
        p.loft("Chatarra", [((0.050 * s, -0.050, -0.10), 0.014, 0.018), ((0.075 * s, -0.260, -0.150), 0.012, 0.016)])
    p.tube("Oscuro", (-0.115, -0.285, -0.170), (0.115, -0.285, -0.170), 0.022, sides=8)
    for x in (-0.095, -0.032, 0.032, 0.095):
        p.tube("Metal", (x - 0.012, -0.285, -0.170), (x + 0.012, -0.285, -0.170), 0.078, sides=10)
    cuff(p, "Chatarra", -0.03, 0.068, 0.018)


@legs("amortiguadores")
def dampers(p):
    """Resorte grande a cada lado de la canilla."""
    for s in (-1, 1):
        x = 0.080 * s
        p.tube("Metal", (x, 0.03, -0.19), (x, 0.03, 0.15), 0.014, sides=8)
        for i in range(5):
            p.ring("Equipo", (x, 0.03, -0.125 + i * 0.046), 0.040, 0.018, 0.010, 10)
        for z in (-0.175, 0.125):
            p.tube("Oscuro", (x, 0.03, z - 0.014), (x, 0.03, z + 0.014), 0.044, sides=8)
    for z in (-0.175, 0.125):
        p.loft("Oscuro", [((-0.080, 0.03, z), 0.024, 0.014), ((0.080, 0.03, z), 0.024, 0.014)], side=(0, 1, 0))


@legs("botas_magneticas")
def magnets(p):
    """Suela pesada con bobinas y un imán en la punta."""
    sole(p, "Oscuro", -0.21, 0.13, 0.092, -0.215, 0.034)
    p.loft("Luz", [((0, -0.17, -0.252), 0.050, 0.006), ((0, 0.10, -0.252), 0.060, 0.006)])
    for s in (-1, 1):
        for y in (-0.10, 0.03):
            p.tube("Chatarra", (0.084 * s, y, -0.205), (0.118 * s, y, -0.205), 0.038, 0.034, 8)
            p.tube("Metal", (0.116 * s, y, -0.205), (0.126 * s, y, -0.205), 0.020, sides=8)
    cuff(p, "Metal", -0.115, 0.080, 0.036)
    shin(p, "Equipo", 0.044, 0.05, -0.09)


@legs("deslizador")
def glider(p):
    """Patín de aire: tabla fina que flota bajo el pie."""
    sole(p, "Cuerpo", -0.33, 0.26, 0.082, -0.225, 0.018)
    p.loft("Luz", [((0, 0.22, -0.250), 0.040, 0.006), ((0, -0.05, -0.252), 0.062, 0.007), ((0, -0.27, -0.248), 0.034, 0.005)])
    for s in (-1, 1):
        p.plate("Equipo", [(0.066 * s, 0.12, -0.215), (0.100 * s, 0.28, -0.120), (0.110 * s, 0.33, -0.130), (0.076 * s, 0.24, -0.220)], 0.016)
    p.tube("Metal", (0, 0.055, -0.21), (0, 0.055, -0.02), 0.030, 0.040, 8)
    cuff(p, "Cuerpo", 0.0, 0.070, 0.024)


@legs("piernas_reparadoras")
def medic(p):
    """Tanque de nanobots con cruz y mangueras."""
    p.tube("Cuerpo", (0, 0.120, -0.12), (0, 0.120, 0.12), 0.066, 0.066, 10)
    for z in (-0.13, 0.13):
        p.tube("Metal", (0, 0.120, z - 0.018), (0, 0.120, z + 0.018), 0.056, 0.056, 10)
    p.loft("Luz", [((0, 0.186, -0.055), 0.016, 0.010), ((0, 0.186, 0.055), 0.016, 0.010)])
    p.loft("Luz", [((-0.045, 0.182, 0), 0.016, 0.010), ((0.045, 0.182, 0), 0.016, 0.010)], side=(0, 0, 1))
    for s in (-1, 1):
        p.tube("Luz", (0.045 * s, 0.100, 0.10), (0.070 * s, -0.030, 0.050), 0.011, sides=6)
        p.tube("Luz", (0.045 * s, 0.100, -0.10), (0.070 * s, -0.030, -0.060), 0.011, sides=6)
    shin(p, "Blindaje", 0.056, 0.10, -0.12)


@legs("patas_arana")
def spider(p):
    """Tres patas finas articuladas que salen de la canilla."""
    cuff(p, "Metal", 0.03, 0.074, 0.040)
    for angle in (-0.75, 0.55, 1.75):
        d = Vector((cos(angle), sin(angle), 0))
        a, knee, foot = d * 0.06 + Vector((0, 0.02, 0.04)), d * 0.19 + Vector((0, 0.02, 0.170)), d * 0.29 + Vector((0, 0.02, -0.250))
        p.tube("Cuerpo", a, knee, 0.026, 0.020, 6)
        p.tube("Equipo", knee - d * 0.025, knee + d * 0.025, 0.032, sides=8)
        p.tube("Cuerpo", knee, foot, 0.022, 0.006, 6)
    p.tube("Luz", (0, -0.050, 0.03), (0, -0.064, 0.03), 0.022, 0.018, 8)


@legs("piernas_carrera")
def racer(p):
    """Prótesis de corredor: hoja curva hacia atrás y punta fina."""
    curve = [(0.03, 0.16), (0.09, 0.05), (0.15, -0.08), (0.13, -0.17), (0.02, -0.235), (-0.13, -0.250)]
    for (y1, z1), (y2, z2) in zip(curve, curve[1:]):
        p.loft("Oscuro", [((0, y1, z1), 0.046, 0.018), ((0, y2, z2), 0.044, 0.016)], cut=0.5)
        p.loft("Luz", [((0, y1 + 0.012, z1 - 0.014), 0.010, 0.012), ((0, y2 + 0.012, z2 - 0.014), 0.010, 0.012)], cut=0.5)
    p.plate("Equipo", [(0, 0.06, 0.18), (0, 0.23, 0.13), (0, 0.27, 0.02), (0, 0.13, 0.02)], 0.024)
    cuff(p, "Cuerpo", 0.12, 0.066, 0.030)


@legs("turbinas")
def turbines(p):
    """Turbina de avión a cada lado de la canilla."""
    for s in (-1, 1):
        x = 0.108 * s
        p.tube("Cuerpo", (x, -0.13, 0.01), (x, 0.02, 0.01), 0.058, 0.074, 12)
        p.tube("Cuerpo", (x, 0.02, 0.01), (x, 0.17, 0.0), 0.074, 0.046, 12)
        p.tube("Oscuro", (x, -0.126, 0.01), (x, -0.136, 0.01), 0.048, 0.048, 12)
        p.tube("Metal", (x, -0.130, 0.01), (x, -0.175, 0.01), 0.022, 0.004, 8)
        p.tube("Luz", (x, 0.165, 0.0), (x, 0.220, 0.0), 0.040, 0.014, 10)
        p.plate("Equipo", [(x, 0.02, 0.075), (x, 0.18, 0.160), (x, 0.20, 0.110), (x, 0.13, 0.055)], 0.016)
    p.loft("Metal", [((-0.09, 0.02, 0.01), 0.040, 0.024), ((0.09, 0.02, 0.01), 0.040, 0.024)], side=(0, 1, 0))


@legs("cuadrupedas")
def quad(p):
    """Pata extra pesada adelante y atrás, con pie ancho."""
    cuff(p, "Blindaje", 0.05, 0.088, 0.050)
    for d in (-1, 1):
        p.loft("Blindaje", [((0, 0.02 + 0.06 * d, 0.06), 0.044, 0.040), ((0, 0.02 + 0.200 * d, 0.085), 0.040, 0.036)])
        p.tube("Metal", (-0.050, 0.02 + 0.200 * d, 0.080), (0.050, 0.02 + 0.200 * d, 0.080), 0.044, sides=8)
        p.loft("Blindaje", [((0, 0.02 + 0.205 * d, 0.06), 0.034, 0.036), ((0, 0.02 + 0.250 * d, -0.190), 0.044, 0.046)])
        p.loft("Oscuro", [((0, 0.02 + 0.250 * d, -0.195), 0.060, 0.070), ((0, 0.02 + 0.250 * d, -0.250), 0.076, 0.088)])
        p.tube("Equipo", (0.048, 0.02 + 0.200 * d, 0.080), (0.060, 0.02 + 0.200 * d, 0.080), 0.024, sides=8)
        p.tube("Equipo", (-0.048, 0.02 + 0.200 * d, 0.080), (-0.060, 0.02 + 0.200 * d, 0.080), 0.024, sides=8)


@legs("levitadores")
def hover(p):
    """Dos aros flotantes con una punta de luz: el pie no toca el piso."""
    p.ring("Cuerpo", (0, 0.0, -0.030), 0.165, 0.030, 0.024, 16)
    p.ring("Luz", (0, 0.0, -0.062), 0.156, 0.016, 0.010, 16)
    p.ring("Chatarra", (0, 0.0, -0.150), 0.115, 0.022, 0.016, 16)
    p.ring("Luz", (0, 0.0, -0.174), 0.106, 0.014, 0.008, 16)
    p.tube("Luz", (0, 0.0, -0.19), (0, 0.0, -0.27), 0.050, 0.006, 10)
    for i in range(3):
        a = tau * i / 3 + tau / 12
        d = Vector((cos(a), sin(a), 0))
        p.loft("Cuerpo", [(d * 0.055 + Vector((0, 0, 0.12)), 0.018, 0.014), (d * 0.150 + Vector((0, 0, 0.0)), 0.018, 0.014), (d * 0.105 + Vector((0, 0, -0.150)), 0.014, 0.012)], side=(-d.y, d.x, 0))
    cuff(p, "Cuerpo", 0.12, 0.070, 0.024, 0.0)


@legs("botas_cometa")
def comet(p):
    """Bota afilada con una cola de luz en el talón."""
    p.loft("Cuerpo", [((0, 0.09, -0.205), 0.056, 0.036), ((0, -0.08, -0.210), 0.064, 0.036), ((0, -0.31, -0.235), 0.012, 0.012)])
    shin(p, "Cuerpo", 0.052, 0.15, -0.15, -0.066, 0.018)
    p.loft("Luz", [((0, -0.092, -0.12), 0.008, 0.008), ((0, -0.098, 0.10), 0.010, 0.008)])
    for i, (z, back) in enumerate(((0.06, 0.30), (-0.04, 0.39), (-0.14, 0.31))):
        p.plate("Luz" if i == 1 else "Equipo", [(0, 0.05, z + 0.040), (0, back, z + 0.055), (0, 0.10, z - 0.025)], 0.026, 0.75)


@legs("pilotes")
def piles(p):
    """Pistón que se clava en el piso, con cuatro uñas."""
    p.tube("Blindaje", (0, 0.115, 0.17), (0, 0.115, -0.06), 0.068, 0.068, 8)
    p.tube("Metal", (0, 0.115, -0.05), (0, 0.115, -0.20), 0.040, 0.040, 8)
    p.tube("Chatarra", (0, 0.115, 0.030), (0, 0.115, 0.075), 0.074, 0.074, 8)
    p.tube("Oscuro", (0, 0.115, -0.19), (0, 0.115, -0.265), 0.062, 0.010, 8)
    for i in range(4):
        a = tau * i / 4 + tau / 8
        d = Vector((cos(a), sin(a), 0))
        root = Vector((0, -0.02, -0.17))
        p.loft("Blindaje", [(root + d * 0.075, 0.026, 0.026), (root + d * 0.175 + Vector((0, 0, 0.010)), 0.024, 0.022), (root + d * 0.215 + Vector((0, 0, -0.085)), 0.010, 0.010)], side=(-d.y, d.x, 0))
    shin(p, "Blindaje", 0.058, 0.09, -0.13)


@legs("tripode")
def tripod(p):
    """Puntales largos y rectos que se abren para apuntar firme."""
    cuff(p, "Oscuro", 0.10, 0.072, 0.034)
    for angle in (-1.57, 0.55, 2.59):
        d = Vector((cos(angle), sin(angle), 0))
        top, foot = d * 0.065 + Vector((0, 0.01, 0.10)), d * 0.250 + Vector((0, 0.01, -0.235))
        mid = top + (foot - top) * 0.5
        p.tube("Metal", top, foot, 0.013, sides=6)
        p.tube("Equipo", top, mid, 0.024, 0.024, 6)
        p.tube("Oscuro", foot + Vector((0, 0, 0.010)), foot + Vector((0, 0, -0.015)), 0.034, 0.040, 8)
    p.tube("LuzRival", (0, -0.070, 0.10), (0, -0.086, 0.10), 0.020, 0.016, 8)


@legs("pistones_embestida")
def pistons(p):
    """Dos pistones inclinados que empujan hacia adelante."""
    for s in (-1, 1):
        x = 0.066 * s
        p.tube("Oscuro", (x, 0.170, 0.150), (x, 0.085, -0.020), 0.044, 0.044, 8)
        p.tube("Cuerpo", (x, 0.090, -0.010), (x, 0.020, -0.170), 0.022, 0.022, 8)
        p.tube("Chatarra", (x, 0.178, 0.165), (x, 0.166, 0.142), 0.052, 0.050, 8)
        p.tube("Chatarra", (x, 0.098, 0.004), (x, 0.086, -0.020), 0.052, 0.050, 8)
    p.loft("Blindaje", [((0, 0.060, -0.200), 0.092, 0.034), ((0, -0.110, -0.205), 0.098, 0.040), ((0, -0.230, -0.215), 0.080, 0.028)])
    p.loft("Metal", [((-0.075, -0.235, -0.205), 0.014, 0.016), ((0.075, -0.235, -0.205), 0.014, 0.016)], side=(0, 0, 1))


@legs("patas_reina")
def queen(p):
    """Saco de drones con pinzas de insecto."""
    p.loft("Oscuro", [((0, 0.070, 0.14), 0.034, 0.034), ((0, 0.150, 0.04), 0.080, 0.080), ((0, 0.160, -0.07), 0.070, 0.070), ((0, 0.120, -0.150), 0.026, 0.026)])
    for x, z in ((-0.040, 0.045), (0.040, 0.045), (0.0, -0.030)):
        p.tube("Chatarra", (x, 0.205, z), (x * 1.1, 0.238, z), 0.030, 0.022, 6)
    for s in (-1, 1):
        p.loft("Cuerpo", [((0.055 * s, 0.0, 0.08), 0.020, 0.018), ((0.150 * s, -0.060, 0.02), 0.018, 0.016), ((0.120 * s, -0.150, -0.140), 0.012, 0.012), ((0.060 * s, -0.200, -0.240), 0.004, 0.004)], side=(0, 0, 1))
    cuff(p, "Cuerpo", 0.09, 0.066, 0.024)


@legs("piernas_recolectoras")
def gatherer(p):
    """Caja de chatarra en la pantorrilla y pala en la punta del pie."""
    p.loft("Metal", [((0, 0.125, -0.11), 0.062, 0.050), ((0, 0.140, 0.09), 0.084, 0.070)])
    p.loft("Chatarra", [((0, 0.140, 0.085), 0.066, 0.052), ((0, 0.140, 0.125), 0.036, 0.030)])
    p.loft("Equipo", [((-0.075, 0.196, 0.01), 0.018, 0.012), ((0.075, 0.196, 0.01), 0.018, 0.012)], side=(0, 0, 1))
    sole(p, "Oscuro", -0.18, 0.10, 0.066)
    p.loft("Chatarra", [((0, -0.160, -0.225), 0.080, 0.018), ((0, -0.250, -0.235), 0.115, 0.014), ((0, -0.300, -0.190), 0.120, 0.008)])
    shin(p, "Metal", 0.044, 0.09, -0.12)
    # Tobillo: en los robots sin pierna propia, el pie quedaba suelto.
    p.tube("Oscuro", (0, 0.030, -0.04), (0, -0.010, -0.230), 0.028, 0.024, 8)


BUILDERS = ARMORS + LEGS
