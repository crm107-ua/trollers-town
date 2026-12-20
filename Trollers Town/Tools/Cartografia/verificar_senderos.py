"""Control estático de los accesos a Santa Lucía y Sant Miquel.

Ejecutar «python3 -B verificar_senderos.py» desde Tools/Cartografia. Python 3.9+.
Lee los ejes C#, el terreno de Unity, el MDT y las dos plantas que limitan el
acceso. La verificación del controlador y de obstáculos dinámicos se hace en juego.
"""
import math
import re
import struct

from altimetria import Cotas
from verificar_frentes import ASSETS, terreno


def leer_ejes(codigo):
    for nombre in ("SubidaLucia", "PistaLucia", "SubidaMiquel"):
        bloque = codigo.split(nombre+"={", 1)[1].split("};", 1)[0]
        xy = re.findall(r"new Vector2\(([-0-9.]+)f,([-0-9.]+)f\)", bloque)
        puntos = [(float(x), float(z)) for x, z in xy]
        semiancho = float(re.search(rf"Tramar\({nombre},([0-9.]+)f\)", codigo)[1])
        yield nombre, puntos, semiancho


def plantas():
    """Lee los perímetros 1760 y 3884 con el orden original de GeoIbi.ReadMap."""
    pendientes = {1760, 3884}
    with (ASSETS / "Editor" / "IbiCartografia.bytes").open("rb") as f:
        def cantidad():
            return struct.unpack("<i", f.read(4))[0]
        for _ in range(cantidad()):
            f.seek(1, 1)
            f.seek(cantidad()*12, 1)
            f.seek(cantidad()*4, 1)
        for k in range(cantidad()):
            _, _, n, aristas = struct.unpack("<ifii", f.read(16))
            f.seek(4*aristas, 1)
            total = cantidad()
            if k in pendientes:
                puntos = struct.iter_unpack("<fff", f.read(12*total))
                yield k, [(x, z) for x, _, z in puntos][:n]
                pendientes.remove(k)
                if not pendientes:
                    return
            else:
                f.seek(12*total, 1)
            f.seek(cantidad()*4, 1)
    raise ValueError(f"Faltan parcelas {pendientes}")


def distancia(p, q, r):
    """Distancia en planta al segmento QR."""
    x, z = r[0]-q[0], r[1]-q[1]
    t = min(1., max(0., ((p[0]-q[0])*x+(p[1]-q[1])*z)/(x*x+z*z)))
    return math.hypot(p[0]-q[0]-x*t, p[1]-q[1]-z*t)


def bordes(puntos, semi):
    def rumbo(a, b):
        d = math.dist(a, b)
        if d < .1:
            raise ValueError(f"Vértices coincidentes en {a}")
        return (b[0]-a[0])/d, (b[1]-a[1])/d
    direcciones = [rumbo(a, b) for a, b in zip(puntos, puntos[1:])]
    for lado in (-1, 1):
        salida = []
        for i, (x, z) in enumerate(puntos):
            a, b = direcciones[max(i-1, 0)], direcciones[min(i, len(direcciones)-1)]
            ancho = semi*lado/(1 + a[0]*b[0] + a[1]*b[1])
            salida.append((x-(a[1]+b[1])*ancho, z+(a[0]+b[0])*ancho))
            if i:
                dx, dz = salida[i][0]-salida[i-1][0], salida[i][1]-salida[i-1][1]
                if dx*a[0]+dz*a[1] < .02:
                    raise ValueError(f"Unión degenerada en el giro {i}")
        yield salida


def muestras(linea):
    yield linea[0]
    for (x, z), (u, v) in zip(linea, linea[1:]):
        n = math.ceil(math.hypot(u-x, v-z)/.1)
        for i in range(1, n+1):
            yield x+(u-x)*i/n, z+(v-z)*i/n


def comprobar(nombre, puntos, ancho, edificios, suelo, mdt, limite):
    largo = sum(math.dist(a, b) for a, b in zip(puntos, puntos[1:]))
    numero = 1760 if nombre=="SubidaMiquel" else 3884
    casa = edificios[numero]
    perimetro = tuple(zip(casa, casa[1:]+casa[:1]))
    def hueco(p):
        return min(distancia(p, a, b) for a, b in perimetro)

    menor = min(hueco(p) for lado in bordes(puntos, ancho) for p in muestras(lado))
    maximo = 0.
    libre = math.inf
    h = .002
    # Diferencias centrales dentro de cada cara. En el anillo exterior
    # del relieve se usa la aproximación de verificar_frentes.terreno.
    for x, z in muestras(puntos):
        dx = (suelo(x+h, z)-suelo(x-h, z))/(2*h)
        dz = (suelo(x, z+h)-suelo(x, z-h))/(2*h)
        maximo = max(maximo, math.degrees(math.atan(math.hypot(dx, dz))))
        libre = min(libre, hueco((x, z)))
    a, b = puntos[0], puntos[-1]
    print(f"{nombre} · {len(puntos)} vértices · {largo:.3f} m · IGN {mdt.xz(*a):.2f} → {mdt.xz(*b):.2f} m")
    print(f"  Juego {suelo(*a):.3f} → {suelo(*b):.3f} m · cara máxima {maximo:.2f}° · "
          f"parcela {numero} a {libre:.3f} m del eje y {menor:.3f} m del borde")
    if maximo >= limite or menor < .04 or libre < .34:
        raise ValueError(f"Pendiente o distancia insuficiente en {nombre}")


def main():
    runtime = ASSETS / "Runtime"
    codigo = (runtime / "SenderosIbi.cs").read_text(encoding="utf-8")
    controlador = (runtime / "Friday.cs").read_text(encoding="utf-8")
    limite = float(re.search(r"motor\.slopeLimit\s*=\s*([0-9.]+)", controlador)[1])
    capa = float(re.search(r"Solera=([.0-9]+)f", codigo)[1])
    relieve = float(re.search(r"SubidaMax=([.0-9]+)f", codigo)[1])
    if not 0 < capa < capa+relieve <= .10:
        raise ValueError("Revisar altura visual de los escalones")
    rutas = list(leer_ejes(codigo))
    if rutas[1][1][-1] != rutas[0][1][15]:
        raise ValueError("La pista de Santa Lucía no empalma con la escalinata")
    edificios = dict(plantas())
    suelo, mdt = terreno(), Cotas()
    for nombre, puntos, ancho in rutas:
        comprobar(nombre, puntos, ancho, edificios, suelo, mdt, limite)
    print(f"Escalones · suplemento máximo {(capa+relieve)*1000:.0f} mm · límite del controlador {limite:.0f}°")


if __name__ == "__main__":
    main()
