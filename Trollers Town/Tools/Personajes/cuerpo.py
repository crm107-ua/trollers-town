"""Convierte Universal Animation Library Standard (Quaternius, CC0) al formato de Figure."""
import argparse
import hashlib
import json
from pathlib import Path
import struct
import zipfile

import numpy as np
from scipy.interpolate import PchipInterpolator
from scipy.spatial import cKDTree
from scipy.spatial.transform import Rotation, Slerp


class Glb:
    def __init__(self, data):
        length = struct.unpack_from('<I', data, 12)[0]
        self.doc = json.loads(data[20:20+length])
        self.buffer = memoryview(data)[28+length:]
        skin = self.doc['skins'][0]
        self.joints = skin['joints']
        self.rest = np.linalg.inv(self.read(skin['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1))
        self.parents = {child: i for i, j in enumerate(self.joints)
                        for child in self.doc['nodes'][j].get('children', [])}

    def read(self, i):
        a = self.doc['accessors'][i]
        b = self.doc['bufferViews'][a['bufferView']]
        fmt = {5126: '<f4', 5125: '<u4', 5123: '<u2', 5121: 'u1'}[a['componentType']]
        n = {'SCALAR': 1, 'VEC3': 3, 'VEC2': 2, 'VEC4': 4, 'MAT4': 16}[a['type']]
        offset = b.get('byteOffset', 0)+a.get('byteOffset', 0)
        return np.frombuffer(self.buffer, fmt, a['count']*n, offset).reshape(-1, n)

    def motion(self, name):
        anim = next(a for a in self.doc['animations'] if a['name'] == name)
        samplers = anim['samplers']
        channels = {(c['target']['node'], c['target']['path']): self.read(samplers[c['sampler']]['output'])
                    for c in anim['channels']}
        q = np.stack([channels[j, 'rotation'] for j in self.joints], 1)
        p = np.stack([channels[j, 'translation'] for j in self.joints], 1)
        r = Rotation.from_quat(q.reshape(-1, 4)).as_matrix().reshape(q.shape[:-1]+(3, 3))
        for i, j in enumerate(self.joints[1:], 1):
            k = self.parents[j]
            p[:, i] = p[:, k]+(r[:, k] @ p[:, i, :, None]).squeeze(-1)
            r[:, i] = r[:, k] @ r[:, i]
        return p, r @ self.rest[:, :3, :3].transpose(0, 2, 1)


# Pistas de la biblioteca en orden topológico. Los dos pivotes de dedos
# se añaden al final de la jerarquía sin duplicar claves de animación.
BONES = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 26, 27, 28, 29, *range(45, 53)]
MIRROR = np.array([-1, 1, 1])
CLIPS = ['Idle_Loop', 'Walk_Loop', 'Jog_Fwd_Loop', 'Sprint_Loop', 'Jump_Loop', 'Sitting_Idle_Loop']


SHOE_SECTIONS = [(-68, 23, 80), (-52, 45, 114), (-19, 53, 121), (16, 54, 117),
                 (54, 51, 96), (104, 55, 74), (140, 62, 64), (171, 63, 53),
                 (205, 55, 46), (227, 33, 38)]


def shoes(points, weights, faces, rest):
    # Secciones desde el talón hasta la puntera, en milímetros. Mantener el
    # pliegue de la suela en la articulación de los metatarsos.
    for sign, ankle in [(1, 47), (-1, 51)]:
        base = len(points)
        x, y, z = rest[ankle]
        xyz, w = [], []
        for j, (depth, width, top) in enumerate(SHOE_SECTIONS):
            for i, (sx, sy) in enumerate([(-.84, 0), (.84, 0), (1, .14), (1, .42),
                                           (.8, .8), (.47, 1), (-.47, 1), (-.8, .8),
                                           (-1, .42), (-1, .14)]):
                height = -.018 + sy*(top*.001+.018) + max(0, depth-170)*.00026
                xyz.append([x+(.07*depth*sign+sx*width)*.001, height, z+depth*.001])
                toe = np.clip((z+depth*.001-rest[ankle+1, 2]+.045)/.09, 0, 1)
                row = np.zeros(len(rest))
                row[ankle:ankle+2] = 1-toe, toe
                w.append(row)
                a, b = base+10*j+i, base+10*j+(i+1)%10
                if j:
                    faces.extend([(a-10, b-10, a), (b-10, b, a)])
        for i in range(1, 9):
            faces.extend([(base, base+i+1, base+i), (base+90, base+90+i, base+91+i)])
        points = np.vstack([points, xyz])
        weights = np.vstack([weights, w])
    return points, weights


def silhouette(points, rest):
    # Trabajar en la pose T antes de calcular normales y matrices inversas.
    # La misma transformación en vértices y pivotes conserva la alineación.
    broad = rest[8, 0] > .18
    shoulder, elbow, wrist = rest[[8, 9, 10], 0]

    def smooth(t):
        t = np.clip(t, 0, 1)
        return t*t*(3-2*t)

    def form(coords):
        x, y, z = coords.T
        u = abs(x)
        height = y/rest[8, 1]
        arm = smooth((u-.065)/(shoulder+.025-.065))*smooth((height-.86)/.085)
        waist = np.exp(-((height-.803)/.093)**2)
        chest = np.exp(-((height-.94)/.074)**2)
        hip = np.exp(-((height-.59)/.124)**2)
        # Ensanchar suavemente el flanco, atenuar la forma en V y la
        # proyección anterior del tórax. Mantener sin cambios cara y pies.
        width = (.072 if broad else .113)*waist - (.059 if broad else .022)*chest
        width -= (.015 if broad else .058)*hip
        depth = .078*waist - (.046 if broad else .095)*chest - .035*hip
        torso = (1-arm)*(1-smooth((height-1.015)/.054))
        dx = x*width*torso
        dz = (z+.026)*depth*torso
        # Suavizar el perfil dorsal y la transición entre cintura y pelvis.
        back = smooth((-z-.04)/.09)*(1-arm)
        dz += back*(.018*chest+.009*hip)
        # Mantener el eje de la tibia y reducir el abultamiento lateral
        # de la pantorrilla sin estrechar rodilla ni tobillo.
        calf = np.exp(-((y-.373)/.098)**2)*smooth((y-.16)/.10)
        dx -= (x-np.sign(x)*rest[46, 0])*.073*calf
        dz -= (z-rest[46, 2])*.052*calf
        # Desplazar el conjunto del brazo con su clavícula. Graduar el
        # relieve de deltoides, bíceps y antebrazo hasta la muñeca.
        dx += np.sign(x)*arm*(-.019 if broad else .006)
        drop = arm*(.021 if broad else .012)
        bulk = arm*smooth((wrist-u)/.103)
        bulk *= (.112 if broad else .041)+.052*np.exp(-((u-elbow-.036)/.086)**2)
        dy = -drop-(y-rest[8, 1])*bulk
        dz -= (z-rest[8, 2])*bulk
        return coords+np.column_stack((dx, dy, dz))

    return form(points), form(rest)


def relaxed(r, rest):
    # Orientar los segmentos de referencia una vez y aplicar la corrección
    # a toda la pista para conservar su movimiento de respiración.
    def aim(k, vector):
        source = r[0, k] @ (rest[k+1]-rest[k] if k not in (10, 29) else rest[k]-rest[k-1])
        target = np.asarray(vector, dtype=float)
        offset, _ = Rotation.align_vectors(target/np.linalg.norm(target), source/np.linalg.norm(source))
        r[:, k] = offset.as_matrix() @ r[:, k]

    turn = Rotation.from_euler('y', 9, degrees=True).as_matrix()
    r[:, 1:6] = turn @ r[:, 1:6]
    r[:, 4:6] = Rotation.from_euler('x', -4, degrees=True).as_matrix() @ r[:, 4:6]
    for k, side in [(7, 1), (26, -1)]:
        r[:, k:k+4] = turn @ r[:, k:k+4]
        spread = .210 if rest[8, 0] > .18 else .337
        aim(k+1, [side*spread, -1, -.09 if side > 0 else -.025])
        aim(k+2, [side*(.087 if side > 0 else .241), -1, .21])
        aim(k+3, [side*(.162 if side > 0 else .277), -1, .21])
    for k, side in [(45, 1), (49, -1)]:
        aim(k, [side*.002, -1, .032-.042*side])
        aim(k+1, [side*.025, -1, -.097-.038*side])
        yaw = 32 if side == -1 else 0
        r[:, k+2:k+4] = Rotation.from_euler('y', yaw, degrees=True).as_matrix() @ r[:, k+2:k+4]


def character(path, library):
    # Ambos FBX proceden de Universal Base Characters Standard. En el FBX
    # la altura va en Z. La biblioteca glTF utiliza Y como eje vertical.
    import ufbx

    def axis(p):
        return np.asarray(p)[..., [0, 2, 1]]*[1, 1, -1]

    scene = ufbx.load_file(str(path))
    nodes = {n.name: n for n in scene.nodes}
    names = ['root', 'pelvis', 'spine_01', 'spine_02', 'spine_03', 'neck_01', 'Head']
    for side in ['l', 'r']:
        names.extend(f'{bone}_{side}' for bone in ('clavicle', 'upperarm', 'lowerarm', 'hand'))
        names.extend(f'{finger}_0{i}_{side}' for finger in ('index', 'middle', 'pinky', 'ring', 'thumb')
                     for i in range(1, 4))
    names.extend(f'{bone}_{side}' for side in ['l', 'r'] for bone in ('thigh', 'calf', 'foot', 'ball'))
    rest = np.stack([axis(nodes[name].node_to_world.c3) for name in names])
    parents = [-1]+[BONES.index(names.index(nodes[names[i]].parent.name)) for i in BONES[1:]]
    points, weights, faces, parts = [], [], [], []
    meshes = list(scene.meshes)
    for part, model in enumerate(meshes):
        xyz = axis(list(model.vertices))
        start = sum(map(len, points))
        skin = model.skin_deformers[0]
        clusters = list(skin.clusters)
        lookup = []
        for cluster in clusters:
            node = cluster.bone_node
            # Los extremos auxiliares heredan la última falange.
            lookup.append(names.index(node.name if node.name in names else node.parent.name))
        group = np.zeros((len(xyz), len(names)))
        values = list(skin.weights)
        for i, vertex in enumerate(skin.vertices):
            for entry in values[vertex.weight_begin:vertex.weight_begin+vertex.num_weights]:
                group[i, lookup[entry.cluster_index]] += entry.weight
        group /= group.sum(1, keepdims=True)
        indices = list(model.vertex_indices)
        for face in model.faces:
            a = face.index_begin
            for b in range(a+1, a+face.num_indices-1):
                faces.append((indices[a]+start, indices[b]+start, indices[b+1]+start))
        parts.extend([part]*len(xyz))
        points.append(xyz)
        weights.append(group)
    p, w = np.vstack(points), np.vstack(weights)
    p, rest = silhouette(p, rest)
    p, w = shoes(p, w, faces, rest)
    parts.extend([2]*(len(p)-len(parts)))
    tri = np.asarray(faces)
    # Hornear una postura relajada de cada mano. Las longitudes de los
    # dedos son las del modelo de destino. La muñeca sigue animada.
    _, rotation = library.motion('Idle_Loop')
    _, open_hand = library.motion('Sitting_Idle_Loop')
    original = p.copy()
    for wrist in (10, 29):
        rot = {wrist: np.eye(3)}
        origin = {wrist: rest[wrist]}
        for k in range(wrist+1, wrist+16):
            parent = names.index(nodes[names[k]].parent.name)
            # Interpolar por falange para no invertir los dedos al abrir el puño.
            a = Rotation.from_matrix(rotation[0, parent].T @ rotation[0, k])
            b = Rotation.from_matrix(open_hand[0, parent].T @ open_hand[0, k])
            rot[k] = rot[parent] @ (a*(a.inv()*b)**.80).as_matrix()
            origin[k] = origin[parent]+rot[parent] @ (rest[k]-rest[parent])
            rows = w[:, k] > 0
            moved = (original[rows]-rest[k]) @ rot[k].T+origin[k]
            p[rows] += (moved-original[rows])*w[rows, k, None]
            w[:, wrist] += w[:, k]
    # La mandíbula debe seguir al cráneo cuando la mirada cambia de altura.
    # Graduar la influencia solo por delante del cuello, conservando la nuca.
    def ramp(v):
        t = np.clip(v, 0, 1)
        return t*t*(3-2*t)

    chin = ramp((p[:, 2]-.01)/.046)*ramp((p[:, 1]-rest[6, 1]+.045)/.039)
    transfer = w[:, 5]*chin
    w[:, 5] -= transfer
    w[:, 6] += transfer

    # Una bisagra por mano en la línea de los nudillos. El pulgar se
    # queda en la palma. Usar los pesos de las doce falanges restantes.
    group = np.column_stack((w[:, BONES], np.zeros((len(p), 2))))
    pivots = []
    for side, wrist in enumerate((10, 29)):
        finger = w[:, wrist+1:wrist+13].sum(1)
        group[:, BONES.index(wrist)] -= finger
        group[:, len(BONES)+side] = finger
        pivots.append(rest[wrist+1:wrist+13:3].mean(0))
    group = np.maximum(0, group)
    bones = np.argsort(-group, axis=1, kind='stable')[:, :2]
    pair = np.take_along_axis(group, bones, axis=1)
    ratio = np.minimum(127, np.rint(255*pair[:, 1]/pair.sum(1)))
    normal = np.zeros_like(p)
    a, b, c = p[tri].transpose(1, 0, 2)
    for ids in tri.T:
        np.add.at(normal, ids, np.cross(b-a, c-a))
    normal /= np.maximum(1e-10, np.linalg.norm(normal, axis=1, keepdims=True))
    # Proyección de una equipación de entrenamiento sin modificar la silueta.
    # Situar las bandas respecto a los hombros y los guantes en la muñeca.
    x, y, z = original.T
    u = abs(x)*.706/rest[10, 0]
    v = np.interp(y, [0, .13, rest[1, 1], rest[8, 1], rest[6, 1], y.max()],
                  [0, .13, .95, 1.455, 1.60, 1.81])
    v = v-.59*np.clip(z+.018, -.14, .12)*np.clip((v-1.6)*11, 0, 1)
    u[np.array(parts) == 0] = 1
    eyes = np.array(parts) == 1
    u[eyes] = .86+(abs(x[eyes])-np.mean(abs(x[eyes])))*3
    v[eyes] = 1.77+(y[eyes]-y[eyes].mean())*3
    if not np.isfinite([p, normal]).all() or not np.isfinite(ratio).all():
        raise ValueError('Geometría o pesos no válidos')
    packed = np.column_stack((p*MIRROR*10000, normal*MIRROR*127, bones, ratio, u*255, v*132))
    return rest, parents, np.array(pivots), np.rint(packed).astype(int), tri[:, ::-1]


def hand_gap(vertices, rest, fk, rotation):
    # Comprobar la piel reducida a dos influencias, igual que en FigureRig.
    # Medida entre vértices, no una prueba exhaustiva de intersección.
    def skin(mask):
        v = vertices[mask]
        result = np.zeros((len(fk), len(v), 3))
        for col, weight in [(6, 1-v[:, 8]/255), (7, v[:, 8]/255)]:
            k = v[:, col]
            delta = v[:, :3]/10000-rest[k]
            result += weight[:, None]*(fk[:, k]+np.einsum('fnij,nj->fni', rotation[:, k], delta))
        return result

    hands = skin(np.isin(vertices[:, 6], [9, 13, 22, 23]))
    body = skin(np.isin(vertices[:, 6], [0, 1, 2, 3, 14, 15, 18, 19]))
    return min(cKDTree(b).query(h)[0].min() for h, b in zip(hands, body))


# Curvas de apoyo en la fase de la pista, con el pie izquierdo delante.
# Longitud del ciclo (Figure.CycleLength), posición Z al plantar en plano,
# fase, inclinación de pie y puntera en grados, luz bajo la suela y Z
# del tobillo en vuelo en mm. En apoyo se calcula Z a partir del contacto.
STEPS = {
    'Walk_Loop': (1.43, 235, [
        (0, -17, -17, 0, None), (.05, -9, -9, 0, None), (.125, 0, 0, 0, None),
        (.225, 0, 0, 0, None), (.35, 10, 0, 0, None), (.45, 24, 1, 0, None),
        (.525, 36, 7, 0, None), (.575, 46, 22, 0, None),
        (.65, 60, 53, 42, -435), (.725, 59, 59, 91, -289),
        (.8, 34, 34, 66, -53), (.875, 3, 3, 40, 156),
        (.95, -14, -14, 33, 263)]),
    'Jog_Fwd_Loop': (3.31, 338, [
        (0, -10, -10, 0, None), (1/14, 0, 0, 0, None),
        (1/7, 5, 0, 0, None), (3/14, 22, 3, 0, None),
        (2/7, 46, 22, 22, -464), (.36, 65, 57, 91, -588),
        (.46, 77, 77, 228, -657), (.54, 74, 74, 196, -561),
        (.64, 59, 59, 131, -195), (.75, 24, 24, 112, 167),
        (.86, -9, -9, 125, 394), (.93, -15, -15, 109, 416)]),
    'Sprint_Loop': (5.57, 545, [
        (0, -9, -9, 84, 437), (.05, 4, 0, 0, None),
        (.1, 9, 0, 0, None), (.15, 21, 2, 0, None),
        (.2, 39, 12, 0, None), (.25, 55, 33, 53, -589),
        (.35, 81, 81, 277, -697), (.45, 92, 92, 366, -609),
        (.55, 91, 91, 354, -386), (.65, 70, 70, 183, -64),
        (.75, 22, 22, 96, 268), (.85, -12, -12, 166, 448),
        (.95, -16, -16, 148, 492)])
}


def roll_step(name, rest, vertices, hips, r):
    # Resolver la cadena de la pierna antes de cuantizar las pistas.
    distance, plant, keys = STEPS[name]
    n = len(hips)-1
    phase = np.arange(n)/n
    t, pitch, tip, clearance, swing = np.array(keys, dtype=float).T
    # Conservar el ritmo vertical evitando comprimir la rodilla del trote.
    if name == 'Walk_Loop':
        hips[:, 1] += .009
    elif name == 'Jog_Fwd_Loop':
        hips[:, 1] += .33*(rest[0, 1]-.054-hips[:, 1])

    def curve(x, y):
        return PchipInterpolator(np.r_[x-1, x, x+1], np.tile(y, 3))(phase)

    def norm(v):
        return np.linalg.norm(v, axis=-1, keepdims=True)

    def unit(v):
        return v/norm(v)

    def align(source, target):
        a, b = unit(source), unit(target)
        return Rotation.from_quat(np.c_[np.cross(a, b), 1+(a*b).sum(1)]).as_matrix()

    # Dos apoyos espaciados medio ciclo. El balanceo de la pelvis y el
    # plano de flexión de cada rodilla proceden de la captura original.
    contact = np.isnan(swing)
    start, end = np.rint(t[contact][[0, -1]]*n).astype(int)
    support = np.arange(start, end+1)
    flat = support[np.argmin(abs(curve(t, pitch)[support]))]
    lift = curve(t, clearance)*.001
    width = np.full(n, .085) if name == 'Walk_Loop' else .063+.024*lift/lift.max()
    foot, toe = [Rotation.from_euler('x', curve(t, a)[:, None], degrees=True).as_matrix()
                 for a in (pitch, tip)]
    shoes = vertices[-2*len(SHOE_SECTIONS)*10:].reshape(2, -1, vertices.shape[1])
    for side, leg in enumerate((14, 18)):
        ankle = leg+2
        # Usar la suela real ya cuantizada y sus dos pesos. Al rodar cambia
        # el vértice de contacto, desde el talón hasta la punta.
        shoe = shoes[side]
        delta = shoe[:, :3]/10000-rest[ankle]
        pivot = rest[ankle+1]-rest[ankle]
        w = np.where(shoe[:, 6] == ankle, shoe[:, 8]/255, 1-shoe[:, 8]/255)
        sole = (foot @ delta.T + (toe-foot) @ ((delta-pivot)*w[:, None]).T).transpose(0, 2, 1)
        # Integrar el desplazamiento del punto más bajo entre dos claves.
        z = plant*.001-distance*phase
        lowest = np.argmin(sole[1:, :, 1]+sole[:-1, :, 1], axis=1)
        drift = np.cumsum(np.r_[0, np.diff(sole[:, :, 2], axis=0)[np.arange(n-1), lowest]])
        z -= drift-drift[flat]
        x = np.r_[phase[support], t[~contact]]
        y = np.r_[z[support], swing[~contact]*.001]
        order = np.argsort(x)
        target = np.column_stack((width if side else -width, lift-sole[:, :, 1].min(1),
                                  curve(x[order], y[order])))
        shift = side*n//2
        r[:-1, ankle] = np.roll(foot, shift, axis=0)
        r[:-1, ankle+1] = np.roll(toe, shift, axis=0)
        target = np.roll(target, shift, axis=0)
        thigh, shin = np.diff(rest[leg:leg+3], axis=0)
        a, b = norm(thigh), norm(shin)
        origin = hips[:-1]*MIRROR+r[:-1, 0] @ (rest[leg]-rest[0])
        reach = target-origin
        if norm(reach)[(support+shift) % n].max() > a+b-.002:
            raise ValueError(f'{name}: apoyo fuera del alcance de la pierna {leg}')
        axis = unit(reach)
        d = np.minimum(norm(reach), a+b-.003)
        x = (a*a-b*b+d*d)/(2*d)
        upper, lower = r[:-1, leg] @ thigh, r[:-1, leg+1] @ shin
        bend = upper-lower+[0, 0, .4]
        pole = unit(bend-axis*(axis*bend).sum(1, keepdims=True))
        knee = axis*x+pole*np.sqrt(np.maximum(0, a*a-x*x))
        r[:-1, leg] = align(upper, knee) @ r[:-1, leg]
        r[:-1, leg+1] = align(lower, axis*d-knee) @ r[:-1, leg+1]
    r[-1, 14:] = r[0, 14:]


def export(library, path, out):
    library_rest, parents, pivots, vertices, faces = character(path, library)
    rest = library_rest[BONES]
    print(path, len(vertices), 'vertices,', len(faces), 'triangulos')
    if len(vertices) > 8000 or len(faces) > 15500:
        raise ValueError('Malla fuera del presupuesto')
    out.write(struct.pack('<HH', len(vertices), len(faces)))
    for parent, joint in zip(parents, rest*MIRROR):
        out.write(struct.pack('<b3f', parent, *joint))
    palms = [9, 13]
    for parent, joint in zip(palms, pivots*MIRROR):
        out.write(struct.pack('<b3f', parent, *joint))
    for v in vertices:
        out.write(struct.pack('<3h3b5B', *v))
    out.write(faces.astype('<u2').tobytes())
    for name in CLIPS:
        p, r = library.motion(name)
        if name == 'Jog_Fwd_Loop':
            # El trote de la biblioteca es casi un esprint. Acortar la zancada
            # mezclando en fase con la marcha antes de medir las suelas.
            walk, wr = library.motion('Walk_Loop')
            t = np.linspace(0, len(walk)-1, len(p))
            for k in BONES:
                first = Slerp(np.arange(len(walk)), Rotation.from_matrix(wr[:, k]))(t)
                last = Rotation.from_matrix(r[:, k])
                r[:, k] = (first*(first.inv()*last)**.66).as_matrix()
            for k in range(3):
                p[:, 1, k] = .66*p[:, 1, k]+.34*np.interp(t, np.arange(len(walk)), walk[:, 1, k])
        if name == 'Idle_Loop':
            relaxed(r, library_rest)
        if name == 'Walk_Loop':
            for k, side in [(9, 1), (28, -1)]:
                swing = 6 if library_rest[8, 0] < .18 else 1.4
                r[:, k:k+2] = Rotation.from_euler('z', side*swing, degrees=True).as_matrix() @ r[:, k:k+2]
        if name in ('Jog_Fwd_Loop', 'Sprint_Loop'):
            for k, side in [(8, 1), (27, -1)]:
                # Acercar el braceo al costado conservando el ángulo del codo.
                r[:, k:k+3] = Rotation.from_euler('z', -side*5, degrees=True).as_matrix() @ r[:, k:k+3]
        if name in CLIPS[:4]:
            angle = -11 if name in CLIPS[:2] else -14
            r[:, 6] = Rotation.from_euler('x', angle, degrees=True).as_matrix() @ r[:, 6]
        r = r[:, BONES]*MIRROR[None, None, :, None]*MIRROR
        hips = p[:, 1]+rest[0]-library.rest[1, :3, 3]
        if name in ('Jog_Fwd_Loop', 'Sprint_Loop'):
            # La interpolación angular entre dos apoyos separados hasta 28 cm
            # hunde la suela. Resolver también el punto medio en la exportación.
            times = np.arange(len(hips))
            samples = np.arange(2*len(hips)-1)*.5
            hips = PchipInterpolator(times, hips)(samples)
            r = np.stack([Slerp(times, Rotation.from_matrix(track))(samples).as_matrix()
                          for track in r.transpose(1, 0, 2, 3)], axis=1)
        if name in STEPS:
            roll_step(name, rest*MIRROR, vertices, hips, r)
        local = r.copy()
        local[:, 1:] = r[:, parents[1:]].transpose(0, 1, 3, 2) @ r[:, 1:]
        q = Rotation.from_matrix(local.reshape(-1, 3, 3)).as_quat().reshape(len(hips), -1, 4)
        # Medir la planta deformada para corregir la referencia de suelo
        # de cada acción sin cambiar las rotaciones ni aplanar el vuelo.
        fk = np.zeros((len(hips), len(rest), 3))
        fk[:, 0] = hips*MIRROR
        for i, parent in enumerate(parents[1:], 1):
            fk[:, i] = fk[:, parent]+r[:, parent] @ ((rest[i]-rest[parent])*MIRROR)
        if name in CLIPS[:4]:
            # Comprobar la pose estable de cada ciclo con los dedos curvados.
            curl = [0, 0, 14, 23][CLIPS.index(name)]
            joint = fk[:, palms]+(r[:, palms] @ ((pivots-rest[palms])*MIRROR)[..., None]).squeeze(-1)
            fingers = r[:, palms] @ Rotation.from_euler('z', [[curl], [-curl]], degrees=True).as_matrix()
            gap = hand_gap(vertices, np.vstack((rest, pivots))*MIRROR,
                           np.concatenate((fk, joint), axis=1), np.concatenate((r, fingers), axis=1))
            if gap < .005:
                raise ValueError(f'{name}: revisar la separación de las manos ({gap*1000:.1f} mm)')
        feet = vertices[vertices[:, 1] < 1450]
        soles = np.zeros((len(hips), len(feet)))
        for slot, weight in [(6, 1-feet[:, 8]/255), (7, feet[:, 8]/255)]:
            bone = feet[:, slot]
            delta = feet[:, :3]/10000-rest[bone]*MIRROR
            soles += weight*(fk[:, bone, 1]+(r[:, bone, 1]*delta).sum(2))
        floor = soles.min(1)
        if name in ('Idle_Loop', 'Sitting_Idle_Loop'):
            hips[:, 1] -= floor
        elif name == 'Jump_Loop':
            hips[:, 1] += .235
        elif abs(floor.min()) > .001 or (name == 'Walk_Loop' and floor.max() > .001):
            raise ValueError(f'{name}: revisar cota de apoyo')
        print(name, round(floor.min(), 3), round(floor.max(), 3))
        # Última clave repetida. Interpolar de la penúltima a la primera.
        out.write(struct.pack('<H', len(hips)-1))
        for position, frame in zip(hips[:-1]*MIRROR, q):
            out.write(np.rint(position*10000).astype('<i2').tobytes())
            out.write(np.rint(frame*32767).astype('<i2').tobytes())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('archive', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('male', type=Path)
    parser.add_argument('female', type=Path)
    args = parser.parse_args()
    if hashlib.sha256(args.archive.read_bytes()).hexdigest() != '18ff1a7215f4852b320203e8aaf02a1578b5c8eef9027fbaedfcedc7b85a3ac2':
        raise ValueError('Se espera Universal Animation Library Standard CC0')
    with zipfile.ZipFile(args.archive) as z:
        library = Glb(z.read(next(x for x in z.namelist() if x.endswith('.glb'))))
    if hashlib.sha256(args.male.read_bytes()).hexdigest() != '79344418d754a59730b79d1874752e9592143db34abe8adf138fa9a92a4768e9':
        raise ValueError('Se espera Superhero_Male_FullBody.fbx')
    if hashlib.sha256(args.female.read_bytes()).hexdigest() != '0727e7b236eeea4115531e07aeb2bb7690c1a58155f743bbf54282944fb97ea9':
        raise ValueError('Se espera Superhero_Female_FullBody.fbx')
    with args.output.open('wb') as out:
        out.write(b'UAL3')
        export(library, args.male, out)
        export(library, args.female, out)


if __name__ == '__main__':
    main()
