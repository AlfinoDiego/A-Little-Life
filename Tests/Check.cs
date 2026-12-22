using System;
using System.Linq;
using Senja;
public static class Check {
    static int total;
    static void Assert(bool test,string label){total++;if(!test)throw new Exception(label);}
    public static void Main(){
        var s=new Life();
        Assert(s.Valid(),"default");
        Assert(s.Checkout("Air mineral",2,6)&&s.money==488&&s.snacks==2,"two waters");
        Assert(!s.Checkout("Croissant",10,65)&&s.money==488&&s.snacks==2,"insufficient cash");
        s.thirst=13;s.EatAt(0);Assert(s.thirst==68&&s.food.Count==1&&s.snacks==1,"drink");
        s=new Life();s.minute=960;
        Assert(s.Daily(s.day)&&s.day==2&&s.minute==0&&s.lastShift==1,"overnight shift counted by start day");
        Assert(!s.Daily(s.day),"no new shift at midnight");
        s.Time(480);Assert(s.Daily(s.day)&&!s.Available,"shift lock");
        int cash=s.money;s.Work(2,false,true);Assert(s.money==cash,"regular after daily rejected");
        s=new Life();s.needs[2]=12;s.minute=420;
        Assert(!s.Daily(s.day)&&s.lastShift==0,"exhaustion protects quota");
        s=new Life();s.money=0;s.bank=2500;s.day=30;s.Time(320);
        Assert(s.bank==820,"rent deducted from bank");
        s=new Life();s.Theft("Jambret");Assert(s.Report()&&!s.Report(),"police report once");
        for(int j=0;j<7;j++){
            s=new Life();int a=s.Chance(j,false);
            s.prep[j]=1;Assert(s.Chance(j,false)>a,"prep");
            s.furniture[8+j]=5;Assert(s.Chance(j,false)>a+14,"equipment");
            s.needs[2]=3;s.needs[1]=91;Assert(s.Chance(j,false)<a,"fatigue");
            s.minute=480;s.needs[2]=100;
            Assert(s.Available,"workday start");
            s.Work(j,false,true);int money=s.money;
            s.Work((j+1)%7,false,true);Assert(s.money==money,"no extra shift after switching");
            for(int k=0;k<3;k++){s.needs[2]=100;s.Work(j,true,true);}
            Assert(s.skill[j]==4,"multiple projects");
            Assert(s.Level(j)==1,"promotion");
            for(int k=0;k<3;k++){s.day=k+2;s.minute=540;s.needs[2]=100;s.Work(j,false,false);}
            Assert(s.fired==j,"dismissal");
        }
        s=new Life();s.Social(0,2);s.Time(2880);Assert(s.people[0].promise==0&&s.goodwill<15,"promise");
        s=new Life();s.money=5000;s.Time(30*1440);Assert(s.money<=3320,"monthly bills");
        s=new Life();s.bank=900;int amount=s.Theft("Copet");Assert(amount>0 && s.money==500-amount && s.bank==900 && s.Theft("Copet")==0,"bank safe");
        s.day=6;s.minute=500;Assert(!s.Available,"weekend");
        s.day=8;s.minute=961;Assert(!s.Available,"no overnight shift");
        s.home=4;s.x=-57;s.z=50;Assert(s.Valid()&&s.HomeId==21,"seaside and new bounds");
        s=new Life();
        for(int i=0;i<500;i++){
            s.Time(1440);
            Assert(s.Valid()&&s.needs.All(v=>v>=0&&v<=100)&&s.news.Count<=28,"calendar");
            foreach(var r in s.people)Assert(r.couple<0||s.people[r.couple].couple==Array.IndexOf(s.people,r),"NPC");
        }
        for(int i=0;i<7;i++){
            s=new Life();
            if(i==0||i==6){
                for(int a=0;a<5;a++)s.Social(0,1);
                s.Social(0,4);s.Social(0,1);s.Social(0,5);
            }
            if(i==6){s.cards=15;s.goodwill=55;s.rep=80;}
            if(i==2)for(int k=0;k<12;k++){s.needs[2]=100;s.Work(0,true,true);}
            if(i==5||i==6)s.money=1600;
            if(i==3)s.debt=400;
            if(i==4)s.needs[0]=5;
            while(s.day<(i==5?29:15)){
                if(i!=5)s.Change(0,-90,100,100,0,100);
                s.Time(1440);
            }
            Assert(s.Ending()==i,"ending "+i+" got "+s.Ending());
        }
        s=new Life();
        s.style[0]=7;Assert(!s.Valid(),"invalid avatar");
        s=new Life();s.people[7].job=44;Assert(!s.Valid(),"invalid job");
        s=new Life();s.Time(7*1440);Assert(s.Season==1,"summer");
        s.Time(7*1440);Assert(s.Season==2,"autumn");
        s.Time(7*1440);Assert(s.Season==3,"winter");
        s.Time(7*1440);Assert(s.Season==0,"spring");
        Console.WriteLine(total+" checks passed");
    }
}
