using System;
namespace DroneWarfare {
 public sealed class Profile {
    public readonly float span,cruise,response,turn,bank;
    public Profile(float s,float v,float a,float t,float b){span=s;cruise=v;response=a;turn=t;bank=b;}
    // Arcade values in Unity scene units. Positive Z always points forward.
    public static readonly Profile[] All={
        new Profile(1.35f,12,6,125,14),
        new Profile(3.2f,17,3,68,31),
        new Profile(4.4f,22,1.6f,43,22)
    };
    public static bool Hammer(string name){
        string s=(name??"").Replace("-","").ToLowerInvariant();
        return s.Contains("q4d")||s.Contains("hammerhead");
    }
    public static int Priority(int k,string name,bool vertical){
        if(k==0)return vertical?0:Hammer(name)?1:2;
        if(k==2)return Hammer(name)?0:vertical?2:1;
        return vertical?2:Hammer(name)?1:0;
    }
    public float Ease(float from,float to,float dt){
        return from+(to-from)*(1-(float)Math.Exp(-response*Math.Max(0,dt)));
    }
 }
}
