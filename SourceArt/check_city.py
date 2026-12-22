"""Blender location studies based on the shared District plan, with preview lighting."""
import pathlib,json,os
base=pathlib.Path(__file__).resolve().parent
exec((base/'preview.py').read_text().split('for side in [-1,1]:')[0])
with bpy.data.libraries.load(str(base/'Riviera.blend')) as (src,dest):dest.objects=src.objects
for obj in dest.objects:objects[obj.name]=obj
district=json.loads((root/'Assets/Resources/District.json').read_text())
def piece(obj,x=0,z=0,s=1):
    a=x+s*obj['x'];b=z+s*obj['z'];h=obj['y'];ang=0 if s==1 else 180
    if obj['m']:place('Tree1' if obj['m']=='Tree' else obj['m'],a,h,b,ang+obj['r'])
    else:cube(a,h,b,obj['w'],obj['h'],obj['d'],obj['c'],.52)
for obj in district['props']+district['geo']:
    piece(obj)
    if obj['m']=='Lamp':light(obj['x'],3.5,obj['z'],(1,.53,.27),520,.6)
for a in district['lots']:
    if not a['door']:continue
    k=a['id'];x=a['cx'];z=a['cz'];s=a['side']
    yaw=0 if s==1 else 180
    place('Vitrine'+str(k%6),x,0,z,yaw)
    if k==20:place('OperaShell',x,4,z,yaw)
    else:place('Mansard'+str(5 if k==12 else 4 if k==21 else k%4),x,0,z,yaw)
    for obj in a['parts']:piece(obj,x,z,s)
    bpy.ops.object.text_add(location=(x,-z+s*6.84,3.82),rotation=(math.pi/2,0,math.pi if s==1 else 0))
    obj=bpy.context.object;obj.data.align_x='CENTER';obj.data.align_y='CENTER';obj.data.body=a['name'];obj.data.size=.77;obj.data.extrude=.016
    obj.data.materials.append(bpy.data.materials['9FFA963'])
    for i in [-4.7,0,4.7]:
        light(x+i,2.44,z-s*7.48,(1,.51,.18),185,.84)
        light(x+i,2.98,z-s*3.98,(1,.63,.38),245,.76)
        light(x+i,3,z+s*2.41,(1,.72,.48),315,1)
    if k in [0,1,3,19]:hero(x,z+s*3.96,180-yaw,k)
cube(0,-.065,10,150,.12,91,'887975',.29)
cube(0,-.46,-78,285,.1,86,'1A3E53',.12)
cube(0,-.018,0,148,.038,9.26,'383747',.18)
for i in [-1,1]:
    for j in range(21):
        x=j-10;u=min(1,abs(x)/12)
        high=4.62+4.12*(1-u*u*(3-2*u))
        cube(x,-.013,i*(high+4.58)*.5,1.001,.034,high-4.58,'383747',.19)
for x,z,m,r in [(-23,2.27,'Cab',90),(13,-2.27,'Shuttle',-90),(32,2.27,'Sedan',90),(-51,-2.3,'Sedan',-90)]:place(m,x,0,z,r)
for i in range(16):hero(-42+i*5.7,7.28+(i%3)*.42+(3 if i in (7,8) else 0),i*47,i)
for i in range(6):hero(-47+i*12,-9.11-i%3,47*i,i)
for i in range(5):
    a=i*math.pi*.4;light(math.cos(a)*2,1.31,math.sin(a)*2,(.38,.89,1),143,.52)
light(-4,3,13,(1,.49,.17),176,.61);light(-5,3,20,(.25,.56,1),126,.63)
scene.world=bpy.data.worlds.new('Senja');scene.world.color=(.25,.26,.47)
bpy.ops.object.light_add(type='SUN');sun=bpy.context.object;sun.data.energy=1.22;sun.data.angle=.38;sun.rotation_euler=(.4,-1.1,.26);sun.data.color=(1,.69,.51)
bpy.ops.object.camera_add();cam=bpy.context.object
scene.camera=cam;scene.render.engine='CYCLES';scene.cycles.samples=28;scene.cycles.use_denoising=False;scene.cycles.max_bounces=3
scene.render.resolution_x=1200;scene.render.resolution_y=675;scene.render.resolution_percentage=100
def shoot(name,origin,target,lens):
    if os.getenv("CITY_FAST"):
        if name not in os.environ["CITY_FAST"].split(','):return
        scene.cycles.samples=10;scene.cycles.max_bounces=2;scene.render.resolution_percentage=79
        for ob in scene.objects:
            if ob.type=='LIGHT' and ob.data.type=='POINT' and (ob.location-Vector(target)).length>19:ob.hide_render=True
            elif ob.type=='LIGHT':ob.hide_render=False
        for mat in bpy.data.materials:
            if mat.use_nodes:mat.cycles.emission_sampling='NONE'
    cam.location=origin;cam.rotation_euler=(Vector(target)-Vector(origin)).to_track_quat('-Z','Y').to_euler();cam.data.lens=lens
    scene.render.filepath=str(root/('Riviera-'+name+'.jpg'));scene.render.image_settings.file_format='JPEG';scene.render.image_settings.quality=93
    bpy.ops.render.render(write_still=True)
shoot('Piazza',(-11.5,7,3.45),(2,-8,3.45),24)
shoot('Cafe',(-11,16.3,1.61),(-17,22,1.32),18)
shoot('Melati',(-3.6,-9.82,1.63),(-4.4,-19,2.48),23)
shoot('Kota',(-45,98,102),(0,-8,3),33)

