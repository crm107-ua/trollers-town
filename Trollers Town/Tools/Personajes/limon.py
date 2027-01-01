"""Hornea la skin de Formación de El Limón. Solo necesita numpy y Anatomia.bytes.

Coordenadas en mm en la pose T. Las últimas 200 posiciones siguen siendo
las suelas de A19. No se leen fotografías ni se exportan pistas de movimiento.
"""

import numpy as np
from vestuario import body, geometry, jacket, ramp

# Las gafas opacas cubren ojos y cejas.
p, weights, tri, x, y, z = body(cut=946)
a = abs(x)
# La frente queda despejada. La línea del pelo baja en la nuca.
u = 84+np.sign(x)*np.interp(a, [0, 200, 690, 900], [0, 53, 78, 82])
u = np.where(y < 1320, 84+p[:, 0]*.26, u)
u = np.where((y > 1500) & (a < 165), 84+p[:, 0]*.265, u)
h = p[:, 1] - .69*np.clip(z+6, -104, 100)*ramp((y-1635)/95)
# La abertura delantera baja hasta el nudo, la nuca queda cubierta.
h += 29*ramp((z+38)/40)*ramp((y-1460)/42)*ramp((1580-y)/35)*ramp((80-a)/36)
h -= 21*ramp((a-32)/40)*ramp((z-10)/60)*ramp((y-1680)/70)
uv = np.column_stack((u, np.interp(h, [0, 960, 1510, 1810, 1900], [1, 75, 157, 229, 254])))
uv[y < 108, 1] = 5
uv[-200:, 1] = np.where(y[-200:] < -6, 2, 5)
parts = geometry(p, weights, tri, uv)
vertex, face, strip, tailor, panel, positions, faces, skin, save = parts
# Índices del atlas. Colores con variaciones pequeñas para evitar reflejos duros.
inks = """101523 313e55 1a273b 263c5a 375373 48698b 526e90 162739
edf0e9 c5d5df a0b2c6 4685a2 f1bf58 fde5ac 84432c b46740
cb9072 dfac8e b27960 39291f 201b1a 72412d 8a5032 9a5d38
713a21 84452a 945332 a76139 b77349 bc8353 ce8f57 46251c
0c0c14 211c25 34293b 534056 252537 546381 a6c9d6 5a3933
a05126 673212 3a271b c67430 292328 806e68 da5424 ffad4d
355682 29446b 3b5f8c 557aa5 203653 2c4363 142139 233653""".split()
atlas = np.full((256, 256), 3, np.uint8)
for j in range(256):
    for i in range(169):
        d = abs(i-84)
        if j < 8:
            col = 0 if j < 4 else 42
        elif j < 75:
            col = 52
        elif j > 161 and (d < 19 or j >= 180 and d <= 29):
            col = 19 if j >= 216-(d/10)**2 else 16
        elif d >= 78:
            col = 16
        elif d >= 76:
            col = 8
        else:
            col = 50 if d % 8 == 4 and d < 49 else 48
        atlas[j, i] = col

# Muestras sólidas para los detalles y franjas para las lentes y la barba.
for i in range(len(inks)):
    r, c = divmod(i, 8)
    atlas[r*9:r*9+9, 176+c*9:185+c*9] = i
for j in range(80, 161):
    for i in range(176, 256):
        wave = np.sin(i*2.35+.19*j)+np.sin(i*.64-.11*j)+.78*np.sin(i*9.3+j*4.3)
        atlas[j, i] = int(np.clip(26.5+(j-101)*.022+wave*.83, 24, 30))
for j in range(170, 253):
    for i in range(176, 256):
        t = j+.24*(i-214)
        atlas[j, i] = 37 if 226 < t < 230 else 36 if t >= 222 else 32 if t > 190 else 33


# Reservar franjas contiguas para los degradados de la corbata y los metales.
for j, bands in enumerate([[7, 49, 5, 11, 9], [42, 41, 40, 12, 0],
                           [41, 46, 44, 45]]):
    for k, band in enumerate(bands):
        atlas[65+j*3:68+j*3, 176+k*6:182+k*6] = band


# Franjas contiguas para que los cantos no interpolen tintas ajenas.
for k, shade in enumerate([49, 48, 50, 50, 48, 48, 49, 53]):
    atlas[75:79, 176+k*6:182+k*6] = shade


def tube(start, end, rings, sides=8):
    axis = np.subtract(end, start).astype(float)
    axis /= np.linalg.norm(axis)
    s = np.cross(axis, [0, 1, 0])
    s /= np.linalg.norm(s)
    t = np.cross(axis, s)
    dirs = [s*np.cos(a)+t*np.sin(a) for a in np.arange(sides)*2*np.pi/sides]
    rows = [[vertex(start+axis*d+r*q, ink) for q in dirs] for d, r, ink in rings]
    strip(rows, lambda i: dirs[i]+dirs[i-1], True)
    for i in range(1, sides-1):
        face(rows[0][0], rows[0][i], rows[0][i+1], -axis)
        face(rows[-1][0], rows[-1][i], rows[-1][i+1], axis)


def bar(a, b, radius, ink=32):
    tube(a, b, [(0, radius, ink), (np.linalg.norm(np.subtract(a, b)), radius, ink)], 6)

# Faldón con bajo vuelto. La cintura sigue el lumbar y el bajo la pelvis.
angles = np.linspace(-np.pi, np.pi, 21)
skirt = []
for h, w, r, center, lumbar in [(863, 191, 140, -23, 0), (859, 207, 155, -23, 0),
                                (881, 206, 154, -22, 0), (954, 195, 152, -19, 30),
                                (1010, 185, 146, -15, 126), (1075, 173, 132, -10, 230)]:
    row = []
    bind = [0, 1, lumbar] if lumbar <= 127 else [1, 0, 255-lumbar]
    for t in angles:
        dx, dz = np.sin(t), np.cos(t)
        k = (abs(dx)**2.55+abs(dz)**2.55)**(-1/2.55)
        lift = 23*max(0, dz)**32*ramp((960-h)/80)
        # Cada delantero acompaña al muslo en la subida de la rodilla.
        if h <= 881:
            amount = round(121*ramp(abs(dx)/.42)*(.3+.7*ramp((dz+.3)/.97)))
            bind = [0, 14 if dx < 0 else 18, amount]
        row.append(vertex((w*k*dx, h+lift, center+r*k*dz),
                          (84+52*k*dx, 79+(h-860)*.1), bind))
    skirt.append(row)
strip(skirt, lambda i: (np.sin(angles[i]), -.1, np.cos(angles[i])))

# Barba redondeada y patillas. La parte central sobresale de la barbilla.
rows = []
for j, (height, half, front, edge, lift) in enumerate([
        (1551, 21, 86, 51, 12), (1556, 41, 97, 40, 16),
        (1565, 58, 105, 28, 19), (1586, 66, 109, 13, 14),
        (1609, 70, 99, 5, 5), (1619, 73, 91, 4, 8),
        (1624, 74, 80, 3, 25), (1630, 76, 77, 2, 45)]):
    row = []
    for i, t in enumerate(np.linspace(-1, 1, 23)):
        f = abs(t)
        w = np.sin(i*1.6+j*.4)
        point = (half*t, height+lift*f**3+1.1*w,
                 front-(front-edge)*f**2.5+1.25*w)
        row.append(vertex(point, (180+3.2*i, 84+j*9)))
    rows.append(row)
# Cerrar la barba por debajo hasta el cuello y suavizar las patillas.
for j in range(len(rows)-1):
    for i in range(22):
        a, c = rows[j][i:i+2]
        d, e = rows[j+1][i:i+2]
        faces.extend([[a, c, e], [a, e, d]])
edge = [r[0] for r in rows[::-1]]+rows[0][1:]+[r[-1] for r in rows[1:]]
inside = [vertex((positions[k][0]*.78, max(1594, positions[k][1]), -8), (186, 88)) for k in edge]
for i in range(1, len(edge)):
    faces.extend([[edge[i], edge[i-1], inside[i]], [inside[i], edge[i-1], inside[i-1]]])
for s in [-1, 1]:
    # Bigote y ceja visibles por encima del marco.
    strip([[vertex((s*a, h+dy, d+dz), shade) for a, h, d in
            [(0, 1632, 98), (11, 1633, 99), (22, 1630, 96),
             (32, 1624, 94), (41, 1612, 87), (48, 1601, 76)]]
           for dy, dz, shade in [(-9, -5, 25), (-2, 4, 27), (5, 2, 28), (9, -10, 25)]])
    strip([[vertex((s*a, h+dy, d), 19) for a, h, d in
            [(9, 1713, 94), (27, 1717, 91), (45, 1715, 85), (57, 1709, 76)]]
           for dy in (0, 5)])
    # Gafas de sol de pasta con bisel y cristal ahumado.
    shape = [(-30, 12), (-27, 19), (-17, 23), (2, 25), (23, 24),
             (32, 20), (35, 14), (34, 3), (30, -12), (24, -23),
             (14, -27), (-5, -27), (-18, -23), (-26, -14), (-30, -2)]
    def lens(dx, dy, size, offset, ink):
        a = 40+dx*size
        return vertex((s*a, 1689+dy*size, 108-.0042*a*a+offset), ink)
    rim = [[lens(dx, dy, size, depth, ink) for dx, dy in shape]
           for size, depth, ink in [(1.08, -6, 32), (1.11, 0, 32), (1.04, 2, 34),
                                     (.91, 2, 32), (.875, -2, 32)]]
    strip(rim, loop=True)
    outer = [lens(dx, dy, .90, 0, (213+s*dx, 210+dy*1.28)) for dx, dy in shape]
    center = lens(0, 0, 1, 2, (213, 210))
    for k in range(len(shape)):
        face(outer[k-1], outer[k], center, [0, 0, 1])
    bar((s*72, 1704, 90), (s*83, 1701, -6), 4.3)
    bar((s*83, 1701, -6), (s*81, 1684, -29), 3)
    bar((s*70, 1707, 90), (s*75, 1707, 96), 1.3, 38)
    bar((0, 1703, 109), (s*12, 1699, 108), 2.6)
# Puro, anilla, hoja tostada, brasa y ceniza en la misma superficie.
tube((-13, 1616, 87), (-72, 1602, 191), [
    (0, 7, (178, 69)), (10, 10, (184, 69)), (29, 11, (190, 69)), (30, 11.6, (196, 69)),
    (34, 11.6, (196, 69)), (35, 11.6, (202, 69)), (42, 11.6, (202, 69)), (43, 11.6, (196, 69)),
    (46, 11.6, (196, 69)), (47, 11, (190, 69)), (48, 11, (178, 72)), (96, 10.8, (178, 72)), (99, 11, (184, 72)),
    (101, 11, (190, 72)), (108, 11.5, (196, 72)), (111, 9.5, (196, 72)), (111.5, 7, (190, 72))], 8)

jacket(parts)
# Corbata con motivo de rombos y nudo aflojado.
panel([(1210, -4, 4), (1250, -17, 17), (1290, -22, 22), (1330, -21, 21),
       (1370, -19, 19), (1410, -17, 17), (1430, -15, 15), (1474, -13, 13)],
      16, [(178, 66), (184, 66), (190, 66), (184, 66), (178, 66)])
panel([(1460, -13, 13), (1471, -15, 15), (1497, -23, 23), (1516, -18, 18)], 26, [(178, 66), (196, 66), (190, 66), (178, 66)])
for h in range(1260, 1458, 26):
    diamond = [tailor(x, h+dy, 25, 9) for x, dy in [(0, -6), (6, 0), (0, 6), (-6, 0)]]
    faces.extend([[diamond[0], diamond[1], diamond[2]], [diamond[0], diamond[2], diamond[3]]])
for h in (1125, 1040):
    panel([(h-8, -4, 4), (h, -9, 9), (h+8, -4, 4)], 6, [0, 2, 0])
panel([(1340, 109, 159), (1351, 109, 159)], 12, [54, 51, 54])
panel([(1351, 114, 151), (1363, 135, 137)], 12, [9, 8, 9])
panel([(1400, 92, 95), (1410, 84, 103), (1420, 92, 95)], 23, [12, 13, 12])

save("Limon", inks, atlas)
