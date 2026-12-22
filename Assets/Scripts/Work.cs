using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static Senja.Life;
namespace Senja {
public partial class CityGame {
    void Careers(){
        Sheet("Karier & proyek",Phone);
        Txt("Reputasi "+s.rep+"   /   Energi "+s.needs[2]+"   /   Peringatan "+s.warnings+" dari 3",19,mint);
        if(s.hired>=0)Txt("Kontrak aktif   •   "+Jobs[s.hired]);
        if(s.Available)Btn("Kerja harian • 8 jam • +95k",()=>{
            if(s.Daily(s.day))Done("Shift selesai • 95k");else Toast("Butuh 23 energi.");
        });
        for(int i=0;i<Jobs.Length;i++){int k=i;Btn(Jobs[i]+"   /   "+Ranks[s.Level(i)],()=>Job(k),s.hired==i);}
        if(s.business>=0)Txt("Usahamu   /   "+Jobs[s.business]+". Pendapatan dihitung setiap tengah malam.");
    }
    void Job(int j){
        Sheet(Jobs[j],Careers);
        Txt(Ranks[s.Level(j)]+"   /   "+s.skill[j]+" sukses   •   Energi "+s.needs[2],19,mint);
        Txt("Shift 8 jam • Senin–Jumat, mulai 06.00–16.00 di "+Places[Office[j]]+". Proyek lepas 2 jam bisa diambil di mana saja. Kerja memakai 23 energi.",19,muted);
        bool onsite=world.shop==Office[j]||!s.indoors&&!world.rooftop&&Vector3.Distance(World.Spot[Office[j]],world.hero.root.position)<3.45f;
        if(!onsite)Btn("Arah ke "+Places[Office[j]],()=>Route(Office[j]));
        if(s.prep[j]==0)Do("Latihan persiapan",0,40,()=>{s.prep[j]=1;s.Change(0,-4,-3);},()=>Job(j));
        if(s.hired!=j){
            Btn("Lamar & ganti kontrak",()=>{
                if(s.rep<30||s.fired==j){Toast("Pulihkan reputasi lewat kerja harian.");return;}
                if(s.interview[j]==s.day){Toast("Coba lagi besok.");return;}
                if(j>=2&&s.skill[j]<2){Toast("Selesaikan dua proyek lepas untuk portofolio.");return;}
                Sheet("Wawancara • "+Jobs[j],()=>Job(j));
                Txt("Pelanggan menolak hasil yang kamu serahkan. Apa langkah pertamamu?");
                void Answer(bool ok){
                    s.interview[j]=s.day;s.Time(35);
                    if(!ok){s.rep=Cap(s.rep-2);Done("Lamaran ditolak. Coba besok.",Careers,false);return;}
                    s.hired=j;s.warnings=0;s.Remember("Kontrak baru • "+Jobs[j]);Done("Kontrak disetujui.",()=>Job(j));
                }
                Btn("Selesaikan pesanan lain tanpa memberi kabar",()=>Answer(false));
                Btn("Periksa permintaan bersama pelanggan",()=>Answer(true));
                Btn("Kerjakan ulang tanpa mengecek masalahnya",()=>Answer(false));
            });
        }else if(onsite&&s.Available)Modes(j,false);else if(!s.Available)Txt("Satu shift per hari kerja. Proyek lepas tersedia.");
        if(s.rep>=20)Modes(j,true);else Txt("Klien baru tersedia mulai reputasi 20.");
        if(s.business<0&&s.Level(j)>=2)Btn("Buka usaha   /   7800k",()=>{
            if(!s.Pay(7800)){Toast("Perlu 7800k.");return;}s.business=j;Done("Usaha dibuka. Laba dan rugi masuk Kabar kota.");
        });
    }
    void Modes(int j,bool freelance){
        int chance=s.Chance(j,freelance);string job=freelance?"Proyek":"Shift";
        Txt(job+"  /  "+s.Wage(j,freelance)+"k",21,mint);
        Btn("Aktif   /   Mainkan tugas",()=>Begin(j,freelance,false),true);
        Btn("Otomatis   /   "+chance+"% berhasil",()=>Begin(j,freelance,true));
    }
    bool mini,contract;
    int profession,step,rounds,correct,answer;
    float deadline,phase,startTime;
    Label timer,prompt;
    VisualElement slider,product;
    string[] sequence;
    static readonly string[][] words={
        new[]{"Espreso","Susu","Es","Karamel","Busa"},
        new[]{"Tepung","Ragi","Uleni","Panggang","Hias"},
        new[]{"Koral","Ungu","Mint","Serif","Sans"},
        new[]{"2","4","6","8","10"},
        new[]{"Potret"},
        new[]{"Sapa","Demo","Tanya jawab","Klip","Penutup"},
        new[]{"Impor","Potong","Warna","Audio","Ekspor"}
    };
    static readonly string[] goalText={"Racik sesuai pesanan","Ikuti resep roti","Pilih elemen poster sesuai arahan","Lengkapi hasil operasi","Tekan rana saat garis berada di tengah","Susun segmen siaran","Selesaikan alur penyuntingan"};
    void Begin(int j,bool freelance,bool autoMode){
        if(s.needs[2]<23||s.needs[3]<10){Toast("Pulihkan energi atau kesehatan lebih dulu.");return;}
        if(autoMode){Done(s.Work(j,freelance,s.Rand(100)<s.Chance(j,freelance)),Careers);return;}
        profession=j;contract=freelance;
        Sheet(Jobs[j],()=>Job(j));Txt(goalText[j],25,mint);
        Txt(j==4?"Bidik saat garis putih masuk bidang hijau.":"Ketuk pilihan sesuai urutan. Kamu boleh salah sekali.");
        Txt("Waktu bertambah jika sudah latihan atau punya alat kerja.",19,muted);
        Btn("Mulai tugas",StartTask,true);
    }
    void StartTask(){
        int j=profession;step=correct=0;rounds=6+s.Level(j);
        startTime=Time.unscaledTime;deadline=startTime+24-s.Level(j)*2+s.prep[j]*9+(s.furniture[8+j]>0?5:0)-(contract?3:0);
        Sheet(Jobs[j],null,true);mini=true;
        timer=Txt("",19,mint);prompt=Txt("",21);
        var w=words[j];
        if(j==0||j==1||j==2||j==5||j==6){
            product=Panel(content,"202237");product.style.height=62;product.style.flexDirection=FlexDirection.Row;
            product.style.marginBottom=10;product.style.flexShrink=0;Pad(product,6);
        }
        if(j==4){
            var field=Panel(content,slate);field.style.width=480;field.style.height=115;
            Pos(Panel(field,"318A74"),174,7,132,101);slider=Panel(field,cream);Pos(slider,0,4,6,107);
            Btn("Ambil gambar",()=>Mark(Mathf.Abs(phase-.5f)<.1375f),true);
        }else{
            sequence=new string[rounds];
            for(int i=0;i<rounds;i++)sequence[i]=w[(j==1||j==6)?Mathf.RoundToInt(i*4f/(rounds-1)):s.Rand(w.Length)];
            foreach(string item in w.OrderBy(x=>s.Rand(777)).ToArray()){
                string choice=item;Btn(choice,()=>Mark(j==3?choice==answer.ToString():choice==sequence[step]));
            }
        }
        Btn("Batalkan   /   dihitung gagal",()=>Finish(false));
        NextQuestion();
    }
    void NextQuestion(){
        int j=profession;
        if(j==3){
            answer=s.Rand(5)*2+2;int a=s.Rand(6)+2;
            prompt.text=step%2==0?"x = "+a+"   •   x + "+(answer+a)+" - "+(2*a)+" = ?":"x = "+(answer/2)+"   •   x × 2 = ?";
        }else if(j==4)prompt.text=goalText[j];
        else prompt.text="Urutan  /  "+string.Join(" › ",sequence.Skip(step).Take(4-step%4));
    }
    void MiniTick(){
        if(Input.GetKeyDown(KeyCode.Escape)||Time.unscaledTime>=deadline){Finish(false);return;}
        if(profession!=3&&profession!=4&&Time.unscaledTime-startTime>4.1f+s.prep[profession]*1.9f&&step%4!=0)prompt.text="Ingat urutannya • langkah "+(step+1);
        timer.text="Langkah "+(step+1)+" / "+rounds+"    •    Benar "+correct+"    •    "+Mathf.CeilToInt(deadline-Time.unscaledTime)+" dtk";
        if(profession==4){phase=Mathf.PingPong((Time.unscaledTime-startTime)*(.69f+.16f*step),1);slider.style.left=474*phase;}
    }
    void Mark(bool ok){
        if(!mini)return;if(ok)correct++;Sound(ok?"Yes":"No");
        if(profession!=3&&profession!=4){
            int index=Array.IndexOf(words[profession],sequence[step]);
            string[] palette=profession==0?new[]{"754232","FFF2D8","AADFEA","E29351","FFFFFF"}:new[]{"EB766A","A881DA","80E8CD","F4CE86","96AAEF"};
            var block=Panel(product,ok?palette[index]:"484B61",9);
            block.style.flexGrow=1;block.style.marginRight=4;
            var l=Txt(ok?(step+1).ToString():"×",18,ok?ink:cream,block);
            l.style.unityTextAlign=TextAnchor.MiddleCenter;
        }
        if(++step>=rounds){Finish(correct>=rounds-1);return;}
        if(step%4==0&&profession!=4)startTime=Time.unscaledTime;
        NextQuestion();
    }
    void Finish(bool ok){
        mini=false;Done(s.Work(profession,contract,ok),Careers,ok);
    }
}

}
