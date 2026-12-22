using UnityEngine;
using System.Collections.Generic;
namespace DroneWarfare {
 public partial class Plugin {
    Transform overlay;
    Mesh lines;
    readonly List<Vector3> coords=new List<Vector3>(18000);
    readonly List<int>[] faces={new List<int>(),new List<int>(),new List<int>(),new List<int>()};
    Material[] hudMats;
    float refreshAt;
    static readonly string alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789./:-+";
    static readonly string[] glyph={
      "0E11111F111111","1E11111E11111E","0F10101010100F","1E11111111111E","1F10101E10101F","1F10101E101010","0F10101711110F","1111111F111111","1F04040404041F","0702020212120C","11121418141211","1010101010101F","111B1515111111","11191513111111","0E11111111110E","1E11111E101010","0E11111115120D","1E11111E141211","0F10100E01011E","1F040404040404","1111111111110E","11111111110A04","11111115151B11","11110A040A1111","11110A04040404","1F01020408101F",
      "0E11131519110E","040C040404040E","0E11010204081F","1E01010E01011E","02060A121F0202","1F10101E01011E","0E10101E11110E","1F010204080808","0E11110E11110E","0E11110F01010E","00000000000C0C","01010204081010","000C0C000C0C00","0000001F000000","0004041F040400"};
    static int Bits(char c){return c<='9'?c-'0':c-'A'+10;}
    void Line(float x,float y,float w,float h,int material){
        float z=material==0?0:-.7f;
        int n=coords.Count;var f=faces[material];
        coords.Add(new Vector3(x,-y,z));coords.Add(new Vector3(x+w,-y,z));coords.Add(new Vector3(x+w,-y-h,z));coords.Add(new Vector3(x,-y-h,z));
        f.Add(n);f.Add(n+1);f.Add(n+2);f.Add(n);f.Add(n+2);f.Add(n+3);
    }
    void Caption(float x,float y,string content,int color=1,float px=2){
        foreach(char ch in content){
            int index=alphabet.IndexOf(ch);
            if(index>=0){
                string symbol=glyph[index];
                for(int row=0;row<7;row++){
                    int bits=Bits(symbol[row*2])*16+Bits(symbol[row*2+1]);
                    for(int i=0;i<5;i++){
                        if((bits&(16>>i))==0)continue;
                        int start=i;
                        while(i<4&&(bits&(8>>i))!=0)i++;
                        Line(x+start*px,y+row*px,(i-start+1)*px+.08f,px+.08f,color);
                    }
                }
            }
            x+=px*6.5f;
        }
    }
    void DrawCourseHUD(){
        if(overlay){overlay.gameObject.SetActive(false);Destroy(overlay.gameObject);}
        var go=Node("DW Instruments",feed.transform,Vector3.zero);go.layer=layer;
        overlay=go.transform;
        float h=1440/feed.aspect;
        float unit=.75f*Mathf.Tan(feed.fieldOfView*Mathf.Deg2Rad*.5f)/h;
        overlay.localPosition=new Vector3(-720*unit,h*.5f*unit,.375f);
        overlay.localScale=Vector3.one*unit;
        if(!lines){lines=Own(new Mesh());lines.MarkDynamic();}
        if(hudMats==null||!hudMats[0]){
            hudMats=new Material[4];int i=0;
            foreach(var col in new[]{ink,mint,amber,Color.white}){
                var mat=Own(new Material(Shader.Find("Universal Render Pipeline/Unlit")??shader));
                mat.color=col;if(mat.HasProperty("_EmissionColor")){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",col.linear*.8f);}hudMats[i++]=mat;
            }
        }
        go.AddComponent<MeshFilter>().sharedMesh=lines;
        var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterials=hudMats;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;refreshAt=0;RefreshHUD();
    }
    void RefreshHUD(){
        if(!overlay||Time.unscaledTime<refreshAt)return;
        refreshAt=Time.unscaledTime+.09f;
        coords.Clear();foreach(var sub in faces)sub.Clear();
        float h=1440/feed.aspect;
        if(showroom){
            Line(0,0,1440,99,0);Line(0,98,1440,2,1);
            Caption(48,18,"DRONE WARFARE   /   HANGAR   /   0"+(kind+1));
            Caption(48,47,names[kind].ToUpperInvariant(),3,4);
            Caption(1110,39,"V2.0  /  MODEL VIEW");
        }else{
            foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
                float x=720+i*689,y=h*.5f+j*(h*.5f-30);
                Line(x-(i>0?32:0),y,34,2,1);Line(x,y-(j>0?30:0),2,32,1);
            }
            Line(696,h/2,17,2,1);Line(727,h/2,17,2,1);Line(720,h/2+7,2,12,1);
            for(int j=-12;j<=12;j++)Line(720+j*13,45,2,j%3==0?11:5,3);
            Line(689,58,62,29,0);Caption(701,65,Mathf.Repeat(yaw,360).ToString("000"));
            Line(46,45,303,42,0);Line(46,45,4,42,1);
            Caption(60,59,"DW / "+names[kind].ToUpperInvariant()+" / "+(follow?"CHASE":"CAM"));
            Line(1114,45,280,42,0);Caption(1130,59,"TOR "+(gate+1)+" / 9   RUNDE "+(lap+1),2);
            Line(46,h-145,435,45,0);
            Caption(61,h-130,string.Format(System.Globalization.CultureInfo.InvariantCulture,"SPD {0:0.0}  ALT {1:0.0}  T {2:0.0}",velocity,craft.transform.localPosition.y,elapsed));
            var dir=Quaternion.Euler(0,-yaw,0)*(gates[gate]-craft.transform.localPosition);
            var angle=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
            Line(1138,h-145,256,45,0);Caption(1153,h-130,"TOR "+(angle< -6?"LINKS":angle>6?"RECHTS":"VORAUS")+"  "+dir.magnitude.ToString("0")+" U",2);
        }
        Line(45,h-83,1350,44,0);
        Caption(60,h-68,(freeze?"PAUSE   ":"")+(showroom?"TAB MODELL    H PARCOURS    SPACE ROTATION    ESC ENDE":"W/S TEMPO   A/D KURVE   Q/E HOEHE   C KAMERA   TAB MODELL   H HANGAR   R RESET   ESC ENDE"),3);
        lines.Clear();lines.SetVertices(coords);lines.subMeshCount=4;
        for(int i=0;i<4;i++)lines.SetTriangles(faces[i],i,false);
        lines.RecalculateNormals();lines.RecalculateBounds();
    }
 }
}

