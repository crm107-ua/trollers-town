"""Pepe Pastor, Exteriores. Traje y rizos de la referencia de Formación."""
import numpy as np
from vestuario import body, geometry, jacket, neckline, ramp, v

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
# Mentón ancho, boca en reposo y puente nasal recto.
jaw = ramp((y-1552)/48)*ramp((1680-y)/59)*ramp((z+15)/55)
p[:, 0] *= 1+.115*jaw
p[:, 2] += 5*jaw
p[:, 1] -= 3*jaw
p[:, 0] *= 1+.16*ramp((z-87)/14)*ramp((32-abs(y-1651))/20)
p[:, 1] -= 3*ramp((24-abs(y-1620))/15)*ramp(a/25)*ramp((48-a)/22)*ramp((z-49)/22)
weights = neckline(p, weights, tri, x, y, z)
cap = ramp((y-1730)/53)
p[:, 1] -= 17*cap
p[:, 0] *= 1-.10*cap
p[:, 2] *= 1-.09*cap
u = 85+np.sign(x)*np.interp(a,[0,200,650,686,900],[0,51,74,78,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
h = np.interp(y,[0,963,1510,1775],[1,68,124,240])
h = np.where((y>1430)&(y<1572)&(a<195),124+.36*(p[:,1]-1510-1.35*np.maximum(a-54,0)),h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """101119 29232a 1c1d27 242530 272833 30313e 363742 181921
d995af b97490 975371 80465d c8b4a1 cdb99b 15151a 262631
ce9074 be8368 ad7159 975f49 503322 68452d 805836 966339
ba7566 9c564d 713a33 e3c8b3 201716 463023 ead4b2 aa7756
815432 986739 b6814e ca975d e1b87c f4d499 744929 53321e""".split()
atlas = np.full((256,256),3,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<68:
            col = 2
        elif j<127:
            col = 16 if d>=78 else 8 if d>=77 else 3
        else:
            col = 16
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            if 155<j<175+.018*d*d and d<33 and j<193 and grain>.38:
                col = 17
            if d<8 and 172-.09*d <= j <= 176-.1*d:
                col = 24 if j<174-.10*d else 25
            # Degradado de las sienes y la nuca, dejando libres las orejas.
            if j>223-min(20,d*d*.019) or (30<d<35 and j>198) or (d>48 and j>182+.04*(d-63)**2):
                col = 21 if grain<.4 else 22
            if 35<d<51 and j<208-0.18*(d-41)**2:
                col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(100,160):
    for i in range(177,247):
        radius = np.hypot(i-211,(j-130)*1.62)
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2 else 28 if radius<5 else 29 if radius<10 else 27
for k, shade in enumerate([2,4,5,4,3,3,2,0]):
    atlas[75:79,176+k*6:182+k*6] = shade
# Algodón rosa con pequeños puntos alternos y seda negra con rombos.
for j in range(48,73):
    for i in range(176,256):
        if i<218:
            atlas[j,i] = 10 if j%4==0 and (i+j//2)%4==0 else 8
        else:
            atlas[j,i] = 12 if abs((i+j//4*3)%6-3)+abs(j%4-2)<=1 else 14

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
jacket(parts,lambda w,h,ink: (196+.205*w,50+(h-1459)*.235))
for bottom, top, widths, depth in [(1210,1475,[4,17,21,21,19,17,15,13,13],16),
                                   (1460,1516,[13,15,23,18],26)]:
    rows = []
    for k,w in enumerate(widths):
        height = bottom+(top-bottom)*k/(len(widths)-1)
        rows.append([tailor(w*t,height,depth+2*(1-t*t),(237+12*t,51+12*(k%2)))
                     for t in (-1,-.5,0,.5,1)])
    strip(rows)
    if bottom==1460:
        for i,side in [(0,-1),(-1,1)]:
            edge = [row[i] for row in rows]
            back = [vertex(np.subtract(positions[k],[0,0,20]),(240,51),skin[k]) for k in edge]
            strip([edge,back],(side,0,0))
for h in (1125,1040):
    panel([(h-8,-4,4),(h,-9,9),(h+8,-4,4)],6,[0,2,0])
panel([(1340,109,159),(1351,109,159)],10,[2,4,2])
for side in (-1,1):
    brow = [(10,1712,95,3),(20,1714,93,5),(36,1719,89,5),
            (47,1720,83,4),(57,1718,76,2),(64,1714,66,.5)]
    strip([[vertex((side*w,h+k*size,d+lift),21) for w,h,d,size in brow]
           for k,lift in [(-1,-2),(-.6,2),(.6,2),(1,-3)]])
    edge = [(17,1697,83),(23,1701,83),(29,1704,84),(37,1705,85),
            (44,1704,83),(50,1702,80),(54,1699,75)]
    strip([[vertex((side*w,h+dy,d),20) for w,h,d in edge] for dy in (-1,1)])

# Mechones superpuestos de distinto radio y orientación, horneados en el
# atlas. La semilla fija permite regenerar el mismo recurso sin fotos.
rng = np.random.default_rng(133)
yy,xx = np.mgrid[163:256,173:256]
hair = np.full(xx.shape,33.0)
for _ in range(195):
    angle = rng.uniform(-np.pi,np.pi)
    dx,dy = xx-rng.uniform(168,261),yy-rng.uniform(157,260)
    u = (dx*np.cos(angle)+dy*np.sin(angle))*rng.uniform(.52,1.1)
    v0 = dy*np.cos(angle)-dx*np.sin(angle)
    radius = np.hypot(u,v0)
    phi = np.arctan2(v0,u)
    wave = radius*2.7+2*phi+angle
    blend = ramp((rng.uniform(4,10)-radius)/3)*(.5+.5*np.cos(phi))
    shine = 34.1+1.75*np.cos(wave)+.68*np.sin(wave*2)+.55*np.sin(phi)
    hair += blend*(shine-hair)
atlas[163:,173:] = np.clip(np.rint(hair+rng.normal(0,.39,hair.shape)),32,37)
# Casquete con superficie ondulada, más largo delante y corto en las sienes.
angles = np.linspace(-np.pi,np.pi,29)
rows = []
for k,(h,w,l) in enumerate([(1732,64,80),(1734,81,106),(1745,89,118),
        (1759,94,122),(1773,96,121),(1788,93,113),(1801,84,101),
        (1814,67,84),(1822,46,57),(1825,23,28)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        bump = 4*np.sin(9*t+1.6*k)+3*np.sin(5*t-1.3*k)
        fringe = max(0,dz)**3*(14+12*dx)
        row.append(vertex(((.91*w+bump)*dx+4,h+bump+4*(1-dz)*ramp((5-k)/5)-6*dx-fringe*max(0,1-k/6),
                           (.95*l+bump-19*max(0,-dz)**2)*dz-4),(176+abs(i%14-7)*10.7,166+9*k)))
    rows.append(row)
strip(rows[:2],(0,-1,0))
for k in range(1,len(rows)-1):
    strip(rows[k:k+2],lambda i:(np.sin(angles[i]),(k-3)*.42,np.cos(angles[i])))
top = vertex((6,1829,-8),(212,251))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))
# Rizos sueltos del flequillo. Las puntas se estrechan sobre la frente.
for n in range(6):
    cx = -51+20*n
    cy = 1740-7*np.sin(n*2.7)-5*n/6
    cz = 104-.007*cx*cx
    curl = []
    for k in range(11):
        t = 1.65-k*.46+.35*np.sin(n)
        radius = 13-k*.68
        curl.append([vertex((cx+(radius+b)*np.cos(t),cy+(radius+b)*np.sin(t),
                             cz+6*np.sin(k*.42)-.67*k),(181+k*5,180+n*9+offset))
                     for b,offset in [(-6+.48*k,0),(6-.48*k,3)]])
    strip(curl)
save("Pepe",inks,atlas)
