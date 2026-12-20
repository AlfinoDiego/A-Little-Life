"""Blender product illustration made from the same meshes. Not a Unity screenshot."""
import bpy,math,pathlib
from mathutils import Vector
root=pathlib.Path(__file__).resolve().parents[1]
bpy.ops.wm.open_mainfile(filepath=str(root/'SourceArt/Sudirman.blend'))
scene=bpy.context.scene
objects={o.name:o for o in scene.objects}
for o in objects.values():o.hide_render=True
def place(name,x,y,z,yaw=0):
    o=objects[name].copy();scene.collection.objects.link(o);o.hide_render=False
    o.location=(x,-z,y);o.rotation_euler.z=math.radians(yaw);return o
def cube(x,y,z,w,h,d,col,rough=.26):
    o=place('Cube',x,y,z);o.scale=(w,d,h);o.data=o.data.copy()
    m=bpy.data.materials.new(col);m.use_nodes=True;b=m.node_tree.nodes.get('Principled BSDF')
    b.inputs['Base Color'].default_value=tuple((a/255)**2.2 for a in bytes.fromhex(col))+(1,)
    b.inputs['Roughness'].default_value=rough
    o.data.materials[0]=m
def light(x,y,z,c,e,size):
    d=bpy.data.lights.new('Lamp','POINT');d.energy=e;d.color=c;d.shadow_soft_size=size
    l=bpy.data.objects.new('Lamp',d);scene.collection.objects.link(l);l.location=(x,-z,y)
def title(word,x,z,side):
    bpy.ops.object.text_add(location=(x,-z,3.63),rotation=(math.pi/2,0,side*math.pi/2))
    t=bpy.context.object;t.data.align_x='CENTER';t.data.align_y='CENTER';t.data.body=word;t.data.size=.863;t.data.extrude=.009
    t.data.materials.append(bpy.data.materials['9FFA963'])
def hero(x,z,yaw,style):
    def put(n,a,b,c=0):
        co=math.cos(math.radians(yaw));si=math.sin(math.radians(yaw))
        return place(n,x+a*co+c*si,b,z+c*co-a*si,yaw)
    put('Body'+str(style%2),0,.84)
    put('Hair'+str(style%3),0,1.474,.014);put('Face0',0,1.474,.014)
    for s in [-1,1]:
        put('Arm0',s*.212,1.228);put('Thigh',s*.097,.84);put('Shin',s*.097,.458)
for side in [-1,1]:
    for i in range(-2,4):
        place('Shop'+str((i+1 if side==-1 else i+3)%5),11*side,0,10*i,-side*90)
        if side==-1:title(['Maison Roti','Kopi Riviera','Mini Mart','Buku Sore','Florista'][i+1],-10.633,i*10,1)
        place('Lamp',5.14*side,0,i*10);place('Tree1',5.37*side,0,i*10+4.11)
        light(5.18*side,3.51,i*10,(1,.53,.223),340,1.1)
        light(9.68*side,2.51,i*10,(1,.466,.183),750,1.41)
        light(9.68*side,2.4,i*10+3,(1,.567,.268),340,.911)
for i in range(-4,4):place('Tower'+str(i%4),i*11,0,52+abs(i))
cube(0,-.065,0,22,.106,90,'706677',.146);cube(0,-.022,0,9.8,.043,90,'43405A',.112)
for j in range(-5,6):cube(j*.864,.011,-5,.467,.012,2.84,'D7CFC6')
place('Taxi',-2.37,0,-4,180);place('Bus',2.37,0,7);place('Car',2.37,0,-8);place('Bench',-5.61,0,-7,-90)
for i in [-1,1]:light(-2.37+.59*i,.677,-6.16,(1,.71,.36),84,.234)
hero(-7.62,-12,163,0);place('Pet0',-6.82,0,-12.12,177)
for i in range(7):hero(-7.43+(i%3-1)*1.41,-7+i*3.7,i*69,i)
light(-7.15,2.91,-13.54,(.86,.807,1),247,1.43);light(-6.33,3,-11,(1,.493,.26),148,.72)
scene.world=bpy.data.worlds.new('Senja');scene.world.color=(.122,.119,.258)
bpy.ops.object.camera_add(location=(-6.23,16.42,1.34));cam=bpy.context.object
cam.rotation_euler=(Vector(( -5.97,4,.88))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.lens=32
scene.camera=cam;scene.render.engine='CYCLES';scene.cycles.samples=46;scene.cycles.use_denoising=False;scene.cycles.max_bounces=4
scene.render.resolution_x=1440;scene.render.resolution_y=810;scene.render.resolution_percentage=100
scene.render.filepath=str(root/'Pratinjau-Blender.png')
bpy.ops.render.render(write_still=True)
