"""Martín Olivares · Educación y Deportes. Conjunto de Formación."""
import numpy as np
from vestuario import body, geometry, neckline, ramp, v

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)
# Camiseta y chaqueta abierta con puños y cintura de canalé.
trunk = ramp((y-882)/95)*ramp((1520-y)/120)*ramp((220-a)/50)
loft = (.11+.035*np.exp(-((y-1115)/150)**2))*trunk
p[:,0] *= 1+loft
p[:,2] += (p[:,2]+15)*loft
sleeve = ramp((a-171)/70)*ramp((664-a)/48)*ramp((y-1250)/100)
fold = (.21+.08*np.sin((a+.25*z)/15)*ramp((a-400)/130))*sleeve
p[:,1] += fold*(p[:,1]-1425)
p[:,2] += fold*(p[:,2]+67)
# Dar más volumen al pecho y unir las clavículas con la base del cuello.
p[:,2] += 18*trunk*ramp((z+35)/100)*np.exp(-((y-1300)/170)**2)
trap = ramp((y-1360)/130)*ramp((1575-y)/92)*ramp((215-a)/115)
p[:,1] += 10*trap
neck = ramp((y-1450)/83)*ramp((1622-y)/47)*ramp((112-a)/45)*ramp((56-z)/36)
p[:,0] *= 1+.13*neck
p[:,2] += .065*(p[:,2]+38)*neck
# Suavizar la unión con la nuca antes de comprimir las cervicales.
neighbors = np.vstack((tri,tri[:,::-1]))
src,dst = neighbors[:,:2].T
count = np.maximum(1,np.bincount(src,minlength=len(p)))
soft = neck*ramp((1590-y)/35)
for _ in range(3):
    avg = np.zeros_like(p)
    np.add.at(avg,src,p[dst])
    p += (avg/count[:,None]-p)*(.48*soft[:,None])
# Mantener el orden de los anillos cervicales y repartir los pesos
# según su altura final para que no se forme un escalón al girar.
p[:,1] += (y+10*trap-p[:,1])*soft*.84
for k in np.flatnonzero((y>1470)&(y<1650)&(a<87)&(z<32)):
    height = p[k,1]
    low = 3 if height<1565 else 4
    blend = ramp((height-1450)/115) if low==3 else ramp((height-1565)/85)
    amount = round(255*blend)
    weights[k] = (low,low+1,amount) if amount<128 else (low+1,low,255-amount)
p[:,1] -= 12*ramp((y-1740)/46)
# Mejillas altas y mandíbula redondeada. Las UV siguen la pose original.
front = ramp((z+14)/52)
jaw = front*ramp((y-1562)/24)*ramp((1650-y)/38)
p[:,0] *= 1+jaw*np.interp(y,[1570,1594,1612,1638],[.16,.22,.15,.07])
p[:,2] += jaw*(3+6*ramp(a/43))
p[:,1] += jaw*(1-2*ramp(a/48))
cheek = front*np.exp(-((y-1659)/32)**2-((a-47)/25)**2)
p[:,0] += 10*np.sign(x)*cheek
p[:,2] += 10*cheek
p[:,1] += 4*cheek
# Nariz corta, con la punta redondeada y las aletas algo más anchas.
nose = ramp((z-83)/14)*ramp((35-abs(y-1651))/20)
p[:,0] *= 1+.17*nose
p[:,1] += 3*nose
p[:,2] -= 4*nose
p[:,2] += 3*front*np.exp(-((a-16)/7)**2-((y-1648)/6)**2)
# Sonrisa cerrada. La comisura derecha sube más al sonreír.
mouth = ramp((z-53)/22)*ramp((23-abs(y-1622))/14)*ramp((46-a)/16)
corner = ramp(a/31)
p[:,0] += .15*x*mouth
p[:,1] += (3.4+(8.6+2.4*np.sign(x))*corner)*mouth
p[:,2] -= 4*corner*mouth
# El párpado inferior acompaña al pómulo. Conservar el iris circular.
lid = front*ramp((24-abs(y-1697))/15)*ramp((27-abs(a-35))/12)
lid[:388] = 0
p[:,1] += lid*(1.0-.12*(y-1697)+.035*(a-35))
p[:,2] += 1.65*lid*ramp((1698-y)/5)
p[:388,1] += .4
p[:388,2] -= .55
# Suavizar la unión con el pelo en la nuca.
p[:,2] += 6*ramp((y-1650)/80)*ramp((-z-44)/45)

u = 85+np.interp(abs(p[:,0]),[0,185,305,620,676,940],[0,42,61,72,78,83])
# El dorso de la chaqueta queda cerrado. Reservar la zona central al cuello.
back = ramp((-p[:,2]-5)/52)*ramp((205-a)/34)*ramp((1540-p[:,1])/65)
u = np.maximum(u,85+38*back)
rim = 1554-18*ramp((z+43)/64)+np.maximum(0,a-68)*1.25
h = np.interp(y,[0,909,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-10*trap-rim)*.34,-40,18),h)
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
h[under] = 138+(h[under]-138)*ramp((z[under]+5)/55)
ear = (a>74)&(z<0)&(y>1624)&(y<1722)
u[ear],h[ear] = 138,218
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
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(100,160):
    for i in range(177,247):
        radius = np.hypot(i-211,(j-130)*1.62)
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2.2 else 28 if radius<4.8 else 29 if radius<10 else 27


def gradient(start,end,n):
    first = len(inks)
    for rgb in np.linspace(list(bytes.fromhex(start)),list(bytes.fromhex(end)),n):
        inks.append(bytes(np.rint(rgb).astype(np.uint8)).hex())
    return first


# Pintar en coordenadas de la cara antes de la sonrisa. El ruido queda
# horneado y no requiere muestras adicionales por píxel durante la partida.
beard = gradient(inks[16],"22191c",48)
lip = gradient("e68f80","562930",16)
flush = gradient(inks[16],"aa5949",24)
hair = gradient("13121a","534039",20)
rng = np.random.default_rng(83)
grain = rng.standard_normal((120,171))
t = np.interp(np.arange(171),cols,angles_uv)
w = 98*np.tan(np.minimum(t,.9))
level = np.interp(np.arange(136,256),rows_uv,heights)[:,None]
upper = np.interp(t,[0,.23,.4,.69,1.1,1.35,1.55],
                  [1604,1615,1633,1649,1662,1683,1700])
lower = 1574+12*t+45*np.maximum(0,t-.86)
density = ramp((upper-level)/23)*ramp((level-lower)/10)*ramp((1.58-t)/.25)
tone = density*(.31+.27*ramp((1616-level)/30)+.16*grain)
# Compartir el borde superior del labio y la caída hacia las comisuras.
# Así el bigote sigue la sonrisa incluso después de deformar la malla.
seam = 1622.6+.7*np.sin(w*.17)+.067*w
lip_top = seam+(4.5+1.3*np.sin(.22*w))*ramp((31-w)/23)
distance = level-lip_top+3*ramp((w-24)/10)
band = ramp((distance+1.6)/2.6)*ramp((9-distance)/5)*ramp((35-w)/8)
tone = np.maximum(tone,band*(.53+.15*grain-.23*ramp((5-w)/5)))
tuft = ramp((6-abs(level-1610))/4)*ramp((11-w)/7)
tone = np.maximum(tone,tuft*(.31+.14*grain))
tone += .3*np.exp(-((w-30)/3)**2-((level-1623)/5)**2)
tone += .58*np.exp(-((w-10)/4)**2-((level-1645)/2)**2)
edge = np.interp(t,[0,.5,.9,1.21,1.4,1.57,1.8,2.1,2.65,np.pi],
                 [1756,1759,1748,1725,1665,1700,1696,1652,1635,1635])
fade = ramp((level-edge+3)/12)
tone = np.maximum(tone,fade*(.73+.24*ramp((level-edge)/30)+.04*grain))
skin_map = beard+np.rint(47*np.clip(tone,0,1))
blush = 6*np.exp(-((level-1658)/20)**2-((t-.58)/.32)**2)
blush += 7*np.exp(-((level-1699)/13)**2-((t-.38)/.19)**2)
skin_map = np.where(tone<.02,flush+np.rint(blush),skin_map)
lips = (w<30)&(level>seam-6.1*ramp((31-w)/26))&(level<lip_top)
colour = lip+np.where(abs(level-seam)<1,11,np.where(level>seam,5,1))
atlas[136:,:171] = np.where(lips,colour,skin_map)

parts = geometry(p,weights,tri,uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
for side in (-1,1):
    brow = [(9,1719,95,1),(15,1721,95,3.8),(25,1723,93,3.8),
            (37,1724,89,3.7),(46,1723,85,3.3),(55,1719,78,2),(62,1715,68,.4)]
    strip([[vertex((side*w,h+k*size,d+lift),ink) for w,h,d,size in brow]
           for k,lift,ink in [(-1,-3,22),(-.6,2,21),(.6,2,20),(1,-3,22)]])
    edge = [(18,1697,83),(24,1699,83),(30,1701,85),(37,1702,85),
            (44,1702,83),(50,1701,80),(54,1699,75)]
    strip([[vertex((side*w,h+dy,d),21) for w,h,d in edge] for dy in (-.6,.8)])

# Tupé barrido a un lado. Los mechones se dibujan en el atlas.
for j in range(172,252):
    for i in range(176,256):
        f = i+.15*j+2.6*np.sin(i*.22+j*.081)
        atlas[j,i] = hair+round(7+3*np.sin(f*1.9)+2*np.cos(f*.7)+np.sin(j*.3))
angles = np.linspace(-np.pi,np.pi,27)
rows = []
for k,(height,w,l,lift,shift) in enumerate([
        (1716,74,77,33,0),(1728,79,99,23,0),(1746,82,110,15,0),
        (1763,88,112,11,3),(1781,85,109,19,8),(1794,73,94,18,12),
        (1809,54,74,9,13),(1816,25,38,5,14)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        front = max(0,dz)
        wave = np.sin(10*t+.8*k)*3.2
        h = height+lift*front**2+wave+dx*front*7
        row.append(vertex(((w+wave)*dx+shift,h,(l+wave)*dz-6+max(0,-dz)**2*(l-[99,108,109,100,86,74,56,29][k])),
                           (177+3*i,174+10*k)))
    rows.append(row)
strip(rows[:6],lambda i:(np.sin(angles[i]),.15,np.cos(angles[i])))
strip(rows[5:],(0,1,0))
top = vertex((14,1820,0),(216,248))
for i in range(1,len(angles)):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))

# Mechones ondulados barridos desde la raya. Se estrechan hacia las sienes.
for start,end,rise,drop,width in [
        (-23,-76,12,45,19),(-20,-76,25,30,18),(-14,-64,20,20,16),
        (-29,16,14,30,13),(-23,46,26,18,19),(-14,68,31,24,21),
        (16,80,20,40,18),(33,78,6,48,17)]:
    rows = []
    for k,s in enumerate(np.linspace(0,1,8)):
        wave = np.sin(s*np.pi)
        cx = start+(end-start)*s+5*np.sin(2*np.pi*s)*np.sign(end)
        cy = 1773+rise*wave-drop*s
        cz = 90+14*wave-76*(abs(cx)/85)**2
        radius = width*(.62+.52*wave-.43*s**4)
        row = []
        for j,angle in enumerate(np.arange(6)*np.pi/3):
            offset = radius*np.cos(angle)
            row.append(vertex((cx+offset*s*np.sign(end),cy+offset*(1-.5*s),
                               cz+radius*np.sin(angle)),(178+11*j,174+10*k)))
        rows.append(row)
    strip(rows,lambda i:(np.sign(end)*np.cos((i-.5)*np.pi/3),
                         np.cos((i-.5)*np.pi/3),np.sin((i-.5)*np.pi/3)),loop=True)

# Acortar el cuello tras añadir el pelo y las cejas. Así todo el cráneo
# conserva sus proporciones y la transición se reparte sobre las cervicales.
for i, (px,py,pz) in enumerate(positions):
    if py>1470 and abs(px)<220:
        offset = 29*ramp((py-1450)/146)*ramp((210-abs(px))/95)
        positions[i] = (px,py-offset,pz)
save("Martin",inks,atlas)
