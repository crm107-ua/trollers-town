using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;

namespace TT
{
    // All coordinates are in the same 1280 × 720 safe area as the in-game HUD.
    public sealed partial class Friday
    {
        static readonly string[] Opening = {"Jugar el viernes", "Pasear por Ibi", "Elegir personaje", "Más opciones"};
        static readonly string[] Extras = {"Ajustes", "Cómo jugar", "Álbum", "Semilla", "Combate en la plaza", "Desmembramiento",
#if !UNITY_WEBGL || UNITY_EDITOR
            "Salir del juego",
#endif
            "Volver"};
        static readonly Color Ivory=Hex("FFF8E9"), Copper=Hex("F3CC8F");
        int focus;
        bool more, graphic;
        Vector2 lastPointer;
        float indexY,coverAge;
        GUIStyle masthead;
        Light keyLight,edgeLight;
        bool EditingSeed => GUI.GetNameOfFocusedControl()=="semilla";
        void Page(bool detail)
        {
            more=detail;focus=0;indexY=detail?293:340;
            lastPointer=Mouse.current!=null?Mouse.current.position.ReadValue():default;
        }
        void Pick(int item)
        {
            Sound("click");
            if(!more){
                switch(item){
                    case 0: Begin();break;
                    case 1: StartRun(2712,role,true,true);break;
                    case 2: OpenRoster();break;
                    case 3: Page(true);break;
                }
                return;
            }
            switch(item){
                case 0:Open(ScreenMode.Settings);break;
                case 1:Open(ScreenMode.Instructions);break;
                case 2:Open(ScreenMode.Album);break;
                case 3:seedField=Random.Range(1000,999999).ToString();break;
                case 4:StartEncounter(graphic);break;
                case 5:graphic=!graphic;break;
#if !UNITY_WEBGL || UNITY_EDITOR
                case 6:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying=false;
#else
                    Application.Quit();
#endif
                    break;

#endif
                default:Page(false);break;
            }
        }
        void CoverKeys()
        {
            if(Down(Key.Escape)){if(more)Page(false);return;}
            int count=more?Extras.Length:Opening.Length;
            bool seed=more&&focus==3;
            if(Down(Key.DownArrow)||Down(Key.UpArrow)){
                focus=(focus+(Down(Key.DownArrow)?1:-1)+count)%count;
                Sound("click");
            } else if(Down(Key.Enter)||Down(Key.NumpadEnter)){
                if(seed){Page(false);return;}
                Pick(focus);
            } else if(!more){
                if(Down(Key.LeftArrow)||Down(Key.RightArrow)) CoverStep(Down(Key.LeftArrow)?-1:1);
                int i=Down(Key.Digit1)?0:Down(Key.Digit2)?1:Down(Key.Digit3)?2:-1;
                if(i>=0){role=i;RefreshCover();}
            }
        }
        void Cover(float dx,float dy)
        {
            if(!fade){
                fade=new Texture2D(256,1,TextureFormat.RGBA32,false,true);
                fade.wrapMode=TextureWrapMode.Clamp;
                for(int j=0;j<256;j++){
                    float a=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.06f,.93f,j/255f));
                    fade.SetPixel(j,0,new Color(1,1,1,a));
                }
                fade.Apply();
            }
            if(masthead==null){
                masthead=new GUIStyle(regular){font=Resources.Load<Font>("Anton-Regular"),wordWrap=false,fontSize=95};
                masthead.normal.textColor=Ivory;
            }
            GUI.color=Alpha(Hex("080E13"),.94f).linear;
            GUI.DrawTexture(new Rect(-dx,-dy,895+dx,720+2*dy),fade);GUI.color=White;
            float x=86;
            Text(x+2,79,480,22,"O N E   M O R E   F R I D A Y",14,Copper);
            masthead.normal.textColor=Alpha(Color.black,.47f);
            GUI.Label(new Rect(x,108,635,142),"TROLLERS TOWN",masthead);
            masthead.normal.textColor=Ivory;
            GUI.Label(new Rect(x-3,105,635,142),"TROLLERS TOWN",masthead);
            var items=more?Extras:Opening;
            float start=more?285:340,step=more?42:49;
            var mouse=Mouse.current;
            bool moved=mouse!=null&&(mouse.position.ReadValue()-lastPointer).sqrMagnitude>1;
            if(moved)lastPointer=mouse.position.ReadValue();
            if(!more&&EditingSeed)GUI.FocusControl(null);
            if(moved){
                for(int i=0;i<items.Length;i++)
                    if(new Rect(x,start+i*step-step*.5f,343,step).Contains(Event.current.mousePosition))focus=i;
            }
            if(Event.current.type==EventType.Repaint)
                indexY=Mathf.Lerp(indexY,start+focus*step,1-Mathf.Exp(-19*Time.unscaledDeltaTime));
            Box(x-31,indexY-1,19,2,Copper);
            for(int i=0;i<items.Length;i++){
                float y=start+i*step;
                bool selected=focus==i;
                var area=new Rect(x,y-step*.5f,more&&i==3?107:298,step);
                Text(x,y-step*.5f,340,step,items[i],selected?25:22,selected?Ivory:Alpha(Ivory,.74f),selected);
                if(GUI.Button(area,GUIContent.none,GUIStyle.none)){GUI.FocusControl(null);Pick(i);return;}
                if(more&&i==5)Text(x+242,y-16,100,32,graphic?"Sí":"No",17,Copper);
                if(more&&i==3){
                    Rect field=new Rect(x+113,y-17,125,34);
                    Box(field.x,field.yMax-1,field.width,1,Alpha(Copper,.55f));
                    GUI.SetNextControlName("semilla");
                    if(field.Contains(Event.current.mousePosition)&&Event.current.type==EventType.MouseDown)focus=3;
                    string value=GUI.TextField(field,seedField,9,edit);
                    if(value.Length==0||int.TryParse(value,out _))seedField=value;
                    if(GUI.Button(new Rect(x+253,y-17,85,34),GUIContent.none,GUIStyle.none))Pick(3);
                    Text(x+253,y-17,100,34,"Al azar",16,Copper);
                }
            }
            if(!more){
                Text(x+1,637,334,30,"I B I     /     A L I C A N T E",13,Alpha(Ivory,.82f));
                var label=Names[role];
                Text(765,617,428,40,label,24,Alpha(Color.black,.7f),true,TextAnchor.MiddleRight);
                Text(764,615,428,40,label,24,Ivory,true,TextAnchor.MiddleRight);
                Text(764,652,428,26,Roles[role].ToUpperInvariant()+"    /    "+(role+1).ToString("00")+"  ·  18",13,Copper,true,TextAnchor.MiddleRight);
                if(GUI.Button(new Rect(888,613,310,71),GUIContent.none,GUIStyle.none))OpenRoster();
            }else Text(x,633,600,32,profile.prestige+" de prestigio    /    "+profile.wins+" noches",16,Copper);
            if(!string.IsNullOrEmpty(profile.lastError))Center(450,574,750,44,profile.lastError,15,Red);
        }
        // The three characters occupy the actual square, with a portrait lens on the selected one.
        void Stage()
        {
            float dt=Mathf.Min(.06f,Time.unscaledDeltaTime);
            coverAge+=dt;
            float t=coverAge;
            var p=cast[0];
            float arc=sway?Mathf.Sin(t*.19f):0;
            float angle=155+arc*4.5f;
            Quaternion frame=Quaternion.Euler(0,angle,0);
            Vector3 spot=new Vector3(-1,0,-9);
            float h=role==12?.905f:role==2?.845f:.758f;
            h*=Mathf.Max(1f,1.60f/cam.aspect);
            float dist=1.76f+(sway?.095f*Mathf.Cos(t*.265f)+.28f*Mathf.Exp(-t*.7f):0);
            float offset=h*Mathf.Min(.385f,cam.aspect*.218f);
            focusPlane.focusDistance.Override(dist-.10f);
            cam.fieldOfView=Mathf.Rad2Deg*2*Mathf.Atan2(h*.5f,dist);
            var pivot=spot+Vector3.up*(role==12?1.52f:1.474f);
            cam.transform.SetPositionAndRotation(pivot+frame*new Vector3(-offset,.038f,-dist),frame*Quaternion.Euler(1.2f,0,0));
            p.root.SetPositionAndRotation(spot,Quaternion.Euler(0,155+180+18+Mathf.Sin(t*.425f)*6.5f,0));
            p.Animate(dt,0);
            for(int j=1;j<3;j++){
                float phase=Mathf.Repeat(t*(j==1?1.03f:.91f)+j*12,32);
                float sign=j==1?1:-1;
                var pos=spot+Quaternion.Euler(0,155,0)*new Vector3((phase-16)*sign,0,3.8f+(j-1)*1.25f);
                pos.y=Town.Ground(pos);
                var extra=cast[j];extra.root.SetPositionAndRotation(pos,Quaternion.Euler(0,155+sign*90,0));
                extra.Animate(dt,1.11f,false,false,Vector3.forward*1.11f);
            }
            keyLight.transform.position=pivot+frame*new Vector3(-1.22f,1,-1.34f);
            edgeLight.transform.position=pivot+frame*new Vector3(1.04f,.63f,.73f);
            Sky(48);
        }
    }
}
