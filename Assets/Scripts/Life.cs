using System;
using System.Collections.Generic;
using System.Linq;

namespace Senja {
[Serializable] public class Resident {
    public string name, memory="Belum berkenalan";
    public int job, house, cash=250, mood=58, bond, last, promise, couple=-1, stage;
    public bool dating, married;
    public int Destination(int minute,int season,int day) {
        int hour=minute/60;
        if(hour<7 || hour>=22) return house;
        if(hour<9) return job%2;
        if(hour<17 && day%7!=0) return Life.Office[job];
        if(day%7==0) return Life.Venue[season];
        return (hour+job)%3==0?8:(season==1?9:1);
    }
}
[Serializable] public class Life {
    public const int Version=1;
    public static readonly string[] Places={"Maison Roti","Kopi Riviera","Mini Mart","Buku Sore","Florista","Studio Mode","Salon Awan","Menara Karya","Taman Luma","Seaside","Kos Sari","Rumah Nusa","City Apartment VIP","Mansion VIP","Atap Senja","Gang Melati","Halte Selatan","Studio Lensa","Bistro Pagi","Cinema Luma","Opera House","Seaside Apartment","Piazza Aurora"};
    public static readonly string[] Seasons={"Semi","Panas","Gugur","Dingin"}, Festivals={"Pekan bunga","Konser dermaga","Pasar panen","Malam lentera"};
    public static readonly int[] Venue={8,9,2,1}, Office={1,0,7,7,17,17,17};
    public static readonly string[] Jobs={"Barista","Pembuat roti","Desainer grafis","Programmer","Fotografer","Kreator konten","Editor video"};
    public static readonly string[] Ranks={"Pemula","Junior","Profesional","Senior","Pemimpin"};
    public static readonly string[] Items={"Kasur","Lemari","Sofa","Meja makan","Rak buku","Monstera","Lampu","Karpet","Mesin kopi","Oven","Tablet gambar","PC kerja","Kamera","Mikrofon","Monitor","Bantal hewan","Lampion VIP"};
    public static readonly int[] Costs={950,850,1650,740,580,125,265,380,1450,1700,2600,4250,2700,850,1280,190,575}, Rent={1500,3400,6200,17500,8500}, Purchase={0,5500,12500,45000,19000};
    public static readonly string[] PetNames={"Mochi","Kopi","Ubi"}, Names={"Rani","Arga","Sora","Rio","Nara","Juno","Sinta","Bima","Tara","Aji","Aya","Dani"};
    public static readonly string[] EndTitles={"A Happy Family","Happy Alone","The Dreamer","The Debt Cycle","The Lonely Road","A Peaceful Goodbye","The Life I Chose"};
    public static readonly string[] Stories={
        "Teko bersiul dan dua cangkir menunggu di meja. Setelah semua kepindahan itu, kamu hafal betul bunyi langkah seseorang yang pulang.",
        "Kamu membawa satu buku dan memesan satu kopi. Seperti biasa, kamu memilih meja dekat jendela. Hari ini sepenuhnya milikmu.",
        "Di balik bingkai karya pertamamu masih ada coretan pesanan yang salah. Kamu tersenyum saat seorang pemula meminta saran.",
        "Ketika tagihan datang lagi, kamu membuka buku catatan. Di halaman terakhir kamu tulis tiga hal yang masih bisa dimulai dari awal.",
        "Kamu berjalan menyusuri toko yang berganti nama. Ada nomor lama di ponselmu. Di halte, kamu mulai mengetik satu kata. Hai.",
        "Bertahun-tahun kemudian, saat tubuhmu akhirnya lelah, kamu mendengar suara pelabuhan dari balik tirai. Cahaya pagi mengantar perpisahanmu dengan lembut.",
        "Di belakang empat kartu pos ada nama orang-orang yang kamu bantu dan mimpi yang sempat berubah. Tak ada jadwal besok di sana. Hanya tulisan tanganmu sendiri. Aku memilih hidup ini."};
    public int version=Version, day=1, minute=1120, money=500, bank, debt, arrears, home, rep=50, goodwill=15, credit=65, pet=-1, care=50, business=-1, partner=-1, warnings, fired=-1, hired=-1, seed=816, weather=1, cards, eventDay, gigs, posts, happyDays, tiredDays, debtDays, friendDays, shifts, quality=1, track=-1;
    public int[] style={0,0,0,0,0,0,0,0,0,0,0}, needs={76,12,88,90,58,85}, skill=new int[7], prep=new int[7], furniture=new int[17];
    public int lastShift, lastRisk, snacks, stolen, reported, hunger=85,thirst=80;
    public List<string> food=new List<string>();
    public int[] interview=new int[7];
    public bool Daily(int startDay){
        if(startDay!=day||!Available||needs[2]<23)return false;
        lastShift=day;Time(480);
        Change(0,8,-23,0,6,-5);money+=95;rep=Cap(rep+12);goodwill=Cap(goodwill+4);fired=-1;gigs++;
        if(gigs==1)Remember("Pertama kali kerja harian");
        return true;
    }
    public bool Report(){
        if(stolen<=0||reported==lastRisk||day-lastRisk>1)return false;
        reported=lastRisk;int found=Rand(100)<45?stolen/2:0;money+=found;
        News(found>0?"Bukti cocok • polisi mengembalikan "+found+"k.":"Laporan dicatat. Belum ada barang ditemukan.");
        Time(40);return true;
    }
    public bool Checkout(string name,int n,int price){
        if(n<1||n>10||price<1||price>500||food.Count+n>30||!Pay(n*price))return false;
        for(int i=0;i<n;i++)food.Add(name);
        snacks=food.Count;Time(3);return true;
    }
    public void EatAt(int index){
        if(index<0||index>=food.Count)return;
        var n=food[index];bool drink=n.Contains("Kopi")||n.Contains("Latte")||n.Contains("Susu")||n.Contains("Air ");
        food.RemoveAt(index);snacks=food.Count;
        Time(12);Change(5,-5,drink?14:24,3);
        hunger=Cap(hunger+(drink?5:38));thirst=Cap(thirst+(drink?55:4));
    }
    public bool locked=true,firstPerson;
    public float sensitivity=1;
    public int floor=4,visit=-1;
    public int[] turn=new int[17];
    public float[] dx=new float[17],dz=new float[17];
    public List<string> memories=new List<string>();
    public int HomeId=>home==4?21:10+home;
    public bool Available=>day!=lastShift && (day-1)%7<5 && minute>=360 && minute<=960;
    public int Wage(int j,bool free)=>free?15+Level(j)*7:new[]{165,170,195,235,190,180,200}[j]+Level(j)*50;
    public void Remember(string t){memories.Insert(0,"H"+day+"   "+t);if(memories.Count>64)memories.RemoveAt(64);}
    public int Theft(string kind){
        if(money<100||lastRisk==day)return 0;
        lastRisk=day; int lost=Math.Min(350,money*(15+Rand(19))/100);money-=lost;stolen=lost;Change(-6,9);
        News(kind+" • Tunai hilang "+lost+"k. Tabungan aman.");return lost;
    }
    public float x=-29.35f,z=-8.36f,yaw=-26, music=.56f, sound=.7f;
    public bool vip, walking, indoors, started;
    public string player="Kirana";
    public Resident[] people=new Resident[12];
    public List<string> news=new List<string>(),feed=new List<string>();
    public Life(){
        for(int i=0;i<people.Length;i++)people[i]=new Resident{name=Names[i],job=i%7,house=10+i%4};
        furniture[0]=1;furniture[1]=4;
        News("Selamat datang di Sudirman. Lowongan pertama tersedia di Kopi Riviera.");
    }
    public int Season=> (day-1)/7%4;
    public int Due=>Rent[home]+180;
    public int Friends=>people.Count(r=>r.bond>=40);
    public int Level(int j)=>Math.Min(4,skill[j]/4);
    public string Clock=>string.Format("{0:00}.{1:00}",minute/60,minute%60);
    public string Sky=>weather==0?"Cerah":weather==2?"Berkabut":Season==3?"Salju":"Hujan";
    public int Rand(int max){seed=(int)(((long)seed*48271)%2147483647);return seed%max;}
    public void News(string text){news.Insert(0,"H"+day+"   "+text);if(news.Count>28)news.RemoveAt(28);}
    public static int Cap(int n)=>Math.Min(100,Math.Max(0,n));
    public void Change(int joy=0,int stress=0,int energy=0,int health=0,int social=0,int clean=0){
        int[] d={joy,stress,energy,health,social,clean};
        for(int i=0;i<6;i++)needs[i]=Cap(needs[i]+d[i]);
    }
    public void Time(int m){
        while(m>0){
            int step=Math.Min(60-minute%60,m);minute+=step;m-=step;
            if(minute%60==0){
                hunger=Cap(hunger-3);thirst=Cap(thirst-4);
                if(hunger<12||thirst<12)Change(0,1,-2,needs[3]>18?-1:0);
                Change(needs[1]>=80?-2:0,needs[2]<8?2:0,-1,needs[5]<10||needs[2]==0?-1:0,-1,-1);
                if(minute%360==0)weather=Rand(5)<2?1:Rand(4)==0?2:0;
            }
            if(minute>=1440){minute=0;NextDay();}
        }
    }
    void NextDay(){
        if(needs[0]>=65)happyDays++;
        if(needs[3]<35||needs[2]<10)tiredDays++;
        if(debt+arrears>120)debtDays++;
        if(Friends>0)friendDays++;
        day++;
        if(day%7==0)News(Festivals[Season]+" hari ini di "+Places[Venue[Season]]+".");
        if(day%7==1)News("Musim "+Seasons[Season]+" tiba. Festival di hari ketujuh.");
        if(!locked && !indoors && Rand(100)<13)Theft("Kemalingan saat rumah tidak terkunci");
        if((day-1)%30==0){
            int bill=Due;
            if(arrears>0){bill+=10;credit=Cap(credit-8);}
            int paid=Math.Min(money,bill);money-=paid;int transfer=Math.Min(bank,bill-paid);bank-=transfer;paid+=transfer;arrears+=bill-paid;
            News("Sewa, listrik & internet "+bill+"k. Tunggakan "+arrears+"k.");
            if(paid<bill)Change(-4,9);else credit=Cap(credit+4);
        }
        if(debt>0)debt+=(debt+49)/50;
        if(arrears>3400 && home>0){home=0;News("Kontrak berakhir. Kamu kembali ke kos.");}
        if(debt+arrears>5100 && credit>0){credit=0;business=-1;News("Insolvensi. Usaha ditutup. Pulihkan kredit lewat pembayaran dan kerja harian.");}
        if(business>=0){int income=Rand(94)-22+Level(business)*7;money+=income;News("Usaha "+Jobs[business]+" hari ini "+income+"k.");}
        if(Rand(8)==0){money-=30;News("Perbaikan pipa mendadak 30k.");}
        if(money<0){arrears-=money;money=0;}
        if(pet>=0)care=Cap(care-8);
        for(int i=0;i<people.Length;i++){
            var r=people[i];r.cash+=Rand(86)-33;r.mood=Cap(r.mood+Rand(23)-10);
            if(r.promise>0&&day>r.promise){
                r.bond=Cap(r.bond-13);r.memory="Kamu lupa janji kita.";goodwill=Cap(goodwill-6);r.promise=0;News(r.name+" menunggu kabar darimu.");
            }
            if(r.cash<70||Rand(34)==0){r.job=Rand(7);r.cash+=75;News(r.name+" kini bekerja sebagai "+Jobs[r.job]+".");}
            if(r.cash>750){r.house=10+(r.house-9)%4;r.cash-=420;News(r.name+" pindah ke "+Places[r.house]+".");}
            if(i==partner||r.stage>=2||Rand(11)!=0)continue;
            if(r.couple<0){
                int k=Rand(people.Length);if(k==i||k==partner||people[k].stage>=2||people[k].couple>=0)continue;
                r.couple=k;people[k].couple=i;News(r.name+" berteman dengan "+people[k].name+".");
            } else {
                var p=people[r.couple];
                if(r.mood<32){News(r.name+" dan "+p.name+" berselisih.");r.couple=p.couple=-1;r.dating=p.dating=r.married=p.married=false;}
                else if(!r.dating){r.dating=p.dating=true;News(r.name+" dan "+p.name+" mulai berkencan.");}
                else if(!r.married){r.married=p.married=true;News(r.name+" dan "+p.name+" menikah di taman.");}
            }
        }
    }
    public bool Pay(int cost){if(money<cost)return false;money-=cost;return true;}
    public int Chance(int j,bool freelance){
        int difficulty=Level(j)*9+(freelance?13:0);
        return Math.Min(96,Math.Max(9,33+Math.Min(20,skill[j])*3+prep[j]*14+(furniture[8+j]>0?10:0)
            +needs[2]/5+needs[3]/10-needs[1]/4+rep/8-difficulty-(minute>1200?14:0)));
    }
    public string Work(int j,bool freelance,bool success){
        if(needs[2]<23||needs[3]<10)return "Perlu istirahat.";
        if(!freelance&&!Available)return "Shift tidak tersedia.";
        if(!freelance)lastShift=day;
        int tier=Level(j);
        prep[j]=0;shifts++;Time(freelance?120:480);Change(success?5:-5,success?8:17,-23,-2,3,-7);
        string result;
        if(success){
            int income=Wage(j,freelance);skill[j]++;rep=Cap(rep+5);warnings=Math.Max(0,warnings-1);
            if(shifts==1)Remember("Upah pertama sebagai "+Jobs[j]);
            money+=income;result="Pesanan tuntas. +"+income+"k";
            if(Level(j)>tier){result+=" • Naik ke "+Ranks[Level(j)];News(player+" naik tingkat di bidang "+Jobs[j]+".");}
        }else{
            rep=Cap(rep-10);result="Klien membatalkan pesanan. Reputasi -10.";
            if(!freelance && ++warnings>=3){
                fired=j;hired=-1;warnings=0;skill[j]=Math.Max(0,skill[j]-2);result="Kontrak dihentikan. Kerja harian untuk melamar lagi.";
            }
        }
        return result;
    }
    public string Social(int i,int action){
        var r=people[i];
        int delta=0;
        switch(action){
            case 0:delta=r.last==day?2:10;r.last=day;r.memory=r.bond<20?"Senang berkenalan. Sampai jumpa lagi!":"Aku masih ingat obrolan kita di Sudirman.";break;
            case 1:if(!Pay(15))return "Butuh 15k.";delta=13;r.memory="Terima kasih untuk bunganya.";break;
            case 2:if(r.promise>0)return "Janji sudah ada.";r.promise=day+1;r.memory="Bisa bantu antar paket sebelum lusa?";break;
            case 3:if(r.promise==0)return "Tidak ada janji.";r.promise=0;delta=18;goodwill=Cap(goodwill+9);money+=20;r.memory="Paketnya sudah tiba. Ini 20k untukmu.";break;
            case 4:if(r.bond<45||r.married||partner>=0||r.couple>=0)return "Butuh 45 kedekatan dan kalian berdua lajang.";partner=i;r.stage=2;delta=10;r.memory="Aku ingin lebih sering bersamamu.";break;
            case 5:if(partner!=i||r.bond<80||r.stage!=2)return "Butuh pasangan dengan kedekatan 80.";r.stage=3;r.memory="Selamat datang di rumah, sayang.";News(player+" dan "+r.name+" menikah.");break;
            case 6:if(partner!=i)return "Kalian bukan pasangan.";partner=-1;r.stage=0;delta=-25;r.memory="Semoga kamu menemukan jalanmu.";break;
        }
        r.bond=Cap(r.bond+delta-(needs[5]<20?3:0));r.mood=Cap(r.mood+delta/2);
        if(r.stage<2)r.stage=r.bond>=40?1:0;
        Change(5,-5,-2,0,16);Time(action==3?60:20);return r.memory;
    }
    public int Ending(){
        if(debt+arrears>350&&debtDays>=3)return 3;
        if(day>=29 && (tiredDays>=6||needs[3]<40||day>=57))return 5;
        if(cards==15&&happyDays>=7&&friendDays>=4&&rep>=70&&goodwill>=50&&needs[3]>=60&&arrears==0)return 6;
        if(partner>=0&&people[partner].stage==3&&people[partner].bond>=65&&friendDays>=3)return 0;
        if(skill.Max()>=12||business>=0)return 2;
        if(friendDays<3&&happyDays<day/2&&Friends==0)return 4;
        return 1;
    }
    public bool Valid(){
        if(turn==null||turn.Length!=17)turn=new int[17];
        if(dx==null||dx.Length!=17)dx=new float[17];
        if(dz==null||dz.Length!=17)dz=new float[17];
        if(memories==null)memories=new List<string>();
        if(food==null)food=new List<string>();
        if(interview==null||interview.Length!=7)interview=new int[7];
        if(floor<3||floor>12)floor=4;
        if(!(sensitivity>=.5f&&sensitivity<=2))sensitivity=1;
        if(version!=Version||day<1||minute<0||minute>=1440||people?.Length!=12||needs?.Length!=6||style?.Length!=11||
           furniture?.Length!=17||skill?.Length!=7||prep?.Length!=7||home<0||home>4||quality<0||quality>2||
           pet< -1||pet>2||partner< -1||partner>=12||track< -1||track>7||hired< -1||hired>=7||
           news==null||feed==null||seed<1||float.IsNaN(x)||float.IsNaN(z)||Math.Abs(x)>60||Math.Abs(z)>56)return false;
        int[] limits={2,5,3,5,2,4,3,7,4,3,4};
        for(int i=0;i<style.Length;i++)if(style[i]<0||style[i]>=limits[i])return false;
        return people.All(r=>r!=null&&r.job>=0&&r.job<7&&r.house>=10&&r.house<14&&r.couple>=-1&&r.couple<12&&r.stage>=0&&r.stage<=3)
            &&needs.All(v=>v>=0&&v<=100)&&furniture.All(v=>v>=0&&v<=12);
    }
}
}
