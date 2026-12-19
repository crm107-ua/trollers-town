using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;

namespace TT
{
    // All coordinates are in the same 1280 × 720 safe area as the in-game HUD.
    public sealed partial class Friday
    {
        static readonly string[] Opening = {"El viernes", "Todos contra todos", "Zombis", "Paseo libre", "Personajes", "Más opciones"};
        static readonly int[] Order={0,3,5,1,2,4};
        static readonly string[] Notes={
            "Tres encargos. Una noche para regresar a la sede.",
            "Compite en Ibi por las armas y la munición.",
            "Resistid juntos hasta el último superviviente.",
            "Recorre las calles de Ibi a tu ritmo.",
            "Elige a uno de los dieciocho miembros.",
            "Ajustes, ayuda, álbum y combate en la plaza."
        };
        static readonly Color Ember=Hex("F78061");
        float heat,openingAge;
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
            more=detail;focus=0;indexY=detail?246:271;openingAge=0;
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
                    case 3: requestedMode=0;OpenLobby(false);break;
                    case 5: requestedMode=1;OpenLobby(false);break;
                    case 4: Page(true);break;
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
                Pick(more?focus:Order[focus]);
            } else if(!more){
                if(Down(Key.LeftArrow)||Down(Key.RightArrow)) CoverStep(Down(Key.LeftArrow)?-1:1);
                int i=Down(Key.Digit1)?0:Down(Key.Digit2)?1:Down(Key.Digit3)?2:-1;
                if(i>=0){role=i;RefreshCover();}
            }
        }
        void Shade(float dx,float dy)
        {
            if(!fade){
                fade=new Texture2D(256,1,TextureFormat.RGBA32,false,true);
                fade.wrapMode=TextureWrapMode.Clamp;
                for(int j=0;j<256;j++){
                    float a=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.16f,.98f,j/255f));
                    fade.SetPixel(j,0,new Color(1,1,1,a));
                }
                fade.Apply();
            }
            if(masthead==null)masthead=new GUIStyle(regular){font=Resources.Load<Font>("Anton-Regular"),wordWrap=false};
            Color night=Color.Lerp(Hex("080F13"),Hex("160D0D"),heat);
            GUI.color=Alpha(night,.97f).linear;
            GUI.DrawTexture(new Rect(-dx,-dy,944+dx,720+2*dy),fade);
            GUI.color=Alpha(night,.60f).linear;
            var saved=GUI.matrix;
            GUI.matrix=saved*Matrix4x4.TRS(new Vector3(-dx,720+dy),Quaternion.Euler(0,0,-90),Vector3.one);
            GUI.DrawTexture(new Rect(0,0,218+dy,1280+2*dx),fade);
            GUI.matrix=saved;GUI.color=White;
            // Keep the 3D view visible to all four edges on tall browser windows.
        }
        void Headline(float x,float y,float width,string title,int size,Color tone)
        {
            masthead.fontSize=size;masthead.normal.textColor=tone;
            GUI.Label(new Rect(x,y,width,size*1.52f),title,masthead);
        }
        Texture2D studioMark;
#if !UNITY_WEBGL && !UNITY_EDITOR
        float brandTime;
#endif
        void Cover(float dx,float dy)
        {
            if(!studioMark)studioMark=Resources.Load<Texture2D>("TrollersMarca");
#if !UNITY_WEBGL && !UNITY_EDITOR
            if(brandTime<1.12f){
                if(Event.current.type==EventType.Repaint)brandTime+=Mathf.Min(.08f,Time.unscaledDeltaTime);
                Box(-dx,-dy,1280+dx*2,720+dy*2,Ink);
                GUI.color=Color.white;
                GUI.DrawTexture(new Rect(568,244,144,144),studioMark,ScaleMode.ScaleToFit);
                Center(360,414,560,42,"Un juego de trollers.es",24,Copper);
                if(Event.current.type==EventType.MouseDown)brandTime=2;
                return;
            }
#endif
            Shade(dx,dy);
            Color mark=Color.Lerp(Copper,Ember,heat);
            float x=82-(sway?21*Mathf.Exp(-4*openingAge):0);
            var site=new Rect(1006,44,190,43);
            bool visit=site.Contains(Event.current.mousePosition);
            Box(site.x,site.y,site.width,site.height,Alpha(Ink,visit?.94f:.72f));
            GUI.color=Color.white;
            GUI.DrawTexture(new Rect(site.x+7,site.y+5,33,33),studioMark,ScaleMode.ScaleToFit);
            Text(site.x+52,site.y,135,43,"www.trollers.es",16,visit?Copper:Ivory);
            if(GUI.Button(site,GUIContent.none,GUIStyle.none))Application.OpenURL("https://www.trollers.es/");
            Box(x,72,26,1.5f,mark);
            Text(x+39,59,480,28,"O N E   M O R E   F R I D A Y",13,mark);
            Headline(x-3,95,604,"TROLLERS TOWN",81,Ivory);
            var items=more?Extras:Opening;
            float start=more?246:271,step=more?44:49;
            var mouse=Mouse.current;
            bool moved=mouse!=null&&(mouse.position.ReadValue()-lastPointer).sqrMagnitude>1;
            if(moved)lastPointer=mouse.position.ReadValue();
            if(!more&&EditingSeed)GUI.FocusControl(null);
            if(moved){
                for(int i=0;i<items.Length;i++)
                    if(new Rect(x-22,start+i*step-step*.5f,365,step).Contains(Event.current.mousePosition))focus=i;
            }
            if(Event.current.type==EventType.Repaint)
                indexY=Mathf.Lerp(indexY,start+focus*step,1-Mathf.Exp(-20*Time.unscaledDeltaTime));
            Box(x,indexY-1,31,2,mark);
            for(int i=0;i<items.Length;i++){
                float y=start+i*step;
                bool selected=focus==i;
                float shift=Mathf.SmoothStep(0,1,Mathf.Clamp01(1-Mathf.Abs(y-indexY)/step));
                var area=new Rect(x-12,y-step*.5f,more&&i==3?151:346,step);
                if(!selected)Box(x+2,y,7,1,Alpha(Ivory,.43f));
                Text(x+22+22*shift,y-step*.5f,334,step,items[i],selected?25:21,selected?Ivory:Alpha(Ivory,.72f),selected);
                if(!more&&(i==1||i==2)){
                    float tx=x+(i==2?112:228)+shift*(i==2?36:85);
                    Text(tx,y-12,150,25,i==2?"C O O P":"P V P",11,i==2?Ember:Copper);
                }
                if(GUI.Button(area,GUIContent.none,GUIStyle.none)){GUI.FocusControl(null);Pick(more?i:Order[i]);return;}
                if(more&&i==5)Text(x+305,y-16,100,32,graphic?"Sí":"No",17,mark);
                if(more&&i==3){
                    Rect field=new Rect(x+153,y-17,125,34);
                    Box(field.x,field.yMax-1,field.width,1,Alpha(mark,.55f));
                    GUI.SetNextControlName("semilla");
                    if(field.Contains(Event.current.mousePosition)&&Event.current.type==EventType.MouseDown)focus=3;
                    string value=GUI.TextField(field,seedField,9,edit);
                    if(value.Length==0||int.TryParse(value,out _))seedField=value;
                    if(GUI.Button(new Rect(x+293,y-17,85,34),GUIContent.none,GUIStyle.none))Pick(3);
                    Text(x+293,y-17,100,34,"Al azar",16,mark);
                }
            }
            if(!more){
                Box(x,585,422,1,Alpha(Ivory,.20f));
                Text(x,603,504,34,Notes[focus],17,Alpha(Ivory,.88f),false);
                Text(x,643,504,24,"I B I   /   A L I C A N T E      +      "+Application.version,12,mark);
                Text(764,600,431,41,Names[role],25,Ivory,true,TextAnchor.MiddleRight);
                Text(764,641,430,26,Roles[role].ToUpperInvariant()+"    /    "+(role+1).ToString("00")+"  ·  18",13,mark,true,TextAnchor.MiddleRight);
                if(GUI.Button(new Rect(888,605,310,71),GUIContent.none,GUIStyle.none))OpenRoster();
            }else Text(x,635,600,32,profile.prestige+" de prestigio    /    "+profile.wins+" noches",16,mark);
            if(!string.IsNullOrEmpty(profile.lastError))Center(450,574,750,44,profile.lastError,15,Red);
        }
        // The three characters occupy the actual square, with a portrait lens on the selected one.
        void Stage()
        {
            float dt=Mathf.Min(.06f,Time.unscaledDeltaTime);
            coverAge+=dt;openingAge+=dt;
            bool plague=mode==ScreenMode.Lobby?requestedMode==1:mode==ScreenMode.Title&&!more&&focus==2;
            heat=Mathf.Lerp(heat,plague?1:0,1-Mathf.Exp(-4*dt));
            keyLight.color=Color.Lerp(new Color(1,.87f,.73f),new Color(.65f,.82f,.83f),heat);
            edgeLight.color=Color.Lerp(new Color(1,.76f,.47f),new Color(1,.14f,.055f),heat);
            edgeLight.intensity=6.9f+heat*(9f+Mathf.Sin(coverAge*5.2f)*1.6f);
            float t=coverAge;
            var p=cast[0];
            float arc=sway?Mathf.Sin(t*.19f):0;
            float angle=153+arc*5.7f+heat*8;
            Quaternion frame=Quaternion.Euler(0,angle,0);
            Vector3 spot=new Vector3(-1,0,-9);
            float h=role==12?.905f:role==2?.915f:.846f;
            h*=1-.126f*heat;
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
            Sky(79+heat*90);
        }
    }
}
