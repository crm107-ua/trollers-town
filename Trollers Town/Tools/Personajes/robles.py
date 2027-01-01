"""Carlos Robles. Manga corta, gafas y corte de pelo de Formación."""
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
# Mejillas llenas y mandíbula redondeada.
jaw = ramp((y-1554)/44)*ramp((1710-y)/65)*ramp((z+26)/65)
p[:,0] *= 1+.155*jaw
p[:,2] += 6*jaw
p[:,1] -= 6*jaw
p[:,0] *= 1+.17*ramp((z-87)/17)*ramp((33-abs(y-1651))/20)
p[:,1] += 3*ramp((24-abs(y-1620))/15)*ramp(a/26)*ramp((46-a)/19)*ramp((z-45)/25)
p[:,1] -= 12*ramp((y-1740)/46)

# La trama cambia de eje sobre el hombro para seguir la caída de la manga.
u = 85+.345*p[:,0]
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
front = ramp((z+17)/70)
opening = 1523+np.maximum(0,a-51)*1.1-137*front*np.clip(1-a/41,0,1)
h = np.interp(y,[0,944,1380,1550,1775],[1,60,90,145,240])
h = np.where((y>1300)&(y<=1570),110+np.clip((p[:,1]-opening)*.44,-24,24),h)
# Dejar la barba bajo el mentón, sin proyectarla en la garganta.
h = np.where((y>1570)&(y<1620),140+(h-140)*ramp((z+9)/53),h)
h = np.where((y>1545)&(y<=1570),133,h)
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
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<60:
            col = 2
        elif j<110:
            col = colors[(i-82)%len(colors)]
        else:
            col = 16
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            if 159<j<179+.021*d*d and d<33 and j<201:
                density = min(1.,(179+.021*d*d-j)/8,(j-159)/7,d/13+.31,(33-d)/5)
                col = 22 if density+.42*grain>1.32 else 19 if density+.5*grain>.91 else 18 if density+.5*grain>.41 else 17
            if d<9 and 177-d*.21 <= j <= 180-d*.23:
                col = 22 if grain<.28 else 19
            if d<8 and 173+d*.08 <= j <= 176+d*.09:
                col = 24 if j<174 else 25
            if d<3 and 168<j<171:
                col = 22 if grain<.5 else 19
            if j>228-min(22,d*d*.019) or (30<d<35 and j>198) or (d>48 and j>182+.04*(d-63)**2):
                col = 20 if j>228 else 22 if grain<.15 else 23
            if 35<d<51 and j<208-.18*(d-41)**2:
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

# Pelo muy corto con una cresta ligeramente ladeada.
angles = np.linspace(-np.pi,np.pi,24,endpoint=False)
rows = []
for k,(height,w,l) in enumerate([(1720,57,71),(1741,72,93),(1760,74,96),
                                 (1778,65,84),(1790,52,68),(1798,29,39)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        bump = 2*np.sin(t*7+k*1.6)+1.4*np.cos(11*t-k)
        h = height+bump+max(0,dz)*(16-2*k)-dx*4
        row.append(vertex(((w+bump)*dx+4*k/5,h,(l+bump-16*max(0,-dz)**2)*dz-9),20+int(np.sin(19*i+32*k)>.37)))
    rows.append(row)
strip(rows[:3],lambda i:(np.sin(angles[i]),.3,np.cos(angles[i])),True)
strip(rows[2:],(0,1,0),True)
top = vertex((4,1802,-8),20)
for i in range(len(angles)):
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
    brow = [(10,1713,96),(23,1716,94),(38,1719,89),(52,1716,81),(62,1710,69)]
    strip([[vertex((side*w,h+dy,d),20) for w,h,d in brow] for dy in (-3,3)])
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
