"""Roberto Bernabeu, Defensa. La foto de Formación se usa solo como referencia."""
import numpy as np
from vestuario import body, geometry, neckline, open_collar, ramp, v

p, weights, tri, x, y, z = body(cut=558, shirt=True)
a = abs(x)
# La mandíbula avanza sin arrastrar la garganta ni los laterales del cuello.
jaw = ramp((y-1554)/42)*ramp((1685-y)/52)*ramp((z+8)/58)
p[:, 0] *= 1+.11*jaw
p[:, 2] += 4*jaw
p[:, 1] -= (6+3*ramp(a/42))*jaw
weights = neckline(p, weights, tri, x, y, z)
# Párpado superior algo más abierto y nariz menos afilada.
eyes = ramp((z-48)/25)*ramp((a-10)/13)*ramp((64-a)/16)*ramp((22-abs(y-1695))/12)
p[:,1] += (y-1695)*.17*eyes
p[:,0] *= 1+.13*ramp((z-86)/15)*ramp((32-abs(y-1651))/20)
p[:,1] += 1.5*ramp((z-58)/20)*ramp((21-abs(y-1620))/13)*ramp(a/23)

# Replegar solo la parte del cuero cabelludo cubierta por el gorro.
covered = ramp((y-1723+10*np.sign(x))/47)
p[:,0] *= 1-.17*covered
p[:,1] -= 18*covered
p[:,2] *= 1-.10*covered
# Atlas frontal de la cara. Desplazar la nuca hacia la zona de pelo.
u = 85+np.sign(x)*np.interp(a, [0, 94, 210, 650, 694, 900], [0, 43, 57, 72, 78, 82])
# La distancia angular separa la barba de la nuca y deja libres las orejas.
angle = np.arctan2(a, z+9)
u = np.where(y>1570, 85+angle*24, u)
# Distancia a la abertura continua por pecho, hombros y nuca.
front = ramp((z+17)/70)
neckline = 1524+np.maximum(0, a-52)*.88-142*front*np.clip(1-a/42,0,1)
h = np.where((y>1300)&(y<=1570), 1450+np.clip((p[:, 1]-neckline)*.66,-140,62), y)
# Proyección bajo el mentón. La barba termina antes de la garganta.
h = np.where((y>1570)&(y<1618), 1540+(y-1540)*ramp((z+8)/49), h)
h = np.where((y>1550)&(y<=1570),1510,h)
uv = np.column_stack((u, np.interp(h, [0, 980, 1450, 1775], [1, 68, 110, 240])))
uv[y < 108, 1] = 5
uv[-200:, 1] = np.where(y[-200:] < -6, 2, 5)
old = v["f2"][558:946, 3:].astype(float)
uv[:388] = (old-[219, 234])*2+[211, 130]
inks = """18181a 392921 262d35 343d45 62696a 727979 72818a 454f56
939b97 394449 515653 343a25 777e46 c6aa64 596435 788346
ca916f b57f60 9e6d52 85563e 261b17 392720 482d23 603929
bc765f a65e4c 724335 dac6b3 201716 45291d ead4b2 aa7756
681c21 c42d22 d53822 e5563b 481820 25291b 777947 424e57""".split()
atlas = np.full((256, 256), 4, np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j < 8:
            col = 0 if j < 4 else 1
        elif j < 68:
            col = 2 if j < 66 else 1
        elif j < 140:
            if d >= 77:
                col = 16
            elif d >= 73:
                col = 7
            else:
                col = 16 if j > 110 else 4
        else:
            col = 16
            noise = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            if 159 < j < 181+.021*d*d and d < 34 and j < 202:
                edge = min(181+.021*d*d-j, j-159, 34-d)
                amount = min(1.,edge/5)*(.5+.5*min(1.,d/12))
                col = 18 if amount+.33*noise>.98 else 17 if amount+.35*noise>.37 else 16
            if d < 8 and 180-d*.21 <= j < 183-d*.18:
                col = 18 if noise < .45 else 19
            if d < 7 and 176+d*.12 <= j < 179.5-d*.11:
                col = 24 if j < 178 else 25
            if d < 2 and 171 < j < 173: col = 18
            if j > 234-min(36,.025*d*d) or (31<d<35 and j>201) or (d>53 and j>184+5*np.cos((d-53)/22*np.pi)):
                col = 20
            if d>35 and d<53 and j<216: col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r, c = divmod(i, 8)
    atlas[r*9:r*9+9, 176+c*9:185+c*9] = i
for j in range(100, 160):
    for i in range(177, 247):
        radius = np.hypot(i-211, (j-130)*1.62)
        atlas[j, i] = 30 if np.hypot(i-207, j-132)<2.2 else 28 if radius<5 else 29 if radius<9.5 else 27

parts = geometry(p, weights, tri, uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
# Ceja de arco bajo y pestaña superior continua, sin las púas de la base.
for side in [-1,1]:
    brow = [(9,1712,95,5),(16,1713,93,6),(26,1716,91,6),(36,1718,88,5.6),
            (45,1719,84,5),(53,1718,78,3.8),(60,1715,72,2),(64,1713,65,.4)]
    strip([[vertex((side*w,h+size*k,d+lift),20) for w,h,d,size in brow]
           for k,lift in [(-1,-3),(-.74,1),(.26,2),(.85,1),(1,-4)]])
    edge = [(17,1697,83),(23,1701,83),(29,1704,84),(37,1705,85),
            (44,1704,83),(50,1702,80),(54,1699,75)]
    strip([[vertex((side*w,h+dy,d),21) for w,h,d in edge] for dy in (-1,1)])
# Gorro de cuartel. El pliegue superior se hunde entre las dos costuras.
angles = np.linspace(-np.pi, np.pi, 18, endpoint=False)
rows = []
for height, width, length, shade in [(1720,74,96,14),(1723,83,104,14),
        (1728,84,105,15),(1732,83,104,14),(1786,81,101,14),
        (1810,76,96,14),(1816,69,90,15),(1806,64,84,14),(1817,34,72,14)]:
    row = []
    for t in angles:
        dx, dz = np.sin(t), np.cos(t)
        peak = ramp((height-1740)/65)
        row.append(vertex((width*dx-6*peak, height+16*dz-10*dx+peak*(19*abs(dz)-8*dx-4),
                           length*dz-7), shade))
    rows.append(row)
strip(rows[:6], lambda i: (np.sin(angles[i]), 0, np.cos(angles[i])), True)
strip(rows[5:], (0,1,0), True)
top = vertex((-4,1817,-7), 14)
for i in range(len(angles)):
    face(rows[-1][i-1], rows[-1][i], top, (0,1,0))

# Borla de hilo rojo con nudo, cordón y flecos.
angles = np.linspace(0, 2*np.pi, 10, endpoint=False)
rows = []
for h, r, depth, shade in [(1717,9,112,33),(1737,6,102,33),(1742,7,101,32),
                           (1752,11,100,34),(1763,6,99,33),(1766,3,97,32),(1808,3,93,33),(1844,3,86,33)]:
    rows.append([vertex((r*np.sin(t)-4+max(0,1740-h)*.08, h-(i%3)*3 if h==1717 else h,
                         depth+r*np.cos(t)), shade if h>1737 or i%2 else 32)
                 for i,t in enumerate(angles)])
strip(rows, lambda i: (np.sin(angles[i]), 0, np.cos(angles[i])), True)

# Flecos unidos al nudo, con distinta longitud y tono.
for thread in range(9):
    offset = thread-4
    tuft = []
    for h,spread,depth in [(1738,1,109),(1720,1.8,117),(1714+thread%4,2.4,121)]:
        tuft.append([vertex((offset*spread-4+dx,h,depth-abs(offset)*.62),33 if thread%2 else 34)
                     for dx in (-1.1,1.1)])
    strip(tuft)

# Camisa de cuello abierto, tapeta, botones y dos bolsillos con cartera.
def pockets(side):
    panel([(1284,73,125),(1294,61,137),(1356,61,137)],6,[7]*3,side)
    panel([(1330,97,103),(1341,58,139),(1360,58,139)],10,[5]*3,side)
    panel([(1341,95,101),(1347,95,101)],13,[13]*2,side)


open_collar(parts, pockets=pockets)
panel([(981,-10,10),(1088,-10,10),(1180,-10,10),(1270,-10,10),
       (1350,-10,10),(1405,-10,10)],6,[5]*3)
for h in range(1020,1401,90):
    panel([(h-5,-3,3),(h,-6,6),(h+5,-3,3)],11,[8]*2)
save("Roberto", inks, atlas)
