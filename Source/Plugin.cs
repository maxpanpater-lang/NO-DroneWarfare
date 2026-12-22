using System;
using System.IO;
using System.Collections.Generic;
using BepInEx;
using UnityEngine;
using U=UnityEngine.Object;
namespace DroneWarfare {
 [BepInPlugin("de.maxgraue.dronewarfare","Drone Warfare","2.0.0")]
 public partial class Plugin:BaseUnityPlugin {
    Match match;
    GameObject root;
    Airbase home;
    FactionHQ faction;
    readonly Dictionary<Flight,GameObject> live=new Dictionary<Flight,GameObject>();
    readonly List<U> owned=new List<U>();
    Material[] paint;
    GameObject[] models;
    Shader shader;
    AudioClip ping;
    string note;
    float until;
    int limit;
    int[] costs;
    bool debug;
    static readonly string[] names={"FPV","Chaklun","LongRange"};
    void Awake(){
        limit=Config.Bind("Test","Limit",7,"Units per faction, 1 to 64").Value;
        costs=new int[3];
        for(int i=0;i<3;i++)costs[i]=Config.Bind("Costs",names[i],new[]{5,9,16}[i],"Local points").Value;
        debug=Config.Bind("Test","Debug",false,"Log waves").Value;
        Logger.LogInfo("Drone Warfare 2.0 | Ctrl+F10 Course | Ctrl+F7 Operations | Ctrl+F8 Exercise");
    }
    void Message(string s){note=s;until=Time.unscaledTime+5;Logger.LogInfo(s);}
    T Own<T>(T obj) where T:U {owned.Add(obj);return obj;}
    Material Mat(Color c){
        var m=Own(new Material(shader));m.color=c;return m;
    }
    GameObject Node(string id,Transform parent,Vector3 pos){
        var o=new GameObject(id);o.transform.SetParent(parent,false);o.transform.localPosition=pos;return o;
    }
    GameObject Box(Transform parent,int color,float x,float y,float z,float w,float h,float d){
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.layer=2;
        var col=o.GetComponent<Collider>();col.enabled=false;Destroy(col);
        o.transform.SetParent(parent,false);o.transform.localPosition=new Vector3(x,y,z);
        o.transform.localScale=new Vector3(w,h,d);o.GetComponent<Renderer>().sharedMaterial=paint[color];return o;
    }
    GameObject LoadModel(int k){
        string path=Path.Combine(Path.GetDirectoryName(Info.Location),"Private",names[k]+".dwm");
        if(!File.Exists(path))return null;
        using(var r=new BinaryReader(File.OpenRead(path))){
            int n=r.ReadInt32(),groups=r.ReadInt32();
            if(n<3||n>65534||groups<1||groups>5)throw new InvalidDataException();
            var mesh=Own(new Mesh());var pts=new Vector3[n];var uv=new Vector2[n];
            for(int i=0;i<n;i++){
                pts[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
            }
            var bounds=new Bounds(pts[0],Vector3.zero);
            foreach(var point in pts)bounds.Encapsulate(point);
            float extent=Mathf.Max(bounds.size.x,Mathf.Max(bounds.size.y,bounds.size.z));
            if(!(extent>0)||float.IsInfinity(extent))throw new InvalidDataException();
            var rotation=Quaternion.Euler(0,k==2?180:0,0);
            for(int i=0;i<n;i++)pts[i]=rotation*((pts[i]-bounds.center)/extent);
            mesh.vertices=pts;mesh.uv=uv;mesh.subMeshCount=groups;
            var mats=new Material[groups];
            for(int j=0;j<groups;j++){
                int count=r.ReadInt32(),bytes=r.ReadInt32();
                if(count<0||count>600000||count%3!=0||bytes<0||bytes>16000000)throw new InvalidDataException();
                var ids=new int[count];for(int i=0;i<count;i++){ids[i]=r.ReadInt32();if(ids[i]<0||ids[i]>=n)throw new InvalidDataException();}
                mesh.SetTriangles(ids,j);mats[j]=Mat(Color.white);
                if(bytes>0){
                    var tex=Own(new Texture2D(2,2));
                    if(!ImageConversion.LoadImage(tex,r.ReadBytes(bytes),true))throw new InvalidDataException();
                    mats[j].mainTexture=tex;
                }
            }
            mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.UploadMeshData(true);
            var o=Node(names[k],library.transform,Vector3.zero);o.SetActive(false);
            o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterials=mats;
            return o;
        }
    }
    void Station(int s,int type){
        float x=(s==0?-1:1)*44;
        var t=Node(new[]{"DW_AttackStation","DW_DefenseStation","DW_Hangar"}[type],root.transform,new Vector3(x,0,(type-1)*14)).transform;
        Box(t,2,0,.1f,0,10,.2f,11);
        Box(t,3,0,1.7f,0,8,3,7);
        Box(t,s,0,3.3f,0,8.4f,.3f,7.4f);
        if(type==0){
            for(int i=-3;i<=3;i++)Box(t,2,i,1.7f,-3.54f,.14f,2.95f,.16f);
            Box(t,s,0,2,-3.7f,7,.55f,.15f);
        }else if(type==1){
            for(int i=-1;i<=1;i++){
                Box(t,2,i*2,4.6f,0,.14f,2.6f,.14f);
                lights.Add(Box(t,s,i*2,6,0,.36f,.3f,.36f).transform);
            }
            Box(t,4,0,2,-3.6f,6,.9f,.2f);
        }else{
            Box(t,4,0,1.5f,-3.55f,6,2.6f,.1f);
            for(int i=1;i<=4;i++)Box(t,2,0,i*.55f,-3.65f,6,.06f,.1f);
        }
        var c=t.gameObject.AddComponent<BoxCollider>();c.isTrigger=true;c.center=Vector3.up*1.7f;c.size=new Vector3(8,3,7);t.gameObject.layer=2;
    }
    GameObject Spawn(Flight f){
        var o=Node("DW_"+names[f.Kind],root.transform,Vector3.zero);var t=o.transform;
        var low=Node("Silhouette",t,Vector3.zero).transform;
        Box(low,3,0,0,0,.27f,.2f,.86f);
        if(f.Kind==0){
            foreach(int i in new[]{-1,1}){
                Box(low,4,0,0,.32f*i,.96f,.09f,.09f);
                foreach(int j in new[]{-1,1})Box(low,f.Side,j*.38f,.06f,i*.32f,.3f,.04f,.3f);
            }
        }else{
            Box(low,f.Side,0,0,0,1,.075f,.24f);
            Box(low,3,0,.08f,-.35f,f.Kind==1?.38f:.72f,.1f,.15f);
        }
        if(models[f.Kind]){
            var hi=Instantiate(models[f.Kind],t,false);hi.SetActive(true);
            var lod=o.AddComponent<LODGroup>();
            lod.SetLODs(new[]{new LOD(.017f,hi.GetComponentsInChildren<Renderer>()),new LOD(.0004f,low.GetComponentsInChildren<Renderer>())});lod.RecalculateBounds();
        }
        Box(t,f.Side,0,.22f,0,.22f,.055f,.14f);
        t.localScale=Vector3.one*Profile.All[f.Kind].span;
        if(f.Job==Role.Pod){
            var pod=Node("DW_DropPod",t,Vector3.down*.31f).transform;
            Box(pod,4,0,0,0,.28f,.23f,.69f);
            for(int i=-1;i<=1;i+=2)Box(pod,f.Side,0,0,i*.21f,.31f,.26f,.07f);
        }
        return o;
    }
    GameObject library;
    void Assets(){
        if(library)return;
        library=new GameObject("DW_Models");
        library.SetActive(false);
        shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard")??Shader.Find("Sprites/Default");
        if(!shader)throw new Exception("Kein Shader verfügbar");
        paint=new[]{Mat(new Color(.05f,.75f,1)),Mat(new Color(1,.32f,.08f)),Mat(Color.gray),Mat(new Color(.28f,.34f,.36f)),Mat(new Color(.08f,.1f,.14f))};
        models=new GameObject[3];
        for(int k=0;k<3;k++){
            try{models[k]=LoadModel(k);}catch(Exception ex){Logger.LogWarning(ex);}
            Logger.LogInfo(names[k]+(models[k]?" loaded":" fallback"));
            if(!models[k])models[k]=StandardModel(k);
        }
    }
    void Begin(){
        Aircraft plane;
        if(!GameManager.GetLocalAircraft(out plane)||!plane||!GameManager.GetLocalHQ(out faction)||!faction){Message("Zuerst im Einzelspieler ein Flugzeug wählen.");return;}
        float best=float.MaxValue;home=null;
        foreach(var b in U.FindObjectsByType<Airbase>(FindObjectsSortMode.None)){
            if(b.disabled||b.CurrentHQ!=faction)continue;
            float d=Vector3.Distance(plane.transform.position,b.transform.position);
            if(d<best){best=d;home=b;}
        }
        if(!home){Message("Keine eigene Basis gefunden.");return;}
        var anchor=home.center?home.center:home.transform;
        root=new GameObject("DW_TestRange");root.transform.SetParent(anchor,true);
        Vector3 p=anchor.position+new Vector3(0,0,55);
        RaycastHit hit;
        if(Physics.Raycast(p+Vector3.up*80,Vector3.down,out hit,160,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))p.y=hit.point.y;
        root.transform.position=p;
        Assets();
        for(int s=0;s<2;s++)for(int k=0;k<3;k++)Station(s,k);
        ping=Own(AudioClip.Create("DW",2400,1,24000,false));
        float[] data=new float[2400];for(int i=0;i<data.Length;i++)data[i]=.05f*Mathf.Sin(.18f*i)*(1-i/2400f);
        ping.SetData(data,0);root.AddComponent<AudioSource>().spatialBlend=0;
        match=new Match(limit,costs); Message("Übung an "+home.name);
    }
    readonly List<Transform> lights=new List<Transform>();
    void Tick(){
        foreach(var light in lights)light.localScale=Vector3.one*(.36f+.12f*Mathf.Sin(Time.time*5));
        int wave=match.Wave;
        match.Step(Time.deltaTime);
        if(match.Wave!=wave){
            root.GetComponent<AudioSource>().PlayOneShot(ping);
            if(debug)Logger.LogInfo("Wave "+match.Wave+" active "+match.Active.Count);
        }
        retired.Clear();
        foreach(var pair in live)if(!match.Active.Contains(pair.Key)){Destroy(pair.Value);retired.Add(pair.Key);}
        foreach(var f in retired)live.Remove(f);
        foreach(var f in match.Active){
            GameObject o;if(!live.TryGetValue(f,out o))live[f]=o=Spawn(f);
            float a=f.Progress;
            Pose(o.transform,f,a);
            {
                if(f.Job==Role.Pod&&a>.65f){
                    var pod=o.transform.Find("DW_DropPod");
                    if(pod){pod.SetParent(root.transform,true);pods.Add(pod);}
                }
            }
        }
        for(int i=pods.Count-1;i>=0;i--){
            var p=pods[i];p.localPosition+=Vector3.down*Time.deltaTime*5;
            if(p.localPosition.y<.3f||match.Done){Destroy(p.gameObject);pods.RemoveAt(i);}
        }
    }
    readonly List<Flight> retired=new List<Flight>();
    readonly List<Transform> pods=new List<Transform>();
    bool toggle;
    void Update(){
        try{
            CourseUpdate();
            if(course)return;
            if(GameManager.gameState!=GameState.SinglePlayer){toggle=false;if(match!=null)Clear();ResetNative();return;}
            Operations();
            if(toggle){
                toggle=false;
                if(match!=null){Clear();Message("Übung beendet");return;}Begin();
            }
            if(match==null)return;
            if(!root||!home||home.disabled||home.CurrentHQ!=faction){Clear();return;}
            if(Time.deltaTime>0&&!match.Done)Tick();
        }catch(Exception e){Logger.LogError(e);EndCourse();Clear();ResetNative();Message("Drone Warfare: siehe Log");enabled=false;}
    }
    void OnGUI(){
        var e=Event.current;
        if(CourseGUI(e))return;
        if(GameManager.gameState==GameState.SinglePlayer)Panel(e);
        if(GameManager.gameState==GameState.SinglePlayer && e.type==EventType.KeyDown && e.control && e.keyCode==KeyCode.F8){
            toggle=true;e.Use();
        }
        if(Time.unscaledTime<until)GUI.Box(new Rect(18,115,365,27),note);
        if(match==null)return;
        GUI.Box(new Rect(18,145,365,77),"DRONE WARFARE    /    "+(match.Done?"ENDE":"WELLE "+match.Wave)+"    Ctrl+F8");
        GUI.Label(new Rect(30,168,340,50),string.Format("Blau   {0} HP   {1} Pkt.      Orange   {2} HP   {3} Pkt.\nAktiv   {4}      Abgewehrt   {5} : {6}",match.HP[0],match.Stock[0],match.HP[1],match.Stock[1],live.Count,match.Blocks[0],match.Blocks[1]));
    }
    void Clear(){
        if(root)Destroy(root);
        lights.Clear();live.Clear();pods.Clear();retired.Clear();match=null;home=null;faction=null;
    }
    void OnDisable(){EndCourse();Clear();ResetNative();}
 }
}



