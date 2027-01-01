"""David Bernabeu · Economía. Primer plano de Formación, figura de la derecha."""
import numpy as np
from vestuario import body, geometry, neckline, open_collar, ramp, v

p, weights, tri, x, y, z = body(cut=558, shirt=True)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)

# Contorno más ancho en la mandíbula, pómulos suaves y mentón redondeado.
front = ramp((z+14)/60)
jaw = front*ramp((y-1550)/46)*ramp((1685-y)/52)
p[:,0] *= 1+.079*jaw
p[:,2] += 3*jaw+2*np.exp(-((a-45)/21)**2-((y-1668)/21)**2)*front
p[:,1] += (1-8*ramp(a/42))*jaw
# Nariz ancha en la base y puente recto. Mantener el globo ocular bajo el párpado.
nose = ramp((z-83)/19)*ramp((32-abs(y-1651))/19)
p[:,0] *= 1+.21*nose
p[:,2] -= 4*nose
eye = ramp((z-46)/22)*ramp((a-8)/12)*ramp((65-a)/15)*ramp((22-abs(y-1695))/11)
p[:,1] += (1694-y)*.19*eye
# Elevar las dos comisuras sin arrastrar la nariz.
smile = ramp((z-55)/19)*ramp((24-abs(y-1620))/15)*ramp(a/28)*ramp((51-a)/19)
p[:,1] += (9+1.3*np.sign(x))*smile
p[:,2] -= 2*smile
p[:,0] *= 1+.115*ramp((z-54)/19)*ramp((20-abs(y-1620))/13)*ramp((45-a)/15)
cap = ramp((y-1733)/51)
p[:,0] *= 1-.16*cap
p[:,1] -= 12*cap
p[:,2] *= 1-.14*cap
p[:,2] += 9*ramp((-z-48)/36)*ramp((y-1620)/84)

# Reservar la mitad superior del atlas para la cara. La costura cae en la nuca.
u = 85+np.sign(x)*np.interp(a,[0,94,210,650,694,900],[0,43,57,72,78,82])
angle = np.arctan2(a,z+9)
u = np.where(y>1570,5+50*angle,u)
rim = 1524+np.maximum(0,a-52)*.88-142*ramp((z+17)/70)*np.clip(1-a/42,0,1)
h = np.interp(y,[0,980,1450,1570],[1,68,110,128])
h = np.where((y>1300)&(y<=1570),110+np.clip((p[:,1]-rim)*.27,-32,15),h)
h = np.where(y>1550,126+np.clip((y-1550)*.55,0,128),h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
# El hélix se proyecta en el mismo ángulo que el pelo de la nuca.
ear = (a>72)&(z<0)&(y>1630)&(y<1717)
uv[ear] = (85,201)
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """171617 392820 363941 272932 192130 212d3e 2c3a4c 101722
a29b88 cfbfb4 76665f 343a25 777e46 c6aa64 596435 788346
cd8e70 c28266 b77559 a0624a 241915 39241c 553729 81513b
ba705a 844436 69382b e6d6c6 211713 553322 fde9c9 ad8061
1d1513 241915 2d1f19 36241d 402c22 493127 54392c 604233""".split()
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<68:
            col = 2 if j<66 else 1
        elif j<126:
            col = 16 if d>=77 or j>110 else 7 if d>=73 else 4
        else:
            d = abs(i-5)
            height = 1550+(j-126)/.55
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            col = 16
            # Sombra de afeitado discontinua, mejillas y cuenca del ojo.
            if 1579<height<1609+.83*d and d<68:
                col = 18 if grain>.9 else 17 if grain>.21 else 16
            if ((d-20)/13)**2+((height-1696)/17)**2<1:
                col = 18 if height>1697 else 17
            if 6<d<11 and 1641<height<1651:
                col = 18
            # Bigote separado de los labios y pequeño mechón bajo el labio.
            if d<14 and 1627-.18*d<height<1635-.28*d+grain:
                col = 23 if grain<.56 or d<2 else 22
            if d<14 and 1616+.24*d<height<1621+.24*d:
                col = 24 if height<1620 else 25
            if d<4 and 1604+d<height<1611-d*.4:
                col = 23 if grain<.25 else 22
            line = np.interp(d,[0,19,34,48,59,68,75,92,101,140],
                             [1759,1762,1754,1739,1708,1676,1723,1720,1657,1621])
            if height>line+grain*2 or (d>89 and height>1647) or (d>72 and height>1706):
                col = 20 if grain<.4 else 21
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(100,160):
    for i in range(177,247):
        radius = np.hypot(i-211,(j-130)*1.62)
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2 else 28 if radius<5 else 29 if radius<11 else 27

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
for side in (-1,1):
    brow = [(9,1713,95,1),(15,1715,94,4),(27,1717,91,5),(38,1718,88,4.4),
            (47,1718,83,3.8),(56,1716,76,2.4),(62,1713,68,.4)]
    strip([[vertex((side*w,h+k*size*.86,d+lift-1),ink) for w,h,d,size in brow]
           for k,lift,ink in [(-1,-2,21),(-.5,2,20),(.6,2,21),(1,-3,22)]])
    edge = [(17,1697,83),(23,1700,83),(29,1702,84),(37,1703,85),
            (44,1702,83),(50,1701,80),(54,1698,75)]
    strip([[vertex((side*w,h+dy,d),21) for w,h,d in edge] for dy in (-.8,.8)])
open_collar(parts)
panel([(981,-10,10),(1088,-10,10),(1180,-10,10),(1270,-10,10),
       (1350,-10,10),(1405,-10,10)],6,[5]*3)
for h in range(1020,1401,90):
    panel([(h-5,-3,3),(h,-5,5),(h+5,-3,3)],10,[8]*2)

# Una envolvente continua desde la patilla hasta la coronilla.
# La cresta avanza sobre la frente antes de retroceder hacia la nuca.
for j in range(170,256):
    for i in range(176,256):
        t = i+.12*j+1.5*np.sin(j*.08+i*.13)
        streak = np.sin(t*2.7)+np.sin(t*.73)+.5*np.cos(t*1.6+j*.11)
        atlas[j,i] = int(np.clip(35+streak+np.sin(j*.14),32,39))
angles = np.linspace(-np.pi,np.pi,41)
rows = []
for k,(width,back,depth,height) in enumerate([
        (70,81,75,1753),(78,96,91,1760),(81,103,96,1775),
        (82,106,99,1793),(80,105,96,1808),(75,98,86,1818),
        (64,87,68,1820),(51,72,47,1818),(34,56,25,1819),(17,36,5,1819)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        wave = np.sin(12*t+k*.47)+.52*np.cos(21*t-k*.34)
        lift = max(0,dz)
        fade = (1-k/10)**2
        base = np.interp(abs(t),[0,.45,.9,1.24,1.65,2.25,np.pi],[0,4,-10,-39,-32,-86,-126])
        temple = np.exp(-((abs(t)-1.93)/.45)**2)*fade
        h = height-17*temple+base*fade+lift*(wave*3+dx*9)+(lift*5-17*dx*dx)*np.sin(k*.31)
        w = (width+7*temple+wave*1.6-5*np.sin(k*.31))*dx+6*np.sin(k*.35)
        depth0 = -back+(depth+back)*(.5+.5*dz)+wave*(1+2*lift)
        row.append(vertex((w,h,depth0),(178+abs(i-20)*3.7,173+k*8)))
    rows.append(row)
for k in range(len(rows)-1):
    strip(rows[k:k+2],lambda i:(np.sin(angles[i]),.1 if k<4 else 1,np.cos(angles[i])))
top = vertex((0,1819,-16),(215,250))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))
save("David",inks,atlas)
