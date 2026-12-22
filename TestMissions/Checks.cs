using System;
using DroneWarfare;
class Checks {
 static void Check(bool ok){if(!ok)throw new Exception("Test failed");}
 static void Main(){
 Check(Designation.Kind("DW_FPV_01")==0 && Designation.Kind("DW_Chaklun")==1 && Designation.Kind("DW_LongRange_B")==2 && Designation.Kind("DW_FPVX")==-1 && Designation.Kind(null)==-1);
 Check(Profile.Hammer("Q-4D Hammerhead") && Profile.Priority(0,"VT",true)<Profile.Priority(0,"jet",false));
 Check(Profile.Priority(2,"Q-4D",false)<Profile.Priority(2,"jet",false));
 foreach(var p in Profile.All){
    float a=0,b=0;
    for(int i=0;i<30;i++)a=p.Ease(a,p.cruise,1f/30);
    for(int i=0;i<120;i++)b=p.Ease(b,p.cruise,1f/120);
    Check(Math.Abs(a-b)<.001f&&a>0&&a<=p.cruise);
 }
 var m=new Match(7,new[]{5,9,16});
 Check(!m.Launch(0,2,Role.Pod)&&!m.Launch(0,2,Role.Guard));
 m.Step(.01f);Check(m.Active.Count==14&&m.Stock[0]==42);
 Check(!m.Launch(0,0,Role.Guard));
 for(int i=0;i<3000&&!m.Done;i++)m.Step(.05f);
 Check(m.Done&&m.Active.Count==0&&m.Blocks[0]>0&&m.Blocks[1]>0);
 Console.WriteLine("Result {0}:{1} after {2} waves",m.HP[0],m.HP[1],m.Wave);
 var x=new Match(4,new[]{100,100,100});
 Check(x.Launch(1,0,Role.Pod)&&!x.Launch(1,0,Role.Pod));
 for(int cap=1;cap<=64;cap++){
 var s=new Match(cap,new[]{0,0,0});
 for(int j=0;j<600;j++){s.Step(.1f); Check(s.Active.Count<=2*cap&&s.Stock[0]>=0&&s.Stock[1]>=0);}
 }
 Console.WriteLine("PASS 64 caps, costs, roles, defense, end and cleanup");
 }
}


