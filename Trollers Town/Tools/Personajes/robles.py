"""Carlos Robles. Camisa y gafas de Formación, rostro revisado con varias referencias."""
import numpy as np
from vestuario import body, cuffs, geometry, neckline, open_collar, ramp

# El cristal opaco sustituye las piezas oculares tapadas por la montura.
p, weights, tri, x, y, z = body(cut=946, shirt=True)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)
# Tronco más recto y ancho en la cintura. El antebrazo recupera la anatomía
# original desde el borde de la manga hasta la mano.
trunk = ramp((y-862)/125)*ramp((1480-y)/230)*ramp((226-a)/54)
p[:,0] *= 1+.115*trunk
p[:,2] += .11*trunk*(p[:,2]+10)
arm = ramp((a-330)/45)
p += arm[:,None]*(np.column_stack((x,y,z))-p)
hem = ramp((a-221)/75)*ramp((360-a)/28)
p[:,1] += .115*hem*(p[:,1]-1424)
p[:,2] += .14*hem*(p[:,2]+71)
# Cabeza de Carlos en milímetros. Conservar la garganta y la montura.
front = ramp((z+19)/50)
jaw = ramp((y-1562)/24)*ramp((1657-y)/46)*front
# El mentón se ensancha antes del ángulo mandibular.
p[:,0] *= 1+jaw*np.interp(y,[1570,1590,1607,1625,1657],[.23,.27,.21,.115,.04])
p[:,2] += (6+8*ramp(a/38))*jaw
p[:,1] -= (4+4*ramp(a/40))*jaw
cheek = np.exp(-((y-1654)/34)**2-((a-47)/27)**2)*front
p[:,2] += 9*cheek
p[:,0] += 9*np.sign(x)*cheek

# Puente más recto, punta redondeada y aletas marcadas.
nose = ramp((z-83)/16)*ramp((34-abs(y-1651))/23)
p[:,0] *= 1+.145*nose
p[:,1] -= nose
p[:,2] -= 2*nose
p[:,2] += 3*np.exp(-((a-16)/8)**2-((y-1648)/6)**2)*front

# Sonrisa cerrada con una comisura algo más alta.
lips = ramp((z-58)/18)*ramp((23-abs(y-1622))/14)*ramp((43-a)/17)
p[:,0] += .10*x*lips
p[:,1] += (7.8+2.35*np.sign(x))*lips*ramp(a/26)
p[:,2] -= 3*lips*ramp(a/28)
p[:,1] += 2.3*lips*(1-ramp(a/13))
# Recoger el cuero cabelludo bajo el corte corto.
cap = ramp((y-1732)/54)
p[:,1] -= 14*cap
p[:,0] *= 1-.075*cap
p[:,2] *= 1-.075*cap
p[:,2] += 9*ramp((-z-49)/37)*ramp((y-1620)/87)

# La trama cambia de eje sobre el hombro para seguir la caída de la manga.
u = 85+.345*p[:,0]
front = ramp((z+17)/70)
opening = 1523+np.maximum(0,a-51)*1.1-137*front*np.clip(1-a/41,0,1)
h = np.interp(y,[0,944,1380,1550,1775],[1,60,90,145,240])
h = np.where((y>1300)&(y<=1570),110+np.clip((p[:,1]-opening)*.44,-24,24),h)
h = np.where((y>1545)&(y<=1570),133,h)
# Proyección simétrica con mayor resolución alrededor de boca y nariz.
# La franja inferior conserva las UV de la camisa y de los puños.
angles_uv = [0,.32,.78,1.35,1.88,np.pi]
cols = [3,52,93,125,144,167]
heights = [1570,1595,1615,1642,1662,1718,1775,1811]
rows_uv = [138,150,169,200,211,230,249,254]
head = y>1570
u[head] = np.interp(np.arctan2(a[head],z[head]+9),angles_uv,cols)
h[head] = np.interp(y[head],heights,rows_uv)
under = head & (y<1620)
h[under] = 138+(h[under]-138)*ramp((z[under]+5)/55)
ear = (a>75)&(z<0)&(y>1630)&(y<1719)
u[ear],h[ear] = 136,220
uv = np.column_stack((np.clip(u,1,169),h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
inks = """101219 3a302a 263142 333b4b 95bbbc 142144 25365b 0e1a34
f1f3eb cadadd 709e9e 578384 967549 c4a16d 313539 232632
cc916f ba8061 9d7056 805e4b 231c19 30251f 48372b 6c513f
b4755c 8c4c3f 673b34 694e3e 171616 3b3028 523e32 96674d
211918 382921 523b2b 131416 1d2022 29282a b99970 545051""".split()
atlas = np.full((256,256),3,np.uint8)
# Repetición azul, blanco y verde agua con dos filetes finos.
colors = [8]*7+[4]*2+[8]+[4]*10+[5]+[4]*2+[5]*10+[8]+[5]+[8]*2
for j in range(136):
    for i in range(171):
        if j<8:
            col = 0 if j<4 else 1
        elif j<60:
            col = 2
        elif j<110:
            col = colors[(i-82)%len(colors)]
        else:
            col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(80,161):
    for i in range(176,256):
        t = j+.18*(i-214)
        atlas[j,i] = 37 if 129<t<131 else 36 if t>=128 else 35 if t>103 else 32
atlas[53:64,176:252] = 5
atlas[53:64,186:189] = 8
atlas[53:64,214:222] = 8
atlas[53:64,222:230] = 4
atlas[53:64,230:233] = 8
# Tintas intermedias horneadas. No se crean materiales para pelo ni barba.
def gradient(start,end,n):
    first = len(inks)
    for rgb in np.linspace(list(bytes.fromhex(start)),list(bytes.fromhex(end)),n):
        inks.append(bytes(np.rint(rgb).astype(np.uint8)).hex())
    return first

stubble = gradient("cc916f","1d1719",48)
lip = gradient("d97c72","552c29",16)
hair = gradient("17151a","553d31",16)
flush = gradient("cc916f","a65d49",12)
noise = np.random.default_rng(42).standard_normal((171,256))
for i in range(171):
    t = np.interp(i,cols,angles_uv)
    w = 98*np.tan(min(t,.85))
    for j in range(136,256):
        h0 = np.interp(j,rows_uv,heights)
        grain = noise[i,j]
        grain2 = noise[i,j-1]
        # Barba de unos días más densa en el canto inferior y bajo la oreja.
        upper = np.interp(t,[0,.24,.46,.74,1.05,1.27,1.44],
                          [1607,1625,1647,1654,1657,1671,1712])
        lower = 1574+12*t+45*max(0,t-.86)
        density = ramp((upper-h0)/24)*ramp((h0-lower)/10)*ramp((1.58-t)/.23)
        shade = np.interp(h0,[1570,1591,1608,1633,1670],[.81,.75,.50,.30,.55])
        shade *= .65+.35*ramp(t/.49)
        tone = density*(shade+.14*grain+.055*grain2)
        # Laterales degradados, con patilla corta y oreja despejada.
        edge = np.interp(t,[0,.42,.75,1,1.26,1.43,1.54,1.85,2.1,2.65,np.pi],
                         [1758,1762,1753,1736,1719,1667,1693,1686,1657,1638,1635])
        fade = ramp((h0-edge+3)/12)
        tone = max(tone,fade*(.66+.27*ramp((h0-edge)/36)+.037*grain2))
        if t<.47:
            # Bigote siguiendo el labio, mechón bajo el labio y pliegue de la sonrisa.
            center = 1633.2-.010*w*w+1.25*np.sin(w*.20)
            band = ramp((6.25-abs(h0-center))/3.2)*ramp((38-w)/11)
            tone = max(tone,band*(.58+.12*grain+.07*grain2-.18*ramp((4-w)/4)))
            tuft = ramp((7.5-abs(h0-1607))/4)*ramp((9.5-w)/6)
            tone = max(tone,tuft*(.49+.16*grain))
            tone += .27*np.exp(-((w-29)/3)**2-((h0-1623)/5)**2)
            tone += .59*np.exp(-((w-10)/4)**2-((h0-1645)/2.2)**2)
        col = stubble+round(47*np.clip(tone,0,1))
        if tone<.02 and .32<t<1.16:
            col = flush+round(4*np.exp(-((h0-1654)/19)**2-((t-.62)/.32)**2))
        seam = 1622.7+.58*np.sin(w*.16)+.060*w
        if w<29 and 1615.7+.18*w<h0<1628-.094*w:
            col = lip+(12 if abs(h0-seam)<1.04 else 5 if h0>seam else 1)
        atlas[j,i] = col
# Dirección del peinado y variación de brillo entre mechones.
for j in range(167,256):
    for i in range(176,256):
        f = i-.16*j+1.6*np.sin(i*.14+j*.055)
        atlas[j,i] = hair+round(6+2*np.sin(f*2.2)+1.4*np.cos(f*.7)+.7*np.sin(j*.32)+np.clip(noise[i-176,j],-2,2)*.4)
# Cortar las UV en la sisa. Solo se duplican los vértices compartidos
# entre manga y tronco, conservando el orden de las suelas al final.
sleeves = (a[tri].mean(1)>196)&(y[tri].mean(1)>1290)
seam = np.intersect1d(tri[sleeves],tri[~sleeves])
offset = len(p)-200
assert seam.max()<offset
mapping = np.arange(len(p))
mapping[seam] = offset+np.arange(len(seam))
tri[sleeves] = mapping[tri[sleeves]]
tri[~sleeves] += (tri[~sleeves]>=offset)*len(seam)
def split(attr):
    return np.concatenate([attr[:offset],attr[seam],attr[offset:]])
p,weights,uv = map(split,(p,weights,uv))
idx = np.unique(tri[sleeves])
axis = np.interp(abs(p[idx,0]),[180,225,320,380],[1431,1429,1422,1421])
uv[idx,0] = 85+.37*(axis-p[idx,1])
uv[idx,1] = np.clip(110+.24*(abs(p[idx,0])-344),69,129)
parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
cuffs(parts, p, weights, idx, lambda dy: (85-.37*dy,93))
open_collar(parts,lambda n,k: (180+15*k,58))
panel([(h,-8,8) for h in range(958,1400,24)],4,[9,8,8])
for h in range(982,1400,82):
    panel([(h-5,-3,3),(h,-6,6),(h+5,-3,3)],9,[8,9,8])
# Bordado de la camisa con el monograma del pecho.
for lines in [[(1328,98,102),(1358,98,102)],[(1355,88,112),(1359,88,112)],
              [(1327,87,92),(1347,106,110)],[(1327,108,113),(1347,90,94)]]:
    panel([(h+30,-r,-l) for h,l,r in lines],8,[7,7])

# Laterales pegados a la cabeza, volumen bajo y flequillo barrido a un lado.
angles = np.linspace(-np.pi,np.pi,37)
rows = []
for k,(width,back,depth,height) in enumerate([
        (61,76,70,1752),(68,90,77,1761),(73,98,77,1774),
        (72,101,70,1787),(67,98,60,1795),(59,88,55,1800),
        (47,77,38,1802),(30,60,17,1802),(16,44,-2,1802)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        wave = np.sin(12*t+k*.65)+.48*np.cos(21*t-k*.51)
        fade = (1-k/9)**2
        base = np.interp(abs(t),[0,.5,.9,1.4,1.8,2.25,np.pi],[0,1,-7,-24,-34,-48,-72])
        crest = max(0,dz)*(wave*1.5+5*dx-5*np.exp(-((dx+.42)/.24)**2))
        h0 = height+base*fade+crest*(1-k/9)-11*dx*dx*np.sin(k*np.pi/8)
        w0 = (width+wave+.8*fade)*dx+3*np.sin(k*.39)
        d0 = -back+(depth+back)*(.5+.5*dz)+1.1*wave
        row.append(vertex((w0,h0,d0),(178+abs(i-18)*4,170+k*10)))
    rows.append(row)
for k in range(len(rows)-1):
    strip(rows[k:k+2],lambda i:(np.sin(angles[i]),.1 if k<3 else 1,np.cos(angles[i])))
top = vertex((0,1802,-21),(215,250))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

# Gafas de acetato fino con lentes redondeadas, bisel y patillas.
def rod(start,end,radius,ink):
    direction = np.subtract(end,start).astype(float)
    direction /= np.linalg.norm(direction)
    axis = np.cross(direction,[0,1,0])
    axis /= np.linalg.norm(axis)
    offset = np.cross(direction,axis)
    dirs = [axis*np.cos(t)+offset*np.sin(t) for t in np.arange(6)*np.pi/3]
    strip([[vertex(pt+radius*q,ink) for q in dirs] for pt in (start,end)],
          lambda i:dirs[i]+dirs[i-1],True)

for side in (-1,1):
    # Ceja gruesa de arco bajo con cola afinada.
    brow = [(8,1715,96,2),(14,1716,94,6),(26,1719,92,7),(39,1720,88,7),
            (48,1721,83,6),(55,1719,77,4),(62,1715,69,2),(66,1711,63,.5)]
    strip([[vertex((side*w,h0+k*size*.91+side*.7,d+lift),ink) for w,h0,d,size in brow]
           for k,lift,ink in [(-1,-2,22),(-.58,2,20),(.44,2,20),(1,-3,21)]])
    def lens(t,rise,size,ink):
        dx,dy = np.sin(t),np.cos(t)
        w = 38+(31+3*dy)*dx*size
        return vertex((side*w,1693+size*(24*dy+2*dx),107-.0039*w*w+rise),ink)
    angles = np.arange(20)*np.pi/10
    rim = [[lens(t,r,size,ink) for t in angles] for r,size,ink in
           [(-6,1.04,32),(0,1.08,32),(2,1.03,33),(2,.94,32),(-2,.92,32)]]
    strip(rim,loop=True)
    edge = [lens(t,0,.94,(215+side*32*np.sin(t),120+31*np.cos(t))) for t in angles]
    center = vertex((38*side,1693,105),(215,120))
    for i in range(len(angles)):
        face(edge[i-1],edge[i],center,(0,0,1))
    rod((side*64,1706,91),(side*75,1706,84),3.7,32)
    rod((side*74,1706,85),(side*84,1695,-10),2.6,32)
    rod((side*84,1695,-10),(side*80,1680,-30),2.5,32)
    rod((0,1703,109),(side*12,1701,108),3.2,32)
save("Robles",inks,atlas)
