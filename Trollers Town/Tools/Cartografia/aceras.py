"""Digitalización visual. El origen de cada ortofoto está arriba a la izquierda.

Las secciones se anotan de bordillo a interior. El radio de copa y los pies
de farola leídos por sombra son aproximaciones. No se distribuyen ortofotos.
"""
import argparse
import json
import math
from pathlib import Path

DESTINO = Path(__file__).resolve().parents[2]/"Assets/Trollers/Resources/AcerasIbi.json"
# Centro XZ, lado en metros y tamaño de la imagen solicitada al IGN.
FOTOS = {
    "centro": (197, 99, 66, 720), "este": (936, 245, 88, 800),
    "oeste": (-390, 1000, 118, 980), "sur": (176, 487, 82, 720),
    "avenida": (-532, 638, 100, 820), "vil": (315, -221, 116, 860),
    "vils": (292, -168, 87, 760), "viln": (351, -306, 108, 820),
}
# Todas las coordenadas de las secciones son píxeles de la misma toma.
BANDAS = {
    "centro": [
        [184,232,210,177, 206,248,227,205, 288,307,302,267, 353,360,358,308, 454,432,466,404],
        [454,432,466,404, 574,521,595,485, 690,604,707,572],
    ],
    "este": [
        [5,447,52,504, 114,380,137,458, 201,342,234,399, 281,286,315,351,
         354,249,391,315, 425,219,451,280, 475,209,490,260, 556,211,545,290,
         606,220,590,291, 671,236,644,325],
        [741,0,792,25, 705,42,757,71, 666,110,723,140, 629,197,683,208],
    ],
    "oeste": [
        [255,967,248,935, 307,973,305,941, 373,960,360,930, 421,923,399,896,
         453,852,413,840, 447,819,430,813, 528,629,511,626, 564,488,548,482,
         594,457,547,450, 596,407,557,414, 580,358,548,376, 548,329,524,355,
         497,302,485,344, 413,306,405,325, 263,280,256,295],
        [502,901,528,910, 510,860,545,871, 523,838,552,847, 645,480,665,497,
         666,426,698,448, 706,385,728,413, 756,364,770,403, 802,370,815,406],
        [306,202,310,187, 456,234,460,219, 671,279,676,264, 838,314,842,300],
    ],
    "sur": [
        [323,351,358,329, 401,454,440,425, 446,512,466,490],
        [497,578,526,560, 559,669,596,641],
    ],
    "avenida": [
        [14,809,0,785, 143,633,108,613, 215,537,174,515, 265,463,224,438, 293,416,257,398],
        [333,336,311,309, 404,249,374,221, 491,127,463,109, 569,16,543,1],
        [348,592,372,624, 369,560,401,580, 445,450,473,463, 503,364,535,388],
    ],
}
# Centros de copa, radio en decímetros. Los cuatro árboles de la zona sur
# provienen de nodos OSM en vez de contar copas que se tocan.
COPAS = {
    "centro":[(310,331,25),(498,457,36),(586,518,35),(673,596,38)],
    "este":[(185,365,15),(268,332,26),(339,269,22),(421,229,18),(624,244,31),(752,262,36)],
    "oeste":[(486,632,17),(455,727,26),(417,815,13),(360,921,14),(300,444,12),
             (404,464,14),(381,539,13),(350,619,13),(325,692,12),(265,757,16),
             (176,728,11),(73,627,11),(211,600,10),(158,586,10),(92,459,10),(156,473,13)],
    "avenida":[(39,793,19),(66,755,19),(106,703,16),(131,666,16),(155,627,18),
               (187,585,20),(221,543,17),(242,505,13),(276,457,22),(365,310,21),
               (406,273,17),(438,233,21),(469,196,19),(503,146,17),(530,106,17),
               (560,66,19),(176,738,18),(320,534,18),(360,475,18),(471,317,18),
               (515,253,17),(578,169,18),(641,78,18)],
    "vil":[(478,151,35),(339,479,18),(420,494,19),(301,571,26),(237,738,28)],
    "vils":[(389,578,21),(467,600,18),(519,614,17),(606,633,21),(677,655,22)],
    "viln":[(330,605,28),(316,429,22),(379,300,23)],
}
# Pie estimado por la convergencia de las sombras. No son puntos topográficos.
POSTES = {"oeste":[(157,252),(519,306),(827,395),(563,479),(480,721)],
          "avenida":[(242,498),(322,596),(366,313),(160,749)]}


def posicion(foto, x, y):
    a, b, metros, pixeles = FOTOS[foto]
    return [round(a+(x/pixeles-.5)*metros, 3), round(b+(y/pixeles-.5)*metros, 3)]


def generar(osm=None):
    # © OpenStreetMap contributors, ODbL. Nodos 9993746333 a 9993746336.
    nodos = {9993746333:[175.762,488.855],9993746334:[177.878,491.319],
             9993746335:[182.746,497.580],9993746336:[185.315,501.277]}
    if osm:
        elementos = json.loads(osm.read_text(encoding="utf-8"))["elements"]
        nodos = {n["id"]: [round((n["lon"]+.57597)*87080, 3), round((38.62545-n["lat"])*111010, 3)]
                 for n in elementos if n["type"]=="node" and n.get("tags",{}).get("natural")=="tree"}
    zonas = []
    for nombre in FOTOS:
        zona = dict(nombre=nombre, bandas=[], arboles=[], postes=[])
        for banda in BANDAS.get(nombre, []):
            puntos = [posicion(nombre, x, y) for x,y in zip(banda[::2],banda[1::2])]
            zona["bandas"].append(dict(xz=sum(puntos, [])))
        for x,y,r in COPAS.get(nombre, []):
            zona["arboles"].extend(posicion(nombre,x,y)+[r/10])
        for x,y in POSTES.get(nombre, []):
            zona["postes"].extend(posicion(nombre,x,y))
        if nombre=="sur":
            for i in range(9993746333,9993746337):
                zona["arboles"].extend(nodos[i]+[1.68])
        zonas.append(zona)
    # Les Eres a ambos lados de Ravalet. Los árboles con colisión los
    # recoloca ReplantearRavalet. Parajes omite copas junto a ellos.
    zonas.append(dict(nombre="Les Eres y Ravalet", bandas=[], postes=[], arboles=[
        178,-173.5,1.58, 184,-172,1.74, 190,-170.65,1.65, 196,-169.4,1.83,
        202,-168,1.62, 208,-166.55,1.51, 226,-162.2,1.63, 233,-160,1.67,
        238,-158.7,1.56, 226,-150.7,1.62, 232,-149.1,1.64, 238,-147.6,1.5]))
    zonas.append(dict(nombre="Sant Josep y Les Eres", bandas=[], postes=[], arboles=[
        160,-179,1.7,
        167,-177,1.6,
        245,-157,1.7,
        251,-155.5,1.7,
        246,-145,1.5,
        253,-143,1.5,
        282,-148,1.6,
        289,-146,1.6,
        296,-144,1.6,
        306,-141,1.5,
        354,-135,2,
        373,-136,2,
        383,-136,2,
        427,-119,2,
        437,-120,2,
        492,-139,2.4,
        501,-140,2.3,
        559,-143,2.3,
        579,-143,2.3,
        610,-143,2.3,
        620,-143,2.3,
        633,-143,2.3,
        643,-143,2.3,
        342,-25,2.8,
        361,-19,3,
        373,-15,2.7,
        385,-11,2.8,
        409,-15,1.55,
        418,-12,1.55,
        427,-9,1.55,
        436,-5,1.55,
        445,-2,1.55,
        454,1,1.55,
        472,7,1.55,
        472,17,1.55,
        481,10,1.55,
        481,20,1.55,
    ]))
    return dict(zonas=zonas)


def verificar(datos):
    total = arboles = postes = 0
    for zona in datos["zonas"]:
        if len(zona["arboles"])%3 or len(zona["postes"])%2:
            raise ValueError("Mobiliario incompleto en "+zona["nombre"])
        arboles += len(zona["arboles"])//3
        postes += len(zona["postes"])//2

        for banda in zona["bandas"]:
            p = banda["xz"]
            if len(p)%4 or len(p)<8:
                raise ValueError("Faltan secciones en "+zona["nombre"])
            for i in range(4,len(p),4):
                a,b,c,d = [p[j:j+2] for j in (i-4,i-2,i+2,i)]
                def cruz(u,v,w):
                    return (v[0]-u[0])*(w[1]-u[1])-(v[1]-u[1])*(w[0]-u[0])
                q = [cruz(*t) for t in ((a,b,c),(b,c,d),(c,d,a),(d,a,b))]
                if min(q)<=0<=max(q):
                    raise ValueError((zona["nombre"], i, q))
                total += (math.dist(a,d)+math.dist(b,c))/2
    print(f"{total:.1f} m de franjas, {arboles} árboles, {postes} postes")


if __name__=="__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--osm", type=Path, help="Regenerar desde la extracción JSON de OSM")
    args = parser.parse_args()
    datos = generar(args.osm) if args.osm else json.loads(DESTINO.read_text(encoding="utf-8"))
    verificar(datos)
    if not args.osm and datos!=generar():
        raise SystemExit("AcerasIbi.json difiere del trazado y de los nodos de referencia")
    if args.osm:
        lineas = [json.dumps(z, ensure_ascii=False) for z in datos["zonas"]]
        DESTINO.write_text('{"zonas":[\n  '+',\n  '.join(lineas)+'\n]}\n', encoding="utf-8")
