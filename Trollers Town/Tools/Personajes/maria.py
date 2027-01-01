"""María García · Derechos Sociales y Agenda 2030. Conjunto de Formación."""
import struct
import numpy as np
from vestuario import src, nv, nf, geometry, ramp

# Saltar la primera base UAL3 y sus seis clips de 22 pistas.
offset = 320+nv*14+nf*6
for _ in range(6):
    offset += 2+struct.unpack_from("<H",src,offset)[0]*(6+22*8)
count, size = struct.unpack_from("<HH",src,offset)
if (count,size)!=(7744,15452):
    raise ValueError("Revisar la topología de la base femenina")
skeleton = src[offset+4:offset+316]
v = np.frombuffer(src,"(3,)i2,(3,)i1,(5,)u1",count,offset+316)
faces = np.frombuffer(src,"<u2",size*3,offset+316+14*count).reshape(-1,3).astype(int)

# Conservar los ojos y sustituir las cejas y pestañas de la base.
cut = 748
if np.any((faces.min(1)<cut)&(faces.max(1)>=cut)):
    raise ValueError("El corte de cejas cruza la malla")
p = v["f0"][cut:]*.1
weights = v["f2"][cut:,:3]
tri = faces[faces.min(1)>=cut]-cut
x,y,z = p.T.copy()
a = abs(x)

# Pantalón de tiro alto, holgado en las rodillas y recogido en el tobillo.
cx,cz,rx,rz = [np.interp(y,[105,175,365,530,700,822],line) for line in [
    [115,114,110,107,103,101],[-72,-83,-88,-57,-26,-13],
    [54,73,79,79,90,98],[58,74,84,86,94,105]]]
dx = x-np.sign(x)*cx
dz = z-cz
blend = ramp((y-112)/48)*ramp((855-y)/100)
r = np.hypot(dx/rx,dz/rz)
scale = (1/np.maximum(.4,r)-1)*blend
p[:,0] += dx*scale
p[:,2] += dz*scale
p[:,1] -= 11*np.exp(-((y-161)/32)**2)
p[-200:] = np.column_stack((x,y,z))[-200:]

# Unificar la caída de las rayas y dejar holgura en la cintura.
body = ramp((y-878)/143)*ramp((1445-y)/98)*ramp((186-a)/45)
width,depth,center = [np.interp(y,[925,1030,1140,1260,1325,1420],line) for line in [
    [192,188,153,154,161,154],[135,133,117,121,125,105],[-36,-14,9,16,15,-18]]]
radius = ((a/width)**2.4+(abs(z-center)/depth)**2.4)**(1/2.4)
scale = (1/np.maximum(.5,radius)-1)*body*.88
p[:,0] += x*scale
p[:,2] += (z-center)*scale
# Separar la cintura del pantalón de la curva de la cadera.
waist = ramp((y-870)/95)*ramp((1140-y)/85)
p[:,0] *= 1+.038*waist
p[:,2] += .075*waist*(p[:,2]+30)
p[:,2] += 5*np.sin((y+.34*x)/12)*body*ramp((1170-y)/91)
# Mejillas y sonrisa.
cheek = ramp((y-1541)/42)*ramp((1652-y)/38)*ramp((z+17)/71)
p[:,0] *= 1+.115*cheek
p[:,2] += 4*cheek
p[:,1] += 1.6*ramp(a/32)*ramp((50-a)/19)*ramp((z-57)/19)*ramp((30-abs(y-1583))/18)
p[:,1] -= 8*ramp((y-1710)/47)

# En el torso la altura de textura es lineal para conservar el paso de raya.
u = 85+np.sign(x)*np.interp(a,[0,100,170,215,840],[0,42,66,79,84])
h = np.interp(y,[0,1020,1500,1536,1767],[1,47,143,150,251])
armhole = np.interp(y,[0,1255,1330,1405,1480],[235,204,146,118,124])
u = np.where((y>1210)&(y<1525),85+np.sign(x)*np.minimum(84,70*a/armhole),u)
u = np.where(y>=1525,85+25*np.arctan2(a,z+10),u)
uv = np.column_stack((u,h))
uv[y<117,1] = 5
uv[-200:,1] = np.where((y[-200:]<0)|(z[-200:]>100),2,5)
uv[:388] = (v["f2"][748:1136,3:].astype(float)-[219,234])*2+[211,130]
inks = """eeeae2 191a23 aba58b 8e886e 736f59 ece9e2 23232a bcb9ae
f6f2e7 423e36 c6a167 eadbb4 98835c 588565 a8a28a 837e6d
dda58c d39981 c88874 b66c5f 17151a 241e22 33292b 463539
c37066 9e4947 71363b f0ddd3 221819 5d392e fff2dc 3b2927""".split()
atlas = np.full((256,256),5,np.uint8)
for j in range(256):
    for i in range(171):
        d = abs(i-85)
        if j<8:
            col = 0 if j<4 else 1
        elif j<49:
            col = 2 if j<45 else 3 if j!=46 else 4
        elif j<150:
            col = 6 if (j-50)%7 in (0,1) else 5
            if (j>=84 and d>=70) or j>=133+.00165*d*d:
                col = 16
        else:
            col = 16
            if d<8 and 167+.038*d*d<=j<172+.019*d*d:
                col = 25 if j<168+.035*d*d else 8 if 169.2+.034*d*d<=j<170.9+.024*d*d else 24
            if j>230-.027*d*d or (d>49 and j>173):
                col = 21
            if 35<d<51 and j<213:
                col = 16
        atlas[j,i] = col
for i in range(len(inks)):
    r,c = divmod(i,8)
    atlas[r*9:r*9+9,176+c*9:185+c*9] = i
for j in range(100,160):
    for i in range(177,247):
        radius = np.hypot(i-211,(j-130)*1.62)
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2.2 else 28 if radius<4.8 else 29 if radius<9 else 31 if radius<10 else 27

parts = geometry(p,weights,tri,uv,skeleton)
vertex,face,strip,tailor,panel,positions,_,skin,save = parts
for side in (-1,1):
    brow = [(12,1674,89,1),(20,1679,87,4),(32,1682,84,4),(43,1682,79,3),(56,1676,68,.4)]
    strip([[vertex((side*w,h+k*size,d+4),21) for w,h,d,size in brow] for k in (-1,1)])
    edge = [(17,1655,78),(26,1660,79),(37,1661,77),(47,1659,73),(54,1656,68)]
    strip([[vertex((side*w,h+dy,d),20) for w,h,d in edge] for dy in (-1,1)])
    angles = np.arange(14)*np.pi/7
    strip([[vertex((side*(85+r*np.sin(t)),1602+1.3*r*np.cos(t),27+side*r*.35*np.sin(t)),ink)
            for t in angles] for r,ink in [(13,12),(15,11),(17,10)]],loop=True)

# Media melena ondulada. Los extremos acompañan el pecho en los giros.
for j in range(169,256):
    for i in range(176,256):
        wave = i+1.6*np.sin(j*.29+i*.1)
        atlas[j,i] = int(np.clip(21+np.cos(wave*1.5)+.6*np.sin(wave*.65)+.5*np.cos(3*i+j),20,23))


def hair(w,h,d,u,v):
    amount = int(255*ramp((1605-h)/138))
    bones = [5,3,amount] if amount<=127 else [3,5,255-amount]
    return vertex((w,h,d),(u,v),bones)


angles = np.arange(28)*np.pi/14
rows = []
for k,(height,width,length) in enumerate([(1684,87,104),(1715,91,112),
        (1749,78,97),(1772,57,72),(1785,30,39)]):
    row = []
    for i,t in enumerate(angles):
        dx,dz = np.sin(t),np.cos(t)
        bump = 3*np.sin(t*7+k*1.9)+2*np.cos(t*11-k)
        h = height+bump+max(0,dz)**3*(43-10*k)+dx*6
        row.append(hair((width+bump)*dx-3*k,h,(length+bump)*dz-15,
                        179+5*min(i,28-i),211+k*9))
    rows.append(row)
strip(rows[:3],lambda i:(np.sin(angles[i]),.4,np.cos(angles[i])),True)
strip(rows[2:],(0,1,0),True)
top = hair(-13,1790,-16,212,251)
for i in range(28):
    face(rows[-1][i-1],rows[-1][i],top,(0,1,0))
back = [rows[0][4:25]]
for k,(height,width,length,depth) in enumerate([(1654,96,116,-23),
        (1624,102,121,-26),(1593,108,124,-32),(1559,111,125,-36),
        (1523,113,119,-38),(1484,118,112,-41),(1450,115,91,-59),
        (1425,109,66,-84)]):
    row = []
    for i in range(4,25):
        t = angles[i]
        wave = 6*np.sin(i*2.7+k*1.8)+4*np.cos(i*4.3-k*.8)
        dz = np.cos(t)
        h = height+wave+max(0,dz)*max(0,1540-height)*.42+wave*ramp((1510-height)/90)
        row.append(hair((width+wave)*np.sin(t),h,depth+(length+wave)*dz,
                        179+5*min(i,28-i),206-4*k))
    back.append(row)
strip(back,lambda i:(np.sin(angles[i+4]),0,np.cos(angles[i+4])))
for idx,side in [(0,1),(-1,-1)]:
    edge = [row[idx] for row in back]
    lining = [hair(positions[q][0]*.78,positions[q][1],positions[q][2]-60,182,196) for q in edge]
    strip([edge,lining],(-side,0,1))

for n,(side,end,offset,radius) in enumerate([(1,1455,8,17),(1,1466,24,16),
        (-1,1413,0,20),(-1,1413,22,18),(-1,1430,37,13)]):
    rows = []
    for k,h in enumerate(np.linspace(1740,end,12)):
        t = k/11
        bend = ramp((1565-h)/165)
        phase = 1.68*k+n*1.72
        w = 43+48*ramp((1760-h)/110)+offset*ramp((1720-h)/175)+6*np.sin(phase)
        d = 40+6*np.cos(phase)-offset*.72
        d += 50*bend if side<0 else -78*ramp((1715-h)/138)
        size = radius*(1.18+.10*np.cos(phase))*ramp((1790-h)/88)*(1-.91*t**9)
        rows.append([hair(side*w+size*np.sin(t0),h+3*np.sin(t0+phase),
                          d+size*np.cos(t0),181+11*n+3*j,250-7*k)
                     for j,t0 in enumerate(np.arange(5)*np.pi*.4)])
    strip(rows,lambda i:(np.sin((i-.5)*np.pi*.4),0,np.cos((i-.5)*np.pi*.4)),True)
save("Maria",inks,atlas)
