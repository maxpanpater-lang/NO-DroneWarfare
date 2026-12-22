using UnityEngine;
using System.Collections.Generic;
namespace DroneWarfare {
 public partial class Plugin {
    void Landscape(Transform parent){
        var rand=new System.Random(35);
        var grass=Mat(new Color(.29f,.42f,.31f));
        var snow=Mat(new Color(.91f,.93f,.96f));
        var pine=Mat(new Color(.095f,.226f,.194f));
        var blue=Mat(new Color(.33f,.46f,.58f));
        var rock=Mat(new Color(.22f,.33f,.39f));
        Box(parent,3,0,-.55f,0,500,1,500).GetComponent<Renderer>().sharedMaterial=grass;
        foreach(var mat in new[]{grass,rock,pine,blue,snow})if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",.05f);
        var parts=new List<Vector3>[4];for(int j=0;j<4;j++)parts[j]=new List<Vector3>();
        for(int band=0;band<3;band++)for(int j=0;j<62;j++){
            float a=j*Mathf.PI/31,rad=175+band*67+rand.Next(32);
            Vector3 center=new Vector3(40+rad*Mathf.Sin(a),-5,rad*Mathf.Cos(a));
            float high=rand.Next(16,54)+band*29;
            var top=center+new Vector3(rand.Next(-20,21),high,rand.Next(-16,17));
            for(int i=0;i<9;i++){
                float b=2*Mathf.PI*i/9,c=2*Mathf.PI*(i+1)/9;
                var p=center+new Vector3(55*Mathf.Sin(b),0,55*Mathf.Cos(b));
                var q=center+new Vector3(55*Mathf.Sin(c),0,55*Mathf.Cos(c));
                parts[band==0?0:1].AddRange(new[]{p,q,top});
                if(high>74)parts[2].AddRange(new[]{Vector3.Lerp(p,top,.76f)+Vector3.up*.35f,Vector3.Lerp(q,top,.72f)+Vector3.up*.35f,top+Vector3.up*.35f});
            }
        }
        for(int j=0;j<1200;j++){
            float a=j*2.39996f,rad=rand.Next(117,170);
            var p=new Vector3(38+rad*Mathf.Sin(a),-.25f,rad*Mathf.Cos(a));
            float heightTree=rand.Next(3,13);
            for(int i=0;i<5;i++){
                float b=i*1.256637f,c=b+1.256637f;
                parts[3].AddRange(new[]{p+new Vector3(Mathf.Sin(b),0,Mathf.Cos(b))*heightTree*.24f,p+new Vector3(Mathf.Sin(c),0,Mathf.Cos(c))*heightTree*.24f,p+Vector3.up*heightTree});
            }
        }
        for(int i=0;i<4;i++){
            var o=Node("Terrain",parent,Vector3.zero);var mesh=Own(new Mesh());
            int[] indices=new int[parts[i].Count];for(int j=0;j<indices.Length;j++)indices[j]=j;
            mesh.SetVertices(parts[i]);mesh.triangles=indices;mesh.RecalculateNormals();
            o.AddComponent<MeshFilter>().sharedMesh=mesh;
            o.AddComponent<MeshRenderer>().sharedMaterial=new[]{rock,blue,snow,pine}[i];
        }
        for(int j=0;j<6;j++){
            Box(parent,4,28,18+j*.65f,18,.18f,.66f,.18f);
            Box(parent,2,28,15.1f+j*.52f,18,8.2f,.1f,8.2f);
            Box(parent,2,24.5f+j*1.4f,16,13.95f,.12f,3,.12f);
            Box(parent,2,-18.92f,2.4f,j*20-53,.1f,.12f,12);
        }
        for(int j=-1;j<=1;j+=2){
            for(int i=0;i<6;i++)Box(parent,2,j*(i*.95f+1),.065f,74,.65f,.03f,8);
            for(int i=0;i<9;i++)Box(parent,2,j*5,.065f,i*16-60,.7f,.03f,4);
        }
    }
 }
}
