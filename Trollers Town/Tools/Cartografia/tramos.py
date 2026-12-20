"""Plan de inspección de Ibi. Solo biblioteca estándar y la malla local de altimetria.py."""
import argparse
from bisect import bisect_right
from collections import Counter, defaultdict
from hashlib import sha256
import json
import math
from pathlib import Path

from altimetria import Cotas, RESOURCE


ROOT = Path(__file__).resolve().parents[3]
SOURCE = ROOT / "Callejero-Ibi.geojson"
OUTPUT = ROOT / "docs" / "ibi_progress.json"
STEP, LIMIT, CELL = 5, 65, 400
# (id de tramo, id de eje en el GeoJSON, índice del último vértice, inicio y fin en XZ)
FIRST = (
    ("1A", 511, 3, (88.79, -190.78), (35.25, -216.07)),
    ("1B", 512, 4, (35.25, -216.07), (12.83, -197.43)),
    ("1C", 352, 2, (12.83, -197.43), (12.33, -166.04)),
)
STATES = ("pendiente", "en revisión", "verificado")


def require(ok, message):
    if not ok:
        raise ValueError(message)


def project(lon, lat):
    return round((lon + .57597) * 87080, 2), round((38.62545 - lat) * 111010, 2)


def sector(x, z):
    """Espiral cuadrada anclada en La Palla. No depende del número ni del orden de ejes."""
    i, j = math.floor(x / CELL + .5), math.floor(z / CELL + .5)
    r = max(abs(i), abs(j))
    if not r:
        return 2, (0, 0)
    # Cada anillo empieza al NO y avanza en el sentido de las agujas del reloj.
    if j == -r:
        offset = i + r
    elif i == r:
        offset = 3 * r + j
    elif j == r:
        offset = 5 * r - i
    else:
        offset = 7 * r - j
    return 2 + (2 * r - 1) ** 2 + offset, (i * CELL, j * CELL)


class Axis:
    def __init__(self, feature):
        self.id = feature["id"]
        self.name = feature["properties"]["name"]
        geometry = feature["geometry"]
        require(geometry["type"] == "LineString", f"Geometría inesperada en {self.id}")
        self.geo = geometry["coordinates"]
        self.points = [project(*p) for p in self.geo]
        require(len(self.points) > 1, f"Eje sin longitud {self.id}")
        self.dist = [0.]
        for a, b in zip(self.points, self.points[1:]):
            require(a != b, f"Vértice duplicado en {self.id}")
            self.dist.append(self.dist[-1] + math.dist(a, b))

    def at(self, distance):
        k = bisect_right(self.dist, distance) - 1
        if distance == self.dist[k]:
            return self.points[k], self.geo[k]
        f = (distance - self.dist[k]) / (self.dist[k + 1] - self.dist[k])
        a, b = self.points[k], self.points[k + 1]
        x, z = (round(u + (v - u) * f, 3) for u, v in zip(a, b))
        return (x, z), [round(x / 87080 - .57597, 8), round(38.62545 - z / 111010, 8)]

    def split(self, junctions, start):
        cuts = [d for d, p in zip(self.dist, self.points)
                if d >= start and (d == start or d == self.dist[-1] or p in junctions)]
        for a, b in zip(cuts, cuts[1:]):
            # Dividir a partes iguales evita los residuos de centímetros al final.
            n = math.ceil((b - a) / LIMIT)
            bounds = [a + (b - a) * k / n for k in range(n)] + [b]
            yield from zip(bounds, bounds[1:])

    def record(self, key, zone, a, b, junctions, grid):
        length = b - a
        require(0 < length <= LIMIT + 1e-7, f"Longitud fuera de rango en {key}")
        nodes = [d for d in self.dist if a <= d <= b]
        stations = sorted({a, b, *nodes})
        for i in range(1, math.ceil(length / STEP)):
            d = a + i * STEP
            if all(abs(d - vertex) >= .001 for vertex in stations):
                stations.append(d)
        profile, crossings, ends = [], [], []
        for d in sorted(stations):
            (x, z), lonlat = self.at(d)
            try:
                h = grid.xz(x, z)
            except ValueError:  # Solo fuera de la cobertura local. Nunca inventar rasante.
                h = None
            s = round(d - a, 3)
            profile.append([s, x, z, round(h, 2) if h is not None else None])
            if (x, z) in junctions:
                crossings.append([s, sorted(junctions[x, z] - {self.id})])
            if d in (a, b):
                ends.append({"lon": lonlat[0], "lat": lonlat[1], "cota_m": profile[-1][3]})
        covered = sum(row[3] is not None for row in profile)
        coverage = "completa" if covered == len(profile) else "parcial" if covered else "sin cobertura"
        delta = slope = None
        if covered == len(profile):
            delta = grid.xz(*profile[-1][1:3]) - grid.xz(*profile[0][1:3])
            slope = round(100 * delta / length, 2)
            delta = round(delta, 2)
        return {
            "id": key, "sector": zone, "eje": self.id, "via": self.name,
            "desde_m": round(a, 3), "hasta_m": round(b, 3), "longitud_m": round(length, 3),
            "inicio": ends[0], "fin": ends[1], "mdt": coverage,
            "desnivel_m": delta, "pendiente_pct": slope, "perfil": profile, "cruces": crossings,
            "estado": "en revisión" if zone == 1 else "pendiente", "evidencia": {},
        }


def read_network():
    source = json.loads(SOURCE.read_bytes())
    axes, perimeters, edges = {}, [], set()
    owners, degree = defaultdict(set), Counter()
    for feature in source["features"]:
        kind = feature["properties"]["tipo"]
        if kind == "perímetro peatonal":
            perimeters.append(feature["id"])
            continue
        require(kind == "vía", f"Tipo de vía desconocido {kind}")
        axis = Axis(feature)
        require(axis.id not in axes, f"ID de eje repetido {axis.id}")
        axes[axis.id] = axis
        for p in axis.points:
            owners[p].add(axis.id)
        for a, b in zip(axis.points, axis.points[1:]):
            edge = tuple(sorted((a, b)))
            require(edge not in edges, f"Segmento duplicado en eje {axis.id}")
            edges.add(edge)
            degree.update((a, b))
    junctions = {p: ids for p, ids in owners.items() if len(ids) > 1 or degree[p] > 2}
    return source, axes, perimeters, junctions


def check_continuity(rows, axes, junctions):
    """Conservación de recorrido, cotas y puntos de entrega, también entre sectores."""
    by_axis = defaultdict(list)
    shared, levels = defaultdict(set), {}
    for row in rows:
        by_axis[row["eje"]].append(row)
        key = row["id"]
        profile = row["perfil"]
        require(profile[0][0] == 0 and profile[-1][0] == row["longitud_m"], f"Perfil incompleto {key}")
        for _, x, z, h in profile:
            point = (x, z)
            if point in junctions:
                shared[point].add(row["eje"])
                require(levels.setdefault(point, h) == h, f"Cota discontinua en {point}")
        for p, q in zip(profile, profile[1:]):
            require(0 < q[0] - p[0] <= STEP + .0011, f"Paso de perfil incorrecto {key}")
    require(shared == junctions, "Los perfiles no conservan todos los nudos de la red")
    pairs = list(zip(rows[:len(FIRST) - 1], rows[1:len(FIRST)]))
    for axis in axes.values():
        group = sorted(by_axis[axis.id], key=lambda row: row["desde_m"])
        require(group and group[0]["desde_m"] == 0 and group[-1]["hasta_m"] == round(axis.dist[-1], 3),
                f"Falta parte del eje {axis.id}")
        for prev, curr in zip(group, group[1:]):
            require(prev["hasta_m"] == curr["desde_m"], f"Solape o hueco en eje {axis.id}")
            pairs.append((prev, curr))
    for prev, curr in pairs:
        require(prev["fin"] == curr["inicio"] and prev["perfil"][-1][1:] == curr["perfil"][0][1:],
                f"Empalme discontinuo entre {prev['id']} y {curr['id']}")
    return len(pairs)


def preserve(rows, old):
    """Los dos campos de edición sobreviven. No reasignar una inspección a otra geometría."""
    index = {r["id"]: r for r in rows}
    require(len(index) == len(rows), "ID de tramo repetido")
    seen = set()
    for before in old:
        key = before["id"]
        require(key not in seen, f"ID previo duplicado {key}")
        seen.add(key)
        state, evidence = before["estado"], before["evidencia"]
        require(state in STATES and isinstance(evidence, dict), f"Estado o evidencia inválidos en {key}")
        require(state != "verificado" or evidence, f"Falta la evidencia para verificar {key}")
        current = index.get(key)
        if current is None or any(current[k] != before[k] for k in ("eje", "perfil", "via")):
            require(state == "pendiente" and not evidence, f"Reubica la evidencia de {key} antes de regenerar")
            continue
        current["estado"], current["evidencia"] = state, evidence


def create(old):
    source, axes, perimeters, junctions = read_network()
    grid = Cotas()
    prefix, centres, rows = {}, {1: None}, []
    for key, road, k, p, q in FIRST:
        axis = axes[road]
        require(axis.points[0] == p and axis.points[k] == q, f"Revisar trazado de {key}")
        prefix[road] = axis.dist[k]
        rows.append(axis.record(key, 1, 0., prefix[road], junctions, grid))
    for road, axis in sorted(axes.items()):
        for i, (a, b) in enumerate(axis.split(junctions, prefix.get(road, 0.)), 1):
            zone, centre = sector(*axis.at((a + b) / 2)[0])
            centres[zone] = centre
            key = f"{zone}-{road:04}-{i:02}"
            rows.append(axis.record(key, zone, a, b, junctions, grid))
    merges = check_continuity(rows, axes, junctions)
    preserve(rows, old)
    rows.sort(key=lambda t: (t["sector"], t["id"]))
    zones = defaultdict(list)
    for row in rows:
        zones[row["sector"]].append(row)
    sectors = [{"sector": z, "centro_xz": centres[z], "tramos": len(batch),
                "longitud_m": round(math.fsum(r["longitud_m"] for r in batch), 2),
                "referencias": list(dict.fromkeys(r["via"] for r in batch if r["via"]))[:3]}
               for z, batch in zones.items()]
    return {
        "formato": 1,
        "fuentes": {
            "ejes": {"archivo": SOURCE.name, "credito": source["attribution"], "origen": source["source"],
                     "licencia": source["license"], "sha256": sha256(SOURCE.read_bytes()).hexdigest()},
            "mdt": {"archivo": RESOURCE.name, "credito": "Sistema Cartográfico Nacional, PNOA-LiDAR MDT05",
                    "origen": "https://servicios.idee.es/wcs-inspire/mdt",
                    "licencia": "https://creativecommons.org/licenses/by/4.0/",
                    "sha256": sha256(RESOURCE.read_bytes()).hexdigest()},
        },
        "resumen": {
            "ejes": len(axes), "perimetros_excluidos": sorted(perimeters),
            "sectores": len(sectors), "tramos": len(rows), "empalmes_comprobados": merges,
            "nudos_compartidos": len(junctions),
            "longitud_m": round(math.fsum(a.dist[-1] for a in axes.values()), 2),
            "mdt": dict(Counter(r["mdt"] for r in rows)),
            "estados": {s: sum(r["estado"] == s for r in rows) for s in STATES},
        },
        "perfil": ["distancia_m", "x_este_m", "z_sur_m", "cota_m"],
        "cruces": ["distancia_m", "otros_ejes"],
        "sectores": sectors, "tramos": rows,
    }


def encode(data):
    # Una línea por ficha deja los diffs de inspección acotados al tramo modificado.
    def dump(item):
        return json.dumps(item, ensure_ascii=False, separators=(",", ":"), allow_nan=False)
    items = []
    for key, value in data.items():
        if key in ("tramos", "sectores"):
            body = "[\n    " + ",\n    ".join(map(dump, value)) + "\n  ]"
        else:
            body = dump(value)
        items.append(f'  "{key}": {body}')
    return ("{\n" + ",\n".join(items) + "\n}\n").encode()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--check", action="store_true", help="Comprobar sin escribir")
    mode.add_argument("--tramo", type=str.upper, help="Mostrar una ficha completa, por ejemplo 1A")
    mode.add_argument("--sector", type=int, help="Listar tramos de un sector")
    args = parser.parse_args()
    previous = OUTPUT.read_bytes() if OUTPUT.exists() else None
    old = json.loads(previous)["tramos"] if previous is not None else []
    data = create(old)
    if args.tramo is not None or args.sector is not None:
        selected = [r for r in data["tramos"] if r["id"] == args.tramo or r["sector"] == args.sector]
        if not selected:
            parser.error("No existe el tramo o sector solicitado")
        for r in selected:
            if args.tramo:
                print(json.dumps(r, ensure_ascii=False, indent=2))
            else:
                print(r["id"], r["via"] or f'Eje {r["eje"]}', r["longitud_m"], "m", r["estado"], sep="  ")
        return
    content = encode(data)
    if args.check:
        if previous is None or previous.replace(b"\r\n", b"\n") != content:
            parser.error("Inventario desactualizado. Regenera sin --check y revisa el cambio")
    elif content != previous:
        tmp = OUTPUT.with_suffix(".json.tmp")
        tmp.write_bytes(content)
        tmp.replace(OUTPUT)
    print(json.dumps(data["resumen"], ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
