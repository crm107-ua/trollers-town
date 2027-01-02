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
            else if(mode==ScreenMode.Lobby)LobbyPanel(dx,dy);
            else if(live){if(!phone)LensOverlay(dx,dy);if(!phone)radar?.Draw(24,coOp?440:walk?506:390);if(encounter!=null){CombatHUD();if(myState!=null&&!endOfWaves&&!chatOpen&&Held(Key.Tab))RoomPlayers();}else HUD();VehicleHud();if(phone){Box(-dx,-dy,1280+dx*2,720+dy*2,Alpha(Ink,.68f));Phone();}else MobileControlsGui();}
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
            if(mode==ScreenMode.Pause)
            {
                // The paused map keeps the cached relief render alive. Drawing
                // it as a side card avoids another scene camera and keeps the
                // WebGL frame budget identical to the live radar.
                Box(1010,68,258,307,Ink);Box(1010,68,258,4,Mint);
                Text(1025,82,228,24,"IBI   /   MAPA 3D",14,Mint,true);
                radar?.Draw(1028,111,pauseMapZoom);
                if(Button(1024,316,45,34,"−",false,19))pauseMapZoom=Mathf.Clamp(pauseMapZoom-.08f,.82f,1.34f);
                if(Button(1074,316,45,34,"+",false,19))pauseMapZoom=Mathf.Clamp(pauseMapZoom+.08f,.82f,1.34f);
                Text(1132,316,126,34,"RELIEVE  ·  "+Mathf.RoundToInt(pauseMapZoom*100)+"%",12,Mist,true,TextAnchor.MiddleCenter);
            }
            Text(x,93,w,30,roomNumber>0?"SALA  0"+roomNumber+"     /     "+(coOp?"ZOMBIS   ·   "+Level(roomDifficulty).ToUpperInvariant():"TODOS CONTRA TODOS"):
                "THE TROLLERS      /      "+(n==null?"IBI":n.clock+"      /      SEMILLA "+n.seed),15,Mint);
            string title=mode switch{
                ScreenMode.Pause=>roomNumber>0?"La sala sigue en juego":"Pausa",ScreenMode.Close=>"Cierre de la sede",ScreenMode.Results=>credits>0?"Has vuelto a tiempo":n.minutes>=660?"Se ha hecho de día":n.health<=0?"El Pato te ha pillado":"Se acabó el viernes",
                ScreenMode.Decree=>"Boletín oficial",ScreenMode.Album=>"Álbum de recibos",ScreenMode.QuitRun=>"¿Abandonar la noche?",ScreenMode.Settings=>"Ajustes",_=>"Cómo jugar"};
            Text(x,132,w,63,title,39,Peach);
            switch(mode){
                case ScreenMode.Pause:
                    if(Button(x,592,309,42,"Y   Clima · "+WeatherName))NextWeather();
                    if(Button(x+323,592,309,42,"U   Luz · "+LightName))NextLight();
                    if(roomNumber>0){
                        if(Button(x,232,248,56,"Continuar"))Resume();
                        if(!endOfWaves)ShareControl(x+263,232,369,56,true);
                    }else if(Button(x,232,w,56,"Continuar",true))Resume();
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
                    if(audioMuted)Text(499,142,234,43,"Silencio general",16,Ember,true,TextAnchor.MiddleRight);
                    MasterSoundButton(new Rect(754,142,202,43),false);
                    ChannelRow("Música",204,ref music);
                    ChannelRow("Ambiente",255,ref ambience);
                    ChannelRow("Sonidos y avisos",306,ref notices);
                    ChannelRow("Efectos",357,ref effects);
                    Box(x,415,w,1,Alpha(Mist,.26f));
                    if(StoryTouch && MobileTouchMode)
                        touchSensitivity=Slider("Cámara táctil",430,touchSensitivity,.04f,.32f);
                    else sensitivity=Slider("Sensibilidad del ratón",430,sensitivity,.03f,.28f);
                    if(Button(x,481,308,46,"Balanceo    "+(sway?"Sí":"No")))sway=!sway;
                    if(Button(x+324,481,308,46,"Destellos    "+(flash?"Sí":"No")))flash=!flash;
                    if(Button(x,557,245,52,"Restablecer audio")){
                        audioMuted=false;
                        music.Reset();ambience.Reset();notices.Reset();effects.Reset();
                    }
                    if(Button(x+261,557,w-261,52,"Guardar y volver",true)){SaveOptions();SetMode(previous);}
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
                    string[] help=encounter!=null?new[]{
                        "WASD    /    Mayús","Avanza o corre. Mira con ratón o flechas.",
                        "V    /    Clic derecho","Alterna tercera, primera y mira. Mantén para apuntar.",
                        "Clic izquierdo    /    R","Dispara y recarga el arma equipada.",
                        "E    /    G    /    1 – 5","Recoge cajas, cambia de arma o elige una ranura.",
                        "P    /    L","Cambia de personaje o enciende la linterna.",
                        "I    /    Tab","En línea, copia la invitación o consulta los jugadores.",
                        "F    /    Zombis","Usa un botiquín junto a un aliado caído. Puedes llevar dos."}:new[]{
                        "WASD    /    Ratón","Camina y mira. Mayús corre. Espacio salta sin carga.",
                        "E    /    Clic","Usa el puesto o coge y suelta piezas. Mantén E si indica tiempo.",
                        "F    /    1 · 2 · 3","Guarda o saca el objeto del hueco seleccionado.",
                        "Botón derecho","Apunta sin carga. Con carga gira la pieza. R la endereza.",
                        "Tab  /  V  /  L  /  P","Móvil, cámara (tercera, primera o mira), linterna y personaje.",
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
        // Draw the same speaker at every resolution without depending on
        // an emoji font in WebGL. Silence remains legible without colour.
        static void SpeakerIcon(float x,float y,Color ink,bool off)
        {
            Box(x-11,y-4,6,8,ink);
            for(int i=0;i<6;i++)Box(x-6+i,y-4-i,1.15f,8+i*2,ink);
            if(off){
                Line(new Vector2(x+3,y-4),new Vector2(x+11,y+4),ink,2.1f);
                Line(new Vector2(x+3,y+4),new Vector2(x+11,y-4),ink,2.1f);
                return;
            }
            for(int j=0;j<2;j++){
                float r=6+5*j;
                Vector2 prev=new Vector2(x-1+r*.707f,y-r*.707f);
                for(int i=-1;i<=2;i++){
                    var next=new Vector2(x-1+r*Mathf.Cos(i*.3927f),y+r*Mathf.Sin(i*.3927f));
                    Line(prev,next,ink,1.9f);
                    prev=next;
                }
            }
        }
        void MasterSoundButton(Rect rect,bool compact)
        {
            bool off=SoundOff,hover=rect.Contains(Event.current.mousePosition);
            var paper=off?Ember:Ivory;
            var ink=hover?Ink:paper;
            Box(rect.x,rect.y,rect.width,rect.height,hover?paper:compact?Alpha(Ink,.80f):Slate);
            SpeakerIcon(rect.x+21,rect.center.y,ink,off);
            string action=MixSilent?"Activar todos":off?"Activar sonido":"Silenciar todo";
            if(!compact)Text(rect.x+47,rect.y,150,43,action,17,ink);
            else if(hover){
                Box(rect.xMax-176,rect.yMax+6,176,32,Alpha(Ink,.91f));
                Center(rect.xMax-176,rect.yMax+6,176,32,action+"   ·   M",14,Ivory);
            }
            if(GUI.Button(rect,GUIContent.none,GUIStyle.none))ToggleSound();
        }
        void ChannelRow(string label,float y,ref AudioFader fader)
        {
            float next=GUI.HorizontalSlider(new Rect(506,y+13,242,27),fader.level,0,1);
            // The displayed percentage is the saved position, not the
            // result of multiplying it by the master and channel mutes.
            if(next!=fader.level){
                fader.level=next;
                fader.muted=false;
            }
            bool off=fader.Gain<=0;
            Text(324,y,179,39,label,18,off?Mist:White);
            Text(753,y,55,39,Mathf.RoundToInt(fader.level*100)+"%",16,off?Mist:Mint,true,TextAnchor.MiddleRight);
            var rect=new Rect(829,y,127,39);
            bool hover=rect.Contains(Event.current.mousePosition);
            var ink=hover?Ink:off?Ember:Peach;
            Box(rect.x,rect.y,rect.width,rect.height,hover?Peach:Slate);
            SpeakerIcon(rect.x+21,rect.center.y,ink,off);
            Text(rect.x+43,y,84,39,off?"Activar":"Silenciar",16,ink);
            if(GUI.Button(rect,GUIContent.none,GUIStyle.none))fader.Toggle();
        }
        float Slider(string s,float y,float value,float min,float max)
        {
            Text(324,y,297,35,s,18,White);Text(894,y,62,35,Mathf.RoundToInt((value-min)/(max-min)*100)+"%",16,Mint,true,TextAnchor.MiddleRight);
            return GUI.HorizontalSlider(new Rect(603,y+11,272,27),value,min,max);
        }
    }
}
