"""Alejandro Gisbert · Agricultura. Disfraz de arlequín de Formación."""
import numpy as np
from vestuario import cuffs, frame_wire, geometry, ramp, t_shirt

# La máscara reemplaza las piezas oculares. Los ojos quedan en dos ranuras.
p, weights, tri, x, y, z = t_shirt(cut=946)
a = abs(x)
cloth = ramp((y-850)/115)*ramp((1480-y)/120)*ramp((226-a)/54)
p[:,0] *= 1+.115*cloth
p[:,2] += .11*cloth*(p[:,2]+10)
mask = ramp((y-1556)/39)*ramp((z+13)/48)
p[:,0] *= 1+.08*mask
p[:,2] += 6*mask
chin = mask*ramp((1628-y)/33)*ramp((48-a)/22)
p[:,1] -= 14*chin
p[:,2] += 8*chin
p[:,1] -= 17*ramp((y-1730)/48)

# El eje horizontal conserva la asimetría del traje y cambia a polar en la cara.
u = 85+np.sign(x)*np.interp(a,[0,185,245,325,355,940],[0,51,60,67,74,83])
u = np.where(y>1570,85+39*np.arctan2(a,z+9),u)
h = np.interp(y,[0,910,1510,1570,1780],[1,62,123,136,250])
# Mantener cubiertos los hombros y cerrar el escote a la altura de la clavícula.
h = np.where((y>1300)&(y<=1570),124+np.clip((p[:,1]-1531-.18*np.maximum(a-55,0))*.13,-35,11),h)
h = np.where((a>208)&(y>1290),92,h)
h = np.where((y>1570)&(y<1618),134+(h-134)*ramp((z+6)/47),h)
uv = np.column_stack((np.clip(u,1,169),h))
uv[y<107,1] = 4
uv[-200:,1] = np.where(y[-200:] < -6,1,4)
inks = """10111a 1c1e28 282934 343741 f5f1e8 e4dfd4 ccc6ba b1a99d
ce1636 e32141 b3112c 840e22 b79056 e3c488 ccb38e 91714e
d39372 b8775b 985d48 673e36 14141a 25242a 393639 625854
f6f1df e7e1d1 d3ccba bcb39f 14151c 422c26 e3ceb8 0d0e16
15151e 272832 274d80 257550 49454a 908473 d1c5ab fffbe1""".split()
atlas = np.full((256,256),1,np.uint8)


def diamond(i,j):
    return 4 if abs(i%22-11)/11+abs(j%19-9.5)/9.5<1 else 1


for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<7:
            col = 0 if j>2 else 2
        elif j<62:
            col = diamond(i*1.6,j*1.45) if i<85 else 1
        elif j<126:
            col = diamond(i,j-5) if i>85 else 4
            if d>55:
                col = 16 if d>=72 else 8 if d>=67 else 1
            elif j>=113 and d>=23:
                col = 1
            elif j>104 and d<23:
                rim = 105+.037*d*d
                if j>=rim:
                    col = 8 if j<rim+2 else 14 if j<123 else 15
        elif j<141:
            col = 16
        else:
            col = 16
            if d<46 and j>=144+.007*d*d:
                # Marfil envejecido, ceño, lágrima y comisuras caídas.
                col = 25 if d>32 or j<160 else 24
                if j<151 or d>43:
                    col = 26
                if 201+.53*d<j<203+.53*d or 211+.25*d<j<212+.25*d:
                    col = 27
                if abs(j-(198+.38*(d-15)))<max(0,18-abs(d-17)*1.3):
                    col = 0
                if 180<j<202 and abs(d-(27-.32*(j-180)))<(j-179)*.28:
                    col = 1
                if d<16 and abs(j-(166-.023*d*d))<4.2-d*.13:
                    col = 21 if d>12 else 0
                if d<12 and abs(j-(160-.02*d*d))<1.3:
                    col = 27
            if j>241-.012*d*d or d>=58:
                col = 1
            if 49<d<68 and j<216:
                col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(52,142):
    for i in range(176,256):
        atlas[j,i] = diamond(i,j)

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
cuffs(parts,p,weights,np.flatnonzero(a>245),lambda dy: 8)


def ball(center,radius,ink,bone=5,segments=7,bands=3,anchor=None):
    angles = np.arange(segments)*2*np.pi/segments
    rows = []
    for lat in np.linspace(-np.pi/2,np.pi/2,bands+2)[1:-1]:
        rows.append([vertex(center+np.multiply(radius,[np.sin(t)*np.cos(lat),
                    np.sin(lat),np.cos(t)*np.cos(lat)]),ink,bone) for t in angles])
    strip(rows,lambda i:(np.sin(angles[i]),0,np.cos(angles[i])),True)
    for sign,row in [(-1,rows[0]),(1,rows[-1])]:
        if sign==1 and anchor is not None:
            pole = anchor
            positions[pole] = np.add(center,[0,radius,0])
        else:
            pole = vertex(center+np.multiply(radius,[0,sign,0]),ink,bone)
        for i in range(segments):
            face(row[i-1],row[i],pole,(0,sign,0))


ball((0,1658,121),31,8,segments=12,bands=6)
for side in (-1,1):
    ball((side*35,1693,89),(15,4,4),30)
    ball((side*35,1693,93),(5,4,2),28,segments=6,bands=2)
    rim = []
    for t in np.arange(20)*np.pi/10:
        c,s = np.cos(t),np.sin(t)
        w = 40+35*np.sign(c)*abs(c)**.7
        rim.append((side*w,1688+25*np.sign(s)*abs(s)**.78,119-.33*w))
    frame_wire(parts,rim,1.9,closed=True)
    frame_wire(parts,[(side*w,h,d) for w,h,d in [(74,1696,95),(81,1695,86),
               (88,1697,4),(86,1693,-26),(80,1682,-36)]],2,(0,1,0),dark=True)
frame_wire(parts,[(-6,1698,117),(0,1700,119),(6,1698,117)],2)

# Casquete y dos puntas arqueadas. Conservar la silueta bajo el límite de altura.
rows = []
angles = np.arange(24)*np.pi/12
for k,(height,w,l) in enumerate([(1714,84,108),(1720,92,115),(1768,89,105),(1793,66,79),(1800,12,16)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        h = height+(28*dz+9*dx)*ramp((1790-height)/48)
        row.append(vertex((w*dx,h,l*dz-12),(181+5*min(i,24-i),57+10*k) if dx>0 else (180,49)))
    rows.append(row)
inner = [vertex((69*np.sin(t),1717+28*np.cos(t)+9*np.sin(t),88*np.cos(t)-12),1) for t in angles]
strip([inner,rows[0]],(0,-1,0),True)
strip(rows[:3],lambda i:(np.sin(angles[i]),.1,np.cos(angles[i])),True)
strip(rows[2:],(0,1,0),True)
for side in (-1,1):
    rows = []
    path = [(40,1756,45,75),(48,1791,61,83),(70,1825,57,71),(98,1842,43,56),
            (125,1842,32,40),(150,1831,21,28),(170,1810,7,11),(174,1805,3,5)]
    for k,(w,h,r,l) in enumerate(path):
        h += side*10
        b = k*.33
        row = []
        for i,t in enumerate(np.arange(12)*np.pi/6):
            q = r*np.sin(t)
            ink = (180+10*min(i,12-i),56+11*k) if side>0 else 1
            row.append(vertex((side*(w+q*np.cos(b)),h-q*np.sin(b),l*np.cos(t)-14+5*k),ink))
        rows.append(row)
    for k in range(1,len(rows)):
        def normal(i):
            t = (i-.5)*np.pi/6
            return (side*np.sin(t)*np.cos(bend),-np.sin(t)*np.sin(bend),np.cos(t))
        bend = (k-.5)*.33
        strip(rows[k-1:k+1],normal,True)
    frame_wire(parts,[(side*174,h-24,21),(side*174,h-30,21)],1.5,(1,0,0))
    ball((side*174,h-10,21),17,9)
    ball((side*174,h-35,21),10,34 if side>0 else 35,segments=6,bands=2)


# Puntas del cuello proyectadas sobre la tela y pompones con los mismos pesos.
for side in (-1,1):
    panel([(1100,118,123),(1200,109,137),(1325,92,139),(1410,84,124),
           (1470,66,95)],13,[6,4,6],side)
panel([(984,-3,3),(1140,-32,45),(1290,-53,85),(1370,-18,68),
       (1425,24,60)],15,[0,1,1,0])
for w,h in [(-120,1101),(120,1101),(0,990)]:
    q = tailor(w,h,19,8)
    center = positions[q]
    ball(center,14,8,skin[q],anchor=q)
    ball(np.subtract(center,[0,20,0]),7,34,skin[q],6,2)
save("Gisbert",inks,atlas)
