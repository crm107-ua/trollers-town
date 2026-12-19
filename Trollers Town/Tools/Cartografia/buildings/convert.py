"""Generate anonymised projected inputs from Spain's public INSPIRE BU data for Ibi."""
from xml.etree import ElementTree as E
from zipfile import ZipFile
from collections import defaultdict, Counter
import json
from pyproj import Transformer
from shapely import Polygon, box, make_valid, set_precision
from shapely.geometry.polygon import orient

proj=Transformer.from_crs(25830,4326,always_xy=True)
def x(lon):return (lon+.57597)*87080
def z(lat):return (38.62545-lat)*111010
frame=box(x(-.619),z(38.643),x(-.551),z(38.598))
stats=Counter()
def shape(node):
    gml=node.find('.//{*}posList')
    assert gml.attrib.get('srsDimension','2')=='2'
    a=list(map(float,gml.text.split()))
    lon,lat=proj.transform(a[::2],a[1::2])
    return list(zip(map(x,lon),map(z,lat)))
def polygons(g):
    if g.is_empty: return
    if g.geom_type=='Polygon':
        if g.area>.05: yield orient(g,1.)
        return
    if g.geom_type in ('MultiPolygon','GeometryCollection'):
        for p in g.geoms: yield from polygons(p)
def parse(zf,suffix,kind):
    with zf.open('A.ES.SDGC.BU.03079.'+suffix+'.gml') as f:
        for ev,node in E.iterparse(f):
            if node.tag.rsplit('}',1)[-1]!=kind: continue
            stats[kind]+=1
            id_=node.findtext('.//{*}localId').split('_')[0]
            use=(node.findtext('{*}currentUse') or 'unknown').split('_')[-1]
            floors=int(node.findtext('{*}numberOfFloorsAboveGround') or '0')
            condition=node.findtext('{*}conditionOfConstruction')
            if kind=='BuildingPart' and floors<=0:
                stats['part_only_below_ground']+=1
                node.clear(); continue
            for poly in node.findall('.//{*}PolygonPatch'):
                stats[kind+'_polygons']+=1
                g=Polygon(shape(poly.find('{*}exterior')),[shape(n) for n in poly.findall('{*}interior')])
                if not g.is_valid: g=make_valid(g); stats[kind+'_repaired']+=1
                if not g.intersects(frame): continue
                if not frame.contains(g):
                    g=g.intersection(frame)
                    stats[kind+'_clipped']+=1
                for piece in polygons(set_precision(g,.01)):
                    yield id_,piece,floors,use
            node.clear()

def coords(r):
    return [[round(x,2),round(y,2)] for x,y in list(r.coords)[:-1]]
def item(g,f,use):
    obj=dict(p=coords(g.exterior),f=f,use=use)
    if g.interiors: obj['holes']=[coords(r) for r in g.interiors]
    return obj

parts=defaultdict(list)
types={}
out=[]
with ZipFile('ibi.zip') as archive:
    for ref,poly,floor,_ in parse(archive,'buildingpart','BuildingPart'):
        parts[ref].append((poly,floor))
    for ref,poly,_,use in parse(archive,'building','Building'):
        types[ref]=use
        candidates=parts.get(ref,[])
        heights=Counter()
        if len(candidates)==1:
            heights[candidates[0][1]]=1
        else:
            for part,n in candidates:
                if not poly.intersects(part): continue
                area=poly.intersection(part).area
                if area>.01: heights[n]+=area
        f=max(heights,key=lambda n:(heights[n],n)) if heights else 1
        if not heights: stats['missing_height_assumed_1']+=1
        out.append(item(poly,f,use))
parts_out=[item(g,f,types.get(ref,'unknown')) for ref,pieces in parts.items() for g,f in pieces]
for fn,rows in [('footprints',out),('parts',parts_out)]:
    with open(fn+'.json','w') as fp: json.dump(rows,fp,separators=(',',':'))
    print(fn,len(rows),'vertices',sum(len(r['p']) for r in rows),'holes',sum(len(r.get('holes',[])) for r in rows))
    print('types',Counter(r['use'] for r in rows),'heights',Counter(r['f'] for r in rows))
    print('invalid',sum(not Polygon(r['p'],r.get('holes',[])).is_valid for r in rows))
print(stats)
