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
    """Colmena: abeja reina. Lleva la colmena a la espalda, abdomen rayado con aguijón, corona y drones que la rondan."""
    col, root = fresh("colmena")
    hips = Part("Cadera", root, (0, 0, 0.54))
    hips.loft("Oscuro", [((0, 0, 0.46), 0.055, 0.055), ((0, 0, 0.53), 0.100, 0.080), ((0, 0, 0.61), 0.070, 0.062)])
    hips.loft("Cuerpo", [((0, -0.070, 0.585), 0.070, 0.022), ((0, -0.088, 0.520), 0.050, 0.022), ((0, -0.066, 0.430), 0.012, 0.012)])
    hips.loft("Luz", [((0, -0.112, 0.535), 0.012, 0.006), ((0, -0.098, 0.480), 0.007, 0.006)])
    hips = hips.build(col)
    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.115, 0, 0.53))
        thigh.tube("Metal", p(0.075, 0, 0.53), p(0.170, 0, 0.53), 0.048)
        thigh.loft("Oscuro", [(p(0.135, 0, 0.53), 0.030, 0.038), (p(0.210, -0.085, 0.385), 0.024, 0.030)])
        thigh.loft("Cuerpo", [(p(0.150, -0.010, 0.575), 0.034, 0.050), (p(0.200, -0.060, 0.480), 0.044, 0.058), (p(0.226, -0.100, 0.395), 0.024, 0.028)], cut=0.6)
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.212, -0.085, 0.380))
        shin.tube("Metal", p(0.174, -0.085, 0.380), p(0.252, -0.085, 0.380), 0.036)
        shin.loft("Oscuro", [(p(0.212, -0.085, 0.380), 0.022, 0.026), (p(0.215, 0.040, 0.105), 0.016, 0.018)])
        shin.loft("Cuerpo", [(p(0.214, -0.125, 0.425), 0.012, 0.012), (p(0.216, -0.105, 0.340), 0.042, 0.038), (p(0.216, -0.040, 0.230), 0.036, 0.034), (p(0.215, 0.025, 0.125), 0.014, 0.016)], cut=0.6)
        # Espuela trasera, como la de las patas de las abejas.
        shin.loft("Metal", [(p(0.214, -0.030, 0.330), 0.012, 0.014), (p(0.214, 0.060, 0.390), 0.003, 0.004)])
        shin.tube("Luz", p(0.216, -0.140, 0.338), p(0.216, -0.150, 0.334), 0.018, 0.014, 6)
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.215, 0.040, 0.095))
        foot.tube("Metal", p(0.186, 0.040, 0.095), p(0.244, 0.040, 0.095), 0.026)
        for dx, dy in ((-0.045, -0.140), (0.045, -0.140), (0, 0.120)):
            foot.loft("Cuerpo", [(p(0.215, 0.035, 0.080), 0.020, 0.024), (p(0.215 + dx * 0.7, 0.035 + dy * 0.6, 0.036), 0.018, 0.020)])
            foot.loft("Metal", [(p(0.215 + dx * 0.65, 0.035 + dy * 0.55, 0.036), 0.013, 0.015), (p(0.215 + dx, 0.035 + dy * 1.25, 0.006), 0.003, 0.004)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.216, 0.020, 0.240), (0.95, 0.95, 0.95))

    # Abdomen de abeja: anillos rayados que terminan en aguijón.
    tail = Part("Cola", hips, (0, 0.070, 0.540))
    tail.loft("Oscuro", [((0, 0.050, 0.540), 0.050, 0.046), ((0, 0.160, 0.500), 0.092, 0.086), ((0, 0.300, 0.430), 0.100, 0.092), ((0, 0.430, 0.340), 0.048, 0.046)], cut=0.7)
    for i, (y, z, r) in enumerate(((0.120, 0.522, 0.092), (0.185, 0.494, 0.124), (0.252, 0.460, 0.134), (0.318, 0.420, 0.120), (0.378, 0.380, 0.090), (0.428, 0.342, 0.060))):
        out = Vector((0, 0.86, -0.50))
        at = Vector((0, y, z))
        tail.loft("Equipo" if i % 2 else "Cuerpo", [(at - out * 0.026, r * 0.90, r * 0.86), (at + out * 0.010, r, r * 0.96), (at + out * 0.022, r * 0.94, r * 0.90)], cut=0.7)
        if i in (1, 3):
            tail.loft("Luz", [(at + out * 0.020, r * 0.88, r * 0.84), (at + out * 0.034, r * 0.86, r * 0.82)], cut=0.7)
    tail.loft("Metal", [((0, 0.440, 0.332), 0.034, 0.034), ((0, 0.490, 0.290), 0.020, 0.020), ((0, 0.580, 0.225), 0.002, 0.002)])
    tail = tail.build(col)

    torso = Part("Torso", hips, (0, 0, 0.600))
    torso.loft("Oscuro", [((0, 0, 0.585), 0.056, 0.052), ((0, 0, 0.660), 0.072, 0.066), ((0, 0.010, 0.800), 0.150, 0.110), ((0, 0.010, 0.900), 0.140, 0.100), ((0, 0, 0.950), 0.080, 0.070)], cut=0.5)
    # Corsé de dos placas y tres celdas encendidas en el pecho.
    for s in (-1, 1):
        p = mirror(s)
        torso.plate("Cuerpo", [p(0.008, -0.118, 0.660), p(0.008, -0.150, 0.770), p(0.030, -0.150, 0.900), p(0.140, -0.095, 0.920), p(0.152, -0.100, 0.800), p(0.075, -0.098, 0.670)], 0.044, 0.88, axis=(0.35 * s, -1, 0))
        torso.plate("Equipo", [p(0.040, -0.090, 0.930), p(0.150, -0.060, 0.935), p(0.215, 0.020, 1.000), p(0.150, 0.060, 0.990), p(0.060, -0.010, 0.960)], 0.026, 0.88, axis=(0.3 * s, 0, 1))
    for x, z in ((0, 0.862), (-0.042, 0.790), (0.042, 0.790)):
        torso.tube("Metal", (x, -0.140, z), (x, -0.180, z), 0.040, 0.036, 6)
        torso.tube("Luz", (x, -0.172, z), (x, -0.188, z), 0.024, 0.020, 6)
    # La colmena: domo de capas con luz entre ellas, más alto que la cabeza.
    c = Vector((0, 0.175, 0))
    layers = ((0.735, 0.110, 0.158), (0.815, 0.172, 0.200), (0.900, 0.205, 0.216), (0.990, 0.215, 0.206), (1.080, 0.198, 0.172), (1.160, 0.160, 0.118), (1.225, 0.105, 0.040))
    torso.tube("Oscuro", c + Vector((0, 0, 0.665)), c + Vector((0, 0, 0.745)), 0.045, 0.125, 12)
    torso.tube("Metal", c + Vector((0, 0, 0.640)), c + Vector((0, 0, 0.680)), 0.026, 0.050, 12)
    for i, (z, r0, r1) in enumerate(layers):
        high = 0.074 if i < 6 else 0.050
        a, b = c + Vector((0, 0, z)), c + Vector((0, 0, z + high))
        middle, wide = a.lerp(b, 0.5), max(r0, r1) * 1.03
        torso.tube("Cuerpo", a, middle, r0, wide, 12)
        torso.tube("Cuerpo", middle, b, wide, r1, 12)
        if i < 6:
            torso.tube("Luz" if i % 2 else "Oscuro", b - Vector((0, 0, 0.010)), b + Vector((0, 0, 0.022)), r1 * 0.95, r1 * 0.95, 12)
    # Celdas abiertas, de donde salen los drones.
    cells = [(0, 0.940, 0.215), (0, 1.080, 0.190), (0, 0.810, 0.188)] + [(turn, z, 0.208) for turn in (-0.62, 0.62) for z in (0.875, 1.010)] + [(turn, 0.940, 0.215) for turn in (-1.22, 1.22)]
    for i, (turn, z, r) in enumerate(cells):
        out = Vector((sin(turn), cos(turn), (z - 0.92) * 1.6)).normalized()
        at = c + Vector((sin(turn) * r, cos(turn) * r, z))
        torso.tube("Metal", at - out * 0.040, at + out * 0.030, 0.068, 0.060, 6)
        torso.tube("Oscuro", at + out * 0.022, at + out * 0.034, 0.046, 0.046, 6)
        torso.tube("Equipo" if i % 3 == 1 else "Luz", at + out * 0.026, at + out * 0.040, 0.030, 0.024, 6)
    torso = torso.build(col)

    # Cabeza de reina: corona, ojos compuestos y mandíbulas.
    head = Part("Cabeza", torso, (0, -0.060, 0.950))
    head.tube("Metal", (0, -0.030, 0.930), (0, -0.085, 0.990), 0.038)
    head.loft("Cuerpo", [((0, -0.195, 0.965), 0.026, 0.026), ((0, -0.130, 1.010), 0.068, 0.056), ((0, -0.045, 1.030), 0.052, 0.046)], cut=0.6)
    for s in (-1, 1):
        p = mirror(s)
        head.tube("Oscuro", p(0.034, -0.120, 1.005), p(0.078, -0.158, 1.012), 0.042, 0.038, 6)
        head.tube("Luz", p(0.072, -0.152, 1.011), p(0.086, -0.165, 1.014), 0.031, 0.022, 6)
        head.loft("Metal", [(p(0.026, -0.180, 0.955), 0.012, 0.012), (p(0.046, -0.225, 0.925), 0.010, 0.010), (p(0.014, -0.250, 0.900), 0.002, 0.002)])
        head.tube("Metal", p(0.028, -0.150, 1.055), p(0.090, -0.230, 1.120), 0.009, 0.007, 6)
        head.tube("Metal", p(0.090, -0.229, 1.119), p(0.165, -0.330, 1.095), 0.007, 0.004, 6)
        head.tube("Luz", p(0.158, -0.320, 1.097), p(0.174, -0.342, 1.092), 0.013, 0.009, 6)
    for x, high in ((0, 0.135), (-0.036, 0.105), (0.036, 0.105), (-0.066, 0.070), (0.066, 0.070)):
        y = -0.135 + abs(x) * 0.6
        head.plate("Equipo", [(x * 0.80 - 0.017, y, 1.045), (x * 0.80 + 0.017, y, 1.045), (x * 1.35 + 0.006, y + 0.012, 1.045 + high), (x * 1.35 - 0.006, y + 0.012, 1.045 + high)], 0.016, 0.86, axis=(0, 1, 0))
    head.build(col)

    # Tres drones que le dan vueltas por encima de los hombros.
    ring = Part("Aro_Drones", torso, (0, 0.120, 1.300))
    for i in range(3):
        a = tau * (i / 3 + 0.08)
        out, along = Vector((cos(a), sin(a), 0)), Vector((-sin(a), cos(a), 0))
        at, up = Vector((0, 0.120, 1.300 + 0.030 * (i - 1))) + out * 0.350, Vector((0, 0, 1))
        ring.tube("Cuerpo", at - along * 0.034, at + along * 0.018, 0.026, 0.032, 6)
        ring.tube("Oscuro", at + along * 0.016, at + along * 0.036, 0.028, 0.022, 6)
        ring.tube("Luz", at + along * 0.032, at + along * 0.044, 0.015, 0.010, 6)
        ring.tube("Metal", at - along * 0.032, at - along * 0.075, 0.016, 0.002, 6)
        for side in (-1, 1):
            ring.plate("Equipo", [at + up * 0.026 + out * 0.008 * side, at + up * 0.050 + out * 0.075 * side + along * 0.012, at + up * 0.046 + out * 0.078 * side - along * 0.030, at + up * 0.026 + out * 0.010 * side - along * 0.018], 0.007, 0.92, axis=(0, 0, 1))
    ring.build(col, 0.003)

    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(0.205, 0, 0.870))
        arm.tube("Metal", p(0.130, 0, 0.870), p(0.255, 0, 0.870), 0.042)
        arm.loft("Oscuro", [(p(0.250, 0, 0.850), 0.025, 0.029), (p(0.275, 0.040, 0.690), 0.020, 0.024)])
        arm.loft("Cuerpo", [(p(0.258, 0.004, 0.830), 0.030, 0.036), (p(0.280, 0.020, 0.750), 0.024, 0.030)], cut=0.6)
        arm = arm.build(col)
        # Hombrera de celda hexagonal: se guarda al ponerse una armadura.
        pad = Part("Armadura_serie_" + tag, arm, p(0.260, 0, 0.890))
        pad.tube("Cuerpo", p(0.225, 0, 0.885), p(0.300, 0, 0.905), 0.088, 0.074, 6)
        pad.tube("Equipo", p(0.294, 0, 0.903), p(0.312, 0, 0.908), 0.056, 0.046, 6)
        pad.tube("Luz", p(0.306, 0, 0.906), p(0.318, 0, 0.909), 0.026, 0.020, 6)
        pad.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.275, 0.040, 0.680))
        fore.tube("Metal", p(0.240, 0.040, 0.680), p(0.310, 0.040, 0.680), 0.031)
        fore.loft("Oscuro", [(p(0.275, 0.030, 0.680), 0.022, 0.026), (p(0.275, -0.165, 0.650), 0.020, 0.024)])
        fore.loft("Cuerpo", [(p(0.278, 0.110, 0.715), 0.008, 0.010), (p(0.282, -0.010, 0.692), 0.038, 0.042), (p(0.278, -0.130, 0.666), 0.026, 0.028)], cut=0.6)
        if s > 0:
            # Mano izquierda: panel de mando con el que dirige a las tropas.
            fore.tube("Metal", p(0.300, -0.060, 0.690), p(0.336, -0.066, 0.700), 0.026, 0.026, 6)
            fore.tube("Cuerpo", p(0.330, -0.066, 0.700), p(0.352, -0.070, 0.706), 0.098, 0.088, 6)
            fore.tube("Equipo", p(0.350, -0.070, 0.705), p(0.358, -0.071, 0.707), 0.070, 0.066, 6)
            fore.tube("Luz", p(0.356, -0.071, 0.707), p(0.366, -0.073, 0.710), 0.032, 0.026, 6)
        for dx in (-0.016, 0.016):
            fore.loft("Metal", [(p(0.275 + dx, -0.155, 0.650), 0.009, 0.012), (p(0.275 + dx * 1.4, -0.215, 0.632), 0.003, 0.004)])
        fore = fore.build(col)
        if s < 0:
            # De serie: lanzaaguijones de tres celdas.
            gun = Part("Arma_serie", fore, p(0.275, -0.080, 0.705))
            gun.tube("Cuerpo", p(0.275, 0.030, 0.712), p(0.275, -0.110, 0.706), 0.040, 0.050, 6)
            for x, z in ((0, 0.728), (-0.021, 0.692), (0.021, 0.692)):
                gun.tube("Metal", p(0.275 + x, -0.100, z), p(0.275 + x, -0.200, z - 0.004), 0.021, 0.019, 6)
                gun.tube("Luz", p(0.275 + x, -0.194, z - 0.004), p(0.275 + x, -0.206, z - 0.004), 0.013, 0.010, 6)
                gun.tube("Metal", p(0.275 + x, -0.200, z - 0.004), p(0.275 + x, -0.262, z - 0.007), 0.007, 0.001, 6)
            gun.build(col)
            anchor("Ancla_Arma", col, fore, p(0.275, -0.090, 0.668))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.810), (0.88, 1.0, 0.95))
    # La colmena ocupa la espalda: esa parte de la armadura va sobre el abdomen.
    sockets(col, torso, ((0, -0.180, 0.815), (0.86, 0.95, 0.92), (0, 0, 0)), ((0.262, 0, 0.955), (0.88, 1.0, 0.95), (0, 0, 0)))
    anchor("Ancla_Espalda", col, tail, (0, 0.275, 0.570), (0.62, 0.62, 0.62), (62, 0, 0))
    return root


def build_forge():
    """Forja: herrería que camina. Caldera redonda con metal fundido, martillo al hombro, grúa, chimeneas y un engranaje en la espalda."""
    col, root = fresh("forja")
    hips = Part("Cadera", root, (0, 0, 0.44))
    hips.loft("Oscuro", [((0, 0, 0.36), 0.085, 0.075), ((0, 0, 0.44), 0.140, 0.105), ((0, 0, 0.53), 0.120, 0.100)])
    hips.loft("Equipo", [((0, -0.112, 0.485), 0.125, 0.012), ((0, -0.120, 0.450), 0.120, 0.012)])
    # Delantal de herrero, en tres placas.
    for x, low in ((-0.082, 0.325), (0, 0.275), (0.082, 0.325)):
        hips.loft("Metal", [((x, -0.128, 0.470), 0.037, 0.012), ((x, -0.140, 0.390), 0.037, 0.014), ((x * 0.95, -0.130, low), 0.026, 0.010)])
    hips = hips.build(col)
    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        thigh = Part("Muslo_" + tag, hips, p(0.150, 0, 0.44))
        thigh.tube("Metal", p(0.105, 0, 0.44), p(0.215, 0, 0.44), 0.060)
        thigh.loft("Oscuro", [(p(0.170, 0, 0.44), 0.044, 0.050), (p(0.185, -0.045, 0.27), 0.038, 0.044)])
        thigh.loft("Cuerpo", [(p(0.182, -0.030, 0.475), 0.052, 0.048), (p(0.194, -0.068, 0.385), 0.060, 0.048), (p(0.194, -0.080, 0.310), 0.044, 0.028)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.185, -0.045, 0.27))
        shin.tube("Metal", p(0.125, -0.045, 0.27), p(0.245, -0.045, 0.27), 0.044)
        shin.loft("Oscuro", [(p(0.187, -0.030, 0.27), 0.038, 0.042), (p(0.192, 0.010, 0.09), 0.036, 0.040)])
        shin.loft("Cuerpo", [(p(0.190, -0.080, 0.305), 0.034, 0.018), (p(0.192, -0.055, 0.220), 0.044, 0.022), (p(0.193, -0.030, 0.110), 0.040, 0.022)])
        shin = shin.build(col)
        # Bota de fundidor: se guarda al ponerse otras piernas, que si no quedan tapadas.
        boot = Part("Pierna_serie_" + tag, shin, p(0.190, -0.030, 0.200))
        boot.loft("Cuerpo", [(p(0.190, -0.085, 0.310), 0.036, 0.022), (p(0.194, -0.060, 0.235), 0.072, 0.052), (p(0.194, -0.015, 0.085), 0.084, 0.080)])
        boot.loft("Equipo", [(p(0.194, -0.112, 0.225), 0.048, 0.008), (p(0.194, -0.104, 0.180), 0.054, 0.008)])
        for x in (0.160, 0.228):
            boot.tube("Luz", p(x, -0.094, 0.130), p(x, -0.106, 0.128), 0.011, 0.009, 6)
        # Pistón de la pantorrilla.
        boot.tube("Metal", p(0.192, 0.050, 0.255), p(0.192, 0.088, 0.110), 0.017, 0.017, 8)
        boot.build(col)
        foot = Part("Pie_" + tag, shin, p(0.192, 0.01, 0.075))
        foot.loft("Oscuro", [(p(0.194, 0.130, 0.036), 0.070, 0.036), (p(0.194, -0.050, 0.044), 0.090, 0.044), (p(0.196, -0.165, 0.028), 0.084, 0.028)])
        for x in (0.142, 0.196, 0.250):
            foot.loft("Metal", [(p(x, -0.105, 0.060), 0.023, 0.022), (p(x, -0.205, 0.028), 0.021, 0.022)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.194, 0.015, 0.200), (1.15, 1.05, 0.90))

    torso = Part("Torso", hips, (0, 0, 0.520))
    # Caldera: barril ancho con zunchos y remaches.
    torso.loft("Oscuro", [((0, 0, 0.500), 0.120, 0.100), ((0, 0.010, 0.600), 0.205, 0.150), ((0, 0.015, 0.760), 0.225, 0.165), ((0, 0.015, 0.900), 0.195, 0.140), ((0, 0.010, 0.950), 0.130, 0.100)], cut=0.6)
    for z, w, d in ((0.560, 0.188, 0.144), (0.880, 0.214, 0.156)):
        torso.loft("Metal", [((0, 0.012, z - 0.018), w, d), ((0, 0.012, z + 0.018), w * 1.02, d * 1.02)], cut=0.6)
    for s in (-1, 1):
        p = mirror(s)
        torso.plate("Cuerpo", [p(0.128, -0.150, 0.600), p(0.150, -0.160, 0.730), p(0.120, -0.158, 0.855), p(0.215, -0.095, 0.860), p(0.245, -0.050, 0.740), p(0.205, -0.080, 0.600)], 0.044, 0.88, axis=(0.7 * s, -1, 0))
        torso.loft("Cuerpo", [(p(0.135, 0.000, 0.940), 0.085, 0.100), (p(0.120, 0.010, 0.985), 0.060, 0.075)])
    # Boca del horno: aro remachado, metal fundido y reja.
    c = (0, -0.178, 0.715)
    torso.tube("Oscuro", (0, -0.110, 0.715), (0, -0.172, 0.715), 0.118, 0.118, 16)
    torso.tube("Chatarra", (0, -0.150, 0.715), (0, -0.180, 0.715), 0.094, 0.086, 16)
    hoop(torso, "Cuerpo", c, 0.088, 0.134, 0.058, 16)
    hoop(torso, "Equipo", (0, -0.198, 0.715), 0.084, 0.100, 0.026, 16)
    for i in range(8):
        at = around(c, 0.117, i / 8 + 1 / 16, -0.206)
        torso.tube("Metal", at, at + Vector((0, -0.014, 0)), 0.011, 0.009, 6)
    for x, high in ((-0.052, 0.070), (0, 0.090), (0.052, 0.070)):
        torso.loft("Metal", [((x, -0.196, 0.715 - high), 0.008, 0.010), ((x, -0.196, 0.715 + high), 0.008, 0.010)])
    # Pico de colada, con una gota de metal.
    torso.loft("Metal", [((0, -0.165, 0.590), 0.050, 0.018), ((0, -0.235, 0.572), 0.034, 0.014)])
    torso.loft("Chatarra", [((0, -0.170, 0.608), 0.026, 0.006), ((0, -0.238, 0.588), 0.020, 0.006)])
    # Dos chimeneas a la izquierda, de distinto alto.
    for x, y, high, r in ((0.118, 0.140, 1.250, 0.046), (0.190, 0.105, 1.130, 0.036)):
        torso.tube("Metal", (x, y, 0.880), (x + 0.012, y + 0.030, high - 0.060), r, r * 0.88, 8)
        torso.tube("Equipo", (x + 0.006, y + 0.015, 1.020), (x + 0.007, y + 0.018, 1.045), r * 1.10, r * 1.10, 8)
        torso.tube("Oscuro", (x + 0.012, y + 0.030, high - 0.070), (x + 0.014, y + 0.035, high), r * 1.12, r * 1.30, 8)
        torso.tube("Chatarra", (x + 0.014, y + 0.035, high - 0.008), (x + 0.0145, y + 0.036, high + 0.006), r * 0.98, r * 0.90, 8)
    # Base del engranaje, en la espalda.
    torso.loft("Metal", [((0, 0.150, 0.590), 0.130, 0.040), ((0, 0.172, 0.720), 0.150, 0.050), ((0, 0.155, 0.860), 0.120, 0.040)])
    torso.tube("Metal", (0, 0.200, 0.725), (0, 0.262, 0.725), 0.032, 0.028, 8)
    torso.tube("Luz", (0, 0.258, 0.725), (0, 0.270, 0.725), 0.018, 0.014, 8)
    torso = torso.build(col)
    # El nombre lo hace girar: despacio siempre, y rápido al disparar.
    gear = Part("Reticula_Engranaje", torso, (0, 0.238, 0.725))
    hoop(gear, "Equipo", (0, 0.238, 0.725), 0.078, 0.128, 0.034, 16)
    for i in range(8):
        a, b = around((0, 0, 0.725), 0.122, i / 8 - 0.026, 0.238), around((0, 0, 0.725), 0.122, i / 8 + 0.026, 0.238)
        d, e = around((0, 0, 0.725), 0.160, i / 8 + 0.016, 0.238), around((0, 0, 0.725), 0.160, i / 8 - 0.016, 0.238)
        gear.plate("Equipo", [a, b, d, e], 0.034, 0.92, axis=(0, 1, 0))
    for i in range(4):
        gear.loft("Metal", [(around((0, 0, 0.725), 0.022, i / 4, 0.238), 0.012, 0.012), (around((0, 0, 0.725), 0.086, i / 4, 0.238), 0.012, 0.012)], side=(0, 1, 0))
    gear.build(col, 0.004)

    # Grúa sobre el hombro derecho: gira sola, con una pieza al rojo colgando.
    crane = Part("Grua", torso, (-0.150, 0.110, 0.950))
    crane.tube("Oscuro", (-0.150, 0.110, 0.940), (-0.150, 0.110, 1.020), 0.056, 0.048, 8)
    crane.loft("Equipo", [((-0.150, 0.120, 1.000), 0.026, 0.034), ((-0.156, 0.150, 1.230), 0.022, 0.028)])
    crane.tube("Metal", (-0.190, 0.150, 1.235), (-0.122, 0.150, 1.235), 0.034, 0.034, 8)
    crane.loft("Equipo", [((-0.156, 0.200, 1.215), 0.024, 0.030), ((-0.195, 0.020, 1.300), 0.021, 0.028), ((-0.262, -0.180, 1.285), 0.013, 0.016)])
    crane.loft("Metal", [((-0.156, 0.180, 1.215), 0.042, 0.040), ((-0.156, 0.260, 1.190), 0.042, 0.040)])
    crane.tube("Metal", (-0.150, 0.085, 1.030), (-0.190, 0.030, 1.275), 0.012, 0.012, 6)
    crane.tube("Oscuro", (-0.262, -0.170, 1.285), (-0.262, -0.170, 1.185), 0.006, 0.006, 6)
    crane.loft("Metal", [((-0.262, -0.170, 1.195), 0.020, 0.016), ((-0.262, -0.170, 1.165), 0.030, 0.016)])
    for x in (-0.026, 0.026):
        crane.loft("Metal", [((-0.262 + x, -0.170, 1.170), 0.007, 0.012), ((-0.262 + x * 1.2, -0.170, 1.120), 0.006, 0.010)])
    crane.loft("Chatarra", [((-0.262, -0.215, 1.128), 0.022, 0.016), ((-0.262, -0.125, 1.128), 0.022, 0.016)])
    crane.build(col)

    # Cabeza hundida entre los hombros: careta de soldar con visera.
    head = Part("Cabeza", torso, (0, -0.040, 0.950))
    head.tube("Metal", (0, -0.020, 0.930), (0, -0.045, 0.985), 0.056)
    head.loft("Metal", [((0, 0.045, 1.030), 0.060, 0.054), ((0, -0.070, 1.030), 0.076, 0.066)])
    head.loft("Cuerpo", [((0, -0.140, 0.930), 0.034, 0.020), ((0, -0.150, 0.985), 0.074, 0.030), ((0, -0.140, 1.040), 0.086, 0.034), ((0, -0.085, 1.110), 0.070, 0.038)])
    head.loft("Oscuro", [((0, -0.176, 1.005), 0.066, 0.012), ((0, -0.170, 1.050), 0.064, 0.012)])
    head.loft("Luz", [((-0.050, -0.188, 1.028), 0.009, 0.009), ((0.050, -0.188, 1.028), 0.009, 0.009)], side=(0, 1, 0))
    head.plate("Equipo", [(-0.080, -0.120, 1.080), (0.080, -0.120, 1.080), (0.068, -0.215, 1.066), (-0.068, -0.215, 1.066)], 0.018, 0.88, axis=(0, 0.1, 1))
    for s in (-1, 1):
        head.tube("Metal", (0.070 * s, -0.060, 1.040), (0.100 * s, -0.060, 1.040), 0.032, 0.026, 8)
        for k in range(2):
            head.loft("Oscuro", [((0.020 * s * (1 + k), -0.172, 0.950 + 0.012 * k), 0.006, 0.008), ((0.020 * s * (1 + k), -0.180, 0.980), 0.006, 0.008)])
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = mirror(s)
        arm = Part("Brazo_" + tag, torso, p(0.265, 0, 0.830))
        arm.tube("Metal", p(0.190, 0, 0.830), p(0.315, 0, 0.830), 0.060)
        arm.loft("Oscuro", [(p(0.310, 0, 0.790), 0.036, 0.040), (p(0.325, 0.030, 0.605), 0.034, 0.038)])
        arm.loft("Cuerpo", [(p(0.312, 0, 0.750), 0.046, 0.076), (p(0.322, 0, 0.850), 0.064, 0.104), (p(0.300, 0, 0.930), 0.048, 0.080)])
        arm.loft("Equipo", [(p(0.316, 0, 0.768), 0.052, 0.082), (p(0.319, 0, 0.792), 0.056, 0.088)])
        for y in (-0.050, 0.050):
            arm.tube("Metal", p(0.372, y, 0.860), p(0.392, y, 0.862), 0.014, 0.011, 6)
        arm = arm.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.325, 0.030, 0.595))
        fore.tube("Metal", p(0.268, 0.030, 0.595), p(0.382, 0.030, 0.595), 0.046)
        fore.loft("Cuerpo", [(p(0.325, 0.100, 0.612), 0.036, 0.040), (p(0.325, -0.010, 0.595), 0.062, 0.064), (p(0.325, -0.125, 0.575), 0.056, 0.058)])
        fore.loft("Equipo", [(p(0.325, -0.070, 0.586), 0.064, 0.066), (p(0.325, -0.098, 0.581), 0.062, 0.064)])
        fore.loft("Oscuro", [(p(0.325, -0.115, 0.577), 0.044, 0.046), (p(0.325, -0.200, 0.562), 0.048, 0.050)])
        if s > 0:
            # Martillo de herrero en la mano izquierda, con la cabeza al rojo por un lado.
            low, high = Vector(p(0.322, -0.105, 0.330)), Vector(p(0.335, -0.225, 0.960))
            fore.tube("Oscuro", low, high, 0.019, 0.019, 8)
            fore.tube("Metal", low - (high - low) * 0.04, low + (high - low) * 0.03, 0.027, 0.027, 8)
            fore.tube("Equipo", low.lerp(high, 0.60), low.lerp(high, 0.72), 0.024, 0.024, 8)
            ahead = Vector((0, -0.98, -0.187))
            fore.loft("Metal", [(high - ahead * 0.105, 0.052, 0.050), (high - ahead * 0.070, 0.064, 0.062), (high + ahead * 0.070, 0.064, 0.062), (high + ahead * 0.105, 0.072, 0.070), (high + ahead * 0.135, 0.072, 0.070)])
            fore.loft("Chatarra", [(high + ahead * 0.133, 0.062, 0.060), (high + ahead * 0.146, 0.056, 0.054)])
            fore.loft("Equipo", [(high - ahead * 0.020, 0.068, 0.066), (high + ahead * 0.020, 0.068, 0.066)])
            for x in (-0.030, 0, 0.030):
                fore.loft("Metal", [(p(0.325 + x, -0.200, 0.590), 0.013, 0.014), (p(0.327 + x, -0.225, 0.560), 0.013, 0.014), (p(0.325 + x, -0.200, 0.530), 0.012, 0.012)])
        fore = fore.build(col)
        if s < 0:
            # De serie: remachadora con tambor y manguera.
            gun = Part("Arma_serie", fore, p(0.325, -0.060, 0.668))
            gun.loft("Metal", [(p(0.325, 0.060, 0.676), 0.032, 0.030), (p(0.325, -0.130, 0.668), 0.038, 0.036)])
            gun.tube("Cuerpo", p(0.325, -0.010, 0.722), p(0.325, -0.090, 0.720), 0.036, 0.036, 8)
            gun.tube("Chatarra", p(0.325, -0.086, 0.720), p(0.325, -0.096, 0.720), 0.022, 0.018, 8)
            gun.tube("Oscuro", p(0.325, -0.120, 0.668), p(0.325, -0.265, 0.660), 0.024, 0.022, 8)
            gun.tube("Metal", p(0.325, -0.225, 0.662), p(0.325, -0.290, 0.658), 0.031, 0.031, 8)
            gun.tube("Luz", p(0.325, -0.284, 0.658), p(0.325, -0.298, 0.657), 0.017, 0.013, 8)
            gun.build(col)
            anchor("Ancla_Arma", col, fore, p(0.325, -0.130, 0.572), (1.10, 1.10, 1.10))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.74), (1.08, 1.3, 1.0))
    # El peto cierra la boca del horno, y la espalda va por encima del engranaje.
    sockets(col, torso, ((0, -0.200, 0.730), (1.02, 0.90, 0.95), (0, 0, 0)), ((0.318, 0, 0.915), (1.08, 1.20, 1.0), (0, 0, 0)), ((0, 0.200, 0.920), (0.72, 0.72, 0.72), (0, 0, 0)))
    return root
