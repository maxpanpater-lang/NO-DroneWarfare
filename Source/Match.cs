using System;
using System.Collections.Generic;
namespace DroneWarfare {
 public enum Role { Attack, Guard, Pod }
 public class Flight {
    public int Kind,Side;
    public Role Job;
    public float Age,Duration;
    public float Progress { get {return Math.Min(1,Age/Duration);} }
 }
 public class Match {
    public readonly List<Flight> Active=new List<Flight>();
    public readonly int[] HP={12,12}, Stock={100,100}, Blocks={0,0};
    public int Wave,Limit;
    public bool Done {get{return HP[0]<=0||HP[1]<=0;}}
    readonly int[] costs;
    float next;
    static readonly int[] kinds={0,1,2,0,1,1,0};
    static readonly Role[] jobs={Role.Guard,Role.Attack,Role.Attack,Role.Pod,Role.Pod,Role.Guard,Role.Attack};
    public Match(int limit,int[] prices){
        Limit=Math.Max(1,Math.Min(64,limit));
        costs=(int[])prices.Clone();
        for(int i=0;i<3;i++) costs[i]=Math.Max(0,Math.Min(100,costs[i]));
    }
    public bool Launch(int side,int k,Role job){
        if(Done||k<0||k>2||side<0||side>1||(k==2&&job!=Role.Attack)||Stock[side]<costs[k])return false;
        int n=0;foreach(var f in Active)if(f.Side==side)n++;
        if(n>=Limit)return false;
        Stock[side]-=costs[k];
        Active.Add(new Flight{Side=side,Kind=k,Job=job,Duration=job==Role.Guard?18:job==Role.Pod?11:14+k*2});
        return true;
    }
    public void Step(float dt){
        if(Done)return;
        next-=dt;
        if(next<=0){
            next=12;
            for(int s=0;s<2;s++){
                Stock[s]=Math.Min(100,Stock[s]+40);
                for(int i=0;i<7;i++){
                    int slot=(i+Wave+s*(Wave%2))%7;
                    Launch(s,kinds[slot],jobs[slot]);
                }
            }
            Wave++;
        }
        foreach(var f in Active)f.Age+=dt;
        foreach(var f in Active){
            if(f.Progress<1||f.Job==Role.Guard)continue;
            int enemy=1-f.Side;
            Flight guard=Active.Find(g=>g.Side==enemy&&g.Job==Role.Guard&&g.Age<g.Duration);
            if(guard!=null){guard.Age=guard.Duration;Blocks[enemy]++;}
            else HP[enemy]=Math.Max(0,HP[enemy]-(f.Kind==2?3:f.Job==Role.Pod?1:2));
        }
        Active.RemoveAll(f=>f.Progress>=1);
        if(Done)Active.Clear();
    }
 }
}
