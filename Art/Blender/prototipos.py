"""Los diez principales de la segunda tanda. Las partes Forma1_* y Forma2_* se muestran según el modo del turno;
Ala_*, Cola, Turbina y Pata_* las mueve Unity."""
from math import cos, sin, tau
from piezas_base import *
from robots import around, hoop, mirror, stock

SIDES = ((-1, "D"), (1, "I"))


def legs(col, hips, x, z, b=1.0, lean=0.06, claw=False, fit=None):
    """Piernas de dos segmentos con sus anclajes. b es el grosor; lean, cuánto adelanta la rodilla.
    fit ajusta las piezas a una pantorrilla distinta: (adelante o atrás, alto, escala)."""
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
        y, h, size = fit or (0.03, kz * 0.62 + 0.03, (0.95 * b, 0.95, 0.85))
        anchor("Ancla_Pierna_" + tag, col, shin, p(x + 0.053, y, h), size)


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
    """Jano: robot samurái de dos caras. En Defensa muestra la serena y abre un abanico blindado en el brazo izquierdo;
    en Ataque la careta da media vuelta, aparece el oni y las dos katanas se abren como rieles del cañón derecho."""
    col, root = fresh("jano")

    def bolt(part, at, way, r=0.010):
        at, way = Vector(at), Vector(way).normalized()
        part.tube("Metal", at - way * 0.004, at + way * 0.008, r, r * 0.8, 6)

    hips = Part("Cadera", root, (0, 0, 0.54))
    hips.loft("Oscuro", [((0, 0, 0.46), 0.060, 0.055), ((0, 0, 0.54), 0.110, 0.082), ((0, 0, 0.60), 0.082, 0.070)])
    hips.loft("Metal", [((0, 0, 0.575), 0.118, 0.092), ((0, 0, 0.605), 0.112, 0.088)])
    # Faldar: placas articuladas, con la luz entre una y otra.
    for d in (-1, 1):
        hips.loft("Luz", [((0, 0.094 * d, 0.560), 0.034, 0.006), ((0, 0.116 * d, 0.440), 0.034, 0.006)])
        for z, y, w, mat in ((0.575, 0.108, 0.050, "Cuerpo"), (0.500, 0.124, 0.056, "Cuerpo"), (0.425, 0.138, 0.060, "Equipo")):
            hips.loft(mat, [((0, y * d, z), w, 0.014), ((0, (y + 0.012) * d, z - 0.056), w + 0.004, 0.018)])
        for s in (-1, 1):
            hips.tube("Metal", (0.066 * s, 0.100 * d, 0.560), (0.074 * s, 0.140 * d, 0.400), 0.009, 0.009, 6)
    # Dos katanas de repuesto en fundas magnéticas, a la izquierda.
    hips.loft("Metal", [((0.110, 0.060, 0.600), 0.026, 0.020), ((0.178, 0.050, 0.590), 0.020, 0.034)])
    for x, z in ((0.182, 0.612), (0.194, 0.566)):
        way = Vector((0.08, 0.92, -0.38)).normalized()
        start = Vector((x, -0.030, z))
        hips.loft("Oscuro", [(start, 0.013, 0.020), (start + way * 0.46, 0.010, 0.015)])
        for k in (0.10, 0.24, 0.38):
            hips.loft("Metal", [(start + way * k, 0.016, 0.023), (start + way * (k + 0.022), 0.016, 0.023)])
        hips.loft("Luz", [(start + way * 0.462, 0.008, 0.012), (start + way * 0.470, 0.008, 0.012)])
        hips.loft("Chatarra", [(start - way * 0.014, 0.020, 0.030), (start, 0.020, 0.030)])
        hips.loft("Equipo", [(start - way * 0.120, 0.011, 0.014), (start - way * 0.014, 0.012, 0.016)])
    hips = hips.build(col)
    for s, tag in SIDES:
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.120, 0, 0.54))
        thigh.tube("Metal", p(0.070, 0, 0.54), p(0.200, 0, 0.54), 0.056)
        thigh.tube("Oscuro", p(0.196, 0, 0.54), p(0.206, 0, 0.54), 0.034, 0.030)
        thigh.loft("Oscuro", [(p(0.130, 0, 0.54), 0.038, 0.046), (p(0.165, -0.060, 0.297), 0.032, 0.038)])
        # Quijotes: dos placas gruesas que se abren hacia la rodilla, con el pistón a la vista atrás.
        thigh.loft("Cuerpo", [(p(0.146, -0.022, 0.592), 0.044, 0.050), (p(0.154, -0.036, 0.500), 0.060, 0.064), (p(0.158, -0.044, 0.462), 0.060, 0.064)])
        thigh.loft("Equipo", [(p(0.158, -0.046, 0.452), 0.054, 0.058), (p(0.166, -0.062, 0.390), 0.070, 0.070), (p(0.168, -0.066, 0.362), 0.066, 0.066)])
        thigh.tube("Metal", p(0.142, 0.052, 0.500), p(0.160, 0.030, 0.380), 0.014, 0.014, 8)
        thigh.tube("Cuerpo", p(0.142, 0.054, 0.520), p(0.150, 0.044, 0.450), 0.021, 0.021, 8)
        for z, y in ((0.545, -0.076), (0.420, -0.112)):
            bolt(thigh, p(0.180, y, z), (0, -1, 0.1))
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.165, -0.060, 0.297))
        shin.tube("Metal", p(0.115, -0.060, 0.297), p(0.220, -0.060, 0.297), 0.043)
        shin.tube("Luz", p(0.216, -0.060, 0.297), p(0.224, -0.060, 0.297), 0.018, 0.016, 8)
        shin.loft("Oscuro", [(p(0.165, -0.060, 0.297), 0.028, 0.034), (p(0.175, 0.040, 0.100), 0.023, 0.027)])
        shin.loft("Cuerpo", [(p(0.168, -0.112, 0.340), 0.026, 0.018), (p(0.170, -0.110, 0.285), 0.046, 0.030), (p(0.172, -0.062, 0.200), 0.052, 0.054), (p(0.176, 0.024, 0.112), 0.036, 0.036)])
        # Rejilla de enfriamiento en la canilla.
        for z in (0.232, 0.208, 0.184):
            shin.loft("Oscuro", [(p(0.150, -0.118 + (0.232 - z) * 0.55, z), 0.005, 0.007), (p(0.194, -0.118 + (0.232 - z) * 0.55, z), 0.005, 0.007)], side=(0, 0, 1))
        shin.tube("Metal", p(0.170, 0.010, 0.250), p(0.176, 0.070, 0.120), 0.012, 0.012, 6)
        shin = shin.build(col)
        # Pie mecánico de dos dedos, con espolón.
        foot = Part("Pie_" + tag, shin, p(0.175, 0.04, 0.09))
        foot.tube("Metal", p(0.132, 0.04, 0.090), p(0.218, 0.04, 0.090), 0.032)
        foot.loft("Cuerpo", [(p(0.176, 0.090, 0.050), 0.038, 0.032), (p(0.177, -0.030, 0.060), 0.052, 0.042), (p(0.178, -0.075, 0.044), 0.054, 0.030)])
        for x, w, long in ((0.144, 0.020, 0.185), (0.200, 0.030, 0.170)):
            foot.tube("Metal", p(x - w, -0.078, 0.036), p(x + w, -0.078, 0.036), 0.020, 0.020, 8)
            foot.loft("Oscuro", [(p(x, -0.075, 0.030), w * 0.9, 0.026), (p(x, -long, 0.016), w * 0.75, 0.014)])
            foot.loft("Equipo", [(p(x, -0.095, 0.050), w * 0.7, 0.008), (p(x, -long + 0.015, 0.030), w * 0.55, 0.006)])
        foot.loft("Oscuro", [(p(0.176, 0.080, 0.034), 0.022, 0.022), (p(0.176, 0.150, 0.010), 0.012, 0.010)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.173, 0.03, 0.214), (1.09, 0.95, 0.85))

    torso = Part("Torso", hips, (0, 0, 0.61))
    # Cintura a la vista: columna de anillos y cuatro pistones.
    for z in (0.605, 0.630, 0.655):
        torso.tube("Oscuro", (0, 0, z), (0, 0, z + 0.017), 0.072, 0.072, 10)
    torso.tube("Metal", (0, 0, 0.590), (0, 0, 0.690), 0.056, 0.056, 10)
    for x in (-0.082, 0.082):
        for y in (-0.052, 0.052):
            torso.tube("Metal", (x * 0.95, y, 0.595), (x * 1.12, y, 0.700), 0.011, 0.011, 6)
    torso.loft("Oscuro", [((0, 0, 0.670), 0.110, 0.082), ((0, 0, 0.740), 0.136, 0.092), ((0, 0, 0.90), 0.170, 0.105), ((0, 0, 0.97), 0.110, 0.080)])
    # Coraza: placas de blindaje escalonadas, media clara y media del bando, como las dos caras.
    for d in (-1, 1):
        for z0, z1, w0, w1, y in ((0.680, 0.738, 0.052, 0.060, 0.104), (0.752, 0.822, 0.064, 0.074, 0.114), (0.836, 0.944, 0.080, 0.068, 0.112)):
            for s, mat in ((-1, "Cuerpo"), (1, "Equipo")):
                p = mirror(s)
                torso.loft(mat, [(p(w0 + 0.010, (y - 0.010) * d, z0), w0, 0.026), (p((w0 + w1) / 2 + 0.010, (y + 0.006) * d, (z0 * 0.6 + z1 * 0.4)), (w0 + w1) / 2 + 0.004, 0.030), (p(w1 + 0.010, (y - 0.018) * d, z1), w1, 0.024)])
        for s in (-1, 1):
            p = mirror(s)
            bolt(torso, p(0.136, 0.143 * d, 0.866), (0, d, 0))
            bolt(torso, p(0.124, 0.143 * d, 0.782), (0, d, 0))
    # Tomas de aire sobre las clavículas.
    for s in (-1, 1):
        p = mirror(s)
        torso.loft("Metal", [(p(0.090, -0.085, 0.945), 0.038, 0.018), (p(0.095, 0.000, 0.992), 0.040, 0.020), (p(0.090, 0.085, 0.945), 0.038, 0.018)], side=(1, 0, 0))
        for y in (-0.045, -0.015, 0.015):
            torso.loft("Oscuro", [(p(0.066, y, 0.998 - abs(y) * 0.45), 0.006, 0.008), (p(0.122, y, 0.998 - abs(y) * 0.45), 0.006, 0.008)], side=(0, 1, 0))
        torso.tube("Oscuro", p(0.120, -0.070, 0.700), p(0.158, -0.050, 0.860), 0.012, 0.012, 6)
    torso = torso.build(col)
    # Reactor partido en dos. Se guarda bajo el peto que se compre.
    badge = Part("Armadura_serie_Reactor", torso, (0, -0.148, 0.840))
    badge.tube("Oscuro", (0, -0.110, 0.838), (0, -0.150, 0.838), 0.054, 0.050, 12)
    hoop(badge, "Chatarra", (0, -0.150, 0.838), 0.038, 0.050, 0.020, 12)
    badge.tube("Luz", (0, -0.140, 0.838), (0, -0.158, 0.838), 0.030, 0.024, 12)
    badge.loft("Metal", [((0, -0.156, 0.804), 0.004, 0.008), ((0, -0.156, 0.872), 0.004, 0.008)])
    badge.build(col)

    head = Part("Cabeza", torso, (0, 0, 0.98))
    head.tube("Metal", (0, 0, 0.94), (0, 0, 1.04), 0.040)
    for s in (-1, 1):
        head.tube("Oscuro", (0.050 * s, 0.030, 0.950), (0.044 * s, 0.020, 1.040), 0.011, 0.011, 6)
    # Casco facetado con cresta sensora, visera y cubrenuca de dos placas.
    head.tube("Oscuro", (0, 0, 1.170), (0, 0, 1.225), 0.146, 0.136, 8)
    head.tube("Cuerpo", (0, 0, 1.218), (0, 0, 1.285), 0.140, 0.070, 8)
    head.loft("Equipo", [((0, -0.128, 1.236), 0.020, 0.016), ((0, -0.050, 1.296), 0.024, 0.018), ((0, 0.050, 1.296), 0.024, 0.018), ((0, 0.128, 1.236), 0.020, 0.016)], side=(1, 0, 0))
    head.loft("Luz", [((0, -0.040, 1.312), 0.008, 0.006), ((0, 0.050, 1.312), 0.008, 0.006)])
    head.plate("Equipo", [(-0.112, -0.098, 1.190), (-0.074, -0.168, 1.176), (0, -0.186, 1.170), (0.074, -0.168, 1.176), (0.112, -0.098, 1.190)], 0.022, 0.92, axis=(0, 0, 1))
    for i, mat in enumerate(("Cuerpo", "Equipo")):
        r0, r1, z0, z1 = 0.146 + i * 0.026, 0.178 + i * 0.026, 1.192 - i * 0.034, 1.150 - i * 0.034
        for k in range(6):
            a, b = tau * (-0.09 + 0.68 * (k + 0.05) / 6), tau * (-0.09 + 0.68 * (k + 0.95) / 6)
            out = Vector((cos((a + b) / 2), sin((a + b) / 2), 0.7))
            head.plate(mat, [(cos(a) * r0, sin(a) * r0, z0), (cos(b) * r0, sin(b) * r0, z0), (cos(b) * r1, sin(b) * r1, z1), (cos(a) * r1, sin(a) * r1, z1)], 0.020, 0.96, axis=out)
    for s in (-1, 1):
        p = mirror(s)
        # Módulos de oído con antena.
        head.tube("Metal", p(0.120, -0.040, 1.180), p(0.176, -0.052, 1.180), 0.036, 0.030, 8)
        head.tube("Luz", p(0.172, -0.051, 1.180), p(0.182, -0.053, 1.180), 0.016, 0.014, 8)
        head.plate("Cuerpo", [p(0.150, -0.090, 1.205), p(0.200, -0.128, 1.226), p(0.212, -0.118, 1.168), p(0.166, -0.080, 1.150)], 0.020, 0.88, axis=(0.45 * s, 1, 0))
    head = head.build(col)

    # Las dos caras: la careta entera gira dentro del casco al cambiar de modo.
    mask = Part("Careta", head, (0, 0, 1.080))
    mask.loft("Oscuro", [((0, 0.085, 1.085), 0.070, 0.074), ((0, -0.085, 1.085), 0.070, 0.074)])
    mask.tube("Metal", (0, 0, 1.000), (0, 0, 1.020), 0.062, 0.062, 10)
    face = lambda y, *pts: [(x, y, z) for x, z in pts]
    # Serena: placa lisa partida al medio, visor angosto y rejilla en el mentón.
    for s in (-1, 1):
        p = mirror(s)
        mask.plate("Cuerpo", [p(0.004, -0.112, 1.172), p(0.050, -0.106, 1.168), p(0.082, -0.092, 1.118), p(0.060, -0.104, 1.104), p(0.004, -0.120, 1.110)], 0.050, 0.90, axis=(0.15 * s, -1, 0))
        mask.plate("Cuerpo", [p(0.004, -0.122, 1.080), p(0.060, -0.106, 1.074), p(0.080, -0.092, 1.082), p(0.072, -0.092, 1.036), p(0.040, -0.104, 0.990), p(0.004, -0.116, 0.986)], 0.050, 0.90, axis=(0.15 * s, -1, 0))
        mask.loft("Luz", [(p(0.010, -0.126, 1.090), 0.006, 0.007), (p(0.066, -0.110, 1.092), 0.006, 0.006)], side=(0, 1, 0))
        mask.loft("Metal", [(p(0.076, -0.074, 1.120), 0.012, 0.018), (p(0.072, -0.074, 1.020), 0.012, 0.018)])
        for k in range(2):
            mask.loft("Oscuro", [(p(0.016 + 0.014 * k, -0.146, 1.030), 0.004, 0.005), (p(0.015 + 0.012 * k, -0.140, 1.004), 0.004, 0.005)])
    mask.loft("Equipo", [((0, -0.140, 1.166), 0.008, 0.008), ((0, -0.146, 1.120), 0.012, 0.010)])
    # Oni: ceño de blindaje, mandíbula mecánica con colmillos y cuernos.
    mask.plate("Equipo", face(0.104, (-0.060, 1.170), (0.060, 1.170), (0.086, 1.112), (0.078, 1.056), (0.040, 1.044), (-0.040, 1.044), (-0.078, 1.056), (-0.086, 1.112)), 0.062, 0.84, axis=(0, 1, 0))
    mask.loft("Oscuro", [((-0.062, 0.122, 1.026), 0.018, 0.016), ((0, 0.134, 1.022), 0.020, 0.020), ((0.062, 0.122, 1.026), 0.018, 0.016)], side=(0, 0, 1))
    mask.plate("Metal", face(0.112, (-0.076, 1.030), (-0.050, 1.006), (0.050, 1.006), (0.076, 1.030), (0.062, 0.982), (0.030, 0.964), (-0.030, 0.964), (-0.062, 0.982)), 0.070, 0.88, axis=(0, 1, 0))
    mask.loft("Equipo", [((0, 0.136, 1.110), 0.010, 0.010), ((0, 0.152, 1.066), 0.020, 0.014)])
    for s in (-1, 1):
        mask.loft("Metal", [((0.006 * s, 0.150, 1.112), 0.015, 0.013), ((0.052 * s, 0.146, 1.142), 0.013, 0.015), ((0.090 * s, 0.112, 1.170), 0.006, 0.006)], side=(0, 1, 0))
        mask.loft("Luz", [((0.018 * s, 0.142, 1.092), 0.006, 0.007), ((0.064 * s, 0.134, 1.114), 0.007, 0.011)], side=(0, 1, 0))
        mask.tube("Metal", (0.066 * s, 0.100, 1.030), (0.098 * s, 0.096, 1.030), 0.020, 0.018, 8)
        mask.tube("Cuerpo", (0.044 * s, 0.150, 1.000), (0.050 * s, 0.158, 1.054), 0.011, 0.001, 4)
        for x in (0.012, 0.030):
            mask.tube("Cuerpo", (x * s, 0.144, 1.044), (x * s, 0.148, 1.016), 0.009, 0.002, 4)
        mask.tube("Chatarra", (0.046 * s, 0.120, 1.150), (0.074 * s, 0.158, 1.196), 0.018, 0.013, 6)
        mask.tube("Chatarra", (0.073 * s, 0.157, 1.194), (0.070 * s, 0.168, 1.262), 0.013, 0.001, 6)
    mask.build(col, 0.003)

    # Cresta: media luna en Defensa, cuernos altos en Ataque.
    crest = Part("Forma1_Luna", head, (0, -0.140, 1.215))
    crest.tube("Metal", (0, -0.125, 1.222), (0, -0.166, 1.222), 0.024, 0.020, 8)
    span = 10
    for i in range(span):
        a, b = 0.14 + 0.72 * i / span, 0.14 + 0.72 * (i + 1) / span
        thick = lambda t: 0.004 + 0.034 * sin(tau / 2 * (t - 0.14) / 0.72)
        crest.plate("Chatarra", [around((0, 0, 1.316), 0.094 - thick(a), a, -0.156), around((0, 0, 1.316), 0.094, a, -0.156), around((0, 0, 1.316), 0.094, b, -0.156), around((0, 0, 1.316), 0.094 - thick(b), b, -0.156)], 0.018, 1.0, axis=(0, 1, 0))
    crest.build(col, 0)
    for s, tag in SIDES:
        p = mirror(s)
        horn = Part("Forma2_Cuerno_" + tag, head, p(0.030, -0.140, 1.220))
        horn.tube("Metal", p(0.018, -0.130, 1.222), p(0.040, -0.166, 1.230), 0.022, 0.018, 8)
        horn.plate("Chatarra", [p(0.012, -0.156, 1.204), p(0.050, -0.160, 1.225), p(0.112, -0.160, 1.290), p(0.128, -0.160, 1.370), p(0.108, -0.160, 1.450), p(0.090, -0.160, 1.375), p(0.066, -0.160, 1.310), p(0.012, -0.156, 1.244)], 0.022, 0.86, axis=(0, 1, 0))
        horn.build(col)

    # Mochila con dos aletas rígidas, eco de los estandartes. Deja lugar a la armadura que se compre.
    back = Part("Armadura_serie_Mochila", torso, (0, 0.130, 0.850))
    back.loft("Metal", [((0, 0.140, 0.720), 0.080, 0.026), ((0, 0.160, 0.820), 0.100, 0.040), ((0, 0.145, 0.920), 0.080, 0.030)])
    for s, mat, mark in ((-1, "Cuerpo", "Equipo"), (1, "Equipo", "Cuerpo")):
        p = mirror(s)
        back.tube("Oscuro", p(0.055, 0.170, 0.760), p(0.060, 0.180, 0.690), 0.032, 0.040, 8)
        back.tube("Luz", p(0.060, 0.180, 0.692), p(0.061, 0.181, 0.684), 0.030, 0.026, 8)
        back.tube("Metal", p(0.050, 0.180, 0.880), p(0.110, 0.196, 0.940), 0.026, 0.022, 8)
        back.plate(mat, [p(0.090, 0.196, 0.900), p(0.142, 0.196, 0.930), p(0.262, 0.210, 1.340), p(0.196, 0.210, 1.390), p(0.150, 0.206, 1.240)], 0.026, 0.88, axis=(0, 1, 0))
        back.plate("Luz", [p(0.150, 0.186, 1.030), p(0.164, 0.186, 1.030), p(0.216, 0.194, 1.220), p(0.198, 0.194, 1.220)], 0.012, 0.95, axis=(0, 1, 0))
        back.plate(mark, [p(0.190, 0.192, 1.262), p(0.232, 0.192, 1.248), p(0.248, 0.196, 1.310), p(0.204, 0.196, 1.330)], 0.014, 0.9, axis=(0, 1, 0))
    back.build(col)

    made = arms(col, torso, 0.200, 0.88, 1.1, guns=False)
    for s, tag in SIDES:
        arm, fore, p, ex, ez = made[tag]
        # Hombrera de tres placas gruesas con bulones.
        pad = Part("Armadura_serie_Hombro_" + tag, arm, p(0.250, 0, 0.960))
        pad.loft("Metal", [(p(0.215, 0, 0.972), 0.018, 0.070), (p(0.300, 0, 0.984), 0.020, 0.096)])
        for i, mat in enumerate(("Cuerpo", "Cuerpo", "Equipo")):
            x, z = 0.310 + i * 0.014, 0.998 - i * 0.070
            pad.loft(mat, [(p(x, 0, z), 0.014, 0.088 + i * 0.006), (p(x + 0.020, 0, z - 0.030), 0.018, 0.104 + i * 0.004), (p(x + 0.022, 0, z - 0.060), 0.015, 0.098 + i * 0.004)])
            for y in (-0.066, 0.066):
                bolt(pad, p(x + 0.036, y, z - 0.032), (s, 0, 0), 0.012)
        pad.loft("Luz", [(p(0.344, -0.030, 0.896), 0.006, 0.006), (p(0.344, 0.030, 0.896), 0.006, 0.006)])
        pad.build(col)
        # Codo con pistón y mano de tres dedos.
        guard = Part("Brazal_" + tag, fore, p(ex, -0.05, ez))
        guard.tube("Metal", p(ex + 0.030, 0.070, ez + 0.020), p(ex + 0.036, -0.080, ez - 0.006), 0.011, 0.011, 6)
        guard.loft("Equipo", [(p(ex, -0.112, ez - 0.014), 0.038, 0.042), (p(ex, -0.140, ez - 0.018), 0.036, 0.040)])
        for dx in (-0.018, 0, 0.018):
            guard.loft("Metal", [(p(ex + dx, -0.205, ez - 0.022), 0.008, 0.010), (p(ex + dx, -0.240, ez - 0.034), 0.008, 0.009), (p(ex + dx, -0.236, ez - 0.062), 0.007, 0.007)])
        guard.build(col)

        if s > 0:
            # Defensa: abanico blindado al frente del brazo izquierdo, abierto hacia arriba como un escudo.
            fan = Part("Forma1_Abanico", fore, p(ex, -0.240, ez - 0.040))
            right, up, out = Vector((0.94, 0.34, 0)).normalized(), Vector((0, -0.10, 1)).normalized(), Vector((0.34, -0.94, -0.09)).normalized()
            hub = Vector((ex + 0.010, -0.275, ez - 0.075))
            spot = lambda r, a, d=0.0: hub + right * (sin(a) * r) + up * (cos(a) * r) + out * d
            ribs = 7
            angle = lambda i: 0.10 + 1.12 * (2 * i / ribs - 1)
            for i in range(ribs):
                a, b, gap = angle(i), angle(i + 1), 0.018
                fan.plate("Cuerpo" if i % 2 else "Equipo", [spot(0.105, a + gap), spot(0.300, a + gap), spot(0.322, (a + b) / 2), spot(0.300, b - gap), spot(0.105, b - gap)], 0.024, 0.92, axis=out)
                fan.plate("Luz", [spot(0.318, a + gap), spot(0.334, a + gap), spot(0.356, (a + b) / 2), spot(0.334, b - gap), spot(0.318, b - gap), spot(0.340, (a + b) / 2)], 0.012, 1.0, axis=out)
            for i in range(ribs + 1):
                fan.tube("Metal", spot(0.02, angle(i), -0.004), spot(0.312, angle(i), -0.004), 0.012, 0.007, 6)
            fan.tube("Metal", hub - out * 0.030, hub + out * 0.024, 0.042, 0.036, 10)
            fan.tube("Chatarra", hub + out * 0.022, hub + out * 0.032, 0.022, 0.018, 10)
            fan.tube("Metal", p(ex, -0.190, ez - 0.034), hub, 0.022, 0.022, 8)
            fan.build(col, 0.003)
            continue

        # Arma de serie: cañón de rieles sobre el antebrazo derecho. Las dos katanas son los rieles.
        gz = ez + 0.074
        gun = Part("Arma_serie", fore, p(ex, -0.040, gz))
        gun.loft("Metal", [(p(ex, 0.040, gz - 0.034), 0.022, 0.022), (p(ex, -0.110, gz - 0.040), 0.024, 0.022)])
        gun.loft("Cuerpo", [(p(ex, 0.085, gz), 0.022, 0.026), (p(ex, 0.030, gz), 0.034, 0.042), (p(ex, -0.110, gz), 0.034, 0.042), (p(ex, -0.150, gz), 0.026, 0.034)])
        gun.loft("Equipo", [(p(ex, -0.020, gz), 0.038, 0.030), (p(ex, -0.080, gz), 0.038, 0.030)])
        gun.tube("Oscuro", p(ex, -0.140, gz), p(ex, -0.255, gz), 0.018, 0.016, 8)
        gun.tube("Luz", p(ex, -0.250, gz), p(ex, -0.262, gz), 0.012, 0.010, 8)
        gun.tube("Chatarra", p(ex, -0.150, gz), p(ex, -0.164, gz), 0.046, 0.046, 8)
        gun = gun.build(col)

        def katana(part, start, way, lift, bend=1.0):
            """Hoja curva desde start hacia way (-1 al frente, 1 atrás), con el filo encendido del lado de lift."""
            curve = [(0.0, 0.0), (0.14, 0.002), (0.28, 0.010), (0.40, 0.024), (0.49, 0.044)]
            x, y, z = start
            for (d0, c0), (d1, c1) in zip(curve, curve[1:]):
                tip = d1 == 0.49
                near = lambda d, c, h: (x, y + d * way, z + (c * bend + h) * lift)
                part.plate("Cuerpo", [near(d0, c0, 0), near(d1, c1, 0.018 if tip else 0), near(d1, c1, 0.020 if tip else 0.022), near(d0, c0, 0.022)], 0.016, 1.0)
                part.plate("Luz", [near(d0, c0, 0.021), near(d1, c1, 0.019 if tip else 0.021), near(d1, c1, 0.023 if tip else 0.032), near(d0, c0, 0.032)], 0.009, 1.0)

        # En Defensa van plegadas hacia atrás; en Ataque se abren y el disparo sale entre las dos.
        folded = Part("Forma1_Hojas", gun, p(ex, 0.050, gz))
        for lift in (-1, 1):
            katana(folded, p(ex + 0.008 * lift, 0.060, gz + 0.006 * lift), 1, lift, 0.25)
        folded.tube("Metal", p(ex - 0.030, 0.062, gz), p(ex + 0.030, 0.062, gz), 0.024, 0.024, 8)
        folded.build(col, 0)
        rails = Part("Forma2_Hojas", gun, p(ex, -0.150, gz))
        for lift in (-1, 1):
            katana(rails, p(ex, -0.150, gz + 0.022 * lift), -1, lift)
        for y in (-0.205, -0.290, -0.375):
            for lift in (-1, 1):
                rails.loft("Metal", [(p(ex, y, gz + 0.018 * lift), 0.017, 0.014), (p(ex, y, gz + 0.046 * lift), 0.015, 0.012)])
            for side in (-1, 1):
                rails.loft("Equipo", [(p(ex + 0.017 * side, y, gz - 0.040), 0.004, 0.009), (p(ex + 0.017 * side, y, gz + 0.040), 0.004, 0.009)])
        rails.tube("Luz", p(ex, -0.258, gz), p(ex, -0.400, gz), 0.008, 0.004, 6)
        rails.build(col, 0)
        anchor("Ancla_Arma", col, fore, p(ex, -0.12, ez - 0.010), (0.98, 0.98, 0.98))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.78), (0.95, 1.08, 1.0))
    sockets(col, torso, ((0, -0.160, 0.800), (0.95, 0.95, 0.95), (0, 0, 0)))
    return root


def build_goshawk():
    """Azor: dos cuerpos completos. Forma1 es un caza a reacción; Forma2, un ave de presa con el rifle en el lomo.
    Lo que está en los dos lleva _F2 en el segundo."""
    col, root = fresh("azor")
    raptor(col, anchor("Forma2_Tirador", col, root, (0, 0, 0.62)))
    for obj in col.objects:
        if obj.name.startswith(("Ancla_", "Arma_serie", "Torso", "Ala_")):
            obj.name += "_F2"
    jet(col, anchor("Forma1_Avion", col, root, (0, 0, 0.75)))
    return root


def jet(col, root):
    """Caza de alas en flecha, con un arma igual colgada de cada ala. Pico, monóculo, cresta, plumas y garras son los del ave."""
    hull = Part("Torso", root, (0, 0, 0.75))
    hull.loft("Cuerpo", [((0, -0.480, 0.735), 0.010, 0.008), ((0, -0.360, 0.742), 0.046, 0.034), ((0, -0.160, 0.755), 0.080, 0.056), ((0, 0.100, 0.760), 0.095, 0.058), ((0, 0.300, 0.755), 0.075, 0.046)])
    hull.loft("Oscuro", [((0, -0.300, 0.715), 0.040, 0.022), ((0, -0.050, 0.705), 0.080, 0.030), ((0, 0.260, 0.715), 0.070, 0.030)])
    # Morro de pico curvo, con el monóculo a la derecha y el otro ojo a la izquierda.
    hull.loft("Metal", [((0, -0.385, 0.744), 0.044, 0.034), ((0, -0.460, 0.742), 0.028, 0.026), ((0, -0.515, 0.722), 0.014, 0.016), ((0, -0.532, 0.682), 0.003, 0.004)])
    hull.loft("Oscuro", [((0, -0.370, 0.712), 0.030, 0.010), ((0, -0.460, 0.704), 0.010, 0.007)])
    hull.tube("Metal", (-0.056, -0.260, 0.766), (-0.056, -0.350, 0.762), 0.022, 0.025)
    hull.tube("Oscuro", (-0.056, -0.340, 0.762), (-0.056, -0.385, 0.760), 0.028, 0.033)
    hull.tube("Luz", (-0.056, -0.377, 0.760), (-0.056, -0.395, 0.760), 0.025, 0.019)
    hull.tube("Luz", (0.038, -0.352, 0.758), (0.056, -0.360, 0.757), 0.012, 0.009, 8)
    # Abanico de plumas entre los motores.
    for k in range(-2, 3):
        top, low = Vector((k * 0.018, 0.290, 0.785)), Vector((k * 0.062, 0.560 - abs(k) * 0.035, 0.775))
        wide = Vector((0.020, 0, 0))
        hull.plate("Equipo" if k % 2 else "Cuerpo", [top - wide * 0.7, top.lerp(low, 0.72) - wide * 1.4, low, top.lerp(low, 0.72) + wide * 1.4, top + wide * 0.7], 0.012 + 0.004 * (k % 2), 0.88, axis=(0, 0, 1))
    tag_of, claws = {-1: "D", 1: "I"}, []
    # Cabina y lomo.
    hull.loft("Luz", [((0, -0.320, 0.775), 0.014, 0.008), ((0, -0.230, 0.810), 0.034, 0.022), ((0, -0.110, 0.822), 0.026, 0.014)])
    hull.loft("Equipo", [((0, -0.125, 0.818), 0.032, 0.018), ((0, 0.060, 0.826), 0.030, 0.016), ((0, 0.300, 0.802), 0.014, 0.010)])
    for s in (-1, 1):
        p = mirror(s)
        # Ceño y cresta del ave, a los costados de la cabina.
        hull.plate("Equipo", [p(0.012, -0.420, 0.762), p(0.050, -0.345, 0.784), p(0.082, -0.225, 0.812), p(0.040, -0.285, 0.800)], 0.014, 0.88, axis=(0.4 * s, 0, 1))
        for k in range(3):
            x, y = 0.044 + k * 0.016, -0.215 + k * 0.020
            hull.plate("Cuerpo" if k == 1 else "Equipo", [p(x - 0.008, y, 0.808 - k * 0.010), p(x + 0.012, y, 0.804 - k * 0.010), p(x + 0.034, y + 0.130, 0.850 - k * 0.018), p(x + 0.040, y + 0.235 - k * 0.030, 0.878 - k * 0.024), p(x + 0.012, y + 0.130, 0.854 - k * 0.018)], 0.012, 0.86, axis=(0.5 * s, 0, 1))
        # Garras recogidas contra la panza; las reemplazan las piernas del hangar.
        claw = Part("Pierna_serie_" + tag_of[s], root, p(0.062, 0.040, 0.690))
        claw.loft("Oscuro", [(p(0.060, -0.040, 0.690), 0.020, 0.018), (p(0.064, 0.110, 0.664), 0.015, 0.015)])
        claw.loft("Equipo", [(p(0.062, -0.030, 0.672), 0.018, 0.008), (p(0.064, 0.080, 0.652), 0.015, 0.008)])
        for dx in (-0.030, 0, 0.030):
            claw.loft("Cuerpo", [(p(0.064 + dx * 0.4, 0.100, 0.662), 0.011, 0.012), (p(0.066 + dx, 0.180, 0.652), 0.009, 0.010)])
            claw.loft("Metal", [(p(0.066 + dx, 0.175, 0.652), 0.008, 0.009), (p(0.066 + dx * 1.2, 0.232, 0.622), 0.002, 0.003)])
        claws.append(claw)
        # Toma de aire y motor.
        hull.loft("Cuerpo", [(p(0.115, -0.130, 0.745), 0.036, 0.046), (p(0.125, 0.080, 0.745), 0.044, 0.050), (p(0.105, 0.300, 0.750), 0.046, 0.046)])
        hull.loft("Oscuro", [(p(0.115, -0.142, 0.745), 0.028, 0.038), (p(0.115, -0.120, 0.745), 0.028, 0.038)])
        hull.tube("Metal", p(0.100, 0.290, 0.750), p(0.100, 0.375, 0.750), 0.050, 0.040)
        hull.tube("Luz", p(0.100, 0.360, 0.750), p(0.100, 0.390, 0.750), 0.032, 0.024)
        # Derivas inclinadas y timones.
        hull.plate("Cuerpo", [p(0.085, 0.130, 0.790), p(0.165, 0.310, 0.985), p(0.172, 0.385, 0.985), p(0.105, 0.350, 0.780)], 0.022, 0.86, axis=(1, 0, -0.4 * s))
        hull.plate("Equipo", [p(0.146, 0.262, 0.938), p(0.168, 0.310, 0.992), p(0.176, 0.390, 0.992), p(0.156, 0.376, 0.930)], 0.030, 0.9, axis=(1, 0, -0.4 * s))
        hull.plate("Cuerpo", [p(0.120, 0.270, 0.750), p(0.290, 0.400, 0.745), p(0.290, 0.455, 0.745), p(0.120, 0.380, 0.750)], 0.018, 0.86, axis=(0, 0, 1))
        hull.plate("Metal", [p(0.050, -0.330, 0.735), p(0.150, -0.225, 0.730), p(0.150, -0.190, 0.730), p(0.070, -0.230, 0.735)], 0.014, 0.86, axis=(0, 0, 1))
    hull = hull.build(col)
    for claw in claws:
        claw.parent = hull
        claw.build(col)
    for s, tag in SIDES:
        p = mirror(s)
        wing = Part("Ala_" + tag, hull, p(0.130, 0.08, 0.750))
        wing.plate("Cuerpo", [p(0.130, -0.110, 0.752), p(0.500, 0.170, 0.742), p(0.500, 0.250, 0.742), p(0.300, 0.235, 0.746), p(0.130, 0.270, 0.752)], 0.030, 0.88, axis=(0, 0, 1))
        wing.plate("Equipo", [p(0.150, -0.105, 0.754), p(0.500, 0.160, 0.744), p(0.500, 0.195, 0.744), p(0.150, -0.035, 0.754)], 0.036, 0.92, axis=(0, 0, 1))
        wing.plate("Equipo", [p(0.495, 0.150, 0.735), p(0.520, 0.215, 0.835), p(0.520, 0.265, 0.835), p(0.500, 0.265, 0.735)], 0.018, 0.86, axis=(1, 0, -0.2 * s))
        # Plumas en el borde de atrás, las mismas que el ave lleva plegadas.
        for i in range(5):
            x = 0.205 + i * 0.066
            top, low = Vector(p(x, 0.205, 0.746)), Vector(p(x + 0.040 + i * 0.006, 0.395 - abs(i - 2) * 0.012, 0.738))
            wide = Vector((0.030, 0, 0))
            wing.plate("Equipo" if i % 2 else "Cuerpo", [top - wide, top.lerp(low, 0.65) - wide, low, top.lerp(low, 0.65) + wide, top + wide], 0.014 + 0.004 * (i % 2), 0.88, axis=(0, 0, 1))
        for x, y in ((0.440, 0.170),):
            wing.loft("Metal", [(p(x, y + 0.02, 0.735), 0.010, 0.016), (p(x, y + 0.09, 0.735), 0.010, 0.016)])
            wing.tube("Oscuro", p(x, y - 0.070, 0.710), p(x, y + 0.130, 0.710), 0.019, 0.019, 8)
            wing.tube("Luz", p(x, y - 0.110, 0.710), p(x, y - 0.068, 0.710), 0.004, 0.018, 8)
        wing.build(col)
        anchor("Ancla_Pierna_" + tag, col, hull, p(0.105, 0.150, 0.650), (0.56, 0.62, 0.56))
    for s, tag, twin in ((-1, "D", ""), (1, "I", "_I")):
        p = mirror(s)
        pylon = Part("Pilon_" + tag, hull, p(0.320, 0.080, 0.735))
        pylon.loft("Oscuro", [(p(0.320, 0.090, 0.745), 0.012, 0.070), (p(0.320, 0.060, 0.640), 0.014, 0.050)])
        pylon = pylon.build(col)
        gun = Part("Arma_serie" + twin, pylon, p(0.320, 0.040, 0.625))
        gun.loft("Cuerpo", [(p(0.320, 0.150, 0.625), 0.018, 0.018), (p(0.320, 0.060, 0.625), 0.034, 0.034), (p(0.320, -0.080, 0.622), 0.030, 0.030)])
        gun.loft("Equipo", [(p(0.320, 0.030, 0.625), 0.036, 0.036), (p(0.320, 0.000, 0.625), 0.036, 0.036)])
        for dx in (-0.013, 0.013):
            gun.tube("Oscuro", p(0.320 + dx, -0.070, 0.620), p(0.320 + dx, -0.230, 0.618), 0.009, 0.008, 8)
            gun.tube("Luz", p(0.320 + dx, -0.225, 0.618), p(0.320 + dx, -0.238, 0.618), 0.006, 0.005, 6)
        gun.build(col)
        anchor("Ancla_Arma" + twin, col, pylon, p(0.320, 0.030, 0.605), (0.52, 0.52, 0.52))
    anchor("Ancla_Armadura", col, hull, (0, 0.05, 0.75), (0.55, 0.90, 0.60))
    # El peto cubre el lomo detrás de la cabina; las hombreras van sobre las alas.
    sockets(col, hull, ((0, 0.055, 0.835), (0.46, 0.50, 0.60), (-88, 0, 0)), ((0.265, 0.120, 0.782), (0.55, 0.75, 0.50), (0, -62, 0)), ((0, 0.250, 0.800), (0.42, 0.45, 0.42), (84, 0, 0)))


def raptor(col, root):
    """Francotirador: ave de presa posada, con las alas del avión plegadas. El arma es parte del lomo: va hundida
    en un canal entre las alas y el caño sale entre las plumas de la cresta; una estaca atrás la clava al piso."""
    hips = Part("Cadera", root, (0, 0.06, 0.64))
    hips.loft("Oscuro", [((0, 0.190, 0.640), 0.045, 0.040), ((0, 0.060, 0.650), 0.095, 0.070), ((0, -0.060, 0.700), 0.075, 0.060)])
    # Estaca de apoyo: el tercer punto fijo para tirar.
    hips.tube("Metal", (0, 0.170, 0.640), (0, 0.330, 0.250), 0.030, 0.022, 8)
    hips.tube("Oscuro", (0, 0.320, 0.275), (0, 0.405, 0.070), 0.015, 0.013, 8)
    hips.tube("Equipo", (0, 0.300, 0.325), (0, 0.330, 0.250), 0.030, 0.030, 8)
    hips.loft("Cuerpo", [((0, 0.385, 0.120), 0.030, 0.012), ((0, 0.410, 0.060), 0.045, 0.014), ((0, 0.440, 0.004), 0.008, 0.004)])
    hips = hips.build(col)

    # Patas de rapaz: muslo emplumado, rodilla adelante, talón atrás y garras que agarran el piso.
    for s, tag in SIDES:
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.100, 0.040, 0.640))
        thigh.tube("Metal", p(0.060, 0.040, 0.640), p(0.165, 0.040, 0.640), 0.046)
        thigh.loft("Cuerpo", [(p(0.120, 0.060, 0.690), 0.036, 0.050), (p(0.132, 0.010, 0.590), 0.052, 0.078), (p(0.142, -0.060, 0.470), 0.036, 0.048), (p(0.148, -0.095, 0.400), 0.018, 0.018)])
        thigh.plate("Equipo", [p(0.182, 0.070, 0.660), p(0.194, -0.030, 0.600), p(0.182, -0.090, 0.450), p(0.186, 0.020, 0.520)], 0.016, 0.86, axis=(1, 0, 0.15 * s))
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.148, -0.085, 0.420))
        shin.tube("Metal", p(0.112, -0.085, 0.420), p(0.184, -0.085, 0.420), 0.032)
        shin.loft("Oscuro", [(p(0.148, -0.080, 0.420), 0.020, 0.026), (p(0.152, 0.085, 0.215), 0.016, 0.020)])
        shin.loft("Cuerpo", [(p(0.148, -0.105, 0.395), 0.024, 0.020), (p(0.150, -0.030, 0.310), 0.030, 0.026), (p(0.152, 0.060, 0.215), 0.018, 0.018)])
        shin.loft("Cuerpo", [(p(0.152, 0.070, 0.235), 0.016, 0.020), (p(0.154, 0.150, 0.290), 0.004, 0.005)])
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.152, 0.085, 0.215))
        foot.tube("Metal", p(0.120, 0.085, 0.215), p(0.184, 0.085, 0.215), 0.027)
        foot.loft("Oscuro", [(p(0.152, 0.085, 0.215), 0.018, 0.020), (p(0.152, 0.010, 0.050), 0.018, 0.022)])
        foot.loft("Equipo", [(p(0.152, 0.050, 0.185), 0.022, 0.012), (p(0.152, -0.008, 0.075), 0.020, 0.012)])
        for dx, reach in ((-0.075, -0.115), (0, -0.155), (0.075, -0.115), (0.010, 0.120)):
            base, mid, tip = p(0.152 + dx * 0.2, 0.005, 0.045), p(0.152 + dx * 0.8, reach * 0.62, 0.048), p(0.152 + dx * 1.15, reach, 0.004)
            foot.loft("Cuerpo", [(base, 0.018, 0.020), (mid, 0.014, 0.016)])
            foot.loft("Metal", [(mid, 0.012, 0.015), (tip, 0.003, 0.004)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.152, 0.005, 0.240), (0.95, 1.00, 0.95))

    torso = Part("Torso", hips, (0, 0.040, 0.700))
    torso.loft("Cuerpo", [((0, 0.290, 0.690), 0.040, 0.030), ((0, 0.140, 0.755), 0.108, 0.070), ((0, -0.040, 0.820), 0.146, 0.092), ((0, -0.160, 0.865), 0.096, 0.064)], cut=0.45)
    torso.loft("Oscuro", [((0, 0.200, 0.690), 0.055, 0.030), ((0, 0.000, 0.745), 0.090, 0.050), ((0, -0.130, 0.800), 0.070, 0.050)])
    # Pechera de plumas en punta, de tres filas.
    for row in range(3):
        y, z, n = -0.198 + row * 0.050, 0.862 - row * 0.062, 3 - row % 2
        for k in range(n):
            x = (k - (n - 1) / 2) * 0.062
            torso.plate("Equipo" if row == 1 else "Cuerpo", [(x - 0.030, y, z), (x + 0.030, y, z), (x + 0.024, y + 0.018, z - 0.058), (x, y + 0.024, z - 0.092), (x - 0.024, y + 0.018, z - 0.058)], 0.018, 0.84, axis=(0, -1, -0.3))
    torso.tube("Metal", (0, -0.190, 0.868), (0, -0.222, 0.862), 0.026, 0.022, 10)
    torso.tube("Luz", (0, -0.215, 0.863), (0, -0.230, 0.860), 0.016, 0.012, 10)
    for s in (-1, 1):
        p = mirror(s)
        # Motores del avión, ahora apagados a los costados de la cola.
        torso.tube("Metal", p(0.070, 0.200, 0.725), p(0.074, 0.315, 0.690), 0.040, 0.034)
        torso.tube("Luz", p(0.074, 0.305, 0.693), p(0.075, 0.326, 0.687), 0.025, 0.019)
        # Alerones que suben desde el lomo y abrazan el arma; atrás se vuelven las derivas del avión.
        torso.plate("Cuerpo", [p(0.120, -0.150, 0.865), p(0.074, -0.165, 0.975), p(0.066, -0.060, 1.040), p(0.070, 0.120, 1.030), p(0.082, 0.240, 0.960), p(0.105, 0.230, 0.800), p(0.140, 0.040, 0.860)], 0.034, 0.86, axis=(1, 0, 0.55 * s))
        torso.plate("Equipo", [p(0.086, -0.150, 0.968), p(0.074, -0.055, 1.046), p(0.076, 0.110, 1.038), p(0.092, 0.050, 0.985), p(0.098, -0.080, 0.960)], 0.040, 0.90, axis=(1, 0, 0.55 * s))
        torso.plate("Cuerpo", [p(0.074, 0.120, 0.900), p(0.116, 0.300, 1.060), p(0.122, 0.375, 1.040), p(0.080, 0.270, 0.780)], 0.022, 0.86, axis=(1, 0, -0.25 * s))
        torso.plate("Equipo", [p(0.103, 0.248, 1.010), p(0.118, 0.302, 1.068), p(0.125, 0.380, 1.047), p(0.110, 0.340, 0.975)], 0.030, 0.9, axis=(1, 0, -0.25 * s))
        # Conductos: la energía de los motores alimenta el arma.
        torso.tube("Metal", p(0.066, 0.225, 0.770), p(0.040, 0.190, 0.940), 0.017, 0.015, 8)
        torso.tube("Luz", p(0.060, 0.219, 0.810), p(0.050, 0.205, 0.875), 0.021, 0.021, 8)
    # Canal del arma y apoyo del caño, que nace del cuello.
    torso.loft("Oscuro", [((0, 0.280, 0.800), 0.040, 0.050), ((0, 0.120, 0.900), 0.066, 0.066), ((0, -0.080, 0.925), 0.066, 0.056), ((0, -0.170, 0.910), 0.044, 0.040)])
    torso.loft("Cuerpo", [((0, -0.110, 0.955), 0.050, 0.022), ((0, -0.190, 0.968), 0.032, 0.022), ((0, -0.245, 0.985), 0.016, 0.010)])
    torso.tube("Metal", (0, -0.130, 0.880), (0, -0.230, 0.915), 0.044, 0.036)
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, -0.210, 0.870))
    head.loft("Cuerpo", [((0, -0.120, 0.880), 0.036, 0.030), ((0, -0.215, 0.895), 0.062, 0.050), ((0, -0.320, 0.880), 0.044, 0.036)], cut=0.45)
    head.loft("Metal", [((0, -0.305, 0.883), 0.034, 0.030), ((0, -0.385, 0.873), 0.020, 0.022), ((0, -0.425, 0.837), 0.010, 0.012), ((0, -0.430, 0.803), 0.003, 0.004)])
    head.loft("Oscuro", [((0, -0.290, 0.850), 0.026, 0.010), ((0, -0.375, 0.837), 0.010, 0.007)])
    for s in (-1, 1):
        p = mirror(s)
        # Ceño fruncido.
        head.plate("Equipo", [p(0.018, -0.345, 0.911), p(0.062, -0.265, 0.927), p(0.086, -0.140, 0.955), p(0.030, -0.200, 0.947)], 0.016, 0.88, axis=(0.35 * s, 0, 1))
    head.tube("Luz", (0.040, -0.268, 0.897), (0.062, -0.276, 0.896), 0.014, 0.011, 8)
    # Monóculo de mira sobre el ojo derecho.
    head.tube("Metal", (-0.062, -0.180, 0.905), (-0.062, -0.300, 0.901), 0.026, 0.030)
    head.tube("Oscuro", (-0.062, -0.290, 0.901), (-0.062, -0.345, 0.899), 0.034, 0.040)
    head.tube("Luz", (-0.062, -0.335, 0.899), (-0.062, -0.355, 0.898), 0.031, 0.024)
    # Cresta partida al medio: por ahí pasa el caño.
    for s in (-1, 1):
        p = mirror(s)
        for k in range(3):
            x, back, z = 0.030 + k * 0.016, 0.070 - k * 0.035, 1.052 - k * 0.030
            head.plate("Cuerpo" if k == 1 else "Equipo", [p(x - 0.010, -0.225, 0.968 - k * 0.006), p(x + 0.012, -0.225, 0.966 - k * 0.006), p(x + 0.030, -0.080, z - 0.012), p(x + 0.026, back, z), p(x + 0.004, -0.080, z - 0.004)], 0.012, 0.86, axis=(0.5 * s, 0, 1))
    head.build(col)

    # Alas del avión, plegadas: un hombro de placas y las plumas largas hacia atrás.
    for s, tag in SIDES:
        p = mirror(s)
        wing = Part("Ala_" + tag, torso, p(0.120, -0.060, 0.870))
        wing.tube("Metal", p(0.090, -0.060, 0.865), p(0.165, -0.060, 0.865), 0.044)
        for i in range(5):
            top, low = Vector(p(0.158 + i * 0.006, 0.000 + i * 0.042, 0.860 - i * 0.022)), Vector(p(0.300 - i * 0.022, 0.330 + i * 0.062, 0.330 + i * 0.058))
            along = (low - top).normalized()
            wide = Vector((0, along.z, -along.y)).normalized() * 0.036
            wing.plate("Equipo" if i % 2 else "Cuerpo", [top - wide, top.lerp(low, 0.60) - wide * 1.15, low, top.lerp(low, 0.60) + wide * 1.15, top + wide], 0.016 + 0.004 * (i % 2), 0.88, axis=(1, 0, 0.25 * s))
        wing.plate("Cuerpo", [p(0.166, -0.150, 0.850), p(0.176, -0.050, 0.945), p(0.200, 0.140, 0.890), p(0.214, 0.200, 0.740), p(0.196, 0.040, 0.690), p(0.176, -0.090, 0.740)], 0.034, 0.84, axis=(1, 0, 0.15 * s))
        wing.plate("Equipo", [p(0.176, -0.150, 0.856), p(0.186, -0.050, 0.950), p(0.200, 0.080, 0.922), p(0.190, -0.040, 0.890), p(0.182, -0.105, 0.820)], 0.040, 0.90, axis=(1, 0, 0.15 * s))
        wing.build(col)

    tail = Part("Cola", torso, (0, 0.270, 0.700))
    for k in range(-2, 3):
        top, low = Vector((k * 0.026, 0.270, 0.715)), Vector((k * 0.105, 0.640 - abs(k) * 0.040, 0.470 + abs(k) * 0.020))
        wide = Vector((0.026, 0, 0))
        tail.plate("Equipo" if k % 2 else "Cuerpo", [top - wide * 0.7, top.lerp(low, 0.75) - wide * 1.5, low, top.lerp(low, 0.75) + wide * 1.5, top + wide * 0.7], 0.016 + 0.004 * (k % 2), 0.88, axis=(0, 0.5, 1))
    tail.build(col)

    # Corredera hundida en el canal: es lo único que se mueve al retroceder.
    mount = Part("Brazo_D", torso, (0, 0.060, 0.970))
    mount.loft("Metal", [((0, 0.150, 0.955), 0.046, 0.022), ((0, -0.110, 0.965), 0.046, 0.022)])
    mount = mount.build(col)
    # De serie: el lomo mismo se afina hasta ser el caño, sin culata ni partes sueltas.
    at = lambda y, dz=0.0, x=0.0: (x, y, 1.020 + dz)
    rifle = Part("Arma_serie", mount, at(0))
    rifle.loft("Cuerpo", [(at(0.330, -0.125), 0.014, 0.014), (at(0.200, -0.040), 0.040, 0.040), (at(0.040, 0.004), 0.054, 0.050), (at(-0.130, 0.004), 0.040, 0.036), (at(-0.220), 0.024, 0.022)], cut=0.45)
    rifle.loft("Equipo", [(at(0.230, -0.012), 0.010, 0.010), (at(0.060, 0.054), 0.022, 0.012), (at(-0.110, 0.042), 0.014, 0.008)])
    rifle.tube("Oscuro", at(-0.200), at(-0.590), 0.019, 0.013, 8)
    for s in (-1, 1):
        # Plumas de acero que acompañan el caño y rejillas con luz.
        rifle.plate("Cuerpo", [at(-0.120, 0.018, 0.034 * s), at(-0.300, 0.016, 0.034 * s), at(-0.440, 0.002, 0.018 * s), at(-0.300, -0.012, 0.030 * s), at(-0.130, -0.018, 0.034 * s)], 0.012, 0.88, axis=(1, 0, 0))
        for i in range(3):
            rifle.loft("Luz", [(at(0.090 - i * 0.055, 0.020, 0.050 * s), 0.005, 0.010), (at(0.058 - i * 0.055, 0.020, 0.049 * s), 0.005, 0.010)])
        rifle.plate("Metal", [at(-0.560, 0.012, 0.012 * s), at(-0.630, 0.022, 0.030 * s), at(-0.665, 0.004, 0.018 * s), at(-0.620, -0.014, 0.016 * s)], 0.012, 0.86, axis=(1, 0, 0))
    rifle.tube("Metal", at(-0.560), at(-0.625), 0.021, 0.019, 8)
    rifle.tube("Luz", at(-0.615), at(-0.645), 0.012, 0.008, 8)
    rifle.build(col)
    anchor("Ancla_Arma", col, mount, (0, -0.010, 1.045), (0.84, 0.84, 0.84))
    anchor("Ancla_Armadura", col, torso, (0, -0.020, 0.810), (0.80, 1.00, 0.95))
    # Peto sobre la pechera, hombreras sobre el pliegue del ala y lo de la espalda en la grupa, detrás del rifle.
    sockets(col, torso, ((0, -0.205, 0.800), (0.72, 0.75, 0.76), (14, 0, 0)), ((0.205, -0.030, 0.905), (0.72, 0.90, 0.78), (0, 0, 0)), ((0, 0.215, 0.800), (0.55, 0.55, 0.55), (66, 0, 0)))


def tentacle(col, name, parent, points, r, lamps=True):
    """Tentáculo de anillos que se afinan, encajados uno en otro. Se mueve entero desde su raíz."""
    pts = [Vector(p) for p in points]
    arm = Part(name, parent, pts[0])
    n = len(pts) - 1
    for i in range(n):
        a, b = pts[i], pts[i + 1]
        big, small = r * (1 - 0.80 * i / n), r * (1 - 0.80 * (i + 1) / n)
        arm.tube("Oscuro", a, b, big * 0.72, small * 0.72, 7)
        if i == n - 1:
            arm.tube("Metal", a, b, big * 0.95, 0.002, 7)
        else:
            arm.tube("Equipo" if i % 2 else "Cuerpo", a.lerp(b, 0.06), a.lerp(b, 0.80), big * 1.12, small * 0.92, 7)
            if lamps and i % 2 == 0:
                arm.tube("Luz", a.lerp(b, 0.82), a.lerp(b, 0.96), small * 0.90, small * 0.90, 7)
    return arm.build(col, 0.003)


def build_submarine():
    """Náutilo: submarino con cuerpo de leviatán: caparazón de placas, pinzas, tentáculos y cola con hélice.
    El arma va hundida en el lomo, entre dos crestas dentadas; sumergido, asoman solo las crestas y ella."""
    col, root = fresh("nautilo")
    hull = Part("Torso", root, (0, 0, 0.58))
    hull.loft("Oscuro", [((0, -0.30, 0.575), 0.100, 0.080), ((0, -0.10, 0.570), 0.165, 0.130), ((0, 0.12, 0.575), 0.155, 0.120), ((0, 0.31, 0.590), 0.080, 0.070)], cut=0.6)
    # Caparazón: cada placa se abre hacia atrás y tapa el arranque de la siguiente.
    shells = [(-0.310, -0.130, 0.120, 0.198, 0.082, 0.142, 0.598), (-0.150, 0.030, 0.168, 0.206, 0.118, 0.150, 0.600), (0.010, 0.175, 0.168, 0.186, 0.118, 0.134, 0.603), (0.155, 0.300, 0.140, 0.146, 0.096, 0.104, 0.606)]
    for a, b, w0, w1, h0, h1, z in shells:
        hull.loft("Cuerpo", [((0, a, z), w0, h0), ((0, b - 0.030, z), w1, h1), ((0, b, z), w1 * 0.97, h1 * 0.97)], cut=0.75)
        hull.loft("Equipo", [((0, b - 0.034, z), w1 + 0.005, h1 + 0.005), ((0, b - 0.012, z), w1 + 0.006, h1 + 0.006)], cut=0.75)
        hull.loft("Luz", [((0, b, z), w1 * 0.90, h1 * 0.90), ((0, b + 0.010, z), w1 * 0.88, h1 * 0.88)], cut=0.75)
        for s in (-1, 1):
            # Púas del borde.
            hull.plate("Metal", [(s * (w1 - 0.030), b - 0.090, z - 0.010), (s * (w1 + 0.030), b - 0.030, z - 0.008), (s * (w1 + 0.062), b + 0.060, z + 0.004), (s * (w1 - 0.020), b - 0.010, z - 0.010)], 0.030, 0.80, axis=(0, 0, 1))
    # Quilla.
    hull.loft("Metal", [((0, -0.24, 0.462), 0.050, 0.024), ((0, 0.02, 0.440), 0.070, 0.030), ((0, 0.24, 0.500), 0.040, 0.020)])
    # Canal del arma y dos crestas dentadas que la abrazan.
    hull.loft("Oscuro", [((0, 0.230, 0.690), 0.040, 0.030), ((0, 0.120, 0.735), 0.066, 0.036), ((0, -0.110, 0.738), 0.066, 0.036), ((0, -0.220, 0.690), 0.044, 0.026)])
    # Cuello de placas que sube del caparazón y sostiene los cañones por abajo.
    hull.loft("Cuerpo", [((0, -0.050, 0.740), 0.084, 0.050), ((0, -0.200, 0.728), 0.070, 0.054), ((0, -0.300, 0.694), 0.046, 0.040), ((0, -0.350, 0.655), 0.024, 0.016)], cut=0.5)
    hull.loft("Equipo", [((0, -0.215, 0.726), 0.073, 0.057), ((0, -0.235, 0.720), 0.070, 0.054)], cut=0.5)
    for s in (-1, 1):
        p = mirror(s)
        hull.plate("Cuerpo", [p(0.100, -0.215, 0.670), p(0.084, -0.150, 0.790), p(0.078, 0.060, 0.830), p(0.076, 0.200, 0.790), p(0.090, 0.270, 0.690), p(0.120, 0.050, 0.700)], 0.036, 0.84, axis=(1, 0, 0.45 * s))
        for y, h in ((-0.135, 0.075), (-0.020, 0.105), (0.095, 0.125), (0.205, 0.100)):
            hull.plate("Equipo", [p(0.090, y - 0.050, 0.775), p(0.092, y + 0.020, 0.800 + h * 0.55), p(0.098, y + 0.085, 0.800 + h), p(0.090, y + 0.055, 0.780)], 0.024, 0.80, axis=(1, 0, 0.30 * s))
        hull.tube("Metal", p(0.112, 0.140, 0.720), p(0.070, 0.215, 0.745), 0.015, 0.015, 8)
        hull.tube("Luz", p(0.104, 0.155, 0.725), p(0.084, 0.190, 0.738), 0.019, 0.019, 8)
    hull = hull.build(col)

    # Cabeza en cuña, con seis ojos en ranura y mandíbulas.
    head = Part("Cabeza", hull, (0, -0.265, 0.575))
    head.tube("Oscuro", (0, -0.250, 0.575), (0, -0.310, 0.575), 0.090, 0.085)
    head.loft("Cuerpo", [((0, -0.290, 0.605), 0.122, 0.062), ((0, -0.390, 0.592), 0.112, 0.056), ((0, -0.490, 0.560), 0.066, 0.034), ((0, -0.545, 0.535), 0.024, 0.014)], cut=0.5)
    head.loft("Oscuro", [((0, -0.300, 0.535), 0.092, 0.034), ((0, -0.400, 0.527), 0.078, 0.030), ((0, -0.480, 0.522), 0.044, 0.018)])
    head.loft("Luz", [((0, -0.380, 0.512), 0.066, 0.012), ((0, -0.470, 0.514), 0.040, 0.010)])
    head.plate("Equipo", [(0, -0.500, 0.590), (0, -0.400, 0.652), (0, -0.270, 0.715), (0, -0.300, 0.640)], 0.026, 0.82)
    for s in (-1, 1):
        p = mirror(s)
        # Ceño que sigue en un cuerno hacia atrás.
        head.plate("Equipo", [p(0.018, -0.500, 0.594), p(0.095, -0.420, 0.622), p(0.150, -0.300, 0.655), p(0.205, -0.160, 0.700), p(0.120, -0.275, 0.668), p(0.050, -0.380, 0.652)], 0.022, 0.86, axis=(0.30 * s, 0, 1))
        for k in range(3):
            a, b = Vector(p(0.064 + k * 0.026, -0.482 + k * 0.045, 0.574 + k * 0.008)), Vector(p(0.086 + k * 0.022, -0.450 + k * 0.045, 0.580 + k * 0.008))
            head.tube("Luz", a, b, 0.013 - k * 0.0015, 0.013 - k * 0.0015, 6)
        # Mandíbulas: dos ganchos que se cruzan delante de la boca.
        head.tube("Metal", p(0.095, -0.350, 0.525), p(0.095, -0.350, 0.485), 0.026, 0.022, 8)
        head.loft("Cuerpo", [(p(0.098, -0.345, 0.500), 0.020, 0.020), (p(0.112, -0.440, 0.492), 0.020, 0.018), (p(0.088, -0.520, 0.488), 0.015, 0.014)])
        head.loft("Metal", [(p(0.092, -0.510, 0.488), 0.014, 0.013), (p(0.052, -0.580, 0.484), 0.009, 0.009), (p(0.010, -0.600, 0.482), 0.002, 0.002)])
    head = head.build(col)

    # Corredera hundida en el lomo: es lo único que retrocede.
    slide = Part("Brazo_D", hull, (0, 0.040, 0.770))
    slide.loft("Metal", [((0, 0.140, 0.765), 0.050, 0.016), ((0, -0.150, 0.765), 0.050, 0.016)])
    slide = slide.build(col)
    # De serie: el espinazo mismo termina en dos cañones, con torpedos entre las placas.
    gun = Part("Arma_serie", slide, (0, 0.020, 0.800))
    gun.loft("Cuerpo", [((0, 0.290, 0.735), 0.016, 0.014), ((0, 0.170, 0.800), 0.046, 0.034), ((0, 0.020, 0.825), 0.064, 0.044), ((0, -0.130, 0.812), 0.060, 0.036), ((0, -0.190, 0.800), 0.040, 0.024)], cut=0.5)
    gun.plate("Equipo", [(0, 0.260, 0.760), (0, 0.170, 0.880), (0, 0.120, 0.905), (0, 0.020, 0.880), (0, -0.130, 0.850), (0, -0.030, 0.845)], 0.026, 0.84)
    for s in (-1, 1):
        x = 0.036 * s
        gun.tube("Metal", (x, -0.120, 0.812), (x, -0.240, 0.808), 0.028, 0.024)
        gun.tube("Oscuro", (x, -0.220, 0.808), (x, -0.420, 0.802), 0.018, 0.016)
        gun.tube("Luz", (x, -0.285, 0.806), (x, -0.300, 0.806), 0.021, 0.021)
        gun.tube("Metal", (x, -0.400, 0.803), (x, -0.465, 0.801), 0.026, 0.023, 8)
        gun.tube("Luz", (x, -0.455, 0.801), (x, -0.474, 0.801), 0.015, 0.012, 8)
        gun.loft("Luz", [((0.060 * s, 0.070, 0.830), 0.006, 0.009), ((0.062 * s, -0.080, 0.826), 0.006, 0.009)])
    gun.build(col)
    anchor("Ancla_Arma", col, slide, (0, -0.020, 0.838), (0.84, 0.84, 0.84))

    # Cola de langosta: anillos, abanico y la hélice al final.
    tail = Part("Cola", hull, (0, 0.285, 0.600))
    tail.loft("Oscuro", [((0, 0.270, 0.600), 0.080, 0.070), ((0, 0.500, 0.630), 0.036, 0.034)])
    for y, w, h, z in ((0.345, 0.108, 0.080, 0.607), (0.415, 0.084, 0.064, 0.616), (0.475, 0.062, 0.050, 0.625)):
        tail.loft("Cuerpo", [((0, y - 0.045, z), w * 0.84, h * 0.84), ((0, y + 0.010, z), w, h), ((0, y + 0.020, z), w * 0.95, h * 0.95)], cut=0.7)
        tail.plate("Equipo", [(0, y - 0.045, z + h * 0.8), (0, y + 0.030, z + h + 0.055), (0, y + 0.020, z + h * 0.8)], 0.020, 0.82)
    for s in (-1, 1):
        p = mirror(s)
        for k in range(2):
            tail.plate("Cuerpo" if k else "Equipo", [p(0.030, 0.445 + k * 0.030, 0.628), p(0.130 - k * 0.040, 0.500 + k * 0.050, 0.632), p(0.205 - k * 0.070, 0.615 + k * 0.035, 0.640), p(0.120 - k * 0.045, 0.610 + k * 0.040, 0.636), p(0.030, 0.520, 0.628)], 0.018, 0.86, axis=(0, 0, 1))
    tail = tail.build(col)
    screw = Part("Turbina", tail, (0, 0.545, 0.632))
    screw.tube("Metal", (0, 0.490, 0.632), (0, 0.595, 0.632), 0.028, 0.012, 8)
    for i in range(4):
        a = tau * i / 4
        u, v = Vector((cos(a), 0, sin(a))), Vector((-sin(a), 0, cos(a)))
        c = Vector((0, 0.555, 0.632))
        screw.plate("Metal", [c + u * 0.02, c + u * 0.07 + v * 0.045, c + u * 0.110 + v * 0.02, c + u * 0.095 - v * 0.025], 0.012, 0.85, axis=(0, 1, 0))
    screw.build(col)

    for s, tag in SIDES:
        p = mirror(s)
        # Timones de inmersión, con el borde cortado como una aleta.
        fin = Part("Ala_" + tag, hull, p(0.180, 0.100, 0.560))
        fin.tube("Metal", p(0.150, 0.100, 0.562), p(0.215, 0.100, 0.556), 0.032, 0.026, 8)
        fin.plate("Equipo", [p(0.185, 0.020, 0.558), p(0.330, 0.110, 0.535), p(0.385, 0.240, 0.528), p(0.300, 0.205, 0.538), p(0.290, 0.265, 0.540), p(0.195, 0.180, 0.556)], 0.022, 0.86, axis=(0.15 * s, 0, 1))
        fin.build(col)
        # Pinza: brazo corto y dos dedos, el de afuera más grande.
        claw = Part("Pinza_" + tag, hull, p(0.165, -0.180, 0.520))
        claw.tube("Metal", p(0.140, -0.180, 0.524), p(0.215, -0.185, 0.512), 0.044, 0.038)
        claw.loft("Oscuro", [(p(0.200, -0.185, 0.512), 0.026, 0.026), (p(0.300, -0.235, 0.470), 0.024, 0.024)])
        claw.loft("Cuerpo", [(p(0.215, -0.180, 0.520), 0.034, 0.030), (p(0.295, -0.215, 0.488), 0.040, 0.034)])
        claw.tube("Metal", p(0.302, -0.238, 0.505), p(0.302, -0.238, 0.430), 0.036, 0.034)
        claw.loft("Cuerpo", [(p(0.302, -0.240, 0.468), 0.036, 0.036), (p(0.312, -0.330, 0.462), 0.062, 0.052), (p(0.308, -0.405, 0.460), 0.056, 0.044)], cut=0.5)
        claw.plate("Equipo", [p(0.280, -0.255, 0.508), p(0.345, -0.290, 0.516), p(0.360, -0.385, 0.508), p(0.290, -0.395, 0.506)], 0.018, 0.86, axis=(0, 0, 1))
        claw.tube("Luz", p(0.300, -0.400, 0.460), p(0.300, -0.425, 0.460), 0.026, 0.020, 8)
        claw.plate("Cuerpo", [p(0.318, -0.385, 0.460), p(0.372, -0.400, 0.460), p(0.394, -0.490, 0.460), p(0.350, -0.590, 0.458), p(0.282, -0.640, 0.456), p(0.326, -0.560, 0.458), p(0.340, -0.480, 0.460)], 0.062, 0.78, axis=(0, 0, 1))
        claw.plate("Metal", [p(0.292, -0.385, 0.460), p(0.250, -0.400, 0.460), p(0.226, -0.480, 0.460), p(0.252, -0.590, 0.458), p(0.268, -0.500, 0.460)], 0.048, 0.78, axis=(0, 0, 1))
        for k in range(3):
            claw.plate("Metal", [p(0.336 - k * 0.004, -0.455 - k * 0.042, 0.460), p(0.308 - k * 0.004, -0.480 - k * 0.042, 0.460), p(0.334 - k * 0.006, -0.492 - k * 0.042, 0.460)], 0.026, 0.80, axis=(0, 0, 1))
        claw.build(col)
        # Bigotes: dos tentáculos finos que salen de la boca.
        tentacle(col, "Tentaculo_B" + tag, head, [p(0.045, -0.420, 0.505), p(0.062, -0.450, 0.430), p(0.080, -0.500, 0.365), p(0.090, -0.570, 0.325), p(0.080, -0.635, 0.325), p(0.055, -0.665, 0.355)], 0.022, False)
        # Rótula de la panza: de acá cuelgan los tentáculos o las piernas del hangar.
        hip = Part("Pie_" + tag, hull, p(0.120, 0.020, 0.460))
        hip.loft("Metal", [(p(0.085, 0.020, 0.480), 0.036, 0.050), (p(0.135, 0.015, 0.410), 0.030, 0.040)])
        hip.tube("Oscuro", p(0.125, 0.015, 0.425), p(0.158, 0.005, 0.255), 0.026, 0.022)
        hip = hip.build(col)
        stub = Part("Pierna_serie_" + tag, hip, p(0.150, 0.010, 0.320))
        stub.loft("Cuerpo", [(p(0.140, 0.012, 0.400), 0.036, 0.044), (p(0.156, 0.006, 0.300), 0.034, 0.042), (p(0.160, 0.005, 0.235), 0.022, 0.026)])
        stub.loft("Equipo", [(p(0.172, 0.006, 0.350), 0.010, 0.022), (p(0.186, 0.004, 0.290), 0.010, 0.022)])
        stub = stub.build(col)
        tentacle(col, "Tentaculo_A" + tag, stub, [p(0.155, -0.020, 0.340), p(0.225, -0.090, 0.300), p(0.275, -0.165, 0.225), p(0.285, -0.245, 0.145), p(0.265, -0.325, 0.085), p(0.225, -0.385, 0.075), p(0.195, -0.400, 0.110)], 0.036)
        tentacle(col, "Tentaculo_M" + tag, stub, [p(0.165, 0.005, 0.270), p(0.225, 0.010, 0.205), p(0.285, 0.000, 0.130), p(0.340, -0.030, 0.075), p(0.385, -0.075, 0.065), p(0.395, -0.120, 0.095)], 0.032)
        tentacle(col, "Tentaculo_T" + tag, stub, [p(0.150, 0.040, 0.330), p(0.210, 0.120, 0.285), p(0.250, 0.210, 0.215), p(0.270, 0.305, 0.145), p(0.275, 0.400, 0.100), p(0.255, 0.480, 0.105), p(0.225, 0.515, 0.145)], 0.036)
        anchor("Ancla_Pierna_" + tag, col, hip, p(0.160, 0.0, 0.250), (0.95, 0.95, 0.90))
    anchor("Ancla_Armadura", col, hull, (0, -0.03, 0.62), (0.98, 1.55, 0.85))
    # El peto va sobre la frente, las hombreras abrazan el caparazón y la espalda queda detrás del arma.
    anchor("Ancla_Pecho", col, head, (0, -0.375, 0.660), (0.74, 0.72, 0.66), (-72, 0, 0))
    sockets(col, hull, None, ((0.185, -0.040, 0.690), (0.84, 1.10, 0.84), (0, 24, 0)), ((0, 0.300, 0.735), (0.60, 0.60, 0.60), (74, 0, 0)))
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
    """Piraña: casi toda mandíbula. Nada en el aire con la cola y las aletas, y lleva el arma en un señuelo de pez abisal."""
    col, root = fresh("pirana")
    body = Part("Torso", root, (0, 0, 0.62))
    # Lomo alto y hocico corto, con la garganta encendida.
    body.loft("Cuerpo", [((0, -0.315, 0.745), 0.078, 0.048), ((0, -0.185, 0.750), 0.132, 0.125), ((0, -0.010, 0.705), 0.146, 0.212), ((0, 0.150, 0.660), 0.108, 0.176), ((0, 0.270, 0.630), 0.058, 0.098), ((0, 0.330, 0.620), 0.040, 0.056)], cut=0.7)
    body.loft("Oscuro", [((0, -0.130, 0.560), 0.100, 0.085), ((0, 0.040, 0.490), 0.092, 0.050), ((0, 0.200, 0.520), 0.048, 0.040)])
    body.tube("Luz", (0, -0.205, 0.620), (0, -0.222, 0.620), 0.050, 0.036, 8)
    # Quilla del vientre, en placas.
    for y, z in ((-0.020, 0.452), (0.070, 0.462), (0.155, 0.488)):
        body.loft("Metal", [((0, y - 0.050, z), 0.050, 0.016), ((0, y + 0.045, z - 0.008), 0.034, 0.012)])
    for s in (-1, 1):
        p = mirror(s)
        # Agallas encendidas detrás de la mandíbula.
        for i in range(3):
            y = -0.085 + i * 0.034
            body.loft("Luz", [(p(0.139, y, 0.775 - i * 0.006), 0.012, 0.006), (p(0.146, y + 0.022, 0.690), 0.012, 0.007), (p(0.140, y + 0.004, 0.610 + i * 0.006), 0.012, 0.006)])
        # Escamas superpuestas: cada fila pisa a la de atrás.
        for i, (y, x, high) in enumerate(((0.215, 0.092, 0.082), (0.140, 0.119, 0.108), (0.060, 0.143, 0.126))):
            z = 0.645 + 0.020 * i
            body.plate("Metal" if i % 2 else "Cuerpo", [p(x, y - 0.040, z + high), p(x - 0.004, y + 0.020, z + high * 0.86), p(x - 0.016, y + 0.064, z), p(x - 0.004, y + 0.020, z - high * 0.86), p(x, y - 0.040, z - high)], 0.026, 0.86, axis=(1, 0.25 * s, 0))
            body.loft("Equipo", [(p(x + 0.008, y - 0.022, z + high * 0.45), 0.010, 0.007), (p(x + 0.008, y - 0.022, z - high * 0.45), 0.010, 0.007)])
        # Ojo hundido bajo una ceja filosa, que le da cara de enojo.
        body.tube("Oscuro", p(0.090, -0.205, 0.782), p(0.138, -0.222, 0.784), 0.050, 0.046, 8)
        body.tube("Luz", p(0.130, -0.219, 0.783), p(0.150, -0.226, 0.784), 0.032, 0.024, 8)
        body.loft("Equipo", [(p(0.062, -0.330, 0.788), 0.016, 0.010), (p(0.126, -0.225, 0.826), 0.036, 0.016), (p(0.130, -0.110, 0.888), 0.026, 0.014), (p(0.104, -0.020, 0.912), 0.004, 0.004)])
        # Labio superior.
        body.loft("Metal", [(p(0.034, -0.350, 0.695), 0.034, 0.022), (p(0.092, -0.285, 0.690), 0.022, 0.024), (p(0.118, -0.150, 0.655), 0.016, 0.022)])
        for x, y, z, long, r in ((0.020, -0.352, 0.685, 0.070, 0.018), (0.060, -0.336, 0.682, 0.108, 0.023), (0.092, -0.285, 0.676, 0.070, 0.019), (0.106, -0.232, 0.664, 0.056, 0.017), (0.114, -0.182, 0.650, 0.042, 0.015)):
            body.tube("Cuerpo", p(x, y, z), p(x * 0.94, y - 0.008, z - long), r, 0.002, 4)
    # Aleta del lomo: espinas de metal que atraviesan la membrana.
    spines = [((0, -0.030, 0.890), (0, 0.030, 1.090)), ((0, 0.040, 0.880), (0, 0.120, 1.075)), ((0, 0.105, 0.845), (0, 0.200, 1.010)), ((0, 0.165, 0.800), (0, 0.265, 0.925)), ((0, 0.215, 0.755), (0, 0.310, 0.835))]
    for i, (low, high) in enumerate(spines):
        body.tube("Metal", low, high, 0.016, 0.003, 6)
        if i:
            before, top = spines[i - 1]
            dip = Vector(top).lerp(Vector(high), 0.5) - Vector((0, 0.012, 0.055))
            body.plate("Equipo", [before, Vector(before).lerp(Vector(top), 0.88), dip, Vector(low).lerp(Vector(high), 0.88), low], 0.016, 0.92)
    # Aleta de abajo.
    body.plate("Equipo", [(0, 0.120, 0.480), (0, 0.185, 0.330), (0, 0.225, 0.395), (0, 0.270, 0.350), (0, 0.270, 0.540)], 0.018, 0.88)
    body = body.build(col)

    # Mandíbula de abajo: más ancha que la de arriba, con bisagras a la vista y colmillos que sobresalen.
    jaw = Part("Cabeza", body, (0, -0.12, 0.56))
    jaw.loft("Cuerpo", [((0, -0.090, 0.545), 0.108, 0.050), ((0, -0.230, 0.500), 0.120, 0.046), ((0, -0.345, 0.505), 0.092, 0.042), ((0, -0.410, 0.530), 0.050, 0.026)])
    jaw.loft("Oscuro", [((0, -0.150, 0.562), 0.080, 0.014), ((0, -0.370, 0.552), 0.052, 0.012)])
    jaw.loft("Equipo", [((0, -0.150, 0.468), 0.052, 0.016), ((0, -0.300, 0.456), 0.056, 0.014), ((0, -0.415, 0.500), 0.026, 0.014)])
    for s in (-1, 1):
        p = mirror(s)
        jaw.tube("Metal", p(0.085, -0.120, 0.575), p(0.148, -0.120, 0.575), 0.050, 0.044, 8)
        jaw.tube("Luz", p(0.144, -0.120, 0.575), p(0.156, -0.120, 0.575), 0.020, 0.016, 8)
        for x, y, z, long, r in ((0.024, -0.420, 0.545, 0.075, 0.018), (0.066, -0.385, 0.540, 0.125, 0.024), (0.096, -0.325, 0.535, 0.080, 0.020), (0.112, -0.262, 0.535, 0.072, 0.018), (0.116, -0.205, 0.540, 0.058, 0.016)):
            jaw.tube("Cuerpo", p(x, y, z), p(x * 0.98, y - 0.012, z + long), r, 0.002, 4)
        # Púas del mentón.
        jaw.loft("Metal", [(p(0.070, -0.340, 0.475), 0.016, 0.018), (p(0.086, -0.375, 0.420), 0.002, 0.002)])
    jaw.build(col)

    # Cola en dos tramos, con aleta en medialuna.
    tail = Part("Cola", body, (0, 0.30, 0.62))
    tail.tube("Oscuro", (0, 0.290, 0.620), (0, 0.450, 0.620), 0.040, 0.026, 8)
    for y, r in ((0.350, 0.054), (0.400, 0.044)):
        tail.tube("Cuerpo", (0, y - 0.016, 0.620), (0, y + 0.018, 0.620), r, r * 0.84, 8)
    for s in (-1, 1):
        z = lambda d: 0.620 + d * s
        tail.plate("Cuerpo", [(0, 0.415, z(0.006)), (0, 0.420, z(0.040)), (0, 0.500, z(0.190)), (0, 0.610, z(0.290)), (0, 0.555, z(0.150)), (0, 0.520, z(0.006))], 0.026, 0.88)
        tail.plate("Equipo", [(0, 0.515, z(0.020)), (0, 0.548, z(0.140)), (0, 0.605, z(0.270)), (0, 0.600, z(0.170)), (0, 0.630, z(0.150)), (0, 0.570, z(0.090)), (0, 0.585, z(0.055))], 0.014, 0.92)
        tail.tube("Metal", (0, 0.420, z(0.020)), (0, 0.565, z(0.225)), 0.017, 0.004, 6)
    tail.loft("Luz", [((0, 0.440, 0.62), 0.020, 0.010), ((0, 0.505, 0.62), 0.018, 0.006)])
    tail.build(col)

    for s, tag in SIDES:
        p = mirror(s)
        # Aleta de cuchillas, con tres espinas.
        fin = Part("Ala_" + tag, body, p(0.12, -0.02, 0.56))
        fin.tube("Metal", p(0.090, -0.015, 0.570), p(0.172, -0.015, 0.548), 0.040, 0.032, 8)
        fin.plate("Equipo", [p(0.150, -0.070, 0.552), p(0.270, -0.030, 0.522), p(0.375, 0.070, 0.490), p(0.310, 0.070, 0.508), p(0.330, 0.150, 0.500), p(0.255, 0.105, 0.522), p(0.240, 0.165, 0.524), p(0.155, 0.050, 0.550)], 0.018, 0.90, axis=(0.3 * s, 0, 1))
        for x, y, z in ((0.385, 0.080, 0.488), (0.336, 0.160, 0.499), (0.244, 0.176, 0.524)):
            fin.tube("Metal", p(0.160, -0.020, 0.556), p(x, y, z + 0.004), 0.014, 0.003, 6)
        fin.build(col)
        pod = Part("Pie_" + tag, body, p(0.085, 0.02, 0.46))
        pod.tube("Oscuro", p(0.06, 0.02, 0.50), p(0.110, 0.0, 0.330), 0.026)
        pod.tube("Metal", p(0.074, 0.014, 0.450), p(0.090, 0.008, 0.396), 0.036, 0.034, 8)
        pod = pod.build(col)
        # De serie: turbina de panza con aleta.
        shoe = Part("Pierna_serie_" + tag, pod, p(0.110, 0.02, 0.34))
        shoe.loft("Cuerpo", [(p(0.110, -0.135, 0.330), 0.012, 0.012), (p(0.112, -0.040, 0.335), 0.040, 0.040), (p(0.110, 0.090, 0.340), 0.032, 0.032)])
        shoe.tube("Metal", p(0.110, 0.080, 0.340), p(0.110, 0.130, 0.342), 0.034, 0.038, 8)
        shoe.tube("Luz", p(0.110, 0.122, 0.342), p(0.110, 0.140, 0.343), 0.026, 0.020, 8)
        shoe.plate("Equipo", [p(0.140, -0.040, 0.335), p(0.225, 0.070, 0.285), p(0.215, 0.115, 0.290), p(0.135, 0.060, 0.338)], 0.014, 0.88, axis=(0.5 * s, 0, 1))
        shoe.build(col)
        anchor("Ancla_Pierna_" + tag, col, pod, p(0.110, 0.0, 0.345), (0.80, 0.85, 0.80))
    # Señuelo de pez abisal: una caña que nace en la frente y se curva hacia adelante. La luz de la punta es el arma de serie;
    # las demás armas la reemplazan y queda encendida la caña.
    path = [(-0.125, 0.880), (-0.080, 0.975), (-0.070, 1.065), (-0.120, 1.140), (-0.195, 1.145), (-0.255, 1.095)]
    rod = Part("Brazo_D", body, (0, -0.125, 0.850))
    rod.tube("Metal", (0, -0.150, 0.840), (0, -0.115, 0.905), 0.052, 0.030, 8)
    for i, ((y0, z0), (y1, z1)) in enumerate(zip(path, path[1:])):
        r = 0.022 - i * 0.002
        rod.tube("Oscuro", (0, y0, z0), (0, y1, z1), r, r - 0.002, 8)
        if i:
            back, on = Vector((0, y0, z0)).lerp(Vector((0, y1, z1)), -0.10), Vector((0, y0, z0)).lerp(Vector((0, y1, z1)), 0.14)
            rod.tube("Luz" if i % 2 == 0 else "Metal", back, on, r + 0.008, sides=8)
    rod.loft("Metal", [((0, -0.225, 1.100), 0.022, 0.026), ((0, -0.290, 1.085), 0.028, 0.028)])
    rod = rod.build(col)
    lure = Part("Arma_serie", rod, (0, -0.290, 1.085))
    lure.tube("Metal", (0, -0.285, 1.085), (0, -0.345, 1.080), 0.024, 0.044, 8)
    bulb = [(-0.335, 0.034), (-0.365, 0.056), (-0.405, 0.064), (-0.445, 0.054), (-0.475, 0.026)]
    for (y0, r0), (y1, r1) in zip(bulb, bulb[1:]):
        lure.tube("Luz", (0, y0, 1.080), (0, y1, 1.080), r0, r1, 10)
    # Tres garras sostienen la luz.
    for i in range(3):
        a = tau * i / 3 + tau / 4
        at = lambda y, r: (cos(a) * r, y, 1.080 + sin(a) * r)
        lure.tube("Metal", at(-0.335, 0.042), at(-0.400, 0.074), 0.012, 0.011, 6)
        lure.tube("Metal", at(-0.398, 0.074), at(-0.470, 0.050), 0.011, 0.003, 6)
    lure.build(col)
    anchor("Ancla_Arma", col, rod, (0, -0.320, 1.080), (0.75, 0.75, 0.75))
    anchor("Ancla_Armadura", col, body, (0, 0.03, 0.70), (0.66, 1.30, 0.85))
    # El peto es una frente blindada y las hombreras, escamas a los lados de la aleta.
    sockets(col, body, ((0, -0.215, 0.862), (0.66, 0.70, 0.62), (-62, 0, 0)), ((0.130, 0.05, 0.815), (0.68, 0.95, 0.72), (0, 28, 0)), ((0, 0.150, 0.812), (0.58, 0.58, 0.58), (72, 0, 0)))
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
    """Nemea: león de caza en cuatro patas, con melena de placas, colmillos y el arma en la punta de la cola."""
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
    # Cola de escorpión: se arquea sobre el lomo y lleva el arma en la punta, por encima de la melena.
    path = [(0.33, 0.62), (0.46, 0.72), (0.52, 0.88), (0.48, 1.04), (0.36, 1.17), (0.20, 1.22)]
    tail = Part("Cola", body, (0, 0.33, 0.62))
    for i, ((y0, z0), (y1, z1)) in enumerate(zip(path, path[1:])):
        r = 0.050 - i * 0.005
        tail.tube("Oscuro", (0, y0, z0), (0, y1, z1), r * 0.72, r * 0.66, 8)
        tail.tube("Metal", (-r * 1.15, y0, z0), (r * 1.15, y0, z0), r, sides=8)
        # Placa por afuera de la curva, una por tramo.
        along = Vector((0, y1 - y0, z1 - z0)).normalized()
        out = Vector((0, along.z, -along.y)) * r * 0.75
        start, end = Vector((0, y0, z0)) + out, Vector((0, y1, z1)) + out
        tail.loft("Equipo" if i % 2 else "Cuerpo", [(start.lerp(end, 0.12), r * 0.95, r * 0.45), (start.lerp(end, 0.55), r * 1.10, r * 0.60), (start.lerp(end, 0.92), r * 0.70, r * 0.35)])
    tail = tail.build(col)
    gun = Part("Brazo_D", tail, (0, 0.20, 1.22))
    gun.tube("Metal", (-0.040, 0.20, 1.22), (0.040, 0.20, 1.22), 0.034, sides=8)
    gun.loft("Oscuro", [((0, 0.21, 1.225), 0.026, 0.022), ((0, 0.08, 1.245), 0.036, 0.022), ((0, -0.08, 1.245), 0.030, 0.018)])
    gun = gun.build(col)
    stock(col, gun, (0, -0.02, 1.290))
    anchor("Ancla_Arma", col, gun, (0, -0.03, 1.295), (0.80, 0.80, 0.80))
    anchor("Ancla_Armadura", col, body, (0, -0.05, 0.62), (0.74, 1.35, 0.72))
    # El peto cuelga bajo la melena; las hombreras van en las ancas, donde se ven.
    sockets(col, body, ((0, -0.375, 0.590), (0.70, 0.75, 0.72), (12, 0, 0)), ((0.165, 0.255, 0.665), (0.80, 0.95, 0.85), (0, 12, 0)), ((0, 0.060, 0.700), (0.60, 0.60, 0.60), (80, 0, 0)))
    return root


def build_weaver():
    """Tejedora: araña con torso y alas de libélula. Seis patas abiertas, abdomen con hilera y muchos ojos.
    Las rodillas quedan por debajo de los antebrazos, para que patas y brazos no se crucen."""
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
    belly = belly.build(col)
    for s, side in SIDES:
        p = mirror(s)
        for tag, y0, y1, reach in (("A", -0.08, -0.40, 0.42), ("M", 0.02, 0.03, 0.52), ("T", 0.10, 0.42, 0.42)):
            leg = Part(f"Pata_{tag}{side}", body, p(0.09, y0, 0.50))
            hip, knee, tip = Vector(p(0.09, y0, 0.50)), Vector(p(0.09 + (reach - 0.09) * 0.62, y0 + (y1 - y0) * 0.60, 0.61)), Vector(p(reach, y1, 0.0))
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
    torso.loft("Oscuro", [((0, -0.06, 0.53), 0.050, 0.045), ((0, -0.07, 0.780), 0.065, 0.055), ((0, -0.08, 0.960), 0.110, 0.075), ((0, -0.08, 1.020), 0.070, 0.055)])
    # Cintura de avispa, en anillos.
    for z, r in ((0.600, 0.066), (0.655, 0.062), (0.710, 0.064)):
        torso.loft("Cuerpo", [((0, -0.065, z - 0.020), r * 0.86, r * 0.80), ((0, -0.066, z + 0.012), r, r * 0.92), ((0, -0.066, z + 0.020), r * 0.94, r * 0.86)], cut=0.6)
    torso.loft("Cuerpo", [((0, -0.125, 0.740), 0.036, 0.022), ((0, -0.155, 0.860), 0.080, 0.030), ((0, -0.140, 0.990), 0.085, 0.030)])
    torso.loft("Equipo", [((0, -0.180, 0.820), 0.014, 0.008), ((0, -0.186, 0.870), 0.034, 0.008), ((0, -0.180, 0.920), 0.014, 0.008)])
    torso = torso.build(col)
    head = Part("Cabeza", torso, (0, -0.08, 1.030))
    head.tube("Metal", (0, -0.08, 1.000), (0, -0.09, 1.070), 0.030)
    head.loft("Cuerpo", [((0, 0.000, 1.135), 0.040, 0.034), ((0, -0.090, 1.130), 0.066, 0.052), ((0, -0.165, 1.110), 0.046, 0.036)])
    for s in (-1, 1):
        for x, y, z, r in ((0.024, -0.196, 1.125, 0.013), (0.050, -0.170, 1.144, 0.011), (0.030, -0.170, 1.162, 0.009), (0.060, -0.125, 1.164, 0.009)):
            d = Vector((x * 0.6, -0.02, 0.010)).normalized()
            at = Vector((x, y, z))
            m = lambda v: Vector((v.x * s, v.y, v.z))
            head.tube("Luz", m(at - d * 0.02), m(at + d * 0.010), r, r * 0.7, 6)
        head.tube("Metal", (0.026 * s, -0.175, 1.090), (0.034 * s, -0.205, 1.045), 0.014, 0.011, 6)
        head.tube("Metal", (0.034 * s, -0.203, 1.048), (0.012 * s, -0.215, 0.995), 0.011, 0.002, 6)
    head.build(col)
    arms(col, torso, 0.150, 0.94, 0.75, 0.18, size=0.78)
    # Alas de libélula: dos por lado, con nervadura encendida. Nacen de una placa entre los hombros.
    for s, side in SIDES:
        p = mirror(s)
        wing = Part("Ala_" + side, torso, p(0.040, 0.010, 0.950))
        wing.tube("Metal", p(0.030, -0.030, 0.955), p(0.050, 0.040, 0.950), 0.034, 0.026, 8)
        for root_at, tip, chord, wide in (((0.045, 0.030, 0.975), (0.470, 0.300, 1.300), (0.10, 0.42, -0.50), 0.150), ((0.045, 0.030, 0.925), (0.430, 0.400, 0.960), (0.02, 0.30, -0.60), 0.130)):
            a, b, down = Vector(p(*root_at)), Vector(p(*tip)), Vector(p(*chord))
            along = (b - a).normalized()
            down = (down - along * down.dot(along)).normalized()
            normal = along.cross(down)
            edge = lambda u: a.lerp(b, u)
            back = lambda u: edge(u) + down * wide * (0.35 + 1.55 * u - 1.45 * u * u * u)
            wing.tube("Metal", a, edge(0.55), 0.013, 0.009, 6)
            wing.tube("Metal", edge(0.55), b, 0.009, 0.004, 6)
            cuts = (0.06, 0.27, 0.49, 0.71, 0.97)
            for u, v in zip(cuts, cuts[1:]):
                u, v = u + 0.012, v - 0.012
                mid = (u + v) / 2
                wing.plate("Equipo", [edge(u), edge(v), back(v), back(mid) + down * 0.006, back(u)], 0.008, 0.92, axis=normal)
            for u in cuts[1:4]:
                wing.tube("Luz", edge(u), back(u), 0.006, 0.004, 5)
            # Mancha clara en la punta, como en las libélulas.
            wing.tube("Luz", edge(0.86), edge(0.94), 0.010, 0.008, 6)
        wing.build(col, 0.002)
    anchor("Ancla_Armadura", col, torso, (0, -0.075, 0.860), (0.66, 0.80, 0.85))
    # Las alas ocupan la espalda: esa parte de la armadura va sobre el abdomen.
    anchor("Ancla_Espalda", col, belly, (0, 0.330, 0.740), (0.62, 0.62, 0.62), (72, 0, 0))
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
    """Eco: guardián de templo en cuatro patas cuyo cuerpo es una campana ancestral. Muerde y dispara con el parlante de la
    garganta, oye con dos bocinas de gramófono y su cola es el mazo que lo hace sonar. La boca se modela abierta: Unity la cierra."""
    col, root = fresh("eco")
    profile = [(0.385, 0.318), (0.405, 0.338), (0.445, 0.336), (0.490, 0.300), (0.620, 0.272), (0.780, 0.250), (0.880, 0.214), (0.950, 0.150), (0.985, 0.070)]
    axis = Vector((0, 0.080, 0))

    def radius(z):
        for (z0, r0), (z1, r1) in zip(profile, profile[1:]):
            if z <= z1:
                return r0 + (r1 - r0) * (z - z0) / (z1 - z0)
        return profile[-1][1]

    def skin(turn, z, out=0.0):
        """Punto sobre la campana: turn en vueltas, desde el frente."""
        r = radius(z) * 0.985 + out
        return axis + Vector((sin(tau * turn) * r, -cos(tau * turn) * r, z))

    def speaker(part, at, way, r, lit=False):
        at, way = Vector(at), Vector(way).normalized()
        for k, d0, d1, mat in ((1.0, -0.30, 0.16, "Metal"), (0.84, 0.0, 0.20, "Oscuro"), (0.66, 0.0, 0.26, "Equipo"), (0.48, 0.0, 0.30, "Oscuro"), (0.28, 0.0, 0.42, "Luz")):
            part.tube(mat, at + way * r * d0, at + way * r * d1, r * k, r * k * 0.94, 14)

    body = Part("Torso", root, (0, 0.080, 0.520))
    for i, ((z0, r0), (z1, r1)) in enumerate(zip(profile, profile[1:])):
        body.tube("Chatarra" if i == 0 else "Cuerpo", axis + Vector((0, 0, z0)), axis + Vector((0, 0, z1)), r0, r1, 16)
    # Boca de abajo, oscura, y fajas alrededor.
    body.tube("Oscuro", axis + Vector((0, 0, 0.375)), axis + Vector((0, 0, 0.400)), 0.290, 0.300, 16)
    for z, high, mat in ((0.500, 0.026, "Equipo"), (0.640, 0.012, "Metal"), (0.820, 0.022, "Equipo")):
        body.tube(mat, axis + Vector((0, 0, z)), axis + Vector((0, 0, z + high)), radius(z) + 0.010, radius(z + high) + 0.010, 16)
    # Paneles con tachones, como los de las campanas antiguas, y runas apagadas debajo.
    for turn in (0.18, 0.32, 0.50, 0.68, 0.82):
        for side in (-0.052, 0.052):
            body.loft("Metal", [(skin(turn + side, 0.530), 0.010, 0.008), (skin(turn + side, 0.815), 0.010, 0.008)])
        for z in (0.690, 0.735, 0.780):
            for k in (-0.026, 0, 0.026):
                at = skin(turn + k, z)
                way = (skin(turn + k, z, 0.1) - at).normalized()
                body.tube("Chatarra", at - way * 0.004, at + way * 0.022, 0.012, 0.007, 6)
        body.loft("Oscuro", [(skin(turn, 0.548), 0.034, 0.006), (skin(turn, 0.622), 0.030, 0.006)], side=(cos(tau * turn), sin(tau * turn), 0))
    # Asa de arriba, con viga.
    for i in range(8):
        a, b = tau * (i / 8 * 0.5 - 0.25), tau * ((i + 1) / 8 * 0.5 - 0.25)
        spot = lambda t: axis + Vector((sin(t) * 0.085, 0, 0.965 + cos(t) * 0.095))
        body.tube("Metal", spot(a), spot(b), 0.024, 0.024, 8)
    body.tube("Chatarra", axis + Vector((0, -0.030, 1.062)), axis + Vector((0, 0.030, 1.062)), 0.030, 0.030, 8)
    # Cuello.
    body.tube("Metal", (0, -0.140, 0.690), (0, -0.215, 0.700), 0.150, 0.138, 12)
    body.tube("Oscuro", (0, -0.200, 0.700), (0, -0.270, 0.705), 0.118, 0.110, 12)
    body = body.build(col)

    # Los turnos en que repite, la campana se enciende: runas, faja y bocinas.
    glow = Part("Forma2_Runas", body, axis + Vector((0, 0, 0.560)))
    glow.tube("Luz", axis + Vector((0, 0, 0.424)), axis + Vector((0, 0, 0.440)), 0.348, 0.348, 16)
    glow.tube("Luz", axis + Vector((0, 0, 0.848)), axis + Vector((0, 0, 0.860)), radius(0.848) + 0.016, radius(0.860) + 0.016, 16)
    for turn in (0.18, 0.32, 0.50, 0.68, 0.82):
        side = (cos(tau * turn), sin(tau * turn), 0)
        glow.loft("Luz", [(skin(turn, 0.550, 0.010), 0.006, 0.006), (skin(turn, 0.622, 0.010), 0.006, 0.006)], side=side)
        for z in (0.562, 0.586, 0.610):
            glow.loft("Luz", [(skin(turn - 0.016, z, 0.010), 0.005, 0.005), (skin(turn + 0.016, z, 0.010), 0.005, 0.005)], side=(0, 0, 1))
    glow.build(col, 0)

    # Badajo colgando adentro.
    clapper = Part("Tentaculo_Badajo", body, (0, 0.080, 0.420))
    clapper.tube("Metal", (0, 0.080, 0.430), (0, 0.080, 0.300), 0.018, 0.022, 8)
    clapper.tube("Chatarra", (0, 0.080, 0.310), (0, 0.080, 0.255), 0.036, 0.058, 10)
    clapper.tube("Chatarra", (0, 0.080, 0.255), (0, 0.080, 0.215), 0.058, 0.030, 10)
    clapper.build(col)

    # Cabeza de perro guardián: hocico ancho, ceño y colmillos.
    head = Part("Cabeza", body, (0, -0.220, 0.710))
    head.loft("Cuerpo", [((0, -0.190, 0.812), 0.150, 0.070), ((0, -0.300, 0.836), 0.176, 0.086), ((0, -0.420, 0.810), 0.158, 0.066), ((0, -0.520, 0.785), 0.118, 0.044)], cut=0.5)
    head.loft("Oscuro", [((0, -0.200, 0.752), 0.128, 0.024), ((0, -0.500, 0.742), 0.098, 0.014)])
    head.loft("Metal", [((0, -0.505, 0.826), 0.050, 0.018), ((0, -0.548, 0.806), 0.044, 0.024)])
    head.loft("Equipo", [((0, -0.200, 0.896), 0.030, 0.012), ((0, -0.320, 0.922), 0.044, 0.014), ((0, -0.440, 0.872), 0.024, 0.012)])
    head.tube("Chatarra", (0, -0.352, 0.900), (0, -0.366, 0.934), 0.030, 0.022, 8)
    for s in (-1, 1):
        p = mirror(s)
        head.tube("Metal", p(0.120, -0.235, 0.690), p(0.186, -0.235, 0.690), 0.062, 0.054, 10)
        head.tube("Equipo", p(0.182, -0.235, 0.690), p(0.194, -0.235, 0.690), 0.032, 0.028, 10)
        # Ojos hundidos bajo cejas gruesas, y rulos de piedra en las mejillas.
        head.loft("Oscuro", [(p(0.052, -0.458, 0.848), 0.032, 0.020), (p(0.146, -0.396, 0.866), 0.038, 0.020)], side=(0, 0, 1))
        head.loft("Luz", [(p(0.066, -0.474, 0.844), 0.016, 0.014), (p(0.142, -0.420, 0.862), 0.025, 0.014)], side=(0, 0, 1))
        head.loft("Equipo", [(p(0.030, -0.478, 0.874), 0.012, 0.020), (p(0.110, -0.420, 0.922), 0.018, 0.026), (p(0.184, -0.330, 0.962), 0.009, 0.013)], side=(0, 0, 1))
        for y, z, r in ((-0.300, 0.780, 0.044), (-0.225, 0.800, 0.052)):
            head.tube("Cuerpo", p(0.140, y, z), p(0.192, y, z), r, r * 0.86, 8)
            head.tube("Metal", p(0.188, y, z), p(0.200, y, z), r * 0.45, r * 0.36, 8)
        for x, y, long, r in ((0.030, -0.522, 0.040, 0.014), (0.086, -0.508, 0.096, 0.022), (0.112, -0.440, 0.044, 0.016), (0.126, -0.380, 0.040, 0.015)):
            head.tube("Metal", p(x, y, 0.752), p(x, y - 0.006, 0.752 - long), r, 0.002, 5)
    head = head.build(col)

    # Mandíbula, dibujada abierta: gira sobre la bisagra.
    hinge, open_by = Vector((0, -0.235, 0.690)), radians(25)

    def drop(x, y, z):
        d = Vector((0, y, z)) - hinge
        return Vector((x, hinge.y + d.y * cos(open_by) - d.z * sin(open_by), hinge.z + d.y * sin(open_by) + d.z * cos(open_by)))

    jaw = Part("Mandibula", head, hinge)
    jaw.loft("Cuerpo", [(drop(0, -0.215, 0.655), 0.128, 0.040), (drop(0, -0.360, 0.640), 0.146, 0.046), (drop(0, -0.505, 0.665), 0.108, 0.034)], cut=0.5)
    jaw.loft("Oscuro", [(drop(0, -0.230, 0.698), 0.104, 0.010), (drop(0, -0.480, 0.698), 0.084, 0.010)])
    jaw.loft("Equipo", [(drop(0, -0.300, 0.598), 0.050, 0.010), (drop(0, -0.480, 0.628), 0.036, 0.010)])
    # Barba de placas, de guardián de templo.
    for x, long in ((-0.052, 0.050), (0, 0.075), (0.052, 0.050)):
        jaw.loft("Chatarra", [(drop(x, -0.490, 0.645), 0.022, 0.014), (drop(x * 0.9, -0.505, 0.645 - long), 0.010, 0.008)])
    for s in (-1, 1):
        for x, y, long, r in ((0.030, -0.505, 0.036, 0.014), (0.064, -0.498, 0.066, 0.019), (0.108, -0.425, 0.040, 0.015), (0.122, -0.365, 0.036, 0.014)):
            jaw.tube("Metal", drop(x * s, y, 0.688), drop(x * s, y - 0.006, 0.688 + long), r, 0.002, 5)
    jaw.build(col)

    # De serie: el parlante de la garganta.
    gun = Part("Arma_serie", head, (0, -0.300, 0.685))
    speaker(gun, (0, -0.305, 0.682), (0, -1, -0.12), 0.078)
    gun.tube("Luz", (0, -0.330, 0.679), (0, -0.342, 0.677), 0.074, 0.070, 14)
    gun.build(col)
    anchor("Ancla_Arma", col, head, (0, -0.385, 0.672), (0.78, 0.78, 0.78))
    # El mortero apunta al cielo: se acuesta para que el tubo salga por la boca y no por el hocico.
    anchor("Lugar_mortero_nova", col, head, (0, -0.440, 0.625), (0.78, 0.78, 0.78), (42, 0, 0))

    for s, tag in SIDES:
        p = mirror(s)
        # Orejas: bocinas de gramófono que salen de la nuca y se abren al frente.
        path = [p(0.120, -0.235, 0.870), p(0.185, -0.175, 0.960), p(0.232, -0.170, 1.060), p(0.255, -0.215, 1.130)]
        horn = Part("Bocina_" + tag, head, path[0])
        for i, (a, b) in enumerate(zip(path, path[1:])):
            horn.tube("Metal" if i == 1 else "Oscuro", a, b, 0.034 + i * 0.004, 0.038 + i * 0.004, 8)
        start, way = Vector(path[-1]), Vector((0.18 * s, -1, 0.14)).normalized()
        flare = [(-0.020, 0.044), (0.050, 0.062), (0.105, 0.098), (0.140, 0.148)]
        for (d0, r0), (d1, r1) in zip(flare, flare[1:]):
            horn.tube("Cuerpo", start + way * d0, start + way * d1, r0, r1, 10)
        horn.tube("Chatarra", start + way * 0.134, start + way * 0.152, 0.154, 0.154, 10)
        horn.tube("Oscuro", start + way * 0.146, start + way * 0.156, 0.136, 0.130, 10)
        horn.tube("Equipo", start + way * 0.150, start + way * 0.164, 0.094, 0.084, 10)
        horn.tube("Oscuro", start + way * 0.158, start + way * 0.168, 0.066, 0.060, 10)
        horn.tube("Luz", start + way * 0.160, start + way * 0.186, 0.036, 0.026, 10)
        horn = horn.build(col)
        ring = Part("Forma2_Oreja_" + tag, horn, start + way * 0.160)
        ring.tube("Luz", start + way * 0.152, start + way * 0.162, 0.128, 0.122, 10)
        ring.tube("Oscuro", start + way * 0.154, start + way * 0.165, 0.108, 0.104, 10)
        ring.tube("Luz", start + way * 0.156, start + way * 0.170, 0.088, 0.060, 10)
        ring.build(col, 0)

        for y, end, rear in ((-0.130, "A", 0), (0.290, "T", 1)):
            # Patas cortas y gruesas, con un parlante al costado de cada pie.
            leg = Part(f"Pata_{end}{tag}", body, p(0.250, y, 0.500))
            lean = 0.030 if rear else -0.030
            leg.tube("Metal", p(0.200, y, 0.500), p(0.318, y, 0.500), 0.078, 0.070, 10)
            leg.tube("Chatarra", p(0.314, y, 0.500), p(0.328, y, 0.500), 0.036, 0.030, 8)
            leg.loft("Oscuro", [(p(0.262, y, 0.480), 0.044, 0.056), (p(0.292, y + lean, 0.250), 0.040, 0.048), (p(0.296, y + lean, 0.110), 0.046, 0.054)])
            leg.loft("Cuerpo", [(p(0.284, y, 0.590), 0.036, 0.060), (p(0.304, y, 0.490), 0.058, 0.094), (p(0.304, y + lean * 0.6, 0.350), 0.050, 0.074)], cut=0.5)
            leg.loft("Equipo", [(p(0.304, y + lean * 0.6, 0.342), 0.054, 0.078), (p(0.304, y + lean * 0.7, 0.318), 0.054, 0.078)], cut=0.5)
            leg.loft("Cuerpo", [(p(0.298, y + lean, 0.205), 0.052, 0.064), (p(0.300, y + lean, 0.110), 0.070, 0.090), (p(0.300, y + lean - 0.008, 0.020), 0.082, 0.108)], cut=0.4)
            for dx in (-0.046, 0, 0.046):
                leg.loft("Metal", [(p(0.300 + dx, y + lean - 0.085, 0.046), 0.020, 0.030), (p(0.300 + dx, y + lean - 0.140, 0.018), 0.015, 0.016)])
            leg = leg.build(col)
            foot = Part(f"Bocina_Pie_{end}{tag}", leg, p(0.366, y + lean, 0.098))
            speaker(foot, p(0.368, y + lean, 0.098), (s, 0, 0.08), 0.070)
            foot = foot.build(col)
            lamp = Part(f"Forma2_Pie_{end}{tag}", foot, p(0.380, y + lean, 0.098))
            lamp.tube("Luz", p(0.378, y + lean, 0.098), p(0.388, y + lean, 0.099), 0.066, 0.062, 14)
            lamp.tube("Oscuro", p(0.380, y + lean, 0.098), p(0.391, y + lean, 0.099), 0.050, 0.048, 14)
            lamp.tube("Luz", p(0.382, y + lean, 0.098), p(0.400, y + lean, 0.100), 0.034, 0.024, 14)
            lamp.build(col, 0)
            anchor("Ancla_Pierna_" + ("T" if rear else "") + tag, col, leg, p(0.298, y + lean, 0.215), (1.12, 1.05, 0.82))

    # Cola: una viga articulada con el mazo que golpea la campana.
    path = [(0.385, 0.560), (0.500, 0.590), (0.580, 0.680), (0.590, 0.800)]
    tail = Part("Cola", body, (0, 0.385, 0.560))
    for (y0, z0), (y1, z1) in zip(path, path[1:]):
        tail.tube("Oscuro", (0, y0, z0), (0, y1, z1), 0.030, 0.028, 8)
        tail.tube("Metal", (-0.044, y0, z0), (0.044, y0, z0), 0.038, 0.038, 8)
    tail.tube("Cuerpo", (0, 0.480, 0.830), (0, 0.690, 0.830), 0.062, 0.062, 10)
    for y in (0.484, 0.664):
        tail.tube("Chatarra", (0, y, 0.830), (0, y + 0.022, 0.830), 0.072, 0.072, 10)
    tail.tube("Equipo", (0, 0.570, 0.830), (0, 0.600, 0.830), 0.068, 0.068, 10)
    tail.build(col)
    anchor("Ancla_Armadura", col, body, (0, 0.080, 0.620), (1.0, 1.4, 0.9))
    # El peto protege la garganta por debajo, las hombreras van en los flancos y la espalda sobre el lomo.
    sockets(col, body, ((0, -0.262, 0.500), (0.80, 0.80, 0.66), (14, 0, 0)), ((0.262, 0.080, 0.770), (0.85, 1.10, 0.90), (0, 16, 0)), ((0, 0.290, 0.850), (0.85, 0.85, 0.80), (38, 0, 0)))
    return root


BUILDERS = [build_janus, build_goshawk, build_submarine, build_reaper, build_fish, build_phoenix, build_lion, build_weaver, build_orbit, build_echo]
