using System;
using UnityEngine;
using BepInEx;
using System.Reflection;
using System.Collections;
using DroneWarfare;

[BepInPlugin("local.dw.smoke","DW Check","1.0")]
[BepInDependency("de.maxgraue.dronewarfare")]
public class DWCheck:BaseUnityPlugin {
 const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 object Call(string n,params object[] args){return typeof(Plugin).GetMethod(n,flags).Invoke(plugin,args);}
 object Read(string n){return typeof(Plugin).GetField(n,flags).GetValue(plugin);}
 Plugin plugin;
 int count,stage,frames;
 void Put(string name,object value){typeof(Plugin).GetField(name,flags).SetValue(plugin,value);}
 void Frame(){
    if(frames==7)((Camera)Read("feed")).Render();
    if(++frames<12)return;
    frames=0;
    string id=new[]{"FPV","Chaklun","LongRange","Circuit","Cockpit"}[stage-1];
    Put("freeze",false);Put("refreshAt",0f);Call("RefreshHUD"); ((Camera)Read("feed")).Render();
    var rt=(RenderTexture)Read("film");
    var last=RenderTexture.active;RenderTexture.active=rt;
    var pic=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
    pic.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);pic.Apply();
    System.IO.File.WriteAllBytes("rt-"+id+".png",ImageConversion.EncodeToPNG(pic));
    Destroy(pic);RenderTexture.active=last;Put("freeze",true);
    stage++;
 }
 void Setup(){
    if(stage==6){Call("EndCourse");enabled=false;Application.Quit();return;}
    Put("kind",stage<=3?stage-1:stage==4?1:0);
    Put("follow",stage==4);Put("showroom",stage<=3);Put("freeze",true);
    Call("ResetFlight");
    if(stage>=4)for(int j=0;j<90;j++)Call("FlightStep",.01f,0f,1f,0f);
 }
 void LateUpdate(){
    if(stage==0)return;
    if(frames==0)Setup();
 }
 void Update(){
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"-dwSmoke")<0)return;
    if(stage>0){Frame();return;}
    if(++count<60||Time.realtimeSinceStartup<9)return;
    try{
       plugin=(Plugin)BepInEx.Bootstrap.Chainloader.PluginInfos["de.maxgraue.dronewarfare"].Instance;
       var defs=Resources.FindObjectsOfTypeAll<AircraftDefinition>();
       if(defs.Length==0&&count<600)return;
       Logger.LogInfo("Definitions "+defs.Length+" / "+GameManager.gameState+" menu "+MainMenu.State);
       Call("Assets");
       foreach(var o in (GameObject[])Read("models")){
          if(!o)throw new Exception("missing mesh");
          Logger.LogInfo("mesh "+o.name+" vertices="+o.GetComponentInChildren<MeshFilter>(true).sharedMesh.vertexCount+" shader="+o.GetComponentInChildren<MeshRenderer>(true).sharedMaterial.shader.name);
       }
       var holder=new GameObject("DW_InactiveTest");holder.SetActive(false);
       int n=0;
       foreach(var def in defs){
          if(!def||!def.unitPrefab)continue;
          var a=def.unitPrefab.GetComponent<Aircraft>();
          if(!a||a.pilots==null||a.pilots.Length==0||!a.pilots[0])continue;
          var copy=Instantiate(a,holder.transform,false);
          Logger.LogInfo("Prefab "+def.unitName+" "+def.width+" x "+def.length);
          Call("Dress",copy,n%3);
          int hidden=0;
          foreach(var r in copy.GetComponentsInChildren<Renderer>(true))if(r.forceRenderingOff)hidden++;
          Logger.LogInfo("hidden "+hidden);
          if(hidden==0)throw new Exception("no renderers");
          n++;
       }
       if(n<3)throw new Exception("less than three aircraft");
       Logger.LogInfo("Skins "+n);
       Call("ResetNative");
       foreach(var r in holder.GetComponentsInChildren<Renderer>(true))if(r.forceRenderingOff)throw new Exception("restore");
       Destroy(holder);
       System.IO.File.WriteAllText("smoke-result.txt","PASS restore / "+n+" native prefabs / "+defs.Length+" definitions / "+MainMenu.State);
    Call("StartCourse");stage=1;return;
    }catch(Exception e){Logger.LogError(e);System.IO.File.WriteAllText("smoke-result.txt",e.ToString());}
    enabled=false;Application.Quit();
 }
}










