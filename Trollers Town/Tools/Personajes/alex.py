"""Alex Moltó, Igualdad. La foto de Formación se usa solo como referencia."""
import numpy as np
from vestuario import body, geometry, neckline, open_collar, ramp, v

p, weights, tri, x, y, z = body(cut=558, shirt=True)
a = abs(x)
# La mandíbula avanza sin arrastrar la garganta ni los laterales del cuello.
jaw = ramp((y-1554)/42)*ramp((1685-y)/52)*ramp((z+8)/58)
p[:, 0] *= 1+.035*jaw
p[:, 2] += 2*jaw
p[:, 1] -= (3+2*ramp(a/42))*jaw
weights = neckline(p, weights, tri, x, y, z)
# Párpado superior más relajado y nariz menos afilada.
eyes = ramp((z-48)/25)*ramp((a-10)/13)*ramp((64-a)/16)*ramp((22-abs(y-1695))/12)
p[:,1] += (1695-y)*.11*eyes
p[:,0] *= 1+.035*ramp((z-86)/15)*ramp((32-abs(y-1651))/20)
p[:,1] += 3*ramp((z-58)/20)*ramp((21-abs(y-1620))/13)*ramp(a/23)

# Replegar solo la parte del cuero cabelludo cubierta por los rizos.
covered = ramp((y-1738)/47)
p[:,0] *= 1-.08*covered
p[:,1] -= 9*covered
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
inks = """18181a 392921 262d35 343d45 19171c 201e24 2e2a31 100f15
47424a cfbfb4 76665f 343a25 777e46 c6aa64 596435 788346
e3a58b cf907a ae715f 895944 331e1a 482621 62362a 774536
cf7d71 aa5750 724335 dac6b3 201716 45291d ead4b2 aa7756
291717 361c19 44231c 522b20 623525 74432e 834f37 965b40""".split()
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
            if 159 < j < 170+.023*d*d and d < 34 and j < 202:
                edge = min(170+.023*d*d-j, j-159, 34-d)
                amount = min(1.,edge/5)*(.5+.5*min(1.,d/12))
                col = 18 if amount+.33*noise>1.17 else 17 if amount+.35*noise>.76 else 16
            if d < 8 and 180-d*.21 <= j < 183-d*.18:
                col = 17 if noise < .18 else 16
            if d < 10 and 176+d*.12 <= j < 179.5+d*.08:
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
open_collar(parts)
panel([(981,-10,10),(1088,-10,10),(1180,-10,10),(1270,-10,10),
       (1350,-10,10),(1405,-10,10)],6,[5]*3)
for h in range(1020,1401,90):
    panel([(h-5,-3,3),(h,-6,6),(h+5,-3,3)],11,[8]*2)
# Ondulaciones pequeñas en el atlas y volumen de los mechones en la malla.
for j in range(169,256):
    for i in range(176,256):
        wave = i+2.6*np.sin(j*.42+i*.18)+1.2*np.sin(j*.88)
        value = 35+1.6*np.sin(wave*1.6)+np.sin(wave*.57)+.9*np.cos(3*i+j)
        atlas[j,i] = int(np.clip(value,32,39))


def lock(w,h,d,u,v):
    # Disminuir la influencia de la cabeza al llegar a los hombros.
    amount = int(255*ramp((1650-h)/171))
    weights = [5,3,amount] if amount<=127 else [3,5,255-amount]
    return vertex((w,h,d),(u,v),weights)


# De la coronilla a la nuca, dejando una abertura alrededor de la cara.
angles = np.arange(24)*np.pi/12
rows = []
for k,(height,width,length) in enumerate([(1722,99,117),(1753,96,113),
        (1788,80,95),(1810,54,65),(1821,27,34)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        bump = 5*np.sin(t*7+k*1.9)+3*np.cos(t*11-k)
        h = height+bump+max(0,dz)**3*(35-8*k)+dx*6
        row.append(lock((width+bump)*dx,h,(length+bump)*dz-15,
                        179+6*min(i,24-i),211+k*9))
    rows.append(row)
strip(rows[:3],lambda i:(np.sin(angles[i]),.4,np.cos(angles[i])),True)
strip(rows[2:],(0,1,0),True)
top = lock(3,1827,-16,212,251)
for i in range(24):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

back = [rows[0][3:22]]
for k,(height,width,length,depth) in enumerate([(1693,100,121,-22),
        (1654,105,126,-30),(1616,111,131,-36),(1574,120,139,-46),
        (1530,127,150,-51),(1488,137,123,-82),(1434,133,91,-112),
        (1379,118,62,-134),(1344,104,34,-149)]):
    row = []
    for i in range(3,22):
        t = angles[i]
        wave = 7*np.sin(i*2.7+k*2)+5*np.cos(i*4.3-k*.8)
        dz = np.cos(t)
        h = height+wave+max(0,dz)*max(0,1540-height)*.55
        w = (width+wave)*np.sin(t)
        if i>=20:
            w -= 11*ramp((1750-h)/60)
        row.append(lock(w,h,depth+(length+wave)*dz,
                        179+6*min(i,24-i),206-4*k))
    back.append(row)
strip(back,lambda i:(np.sin(angles[i+3]),0,np.cos(angles[i+3])))
# Cerrar los bordes de la melena contra la nuca.
for idx,side in [(0,1),(-1,-1)]:
    edge = [row[idx] for row in back]
    lining = [lock(positions[q][0]*.79,positions[q][1],positions[q][2]-69,182,196) for q in edge]
    strip([edge,lining],(-side,0,1))

# Rizos desiguales sobre un hombro y recogidos detrás del otro.
for n,(side,end,offset,radius) in enumerate([(1,1280,0,24),(1,1326,27,22),
        (1,1375,48,18),(1,1380,-14,18),(-1,1440,9,24),(-1,1420,28,21),
        (1,1440,12,26)]):
    rows = []
    for k,h in enumerate(np.linspace(1780,end,11)):
        t = k/10
        bend = ramp((1640-h)/260)
        phase = 2.21*k+n*1.72
        w = 46+51*ramp((1800-h)/138)+offset*ramp((1750-h)/240)+6*np.sin(phase)
        d = 39+7*np.cos(phase)-offset*.46
        d += 84*bend if side>0 else -105*ramp((1740-h)/186)
        if n==6:
            d -= 35
        size = radius*(1.19+.12*np.cos(phase))*ramp((1830-h)/90)*(1-.94*t**9)
        rows.append([lock(side*w+size*np.sin(a),h+4*np.sin(a+phase),
                          d+size*np.cos(a),181+10*n+4*j,250-7*k)
                     for j,a in enumerate(np.arange(4)*np.pi/2)])
    strip(rows,lambda i:(np.sin(i*np.pi/2-.785),0,np.cos(i*np.pi/2-.785)),True)

# Pendiente en la oreja izquierda.
strip([[vertex((-86+rad*np.sin(t),h,23+rad*np.cos(t)),ink)
        for t in np.arange(5)*np.pi*.4]
       for h,rad,ink in [(1650,2,10),(1645,3,9),(1640,1.3,10),(1606,1.4,9),(1602,2,10)]],
      lambda i:(np.sin((i-.5)*np.pi*.4),0,np.cos((i-.5)*np.pi*.4)),True)
save("Alex",inks,atlas)
