"""Verifica las fichas manuales y deriva únicamente la tabla gráfica para Unity."""
import argparse
import json
import math
from pathlib import Path
import re
import struct
from urllib.parse import urlparse
import xml.etree.ElementTree as ET
import zlib

from pois import HERE, OUTPUT as POIS, ROADS, TEMPLATES, candidates, encode, index_roads, require


ASSETS = HERE.parents[1] / "Assets" / "Trollers"
RES = ASSETS / "Resources"
CARDS = HERE / "locales.json"
SVG = HERE / "Rotulos.svg"
PNG = RES / "Rotulos.png"
OUTPUT = RES / "LocalesIbi.json"
SIZE = (2048, 1024)
FIELDS = ("frente", "tipo", "modelo", "arte", "soporte")
# Cada modelo se interpreta en el renderizador y admite un tipo de soporte.
SUPPORT = {"casal": "placa", "archivo": "galeria", "arge": "placa", "aocd": "dintel",
           "rnb": "banderola", "maseros": "vertical", "farmacia": "cruz", "guillem": "escaparate",
           "pizza": "balcon", "rico": "toldo", "cafe": "toldo", "plata": "fachada"}


def read(path):
    return json.loads(path.read_bytes())


def keyed(entries, field):
    result = {e[field]: e for e in entries}
    require(len(entries) == len(result), f"Referencia duplicada en {field}")
    return result


def viewbox(node):
    values = tuple(map(float, re.split(r"[,\s]+", node.attrib["viewBox"].strip())))
    require(len(values) == 4 and all(map(math.isfinite, values)) and min(values[2:]) > 0,
            f"viewBox inválido en {node.get('id', 'raíz')}")
    return values


def check_png(png):
    require(len(png) > 32 and png[:8] == b"\x89PNG\r\n\x1a\n" and png[12:16] == b"IHDR"
            and struct.unpack_from(">II", png, 16) == SIZE, "El PNG y el SVG deben compartir dimensiones")
    cursor, data = 8, False
    while cursor + 12 <= len(png):
        size = struct.unpack_from(">I", png, cursor)[0]
        chunk = png[cursor + 4:cursor + 8]
        end = cursor + 8 + size
        require(end + 4 <= len(png) and zlib.crc32(png[cursor + 4:end]) == struct.unpack_from(">I", png, end)[0],
                "Bloque del atlas PNG incompleto o dañado")
        if chunk == b"IDAT" and size:
            data = True
        cursor = end + 4
        if chunk == b"IEND" and cursor == len(png) and data:
            return
    raise ValueError("Atlas PNG incompleto")


def atlas(root, png):
    require(root.tag == "{http://www.w3.org/2000/svg}svg", "Se necesita un documento SVG")
    require((int(root.get("width")), int(root.get("height"))) == SIZE and viewbox(root) == (0, 0, *SIZE),
            "El atlas SVG debe medir 2048 × 1024 píxeles")
    check_png(png)
    rects = []
    for node in root.findall(root.tag):
        label = node.attrib["id"]
        x, y, w, h = (int(node.attrib[k]) for k in ("x", "y", "width", "height"))
        viewbox(node)
        require(len(node) and "transform" not in node.attrib, f"Contenido o transformación de {label}")
        require(min(x, y) >= 0 and min(w, h) > 0 and x + w <= SIZE[0] and y + h <= SIZE[1],
                f"Rectángulo fuera del atlas en {label}")
        for old in rects:
            require(x + w <= old["x"] or old["x"] + old["w"] <= x
                    or y + h <= old["y"] or old["y"] + old["h"] <= y,
                    f"Solape entre {label} y {old['id']}")
        rects.append({"id": label, "x": x, "y": y, "w": w, "h": h})
    keyed([n.attrib for n in root.iter() if n.get("id")], "id")
    return keyed(rects, "id")


def verify_front(card, fronts, index):
    code, slot = card["frente"], card["vano"]
    require(type(slot) is int and slot >= -1, f"Índice inválido de vano en {code}")
    if code == "HOTEL":
        require(card["modelo"] == "plata" and slot == -1 and code not in fronts
                and (ASSETS / "Runtime" / "HotelPlata.cs").is_file(), "El hotel tiene su propia malla")
        return
    require(code in fronts and card["modelo"] != "plata", f"Frente desconocido {code}")
    face = fronts[code]
    windows = face["entry"]
    require(not face.get("plate"), f"Texto antiguo superpuesto en {code}")
    require(slot < len(windows), f"No existe el vano de {code}")
    if slot >= 0:
        require(windows[slot]["style"] == card["estilo"], f"Cambió el hueco de {code}")
    else:
        require(not card["estilo"], f"El edificio completo {code} no indica un estilo de vano")
    width = math.hypot(face["ax"] - face["bx"], face["az"] - face["bz"])
    for hole in windows:
        require(0 < hole["width"] <= 2 * width * min(hole["x"], 1 - hole["x"]),
                f"Vano fuera del paño de {code}")
    if "entre" in card:
        a, b = card["entre"]
        require(0 <= a < b < len(windows) and slot in (a, b), f"Vanos de la placa de {code}")
    if "puerta" in card:
        require(0 <= card["puerta"] < len(windows) and card["puerta"] != slot, f"Acceso de {code}")
    require(0 <= card.get("eje", .5) <= 1, f"Soporte fuera del paño {code}")
    centre = ((face["ax"] + face["bx"]) / 2, (face["az"] + face["bz"]) / 2)
    nearby = candidates(index, *centre, set())
    require(any(c["tramo"] == card["tramo"] and c["distancia_m"] <= 15 for c in nearby),
            f"El tramo queda lejos del centro de {code}")


def generate(cards, rects):
    fronts = keyed(read(RES / "FrentesIbi.json")["frentes"] + read(RES / "FrentesAvenida.json")["frentes"], "code")
    kinds = keyed(read(TEMPLATES)["plantillas"], "tipo")
    pois = keyed(read(POIS)["pois"], "id")
    roads = keyed(read(ROADS)["tramos"], "id")
    index = index_roads(roads.values())
    keyed(cards, "frente")
    keyed(cards, "id")
    models = keyed([c for c in cards if c["modelo"] != "ficha"], "modelo")
    require(models.keys() == SUPPORT.keys(), "Revisar el catálogo de modelos y soportes")
    references, artwork, result = set(), ["ayto", "aytoEscudo"], []
    for card in cards:
        if card["tipo"] == "auto":
            ref = card["osm"]
            require(ref in pois and pois[ref]["tipo"] != "unknown", f"Sin clasificación OSM para {card['frente']}")
            card = {**card, "tipo": pois[ref]["tipo"]}
        code, kind, model, art, fixture = (card[k] for k in FIELDS)
        require(kind in kinds and card["tramo"] in roads, f"Clase o tramo de {code}")
        placement = {"vano": card["vano"], "puerta": card.get("puerta", -1), "eje": card.get("eje", .5)}
        if model == "ficha":
            # Sólo referencias explícitas. Varios locales pueden reutilizar un soporte.
            require(fixture in kinds[kind].get("soportes", []) and art and card["vano"] >= 0,
                    f"El tipo de {code} no admite ese soporte o falta su arte")
            for prop, limite in (("ancho", 15), ("alto", 6), ("vuelo", 4), ("cota", 15)):
                valor = card[prop]
                require(isinstance(valor, (float, int)) and 0 < valor <= limite, f"Medida {prop} de {code}")
                placement[prop] = valor
            require(card["cota"] > card["alto"]/2, f"Panel bajo rasante en {code}")
            if fixture in ("cruz", "banderola"):
                require(card["vuelo"] > card["ancho"]/2 + .12, f"Banderola empotrada en {code}")
            else:
                face = fronts[code]
                length = math.hypot(face["ax"]-face["bx"], face["az"]-face["bz"])
                require(card["ancho"] <= 2*length*min(placement["eje"], 1-placement["eje"]),
                        f"Soporte fuera de fachada en {code}")
            require(re.fullmatch(r"[a-fA-F0-9]{6}", card["marco"]), f"Color de {code}")
            placement["marco"] = card["marco"]
        else:
            require(fixture == SUPPORT[model], f"Soporte incoherente en {code}")
            require(art == ("" if model == "archivo" else model), f"Arte principal incorrecto en {code}")
        extras = {"arge": ["argeNoche"], "farmacia": ["botica"], "maseros": ["medallon"], "plata": ["plataH", "plataP"]}
        require(card["auxiliares"] == extras.get(model, []), f"Arte auxiliar de {code}")
        require(kind != "unknown" or not card["nombre"], f"Nombre no documentado en {code}")
        if model == "aocd":
            require(kind == "unknown" and card["inscripcion"] == "A.O.C.D-IBI", "Conservar solo las siglas de M2")
        verify_front(card, fronts, index)
        require(card["fuentes"], f"Sin referencias para {code}")
        for source in card["fuentes"]:
            url = urlparse(source["url"])
            require(url.scheme == "https" and url.hostname and source["observacion"].strip(),
                    f"Referencia sin origen ni descripción en {code}")
        ref = card["osm"]
        if ref is not None:
            require(ref in pois and ref not in references, f"POI inexistente o repetido en {code}")
            references.add(ref)
            original = pois[ref]
            require(any(c["tramo"] == card["tramo"] for c in original["candidatos"]),
                    f"El POI de {code} queda fuera de su tramo")
            for key in ("tipo", "nombre", "tramo"):
                if card[key] != original[key]:
                    require(card["correccion"].strip(), f"Falta justificar el cambio de {key} en {code}")
        if art:
            artwork.append(art)
        artwork.extend(card["auxiliares"])
        result.append({**{k: card[k] for k in FIELDS}, **placement})
    require(len(artwork) == len(set(artwork)) and set(artwork) == rects.keys(),
            f"Arte omitido, duplicado o sin uso: {set(artwork) ^ rects.keys()}")
    return {"locales": result, "rotulos": list(rects.values())}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="Validar sin modificar el recurso de Unity")
    args = parser.parse_args()
    records = read(CARDS)["locales"]
    data = generate(records, atlas(ET.parse(SVG).getroot(), PNG.read_bytes()))
    blob = encode(data)
    if args.check:
        require(OUTPUT.read_bytes().replace(b"\r\n", b"\n") == blob, "Regenera LocalesIbi.json")
        for path in (OUTPUT, PNG):
            require(re.search(r"^guid: [0-9a-f]{32}$", Path(str(path) + ".meta").read_text(), re.M),
                    f"Revisa el GUID de {path.name}")
    else:
        OUTPUT.write_bytes(blob)
    print(f'{len(records)} fichas · {sum(bool(c["osm"]) for c in records)} enlaces OSM · '
          f'{len(data["rotulos"])} rótulos · {SIZE[0]} × {SIZE[1]} px')


if __name__ == "__main__":
    main()
