"""Obstáculos propios de cada arena: Desguace, Reactor y Glaciar. Unity les pone los colores del escenario.
Ninguno pasa de 0.62 de alto, para no tapar lo que hay detrás."""
from math import cos, sin, tau
from arena import _slab
from piezas_base import *


def _car(part, z, turn, squash=1.0, mat="Obstaculo"):
    """Auto prensado: carrocería chata, techo hundido y ventanas oscuras."""
    a, b = Vector((cos(turn), sin(turn), 0)), Vector((-sin(turn), cos(turn), 0))
    at = lambda x, y, h: a * x + b * y + Vector((0, 0, z + h * squash))
    part.loft(mat, [(at(-0.40, 0, 0.07), 0.19, 0.05 * squash), (at(-0.33, 0, 0.08), 0.215, 0.065 * squash), (at(0.30, 0, 0.08), 0.215, 0.065 * squash), (at(0.40, 0, 0.065), 0.18, 0.045 * squash)], side=b)
    part.loft("Oscuro", [(at(-0.24, 0, 0.165), 0.165, 0.035 * squash), (at(0.14, 0, 0.165), 0.165, 0.035 * squash)], side=b)
    part.loft(mat, [(at(-0.21, 0, 0.205), 0.155, 0.014), (at(0.10, 0, 0.198), 0.15, 0.014)], side=b)
    for x in (-0.25, 0.25):
        for s in (-1, 1):
            part.tube("Oscuro", at(x, s * 0.17, 0.045), at(x, s * 0.235, 0.045), 0.062, sides=8)
            part.tube("Metal", at(x, s * 0.23, 0.045), at(x, s * 0.242, 0.045), 0.030, sides=6)
    for s in (-1, 1):
        part.loft("Linea", [(at(0.385, s * 0.12, 0.085), 0.030, 0.016), (at(0.412, s * 0.12, 0.080), 0.024, 0.012)], side=b)
    part.loft("Metal", [(at(-0.42, 0, 0.045), 0.18, 0.016), (at(-0.40, 0, 0.045), 0.18, 0.016)], side=b)


def build_scrap_a():
    """Autos prensados, uno sobre otro."""
    col, root = fresh("desguace_a")
    wall = Part("Obstaculo", root)
    _slab(wall, "Oscuro", 0.43, 0.0, 0.03, 0.12)
    _car(wall, 0.02, 0.12)
    _car(wall, 0.24, -0.30, 0.9, "Metal")
    wall.loft("Obstaculo", [((-0.12, 0.05, 0.44), 0.11, 0.022), ((0.16, -0.02, 0.485), 0.09, 0.018)], side=(0, 1, 0))
    wall.tube("Metal", (0.05, 0.08, 0.42), (0.20, 0.22, 0.60), 0.020, 0.014, 6)
    wall.build(col, 0.008)
    return root


def build_scrap_b():
    """Fardo de chapa con cubiertas, un engranaje y vigas que asoman."""
    col, root = fresh("desguace_b")
    wall = Part("Obstaculo", root)
    _slab(wall, "Oscuro", 0.43, 0.0, 0.03, 0.12)
    _slab(wall, "Obstaculo", 0.29, 0.02, 0.36, 0.05, 0.02)
    for z in (0.11, 0.25):
        for s in (-1, 1):
            wall.loft("Metal", [((-0.30, s * 0.292, z), 0.012, 0.018), ((0.30, s * 0.292, z), 0.012, 0.018)], side=(0, 1, 0))
            wall.loft("Metal", [((s * 0.292, -0.30, z), 0.012, 0.018), ((s * 0.292, 0.30, z), 0.012, 0.018)])
    for i, (x, y, z, r) in enumerate(((0.33, -0.27, 0.05, 0.13), (0.325, -0.28, 0.13, 0.125), (0.335, -0.265, 0.21, 0.13), (-0.10, 0.08, 0.40, 0.14))):
        wall.ring("Oscuro", (x, y, z), r * 0.92, 0.07, 0.036, 10, i * 0.3)
    # Engranaje apoyado contra el fardo.
    hub = Vector((-0.12, -0.33, 0.19))
    wall.tube("Metal", hub + Vector((0, 0.03, 0)), hub - Vector((0, 0.03, 0)), 0.135, sides=10)
    wall.tube("Oscuro", hub, hub - Vector((0, 0.036, 0)), 0.055, sides=8)
    for i in range(8):
        d = Vector((cos(tau * i / 8), 0, sin(tau * i / 8)))
        wall.loft("Metal", [(hub + d * 0.12, 0.030, 0.026), (hub + d * 0.175, 0.020, 0.022)], side=(0, 1, 0))
    for start, end in (((0.02, 0.18, 0.34), (0.24, 0.30, 0.60)), ((-0.18, -0.08, 0.34), (-0.34, -0.02, 0.56)), ((0.14, -0.10, 0.34), (0.17, -0.20, 0.55))):
        wall.loft("Metal", [(start, 0.028, 0.020), (end, 0.024, 0.016)], side=(1, 0.2, 0))
    wall.loft("Linea", [((0.294, 0.05, 0.18), 0.09, 0.022), ((0.306, 0.05, 0.18), 0.08, 0.016)], side=(0, 1, 0))
    wall.loft("Linea", [((-0.294, 0.05, 0.18), 0.09, 0.022), ((-0.306, 0.05, 0.18), 0.08, 0.016)], side=(0, 1, 0))
    wall.build(col, 0.008)
    return root


def build_reactor_a():
    """Tramo del reactor: columna de energía dentro de una jaula de aros."""
    col, root = fresh("reactor_a")
    wall = Part("Obstaculo", root)
    _slab(wall, "Oscuro", 0.45, 0.0, 0.06, 0.13)
    _slab(wall, "Obstaculo", 0.40, 0.05, 0.13, 0.13, 0.05)
    wall.tube("Plasma", (0, 0, 0.10), (0, 0, 0.52), 0.155, 0.155, 12)
    for z in (0.20, 0.32, 0.44):
        wall.ring("Metal", (0, 0, z), 0.235, 0.055, 0.020, 16)
    for i in range(4):
        x, y = cos(tau * (i + 0.5) / 4), sin(tau * (i + 0.5) / 4)
        wall.loft("Obstaculo", [((x * 0.36, y * 0.36, 0.06), 0.085, 0.060), ((x * 0.31, y * 0.31, 0.30), 0.060, 0.050), ((x * 0.24, y * 0.24, 0.54), 0.060, 0.045)], side=(-y, x, 0))
        wall.loft("Linea", [((x * 0.425, y * 0.425, 0.12), 0.022, 0.012), ((x * 0.365, y * 0.365, 0.31), 0.018, 0.012)], side=(-y, x, 0))
    _slab(wall, "Obstaculo", 0.26, 0.52, 0.575, 0.09, 0.05)
    wall.ring("Linea", (0, 0, 0.582), 0.13, 0.035, 0.010, 12)
    for x, y in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        wall.tube("Metal", (x * 0.20, y * 0.20, 0.15), (x * 0.44, y * 0.44, 0.08), 0.040, 0.050, 8)
    wall.build(col, 0.008)
    return root


def build_reactor_b():
    """Tanques de refrigeración con sus caños."""
    col, root = fresh("reactor_b")
    wall = Part("Obstaculo", root)
    _slab(wall, "Oscuro", 0.43, 0.0, 0.06, 0.10)
    for x, y, r, h in ((-0.19, 0.14, 0.185, 0.50), (0.21, 0.17, 0.155, 0.40), (0.05, -0.22, 0.165, 0.34)):
        wall.tube("Obstaculo", (x, y, 0.05), (x, y, h - 0.05), r, sides=12)
        wall.tube("Metal", (x, y, h - 0.05), (x, y, h), r, r * 0.60, 12)
        wall.ring("Metal", (x, y, 0.09), r + 0.018, 0.03, 0.024, 12)
        wall.ring("Linea", (x, y, h * 0.60), r + 0.008, 0.02, 0.020, 12)
        wall.tube("Oscuro", (x, y, h - 0.01), (x, y, h + 0.035), 0.040, sides=6)
    wall.tube("Metal", (-0.19, 0.14, 0.52), (0.21, 0.17, 0.42), 0.026, sides=6)
    wall.tube("Metal", (0.21, 0.17, 0.42), (0.05, -0.22, 0.36), 0.026, sides=6)
    wall.loft("Obstaculo", [((-0.27, -0.27, 0.05), 0.09, 0.07), ((-0.27, -0.25, 0.24), 0.08, 0.05)])
    wall.loft("Linea", [((-0.27, -0.332, 0.13), 0.055, 0.012), ((-0.27, -0.318, 0.20), 0.055, 0.012)])
    wall.build(col, 0.008)
    return root


def _crystal(part, mat, base, tip, r, sides=6, turn=0.0):
    """Cristal facetado: ancho cerca de la base y en punta."""
    base, tip = Vector(base), Vector(tip)
    axis = (tip - base).normalized()
    side = axis.orthogonal().normalized()
    up = axis.cross(side)
    ring = lambda t, k: [base.lerp(tip, t) + (side * cos(tau * i / sides + turn) + up * sin(tau * i / sides + turn)) * r * k for i in range(sides)]
    part._skin([ring(0, 0.80), ring(0.55, 1.0), ring(0.82, 0.62), ring(1, 0.06)], mat)


def build_ice_a():
    """Racimo de cristales de hielo que brota del piso."""
    col, root = fresh("glaciar_a")
    wall = Part("Obstaculo", root)
    _slab(wall, "Cuerpo", 0.43, 0.0, 0.05, 0.15, 0.04)
    _slab(wall, "Cuerpo", 0.33, 0.04, 0.12, 0.12, 0.08)
    for i, (x, y, tx, ty, h, r) in enumerate(((0.0, 0.02, 0.03, 0.0, 0.62, 0.155), (-0.20, 0.10, -0.31, 0.16, 0.45, 0.115), (0.21, 0.09, 0.33, 0.15, 0.48, 0.115),
                                              (0.13, -0.19, 0.20, -0.32, 0.38, 0.105), (-0.15, -0.17, -0.25, -0.29, 0.42, 0.110), (0.02, 0.25, 0.03, 0.37, 0.34, 0.090))):
        _crystal(wall, "Obstaculo" if i % 2 == 0 else "Metal", (x, y, 0.02), (tx, ty, h), r, turn=i * 0.4)
    for x, y, h in ((0.33, -0.10, 0.20), (-0.35, -0.03, 0.18), (-0.02, -0.34, 0.19)):
        _crystal(wall, "Linea", (x * 0.93, y * 0.93, 0.02), (x, y, h), 0.045, 5)
    wall.build(col, 0.006)
    return root


def build_ice_b():
    """Roca con nieve encima y hielo colgando."""
    col, root = fresh("glaciar_b")
    wall = Part("Obstaculo", root)
    _slab(wall, "Cuerpo", 0.44, 0.0, 0.05, 0.17, 0.05)
    def block(mat, x, y, z0, z1, r, k, turn, sides=7):
        ring = lambda z, s: [Vector((x + cos(tau * i / sides + turn) * r * s * (1 + 0.12 * (i % 2)), y + sin(tau * i / sides + turn) * r * s, z)) for i in range(sides)]
        wall._skin([ring(z0, 1.0), ring((z0 + z1) / 2, 1.02), ring(z1, k)], mat)
    block("Metal", -0.10, 0.06, 0.02, 0.40, 0.27, 0.82, 0.3)
    block("Cuerpo", -0.10, 0.06, 0.385, 0.50, 0.245, 0.55, 0.3)
    block("Metal", 0.21, -0.12, 0.02, 0.24, 0.20, 0.82, 0.9)
    block("Cuerpo", 0.21, -0.12, 0.23, 0.31, 0.185, 0.55, 0.9)
    block("Metal", -0.24, -0.25, 0.02, 0.13, 0.13, 0.8, 0.1, 6)
    block("Cuerpo", -0.24, -0.25, 0.125, 0.18, 0.115, 0.5, 0.1, 6)
    for x, y, top, low in ((0.02, -0.19, 0.39, 0.22), (-0.10, -0.205, 0.39, 0.16), (-0.21, -0.17, 0.39, 0.25), (0.13, -0.07, 0.38, 0.26), (0.25, -0.305, 0.235, 0.12), (0.33, -0.26, 0.235, 0.15)):
        wall.tube("Linea", (x, y, top), (x, y - 0.01, low), 0.026, 0.004, 5)
    wall.build(col, 0.008)
    return root


BUILDERS = [build_scrap_a, build_scrap_b, build_reactor_a, build_reactor_b, build_ice_a, build_ice_b]
