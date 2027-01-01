"""Patrones compartidos de las skins LIM1. Medidas en milímetros en pose T."""
import struct
from pathlib import Path

import numpy as np


resources = Path(__file__).resolve().parents[2] / "Assets/Trollers/Resources"
src = (resources / "Anatomia.bytes").read_bytes()
magic, nv, nf = struct.unpack_from("<4sHH", src)
if (magic, nv, nf) != (b"UAL3", 7433, 14710):
    raise ValueError("Revisar el corte facial y el calzado de la base masculina")
v = np.frombuffer(src, "(3,)i2,(3,)i1,(5,)u1", nv, 320)
base_tri = np.frombuffer(src, "<u2", nf*3, 320+14*nv).reshape(-1, 3).astype(int)

def ramp(t):
    t = np.clip(t, 0, 1)
    return t*t*(3-2*t)



def body(cut=0, shirt=False):
    if np.any((base_tri.min(1) < cut) & (base_tri.max(1) >= cut)):
        raise ValueError("La base ha cambiado de topología")
    p = v["f0"][cut:]*.1
    weights = v["f2"][cut:, :3]
    tri = base_tri[base_tri.min(1) >= cut]-cut
    x, y, z = p.T.copy()
    a = abs(x)


    # Patrones en pose T. Proyectar sobre secciones de tela independientes
    # del volumen muscular. Fundir en las uniones y conservar manos y zapatos.
    def pattern(axis, knots):
        return [np.interp(axis, knots[0], row) for row in knots[1:]]


    def envelope(i, j, cx, cy, rx, ry, blend, power=2.2):
        dx, dy = p[:, i]-cx, p[:, j]-cy
        radius = ((abs(dx)/rx)**power+(abs(dy)/ry)**power)**(1/power)
        scale = (1/np.maximum(radius, .35)-1)*blend
        p[:, i] += dx*scale
        p[:, j] += dy*scale


    # Pantalón recto con una ligera reducción desde el muslo hasta el zapato.
    axis, depth, width, thick = pattern(y, [
        [120, 330, 540, 690, 835], [120, 119, 115, 110, 102],
        [-86, -75, -45, -32, -25], [65, 69, 75, 84, 93], [80, 83, 87, 94, 103]])
    leg = ramp((y-102)/46)*ramp((875-y)/95)
    envelope(0, 2, np.sign(x)*axis, depth, width, thick, leg)
    p[:, 1] -= 29*np.exp(-((y-164)/45)**2)
    p[-200:] = np.column_stack((x, y, z))[-200:]

    # Cintura apenas entallada. Evitar la hendidura de la columna.
    width, thick, depth = pattern(y, [
        [890, 1000, 1150, 1290, 1360, 1440, 1510],
        [185, 181, 176, 182, 191, 196, 158],
        [140, 142, 139, 137, 131, 117, 92],
        [-20, -14, -6, -6, -13, -32, -46]])
    coat = ramp((y-856)/110)*ramp((1520-y)/90)*ramp((230-a)/55)
    envelope(0, 2, 0, depth, width, thick, coat, 2.45)

    # Copa de la manga y caída continua hasta el puño.
    height, depth, width, thick = pattern(a, [
        [175, 227, 300, 438, 575, 651, 685],
        [1431, 1429, 1422, 1421, 1426, 1430, 1432],
        [-63, -70, -71, -72, -70, -66, -65],
        [84, 76, 72, 66, 57, 48, 41], [82, 76, 71, 66, 56, 47, 40]])
    sleeve = ramp((a-171)/70)*ramp((692-a)/32)*ramp((y-1290)/56)
    envelope(1, 2, height, depth, width, thick, sleeve)
    # Suavizar las transiciones en la sisa y en el codo.
    neighbors = np.concatenate([tri, tri[:, ::-1]])
    src_id, dst_id = neighbors[:, :2].T
    count = np.maximum(1, np.bincount(src_id, minlength=len(p)))
    soft = (.39*ramp((a-124)/78)*ramp((680-a)/65)*ramp((y-1250)/100))
    for _ in range(3):
        avg = np.zeros_like(p)
        np.add.at(avg, src_id, p[dst_id])
        p += (avg/count[:, None]-p)*soft[:, None]
    # Afinar la nuca y bajar la pendiente del trapecio sin mover la mandíbula.
    neck = ramp((y-1470)/74)*ramp((1622-y)/53)*ramp((169-a)/59)*ramp((56-z)/35)
    p[:, 0] *= 1-.39*neck
    p[:, 2] -= .26*neck*(z+39)
    p[:, 1] -= 18*ramp((y-1460)/74)*ramp((1590-y)/56)*ramp((a-45)/58)*ramp((200-a)/70)

    # Transición continua de la base del cuello hacia la mandíbula.
    throat = ramp((y-1514)/35)*ramp((1607-y)/41)*ramp((48-z)/29)*ramp((129-a)/36)
    envelope(0, 2, 0, -40, 50+6*ramp((y-1560)/44), 53, throat*.40, 2.05)
    for _ in range(3):
        avg = np.zeros_like(p)
        np.add.at(avg, src_id, p[dst_id])
        p += (avg/count[:, None]-p)*(.44*throat[:, None])

    # Pliegues suaves de compresión, horneados con las normales de la prenda.
    def crease(t, center, size):
        d = (t-center)/size
        return np.exp(-d*d)-.62*np.exp(-(d-1.25)**2)


    fold = (9*crease(a+.32*(z+70), 407, 21)-4*crease(a-.26*(z+70), 469, 19)
            +3*crease(a+.2*(y-1425), 605, 15))*sleeve
    p[:, 1] += fold*(p[:, 1]-height)/68
    p[:, 2] += fold*(p[:, 2]-depth)/65
    fold = (9*crease(y+.28*(a-115), 174, 18)+4*crease(y-.33*(a-115), 226, 19)
            +5*crease(y+.52*(a-115), 510, 25)*ramp((-z+30)/110))*leg
    p[:, 0] += fold*(p[:, 0]-np.sign(x)*axis)/75
    p[:, 2] += fold*(p[:, 2]+65)/85
    tension = 6*crease(y-.49*a, 1114, 17)-3*crease(y+.37*a, 1128, 15)
    p[:, 2] += tension*coat*ramp((z+15)/65)*ramp(a/70)
    if shirt:
        # Menos holgura en el cuerpo y más caída en la manga de la camisa.
        p[:, 0] *= 1-.045*coat
        p[:, 2] -= .065*coat*(p[:, 2]+12)
        p[:, 1] += .055*sleeve*(p[:, 1]-height)
    return p, weights, tri, x, y, z

def geometry(p, weights, tri, uv, skeleton=src[8:320]):
    positions = p[:-200].tolist()
    skin = weights[:-200].tolist()
    coords = uv[:-200].tolist()
    faces = []

    def vertex(point, ink, bone=5):
        positions.append(point)
        if isinstance(ink, int):
            coords.append((180+9*(ink % 8), 4+9*(ink//8)))
        else:
            coords.append(ink)
        skin.append([bone, 0, 0] if isinstance(bone, int) else bone)
        return len(positions)-1


    def face(a, b, c, normal):
        va, vb, vc = (np.array(positions[k]) for k in (a, b, c))
        if np.dot(np.cross(vb-va, vc-va), normal) < 0:
            b, c = c, b
        faces.append([a, b, c])


    def strip(rows, normal=(0, 0, 1), loop=False):
        for prev, row in zip(rows, rows[1:]):
            for i in range(0 if loop else 1, len(row)):
                n = normal(i) if callable(normal) else normal
                face(prev[i-1], prev[i], row[i], n)
                face(row[i], row[i-1], prev[i-1], n)


    # Proyectar camisa, corbata y solapas sobre el tórax y heredar los pesos
    # de los triángulos de debajo. Evita piezas rígidas flotando al girar.
    chest = tri[(p[tri, 1].min(1) > 875) & (p[tri, 1].max(1) < 1578) & (p[tri, 2].max(1) > 0)]
    A, B, C = p[chest].transpose(1, 0, 2)
    ab, ac = B-A, C-A
    det = ab[:, 0]*ac[:, 1]-ab[:, 1]*ac[:, 0]
    det[abs(det) < 1e-8] = np.nan


    def tailor(x, y, depth, ink):
        r = ((x-A[:, 0])*ac[:, 1]-(y-A[:, 1])*ac[:, 0])/det
        t = ((y-A[:, 1])*ab[:, 0]-(x-A[:, 0])*ab[:, 1])/det
        d = np.where((r >= -1e-6) & (t >= -1e-6) & (r+t <= 1.000001),
                     A[:, 2]+r*ab[:, 2]+t*ac[:, 2], -999)
        k = d.argmax()
        if d[k] < -45:
            raise ValueError(f"Fuera del pecho: {x}, {y}")
        blend = np.zeros(24)
        for idx, w in zip(chest[k], [1-r[k]-t[k], r[k], t[k]]):
            one, two, amount = weights[idx]
            blend[one] += w*(1-amount/255)
            blend[two] += w*amount/255
        first, second = np.argsort(-blend)[:2]
        ratio = int(round(255*blend[second]/(blend[first]+blend[second])))
        # Cerrar la pechera sobre la garganta al inclinar la cabeza.
        depth += 7*ramp((y-1470)/42)*ramp((75-abs(x))/35)
        return vertex((x, y, d[k]+depth), ink, [first, second, ratio])


    def panel(lines, depth, cols, side=1):
        rows = [[tailor(side*x, y, depth, c) for x, c in zip(np.linspace(l, r, len(cols)), cols)]
                for y, l, r in lines]
        strip(rows)
        # Volver al pecho en los cantos largos visibles de perfil.
        if len(lines) > 3:
            for i, direction in [(0, -side), (-1, side)]:
                edge = [row[i] for row in rows]
                back = [vertex(np.subtract(positions[k], [0, 0, depth+1]), coords[k], skin[k]) for k in edge]
                strip([edge, back], (direction, 0, 0))


    def save(name, inks, atlas):
        nonlocal tri
        # Guardar la geometría cuantizada con la distribución UAL3. Reusar los
        # huesos y clips de Anatomia. La última parte contiene el atlas indexado.
        tri[tri >= len(p)-200] += len(positions)-(len(p)-200)
        tri = np.vstack((tri, faces))
        positions.extend(p[-200:])
        skin.extend(weights[-200:])
        coords.extend(uv[-200:])
        points = np.asarray(positions)
        if len(points) > 8000 or len(tri) > 15500:
            raise ValueError(f"Presupuesto excedido: {len(points)}, {len(tri)}")
        normals = np.zeros_like(points)
        a, b, c = points[tri].transpose(1, 0, 2)
        for ids in tri.T:
            np.add.at(normals, ids, np.cross(b-a, c-a))
        normals /= np.maximum(1e-10, np.linalg.norm(normals, axis=1, keepdims=True))
        records = np.column_stack((points*10, normals*127, skin, coords))
        with (resources / (name+".bytes")).open("wb") as out:
            out.write(struct.pack("<4sHH", b"LIM1", len(points), len(tri)))
            out.write(skeleton)
            for row in np.rint(records).astype(int):
                out.write(struct.pack("<3h3b5B", *row))
            out.write(tri.astype("<u2").tobytes())
            out.write(bytes([len(inks)]))
            out.write(bytes.fromhex("".join(inks)))
            out.write(atlas.tobytes())
        print(f"{name} · {len(points)} vértices · {len(tri)} triángulos")

    return vertex, face, strip, tailor, panel, positions, faces, skin, save


def jacket(parts, cloth=lambda x, y, ink: ink):
    """Pechera, solapas y cuello compartidos por las americanas de Formación."""
    vertex, _, strip, tailor, panel, positions, _, skin, _ = parts
    # La camisa se recoge bajo el cuello. Las solapas tienen una vuelta
    # redondeada en el lado interior y un canto fino hacia el bolsillo.
    levels = [1210, 1250, 1290, 1330, 1370, 1410, 1430, 1450, 1470, 1490, 1507]
    panel([(h, -w, w) for h, w in zip(levels, [4, 22, 40, 54, 68, 78, 82, 86, 88, 82, 56])],
          7, [8]*7)


    def lapel(lines, side):
        rows = []
        for h, inner, outer, rise in lines:
            row = []
            for f, lift, tone in [(0, 0, 0), (.13, 4, 2), (.48, 2, 4), (.94, -2, 5), (1, -3, 7)]:
                row.append(tailor(side*(inner+f*(outer-inner)), h, rise+lift, (179+tone*6, 76)))
            rows.append(row)
        strip(rows)
        for i, direction in [(0, -side), (-1, side)]:
            edge = [row[i] for row in rows]
            back = [vertex(np.subtract(positions[k], [0, 0, line[3]+2]), (220, 76), skin[k])
                    for k, line in zip(edge, lines)]
            strip([edge, back], (direction, 0, 0))


    for side in [-1, 1]:
        lapel([(1186, 0, 4, 10), (1210, 5, 24, 11), (1250, 19, 51, 12),
               (1290, 33, 72, 13), (1330, 46, 94, 14), (1370, 58, 114, 15),
               (1410, 69, 132, 16), (1434, 75, 145, 17), (1444, 77, 104, 16)], side)
        lapel([(1441, 74, 84, 19), (1447, 72, 99, 18), (1462, 68, 126, 16),
               (1478, 61, 110, 15), (1495, 55, 85, 14), (1508, 47, 55, 12)], side)

    # Pie de cuello continuo con un borde doblado sobre la garganta.
    angles = np.linspace(-np.pi, np.pi, 24, endpoint=False)
    collar = []
    for height, width, length, drop, ink in [(1505, 88, 85, 24, 9), (1515, 85, 83, 24, 8),
                                             (1544, 65, 66, 26, 8), (1543, 54, 56, 27, 8),
                                             (1531, 38, 38, 26, 9)]:
        collar.append([vertex((width*np.sin(t), height-drop*max(0, np.cos(t))**2,
                               -47+length*np.cos(t)+17*max(0, np.cos(t))**4),
                              cloth(width*np.sin(t), height, ink), [4, 3, 108]) for t in angles])
    strip(collar[:3], lambda i: (np.sin(angles[i]), 0, np.cos(angles[i])), True)
    strip(collar[2:], (0, 1, 0), True)
    for side in [-1, 1]:
        # Puntas unidas a la banda y por delante de la pechera.
        rows = []
        for h, inner, outer, front, back in [(1459, 50, 52, 104, 103), (1474, 37, 58, 95, 83),
                                             (1491, 24, 63, 79, 56), (1507, 21, 64, 59, 33),
                                             (1519, 18, 60, 37, 8), (1529, 41, 54, 13, 2)]:
            rows.append([vertex((side*(inner+f*(outer-inner)), h, front+f*(back-front)+5*np.sin(np.pi*f)),
                                cloth(inner+f*(outer-inner), h, 8), [3, 4, int(105*ramp((h-1448)/74))]) for f in (0, .33, .77, 1)])
        strip(rows)
        for i, direction in [(0, -side), (-1, side)]:
            edge = [row[i] for row in rows]
            strip([edge, [vertex(np.subtract(positions[k], [0, 0, 5]), 9, skin[k]) for k in edge]],
                  (direction, 0, 0))


def neckline(p, weights, tri, x, y, z):
    a = abs(x)
    # Suavizar el quiebro de la nuca y dar continuidad al esternocleidomastoideo.
    neck = ramp((y-1482)/54)*ramp((1627-y)/50)*ramp((48-z)/35)*ramp((127-a)/50)
    t = np.arctan2(p[:, 0], p[:, 2]+39)
    span = 50+12*ramp((1560-y)/55)+4*ramp((y-1560)/60)
    p[:, 0] += (span*np.sin(t)-p[:, 0])*neck*.86
    p[:, 2] += (-38+58*np.cos(t)-p[:, 2])*neck*.77
    p[:, 2] += 5*ramp((-z-45)/36)*ramp((y-1550)/50)*ramp((1690-y)/55)
    neighbors = np.vstack((tri,tri[:,::-1]))
    i, j = neighbors[:,:2].T
    count = np.maximum(1,np.bincount(i,minlength=len(p)))
    for _ in range(4):
        avg = np.zeros_like(p)
        np.add.at(avg,i,p[j])
        p += (avg/count[:,None]-p)*(.53*neck[:,None])
    # La base atlética arrastra la nuca con las clavículas al bajar los brazos.
    # Repartirla entre pecho, cuello y cabeza por altura, con dos pesos.
    nape = ramp((-z+12)/45)*ramp((y-1555)/52)*ramp((1665-y)/48)*ramp((80-a)/21)
    p[:,0] *= 1-.135*nape
    p[:,2] += 4*nape
    weights = weights.copy()
    for k in np.flatnonzero((y>1510)&(y<1650)&(a<87)&(z<32)):
        low = 3 if y[k]<1565 else 4
        blend = ramp((y[k]-1510)/55) if low==3 else ramp((y[k]-1565)/85)
        amount = round(255*blend)
        weights[k] = (low,low+1,amount) if amount<128 else (low+1,low,255-amount)
    return weights


def open_collar(parts, fabric=None, pockets=None):
    """Cuello camisero abierto con tejido y bolsillos opcionales."""
    vertex, face, strip, tailor, panel, positions, _, skin, _ = parts
    # Cuello vuelto. Cada punta comparte el borde delantero con la banda.
    for side in [-1,1]:
        # Desde la nuca hasta el costado, cinco líneas de costura y doblez.
        sections = []
        for t in np.linspace(np.pi,1.42,12):
            sections.append([(w*np.sin(t),h,-43+r*np.cos(t)) for w,h,r in
                             [(98,1492,94),(97,1499,91),(76,1540,80),(70,1545,75),(47,1541,50)]])
        # La costura inferior baja hasta el pico mientras la superior rodea la garganta.
        sections.extend([
            [(102,1483,1),(100,1490,2),(72,1537,-1),(67,1542,-5),(45,1538,-16)],
            [(103,1473,36),(101,1479,37),(65,1532,13),(61,1538,10),(41,1533,-4)],
            [(101,1461,65),(99,1467,67),(56,1528,25),(53,1532,22),(35,1528,5)],
            [(97,1450,91),(94,1455,93),(46,1520,39),(44,1525,35),(30,1521,11)],
            [(91,1440,106),(87,1444,108),(34,1511,53),(32,1516,47),(25,1513,21)],
            [(85,1435,111),(82,1439,113),(26,1501,68),(24,1506,65),(24,1504,34)]])
        rows = []
        for n,section in enumerate(sections):
            row = []
            for k,(w,h,d) in enumerate(section):
                bone = [3,4,int(124*ramp((h-1440)/94))]
                shade = fabric(n, k) if fabric else [7,5,5,6,7][k]
                if n >= 14 and k < 2:
                    row.append(tailor(side*w,h,5+3*k,shade))
                else:
                    row.append(vertex((side*w,h,d),shade,bone))
            rows.append(row)
        def outward(i):
            t = np.interp(i,[0,11,15,17],[np.pi,1.42,.51,0])
            return (side*np.sin(t),.27,np.cos(t))
        strip(list(zip(*rows))[:4],outward)
        strip(list(zip(*rows))[3:],(0,1,0))
        # El revés llega hasta el pecho en las vistas de tres cuartos.
        hem = [row[0] for row in rows[14:]]
        lining = [vertex(np.subtract(positions[k],[0,0,10]),7,skin[k]) for k in hem]
        strip([hem,lining],(side,-1,0))
        edge = rows[-1][:4]
        inside = [lining[-1]]
        for k in edge[1:]:
            w,h,d = positions[k]
            inside.append(tailor(w,h,-2,7))
        strip([edge,inside],(-side,-.5,.1))
        face(edge[-1],inside[-1],rows[-1][-1],(0,1,0))
        panel([(1389,0,14),(1430,12,31),(1460,19,48),(1490,23,51),(1506,23,48)],9,[5]*3,side)
        if pockets:
            pockets(side)


def cuffs(parts, p, weights, idx, cloth):
    """Dobladillos de manga corta en la base masculina."""
    vertex, _, strip, *_ = parts
    # Dobladillo con vuelta interior. Tomar los dos pesos del brazo más
    # cercano para que la costura siga el hombro al levantar la mano.
    for side in (-1,1):
        angles = np.arange(20)*np.pi/10
        cuff = []
        candidates = idx[abs(p[idx,0]-side*345)<70]
        for distance,radius in [(316,76),(332,81),(350,81),(351,75),(345,55)]:
            row = []
            for t in angles:
                point = (side*distance,1422+radius*np.sin(t),-71+radius*np.cos(t))
                nearest = candidates[np.argmin(np.sum((p[candidates]-point)**2,axis=1))]
                row.append(vertex(point,cloth(radius*np.sin(t)),weights[nearest]))
            cuff.append(row)
        strip(cuff[:3],lambda i:(0,np.sin(angles[i]),np.cos(angles[i])),True)
        strip(cuff[2:],(side,0,0),True)


def short_hair_and_brows(parts, atlas):
    """Cejas, párpados y base de pelo corto. Reservar las tintas 20 a 23."""
    vertex, face, strip, *_ = parts
    for side in (-1,1):
        brow = [(9,1714,95,3),(18,1715,94,5),(34,1718,90,5),
                (44,1719,85,4),(54,1717,77,3),(64,1713,66,.5)]
        strip([[vertex((side*w,h+k*size,d+lift),21) for w,h,d,size in brow]
               for k,lift in [(-1,-2),(-.6,2),(.6,2),(1,-3)]])
        edge = [(17,1697,83),(23,1701,83),(29,1704,84),(37,1705,85),
                (44,1704,83),(50,1702,80),(54,1699,75)]
        strip([[vertex((side*w,h+dy,d),20) for w,h,d in edge] for dy in (-1,1)])

    # Pelo corto peinado hacia un lado. Estrías en la dirección del peinado.
    for j in range(171,253):
        for i in range(176,256):
            wave = np.sin(i*2.7+j*.32)+.6*np.cos(i*1.1+j*.29)+.4*np.sin(j*3+i)
            atlas[j,i] = int(np.clip(21+wave,20,23))
    angles = np.linspace(-np.pi,np.pi,25)
    rows = []
    for k,(height,w,l) in enumerate([(1721,61,75),(1742,75,94),(1761,78,99),
                                     (1780,70,89),(1793,55,72),(1802,30,42)]):
        row = []
        for i,t in enumerate(angles):
            dx,dz = np.sin(t),np.cos(t)
            bump = 2*np.sin(t*7+k*1.6)+1.4*np.cos(11*t-k)
            h = height+bump+max(0,dz)*(17-2*k)-dx*5
            row.append(vertex(((w+bump)*dx-1.6*k,h,(l+bump-16*max(0,-dz)**2)*dz-6),
                              (178+abs(i%12-6)*12,174+14*k)))
        rows.append(row)
    strip(rows[:3],lambda i:(np.sin(angles[i]),.3,np.cos(angles[i])))
    strip(rows[2:],(0,1,0))
    top = vertex((-10,1806,-5),(215,248))
    for i in range(1,len(angles)):
        face(rows[-1][i-1],rows[-1][i],top,(0,1,0))


def t_shirt(cut=558):
    """Base de manga corta con brazos descubiertos y corte facial opcional."""
    p, weights, tri, x, y, z = body(cut=cut, shirt=True)
    a = abs(x)
    weights = neckline(p, weights, tri, x, y, z)
    arm = ramp((a-330)/45)
    p += arm[:,None]*(np.column_stack((x,y,z))-p)
    hem = ramp((a-221)/75)*ramp((360-a)/28)
    p[:,1] += .115*hem*(p[:,1]-1424)
    p[:,2] += .14*hem*(p[:,2]+71)
    return p, weights, tri, x, y, z


def hood(parts):
    vertex, _, strip, _, _, positions, *_ = parts
    # Capucha recogida, vuelta interior y pliegues cruzados delante.
    angles = np.arange(24)*np.pi/12
    rows = []
    for front,back,width,length,shade in [
            (1397,1332,117,166,6),(1414,1380,139,184,5),(1425,1465,142,182,4),
            (1432,1514,130,170,5),(1428,1537,126,161,6),(1446,1557,129,161,5),
            (1460,1576,122,153,4),(1469,1579,111,144,5),(1464,1567,103,135,6),
            (1466,1529,81,116,7),(1480,1501,52,79,7)]:
        row = []
        for t in angles:
            dx,dz = np.sin(t),np.cos(t)
            h = front+(back-front)*(.5-.5*dz)+9*np.sin(2*t+.025*front)
            depth = -39+length*dz+7*max(0,dz)**5
            row.append(vertex((width*dx,h,depth),shade,[3,4,int(55*ramp((h-1480)/92))]))
        rows.append(row)
    for k in range(len(rows)-1):
        def outward(i):
            t = angles[i]-np.pi/24
            dx,dy,dz = np.subtract(positions[rows[k+1][i]],positions[rows[k][i]])
            return (dy*np.sin(t),-dx*np.sin(t)-dz*np.cos(t),dy*np.cos(t))
        strip(rows[k:k+2],outward,True)


# Montura en sección triangular, sin lentes transparentes ni segunda pasada.
def frame_wire(parts, path, radius, axis=(0,0,1), closed=False, dark=False):
    vertex, _, strip, _, _, positions, *_ = parts
    points = np.array(path,float)
    rings = []
    for i,point in enumerate(points):
        tangent = points[(i+1)%len(points)]-points[i-1]
        if not closed and i in (0,len(points)-1):
            tangent = points[1]-points[0] if i==0 else points[-1]-points[-2]
        tangent /= np.linalg.norm(tangent)
        u = np.cross(tangent,axis)
        u /= np.linalg.norm(u)
        vdir = np.cross(u,tangent)
        rings.append([vertex(point+radius*(u*np.sin(t)+vdir*np.cos(t)),ink)
                      for t,ink in zip((0,2.094,-2.094),(33,32,32) if dark else (38,36,37))])
    for i in range(0 if closed else 1,len(points)):
        mid = (points[i-1]+points[i])*.5
        strip([rings[i-1],rings[i]],
              lambda j:np.add(positions[rings[i][j]],positions[rings[i-1][j-1]])-2*mid,True)
