"""Ramón García, Cultura. Conjunto de invierno de la ficha de Formación."""
import numpy as np
from vestuario import body, geometry, ramp, v

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
# Acolchado sobre el patrón de calle. Puños de canalé y bajo ceñido.
coat = ramp((y-882)/60)*ramp((1540-y)/100)*ramp((224-a)/50)
sleeve = ramp((a-163)/68)*ramp((684-a)/40)*ramp((y-1270)/60)
loft = (.11-.04*np.cos((y-940)*.065))*coat
p[:,0] *= 1+loft
p[:,2] += (p[:,2]+15)*loft
padding = (.23-.065*np.cos((a-230+.2*(z+65))*.075))*sleeve
p[:,1] += (p[:,1]-1425)*padding
p[:,2] += (p[:,2]+67)*padding
# Rostro afeitado, mentón más corto y sonrisa leve.
cheek = ramp((y-1555)/52)*ramp((1690-y)/50)*ramp((z+15)/65)
p[:,0] *= 1+.08*cheek
p[:,1] += 5*cheek*ramp((1614-y)/20)
p[:,1] += 5*ramp((26-abs(y-1620))/17)*ramp(a/27)*ramp((49-a)/20)*ramp((z-48)/25)
covered = ramp((y-1725)/40)
p[:,0] *= 1-.17*covered
p[:,2] *= 1-.16*covered
p[:,1] -= 18*covered

inks = """171821 47382e 353743 393e51 354560 40516c 293750 1f2c43
151b2a 242d46 751e32 a6223d eadccc cab990 14213a 10121b
d49a79 bb8066 ab7059 8e5846 30201c 37251d 502e25 6c3931
bc7264 9a4944 764335 eadbd0 19141a 59402e fde9c9 ad8061
273452 3f4962 95192f 61192a 384257 626d7a 293348 4a5974""".split()
# El atlas separa cara, manos y mangas, con una zona propia para el punto.
u = 85+np.sign(x)*np.interp(a,[0,175,225,640,684,900],[0,38,44,72,78,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
h = np.interp(y,[0,895,1550,1775],[1,65,136,240])
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<65:
            col = 2
        elif j<136:
            seam = (d-44)%6 if d>43 else (j-70)%11
            col = 16 if d>=77 else 8 if d>=73 or j<69 else 6 if seam==0 else 4
        else:
            col = 16
            if j < 147: col = 8
            if d<8 and 168+d*.08 <= j <= 172+d*.15: col = 24 if j<170 else 25
            if (d>53 and j>185) or (30<d<35 and j>199) or j>227: col = 20
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(100,160):
    for i in range(177,247):
        radius = np.hypot(i-211,(j-130)*1.62)
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2.2 else 28 if radius<5 else 29 if radius<10 else 27

vertex, face, strip, tailor, panel, positions, faces, skin, save = geometry(p,weights,tri,uv)
# Montura de acetato, hueca para ver los ojos sin transparencias.
for side in (-1,1):
    brow = [(10,1713,95),(25,1717,92),(43,1719,86),(59,1714,73)]
    strip([[vertex((side*w,h+k,d),20) for w,h,d in brow] for k in (-3,3)])
    rim = []
    for rx,ry,depth in [(32,22,-4),(32,22,2),(27,17,2),(27,17,-4)]:
        row = []
        for t in np.arange(16)*np.pi/8:
            c,s = np.cos(t),np.sin(t)
            w = 37+(rx+2*s)*np.sign(c)*abs(c)**.63
            row.append(vertex((side*w,1694+ry*np.sign(s)*abs(s)**.70,104-.0028*w*w+depth),15))
        rim.append(row)
    for k in range(4):
        strip([rim[k],rim[(k+1)%4]],lambda i: [(side*np.cos(i*np.pi/8),np.sin(i*np.pi/8),0),
              (0,0,1),(-side*np.cos(i*np.pi/8),-np.sin(i*np.pi/8),0),(0,0,-1)][k],True)
    temple = [(66,1705,94),(73,1705,91),(76,1700,48),(78,1692,-12),(76,1676,-34)]
    strip([[vertex((side*w,h+k,d),15) for w,h,d in temple] for k in (-4,4)],(side,0,0))
strip([[vertex((w,1704+k-abs(w)*.22,107-abs(w)*.25),15) for w in (-10,0,10)] for k in (-3,3)])

# Motivo tejido del gorro. La costura de las coordenadas cae en la nuca.
for j in range(165,256):
    for i in range(174,256):
        dx,dy = (i-215)/20,(j-221)/27
        diag = abs(abs(dx)-abs(dy))
        col = 14 if i%2 else 9
        if j>=190:
            col = 10 if j<201 else 14
            if abs(dx)<1 and abs(dy)<1:
                if diag<.16 or abs(dx)<.18 or abs(dy)<.28: col = 12
                if diag<.06 or abs(dx)<.11 or abs(dy)<.18: col = 34
        atlas[j,i] = col
rows = []
angles = np.linspace(-np.pi,np.pi,25)
for h,w,l,j in [(1682,70,94,169),(1684,100,124,170),(1691,104,126,172),
                (1721,100,119,187),(1725,94,114,188),(1727,92,113,191),
                (1764,90,109,204),(1793,80,96,221),(1817,56,71,237),(1830,24,32,248)]:
    rows.append([vertex((w*np.sin(t)+12*ramp((h-1750)/75),
                         h+(52*np.cos(t)-9)*ramp((1810-h)/100),l*np.cos(t)-14),
                        (177+i*76/24,j)) for i,t in enumerate(angles)])
strip(rows[:2],(0,-1,0))
strip(rows[1:],lambda i:(np.sin(angles[i]),.25,np.cos(angles[i])))
top = vertex((12,1835,-14),(215,249))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))
# Pompón irregular de lana bicolor.
rows = []
for k in range(1,8):
    row = []
    for i in range(14):
        t = i*np.pi/7+k*.21
        r = 35+5*np.sin(23*i+7*k)
        row.append(vertex((14+r*np.sin(t)*np.sin(k*np.pi/8),1850-r*np.cos(k*np.pi/8),
                           -20+r*np.cos(t)*np.sin(k*np.pi/8)),8+(3*i+k)%2))
    rows.append(row)
for k in range(6):
    strip(rows[k:k+2],lambda i:(np.sin(i*np.pi/7+k*.21),(k-2.5)*.54,np.cos(i*np.pi/7+k*.21)),True)
top = vertex((14,1889,-20),9)
for i in range(14):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

# Capucha recogida, cuello acolchado y dos vueltas de bufanda.
angles = np.arange(20)*np.pi/10
rows = []
atlas[68:78,177:227] = np.repeat([7,6,5,35,10],10)
for h,w,l,shade in [(1442,117,127,7),(1475,151,154,7),(1513,149,150,6),
                    (1535,119,128,5),(1529,109,115,35),(1544,110,115,35),
                    (1553,103,109,10),(1558,107,112,35),(1596,93,105,10),(1600,79,92,35),(1594,39,44,35)]:
    blend = int(120*ramp((h-1480)/97))
    rows.append([vertex((w*np.sin(t),h-(24-19*ramp((h-1530)/70))*np.cos(t)+7*np.sin(t+h*.04),
                         l*np.cos(t)-35),(182+10*[7,6,5,35,10].index(shade),72),(3,4,blend)) for t in angles])
# Orientar cada banda según la pendiente de su sección, incluido el
# pliegue interior descendente donde el abrigo se une a la bufanda.
for k in range(8):
    def outward(i):
        t = angles[i]-np.pi/20
        dx,dy,dz = np.subtract(positions[rows[k+1][i]],positions[rows[k][i]])
        return (dy*np.sin(t),-dx*np.sin(t)-dz*np.cos(t),dy*np.cos(t))
    strip(rows[k:k+2],outward,True)
strip(rows[8:],(0,1,0),True)
panel([(h,-10,10) for h in range(918,1480,20)],5,[8,8,9,8,8])
panel([(1461,-5,5),(1436,-6,6),(1429,-4,4)],9,[36,37,36])
save("Ramon",inks,atlas)
