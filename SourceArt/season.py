"""Season 1. Shared, metre-based geography for Unity and Android. Run after district.py."""
from pathlib import Path
from math import *
import json,heapq,struct,base64,random
root=Path(__file__).resolve().parents[1]/'Assets/Resources'
models=root/'Models'
path=root/'District.json'
lots=json.loads(path.read_text())['lots']
props=[];geo=[];bounds=[];paths=[];faces=[]
def world(x,z,r,u,v):
 a=radians(r);return x+u*cos(a)+v*sin(a),z-u*sin(a)+v*cos(a)
def wall(x,z,w,d,r=0):bounds.append(dict(x=x,z=z,w=w,d=d,r=r))
def obj(m,x,z,r=0,y=0,w=0,d=0,scale=1):
 props.append(dict(m=m,x=x,z=z,r=r,y=y,scale=scale))
 if w:wall(x,z,w,d,r)
def box(x,y,z,w,h,d,c,r=0,t=0):
 geo.append(dict(m='',x=x,y=y,z=z,r=r,w=w,h=h,d=d,c=c,t=t))
def lot(k,x,z,r=0,w=14,d=13,f=0,top=1):
 l=lots[k]
 if l['door']:
  cx,cz=world(x,z,r,0,d/2)
  wall(cx,cz,w,d,r)
  x,z=world(x,z,r,0,-1.68)
 else:cx,cz=x,z
 l.update(cx=cx,cz=cz,x=x,z=z,r=r,w=w,d=d,f=f,top=top)
# coordinates at exterior threshold, independently traced from the perspective reference
lot(0,-31,-5,-26,18,13,0)
lot(19,-12,8,-26,16,13,1,1.12)
lot(3,16.2,18,-30,13,10.5,2,.91)
lot(4,28.2,24.93,-30,13.6,12,0,.9)
lot(12,46,33,-31,17,16,5,1.22)
lot(20,62,6,-25,17,13,0)
lot(21,43,-22,-23,20,14,2,1.02)
lot(6,-10,-37,-10,14,13,0,.91)
lot(1,5,-34.35,-10,15.5,14,1,.92)
lot(18,20,-31.2,-14,14,14,0,.92)
lot(2,-42,-41,-24,14.5,11,1)
lot(5,-49,-8,-17,13,14,2)
lot(17,-39,12,-26,14,12,1)
lot(11,-24,47,-26,18,14,2)
lot(13,-6,55.8,-26,20,14,3)
lot(10,14,53,-28,13,12,1)
lot(7,30,61,-28,16,14,4)
for k,x,z in [(8,15,39),(9,39,-34),(14,33,45),(15,3,30),(16,-25,-20),(22,0,-5)]:lot(k,x,z)
def facade(x,z,r,w,d,f):
 cx,cz=world(x,z,r,0,d/2)
 wall(cx,cz,w,d,r)
 for m in ['Vitrine','Mansard']:
  props.append(dict(m=m+str(f),x=cx,z=cz,r=r,y=0,scale=1,sx=w/14,sz=d/13))
 box(cx,1.85,cz,w-.4,3.7,d-1.4,'956346',r)
facade(-24,19,-26,12,12,2)
facade(-6,27,-26,10,10,1)
facade(62,53,-27,13,13,3)
facade(-46,34,-28,18,13,2)
facade(48,65,-14,14,14,3)
facade(-3,70,-28,12,12,1)
# Shared ground meshes use the Blender exporter polygon record format.
def face(c,vs,lit=0):
 faces.append(bytes([len(vs),*bytes.fromhex(c),lit])+b''.join(struct.pack('<fff',*v) for v in vs))
def mesh(m):
 (models/(m+'.bytes')).write_bytes(struct.pack('<i',len(faces))+b''.join(faces))
 faces.clear()
def strip(a,b,w,h,c):
 x,z=a;u,v=b;L=hypot(u-x,v-z);dx=(z-v)*w/(2*L);dz=(u-x)*w/(2*L)
 face(c,[(x+dx,h,z+dz),(u+dx,h,v+dz),(u-dx,h,v-dz),(x-dx,h,z-dz)])
def rim(x,z,inner,outer,h,c,n=88):
 for i in range(n):
  def pt(j,r):return x+cos(j*tau/n)*r,h,z+sin(j*tau/n)*r
  face(c,[pt(i,inner),pt(i+1,inner),pt(i+1,outer),pt(i,outer)] if inner else [pt(i,0),pt(i+1,outer),pt(i,outer)])
def lerp(points,x):
 for (a,b),(u,v) in zip(points,points[1:]):
  if x<=u:return b+(v-b)*(x-a)/(u-a)
 return points[-1][1]
shore=[(-95,-70),(-30,-58),(-18,-52),(0,-46),(23,-40),(40,-35.6),(49,-32.4),(55,-28),(61,-21),(69,-10),(77,-1),(90,7),(105,16)]
for (x,z),(u,v) in zip(shore,shore[1:]):
 face('BA9D82',[(x,0,z),(x,0,102),(u,0,102),(u,0,v)])
 face('776359',[(x,0,z),(u,0,v),(u,-3,v),(x,-3,z)])
 strip((x,z+3),(u,v+3),5.65,.006,'D7B797')
 for i in range(x,u):
  if 37<=i<=41:continue
  a,b=lerp(shore,i)+.4,lerp(shore,i+1)+.4
  for h in [.52,1.02]:
   face('463E3A',[(i,h,a),(i,h+.057,a),(i+1,h+.057,b),(i+1,h,b)])
  if i%2==0:box(i,.48,a,.125,1.25,.125,'403637')
for i in range(27):
 x,z=world(39,-34,-44,0,-i*.55)
 a,b=world(x,z,-44,-1.94,0),world(x,z,-44,1.94,0)
 strip(a,b,.54,.023,'9C7250' if i%2 else 'A77C57')
 if i%5==0:
  for u,v in [a,b]:box(u,.13,v,.24,2.32,.24,'70503B',-44)
def pathline(points,w,c,h):
 paths.append(dict(w=w,points=[dict(x=x,z=z) for x,z in points]))
 for a,b in zip(points,points[1:]):strip(a,b,w,h,c)
 for a,b in points[1:-1]:rim(a,b,0,w/2,h+.0001,c,20)
pathline([(0,9),(2,21),(3,30),(9,37),(15,39),(31,48),(56,31)],3.8,'796560',.008)
pathline([(-46,22),(-24,35),(3,40),(14,48),(29,56)],4.3,'968177',.009)
pathline([(-25,35),(-16,28),(-7,23),(2,21)],3,'90766B',.008)
pathline([(-39,-11),(-33,5),(-27,16)],3,'A38674',.008)
pathline([(12,4),(27,-13),(31,-27),(35,-35)],3.4,'876F62',.008)
rim(15,39,0,6,.005,'667D4C')
rim(59,12,0,11.6,.007,'E5C79D')
angle=-degrees(atan(.5))
def road(u,v):
 return world(0,0,angle,u,v+max(0,u-39)**2*.0036)
branch=[(-34,-17),(-31,-22),(-28,-30),(-24,-45),(-22,-53)]
pathline(branch,9,'514D50',.011)
axis=[road(u,0) for u in range(-96,103,3)]
pathline(axis,9.4,'514D50',.012)
rim(0,0,0,12,.014,'4E484C')
rim(0,0,0,6.16,.016,'E5CCA4')
rim(0,0,0,5.98,.018,'967A66')
rim(0,0,4.2,4.45,.019,'D8BD9A')
rim(0,0,11.7,11.84,.017,'D4C095')
for u in range(-84,90,3):
 if abs(u)<13 or -41<u<-28:continue
 strip(road(u,0),road(u+1.52,0),.105,.017,'E4C791')
for u in [-43,-27,-14,14,41,68]:
 for v in range(-4,5):strip(road(u-1.14,v),road(u+1.14,v),.43,.021,'EEDCC5')
for u in range(-84,91):
 if abs(u)<11:continue
 for v in [-4.41,4.41]:
  if v<0 and -45<u<-31:continue
  strip(road(u,v),road(u+1,v),.102,.015,'D7C7B6')
for i in range(11):
 x,z=world(-28,-30,73,i*1.54-7,0)
 if i in range(3,9):strip((x,z),(x+.33,z-1.12),.12,.015,'E4C791')
for i in range(-4,5):
 x,z=world(-28,-31,73,0,i);strip((x-.34,z+1.1),(x+.34,z-1.1),.46,.018,'FFF2D4')
mesh('RivieraQuay')
# Bus lanes bend gradually at the central island, ending in transit tunnels.
routes=[]
for side in [-1,1]:
 def lane(u):return side*(2.27+6.86*exp(-(u/11.3)**2))
 routes.append(dict(points=[dict(x=x,z=z) for x,z in [road(u,lane(u)) for u in range(-86,94)]]))
 u=-79 if side<0 else 85
 r=angle-degrees(atan(max(0,u-39)*.0072))
 x,z=road(u,0)
 for v in [-5.72,5.72]:
  a,b=world(x,z,r,0,v);box(a,3.6,b,17,7.2,1.17,'705952',r,3)
 box(x,6.67,z,17,3.65,12,'806853',r,3)
 a,b=world(x,z,r,8*side,0);box(a,2.5,b,.2,5.05,10.6,'191720',r)
# tree canopies hide the transition to the neighbouring district
for u in [-83,-78,-73,77,81,85]:
 for v in [-8.5,8.5]:
  obj('Tree1',*road(u,v),scale=2.5)
 for v in [-3.5,0,3.5]:
  obj('Tree1',*road(u,v),y=6,scale=1.48)
for x,z in [(-24,-31),(-32,-29),(-1,-42),(27,-36),(47,-29),(-19,-33),(30,-17),(-17,-4),(-20,4),(6,14),(35,25),(-30,12),(32,33),(35,-6),(-43,-13),(59,29)]:
 if all(hypot(x-q['x'],z-q['z'])>3 for route in routes for q in route['points']):obj('Tree1',x,z,scale=1.36,w=.38,d=.38)
obj('Aurora',0,0,scale=1.1)
wall(0,0,6.12,6.12)
for x,z in [(39,-34),(-25,-20)]:obj('Bench',x,z,180)
for i in (12,10,17):
 l=lots[i];x,z=world(l['cx'],l['cz'],l['r'],4,-l['d']/2-1.14);obj('Escape',x,z,l['r'],4)
# Night passage: laundry wires, iron steps, wheeled bins, warm lamps.
for i in range(5):box(2.7,5.35+i*.18,24+i*1.3,8.7,.044,.04,'312831',5)
for x,z,r in [(-.85,25,90),(5.8,27,-90),(-.45,29,90),(-29,7,156),(-15,-19,169)]:
 obj('Dumpster',x,z,r,w=1.48,d=1.05)
obj('Escape',-.4,27,87,.2)
for u in range(-59,73,9):
 if abs(u)<14:continue
 for v in [-5.8,5.8]:
  if v<0 and -46<u<-28:continue
  obj('Lamp',*road(u,v),angle,w=.27,d=.27)
for i in range(-48,72,7):
 if 34<i<42:continue
 obj('Lamp',i,lerp(shore,i)+1.76,w=.26,d=.26)
for x,z in [(-11,8),(5,13),(11,-8),(-5,-13),(1.2,26),(8,38),(20,44),(-29,34),(-12,41),(40,47),(-34,-31),(-23,-36)]:obj('Lamp',x,z,w=.23,d=.23)
for i in [0,1,4,6,18]:
 l=lots[i]
 for u in [-4.52,4.52]:
  x,z=world(l['cx'],l['cz'],l['r'],u,-l['d']/2-2.56)
  obj('Bistro',x,z,w=1.22,d=1.22)
  for n in [-1,1]:obj('Seat',x+n,z,90*n,w=.48,d=.48)

# Service court, inset panels on the exposed walls, two parallel 3m passages.
for side in [-1,1]:
 x=2.58+side*2.74
 box(x,3.76,27,.36,7.52,11.6,'624644',0,3)
 wall(x,27,.36,11.6)
 for z in [22,24.2,26.4,28.6,30.8]:
  box(x-.21*side,3.5,z,.15,7,.11,'332A32')
  box(x-.23*side,1.4,z+1,.15,2.8,1.57,'4B3839')
  box(x-.29*side,5.1,z+1,.12,1.57,1.33,'302934')
  box(x-.36*side,5.1,z+1,.07,1.35,.99,'8F6655' if z!=24.2 else 'EB9F55')
for v in props:
 if v['m']=='Dumpster' and v['z']>=25:
  for b in bounds:
   if b['x']==v['x'] and b['z']==v['z']:b['x']=.68 if v['x']<0 else 4.38
  v['x']=.68 if v['x']<0 else 4.38
for x,z in [(1.8,28.5),(4.65,22.5)]:box(x,3.58,z,.33,.16,.5,'FFE089',0,6)
def checkers():
 return [(b['x'],b['z'],b['w']/2,b['d']/2,cos(radians(b['r'])),sin(radians(b['r']))) for b in bounds]
def clear(x,z,pad):
 for a,b,w,d,c,s in obs:
  if abs(x-a)>w+d+pad*2 or abs(z-b)>w+d+pad*2:continue
  if abs((x-a)*c-(z-b)*s)<w+pad and abs((z-b)*c+(x-a)*s)<d+pad:return False
 return True
obs=checkers()
random.seed(197)
for x,z in [(-46,-20),(-34,-41),(-21,-39),(-7,-40),(15,-35),(32,-31),(31,-15),(53,-16),(36,18),(33,30),(9,13),(-22,1),(-22,11),(13,35),(17,37),(10,41),(21,39),(-21,41),(-33,39),(-40,27),(3,50),(-15,36),(-25,-8),(-18,-15),(22,-12)]+[road(i,-6.9) for i in range(21,63,5)]+[(random.randrange(-63,71),random.randrange(65,84)) for i in range(56)]+[(random.randrange(-61,-51),random.randrange(-37,72)) for i in range(32)]+[(random.randrange(53,74),random.randrange(50,79)) for i in range(26)]:
 if all(hypot(x-q['x'],z-q['z'])>3.2 for route in routes for q in route['points']) and clear(x,z,.86) and all(hypot(l['x']-x,l['z']-z)>2 for l in lots):
  obj('Tree',x,z,w=.44,d=.44,scale=random.uniform(.89,1.66))
  obs=checkers()
# twin lateen sails, keel and deck at the marina
def boat(x,z,r):
 def pt(u,y,v):
  a,b=world(x,z,r,u,v);return a,y,b
 for i in range(28):
  a,b=tau*i/28,tau*(i+1)/28
  def hull(j,h,s):return pt(5*cos(j)*s,h,1.78*sin(j)*s)
  for h,k,col in [(-1.2,-.22,'794936'),(-.22,.03,'263646'),(.03,.25,'FFF0D6')]:
   face(col,[hull(a,h,1+h*.23),hull(b,h,1+h*.23),hull(b,k,1+k*.23),hull(a,k,1+k*.23)])
  face('D3A17B',[pt(0,.24,0),hull(b,.24,1.06),hull(a,.24,1.06)])
 box(x,5,z,.112,11,.112,'E8BF8D',r)
 for side in [-1,1]:
  for i in range(8):
   def sail(j):
    f=j/8;return pt(side*(.25+f*3.84),1.13+.35*f,sin(pi*f)*.69)
   pts=[pt(side*.2,10 if side==-1 else 8.6,0),sail(i),sail(i+1)]
   face('FFF1CE' if side<0 else 'E9D7B6',pts);face('FFF1CE',pts[::-1])
boat(67,-39,27);mesh('Marina')
obj('Marina',0,0)
# Folded tiled roof fans on the concert hall, each rib runs from the eave to the crown.
for row,(cx,cz,height,width,depth) in enumerate([(-4.4,1.2,7.5,2.9,4.3),(-.38,1.3,10.2,3.6,5.3),(4.24,1.1,8.5,2.83,4.42),(-2.9,-2.85,5,3.23,3.6),(2.7,-3.1,5.7,3.43,3.6)]):
 def shell(j,i):
  t=j/12;u=i/16
  return (cx+width*cos(pi*u)*(1-t**1.6)+t*t*1.82,.01+height*t**1.52+width*.86*sin(pi*u)*(1-t),cz+depth*(t*1.8-.94)-.72*sin(pi*u)*(1-t))
 for j in range(12):
  for i in range(16):
   pts=[shell(j,i),shell(j,i+1),shell(j+1,i+1),shell(j+1,i)]
   face('FFF4D7' if i%2 else 'EEE5D8',pts);face('B19681',pts[::-1])
 for i in range(16):
  a=shell(0,i);b=shell(0,i+1)
  pts=[a,b,(b[0],0,b[2]),(a[0],0,a[2])]
  face('EBA054' if i%3 else '735548',pts,9);face('AF724A',pts[::-1])
mesh('Concert')
dirs=[(0,1),(1,1),(1,0),(1,-1),(0,-1),(-1,-1),(-1,0),(-1,1)]
def free(x,z):
 u,v=world(0,0,44,x-39,z+34)
 return (x*.894427+z*.447214)<72 and (z>lerp(shore,x)+1.04 or abs(u)<1.61 and -14<v<1) and clear(x,z,.41)
nodes={(x,z) for x in range(-56,72) for z in range(-54,73) if free(x,z)}
graph={}
for x,z in nodes:
 graph[x,z]=[(i,x-u,z-v,14 if u*v else 10) for i,(u,v) in enumerate(dirs) if (x-u,z-v) in nodes and (x,z-v) in nodes and (x-u,z) in nodes]
for l in lots:
 src=min(nodes,key=lambda p:hypot(p[0]-l['x'],p[1]-l['z']))
 assert free(l['x'],l['z']) and dist(src,(l['x'],l['z']))<1.63,(l['name'],l['x'],l['z'],src)
 d={src:0};heap=[(0,src)];flow=['x']*(128*127)
 while heap:
  c,p=heapq.heappop(heap)
  if c!=d[p]:continue
  for i,a,b,t in graph[p]:
   if c+t<d.get((a,b),1e9):
    d[a,b]=c+t;heapq.heappush(heap,(c+t,(a,b)));flow[(b+54)*128+a+56]=str(i)
 assert (0,-7) in d,(l['name'],src)
 l.update(flow=''.join(flow),sx=src[0],sz=src[1])
print('Connected',len(lots),'destinations,',len(d),'reachable cells')
for l in lots:
 if l['door']:l['parts'][0]['y']=-.032
data=dict(lots=lots,props=props,geo=geo,bounds=bounds,paths=paths,shore=[dict(x=x,z=z) for x,z in shore],routes=routes)
path.write_text(json.dumps(data,separators=(',',':')))
android=root.parents[2]/'android/assets'
if android.exists():
 lib={p.stem:base64.b64encode(p.read_bytes()).decode() for p in sorted(models.glob('*.bytes')) if not p.stem.startswith(('Shop','Tower','Arm'))}
 (android/'models.js').write_text('const DATA='+json.dumps(lib)+';\nconst district='+path.read_text()+';')

