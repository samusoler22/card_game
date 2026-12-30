"""Modelos retirados. Quedan en robots_main.blend, en la colección Historial, y no se exportan a Unity: no son jugables.
Para guardar otro: copiar acá su función con otro nombre, darle a la colección el nombre viejo más _v1 y sumarla a BUILDERS."""
from math import cos, sin, tau
from piezas_base import *
from prototipos import SIDES, arms, legs, pelvis
from robots import mirror, stock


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


def build_submarine_v1():
    """Náutilo: casco de submarino con aletas y hélice. El arma va en lo alto del periscopio: sumergido, es lo único que asoma."""
    col, root = fresh("nautilo_v1")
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
    hatch = Part("Cabeza", hull, (0, 0.10, 0.90))
    hatch.tube("Metal", (0, 0.085, 0.890), (0, 0.085, 0.918), 0.040, 0.034)
    hatch.tube("Metal", (0.045, 0.110, 0.88), (0.045, 0.110, 1.06), 0.008, 0.005, 6)
    hatch.tube("Luz", (0.045, 0.110, 1.055), (0.045, 0.110, 1.075), 0.009, 0.006, 6)
    hatch.build(col)
    # Periscopio: el mástil y su lente quedan siempre; lo de arriba es el arma.
    mast = Part("Brazo_D", hull, (0, 0.010, 0.90))
    mast.tube("Oscuro", (0, 0.010, 0.880), (0, 0.010, 0.960), 0.040, 0.036)
    mast.tube("Metal", (0, 0.010, 0.940), (0, 0.010, 1.060), 0.028, 0.026)
    mast.tube("Equipo", (0, 0.010, 0.960), (0, 0.010, 0.980), 0.042, 0.042)
    mast.tube("Metal", (0, 0.000, 1.005), (0, -0.045, 1.005), 0.024, 0.026, 8)
    mast.tube("Luz", (0, -0.040, 1.005), (0, -0.054, 1.005), 0.018, 0.015, 8)
    mast.loft("Metal", [((0, 0.070, 1.060), 0.036, 0.012), ((0, -0.050, 1.060), 0.036, 0.012)])
    mast = mast.build(col)
    # De serie: torreta naval de dos cañones, con mira al centro y lanzatorpedos a los costados.
    turret = Part("Arma_serie", mast, (0, 0.010, 1.070))
    turret.loft("Cuerpo", [((0, 0.165, 1.125), 0.055, 0.036), ((0, 0.080, 1.130), 0.094, 0.060), ((0, -0.060, 1.125), 0.088, 0.056), ((0, -0.130, 1.110), 0.062, 0.036)], cut=0.5)
    turret.loft("Equipo", [((0, 0.130, 1.182), 0.022, 0.008), ((0, 0.020, 1.194), 0.026, 0.008), ((0, -0.075, 1.176), 0.018, 0.008)])
    turret.tube("Metal", (0, -0.090, 1.140), (0, -0.150, 1.138), 0.026, 0.024, 10)
    turret.tube("Luz", (0, -0.145, 1.138), (0, -0.160, 1.138), 0.018, 0.014, 10)
    for s in (-1, 1):
        x = 0.050 * s
        turret.tube("Metal", (x, -0.090, 1.100), (x, -0.215, 1.096), 0.026, 0.023)
        turret.tube("Oscuro", (x, -0.200, 1.096), (x, -0.395, 1.090), 0.016, 0.015)
        turret.tube("Metal", (x, -0.375, 1.091), (x, -0.435, 1.089), 0.024, 0.024, 8)
        turret.tube("Luz", (x, -0.428, 1.089), (x, -0.442, 1.089), 0.014, 0.011, 8)
        turret.loft("Metal", [((0.112 * s, 0.100, 1.130), 0.026, 0.034), ((0.114 * s, -0.080, 1.128), 0.028, 0.036)])
        for z in (1.113, 1.145):
            turret.tube("Oscuro", (0.114 * s, -0.070, z), (0.114 * s, -0.088, z), 0.013, 0.013, 8)
            turret.tube("Luz", (0.114 * s, -0.080, z), (0.114 * s, -0.106, z), 0.009, 0.003, 8)
    turret.build(col)
    anchor("Ancla_Arma", col, mast, (0, -0.020, 1.105), (0.86, 0.86, 0.86))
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
        # Timones de inmersión.
        fin = Part("Ala_" + tag, hull, p(0.170, 0.02, 0.550))
        fin.tube("Metal", p(0.150, 0.02, 0.552), p(0.215, 0.02, 0.545), 0.032, 0.026, 8)
        fin.plate("Equipo", [p(0.185, -0.065, 0.548), p(0.325, -0.010, 0.525), p(0.340, 0.070, 0.522), p(0.190, 0.100, 0.548)], 0.024, 0.86, axis=(0.15 * s, 0, 1))
        fin.build(col)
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


def build_hive_v1():
    """Colmena: torso redondo con celdas de drones a la espalda, antenas y piernas de insecto."""
    col, root = fresh("colmena_v1")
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


def build_forge_v1():
    """Forja: taller con piernas. Grúa sobre un hombro, chimenea en el otro y horno encendido en el pecho."""
    col, root = fresh("forja_v1")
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


def build_fish_v1():
    """Piraña: casi toda mandíbula. Nada en el aire con la cola y las aletas, y lleva el arma en un señuelo de pez abisal."""
    col, root = fresh("pirana_v1")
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
    body.plate("Equipo", [(0, -0.04, 0.86), (0, 0.02, 1.05), (0, 0.07, 1.00), (0, 0.11, 1.04), (0, 0.17, 0.93), (0, 0.23, 0.95), (0, 0.24, 0.73)], 0.022, 0.86)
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
    # Señuelo de pez abisal: una caña que nace en la frente y se curva hacia adelante. La luz de la punta es el arma de serie;
    # las demás armas la reemplazan y queda encendida la caña.
    path = [(-0.125, 0.850), (-0.075, 0.960), (-0.070, 1.065), (-0.120, 1.140), (-0.195, 1.145), (-0.255, 1.095)]
    rod = Part("Brazo_D", body, (0, -0.125, 0.850))
    rod.tube("Metal", (0, -0.140, 0.815), (0, -0.115, 0.880), 0.040, 0.026, 8)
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
    sockets(col, body, ((0, -0.205, 0.835), (0.66, 0.70, 0.62), (-62, 0, 0)), ((0.110, 0.05, 0.800), (0.68, 0.95, 0.72), (0, 28, 0)), ((0, 0.150, 0.790), (0.58, 0.58, 0.58), (72, 0, 0)))
    return root


def build_janus_v1():
    """Jano: máscara doble. En defensa cierra escudos; en ataque saca cuchillas y cuernos."""
    col, root = fresh("jano_v1")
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


def build_echo_v1():
    """Eco: retacón y casi todo boca, con un parlante en la garganta y dos orejas anchas que son bocinas."""
    col, root = fresh("eco_v1")
    hips = Part("Cadera", root, (0, 0, 0.35))
    hips.loft("Oscuro", [((0, 0, 0.28), 0.080, 0.070), ((0, 0, 0.35), 0.150, 0.115), ((0, 0, 0.42), 0.140, 0.110)])
    hips = hips.build(col)
    legs(col, hips, 0.115, 0.39, 1.30, 0.045, fit=(-0.010, 0.170, (1.20, 1.10, 0.68)))
    torso = Part("Torso", hips, (0, 0, 0.40))
    torso.loft("Cuerpo", [((0, 0, 0.36), 0.150, 0.125), ((0, 0, 0.46), 0.225, 0.180), ((0, 0, 0.60), 0.245, 0.195), ((0, 0.01, 0.73), 0.225, 0.170)], cut=0.7)
    # Franjas en la panza, como ondas que bajan.
    for z, w, d in ((0.465, 0.231, 0.185), (0.540, 0.243, 0.194)):
        torso.loft("Equipo", [((0, 0, z), w, d), ((0, 0, z + 0.028), w + 0.004, d + 0.004)], cut=0.7)
    # Mandíbula: una pala ancha con colmillos.
    torso.loft("Cuerpo", [((0, 0.06, 0.715), 0.235, 0.050), ((0, -0.13, 0.705), 0.270, 0.058), ((0, -0.300, 0.720), 0.215, 0.042)])
    torso.loft("Oscuro", [((0, 0.02, 0.758), 0.205, 0.014), ((0, -0.255, 0.762), 0.180, 0.010)])
    for i in range(6):
        k = (i - 2.5) / 2.5
        big = abs(k) > 0.9
        x, y = 0.195 * k, -0.300 + 0.060 * k * k
        torso.tube("Metal", (x, y, 0.735), (x * 1.02, y - 0.012, 0.890 if big else 0.805), 0.030 if big else 0.021, 0.004, 5)
    # Garganta: el parlante principal, a la vista con la boca abierta.
    torso.loft("Oscuro", [((0, 0.085, 0.720), 0.195, 0.085), ((0, 0.085, 1.040), 0.195, 0.085)])
    for r, y0, y1, mat in ((0.128, 0.02, -0.040, "Metal"), (0.104, -0.02, -0.050, "Luz"), (0.090, -0.03, -0.058, "Oscuro"), (0.062, -0.04, -0.064, "Equipo"), (0.040, -0.05, -0.082, "Luz")):
        torso.tube(mat, (0, y0, 0.892), (0, y1, 0.892), r, r * 0.94, 16)
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, 0.09, 0.89))
    head.loft("Cuerpo", [((0, 0.180, 0.78), 0.165, 0.035), ((0, 0.200, 0.94), 0.200, 0.045), ((0, 0.160, 1.10), 0.180, 0.055)])
    head.loft("Cuerpo", [((0, 0.200, 1.085), 0.160, 0.070), ((0, 0.030, 1.110), 0.245, 0.092), ((0, -0.170, 1.095), 0.240, 0.078), ((0, -0.300, 1.060), 0.185, 0.045)], cut=0.5)
    head.loft("Oscuro", [((0, 0.02, 1.018), 0.200, 0.014), ((0, -0.265, 1.014), 0.165, 0.012)])
    head.loft("Equipo", [((0, 0.120, 1.194), 0.034, 0.012), ((0, -0.070, 1.200), 0.044, 0.012), ((0, -0.225, 1.156), 0.022, 0.012)])
    for i in range(4):
        k = (i - 1.5) / 1.5
        x, y = 0.150 * k, -0.295 + 0.035 * k * k
        head.tube("Metal", (x, y, 1.025), (x, y - 0.006, 0.945), 0.023, 0.004, 5)
    for s in (-1, 1):
        p = mirror(s)
        # Bisagras de la boca.
        head.tube("Metal", p(0.195, 0.09, 0.89), p(0.255, 0.09, 0.89), 0.074, 0.064, 10)
        head.tube("Equipo", p(0.250, 0.09, 0.89), p(0.264, 0.09, 0.89), 0.040, 0.036, 10)
        # Ojos chicos y ceño marcado.
        head.loft("Oscuro", [(p(0.045, -0.272, 1.100), 0.022, 0.016), (p(0.165, -0.230, 1.126), 0.030, 0.016)], side=(0, 0, 1))
        head.loft("Luz", [(p(0.060, -0.286, 1.100), 0.013, 0.012), (p(0.145, -0.254, 1.120), 0.020, 0.012)], side=(0, 0, 1))
        head.loft("Cuerpo", [(p(0.020, -0.300, 1.118), 0.014, 0.022), (p(0.185, -0.235, 1.176), 0.018, 0.024)], side=(0, 0, 1))
    head = head.build(col)

    for s, tag in SIDES:
        p = mirror(s)
        # Oreja: un bloque que se ensancha hacia arriba, con la bocina en la cara de adelante.
        horn = Part("Bocina_" + tag, head, p(0.150, 0.05, 1.130))
        horn.loft("Oscuro", [(p(0.140, 0.05, 1.090), 0.060, 0.055), (p(0.190, 0.05, 1.215), 0.066, 0.058)])
        horn.loft("Cuerpo", [(p(0.172, 0.05, 1.170), 0.078, 0.068), (p(0.235, 0.05, 1.300), 0.140, 0.088), (p(0.275, 0.05, 1.400), 0.150, 0.092), (p(0.310, 0.05, 1.500), 0.115, 0.070)], cut=0.6)
        horn.loft("Equipo", [(p(0.304, 0.05, 1.485), 0.090, 0.076), (p(0.316, 0.05, 1.518), 0.078, 0.060)], cut=0.6)
        for r, y0, y1, mat in ((0.122, -0.030, -0.066, "Metal"), (0.102, -0.050, -0.072, "Oscuro"), (0.080, -0.060, -0.078, "Equipo"), (0.060, -0.070, -0.083, "Oscuro"), (0.036, -0.075, -0.098, "Luz")):
            horn.tube(mat, p(0.258, y0, 1.365), p(0.258, y1, 1.365), r, r * 0.95, 14)
        horn.build(col)

    made = arms(col, torso, 0.255, 0.640, 1.05, 0.150)
    _, fore, p, ex, z = made["I"]
    for dx in (-0.026, 0, 0.026):
        claw = Part("Garra", fore, p(ex + dx, -0.20, z - 0.030))
        claw.tube("Metal", p(ex + dx, -0.200, z - 0.030), p(ex + dx * 1.5, -0.285, z - 0.050), 0.014, 0.003, 5)
        claw.build(col)
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.56), (1.10, 1.25, 0.80))
    # El peto va en la panza, para no tapar la boca.
    sockets(col, torso, ((0, -0.225, 0.530), (1.05, 0.95, 0.66), (0, 0, 0)), ((0.325, 0.0, 0.700), (0.80, 0.85, 0.72), (0, 14, 0)), ((0, 0.215, 0.640), (0.95, 0.95, 0.90), (0, 0, 0)))
    return root


def build_bastion_v1():
    """Bastión, primera versión: bloque ancho, hombros enormes, cabeza hundida, piernas cortas y puños grandes."""
    col, root = fresh("bastion_v1")
    hips = Part("Cadera", root, (0, 0, 0.42))
    hips.loft("Oscuro", [((0, 0, 0.35), 0.10, 0.08), ((0, 0, 0.42), 0.16, 0.11), ((0, 0, 0.50), 0.13, 0.10)])
    hips.loft("Cuerpo", [((0, -0.11, 0.48), 0.075, 0.025), ((0, -0.135, 0.40), 0.065, 0.028), ((0, -0.10, 0.29), 0.035, 0.018)])
    hips.loft("Equipo", [((0, -0.165, 0.42), 0.030, 0.010), ((0, -0.148, 0.35), 0.020, 0.010)])
    hips = hips.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        thigh = Part("Muslo_" + tag, hips, p(0.17, 0, 0.42))
        thigh.tube("Metal", p(0.12, 0, 0.42), p(0.25, 0, 0.42), 0.070)
        thigh.loft("Oscuro", [(p(0.18, 0, 0.42), 0.060, 0.065), (p(0.205, -0.05, 0.25), 0.050, 0.055)])
        thigh.loft("Cuerpo", [(p(0.19, -0.04, 0.45), 0.060, 0.060), (p(0.205, -0.09, 0.35), 0.075, 0.055), (p(0.21, -0.10, 0.28), 0.050, 0.030)])
        thigh = thigh.build(col)
        shin = Part("Canilla_" + tag, thigh, p(0.205, -0.05, 0.25))
        shin.tube("Metal", p(0.13, -0.05, 0.25), p(0.28, -0.05, 0.25), 0.050)
        shin.loft("Oscuro", [(p(0.205, -0.03, 0.25), 0.055, 0.060), (p(0.21, 0.01, 0.08), 0.050, 0.055)])
        shin.loft("Cuerpo", [(p(0.21, -0.08, 0.27), 0.060, 0.040), (p(0.215, -0.04, 0.19), 0.088, 0.085), (p(0.215, -0.02, 0.085), 0.098, 0.100)])
        shin.loft("Equipo", [(p(0.21, -0.132, 0.225), 0.040, 0.010), (p(0.215, -0.136, 0.14), 0.030, 0.010)])
        shin = shin.build(col)
        foot = Part("Pie_" + tag, shin, p(0.215, 0.01, 0.08))
        foot.loft("Cuerpo", [(p(0.215, 0.12, 0.045), 0.075, 0.045), (p(0.215, -0.05, 0.050), 0.090, 0.050), (p(0.22, -0.19, 0.025), 0.080, 0.025)])
        foot.loft("Oscuro", [(p(0.215, 0.10, 0.030), 0.050, 0.028), (p(0.215, 0.21, 0.014), 0.036, 0.014)])
        for x in (0.175, 0.265):
            foot.loft("Metal", [(p(x, -0.17, 0.030), 0.022, 0.026), (p(x, -0.23, 0.012), 0.014, 0.012)])
        foot.build(col)
        anchor("Ancla_Pierna_" + tag, col, shin, p(0.215, 0.08, 0.225), (1.4, 1.12, 0.9))

    torso = Part("Torso", hips, (0, 0, 0.50))
    torso.loft("Oscuro", [((0, 0, 0.47), 0.12, 0.09), ((0, 0, 0.60), 0.18, 0.13), ((0, 0.01, 0.92), 0.25, 0.15), ((0, 0.02, 0.98), 0.20, 0.12)])
    torso.loft("Cuerpo", [((0, -0.095, 0.53), 0.090, 0.035), ((0, -0.135, 0.63), 0.130, 0.040), ((0, -0.150, 0.70), 0.120, 0.030)])
    for s in (-1, 1):
        p = lambda x, y, z: (x * s, y, z)
        torso.loft("Cuerpo", [(p(0.105, -0.120, 0.69), 0.075, 0.045), (p(0.130, -0.150, 0.80), 0.105, 0.055), (p(0.140, -0.090, 0.95), 0.100, 0.060)])
        torso.loft("Equipo", [(p(0.175, -0.205, 0.83), 0.030, 0.010), (p(0.180, -0.170, 0.905), 0.030, 0.010)])
        torso.loft("Cuerpo", [(p(0.14, 0.04, 0.955), 0.095, 0.100), (p(0.14, 0.06, 1.000), 0.060, 0.070)])
        # Mochila: dos escapes de máquina de demolición.
        torso.loft("Metal", [(p(0.10, 0.17, 0.60), 0.060, 0.050), (p(0.11, 0.20, 0.78), 0.080, 0.075), (p(0.11, 0.18, 0.92), 0.065, 0.060)])
        torso.tube("Oscuro", p(0.12, 0.215, 0.88), p(0.13, 0.245, 1.10), 0.042, 0.038, 8)
        torso.tube("Metal", p(0.129, 0.243, 1.06), p(0.131, 0.248, 1.105), 0.050, 0.050, 8)
        torso.tube("Luz", p(0.131, 0.247, 1.10), p(0.1315, 0.249, 1.112), 0.032, 0.030, 8)
    torso.loft("Luz", [((-0.045, -0.187, 0.735), 0.010, 0.014), ((0.045, -0.187, 0.735), 0.010, 0.014)], side=(0, 1, 0))
    torso = torso.build(col)

    head = Part("Cabeza", torso, (0, -0.05, 0.95))
    head.loft("Metal", [((0, -0.04, 0.92), 0.080, 0.070), ((0, -0.05, 0.98), 0.070, 0.065)])
    head.loft("Cuerpo", [((0, -0.155, 1.000), 0.050, 0.030), ((0, -0.08, 1.020), 0.075, 0.055), ((0, 0.03, 1.015), 0.055, 0.040)])
    head.loft("Oscuro", [((0, -0.172, 1.000), 0.058, 0.024), ((0, -0.10, 1.008), 0.082, 0.026)])
    for s in (-1, 1):
        head.loft("Luz", [((0.018 * s, -0.174, 1.002), 0.008, 0.010), ((0.048 * s, -0.172, 1.004), 0.008, 0.010)], side=(0, 1, 0))
    head.loft("Equipo", [((0, -0.09, 1.078), 0.018, 0.010), ((0, 0.02, 1.060), 0.018, 0.010)])
    head.build(col)

    for s, tag in ((-1, "D"), (1, "I")):
        p = lambda x, y, z: (x * s, y, z)
        arm = Part("Brazo_" + tag, torso, p(0.27, 0.0, 0.84))
        arm.tube("Metal", p(0.20, 0, 0.84), p(0.32, 0, 0.84), 0.075)
        arm.loft("Cuerpo", [(p(0.335, 0, 0.70), 0.060, 0.110), (p(0.345, 0, 0.82), 0.090, 0.165), (p(0.335, 0, 0.95), 0.085, 0.150), (p(0.315, 0, 1.02), 0.050, 0.095)])
        arm.loft("Equipo", [(p(0.436, -0.07, 0.86), 0.010, 0.030), (p(0.436, 0.07, 0.86), 0.010, 0.030)])
        arm.loft("Metal", [(p(0.330, -0.155, 0.80), 0.050, 0.016), (p(0.325, -0.150, 0.92), 0.040, 0.014)])
        arm.loft("Oscuro", [(p(0.335, 0.0, 0.74), 0.050, 0.055), (p(0.345, 0.03, 0.60), 0.045, 0.050)])
        arm = arm.build(col)
        fore = Part("Antebrazo_" + tag, arm, p(0.345, 0.03, 0.60))
        fore.tube("Metal", p(0.28, 0.03, 0.60), p(0.41, 0.03, 0.60), 0.055)
        fore.loft("Cuerpo", [(p(0.35, 0.10, 0.62), 0.045, 0.050), (p(0.35, 0.0, 0.595), 0.075, 0.080), (p(0.35, -0.13, 0.565), 0.082, 0.085)])
        fore.loft("Equipo", [(p(0.35, 0.0, 0.682), 0.030, 0.010), (p(0.35, -0.11, 0.655), 0.030, 0.010)])
        fore.loft("Oscuro", [(p(0.35, -0.12, 0.56), 0.055, 0.055), (p(0.35, -0.17, 0.55), 0.055, 0.055)])
        fore.loft("Metal", [(p(0.35, -0.16, 0.548), 0.070, 0.070), (p(0.35, -0.26, 0.540), 0.066, 0.064)])
        fore = fore.build(col)
        if s < 0:
            gun = Part("Arma_serie", fore, p(0.35, -0.10, 0.66))
            gun.loft("Metal", [(p(0.35, -0.02, 0.69), 0.034, 0.030), (p(0.35, -0.20, 0.665), 0.038, 0.034)])
            gun.tube("Oscuro", p(0.35, -0.19, 0.667), p(0.35, -0.36, 0.655), 0.020)
            gun.tube("Luz", p(0.35, -0.352, 0.656), p(0.35, -0.368, 0.655), 0.013)
            gun.build(col)
            anchor("Ancla_Arma", col, fore, p(0.35, -0.17, 0.555), (1.12, 1.12, 1.12))
    anchor("Ancla_Armadura", col, torso, (0, 0, 0.80), (1.18, 1.42, 1.25))
    return root


BUILDERS = [build_needle_v1, build_marksman_v1, build_submarine_v1, build_hive_v1, build_forge_v1, build_fish_v1, build_janus_v1, build_echo_v1, build_bastion_v1]
