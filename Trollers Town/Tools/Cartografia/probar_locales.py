"""Ensayos sin red. Todas las fichas de prueba viven únicamente en memoria."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree

import locales as loc
import pois


class Pruebas(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.cards = loc.read(loc.CARDS)["locales"]
        cls.templates = loc.read(loc.TEMPLATES)["plantillas"]
        cls.png = loc.PNG.read_bytes()
        cls.svg = ElementTree.parse(loc.SVG).getroot()
        cls.rects = loc.atlas(cls.svg, cls.png)

    def test_clasificacion(self):
        for tags, esperado in [
            ({"amenity": "fast_food", "cuisine": "kebab"}, "kebab"),
            ({"name": "Kebab"}, "unknown"),
            ({"tourism": "hotel"}, "hotel"),
            ({"amenity": "bank"}, "bank"),
            ({"amenity": "pharmacy", "healthcare": "pharmacy"}, "pharmacy"),
            ({"amenity": "pharmacy", "shop": "bakery"}, "unknown"),
        ]:
            with self.subTest(tags=tags):
                self.assertEqual(pois.classify(tags, self.templates)[0], esperado)

    def test_mismo_soporte_dos_negocios(self):
        # Reutilizar un soporte en dos vanos autorizados conserva el arte individual.
        datos = deepcopy(self.cards)
        arte = dict(self.rects)
        for i, original in enumerate(("M6", "M35")):
            c = dict(next(item for item in self.cards if item["frente"] == original))
            code = ("M4", "M22")[i]
            face = next(f for f in loc.read(loc.RES / "FrentesIbi.json")["frentes"] if f["code"] == code)
            c.update(frente=code, vano=0, estilo=face["entry"][0]["style"], id=code,
                     modelo="ficha", tipo="office", soporte="banderola", arte=code,
                     ancho=.71, alto=.61, cota=2.7, eje=.5, vuelo=.55, marco="A23C44")
            if i:
                c["tramo"] = "2-0352-04"
            datos.append(c)
            arte[code] = {"id":code, "x":i*30, "y":1000, "w":24, "h":16}
        resultado = loc.generate(datos, arte)["locales"]
        self.assertEqual([x["arte"] for x in resultado[-2:]], ["M4", "M22"])
        for campo, valor in [("vuelo", .12), ("ancho", 32), ("vano", 80), ("eje", 1.5),
                             ("soporte", "cruz"), ("fuentes", []), ("tipo", "auto")]:
            with self.subTest(campo=campo), self.assertRaises(ValueError):
                loc.generate(datos[:-1] + [{**datos[-1], campo: valor}], arte)

    def test_asignar_tipo_desde_osm(self):
        datos = deepcopy(self.cards)
        hotel = next(c for c in datos if c["frente"] == "HOTEL")
        hotel.update(tipo="auto")
        resultado = loc.generate(datos, self.rects)["locales"]
        self.assertEqual(next(c for c in resultado if c["frente"] == "HOTEL")["tipo"], "hotel")

    def test_atlas_danado(self):
        with self.assertRaises(ValueError):
            loc.check_png(self.png[:-14])
        root = deepcopy(self.svg)
        a, b = root.findall(root.tag)[:2]
        for atributo in ("x", "y"):
            b.set(atributo, a.get(atributo))
        with self.assertRaisesRegex(ValueError, "Solape"):
            loc.atlas(root, self.png)


if __name__ == "__main__":
    unittest.main()
