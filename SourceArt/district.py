"""Prepare room furnishings, streets and shared pedestrian flow maps after Riviera.py."""
from pathlib import Path
import math,json,heapq
root=Path(__file__).resolve().parents[1]/'Assets/Resources'
p=root/'District.json'
data=json.loads(p.read_text())
lots=data['lots']
# Exact collision footprints, including the service passages behind the cinema.
bounds=[]; geo=[]
def wall(x,z,w,d):bounds.append(dict(x=x,z=z,w=w,d=d))
def box(x,y,z,w,h,d,c,texture=0,solid=False,m=''):
    geo.append(dict(x=x,y=y,z=z,w=w,h=h,d=d,c=c,t=texture,m=m))
    if solid:wall(x,z,w,d)
def model(m,x,z,y=0,r=0,w=0,d=0):
    geo.append(dict(m=m,x=x,y=y,z=z,r=r,w=w,d=d))
    if w:wall(x,z,w,d)
for l in lots:
    if l['door']:wall(l['cx'],l['cz'],14,13)
for o in data['props']:
    if o['w']:wall(o['x'],o['z'],o['w'],o['d'])
for side in [-1,1]:
    x=-4+side*5.05
    model('Laneway',x,11.57);model('Laneway',x,23.43,r=180)
    box(x,5.1,17.5,4.05,10.2,11.8,'59434A',3,True)
    for z in [13.2,16,19,22]:
        box(-4+side*2.99,4.71,z,.17,1.61,1,'43364A')
        box(-4+side*2.9,4.71,z,.06,1.34,.75,'C88C55')
        box(-4+side*2.89,1.7,z+.61,.12,3.4,.15,'393442')
    for z in [12,20]:
        box(-4+side*2.88,2.6,z,.39,.24,.46,'FFD097',6)
for j in range(5):box(-4,5.41+j*.23,14+j*1.75,6.4,.032,.063,'292536')
for side in (-1,1):
    # covered transit portals outside pedestrian bounds
    for z in (-5.55,5.55):box(side*66,4,z,12,8,1,'786062',3)
    box(side*66,7.36,0,12,4,12,'886B55',3)
    box(side*70,2.81,0,.22,5.59,10.5,'141323')
    for z in (-4.75,4.75):box(side*60,4.8,z,.31,.19,.41,'FFAA54',6)
    for z in [-27,-14,13,25,40,52]:
        box(side*60,1.4,z,.34,2.8,10,'7D6253',3)
for x in range(-59,60,3):
    if abs(x)>11:box(x,.012,0,1.74,.02,.097,'FCD59A')
for x in [-42,-16,17,36]:
    for z in range(-4,5):box(x,.013,z,2.44,.02,.44,'D2CBBD')
for j in range(2):
    for x,w in [(-28,64),(35,50)]:box(x,.45+.48*j,-35.4,w,.075,.075,'333142')
for x in range(-60,61,3):
    if x<5 or x>9:box(x,.49,-35.4,.083,1,.092,'373548')
box(7,-.09,-41,5,.16,12,'9D7354',4)
for z in [-36,-39,-42,-45,-47]:
    for x in [4.6,9.4]:box(x,.22,z,.21,1.9,.21,'654B41')
for x in range(-54,55,6):
    model('Bench',x,54)
for x in [-25,-18,-11,-6]:
    model('Bistro',x,-27,w=1.36,d=1.36)
    for n in (-1,1):model('Seat',x+n,-27,90*n,w=.5,d=.5)
box(25,.012,34,13,.018,10,'577956')
data.update(geo=geo,bounds=bounds)
# Each lot uses local coordinates with its door at (0,-6.5).
for l in lots:
    if not l['door']:continue
    geo=[];bounds=[];k=l['id']
    home=k in [10,11,12,13,21]
    trim=['A35235','206459','365775','73403A','975166','523C57','316561','354056'][k%8]
    chair=[]
    box(0,-.065,0,13.93,.13,12.95,'D6A47B' if k not in [2,6,7,17] else 'D3D1CE',4 if k not in [2,6,7,17] else 5)
    box(0,4.28,0,13.94,.19,13,'EADAC1')
    for n in [-1,1]:
        box(n*6.805,2.1,0,.058,4.23,12.95,'BDA894' if k!=19 else '692C39',3)
        box(n*6.75,.43,0,.079,.86,12.95,trim,4)
        for z in [-4,0,4]:
            box(n*3,3.91,z,.055,.62,.058,'393046')
            box(n*3,3.52,z,1.05,.13,.41,'FFEAB7',6)
        model('Item5',n*5.97,-5.49)
        if not home:
            box(n*4.13,1.76,6.29,5.47,3.56,.16,trim,3)
    if home:
        # Sleeping alcove, kitchen, breakfast corner and a clear view to the sea.
        box(-2.8,1.55,4.55,.16,3.1,3.2,trim,3,True)
        box(-5.73,.49,-1.32,1.27,.98,3.55,trim,4,True)
        box(-5.73,1.02,-1.32,1.32,.1,3.61,'ECD8BA',5)
        model('Item8',-5.69,-2.12,1.07,90)
        model('Item9',-5.64,.95,0,90,1.16,.84)
        model('Item3',3.75,-3.71,0,0,1.71,1.12)
        model('Item5',5.83,5.31)
        if k!=10:
            model('Item2',3.88,1.76,0,0,2.04,1)
            model('Item7',3.88,.53)
            model('Item6',5.81,2.11)
        if k in [12,13,21]:
            model('Item4',5.97,-1,0,-90,.6,1.7)
            for j in range(6):box(-2+j*.8,3.67,-1,.19,.38,.19,'FFCA77',6)
        if k==13:model('Item11',-3.72,-4.4,0,0,1.9,.85)
    else:
        box(0,.53,2.72,5.85,1.06,1.18,trim,4,True)
        box(0,1.11,2.72,6,.12,1.34,'FFF0D4',5)
        for x in range(-13,14):box(x*.207,.54,2.11,.047,.94,.049,'B98C62')
        box(.76,1.4,2.59,.15,.45,.19,'373447')
        box(.76,1.63,2.55,.68,.47,.12,'292337')
        box(.76,1.64,2.48,.59,.38,.043,'92D9C9',6)
        if k in [0,1,18]:
            for side in [-1,1]:
                for z in [-3.85,-.68]:
                    x=side*4.25
                    model('Bistro',x,z,w=1.31,d=1.31)
                    for n in [-1,1]:
                        model('Seat',x,z+n,0,180 if n<0 else 0,.49,.49)
                        chair.append(dict(x=x,z=z+n,r=0 if n<0 else 180))
                model('Item8' if k==1 else 'Item9',side*3.59,5.44,w=1.25,d=.78)
                for j in range(4):
                    x=side*(1.53+.34*j)
                    model('Bun' if k==0 else 'Coffee',x,2.53,1.18)
            if k==1:
                for n in [-1,1]:geo=[o for o in geo if not(o['z']==6.29 and o['x']==n*4.13)]
                model('Bistro',5.08,4.51,w=1.4,d=1.4)
                model('Seat',5.08,3.5,0,180,.5,.5)
                chair.append(dict(x=5.08,z=3.5,r=0))
        elif k in (19,20):
            for i in [-1,1]:
                box(4.94*i,2.3,5.78,3.4,2.13,.15,'FADCA7' if k==19 else '97243A',6 if k==19 else 3)
                for x in [4,4.97,5.94]:
                    for z in [-3.8,-2.35,-.9,.55]:
                        model('Seat',x*i,z,0,180,.63,.55);chair.append(dict(x=x*i,z=z,r=0))
        else:
            for n in [-1,1]:
                for j in range(3):
                    m={2:4,3:4,4:5,5:1,6:2,7:11,17:12}.get(k,4)
                    x=n*(4.92 if k==4 else 4.35);z=-3.69+j*2.51
                    model('Item'+str(m),x,z,0,-90*n,1.12,1.94)
                    if k==2:
                        for i in range(4):model('Coffee',x-n*.35,z+i*.32-.51,1.05)
                    if k==4:model('Item5',x-n*.93,z+.16)
                    if k==6:box(n*6.53,1.67,z,.13,1.75,1.51,'7C9BA1',5)
                    if k==5:model('Seat',x-n*1.28,z)
        model('Item4',-5.3,5.62,0,0,1.34,.68)
    l.update(parts=geo,walls=bounds,seats=chair)
# Reverse shortest path trees indexed by destination. 1m resolution, cardinal and diagonal.
obs=data['bounds']
def free(x,z):
    return -58<=x<=58 and -35<=z<=54 and all(abs(o['x']-x)>o['w']/2+.42 or abs(o['z']-z)>o['d']/2+.42 for o in obs)
nodes={(x,z) for z in range(-35,55) for x in range(-58,59) if free(x,z)}
dirs=[(0,1),(1,1),(1,0),(1,-1),(0,-1),(-1,-1),(-1,0),(-1,1)]
for l in lots:
    src=min(nodes,key=lambda q:math.hypot(q[0]-l['x'],q[1]-l['z']))
    assert math.dist(src,(l['x'],l['z']))<1.65,(l['name'],src)
    d={src:0};heap=[(0,src)];flow=['x']*10530
    while heap:
        c,(x,z)=heapq.heappop(heap)
        if c!=d[x,z]:continue
        for i,(u,v) in enumerate(dirs):
            a,b=x-u,z-v
            if (a,b) not in nodes or (x,b) not in nodes or (a,z) not in nodes:continue
            # Cross only at marked crosswalks when possible.
            t=c+(14 if u*v else 10)+(44 if abs(b)<5 and min(abs(a-h) for h in [-42,-16,17,36])>1 else 0)
            if t<d.get((a,b),1e9):
                d[a,b]=t;heapq.heappush(heap,(t,(a,b)));flow[(b+35)*117+a+58]=str(i)
    assert (-38,8) in d,l['name']
    l.update(flow=''.join(flow),sx=src[0],sz=src[1])
p.write_text(json.dumps(data,separators=(',',':')))
print('Connected',len(lots),'destinations,',len(nodes),'walkable cells')

