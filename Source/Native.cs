using System;
using System.Collections.Generic;
using UnityEngine;
using U=UnityEngine.Object;
namespace DroneWarfare {
 public partial class Plugin {
    const int Cap=3;
    bool open,request,adopt;
    int kind;
    float poll,scan,nextLaunch;
    string status="Bereit";
    Airbase field;
    AircraftDefinition carrier;
    FactionHQ side;
    Pending pending;
    sealed class Pending {
        public Hangar hangar;
        public AircraftDefinition type;
        public FactionHQ owner;
        public int skin;
        public float expires;
        public HashSet<int> old;
    }
    sealed class Drone {
        public Aircraft unit;
        public Pilot pilot;
        public GameObject skin;
        public List<Renderer> hidden=new List<Renderer>();
        public int shots;
        public string label,state;
        public void Fired(){shots++;}
        public void Release(){
            if(pilot)pilot.onFire-=Fired;
            if(skin)U.Destroy(skin);
            foreach(var r in hidden)if(r)r.forceRenderingOff=false;
        }
    }
    readonly List<Drone> fleet=new List<Drone>();
    void Report(string s){status=s;Logger.LogInfo("[Ops] "+s);}
    void ResetNative(){
        filter=false;
        foreach(var d in fleet)d.Release();
        fleet.Clear();pending=null;field=null;side=null;carrier=null;
        poll=scan=nextLaunch=0;open=request=adopt=false;status="Bereit";
        if(library)Destroy(library);
        library=null;foreach(var item in owned)if(item)Destroy(item);
        owned.Clear();models=null;paint=null;
    }
    static bool AI(Aircraft a){
        if(!a||a.disabled||a.playerRef.Valid()||a.Player||a.pilots==null||a.pilots.Length==0||!a.pilots[0])return false;
        foreach(var p in a.pilots)if(p&&p.playerControlled)return false;
        return !a.pilots[0].dead&&!a.pilots[0].ejected;
    }
    void Dress(Aircraft a,int k){
        Assets();
        if(!models[k]){Report("Modell fehlt: "+names[k]);return;}
        var d=new Drone{unit=a,pilot=a.pilots[0],label=names[k]};
        try {
            var renderers=a.GetComponentsInChildren<Renderer>(true);
            d.skin=Instantiate(models[k],a.transform,false);
            d.skin.name="DW_"+names[k];
            d.skin.transform.localPosition=Vector3.zero;
            d.skin.transform.localRotation=Quaternion.identity;
            float size=Mathf.Max(a.definition.width,a.definition.length);
            // Keep mission visuals close to the unmodified host collision envelope.
            size*=k==0?.82f:k==1?.94f:1f;
            d.skin.transform.localScale=Vector3.one*(size>1?size:10);
            d.skin.SetActive(true);
            foreach(var r in renderers){
                if(!(r is MeshRenderer||r is SkinnedMeshRenderer)||r.forceRenderingOff)continue;
                if(r.GetComponentInParent<Unit>(true)!=a)continue;
                d.hidden.Add(r);r.forceRenderingOff=true;
            }
            d.pilot.onFire+=d.Fired;
            fleet.Add(d);
            Report(names[k]+" / "+a.definition.unitName+" / KI registriert");
        }catch{d.Release();throw;}
    }
    void SelectBase(){
        field=null;carrier=null;
        Aircraft local;
        if(!GameManager.GetLocalHQ(out side)||!side||!GameManager.GetLocalAircraft(out local)||!local)return;
        float best=float.MaxValue;
        foreach(var b in U.FindObjectsByType<Airbase>(FindObjectsSortMode.None)){
            if(!b||!b.IsServer||b.disabled||b.CurrentHQ!=side)continue;
            float distance=(local.transform.position-b.transform.position).sqrMagnitude;
            if(distance>=best)continue;
            AircraftDefinition pick=null;
            foreach(var def in b.GetAvailableAircraft()){
                if(!def||!def.unitPrefab||!def.aircraftParameters||side.GetUnitSupply(def)<1||!b.CanSpawnAircraft(def))continue;
                if(def.jsonKey=="UFO")continue;
                if(!pick||Rank(def)<Rank(pick)||(Rank(def)==Rank(pick)&&def.value<pick.value))pick=def;
            }
            if(pick){field=b;carrier=pick;best=distance;}
        }
    }
    void Deploy(){
        if(Time.timeScale<=0||Time.time<nextLaunch){Report("Pause oder Startabstand aktiv");return;}
        if(pending!=null||fleet.Count>=Cap){Report("Hangar belegt oder Limit erreicht");return;}
        if(!field||!carrier||!side||!field.IsServer||field.CurrentHQ!=side||side.GetUnitSupply(carrier)<1||!field.CanSpawnAircraft(carrier)){
            Report("Keine passende Maschine bereit");return;
        }
        Assets();if(!models[kind]){Report("Modell fehlt: "+names[kind]);return;}
        var ap=carrier.aircraftParameters;
        var preset=ap.GetRandomStandardLoadout(carrier,side);
        var livery=new LiveryKey(ap.GetRandomLiveryForFaction(side.faction));
        var job=new Pending{owner=side,type=carrier,skin=kind,expires=Time.time+60,old=new HashSet<int>()};
        foreach(var a in UnitRegistry.allAircraft)if(a)job.old.Add(a.GetInstanceID());
        nextLaunch=Time.time+5;
        var result=field.TrySpawnAircraft(null,carrier,livery,preset==null?null:preset.loadout,null,preset==null?ap.DefaultFuelLevel:preset.FuelRatio);
        if(!result.Allowed){Report("Hangar hat Start abgelehnt");return;}
        job.hangar=result.Hangar;pending=job;
        Report(field.name+" / "+carrier.unitName+" / Start angenommen");
        Resolve();
    }
    void Resolve(){
        var job=pending;if(job==null)return;
        if(!job.hangar||Time.time>job.expires){
            Report("Zuordnung abgelaufen. Kein zweiter Start.");pending=null;return;
        }
        foreach(var a in UnitRegistry.allAircraft){
            if(!a||fleet.Exists(d=>d.unit==a)||job.old.Contains(a.GetInstanceID())||a.definition!=job.type||a.NetworkHQ!=job.owner||a.NetworkspawningHangar!=job.hangar||!AI(a))continue;
            pending=null;Dress(a,job.skin);return;
        }
    }
    void AdoptExisting(){
        Aircraft local; FactionHQ hq;
        if(!GameManager.GetLocalHQ(out hq)||!hq||!GameManager.GetLocalAircraft(out local)||!local){Report("Erst einsteigen");return;}
        if(fleet.Count>=Cap||pending!=null){Report("Start aktiv oder Limit erreicht");return;}
        float best=float.MaxValue;Aircraft pick=null;
        foreach(var a in UnitRegistry.allAircraft){
            if(!a||!a.definition||!a.definition.aircraftParameters||a==local||!a.IsServer||a.NetworkHQ!=hq||!AI(a)||fleet.Exists(d=>d.unit==a))continue;
            float sq=(a.transform.position-local.transform.position).sqrMagnitude;
            if(!pick||Rank(a.definition)<Rank(pick.definition)||(Rank(a.definition)==Rank(pick.definition)&&sq<best)){best=sq;pick=a;}
        }
        if(pick)Dress(pick,kind);else Report("Keine freie eigene KI in der Mission");
    }
    void Operations(){
        if(Time.unscaledTime<poll&&!request&&!adopt)return;
        poll=Time.unscaledTime+.4f;
        for(int i=fleet.Count-1;i>=0;i--){
            var d=fleet[i];
            if(!AI(d.unit)||!d.pilot||!d.skin){
                Report(d.label+" beendet / Feuerereignisse: "+d.shots);
                d.Release();fleet.RemoveAt(i);continue;
            }
            var target=d.pilot.GetPrimaryTarget();
            string state=d.pilot.GetCurrentState()+(target?" > "+target.unitName:"")+" / Feuer "+d.shots;
            if(state!=d.state){d.state=state;Logger.LogInfo("[Ops] "+d.label+" "+state);}
        }
        if(UnitRegistry.allAircraft==null)return;
        Resolve();
        if(adopt){adopt=false;AdoptExisting();}
        if(request){request=false;Deploy();}
        if(Time.unscaledTime<scan)return;
        scan=Time.unscaledTime+2;
        if(open&&pending==null)SelectBase();
        foreach(var a in UnitRegistry.allAircraft){
            if(fleet.Count+(pending==null?0:1)>=Cap)break;
            if(!a||!a.definition||string.IsNullOrEmpty(a.UniqueName)||!a.UniqueName.StartsWith("DW_",StringComparison.OrdinalIgnoreCase)||!AI(a)||fleet.Exists(d=>d.unit==a))continue;
            int k=Designation.Kind(a.UniqueName);if(k>=0)Dress(a,k);
        }
    }
    void Panel(Event e){
        if(e.type==EventType.KeyDown&&e.control){
            if(e.keyCode==KeyCode.F7){open=!open;scan=poll=0;e.Use();}
            else if(open&&e.keyCode==KeyCode.F5){kind=(kind+1)%3;carrier=null;scan=poll=0;e.Use();}
            else if(open&&e.keyCode==KeyCode.F4){adopt=true;e.Use();}
            else if(open&&e.keyCode==KeyCode.F6){request=true;e.Use();}
        }
        if(!open)return;
        GUI.Box(new Rect(18,238,535,215),"DRONE WARFARE   /   EINSATZ      "+fleet.Count+" / "+Cap+"     Strg+F7");
        string info=field&&carrier?field.name+"  /  "+carrier.unitName+"  /  1 Flugzeug aus Bestand":"Kein freier Hangar mit Bestand. Im Flugzeug einsteigen.";
        GUI.Label(new Rect(31,263,510,105),"Strg+F5   "+names[kind]+"     |     Strg+F6   KI starten\nStrg+F4   Modell auf eigene KI anwenden (kein Verbrauch)\n"+info+"\n"+status);
        for(int i=0;i<fleet.Count;i++)GUI.Label(new Rect(31,365+i*25,480,24),fleet[i].label+"   "+fleet[i].state);
    }
 }
}




