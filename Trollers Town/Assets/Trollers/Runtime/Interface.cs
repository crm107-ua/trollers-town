using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;
namespace TT
{
    public sealed partial class Friday
    {
        static readonly Color Ink=Hex("101527"), Slate=Hex("252E42"), Peach=Hex("FFEBCA"), Mint=Hex("56E0CD"),
            Orange=Hex("FFAC4B"), Red=Hex("FF6270"), Mist=Hex("B2C2D3"), White=Color.white;
        static Color Alpha(Color c,float a){c.a=a;return c;}
        GUIStyle bold,regular,display,edit;
        Texture2D fade;
        static void Box(float x,float y,float w,float h,Color c)
        {
            if(w<=0 || h<=0)return;GUI.color=c.linear;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        }
        void Text(float x,float y,float w,float h,string s,int size,Color c,bool strong=true,TextAnchor a=TextAnchor.MiddleLeft)
        {
            var st=strong?(size>43?display:bold):regular;
            st.fontSize=size;st.normal.textColor=c;st.alignment=a;
            GUI.Label(new Rect(x,y,w,h),s,st);
        }
        void Center(float x,float y,float w,float h,string s,int size,Color c,bool strong=true)
            =>Text(x,y,w,h,s,size,c,strong,TextAnchor.MiddleCenter);
        static void Line(Vector2 a,Vector2 b,Color c,float width)
        {
            var m=GUI.matrix;var dir=b-a;
            GUI.matrix=m*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg),Vector3.one);
            Box(0,-width*.5f,dir.magnitude,width,c);GUI.matrix=m;
        }
        static void Diamond(float x,float y,float r,Color color)
        {
            var m=GUI.matrix;GUI.matrix=m*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,45),Vector3.one);
            Box(-r*.5f,-r*.5f,r,r,color);GUI.matrix=m;
        }
        bool Button(float x,float y,float w,float h,string s,bool active=false,int size=17)
        {
            var r=new Rect(x,y,w,h); bool hover=r.Contains(Event.current.mousePosition);
            Box(x,y,w,h,hover?Peach:active?Mint:Slate);
            Center(x,y,w,h,s,size,active||hover?Ink:Peach);
            if(!GUI.Button(r,GUIContent.none,GUIStyle.none))return false;
            Sound("click");return true;
        }
        void OnGUI()
        {
            if(bold==null){
                regular=new GUIStyle(GUI.skin.label){padding=new RectOffset(0,0,0,0),wordWrap=true,clipping=TextClipping.Clip,richText=false};
                bold=new GUIStyle(regular){fontStyle=FontStyle.Bold};display=new GUIStyle(bold);
                edit=new GUIStyle(bold){alignment=TextAnchor.MiddleCenter,fontSize=20,wordWrap=false};
                edit.normal.textColor=Peach;edit.focused.textColor=White;
            }
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            float dx=Screen.width/scale/2-640,dy=Screen.height/scale/2-360;
            var old=GUI.matrix;GUI.matrix=Matrix4x4.TRS(new Vector3(dx*scale,dy*scale,0),Quaternion.identity,Vector3.one*scale);
            if(mode==ScreenMode.Roster)RosterPanel(dx,dy);
            else if(mode==ScreenMode.Title)Cover(dx,dy);
            else if(live){HUD();if(phone){Box(-dx,-dy,1280+dx*2,720+dy*2,Alpha(Ink,.68f));Phone();}}
            else{
                Box(-dx,-dy,1280+dx*2,720+dy*2,Alpha(Ink,.81f));
                if(mode==ScreenMode.Cards)Rewards();else Panel();
            }
            GUI.matrix=old;GUI.color=White;
        }
        void Begin()
        {
            if(!int.TryParse(seedField,out int seed))seed=2712;
            seedField=seed.ToString();StartRun(seed,role,false,true);
        }
        void Open(ScreenMode next){previous=mode;SetMode(next);}
        void Cover(float dx,float dy)
        {
            if(!fade){
                fade=new Texture2D(128,1,TextureFormat.RGBA32,false);
                fade.wrapMode=TextureWrapMode.Clamp;
                for(int j=0;j<128;j++)fade.SetPixel(j,0,new Color(1,1,1,Mathf.SmoothStep(1,0,j/127f)));
                fade.Apply();
            }
            Box(-dx,-dy,494+dx,720+dy*2,Ink);
            GUI.color=Ink.linear;GUI.DrawTexture(new Rect(493,-dy,171,720+dy*2),fade);GUI.color=White;
            Box(48,38,28,5,Mint);Box(80,38,9,5,Orange);
            Text(100,27,394,28,"IBI    /    ALICANTE         20:00 — 07:00",14,Mist);
            Text(44,59,435,48,"THE",40,Mint);
            Text(45,99,499,100,"TROLLERS",76,Hex("BC463D"));
            Text(41,94,502,100,"TROLLERS",76,Peach);
            Box(48,199,292,34,Orange);
            Center(48,199,292,34,"O N E   M O R E   F R I D A Y",17,Ink);
            Text(48,246,426,55,"Tres encargos. Un pato. Y alguien que lleva tu cara. Vuelve a la sede antes de las siete.",18,Peach,false);
            Text(48,309,441,24,"GABINETE     /     "+(role+1).ToString("00")+"  DE  18",14,Mint);
            Box(48,342,422,100,Slate);Box(48,342,5,100,Orange);
            Text(68,347,380,36,Names[role],23,Peach);
            Text(68,380,386,24,Roles[role],15,Mint);
            Text(68,405,392,28,Skills[role],15,White,false);
            if(Button(48,454,49,46,"‹",false,26))CoverStep(-1);
            if(Button(106,454,306,46,"Elegir personaje     /     P",false,17))OpenRoster();
            if(Button(421,454,49,46,"›",false,26))CoverStep(1);
            Box(48,519,422,1,Slate);
            Text(48,530,93,33,"SEMILLA",14,Mist);Box(146,530,152,34,Slate);
            string input=GUI.TextField(new Rect(146,530,152,34),seedField,9,edit);
            if(input.Length==0 || int.TryParse(input,out _))seedField=input;
            if(Button(308,530,162,34,"Al azar",false,15))seedField=Random.Range(1000,999999).ToString();
            if(Button(48,582,422,56,"EMPEZAR EL VIERNES      /      ENTER",true,19))Begin();
            if(Button(48,650,203,37,"Cómo jugar",false,15))Open(ScreenMode.Instructions);
            if(Button(259,650,211,37,"Ajustes",false,15))Open(ScreenMode.Settings);
            Box(938,31,299,39,Alpha(Ink,.92f));Diamond(958,50,12,Orange);
            Text(979,31,250,39,profile.prestige+"  PRESTIGIO    /    "+profile.wins+"  NOCHES",14,Peach);
            if(Button(665,637,278,50,"Paseo por el casco antiguo",false,16))StartRun(2712,role,true,true);
            if(Button(954,637,162,50,"Álbum",false,16))Open(ScreenMode.Album);
            if(Button(1127,637,110,50,"Salir",false,16)){
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
            if(!string.IsNullOrEmpty(profile.lastError))Center(550,574,700,48,profile.lastError,15,Red);
        }
        void SelectCard(int i)
        {
            if(n.choices.Length!=3)return;
            string id=n.choices[i];n.Choose(id);Resume();Say(Night.CardName(id)+"  ·  "+Night.CardText(id));
        }
        void Rewards()
        {
            Center(0,101,1280,34,"PROYECTO  0"+n.stage+"    /    "+Chapters[n.stage-1],17,Orange);
            Center(0,136,1280,68,"Elige una mejora",50,Peach);
            Center(0,212,1280,36,n.points+" puntos en juego   ·   Cobra en la sede o sigue con el viernes.",19,White,false);
            for(int i=0;i<3;i++){
                string id=n.choices[i]; Color ink=id[0]=='E'?Orange:id[0]=='R'?Mint:Mist;
                float x=104+i*365;
                Box(x,289,342,261,Ink);Box(x,289,342,6,ink);
                Text(x+23,310,290,36,"0"+(i+1)+"   /   "+(id[0]=='E'?"ÉPICA":id[0]=='R'?"RARA":"COMÚN"),15,ink);
                Text(x+23,350,301,60,Night.CardName(id),23,Peach);
                Text(x+23,412,296,65,Night.CardText(id),18,White,false,TextAnchor.UpperLeft);
                if(Button(x+20,489,302,43,"Elegir    "+(i+1),i==0)){SelectCard(i);return;}
            }
        }
        void Panel()
        {
            float x=324,w=632;
            Box(287,68,706,584,Ink);Box(287,68,706,6,Orange);
            Text(x,93,w,30,"THE TROLLERS      /      "+(n==null?"IBI":n.clock+"      /      SEMILLA "+n.seed),15,Mint);
            string title=mode switch{
                ScreenMode.Pause=>"Pausa",ScreenMode.Close=>"Cierre de la sede",ScreenMode.Results=>credits>0?"Has vuelto a tiempo":n.minutes>=660?"Se ha hecho de día":n.health<=0?"El Pato te ha pillado":"Se acabó el viernes",
                ScreenMode.Decree=>"Boletín oficial",ScreenMode.Album=>"Álbum de recibos",ScreenMode.QuitRun=>"¿Abandonar la noche?",ScreenMode.Settings=>"Ajustes",_=>"Cómo jugar"};
            Text(x,132,w,63,title,39,Peach);
            switch(mode){
                case ScreenMode.Pause:
                    if(Button(x,232,w,56,"Continuar",true))Resume();
                    if(Button(x,305,w,56,"Cambiar personaje    /    P"))OpenRoster();
                    if(Button(x,524,w,56,"Cómo jugar"))Open(ScreenMode.Instructions);
                    if(Button(x,378,w,56,"Ajustes"))Open(ScreenMode.Settings);
                    if(Button(x,451,w,56,"Volver al menú")){if(walk)Title();else SetMode(ScreenMode.QuitRun);}
                    break;
                case ScreenMode.QuitRun:
                    Text(x,220,w,100,"Si te vas sin cobrar, se perderán los puntos de esta noche. El prestigio de los viernes anteriores se conserva.",22,White,false);
                    if(Button(x,491,w,49,"Seguir jugando",true))Resume();
                    if(Button(x,553,w,49,"Abandonar sin cobrar")){n.Close(false,false);Title();}
                    break;
                case ScreenMode.Decree:
                    Text(x,219,w,46,"DECRETO   0"+(readDecree+1)+"     /     2 HORAS",17,Orange);
                    Text(x,267,w,48,Night.DecreeName(readDecree),30,White);
                    Text(x,323,w,106,Night.DecreeText(readDecree),23,Peach,false);
                    Text(x,436,w,66,"Tienes 10 segundos para adaptarte. La primera infracción suma 10 de desfase.",17,Mist,false);
                    if(Button(x,553,w,52,"Entendido     /     Enter",true))Resume();
                    break;
                case ScreenMode.Close: case ScreenMode.Results:
                    bool results=mode==ScreenMode.Results; bool extra=results?endingBonus:Bonus;
                    int possible=n.Score(extra);
                    string[] lines={"Proyectos   "+n.stage+"/3","Presupuesto extraordinario","Prima de regreso","Altavoz recuperado"};
                    int[] amounts={n.points,n.Has("E3")?n.points/2:0,n.Has("R6")?15:0,extra?40:0};
                    for(int i=0;i<4;i++){Text(x,213+i*38,w,33,lines[i],19,White,false);
                        Text(x,213+i*38,w,33,"+"+amounts[i],20,Mist,true,TextAnchor.MiddleRight);}
                    Box(x,379,w,1,Slate);
                    Text(x,391,w,51,(results?"Prestigio cobrado    ":"Total en juego    ")+(results?credits:possible),28,Orange);
                    Text(x,447,w,48,results?(profile.lastError??("Prestigio total    "+profile.prestige+"     /     Récord    "+profile.best)):n.stage==0?"Aún no has completado ningún encargo.":"Confirmar cierra esta noche y guarda el prestigio.",17,Mist,false);
                    if(results){if(Button(x,551,w,52,"Volver al menú",true))Title();}
                    else{
                        if(Button(x,500,w,49,n.stage>0?"Confirmar el cobro":"Abandonar sin premio",true))Finish(n.stage>0);
                        if(Button(x,562,w,48,"Seguir jugando"))Resume();
                    }
                    break;
                case ScreenMode.Settings:
                    sensitivity=Slider("Sensibilidad del ratón",241,sensitivity,.03f,.28f);
                    effectsVol=Slider("Ambiente y efectos",304,effectsVol,0,1);
                    musicVol=Slider("Música",367,musicVol,0,1);
                    if(Button(x,454,303,46,"Balanceo    "+(sway?"Sí":"No")))sway=!sway;
                    if(Button(x+317,454,315,46,"Destellos    "+(flash?"Sí":"No")))flash=!flash;
                    if(Button(x,553,w,52,"Guardar y volver",true)){SaveOptions();SetMode(previous);}
                    break;
                case ScreenMode.Album:
                    Text(x,205,w,60,"30   Álbum     /     100   Mochila verde     /     200   Distintivo",19,Orange);
                    if(!profile.album)Text(x,286,w,110,"Consigue 30 puntos de prestigio para abrir el álbum. Completa Kansas y vuelve a la sede para cobrar.",21,White,false);
                    else for(int i=0;i<Mathf.Min(profile.receipts.Count,6);i++){
                        Receipt receipt=profile.receipts[profile.receipts.Count-i-1];
                        Text(x,279+i*39,w,32,receipt.time+"    /    "+Names[receipt.actor]+"    /    "+receipt.stage+" encargos    /    "+receipt.value+" pts",18,White);
                    }
                    if(Button(x,553,w,52,"Volver",true))Title();break;
                default:
                    string[] help={
                        "WASD    /    Ratón","Camina y mira. Mayús corre. Espacio salta sin carga.",
                        "E    /    Clic","Usa el puesto o coge y suelta piezas. Mantén E si indica tiempo.",
                        "F    /    1 · 2 · 3","Guarda o saca el objeto del hueco seleccionado.",
                        "Botón derecho","Gira la carga. R endereza. La rueda cambia la distancia.",
                        "Tab  /  V  /  L  /  P","Móvil, cámara, linterna y cambio de personaje.",
                        "Q    /    C    /    B","Mantén Q para beber o C para comer. Compra con B en las máquinas.",
                        "Antes de las 07:00","Vuelve a la mesa de la sede y pulsa E para cobrar."};
                    for(int i=0;i<7;i++){
                        Text(x,202+i*46,167,45,help[i*2],16,Mint);
                        Text(x+179,202+i*46,450,45,help[i*2+1],16,White,false);
                    }
                    if(Button(x,553,w,52,"Volver",true))SetMode(previous);
                    break;
            }
        }
        float Slider(string s,float y,float value,float min,float max)
        {
            Text(324,y,297,35,s,18,White);Text(894,y,62,35,Mathf.RoundToInt((value-min)/(max-min)*100)+"%",16,Mint,true,TextAnchor.MiddleRight);
            return GUI.HorizontalSlider(new Rect(603,y+11,272,27),value,min,max);
        }
    }
}
