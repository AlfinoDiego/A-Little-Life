"""Blender 4.3. Rebuild Riviera meshes and the shared Season 1 plan."""
from pathlib import Path
import json,math
base=Path(__file__).resolve().parent
exec((base/'models.py').read_text().split("for k in range(2):")[0])
# Local coordinates: facade faces -Z. In Blender the vertical axis is Z.
D= [(-38,17),(-12,-19),(-48,-17),(10,19),(26,17),(-48,36),(41,36),(49,17),(25,34),(2,-33),(-6,36),(-32,36),(9,36),(25,51),(-22,-28),(-4,19),(-29,-6),(-16,51),(-28,-19),(-18,17),(44,-18),(18,-19),(0,-4)]
names=['Maison Roti','Kopi Riviera','Mini Mart','Buku Sore','Florista','Studio Mode','Salon Awan','Menara Karya','Taman Luma','Seaside','Kos Sari','Rumah Nusa','City Apartment VIP','Mansion VIP','Atap Senja','Gang Melati','Halte Selatan','Studio Lensa','Bistro Pagi','Cinema Luma','Opera House','Seaside Apartment','Piazza Aurora']
out=[]
for i,(x,z) in enumerate(D):
    door=i not in [8,9,14,15,16,22]
    side=1 if z>0 else -1
    out.append(dict(id=i,name=names[i],cx=x,cz=z,x=x,z=z-side*7.55 if door else z,side=side,door=door))
# Materials and facade mouldings
tufa='DBB997';stone='F6D8B0';dark='373143';iron='353043';bronze='BB8353'
light='9FFDE9B';slate='404056'
for i,col in enumerate(['B36942','D5A376','91605A','B9815B','C89875','D8BDA0']):
    levels=[3,3,4,4,5,6][i]
    H=levels*2.96
    # Carries upper floors only, so the roof stays visible from the street.
    box(0,4.5+H/2,0,14,H,13,col)
    for side in (-1,1):
        for x in [-6.8,-4.57,0,4.57,6.8]:
            box(x,4.5+H/2,6.53*side,.24,H,.21,tufa)
        for j in range(levels):
            y=4.55+2.96*j
            box(0,y,6.58*side,14.4,.18,.38,stone)
            for n in range(6):
                x=(n-2.5)*2.19
                box(x,y+1.44,side*6.54,1.39,2.25,.21,bronze)
                box(x,y+1.43,side*6.66,1.18,2.04,.055,rng.choice([light,'9FCAD66','9FFCF7E','50445A','3B405C','44445B','8A675B']))
                box(x,y+1.43,side*6.71,.064,2.04,.068,dark)
                box(x,y+1.78,side*6.71,1.2,.075,.082,dark)
                for k in (.34,2.56):box(x,y+k,side*6.65,1.57,.114,.37,stone)
                if side==-1 and (j==0 or (n+j+i)%4==0):
                    box(x,y+.24,-6.93,1.78,.15,.86,tufa)
                    box(x,y+1.12,-7.31,1.72,.071,.068,iron)
                    for t in range(-3,4):box(x+t*.267,y+.69,-7.31,.037,.86,.039,iron)
                    if n%2:box(x,y+.68,-7,.95,.46,.4,'375348')
            for m in [-4.7,-2.37,0,2.37,4.7]:
                box(7.024*side,y+1.42,m,.08,1.9,1.15,rng.choice([light,dark,'604955']))
                box(7.091*side,y+1.46,m,.08,1.9,.065,bronze)
                box(7.11*side,y+1.62,m,.08,.062,1.19,bronze)
    for y,w,h,c in [(4.42,14.6,.23,stone),(4.61+H,14.63,.37,tufa),(4.88+H,14.86,.14,stone),(6.49+H,12.74,.19,slate)]:box(0,y,0,w,h,w-1,c)
    # Mansard, copper dormers, chimney pots
    for s in [-1,1]:
        box(0,H+5.7,s*6.12,14.8,.21,2.14,slate,(s*.96,0,0))
        box(s*6.62,H+5.7,0,2.2,.28,13.7,slate,s*.91)
        for x in (-4.8,0,4.8):
            box(x,H+5.64,6.38*s,1.33,1.51,1.05,slate)
            box(x,H+5.65,6.94*s,.85,1.06,.07,light)
            for a in (-1,1):box(x+a*.4,H+6.56,s*6.49,1.05,.13,1.19,bronze,-a*.53)
    for x in [-4,3.46]:
        box(x,H+6.91,.6,.75,1.43,1.02,col);box(x,H+7.64,.6,.87,.16,1.17,tufa)
    save('Mansard'+str(i))
for i,accent in enumerate(['C84233','275E59','B48338','43466C','CD6672','6F3E55']):
    # Fully modelled windows, marble jambs, awning, brass handles
    for n in [-1,1]:
        box(n*6.92,2.21,0,.16,4.42,13,accent)
        for side in [-1,1]:
            for x in [1.04,3.88,6.78]:
                box(n*x,2.2,side*6.48,.31,4.4,.36,tufa)
                for y in [.25,3.37,4.11]:box(n*x,y,side*6.49,.51,.24,.48,stone)
            box(n*3.93,.34,side*6.49,5.93,.68,.22,accent)
            box(n*3.93,2.62,side*6.49,5.93,.102,.15,bronze)
            for j in range(8):box(n*(1.26+j*.74),1.86,side*6.48,.06,3.12,.12,bronze)
        box(n*.477,1.69,-6.62,.089,3.3,.095,iron)
        box(n*.21,1.39,-6.74,.066,.46,.09,bronze)
        for x in [1.17,6.79]:
            box(n*x,2.32,-6.85,.15,.25,.59,iron)
            cyl(n*x,2.44,-7.1,.345,.68,light,8)
            for y in [2.08,2.81]:cyl(n*x,y,-7.1,.45,.095,iron)
    for s in [-1,1]:
        box(0,3.83,6.52*s,14,1.16,.38,accent)
        for y in [3.36,4.29]:box(0,y,s*6.74,14,.06,.074,bronze)
    box(0,1.71,6.49,2.1,3.45,.18,accent)
    for n in range(24):
        x=(n-11.5)*.552
        c=stone if n%2 else accent
        box(x,3.12,-7.17,.554,.084,1.52,c,(-.38,0,0))
        box(x,2.73,-7.856,.554,.25,.075,c)
        ball(x,2.599,-7.86,.552,.189,.074,c,6)
    save('Vitrine'+str(i))
# A travertine fountain and twelve fine streams
for y,w,h,c in [(.08,6.86,.16,tufa),(.23,6.48,.26,stone),(.43,6.17,.22,tufa),(.55,5.78,.08,'468C95'),(.85,1.54,.58,stone),(1.31,.86,1.04,tufa),(1.84,2.98,.16,stone),(1.96,2.7,.16,'5CBCC1'),(2.45,.52,1.06,tufa),(3.05,1.21,.18,stone)]:
    cyl(0,y,0,w,h,c,40)
for k in range(12):
    a=k*pi/6
    for j in range(10):
        t=j/9
        ball((1.43+t)*cos(a),2.03+.53*t-1.93*t*t,(1.43+t)*sin(a),.061,.17+.225*t,.061,'98CE2DC',5)
ball(0,3.49,0,.74,.74,.74,'9FFD673',18)
save('Aurora')
# Alley props
for i in [-1,1]:
    for j in [-1,1]:cyl(.63*i,.124,.32*j,.214,.248,iron)
box(0,.74,0,1.61,1.06,.94,'365553')
for x in range(-3,4):box(x*.209,.71,-.473,.055,.85,.05,'283C41')
box(0,1.34,0,1.74,.13,1.11,iron)
for i in range(4):
    x=.46+i*.37
    ball(x,.341,.69,.63,.692,.59,'212434',9)
    cyl(x,.68,.69,.124,.19,'303246',6)
save('Dumpster')
for x in (-.45,.45):cyl(x,3.6,0,.055,7.2,iron)
for j in range(21):box(0,.45+j*.34,0,.93,.054,.06,iron)
for j in (3.2,6.2):
    box(0,j,.41,2.85,.15,.99,iron)
    box(0,j+.94,.9,2.85,.061,.061,iron)
    for a in range(-7,8):box(.189*a,j+.47,.9,.036,.87,.036,iron)
save('Escape')
# Rounded café and dining sets
for y,w,h,c in [(.09,.56,.08,iron),(.416,.11,.728,bronze),(.79,1.43,.135,wood),(.866,1.33,.022,tufa)]:
    cyl(0,y,0,w,h,c,24)
for a in [-.36,.36]:
    cyl(a,.91,0,.27,.036,ivory);cyl(a,1,0,.159,.17,ivory);cyl(a,1.091,0,.132,.01,'592F29')
cyl(0,1.01,.18,.143,.33,glass)
for x in [-.1,0,.1]:ball(x,1.23,.18,.18,.16,.16,'E17565')
save('Bistro')
for i in [-1,1]:
    for j in [-1,1]:cyl(.224*i,.242,.199*j,.055,.485,wood,8)
    cyl(.223*i,.692,.201,.056,.528,wood)
cyl(0,.489,0,.63,.101,'275C57',20)
ball(0,.881,.246,.612,.38,.142,'27675B')
save('Seat')
for i in range(5):
    for j in [-1,1]:
        ball(j*3.86,3.64+i*.76,1.96-i*1.62,4.1,8.34+i*.68,2.4,ivory,15,(-.32,0,-.47*j))
save('OperaShell')
# Articulated sleeves and forearms
rings(0,0,0,[(-.303,.077,.077),(-.16,.081,.083),(-.036,.089,.089),(.045,.068,.073)],coat,12);save('Sleeve')
rings(0,0,0,[(-.222,.054,.06),(-.047,.078,.079),(.027,.076,.072)],coat,12)
cyl(0,-.207,0,.124,.04,trim)
ball(0,-.286,.015,.105,.161,.102,skin,10);save('Forearm')
# Streetscape, exported as one record per reusable prop
props=[]
def obj(m,x,z,r=0,y=0,w=0,d=0):props.append(dict(m=m,x=x,z=z,r=r,y=y,w=w,d=d))
obj('Aurora',0,0,w=6.75,d=6.75)
for x in [-55,-45,-31,-24,-12,12,20,34,43,55]:
    for s in (-1,1):
        z=s*(6.05+max(0,9-abs(x))*.4)
        obj('Lamp',x,z,w=.29,d=.29)
        obj('Tree',x-2,z+s*.66,w=.49,d=.49)
for x in range(-56,60,8):
    obj('Lamp',x,-34,w=.27,d=.27)
    if x%16==0:obj('Bench',x+2,-34,180)
for x in [-48,-38,-22,-5,8,24,39,50]:
    obj('Tree',x,26,w=.45,d=.45)
    obj('Lamp',x+3,26,w=.3,d=.3)
for x,z in [(21,34),(27,30),(29,37),(23,40),(30,41),(20,39)]:obj('Tree',x,z,w=.5,d=.5)
obj('Bench',25,38);obj('Bench',-29,-6,180);obj('Bench',-22,-28,180)
for x,z,r in [(-6.15,16,90),(-1.85,21,-90),(-6.15,21,90)]:
    obj('Dumpster',x,z,r,w=1.23,d=1.87)
obj('Escape',-6.85,13,90);obj('Escape',-1.16,15,-90)
for i in range(6):obj('Ferry',-62+i*25,-51-i%3*6,85,-.38)
for i in range(10):obj('Tower'+str(i%4),-59+13*i,72)
for s in [-1,1]:
    for i in range(6):obj('Tower'+str(i%4),s*74,12+i*10)
    obj('Tower0',s*75,-15)
(base.parent/'Assets/Resources/District.json').write_text(json.dumps(dict(lots=out,props=props),separators=(',',':')))
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Riviera.blend'),compress=True)

ball(0,.106,0,.291,.216,.233,'C98139',12)
for j in [-1,0,1]:box(j*.062,.2,0,.019,.014,.117,ivory,(0,.24,0))
save('Bun')
cyl(0,.125,0,.166,.25,'CA8156',14);cyl(0,.244,0,.181,.044,ivory,14);save('Coffee')
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Riviera.blend'),compress=True)
# Tenement entrances, shutters and weathered narrow frontages.
for x in [-1.89,1.89]:
    box(x,5.07,-.03,.215,10.14,.24,'CC9163')
for y in [.35,3.23,6.37,9.63,10.21]:
    box(0,y,0,4.18,.185,.39,'CEAC82')
for y in [4.76,7.83]:
    for x in [-.79,.79]:
        box(x,y,0,1.31,2.12,.18,'82523D')
        box(x,y,-.106,1.11,1.88,.16,'9FFB662' if x*y<-4 else '37364B')
        box(x,y,-.22,.067,1.98,.081,iron)
        box(x,y+.31,-.22,1.24,.071,.08,iron)
        box(x,y-1.09,-.14,1.49,.16,.46,tufa)
        box(x,y-.82,-.238,1.07,.42,.34,'6F4735')
        for j in range(-3,4):ball(x+j*.14,y-.54,-.265,.245,.235,.238,'476453',6)
box(0,1.57,0,2.78,3,.22,'3D3340')
for j in range(17):box(0,.32+j*.133,-.163,2.54,.105,.095,'554D50')
box(0,2.81,-.173,3.08,.57,.17,'31504A')
for j in range(-5,6):
    box(j*.263,2.44,-.38,.267,.074,.69,stone if j%2 else '2E5A51',(-.26,0,0))
for n in (-1,1):
    cyl(n*1.61,2.14,-.12,.185,.53,light)
    box(n*1.61,2.45,-.12,.25,.074,.28,iron)
save('Laneway')
# Rounded automobile silhouette with inset glazing and metallic trim
def vehicle(k):
    tint=['983953','D78A26','396F77'][k]
    bus=k==2
    w=1.16 if bus else .889
    depth=3.93 if bus else 1.995
    def shell(rows,material):
        verts=[];faces=[]
        for h,a,b,shift in rows:
            start=len(verts)
            for j in range(16):
                t=pi*j/8
                def soft(v):return math.copysign(abs(v)**.255,v)
                verts.append((a*soft(cos(t)),h,b*soft(sin(t))+shift))
                if start:
                    i=start+j;l=start+(j+1)%16
                    faces.append((i-16,i,l,l-16))
        faces.extend([list(range(16)),list(reversed(range(len(verts)-16,len(verts))))])
        part(0,0,0,verts,faces,material,0)
    shell([(.227,w-.065,depth-.11,0),(.38,w,depth,0),(.661,w,depth,0),(.84,w-.044,depth-.1,0),(.91,w-.063,depth-.21,0)],tint)
    if bus:
        shell([(.9,w-.05,depth-.17,0),(2.22,w-.08,depth-.25,0)],'243546')
        shell([(2.22,w-.04,depth-.19,0),(2.41,w-.08,depth-.25,0),(2.51,w-.16,depth-.34,0)],tint)
        box(0,2.12,depth-.219,1.55,.21,.078,light)
        for j in range(3):box(0,2.53,-1+j*.89,1.45,.14,.73,'5D6877')
    else:
        shell([(.87,w-.09,1.51,-.19),(1.28,w-.194,.91,-.23),(1.395,w-.232,.77,-.242)],'293B4A')
        shell([(1.33,w-.21,.89,-.232),(1.43,w-.265,.739,-.247),(1.448,w-.315,.686,-.24)],tint)
        if k==1:box(0,1.549,.12,.51,.192,.21,light)
    for s in [-1,1]:
        for t in [-1,1]:
            z=t*depth*.62
            for width,off,c in [(.68,-.038,ink),(.44,.061,'9B9A97'),(.32,.076,'424253'),(.129,.089,'B5AA98')]:
                cyl((w+off)*s,.336,z,width,.21 if width>.6 else .032,c,18,pi/2)
            box(s*w*.66,.68,depth*t,.41,.166,.083,light if t==1 else '9E94D34')
        box(0,.44,s*depth,w*1.54,.103,.108,'3D3540')
        box(0,.508,s*(depth+.05),.421,.131,.017,'E1CDA3')
        box((w+.038)*s,1.06,.78 if not bus else 3.57,.235,.155,.201,tint)
        if bus:
            for i in range(-3,4):box(s*(w-.06),1.54,i*.98,.051,1.31,.065,iron)
            box(w*s,.85,0,.047,.12,depth*1.73,stone)
        else:
            box(.739*s,1.12,-.21,.101,.49,.11,tint,(0,0,.221*s))
            box(w*s,.72,.017,.038,.06,.22,stone)
    save(['Sedan','Cab','Shuttle'][k])
for k in range(3):vehicle(k)
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Riviera.blend'),compress=True)
