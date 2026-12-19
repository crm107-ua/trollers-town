"""Pedestrian centrelines from the local extract © OpenStreetMap contributors (ODbL).
Civic anchors use short direct connectors to their nearest walkable street.
"""
from pathlib import Path
import math, json, networkx as nx
from shapely import Point, LineString, Polygon, STRtree
ROOT=Path(__file__).resolve().parent
TRIPS=((0,1),(1,2),(2,3),(3,0),(2,0),(0,4),(4,5),(5,0))
DEMO=[(0,0),(42,317),(-245,235),(-846,548),(84,-203),(19,-213)]
NAMES={}

def _graph():
    items=json.loads((ROOT/'base.json').read_text())['elements']
    nodes={n['id']:(round((n['lon']+.57597)*87080,2),round((38.62545-n['lat'])*111010,2)) for n in items if n['type']=='node'}
    graph=nx.Graph()
    excluded={'motorway','motorway_link','trunk','trunk_link','cycleway','via_ferrata','construction','proposed'}
    for way in items:
        tags=way.get('tags',{})
        if way['type']!='way' or not tags.get('highway') or tags['highway'] in excluded: continue
        if tags.get('area')=='yes' or tags.get('foot',tags.get('access')) in ('private','no','customers'): continue
        segname=tags.get('name','')
        for u,v in zip(way['nodes'],way['nodes'][1:]):
            a,b=nodes.get(u),nodes.get(v)
            if a and b and a!=b: graph.add_edge(a,b,name=segname,weight=math.dist(a,b))
    return graph.subgraph(max(nx.connected_components(graph),key=len)).copy()

def _attach(graph,site):
    q=Point(site)
    possible=[(LineString([u,v]),u,v) for u,v in graph.edges if not graph[u][v].get('spur')]
    line,u,v=min(possible,key=lambda edge:edge[0].distance(q))
    p=line.interpolate(line.project(q))
    target=round(p.x,2),round(p.y,2)
    if math.dist(site,target)<3.5: target=site
    if min(math.dist(target,u),math.dist(target,v))<2:
        target=min([u,v],key=lambda pt:math.dist(pt,target))
    else:
        meta=graph[u][v].copy()
        graph.remove_edge(u,v)
        for node in (u,v):graph.add_edge(node,target,name=meta['name'],weight=math.dist(node,target))
    if target!=site: graph.add_edge(target,site,name='',weight=math.dist(target,site),spur=True)
    return target

def _buildings():
    src=ROOT/'buildings'/'footprints.json'
    return STRtree([Polygon(rec['p'],rec.get('holes',[])) for rec in json.loads(src.read_text())])

def _simplify(route,anchors,buildings):
    pts=route[:]
    while len(pts)>2:
        choices=[]
        for i in range(1,len(pts)-1):
            a,p,b=pts[i-1:i+2]
            if p in anchors:continue
            dev=Point(p).distance(LineString([a,b]))
            leg=min(math.dist(a,p),math.dist(b,p))
            if leg>4 and dev>.58:continue
            if len(buildings.query(LineString([a,b]),predicate='dwithin',distance=.65)) and leg>1:continue
            choices.append((dev,i))
        if not choices:break
        del pts[min(choices)[1]]
    # The OSM centreline hugs the southwest corner of Plaça de les Corts.
    # Shift the turn east by one metre to give the carried speaker clearance.
    corner=(12.84,-194.87)
    if corner in pts and corner not in anchors:
        pts[pts.index(corner)]=(13.84,-194.87)
    return pts

def generate(sites):
    sites=[tuple(p) for p in sites]
    g=_graph()
    anchors=set(sites)
    for site in sites:anchors.add(_attach(g,site))
    buildings=_buildings()
    walks={k:nx.shortest_path(g,sites[k[0]],sites[k[1]],weight='weight') for k in TRIPS}
    union=nx.Graph()
    for k,walk in walks.items():
        union.add_edges_from(zip(walk,walk[1:]))
        names=[]
        for u,v in zip(walk,walk[1:]):
            name=g[u][v]['name']
            if name and (not names or names[-1]!=name):names.append(name)
        NAMES[k]=names
    anchors.update(p for p in union if union.degree[p]>2)
    return {k:_simplify(walk,anchors,buildings) for k,walk in walks.items()}

if __name__=='__main__':
    obstacles=_buildings()
    for k,w in generate(DEMO).items():
        line=LineString(w); nearby=obstacles.query(line,predicate='dwithin',distance=.5)
        print(k,int(line.length),NAMES[k],min(math.dist(a,b) for a,b in zip(w,w[1:])),list(nearby))
        print(w)
