"""Inventario del suelo y los pasos libres de la zona trabajada de Ibi."""
import argparse
import csv
import json
import math
import struct
from collections import defaultdict
from pathlib import Path

from verificar_frentes import ASSETS, terreno

RAIZ = ASSETS.parents[2]


def obstaculos():
    # Mismo formato de centímetros que usa el servidor. Un punto de la malla
    # puede pertenecer a una mediana, una plaza o una calle peatonal.
    indice = defaultdict(list)
    datos = (RAIZ / "server/paredes.bin").read_bytes()
    for x, z, u, v, _, _ in struct.iter_unpack("<6i", datos):
        if (x, z) == (u, v):
            continue
        if max(x, u) < -80000 or min(x, u) > 80000 or max(z, v) < -80000 or min(z, v) > 60000:
            continue
        for i in range((min(x, u)-100)//400, (max(x, u)+100)//400+1):
            for j in range((min(z, v)-100)//400, (max(z, v)+100)//400+1):
                indice[i, j].append((complex(x, z)/100, complex(u-x, v-z)/100))
    return indice


# Ejes del pavimento dibujado en Ravalet, SantJosep, SenderosIbi,
# PavimentoCentro y paso de peatones de AvenidaIbi. Contraste independiente
# del eje del callejero, que a veces coincide con una fachada o una terraza.
RECORRIDOS = {
    "La Palla · paso de servicio": [(-5.4,-23),(-9.2,0),(-11.8,16.9)],
    "Mossèn Guillem": [(-11.8,16.9),(-16.1,16.94),(-31.76,14.7),(-48.82,12.35),(-52,12.4)],
    "Constitució": [(82.49,2),(40.33,168)],
    "Constitució · acera oeste": [(78.69,2),(36.53,168)],
    "Constitució · acera este": [(86.29,2),(44.13,168)],
    "Iglesia y Les Eres": [(85,-192.3),(90,-191),(106,-186.62),(143,-176.5)],
    "Sant Miquel": [(-669.375,-92.57),(-679.999,-88.5),(-686.05,-89.82)],
    "Ravalet": [(100,-12.9),(118,-30.8),(128,-40.45),(139,-51.7)],
    "Terrazas": [(222,-157.5),(240,-152.5)],
    "Juan Carlos I": [(48.84,334.22),(60.16,349.78)],
    "Les Eres 11": [(148,-176.4),(177,-168.7)],
    "Major": [(14.66,-193),(14.16,-185.22),(13.14,-172.18)],
    "Carme": [(321,-47),(324.11,-63),(326.78,-77),(326.86,-83.3),(334,-122)],
    "Ravalet alto": [(200,-116.7),(207.1,-128),(215.3,-152.8)],
}


def distancia(p, indice):
    minimo = 1.
    for q, v in indice[math.floor(p.real/4), math.floor(p.imag/4)]:
        minimo = min(minimo, abs(p-q-v*min(1, max(0, ((p-q)/v).real))))
    return minimo


def comprobar_pasos(indice):
    for nombre, filas in RECORRIDOS.items():
        minimo = 1.
        for inicio, fin in zip(filas, filas[1:]):
            a, b = complex(*inicio), complex(*fin)
            n = math.ceil(abs(b-a)/.1)
            for i in range(n+1):
                minimo = min(minimo, distancia(a+(b-a)*i/n, indice))
        print(nombre, "≥ 100 cm" if minimo == 1 else f"{100*minimo:.1f} cm")
        if minimo < .45:
            raise ValueError(f"Revisar el paso bloqueado en {nombre}")


def medir(tramo, altura, indice, salida, unity):
    puntos = [complex(*fila[1:3]) for fila in tramo["perfil"]]
    salto, cierre = (0, puntos[0]), (1, puntos[0])
    muestras = 0
    sin_cota = []
    for a, b in zip(puntos, puntos[1:]):
        if a == b:
            continue
        eje = (b-a)/abs(b-a)
        n = math.ceil(abs(b-a)/.5)
        for i in range(n):
            p = a+(b-a)*((i+.5)/n)
            muestras += 1
            if salida is not None or unity is not None:
                linea = f"{tramo['id']} {p.real} {p.imag} {eje.real} {eje.imag}"
                if salida is not None:
                    salida.append(linea)
                if unity is not None:
                    error, huecos = unity.pop(linea)
                    if error/1000 > salto[0]:
                        salto = error/1000, p
                    if huecos:
                        sin_cota.append(p)
            d = distancia(p, indice)
            if d < cierre[0]:
                cierre = d, p
            if unity is not None:
                continue
            # Desviación del punto medio frente a una regla de un metro.
            # Una rampa plana, aunque sea empinada, no genera una alerta.
            for lateral in (-1, 0, 1):
                q = p+eje*1j*lateral
                try:
                    y = altura(q.real, q.imag)
                    for d in (eje*.5, eje*.5j):
                        error = abs(y-(altura((q+d).real, (q+d).imag)+altura((q-d).real, (q-d).imag))*.5)
                        if error > salto[0]:
                            salto = error, q
                except ValueError as exc:
                    if not str(exc).startswith("No hay terreno horneado"):
                        raise
                    sin_cota.append(q)
    prioridad = 1 if salto[0] >= .06 or cierre[0] < .45 else 2 if salto[0] >= .025 or cierre[0] < .9 else 3
    if sin_cota:
        prioridad = 1
    return dict(id=tramo["id"], via=tramo["via"], prioridad=prioridad, muestras=muestras,
                sin_cota=len(sin_cota), hueco=str(round(sin_cota[0].real, 2))+" "+str(round(sin_cota[0].imag, 2)) if sin_cota else "",
                desviacion_mm=round(salto[0]*1000), x=round(salto[1].real, 2), z=round(salto[1].imag, 2),
                libre_cm=round(cierre[0]*100), x_paso=round(cierre[1].real, 2), z_paso=round(cierre[1].imag, 2))


def generar_nodos(tramos):
    # La retícula de 4 m es la misma que usa CotaCasco. Conservar el MDT
    # de la iglesia y de los cerros, con una celda de margen en el enlace.
    from verificar_frentes import terreno_origen
    original = terreno_origen()
    nodos = {}
    for t in tramos:
        for _, x, z, *_ in t["perfil"]:
            i, j = math.floor(x/4)*4, math.floor((z+203)/4)*4-203
            for u in range(i-12, i+17, 4):
                for v in range(j-12, j+17, 4):
                    if (u, v) in nodos or math.hypot(u-x, v-z) > 12:
                        continue
                    if max(2-u, u-110, -223-v, v+164) < 44:
                        continue
                    # Solapar dos celdas del firme bajo la transición de los cerros.
                    if math.hypot(u+640, v+152) < 100 or math.hypot(u-232, v+430) < 60:
                        continue
                    # Filtro simétrico. Una pendiente constante se conserva.
                    y = original(u, v)
                    media = sum(original(u+dx, v+dz)*(2 if not dx else 1)*(2 if not dz else 1)
                                for dx in (-2, 0, 2) for dz in (-2, 0, 2))/16
                    nodos[u, v] = round(max(y-.12, min(y+.12, media)), 4)
    recurso = ASSETS/"Resources/RasantesIbi.bytes"
    recurso.write_bytes(b"".join(struct.pack("<hhf", x, z, y) for (x, z), y in sorted(nodos.items())))
    print(len(nodos), "nodos de rasante")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--csv", type=Path)
    parser.add_argument("--puntos", type=Path, help="Entrada de RoomBake.AuditarSuelo")
    parser.add_argument("--unity", type=Path, help="Mediciones de RoomBake.AuditarSuelo")
    parser.add_argument("--generar", action="store_true")
    parser.add_argument("--pasos", action="store_true", help="Contrastar los pasos del trazado jugable")
    args = parser.parse_args()
    with (RAIZ/"docs/ibi_progress.json").open(encoding="utf-8") as f:
        tramos = json.load(f)["tramos"]
    tramos = [t for t in tramos if t["estado"] != "pendiente"]
    if args.generar:
        generar_nodos(tramos)
    puntos = [] if args.puntos else None
    unity = None
    if args.unity:
        unity = {}
        for linea in args.unity.read_text(encoding="utf-8-sig").splitlines():
            clave, mm, huecos = linea.rsplit(" ", 2)
            if clave in unity:
                raise ValueError(f"Sección repetida de Unity {clave}")
            unity[clave] = int(mm), int(huecos)
    altura, indice = terreno() if unity is None else None, obstaculos()
    if args.pasos:
        comprobar_pasos(indice)
    filas = [medir(t, altura, indice, puntos, unity) for t in tramos]
    if unity:
        raise ValueError("Sobran mediciones de Unity. Repetir con los ejes actuales.")
    if puntos is not None:
        args.puntos.write_text("\n".join(puntos)+"\n", encoding="utf-8")
    filas.sort(key=lambda t: (t["prioridad"], -t["desviacion_mm"], t["id"]))
    if args.csv:
        with args.csv.open("w", encoding="utf-8", newline="") as f:
            writer = csv.DictWriter(f, fieldnames=filas[0].keys(), lineterminator="\n")
            writer.writeheader()
            writer.writerows(filas)
    print(len(filas), "tramos", sum(t["muestras"] for t in filas), "secciones")
    for p in (1, 2, 3):
        print(f"P{p}", sum(t["prioridad"] == p for t in filas))


if __name__ == "__main__":
    main()
