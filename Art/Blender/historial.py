"""Modelos retirados. Quedan en robots_main.blend, en la colección Historial, y no se exportan a Unity: no son jugables.
Para guardar otro: copiar acá su función con otro nombre, darle a la colección el nombre viejo más _v1 y sumarla a BUILDERS."""
from piezas_base import *
from prototipos import SIDES, arms, legs, pelvis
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


def build_marksman_v1():
    """Francotirador: capucha honda, un ojo de mira con dos lentes chicos, capa de alas plegadas y rifle largo en la mano."""
    col, root = fresh("azor_tirador_v1")
    hips = pelvis(col, root, 0.58, 0.90)
    legs(col, hips, 0.095, 0.58, 0.90, 0.07, fit=(-0.020, 0.220, (1.05, 1.10, 0.88)))
    torso = Part("Torso", hips, (0, 0, 0.64))
    torso.loft("Oscuro", [((0, 0, 0.62), 0.050, 0.048), ((0, 0, 0.74), 0.080, 0.068), ((0, 0, 0.93), 0.135, 0.088), ((0, 0, 1.00), 0.080, 0.062)])
    torso.loft("Cuerpo", [((0, -0.062, 0.68), 0.044, 0.024), ((0, -0.092, 0.80), 0.092, 0.030), ((0, -0.086, 0.95), 0.112, 0.032)])
    # Bandolera cruzada con munición.
    torso.plate("Equipo", [(-0.120, -0.118, 0.975), (-0.075, -0.124, 0.985), (0.095, -0.118, 0.735), (0.050, -0.112, 0.715)], 0.026, 0.92, axis=(0, 1, 0))
    for i in range(4):
        x, z = -0.066 + i * 0.036, 0.930 - i * 0.053
        torso.tube("Metal", (x - 0.012, -0.142, z - 0.010), (x + 0.014, -0.142, z + 0.022), 0.011, 0.006, 6)
    # Derivas del avión, ahora plegadas en la espalda.
    for s in (-1, 1):
        p = mirror(s)
        torso.plate("Cuerpo", [p(0.060, 0.090, 0.860), p(0.170, 0.150, 1.240), p(0.215, 0.180, 1.215), p(0.130, 0.110, 0.840)], 0.022, 0.86, axis=(0, 1, -0.2))
        torso.plate("Equipo", [p(0.147, 0.140, 1.160), p(0.170, 0.152, 1.250), p(0.222, 0.184, 1.222), p(0.196, 0.168, 1.130)], 0.030, 0.9, axis=(0, 1, -0.2))
    torso.loft("Metal", [((0, 0.095, 0.78), 0.070, 0.036), ((0, 0.105, 0.94), 0.080, 0.040)])
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, 0, 1.01))
    head.tube("Metal", (0, 0, 0.98), (0, -0.005, 1.06), 0.034)
    head.loft("Oscuro", [((0, 0.050, 1.130), 0.066, 0.070), ((0, -0.085, 1.120), 0.058, 0.056)])
    # Capucha: techo en punta hacia adelante, costados y caída atrás.
    head.loft("Cuerpo", [((0, 0.130, 1.135), 0.040, 0.050), ((0, 0.055, 1.195), 0.088, 0.044), ((0, -0.070, 1.210), 0.090, 0.028), ((0, -0.165, 1.185), 0.030, 0.012)], cut=0.5)
    head.plate("Cuerpo", [(0, 0.100, 1.200), (0.060, 0.145, 1.130), (0.050, 0.150, 1.020), (0, 0.165, 0.960), (-0.050, 0.150, 1.020), (-0.060, 0.145, 1.130)], 0.030, 0.85, axis=(0, 1, 0.2))
    head.plate("Equipo", [(0, -0.150, 1.202), (0.022, -0.060, 1.244), (0, 0.100, 1.232), (-0.022, -0.060, 1.244)], 0.018, 0.8, axis=(0, 0.1, 1))
    for s in (-1, 1):
        p = mirror(s)
        head.plate("Cuerpo", [p(0.070, -0.130, 1.190), p(0.096, 0.060, 1.205), p(0.078, 0.125, 1.060), p(0.070, 0.020, 1.015), p(0.078, -0.085, 1.060)], 0.026, 0.88, axis=(1, 0, 0.1 * s))
    # Ojo de mira a la derecha y dos lentes chicos a la izquierda.
    head.tube("Metal", (-0.020, -0.075, 1.125), (-0.020, -0.165, 1.122), 0.036, 0.040)
    head.tube("Luz", (-0.020, -0.155, 1.122), (-0.020, -0.176, 1.121), 0.029, 0.022)
    for z in (1.147, 1.103):
        head.tube("Metal", (0.038, -0.085, z), (0.038, -0.146, z - 0.002), 0.016, 0.016, 8)
        head.tube("Luz", (0.038, -0.140, z - 0.002), (0.038, -0.153, z - 0.002), 0.011, 0.009, 8)
    head.build(col)

    # Capa: las alas plegadas como plumas largas.
    cape = Part("Cola", torso, (0, 0.120, 0.970))
    for i in range(5):
        k = i - 2
        top, low = Vector((k * 0.050, 0.135, 0.985 - abs(k) * 0.015)), Vector((k * 0.088, 0.270 - abs(k) * 0.025, 0.330 + abs(k) * 0.070))
        wide = Vector((0.046, 0, 0))
        cape.plate("Equipo" if i % 2 else "Cuerpo", [top - wide * 0.8, top.lerp(low, 0.65) - wide * 1.15, low, top.lerp(low, 0.65) + wide * 1.15, top + wide * 0.8], 0.018 + 0.004 * (i % 2), 0.88, axis=(0, 1, 0.2))
    cape.build(col)

    made = arms(col, torso, 0.175, 0.900, 0.88, 0.205, guns=False)
    # Hombro de apoyo: placa grande solo del lado izquierdo.
    arm, _, p, _, _ = made["I"]
    pad = Part("Hombrera", arm, p(0.20, 0, 0.93))
    pad.loft("Cuerpo", [(p(0.262, 0, 0.800), 0.016, 0.070), (p(0.262, 0, 0.920), 0.030, 0.095), (p(0.205, 0, 1.010), 0.026, 0.070)])
    pad.loft("Equipo", [(p(0.270, 0, 0.812), 0.018, 0.074), (p(0.276, 0, 0.850), 0.022, 0.082)])
    pad.build(col)
    _, fore, p, ex, z = made["D"]
    at = lambda y, dz=0.0: p(ex, y, z + 0.045 + dz)
    rifle = Part("Arma_serie", fore, at(-0.06))
    rifle.loft("Cuerpo", [(at(0.200, -0.012), 0.016, 0.040), (at(0.050, 0.004), 0.018, 0.024)])
    rifle.loft("Metal", [(at(0.060), 0.024, 0.032), (at(-0.200), 0.022, 0.028)])
    rifle.tube("Oscuro", at(-0.190), at(-0.640), 0.014, 0.011, 8)
    rifle.tube("Metal", at(-0.600), at(-0.680), 0.020, 0.020, 8)
    rifle.tube("Luz", at(-0.670), at(-0.690), 0.011, 0.009, 8)
    rifle.tube("Equipo", at(0.020, 0.062), at(-0.150, 0.062), 0.018, 0.023, 8)
    rifle.tube("Luz", at(-0.145, 0.062), at(-0.156, 0.062), 0.017, 0.014, 8)
    rifle.loft("Metal", [(at(-0.040, 0.030), 0.008, 0.012), (at(-0.090, 0.030), 0.008, 0.012)])
    rifle.build(col)
    anchor("Ancla_Arma", col, fore, p(ex, -0.12, z - 0.010), (0.98, 0.98, 0.98))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.80), (0.80, 1.00, 0.95))
    sockets(col, torso, ((0, -0.150, 0.80), (0.80, 1.00, 0.95), (0, 0, 0)))
    return root


BUILDERS = [build_needle_v1, build_marksman_v1]
