"""Cotas de Ibi en metros ortométricos. La consulta local usa Python sin paquetes extra.

    python3 altimetria.py --xz 84 -203
    python3 altimetria.py --lonlat -0.57597 38.62545
    python3 altimetria.py --generar
    python3 altimetria.py --generar --asc ../Generado/ibi.asc

Obra derivada del modelo digital del terreno del servicio WCS del Sistema
Cartográfico Nacional (PNOA-LiDAR, MDT de 5 m, CC BY 4.0, https://www.scne.es/).
Origen y licencia https://servicios.idee.es/wcs-inspire/mdt?SERVICE=WCS&VERSION=2.0.1&REQUEST=GetCapabilities
La cuadrícula de 5 m no resuelve bordillos ni escaleras. Sobre edificios y
estructuras puede contener interpolaciones y artefactos. El dato guardado en
centímetros expresa la unidad de almacenamiento, no la precisión del estudio.

La generación requiere NumPy y pyproj. Se remuestrean los centros de píxel del
ASCII Grid en ETRS89 / UTM 30N sobre los ejes locales de La Palla por interpolación
bilineal. Se excluye la rotación de cuadrícula de UTM al transformar cada nodo.
El binario TTZ1 se guarda en Tools/Generado/Resources para revisar antes de
instalarlo en Assets/Trollers/Resources. La generación no sustituye el recurso.
"""

import argparse
import hashlib
import math
from pathlib import Path
import struct
import urllib.request


TOOLS = Path(__file__).resolve().parents[1]
NAME = "CotasIbi.bytes"
RESOURCE = TOOLS.parent / "Assets" / "Trollers" / "Resources" / NAME
STAGE = TOOLS / "Generado" / "Resources" / NAME
HEADER = struct.Struct("<4sIIffff")  # TTZ1, nx, nz, x0, z0, paso, altitud ortométrica de La Palla.
URL = ("https://servicios.idee.es/wcs-inspire/mdt?SERVICE=WCS&VERSION=2.0.1"
       "&REQUEST=GetCoverage&COVERAGEID=Elevacion25830_5&FORMAT=application/asc"
       "&SUBSET=x(708200,712800)&SUBSET=y(4275500,4279200)")
SHA256 = "07990616a3504c5bf6f3e6e3918328da870e1500c1defeeb52109a4988a17e50"


class Cotas:
    """Malla local orientada al este (+X) y sur (+Z) de Ibi. Sin peticiones de red."""

    def __init__(self, path=RESOURCE):
        self.data = Path(path).read_bytes()
        magic, self.nx, self.nz, self.x0, self.z0, self.paso, self.base = HEADER.unpack_from(self.data)
        if (magic != b"TTZ1" or min(self.nx, self.nz) < 2 or self.paso <= 0
                or len(self.data) != HEADER.size + self.nx * self.nz * 2):
            raise ValueError("Formato o longitud incorrectos para CotasIbi.bytes")

    def xz(self, x, z):
        """Obtiene metros absolutos interpolados. Rechaza puntos sin cobertura."""
        u, v = (x - self.x0) / self.paso, (z - self.z0) / self.paso
        if not (0 <= u <= self.nx - 1 and 0 <= v <= self.nz - 1):
            raise ValueError(f"Fuera de la malla de Ibi en ({x}, {z})")
        i, j = min(int(u), self.nx - 2), min(int(v), self.nz - 2)
        dx, dz = u - i, v - j
        offset = HEADER.size + 2 * (j * self.nx + i)
        a, b = struct.unpack_from("<hh", self.data, offset)
        c, d = struct.unpack_from("<hh", self.data, offset + 2 * self.nx)
        return self.base + ((a + (b - a) * dx) * (1 - dz) + (c + (d - c) * dx) * dz) / 100

    def lonlat(self, lon, lat):
        """Coordenadas geográficas en grados decimales en el orden GeoJSON."""
        return self.xz((lon + .57597) * 87080, (38.62545 - lat) * 111010)

    def pendiente(self, puntos):
        """Pendiente media con signo, en %, a lo largo de un trazado XZ."""
        linea = list(puntos)
        recorrido = sum(math.dist(a, b) for a, b in zip(linea, linea[1:]))
        if recorrido == 0:
            raise ValueError("El trazado debe contener al menos dos puntos distintos")
        return (self.xz(*linea[-1]) - self.xz(*linea[0])) * 100 / recorrido


def generar(asc=None):
    """Descarga o lee la respuesta WCS con sus cabeceras MIME. Verifica antes de usar."""
    import numpy as np
    from pyproj import Transformer

    if asc:
        raw = Path(asc).read_bytes()
    else:
        with urllib.request.urlopen(URL, timeout=90) as respuesta:
            raw = respuesta.read()
    if hashlib.sha256(raw).hexdigest() != SHA256:
        raise ValueError("La respuesta WCS cambió. Revisa cabecera, cobertura y valores antes de actualizar la huella.")
    lines = raw[raw.index(b"ncols"):].splitlines()
    info = {key: float(value) for key, value in (row.split() for row in lines[:5])}
    cols, rows = int(info[b"ncols"]), int(info[b"nrows"])
    terrain = np.loadtxt(lines[5:5 + rows])
    if terrain.shape != (rows, cols) or not np.all((terrain > 400) & (terrain < 1800)):
        raise ValueError("Malla incompleta o valores fuera de rango")
    # El rectángulo contiene todo el polígono jugable de Runtime/Termino.cs.
    step = info[b"cellsize"]
    x0, z0 = -2650, -1000
    z, x = np.mgrid[z0:2351:step, x0:1601:step]
    project = Transformer.from_crs(4326, 25830, always_xy=True)
    east, north = project.transform(x / 87080 - .57597, 38.62545 - z / 111010)
    col = (east - info[b"xllcorner"]) / step - .5
    row = rows - (north - info[b"yllcorner"]) / step - .5
    if row.min() < 0 or col.min() < 0 or col.max() >= cols - 1 or row.max() >= rows - 1:
        raise ValueError("El WCS no cubre el rectángulo completo")
    i, j = col.astype(int), row.astype(int)
    dx, dz = col - i, row - j
    top = terrain[j, i] * (1 - dx) + terrain[j, i + 1] * dx
    bottom = terrain[j + 1, i] * (1 - dx) + terrain[j + 1, i + 1] * dx
    heights = top * (1 - dz) + bottom * dz
    base = round(float(heights[int(-z0 / step), int(-x0 / step)]), 2)
    cm = np.rint((heights - base) * 100)
    if cm.min() < -32768 or cm.max() > 32767:
        raise ValueError("Desnivel superior al formato TTZ1")
    buf = HEADER.pack(b"TTZ1", heights.shape[1], heights.shape[0], x0, z0, step, base)
    buf += cm.astype("<i2").tobytes()
    STAGE.parent.mkdir(parents=True, exist_ok=True)
    STAGE.write_bytes(buf)
    print(STAGE, hashlib.sha256(buf).hexdigest())
    return STAGE


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Consulta el MDT del centro y del resto del área jugable de Ibi.")
    parser.add_argument("--generar", action="store_true", help="Regenerar en Tools/Generado")
    parser.add_argument("--asc", type=Path, help="Respuesta WCS local para --generar, con cabecera MIME")
    donde = parser.add_mutually_exclusive_group()
    donde.add_argument("--lonlat", nargs=2, type=float, metavar=("LON", "LAT"))
    donde.add_argument("--xz", nargs=2, type=float, metavar=("X", "Z"))
    args = parser.parse_args()
    if args.asc and not args.generar:
        parser.error("--asc requiere --generar")
    grid = Cotas(generar(args.asc) if args.generar else RESOURCE)
    elev = grid.lonlat(*args.lonlat) if args.lonlat else grid.xz(*(args.xz or (0, 0)))
    print(f"{elev:.2f} m sobre el nivel del mar")
