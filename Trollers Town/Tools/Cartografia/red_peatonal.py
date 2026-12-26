"""Genera los márgenes de los tramos trabajados y abre sus bocacalles."""
import argparse
import json

from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
DESTINO = ROOT / "Trollers Town/Assets/Trollers/Resources/RedPeatonal.json"
# El firme de estas calles sigue las secciones de SueloCasco. Al entrar
# otra calle en la sección se conserva la boca, hasta el borde de la acera.
SECCIONES = {204, 346, 348, 349, 351, 359, 369, 370, 371, 375, 380, 381,
             387, 391, 392, 465, 605, 630, 671, 901}
# Recorridos de sierra, explanadas y caminos sin acera urbana.
EXCLUIR = {330, 331, 333, 394, 708, 711, 784, 993}
# Ya descritos por el plano de la Palla o por el pavimento de las plazas.
PROPIOS = {347, 352, 353, 358, 365, 372, 389, 511, 512}


def simplificar(p):
    if len(p) <= 2:
        return p
    a, b = p[0], p[-1]
    d = b-a
    def distancia(q):
        t = ((q-a)*d.conjugate()).real / abs(d)**2 if d else 0
        return abs(q-a-d*max(0, min(1, t)))
    k = max(range(1, len(p)-1), key=lambda i: distancia(p[i]))
    if distancia(p[k]) < .12:
        return [a, b]
    return simplificar(p[:k+1])[:-1]+simplificar(p[k:])


def generar():
    tramos = json.loads((ROOT / "docs/ibi_progress.json").read_text(encoding="utf-8"))["tramos"]
    puntos = {t["id"]: [complex(x,z) for _,x,z,_ in t["perfil"]] for t in tramos}
    salida = []
    bocas = set()
    for t in tramos:
        i = t["eje"]
        if t["estado"] == "pendiente" or i in EXCLUIR | PROPIOS:
            continue
        if i in SECCIONES:
            for s, vecinos in t["cruces"]:
                _, x, z, _ = min(t["perfil"], key=lambda p: abs(p[0]-s))
                for v in set(vecinos)-SECCIONES-PROPIOS:
                    bocas.add((v,x,z))
            continue
        # En las avenidas dobles se mantiene íntegra la calzada horneada
        # con sus glorietas. Sólo se cubre el suelo urbano sin pavimentar.
        radio = 9 if i == 309 else 8 if "Juan Carlos" in t["via"] else 7
        p = simplificar(puntos[t["id"]])
        for a,b in zip(p, p[1:]):
            if abs(a-b) > .1:
                salida.append((i,0,radio,a,b))
    for i,x,z in sorted(bocas):
        a = complex(x,z)
        for t in tramos:
            if t["eje"] != i:
                continue
            p = puntos[t["id"]]
            for j,q in enumerate(p):
                if abs(a-q) > .05:
                    continue
                for vecinos in (p[j+1:], p[:j][::-1]):
                    b = next((r for r in vecinos if abs(r-a)>3), None)
                    if b is None:
                        continue
                    # La longitud se limita al encuentro dentro de la sección.
                    fin = a+(b-a)/abs(b-a)*min(9.5,abs(vecinos[-1]-a))
                    ancho = 1.92 if x<325 and z<40 else 2.85
                    salida.append((i,ancho,0,a,fin))
    for eje, boca, margen, a, b in salida:
        if abs(b-a) < .1 or (boca and abs(b-a) > 9.501) or bool(boca) == bool(margen):
            raise ValueError(f"Sección inválida del eje {eje} en {a}")
    filas = [dict(eje=i, boca=w, margen=r, ax=round(a.real,3), az=round(a.imag,3),
                  bx=round(b.real,3), bz=round(b.imag,3)) for i,w,r,a,b in salida]
    return '{"tramos":[\n'+',\n'.join(json.dumps(f) for f in filas)+'\n]}\n'


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--generar", action="store_true")
    args = parser.parse_args()
    red = generar()
    if args.generar:
        DESTINO.write_text(red, encoding="utf-8")
    elif DESTINO.read_text(encoding="utf-8") != red:
        raise SystemExit("Regenerar RedPeatonal.json con --generar")
    print(len(json.loads(red)["tramos"]), "secciones y bocacalles")
