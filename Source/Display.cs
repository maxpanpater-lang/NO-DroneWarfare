using UnityEngine;
namespace DroneWarfare {
 public partial class Plugin {
    static readonly Color mint=new Color(.34f,1,.86f),amber=new Color(1,.66f,.2f),ink=new Color(.02f,.06f,.10f,.86f);
    GUIStyle textStyle;
    void Bar(float x,float y,float w,float h,Color color){
        GUI.color=color;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Text(float x,float y,float w,string s,int size,Color color,TextAnchor anchor=TextAnchor.MiddleLeft){
        if(textStyle==null){textStyle=new GUIStyle(GUI.skin.label);textStyle.fontStyle=FontStyle.Bold;textStyle.clipping=TextClipping.Clip;}
        textStyle.fontSize=size;textStyle.alignment=anchor;textStyle.normal.textColor=color;
        GUI.Label(new Rect(x,y,w,size+14),s,textStyle);
    }
    void Optics(float w,float h,string title,float bearing,bool cross){
        for(int i=0;i<h;i+=5)Bar(0,i,w,1,new Color(.01f,.07f,.09f,.055f));
        for(int j=0;j<12;j++){
            Color shade=new Color(.01f,.05f,.06f,.025f);
            Bar(0,0,w,j*4,shade);Bar(0,h-j*4,w,j*4,shade);
        }
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
            float x=w*.5f+i*(w*.5f-31),y=h*.5f+j*(h*.5f-30);
            Bar(x-(i>0?32:0),y,34,2,mint);Bar(x,y-(j>0?30:0),2,32,mint);
        }
        if(cross){
            Bar(w/2-24,h/2,17,2,mint);Bar(w/2+7,h/2,17,2,mint);Bar(w/2,h/2+7,2,12,mint);
            for(int j=-12;j<=12;j++)Bar(w/2+j*13,45,2,j%3==0?11:5,Color.white);
            Bar(w/2-31,58,62,29,ink);Text(w/2-30,58,60,Mathf.Repeat(bearing,360).ToString("000")+"°",15,mint,TextAnchor.MiddleCenter);
        }
        Bar(46,45,237,42,ink);Bar(46,45,4,42,mint);Text(60,50,219,title,16,mint);
    }
    bool CourseGUI(Event e){
        var state=GameManager.gameState;
        if(e.type==EventType.KeyDown){
            if(e.control&&e.keyCode==KeyCode.F10&&(course||state==GameState.Menu||state==GameState.SinglePlayer)){changeCourse=true;e.Use();}
            else if(course){
                if(e.keyCode==KeyCode.Tab){kind=(kind+1)%3;ResetFlight();}
                else if(e.keyCode==KeyCode.C)follow=!follow;
                else if(e.keyCode==KeyCode.H){showroom=!showroom;ResetFlight();}
                else if(e.keyCode==KeyCode.R)ResetFlight();
                else if(e.keyCode==KeyCode.Space)freeze=!freeze;
                else if(e.keyCode==KeyCode.Escape)changeCourse=true;
                e.Use();
            }else if(state==GameState.SinglePlayer&&e.control&&e.keyCode==KeyCode.F9){filter=!filter;e.Use();}
        }
        if(!course&&!filter)return false;
        if(e.type!=EventType.Repaint)return course;
        var old=GUI.color;var matrix=GUI.matrix;int depth=GUI.depth;
        try{
            GUI.depth=-2000;GUI.color=Color.white;
            float scale=Screen.width/1440f,w=1440,h=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            if(!course){
                Aircraft a;
                if(state==GameState.SinglePlayer&&GameManager.GetLocalAircraft(out a)&&a&&a.definition)
                    Optics(w,h,Profile.Hammer(a.definition.unitName)?"Q-4D    /    FPV   LINK":"DW    /    FPV   LINK",0,false);
                return false;
            }
            GUI.DrawTexture(new Rect(0,0,w,h),film,ScaleMode.StretchToFill,false);
            return true;
        }finally{GUI.matrix=matrix;GUI.color=old;GUI.depth=depth;}
    }
 }
}


