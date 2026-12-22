using System;
using UnityEngine;
namespace DroneWarfare {
 public partial class Plugin {
    GameObject course,craft,studio,range;
    Camera feed;
    RenderTexture film;
    GameState entered;
    bool filter,follow,showroom,changeCourse,freeze;
    float spin,velocity,yaw,roll,elapsed,climb,steer;
    int gate,lap;
    readonly Vector3[] gates={
        new Vector3(0,7,-24),new Vector3(0,8,7),new Vector3(9,11,38),
        new Vector3(42,14,57),new Vector3(78,13,39),new Vector3(85,10,0),
        new Vector3(76,8,-40),new Vector3(40,11,-66),new Vector3(5,9,-54)};
    readonly Transform[] rings=new Transform[9];
    const int layer=29;
    void Layer(Transform t){
        t.gameObject.layer=layer;
        foreach(Transform child in t)Layer(child);
    }
    void EndCourse(){
        if(feed){feed.enabled=false;feed.targetTexture=null;}
        if(film){film.Release();Destroy(film);}
        if(course){course.SetActive(false);Destroy(course);}
        course=craft=studio=range=null;feed=null;film=null;changeCourse=false;
    }
    void StartCourse(){
        Clear();ResetNative();Assets();
        entered=GameManager.gameState;
        course=new GameObject("DW_FlightSchool");
        course.transform.position=new Vector3(0,-500,0);
        studio=Node("Showroom",course.transform,Vector3.zero);
        range=Node("Circuit",course.transform,Vector3.zero);
        var sun=Node("Key",course.transform,Vector3.zero).AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=2.1f;sun.cullingMask=1<<layer;
        sun.transform.rotation=Quaternion.Euler(46,-32,0);
        var fill=Node("Rim",course.transform,Vector3.zero).AddComponent<Light>();
        fill.type=LightType.Directional;fill.intensity=1.1f;fill.color=new Color(.64f,.82f,1);
        fill.cullingMask=1<<layer;fill.transform.rotation=Quaternion.Euler(24,152,0);
        feed=Node("DW_FPV",course.transform,Vector3.zero).AddComponent<Camera>();
        feed.clearFlags=CameraClearFlags.SolidColor;feed.cullingMask=1<<layer;feed.nearClipPlane=.045f;feed.farClipPlane=700;
        int w=Mathf.Clamp(Screen.width,800,1920);
        film=new RenderTexture(w,Mathf.Max(400,Mathf.RoundToInt(w*Screen.height/(float)Mathf.Max(1,Screen.width))),24);
        film.Create();feed.targetTexture=film;feed.aspect=film.width/(float)film.height;
        var t=range.transform;
        Landscape(t);
        Box(t,4,0,0,0,18,.1f,180);
        for(int i=-14;i<=14;i++){
            Box(t,2,0,.065f,6*i,.24f,.025f,3.8f);
            for(int j=-1;j<=1;j+=2)Box(t,0,j*8.6f,.13f,6*i,.21f,.2f,.21f);
        }
        for(int j=-1;j<=1;j+=2)Box(t,2,8*j,.07f,0,.1f,.03f,178);
        for(int i=0;i<6;i++){
            float z=i*20-53;
            Box(t,2,-27,3,z,16,6,16);Box(t,4,-18.95f,2.4f,z,.3f,4.8f,12);
            Box(t,1,-18.8f,5.25f,z,.4f,.45f,15);
            Box(t,3,-27,6.2f,z,17,.6f,17);
            Box(t,2,109,3,z,12,6,13);Box(t,0,102.9f,5,z,.2f,.65f,13);
        }
        Box(t,2,28,8,18,4,16,4);Box(t,4,28,16,18,8,3,8);Box(t,0,28,17.6f,18,8.5f,.3f,8.5f);
        for(int i=0;i<gates.Length;i++){
            var r=Node("Checkpoint",t,gates[i]).transform;rings[i]=r;
            Vector3 axis=gates[(i+1)%9]-gates[(i+8)%9];axis.y=0;r.rotation=Quaternion.LookRotation(axis);
            for(int j=0;j<20;j++){
                float a=j*Mathf.PI/10;
                Box(r,0,5*Mathf.Sin(a),5*Mathf.Cos(a),0,1.51f,.29f,.42f).transform.localRotation=Quaternion.Euler(0,0,-18*j);
            }
            Box(r,4,0,-(gates[i].y+5)/2,0,.24f,gates[i].y-5,.24f);
        }
        var deck=studio.transform;
        Box(deck,4,0,-.43f,0,120,.05f,120);
        for(int j=-15;j<=15;j++){
            Box(deck,3,j*.4f,-.402f,0,.004f,.003f,12);
            Box(deck,3,0,-.402f,j*.4f,12,.003f,.004f);
        }
        for(int j=0;j<72;j++){
            float a=j*Mathf.PI/36;
            Box(deck,j%6==0?0:2,.74f*Mathf.Sin(a),-.395f,.74f*Mathf.Cos(a),.008f,.005f,j%6==0?.08f:.024f).transform.localRotation=Quaternion.Euler(0,5*j,0);
        }
        Layer(course.transform);
        follow=showroom=freeze=false;spin=36;ResetFlight();
    }
    void Highlight(){
        for(int i=0;i<rings.Length;i++)
            for(int j=0;j<20;j++)rings[i].GetChild(j).GetComponent<Renderer>().sharedMaterial=paint[gate==i?1:0];
    }
    void ResetFlight(){
        if(craft){craft.SetActive(false);Destroy(craft);}
        craft=Instantiate(models[kind],course.transform,false);Layer(craft.transform);
        craft.SetActive(true);
        range.SetActive(!showroom);studio.SetActive(showroom);
        craft.transform.localScale=Vector3.one*(showroom?1:Profile.All[kind].span);
        craft.transform.localPosition=showroom?Vector3.zero:new Vector3(0,7,-48);
        craft.transform.localRotation=Quaternion.identity;
        feed.fieldOfView=showroom?32:78;
        feed.backgroundColor=showroom?new Color(.066f,.1f,.15f):new Color(.42f,.66f,.84f);
        yaw=roll=elapsed=velocity=steer=climb=0;gate=lap=0;Highlight();
        FlightStep(0,0,0,0);DrawCourseHUD();
    }
    void FlightStep(float dt,float turn,float power,float vertical){
        var t=craft.transform;var c=feed.transform;var p=Profile.All[kind];
        if(showroom){
            spin+=dt*13;
            c.localPosition=Quaternion.Euler(0,spin,0)*new Vector3(0,.91f,1.79f);
            c.LookAt(t);return;
        }
        steer=p.Ease(steer,turn,dt);
        velocity=p.Ease(velocity,p.cruise*(kind==0?power:Mathf.Clamp(.65f+power*.4f,.25f,1.05f)),dt);
        climb=p.Ease(climb,vertical*7,dt);yaw+=steer*p.turn*dt;
        roll=p.Ease(roll,-steer*p.bank,dt);
        var heading=Quaternion.Euler(0,yaw,0);
        var pos=t.localPosition+(heading*Vector3.forward*velocity+Vector3.up*climb)*dt;
        pos.y=Mathf.Clamp(pos.y,1,57);
        if(Mathf.Abs(pos.x-40)>135||Mathf.Abs(pos.z)>118){ResetFlight();return;}
        t.localPosition=pos;
        t.localRotation=heading*Quaternion.Euler((kind==0?velocity*.62f:0)-climb*1.6f,0,roll);
        elapsed+=dt;
        if((pos-gates[gate]).sqrMagnitude<Mathf.Pow(5-.32f*p.span,2)){
            gate=(gate+1)%gates.Length;if(gate==0)lap++;Highlight();
        }
        c.localPosition=pos+heading*(follow?new Vector3(0,2.1f,-p.span-4):new Vector3(0,.25f,p.span*.54f));
        c.localRotation=heading*Quaternion.Euler(follow?9:0,0,follow?0:roll*.5f);
    }
    float Axis(KeyCode plus,KeyCode minus){return (Input.GetKey(plus)?1:0)-(Input.GetKey(minus)?1:0);}
    void CourseUpdate(){
        if(changeCourse){
            changeCourse=false;
            if(course){EndCourse();ResetNative();return;}
            if(GameManager.gameState==GameState.Menu||(GameManager.gameState==GameState.SinglePlayer&&Time.timeScale==0))StartCourse();
            else Message("Parcours im Hauptmenü oder bei Pause starten.");
        }
        if(!course)return;
        if(entered!=GameManager.gameState||(entered==GameState.SinglePlayer&&Time.timeScale>0)){EndCourse();ResetNative();return;}
        RefreshHUD();
        if(!freeze)FlightStep(Mathf.Min(Time.unscaledDeltaTime,.08f),Axis(KeyCode.D,KeyCode.A),Axis(KeyCode.W,KeyCode.S),Axis(KeyCode.E,KeyCode.Q));
    }
 }
}




