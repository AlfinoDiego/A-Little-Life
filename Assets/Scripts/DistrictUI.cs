using UnityEngine;
using System.Linq;
using UnityEngine.UIElements;
using static Senja.Life;
namespace Senja{
public partial class CityGame{
    VisualElement radar;
    readonly VisualElement[] dots=new VisualElement[23];
    Label arrowPin;
    void Radar(){
        radar=Panel(page,"182338EE",84);Pos(radar,-21,17,166,166);
        radar.style.overflow=Overflow.Hidden;
        radar.RegisterCallback<ClickEvent>(ev=>Map());
        foreach(var b in World.plan.lots){
            if(b.door){
                var box=Panel(radar,"495169",3);box.pickingMode=PickingMode.Ignore;
                Pos(box,82+b.cx-8,90-b.cz-8,17,16);
            }
        }
        foreach(var path in World.plan.paths){
            for(int j=1;j<path.points.Length;j++){
                Vector3 a=path.points[j-1].At,v=path.points[j].At;
                int count=Mathf.CeilToInt((v-a).magnitude/3);
                for(int n=0;n<count;n++){
                    Vector3 p=Vector3.Lerp(a,v,n/(float)count);
                    var road=Panel(radar,"7E8898",3);road.pickingMode=PickingMode.Ignore;
                    float w=path.w*.75f;
                    Pos(road,82+p.x-w/2,90-p.z-w/2,w,w);
                }
            }
        }
        foreach(var b in World.plan.lots){
            var dot=dots[b.id]=Panel(radar,target==b.id?"FFCC73":b.id==s.HomeId?mint:"D6DDEE",5);
            dot.pickingMode=PickingMode.Ignore;Pos(dot,79+b.x,87-b.z,7,7);
        }
        arrowPin=Txt("",19,"FFF6C5",radar);arrowPin.style.unityTextAlign=TextAnchor.MiddleCenter;
        Pos(arrowPin,80,80,24,24);
    }
    void UpdateRadar(){
        Vector3 p=world.hero.root.position;
        arrowPin.text=new[]{"↑","↗","→","↘","↓","↙","←","↖"}[(Mathf.RoundToInt(s.yaw/45)%8+8)%8];
        arrowPin.style.left=70+p.x;arrowPin.style.top=78-p.z;
    }
    void Eat(){
        Sheet("Tas",Phone);Txt("Bekal siap santap   × "+s.snacks);
        if(s.snacks==0)Txt("Belum ada bekal. Beli di kasir terdekat.");
        foreach(var food in s.food.Distinct()){
            var name=food;
            Btn(name+" × "+s.food.Count(n=>n==name),()=>{
                s.EatAt(s.food.IndexOf(name));Done("Menikmati "+name);
            });
        }
    }
    void Counter(){
        int k=world.shop,seat=world.Seat;
        if(world.Local.z< -5.34f){world.Leave();Hud();return;}
        Sheet(Places[k]);
        if(seat==0)Txt("Kursi ini sudah ditempati.");
        if(seat>0&&!world.sitting)Btn("Duduk di kursi ini",()=>{world.Sit(seat);Done("Buka tas untuk makan. Bergerak untuk berdiri.");},true);
        if(world.sitting){
            Btn("Buka tas",Eat);Do("Nikmati suasana",0,25,()=>s.Change(6,-12,6));Btn("Foto",Photo);
        }
        if(world.AtDesk){
            Txt("Kasir    /    Tunai "+s.money+"k",21,mint);
            if(k==0||k==1||k==2||k==18){
                string[] products=k==0?new[]{"Croissant mentega","Roti cokelat","Tart stroberi"}:k==1?new[]{"Kopi susu","Latte vanila","Paket sarapan"}:k==2?new[]{"Onigiri","Sandwich","Susu stroberi"}:new[]{"Nasi goreng","Pasta jamur","Soto ayam"};
                for(int i=0;i<3;i++){
                    int price=(k==18?35:k==1?24:15)+i*6;string name=products[i];
                    Btn(name+"   /   "+price+"k",()=>Order(name,price,1),i==0);
                }
                Btn("Air mineral   /   6k",()=>Order("Air mineral",6,1));
                if(k==2)Btn("Perabot",Shop);
            }
            if(k==3)Do("Baca koleksi",0,45,()=>s.Change(9,-11,3));
            if(k==4)Do("Merangkai bunga",18,45,()=>s.Change(8,-7,0,0,4));
            if(k==5||k==6)Btn("Ubah tampilan",()=>Customize(false));
            if(k==7)Btn("Bank",Bank);
            if(k==17)Btn("Potret",Photo);
            if(k==19||k==20)Do(k==19?"Tonton film":"Pertunjukan malam",k==19?65:185,105,()=>s.Change(22,-19,0,0,8));
            for(int j=0;j<Jobs.Length;j++)if(Office[j]==k){int job=j;Btn("Kerja • "+Jobs[j],()=>Job(job));}
            if(s.day%7==0&&k==Venue[s.Season]&&s.eventDay!=s.day)Do(Festivals[s.Season],0,90,()=>{s.eventDay=s.day;s.Change(19,-12);});
        }else if(!world.sitting)Txt("Jalan ke meja kasir di tengah. Kembali ke pintu untuk keluar.");
        Btn("Keluar ke jalan",()=>{world.Leave();Hud();});
    }
    void Order(string name,int price,int qty){
        Sheet(name,Counter);Txt(qty+" × "+price+"k    /    Total "+qty*price+"k");
        if(qty>1)Btn("Kurangi",()=>Order(name,price,qty-1));
        if(qty<10)Btn("Tambah",()=>Order(name,price,qty+1));
        Btn("Bayar dan simpan",()=>{
            if(!s.Checkout(name,qty,price)){Toast(s.food.Count+qty>30?"Tas penuh • maksimal 30":"Saldo tunai kurang.");return;}
            s.News("Struk • "+Places[world.shop]+" • "+s.Clock+" • "+qty+" × "+name+" • "+price*qty+"k");
            Done("Pembayaran berhasil",()=>{Sheet("Struk • "+Places[world.shop],Counter);Txt(s.news[0]);Txt("Sisa tunai "+s.money+"k");Btn("Buka tas",Eat,true);Btn("Ke jalan",()=>{world.Leave();Hud();});});
        },true);
    }
    int warned=-1;
    void Risk(){
        if(s.indoors||world.rooftop||s.money<100||s.lastRisk==s.day)return;
        bool night=s.minute>=1200||s.minute<330;
        bool alley=Mathf.Abs(s.x-2.6f)<3.3f&&s.z>18&&s.z<34;
        int nearby=0;foreach(var w in world.people)if((world.hero.root.position-w.root.position).sqrMagnitude<12)nearby++;
        if(!(nearby>=3||night&&(alley||s.z< -28))){warned=-1;return;}
        if(warned<0){warned=s.day*1440+s.minute;Toast("Rawan pencurian. Beralih ke area aman atau setor tunai lewat Bank.");}
        if(s.day*1440+s.minute-warned<22)return;
        warned=s.day*1440+s.minute;
        if(s.Rand(100)<(alley?19:8)){
            string kind=nearby>=3?"Copet":alley?"Perampokan":"Jambret";
            int n=s.Theft(kind);Toast(kind+" • Kehilangan "+n+"k. Tabungan aman.");Save();
        }
    }
}
}
