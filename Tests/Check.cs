using System;
using System.Linq;
using Senja;
public static class Check {
    static int total;
    static void Assert(bool test,string label){total++;if(!test)throw new Exception(label);}
    public static void Main(){
        var s=new Life();
        Assert(s.Valid(),"default");
        for(int j=0;j<7;j++){
            s=new Life();int a=s.Chance(j,false);
            s.prep[j]=1;Assert(s.Chance(j,false)>a,"prep");
            s.furniture[8+j]=5;Assert(s.Chance(j,false)>a+14,"equipment");
            s.needs[2]=3;s.needs[1]=91;Assert(s.Chance(j,false)<a,"fatigue");
            for(int k=0;k<4;k++)s.Work(j,false,true);
            Assert(s.Level(j)==1,"promotion");
            for(int k=0;k<3;k++)s.Work(j,false,false);
            Assert(s.fired==j,"dismissal");
        }
        s=new Life();s.Social(0,2);s.Time(2880);Assert(s.people[0].promise==0&&s.goodwill<15,"promise");
        s=new Life();s.Time(3*1440);Assert(s.money<=195,"bills");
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
            if(i==2)for(int k=0;k<12;k++)s.Work(0,false,true);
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
