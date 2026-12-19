"""Recrea los cultivos, árboles y setos que dibuja Runtime/Parajes.cs.

Uso desde Tools/Cartografia
    python3 bancales.py
    python3 bancales.py --datos . --mapa ../Generado/Editor/IbiCartografia.bytes

Se usaron Python 3.14, NumPy 2.5.5 y Shapely 2.2.0. El orden de las geometrías
afecta a la separación de las plantas. Para reproducir la misma distribución
hay que conservar los extractos originales, su orden y las versiones de GEOS
y Shapely. Los enlaces a las fuentes figuran en Tools/LEEME.md y CREDITOS.txt.

La carpeta de datos predeterminada es la del script. Debe contener base.json
de OpenStreetMap, buildings/footprints.json y buildings/parts.json producidos
por buildings/convert.py, y el report.json que escribe generate.py. La malla
predeterminada es Assets/Trollers/Editor/IbiCartografia.bytes del proyecto.
Para una nueva edición del mapa, usa --mapa con el archivo de la misma
generación que report.json.

La salida predeterminada es Tools/Generado/Resources/Bancales.bytes. Se puede
cambiar con --salida. Cada registro little-endian de ocho bytes contiene X,
altura y Z (tres int16, en octavos, treintaidosavos y octavos de metro), tipo
y ángulo en fracciones de 1/256 de vuelta (dos uint8). El mapa determina las
zonas y orientaciones. Las plantas individuales son una recreación artística.
"""

import argparse
from collections import Counter, defaultdict
import json
import math
from pathlib import Path
import struct

import numpy as np
import shapely as s


HERE = Path(__file__).resolve().parent
MAP = HERE.parents[1] / "Assets" / "Trollers" / "Editor" / "IbiCartografia.bytes"
OUTPUT = HERE.parent / "Generado" / "Resources" / "Bancales.bytes"
ENTRY = struct.Struct("<hhhBB")
# Los índices coinciden con los tipos de Parajes.cs.
NAMES = ("pinar", "huerto", "vid", "jardín", "hilera", "seto", "calle", "campo")
RADII = np.array([2.35, 1.79, .67, .81, 1.67, .54, 1.19, .67])
SPACING = {0: (9.5, 9.5, .51), 1: (10.35, 10.35, .032), 2: (3.15, 5.65, .017),
           3: (4.35, 4.35, .43), 7: (2.7, 5, .029)}
WIDTHS = {"secondary": 8.6, "tertiary": 7, "motorway": 10, "motorway_link": 6,
          "track": 3, "path": 1.5, "steps": 2.2, "service": 3.7,
          "footway": 2.1, "cycleway": 1.7, "pedestrian": 3.45}
DOMAIN = s.box(-3715, -1915, 2155, 2995)


def read(path):
    return json.loads(path.read_text(encoding="utf-8"))


def baked(stream):
    """Recupera los triángulos útiles y los objetos ya colocados en GeoIbi."""
    def count():
        return struct.unpack("<i", stream.read(4))[0]

    def skip(n):
        stream.seek(n, 1)

    ground, protected = [], []
    for _ in range(count()):
        material = stream.read(1)[0]
        xyz = np.frombuffer(stream.read(12 * count()), dtype="<f4").reshape(-1, 3)
        indices = np.frombuffer(stream.read(4 * count()), dtype="<i4").reshape(-1, 3)
        if material in (34, 35, 38, 22, 54, 20, 33, 59):
            ground.append(xyz[indices])
    for _ in range(count()):
        skip(12)
        skip(count() * 4)
        skip(count() * 12)
        skip(count() * 4)
    for _ in range(count()):
        skip(count())
        skip(count() * 12)
    for _ in range(count()):
        kind, x, _, z, _, _ = struct.unpack("<i5f", stream.read(24))
        skip(count())
        radius = {0: 2, 9: 5, 6: 2.4}.get(kind, .69)
        protected.append(s.Point(x, z).buffer(radius, quad_segs=3))
    return np.concatenate(ground), protected


def protect_routes(folder, protected):
    for source in ("footprints", "parts"):
        for row in read(folder / "buildings" / (source + ".json")):
            protected.append(s.Polygon(row["p"]))
    report = read(folder / "report.json")
    for _, _, curve, _ in report["routes"]:
        protected.append(s.LineString(curve).buffer(3))
    for j, (x, _, z) in enumerate(report["sites"]):
        protected.append(s.Point(x, z).buffer(36 if j == 3 else 10))


def osm(folder):
    # Misma proyección que look.py, sin depender del directorio de trabajo.
    elements = read(folder / "base.json")["elements"]
    nodes = {e["id"]: (round((e["lon"] + .57597) * 87080, 2),
                       round((38.62545 - e["lat"]) * 111010, 2))
             for e in elements if e["type"] == "node"}
    ways = {e["id"]: e for e in elements if e["type"] == "way"}
    for way in ways.values():
        points = [nodes[n] for n in way["nodes"]]
        if len(points) >= 2:
            yield way["id"], way.get("tags", {}), points


def fill(poly, kind, way_id, add):
    """Orienta las hileras por el lado largo del rectángulo de la parcela."""
    poly = poly.buffer(-(.89 if kind in (2, 3, 7) else 2.35))
    if poly.is_empty:
        return
    coords = list(poly.minimum_rotated_rectangle.exterior.coords)
    (x, z), (u, v) = max(zip(coords, coords[1:]), key=lambda ab: math.dist(*ab))
    angle = math.atan2(v - z, u - x)
    a, b = math.cos(angle), math.sin(angle)
    lx, lz, hx, hz = poly.bounds
    extent = math.hypot(hx - lx, hz - lz) / 2
    dx, dz, jitter = SPACING[kind]
    sx, sz = np.meshgrid(np.arange(-extent, extent, dx), np.arange(-extent, extent, dz))
    rng = np.random.default_rng(way_id)
    sx += rng.uniform(-jitter, jitter, sx.shape) * dx
    sz += rng.uniform(-jitter, jitter, sz.shape) * dz
    xs = (hx + lx) * .5 + a * sx - b * sz
    zs = (hz + lz) * .5 + a * sz + b * sx
    mask = s.contains_xy(poly, xs, zs)
    for i, j in zip(xs[mask], zs[mask]):
        if kind == 0 and math.sin(i * .027) * math.sin(j * .037) > .52:
            continue
        add(i, j, kind, angle)


def candidates(folder, protected):
    pending = []

    def add(x, z, kind, angle):
        if -3717 < x < 2157 and -1917 < z < 2997:
            pending.append((round(x * 8) / 8, round(z * 8) / 8, kind,
                            round(angle * 256 / (2 * math.pi)) % 256))

    for way_id, tags, q in osm(folder):
        line = s.LineString(q)
        closed = q[0] == q[-1] and len(q) > 3
        land = tags.get("landuse")
        leisure = tags.get("leisure")
        road = tags.get("highway")
        if closed:
            poly = s.Polygon(q).buffer(0).intersection(DOMAIN)
            if (tags.get("building") or tags.get("place") == "square"
                    or road == "pedestrian" and tags.get("area") == "yes"
                    or leisure in ("pitch", "playground", "swimming_pool", "stadium", "sports_centre", "dog_park")
                    or tags.get("amenity") in ("parking", "school") or tags.get("natural") == "water"):
                protected.append(poly)
                continue
        if road:
            width = WIDTHS.get(road, 5.7)
            protected.append(line.buffer(width * .5 + .32, quad_segs=2))
            if road in ("secondary", "tertiary", "residential", "unclassified") and line.length > 55:
                for j in range(13, int(line.length) - 6, 19):
                    a, b = line.interpolate(j), line.interpolate(j + 1)
                    angle = math.atan2(b.y - a.y, b.x - a.x)
                    for side in (-1, 1):
                        d = side * (width * .5 + 2.56)
                        add(a.x - d * math.sin(angle), a.y + d * math.cos(angle), 6, angle)
        if tags.get("natural") == "tree_row" or tags.get("barrier") == "hedge":
            hedge = tags.get("barrier") == "hedge"
            for j in np.arange(.6, line.length, 1.48 if hedge else 5.3):
                a, b = line.interpolate(j), line.interpolate(j + .3)
                add(a.x, a.y, 5 if hedge else 4, math.atan2(b.y - a.y, b.x - a.x))
        if not closed or poly.is_empty:
            continue
        if land in ("forest", "orchard", "vineyard"):
            kind = ("forest", "orchard", "vineyard").index(land)
        elif leisure in ("park", "garden") or land == "grass":
            kind = 3
        elif land in ("allotments", "farmland"):
            kind = 7
        else:
            continue
        fill(poly, kind, way_id, add)

    # La plantación viaria se resuelve al final para dar prioridad al resto.
    return np.asarray(sorted(pending, key=lambda row: row[2] == 6))


def heights(objects, protected, triangles):
    """Aplica las exclusiones y la interpolación baricéntrica del terreno."""
    points = s.points(objects[:, :2])
    hits = s.STRtree(protected).query(points, predicate="dwithin",
                                      distance=RADII[objects[:, 2].astype(int)])[0]
    ok = np.ones(len(objects), dtype=bool)
    ok[hits] = False
    idx = np.where(ok)[0]
    terrain = s.STRtree(s.polygons(triangles[:, :, [0, 2]]))
    q, j = terrain.query(points[idx], predicate="intersects")
    x, y, z = triangles[j].transpose(2, 0, 1)
    a = objects[idx[q], 0] - x[:, 0]
    b = objects[idx[q], 1] - z[:, 0]
    vx, vz = x[:, 1] - x[:, 0], z[:, 1] - z[:, 0]
    wx, wz = x[:, 2] - x[:, 0], z[:, 2] - z[:, 0]
    den = vx * wz - vz * wx
    with np.errstate(divide="ignore", invalid="ignore"):
        alt = y[:, 0] + ((a * wz - b * wx) * (y[:, 1] - y[:, 0])
                         + (b * vx - a * vz) * (y[:, 2] - y[:, 0])) / den
    return {k: h for k, h in zip(idx[q], alt) if math.isfinite(h)}


def encode(objects, altitude):
    """Separa las plantas vecinas y empaqueta las aceptadas en orden de origen."""
    cells = defaultdict(list)
    counts = Counter()
    data = bytearray()
    for n, h in altitude.items():
        x, z, k, theta = objects[n]
        k = int(k)
        r = RADII[k]
        u, v = math.floor(x / 6), math.floor(z / 6)
        if any((x - i)**2 + (z - j)**2 < (r + w)**2
               for a in range(u - 1, u + 2) for b in range(v - 1, v + 2)
               for i, j, w in cells[(a, b)]):
            continue
        cells[(u, v)].append((x, z, r))
        counts[NAMES[k]] += 1
        data.extend(ENTRY.pack(round(x * 8), round(h * 32), round(z * 8), k, int(theta)))
    return data, counts


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--datos", type=Path, default=HERE)
    parser.add_argument("--mapa", type=Path, default=MAP)
    parser.add_argument("--salida", type=Path, default=OUTPUT)
    args = parser.parse_args()
    with args.mapa.open("rb") as stream:
        triangles, protected = baked(stream)
    protect_routes(args.datos, protected)
    objects = candidates(args.datos, protected)
    data, counts = encode(objects, heights(objects, protected, triangles))
    args.salida.parent.mkdir(parents=True, exist_ok=True)
    args.salida.write_bytes(data)
    print(f"{args.salida} · {sum(counts.values())} plantas · {len(data)} bytes")
    print(dict(counts))


if __name__ == "__main__":
    main()
