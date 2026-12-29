"""Los otros cuatro principales. Cada uno se reconoce por su silueta:
Aguja, telescopio en zancos con una retícula detrás; Ariete, encorvado con cuernos; Colmena, abdomen de celdas; Forja, grúa y chimenea."""
from math import cos, sin, tau
from piezas_base import *


def mirror(s):
    return lambda x, y, z: (x * s, y, z)


def stock(col, fore, at):
    """Arma de serie sobre el antebrazo derecho, apuntando al frente."""
    x, y, z = at
    gun = Part("Arma_serie", fore, at)
    gun.loft("Metal", [((x, y, z), 0.030, 0.032), ((x, y - 0.15, z - 0.005), 0.026, 0.028)])
    gun.tube("Oscuro", (x, y - 0.14, z - 0.005), (x, y - 0.27, z - 0.008), 0.016)
    gun.tube("Luz", (x, y - 0.262, z - 0.008), (x, y - 0.276, z - 0.008), 0.011)
    gun.build(col)


def around(center, radius, turn, y=0.0):
    """Punto de un círculo parado, mirando al frente. turn va en vueltas, desde arriba."""
    x, _, z = center
    return Vector((x + radius * sin(tau * turn), y, z + radius * cos(tau * turn)))


def hoop(part, mat, center, inner, outer, depth, sides=24, first=0.0, last=1.0):
    """Aro parado, mirando al frente; con first y last queda en arco."""
    y, step = center[1], (last - first) / sides
    for i in range(sides):
        a, b = first + step * i, first + step * (i + 1)
        part.plate(mat, [around(center, inner, a, y), around(center, outer, a, y), around(center, outer, b, y), around(center, inner, b, y)], depth, 1.0, axis=(0, 1, 0))


def build_needle():
    """Aguja: un telescopio en zancos. Ojo enorme con pétalos de diafragma, retícula que gira detrás de la cabeza,
    cintura de avispa, capa de púas y un rifle más largo que sus brazos."""
    col, root = fresh("aguja")
    hips = Part("Cadera", root, (0, 0, 0.70))
    hips.loft("Oscuro", [((0, 0, 0.62), 0.036, 0.040), ((0, 0, 0.70), 0.085, 0.060), ((0, 0, 0.77), 0.040, 0.040)])
    hips.loft("Cuerpo", [((0, -0.055, 0.76), 0.044, 0.018), ((0, -0.080, 0.67), 0.038, 0.020), ((0, -0.060, 0.52), 0.006, 0.006)])
    for s in (-1, 1):
        p = mirror(s)
        hips.plate("Cuerpo", [p(0.060, -0.040, 0.765), p(0.155, 0.010, 0.735), p(0.190, 0.050, 0.560), p(0.090, 0.000, 0.660)], 0.022, 0.85, axis=(0.5 * s, -1, 0))
    hips = hips.build(col)

    # Zancos: rodilla con púa hacia adelante y el pie es una aguja con dos espolones.
    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.10, 0, 0.70))
        thigh.tube("Metal", p(0.06, 0, 0.70), p(0.15, 0, 0.70), 0.044)
        thigh.loft("Oscuro", [(p(0.110, 0, 0.70), 0.024, 0.032), (p(0.150, -0.105, 0.43), 0.017, 0.022)])
        thigh.loft("Cuerpo", [(p(0.118, -0.018, 0.68), 0.026, 0.036), (p(0.132, -0.062, 0.57), 0.036, 0.042), (p(0.146, -0.110, 0.46), 0.018, 0.018)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.150, -0.105, 0.43))
        shin.tube("Metal", p(0.112, -0.105, 0.43), p(0.188, -0.105, 0.43), 0.034)
        shin.tube("Luz", p(0.186, -0.105, 0.43), p(0.193, -0.105, 0.43), 0.020)
        shin.loft("Oscuro", [(p(0.150, -0.100, 0.43), 0.018, 0.022), (p(0.165, 0.035, 0.13), 0.013, 0.016)])
        shin.loft("Cuerpo", [(p(0.150, -0.150, 0.55), 0.004, 0.005), (p(0.150, -0.142, 0.43), 0.026, 0.020), (p(0.157, -0.070, 0.29), 0.032, 0.032), (p(0.165, 0.020, 0.13), 0.016, 0.018)])
        shin.loft("Equipo", [(p(0.151, -0.160, 0.45), 0.012, 0.008), (p(0.156, -0.106, 0.31), 0.012, 0.008)])
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.165, 0.035, 0.12))
        foot.tube("Metal", p(0.135, 0.035, 0.12), p(0.195, 0.035, 0.12), 0.027)
        foot.loft("Cuerpo", [(p(0.165, 0.035, 0.115), 0.022, 0.026), (p(0.165, -0.060, 0.055), 0.020, 0.018), (p(0.165, -0.215, 0.006), 0.004, 0.005)])
        for dx in (-0.095, 0.095):
            foot.loft("Metal", [(p(0.165, 0.035, 0.110), 0.014, 0.016), (p(0.165 + dx, 0.120, 0.006), 0.004, 0.005)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.163, -0.015, 0.245), (0.85, 0.95, 0.98))

    # Cintura de avispa que se abre en un pecho de alerones.
    torso = Part("Torso", hips, (0, 0, 0.76))
    torso.tube("Metal", (0, 0, 0.74), (0, 0.005, 0.88), 0.034, 0.030, 8)
    for z in (0.785, 0.830, 0.875):
        torso.ring("Oscuro", (0, 0.004, z), 0.046, 0.016, 0.010, 10)
    torso.loft("Oscuro", [((0, 0.005, 0.87), 0.040, 0.036), ((0, 0.010, 1.00), 0.120, 0.072), ((0, 0.010, 1.09), 0.080, 0.056)])
    torso.loft("Cuerpo", [((0, -0.050, 0.86), 0.010, 0.010), ((0, -0.088, 0.98), 0.076, 0.030), ((0, -0.070, 1.08), 0.096, 0.026)])
    torso.tube("Metal", (0, -0.095, 0.995), (0, -0.128, 0.995), 0.032, 0.028, 12)
    torso.tube("Luz", (0, -0.120, 0.995), (0, -0.136, 0.995), 0.020, 0.016, 12)
    for s in (-1, 1):
        p = mirror(s)
        torso.plate("Equipo", [p(0.030, -0.116, 1.055), p(0.120, -0.088, 1.105), p(0.098, -0.098, 1.000), p(0.045, -0.114, 0.960)], 0.018, 0.85, axis=(0.2 * s, -1, 0))
        torso.loft("Metal", [(p(0.090, 0.010, 1.055), 0.030, 0.036), (p(0.150, 0.005, 1.055), 0.024, 0.028)])
        # Cuello alto: dos hojas que enmarcan la cabeza.
        torso.plate("Cuerpo", [p(0.060, 0.040, 1.060), p(0.128, 0.050, 1.090), p(0.170, 0.110, 1.290), p(0.095, 0.080, 1.160)], 0.020, 0.85, axis=(0.6 * s, -1, 0.2))
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, 0.01, 1.10))
    eye = (0, 0, 1.235)
    at = lambda y: (0, y, 1.235)
    head.tube("Metal", (0, 0.010, 1.08), (0, 0.005, 1.19), 0.026, 0.030, 8)
    head.tube("Cuerpo", at(0.150), at(0.040), 0.040, 0.066, 12)
    head.tube("Oscuro", at(0.045), at(-0.050), 0.058, 0.058, 12)
    head.tube("Equipo", at(0.010), at(-0.016), 0.066, 0.066, 12)
    head.tube("Cuerpo", at(-0.045), at(-0.130), 0.068, 0.088, 12)
    head.tube("Oscuro", at(-0.120), at(-0.165), 0.082, 0.082, 12)
    head.tube("Luz", at(-0.150), at(-0.176), 0.062, 0.050, 12)
    head.tube("Oscuro", at(-0.170), at(-0.184), 0.024, 0.020, 12)
    # Pétalos del diafragma, abiertos como una flor alrededor de la lente.
    for i in range(8):
        t = i / 8
        out, side = Vector((sin(tau * t), 0, cos(tau * t))), Vector((cos(tau * t), 0, -sin(tau * t)))
        base, tip = Vector(at(-0.105)) + out * 0.080, Vector(at(-0.215)) + out * (0.185 if i % 2 else 0.158)
        middle = base.lerp(tip, 0.45)
        head.plate("Cuerpo" if i % 2 else "Equipo", [base - side * 0.024, middle - side * 0.040, tip + side * 0.010, middle + side * 0.034, base + side * 0.024], 0.014, 0.88, axis=out * 0.9 + Vector((0, 0.8, 0)))
    # Mira chica al costado y visor de puntería arriba.
    head.tube("Metal", (-0.082, 0.060, 1.300), (-0.082, -0.050, 1.300), 0.020, 0.024, 8)
    head.tube("Luz", (-0.082, -0.044, 1.300), (-0.082, -0.056, 1.300), 0.018, 0.014, 8)
    head = head.build(col)

    # Retícula gigante: aro con cuatro agujas y marcas finas. Gira despacio.
    scope = Part("Reticula", head, (0, 0.185, 1.235))
    back = (0, 0.185, 1.235)
    scope.tube("Metal", (0, 0.140, 1.235), (0, 0.205, 1.235), 0.034, 0.026, 12)
    for i in range(4):
        hoop(scope, "Cuerpo" if i % 2 else "Equipo", back, 0.222, 0.248, 0.020, 6, i / 4 + 0.030, (i + 1) / 4 - 0.030)
        t = i / 4
        out, side = Vector((sin(tau * t), 0, cos(tau * t))), Vector((cos(tau * t), 0, -sin(tau * t)))
        c = Vector(back)
        scope.plate("Metal", [c + out * 0.045 - side * 0.008, c + out * 0.200 - side * 0.006, c + out * 0.200 + side * 0.006, c + out * 0.045 + side * 0.008], 0.012, 1.0, axis=(0, 1, 0))
        scope.plate("Cuerpo", [c + out * 0.185, c + out * 0.232 - side * 0.022, c + out * 0.325, c + out * 0.232 + side * 0.022], 0.022, 0.75, axis=(0, 1, 0))
        scope.plate("Luz", [c + out * 0.205, c + out * 0.235 - side * 0.010, c + out * 0.285, c + out * 0.235 + side * 0.010], 0.030, 0.8, axis=(0, 1, 0))
        for k in (1, 2):
            a = t + k / 12
            scope.plate("Luz", [around(back, 0.196, a - 0.004, 0.185), around(back, 0.226, a - 0.006, 0.185), around(back, 0.226, a + 0.006, 0.185), around(back, 0.196, a + 0.004, 0.185)], 0.012, 0.9, axis=(0, 1, 0))
    scope.build(col)

    # Capa de púas que cae hasta las rodillas.
    cape = Part("Cola", torso, (0, 0.080, 1.040))
    for i in range(7):
        k = i - 3
        top, low = Vector((k * 0.030, 0.085, 1.060)), Vector((k * 0.088, 0.300 - abs(k) * 0.020, 0.300 + abs(k) * 0.090))
        wide, wing = Vector((0.017, 0, 0)), top.lerp(low, 0.45) + Vector((0, 0.030, 0))
        cape.plate("Equipo" if i % 2 else "Cuerpo", [top - wide, wing - wide * 1.6, low, wing + wide * 1.6, top + wide], 0.016 + 0.004 * (i % 2), 0.88, axis=(0, 1, 0.25))
    cape.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(0.165, 0, 1.05))
        arm.tube("Metal", p(0.135, 0, 1.05), p(0.215, 0, 1.05), 0.036)
        arm.loft("Cuerpo", [(p(0.232, 0.010, 0.930), 0.008, 0.016), (p(0.212, 0, 1.04), 0.032, 0.048), (p(0.198, 0, 1.095), 0.024, 0.036)])
        arm.loft("Oscuro", [(p(0.205, 0, 1.01), 0.018, 0.022), (p(0.228, 0.045, 0.83), 0.013, 0.017)])
        arm = arm.build(col)
        # Hombreras de púa: hojas largas hacia afuera y arriba. Se guardan al ponerse una armadura.
        spikes = Part("Armadura_serie_" + tag, arm, p(0.215, 0, 1.08))
        for j, (reach, rise, dy) in enumerate(((0.175, 0.150, 0.030), (0.170, 0.060, 0.060), (0.130, -0.015, 0.080))):
            spikes.plate("Equipo" if j == 1 else "Cuerpo", [p(0.200, -0.045 + j * 0.030, 1.095 - j * 0.028), p(0.245, 0.000 + j * 0.020, 1.120 - j * 0.028), p(0.200 + reach, dy, 1.085 + rise), p(0.235, 0.045 + j * 0.010, 1.070 - j * 0.028)], 0.020, 0.80, axis=(-rise * s, -0.03, reach))
        spikes.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.228, 0.045, 0.82))
        fore.tube("Metal", p(0.198, 0.045, 0.82), p(0.258, 0.045, 0.82), 0.026)
        fore.loft("Oscuro", [(p(0.228, 0.035, 0.82), 0.016, 0.020), (p(0.228, -0.200, 0.79), 0.014, 0.018)])
        fore.loft("Cuerpo", [(p(0.236, 0.190, 0.880), 0.003, 0.004), (p(0.234, 0.050, 0.835), 0.020, 0.022), (p(0.232, -0.040, 0.822), 0.028, 0.034), (p(0.228, -0.165, 0.798), 0.018, 0.022)])
        if s > 0:
            for dx in (-0.020, 0, 0.020):
                fore.loft("Metal", [(p(0.228 + dx * 0.6, -0.190, 0.790), 0.008, 0.010), (p(0.228 + dx * 1.3, -0.290, 0.765), 0.002, 0.003)])
        fore = fore.build(col)
        if s < 0:
            # Rifle aguja: caño larguísimo con tres aros que lo acompañan hasta la punta.
            g = lambda y, dz=0.0: p(0.228, y, 0.800 + dz)
            gun = Part("Arma_serie", fore, g(-0.10))
            gun.loft("Cuerpo", [(g(0.160, -0.030), 0.010, 0.034), (g(0.030, 0.004), 0.018, 0.022)])
            gun.loft("Metal", [(g(0.040), 0.024, 0.032), (g(-0.230), 0.020, 0.026)])
            gun.tube("Oscuro", g(-0.220), g(-0.640), 0.013, 0.009, 8)
            for i in range(3):
                y = -0.300 - i * 0.115
                hoop(gun, "Equipo", g(y), 0.024 - i * 0.004, 0.036 - i * 0.005, 0.016, 10)
                gun.loft("Metal", [(g(y, 0.026 - i * 0.004), 0.005, 0.006), (g(y - 0.004, 0.004), 0.005, 0.006)], side=(1, 0, 0))
            gun.tube("Luz", g(-0.625), g(-0.700), 0.010, 0.002, 8)
            gun.tube("Cuerpo", g(0.010, 0.058), g(-0.150, 0.058), 0.015, 0.022, 8)
            gun.tube("Luz", g(-0.144, 0.058), g(-0.157, 0.058), 0.017, 0.013, 8)
            gun.build(col)
            anchor("Ancla_Arma", col, fore, g(-0.10, -0.010), (0.95, 0.95, 0.95))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.98), (0.72, 0.85, 1.0))
    return root


def build_ram():
    """Ariete: encorvado hacia adelante, cuernos, hombros en cuña y puños de martillo."""
    col, root = fresh("ariete")
    hips = Part("Cadera", root, (0, 0.05, 0.50))
    hips.loft("Oscuro", [((0, 0.05, 0.42), 0.080, 0.070), ((0, 0.05, 0.50), 0.130, 0.090), ((0, 0.03, 0.57), 0.100, 0.080)])
    hips.loft("Cuerpo", [((0, -0.050, 0.55), 0.070, 0.024), ((0, -0.070, 0.46), 0.055, 0.026), ((0, -0.030, 0.37), 0.024, 0.016)])
    hips = hips.build(col)
    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.15, 0.05, 0.50))
        thigh.tube("Metal", p(0.10, 0.05, 0.50), p(0.21, 0.05, 0.50), 0.060)
        thigh.loft("Oscuro", [(p(0.165, 0.05, 0.50), 0.046, 0.056), (p(0.190, -0.07, 0.30), 0.036, 0.044)])
        thigh.loft("Cuerpo", [(p(0.185, 0.03, 0.54), 0.044, 0.070), (p(0.205, -0.04, 0.42), 0.056, 0.076), (p(0.200, -0.11, 0.31), 0.034, 0.036)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.19, -0.07, 0.30))
        shin.tube("Metal", p(0.135, -0.07, 0.30), p(0.245, -0.07, 0.30), 0.044)
        shin.loft("Oscuro", [(p(0.190, -0.06, 0.30), 0.034, 0.040), (p(0.195, 0.09, 0.10), 0.030, 0.034)])
        shin.loft("Cuerpo", [(p(0.193, -0.120, 0.33), 0.030, 0.024), (p(0.197, -0.050, 0.23), 0.056, 0.056), (p(0.197, 0.060, 0.11), 0.040, 0.042)])
        shin.loft("Equipo", [(p(0.193, -0.142, 0.31), 0.018, 0.010), (p(0.197, -0.105, 0.235), 0.026, 0.010)])
        shin = shin.build(col)
        # Pezuña partida.
        foot = Part("Pie_" + tag, shin, p(0.195, 0.09, 0.09))
        foot.tube("Metal", p(0.150, 0.09, 0.09), p(0.240, 0.09, 0.09), 0.036)
        for x in (0.162, 0.230):
            foot.loft("Oscuro", [(p(x, 0.10, 0.070), 0.026, 0.040), (p(x, -0.02, 0.045), 0.032, 0.040), (p(x, -0.14, 0.022), 0.022, 0.020)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.197, 0.08, 0.21), (1.15, 1.0, 0.85))

    torso = Part("Torso", hips, (0, 0.03, 0.57))
    torso.loft("Oscuro", [((0, 0.03, 0.54), 0.085, 0.075), ((0, 0.00, 0.68), 0.140, 0.105), ((0, -0.06, 0.88), 0.215, 0.125), ((0, -0.06, 0.95), 0.150, 0.095)])
    # Pecho en cuña, como la proa de un barco.
    torso.loft("Cuerpo", [((0, -0.095, 0.64), 0.060, 0.030), ((0, -0.170, 0.76), 0.110, 0.050), ((0, -0.185, 0.88), 0.140, 0.040), ((0, -0.120, 0.97), 0.110, 0.040)])
    torso.plate("Equipo", [(0, -0.12, 0.66), (0, -0.265, 0.80), (0, -0.255, 0.90), (0, -0.14, 0.97)], 0.040, 0.7)
    for s in (-1, 1):
        p = mirror(s)
        torso.loft("Cuerpo", [(p(0.12, 0.02, 0.955), 0.090, 0.090), (p(0.13, 0.05, 1.000), 0.055, 0.060)])
        torso.tube("Metal", p(0.08, 0.10, 0.80), p(0.11, 0.24, 0.74), 0.050, 0.044, 8)
        torso.tube("Luz", p(0.1095, 0.238, 0.741), p(0.113, 0.252, 0.735), 0.034, 0.030, 8)
        torso.loft("Luz", [(p(0.085, -0.222, 0.84), 0.008, 0.010), (p(0.120, -0.212, 0.87), 0.008, 0.010)], side=(0, 1, 0))
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, -0.15, 0.96))
    head.tube("Metal", (0, -0.10, 0.94), (0, -0.17, 0.99), 0.050)
    head.loft("Cuerpo", [((0, -0.310, 0.950), 0.034, 0.034), ((0, -0.230, 0.995), 0.062, 0.056), ((0, -0.110, 1.030), 0.050, 0.040)])
    head.loft("Oscuro", [((0, -0.300, 0.985), 0.048, 0.014), ((0, -0.200, 1.022), 0.066, 0.018)])
    for s in (-1, 1):
        p = mirror(s)
        head.loft("Luz", [(p(0.030, -0.306, 0.990), 0.007, 0.008), (p(0.052, -0.270, 1.000), 0.007, 0.008)], side=(0, 1, 0))
        # Cuerno: sale al costado, baja y vuelve al frente.
        head.tube("Metal", p(0.045, -0.17, 1.030), p(0.125, -0.13, 1.080), 0.034, 0.032, 8)
        head.tube("Equipo", p(0.118, -0.13, 1.080), p(0.195, -0.19, 1.075), 0.033, 0.027, 8)
        head.tube("Equipo", p(0.190, -0.18, 1.077), p(0.205, -0.31, 1.035), 0.027, 0.018, 8)
        head.tube("Cuerpo", p(0.205, -0.30, 1.038), p(0.180, -0.42, 1.045), 0.018, 0.003, 8)
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(0.25, -0.04, 0.86))
        arm.tube("Metal", p(0.18, -0.04, 0.86), p(0.30, -0.04, 0.86), 0.062)
        arm.loft("Cuerpo", [(p(0.300, -0.02, 0.74), 0.036, 0.070), (p(0.320, -0.05, 0.86), 0.064, 0.120), (p(0.295, -0.04, 0.97), 0.040, 0.085)])
        arm.loft("Equipo", [(p(0.386, -0.10, 0.87), 0.008, 0.024), (p(0.386, 0.00, 0.87), 0.008, 0.024)])
        arm.loft("Oscuro", [(p(0.305, -0.03, 0.80), 0.038, 0.044), (p(0.315, 0.02, 0.62), 0.034, 0.040)])
        arm = arm.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.315, 0.02, 0.61))
        fore.tube("Metal", p(0.260, 0.02, 0.61), p(0.370, 0.02, 0.61), 0.046)
        fore.loft("Cuerpo", [(p(0.32, 0.10, 0.63), 0.030, 0.034), (p(0.32, -0.02, 0.605), 0.056, 0.060), (p(0.32, -0.14, 0.580), 0.060, 0.064)])
        # Puño: cabeza de martillo hidráulico.
        fore.tube("Oscuro", p(0.32, -0.13, 0.582), p(0.32, -0.22, 0.565), 0.040)
        fore.loft("Metal", [(p(0.32, -0.19, 0.570), 0.078, 0.078), (p(0.32, -0.29, 0.552), 0.084, 0.084), (p(0.32, -0.32, 0.546), 0.066, 0.066)])
        fore.loft("Equipo", [(p(0.32, -0.21, 0.652), 0.030, 0.008), (p(0.32, -0.28, 0.642), 0.030, 0.008)])
        fore = fore.build(col)
        if s < 0:
            stock(col, fore, p(0.32, -0.02, 0.690))
            anchor("Ancla_Arma", col, fore, p(0.32, -0.12, 0.590), (1.05, 1.05, 1.05))
    anchor("Ancla_Armadura", col, torso, (0, -0.05, 0.80), (1.02, 1.28, 1.05))
    return root


def build_hive():
    """Colmena: torso redondo con celdas de drones a la espalda, antenas y piernas de insecto."""
    from math import cos, sin, tau
    col, root = fresh("colmena")
    hips = Part("Cadera", root, (0, 0, 0.52))
    hips.loft("Oscuro", [((0, 0, 0.45), 0.055, 0.055), ((0, 0, 0.52), 0.105, 0.085), ((0, 0, 0.59), 0.075, 0.070)])
    hips.ring("Metal", (0, 0, 0.545), 0.115, 0.030, 0.018, 12)
    hips = hips.build(col)
    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.12, 0, 0.52))
        thigh.tube("Metal", p(0.08, 0, 0.52), p(0.17, 0, 0.52), 0.050)
        thigh.loft("Oscuro", [(p(0.140, 0, 0.52), 0.032, 0.040), (p(0.225, -0.05, 0.40), 0.026, 0.032)])
        thigh.loft("Cuerpo", [(p(0.150, -0.01, 0.560), 0.040, 0.056), (p(0.220, -0.04, 0.470), 0.044, 0.056), (p(0.245, -0.06, 0.405), 0.026, 0.030)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.225, -0.05, 0.39))
        shin.tube("Metal", p(0.185, -0.05, 0.39), p(0.270, -0.05, 0.39), 0.038)
        shin.loft("Oscuro", [(p(0.228, -0.05, 0.39), 0.024, 0.030), (p(0.215, 0.01, 0.10), 0.018, 0.022)])
        shin.loft("Cuerpo", [(p(0.232, -0.090, 0.41), 0.026, 0.022), (p(0.232, -0.050, 0.29), 0.046, 0.048), (p(0.218, 0.00, 0.11), 0.018, 0.020)])
        shin.loft("Equipo", [(p(0.232, -0.106, 0.36), 0.016, 0.008), (p(0.230, -0.094, 0.27), 0.020, 0.008)])
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.215, 0.01, 0.09))
        foot.tube("Metal", p(0.185, 0.01, 0.09), p(0.245, 0.01, 0.09), 0.028)
        foot.loft("Cuerpo", [(p(0.215, 0.05, 0.060), 0.030, 0.034), (p(0.217, -0.05, 0.040), 0.040, 0.034), (p(0.220, -0.16, 0.014), 0.012, 0.012)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.222, 0.03, 0.24), (1.0, 0.95, 0.95))

    torso = Part("Torso", hips, (0, 0, 0.59))
    torso.loft("Oscuro", [((0, 0, 0.56), 0.060, 0.060), ((0, 0, 0.66), 0.110, 0.095), ((0, 0, 0.84), 0.175, 0.120), ((0, 0, 0.93), 0.120, 0.090)], cut=0.5)
    torso.loft("Cuerpo", [((0, -0.085, 0.64), 0.060, 0.030), ((0, -0.125, 0.76), 0.130, 0.040), ((0, -0.095, 0.90), 0.120, 0.040)], cut=0.6)
    # Núcleo hexagonal en el pecho.
    torso.tube("Metal", (0, -0.150, 0.775), (0, -0.180, 0.778), 0.062, 0.056, 6)
    torso.tube("Luz", (0, -0.172, 0.777), (0, -0.188, 0.778), 0.036, 0.030, 6)
    # Abdomen a la espalda: siete celdas de donde salen los drones.
    center, out = Vector((0, 0.20, 0.86)), Vector((0, 0.80, 0.60))
    torso.tube("Oscuro", (0, 0.06, 0.78), center + out * 0.04, 0.120, 0.180, 6)
    up = Vector((0, -0.60, 0.80))
    for i in range(7):
        a = tau * i / 6
        at = center + (Vector((1, 0, 0)) * cos(a) + up * sin(a)) * (0 if i == 6 else 0.128)
        torso.tube("Cuerpo", at - out * 0.02, at + out * 0.095, 0.070, 0.062, 6)
        torso.tube("Oscuro", at + out * 0.080, at + out * 0.098, 0.046, 0.046, 6)
        torso.tube("Luz" if i % 2 == 0 else "Equipo", at + out * 0.085, at + out * 0.104, 0.030, 0.024, 6)
    for s in (-1, 1):
        p = mirror(s)
        torso.loft("Cuerpo", [(p(0.105, 0.00, 0.930), 0.070, 0.070), (p(0.110, 0.01, 0.965), 0.040, 0.045)])
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, -0.02, 0.94))
    head.tube("Metal", (0, 0, 0.92), (0, -0.02, 0.98), 0.036)
    head.loft("Cuerpo", [((0, -0.130, 0.985), 0.026, 0.024), ((0, -0.050, 1.025), 0.066, 0.056), ((0, 0.055, 1.030), 0.040, 0.036)], cut=0.6)
    for s in (-1, 1):
        p = mirror(s)
        # Ojos compuestos, grandes y a los costados.
        head.tube("Oscuro", p(0.030, -0.070, 1.015), p(0.068, -0.110, 1.025), 0.036, 0.032, 6)
        head.tube("Luz", p(0.062, -0.104, 1.023), p(0.074, -0.117, 1.027), 0.025, 0.018, 6)
        head.tube("Metal", p(0.030, 0.00, 1.070), p(0.075, -0.045, 1.215), 0.010, 0.007, 6)
        head.tube("Metal", p(0.075, -0.043, 1.212), p(0.135, -0.150, 1.260), 0.007, 0.005, 6)
        head.tube("Equipo", p(0.130, -0.140, 1.256), p(0.143, -0.165, 1.267), 0.014, 0.010, 6)
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(0.205, 0, 0.87))
        arm.tube("Metal", p(0.150, 0, 0.87), p(0.245, 0, 0.87), 0.044)
        arm.loft("Cuerpo", [(p(0.240, 0, 0.935), 0.036, 0.050), (p(0.268, 0, 0.870), 0.048, 0.064), (p(0.272, 0.01, 0.780), 0.020, 0.030)], cut=0.6)
        arm.loft("Oscuro", [(p(0.250, 0, 0.84), 0.024, 0.028), (p(0.272, 0.04, 0.69), 0.020, 0.024)])
        arm = arm.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.272, 0.04, 0.68))
        fore.tube("Metal", p(0.238, 0.04, 0.68), p(0.306, 0.04, 0.68), 0.031)
        fore.loft("Oscuro", [(p(0.272, 0.03, 0.68), 0.022, 0.026), (p(0.272, -0.16, 0.65), 0.020, 0.024)])
        fore.loft("Cuerpo", [(p(0.276, 0.09, 0.705), 0.016, 0.018), (p(0.280, -0.02, 0.690), 0.036, 0.040), (p(0.276, -0.13, 0.665), 0.026, 0.028)])
        fore = fore.build(col)
        if s < 0:
            stock(col, fore, p(0.272, -0.09, 0.665))
            anchor("Ancla_Arma", col, fore, p(0.272, -0.09, 0.665))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.80), (0.88, 1.0, 0.95))
    sockets(col, torso, ((0, -0.175, 0.80), (0.88, 1.0, 0.95), (0, 0, 0)))
    return root


def build_forge():
    """Forja: taller con piernas. Grúa sobre un hombro, chimenea en el otro y horno encendido en el pecho."""
    col, root = fresh("forja")
    hips = Part("Cadera", root, (0, 0, 0.46))
    hips.loft("Oscuro", [((0, 0, 0.39), 0.080, 0.070), ((0, 0, 0.46), 0.130, 0.095), ((0, 0, 0.54), 0.105, 0.085)])
    hips.loft("Equipo", [((0, -0.098, 0.51), 0.105, 0.012), ((0, -0.108, 0.47), 0.105, 0.012)])
    for x in (-0.085, 0, 0.085):
        hips.loft("Metal", [((x, -0.122, 0.49), 0.028, 0.014), ((x, -0.122, 0.41), 0.026, 0.014)])
    hips = hips.build(col)
    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.14, 0, 0.46))
        thigh.tube("Metal", p(0.10, 0, 0.46), p(0.20, 0, 0.46), 0.056)
        thigh.loft("Oscuro", [(p(0.155, 0, 0.46), 0.042, 0.048), (p(0.170, -0.045, 0.28), 0.036, 0.042)])
        thigh.loft("Cuerpo", [(p(0.165, -0.030, 0.48), 0.050, 0.050), (p(0.175, -0.070, 0.39), 0.054, 0.044), (p(0.175, -0.080, 0.32), 0.040, 0.026)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.17, -0.045, 0.28))
        shin.tube("Metal", p(0.115, -0.045, 0.28), p(0.225, -0.045, 0.28), 0.042)
        shin.loft("Oscuro", [(p(0.172, -0.030, 0.28), 0.036, 0.040), (p(0.176, 0.010, 0.09), 0.034, 0.038)])
        shin.loft("Cuerpo", [(p(0.174, -0.080, 0.30), 0.044, 0.026), (p(0.178, -0.040, 0.21), 0.064, 0.062), (p(0.178, -0.010, 0.09), 0.068, 0.070)])
        shin.loft("Equipo", [(p(0.178, -0.106, 0.20), 0.034, 0.008), (p(0.178, -0.098, 0.15), 0.034, 0.008)])
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.176, 0.01, 0.08))
        foot.loft("Oscuro", [(p(0.178, 0.11, 0.040), 0.062, 0.040), (p(0.178, -0.05, 0.045), 0.074, 0.045), (p(0.180, -0.17, 0.028), 0.068, 0.028)])
        foot.loft("Metal", [(p(0.180, -0.130, 0.055), 0.062, 0.018), (p(0.180, -0.185, 0.032), 0.060, 0.016)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.178, 0.06, 0.20), (1.2, 1.0, 0.85))

    torso = Part("Torso", hips, (0, 0, 0.54))
    torso.loft("Oscuro", [((0, 0, 0.51), 0.100, 0.085), ((0, 0, 0.62), 0.165, 0.125), ((0, 0.01, 0.84), 0.200, 0.135), ((0, 0.01, 0.91), 0.150, 0.105)])
    # Marco del horno: cuatro placas alrededor de la boca encendida.
    torso.loft("Cuerpo", [((-0.155, -0.130, 0.72), 0.110, 0.030), ((-0.095, -0.150, 0.72), 0.105, 0.034)], side=(0, 0, 1))
    torso.loft("Cuerpo", [((0.155, -0.130, 0.72), 0.110, 0.030), ((0.095, -0.150, 0.72), 0.105, 0.034)], side=(0, 0, 1))
    torso.loft("Cuerpo", [((0, -0.145, 0.790), 0.150, 0.036), ((0, -0.115, 0.890), 0.150, 0.046)])
    torso.loft("Cuerpo", [((0, -0.100, 0.590), 0.120, 0.036), ((0, -0.145, 0.655), 0.140, 0.034)])
    torso.loft("Luz", [((0, -0.140, 0.660), 0.078, 0.010), ((0, -0.140, 0.780), 0.078, 0.010)])
    for x in (-0.050, 0, 0.050):
        torso.loft("Metal", [((x, -0.168, 0.655), 0.009, 0.012), ((x, -0.168, 0.785), 0.009, 0.012)])
    torso.loft("Metal", [((0, 0.150, 0.58), 0.120, 0.050), ((0, 0.185, 0.72), 0.140, 0.070), ((0, 0.165, 0.86), 0.110, 0.055)])
    # Chimenea a la izquierda.
    torso.tube("Metal", (0.125, 0.150, 0.82), (0.145, 0.185, 1.16), 0.050, 0.044, 8)
    torso.tube("Oscuro", (0.143, 0.182, 1.13), (0.147, 0.188, 1.19), 0.056, 0.058, 8)
    torso.tube("Luz", (0.1468, 0.1875, 1.185), (0.1475, 0.189, 1.198), 0.040, 0.036, 8)
    # Grúa a la derecha: mástil, brazo hacia adelante y gancho.
    torso.tube("Oscuro", (-0.130, 0.130, 0.84), (-0.130, 0.130, 0.96), 0.052, 0.046, 8)
    torso.loft("Equipo", [((-0.130, 0.140, 0.94), 0.024, 0.030), ((-0.140, 0.120, 1.26), 0.020, 0.026)])
    torso.loft("Equipo", [((-0.140, 0.170, 1.250), 0.020, 0.026), ((-0.150, -0.050, 1.310), 0.017, 0.022), ((-0.155, -0.230, 1.300), 0.012, 0.014)])
    torso.loft("Metal", [((-0.140, 0.165, 1.245), 0.036, 0.034), ((-0.140, 0.235, 1.225), 0.036, 0.034)])
    torso.tube("Oscuro", (-0.155, -0.220, 1.300), (-0.155, -0.220, 1.190), 0.005, 0.005, 6)
    torso.tube("Metal", (-0.155, -0.220, 1.200), (-0.155, -0.220, 1.160), 0.016, 0.010, 6)
    torso.loft("Metal", [((-0.155, -0.220, 1.165), 0.008, 0.008), ((-0.155, -0.245, 1.140), 0.008, 0.008), ((-0.155, -0.262, 1.162), 0.004, 0.005)])
    torso = torso.build(col)

    # Cabeza de soldador: careta ancha con ranura.
    head = Part("Cabeza", torso, (0, -0.02, 0.91))
    head.tube("Metal", (0, 0, 0.89), (0, -0.02, 0.95), 0.050)
    head.loft("Metal", [((0, 0.060, 1.000), 0.056, 0.052), ((0, -0.050, 1.005), 0.070, 0.064)])
    head.loft("Cuerpo", [((0, -0.105, 0.915), 0.040, 0.022), ((0, -0.110, 0.990), 0.078, 0.032), ((0, -0.070, 1.075), 0.066, 0.034)])
    head.loft("Oscuro", [((0, -0.136, 0.990), 0.060, 0.012), ((0, -0.128, 1.030), 0.056, 0.012)])
    head.loft("Luz", [((-0.042, -0.146, 1.011), 0.007, 0.008), ((0.042, -0.146, 1.011), 0.007, 0.008)], side=(0, 1, 0))
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(0.235, 0, 0.83))
        arm.tube("Metal", p(0.170, 0, 0.83), p(0.285, 0, 0.83), 0.056)
        arm.loft("Cuerpo", [(p(0.285, 0, 0.745), 0.040, 0.070), (p(0.295, 0, 0.840), 0.056, 0.094), (p(0.275, 0, 0.905), 0.040, 0.070)])
        arm.loft("Oscuro", [(p(0.285, 0, 0.78), 0.034, 0.038), (p(0.300, 0.03, 0.61), 0.032, 0.036)])
        arm = arm.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.30, 0.03, 0.60))
        fore.tube("Metal", p(0.250, 0.03, 0.60), p(0.350, 0.03, 0.60), 0.042)
        fore.loft("Cuerpo", [(p(0.30, 0.09, 0.615), 0.030, 0.034), (p(0.30, -0.01, 0.600), 0.052, 0.056), (p(0.30, -0.12, 0.578), 0.050, 0.054)])
        fore.loft("Equipo", [(p(0.30, 0.00, 0.660), 0.022, 0.008), (p(0.30, -0.09, 0.640), 0.022, 0.008)])
        if s > 0:
            # Mano izquierda: tenaza de taller.
            for side in (-1, 1):
                fore.loft("Metal", [(p(0.30 + 0.022 * side, -0.12, 0.575), 0.018, 0.030), (p(0.30 + 0.062 * side, -0.20, 0.562), 0.016, 0.028), (p(0.30 + 0.022 * side, -0.29, 0.550), 0.010, 0.018)])
        else:
            fore.loft("Oscuro", [(p(0.30, -0.11, 0.578), 0.040, 0.042), (p(0.30, -0.19, 0.562), 0.044, 0.046)])
        fore = fore.build(col)
        if s < 0:
            stock(col, fore, p(0.30, -0.06, 0.668))
            anchor("Ancla_Arma", col, fore, p(0.30, -0.13, 0.575), (1.05, 1.05, 1.05))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.74), (1.02, 1.2, 1.0))
    return root
