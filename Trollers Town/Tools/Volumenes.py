"""Genera volúmenes de cubierta medidos por partes de Catastro en Ibi.
Entrada: parts.json y footprints.json de buildings/convert.py, IbiCartografia.bytes.
No contiene referencias de parcela ni datos de titulares.
"""
from pathlib import Path
import math, json, struct, random, sys
import numpy as np
from shapely import Polygon, Point, STRtree, orient_polygons
import mapbox_earcut as ear
R=Path(sys.argv[1])
F=Path(sys.argv[2])
fp=json.loads((F/'footprints.json').read_text())
parts=json.loads((F/'parts.json').read_text())
stream=(R/'Editor/IbiCartografia.bytes').open('rb')
def i():return struct.unpack('<i',stream.read(4))[0]
def skip(n):stream.seek(n,1)
for _ in range(i()):
    skip(1);skip(i()*12);skip(i()*4)
blocks=[];roofs=[]
for _ in range(i()):
    ty,h,n,e=struct.unpack('<ifii',stream.read(16))
    skip(e*4)
    vs=np.frombuffer(stream.read(i()*12),'<f4').reshape(-1,3)
    skip(i()*4)
    if ty==5:continue
    g=Polygon(vs[:n,[0,2]])
    if not g.is_valid:g=g.buffer(0)
    if g.is_empty:continue
    blocks.append(g);roofs.append((ty,float(vs[0,1])+h))
ft=STRtree(blocks)
ft2=STRtree([Polygon(b['p'],b.get('holes',[])) for b in fp])
out=[];windows=0
for k,b in enumerate(parts):
    if b['f']<2: continue
    part=Polygon(b['p'],b.get('holes',[]))
    if not part.is_valid:part=part.buffer(0)
    if part.is_empty or part.area<8: continue
    pt=part.representative_point()
    j=ft.nearest(pt)
    if not blocks[j].covers(pt): continue
    if math.hypot(pt.x-110,pt.y+203)<33:continue
    base=fp[ft2.nearest(pt)]
    extra=b['f']-base['f']
    if extra<=0 or extra>10: continue
    p=part.intersection(blocks[j]).buffer(-.07,join_style='mitre').simplify(.24)
    shapes=p.geoms if p.geom_type=='MultiPolygon' else [p]
    for g in shapes:
        if g.is_empty or g.geom_type!='Polygon' or g.area<7: continue
        g=orient_polygons(g)
        lines=[list(r.coords)[:-1] for r in [g.exterior,*g.interiors]]
        points=np.asarray(sum(lines,[]),dtype='<f4')
        tri=ear.triangulate_float32(points,np.cumsum(list(map(len,lines)),dtype=np.uint32))
        if not len(tri):continue
        ty,y=roofs[j]
        edges=[]
        for line in lines:
            for a,c in zip(line,line[1:]+line[:1]):
                d=math.dist(a,c)
                # Frontage faces the street or a courtyard, never an adjacent volume.
                n=0
                if d>=2.6 and d<49 and ty!=1:
                    q=Point((a[0]+c[0])*.5+(c[1]-a[1])/d*1.6,(a[1]+c[1])*.5-(c[0]-a[0])/d*1.6)
                    if len(ft.query(q,predicate='intersects'))==0:n=max(1,int(d/3.25))
                edges.append((a,c,n))
                windows+=n*extra
        out.append((k,y,extra,len(lines[0]),points,tri,edges))
with (R/'Resources/Alturas.bytes').open('wb') as o:
    o.write(struct.pack('<i',len(out)))
    for k,y,extra,n,points,tri,edges in out:
        o.write(struct.pack('<ifiiii',k,y,extra,n,len(points),len(tri)))
        o.write(points.tobytes());o.write(tri.astype('<u2').tobytes())
        o.write(bytes([a[2] for a in edges]))
print(len(blocks),len(fp),len(parts),len(out),windows,sum(len(a[4]) for a in out))
