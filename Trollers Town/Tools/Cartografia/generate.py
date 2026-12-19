"""Bake Ibi geometry for Unity in a metre frame centred at La Palla."""
import struct,math,json,random,time,os
from pathlib import Path
import numpy as np
from PIL import Image
import shapely as s
from scipy.ndimage import gaussian_filter,map_coordinates
import mapbox_earcut as ear
from look import *
import routes
from shapely import Point,box,Polygon,LineString,STRtree
random.seed(39171)
rng=random.Random(286)
OUT=Path('../Generado')
for area in ('Runtime','Editor'):(OUT/area).mkdir(parents=True,exist_ok=True)
sites=routes.DEMO
rc=routes.generate(sites)
walk=s.union_all([LineString(v) for v in rc.values()])
s.prepare(walk)
domain=box(-3720,-1920,2160,3000)
osm_buildings=json.load(open('buildings/footprints.json'))
footprints=[Polygon(r['p'],r.get('holes',[])) for r in osm_buildings]
ft=STRtree(footprints)
start=time.monotonic()
def log(*a):print(round(time.monotonic()-start,1),*a,flush=True)
def ground_prepare():
    raw=np.array(Image.open("dem.tif"))
    raw=gaussian_filter(raw[1150:1600,1250:1820],sigma=1.48)
    grid=np.mgrid[-5160:6121:10,-6400:4801:10]
    z,x=grid
    values=map_coordinates(raw,[(39-38.62545+z/111010)*3600-1150,(1-.57597+x/87080)*3600-1250],order=3)
    values-=float(values[516,640])
    for i,(u,v) in enumerate(sites):
        base=float(values[round(516+v/10),round(640+u/10)])
        limit=[27,26,23,48,25,23][i]
        fade=np.clip((np.hypot(x-u,z-v)-limit)/66,0,1)
        values=base+(values-base)*(fade*fade*(3-2*fade))
    return values
height=ground_prepare()
def H(p):
    x,z=p
    u=x*.1+640;v=z*.1+516
    i=int(u);j=int(v);du=u-i;dv=v-j
    return round(float(((1-du)*height[j,i]+du*height[j,i+1])*(1-dv)+((1-du)*height[j+1,i]+du*height[j+1,i+1])*dv),3)
def xyz(p,y=0):return p[0],H(p)+y,p[1]
def vec(p):return "new Vector3("+",".join("%.3ff"%v for v in xyz(p))+")"
geoheader="""// Local metres, real OSM junctions and smoothed Copernicus GLO-30 heights.
using UnityEngine;
namespace TT{
public static class AtlasRoads{
public static readonly Vector3[] Sites={"""+",".join(map(vec,sites))+"""};
public static readonly Vector3[][] Streets={\n"""
for way in rc.values():
    geoheader+="   new[]{"+",".join(map(vec,way))+"},\n"
(OUT/'Runtime/AtlasRoads.cs').write_text(geoheader+'};\n}}\n')
log("sites",list(map(xyz,sites)))
file=open(OUT/'Editor/IbiCartografia.bytes','wb')
def put(fmt,*v): file.write(struct.pack('<'+fmt,*v))
def string(v):
    encoded=v.encode('utf-8');put('i',len(encoded));file.write(encoded)
def vectors(ps):
    put('i',len(ps));file.write(np.array(ps,dtype='<f4').tobytes())
def polygons(shape):
    if shape.is_empty:return
    if shape.geom_type=='Polygon':
        if shape.area>.03:yield shape
    elif hasattr(shape,'geoms'):
        for geo in shape.geoms:yield from polygons(geo)
def lines(geom):
    if geom.is_empty:return
    if geom.geom_type=='LineString':
        if geom.length>.25:yield geom
    elif hasattr(geom,'geoms'):
        for geo in geom.geoms:yield from lines(geo)
# base surface layers sorted by their visible priority
roads=[];parks=[];squares=[];labels=[];land=[];stripes=[]
layers={i:[] for i in [23,19,21,16,17,20,22,32,34,35,48,59,38,33,54]}
for w in ways.values():
    t=w.get('tags',{}); hw=t.get('highway'); q=pts(w); name=t.get('name','')
    if len(q)<2:continue
    if q[0]==q[-1] and len(q)>3:
        area=Polygon(q).buffer(0).intersection(domain)
        if area.is_empty:continue
        if t.get('place')=='square' or (hw=='pedestrian' and t.get('area')=='yes'):
            for poly in polygons(area):
                squares.append((poly,name))
                if name:labels.append((name,list(poly.exterior.coords)))
            layers[19].append(area);continue
        if t.get('leisure') in ('park','garden','pitch','playground','dog_park'):
            if t['leisure'] in ('park','garden'):
                parks.extend(polygons(area))
                if name:labels.append((name,q))
            layers[35 if t['leisure']=='pitch' else 34].append(area)
        if t.get('natural')=='water' or t.get('leisure')=='swimming_pool':layers[48].append(area)
        if t.get('landuse') in ('forest','grass','orchard','vineyard','farmland'):layers[38].append(area)
        if t.get('landuse') in ('residential','industrial','retail'):layers[54].append(area)
    if not hw or t.get('area')=='yes' or hw=='via_ferrata':continue
    width={'secondary':8.6,'tertiary':7,'motorway':10,'motorway_link':6,'track':3,'path':1.5,'steps':2.2,'service':3.7,'unclassified':4.8,'footway':2.1,'cycleway':2.5,'pedestrian':3.45}.get(hw,5.7)
    for line in lines(LineString(q).intersection(domain)):
        if hw=='residential' and line.centroid.y<40 and -130<line.centroid.x<324: width=3.85
        pedestrian=hw in ('pedestrian','steps','footway','path','cycleway')
        mat=21 if pedestrian else 22 if hw=='track' else 16
        layers[mat].append(line.buffer(width/2,quad_segs=3))
        if mat==16:
            layers[20].append(line.buffer(width/2+1.65,quad_segs=2))
            layers[17].append(line.buffer(width/2+.18,quad_segs=2))
        roads.append((line,hw,name,width))
        if name:labels.append((name,list(line.coords)))
        if hw in ('secondary','tertiary','motorway','motorway_link') and line.length>13:
            for meters in range(6,int(line.length-3),9):
                a=line.interpolate(meters);b=line.interpolate(meters+3)
                layers[23].append(LineString([a,b]).buffer(.09,cap_style='flat'))
roadtree=STRtree([r[0] for r in roads])
for n in nodes.values():
    if n.get('tags',{}).get('highway')!='crossing': continue
    a=Point(p(n));idx=roadtree.nearest(a);line,hw,name,width=roads[idx]
    if width<3 or line.distance(a)>2.5:continue
    t=line.project(a);v=line.interpolate(t+1);u=line.interpolate(max(0,t-1))
    angle=math.atan2(v.y-u.y,v.x-u.x)
    d=np.array([math.cos(angle),math.sin(angle)]);perp=np.array([-d[1],d[0]])
    for offset in np.arange(-width*.45,width*.45,.83):
        center=np.array(p(n))+offset*perp
        layers[23].append(LineString([center-d*1.45,center+d*1.45]).buffer(.205,cap_style='flat'))
# Planned plaza and access to the waterside inside the OSM park boundary.
layers[21].append(LineString(rc[(2,3)][-2:]).buffer(1.37))
layers[21].append(Point(sites[3]).buffer(7.5))
log('streets, parks, squares, captions',len(roads),len(parks),len(squares),len(labels))
# All surfaces share the same vertices where they meet. No floating road decals.
ids=list(layers)
flat=[];cat=[]
for key,areas in layers.items():
    for poly in areas:
        if not poly.is_empty:flat.append(poly);cat.append(key)
spatial=STRtree(flat)
def polytri(poly):
    if poly.area<.015:return None
    rings=[np.array(loop.coords[:-1],dtype=np.float64) for loop in [poly.exterior,*poly.interiors]]
    xy=np.concatenate(rings)
    ends=np.cumsum([len(x) for x in rings]).astype('uint32')
    return xy,ear.triangulate_float64(xy,ends)
def gen_ground():
    count=0;pos=file.tell();put('i',0)
    for x in range(-3720,2160,60):
        for z in range(-1920,3000,60):
            cell=box(x,z,x+60,z+60); leftover=cell
            layer={}
            for i in spatial.query(cell,predicate='intersects'):layer.setdefault(cat[i],[]).append(flat[i])
            parts=[]
            for key in ids:
                if key not in layer:continue
                shapes=layer[key]
                geo=s.union_all(shapes) if len(shapes)>1 else shapes[0]
                cut=leftover.intersection(geo)
                if cut.area<.015: continue
                parts+= [(key,poly) for poly in polygons(cut)]
                leftover=leftover.difference(geo)
                if leftover.is_empty:break
            base=35 if z< -460 or x>1050 or x< -2520 else 22
            parts.extend((base,p) for p in polygons(leftover))
            for key,poly in parts:
                # Match tessellation on both sides of street borders.
                mesh=polytri(poly.segmentize(15 if layer else 30))
                if mesh==None:continue
                xy,ii=mesh
                if len(ii)==0:continue
                put('B',key);vectors([xyz(p) for p in xy]);put('i',len(ii));file.write(ii.astype('<i4').tobytes());count+=1
    end=file.tell();file.seek(pos);put('i',count);file.seek(end)
    log('terrain pieces',count)
gen_ground()

# Outlines are derived from public Catastro BU geometry, with courtyards retained on roofs.
retained=0;detailed=0
countplace=file.tell();put('i',0)
for i,(poly,row) in enumerate(zip(footprints,osm_buildings)):
    if poly.area<2.8:continue
    for p0 in polygons(poly.simplify(.23)):
        if p0.area<2.8:continue
        p0=s.orient_polygons(p0)
        q=list(p0.exterior.coords)[:-1]
        typ={'industrial':1,'agriculture':1,'publicServices':3,'retail':4}.get(row['use'],0)
        if p0.contains(Point(111,-201)):typ=5
        elif p0.contains(Point(201,40)):typ=6
        if typ==0 and p0.area>1100:typ=1
        h=3.12*row['f']+(.48 if typ!=1 else 2.92)
        if typ==5:h=13.3
        if typ==6:h=7.1
        mid=p0.centroid;vis=[]
        for j,a in enumerate(q):
            b=q[(j+1)%len(q)]
            length=math.dist(a,b)
            if length<1.78:continue
            u=(b[0]+a[0])*.5;v=(b[1]+a[1])*.5
            out=((b[1]-a[1])/length,(a[0]-b[0])/length)
            front=Point(u+out[0]*.74,v+out[1]*.74)
            if len(ft.query(front,predicate='intersects')):continue
            if len(roadtree.query(front,predicate='dwithin',distance=18)) or walk.distance(front)<26 or length>10:vis.append(j)
        mesh=polytri(p0)
        if not mesh:continue
        xy,ii=mesh
        y=min(H(p) for p in q)-.18
        h+=max(0,(max(H(p) for p in q)-y)*.64)
        put('ifii',typ,h,len(q),len(vis))
        file.write(np.asarray(vis,dtype='<i4').tobytes())
        vectors([(x,y,z) for x,z in xy])
        put('i',len(ii));file.write(ii.astype('<i4').tobytes())
        retained+=1;detailed+=len(vis)
end=file.tell();file.seek(countplace);put('i',retained);file.seek(end)
log('footprints & frontages',retained,detailed)
# Consolidated lanes with names, world markers and services.
all_streets=[(name,list(line.coords)) for line,hw,name,width in roads]+[(name,list(p.exterior.coords)) for p,name in squares]
put('i',len(all_streets))
for name,q in all_streets:
    string(name);vectors([xyz(p) for p in q])
objects=[]
taken={}
def place(kind,p,face=(1.,0.),name='',radius=.7,force=False):
    x,z=p
    cx,cz=math.floor(x/8),math.floor(z/8)
    if not force:
        if math.dist(p,sites[3])<34 or any(math.dist(q,p)<8 for q in sites):return False
        pt=Point(p)
        if not domain.contains(pt) or walk.distance(pt)<radius+1.65 or len(ft.query(pt,predicate='dwithin',distance=radius+.27)):return False
        for ix in range(cx-1,cx+2):
            for iz in range(cz-1,cz+2):
                for a,b,r in taken.get((ix,iz),[]):
                    if (a-x)**2+(b-z)**2<(r+radius+.65)**2:return False
    objects.append((kind,xyz(p),face,name))
    taken.setdefault((cx,cz),[]).append((x,z,radius))
    return True
# 0=tree, 1=light, 2=bench, 3=fountain, 4=WC, 5=street sign, 6=basin, 7=bin, 8=scooter, 9=platanus
place(9,(2.56,-27.91),radius=4,force=True)
place(6,(3,-18),radius=3,force=True)
place(2,(-5.3,-9.6),(-1,0),radius=1.2,force=True)
place(3,(-5.8,5.1),(-1,0),force=True)
place(4,(-7,12),(-1,0),radius=1.45,force=True)
for zz,xx in [(-6,2.4),(-25,-1.5),(9,-8.6),(-30,9.5),(16,-3.3),(-32,-2)]:
    place(0,(xx,zz),radius=1.5,force=True)
for xx,zz in [(-6,-6.5),(2.7,5.4),(-4,-21),(7,-17),(-10,19),(-3.5,27)]:
    place(1,(xx,zz),(1,0) if xx>0 else (-1,0),force=True)
for i,(x,z) in enumerate(sites[1:],1):
    if i==3:continue
    for kind,r in [(2,1.3),(3,.78),(4,1.4),(1,.42),(1,.42)]:
        done=False
        for rho in [8.6,9.3,11.1,14.4,17.1,21.3]:
            for a in range(20):
                f=(math.cos(a*2.39996),math.sin(a*2.39996))
                p=(x+rho*f[0],z+rho*f[1])
                # Keep the actual service kiosks off the major road centreline
                if kind==4 and len(roadtree.query(Point(p),predicate='dwithin',distance=2.5)):continue
                if place(kind,p,f,radius=r):
                    done=True;break
            if done:break
        if not done:log('NO service',i,kind)
place(3,(-89.24,33.09))
for idx,(poly,name) in enumerate(squares):
    center=poly.representative_point()
    if name and poly.area>475 and center.distance(walk)>7 and not any(center.distance(Point(a))<18 for a in sites) and center.distance(poly.boundary)>3.6:
        if idx%3==0:place(6,(center.x,center.y),radius=2.3)
    for j in range(0,int(poly.length),16):
        a=poly.exterior.interpolate(j);d=np.array([a.x-center.x,a.y-center.y]);d=d/max(1e-3,np.linalg.norm(d))
        place([2,0,1,7][j//16%4],(a.x-2*d[0],a.y-2*d[1]),d,radius=1.1)
for poly in parks:
    x1,z1,x2,z2=poly.bounds
    for j in range(min(650,int((x2-x1)*(z2-z1)/57))):
        x=rng.uniform(x1,x2);z=rng.uniform(z1,z2)
        if not poly.contains(Point(x,z)):continue
        kind=rng.choices([0,2,1,7],[78,10,8,4])[0]
        place(kind,(x,z),radius=2 if kind==0 else 1.15)
    c=poly.representative_point()
    if poly.area>1200:place(3,(c.x,c.y),radius=.85)
# Street-side procedural set dressing only after excluding cadastral walls and mission paths.
marked=set()
for line,hw,name,width in sorted(roads,key=lambda r:r[0].distance(walk)):
    if hw in ['track','via_ferrata','motorway','motorway_link','path','footway','cycleway']:continue
    def side(m,sign,kind,rad,tag=''):
        p=line.interpolate(m);a=line.interpolate(max(0,m-1));b=line.interpolate(m+1)
        v=np.asarray([b.x-a.x,b.y-a.y]);v/=max(.001,np.linalg.norm(v))
        f=np.asarray([-v[1],v[0]])*sign
        center=np.asarray([p.x,p.y])+f*(width/2+.63)
        return place(kind,tuple(center),tuple(f),tag,radius=rad)
    if name and name not in marked:
        for m in [5,line.length-5,line.length*.5]:
            if side(m,1,5,.36,name) or side(m,-1,5,.36,name):marked.add(name);break
    for j in range(6,int(line.length-3),30):
        sign=rng.choice([1,-1])
        if not side(j,sign,1,.28):side(j,-sign,1,.28)
        if width>4.5 or rng.random()>.7:side(j+9,-sign,0,1.18)
        kind=rng.choices([2,7,8,0,3],[16,18,8,53,5])[0]
        if rng.random()<.54:side(j+16,sign,kind,1.18 if kind in (0,2,8) else .58)
put('i',len(objects))
for kind,q,f,name in objects:put('i5f',kind,*q,*f);string(name)
# Low resolution distant mountain skirt preserving the profile of the surrounding ridges.
horizon=[]
for x in range(-6120,4560,120):
    for z in range(-5040,6000,120):
        if -3720<=x<2160 and -1920<=z<3000:continue
        horizon.append([(x,z),(x,z+120),(x+120,z+120),(x+120,z)])
put('i',len(horizon))
for q in horizon:
    for pt in q:put('3f',*xyz(pt))
log('props',collections.Counter(o[0] for o in objects),'street names',len(marked),len(set(name for name,pt in all_streets if name)),len(all_streets),file.tell())
file.close()
json.dump({'sites':list(map(xyz,sites)),'routes':[[a,b,rc[(a,b)],routes.NAMES[(a,b)]] for a,b in rc],'lanes':all_streets, 'decoratives':[p for t,p,f,n in objects if t==6]},open('report.json','w'),ensure_ascii=False)

