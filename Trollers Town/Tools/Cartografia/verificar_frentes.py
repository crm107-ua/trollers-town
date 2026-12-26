"""Verifica los frentes de Ibi sobre la malla horneada, sin abrir Unity.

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
    limite = r"(-?[0-9.]+)f?"
    region = re.search(r"\|\|".join(eje+limite for eje in (r"a\.x<", r"a\.x>", r"a\.z<", r"a\.z>")),
                       re.sub(r"\s+", "", seleccion))
    if not region:
        raise ValueError("Revisar el límite de Sustituir en FrentesIbi.cs")
    return laterales, cubiertas, float(umbral[1]), tuple(map(float, region.groups()))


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


def comprobar(datos, fichas, laterales, cubiertas, region):
    # Town.Frame agrupa cada fachada por el punto medio de su arista.
    # Tanto los índices de cara como los de ventana son locales al lote.
    lotes = {}
    oeste, este, norte, sur = region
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
        sector = tuple(math.floor((p+q)/(2*134)) for p, q in zip(a, b))
        if sector not in lotes:
            dia, marcas = lote(datos, *sector, 0)
            noche, _ = lote(datos, *sector, 1)
            lotes[sector] = dia, noche, list(frentes(dia, marcas))
        dia, noche, paños = lotes[sector]

        def coincide(i):
            p, q = xz(dia[i]), xz(dia[i+3])
            if "roof" not in f:
                return all(abs(u-v) < .012 for u, v in zip(p+q, a+b))
            return (oeste <= p[0] <= este and norte <= p[1] <= sur
                    and math.dist(p, a) < .02 and math.dist(q, b) < .02)

        if not (oeste <= a[0] <= este and norte <= a[1] <= sur):
            fallos.append(f"{nombre} queda fuera de Sustituir en {a}")
            continue
        resultado = [(i, j) for i, j in paños if coincide(i)]
        if len(resultado) != 1:
            fallos.append(f"{nombre} coincide con {len(resultado)} frentes")
            continue
        i, j = resultado[0]
        if (sector, i) in ocupados or (j-i) % 4:
            fallos.append(f"{nombre} se solapa o corta una cara")
        ocupados.add((sector, i))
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
                if (sector, k) in vidrios:
                    fallos.append(f"{nombre} comparte el cristal {k}")
                # El vidrio de Facade.Window queda a 51 mm del muro. Una
                # coincidencia más alejada podría pertenecer a la otra finca.
                if abs(d-.051) > .003:
                    fallos.append(f"{nombre} coincide con un cristal ajeno ({d:.3f} m)")
                vidrios.add((sector, k))
    if not fallos:
        revisar_solar(lotes[0, -2][0], cubiertas, referencias)
        print(f"{len(fichas)} paños únicos en {len(lotes)} lotes y {len(extras)} medianeras · error máximo de extremo {1000*mayor_error:.3f} mm")
    print(f"Selección de IbiGrade · {ocultas} caras de detalle · {len(vidrios)} vidrios luminosos")
    return fallos


def terreno_origen():
    """Carga los triángulos locales de GeoIbi.ReadMap para la banda exterior."""
    with (ASSETS / "Editor" / "IbiCartografia.bytes").open("rb") as stream:
        def cantidad():
            return struct.unpack("<i", stream.read(4))[0]
        tri = {}
        for _ in range(cantidad()):
            stream.seek(1, 1)
            raw = stream.read(cantidad()*12)
            indices = stream.read(cantidad()*4)
            x, _, z = struct.unpack_from("<fff", raw)
            # Piezas del horneado recortadas en celdas de 60 m.
            if not (-900 <= x <= 930 and -840 <= z <= 670):
                continue
            puntos = list(struct.iter_unpack("<fff", raw))
            for i, j, k in struct.iter_unpack("<iii", indices):
                a, b, c = puntos[i], puntos[j], puntos[k]
                u, v = b[0]-a[0], b[2]-a[2]
                r, s = c[0]-a[0], c[2]-a[2]
                det = u*s-v*r
                if abs(det) >= .00001:
                    cara = (a, b[1]-a[1], c[1]-a[1], s/det, -r/det, -v/det, u/det)
                    # Índice espacial para muestrear también los umbrales del
                    # extremo sur que quedan fuera de la retícula superpuesta.
                    def casillas(eje):
                        vs = [p[eje]/8 for p in (a, b, c)]
                        return range(math.floor(min(vs)), math.floor(max(vs))+1)
                    for ix in casillas(0):
                        for iz in casillas(2):
                            tri.setdefault((ix, iz), []).append(cara)

    def altura(x, z):
        hits = []
        for a, hb, hc, sx, sz, tx, tz in tri.get((math.floor(x/8), math.floor(z/8)), ()):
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
    codigo = (ASSETS / "Runtime" / "CotaCasco.cs").read_text(encoding="utf-8")
    cerros = []
    for nombre in ("cx", "cz", "radio", "nucleo"):
        valores = re.search(rf"\b{nombre}=monte==1\?(-?\d+):(-?\d+)", re.sub(r"\s+", "", codigo))
        if not valores:
            raise ValueError(f"Revisar el parámetro {nombre} de CotaCasco.cs")
        cerros.append(tuple(map(int, valores.groups())))
    cerros = tuple(zip(*cerros))
    datos = (ASSETS/"Resources/RasantesIbi.bytes").read_bytes()
    rasantes = {(x, z): y for x, z, y in struct.iter_unpack("<hhf", datos)}

    @lru_cache(maxsize=None)
    def original(x, z):
        # Núcleo de cada ermita y transición radial de CotaCasco.Nivel.
        for cx, cz, radio, nucleo in cerros:
            d = math.hypot(x-cx, z-cz)
            if d >= radio+4:
                continue
            def ladera(u, v):
                t = min(1., max(0., (math.hypot(u-cx, v-cz)-nucleo)/(radio-nucleo)))
                k = t*t/.255 if t < .15 else 1-(1-t)**2/.255 if t > .85 else (t-.075)/.85
                h = mdt.xz(u, v)-mdt.base
                base = rasantes[u, v] if (u, v) in rasantes else anterior(u, v)
                return h+(base-h)*k

            def suave(t):
                t = max(0., min(1., t))
                return t*t*(3-2*t)

            y = ladera(x, z)
            if cx == 232 and 216 <= x <= 228 and -423 <= z <= -419:
                y += (.46 if z == -419 else -.514)*(.45 if x in (216, 228) else 1.)
            peso = suave((d-nucleo)/12)*suave((radio+4-d)/8)
            if peso:
                media = sum(ladera(x+i, z+j) for i, j in ((4, 0), (-4, 0), (0, 4), (0, -4)))/4
                y += min(.16, max(-.16, (media-y)*.65))*peso
            return y, 1.
        margen = max(2-x, x-110, -223-z, z+164)
        if margen >= 44:
            if (x, z) in rasantes:
                return rasantes[x, z], 1.
            return 0., 0.
        y = 7.581 + (mdt.xz(x, z)-referencia)
        if margen <= 0:
            return y, 1.
        t = min(margen / 40, 1.)
        return y + (anterior(x,z)-y)*t*t*(3-2*t), 1.

    @lru_cache(maxsize=None)
    def nodo(x, z):
        y, activo = original(x, z)
        if activo and max(2-x, x-110, -223-z, z+164) > 0:
            for cx, cz in ((12, -159), (-28, -131), (148, -175)):
                i, j = (x-cx)//4, (z-cz)//4
                if max(abs(i), abs(j)) > 2:
                    continue
                media = 0.
                for u in (-1, 0, 1):
                    for v in (-1, 0, 1):
                        h, vale = original(x+4*u, z+4*v)
                        media += (h if vale else y)*(1 if u else 2)*(1 if v else 2)
                t = (i*i+j*j)/9
                y += min(.12, max(-.12, media/16-y))*(1-t*t*(3-2*t))
        return y, activo

    def altura(x, z):
        i = math.floor(x/4)*4
        j = math.floor((z+203)/4)*4-203
        s, t = (x-i)/4, (z-j)/4
        if s+t <= 1:
            a, b, c = nodo(i,j), nodo(i+4,j), nodo(i,j+4)
        else:
            s, t = 1-s, 1-t
            a, b, c = nodo(i+4,j+4), nodo(i,j+4), nodo(i+4,j)
        h = (1-s-t)*a[0]+s*b[0]+t*c[0]
        if a[1] == b[1] == c[1] == 1:
            return h
        # En la última fila esto estima el empalme interpolando la
        # influencia sobre la cota anterior, sin volver a cortar la malla.
        peso = (1-s-t)*a[1]+s*b[1]+t*c[1]
        return h + (1-peso)*anterior(x,z)
    return altura


def comprobar_major(fichas, altura):
    """Reproduce las secciones de PlataformaMajor y muestrea cada triángulo."""
    casas = {f["code"]: f for f in fichas}

    def lado(codigos):
        return sorted({(casas[c][p+"z"], casas[c][p+"x"])
                       for c in codigos.split() for p in "ab"})

    oeste = lado("M36 M38 M40 M42 M44 MPR20 MPR19")
    este = lado("M29 M33 M35 M37")
    inicio, fin = max(oeste[0][0], este[0][0]), min(oeste[-1][0], este[-1][0])

    def borde(puntos, z):
        for (u, a), (v, b) in zip(puntos, puntos[1:]):
            if u <= z <= v:
                return a+(b-a)*(z-u)/(v-u)
        raise ValueError(f"Falta alineación en Z={z}")

    def fila(z):
        a, b = borde(oeste, z), borde(este, z)
        m = min(.94, (b-a)*.22)
        xs = [a+(m-.13)*j/4 for j in range(5)]
        xs.extend(a+m+(b-a-2*m)*i/16 for i in range(17))
        xs.extend(b-(m-.13)*j/4 for j in range(4, -1, -1))
        if any(x >= y for x, y in zip(xs, xs[1:])):
            raise ValueError(f"Sección invertida en Z={z}")
        return [(x, z, altura(x, z)+.015) for x in xs]

    previa = fila(inicio)
    desniveles = []
    desde = inicio
    for hasta in sorted({z for z, _ in oeste+este if inicio < z <= fin}):
        n = math.ceil((hasta-desde)/.20)
        for j in range(1, n+1):
            actual = fila(desde+(hasta-desde)*j/n)
            for i in range(len(actual)-1):
                a, b, c, d = previa[i], actual[i], actual[i+1], previa[i+1]
                for muestra in ((a,b), (b,c), (a,c), (a,b,c), (a,c,d)):
                    x, z, y = (sum(t)/len(t) for t in zip(*muestra))
                    desniveles.append(y-altura(x, z))
            previa = actual
        desde = hasta
    minimo, maximo = min(desniveles), max(desniveles)
    print(f"Major · {fin-inicio:.2f} m en Z · {len(desniveles)} muestras · "
          f"pavimento sobre suelo {minimo*1000:.1f} a {maximo*1000:.1f} mm")
    if minimo <= 0 or maximo > .03:
        raise ValueError("Revisar el apoyo del pavimento de Major")
    return inicio, fin, maximo


def comprobar_huecos(f, altura, suplemento, reservas, fallos, major):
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
        # Major es plataforma única y Juan Carlos I conserva el terreno
        # horneado bajo cada puerta. Vilanova sí añade una faja de 1,15 m.
        if nombre.startswith(("PPRV", "PPCT", "PPSE")):
            return h + .031
        if nombre.startswith("M"):
            inicio, fin, margen = major
            return h + (margen if inicio <= f["az"]+uz*x-ux*d <= fin else 0)
        if nombre.startswith("PPEM") or nombre in ("E10S", "E11S", "PPMSO"):
            return h + .009
        if nombre.startswith("PPSV"):
            return h + .008
        if nombre.startswith(("JC", "PP")):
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
        if nombre.startswith(("PPRV", "PPCT", "PPSE")):
            suelo = max(suelo, max(piso(centro+b*(i/12-.5), d) for i in range(13) for d in (.085, .31)))
        umbral = suelo + suplemento
        escalonado = nombre in ("JC63", "PPSRAZ") or nombre.startswith(("PPB", "PPCT", "PPRV", "PPSE"))
        alto = 2.755 if escalonado else min(2.755, 3.10-(umbral-referencia))
        ventana = vano["style"] in ("reja", "persiana")
        if ventana:
            umbral += .74
            alto -= .84
        if vano["style"] == "arco":
            alto = max(1.75, 3.33-(umbral-referencia)-b*.5) + b*.5
        if alto < (1.1 if ventana else 2.1) or umbral+alto > top:
            fallos.append(f"{etiqueta} altura útil insuficiente o dintel por encima del remate")
        if nombre == "PPSRAZ":
            # BloqueAzul escalona el primer forjado en tres tramos. El extremo
            # de un escaparate puede llegar bajo el tramo contiguo más bajo.
            izquierda = vano["x"] - (b/2 + .10)/ancho
            derecha = vano["x"] + (b/2 + .10)/ancho
            for ini, fin_tramo in ((0, .375), (.375, .75), (.75, 1)):
                if derecha <= ini or izquierda >= fin_tramo:
                    continue
                medio = ancho * (1 - (ini + fin_tramo)/2)
                cornisa = piso(medio, .24) + 3.78 - .21
                if umbral + alto >= cornisa:
                    fallos.append(f"{etiqueta} invade la cornisa del tramo {ini}-{fin_tramo}")
        # Muestreo más fino que el del juego, en cinco líneas y cada 2 cm de ancho.
        n = math.ceil(b/.02)
        maximo = max(superficie(centro+b*(i/n-.5), d)
                     for i in range(n+1) for d in (.085, .138, .155, .31, .425))
        reserva = umbral-maximo
        reservas.append((reserva, etiqueta))
        if reserva < .005:
            fallos.append(f"{etiqueta} margen sobre la acera de {reserva:.3f} m")


def comprobar_avenidas(fichas, altura, fallos):
    """Comprueba los datos que alimentan los módulos de VolumenesAvenidas."""
    codigo = RUNTIME.with_name("VolumenesAvenidas.cs").read_text(encoding="utf-8")
    seleccion = set(re.findall(r'case "(J[CV][A-Z0-9]+)"', codigo))
    registro = {f["code"]: f for f in fichas}
    if not seleccion:
        fallos.append("No se encontraron volúmenes de avenida")
    longitud = 0.0
    for clave in sorted(seleccion):
        if clave not in registro:
            fallos.append(f"{clave} carece de ficha de fachada")
            continue
        f = registro[clave]
        x, z = f["ax"], f["az"]
        dx, dz = f["bx"] - x, f["bz"] - z
        ancho = math.hypot(dx, dz)
        ejes = f["axes"]
        plantas = f["rows"].split()
        if not ancho or not plantas or not ejes or ejes != sorted(set(ejes)):
            fallos.append(f"{clave} tiene un ancho, unas plantas o unos ejes no válidos")
            continue
        if clave == "JV11" and len(ejes) != 3:
            fallos.append("La celosía JV11 necesita tres ejes")
        # Mismo origen que Alzado. Las ventanas se sitúan por encima del
        # antepecho y deben caber por debajo del siguiente forjado.
        suelo = altura(x + dx/2 + .42*dz/ancho, z + dz/2 - .42*dx/ancho)
        paso = (f["roof"] - suelo - 3.48 - .298) / len(plantas)
        if paso <= 1.65:
            fallos.append(f"{clave} sin espacio para las ventanas, paso {paso:.2f} m")
        bordes = [0] + [(a+b)/2 for a, b in zip(ejes, ejes[1:])] + [1]
        if min(b-a for a, b in zip(bordes, bordes[1:])) * ancho <= .30:
            fallos.append(f"{clave} sin espacio para los marcos")
        longitud += ancho
    print(f"Avenidas · {len(seleccion)} frentes · {longitud:.1f} m de alzado")


def comprobar_sant_vicent(fichas, fallos):
    """Las fachadas singulares conservan el alero de selección de la malla."""
    registro = {f["code"]: f for f in fichas if f["rows"] == "singular"}
    fuente = RUNTIME.with_name("SantVicent.cs").read_text(encoding="utf-8")
    casos = set(re.findall(r'case "(PPSV[0-9]+)"', fuente))
    if not casos or casos != set(registro):
        fallos.append("No coinciden los paños singulares de Sant Vicent y sus constructores")
        return
    for codigo, f in registro.items():
        if f["entry"] or f["axes"]:
            fallos.append(f"{codigo} mezcla huecos automáticos y geometría propia")
    for a, b in (("PPSV30", "PPSV39"), ("PPSV39", "PPSV35"), ("PPSV64", "PPSV51")):
        if (registro[a]["bx"], registro[a]["bz"]) != (registro[b]["ax"], registro[b]["az"]):
            fallos.append(f"Esquina abierta entre {a} y {b}")
    print(f"Sant Vicent · {len(casos)} paños singulares del teatro y la ermita")


def comprobar_hortes(fichas, fallos):
    centro = {f["code"]: f for f in fichas if f["rows"] == "ambulatorio"}
    if set(centro) != {f"PPHS{i}" for i in range(8)}:
        fallos.append("Faltan caras del ambulatorio de les Hortes")
        return
    for codigo, extremo, esperado in (("PPHS3", "b", (-111.62, -35.63)),
                                       ("PPHS7", "a", (-118.88, -30.12))):
        esquina = tuple(centro[codigo][extremo + eje] for eje in "xz")
        if math.dist(esquina, esperado) > .02:
            fallos.append(f"{codigo} no coincide con el pórtico de Ibi I")

    # Cada collider de verja exporta cuatro segmentos, en centímetros.
    # Verificar el hueco de paso y también la existencia de las dos jambas.
    datos = (ASSETS.parents[2] / "server" / "paredes.bin").read_bytes()
    lineas = [(complex(x, z)/100, complex(u-x, v-z)/100)
              for x, z, u, v, _, _ in struct.iter_unpack("<6i", datos)
              if -33000 < x < -8000 and -19000 < z < 1800]

    def distancia(p):
        return min(abs(p-a-e*min(1, max(0, ((p-a)/e).real))) for a, e in lineas if e)

    puertas = [(-219-29j, -211-30j), (-203-31j, -196-27j), (-178+8j, -172+8j),
               (-161-17j, -157-25j), (-150-86j, -144-90j), (-193-144j, -200-139j),
               (-282-19j, -274-18j), (-101-127j, -101-137j)]
    for a, b in puertas:
        if max(distancia(a), distancia(b)) > .18 or distancia((a+b)/2) < 1:
            fallos.append(f"Revisar el paso de les Hortes entre {a} y {b}")
    puntos = json.loads((ASSETS / "Resources" / "Armeros.json").read_bytes())["spots"]
    for p in puntos:
        if -325 < p["x"] < -80 and -180 < p["z"] < 15 and distancia(complex(p["x"], p["z"])) < .47:
            fallos.append(f"Obstáculo en el punto de reparto {p}")
    for inicio, fin in ((-278-12j, -278-25j), (-89-132j, -108-132j)):
        for i in range(41):
            if distancia(inicio + (fin-inicio)*i/40) < .75:
                fallos.append(f"Paso obstruido en les Hortes de {inicio} a {fin}")
                break
    print(f"Les Hortes · {len(centro)} paños sanitarios y {len(puertas)} accesos libres")


def comprobar_banus(fichas, fallos):
    zona = {f["code"]: f for f in fichas if f["code"].startswith("PPB")}
    for codigo, numero, estilos in (("PPB132", "34", ["vidrio", "vidrio", "cancela"]),
                                    ("PPB176", "3", ["vidrio"] * 4)):
        frente = zona.get(codigo, {})
        if frente.get("number") != numero or [e["style"] for e in frente.get("entry", [])] != estilos:
            fallos.append(f"Revisar el portal {numero} y los escaparates de {codigo}")
    if len(zona.get("PPB151", {}).get("axes", [])) != 7:
        fallos.append("Revisar los siete ejes del bloque de celosías de Waksman")
    for codigo, frente in zona.items():
        ejes = frente["axes"]
        if ejes != sorted(set(ejes)) or any(not 0 < x < 1 for x in ejes):
            fallos.append(f"Ejes de ventana fuera de orden o de fachada en {codigo}")

    for uso, ids in (("mercat", (114, 122, 125, 129, 131, 137, 147, 152, 154, 156, 157, 160, 162)),
                     ("polivalent", (186, 194, 202, 209, 213, 215))):
        caras = [f for f in fichas if f["rows"] == uso]
        if {f["code"] for f in caras} != {f"PPB{i}" for i in ids} or any(f["entry"] or f["axes"] for f in caras):
            fallos.append(f"Revisar el perímetro singular de {uso}")

    datos = (ASSETS.parents[2] / "server" / "paredes.bin").read_bytes()
    lineas = [(complex(x, z)/100, complex(u-x, v-z)/100)
              for x, z, u, v, _, _ in struct.iter_unpack("<6i", datos)
              if -5000 < x < 12500 and 7500 < z < 32000]

    def distancia(p):
        return min(abs(p-a-e*min(1, max(0, ((p-a)/e).real))) for a, e in lineas if e)

    for p in (20+216j, 53+235j, 57+232j):
        if distancia(p) > 1.2:
            fallos.append(f"Falta el volumen de juego en {p}")
    for p in (-27+109j, -17+159j, 28+198j, 59+207j, 74+229j, 79+244j, 53+270j, 98+264j):
        if distancia(p) < 1:
            fallos.append(f"Obstáculo en la cámara de inspección de Banús {p}")
    for p in json.loads((ASSETS / "Resources" / "Armeros.json").read_bytes())["spots"]:
        if 0 < p["x"] < 100 and 180 < p["z"] < 300 and distancia(complex(p["x"], p["z"])) < .47:
            fallos.append(f"Obstáculo en el punto de reparto {p}")


def comprobar_constitucio(fichas, fallos):
    zona = {f["code"]: f for f in fichas if f["code"].startswith("PPCT")}
    if len(zona) != 27 or sum(len(f["entry"]) for f in zona.values()) != 107:
        fallos.append("Revisar la continuidad de las dos aceras de Constitució")
    for codigo, f in zona.items():
        ejes = f["axes"]
        if codigo == "PPCT29":
            if ejes or f["rows"] != "local":
                fallos.append("El bajo de Constitució no admite pisos superiores")
        elif not ejes or any(abs(x - (j+.5)/len(ejes)) > .0001 for j, x in enumerate(ejes)):
            fallos.append(f"Revisar los módulos de {codigo}")
    # Eje(t) recorre la fachada desde B hacia A. La farmacia queda al
    # norte de los dos cierres de Calzados Bienve, antes de Radio Amorós.
    for codigo, estilos in {
        "PPCT42": ["vidrio", "vidrio", "metal", "metal"],
        "PPCT48": ["vidrio", "metal", "madera"],
        "PPCT50": ["cancela", "vidrio", "vidrio", "metal"],
    }.items():
        if [v["style"] for v in zona.get(codigo, {}).get("entry", [])] != estilos:
            fallos.append(f"Revisar el orden de portales y escaparates de {codigo}")
    datos = (ASSETS.parents[2] / "server" / "paredes.bin").read_bytes()
    paredes = [(complex(x, z)/100, complex(u-x, v-z)/100)
               for x, z, u, v, _, _ in struct.iter_unpack("<6i", datos)
               if 1200 < x < 11200 and -2000 < z < 21000 and (x, z) != (u, v)]
    for p in (80+9j, 72+37j, 69+55j, 59+93j, 52+120j, 47+147j, 43+170j):
        if min(abs(p-a-e*min(1, max(0, ((p-a)/e).real))) for a, e in paredes) < 1:
            fallos.append(f"Obstáculo en la cámara de Constitució {p}")


def comprobar_ravalet(fichas, fallos):
    eres = {f["code"]: f for f in fichas if f["code"].startswith("PPSE")}
    if len(eres) != 139 or sum(len(f["entry"]) for f in eres.values()) != 444:
        fallos.append("Revisar el inventario de Sant Josep y Les Eres")
    zona = {f["code"]: f for f in fichas if f["code"].startswith("PPRV")}
    # Les Eres, frente a la terraza sur. El paño derecho es ciego.
    if [v["x"] for v in zona.get("PPRV98", {}).get("entry", [])] != [.75]:
        fallos.append("Revisar el único acceso de PPRV98 en Les Eres")
    if len(zona) != 80 or sum(len(f["entry"]) for f in zona.values()) != 175:
        fallos.append("Revisar el inventario de Ravalet y los retornos de esquina")
    for codigo, f in (zona | eres).items():
        if (f["rows"] == "local") != (not f["axes"]):
            fallos.append(f"Revisar el número de plantas de {codigo}")
        if f["axes"] != sorted(set(f["axes"])) or any(not 0 < x < 1 for x in f["axes"] + f["lamps"]):
            fallos.append(f"Revisar ejes y faroles de {codigo}")
    datos = (ASSETS.parents[2] / "server" / "paredes.bin").read_bytes()
    paredes = [(complex(x, z)/100, complex(u-x, v-z)/100)
               for x, z, u, v, _, _ in struct.iter_unpack("<6i", datos)
               if 3500 < x < 74000 and -21000 < z < 18000 and (x, z) != (u, v)]

    def distancia(p):
        return min(abs(p-a-e*min(1, max(0, ((p-a)/e).real))) for a, e in paredes)

    for p in (228-96j, 254-81j, 318-44j, 396-14j, 489+18j, 158-172j, 250-149j, 335-127j,
              396-125j, 482-130j, 576-133j, 640-136j, 700-138j, 326-77j, 396-70j, 266-112j):
        if distancia(p) < 1:
            fallos.append(f"Obstáculo en la cámara de Sant Josep o Les Eres {p}")
    for p in (488-135j, 579-127j, 698-143j, 340-31j, 393-55j):
        if distancia(p) > .15:
            fallos.append(f"Falta la farola de Sant Josep o Les Eres en {p}")
    for p in (82+5j, 83-3j, 102-16j, 131-43j, 163-80j, 193-109j, 198-114j,
              204-123j, 217-158j, 188-104j):
        if distancia(p) < 1:
            fallos.append(f"Obstáculo en la cámara de Ravalet {p}")
    # Pies a 19 cm del borde, más allá del paso libre de la acera.
    for p in (203.2-117.8j, 213.1-150.7j, 216.5-149.5j, 56.676+116j, 47.278+153j, 48.618+123j, 48.54+170.18j):
        if distancia(p) > .15:
            fallos.append(f"Falta el obstáculo de calle en {p}")
    for p in (96.98-11.29j, 162.87-77.4j, 176.14-89.11j):
        if distancia(p) < .35:
            fallos.append(f"Colisión residual en Ravalet {p}")


def main():
    fichas = json.loads(REGISTRO.read_text(encoding="utf-8"))["frentes"]
    avenida = REGISTRO.with_name("FrentesAvenida.json")
    if avenida.exists():
        fichas.extend(json.loads(avenida.read_text(encoding="utf-8"))["frentes"])
    laterales, cubiertas, suplemento, region = parametros(RUNTIME.read_text(encoding="utf-8"))
    with MALLA.open("rb") as archivo, mmap.mmap(archivo.fileno(), 0, access=mmap.ACCESS_READ) as datos:
        if datos[:16] == b"version https://":
            raise ValueError("Falta la malla de Git LFS. Ejecuta git lfs pull.")
        fallos = comprobar(datos, fichas, laterales, cubiertas, region)
    altura = terreno()
    comprobar_sant_vicent(fichas, fallos)
    comprobar_hortes(fichas, fallos)
    comprobar_banus(fichas, fallos)
    comprobar_constitucio(fichas, fallos)
    comprobar_ravalet(fichas, fallos)
    comprobar_avenidas(fichas, altura, fallos)
    major = comprobar_major(fichas, altura)
    reservas = []
    for ficha in fichas:
        comprobar_huecos(ficha, altura, suplemento, reservas, fallos, major)
    if reservas:
        margen, ejemplo = min(reservas)
        print(f"{len(reservas)} huecos · reserva mínima de {margen*1000:.1f} mm sobre la acera en {ejemplo}")
    else:
        fallos.append("No se encontró ningún hueco para comprobar")
    if fallos:
        raise SystemExit("\n".join(fallos))


if __name__ == "__main__":
    main()
