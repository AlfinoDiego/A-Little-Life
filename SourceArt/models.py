"""Run with Blender 4.3 -b -t 3 -P SourceArt/models.py. Coordinates use Y up, Z forward."""
import bpy,struct,pathlib,random,math
from math import sin,cos,pi
from mathutils import Vector,Euler
root=pathlib.Path(__file__).resolve().parents[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
rng=random.Random(36)
materials={}
shapes=[]
def box(x,y,z,w,h,d,c,r=0):
    points=[(a*w*.5,b*h*.5,f*d*.5) for a in (-1,1) for b in (-1,1) for f in (-1,1)]
    part(x,y,z,points,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)],c,r)
def part(x,y,z,p,faces,c,r):
    rot=Euler(r if isinstance(r,tuple) else (0,0,r))
    v=[rot.to_matrix()@Vector(a)+Vector((x,y,z)) for a in p]
    for f in faces: shapes.append(([v[i] for i in f],c))
def rings(x,y,z,rows,c,n=10,r=0):
    v=[];f=[]
    for j,(dy,w,d) in enumerate(rows):
        for i in range(n):
            a=2*pi*i/n
            v.append((cos(a)*w,dy,sin(a)*d))
            if j:
                k=(j-1)*n+i;l=(j-1)*n+(i+1)%n
                f.append((k,k+n,l+n,l))
    f+=[list(range(n)),list(reversed(range(len(v)-n,len(v))))]
    part(x,y,z,v,f,c,r)
def ball(x,y,z,w,h,d,c,n=8,r=0):
    rings(x,y,z,[(sin(t)*h/2,cos(t)*w/2,cos(t)*d/2) for t in [-1.48,-.88,-.29,.29,.88,1.48]],c,n,r)
def cyl(x,y,z,w,h,c,n=10,r=0): rings(x,y,z,[(-h/2,w/2,w/2),(h/2,w/2,w/2)],c,n,r)
def save(name):
    verts=[];faces=[];mats=[];ids=[]
    with (root/'Assets/Resources/Models'/(name+'.bytes')).open('wb') as file:
        file.write(struct.pack('<i',len(shapes)))
        for v,col in shapes:
            a,c=(int(col[0]),col[1:]) if len(col)==7 else (0,col)
            rgb=bytes.fromhex(c)
            file.write(bytes([len(v),*rgb,a]))
            if col not in materials:
                m=bpy.data.materials.new(col)
                m.diffuse_color=tuple((k/255)**2.2 for k in rgb)+(1,)
                if a==9:
                    m.use_nodes=True;bs=m.node_tree.nodes.get('Principled BSDF')
                    bs.inputs['Emission Color'].default_value=m.diffuse_color
                    bs.inputs['Emission Strength'].default_value=2
                materials[col]=m
            if col not in mats:mats.append(col)
            ids.append(mats.index(col))
            faces.append(list(range(len(verts),len(verts)+len(v))))
            for p in v:
                file.write(struct.pack('<fff',*p))
                verts.append((p.x,-p.z,p.y))
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(verts,[],faces)
    for m in mats:mesh.materials.append(materials[m])
    for f,i in zip(mesh.polygons,ids):f.material_index=i
    obj=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(obj)
    obj.location=(len(bpy.data.objects)%6*12,len(bpy.data.objects)//6*11,0)
    shapes.clear()
skin,hair,iris,coat,shoe,trim='1F0BD99','232263B','3448684','4425379','5F9E4BF','6CB7663'
ink='261E36';ivory='FFF1D7';metal='343149';wood='A76145';gold='9FFA963';glass='38415D'
for k in range(2):
    rings(0,0,0,[(-.096,.022,.07),(-.054,.118,.127),(.024,.162,.153),(.145,.168,.152),(.21,.113,.115),(.24,.064,.06)],skin,16)
    for s in (-1,1):
        ball(s*.158,.034,0,.052,.08,.044,skin)
        ball(s*.069,.032,.137,.073,.075-k*.02,.021,'FFFCF3')
        ball(s*.068,.033,.148,.048,.066-k*.019,.013,ink)
        ball(s*.068,.028,.154,.037,.046-k*.013,.01,iris)
        ball(s*.067,.038,.16,.021,.038-k*.01,.005,ink)
        ball(s*.061,.045,.164,.012,.013,.004,ivory,6)
        box(s*.072,.061-k*.009,.151,.079,.011,.009,ink,.095*s)
        box(s*.071,.095,.145,.069,.008,.01,hair,-.10*s)
        ball(s*.096,-.008,.121,.047,.015,.012,'EE9283',6)
        box(.011*s,-.043,.13,.024,.005,.006,'A4524E',s*.14)
    save('Face'+str(k))
for k in range(3):
    ball(0,.149,-.034,.396,.308,.349,hair,12)
    ball(0,.065,-.094,.347,.31,.251,hair)
    for s in [-1,1]:
        ball(.16*s,.096,.052,.073,.24+k*.049,.158,hair,8,s*.116)
        if k==1:ball(.128*s,-.071,-.122,.145,.52,.17,hair,8,s*.14)
    if k==2:
        ball(0,.212,-.21,.162,.174,.189,trim)
        ball(0,.042,-.252,.212,.514,.174,hair,9,(.31,0,0))
    for j in range(7):
        x=(j-3)*.043
        rings(x,.176,.153-abs(x)*.33,[(-.093-rng.random()*.052,.003,.005),(-.024,.047,.031),(.055,.052,.047),(.093,.027,.017)],hair,7,.37 if j>2 else -.29)
    save('Hair'+str(k))
for k in range(2):
    cyl(0,.495,0,.124,.192,skin)
    rings(0,0,0,[(-.025,.189,.137),(.08,.183,.129),(.213,.15+k*.026,.111),(.405,.193+k*.018,.118),(.468,.133,.096)],coat)
    if not k:rings(0,0,0,[(-.157,.235,.168),(.081,.168,.113)],ink,14)
    box(0,.231,.118,.016,.456,.02,trim)
    cyl(0,.462,0,.288,.071,trim)
    ball(0,.44,-.105,.348,.198,.192,coat)
    for s in (-1,1):box(.122*s,.098,.102,.095,.016,.022,trim,.39*s)
    save('Body'+str(k))
for k in range(2):
    rings(0,0,0,[(-.49,.056,.06),(-.3,.067,.074),(-.06,.079,.087),(.037,.086,.095)],coat)
    cyl(0,-.475,0,.128,.049,trim)
    ball(0,-.555,.012,.098,.169,.105,skin)
    save('Arm'+str(k))
rings(0,0,0,[(-.401,.067,.069),(-.36,.081,.081),(-.036,.091,.096),(.047,.082,.089)],ink)
save('Thigh')
rings(0,0,0,[(-.349,.057,.058),(-.185,.073,.078),(.033,.073,.077)],'38304B')
ball(0,-.378,.043,.147,.136,.243,shoe)
box(0,-.425,.037,.14,.033,.203,'EADFD6')
for j in range(3):box(0,-.325+j*.007,.108-j*.024,.091,.012,.013,trim)
save('Shin')
for s in [-1,1]:
    ball(s*.076,.04,.17,.122,.12,.021,ink)
    ball(s*.076,.04,.182,.097,.098,.012,'825371')
    box(s*.141,.04,.104,.018,.014,.14,ink)
box(0,.04,.169,.065,.016,.012,ink);save('Glasses')
ball(0,.21,-.005,.422,.224,.409,trim,14);ball(0,.166,.162,.369,.038,.246,trim)
save('Cap')
for k in range(3):
    fur=['E7A456','EEE0C5','9983B6'][k]
    ball(0,.257,0,.294,.289,.508,fur)
    ball(0,.393,.221,.359,.319,.313,fur)
    ball(0,.352,.35,.144,.095,.065,ivory)
    ball(0,.379,.385,.045,.031,.021,ink)
    for s in [-1,1]:
        ball(s*.071,.421,.356,.033,.048,.021,ink,6)
        if k==1:ball(s*.166,.398,.178,.081,.25,.211,wood)
        else:rings(s*.099,.523,.209,[(-.064,.076,.063),(.111,.003,.008)],fur,6,.22*-s)
        for z in [-.129,.129]:ball(s*.087,.118,z,.106,.227,.118,fur,6)
    cyl(0,.32,.142,.292,.051,trim)
    ball(0,.356,-.265,.079,.377,.079,fur,6,(-.49,0,0));save('Pet'+str(k))
box(0,0,0,1,1,1,'4FFFFFF');save('Cube')
for i in range(4):
    box(0,1.3,0,.24,2.6,.26,'71483E')
    for s in (-1,1):cyl(.452*s,2.24,0,.173,1.41,wood,6,-s*.73)
    for j in range(24):
        a=j*2.4;d=rng.uniform(.51,1.56);y=4.52-d*.81+rng.uniform(-.52,.46)
        ball(d*cos(a),y,d*sin(a),1.69,1.57,1.36,rng.choice([['DB8194','FFB0AE','FBC1B4'],['326456','53805B','8BAB60'],['BD483F','FD9952','EEBE54'],['9BAABF','E2ECED','ADCBE7']][i]),5)
    save('Tree'+str(i))
for s in [-1,1]:
    box(.86*s,.269,0,.078,.532,.56,metal);box(.86*s,.74,.247,.078,.58,.06,metal)
for j in range(4):box(0,.517,j*.14-.21,2,.057,.123,wood)
for j in range(3):box(0,.66+j*.153,.252,2,.123,.05,wood)
save('Bench')
cyl(0,2,0,.099,4,metal);cyl(0,.32,0,.22,.64,metal)
for s in [-1,1]:
    box(s*.31,4,0,.655,.086,.12,metal)
    cyl(s*.573,3.826,0,.32,.264,gold)
    cyl(s*.573,4,0,.463,.09,metal)
save('Lamp')
for k in range(3):
    bus=k==2
    d=7.9 if bus else 3.95;w=2.37 if bus else 1.79;c=['9E4B71','FFB43D','4985AE'][k]
    box(0,.61,0,w,.64,d,c)
    box(0,1.58 if bus else 1.127,-.06,w*.919,1.33 if bus else .572,d-.29 if bus else 2.37,glass)
    box(0,2.289 if bus else 1.446,-.06,w*.947,.143,d-.24 if bus else 2.4,c)
    if k==1:box(0,1.609,0,.56,.203,.197,gold)
    if bus:box(0,2.054,3.76,1.6,.189,.138,'9FF9767')
    for s in [-1,1]:
        for j in range(7 if bus else 3):
            box(.459*w*s,1.562 if bus else 1.17,(j-3)*1.201 if bus else (j-1)*1.094,.078,1.35 if bus else .56,.092,c)
        for sign in [-1,1]:
            z=sign*d*.327
            cyl(w*.484*s,.335,z,.662,.204,ink,12,pi/2)
            cyl(w*.497*s+s*.092,.335,z,.382,.031,'B0ACC2',10,pi/2)
            box(w*.337*s,.717,d*.5*sign,.383,.159,.053,'9FFF2CC' if sign==1 else '9FF3638')
            box(0,.393,d*.502*sign,w*.834,.095,.047,metal)
        box(w*.501*s,.723,0,.032,.095,d*.944,ivory)
    save(['Car','Taxi','Bus'][k])
exec((root/'SourceArt/streets.py').read_text())
bpy.ops.wm.save_as_mainfile(filepath=str(root/'SourceArt'/'Sudirman.blend'),compress=True)

