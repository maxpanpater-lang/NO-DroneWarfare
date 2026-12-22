using UnityEngine;
namespace DroneWarfare {
 public partial class Plugin {
    // All models have their nose on local +Z, up on +Y and longest dimension one.
    GameObject StandardModel(int k){
        var o=Node("DW_"+names[k],library.transform,Vector3.zero);
        o.SetActive(false);var t=o.transform;
        Box(t,3,0,0,0,.19f,.12f,k==0?.58f:k==1?.66f:1f);
        Box(t,4,0,.057f,k==0?.16f:.18f,.15f,.08f,.18f);
        if(k==0){
            for(int i=-1;i<=1;i+=2){
                Box(t,2,0,0,0,.08f,.065f,1).transform.localRotation=Quaternion.Euler(0,45*i,0);
                for(int j=-1;j<=1;j+=2){
                    Box(t,4,.35f*i,0,.35f*j,.1f,.14f,.10f);
                    Box(t,j>0?0:1,.35f*i,.08f,.35f*j,.3f,.018f,.053f);
                }
            }
        }else for(int i=-1;i<=1;i+=2){
            if(k==1){
                Box(t,2,i*.28f,0,.03f,.44f,.045f,.18f);
                Box(t,0,i*.47f,.01f,.03f,.06f,.055f,.19f);
                Box(t,2,i*.12f,.01f,-.27f,.17f,.035f,.09f);
                Box(t,3,i*.16f,.06f,-.27f,.028f,.12f,.08f);
            }else{
                for(int j=0;j<9;j++){
                    float length=.84f-j*.09f;
                    Box(t,j==8?0:3,i*(.106f+.04f*j),0,-.44f+length/2,.043f,.054f,length);
                }
                Box(t,2,.365f*i,.075f,-.33f,.027f,.15f,.19f).transform.localRotation=Quaternion.Euler(0,0,-18*i);
            }
        }
        Box(t,0,0,0,k==0?.30f:k==1?.33f:.49f,.11f,.07f,.02f);
        return o;
    }
    int Rank(AircraftDefinition def){
        return Profile.Priority(kind,def.unitName,def.aircraftParameters.verticalLanding);
    }
    Vector3 PathPoint(Flight f,float a){
        float sign=f.Side==0?1:-1;
        float h=6+f.Kind*2+f.Side+(f.Job==Role.Pod?5:0);
        float phase=a*Mathf.PI*4;
        if(f.Job==Role.Guard)return new Vector3(-sign*36+9*Mathf.Sin(phase),h+Mathf.Sin(phase)*.7f,10*Mathf.Cos(phase));
        float z=f.Job==Role.Pod?14:-14;
        float t=f.Kind==0?Mathf.SmoothStep(0,1,a):a;
        return new Vector3(sign*(88*t-44),h+5*Mathf.Sin(a*Mathf.PI),z+f.Kind*3+Mathf.Sin(phase*.5f)*(f.Kind==0?3:1.6f));
    }
    void Pose(Transform t,Flight f,float a){
        t.localPosition=PathPoint(f,a);
        Vector3 v=PathPoint(f,a+.002f)-PathPoint(f,a-.002f);
        float roll=f.Job==Role.Guard?-Profile.All[f.Kind].bank:Mathf.Sin(2*Mathf.PI*a)*8;
        if(v.sqrMagnitude>.000001f)t.localRotation=Quaternion.LookRotation(v)*Quaternion.Euler(0,0,roll);
    }
 }
}
