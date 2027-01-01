"""Manuel Rocamora, Sanidad. Figura del primer plano de Formación."""
import numpy as np
from vestuario import cuffs, geometry, ramp, t_shirt, v

p, weights, tri, x, y, z = t_shirt()
a = abs(x)
# Camiseta de algodón de corte recto y cuello redondo.
cloth = ramp((y-840)/115)*ramp((1480-y)/120)*ramp((226-a)/54)
p[:,0] *= 1+.115*cloth
p[:,2] += .11*cloth*(p[:,2]+10)
neck = ramp((y-1480)/55)*ramp((1630-y)/42)*ramp((94-a)/36)
p[:,0] *= 1+.12*neck
p[:,2] += .10*neck*(p[:,2]+37)
# Mejillas llenas y mentón redondeado. Conservar las órbitas de los ojos.
cheek = ramp((y-1550)/41)*ramp((1706-y)/47)*ramp((z+31)/70)
p[:,0] *= 1+.17*cheek
p[:,2] += 5*cheek
p[:,1] -= 4*cheek
p[:,0] *= 1+.16*ramp((z-87)/17)*ramp((33-abs(y-1651))/20)
covered = ramp((y-1730)/48)
p[:,1] -= 14*covered
p[:,0] *= 1-.12*covered
p[:,2] *= 1-.11*covered

u = 85+np.sign(x)*np.interp(a,[0,185,305,345,420,940],[0,42,61,72,80,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
rim = 1529-33*ramp((z+40)/107)+.006*a*a
h = np.interp(y,[0,915,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>200)&(y>1290),82,h)
h = np.where((y>1570)&(y<1620),140+(h-140)*ramp((z+7)/50),h)
u = np.where(a>230,np.clip(72+.15*(a-325),54,82)+85,u)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """e9e6db 232632 2b3546 364257 35383e 303337 26272e 202227
faf8ee eeece3 e2dfd8 d7d5ce babbbd b3b4b1 979898 747378
d4a080 bf886a 9c6f58 715043 211b19 352822 51382b 674939
c07a69 9b544c 7a463a ebdad0 191514 523a2a f8ebda 33251e""".split()
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<60:
            col = 2
        elif j<119:
            col = 16 if d>=72 else 6 if j>=114 else 5 if j==113 or j<62 else 4
        else:
            col = 16
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            if 151<j<177+.023*d*d and d<33 and j<200:
                density = min(1.,(177+.023*d*d-j)/6,(j-151)/9,d/17+.49,(33-d)/5)
                col = 21 if density+.32*grain>1.18 else 19 if density+.32*grain>.87 else 18 if density+.32*grain>.45 else 17
            if d<9 and 175-.21*d<=j<=178-.22*d:
                col = 19 if grain<.28 else 18
            if d<8 and 171-.10*d<=j<=174-.12*d:
                col = 24 if j<173 else 25
            if j>223-min(22,d*d*.019) or (30<d<35 and j>198) or (d>48 and j>182+.04*(d-63)**2):
                col = 20 if grain<.28 else 21
            if 35<d<51 and j<209-.18*(d-41)**2:
                col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(100,160):
    for i in range(177,247):
        radius = np.hypot(i-211,(j-130)*1.62)
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2.2 else 28 if radius<4.8 else 29 if radius<9 else 31 if radius<10 else 27

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
cuffs(parts,p,weights,np.flatnonzero(a>245),lambda dy: 5)
for side in (-1,1):
    brow = [(8,1716,95,4),(16,1717,94,6),(30,1719,91,6),
            (43,1719,86,5),(54,1716,77,4),(64,1711,66,.6)]
    strip([[vertex((side*w,h+k*size,d+lift),20) for w,h,d,size in brow]
           for k,lift in [(-1,-2),(-.6,2),(.6,2),(1,-3)]])
    edge = [(17,1697,83),(23,1701,83),(29,1704,84),(37,1705,85),
            (44,1704,83),(50,1702,80),(54,1699,75)]
    strip([[vertex((side*w,h+dy,d),21) for w,h,d in edge] for dy in (-1,1)])

# Gorra de seis paneles, con banda interna, costuras y botón superior.
angles = np.arange(36)*np.pi/18
rows = []
for k,(height,w,l,shade) in enumerate([(1714,74,95,14),(1713,87,111,12),
        (1717,88,112,10),(1721,88,112,9),(1750,86,109,9),(1781,78,99,9),
        (1803,60,76,9),(1815,33,43,9),(1819,9,11,10),(1823,7,9,9)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        seam = 3<=k<=7 and i%6==0
        rise = (23*dz-4*dx)*ramp((1818-height)/95)
        row.append(vertex(((w-seam)*dx,height+rise-seam,(l-seam)*dz-10),11 if seam else shade))
    rows.append(row)
strip(rows[:2],(0,-1,0),True)
strip(rows[1:6],lambda i:(np.sin(angles[i]),.15,np.cos(angles[i])),True)
strip(rows[5:],(0,1,0),True)
top = vertex((0,1825,-10),9)
for i in range(len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

# Visera curvada con envés gris y borde doblado, sin material adicional.
brim = []
for depth,drop,ink in [(0,0,10),(.45,0,9),(.92,0,9),(.98,0,11),
                       (1,-1,10),(1,-4,11),(.97,-5,13),(.45,-5,13),(0,-5,13)]:
    row = []
    for f in np.linspace(-1,1,21):
        w = (77+1.5*np.sin(depth*np.pi))*f
        back = 96-55*f*f
        front = 179-38*f*f-39*f**8
        h = 1740-16*f*f-3*f-6*depth**2
        row.append(vertex((w,h+drop,back+depth*(front-back)),ink))
    brim.append(row)
strip(brim[:5],(0,1,0))
strip(brim[4:7],(0,0,1))
strip(brim[6:],(0,-1,0))
for i,side in [(0,-1),(-1,1)]:
    strip([[row[i] for row in brim[:4]],[row[i] for row in reversed(brim[5:])]],(side,0,0))
    face(brim[3][i],brim[4][i],brim[5][i],(side,0,0))
save("Manuel",inks,atlas)
