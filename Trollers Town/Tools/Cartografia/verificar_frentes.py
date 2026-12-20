"""Verifica los frentes del sector 1 sobre la malla horneada, sin abrir Unity.

Ejecutar «python3 verificar_frentes.py» desde Tools/Cartografia. Requiere
Python 3.9 o posterior. El lector aplica el formato de malla de este proyecto
(Unity 6000.7.1f1, una submalla de 32 bytes por vértice). Si cambia el horneado
hay que cotejar también IbiFacades.Collect y la lectura de IbiGrade.Correct.
La prueba simula los selectores y las cotas sobre los datos distribuidos. No
ejecuta Unity ni constituye una comparación fotográfica con la calle real.
"""
from functools import lru_cache
import json
import math
import mmap
from pathlib import Path
import re
import struct

from altimetria import Cotas

ASSETS = Path(__file__).resolve().parents[2] / "Assets" / "Trollers"
REGISTRO = ASSETS / "Resources" / "FrentesIbi.json"
MALLA = ASSETS / "IbiUrbano.asset"
RUNTIME = ASSETS / "Runtime" / "FrentesIbi.cs"


def parametros(codigo):
    """Extrae los datos de las excepciones de RegistroIbi y el umbral de PlantaBaja.

    Las coordenadas de las medianeras y de la obra están en el código C#.
    Si se cambia su representación, se debe revisar también esta lectura.
    """
    def puntos(texto, sujeto):
        patron = rf"Es\({sujeto},\s*(-?[0-9.]+)f?,\s*(-?[0-9.]+)f?\)"
        return [(float(x), float(z)) for x, z in re.findall(patron, texto)]

    seleccion = codigo.split("bool Sustituir(", 1)[1].split("static bool Es(", 1)[0]
    laterales = list(zip(puntos(seleccion, "a"), puntos(seleccion, "b")))
    solar = codigo.split("bool Solar(", 1)[1].split("}", 1)[0]
    trozos = re.split(r"Abs\(p\.y-([0-9.]+)f\)\s*<\s*\.012f", solar)
    if len(laterales) != 2 or len(trozos) != 5:
        raise ValueError("Revisar los selectores C# de Empedrat y su prueba")
    comunes = puntos(trozos[0], "p")
    cubiertas = {float(trozos[i]): comunes + puntos(trozos[i+1], "p") for i in (1, 3)}
    umbral = re.search(r"float\s+y\s*=\s*high\s*\+\s*([0-9.]+)f", codigo)
    if not umbral:
        raise ValueError("Revisar la altura del umbral en PlantaBaja")
    return laterales, cubiertas, float(umbral[1])


def revisar_solar(dia, cubiertas, referencias):
    """Comprueba que se bajan todas las esquinas de los dos aleros y ninguna del vecino."""
    seleccion = set()
    for i, (x, y, z, _, _) in enumerate(dia):
        if not (71.94 <= x <= 87.99 and -193.6 <= z <= -181.4 and y > 10.51):
            continue
        for altura, lista in cubiertas.items():
            if abs(y-altura) < .012 and any(abs(x-u) < .012 and abs(z-v) < .012 for u, v in lista):
                seleccion.add(i)

    # La secuencia de GeoIbi termina cada edificio con las caras de cubierta
    # y un faldón opaco por lado. Solo deben moverse los vértices del alero y
    # los triángulos de cubierta, las fincas vecinas comparten la planta.
    esperados = set()
    for clave, lados in (("E10", 6), ("E9", 4)):
        if clave not in referencias:
            raise ValueError(f"Falta {clave} en el solar de Empedrat")
        i = referencias[clave]
        techo = dia[i+1][1]
        esquinas = 0
        while i+3 < len(dia) and dia[i][3] == dia[i+1][3]:
            if dia[i][1] < techo-1.5 and abs(dia[i+1][1]-techo) < .001 and abs(dia[i+2][1]-techo) < .001:
                esperados.update((i+1, i+2))
                esquinas += 1
            i += 4
        if esquinas != lados:
            raise ValueError(f"Cambio de planta en {clave}")
        for _ in range(lados-2):
            if dia[i][3] == dia[i+1][3]:
                raise ValueError(f"Triangulación inesperada en la cubierta de {clave}")
            esperados.update((i, i+1, i+2))
            i += 3
    if esperados != seleccion:
        raise ValueError(f"Empedrat, omitidos {sorted(esperados-seleccion)}, ajenos {sorted(seleccion-esperados)}")
    print(f"Empedrat · {len(seleccion)} vértices de alero y cubierta, sin recortes en las fincas contiguas")


def lote(datos, x, z, capa):
    """Descarta los lotes de mobiliario, igual que IbiFacades.Collect."""
    nombre = f"Ibi {x} · {z} [{capa}]".encode()
    posicion = 0
    lotes = []
    while True:
        i = datos.find(nombre, posicion)
        if i < 0:
            break
        posicion = i + len(nombre)
        if i < 4 or struct.unpack_from("<I", datos, i - 4)[0] != len(nombre):
            continue
        cab = (posicion + 3) & ~3
        sub, _, indices, _, _, _, cantidad = struct.unpack_from("<7I", datos, cab)
        formato, longitud = struct.unpack_from("<II", datos, cab + 92)
        inicio = cab + 164 + ((longitud + 3) & ~3)
        if (sub != 1 or formato not in (0, 1) or longitud != indices * (2 if formato == 0 else 4)
                or struct.unpack_from("<I", datos, inicio)[0] != 32 * cantidad):
            raise ValueError(f"Ha cambiado el formato de {nombre.decode()}")
        vertices = list(struct.iter_unpack("<fff12xff", datos[inicio+4:inicio+4+cantidad*32]))
        marcas = [int(u*8) + 8*int(v*16) for _, _, _, u, v in vertices]
        if any((85 <= k < 88 if capa else 64 <= k <= 119) for k in marcas):
            lotes.append((vertices, marcas))
    if len(lotes) != 1:
        raise ValueError(f"{nombre.decode()} tiene {len(lotes)} mallas arquitectónicas")
    return lotes[0]


def frentes(dia, marcas):
    """Reconoce pared y zócalo de calle. Excluye medianeras y triángulos de cubierta."""
    inicio = None
    i = 0
    while i + 2 < len(dia):
        triangulo = dia[i][3] != dia[i + 1][3]
        k = marcas[i]
        muro = (k in (18, 27) or 64 <= k < 72) and dia[i+1][1] - dia[i][1] > 1.5
        if triangulo or muro:
            if inicio is not None:
                yield inicio, i
            inicio = None
            if not triangulo and i + 7 < len(dia):
                zocalo = marcas[i+4]
                if (104 <= zocalo <= 107 if k >= 64 else zocalo == 17):
                    inicio = i
        i += 3 if triangulo else 4
    if inicio is not None:
        yield inicio, len(dia)


def xz(p):
    return p[0], p[2]


def comprobar(datos, fichas, laterales, cubiertas):
    dia, marcas = lote(datos, 0, -2, 0)
    noche, _ = lote(datos, 0, -2, 1)
    paños = list(frentes(dia, marcas))
    ocupados = set()
    vidrios = set()
    fallos = []
    ocultas = 0
    mayor_error = 0.
    if not fichas or len(set(f["code"] for f in fichas)) != len(fichas):
        raise ValueError("Registro vacío o con códigos duplicados")
    extras = [{"code": f"E9 lateral {i+1}", "ax": a[0], "az": a[1], "bx": b[0], "bz": b[1]}
              for i, (a, b) in enumerate(laterales)]
    referencias = {}
    for f in fichas + extras:
        a, b = (f["ax"], f["az"]), (f["bx"], f["bz"])
        nombre = f["code"]
        def coincide(i):
            p, q = xz(dia[i]), xz(dia[i+3])
            if "roof" not in f:
                return all(abs(u-v) < .012 for u, v in zip(p+q, a+b))
            return (7 <= p[0] <= 90 and -240 <= p[1] <= -170
                    and math.dist(p, a) < .02 and math.dist(q, b) < .02)

        resultado = [(i, j) for i, j in paños if coincide(i)]
        if len(resultado) != 1:
            fallos.append(f"{nombre} coincide con {len(resultado)} frentes")
            continue
        i, j = resultado[0]
        if i in ocupados or (j-i) % 4:
            fallos.append(f"{nombre} se solapa o corta una cara")
        ocupados.add(i)
        referencias[nombre] = i
        p, q = xz(dia[i]), xz(dia[i+3])
        longitud = math.dist(p, q)
        ux, uz = (q[0]-p[0])/longitud, (q[1]-p[1])/longitud
        mayor_error = max(mayor_error, math.dist(p, a), math.dist(q, b))
        if "roof" in f and abs(dia[i+1][1] - f["roof"]) > .01:
            fallos.append(f"{nombre} discrepa del alero horneado")
        # Hide en IbiGrade.Front empieza después del muro de respaldo y
        # colapsa cada grupo de cuatro vértices antes del siguiente paño.
        if j-i < 8:
            fallos.append(f"{nombre} no tiene zócalo de calle")
        ocultas += (j-i)//4 - 1
        for k in range(0, len(noche), 4):
            x = (noche[k][0]+noche[k+3][0])*.5-p[0]
            z = (noche[k][2]+noche[k+3][2])*.5-p[1]
            d = x*uz-z*ux
            if 0 < x*ux+z*uz < longitud and abs(d) < .32:
                if k in vidrios:
                    fallos.append(f"{nombre} comparte el cristal {k}")
                # El vidrio de Facade.Window queda a 51 mm del muro. Una
                # coincidencia más alejada podría pertenecer a la otra finca.
                if abs(d-.051) > .003:
                    fallos.append(f"{nombre} coincide con un cristal ajeno ({d:.3f} m)")
                vidrios.add(k)
    if not fallos:
        revisar_solar(dia, cubiertas, referencias)
        print(f"{len(fichas)} paños únicos y {len(extras)} medianeras · error máximo de extremo {1000*mayor_error:.3f} mm")
    print(f"Selección de IbiGrade · {ocultas} caras de detalle · {len(vidrios)} vidrios luminosos")
    return fallos


def terreno_origen():
    """Carga los triángulos locales de GeoIbi.ReadMap para la banda exterior."""
    with (ASSETS / "Editor" / "IbiCartografia.bytes").open("rb") as stream:
        def cantidad():
            return struct.unpack("<i", stream.read(4))[0]
        tri = []
        for _ in range(cantidad()):
            stream.seek(1, 1)
            raw = stream.read(cantidad()*12)
            indices = stream.read(cantidad()*4)
            x, _, z = struct.unpack_from("<fff", raw)
            # Piezas del horneado recortadas en celdas de 60 m.
            if not (-64 <= x <= 180 and -330 <= z <= -100):
                continue
            puntos = list(struct.iter_unpack("<fff", raw))
            for i, j, k in struct.iter_unpack("<iii", indices):
                a, b, c = puntos[i], puntos[j], puntos[k]
                u, v = b[0]-a[0], b[2]-a[2]
                r, s = c[0]-a[0], c[2]-a[2]
                det = u*s-v*r
                if abs(det) >= .00001:
                    tri.append((a, b[1]-a[1], c[1]-a[1], s/det, -r/det, -v/det, u/det))
    def altura(x, z):
        hits = []
        for a, hb, hc, sx, sz, tx, tz in tri:
            d, e = x-a[0], z-a[2]
            s, t = sx*d+sz*e, tx*d+tz*e
            if min(s,t,1-s-t) >= -1e-6:
                hits.append(a[1]+s*hb+t*hc)
        if not hits:
            raise ValueError(f"No hay terreno horneado en ({x}, {z})")
        return max(hits)
    return altura


def terreno():
    """Reproduce la retícula superpuesta por CotaCasco antes de las colisiones."""
    anterior = terreno_origen()
    mdt = Cotas()
    referencia = mdt.xz(84, -203)

    @lru_cache(maxsize=None)
    def nodo(x, z):
        y = 7.581 + (mdt.xz(x, z)-referencia)
        margen = max(2-x, x-110, -223-z, z+164)
        if margen <= 0:
            return y
        if margen > 40:
            raise ValueError("Fuera de la banda de transición del sector 1")
        t = margen / 40
        return y + (anterior(x,z)-y)*t*t*(3-2*t)

    def altura(x, z):
        i = math.floor(x/4)*4
        j = math.floor((z+203)/4)*4-203
        s, t = (x-i)/4, (z-j)/4
        if s+t <= 1:
            return (1-s-t)*nodo(i,j) + s*nodo(i+4,j) + t*nodo(i,j+4)
        return (s+t-1)*nodo(i+4,j+4) + (1-s)*nodo(i,j+4) + (1-t)*nodo(i+4,j)
    return altura


def comprobar_huecos(f, altura, suplemento, reservas, fallos):
    """Prueba el paso entre la base elevada de cada abertura y la acera triangular."""
    nombre = f["code"]
    ancho = math.hypot(f["bx"]-f["ax"], f["bz"]-f["az"])
    ux, uz = (f["bx"]-f["ax"])/ancho, (f["bz"]-f["az"])/ancho

    def piso(x, d):
        return altura(f["ax"]+ux*x+uz*d, f["az"]+uz*x-ux*d)

    referencia = piso(ancho*.5, .42)
    top = f["roof"] if f["rows"] else 10.51
    pasos = math.ceil(ancho/.54)
    fondo = {"C1": 2.19, "E2S": .61}.get(nombre, 1.15)

    @lru_cache(maxsize=None)
    def acera(i):
        # Acera de FrentesIbi.cs. Misma división y mismos desniveles en ambos lados.
        x = i * ancho / pasos
        return piso(x, 0) + .048, piso(x, fondo) + .042

    def superficie(x, d):
        h = piso(x, d)
        if nombre.startswith("M"):
            return h
        t = x / ancho * pasos
        i = min(pasos-1, math.floor(t))
        u, v = t-i, d/fondo
        a, b = acera(i)
        c, e = acera(i+1)
        if u >= v:
            return max(h, a*(1-u)+c*(u-v)+e*v)
        return max(h, a*(1-v)+b*(v-u)+e*u)

    fin = 0
    for vano in sorted(f["entry"], key=lambda a: a["x"], reverse=True):
        # Eje en el juego mide desde el centro. Aquí se usa distancia desde A.
        centro = (1-vano["x"])*ancho
        b = vano["width"]
        etiqueta = f"{nombre} {vano['style']} {vano['x']:.3f}"
        if b <= 0 or centro-b*.5 < fin or centro+b*.5 > ancho:
            fallos.append(f"{etiqueta} sale del paño o se solapa con otro vano")
            continue
        fin = centro+b*.5
        suelo = max(piso(centro+b*(i/6-.5), .155+.27*j) for i in range(7) for j in range(2))
        umbral = suelo + suplemento
        alto = min(2.755, 3.10-(umbral-referencia))
        ventana = vano["style"] in ("reja", "persiana")
        if ventana:
            umbral += .74
            alto -= .84
        if vano["style"] == "arco":
            alto = max(1.75, 3.33-(umbral-referencia)-b*.5) + b*.5
        if alto < (1.1 if ventana else 2.1) or umbral+alto > top:
            fallos.append(f"{etiqueta} altura útil insuficiente o dintel por encima del remate")
        # Muestreo más fino que el del juego, en cinco líneas y cada 2 cm de ancho.
        n = math.ceil(b/.02)
        maximo = max(superficie(centro+b*(i/n-.5), d)
                     for i in range(n+1) for d in (.085, .138, .155, .31, .425))
        reserva = umbral-maximo
        reservas.append((reserva, etiqueta))
        if reserva < .005:
            fallos.append(f"{etiqueta} margen sobre la acera de {reserva:.3f} m")


def main():
    fichas = json.loads(REGISTRO.read_text(encoding="utf-8"))["frentes"]
    laterales, cubiertas, suplemento = parametros(RUNTIME.read_text(encoding="utf-8"))
    with MALLA.open("rb") as archivo, mmap.mmap(archivo.fileno(), 0, access=mmap.ACCESS_READ) as datos:
        if datos[:16] == b"version https://":
            raise ValueError("Falta la malla de Git LFS. Ejecuta git lfs pull.")
        fallos = comprobar(datos, fichas, laterales, cubiertas)
    altura = terreno()
    reservas = []
    for ficha in fichas:
        comprobar_huecos(ficha, altura, suplemento, reservas, fallos)
    if reservas:
        margen, ejemplo = min(reservas)
        print(f"{len(reservas)} huecos · reserva mínima de {margen*1000:.1f} mm sobre la acera en {ejemplo}")
    else:
        fallos.append("No se encontró ningún hueco para comprobar")
    if fallos:
        raise SystemExit("\n".join(fallos))


if __name__ == "__main__":
    main()
