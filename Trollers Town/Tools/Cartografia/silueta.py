"""Genera la silueta lejana de Ibi con las cubiertas del mapa jugable.

Desde el proyecto Unity usa python3 Tools/Cartografia/silueta.py
o pasa --mapa y --salida para usar archivos alternativos.
La salida contiene índices locales y vértices en decímetros agrupados por
sectores de 360 m. No incluye datos identificativos de las parcelas.
"""
from pathlib import Path
import struct
import argparse
import collections
import math

root=Path(__file__).resolve().parents[2]
parser=argparse.ArgumentParser()
parser.add_argument('--mapa',type=Path,default=root/'Assets/Trollers/Editor/IbiCartografia.bytes')
parser.add_argument('--salida',type=Path,default=root/'Tools/Generado/Resources/Silueta.bytes')
args=parser.parse_args()
tiles=collections.defaultdict(list)

with args.mapa.open('rb') as f:
    def integer():return struct.unpack('<i',f.read(4))[0]
    for _ in range(integer()):
        f.seek(1,1)
        f.seek(integer()*12,1)
        f.seek(integer()*4,1)
    for k in range(integer()):
        typ,h,n,e=struct.unpack('<ifii',f.read(16))
        f.seek(e*4,1)
        points=list(struct.iter_unpack('<fff',f.read(12*integer())))
        ids=[a[0] for a in struct.iter_unpack('<i',f.read(4*integer()))]
        x,_,z=points[0]
        if not ids:continue
        tile=tiles[math.floor(x/360),math.floor(z/360)]
        tile.append((typ,points,ids,n,h,k))
args.salida.parent.mkdir(exist_ok=True,parents=True)
with args.salida.open('wb') as out:
    out.write(struct.pack('<i',len(tiles)))
    for tile in tiles.values():
        out.write(struct.pack('<i',len(tile)))
        for typ,p,tri,n,h,k in tile:
            shade=(k*53)%213
            out.write(struct.pack('<HHHBB',len(p),len(tri),n,shade,typ))
            for x,y,z in p:
                out.write(struct.pack('<iii',round(x*10),round((y+h)*10),round(z*10)))
            for i in range(0,len(tri),3):
                a,b,c=tri[i:i+3]
                ax,_,az=p[a];bx,_,bz=p[b];cx,_,cz=p[c]
                if (bx-ax)*(cz-az)>(bz-az)*(cx-ax):b,c=c,b
                out.write(struct.pack('<HHH',a,b,c))
print(sum(map(len,tiles.values())), 'cubiertas en',len(tiles),'sectores')
