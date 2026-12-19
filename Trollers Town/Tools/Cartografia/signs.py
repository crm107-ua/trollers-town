"""Generate sign locations from a local Ibi OSM extract. Requires Python 3.8+."""
import argparse
from collections import Counter
import json
import math
from pathlib import Path


def project(node):
    return (node['lon'] + .57597) * 87080, (38.62545 - node['lat']) * 111010


def signs(data):
    nodes = {a["id"]: a for a in data["elements"] if a["type"] == "node"}
    widths = {'motorway': 10, 'motorway_link': 6, 'secondary': 8.6, 'tertiary': 7,
              'service': 3.7, 'unclassified': 4.8, 'residential': 5.7, 'living_street': 5.7,
              'primary': 8.6, 'secondary_link': 6}
    roads = []
    for way in data["elements"]:
        key = way.get("tags", {}).get("highway")
        if way["type"] != "way" or key not in widths:
            continue
        coords = [project(nodes[n]) for n in way["nodes"]]
        for (x,z),(u,v) in zip(coords, coords[1:]):
            length = math.hypot(u-x,v-z)
            if length < .2:
                continue
            width = 3.85 if key == 'residential' and z < 40 and -130 < x < 324 else widths[key]
            roads.append((x,z,(u-x)/length,(v-z)/length,length,width))
    for node in sorted(nodes.values(), key=lambda n:n["id"]):
        tags = node.get('tags', {})
        kind = tags.get('highway')
        if kind not in ('crossing','stop','give_way','bus_stop'):
            continue
        x,z = project(node)
        if not (-3720 < x < 2160 and -1920 < z < 3000):
            continue
        def nearest(segment):
            a,b,u,v,length,_ = segment
            t = max(0, min(length,(x-a)*u+(z-b)*v))
            return math.hypot(a+u*t-x,b+v*t-z)
        segment = min(roads,key=nearest)
        if nearest(segment) > (18 if kind == 'bus_stop' else 3.1):
            continue
        a,b,u,v,length,width = segment
        d = -1 if tags.get('direction') == 'backward' else 1
        if kind == 'bus_stop':
            d = 1 if (x-a)*v-(z-b)*u > 0 else -1
        yield dict(id=node["id"], kind=kind, x=round(x,3), z=round(z,3), ux=round(u*d,6),
                   uz=round(v*d,6), kerb=round(width*.5+.51,3) if kind != 'bus_stop' else 0)


if __name__ == "__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source",type=Path)
    parser.add_argument("output",type=Path)
    args=parser.parse_args()
    osm=json.loads(args.source.read_text(encoding="utf-8"))
    rows=list(signs(osm))
    args.output.write_text(json.dumps(dict(source="© OpenStreetMap contributors · ODbL 1.0",
                         signs=rows),
                         ensure_ascii=False,indent=2)+"\n", encoding="utf-8")
    print(Counter(r["kind"] for r in rows))
