"""Iván Gabriel Micluti, Juventud e Infancia. Conjunto de Formación."""
import numpy as np
from vestuario import body, geometry, hood, neckline, ramp, short_hair_and_brows, v

p, weights, tri, x, y, z = body(cut=558)
a = abs(x)
weights = neckline(p, weights, tri, x, y, z)
# Sudadera holgada con puños y cintura de canalé.
trunk = ramp((y-882)/95)*ramp((1520-y)/120)*ramp((220-a)/50)
loft = (.065+.03*np.exp(-((y-995)/46)**2))*trunk
p[:,0] *= 1+loft
p[:,2] += (p[:,2]+15)*loft
sleeve = ramp((a-171)/70)*ramp((664-a)/48)*ramp((y-1250)/100)
fold = (.14+.06*np.sin((a+.25*z)/15)*ramp((a-400)/130))*sleeve
p[:,1] += fold*(p[:,1]-1425)
p[:,2] += fold*(p[:,2]+67)
p[:,1] -= 6*ramp((y-1740)/46)
# El volumen inferior de la barba sigue los pesos de la mandíbula.
chin = ramp((y-1548)/32)*ramp((1645-y)/52)*ramp((z+18)/53)
p[:,2] += 10*chin
p[:,1] -= 14*chin
p[:,0] *= 1+.095*chin
nose = ramp((z-83)/23)*ramp((33-abs(y-1651))/20)
p[:,2] += 2*nose
p[:,0] *= 1+.12*nose
# Ojos y párpados más recogidos.
eye = ramp((25-abs(y-1693))/14)*ramp((a-6)/12)*ramp((66-a)/13)*ramp((z-51)/19)
p[:,1] += .22*(1693-y)*eye

p[:,0] *= 1-.042*ramp((y-1740)/38)

u = 85+np.sign(x)*np.interp(a,[0,185,305,620,676,940],[0,42,61,72,78,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
rim = 1527-29*ramp((z+44)/72)+.003*a*a
h = np.interp(y,[0,909,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>205)&(y>1290),82,h)
h = np.where((y>1570)&(y<1618),140+(h-140)*ramp((z+9)/58),h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """202027 d6d1c7 28303d 323947 202127 191a20 13141a 0c0c10
afafb0 9b9b9e 76767a b6c5ba c5cec6 adbaad 959d92 303b37
bd8061 ac7056 965c42 814938 100e11 1b1617 261e1d 382b26
995943 70382f 64372d e0cbbc 140f10 412b21 fde9c9 ad8061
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
            # Puños de canalé, costura del hombro y cintura.
            col = 4 if abs(d-(117-j)*.94-13)>1 or j<80 else 5
            if j<64 or d>=72:
                col = 5 if i%2 else 6
            if d>=78:
                col = 16
        else:
            col = 16
            grain = np.sin(i*37+j*17)*np.cos(i*13-j*5)
            # La línea de mejilla sube a la patilla y baja en torno al labio.
            edge = np.interp(d,[0,3,7,11,18,26,32],[169,167,168,177,181,189,204])
            if d<33 and 151+max(0,d-21)*1.9<j<edge+grain*1.6:
                col = 20 if grain<-.3 else 21 if grain<.25 else 22
                if j>edge-3 or d>29:
                    col = 23 if grain<.35 else 22
            if d<12 and 173-.54*d<=j<=181-.39*d:
                col = 20 if grain<.28 else 21
            if d<8 and 169+.04*d<=j<=173+.04*d:
                col = 24 if j<172 else 25
            if j>222-min(23,d*d*.022) or (30<d<35 and j>198) or (d>48 and j>181+.04*(d-63)**2):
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
        atlas[j,i] = 30 if np.hypot(i-207,j-132)<2.2 else 28 if radius<4.8 else 29 if radius<11 else 27

parts = geometry(p,weights,tri,uv)
vertex, face, strip, _, _, positions, _, _, save = parts
hood(parts)
start = len(positions)
short_hair_and_brows(parts,atlas)

# Altura en el frontal y raya lateral. Los laterales quedan pegados a la sien.
for i in range(start,len(positions)):
    w,h,d = positions[i]
    if h < 1727 and d > 60:
        if h > 1709:
            positions[i] = (w,1716+1.1*(h-1716),d+1)
        continue
    crown = ramp((h-1732)/58)
    front = ramp((d+66)/144)
    crest = np.exp(-((w-23)/60)**2)
    positions[i] = (w+10*crown, h+crown*(8+front*(14+13*crest)), d+13*front*crown)

# Tupé peinado hacia atrás. La base entra en el pelo corto sobre la frente.
rows = []
for k in range(10):
    t = k/9
    row = []
    for n in range(19):
        u = n/9-1
        arc = np.sin(np.pi*t)
        w = (62-9*t)*u+10*t
        h = 1740+18*(1-u*u)+29*t+arc*(52-27*u*u+6*u)
        d = 74-53*u*u+30*np.sin(t*np.pi*1.45)-65*t*t
        row.append(vertex((w,h,d),(178+4*n,174+8*k)))
    rows.append(row)
for k in range(9):
    strip(rows[k:k+2],(0,np.sin(k*np.pi/9),np.cos(k*np.pi/9)))
save("Ivan",inks,atlas)
