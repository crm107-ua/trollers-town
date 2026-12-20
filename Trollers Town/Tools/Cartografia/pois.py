"""Cruce local de los puntos de interés de Ibi con los perfiles del callejero."""
import argparse
from collections import Counter, defaultdict
from datetime import date
from hashlib import sha256
import json
import math
from pathlib import Path
import unicodedata


HERE = Path(__file__).resolve().parent
DOCS = HERE.parents[2] / "docs"
SOURCE = HERE / "osm_pois.json"
TEMPLATES = HERE / "shop_templates.json"
ROADS = DOCS / "ibi_progress.json"
OUTPUT = DOCS / "ibi_pois.json"
RADIUS, CELL = 35, 40
TYPES = set("shop amenity tourism cuisine craft healthcare office leisure historic club public_transport".split())
TAGS = TYPES | set(("name name:ca name:es brand addr:street addr:housenumber addr:postcode "
                    "building building:levels religion denomination place natural highway area information "
                    "crossing crossing:markings height diameter_crown circumference wheelchair").split())


def require(test, message):
    if not test:
        raise ValueError(message)


def dump(value):
    return json.dumps(value, ensure_ascii=False, allow_nan=False, separators=(",", ":"))


def encode(data):
    lines = []
    for key, value in data.items():
        if isinstance(value, list):
            body = "[\n    " + ",\n    ".join(map(dump, value)) + "\n  ]"
        elif key == "por_tramo":
            body = "{\n    " + ",\n    ".join(f"{dump(k)}:{dump(v)}" for k, v in value.items()) + "\n  }"
        else:
            body = dump(value)
        lines.append(f'  "{key}": {body}')
    return ("{\n" + ",\n".join(lines) + "\n}\n").encode()


def normal(name):
    value = unicodedata.normalize("NFKD", name.casefold())
    return " ".join("".join(c for c in value if not unicodedata.combining(c)).split())


def relevant(tags):
    return (not TYPES.isdisjoint(tags) or tags.get("place") == "square"
            or tags.get("highway") == "crossing"
            or (tags.get("name") and tags.get("highway") == "pedestrian" and tags.get("area") == "yes") or
            (tags.get("name") and ("building" in tags or tags.get("natural") == "tree")))


def reduce_source(path, acquired):
    """Importa una descarga de la API map de OSM sin transferir cuentas ni contactos."""
    raw = path.read_bytes()
    source = json.loads(raw)
    bounds, elements = source["bounds"], source["elements"]
    box = [bounds[k] for k in ("minlon", "minlat", "maxlon", "maxlat")]
    nodes = {e["id"]: (e["lon"], e["lat"]) for e in elements if e["type"] == "node"}
    ways = {e["id"]: e["nodes"] for e in elements if e["type"] == "way"}
    entries, streets = [], []
    for e in elements:
        tags = {k: v for k, v in sorted(e.get("tags", {}).items()) if k in TAGS}
        key = f'{e["type"]}/{e["id"]}'
        if "name" in tags and "highway" in tags:
            streets.append((key, tags))
        if not relevant(tags):
            continue
        if e["type"] == "node":
            points = [nodes[e["id"]]]
        elif e["type"] == "way":
            points = [nodes[i] for i in ways[e["id"]]]
        else:
            refs = [m["ref"] for m in e["members"] if m["role"] == "outer" and m["type"] == "way"]
            require(refs and all(r in ways for r in refs), f"Geometría incompleta en {key}")
            points = [nodes[i] for r in refs for i in ways[r]]
        xs, ys = zip(*points)
        rectangle = [min(xs), min(ys), max(xs), max(ys)]
        x, y = (min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2
        if box[0] <= x <= box[2] and box[1] <= y <= box[3]:
            entries.append({"id": key, "version": e["version"], "modificado": e["timestamp"],
                            "bbox": rectangle, "tags": tags})
    addresses = {normal(p["tags"]["addr:street"]) for p in entries if "addr:street" in p["tags"]}
    aliases = {}
    for key, tags in sorted(streets):
        for k in ("name:es", "name:ca"):
            if k in tags and normal(tags[k]) in addresses and tags["name"] != tags[k]:
                aliases.setdefault((tags[k], tags["name"]), key)
    return {
        "procedencia": {"fecha_descarga": date.fromisoformat(acquired).isoformat(),
                        "url": "https://api.openstreetmap.org/api/0.6/map.json?bbox=" + ",".join(map(str, box)),
                        "sha256_descarga": sha256(raw).hexdigest(),
                        "credito": "© OpenStreetMap contributors",
                        "atribucion": "https://www.openstreetmap.org/copyright",
                        "licencia": "https://opendatacommons.org/licenses/odbl/1-0/"},
        "alias": [{"direccion": a, "via": b, "ref": key} for (a, b), key in sorted(aliases.items())],
        "elementos": sorted(entries, key=lambda e: e["id"]),
    }


def classify(tags, templates):
    # Una regla con más campos aporta más información (p. ej. cuisine=kebab).
    # Las reglas del mismo nivel con destinos distintos requieren inspección.
    options = defaultdict(set)
    for item in templates:
        for rule in item["reglas"]:
            if all(value == tags.get(k) for k, value in rule.items()):
                options[len(rule)].add(item["tipo"])
    types = sorted(options[max(options, default=0)])
    return (types[0] if len(types) == 1 else "unknown"), types


def grid(x, z):
    return math.floor(x / CELL), math.floor(z / CELL)


def index_roads(rows):
    index = defaultdict(list)
    for row in rows:
        profile = row["perfil"]
        for a, b in zip(profile, profile[1:]):
            i, j = grid(a[1], a[2])
            u, v = grid(b[1], b[2])
            for px in range(min(i, u), max(i, u) + 1):
                for pz in range(min(j, v), max(j, v) + 1):
                    index[px, pz].append((row, a, b))
    return index


def candidates(index, x, z, names):
    """Proyección ortogonal sobre cada arista. La orientación Z apunta hacia el sur."""
    hits = {}
    i, j = grid(x - RADIUS, z - RADIUS)
    u, v = grid(x + RADIUS, z + RADIUS)
    for px in range(i, u + 1):
        for pz in range(j, v + 1):
            for row, a, b in index.get((px, pz), []):
                key = row["id"]
                dx, dz = b[1] - a[1], b[2] - a[2]
                rx, rz = x - a[1], z - a[2]
                t = max(0, min(1, (rx * dx + rz * dz) / (dx * dx + dz * dz)))
                d = math.hypot(rx - t * dx, rz - t * dz)
                if d > RADIUS or (key in hits and d >= hits[key][0]):
                    continue
                pk = a[0] + t * (b[0] - a[0])
                side = None
                if .01 < pk < row["longitud_m"] - .01 and d >= .4:
                    side = "izquierda" if dx * rz - dz * rx < 0 else "derecha"
                hits[key] = (d, {"tramo": key, "via": row["via"], "distancia_m": round(d, 2),
                                 "pk_m": round(pk, 2), "lado": side,
                                 "direccion_compatible": normal(row["via"]) in names})
    return [h[1] for h in sorted(hits.values(), key=lambda h: (h[0], h[1]["tramo"]))]


def choose(near, address, point):
    if not near:
        return None, "fuera_de_radio"
    if address:
        matching = [r for r in near if r["direccion_compatible"]]
        if not matching:
            return None, "direccion_sin_coincidencia"
        if len(matching) > 1 and matching[1]["distancia_m"] - matching[0]["distancia_m"] < 1:
            return None, "direccion_ambigua"
        return matching[0], "direccion_y_proximidad"
    if not point:
        return None, "centro_sin_acceso"
    if near[0]["distancia_m"] > 15:
        return None, "distante"
    if len(near) > 1 and near[1]["distancia_m"] - near[0]["distancia_m"] < 3:
        return None, "proximidad_ambigua"
    return near[0], "proximidad"


def generate(source):
    patterns = json.loads(TEMPLATES.read_bytes())
    layouts = patterns["plantillas"]
    kinds = {t["tipo"] for t in layouts}
    require(len(kinds) == len(layouts) and "unknown" in kinds, "Tipos repetidos o sin unknown")
    for item in layouts:
        require(item["reglas"] or item["tipo"] == "unknown", f'Faltan reglas para {item["tipo"]}')
        for rule in item["reglas"]:
            require(rule and rule.keys() <= TAGS and "name" not in rule, f"Regla sin etiqueta válida {rule}")
    roads = json.loads(ROADS.read_bytes())["tramos"]
    index = index_roads(roads)
    links = {r["id"]: [] for r in roads}
    require(len(links) == len(roads), "Tramo duplicado")
    alternate = defaultdict(set)
    for pair in source["alias"]:
        alternate[normal(pair["direccion"])].add(normal(pair["via"]))
    pois, seen = [], set()
    for entry in source["elementos"]:
        key, tags = entry["id"], entry["tags"]
        require(key not in seen and tags.keys() <= TAGS and relevant(tags), f"Revisa el elemento {key}")
        seen.add(key)
        left, low, right, high = entry["bbox"]
        lon, lat = round((left + right) * .5, 8), round((low + high) * .5, 8)
        x, z = round((lon + .57597) * 87080, 2), round((38.62545 - lat) * 111010, 2)
        point = key.startswith("node/")
        kind, options = classify(tags, layouts)
        street = normal(tags.get("addr:street", ""))
        names = {street} | alternate[street] if street else set()
        near = candidates(index, x, z, names)
        pick, method = choose(near, street, point)
        if pick:
            links[pick["tramo"]].append(key)
        pois.append({"id": key, "tipo": kind, "nombre": tags.get("name", ""),
                     "lon": lon, "lat": lat, "x": x, "z": z, "posicion": "nodo" if point else "centro_bbox",
                     "tramo": pick and pick["tramo"], "distancia_m": pick and pick["distancia_m"],
                     "pk_m": pick and pick["pk_m"], "lado": pick and pick["lado"], "metodo": method,
                     "clases_posibles": options, "modificado": entry["modificado"], "tags": tags,
                     "candidatos": near})
    return {
        "formato": 1, "procedencia": source["procedencia"], "radio_m": RADIUS,
        "sha256_fuente": sha256(encode(source)).hexdigest(),
        "sha256_plantillas": sha256(dump(patterns).encode()).hexdigest(),
        "criterio": "Propuestas de revisión por etiquetas y distancia al eje, sin asignar portales ni rótulos.",

        "resumen": {"tramos": len(links), "tramos_con_propuesta": sum(bool(v) for v in links.values()),
                    "poi": len(pois), "con_nombre": sum(bool(r["nombre"]) for r in pois),
                    "con_propuesta": sum(bool(r["tramo"]) for r in pois),
                    "por_tipo": dict(sorted(Counter(r["tipo"] for r in pois).items())),
                    "por_metodo": dict(sorted(Counter(r["metodo"] for r in pois).items()))},
        "pois": pois, "por_tramo": links,
    }


def save(path, blob):
    scratch = path.with_suffix(".json.tmp")
    scratch.write_bytes(blob)
    scratch.replace(path)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--check", action="store_true", help="Validar sin escribir ni contactar a OSM")
    mode.add_argument("--extraer", type=Path, help="Fichero map.json de OpenStreetMap para renovar la fuente")
    mode.add_argument("--tramo", type=str.upper, help="Propuestas y candidatos a 35 m del tramo")
    mode.add_argument("--tipo", help="Mostrar fichas de un tipo de plantilla")
    parser.add_argument("--fecha", help="Fecha de descarga para --extraer (AAAA-MM-DD)")
    args = parser.parse_args()
    if bool(args.extraer) != bool(args.fecha):
        parser.error("--extraer y --fecha deben usarse juntos")
    source = reduce_source(args.extraer, args.fecha) if args.extraer else json.loads(SOURCE.read_bytes())
    data = generate(source)
    if args.tramo is not None or args.tipo is not None:
        if args.tramo is not None and args.tramo not in data["por_tramo"]:
            parser.error("Tramo inexistente")
        for p in data["pois"]:
            match = next((h for h in p["candidatos"] if h["tramo"] == args.tramo), None)
            if match or args.tipo == p["tipo"]:
                print(p["id"], p["nombre"] or "—", p["tipo"], p["tramo"] or "—", p["metodo"],
                      f'a {match["distancia_m"]} m de {args.tramo}' if match else "", sep="  ")
        return
    blob = encode(data)
    if args.check:
        require(OUTPUT.read_bytes().replace(b"\r\n", b"\n") == blob, "Regenera ibi_pois.json")
    else:
        if args.extraer:
            save(SOURCE, encode(source))
        save(OUTPUT, blob)
    print(json.dumps(data["resumen"], indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()
