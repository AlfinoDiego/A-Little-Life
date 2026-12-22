"""Geometric acceptance tests, no Unity Editor required."""
import math,json
from pathlib import Path
from collections import deque
r=Path(__file__).resolve().parents[1]/'Assets/Resources'
data=json.loads((r/'District.json').read_text())
lots=data['lots']
def clear(x,z,walls,pad=.27):
    for b in walls:
        dx,dz=x-b['x'],z-b['z']
        if abs(dx)+abs(dz)>b['w']+b['d']+pad*2:continue
        a=math.radians(b.get('r',0)); c=math.cos(a);s=math.sin(a)
        if abs(dx*c-dz*s)<b['w']/2+pad and abs(dz*c+dx*s)<b['d']/2+pad:return False
    return True
def check(mesh):
    if mesh and mesh!='Tree':assert (r/'Models'/f'{mesh}.bytes').exists(),mesh
for obj in data['geo']+data['props']:check(obj.get('m'))
dirs=[(0,1),(1,1),(1,0),(1,-1),(0,-1),(-1,-1),(-1,0),(-1,1)]
n=0;seats=0;interiors=0
for a in lots:
    assert clear(a['x'],a['z'],data['bounds']),a['name']
    for b in lots:
        x,z=b['sx'],b['sz'];seen=set()
        while (x,z)!=(a['sx'],a['sz']):
            assert (x,z) not in seen
            seen.add((x,z))
            idx=a['flow'][(z+54)*128+x+56]
            assert idx!='x',(a['name'],b['name'],x,z)
            i,j=dirs[int(idx)]
            assert clear(x+i*.5,z+j*.5,data['bounds'])
            x+=i;z+=j
        n+=1
    if not a['door']:continue
    interiors+=1
    for obj in a['parts']:check(obj.get('m'))
    start=(0,-18);q=deque([start]);seen=set([start])
    while q:
        x,z=q.popleft()
        for i,j in dirs[::2]:
            u,v=x+i,z+j
            if abs(u)>25 or abs(v)>24 or (u,v) in seen:continue
            if clear(u/4,v/4,a['walls'],.25):
                seen.add((u,v));q.append((u,v))
    assert (0,-23) in seen and (0,4) in seen,a['name']
    for seat in a['seats']:
        assert min(math.hypot(x/4-seat['x'],z/4-seat['z']) for x,z in seen)<1.28
        seats+=1
assert all(clear(2.65,z/10,data['bounds']) for z in range(141,353))
print(n,'street routes incl. exit from alley,',interiors,'interiors,',seats,'reachable seat positions')

