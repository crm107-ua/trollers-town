"""Stivo Martínez, Hacienda. Conjunto de Formación."""
import numpy as np
from vestuario import body, geometry, neckline, ramp, v

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)
# Sudadera holgada con puños y cintura de canalé.
trunk = ramp((y-882)/95)*ramp((1520-y)/120)*ramp((220-a)/50)
loft = (.065+.03*np.exp(-((y-995)/46)**2))*trunk
p[:,0] *= 1+loft
p[:,2] += (p[:,2]+15)*loft
sleeve = ramp((a-171)/70)*ramp((664-a)/48)*ramp((y-1250)/100)
fold = (.21+.08*np.sin((a+.25*z)/15)*ramp((a-400)/130))*sleeve
p[:,1] += fold*(p[:,1]-1425)
p[:,2] += fold*(p[:,2]+67)
# Hombros amplios y cuello corto que se funde con la barba.
trap = ramp((y-1370)/122)*ramp((1582-y)/95)*ramp((211-a)/105)
p[:,1] += 11*trap
neck = ramp((y-1460)/77)*ramp((1632-y)/59)*ramp((118-a)/54)*ramp((57-z)/37)
p[:,0] *= 1+.17*neck
p[:,2] += .08*(p[:,2]+38)*neck
# Suavizar la unión con la nuca antes de comprimir las cervicales.
neighbors = np.vstack([np.roll(order,k,axis=1) for order in (tri,tri[:,::-1]) for k in range(3)])
src,dst = neighbors[:,:2].T
count = np.maximum(1,np.bincount(src,minlength=len(p)))
soft = neck*ramp((1590-y)/35)
for _ in range(3):
    avg = np.zeros_like(p)
    np.add.at(avg,src,p[dst])
    p += (avg/count[:,None]-p)*(.48*soft[:,None])
# Mantener el orden de los anillos cervicales y repartir los pesos
# según su altura final para que no se forme un escalón al girar.
p[:,1] += (y+11*trap-p[:,1])*soft*.84
for k in np.flatnonzero((y>1470)&(y<1650)&(a<87)&(z<32)):
    height = p[k,1]
    low = 3 if height<1565 else 4
    blend = ramp((height-1450)/115) if low==3 else ramp((height-1565)/85)
    amount = round(255*blend)
    weights[k] = (low,low+1,amount) if amount<128 else (low+1,low,255-amount)
# Mandíbula ancha, barba redondeada y volumen en los laterales del mentón.
front = ramp((z+20)/56)
jaw = front*ramp((y-1554)/29)*ramp((1665-y)/57)
p[:,0] *= 1+jaw*np.interp(y,[1570,1593,1617,1650],[.20,.205,.15,.06])
p[:,2] += jaw*(10+3*ramp(a/43))
p[:,1] -= jaw*(10.5-2*ramp(a/48))
cheek = front*np.exp(-((y-1659)/34)**2-((a-47)/25)**2)
p[:,0] += 8.6*np.sign(x)*cheek
p[:,2] += 9*cheek
p[:,1] += 2*cheek
# Dorso largo y recto con punta redondeada.
nose = ramp((z-83)/17)*ramp((46-abs(y-1658))/24)
p[:,2] += 2.3*nose
p[:,0] *= 1+.15*nose
p[:,1] -= 1.5*nose
p[:,2] += 1.8*front*np.exp(-((a-14)/6)**2-((y-1648)/5)**2)
# Los laterales de la cara se estrechan ligeramente bajo los pómulos.
p[:,0] *= 1-.028*front*np.exp(-((y-1622)/19)**2)*ramp(a/52)
# Sonrisa leve, una comisura más alta y párpados relajados.
mouth = ramp((z-55)/19)*ramp((22-abs(y-1622))/14)*ramp((44-a)/15)
p[:,0] += .085*x*mouth
p[:,1] += (3.5+2.8*np.exp(-(a/13)**2)+(5.7-1.6*np.sign(x))*ramp(a/30))*mouth
p[:,2] -= 2.7*mouth*ramp(a/30)
eye = ramp((25-abs(y-1697))/15)*ramp((a-6)/12)*ramp((66-a)/13)*ramp((z-51)/19)
eye[:388] = 0
p[:,1] += (.14*(1697-y)+.84-.065*(a-35)+.25*np.sign(x))*eye
p[:,2] += 1.4*eye*ramp((1698-y)/6)
p[:388,2] -= .45
# Suavizar las facetas de la barba sin alterar la boca ni las orejas.
chin = ramp((1616-y)/18)*ramp((y-1558)/20)*front*(np.bincount(src,minlength=len(p))>0)
for _ in range(3):
    avg = np.zeros_like(p)
    np.add.at(avg,src,p[dst])
    p += np.clip(avg/count[:,None]-p,-3,3)*(.32*chin[:,None])
p[:,1] -= 21*ramp((y-1740)/46)
p[:,0] *= 1-.08*ramp((y-1740)/38)

u = 85+np.sign(x)*np.interp(a,[0,185,305,620,676,940],[0,42,61,72,78,83])
rim = 1556-17*ramp((z+44)/72)+.003*a*a
h = np.interp(y,[0,909,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>205)&(y>1290),82,h)
# Reservar más resolución a los labios y la barba que a la nuca.
angles_uv = [0,.33,.72,1.3,1.9,np.pi]
cols = [3,52,90,124,145,168]
heights = [1570,1596,1615,1642,1662,1718,1775,1811]
rows_uv = [138,150,169,200,211,235,250,254]
head = y>1570
u[head] = np.interp(np.arctan2(a[head],z[head]+9),angles_uv,cols)
h[head] = np.interp(y[head],heights,rows_uv)
under = head & (y<1620)
h[under] = 138+(h[under]-138)*ramp((z[under]+22)/57)
ear = (a>74)&(z<0)&(y>1624)&(y<1722)
u[ear],h[ear] = 138,218
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """181c22 e6e6db 293142 454959 a6a6a9 969699 828286 202027
afafb0 9b9b9e 76767a b6c5ba c5cec6 adbaad 959d92 303b37
d69c81 c48d77 a57464 83594a 19161a 241e21 30272a 403337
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
            # Canalé gris, costuras raglán y camiseta negra bajo el cuello.
            col = 9 if i%2 else 4
            if abs(d-(117-j)*.94-13)<1 and j>80:
                col = 6
            if j<64 or j>=105 or d>=72:
                col = 6 if j in (104,105) or i%2 else 5
            if j>=112:
                col = 7
            if d>=78:
                col = 16
        else:
            col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i


def gradient(start,end,n):
    first = len(inks)
    for rgb in np.linspace(list(bytes.fromhex(start)),list(bytes.fromhex(end)),n):
        inks.append(bytes(np.rint(rgb).astype(np.uint8)).hex())
    return first


# Iris castaño con limbo oscuro, pupila y reflejo bajo el párpado.
iris = gradient("21191a","92603d",16)
j,i = np.mgrid[100:160,177:247]
radius = np.hypot(i-211,(j-130)*1.62)
angle = np.arctan2((j-130)*1.62,i-211)
shade = 7+2*np.sin(17*angle)+1.4*np.cos(24*angle)-.72*(j-130)
eye_map = iris+np.rint(np.clip(shade,0,15))
eye_map = np.where(radius<4.6,28,np.where(radius>9,iris,eye_map))
eye_map = np.where(radius>10.5,27,eye_map)
atlas[100:160,177:247] = np.where(np.hypot(i-208,(j-131)*1.4)<2.1,30,eye_map)

# Pintar en coordenadas de la cara antes de la sonrisa. El ruido queda
# horneado y no requiere muestras adicionales por píxel durante la partida.
beard = gradient(inks[16],"17151b",48)
lip = gradient("e68f80","562930",16)
flush = gradient(inks[16],"aa5949",24)
hair = gradient("111118","473941",20)
rng = np.random.default_rng(109)
grain = rng.standard_normal((120,171))
t = np.interp(np.arange(171),cols,angles_uv)
w = 98*np.tan(np.minimum(t,.9))
level = np.interp(np.arange(136,256),rows_uv,heights)[:,None]
# Barba más cerrada en la mandíbula, con una zona clara bajo el labio.
upper = np.interp(t,[0,.15,.23,.32,.49,.73,1.05,1.34,1.56],
                  [1613,1609,1617,1633,1646,1656,1668,1685,1700])
lower = 1562+11*t+76*np.maximum(0,t-.78)
fiber = .64*grain+.36*np.roll(grain,1,axis=0)
density = ramp((upper-level+2*fiber)/17)*ramp((level-lower+3*fiber)/21)*ramp((1.53-t)/.31)
tone = density*(.56+.36*ramp((1645-level)/49)+.105*fiber+.055*grain)
# El bigote termina en las comisuras y comparte curva con el labio.
seam = 1622.6+.62*np.sin(w*.17)+.055*w
lip_top = seam+(4.2+1.25*np.sin(.22*w))*ramp((30-w)/19)
distance = level-lip_top+4*ramp((w-23)/11)
band = ramp((distance+1.3)/3)*ramp((13-distance)/8)*ramp((39-w)/9)
tone = np.maximum(tone,band*(.64+.14*fiber-.17*ramp((6-w)/6)))
tuft = ramp((9-abs(level-1604))/5)*ramp((11-w)/7)
tone = np.maximum(tone,tuft*(.54+.14*fiber))
tone = np.maximum(tone,ramp((1619-level)/19)*ramp((level-lower)/9)
                  *ramp((.36-t)/.17)*(.57+.14*fiber))
tone += .22*np.exp(-((w-29)/3)**2-((level-1623)/5)**2)
tone += .52*np.exp(-((w-10)/4)**2-((level-1645)/2)**2)
edge = np.interp(t,[0,.5,.9,1.21,1.4,1.57,1.8,2.1,2.65,np.pi],
                 [1757,1760,1748,1724,1663,1700,1696,1652,1635,1635])
fade = ramp((level-edge+4+1.4*grain)/21)
tone = np.maximum(tone,fade*(.73+.24*ramp((level-edge)/30)+.04*grain))
skin_map = beard+np.rint(47*np.clip(tone,0,1))
blush = 10*np.exp(-((level-1658)/20)**2-((t-.58)/.32)**2)
# Sombra orbital y pliegue suave sobre la línea de las pestañas.
orbit = np.exp(-((t-.39)/.22)**2)
blush += orbit*(7*np.exp(-((level-1695)/14)**2)+8*np.exp(-((level-1707)/3.7)**2))
blush += 4*np.exp(-((level-1655)/12)**2-((t-.08)/.14)**2)
blush = np.clip(blush+.47*grain,0,23)
skin_map = np.where(tone<.02,flush+np.rint(blush),skin_map)
lips = (w<30)&(level>seam-6.8*ramp((30-w)/26))&(level<lip_top)
colour = lip+np.where(abs(level-seam)<.94,12,np.where(level>seam,6,2))
colour = colour+np.rint(2*ramp((w-15)/15)-1.5*np.exp(-((level-seam+3)/1.4)**2))
atlas[136:,:171] = np.where(lips,colour,skin_map)

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
for side in (-1,1):
    brow = [(9,1718,95,.35),(12,1718.4,95,1.7),(17,1719,94,2.7),
            (23,1719.8,93,3.3),(30,1720.8,91.5,3.6),(36,1721.6,89,3.55),
            (41,1721.7,87,3.2),(46,1721,84,2.8),(51,1719.6,81,2.2),
            (56,1717,76,1.55),(61,1713,69,.35)]
    strip([[vertex((side*w,h+k*size+side*.65,d+lift),ink) for w,h,d,size in brow]
           for k,lift,ink in [(-1,-2,18),(-.55,1.3,23),(.48,1.3,22),(1,-2,18)]])
    edge = [(18,1697,83),(24,1699.8,83),(30,1702,85),(37,1702.7,85),
            (44,1701.5,83),(50,1700,80),(54,1697,75)]
    strip([[vertex((side*w,h+dy,d),21) for w,h,d in edge] for dy in (-.6,.7)])

# Ondas cortas sobre una base irregular. El relieve fino queda en el atlas.
j,i = np.mgrid[168:256,176:256]
phase = i+2.6*np.sin(i*.48+j*.46)+1.2*np.sin(j*.68-i*.41)
shade = 8+3.8*np.sin(phase*1.9)+2.6*np.cos(phase*.9)+rng.normal(0,1.1,i.shape)
atlas[168:,176:] = hair+np.clip(np.rint(shade),0,19)
# Casquete continuo. Concentrar los anillos en las sienes y la frente.
# Los relieves varían de fase con la altura para dibujar ondas sin púas.
angles = np.interp(np.arange(49),[0,8,24,40,48],[-np.pi,-1.47,0,1.47,np.pi])
rows = []
for k,(height,width,depth,back,lift) in enumerate([
        (1701,66,73,91,54),(1718,72,89,101,41),(1732,74,96,106,32),
        (1744,76,98,107,25),(1755,76,99,105,22),(1768,74,100,101,17),
        (1780,69,97,94,14),(1791,61,87,85,11),(1801,50,73,70,7),
        (1808,36,55,50,5),(1812,20,32,28,2)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        relief = (.44+.56*max(0,dz))*np.sin(.26*(k+1))
        phase = 11*t+1.7*np.sin(1.28*k+3*t)
        wave = relief*(2.3*np.sin(phase)+1.7*np.cos(17*t-1.42*k)+1.5*np.cos(6*t+k))
        h = height+1.05*wave+max(0,dz)**2*lift-3*dx
        row.append(vertex(((width+wave)*dx,h,((depth if dz>0 else back)+wave)*dz-7),
                          (177+1.6*i,171+8*k)))
    rows.append(row)
strip(rows[:7],lambda i:(np.sin(angles[i]),.25,np.cos(angles[i])))
strip(rows[6:],(0,1,0))
top = vertex((0,1814,0),(215,252))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

# Mechones curvados del flequillo. Ambos extremos entran en la base.
for n,(cx,cy,radius) in enumerate([(-54,1751,9),(-36,1759,11),(-18,1758,12),
                                   (1,1751,10),(19,1757,12),(39,1753,9),(54,1749,8)]):
    rows = []
    for k,s in enumerate(np.linspace(0,1,7)):
        arc = np.sin(np.pi*s)
        px = cx+6*np.sin(s*5+n*1.6)
        py = cy+27-35*s+4*np.cos(n*2.5)
        pz = 77-.008*px**2+14*arc+2*np.sin(n*2.7)
        row = []
        for m,t in enumerate(np.arange(5)*2*np.pi/5):
            r = radius*(.48+.55*arc-.31*s)
            row.append(vertex((px+r*np.cos(t),py,pz+r*np.sin(t)),
                              (178+15*m,172+11*k+n)))
        rows.append(row)
    strip(rows,lambda i:(np.cos((i-.5)*2*np.pi/5),0,np.sin((i-.5)*2*np.pi/5)),loop=True)

for i,(px,py,pz) in enumerate(positions):
    if py>1450 and abs(px)<210:
        positions[i] = (px,py-19*ramp((py-1450)/145)*ramp((210-abs(px))/95),pz)
save("Stivo",inks,atlas)
