"""Martín Olivares · Educación y Deportes. Conjunto de Formación."""
import numpy as np
from vestuario import body, frame_wire, geometry, neckline, ramp, v

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)
# Camiseta y chaqueta abierta con puños y cintura de canalé.
trunk = ramp((y-882)/95)*ramp((1520-y)/120)*ramp((220-a)/50)
loft = (.15+.03*np.exp(-((y-995)/46)**2))*trunk
p[:,0] *= 1+loft
p[:,2] += (p[:,2]+15)*loft
sleeve = ramp((a-171)/70)*ramp((664-a)/48)*ramp((y-1250)/100)
fold = (.21+.08*np.sin((a+.25*z)/15)*ramp((a-400)/130))*sleeve
p[:,1] += fold*(p[:,1]-1425)
p[:,2] += fold*(p[:,2]+67)
p[:,1] -= 12*ramp((y-1740)/46)
chin = ramp((y-1554)/36)*ramp((1665-y)/48)*ramp((z+10)/63)
p[:,2] += 5*chin
p[:,1] -= 5*chin
p[:,0] *= 1+.19*chin

u = 85+np.interp(abs(p[:,0]),[0,185,305,620,676,940],[0,42,61,72,78,83])
# El dorso de la chaqueta queda cerrado. Reservar la zona central al cuello.
back = ramp((-p[:,2]-5)/52)*ramp((205-a)/34)*ramp((1540-p[:,1])/65)
u = np.maximum(u,85+38*back)
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
rim = 1544-10*ramp((z+43)/64)+np.maximum(0,a-68)*1.25
h = np.interp(y,[0,909,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>205)&(y>1290),82,h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """191b22 e6e6db 252b39 303849 b71732 9f1029 80122b 631129
1a1e2b 282d3c 383b49 484858 16161d 35323d 61575a 28252c
dca47f ce9270 b57857 905c46 211d20 322b29 514039 785c49
bd7864 964e41 754335 eedfd5 17151a 503427 fde9c9 ad8061
16151b 27222a 352f32 473c36 79533d b58963 f7d5a4 fff3d1""".split()
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 1 if j<4 else 0
        elif j<60:
            col = 2
        elif j<119:
            # Abertura, cinta acolchada sobre cada hombro y ribete de la cremallera.
            edge = np.interp(j,[60,79,98,118],[16,18,18,16])
            col = 6 if j>=112 or j<63 else 5 if j==111 else 4
            if d>=edge and j<110:
                t = int(d-edge)
                col = [7,12,14,13,13,13,13,12,10,14,8][t] if t<11 else 8
            if d>=72:
                col = 16 if d>=78 else 9
        else:
            col = 16
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            if 156<j<170+.016*d*d and d<30 and grain>.56:
                col = 17
            if d<9 and 170-.08*d<=j<=173-.07*d:
                col = 24 if j<172 else 25
            # Degradado de las sienes y la nuca, dejando despejada la oreja.
            line = 226-min(36,max(0,d-16)*1.5)
            if j>line or (30<d<34 and j>199):
                col = 20 if j>215 else 22 if j>line+8+grain*3 else 19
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
for side in (-1,1):
    brow = [(8,1719,95,4),(16,1720,94,6),(30,1719,91,6),
            (43,1719,86,5),(54,1719,77,4),(64,1711,66,.6)]
    strip([[vertex((side*w,h+k*size,d+lift),20) for w,h,d,size in brow]
           for k,lift in [(-1,-2),(-.6,2),(.6,2),(1,-3)]])
    edge = [(17,1697,83),(23,1701,83),(29,1704,84),(37,1705,85),
            (44,1704,83),(50,1702,80),(54,1699,75)]
    strip([[vertex((side*w,h+dy,d),21) for w,h,d in edge] for dy in (-1,1)])

# Tupé barrido a un lado. Los mechones se dibujan en el atlas.
for j in range(172,252):
    for i in range(176,256):
        wave = np.sin(i*2.7+j*.32)+.64*np.cos(i*1.1+j*.29)+.4*np.sin(j*3+i)
        atlas[j,i] = int(np.clip(33+wave,32,35))
angles = np.linspace(-np.pi,np.pi,27)
rows = []
for k,(height,w,l,lift,shift) in enumerate([
        (1716,68,77,33,0),(1728,77,98,23,0),(1746,82,110,15,0),
        (1763,82,124,11,3),(1781,78,129,23,8),(1794,65,112,21,12),
        (1805,46,74,9,13),(1810,23,38,5,14)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        front = max(0,dz)
        wave = np.sin(12*t+.8*k)*1.6
        h = height+lift*front**2+wave+dx*front*19
        row.append(vertex(((w+wave)*dx+shift,h,(l+wave)*dz-6+max(0,-dz)**2*(l-[86,98,104,101,93,76,56,29][k])),
                           (177+3*i,174+10*k)))
    rows.append(row)
strip(rows[:6],lambda i:(np.sin(angles[i]),.15,np.cos(angles[i])))
strip(rows[5:],(0,1,0))
top = vertex((14,1814,0),(216,248))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

for side in (-1,1):
    rim = []
    for t in np.arange(22)*np.pi/11:
        c,s = np.cos(t),np.sin(t)
        w = 40+32*c-4*s+3*c*s
        rim.append((side*w,1692+28*s+4*c-5*s*s,111-.31*w+2*s))
    frame_wire(parts, rim,1.65,closed=True)
    frame_wire(parts, [(side*w,h,d) for w,h,d in [(70,1701,90),(77,1701,86),(82,1700,48),(84,1698,6),(83,1696,-16)]],1.7,(0,1,0))
    frame_wire(parts, [(side*w,h,d) for w,h,d in [(83,1697,-11),(83,1695,-29),(82,1689,-42),(72,1678,-42)]],3,(0,1,0),dark=True)
frame_wire(parts, [(-9,1698,108),(-5,1702,111),(5,1702,111),(9,1698,108)],1.9)
frame_wire(parts, [(-34,1715,102),(-16,1716,107),(16,1716,107),(34,1715,102)],1.6)
save("Martin",inks,atlas)
