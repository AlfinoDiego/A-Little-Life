using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using static Senja.Life;

namespace Senja {
public partial class CityGame {
    void Done(string message,Action next=null,bool good=true){
        Sync();Save();(next??Hud)();Sound(good?"Yes":"No");Toast(message);
    }
    void Do(string label,int price,int mins,Action result,Action next=null){
        Btn(label+"   •   "+(price>0?price+"k   /   ":"")+mins+" mnt",()=>{
            if(!s.Pay(price)){Toast("Uang tunai belum cukup.");return;}
            s.Time(mins);result();Done(label+" selesai",next);
        });
    }
    void Phone(){
        Sheet("Ponsel  /  "+s.player);
        Txt("Hari "+s.day+"   •   "+s.Clock+"   •   Rp "+s.money+"k",20,mint);
        Btn("Karier & proyek",Careers,true);Btn("Pesan  /  Warga",People);Btn("Bank",Bank);Btn("Belanja & dekorasi",Shop);
        Btn("Kalender",Calendar);Btn("Kabar kota",NewsPage);Btn("Jejaring sosial",Feed);Btn("Hewan",Pets);
        Btn("Peta Sudirman",Map);Btn("Radio & pengaturan",()=>Options(Phone));Btn("Cara bermain",()=>Help(Phone));
        Btn("Simpan & ke judul",()=>{Save();Title();});
    }
    void Help(Action back){
        Sheet("Cara bermain",back);
        Txt("Geser kiri bawah untuk berjalan. Usap sisi kanan untuk memutar kamera. Tekan Lari untuk mengubah kecepatan.");
        Txt("Keyboard   /   WASD bergerak, Shift lari, panah kiri dan kanan memutar kamera. E berinteraksi, M peta, P ponsel.");
        Txt("Cari Kopi Riviera dengan mengikuti panah di kiri atas. Coba pesanan barista. Pulang ke Kos Sari untuk beristirahat.");
        Txt("Satu detik berjalan sama dengan satu menit kota. Aktivitas juga memakai waktu. Menu menjeda jam. Progres disimpan lokal.");
        Txt("1k = Rp 1.000. Sewa, listrik dan internet dipotong dari tunai tiap tiga hari. Sisakan dana untuk tagihan.");
        Txt("Setiap musim berlangsung tujuh hari. Mulai hari ke-15, tutup cerita lewat Kalender jika kamu siap.");
    }
    void Options(Action back){
        Sheet("Pengaturan",back);
        Btn("Grafis   /   "+new[]{"Rendah","Sedang","Tinggi"}[s.quality],()=>{s.quality=(s.quality+1)%3;Sync();Options(back);});
        Btn("Musik   /   "+Mathf.RoundToInt(100*s.music)+"%",()=>{s.music=s.music>=.99f?0:Mathf.Min(1,s.music+.2f);Sync();Options(back);});
        Btn("Efek   /   "+Mathf.RoundToInt(100*s.sound)+"%",()=>{s.sound=s.sound>=.99f?0:Mathf.Min(1,s.sound+.2f);Sync();Options(back);});
        Txt("Radio Sudirman",26,mint);
        Btn("Otomatis mengikuti suasana",()=>{s.track=-1;Sync();Options(back);},s.track==-1);
        for(int i=0;i<tracks.Length;i++){int k=i;Btn(tracks[i],()=>{s.track=k;Sync();Options(back);},s.track==k);}
        if(s.started)Do("Dengarkan musik",0,30,()=>s.Change(6,-11));
    }
    void Needs(){
        Sheet("Kondisi hari ini");
        string[] labels={"Bahagia","Stres","Energi","Kesehatan","Sosial","Kebersihan"};
        for(int i=0;i<6;i++){
            Txt(labels[i]+"   "+s.needs[i]+" / 100",20);
            var line=Panel(content,slate);line.style.height=12;line.style.marginBottom=18;
            var fill=Panel(line,i==1?"F79D84":mint);fill.style.width=Length.Percent(s.needs[i]);fill.style.height=12;
        }
        Txt("Reputasi kerja "+s.rep+"   •   Warga "+s.goodwill);
        Btn("Arah pulang",()=>Route(10+s.home),true);
    }
    void Route(int k){target=k;Hud();Toast("Tujuan  /  "+Places[k]);}
    void Map(){
        Sheet("Peta Sudirman");
        Txt("Pilih lokasi untuk mengikuti penunjuk arah. Utara menuju pelabuhan.",19,muted);
        var map=Panel(page,"171B32EB");Pos(map,-50,35,450,650);
        var road=Panel(map,"525778");Pos(road,160,64,96,550);
        Pos(Txt("U    ↑    Laut",18,mint,map),170,12,220,36);
        foreach(int i in Enumerable.Range(0,Places.Length).OrderBy(k=>(World.Spot[k]-new Vector3(s.x,0,s.z)).sqrMagnitude)){
            int k=i;var p=World.Spot[i];
            Btn((i+1)+".  "+Places[i]+"   /   "+Mathf.RoundToInt((p-new Vector3(s.x,0,s.z)).magnitude)+" m",()=>Route(k),i==target);
            var pin=Btn((i+1).ToString(),()=>Route(k),i==target,map);pin.style.minHeight=39;pin.style.fontSize=16;Pad(pin,0);
            Pos(pin,184+p.x*11,310-p.z*7,46,39);
        }
        var dot=Panel(map,"FFC374");Pos(dot,199+s.x*11,320-s.z*7,18,18);dot.pickingMode=PickingMode.Ignore;
        Pos(Txt("Kuning   /   posisimu",17,"FFC374",map),42,-16,310,30);
    }
    void Act(){
        if(s.indoors){Home();return;}
        if(world.rooftop){Rooftop();return;}
        if(closest<0&&npc>=0){Talk(npc,true);return;}
        if(closest<0){Sheet("Di jalan");Btn("Pilih tujuan",Map,true);Btn("Foto kota",Photo);Do("Nikmati suasana",0,15,()=>s.Change(3,-5,4));return;}
        int k=closest;
        Sheet(Places[k]);
        if(npc>=0)Btn("Sapa "+s.people[npc].name,()=>Talk(npc,true));
        if(s.day%7==0&&k==Venue[s.Season]&&s.eventDay!=s.day)
            Do(Festivals[s.Season],0,90,()=>{s.eventDay=s.day;s.goodwill=Cap(s.goodwill+12);s.Change(22,-16,-4,0,28);s.News(s.player+" hadir di festival.");});
        if(k>=10&&k<=13){
            int h=k-10;
            Txt("Sewa "+Rent[h]+"k + utilitas 25k per tiga hari.");
            if(s.home==h)Btn("Masuk ke rumah",()=>{s.indoors=true;world.Room();Hud();},true);
            else if(h>1&&!s.vip)Txt("Aktifkan VIP lokal gratis di menu Belanja.",20,mint);
            else Btn("Pindah   /   "+Purchase[h]+"k",()=>{
                if(!s.Pay(Purchase[h])){Toast("Dana pindah belum cukup.");return;}
                s.home=h;s.indoors=true;world.Room();Done("Selamat datang di rumah baru.");
            });
        }
        for(int i=0;i<Jobs.Length;i++)if(Office[i]==k){int job=i;Btn("Kerja   /   "+Jobs[job],()=>Job(job),true);}
        switch(k){
            case 0:case 1:case 18:
                Do(new[]{"Roti hangat","Kopi susu","Makan malam"}[k==18?2:k],k==18?23:12,30,()=>s.Change(9,-9,22,8,4));break;
            case 2:Do("Beli bekal",9,10,()=>s.Change(3,0,12,4));Btn("Katalog",Shop);break;
            case 3:Do("Baca buku",0,45,()=>s.Change(10,-15,5));break;
            case 4:Do("Bantu merangkai bunga",0,50,()=>{s.money+=24;s.goodwill=Cap(s.goodwill+6);s.Change(6,-4,-7,0,10);});break;
            case 5:case 6:Btn("Ubah gaya",()=>Customize(false),true);break;
            case 8:Do("Joging",0,35,()=>s.Change(6,-13,-8,19,0,-12));Btn("Adopsi hewan",Pets);
                Do("Relawan taman",0,60,()=>{s.goodwill=Cap(s.goodwill+9);s.Change(8,-4,-7,0,17);});if(s.Season==0)Card(0);break;
            case 9:case 16:
                Do("Duduk di bangku",0,35,()=>{world.sitting=true;world.hero.root.position=k==9?new Vector3(1,0,37.98f):World.Spot[16];world.hero.root.rotation=Quaternion.Euler(0,k==9?0:90,0);s.Change(12,-18,17);});
                if(k==9&&s.minute>=990&&s.minute<1140)Card(1);
                break;
            case 14:Btn("Naik ke atap",()=>{world.rooftop=true;world.hero.root.position=world.roof.position;s.yaw=0;Hud();},true);break;
            case 15:if(s.weather==1)Card(2);Do("Mencari sudut tenang",0,25,()=>s.Change(5,-14));break;
        }
        if(k==0||k==1||k==8||k==9)Btn("Buat janji bertemu",Invite);
        Btn("Ambil foto",Photo);
    }
    void Invite(){
        Sheet("Undang teman",Act);
        Txt("Pertemuan 30 menit. Warga dengan kedekatan minimal 10 bisa datang ke sini.");
        for(int i=0;i<s.people.Length;i++){
            int k=i;var r=s.people[k];
            Btn(r.name+"   /   "+r.bond,()=>{
                if(r.bond<10){Toast("Berkenalan lewat Pesan dulu.");return;}
                s.Time(30);
                var who=world.people[k].root;
                who.position=World.Limit(world.hero.root.position+Vector3.forward*.94f);
                who.gameObject.SetActive(true);
                who.LookAt(world.hero.root.position);
                r.memory="Senang bisa bertemu di "+Places[closest]+".";
                r.bond=Cap(r.bond+4);s.Change(5,-4,0,0,10);Sync();Save();Talk(k,true);
            });
        }
    }
    void Rooftop(){
        Sheet("Atap Senja");Btn("Kembali ke jalan",()=>{world.rooftop=false;world.hero.root.position=World.Spot[14];Hud();},true);
        if(s.minute>=1140||s.minute<300)Card(3);Btn("Potret cakrawala",Photo);
    }
    void Card(int k){
        if((s.cards&(1<<k))==0)Btn("Ambil kartu pos tersembunyi",()=>{s.cards|=1<<k;s.Change(15,-8);Done("Kartu pos tersimpan di Kalender.");},true);
    }
    void Home(){
        Sheet(Places[s.home+10]);
        Btn("Keluar ke jalan",()=>{s.indoors=false;var pos=World.Spot[10+s.home];s.x=pos.x;s.z=pos.z;world.Room();Hud();},true);
        Do("Tidur delapan jam",0,480,()=>s.Change(7,-38,100,22,0,-5));
        Do("Mandi",0,20,()=>s.Change(6,-9,4,4,0,100));
        Do("Masak",7,40,()=>s.Change(9,-8,31,9));
        if(s.furniture[2]!=0)Do("Bersantai di sofa",0,50,()=>s.Change(8,-12,25));
        if(s.furniture[4]!=0)Do("Baca koleksi buku",0,30,()=>s.Change(7,-15));
        Btn("Dekorasi rumah",Shop);Btn("Hewan",Pets);Btn("Ganti pakaian",()=>Customize(false));
    }
    void Shop(){
        Sheet("Belanja & dekorasi",Phone);
        Txt("Tunai "+s.money+"k  /  12 posisi perabot. Pilih barang untuk membeli atau memindahkannya.",19,muted);
        if(!s.vip)Btn("Buka VIP lokal   /   Gratis",()=>{s.vip=true;Done("Hunian, hewan dan dekorasi VIP tersedia.",Shop);});
        for(int i=0;i<Items.Length;i++){
            int k=i;if(i==16&&!s.vip)continue;
            Btn(Items[i]+(s.furniture[i]==0?"   /   "+Costs[i]+"k":"   •   Posisi "+s.furniture[i]),()=>Furniture(k),s.furniture[i]>0);
        }
    }
    void Furniture(int k){
        Sheet(Items[k],Shop);bool owned=s.furniture[k]>0;
        if(k>=8&&k<=14)Txt("Bonus 10% kerja otomatis untuk "+Jobs[k-8]+".");
        Txt(owned?"Pindahkan ke posisi kosong.":"Harga "+Costs[k]+"k. Pilih posisi untuk membeli.");
        for(int row=0;row<3;row++){
            var line=Panel(content);line.style.flexDirection=FlexDirection.Row;
            for(int col=1;col<=4;col++){
                int pos=row*4+col,other=Array.IndexOf(s.furniture,pos);
                var b=Btn(other<0?pos.ToString():Items[other],()=>{
                    if(other>=0){Toast("Posisi sudah terisi.");return;}
                    if(!owned&&!s.Pay(Costs[k])){Toast("Saldo belum cukup.");return;}
                    s.furniture[k]=pos;world.Room();s.Change(4,-3);Done("Perabot ditata.",Shop);
                },other==k,line);b.style.width=113;b.style.fontSize=16;
            }
        }
        if(owned&&k>0)Btn("Jual   /   "+Costs[k]/2+"k",()=>{s.money+=Costs[k]/2;s.furniture[k]=0;world.Room();Done("Barang terjual.",Shop);});
    }
    void Bank(){
        Sheet("Bank Sudirman",Phone);
        Txt("Tunai "+s.money+"k   •   Tabungan "+s.bank+"k\nUtang "+s.debt+"k   •   Tunggakan "+s.arrears+"k\nSkor kredit "+s.credit);
        Txt("Tagihan berikut "+s.Due+"k pada hari "+(s.day+3-(s.day-1)%3)+". Bunga pinjaman 2% per hari dibulatkan ke atas. Denda tunggakan 10k setiap tagihan.",19,muted);
        Btn("Tabung 50k",()=>{if(s.Pay(50))s.bank+=50;Bank();});
        Btn("Tarik hingga 50k",()=>{int n=Math.Min(s.bank,50);s.money+=n;s.bank-=n;Bank();});
        Btn("Pinjam 100k",()=>{if(s.credit<25||s.debt>=500){Toast("Kredit belum memenuhi syarat.");return;}s.debt+=100;s.money+=100;Done("Pinjaman diterima.",Bank);});
        Btn("Bayar hingga 100k",()=>{
            int cash=Math.Min(s.money,100),paid=Math.Min(cash,s.arrears);s.arrears-=paid;
            int loan=Math.Min(cash-paid,s.debt);s.debt-=loan;s.money-=paid+loan;
            if(paid+loan>0)s.credit=Cap(s.credit+6);Done("Dibayar "+(loan+paid)+"k",Bank);
        },true);
        Btn("Cari kerja harian",Careers);
    }
    void People(){
        Sheet("Pesan",Phone);
        for(int i=0;i<s.people.Length;i++){int k=i;var r=s.people[i];Btn(r.name+"   /   "+Jobs[r.job]+(r.promise>0?"  •  Janji":""),()=>Talk(k,false));}
    }
    void Talk(int k,bool local){
        var r=s.people[k];Sheet(r.name,People);
        Txt(Jobs[r.job]+"   /   "+Places[r.house]+"\nSuasana hati "+r.mood+"   /   Kedekatan "+r.bond);
        Txt("Sekarang di sekitar "+Places[r.Destination(s.minute,s.Season,s.day)]+".   "+(r.couple>=0?(r.married?"Menikah dengan ":r.dating?"Pacar ":"Dekat dengan ")+s.people[r.couple].name:new[]{"Kenalan","Teman","Pacar","Menikah"}[r.stage]),18,muted);
        Txt("“"+r.memory+"”",22,mint);
        void Option(string label,int a){Btn(label,()=>{var msg=s.Social(k,a);Done(msg,()=>Talk(k,local));});}
        Option(local?"Mengobrol":"Kirim pesan",0);
        if(local){
            Option("Beri bunga   /   15k",1);
            if(r.stage<2)Option("Ajak berkencan",4);else{if(r.stage==2)Option("Lamar",5);Option("Berpisah",6);}
        }else Btn("Petunjuk arah",()=>Route(r.Destination(s.minute,s.Season,s.day)));
        if(r.promise==0)Option("Janji antar paket sebelum lusa",2);else Option("Antar paket   /   +20k",3);
    }
    void Pets(){
        Sheet("Sahabat kecil",Phone);
        if(s.pet<0){
            for(int i=0;i<(s.vip?3:2);i++){int k=i;Btn("Adopsi "+PetNames[k]+"   /   "+new[]{"Kucing","Anjing","Kucing VIP"}[k],()=>{s.pet=k;s.walking=true;Done("Selamat datang, "+PetNames[k]+"!");});}
            return;
        }
        Txt(PetNames[s.pet]+"   /   Kenyamanan "+s.care);
        void Care(string label,int price,int effect){Do(label,price,25,()=>{s.care=Cap(s.care+effect+(s.furniture[15]>0?5:0));s.Change(11,-14,0,0,12);});}
        Care("Beri makan",5,18);Care("Mandikan",0,15);Care("Bermain",0,11);
        Btn(s.walking?"Tunggu di rumah":"Jalan bersama",()=>{s.walking=!s.walking;Done("Pilihan hewan disimpan.");});
        if(s.walking||s.indoors)Btn("Foto bersama",Photo);
    }
    void Photo(){
        Hud();page.style.display=DisplayStyle.None;
        StartCoroutine(Capture());
    }
    System.Collections.IEnumerator Capture(){
        yield return new WaitForEndOfFrame();
        string file="Sudirman-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png";
        ScreenCapture.CaptureScreenshot(Application.isMobilePlatform?file:Path.Combine(Application.persistentDataPath,file));
        page.style.display=DisplayStyle.Flex;Toast("Foto di folder data game  /  "+file);
    }
    void NewsPage(){
        Sheet("Kabar kota",Phone);foreach(var n in s.news)Txt(n,20);
    }
    void Feed(){
        Sheet("Jejaring sosial",Phone);
        Btn("Bagikan cerita hari ini",()=>{s.posts++;s.feed.Insert(0,"H"+s.day+"   "+s.player+"  /  "+s.Sky+" di "+(s.indoors?Places[10+s.home]:Places[closest<0?1:closest])+"   •   "+(s.Friends+s.Rand(8))+" suka");if(s.feed.Count>12)s.feed.RemoveAt(12);s.Time(10);s.Change(4,0,0,0,6);Done("Cerita dibagikan di dalam game.",Feed);});
        foreach(var n in s.feed)Txt(n,20);foreach(var n in s.news.Take(4))Txt(n,18,muted);
    }
    void Calendar(){
        Sheet("Kalender",Phone);
        Txt("Hari "+s.day+"   /   "+s.Clock+"   /   Musim "+Seasons[s.Season],21,mint);
        Txt(Festivals[s.Season]+" di "+Places[Venue[s.Season]]+" pada hari "+(((s.day-1)/7+1)*7)+".");
        Txt("Kartu pos",24,mint);
        string[] hints={"Taman saat musim semi","Dermaga 16.30 – 19.00","Gang saat hujan","Atap pada malam hari"};
        for(int i=0;i<4;i++)Txt(((s.cards&(1<<i))>0?"✓   ":"○   ")+hints[i],19);
        Do("Tunggu 2 jam",0,120,()=>s.Change(0,-4,4));
        if(s.day>=15)Btn("Tutup satu bab kehidupan",()=>Confirm("Baca epilog?","Cerita tersimpan dan bisa dilanjutkan setelah epilog.",EndingPage,Calendar),true);
        else Txt("Epilog tersedia mulai hari ke-15.",18,muted);
    }
    void EndingPage(){
        int id=s.Ending();Sheet(EndTitles[id],Hud);epilogue=true;Sync();
        Txt("SUDIRMAN   /   HARI "+s.day,18,mint);Txt(Stories[id],27);
        Txt(s.player+"   •   "+s.shifts+" pekerjaan   •   "+s.Friends+" teman",19,muted);
        Btn("Kembali ke judul",Title);
    }
}

}
