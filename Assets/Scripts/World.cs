using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using U=UnityEngine.Object;

namespace Senja {
public static class Art {
    public static Color C(string code){ColorUtility.TryParseHtmlString("#"+code,out var c);return c;}
    public static readonly string[][] Palette={
        new[]{"F2BE96","BF815B","77442F","F8D8BB","955943"},new[]{"322636","99533A","E2B67D","947198","242237"},
        new[]{"448787","663927","6682B2","9A5687"},new[]{"425379","E07161","3D806B","D9B079","A267A9","28293F","F8DB92"},
        new[]{"FFF1D2","E27855","242334","77E4CC"},new[]{"E49363","FFCC62","7BD6CF","FF7B99"}
    };
    public static readonly int[] Counts={2,5,3,5,2,4,3,7,4,3,4};
    static int[] colorIndex={1,3,5,7,8,10};
    public static Transform Node(string name,Transform p,Vector3 at,float yaw=0){
        var t=new GameObject(name).transform;t.SetParent(p,false);t.localPosition=at;t.localRotation=Quaternion.Euler(0,yaw,0);return t;
    }
    static Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
    static Dictionary<string,Material> mats=new Dictionary<string,Material>();
    static Mesh MeshFor(string id,int[] style){
        string key=id;
        if(style!=null){
            if(id.StartsWith("Face"))key+="_"+style[1]+style[3]+style[5];
            else if(id.StartsWith("Hair"))key+="_"+style[3]+style[10];
            else if(id=="Shin")key+="_"+style[8]+style[10];
            else key+="_"+style[1]+style[7]+style[10];
        }
        if(meshes.TryGetValue(key,out var old)&&old)return old;
        var m=new Mesh{name=id};
        var v=new List<Vector3>();var colors=new List<Color32>();var indices=new List<int>();
        using(var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Models/"+id).bytes))){
            int count=r.ReadInt32();
            for(int i=0;i<count;i++){
                int n=r.ReadByte(),start=v.Count;
                var col=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),0);
                int kind=r.ReadByte();
                if(kind==9)col.a=255;
                if(style!=null&&kind>=1&&kind<=6){
                    col=C(Palette[kind-1][style[colorIndex[kind-1]]]);col.a=0;
                }
                for(int j=0;j<n;j++){
                    v.Add(new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()));colors.Add(col);
                    if(j>=2){indices.Add(start);indices.Add(start+j-1);indices.Add(start+j);}
                }
            }
        }
        m.SetVertices(v);m.SetColors(colors);m.SetTriangles(indices,0);m.RecalculateNormals();m.RecalculateBounds();
        meshes[key]=m;return m;
    }
    public static Transform Model(string id,Transform parent,Vector3 pos,float yaw=0,int[] style=null,string color="FFFFFF",int surface=0){
        var t=Node(id,parent,pos,yaw);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=MeshFor(id,style);
        string k=color+surface;
        if(!mats.TryGetValue(k,out var mat)||!mat){
            mat=new Material(Resources.Load<Shader>("Sudirman")){enableInstancing=true};
            mat.SetColor("_Base",C(color));mat.SetFloat("_SurfaceKind",surface);mats[k]=mat;
        }
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        return t;
    }
    public static Transform Box(Transform p,Vector3 at,Vector3 size,string color,int surface=0){
        var t=Model("Cube",p,at,0,null,color,surface);t.localScale=size;return t;
    }
    static Material signage;
    static void RefreshGlyphs(Font f){
        if(signage&&f.name=="Kota")signage.mainTexture=f.material.mainTexture;
    }
    public static void Sign(Transform p,Vector3 at,float angle,string str,float size){
        var obj=Node(str,p,at,angle);var tm=obj.gameObject.AddComponent<TextMesh>();
        tm.font=Resources.Load<Font>("Kota");if(!signage){
            signage=new Material(Resources.Load<Shader>("Papan"));
            Font.textureRebuilt-=RefreshGlyphs;Font.textureRebuilt+=RefreshGlyphs;
        }
        tm.font.RequestCharactersInTexture("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz ",64);
        signage.mainTexture=tm.font.material.mainTexture;
        tm.GetComponent<MeshRenderer>().sharedMaterial=signage;
        tm.anchor=TextAnchor.MiddleCenter;tm.alignment=TextAlignment.Center;tm.fontSize=64;tm.characterSize=size/6.4f;tm.text=str;
        tm.color=C("FFF1B9");
    }
}
public class Walker {
    public Transform root,body,head;
    Transform[] limbs=new Transform[6];
    float phase;
    public Walker(Transform parent,int[] style,Vector3 pos){
        root=Art.Node("Warga",parent,pos);body=Art.Node("Pinggul",root,Vector3.up*.84f);
        root.localScale=Vector3.one*(style[6]==0?1:style[6]==1?.929f:1.085f);
        Art.Model("Body"+style[0],body,Vector3.zero,0,style);
        head=Art.Node("Kepala",body,new Vector3(0,.634f,.014f));
        Art.Model("Face"+style[4],head,Vector3.zero,0,style);
        Art.Model("Hair"+style[2],head,Vector3.zero,0,style);
        if(style[9]>0)Art.Model(style[9]==1?"Glasses":"Cap",head,Vector3.zero,0,style);
        for(int i=0;i<2;i++){
            int sign=i*2-1;
            limbs[i]=Art.Model("Thigh",body,new Vector3(.097f*sign,0,0));
            limbs[i+2]=Art.Model("Shin",limbs[i],Vector3.down*.382f,0,style);
            limbs[i+4]=Art.Model("Arm"+i,body,new Vector3(.212f*sign,.388f,0),0,style);
        }
    }
    public void Move(Vector3 v,bool sit=false){
        float f=Mathf.Min(1,v.magnitude*.52f);phase+=Time.deltaTime*(f>0?v.magnitude*3.8f:1.83f);
        if(f>.01f)root.rotation=Quaternion.Slerp(root.rotation,Quaternion.LookRotation(v),Time.deltaTime*13);
        body.localPosition=Vector3.up*(sit?.61f:.84f+Mathf.Sin(phase*2)*.023f*f);
        head.localRotation=Quaternion.Euler(Mathf.Sin(phase)*2,Mathf.Sin(phase*.6f)*3,0);
        for(int i=0;i<2;i++){
            float k=Mathf.Sin(phase+i*Mathf.PI)*f;
            limbs[i].localRotation=Quaternion.Euler(sit?-86:k*33,0,0);
            limbs[i+2].localRotation=Quaternion.Euler(sit?84:Mathf.Max(0,Mathf.Cos(phase+i*Mathf.PI))*43*f,0,0);
            limbs[i+4].localRotation=Quaternion.Euler(sit?-51:-k*28-3,0,i*10-5);
        }
    }
}
public class World {
    public static readonly Vector3[] Spot={
        new Vector3(-9,0,-10),new Vector3(-9,0,0),new Vector3(-9,0,10),new Vector3(-9,0,20),new Vector3(-9,0,30),
        new Vector3(9,0,-10),new Vector3(9,0,-20),new Vector3(9,0,0),new Vector3(15,0,28),new Vector3(0,0,37),
        new Vector3(-9,0,-20),new Vector3(-9,0,-30),new Vector3(9,0,10),new Vector3(9,0,-30),
        new Vector3(6,0,12),new Vector3(-9,0,36),new Vector3(-5.6f,0,5),new Vector3(9,0,18),new Vector3(9,0,34)};
    public Transform town,room,roof,pet;
    public Walker hero;
    public Walker[] people=new Walker[12];
    Transform[] cars=new Transform[8],trees=new Transform[10];
    Camera cam;
    Life s;
    int season=-1,lastPet=-2;
    public bool rooftop,sitting;
    public float pitch=10;
    ParticleSystem rain;
    public World(Life state,Camera camera){
        s=state;cam=camera;town=Art.Node("Sudirman",null,Vector3.zero);
        Art.Box(town,new Vector3(0,-.11f,0),new Vector3(22,.2f,79),"6D6170",1);
        Art.Box(town,new Vector3(0,-.055f,-2),new Vector3(9.8f,.1f,74),"34354F",1);
        Art.Box(town,new Vector3(17,-.12f,29.55f),new Vector3(14,.2f,19.9f),"558560");
        Art.Box(town,new Vector3(0,-.64f,92),new Vector3(230,.5f,105),"294282",2);
        for(int i=0;i<4;i++)Art.Model("Ferry",town,new Vector3(-39+i*26,-.27f,52+i%2*9),70);
        for(int i=-3;i<=3;i++){
            for(int side=-1;side<=1;side+=2){
                if(side>0&&i>=2)continue;
                int ix=Array.FindIndex(Spot,p=>p.x==side*9&&p.z==i*10);
                int variant=ix==0?0:ix==1?1:(ix+1)%5;
                var shop=Art.Model("Shop"+variant,town,new Vector3(side*11,0,i*10),-90*side);
                Art.Sign(shop,new Vector3(0,3.638f,.359f),180,Life.Places[ix],.746f);
            }
        }
        foreach(int i in new[]{17,18}){
            var shop=Art.Model("Shop"+(i==17?2:4),town,new Vector3(16,0,i==17?19.6f:35.2f),i==17?0:180);
            Art.Sign(shop,new Vector3(0,3.64f,.36f),180,Life.Places[i],.7f);
            Spot[i]=new Vector3(16,0,i==17?21.3f:33.7f);
        }
        for(int i=-4;i<=4;i++)for(int sign=-1;sign<=1;sign+=2){
            Art.Model("Tower"+((i+6+sign)%4),town,new Vector3(sign*(29+(i%2)*3),0,i*11));
            Art.Model("Tower"+((i+5-sign)%4),town,new Vector3(i*11,0,sign<0?-49:77));
        }
        for(int i=-7;i<=7;i++)Art.Box(town,new Vector3(0,.007f,i*4.8f),new Vector3(.084f,.011f,2.28f),"F4CF92");
        for(int i=-1;i<=1;i++)for(int j=-5;j<=5;j++)Art.Box(town,new Vector3(j*.864f,.011f,20*i-5),new Vector3(.467f,.012f,2.84f),"D7CFC6");
        for(int i=-3;i<=3;i++)foreach(int sign in new[]{1,-1}){
            Art.Model("Lamp",town,new Vector3(5.14f*sign,0,i*10));
            if(i%2!=0)Art.Model("Bench",town,new Vector3(5.61f*sign,0,i*10+3),sign*90);
        }
        Art.Model("Bench",town,Spot[16],-90);
        Art.Model("Bench",town,new Vector3(1,0,38),180);
        Art.Model("Bench",town,new Vector3(17,0,26),90);
        for(int i=0;i<3;i++)Art.Box(town,new Vector3(-5.5f,2.28f-i*.51f,6),new Vector3(.13f,.48f,.97f),new[]{"DF6D69","EFC567","41DCA2"}[i]);
        for(int i=0;i<2;i++)Art.Box(town,new Vector3(0,.52f+i*.51f,39.27f),new Vector3(47,.075f,.073f),"475263");
        for(int i=-10;i<=22;i+=2)Art.Box(town,new Vector3(i,.528f,39.27f),new Vector3(.081f,1.061f,.081f),"475263");
        roof=Art.Node("Atap",town,new Vector3(15,31,10));
        Art.Box(roof,Vector3.down*.12f,new Vector3(8,.22f,9),"776889");
        Art.Model("Bench",roof,new Vector3(1,0,2),180);
        for(int i=0;i<8;i++)cars[i]=Art.Model(i%4==0?"Bus":i%3==0?"Taxi":"Car",town,new Vector3(i%2==0?2.37f:-2.37f,0,i/2*21-38),i%2==0?0:180);
        for(int i=0;i<people.Length;i++){
            var r=s.people[i];var style=new[]{i%2,i%5,i%3,i*2%5,i%2,i%4,i%3,(i+2)%6,i%4,i%3,i%4};
            people[i]=new Walker(town,style,Spot[r.Destination(s.minute,s.Season,s.day)]+new Vector3(0,0,(i%5-2)*.74f));
        }
        rain=Art.Node("Gerimis",town,Vector3.up*10).gameObject.AddComponent<ParticleSystem>();rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=rain.main;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=950;main.startLifetime=1.1f;
        var shape=rain.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(16,16,.35f);rain.transform.rotation=Quaternion.Euler(90,0,0);
        var rr=rain.GetComponent<ParticleSystemRenderer>();rr.sharedMaterial=new Material(Resources.Load<Shader>("Gerimis"));
        RefreshPlayer();Room();Environment();
    }
    public void RefreshPlayer(){
        Vector3 position=hero==null?new Vector3(s.x,0,s.z):hero.root.position;
        if(hero!=null)U.Destroy(hero.root.gameObject);
        hero=new Walker(null,s.style,position);
    }
    public void Room(){
        if(room)U.Destroy(room.gameObject);
        room=Art.Node("Rumah",null,new Vector3(0,0,-132));
        int w=8+s.home;
        Art.Box(room,Vector3.down*.108f,new Vector3(w,.2f,8),"BE8665");
        Art.Box(room,new Vector3(0,1.86f,4),new Vector3(w,3.76f,.15f),new[]{"E1AE8E","95B9AE","AE96C9","F2C587"}[s.home]);
        for(int i=0;i<2;i++)Art.Box(room,new Vector3((i-.5f)*w,1.41f,0),new Vector3(.1f,2.88f,8),"B6949B");
        Art.Box(room,new Vector3(0,2.1f,3.85f),new Vector3(3.7f,1.86f,.107f),"4D5079");
        for(int i=-1;i<=1;i++)Art.Box(room,new Vector3(i*1.22f,2.1f,3.74f),new Vector3(.08f,1.86f,.08f),"E3B892");
        for(int i=0;i<s.furniture.Length;i++){
            int slot=s.furniture[i]-1;
            if(slot>=0)Art.Model("Item"+i,room,new Vector3((slot%4-1.5f)*1.82f,0,2.68f-slot/4*2.23f));
        }
        room.gameObject.SetActive(s.indoors);town.gameObject.SetActive(!s.indoors);
        if(s.indoors)hero.root.position=room.position+Vector3.back*2.74f;
        else if(!rooftop)hero.root.position=new Vector3(s.x,0,s.z);
    }
    public void Environment(){
        if(season!=s.Season){
            season=s.Season;
            for(int i=0;i<trees.Length;i++){
                if(trees[i])U.Destroy(trees[i].gameObject);
                trees[i]=Art.Model("Tree"+season,town,i<6?new Vector3(i%2==0?-5.6f:5.6f,0,i*11-28):new Vector3(12+((i-6)%2)*8,0,i<8?24:31));
            }
        }
        if(lastPet!=s.pet){
            if(pet)U.Destroy(pet.gameObject);lastPet=s.pet;
            if(s.pet>=0)pet=Art.Model("Pet"+s.pet,null,hero.root.position);
        }
        bool wet=s.weather==1&&!s.indoors;
        if(wet&&(!rain.isPlaying||snow!=(season==3))){
            snow=season==3;
            var main=rain.main;main.startSpeed=snow?2.1f:14;main.startSize=snow?.062f:.026f;main.startLifetime=snow?5:1.16f;
            main.startColor=new Color(.81f,.87f,1,.51f);
            var em=rain.emission;em.rateOverTime=(snow?65:220)*(s.quality+1);
            var rr=rain.GetComponent<ParticleSystemRenderer>();rr.renderMode=snow?ParticleSystemRenderMode.Billboard:ParticleSystemRenderMode.Stretch;rr.lengthScale=5;
            rain.Play();
        }
        if(!wet&&rain.isPlaying)rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        float sun=s.indoors?1:Mathf.Clamp01(Mathf.Min((s.minute-320)/90f,(1120-s.minute)/100f));
        var sky=Color.Lerp(Art.C("363660"),Art.C("8FCDEE"),sun);
        if(s.minute>=990&&s.minute<1100&&!s.indoors)sky=Color.Lerp(sky,Art.C("FD9072"),.58f);
        cam.backgroundColor=sky;var linear=sky.linear;
        Shader.SetGlobalVector("_SkyTone",new Vector4(linear.r,linear.g,linear.b,sun));
        Shader.SetGlobalVector("_Sunset",new Vector4(wet?1:0,s.indoors?0:s.weather==2?.00076f:.000155f,0,0));
    }
    bool snow;
    public static Vector3 Limit(Vector3 p){
        p.z=Mathf.Clamp(p.z,-35,38.6f);p.x=Mathf.Clamp(p.x,-10.37f,p.z>=20.25f&&p.z<=34.64f?22:10.37f);return p;
    }
    public void Tick(Vector2 input,bool run,bool preview,bool freeze){
        var h=hero.root;float dt=Mathf.Min(Time.deltaTime,.067f);
        if(!freeze&&input.sqrMagnitude>.001f)sitting=false;
        var v=Quaternion.Euler(0,s.indoors?0:s.yaw,0)*new Vector3(input.x,0,input.y)*(run&&s.needs[2]>5?4.9f:2.42f);
        Vector3 p=h.position+v*dt;
        if(s.indoors)p=room.position+new Vector3(Mathf.Clamp(p.x,-3.4f,3.4f),0,Mathf.Clamp(p.z-room.position.z,-3.5f,3.5f));
        else if(rooftop)p=roof.position+new Vector3(Mathf.Clamp(p.x-15,-3.6f,3.6f),0,Mathf.Clamp(p.z-10,-4,4));
        else {
            if(h.position.x>10.37f)p.z=Mathf.Clamp(p.z,20.25f,34.64f);
            p=Limit(p);
            if(!sitting){
                for(int i=0;i<trees.Length;i++){
                    var d=p-trees[i].position;
                    if(d.sqrMagnitude<.16f)p=trees[i].position+d.normalized*.4f;
                }
            }
            s.x=p.x;s.z=p.z;
        }
        h.position=p;hero.Move(v,sitting);
        if(preview){
            h.rotation=Quaternion.Euler(0,163,0);
            cam.transform.position=p+new Vector3(.65f,1.24f,2.39f);
            cam.transform.LookAt(p+new Vector3(.65f,.964f,0));
        }else if(s.indoors){
            cam.transform.position=room.position+new Vector3(0,6,-7.4f);
            cam.transform.LookAt(room.position+Vector3.up*.4f);
        }else{
            var rot=Quaternion.Euler(pitch,s.yaw,0);
            var aim=p+Vector3.up*1.34f;
            var eye=aim-rot*Vector3.forward*4.4f;
            if(!rooftop){eye.x=Mathf.Clamp(eye.x,-10.69f,p.x>10.4f?22.5f:10.69f);eye.z=Mathf.Max(-38,eye.z);}
            cam.transform.position=eye;cam.transform.LookAt(aim);
        }
        if(pet){
            pet.gameObject.SetActive(s.indoors||s.walking);
            var target=p-h.right*.76f-h.forward*.59f;
            pet.position=Vector3.Distance(p,pet.position)>5?target:Vector3.Lerp(pet.position,target,dt*4.7f);
            pet.rotation=h.rotation;
        }
        if(freeze||s.indoors)return;
        rain.transform.position=p+Vector3.up*9;
        for(int i=0;i<cars.Length;i++){
            var car=cars[i];var a=car.position;int dir=i%2==0?1:-1;
            a.z+=dir*dt*6.2f;
            if(a.z*dir>39)a.z=-dir*43;
            car.position=a;
        }
        for(int i=0;i<people.Length;i++){
            var r=s.people[i];var t=people[i].root;var q=t.position;
            int dest=r.Destination(s.minute,s.Season,s.day);
            Vector3 target=Spot[dest]+new Vector3((i%3-1)*.69f,0,(i%5-2)*.97f);
            if(s.minute>=420&&s.minute<1320){
                float cycle=s.minute*.31f+i*2.46f;
                target.z+=.55f*Mathf.Sin(cycle);
                if(i%4==s.minute/25%4&&dest!=9&&dest!=8)target.z+=4.1f*Mathf.Sin(cycle*.23f);
            }
            target=Limit(target);
            if(target.x>10.4f&&q.x<=10.4f&&Mathf.Abs(q.z-target.z)>.11f)target.x=8;
            if(q.x>10.4f&&target.x<10.4f)target=new Vector3(9,0,q.z);
            if(q.x*target.x<0&&Mathf.Abs(q.x)>5.5f){
                float cross=Mathf.Clamp(Mathf.Round((q.z+5)/20)*20-5,-25,15);
                if(Mathf.Abs(q.z-cross)>.15f)target=new Vector3(Mathf.Sign(q.x)*6.3f,0,cross);
            }
            if(Mathf.Abs(q.x)<5.5f&&Mathf.Abs(target.x)>5.5f)target=new Vector3(Mathf.Sign(target.x)*6.1f,0,q.z);
            float distance=(p-q).sqrMagnitude;
            if(distance>(s.quality==0?900:2100)){t.gameObject.SetActive(false);t.position=Vector3.MoveTowards(q,target,dt*1.27f);continue;}
            t.gameObject.SetActive(true);t.position=Vector3.MoveTowards(q,target,dt*(1.09f+.068f*(i%5)));
            if(distance<480||Time.frameCount%6==0)people[i].Move((t.position-q)/Mathf.Max(dt,.0001f));
            if(distance<4f&&(t.position-q).sqrMagnitude<.00001f&&distance>.001f)t.rotation=Quaternion.Slerp(t.rotation,Quaternion.LookRotation(p-q),dt*3);
        }
    }
}
}
