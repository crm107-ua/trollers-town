using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        static readonly string[] Levels={"Normal","Fácil","Difícil","Extrema"};
        static readonly int[] LevelOrder={1,0,2,3};
        static string Level(int id)=>Levels[Clamp(id,0,Levels.Length-1)];
        static string PlayerName(NetState state)=>string.IsNullOrWhiteSpace(state.Nick)?Names[state.Actor]:state.Nick;
        string nick="";
        bool editingNick;
        int desiredDifficulty,roomDifficulty;
        int[] lobbyDifficulties,lobbySeeds;
        float shareUntil;
        GUIStyle nickStyle;

        void ShareRoom()
        {
            if(roomNumber<=0||endOfWaves||n==null)return;
            CopyInvite(roomNumber,n.seed,coOp);
            shareUntil=Time.realtimeSinceStartup+2.7f;
        }
        string ShareLabel()
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            if(Time.realtimeSinceStartup<shareUntil)return "Enlace copiado";
#endif
            return "I    Compartir sala";
        }
        bool InviteLive()
        {
            if(inviteRoom<1||inviteRoom>3||inviteSeed<=0||lobbySeats==null||lobbyModes==null||lobbySeeds==null)return false;
            int k=inviteRoom-1;
            return lobbySeats[k]>0&&lobbyModes[k]==requestedMode&&lobbySeeds[k]==inviteSeed;
        }
        void NickField(float x,float y,Color mark)
        {
            if(nickStyle==null){
                nickStyle=new GUIStyle(edit){alignment=TextAnchor.MiddleLeft,fontSize=18};
                nickStyle.normal.textColor=Ivory;
            }
            Text(x,y,183,42,"Apodo opcional",16,Mist,false);
            var field=new Rect(x+181,y,345,42);
            if(Event.current.type==EventType.MouseDown&&!field.Contains(Event.current.mousePosition))GUI.FocusControl(null);
            if(editingNick&&Event.current.type==EventType.KeyDown&&
                (Event.current.keyCode==KeyCode.Return||Event.current.keyCode==KeyCode.KeypadEnter||Event.current.keyCode==KeyCode.Escape)){
                GUI.FocusControl(null);Event.current.Use();
            }
            Box(field.x,field.y,field.width,field.height,Alpha(Ink,.71f));
            GUI.SetNextControlName("apodo");
            string value=GUI.TextField(new Rect(field.x+12,y+1,field.width-24,40),nick,16,nickStyle);
            if(value!=nick){
                nick="";
                foreach(char ch in value)if(char.IsLetterOrDigit(ch)||ch=='_'||ch=='-'||ch=='.'||ch==' ')nick+=ch;
            }
            editingNick=GUI.GetNameOfFocusedControl()=="apodo";
            if(!editingNick&&string.IsNullOrWhiteSpace(nick))Text(field.x+12,y,315,42,Names[role],16,Mist,false);
            Box(field.x,y+41,field.width,1,editingNick?mark:Alpha(Ivory,.24f));
        }

        void LobbyPanel(float dx,float dy)
        {
            Shade(dx,dy);
            bool infected=requestedMode==1,invited=inviteRoom>0;
            Color mark=infected?Ember:Copper;
            const float x=82;
            Text(x,43,540,25,invited?"I N V I T A C I Ó N     /     S A L A   0"+inviteRoom:
                "I B I    /    "+(infected?"C O O P E R A T I V O":"C O M P E T I T I V O"),13,mark);
            Headline(x-2,70,614,infected?"ZOMBIS":"TODOS CONTRA TODOS",49,Ivory);
            Text(x,145,307,37,Names[role],20,Ivory);
            Text(x+302,145,224,37,"P    Cambiar personaje",15,mark,true,TextAnchor.MiddleRight);
            if(!joining&&GUI.Button(new Rect(x,142,526,41),GUIContent.none,GUIStyle.none)){
                editingNick=false;GUI.FocusControl(null);OpenRoster();return;
            }
            NickField(x,190,mark);
            if(invited){
                Text(x,251,529,37,"Elige un personaje y confirma tu entrada.",17,Ivory,false);
            }else if(infected){
                Text(x,249,153,42,"Al crear la sala",15,Mist,false);
                for(int i=0;i<4;i++){
                    int id=LevelOrder[i];
                    var rect=new Rect(x+151+i*95,249,90,42);
                    bool chosen=desiredDifficulty==id,hot=rect.Contains(Event.current.mousePosition);
                    Box(rect.x,rect.y,90,42,chosen?mark:Alpha(Ink,hot?.97f:.58f));
                    Center(rect.x,rect.y,90,42,Level(id),15,chosen?Ink:hot?mark:Ivory);
                    if(!joining&&GUI.Button(rect,GUIContent.none,GUIStyle.none)){desiredDifficulty=id;Sound("click");}
                }
            }else Text(x,251,529,37,"Hasta "+RoomCapacity+" jugadores por sala, cada uno con un personaje distinto.",16,Mist,false);
            for(int i=0;i<3;i++){
                if(invited&&i+1!=inviteRoom)continue;
                float y=312+(invited?0:i)*63;
                int seats=lobbySeats==null?-1:lobbySeats[i];
                bool taken=seats>0&&IsTaken(i+1,role);
                bool other=seats>0&&lobbyModes!=null&&lobbyModes[i]!=requestedMode;
                bool over=seats>0&&lobbySeeds!=null&&lobbySeeds[i]==0;
                bool expired=invited&&seats>=0&&!InviteLive();
                bool coopRoom=seats>0&&lobbyModes!=null&&lobbyModes[i]==1;
                string detail=seats<0?"—":expired?"Enlace caducado":seats==0?"Disponible":over?"Partida terminada":
                    (coopRoom?(other?"Zombis":Level(lobbyDifficulties==null?0:lobbyDifficulties[i])):"Competitiva")+"   ·   "+seats+" / "+RoomCapacity;
                Box(x,y,526,1,Alpha(Ivory,.21f));
                Text(x,y+3,116,57,"Sala  0"+(i+1),19,Ivory);
                Text(x+124,y+3,210,57,detail,16,expired?Orange:seats>0?Mint:Mist,false);
                if(seats<0||seats>=RoomCapacity||joining||other||expired||over)
                    Center(x+350,y+11,176,41,expired||over?"Cerrada":seats>=RoomCapacity?"Completa":other?"Otro modo":"—",16,Mist);
                else{
                    Rect zone=new Rect(x+350,y+11,176,41);
                    bool hot=zone.Contains(Event.current.mousePosition);
                    Box(zone.x,zone.y,zone.width,zone.height,hot||invited&&!taken?mark:Alpha(Ink,.80f));
                    Center(zone.x,zone.y,zone.width,zone.height,taken?"Ya elegido":seats==0?"Crear":invited?"Unirse   ·   Intro":"Unirse",17,hot||invited&&!taken?Ink:taken?Ember:mark);
                    if(GUI.Button(zone,GUIContent.none,GUIStyle.none)){ConnectSlot(i+1);return;}
                }
            }
            float bottom=invited?387:506;
            string hint=invited&&lobbySeats!=null&&!InviteLive()?"Esta partida ya no está disponible. Pide otra invitación o elige una sala nueva.":
                infected?"E guarda botiquines. F reanima a un aliado cercano. La partida acaba si nadie queda en pie.":
                "Recoge armas y munición en la plaza. Usa V para cambiar de vista e I para compartir la sala.";
            Text(x,bottom,526,55,roomStatus.Length>0?roomStatus:hint,16,socket==null?Orange:Ivory,false);
            if(Button(x,bottom+66,122,41,"Volver")){Title();return;}
            if(socket==null){
                if(Button(x+134,bottom+66,166,41,"Reintentar",true))OpenLobby(localLink);
            }else if(invited&&!joining&&Button(x+134,bottom+66,166,41,"Ver todas")){
                ClearInvite();previewRoom=0;roomStatus="";
            }
#if !UNITY_WEBGL || UNITY_EDITOR
            if(!joining&&Button(x+323,bottom+66,201,41,localLink?"Servidor público":"Túnel local",false,15))OpenLobby(!localLink);
#endif
            Text(x,bottom+122,529,27,"TROLLERS TOWN"+"       ·       "+(invited?"Intro   Unirse":"1 – 3   Elegir sala"),13,mark);
        }

        void PlayerLine(NetState actor,int row)
        {
            float y=227+row*40;
            Color color=actor.HP<=0?Ember:actor==myState?Mint:Ivory;
            Box(329,y,622,1,Alpha(Ivory,.16f));
            bool host=actor.Id==roomHost;
            if(host){
                Box(338,y+9,47,20,Copper);
                Center(338,y+9,47,20,"HOST",11,Ink);
            }
            TagText(host?392:338,y,host?178:233,38,PlayerName(actor),16,color);
            Text(578,y,202,38,Names[actor.Actor],15,Mist,false);
            Center(795,y,72,38,actor.HP<=0?"Caído":actor.HP.ToString(),15,color);
            Center(881,y,64,38,actor.Score.ToString(),16,Ivory);
        }
        void RoomPlayers()
        {
            int height=192+40*(opponents.Count+1);
            Box(301,123,678,height,Alpha(Ink,.95f));
            Text(331,141,630,35,"SALA  0"+roomNumber+"     /     "+(coOp?"ZOMBIS     ·     "+Level(roomDifficulty).ToUpperInvariant():"TODOS CONTRA TODOS"),20,coOp?Ember:Copper);
            Text(338,186,230,31,"JUGADOR    ·    HOST = ANFITRIÓN",11,Mist);
            Text(578,186,202,31,"PERSONAJE",13,Mist);
            Center(795,186,72,31,"SALUD",13,Mist);
            Center(881,186,64,31,"BAJAS",13,Mist);
            int i=0;
            PlayerLine(myState,i++);
            foreach(var o in opponents.Values)PlayerLine(o.state,i++);
            Text(338,250+i*40,602,32,ShareLabel()+"     ·     V   Vista     ·     P   Personaje",16,Mint);
        }
    }
}
