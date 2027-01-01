"""Juan Lozano · Inclusión y Migraciones. Senderista de Formación."""
import numpy as np
from vestuario import cuffs, geometry, ramp, t_shirt

# Las lentes opacas sustituyen los ojos de la base.
p, weights, tri, x, y, z = t_shirt(cut=946)
a = abs(x)
shirt = ramp((y-840)/110)*ramp((1480-y)/120)*ramp((226-a)/54)
p[:,0] *= 1+.115*shirt
p[:,2] += .12*shirt*(p[:,2]+10)
neck = ramp((y-1480)/55)*ramp((1630-y)/42)*ramp((94-a)/36)
p[:,0] *= 1+.095*neck
p[:,2] += .08*neck*(p[:,2]+37)
cheek = ramp((y-1548)/44)*ramp((1700-y)/51)*ramp((z+31)/70)
p[:,0] *= 1+.18*cheek
p[:,2] += 5*cheek
p[:,1] -= 3*cheek
p[:,0] *= 1+.20*ramp((z-87)/17)*ramp((33-abs(y-1651))/20)
p[:,1] += 3*ramp(a/32)*ramp((51-a)/19)*ramp((z-58)/18)*ramp((25-abs(y-1620))/16)
covered = ramp((y-1730)/48)
p[:,1] -= 16*covered
p[:,0] *= 1-.12*covered
p[:,2] *= 1-.11*covered

u = 85+np.sign(x)*np.interp(a,[0,185,245,325,355,940],[0,48,59,68,76,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
rim = 1531-26*ramp((z+40)/107)+.003*a*a
h = np.interp(y,[0,915,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>200)&(y>1290),82,h)
h = np.where((y>1570)&(y<1620),140+(h-140)*ramp((z+7)/50),h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
inks = """45484b 232830 313943 414852 0189cc 0781be 03639b 024979
454d49 555c55 656c64 757b73 353b39 97cf46 9c9f92 bbc1b3
d59a74 bc8163 9c654f 7c5240 241f1d 312721 483a33 615148
bf8069 985646 733c33 623729 1a1e2c 232938 303a50 41516b
10121b 1c1e28 282b34 373b42 474f54 58646a 97a1a0 b9bab2""".split()
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<60:
            col = 2 if j>12 else 1
        elif j<119:
            col = 16 if d>=72 else 6 if j>=116 else 5 if j<63 or 44<d<53 else 4
            # Las cintas se estrechan hacia el costado y pasan sobre el hombro.
            center = np.interp(j,[60,69,76,88,103,119],[57,46,34,29,25,22])
            width = np.interp(j,[63,72,78],[0,3,6])
            delta = abs(d-center)
            if delta<width:
                col = 32 if delta>width-1.1 else 35 if delta>width-2 else 34
        else:
            col = 16
            if d<10 and 170+.035*d*d<=j<=173+.018*d*d:
                col = 24 if j<172 else 25
            if j>223-min(22,d*d*.019) or (30<d<35 and j>198) or (d>48 and j>182+.04*(d-63)**2):
                col = 20
            if 35<d<51 and j<209-.18*(d-41)**2:
                col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
# Reflejo de cielo y sierra pintado en ambas lentes, sin transparencia.
for j in range(72,163):
    for i in range(176,256):
        horizon = 114+.12*(i-214)+3*np.sin(i*.15)+1.5*np.sin(i*.57)
        atlas[j,i] = 28 if j<horizon else 31 if j<122 else 30 if j<134 else 29

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
cuffs(parts,p,weights,np.flatnonzero(a>245),lambda dy: 5)
# Sombrero de senderismo. Ala de doble cara con ribete y pliegues asimétricos.
angles = np.arange(36)*np.pi/18
rows = []
for k,(height,w,l,shade) in enumerate([
        (1727,72,93,12),(1726,97,119,8),(1716,133,156,9),(1708,165,190,10),
        (1710,170,195,10),(1714,170,195,10),(1716,166,191,9),(1723,132,155,9),
        (1732,101,121,8),(1736,98,118,12),(1741,99,119,8),(1754,99,119,8),
        (1757,97,117,12),(1763,96,116,9),(1790,91,107,9),(1813,78,93,9),
        (1821,65,78,10),(1824,39,48,9),(1826,16,19,9)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        wave = (6*np.sin(3*t+.4)+5*np.cos(5*t))*ramp((w-94)/74)
        tilt = (23*dz+4*dx)*ramp((1820-height)/85)
        dent = np.sin(6*t+.5)*2*ramp((height-1754)/28)
        seam = 13<=k<=16 and i%6==0
        row.append(vertex(((w+dent-seam)*dx,height+tilt+wave-seam,
                           (l+dent-seam)*dz-11),8 if seam else shade))
    rows.append(row)
strip(rows[:5],(0,-1,0),True)
strip(rows[4:6],lambda i:(np.sin(angles[i]),0,np.cos(angles[i])),True)
strip(rows[5:9],(0,1,0),True)
strip(rows[8:16],lambda i:(np.sin(angles[i]),.1,np.cos(angles[i])),True)
strip(rows[15:],(0,1,0),True)
top = vertex((0,1825,-11),9)
for i in range(len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

# Gafas envolventes. El bisel sigue la curva de la sien.
for side in (-1,1):
    shape = [(-33,17),(-29,23),(-15,25),(13,26),(30,24),(36,20),(38,13),
             (37,-14),(34,-22),(28,-25),(-15,-25),(-23,-21),(-30,-9)]
    def lens(dx,dy,scale,lift,ink):
        w = 41+dx*scale
        return vertex((side*w,1693+dy*scale,113-.0056*w*w+lift),ink)
    rim = [[lens(dx,dy,r,lift,ink) for dx,dy in shape]
           for r,lift,ink in [(1.07,-6,32),(1.08,0,33),(1.01,2,32),(.96,1,32),(.94,-3,32)]]
    strip(rim,loop=True)
    edge = [lens(dx,dy,.96,0,(215+side*dx,118+dy)) for dx,dy in shape]
    center = lens(0,0,1,3,(215,118))
    for i in range(len(edge)):
        face(edge[i-1],edge[i],center,(0,0,1))
    arm = []
    for w,h,d,r in [(78,1706,83,9),(85,1705,68,10),(87,1701,35,7),
                    (87,1699,0,5),(85,1696,-28,4),(81,1682,-42,4)]:
        arm.append([vertex((side*(w+dw),h+r*dh,d),33)
                    for dw,dh in [(3,1),(3,-1),(-3,-1),(-3,1)]])
    strip(arm,lambda i:[(0,1,0),(side,0,0),(0,-1,0),(-side,0,0)][i],True)
    strip([[vertex((side*w,h+dy,d),13) for w,h,d in
            [(81.5,1712,83),(88.5,1708,68),(90.5,1701,41)]] for dy in (-3,2)],(side,0,0))
strip([[vertex((w,1704+dy,114+dz),32) for w in (-17,0,17)]
       for dy,dz in [(-6,-5),(-4,3),(5,3),(7,-5)]])
save("Juan",inks,atlas)
