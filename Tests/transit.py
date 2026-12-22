import json,math
from pathlib import Path
p=json.loads((Path(__file__).resolve().parents[1]/'Assets/Resources/District.json').read_text())
errors=0
for i,path in enumerate(p['routes']):
 for o in p['bounds']:
  a=math.radians(o['r']);c=math.cos(a);s=math.sin(a)
  for j,t in enumerate(path['points'][:-1]):
   end=path['points'][j+1];angle=math.atan2(end['x']-t['x'],end['z']-t['z'])
   collided=False
   for u in [-4,-2,0,2,4]:
    x=t['x']-o['x']+u*math.sin(angle);z=t['z']-o['z']+u*math.cos(angle)
    if abs(x*c-z*s)<o['w']/2+1.45 and abs(z*c+x*s)<o['d']/2+1.45:collided=True;break
   if collided:
    print(i,round(t['x'],1),round(t['z'],1),str(o)[:86]);errors+=1;break
assert not errors,errors
print('Clear bus routes')
