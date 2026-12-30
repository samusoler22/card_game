"""Bastión: medio robot, medio tanque. Casco inclinado, cabeza de torreta, hombros de blindaje, orugas en los pies y un cañón por brazo."""
from piezas_base import *


def tread(part, x, half, links=30):
    """Cadena de oruga apoyada en el piso, con las puntas levantadas. Un eslabón por tramo."""
    path = [(-0.150, 0.012), (0.150, 0.012), (0.232, 0.070), (0.236, 0.118), (0.190, 0.162), (-0.190, 0.162), (-0.240, 0.118), (-0.236, 0.070)]
    path = [Vector((x, y, z)) for y, z in path]
    sides = list(zip(path, path[1:] + path[:1]))
    total = sum((b - a).length for a, b in sides)

    def at(way):
        way %= total
        for a, b in sides:
            if way <= (b - a).length:
                return a.lerp(b, way / (b - a).length)
            way -= (b - a).length
        return path[0]
    step = total / links
    for i in range(links):
        a, b = at(i * step), at((i + 0.80) * step)
        part.loft("Oscuro", [(at((i - 0.1) * step), half * 0.80, 0.008), (at((i + 0.9) * step), half * 0.80, 0.008)])
        part.loft("Metal", [(a, half, 0.012), (b, half, 0.012)])


def build():
    col, root = fresh("bastion")
    hips = Part("Cadera", root, (0, 0, 0.42))
    hips.loft("Oscuro", [((0, 0, 0.35), 0.10, 0.08), ((0, 0, 0.42), 0.16, 0.11), ((0, 0, 0.52), 0.14, 0.11)])
    # Faldón de placas remachadas.
    hips.loft("Cuerpo", [((0, -0.120, 0.51), 0.105, 0.030), ((0, -0.155, 0.41), 0.090, 0.032), ((0, -0.125, 0.28), 0.055, 0.020)])
    hips.loft("Equipo", [((0, -0.188, 0.425), 0.060, 0.009), ((0, -0.180, 0.385), 0.056, 0.009)])
    hips.loft("Cuerpo", [((0, 0.115, 0.50), 0.110, 0.028), ((0, 0.140, 0.40), 0.095, 0.028), ((0, 0.120, 0.31), 0.065, 0.018)])
    for s in (-1, 1):
        hips.tube("Metal", (0.068 * s, -0.180, 0.470), (0.068 * s, -0.196, 0.468), 0.013, 0.010, 6)
    hips = hips.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        thigh = Part("Muslo_" + tag, hips, p(0.17, 0, 0.42))
        thigh.tube("Metal", p(0.12, 0, 0.42), p(0.27, 0, 0.42), 0.074)
        thigh.loft("Oscuro", [(p(0.18, 0, 0.42), 0.064, 0.070), (p(0.205, -0.05, 0.25), 0.056, 0.060)])
        thigh.loft("Cuerpo", [(p(0.200, -0.035, 0.475), 0.070, 0.070), (p(0.215, -0.085, 0.37), 0.088, 0.066), (p(0.215, -0.105, 0.285), 0.066, 0.036)], cut=0.45)
        thigh.loft("Metal", [(p(0.306, -0.075, 0.415), 0.012, 0.034), (p(0.306, -0.085, 0.340), 0.012, 0.030)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.205, -0.05, 0.25))
        shin.tube("Metal", p(0.12, -0.05, 0.25), p(0.30, -0.05, 0.25), 0.056)
        shin.loft("Oscuro", [(p(0.205, -0.03, 0.25), 0.058, 0.064), (p(0.21, 0.01, 0.08), 0.055, 0.060)])
        # Rodillera en cuña y bota blindada.
        shin.loft("Cuerpo", [(p(0.210, -0.120, 0.330), 0.050, 0.018), (p(0.212, -0.140, 0.265), 0.078, 0.034), (p(0.212, -0.115, 0.205), 0.066, 0.026)], cut=0.5)
        shin.loft("Cuerpo", [(p(0.210, -0.040, 0.225), 0.080, 0.080), (p(0.210, -0.030, 0.150), 0.098, 0.106), (p(0.210, -0.020, 0.085), 0.100, 0.112)], cut=0.4)
        shin.loft("Equipo", [(p(0.212, -0.176, 0.268), 0.044, 0.008), (p(0.212, -0.158, 0.226), 0.040, 0.008)])
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.215, 0.01, 0.08))
        foot.loft("Cuerpo", [(p(0.205, 0.140, 0.050), 0.080, 0.050), (p(0.205, -0.06, 0.056), 0.092, 0.056), (p(0.205, -0.21, 0.030), 0.082, 0.030)])
        for x in (0.150, 0.205, 0.260):
            foot.loft("Metal", [(p(x, -0.19, 0.034), 0.020, 0.030), (p(x, -0.25, 0.013), 0.015, 0.013)])
        foot = foot.build(col)
        # Orugas de serie: van por fuera del pie y se guardan al comprar otras piernas.
        track = Part("Pierna_serie_Oruga_" + tag, foot, p(0.345, 0.0, 0.09))
        track.loft("Oscuro", [(p(0.330, -0.190, 0.090), 0.026, 0.040), (p(0.330, 0.190, 0.090), 0.026, 0.040)])
        tread(track, 0.345 * s, 0.046)
        track.loft("Cuerpo", [(p(0.345, 0.255, 0.165), 0.056, 0.008), (p(0.345, 0.190, 0.196), 0.058, 0.012), (p(0.345, -0.190, 0.196), 0.058, 0.012), (p(0.345, -0.265, 0.160), 0.056, 0.008)], side=(1, 0, 0))
        track.loft("Equipo", [(p(0.402, 0.170, 0.194), 0.006, 0.010), (p(0.402, -0.170, 0.194), 0.006, 0.010)])
        track = track.build(col)
        for i, (y, z, r) in enumerate(((-0.192, 0.106, 0.036), (-0.105, 0.072, 0.047), (0.0, 0.072, 0.047), (0.105, 0.072, 0.047), (0.188, 0.106, 0.036))):
            wheel = Part(f"Rueda_{tag}{i}", track, p(0.365, y, z))
            wheel.tube("Cuerpo", p(0.345, y, z), p(0.390, y, z), r, r * 0.94, 10)
            wheel.tube("Oscuro", p(0.388, y, z), p(0.394, y, z), r * 0.68, r * 0.62, 10)
            wheel.tube("Metal", p(0.390, y, z), p(0.402, y, z), r * 0.34, r * 0.26, 6)
            wheel.build(col, 0)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.215, 0.08, 0.225), (1.4, 1.12, 0.9))

    torso = Part("Torso", hips, (0, 0, 0.50))
    torso.tube("Metal", (0, 0, 0.49), (0, 0, 0.56), 0.150, 0.165, 14)
    # Casco de tanque: una cuña de lado a lado, con la placa del frente inclinada.
    low, nose, brow = Vector((0, -0.120, 0.545)), Vector((0, -0.232, 0.690)), Vector((0, -0.095, 0.930))
    torso.plate("Cuerpo", [low, nose, brow, (0, 0.120, 0.955), (0, 0.165, 0.860), (0, 0.150, 0.620), (0, 0.070, 0.535)], 0.500, 0.93)
    slope = (brow - nose).normalized()
    out = Vector((0, -slope.z, slope.y))

    def front(x, t, lift=0.0):
        return nose.lerp(brow, t) + Vector((x, 0, 0)) + out * lift
    # Mirilla del conductor con su visera.
    torso.loft("Oscuro", [(front(-0.105, 0.70, 0.004), 0.024, 0.012), (front(0.105, 0.70, 0.004), 0.024, 0.012)], side=slope)
    torso.loft("Luz", [(front(-0.085, 0.70, 0.014), 0.008, 0.006), (front(0.085, 0.70, 0.014), 0.008, 0.006)], side=slope)
    torso.loft("Metal", [(front(-0.120, 0.84, 0.014), 0.012, 0.020), (front(0.120, 0.84, 0.014), 0.012, 0.020)], side=slope)
    for s in (-1, 1):
        # Franja del equipo, faros con aro y ganchos de remolque.
        torso.loft("Equipo", [(front(0.190 * s, 0.08, 0.004), 0.026, 0.008), (front(0.190 * s, 0.94, 0.004), 0.026, 0.008)])
        at = Vector((0.165 * s, -0.196, 0.625))
        torso.tube("Metal", at, at + Vector((0, -0.050, 0)), 0.034, 0.040, 10)
        torso.tube("Luz", at + Vector((0, -0.046, 0)), at + Vector((0, -0.056, 0)), 0.030, 0.026, 10)
        for t in (0.10, 0.90):
            torso.tube("Metal", front(0.140 * s, t, -0.004), front(0.140 * s, t, 0.012), 0.013, 0.010, 6)
    torso.ring("Metal", (0, -0.010, 0.955), 0.150, 0.040, 0.016, 16)
    # Motor: tapa con rejillas, dos silenciadores acostados y escapes cortos.
    torso.loft("Oscuro", [((0, 0.170, 0.640), 0.170, 0.040), ((0, 0.185, 0.850), 0.170, 0.040)])
    for i in range(5):
        torso.loft("Metal", [((-0.150, 0.226, 0.660 + i * 0.042), 0.010, 0.012), ((0.150, 0.226, 0.660 + i * 0.042), 0.010, 0.012)], side=(0, 0, 1))
    for s in (-1, 1):
        torso.tube("Cuerpo", (0.030 * s, 0.205, 0.905), (0.200 * s, 0.205, 0.905), 0.046, 0.046, 10)
        torso.tube("Equipo", (0.100 * s, 0.205, 0.905), (0.125 * s, 0.205, 0.905), 0.050, 0.050, 10)
        torso.tube("Oscuro", (0.175 * s, 0.215, 0.920), (0.185 * s, 0.250, 1.060), 0.030, 0.028, 8)
        torso.tube("Metal", (0.184 * s, 0.247, 1.040), (0.186 * s, 0.253, 1.072), 0.037, 0.037, 8)
        torso.tube("Luz", (0.186 * s, 0.253, 1.068), (0.1862 * s, 0.254, 1.078), 0.024, 0.022, 8)
    torso = torso.build(col)
    # Eslabones de repuesto sobre la nariz del casco: blindaje extra, se guarda con otra armadura.
    spare = Part("Armadura_serie_Eslabones", torso, front(0, 0.22))
    for i in range(5):
        x = (i - 2) * 0.056
        spare.loft("Metal", [(front(x, 0.10, 0.014), 0.024, 0.012), (front(x, 0.40, 0.014), 0.024, 0.012)])
        spare.loft("Oscuro", [(front(x, 0.20, 0.026), 0.016, 0.006), (front(x, 0.30, 0.026), 0.016, 0.006)])
    spare.build(col)

    # Cabeza: una torreta baja y ancha, con ranura de visión y escotilla.
    head = Part("Cabeza", torso, (0, -0.05, 0.95))
    head.tube("Oscuro", (0, -0.020, 0.945), (0, -0.020, 0.985), 0.112, 0.112, 14)
    head.loft("Cuerpo", [((0, -0.030, 0.975), 0.122, 0.125), ((0, -0.030, 1.030), 0.142, 0.150), ((0, -0.015, 1.095), 0.098, 0.104)], cut=0.75)
    head.loft("Oscuro", [((-0.078, -0.172, 1.030), 0.022, 0.016), ((0.078, -0.172, 1.030), 0.022, 0.016)], side=(0, 0, 1))
    for s in (-1, 1):
        head.loft("Luz", [((0.020 * s, -0.188, 1.030), 0.009, 0.006), ((0.066 * s, -0.188, 1.032), 0.012, 0.006)], side=(0, 0, 1))
        # Lanzahumos a los costados.
        for i in range(3):
            y = -0.060 + i * 0.042
            head.tube("Metal", (0.128 * s, y, 1.030), (0.172 * s, y - 0.030, 1.062), 0.017, 0.017, 8)
            head.tube("Oscuro", (0.170 * s, y - 0.029, 1.0605), (0.1735 * s, y - 0.031, 1.063), 0.012, 0.012, 8)
    head.loft("Cuerpo", [((-0.092, -0.176, 1.058), 0.012, 0.026), ((0.092, -0.176, 1.058), 0.012, 0.026)], side=(0, 0, 1))
    head.loft("Equipo", [((0, -0.128, 1.082), 0.026, 0.008), ((0, -0.092, 1.100), 0.026, 0.008)])
    head.tube("Metal", (0.035, 0.015, 1.088), (0.035, 0.015, 1.122), 0.056, 0.052, 10)
    head.tube("Equipo", (0.035, 0.015, 1.120), (0.035, 0.015, 1.132), 0.044, 0.038, 10)
    head.tube("Oscuro", (-0.070, 0.060, 1.070), (-0.078, 0.085, 1.270), 0.007, 0.004, 5)
    head.tube("Luz", (-0.078, 0.085, 1.265), (-0.0785, 0.087, 1.282), 0.009, 0.007, 6)
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        arm = Part("Brazo_" + tag, torso, p(0.27, 0.0, 0.84))
        arm.tube("Metal", p(0.20, 0, 0.84), p(0.33, 0, 0.84), 0.080)
        # Hombro: bloque de blindaje con las caras inclinadas.
        arm.loft("Cuerpo", [(p(0.350, 0, 0.700), 0.070, 0.135), (p(0.358, 0, 0.800), 0.102, 0.190), (p(0.345, 0, 0.950), 0.092, 0.172), (p(0.318, 0, 1.025), 0.050, 0.110)], cut=0.45)
        arm.loft("Oscuro", [(p(0.340, 0.0, 0.74), 0.055, 0.060), (p(0.345, 0.03, 0.60), 0.052, 0.058)])
        arm = arm.build(col)
        # Faldón lateral, como los que llevan los tanques contra los disparos.
        skirt = Part("Armadura_serie_Faldon_" + tag, arm, p(0.455, 0, 0.83))
        for y in (-0.112, 0.0, 0.112):
            skirt.plate("Cuerpo", [p(0.474, y - 0.052, 0.905), p(0.474, y + 0.052, 0.905), p(0.486, y + 0.052, 0.735), p(0.486, y - 0.052, 0.735)], 0.022, 0.90)
            skirt.plate("Equipo", [p(0.484, y - 0.046, 0.795), p(0.484, y + 0.046, 0.795), p(0.488, y + 0.046, 0.765), p(0.488, y - 0.046, 0.765)], 0.026, 0.95)
            skirt.tube("Metal", p(0.470, y, 0.875), p(0.494, y, 0.875), 0.012, 0.009, 6)
        for y in (-0.10, 0.10):
            skirt.tube("Metal", p(0.420, y, 0.860), p(0.476, y, 0.860), 0.014, 0.014, 6)
        skirt.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.345, 0.03, 0.60))
        fore.tube("Metal", p(0.27, 0.03, 0.60), p(0.42, 0.03, 0.60), 0.062)
        fore.loft("Cuerpo", [(p(0.35, 0.120, 0.615), 0.056, 0.060), (p(0.35, 0.0, 0.595), 0.090, 0.092), (p(0.35, -0.130, 0.565), 0.096, 0.096)], cut=0.5)
        fore.loft("Equipo", [(p(0.35, 0.0, 0.690), 0.040, 0.010), (p(0.35, -0.105, 0.668), 0.040, 0.010)])
        if s < 0:
            # Brazo derecho: el mantelete donde calza el cañón, o el arma que se compre.
            fore.tube("Metal", p(0.35, -0.115, 0.560), p(0.35, -0.180, 0.557), 0.090, 0.072, 12)
            fore = fore.build(col)
            gun = Part("Arma_serie", fore, p(0.35, -0.17, 0.557))
            gun.tube("Cuerpo", p(0.35, -0.165, 0.557), p(0.35, -0.225, 0.555), 0.064, 0.050, 12)
            gun.tube("Oscuro", p(0.35, -0.215, 0.555), p(0.35, -0.430, 0.551), 0.038, 0.033, 12)
            gun.tube("Equipo", p(0.35, -0.300, 0.553), p(0.35, -0.325, 0.553), 0.043, 0.043, 12)
            for y in (-0.420, -0.468):
                gun.tube("Metal", p(0.35, y, 0.551), p(0.35, y - 0.030, 0.550), 0.054, 0.054, 10)
            gun.tube("Oscuro", p(0.35, -0.440, 0.551), p(0.35, -0.480, 0.550), 0.040, 0.040, 10)
            gun.tube("Luz", p(0.35, -0.494, 0.550), p(0.35, -0.502, 0.550), 0.030, 0.028, 10)
            gun.build(col)
            anchor("Ancla_Arma", col, fore, p(0.35, -0.17, 0.555), (1.12, 1.12, 1.12))
        else:
            # Brazo izquierdo: el puño de demolición de siempre, con nudillos.
            fore.loft("Oscuro", [(p(0.35, -0.12, 0.56), 0.065, 0.065), (p(0.35, -0.17, 0.55), 0.065, 0.065)])
            fore.loft("Metal", [(p(0.35, -0.160, 0.548), 0.084, 0.082), (p(0.35, -0.275, 0.540), 0.080, 0.076)])
            for k in (-0.054, -0.018, 0.018, 0.054):
                fore.loft("Oscuro", [(p(0.35 + k, -0.268, 0.562), 0.014, 0.036), (p(0.35 + k, -0.296, 0.560), 0.011, 0.028)])
            fore.build(col)
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.80), (1.18, 1.42, 1.25))
    return root
