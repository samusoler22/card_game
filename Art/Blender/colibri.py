"""Colibrí: dron pequeño con dos hélices y pico cañón."""
from math import cos, sin, tau
from piezas_base import *


def build():
    col, root = fresh("colibri")
    body = Part("Fuselaje", root, (0, 0, 0.50))
    body.loft("Cuerpo", [((0, -0.17, 0.485), 0.030, 0.026), ((0, -0.06, 0.505), 0.085, 0.072), ((0, 0.07, 0.520), 0.062, 0.055), ((0, 0.20, 0.555), 0.020, 0.018)], cut=0.45)
    body.loft("Oscuro", [((0, -0.10, 0.445), 0.040, 0.030), ((0, 0.08, 0.455), 0.034, 0.026)])
    body.loft("Equipo", [((0, -0.075, 0.578), 0.026, 0.010), ((0, 0.09, 0.572), 0.018, 0.010)])
    for s in (-1, 1):
        body.loft("Luz", [((0.052 * s, -0.128, 0.515), 0.014, 0.014), ((0.074 * s, -0.095, 0.520), 0.012, 0.014)])
        body.plate("Equipo", [(0.01 * s, 0.13, 0.55), (0.12 * s, 0.27, 0.62), (0.14 * s, 0.33, 0.62), (0.02 * s, 0.24, 0.55)], 0.018, axis=(0, 0.3, 1))
        body.loft("Metal", [((0.06 * s, 0.0, 0.525), 0.026, 0.016), ((0.17 * s, 0.0, 0.560), 0.020, 0.012)], side=(0, 1, 0))
        body.ring("Oscuro", (0.285 * s, 0, 0.565), 0.140, 0.022, 0.022, 16)
        body.ring("Equipo", (0.285 * s, 0, 0.589), 0.137, 0.014, 0.004, 16)
        body.tube("Metal", (0.285 * s, 0, 0.545), (0.285 * s, 0, 0.590), 0.022, 0.016, 8)
        body.loft("Metal", [((0.16 * s, 0, 0.553), 0.010, 0.007), ((0.41 * s, 0, 0.553), 0.010, 0.007)], side=(0, 1, 0))
    body.tube("Metal", (0, -0.15, 0.470), (0, -0.27, 0.455), 0.020, 0.014, 8)
    body.tube("Oscuro", (0, -0.26, 0.456), (0, -0.33, 0.448), 0.010, 0.010, 8)
    body.tube("Luz", (0, -0.325, 0.4485), (0, -0.336, 0.447), 0.007, 0.007, 6)
    body = body.build(col, 0.004)
    for s, tag in ((-1, "D"), (1, "I")):
        prop = Part("Helice_" + tag, body, (0.285 * s, 0, 0.575))
        for i in range(3):
            a = tau * i / 3
            out, across = Vector((cos(a), sin(a), 0)), Vector((-sin(a), cos(a), 0))
            c = Vector((0.285 * s, 0, 0.575))
            prop.plate("Metal", [c + out * 0.015 - across * 0.010, c + out * 0.112 - across * 0.022, c + out * 0.112 + across * 0.012, c + out * 0.015 + across * 0.012], 0.006, axis=(0, 0, 1))
        prop.build(col, 0)
    return root
