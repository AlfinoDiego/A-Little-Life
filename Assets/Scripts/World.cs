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
        if(id.StartsWith("Mansard")||id.StartsWith("Vitrine"))surface=7;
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
    static Material signage,grounding,sky;
    static Mesh disc;
    public static void Shadow(Transform parent,float w,float d){
        if(!grounding)grounding=new Material(Resources.Load<Shader>("Contact"));
        if(!disc)disc=new Mesh{vertices=new[]{new Vector3(-.5f,0,-.5f),new Vector3(-.5f,0,.5f),new Vector3(.5f,0,.5f),new Vector3(.5f,0,-.5f)},triangles=new[]{0,1,2,0,2,3}};
        var t=Node("Bayangan",parent,Vector3.up*.033f);t.localScale=new Vector3(w,1,d);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=disc;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=grounding;
    }
    public static Transform Sky(Transform parent){
        if(!sky)sky=new Material(Resources.Load<Shader>("Pesisir"));
        var t=Box(parent,Vector3.zero,Vector3.one*75,"FFFFFF");
        t.GetComponent<MeshRenderer>().sharedMaterial=sky;return t;
    }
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
    public Transform root,body,head,hair;
    Transform[] limbs=new Transform[8];
    float phase;
    public Walker(Transform parent,int[] style,Vector3 pos){
        root=Art.Node("Warga",parent,pos);body=Art.Node("Pinggul",root,Vector3.up*.84f);
        Art.Shadow(root,1.32f,.83f);
        root.localScale=Vector3.one*(style[6]==0?1:style[6]==1?.929f:1.085f);
        Art.Model("Body"+style[0],body,Vector3.zero,0,style);
        head=Art.Node("Kepala",body,new Vector3(0,.634f,.014f));
        Art.Model("Face"+style[4],head,Vector3.zero,0,style);
        hair=Art.Model("Hair"+style[2],head,Vector3.zero,0,style);
        if(style[9]>0)Art.Model(style[9]==1?"Glasses":"Cap",head,Vector3.zero,0,style);
        for(int i=0;i<2;i++){
            int sign=i*2-1;
            limbs[i]=Art.Model("Thigh",body,new Vector3(.097f*sign,0,0));
            limbs[i+2]=Art.Model("Shin",limbs[i],Vector3.down*.382f,0,style);
            limbs[i+4]=Art.Model("Sleeve",body,new Vector3(.212f*sign,.388f,0),0,style);
            limbs[i+6]=Art.Model("Forearm",limbs[i+4],Vector3.down*.282f,0,style);
        }
    }
    float stride,idle;
    public void Move(Vector3 v,bool sit=false){
        float dt=Mathf.Min(.07f,Time.deltaTime),speed=v.magnitude;
        float f=stride=Mathf.MoveTowards(stride,sit?0:Mathf.Clamp01(speed/1.65f),dt*7);
        float run=Mathf.InverseLerp(2.1f,5.4f,speed);
        if(speed>.04f)root.rotation=Quaternion.Slerp(root.rotation,Quaternion.LookRotation(v),1-Mathf.Exp(-dt*18));
        phase+=dt*Mathf.Lerp(4.35f,2.44f,run)*speed;idle+=dt*1.8f;
        float swing=Mathf.Sin(phase)*f;
        hair.localRotation=Quaternion.Euler((2.4f*f+run*2.2f)*Mathf.Sin(phase*2-.6f)+Mathf.Sin(idle)*.6f,0,-swing*2);
        hair.localPosition=Vector3.up*(.006f*f*Mathf.Sin(phase*2-.9f));
        body.localPosition=new Vector3(.023f*swing,sit?.58f:.836f+.005f*Mathf.Sin(idle)+f*(.031f*Mathf.Cos(phase*2)-.016f),0);
        body.localRotation=Quaternion.Euler(f*(3+run*10),swing*8,-swing*3);
        head.localRotation=Quaternion.Euler(-run*8+Mathf.Sin(idle)*1.4f,-swing*5+Mathf.Sin(idle*.38f)*3,0);
        for(int i=0;i<2;i++){
            float a=phase+i*Mathf.PI,k=Mathf.Sin(a)*f;
            float bend=Mathf.Max(0,Mathf.Cos(a))*f;
            limbs[i].localRotation=Quaternion.Euler(sit?-89:-k*(31+run*15)-bend*14-run*9,0,0);
            limbs[i+2].localRotation=Quaternion.Euler(sit?89:bend*(42+run*46),0,0);
            limbs[i+4].localRotation=Quaternion.Euler(sit?-34:k*(24+15*run)+run*16,0,i*10-5);
            limbs[i+6].localRotation=Quaternion.Euler(sit?-40:-8-f*16-run*52,0,0);
        }
    }
}
[Serializable] public class Piece {
    public string m,c;
    public float x,y,z,w,h,d,r,scale,sx,sz;
    public int t;
    public Vector3 At=>new Vector3(x,y,z);
    public bool Touch(Vector3 q,float pad){
        float dx=q.x-x,dz=q.z-z;
        if(Mathf.Abs(dx)+Mathf.Abs(dz)>w+d+pad*2)return false;
        float c=Mathf.Cos(r*Mathf.Deg2Rad),s=Mathf.Sin(r*Mathf.Deg2Rad);
        return Mathf.Abs(dx*c-dz*s)<w*.5f+pad && Mathf.Abs(dz*c+dx*s)<d*.5f+pad;
    }
}
[Serializable] public class Lot {
    public string name,flow;
    public float cx,cz,x,z,r,w,d,top;public int f;
    public int id,side,sx,sz;
    public bool door;
    public Piece[] parts,walls,seats;
    public Vector3 Center=>new Vector3(cx,0,cz);
}
[Serializable] public class PathStrip { public Piece[] points;public float w; }
[Serializable] public class District {public Lot[] lots;public Piece[] props,bounds,geo,shore;public PathStrip[] routes,paths;}
public class World {
    public static District plan;
    public static Vector3[] Spot;
    public Transform town,room,roof,pet;
    public Walker hero,clerk,guest;
    public Walker[] people=new Walker[12];
    Transform[] cars=new Transform[8];
    readonly List<Transform> trees=new List<Transform>();
    public readonly Transform[] furnishings=new Transform[17];
    readonly List<Piece> walls=new List<Piece>();
    readonly Transform[] headers=new Transform[23];
    readonly Transform[] shutters=new Transform[23];
    Camera cam;
    Transform skybox;
    Life s;
    int season=-1,lastPet=-2,current=-1;
    public int shop=-1;
    public bool rooftop,sitting;
    public float pitch=9;
    ParticleSystem rain;
    Vector3 vel;
    float boom=3.7f;
    static Vector3 XZ(float x,float z)=>new Vector3(x,0,z);
    public static bool Store(int k)=>k>=0&&k<plan.lots.Length&&plan.lots[k].door&&!(k>=10&&k<=13||k==21);
    readonly float[] travel=new float[8];
    static Vector3 RoutePosition(int i,float u){
        int j=(int)u;var points=plan.routes[i%2].points;
        return Vector3.Lerp(points[j].At,points[j+1].At,u-j);
    }
    void PlaceCar(int i){
        var car=cars[i];float u=travel[i];car.position=RoutePosition(i,u);
        var path=plan.routes[i%2].points;
        car.rotation=Quaternion.LookRotation((path[(int)u+1].At-path[(int)u].At)*(i%2==1?1:-1));
    }
    static int[] Style(int i)=>new[]{i%2,i%5,i%3,i*2%5,i%2,i%4,i%3,(i+2)%6,i%4,i%3,i%4};
    static Transform Draw(Piece o,Transform parent){
        if(!String.IsNullOrEmpty(o.m)){
            var node=Art.Model(o.m,parent,o.At,o.r);
            if(o.scale>0)node.localScale=new Vector3(o.sx>0?o.sx:o.scale,o.scale,o.sz>0?o.sz:o.scale);
            return node;
        }
        var box=Art.Box(parent,o.At,new Vector3(o.w,o.h,o.d),o.c,o.t);
        box.localRotation=Quaternion.Euler(0,o.r,0);return box;
    }
    public World(Life state,Camera camera){
        s=state;cam=camera;Shader.SetGlobalTexture("_RivieraMap",Resources.Load<Texture2D>("Surfaces"));
        plan=JsonUtility.FromJson<District>(Resources.Load<TextAsset>("District").text);
        Spot=plan.lots.Select(l=>XZ(l.x,l.z)).ToArray();
        town=Art.Node("Sudirman",null,Vector3.zero);skybox=Art.Sky(town);
        Art.Model("RivieraQuay",town,Vector3.zero,0,null,"FFFFFF",1);
        Art.Box(town,new Vector3(0,-1.21f,0),new Vector3(390,.1f,390),"385781",2);
        foreach(var a in plan.lots)if(a.door){
            var b=Art.Node(a.name,town,a.Center,a.r);
            b.localScale=new Vector3(a.w/14,1,a.d/13);
            Art.Model("Vitrine"+a.id%6,b,Vector3.zero);
            Art.Sign(b,new Vector3(0,3.825f,-6.88f),0,a.name,.75f);
            if(a.id==20)Art.Model("Concert",b,Vector3.up*4.24f).localScale=new Vector3(1.19f,1.05f,1.18f);
            else headers[a.id]=Art.Model("Mansard"+a.f,b,Vector3.up*(4.35f*(1-a.top)));
            if(headers[a.id])headers[a.id].localScale=new Vector3(1,a.top,1);
            shutters[a.id]=Art.Node("Etalase",b,Vector3.zero);
            var t=shutters[a.id];
            Art.Box(t,new Vector3(0,1.77f,0),new Vector3(13.71f,3.55f,11.48f),a.id%2==0?"A46B49":"523E47",3);
            for(int n=-2;n<=2;n++){
                if(n!=0)Art.Model(a.id==0?"Item4":a.id==4?"Item5":"Item6",t,new Vector3(n*2.49f,.65f,-6));
                Art.Box(t,new Vector3(n*2.56f,2.9f,-6.06f),new Vector3(1.87f,.103f,.22f),"FFD28B",6);
            }
        }
        foreach(var o in plan.geo)Draw(o,town);
        foreach(var o in plan.props)if(o.m!="Tree")Draw(o,town);
        roof=Art.Node("Atap",town,new Vector3(33,26,45));
        Art.Box(roof,Vector3.down*.12f,new Vector3(9,.22f,9),"776889");
        Art.Model("Bench",roof,new Vector3(1,0,2),180);
        for(int i=0;i<8;i++){
            travel[i]=(i*23+8)%178;
            cars[i]=Art.Model(i%4==0?"Shuttle":i%3==0?"Cab":"Sedan",town,Vector3.zero);
            PlaceCar(i);Art.Shadow(cars[i],i%4==0?3.2f:2.6f,i%4==0?9.7f:5.4f);
        }
        for(int i=0;i<people.Length;i++){
            var a=plan.lots[new[]{0,1,2,3,4,5,6,7,9,15,19,20}[i]];
            people[i]=new Walker(town,Style(i),XZ(a.sx,a.sz));
        }
        if(!Land(XZ(s.x,s.z))||!Free(XZ(s.x,s.z),plan.bounds,.26f)){s.x=-29.35f;s.z=-8.36f;}

        rain=Art.Node("Gerimis",town,Vector3.up*10).gameObject.AddComponent<ParticleSystem>();rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=rain.main;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=950;main.startLifetime=1.1f;
        var shape=rain.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(16,16,.35f);rain.transform.rotation=Quaternion.Euler(90,0,0);
        var rr=rain.GetComponent<ParticleSystemRenderer>();rr.sharedMaterial=new Material(Resources.Load<Shader>("Gerimis"));
        shop=s.indoors&&Store(s.visit)?s.visit:-1;RefreshPlayer();Room();Environment();
    }
    public void RefreshPlayer(){
        Vector3 position=hero==null?new Vector3(s.x,0,s.z):hero.root.position;
        if(hero!=null)U.Destroy(hero.root.gameObject);
        hero=new Walker(null,s.style,position);
    }
    public void Enter(int k){s.indoors=true;s.visit=shop=k;Room();}
    public void Leave(){
        if(current>=0){s.x=Spot[current].x;s.z=Spot[current].z;}
        s.visit=shop=-1;s.indoors=false;Room();
    }
    public Vector3 Local=>room.InverseTransformPoint(hero.root.position);
    public int Seat{
        get{
            if(shop<0)return -1;
            var seats=plan.lots[shop].seats;
            int at=-1;float best=1.32f;
            for(int i=0;i<seats.Length;i++){
                float d=Vector3.Distance(Local,seats[i].At);if(d<best){best=d;at=i;}
            }
            return at;
        }
    }
    public bool AtDesk=>Mathf.Abs(Local.x)<3.53f&&Local.z>.5f&&Local.z<3.1f;
    public string Hint=>Local.z< -5.34f?"Keluar":Seat>=0?(Seat==0?"Terisi":"Duduk"):AtDesk?"Kasir":"Layanan";
    public void Sit(int i){
        var seat=plan.lots[shop].seats[i];sitting=true;
        hero.root.position=room.TransformPoint(seat.At);
        hero.root.rotation=room.rotation*Quaternion.Euler(0,seat.r,0);
        s.yaw=hero.root.eulerAngles.y;
    }
    public Vector3 PlaceAt(int i){
        int slot=s.furniture[i]-1;
        return XZ((slot%4-1.5f)*2.83f+s.dx[i],4.48f-slot/4*2.86f+s.dz[i]);
    }
    Piece Footprint(int i,Vector3 a){
        float x=i==0?1.4f:i==2?1.54f:1.25f,z=i==0?2.17f:i==1||i==4?.58f:.95f;
        bool swap=s.turn[i]%2!=0;
        return new Piece{x=a.x,z=a.z,w=swap?z:x,d=swap?x:z};
    }
    public bool CanPlace(int i,Vector3 a){
        var r=Footprint(i,a);
        if(Mathf.Abs(a.x)+r.w/2>6.6f||Mathf.Abs(a.z)+r.d/2>6.2f||r.Touch(XZ(0,-4.5f),.91f))return false;
        if(i==7||i==15)return true;
        bool Blocks(Piece b)=>Mathf.Abs(a.x-b.x)<(r.w+b.w)/2+.025f&&Mathf.Abs(a.z-b.z)<(r.d+b.d)/2+.025f;
        foreach(var b in plan.lots[s.HomeId].walls)if(Blocks(b))return false;
        for(int j=0;j<17;j++)if(j!=i&&j!=7&&j!=15&&s.furniture[j]>0&&Blocks(Footprint(j,PlaceAt(j))))return false;
        return true;
    }
    public void Room(){
        if(current>=0){
            shutters[current].gameObject.SetActive(true);
            if(headers[current])headers[current].gameObject.SetActive(true);
        }
        if(room)U.Destroy(room.gameObject);
        current=s.indoors?(shop>=0?shop:s.HomeId):-1;
        walls.Clear();sitting=false;vel=Vector3.zero;
        room=Art.Node("Interior",null,Vector3.zero);
        if(!s.indoors){if(!rooftop)hero.root.position=XZ(s.x,s.z);return;}
        var a=plan.lots[current];shutters[current].gameObject.SetActive(false);
        bool elevated=current==12||current==21;
        room.position=a.Center+Vector3.up*(elevated?4.55f+3.2f*(s.floor-1):.038f);
        room.localScale=new Vector3(a.w/14,1,a.d/13);s.yaw=a.r;room.rotation=Quaternion.Euler(0,s.yaw,0);
        if(elevated){
            headers[current].gameObject.SetActive(false);
            // Glazed enclosure and a view over the actual street or waterfront
            for(int n=-1;n<=1;n+=2){
                Art.Box(room,new Vector3(n*6.88f,2.14f,0),new Vector3(.13f,4.31f,13),"A1938A",3);
                for(int j=-4;j<=4;j++)
                    Art.Box(room,new Vector3(j*1.56f,2.1f,6.37f*n),new Vector3(.068f,4.21f,.11f),"302D3C");
                Art.Box(room,new Vector3(0,.29f,6.38f*n),new Vector3(13.8f,.58f,.19f),"3F3544");
                Art.Box(room,new Vector3(0,1.38f,6.38f*n),new Vector3(13.8f,.068f,.075f),"BBA275");
            }
            Art.Box(room,new Vector3(0,1.32f,-6.27f),new Vector3(1.87f,2.64f,.1f),"534954",4);
            Art.Box(room,new Vector3(.65f,1.13f,-6.16f),new Vector3(.074f,.4f,.085f),"D7B479");
        }
        foreach(var b in a.parts)Draw(b,room);
        walls.AddRange(a.walls);
        if(shop>=0){
            Art.Sign(room,new Vector3(0,2.98f,6.01f),0,a.name,.77f);
            clerk=new Walker(room,Style(shop+1),Vector3.zero);
            clerk.root.localPosition=XZ(0,3.96f);clerk.root.localRotation=Quaternion.Euler(0,180,0);
            walls.Add(new Piece{x=0,z=3.96f,w=.57f,d=.57f});
            if(a.seats.Length>0){
                guest=new Walker(room,Style(shop+4),Vector3.zero);
                guest.root.localPosition=a.seats[0].At;guest.root.localRotation=Quaternion.Euler(0,a.seats[0].r,0);guest.Move(Vector3.zero,true);
            }
        }else for(int i=0;i<s.furniture.Length;i++){
            int slot=s.furniture[i]-1;if(slot<0)continue;
            var v=PlaceAt(i);
            furnishings[i]=Art.Model("Item"+i,room,v,s.turn[i]*90);
            if(i!=7&&i!=15)walls.Add(Footprint(i,v));
        }
        hero.root.position=room.TransformPoint(XZ(0,-4.53f));hero.root.rotation=room.rotation;
    }
    public void Environment(){
        if(season!=s.Season){
            season=s.Season;
            foreach(var t in trees)U.Destroy(t.gameObject);trees.Clear();
            foreach(var o in plan.props)if(o.m=="Tree")trees.Add(Art.Model("Tree"+season,town,o.At));
        }
        if(s.indoors&&shop<0&&s.HomeId!=current)Room();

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
        float sun=Mathf.Clamp01(Mathf.Min((s.minute-320)/90f,(1120-s.minute)/100f));
        var sky=Color.Lerp(Art.C("363660"),Art.C("8FCDEE"),sun);
        if(s.minute>=990&&s.minute<1100)sky=Color.Lerp(sky,Art.C("FD9072"),.58f);
        float angle=(s.minute-360)/720f*Mathf.PI;
        Shader.SetGlobalVector("_Sun",new Vector4(Mathf.Cos(angle),Mathf.Sin(angle),-.27f,0));
        cam.backgroundColor=sky;var linear=sky.linear;
        Shader.SetGlobalVector("_SkyTone",new Vector4(linear.r,linear.g,linear.b,sun));
        Shader.SetGlobalVector("_Sunset",new Vector4(wet?1:0,s.weather==2?.00076f:.000095f,s.indoors?1:0,0));
    }
    bool snow;
    public static Vector3 Limit(Vector3 p){
        p.z=Mathf.Clamp(p.z,-54,72);p.x=Mathf.Clamp(p.x,-56,71);return p;
    }
    static bool Land(Vector3 p){
        if(.894427f*p.x+.447214f*p.z>=72)return false;
        Vector3 q=Quaternion.Euler(0,44,0)*(p-XZ(39,-34));
        if(Mathf.Abs(q.x)<1.6f&&q.z> -14&&q.z<1)return true;
        for(int j=1;j<plan.shore.Length;j++){
            var a=plan.shore[j-1];var b=plan.shore[j];
            if(p.x<=b.x)return p.z>a.z+1.04f+(p.x-a.x)*(b.z-a.z)/(b.x-a.x);
        }
        return false;
    }
    static bool Free(Vector3 p,IList<Piece> list,float r){
        for(int i=0;i<list.Count;i++)if(list[i].Touch(p,r))return false;
        return true;
    }
    bool Pass(Vector3 p){
        if(rooftop)return Mathf.Abs(p.x-roof.position.x)<4&&Mathf.Abs(p.z-roof.position.z)<4;
        if(s.indoors){
            Vector3 q=room.InverseTransformPoint(p);
            return Mathf.Abs(q.x)<6.41f&&Mathf.Abs(q.z)<6.09f&&Free(q,walls,.25f);
        }
        if(!Land(p)||!Free(p,plan.bounds,.27f))return false;
        for(int i=0;i<cars.Length;i++){
            var d=cars[i].InverseTransformPoint(p);
            if(Mathf.Abs(d.x)<(i%4==0?1.44f:1.14f)&&Mathf.Abs(d.z)<(i%4==0?4.27f:2.29f))return false;
        }
        for(int i=0;i<people.Length;i++)if((people[i].root.position-p).sqrMagnitude<.325f)return false;
        return true;
    }
    static readonly int[] ux={0,1,1,1,0,-1,-1,-1},uz={1,1,0,-1,-1,-1,0,1};
    public static Vector3 Guide(Vector3 q,int k){
        int x=Mathf.Clamp(Mathf.RoundToInt(q.x),-56,71),z=Mathf.Clamp(Mathf.RoundToInt(q.z),-54,72);
        int d=plan.lots[k].flow[(z+54)*128+x+56]-'0';
        return d<0||d>7?Spot[k]:XZ(x+ux[d],z+uz[d]);
    }
    void Traffic(float dt,Vector3 p){
        for(int i=0;i<cars.Length;i++){
            var car=cars[i];int dir=i%2==0?-1:1;
            float len=i%4==0?5.46f:3.69f;
            bool Near(Vector3 pos){
                var local=car.InverseTransformPoint(pos);
                return local.z>=0&&local.z<len&&Mathf.Abs(local.x)<1.75f;
            }
            bool clear=s.indoors||rooftop||!Near(p);
            for(int j=0;clear&&j<people.Length;j++)clear=!Near(people[j].root.position);
            for(int j=i%2;clear&&j<8;j+=2)if(j!=i){
                if(Mathf.Repeat(dir*(travel[j]-travel[i]),178)<len+(j%4==0?4.45f:2.65f))clear=false;
            }
            if(clear){
                travel[i]=Mathf.Repeat(travel[i]+dir*dt*(Mathf.Abs(car.position.x)<16?4.25f:7.4f),178);
                PlaceCar(i);
            }
        }
        for(int i=0;i<people.Length;i++){
            var w=people[i];var q=w.root.position;
            int k=s.people[i].Destination(s.minute,s.Season,s.day);
            var dest=Guide(q,k);
            var delta=dest-q;
            Vector3 move=Vector3.ClampMagnitude(delta*2,1.12f+i%4*.07f);
            for(int j=-1;j<people.Length;j++){
                if(i==j||j<0&&s.indoors)continue;
                var diff=q-(j<0?p:people[j].root.position);float d=diff.magnitude;
                if(d<1.13f){
                    if(d<.001f)diff=XZ(i%2==0?.1f:-.1f,.1f);
                    move+=diff.normalized*(1.13f-d)*4.1f;
                    if(Vector3.Dot(diff,move)<0)move+=Vector3.Cross(Vector3.up,diff.normalized)*.68f;
                }
            }
            var n=Limit(q+Vector3.ClampMagnitude(move,1.72f)*dt);
            bool ok=Land(n)&&Free(n,plan.bounds,.245f);
            for(int j=-1;ok&&j<people.Length;j++)if(j!=i&&(j>=0||!s.indoors)){
                var other=j<0?p:people[j].root.position;
                if((n-other).sqrMagnitude<.37f&&(n-other).sqrMagnitude<(q-other).sqrMagnitude)ok=false;
            }
            for(int j=0;j<cars.Length;j++){
                var rel=cars[j].InverseTransformPoint(n);
                if(Mathf.Abs(rel.x)<(j%4==0?1.43f:1.16f)&&Mathf.Abs(rel.z)<(j%4==0?4.27f:2.27f))ok=false;
            }
            if(!ok)n=q;
            w.root.position=n;
            if((p-q).sqrMagnitude<1500)w.Move((n-q)/Mathf.Max(.001f,dt));
        }
    }
    public void Tick(Vector2 input,bool run,bool preview,bool freeze){
        var h=hero.root;float dt=Mathf.Min(Time.deltaTime,.067f);
        if(!freeze&&input.sqrMagnitude>.01f&&sitting){
            if(shop>=0){
                Vector3 stand=Local;
                for(int j=1;j<=10;j++){
                    Vector3 v=Local+Vector3.right*(Local.x>0?-1:1)*(.42f+j*.15f);
                    if(Free(v,walls,.25f)){stand=v;break;}
                }
                h.position=room.TransformPoint(stand);
            }
            sitting=false;
        }
        var wish=Quaternion.Euler(0,s.yaw,0)*new Vector3(input.x,0,input.y)*(run&&s.needs[2]>5&&!s.indoors?5.45f:2.18f);
        vel=freeze?Vector3.zero:Vector3.MoveTowards(vel,wish,dt*(input.sqrMagnitude>.02f?19:25));
        var old=h.position;var p=old;
        int steps=Mathf.Max(1,Mathf.CeilToInt(dt*vel.magnitude/.11f));
        for(int i=0;i<steps;i++){
            var n=p+vel*(dt/steps);
            if(!rooftop&&!s.indoors)n=Limit(n);
            if(Pass(new Vector3(n.x,p.y,p.z)))p.x=n.x;
            if(Pass(new Vector3(p.x,p.y,n.z)))p.z=n.z;
        }
        if(!s.indoors&&!rooftop){s.x=p.x;s.z=p.z;}
        h.position=p;hero.Move((p-old)/Mathf.Max(dt,.0001f),sitting);
        if(preview){
            h.rotation=Quaternion.Euler(0,163,0);
            cam.transform.position=p+new Vector3(.65f,1.24f,2.39f);
            cam.transform.LookAt(p+new Vector3(.65f,.964f,0));
        }else{
            var rot=Quaternion.Euler(pitch,s.yaw,0);var aim=p+Vector3.up*(sitting?1.09f:1.36f);
            var forward=rot*Vector3.forward;
            float length=s.indoors?3.15f:4.25f;
            for(float d=.15f;d<=length;d+=.105f){
                Vector3 v=aim-forward*d;
                var q=room.InverseTransformPoint(v);
                if(v.y<p.y+.17f||(s.indoors?(Mathf.Abs(q.x)>6.5f||Mathf.Abs(q.z)>6.18f||q.y>3.93f||q.y<1.48f&&!Free(q,walls,.18f)):!rooftop&&!Free(v,plan.bounds,.18f))){
                    length=Mathf.Max(.06f,d-.16f);break;
                }
            }
            boom=Mathf.Min(length,boom+dt*6.5f);
            cam.transform.SetPositionAndRotation(s.firstPerson?p+Vector3.up*(sitting?1.23f:1.55f):aim-forward*boom,rot);
            cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,56+Mathf.Clamp01((vel.magnitude-2)/3)*5,dt*6);
        }
        skybox.position=cam.transform.position;
        h.gameObject.SetActive(preview||(!s.firstPerson&&boom>.63f));
        if(pet){
            pet.gameObject.SetActive(s.indoors||s.walking);
            var target=p-h.right*.76f-h.forward*.59f;
            pet.position=Vector3.Distance(p,pet.position)>5?target:Vector3.Lerp(pet.position,target,dt*4.7f);pet.rotation=h.rotation;
        }
        if(freeze)return;
        rain.transform.position=p+Vector3.up*9;
        Traffic(dt,p);
    }
}
}
