"""Jose Alberto Oltra · camiseta y mascarilla de Formación."""
import numpy as np
from vestuario import cuffs, geometry, ramp, short_hair_and_brows, t_shirt, v

p, weights, tri, x, y, z = t_shirt()
a = abs(x)
# Dar holgura al algodón y despejar la frente.
cloth = ramp((y-840)/115)*ramp((1480-y)/120)*ramp((226-a)/54)
p[:,0] *= 1+.05*cloth
p[:,2] += .055*cloth*(p[:,2]+10)
p[:,1] -= 10*ramp((y-1740)/46)
eye = ramp((z-48)/25)*ramp((a-10)/13)*ramp((64-a)/16)*ramp((22-abs(y-1695))/12)
p[:,1] += (y-1695)*.13*eye

# La distancia al cuello dibuja la cinta interior y la franja verde.
u = 85+np.sign(x)*np.interp(a,[0,185,305,345,420,940],[0,42,61,72,80,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
rim = 1516-31*ramp((z+15)/72)+np.maximum(0,a-47)*1.25
h = np.interp(y,[0,915,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>200)&(y>1290),82,h)
u = np.where(a>230, np.clip(72+.145*(a-330),54,82)+85, u)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """171d29 353239 334358 45566a ecebe4 e1e4dc c6cec8 b1bcb9
fbf9f1 f0f0eb e8eae6 dce0dc ccd0ce a1c458 909e9f 76848b
d99f80 ca8b70 b57a5a 9a5d41 39231c 503124 684434 865938
452b20 593727 734b36 e9ded0 202024 657d86 faf8ed 455865""".split()
atlas = np.full((256,256),4,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<60:
            col = 2
        elif j<119:
            col = 16 if d>=72 else 13 if 106<=j<=108 else 6 if j in (114,118) else 4
        else:
            col = 16
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            if j>226-min(24,d*d*.022) or (30<d<35 and j>198) or (d>48 and j>181+.04*(d-63)**2):
                col = 20 if j>226 else 21 if grain<.28 else 22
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
short_hair_and_brows(parts, atlas)

# Mascarilla plisada. Cada fila define alturas en puente y mejilla,
# anchura, profundidad central, profundidad lateral y tono de tela.
rows = []
for h,edge,w,d,l,ink in [
        (1679,1662,74,107,30,12),(1681,1661,77,115,29,8),
        (1676,1656,78,119,28,9),(1674,1654,78,120,28,12),
        (1671,1651,78,121,28,8),(1650,1647,78,125,27,9),
        (1648,1645,78,121,27,12),(1644,1644,78,122,27,10),
        (1626,1639,77,121,26,8),(1624,1637,77,116,26,12),
        (1621,1636,77,116,26,10),(1604,1630,75,112,25,8),
        (1602,1628,75,107,25,12),(1599,1627,74,107,25,10),
        (1582,1621,72,97,23,9),(1576,1618,71,91,22,11),
        (1572,1616,69,84,21,8),(1569,1613,66,74,20,10),
        (1570,1612,60,39,14,12),(1581,1611,48,18,8,12)]:
    row = []
    for t in np.linspace(-np.pi/2,np.pi/2,17):
        c = np.cos(t)
        peak = ramp((h-1640)/36)
        depth = l+(d-l)*c-peak*15*(1-c**10)*c
        row.append(vertex((w*np.sin(t),edge+(h-edge)*c,depth),ink))
    rows.append(row)
strip(rows[:2],(0,1,0))
strip(rows[1:-3],lambda i:(np.sin((i-8.5)*np.pi/16),0,np.cos((i-8.5)*np.pi/16)))
strip(rows[-4:],(0,-1,0))

# Elásticos por encima y por debajo de las orejas, sin física adicional.
for side in (-1,1):
    path = [(77,1659,30),(81,1675,11),(81,1695,-10),(76,1699,-26),
            (73,1686,-37),(72,1660,-36),(72,1640,-29),(68,1626,-8),(68,1616,23)]
    loops = []
    for i,(w,h,d) in enumerate(path):
        delta = np.subtract(path[min(i+1,len(path)-1)],path[max(0,i-1)])
        normal = np.cross(delta,[1,0,0])
        normal = normal/np.linalg.norm(normal)
        loops.append([vertex((side*(w+2*np.sin(t)),h+2*np.cos(t)*normal[1],
                              d+2*np.cos(t)*normal[2]),9) for t in np.arange(6)*np.pi/3])
    for i in range(len(path)-1):
        center = np.array(path[i])*[side,1,1]
        strip(loops[i:i+2],lambda j: np.subtract(positions[loops[i][j]],center),True)
save("Oltra",inks,atlas)
