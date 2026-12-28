"""Arena holográfica: mesa proyectora, casilla, dos obstáculos y depósito."""
from piezas_base import *


def _slab(part, mat, half, low, high, corner, inset=0.0):
    """Losa cuadrada con esquinas cortadas; inset angosta la cara de arriba."""
    def ring(h, c, z):
        return [Vector((x, y, z)) for x, y in ((h, h - c), (h - c, h), (c - h, h), (-h, h - c), (-h, c - h), (c - h, -h), (h - c, -h), (h, c - h))]
    part._skin([ring(half, corner, low), ring(half - inset, max(0.001, corner - inset / 2), high)], mat)
    return part


def build_tile():
    col, root = fresh("casilla")
    tile = Part("Casilla", root)
    _slab(tile, "Linea", 0.475, -0.10, -0.006, 0.05)
    _slab(tile, "Piso", 0.455, -0.05, 0.0, 0.045, 0.004)
    tile.build(col, 0)
    return root


def build_wall_a():
    """Generador: bloque macizo con ranuras de luz."""
    col, root = fresh("obstaculo_a")
    wall = Part("Obstaculo", root)
    _slab(wall, "Oscuro", 0.43, 0.0, 0.07, 0.10)
    _slab(wall, "Obstaculo", 0.39, 0.06, 0.40, 0.10, 0.05)
    _slab(wall, "Metal", 0.30, 0.38, 0.47, 0.08, 0.05)
    _slab(wall, "Linea", 0.13, 0.46, 0.485, 0.04)
    for x, y in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        side = (-y, x, 0)
        wall.loft("Metal", [((x * 0.395, y * 0.395, 0.05), 0.13, 0.025), ((x * 0.355, y * 0.355, 0.36), 0.10, 0.025)], side=side)
        wall.loft("Linea", [((x * 0.415, y * 0.415, 0.10), 0.035, 0.014), ((x * 0.380, y * 0.380, 0.31), 0.030, 0.014)], side=side)
        a, b = x + y, y - x
        wall.loft("Obstaculo", [((a * 0.33, b * 0.33, 0.0), 0.075, 0.075), ((a * 0.31, b * 0.31, 0.30), 0.060, 0.060), ((a * 0.28, b * 0.28, 0.43), 0.030, 0.030)])
    wall.build(col, 0.01)
    return root


def build_wall_b():
    """Contenedores apilados, para que la arena no se vea repetida."""
    col, root = fresh("obstaculo_b")
    wall = Part("Obstaculo", root)
    _slab(wall, "Oscuro", 0.43, 0.0, 0.06, 0.10)
    for y, h in ((-0.20, 0.47), (0.20, 0.38)):
        wall.loft("Obstaculo", [((-0.39, y, 0.05 + h / 2 - 0.02), 0.180, h / 2 - 0.02), ((0.39, y, 0.05 + h / 2 - 0.02), 0.180, h / 2 - 0.02)], side=(0, 1, 0), cut=0.22)
        for x in (-0.27, 0, 0.27):
            wall.loft("Metal", [((x - 0.035, y, 0.05 + h / 2 - 0.02), 0.190, h / 2 - 0.008), ((x + 0.035, y, 0.05 + h / 2 - 0.02), 0.190, h / 2 - 0.008)], side=(0, 1, 0), cut=0.22)
        for s in (-1, 1):
            wall.loft("Linea", [((s * 0.385, y, 0.05 + h / 2), 0.10, 0.018), ((s * 0.402, y, 0.05 + h / 2), 0.09, 0.014)], side=(0, 1, 0))
    wall.build(col, 0.01)
    return root


def build_depot():
    col, root = fresh("deposito")
    pad = Part("Deposito", root)
    pad.ring("Metal", (0, 0, 0.012), 0.40, 0.075, 0.014, 24)
    pad.ring("Chatarra", (0, 0, 0.024), 0.365, 0.022, 0.006, 24)
    pad.ring("Chatarra", (0, 0, 0.006), 0.20, 0.030, 0.006, 6)
    for x, y in ((1, 1), (-1, 1), (-1, -1), (1, -1)):
        pad.loft("Metal", [((x * 0.24, y * 0.24, 0.012), 0.030, 0.012), ((x * 0.37, y * 0.37, 0.020), 0.050, 0.022)])
        pad.loft("Chatarra", [((x * 0.305, y * 0.305, 0.036), 0.012, 0.006), ((x * 0.345, y * 0.345, 0.042), 0.016, 0.006)])
    pad.build(col, 0.004)
    return root


def build_table():
    """Frente rival = -Y. El borde de cada jugador lleva la luz de su bando."""
    col, root = fresh("mesa")
    table = Part("Mesa", root)
    _slab(table, "Metal", 3.86, -0.30, -0.085, 0.45, 0.03)
    _slab(table, "Oscuro", 3.58, -0.12, -0.075, 0.12)
    _slab(table, "Oscuro", 3.60, -0.62, -0.28, 0.60, -0.16)
    _slab(table, "Metal", 2.40, -1.10, -0.60, 0.70, -0.7)
    for s, light in ((1, "Luz"), (-1, "LuzRival")):
        table.loft(light, [((-1.5, 3.72 * s, -0.082), 0.030, 0.008), ((1.5, 3.72 * s, -0.082), 0.030, 0.008)], side=(0, 1, 0))
        for x in (-1, 1):
            table.loft(light, [((x * 1.75, 3.72 * s, -0.082), 0.030, 0.008), ((x * 2.05, 3.72 * s, -0.082), 0.030, 0.008)], side=(0, 1, 0))
            table.loft("Oscuro", [((x * 2.9, 3.86 * s, -0.19), 0.25, 0.09), ((x * 1.2, 3.88 * s, -0.19), 0.20, 0.07)], side=(0, 1, 0))
            table.loft("Oscuro", [((x * 3.60, 3.60 * s, -0.20), 0.24, 0.24), ((x * 3.60, 3.60 * s, 0.02), 0.20, 0.20), ((x * 3.56, 3.56 * s, 0.16), 0.10, 0.10)])
            table.loft(light, [((x * 3.56, 3.56 * s, 0.155), 0.070, 0.070), ((x * 3.55, 3.55 * s, 0.185), 0.045, 0.045)])
    for s in (-1, 1):
        for y in (-2, 0, 2):
            table.loft("Linea", [((3.72 * s, y - 0.55, -0.082), 0.018, 0.008), ((3.72 * s, y + 0.55, -0.082), 0.018, 0.008)])
    table.build(col, 0.015)
    return root


def build_preview():
    """Mesa armada, solo para revisar en Blender."""
    root = build_table()
    walls = {(1, 2), (5, 2), (2, 3), (4, 3), (1, 4), (5, 4)}
    sources = {"casilla": build_tile(), "obstaculo_a": build_wall_a(), "obstaculo_b": build_wall_b(), "deposito": build_depot()}
    def put(kind, x, y):
        for obj in sources[kind].children:
            copy = obj.copy()
            bpy.context.scene.collection.objects.link(copy)
            copy.parent, copy.location = root, (x - 3, 3 - y, 0)
    for x in range(7):
        for y in range(7):
            put("casilla", x, y)
            if (x, y) in walls: put("obstaculo_b" if y == 3 else "obstaculo_a", x, y)
            if y == 3 and x in (0, 3, 6): put("deposito", x, y)
    for source in sources.values():
        for obj in source.children: obj.hide_render = obj.hide_viewport = True
    return root
