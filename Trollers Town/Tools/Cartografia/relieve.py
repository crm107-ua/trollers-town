"""Genera el relieve del horizonte de Ibi a partir de Copernicus GLO-30.

Uso desde Tools/Cartografia
    python3 relieve.py
    python3 relieve.py --dem dem.tif --salida ../Generado/Resources/RelieveIbi.bytes

Se usaron Python 3.14, NumPy 2.5.5, Pillow 13.0.0 y SciPy 1.18.1.
La entrada predeterminada es la tesela N38 W001 en dem.tif, junto al script.
Tools/LEEME.md contiene el enlace a la tesela y CREDITOS.txt la atribución.

La salida predeterminada se guarda en Tools/Generado/Resources/RelieveIbi.bytes.
Son 289 × 289 muestras ordenadas por Z y luego X. Cada muestra incluye una
altura con signo en octavos de metro (int16 en orden little-endian), dos
componentes de la normal y una medida de convexidad (tres uint8 centrados
en 128). El origen y las distancias corresponden a Runtime/Sierra.cs.
El recurso generado no necesita un nuevo .meta para sustituir los bytes del
recurso existente en Assets/Trollers/Resources.
"""

import argparse
from pathlib import Path

import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter, map_coordinates


HERE = Path(__file__).resolve().parent
OUTPUT = HERE.parent / "Generado" / "Resources" / "RelieveIbi.bytes"
SAMPLE = np.dtype([("h", "<i2"), ("nx", "u1"), ("nz", "u1"), ("convex", "u1")])


def sample(image, x, z):
    """Proyecta los metros locales de La Palla en el recorte de la tesela."""
    row = (39 - 38.62545 + z / 111010) * 3600 - 680
    col = (1 - .57597 + x / 87080) * 3600 - 670
    return map_coordinates(image, [row, col], order=1, mode="nearest")


def relief(path):
    with Image.open(path) as tile:
        raw = np.asarray(tile, dtype="f4")[680:2020, 670:2390]
    # En el casco se conservan los intervalos más pequeños. Los extremos de
    # cada franja son también los primeros vértices de la siguiente.
    half = np.r_[np.arange(0, 3601, 50), np.arange(3700, 7201, 100),
                 np.arange(7500, 18001, 300)]
    axis = np.r_[-half[:0:-1], half]
    x, z = np.meshgrid(axis, axis)

    # La ciudad usa el suavizado de generate.py. Fuera de su perímetro
    # se recupera la silueta más detallada sin desplazar el origen vertical.
    city = gaussian_filter(raw, sigma=1.48)
    h0 = sample(city, x, z)
    h0 -= h0[144, 144]
    ridge = gaussian_filter(raw, .51)
    edge = np.maximum.reduce([-3720 - x, -1920 - z, x - 2160, z - 3000])
    w = np.clip((edge + 18) / 228, 0, 1)
    h = h0 + (sample(ridge, x, z) - sample(city, x, z)) * w * w * (3 - 2 * w)
    h -= np.clip((55 - edge) / 120, 0, 1) * 3.9

    # Diferencias centradas y exposición de crestas respecto a su entorno.
    basin = sample(ridge - gaussian_filter(ridge, 6.1), x, z)
    nx = sample(ridge, x - 31, z) - sample(ridge, x + 31, z)
    nz = sample(ridge, x, z - 31) - sample(ridge, x, z + 31)
    norm = np.sqrt(nx**2 + nz**2 + 62**2)
    data = np.zeros(x.shape, dtype=SAMPLE)
    data["h"] = np.round(h * 8)
    for field, value in [("nx", nx / norm), ("nz", nz / norm),
                         ("convex", np.tanh(basin / 22))]:
        data[field] = np.clip(np.round(value * 127 + 128), 1, 255)
    return data


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--dem", type=Path, default=HERE / "dem.tif")
    parser.add_argument("--salida", type=Path, default=OUTPUT)
    args = parser.parse_args()
    data = relief(args.dem)
    args.salida.parent.mkdir(parents=True, exist_ok=True)
    args.salida.write_bytes(data.tobytes())
    print(f"{args.salida} · {data.size} muestras · {data.nbytes} bytes")


if __name__ == "__main__":
    main()
