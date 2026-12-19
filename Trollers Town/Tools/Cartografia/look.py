import json,collections
data=json.load(open('base.json'))
els=data['elements']
nodes={e['id']:e for e in els if e['type']=='node'}
ways={e['id']:e for e in els if e['type']=='way'}
def p(n):
 return round((n['lon']+.57597)*87080,2),round((38.62545-n['lat'])*111010,2)
def pts(w):return [p(nodes[n]) for n in w['nodes']]
if __name__=='__main__':
 print(data['bounds'],len(els),len(ways),len(nodes))
 for kind in (nodes,ways):
  for key in ('highway','building','amenity','natural','leisure','landuse','place','water'):
   print(key,collections.Counter(e.get('tags',{}).get(key) for e in kind.values()).most_common(21))
 for e in els:
  t=e.get('tags',{})
  if e['type']=='relation':continue
  if t.get('amenity') in ['fountain','drinking_water','place_of_worship'] or t.get('water') or any(l in t.get('name','').lower() for l in ['palla','tartana','derramador','kebab','vodafone','joguet','església','amar','iglesia','santa luc','teix','ajuntament','juguete','constitu','los arge','corts','reis catòlics']):
   print(e['id'],t.get('name'),t.get('amenity'),t.get('highway'),p(e) if e['type']=='node' else pts(e)[:5])
