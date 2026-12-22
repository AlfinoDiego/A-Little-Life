using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Button=UnityEngine.UIElements.Button;
using V=UnityEngine.UIElements.VisualElement;
using static Senja.Life;
namespace Senja {
public partial class CityGame:MonoBehaviour {
    Life s;
    World world;
    Camera cam;
    AudioSource song,noise,fx;
    readonly string[] tracks={"LampuKota","RotiPagi","Sakura","SelatBiru","Oktober","Salju","DiRumah","KartuPos"};
    string PathSave=>Path.Combine(Application.persistentDataPath,"sudirman.json");
    bool Load(){
        foreach(var f in new[]{PathSave,PathSave+".tmp",PathSave+".bak"}){
            try{if(File.Exists(f)){var state=JsonUtility.FromJson<Life>(File.ReadAllText(f));if(state.Valid()&&state.started){s=state;return true;}}}catch(Exception e){Debug.LogWarning(e.Message);}
        }
        s=new Life();return false;
    }
    void Save(){
        if(s==null||!s.started||editing)return;
        try{
            var f=PathSave;File.WriteAllText(f+".tmp",JsonUtility.ToJson(s));
            if(File.Exists(f)){
                bool valid=false;
                try{valid=JsonUtility.FromJson<Life>(File.ReadAllText(f)).Valid();}catch(ArgumentException){}
                if(valid)File.Copy(f,f+".bak",true);
                File.Delete(f);
            }
            File.Move(f+".tmp",f);
        }catch(Exception e){Toast("Gagal menyimpan. Periksa ruang perangkat.");Debug.LogWarning(e.Message);}
    }
    bool paused;
    void OnApplicationPause(bool pause){paused=pause;if(pause)Save();}
    void OnApplicationFocus(bool focused){if(!focused)Save();}
    void OnApplicationQuit(){Save();}
    AudioSource Source(){var a=gameObject.AddComponent<AudioSource>();a.playOnAwake=false;a.loop=true;return a;}
    void Sound(string n){fx.PlayOneShot(Resources.Load<AudioClip>("Audio/"+n),s.sound*.69f);}
    int current=-1;
    void Sync(){
        world.Environment();
        Application.targetFrameRate=s.quality==2?60:30;
        noise.volume=s.sound*(s.weather==1&&!s.indoors&&s.Season!=3?.29f:0);
        song.volume=s.music*.62f;
        int track=epilogue?7:s.track>=0?s.track:s.indoors?6:s.minute>1070||s.minute<330?0:s.minute<560?1:s.Season+2;
        if(current!=track){
            current=track;song.clip=Resources.Load<AudioClip>("Audio/"+tracks[current]);song.Play();
        }
        GraphicsTier();
    }
    partial void GraphicsTier();
    PanelSettings settings;
    V root,content,page,stick;
    Label timeLabel,goal,toast,bar;
    Button use;
    string ink="202339",mint="80E8CD",cream="FFF2D8",muted="B5C3DF",slate="353958";
    bool menu=true,editing,running,epilogue;
    float noteUntil,sim,elapsed,steps,mouseX,nextHud;
    int closest,npc,target=0,lookId=-1,joyId=-1;
    Vector2 origin,joy;
    float Scale=>Mathf.Min(Screen.safeArea.height/720,Screen.safeArea.width/1160);
    void Start(){
        Load();
        cam=Art.Node("Kamera",transform,Vector3.zero).gameObject.AddComponent<Camera>();
        cam.tag="MainCamera";cam.clearFlags=CameraClearFlags.SolidColor;cam.nearClipPlane=.035f;cam.farClipPlane=145;cam.fieldOfView=54;
        cam.gameObject.AddComponent<AudioListener>();
        world=new World(s,cam);
        song=Source();noise=Source();fx=Source();fx.loop=false;
        noise.clip=Resources.Load<AudioClip>("Audio/Gerimis");noise.Play();
        settings=ScriptableObject.CreateInstance<PanelSettings>();settings.scaleMode=PanelScaleMode.ConstantPixelSize;
        settings.themeStyleSheet=Resources.Load<ThemeStyleSheet>("Senja");
        var doc=gameObject.AddComponent<UIDocument>();doc.panelSettings=settings;
        root=doc.rootVisualElement;root.style.unityFont=Resources.Load<Font>("Kota");
        root.style.unityFontDefinition=FontDefinition.FromFont(Resources.Load<Font>("Kota"));
        Sync();Title();
    }
    void Update(){
        if(paused)return;
        if(movingItem>=0){EditPlacement();return;}
        float scale=Mathf.Max(.16f,Scale);
        if(Math.Abs(settings.scale-scale)>.001f)settings.scale=scale;
        var safe=Screen.safeArea;
        root.style.paddingLeft=safe.xMin/scale;root.style.paddingRight=(Screen.width-safe.xMax)/scale;
        root.style.paddingTop=(Screen.height-safe.yMax)/scale;root.style.paddingBottom=safe.yMin/scale;
        if(toast!=null&&Time.unscaledTime>noteUntil)toast.style.display=DisplayStyle.None;
        if(mini){MiniTick();return;}
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(editing)CancelEdit();else if(menu&&s.started)Hud();else if(!menu)Phone();else Title();
        }
        if(menu){world.Tick(Vector2.zero,false,editing||!s.started,true);return;}
        Vector2 input=new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
        if(Input.GetKey(KeyCode.LeftArrow))s.yaw-=90*Time.deltaTime;
        if(Input.GetKey(KeyCode.RightArrow))s.yaw+=90*Time.deltaTime;
        if(Input.GetMouseButton(1)&&!Input.GetMouseButtonDown(1))s.yaw+=(Input.mousePosition.x-mouseX)*.25f/scale;
        mouseX=Input.mousePosition.x;
        for(int i=0;i<Input.touchCount;i++){
            var t=Input.GetTouch(i);
            if(t.phase==TouchPhase.Began){
                if(t.position.x<Screen.width*.38f&&t.position.y<Screen.height*.55f){joyId=t.fingerId;origin=t.position;}
                else if(t.position.x>Screen.width*.39f&&t.position.y<Screen.height*.78f)lookId=t.fingerId;
            }
            if(t.fingerId==joyId)joy=Vector2.ClampMagnitude((t.position-origin)/(62*scale),1);
            if(t.fingerId==lookId){
                s.yaw+=t.deltaPosition.x*s.sensitivity*.21f/scale;world.pitch=Mathf.Clamp(world.pitch-t.deltaPosition.y*s.sensitivity*.14f/scale,-28,60);
            }
            if(t.phase==TouchPhase.Canceled||t.phase==TouchPhase.Ended){
                if(t.fingerId==joyId){joyId=-1;joy=Vector2.zero;}if(t.fingerId==lookId)lookId=-1;
            }
        }
        if(Input.touchCount==0){joy=Vector2.zero;joyId=lookId=-1;}
        stick.style.left=47+joy.x*45;stick.style.top=47-joy.y*45;
        input=Vector2.ClampMagnitude(input+joy,1);bool fast=running||Input.GetKey(KeyCode.LeftShift);
        world.Tick(input,fast,false,false);
        if(input.sqrMagnitude>.05f&&(steps+=Time.deltaTime)>(fast?.245f:.44f)){steps=0;Sound("Step");}
        sim+=2*Time.deltaTime;elapsed+=Time.deltaTime;
        if(sim>=1){s.Time(1);if(fast&&input.sqrMagnitude>.1f&&s.minute%5==0)s.Change(0,0,-1);sim-=1;Sync();Risk();}
        if(elapsed>=20){Save();elapsed=0;}
        if(Time.unscaledTime>=nextHud){Info();nextHud=Time.unscaledTime+.14f;}
        if(Input.GetKeyDown(KeyCode.E)){Info();Act();}
        if(Input.GetKeyDown(KeyCode.M))Map();
        if(Input.GetKeyDown(KeyCode.P))Phone();
    }
    void Round(V v,int r=17){
        var a=v.style;a.borderTopLeftRadius=a.borderTopRightRadius=a.borderBottomLeftRadius=a.borderBottomRightRadius=r;
    }
    void Pad(V v,int n){var a=v.style;a.paddingBottom=a.paddingLeft=a.paddingRight=a.paddingTop=n;}
    V Panel(V parent,string bg=null,int r=22){
        var v=new V();parent.Add(v);if(bg!=null)v.style.backgroundColor=Art.C(bg);Round(v,r);return v;
    }
    void Pos(V v,float x,float y,float w,float h){
        var a=v.style;a.position=Position.Absolute;a.width=w;a.height=h;
        if(x>=0)a.left=x;else a.right=-x;
        if(y>=0)a.top=y;else a.bottom=-y;
    }
    Label Txt(string str,int size=22,string color=null,V parent=null){
        var l=new Label(str);(parent??content).Add(l);var a=l.style;
        a.fontSize=size;a.color=Art.C(color??cream);a.whiteSpace=WhiteSpace.Normal;a.unityTextAlign=TextAnchor.MiddleLeft;
        a.marginBottom=8;a.flexShrink=0;l.enableRichText=false;l.pickingMode=PickingMode.Ignore;return l;
    }
    Button Btn(string text,Action act,bool active=false,V parent=null){
        var b=new Button(()=>{Sound("Tap");act();}){text=text};(parent??content).Add(b);Round(b,15);
        var a=b.style;a.backgroundImage=StyleKeyword.None;a.backgroundColor=Art.C(active?mint:slate);a.color=Art.C(active?ink:cream);
        a.borderBottomWidth=a.borderTopWidth=a.borderLeftWidth=a.borderRightWidth=0;
        a.fontSize=21;a.minHeight=55;a.flexShrink=0;a.marginBottom=7;a.whiteSpace=WhiteSpace.Normal;
        a.unityTextAlign=TextAnchor.MiddleCenter;Pad(b,8);
        b.RegisterCallback<PointerDownEvent>(e=>a.opacity=.7f);
        b.RegisterCallback<PointerUpEvent>(e=>a.opacity=1);
        b.RegisterCallback<PointerLeaveEvent>(e=>a.opacity=1);
        return b;
    }
    void Toast(string text){
        if(root==null)return;
        toast?.RemoveFromHierarchy();toast=Txt(text,21,cream,root);
        toast.style.backgroundColor=Art.C("172239F7");toast.style.unityTextAlign=TextAnchor.MiddleCenter;Round(toast);Pad(toast,8);
        Pos(toast,0,0,655,75);toast.style.left=Length.Percent(50);toast.style.marginLeft=-327;toast.style.top=Length.Percent(72);
        noteUntil=Time.unscaledTime+3.3f;
    }
    void Clear(){
        mini=false;epilogue=false;menu=true;joy=Vector2.zero;joyId=lookId=-1;root.Clear();toast=null;
        page=Panel(root);page.style.flexGrow=1;page.style.minHeight=0;
    }
    void Sheet(string heading,Action back=null,bool standalone=false){
        Clear();var card=Panel(page,"191D34F7",26);
        card.style.width=562;card.style.top=24;card.style.left=32;card.style.bottom=24;card.style.position=Position.Absolute;Pad(card,23);
        Txt(heading,32,cream,card);
        content=new ScrollView(ScrollViewMode.Vertical);content.style.flexGrow=1;card.Add(content);
        if(!standalone)Btn("Kembali",back??Hud,false,card);
    }
    void Title(){
        Sheet("A LITTLE LIFE",null,true);
        Txt("L I V I N G   Y O U R   O W N   S T O R Y",16,mint);
        Txt("Sudirman  /  "+s.Clock+"  /  "+s.Sky,21,muted).style.marginTop=60;
        Txt("Lampu toko menyala.\nKe mana langkahmu hari ini?",30).style.marginBottom=50;
        if(s.started)Btn("Lanjutkan  •  "+s.player+"  /  Hari "+s.day,Hud,true);
        Btn("Cerita baru",()=>{if(!s.started)New();else Confirm("Mulai ulang?","Cerita lama akan diganti setelah karakter dibuat.",New,Title);},!s.started);
        Btn("Pengaturan",()=>Options(Title));Btn("Cara bermain",()=>Help(Title));
    }
    Life previous;
    void New(){
        previous=s;s=new Life();Replace();Customize(true);
    }
    void Replace(){
        Destroy(world.hero.root.gameObject);Destroy(world.town.gameObject);Destroy(world.room.gameObject);
        if(world.pet)Destroy(world.pet.gameObject);world=new World(s,cam);Sync();target=0;
    }
    int[] original;
    void CancelEdit(){
        editing=false;
        if(!s.started){s=previous??new Life();Replace();Title();}
        else{s.style=original;world.RefreshPlayer();Hud();}
    }
    void Customize(bool first){
        if(!editing)original=(int[])s.style.Clone();editing=true;
        Sheet(first?"Buat karakter":"Ganti penampilan",CancelEdit);
        if(first){
            Txt("Nama panggilan",18,muted);
            var name=new TextField{value=s.player,maxLength=16};name.style.fontSize=24;name.style.minHeight=52;name.style.marginBottom=12;
            name.RegisterValueChangedCallback(e=>s.player=e.newValue);content.Add(name);
        }
        string[] names={"Presentasi","Warna kulit","Gaya rambut","Warna rambut","Bentuk mata","Warna mata","Tinggi","Jaket","Sepatu","Aksesori","Detail pakaian"};
        for(int i=0;i<names.Length;i++){
            int k=i;
            string Describe()=>names[k]+"   /   "+(k==0?(s.style[k]==0?"Feminin":"Maskulin"):k==9?new[]{"Tanpa","Kacamata","Topi"}[s.style[k]]:(s.style[k]+1)+" dari "+Art.Counts[k])+"   ›";
            Button b=null;b=Btn(Describe(),()=>{
                s.style[k]=(s.style[k]+1)%Art.Counts[k];b.text=Describe();world.RefreshPlayer();
            });
        }
        Btn(first?"Mulai di Sudirman":"Simpan gaya",()=>{
            if(string.IsNullOrWhiteSpace(s.player))s.player="Kirana";editing=false;s.started=true;Hud();Save();
        },true,page[0]);
    }
    void Confirm(string heading,string text,Action yes,Action no){
        Sheet(heading,no);Txt(text);Btn("Ya, lanjutkan",yes,true);
    }
    void Hud(){
        Clear();menu=false;editing=false;Sync();Save();
        var h=Panel(page,"1B2039DF");Pos(h,25,21,406,132);Pad(h,15);
        timeLabel=Txt("",21,cream,h);bar=Txt("",18,mint,h);goal=Txt("",17,muted,h);
        Radar();
        Pos(Btn("Ponsel",Phone,true,page),-206,22,136,60);
        Pos(Btn("Kondisi",Needs,false,page),-206,93,136,56);
        var ring=Panel(page,"20233971",78);Pos(ring,54,-47,152,152);stick=Panel(ring,"FFF0DED9",32);Pos(stick,47,47,58,58);
        use=Btn("",Act,true,page);Pos(use,-32,-38,297,75);
        Pos(Btn(running?"Jalan":"Lari",()=>{running=!running;Hud();},false,page),-32,-126,122,61);
        Info();
    }
    void Info(){
        var p=world.hero.root.position;float near=3.27f;closest=npc=-1;
        if(!s.indoors&&!world.rooftop){
            for(int i=0;i<World.Spot.Length;i++){
                float d=(World.Spot[i]-p).magnitude;if(d<near){closest=i;near=d;}
            }
            for(int i=0;i<s.people.Length;i++)if((world.people[i].root.position-p).sqrMagnitude<3.24f){npc=i;break;}
        }
        UpdateRadar();use.text=s.indoors?(world.shop<0?"Di rumah":world.Hint):world.rooftop?"Atap Senja":closest>=0?Places[closest]:npc>=0?"Sapa "+s.people[npc].name:"Lihat sekitar";
        timeLabel.text="H"+s.day+"   "+s.Clock+"   /   "+Seasons[s.Season]+"   /   "+s.Sky;
        bar.text="Rp "+s.money+"k      Energi "+s.needs[2]+"      Stres "+s.needs[1];
        var delta=World.Spot[target]-p;
        if(!s.indoors&&!world.rooftop&&delta.magnitude>2.5f){
            var guide=World.Guide(p,target)-p;
            if(guide.sqrMagnitude>.2f&&guide.sqrMagnitude<6)delta=guide.normalized*delta.magnitude;
        }
        var dir=Quaternion.Euler(0,-s.yaw,0)*delta;
        string arrow=new[]{"↑","↗","→","↘","↓","↙","←","↖"}[(Mathf.RoundToInt(Mathf.Atan2(dir.x,dir.z)*4/Mathf.PI)+8)%8];
        goal.text=s.indoors?Places[world.shop>=0?world.shop:s.HomeId]:world.rooftop?"Atap Senja":arrow+"   "+Places[target]+"   •   "+Mathf.RoundToInt(delta.magnitude)+" m";
    }
}

}
