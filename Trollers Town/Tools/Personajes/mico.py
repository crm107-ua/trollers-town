"""Carlos Micó, Industria y Turismo. Conjunto de Formación."""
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
fold = (.155+.08*np.sin((a+.25*z)/15)*ramp((a-400)/130))*sleeve
p[:,1] += fold*(p[:,1]-1425)
p[:,2] += fold*(p[:,2]+67)
p[:,1] -= 9*ramp((y-1740)/46)
chin = ramp((y-1554)/36)*ramp((1665-y)/48)*ramp((z+10)/63)
p[:,2] += 5*chin
p[:,1] -= 8*chin
p[:,0] *= 1-.075*chin

u = 85+np.sign(x)*np.interp(a,[0,185,305,620,676,940],[0,42,61,72,78,83])
u = np.where(y>1570,85+24*np.arctan2(a,z+9),u)
rim = 1525-31*ramp((z+38)/70)+.003*a*a
h = np.interp(y,[0,909,1300,1550,1775],[1,60,78,138,240])
h = np.where((y>1300)&(y<=1570),119+np.clip((p[:,1]-rim)*.41,-40,18),h)
h = np.where((a>205)&(y>1290),82,h)
h = np.where((y>1570)&(y<1618),140+(h-140)*ramp((z+9)/58),h)
uv = np.column_stack((u,h))
uv[y<108,1] = 5
uv[-200:,1] = np.where(y[-200:] < -6,2,5)
uv[:388] = (v["f2"][558:946,3:].astype(float)-[219,234])*2+[211,130]
inks = """181c22 e6e6db b7aa9e 93877e 1b1a22 17161e 121219 0b0b10
f5f2ef b7b5b4 838289 b6c5ba c5cec6 adbaad 959d92 303b37
d39a76 c88b69 b57756 925f45 24191b 392326 513032 714339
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
            # Sombra corta en la mandíbula, patillas y perilla más densas.
            line = np.interp(d,[0,3,7,13,22,29,33],[167,162,165,174,181,194,201])
            if d<33 and 152<j<line:
                density = min(1.,(line-j)/10)+grain*.17
                col = 21 if density>.95 else 19 if density>.65 else 18 if density>.36 else 17
            if d<10 and 174-.28*d<=j<=177-.24*d:
                col = 19 if grain<.35 else 18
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

# Flequillo barrido hacia la derecha del personaje.
for n in range(7):
    rows = []
    for k in range(9):
        t = k/8
        row = []
        for off in (-1,0,1):
            w = -58+9*n+(109-5*n)*t+off*(12-10*t*t)
            h = 1780+20*np.sin(t*np.pi)-44*t*t+3*n+off*4-5*np.sin(n*2)
            z0 = 106-.0069*w*w-46*(1-t)**3-3*n-15*t**7+5*(1-abs(off))
            row.append(vertex((w,h,z0),(182+9*n+off*4,243-8*k)))
        rows.append(row)
    strip(rows)
hood(parts)

# Ojales y cordones negros. Los extremos se apoyan sobre el pecho.
for side in (-1,1):
    ring = []
    for r in (4,7):
        ring.append([vertex((side*49+r*np.cos(t),1453+r*np.sin(t),119),9,3)
                     for t in np.arange(10)*np.pi/5])
    strip(ring,loop=True)
    cord = []
    for k,h in enumerate([1453,1425,1395,1365,1336]):
        if k==0:
            cord.append([vertex((side*49+off,1453,120+rise),7,3) for off,rise in [(-3,0),(0,3),(3,0)]])
            continue
        w = side*(49-3*k+3*np.sin(k+side))
        cord.append([tailor(w+off,h,rise+max(0,h-1370)*.88,7)
                     for off,rise in [(-3,9),(0,12),(3,9)]])
    strip(cord)

# Letras de SCORPIUM en la zona libre del atlas. La proyección sigue el tórax.
letters = [
    [62,99,96,62,3,99,62], [62,99,96,96,96,99,62],
    [62,99,99,99,99,99,62], [126,99,99,126,108,102,99],
    [126,99,99,126,96,96,96], [28]*7,
    [99,99,99,99,99,99,62], [99,119,127,107,99,99,99]]
for n,glyph in enumerate(letters):
    for j,bits in enumerate(glyph):
        for i in range(7):
            if bits & (64>>i):
                col = 179+9*n+i
                atlas[61-2*j:63-2*j,col] = 8
print_rows = []
for j in range(4):
    print_rows.append([tailor(90-15*i,1280+14*j,4,(178+6*i,45+7*j))
                       for i in range(13)])
strip(print_rows)
save("Mico",inks,atlas)
