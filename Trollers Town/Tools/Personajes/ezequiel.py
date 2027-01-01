"""Ezequiel Díaz · Transportes. Figura central de la foto de Formación."""
import numpy as np
from vestuario import body, frame_wire, geometry, neckline, ramp

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)
# Dar holgura al blusón y recogerlo en cintura y puños.
ease = (.05+.035*np.exp(-((y-1004)/46)**2))*ramp((y-901)/85)*ramp((1520-y)/130)*ramp((227-a)/55)
p[:,0] *= 1+ease
p[:,2] += (p[:,2]+20)*ease
sleeve = .12*ramp((a-182)/67)*ramp((665-a)/52)*ramp((y-1230)/124)
p[:,1] += (p[:,1]-1420)*sleeve
p[:,2] += (p[:,2]+68)*sleeve

# Mentón redondo y barba con volumen solo bajo la mandíbula.
front = ramp((z+13)/54)
jaw = front*ramp((y-1554)/35)*ramp((1670-y)/59)
chin = front*ramp((y-1548)/32)*ramp((1632-y)/34)
p[:,0] *= 1+.146*jaw+.14*chin
p[:,1] -= 7*chin
p[:,2] += 5*chin+2*jaw
nose = ramp((z-83)/19)*ramp((30-abs(y-1651))/19)
p[:,0] *= 1+.17*nose
p[:,2] += 3*nose
mouth = ramp((z-58)/22)*ramp((22-abs(y-1620))/15)
p[:,0] *= 1+.095*mouth
p[:,2] += 2*mouth
p[:,1] += 2*ramp(a/26)*mouth
cap = ramp((y-1740)/46)
p[:,0] *= 1-.12*cap
p[:,1] -= 10*cap
p[:,2] *= 1-.12*cap

# Reservar la mitad superior del atlas para la cara. La costura cae en la nuca.
u = 85+np.sign(x)*np.interp(a,[0,94,210,650,694,900],[0,43,57,72,78,82])
angle = np.arctan2(a,z+9)
u = np.where(y>1570,5+50*angle,u)
rim = 1520-23*ramp((z+24)/70)+.001*a*a
h = np.interp(y,[0,980,1450,1570],[1,68,110,128])
h = np.where((y>1300)&(y<=1570),113+np.clip((p[:,1]-rim)*.29,-32,15),h)
h = np.where(y>1550,126+np.clip((y-1550)*.55,0,128),h)
h = np.where((y>1550)&(y<1620),126+(h-126)*ramp((z+3)/58),h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
# El hélix se proyecta en el mismo ángulo que el pelo de la nuca.
ear = (a>72)&(z<0)&(y>1630)&(y<1717)
uv[ear] = (85,201)
uv[-200:,1] = np.where(y[-200:] < -6,2,5)

inks = """191b23 dedad3 33343d 2b2c33 16243d 213352 2c4363 101a2d
e4e0db bdbdca 9093a5 677586 9fa6b6 c8cfdb 415879 232c41
d5997c c8896d b3775f 975f50 21191c 302126 4b3331 72483f
ba675e 984442 843b3c e2d4cc 181417 493021 fde9c9 ad8061
16151e 211e28 29222b 342931 45323a 606175 a7a6b0 e0d7cc
121745 171e61 212775 32378b 4a4098 644ea6 8067b1 a79cce""".split()
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<68:
            col = 2 if j<66 else 3
        elif j<126:
            col = 16 if d>=77 or j>113 else 7 if d>=73 or j<71 else 4
            if j>102 and d<14 and j<=113:
                col = 8 if j<111 else 9
        else:
            d = abs(i-5)
            height = 1550+(j-126)/.55
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            col = 16
            # Gradación de la sombra de afeitado a la barba y las patillas.
            line = np.interp(d,[0,8,19,33,49,60,67],[1599,1597,1601,1609,1625,1648,1697])
            if d<68 and 1578+.29*d+max(0,d-46)*1.23<height<line+26:
                density = min(line-height, height-1579-.29*d-max(0,d-46)*1.23)+4*grain
                col = 20 if density>7 else 21 if density>1 else 23 if density>-5 else 18 if density>-12 else 17
            if d<16 and 1626-.032*d*d<height<1637-.037*d*d+grain:
                col = 22 if grain<.35 else 23
            if d<13 and 1614+.14*d<height<1623-.11*d:
                col = 24 if height<1619 else 25
            if d<5 and 1599+.6*d<height<1611-.56*d:
                col = 21 if grain<.35 else 22
            hairline = np.interp(d,[0,18,31,44,58,66,74,89,105,139],
                                 [1774,1778,1773,1757,1723,1682,1712,1707,1653,1627])
            if height>hairline+grain*1.6:
                col = 32 if grain<.25 else 33
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
# Lentes opacas con gradiente violeta y reflejo oblicuo en el mismo material.
for j in range(80,161):
    for i in range(176,256):
        x0,y0 = (i-216)/36,(j-120)/32
        shine = np.exp(-((y0-.54-.16*x0)/.085)**2)
        shade = 2.3-1.9*y0+3.1*x0*x0+4.4*shine+.9*x0
        atlas[j,i] = 40+int(np.clip(shade,0,7))
uv[:388] = (180,31)
parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts

# Camiseta clara bajo la cremallera abierta. Los cantos siguen los pesos del pecho.
levels = [(1090,6),(1120,17),(1220,35),(1310,48),(1380,62),
          (1430,76),(1460,78),(1480,67),(1497,54)]
panel([(h,-w,w) for h,w in levels],6,[8]*7)
panel([(h,-6,6) for h in (972,1004,1040,1080,1100)],8,[7,11,7])
for side in (-1,1):
    rows = []
    for h,w in levels:
        rows.append([tailor(side*(w+dw),h,lift,ink) for dw,lift,ink in
                     [(-5,5,7),(-4,10,11),(-1,11,12),(2,10,7),(9,9,5),(16,1,4)]])
    strip(rows)
# Cuello de punto de la camiseta.
angles = np.linspace(-np.pi,np.pi,24,endpoint=False)
rows = []
for height,width,length,ink in [(1494,87,95,8),(1504,82,91,8),(1536,64,69,8),(1536,40,44,9)]:
    rows.append([vertex((width*np.sin(t),height-21*max(0,np.cos(t))**2,
                         -43+length*np.cos(t)+16*max(0,np.cos(t))**4),ink,[4,3,111]) for t in angles])
strip(rows[:3],lambda i:(np.sin(angles[i]),.1,np.cos(angles[i])),True)
strip(rows[2:],(0,1,0),True)

# Cuello de la chaqueta. El borde interior vuelve sobre la camiseta.
arc = np.linspace(.62,2*np.pi-.62,19)
collar = []
for height,w,length,ink in [(1453,104,121,4),(1504,97,111,5),
                                         (1541,83,93,4),(1544,78,88,5),(1537,73,83,7),(1498,65,75,7)]:
    row = []
    for t in arc:
        f = max(0,np.cos(t)/np.cos(.62))**4
        h = height-(height-1454)*f*.86
        row.append(vertex((w*np.sin(t)+np.sign(np.sin(t))*f*21,h,
                           -42+length*np.cos(t)+f*50),ink,[3,4,int(117*ramp((h-1448)/90))]))
    collar.append(row)
strip(collar[:3],lambda i:(np.sin(arc[i]),.3,np.cos(arc[i])))
strip(collar[2:4],(0,1,0))
strip(collar[3:],lambda i:(-np.sin(arc[i]),.3,-np.cos(arc[i])))
for i in [0,-1]:
    end = [row[i] for row in collar]
    for j in range(2,len(end)):
        face(end[0],end[j-1],end[j],(0,0,1))

# Pelo hacia atrás con raya desplazada, entradas suaves y nuca corta.
for j in range(170,256):
    for i in range(176,256):
        t = i+.19*j+2.5*np.sin(j*.06+i*.09)
        atlas[j,i] = int(np.clip(33.9+np.sin(t*2.7)+.62*np.cos(t*.75),32,36))
angles = np.linspace(-np.pi,np.pi,37)
rows = []
for k,(width,back,depth,height) in enumerate([
        (68,79,68,1768),(77,98,77,1776),(80,102,78,1786),(80,106,72,1796),
        (74,102,65,1804),(63,94,55,1810),(48,81,33,1813),(28,62,12,1814),(14,43,-5,1813)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        wave = np.sin(11*t+.65*k)+.47*np.cos(17*t-k*.55)
        fade = (1-k/9)**2
        base = np.interp(abs(t),[0,.43,.85,1.3,1.67,2.25,np.pi],[0,3,-11,-48,-58,-103,-135])
        part = np.exp(-((dx+.48)/.12)**2)*max(0,dz)
        h = height+base*fade+(3*wave-6*part+5*dx)*max(0,dz)-12*dx*dx*np.sin(k*.37)
        w = (width+wave+6*fade)*dx+4*np.sin(k*.4)
        depth0 = -back+(depth+back)*(.5+.5*dz)+2*wave
        row.append(vertex((w,h,depth0),(178+abs(i-18)*4,174+k*9)))
    rows.append(row)
for k in range(len(rows)-1):
    strip(rows[k:k+2],lambda i:(np.sin(angles[i]),.1 if k<3 else 1,np.cos(angles[i])))
top = vertex((0,1813,-23),(215,250))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

# Montura metálica de sección triangular y cristales ligeramente convexos.
for side in (-1,1):
    brow = [(10,1716,95,2),(22,1718,93,5),(36,1721,88,5),(48,1720,83,4),(62,1715,68,1)]
    strip([[vertex((side*w,h+k*size,d+lift),21) for w,h,d,size in brow]
           for k,lift in [(-1,-2),(0,2),(1,-2)]])
    path = []
    edge = []
    for t in np.arange(24)*np.pi/12:
        dx = 31*np.sin(t)*(1+.08*np.cos(t))
        dy = 26*np.cos(t)+.055*dx
        w = 40+dx
        point = (side*w,1691+dy,112-.0049*w*w+.05*dy)
        path.append(point)
        edge.append(vertex(point,(216+side*dx,120+dy)))
    center = vertex((side*40,1691,108),(216,120))
    for i in range(len(edge)):
        face(edge[i-1],edge[i],center,(0,0,1))
    frame_wire(parts,path,2.1,closed=True)
    frame_wire(parts,[(side*w,h,d) for w,h,d in
               [(69,1701,89),(82,1703,77),(85,1705,39),(85,1709,-7),(83,1705,-32),(78,1686,-44)]],
               2.8,axis=(0,1,0),dark=True)
frame_wire(parts,[(-11,1701,112),(-6,1705,114),(0,1706,115),(6,1705,114),(11,1701,112)],2.3)
save("Ezequiel",inks,atlas)
