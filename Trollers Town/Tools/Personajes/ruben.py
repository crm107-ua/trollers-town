"""Rubén Agulló, Presidencia y Justicia. Conjunto de Formación."""
import numpy as np
from vestuario import body, geometry, hood, neckline, ramp, short_hair_and_brows, v

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)
# Sudadera holgada con puños y cintura de canalé.
trunk = ramp((y-882)/95)*ramp((1520-y)/120)*ramp((220-a)/50)
loft = (.11+.03*np.exp(-((y-995)/46)**2))*trunk
p[:,0] *= 1+loft
p[:,2] += (p[:,2]+15)*loft
sleeve = ramp((a-171)/70)*ramp((664-a)/48)*ramp((y-1250)/100)
fold = (.21+.08*np.sin((a+.25*z)/15)*ramp((a-400)/130))*sleeve
p[:,1] += fold*(p[:,1]-1425)
p[:,2] += fold*(p[:,2]+67)
p[:,1] -= 9*ramp((y-1740)/46)
chin = ramp((y-1554)/36)*ramp((1665-y)/48)*ramp((z+10)/63)
p[:,2] += 5*chin
p[:,1] -= 5*chin
p[:,0] *= 1-.045*chin

u = 85+np.sign(x)*np.interp(a,[0,185,305,620,676,940],[0,42,61,72,78,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
rim = 1536-17*ramp((z+15)/72)+np.maximum(0,a-41)*1.4
h = np.interp(y,[0,909,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>205)&(y>1290),82,h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """181c22 e6e6db 293142 454959 57645e 4d5b55 414f4b 303b39
63736b 71817a 91a49c b6c5ba c5cec6 adbaad 959d92 303b37
d39a76 c88b69 b57756 925f45 2a211e 3d2c24 51382b 674939
b47360 994f40 784535 eadbd0 19141a 59402e fde9c9 ad8061
16161b 28212a 343039 484149 697478 8a9698 b6bfbf d8dddd""".split()
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 1 if j<4 else 0
        elif j<60:
            col = 2
        elif j<119:
            col = 16 if d>=78 else 6 if d>=72 or j<63 else 4
        else:
            col = 16
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            if 152<j<171+.019*d*d and d<30 and j<191 and grain>.14:
                col = 18 if grain>.72 else 17
            if d<9 and 173-.21*d<j<175-.26*d:
                col = 18 if grain<.35 else 17
            if d<8 and 170-.08*d<=j<=173-.07*d:
                col = 24 if j<172 else 25
            if j>223-min(26,d*d*.022) or (30<d<35 and j>198) or (d>48 and j>181+.04*(d-63)**2):
                col = 20 if grain<.25 else 21
            if 35<d<51 and j<209-.18*(d-41)**2:
                col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(100,160):
    for i in range(177,247):
        radius = np.hypot(i-211,(j-130)*1.62)
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2.2 else 28 if radius<4.8 else 29 if radius<10 else 27

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
short_hair_and_brows(parts,atlas)

# Mechones curvados sobre la frente con puntas de distinta longitud.
for n in range(9):
    cx = -51+12.6*n
    length = 52+9*np.sin(2.4*n)+6*np.cos(n)
    rows = []
    for k in range(6):
        f = k/5
        row = []
        for off in (-1,0,1):
            w = cx+10*np.sin(4.4*f+.12*n)+off*(13-12*f*f)
            height = 1788-length*f-abs(cx)*.17
            depth = 47+49*np.sin(f*2.05)+5*f-.007*w*w+5*(1-abs(off))
            row.append(vertex((w,height,depth),(183+7*n+off*4,239-12*k)))
        rows.append(row)
    strip(rows)

# Montura rectangular en la coronilla, inclinada hacia las sienes.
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
    corners = [(-28,14),(-25,20),(25,20),(31,16),(29,-12),
               (23,-19),(-19,-19),(-26,-13)]
    def glass(dx,dy,scale,lift,ink):
        w = 38+scale*dx
        return vertex((side*w,1814-.002*w*w-.71*dy*scale+lift,
                       16+.7*dy*scale+.8*lift),ink)
    rim = [[glass(dx,dy,r,lift,ink) for dx,dy in corners]
           for r,lift,ink in [(1.08,-4,32),(1.08,2,32),(.93,2,33),(.93,-2,32)]]
    strip(rim,(0,.7,.71),True)
    edge = [glass(dx,dy,.94,0,34) for dx,dy in corners]
    center = glass(0,0,1,1,35)
    for i in range(len(edge)):
        face(edge[i-1],edge[i],center,(0,.7,.71))
    rod((side*70,1795,26),(side*86,1746,2),3.7,32)
    rod((side*86,1746,2),(side*76,1687,-26),3,32)
rod((-13,1811,19),(13,1811,19),3,32)

hood(parts)

# Cordones y estampado claro, proyectados con los pesos del pecho.
for side in (-1,1):
    cord = []
    for k,h in enumerate([1440,1416,1385,1350,1310,1280,1270]):
        w = side*(27+6*np.sin(k*.91+side))
        cord.append([tailor(w+off,h+side*k*2,rise+max(0,h-1370)*.83,6 if k<5 else 7)
                     for off,rise in [(-4,12),(0,15),(4,12)]])
    strip(cord)
    panel([(1098,61,80),(1120,47,63),(1180,15,32),(1220,21,38),
           (1255,39,54),(1294,46,61),(1325,34,48),(1342,0,24)],6,[10,11,10],side)
    panel([(970,98,118),(1045,103,124),(1100,65,84)],6,[5,6],side)
save("Ruben",inks,atlas)
