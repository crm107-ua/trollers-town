using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        [Serializable] sealed class RoomCommand
        {
            public string Op,Nick;
            public int Room,Actor,Life,Site,Gun,Mode,Target,Difficulty,Seed;
            public float X,Y,Z,Yaw,Pitch,DX,DY,DZ;
            public bool Vehicle;
        }
#pragma warning disable 0649 // Filled by JsonUtility from the room service.
        [Serializable] sealed class RoomEvent
        {
            public int Seq,Kind,Source,Target,Gun,FromActor,ToActor;
            public float At;
            public string FromNick,ToNick;
        }
        [Serializable] sealed class RoomPacket
        {
            public string Op,Error,Text,Nick;
            public int Actor;
            public int Room,Id,Seed,Rev,Host;
            public float Age;
            public int[] Rooms,Modes,Taken,Difficulties,Seeds;
            public int Mode,Wave,Remaining,Difficulty;
            public float Break;
            public bool Over;
            public RoomEvent[] Events;
            public ZombieState[] Zombies;
            public NetState[] Players;
            public Drop[] Loot;
        }
        [Serializable] sealed class NetState
        {
            public string Nick;
            public int Id,Actor,HP,Score,Deaths,Life,Gun,Shots,Hit,Bag,Ammo,Reserve,Magazine,Last,Revives,Saves,Kits;
            public float X,Y,Z,Yaw,Pitch,Reload,Dead,Shield,Energy,DX,DY,DZ;
            public bool Vehicle;
            public Vector3 Position=>new Vector3(X,Y,Z);
        }
#pragma warning restore 0649
        sealed class Opponent
        {
            public NetState state;
            public Transform pivot;
            public WeaponView gun;
            public Figure figure;
            public VehicleController vehicle;
            public float recoil;
        }
        readonly Dictionary<int,Opponent> opponents=new Dictionary<int,Opponent>();
        readonly List<int> gone=new List<int>();
        RoomLink socket;
        NetState myState;
        const int RoomCapacity=5;
        int roomNumber,roomHost;
        int[] lobbySeats,lobbyModes,takenMasks;
        int requestedMode,previewRoom;
        bool coOp,exhausted;
        bool IsTaken(int slot,int id)=>slot>0&&takenMasks!=null&&takenMasks.Length>=slot&&(takenMasks[slot-1]&(1<<id))!=0;
        bool Unavailable(int id)=>roomNumber>0?id!=role&&IsTaken(roomNumber,id):
            (mode==ScreenMode.Lobby||mode==ScreenMode.Roster&&origin==ScreenMode.Lobby)&&IsTaken(previewRoom,id);
        void ChangeSeat(int actor)
        {
            if(Unavailable(actor)){Say("Ya elegido");return;}
            if(socket!=null)socket.Send(JsonUtility.ToJson(new RoomCommand{Op="actor",Actor=actor}));
        }
        string roomStatus="";
        float lastEvent,nextSend;
        bool joining,localLink;

        void DisconnectRoom()
        {
            ClearChat();
            roomHost=0;PublishInvite("");
            socket?.Dispose();socket=null;
            lobbySeats=lobbyModes=takenMasks=lobbyDifficulties=lobbySeeds=null;
            joining=editingNick=false;previewRoom=0;roomDifficulty=0;shareUntil=0;
        }
        void OpenLobby(bool local)
        {
            DisconnectRoom();
            localLink=local;
#if UNITY_WEBGL && !UNITY_EDITOR
            localLink=Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var page)&&page.IsLoopback&&page.Port==4644;
            string url=localLink?"ws://"+page.Authority+"/v1":"wss://game.trollers.es/v1";
#else
            string url=local?"ws://127.0.0.1:4644/v1":"wss://game.trollers.es/v1";
#endif
            SetMode(ScreenMode.Lobby);
            roomStatus="Conectando…";lastEvent=Time.realtimeSinceStartup;
            socket=new RoomLink(url);
        }
        void ConnectSlot(int slot)
        {
            if(socket==null||!socket.Ready||joining||lobbySeats==null||slot<1||slot>3||lobbySeats[slot-1]>=RoomCapacity)return;
            if(inviteRoom!=0&&(slot!=inviteRoom||!InviteLive()))return;
            if(lobbySeats[slot-1]>0&&lobbySeeds!=null&&lobbySeeds[slot-1]==0)return;
            if(lobbySeats[slot-1]>0&&lobbyModes!=null&&lobbyModes[slot-1]!=requestedMode)return;
            previewRoom=slot;
            if(IsTaken(slot,role)){
                Sound("click");roomStatus="Ya elegido · Selecciona otro personaje para la sala 0"+slot;
                OpenRoster();return;
            }
            joining=true;roomStatus="Entrando en la plaza…";
            socket.Send(JsonUtility.ToJson(new RoomCommand{Op=lobbySeats[slot-1]==0?"create":"join",Room=slot,Actor=role,Mode=requestedMode,
                Nick=nick.Trim(),Difficulty=requestedMode==1&&lobbySeats[slot-1]==0?desiredDifficulty:0,Seed=inviteRoom>0?inviteSeed:0}));
        }
        void RoomPump()
        {
            if(socket==null)return;
            float time=Time.realtimeSinceStartup;
            if(socket.Failed||time-lastEvent>12){
                if(mode==ScreenMode.Roster)CloseRoster(false);
                int destination=inviteRoom,session=inviteSeed;
                Title();SetMode(ScreenMode.Lobby);
                inviteRoom=destination;inviteSeed=session;
                roomStatus="Sin conexión a la sala. Comprueba la red y vuelve a intentarlo.";
                return;
            }
            for(int i=0;i<20;i++){
                string message=socket.Read();
                if(message==null)break;
                lastEvent=time;
                var packet=JsonUtility.FromJson<RoomPacket>(message);
                if(packet.Op=="chat"||packet.Op=="chatWait"){ReadChat(packet);continue;}
                if(packet.Difficulties!=null&&packet.Difficulties.Length==3)lobbyDifficulties=packet.Difficulties;
                if(packet.Seeds!=null&&packet.Seeds.Length==3)lobbySeeds=packet.Seeds;
                if(packet.Taken!=null&&packet.Taken.Length==3)takenMasks=packet.Taken;
                if(packet.Modes!=null&&packet.Modes.Length==3)lobbyModes=packet.Modes;
                if(packet.Op=="error"&&myState!=null){Say(packet.Error);continue;}
                if(packet.Op=="lobby"&&myState!=null){
                    if(mode==ScreenMode.Roster)CloseRoster(false);
                    Title();return;
                }
                if(packet.Op=="lobby"||packet.Op=="error"){
                    lobbySeats=packet.Rooms;
                    if(packet.Op=="error"){roomStatus=packet.Error;joining=false;}
                    if(inviteRoom>0)previewRoom=inviteRoom;
                    else if(previewRoom==0&&mode==ScreenMode.Lobby&&lobbyModes!=null&&lobbySeats!=null)
                        for(int k=0;k<3;k++)if(lobbySeats[k]>0&&lobbyModes[k]==requestedMode&&IsTaken(k+1,role)){previewRoom=k+1;break;}
                    if(roomStatus=="Conectando…")roomStatus="";
                }
                if(packet.Op=="state")AcceptFrame(packet);
            }
            if(myState==null)return;
            if(live&&myState.HP>0&&time>=nextSend)SendPosition();
            foreach(var o in opponents.Values)PoseOpponent(o,Min(.1f,Time.unscaledDeltaTime));
            if(coOp)AnimateHorde(Min(.1f,Time.unscaledDeltaTime));
        }
        void AcceptFrame(RoomPacket p)
        {
            NetState me=null;
            foreach(var actor in p.Players)if(actor.Id==p.Id)me=actor;
            if(me==null)return;
            if(myState==null){
                ClearChat();
                StartRun(p.Seed,me.Actor,true,true);
                roomNumber=p.Room;joining=editingNick=false;coOp=p.Mode==1;
                roomDifficulty=p.Difficulty;ClearInvite();
                PublishInvite(InviteUrl(p.Room,p.Seed,coOp));
                if(coOp)audioKit.Invasion();
                run.name="Sala "+roomNumber;
                Arm(encounter=new Encounter{online=true});
                var crowd=run.Find("Vecindario");
                if(crowd)crowd.gameObject.SetActive(false);
                gente=null;
                Say("Intro   Chat    ·    I   Invitar    ·    Tab   Jugadores    ·    V   Cámara");
            }
            if(me.Actor!=role){
                SwitchActor(me.Actor);PlayerPrefs.SetInt("tt_actor",role);PlayerPrefs.Save();
            }
            if(me.Energy<=1)exhausted=true;
            if(me.Energy>=20)exhausted=false;
            // El reloj ambiental pertenece a EnvironmentManager durante una
            // partida. El age de red solo sirve para el fallback de escenas
            // antiguas sin manager activo.
            if(environment==null || !environment.IsActive)
                weatherTime=p.Age+(coOp?34:0);
            if(p.Loot!=null&&p.Loot.Length>0){
                drops.Clear();scan=0;
                foreach(var d in p.Loot)
                    if(d.Site>=0&&d.Site<locations.spots.Length&&d.Kind>=0&&d.Kind<=(coOp?6:5))drops.Add(d);
            }
            var e=encounter;
            if(myState==null||me.Life!=myState.Life){
                if(mode==ScreenMode.Roster)CloseRoster(false);
                if(coOp&&myState!=null&&myState.HP==0&&me.HP==65){Sound("reward");Say("Te han reanimado   ·   65 de salud");}
                Warp(me.Position,me.Yaw);
                avatar.root.gameObject.SetActive(third);
                e.weapon.root.gameObject.SetActive(true);e.recoil=e.delay=0;nearby=null;
            }else{
                if((me.Position-player.position).sqrMagnitude>2.56f&&mode!=ScreenMode.Roster&&!IsDriving)Warp(me.Position,yaw);
                if(me.Hit>myState.Hit){e.marker=.21f;Sound("hit");}
                if(me.Score>myState.Score)Say(coOp?"Infectado abatido   +1":"Baja confirmada   +1");
                if(me.HP<myState.HP){invTimer=.52f;Sound("hit");}
                if(me.Kits!=myState.Kits){
                    Sound("reward");Say(me.Kits>myState.Kits?"Botiquín guardado   ·   "+me.Kits+" / 2":"Compañero reanimado");
                }else if(me.Bag!=myState.Bag||me.Reserve>myState.Reserve&&me.Gun==myState.Gun){
                    Sound("reward");Say(me.Bag!=myState.Bag?WeaponView.Name(me.Gun)+" equipada":"Munición recogida");
                }
            }
            if(me.HP<=0){avatar.root.gameObject.SetActive(false);e.weapon.root.gameObject.SetActive(false);}
            e.hp=me.HP;e.gun=me.Gun;e.hits=me.Score;e.bag=me.Bag;
            e.ammo=me.Ammo;e.reserve=me.Reserve;e.reload=me.Reload;
            if(myState!=null)ConfirmContacts(p,me);
            if(roomHost!=0&&roomHost!=p.Host&&p.Host==me.Id)Say("Ahora eres el anfitrión de la sala");
            roomHost=p.Host;
            TrackMatch(p);myState=me;
            if(coOp)IngestHorde(p);
            gone.Clear();
            foreach(var key in opponents.Keys)gone.Add(key);
            foreach(var actor in p.Players){
                if(actor.Id==me.Id)continue;
                gone.Remove(actor.Id);
                if(!opponents.TryGetValue(actor.Id,out var o)){
                    var root=Group(run,"Rival "+actor.Id,actor.Position);
                    o=new Opponent{pivot=root,gun=new WeaponView(root)};
                    opponents.Add(actor.Id,o);
                }
                if(o.state==null||actor.Actor!=o.state.Actor){
                    if(o.figure!=null)Retire(o.figure);
                    o.figure=new Figure(o.pivot,actor.Actor);
                }
                if(actor.Vehicle && o.vehicle==null)
                    o.vehicle=VehicleController.Create(run,actor.Position,Quaternion.Euler(0,actor.Yaw,0),actor.Actor,actor.Id+100);
                if(!actor.Vehicle && o.vehicle!=null){Destroy(o.vehicle.gameObject);o.vehicle=null;}
                if(o.state==null||actor.Life!=o.state.Life)o.pivot.SetPositionAndRotation(actor.Position,Quaternion.Euler(0,actor.Yaw,0));
                if(o.state!=null&&actor.Shots>o.state.Shots){
                    o.recoil=1;
                    RemoteShot(actor);
                }
                o.state=actor;
            }
            foreach(int id in gone){if(opponents[id].vehicle!=null)Destroy(opponents[id].vehicle.gameObject);Destroy(opponents[id].pivot.gameObject);opponents.Remove(id);}
        }
        void PoseOpponent(Opponent o,float dt)
        {
            var a=o.state;
            var t=o.pivot;
            if(a.Vehicle){
                if(o.vehicle==null)o.vehicle=VehicleController.Create(run,a.Position,Quaternion.Euler(0,a.Yaw,0),a.Actor,a.Id+100);
                o.vehicle.RemotePose(a.Position,a.Yaw);
                if(o.figure!=null)o.figure.root.gameObject.SetActive(false);
                t.gameObject.SetActive(false);
                return;
            }
            if(o.vehicle!=null){Destroy(o.vehicle.gameObject);o.vehicle=null;}
            bool show=a.HP>0&&(a.Position-player.position).sqrMagnitude<185*185;
            if(t.gameObject.activeSelf!=show)t.gameObject.SetActive(show);
            if(!show){t.position=a.Position;return;}
            Vector3 last=t.position;
            float amount=1-Exp(-14*dt);
            t.SetPositionAndRotation(Vector3.Lerp(last,a.Position,amount),Quaternion.Slerp(t.rotation,Quaternion.Euler(0,a.Yaw,0),amount));
            Vector3 velocity=(t.position-last)/Max(.001f,dt);velocity.y=0;
            Vector3 grip=t.TransformPoint(-.04f,1.35f-Sin(a.Pitch*Deg2Rad)*.36f,.577f-o.recoil*.09f);
            o.figure.loadPoint=grip;
            o.figure.Animate(dt,Min(Stride.RunSpeed,velocity.magnitude),true,false,t.InverseTransformDirection(velocity),false,a.Pitch);
            o.gun.Select(a.Gun);
            o.gun.Pose(grip+t.rotation*new Vector3(.169f,.016f,-.087f),t.rotation*Quaternion.Euler(a.Pitch,0,0),o.recoil,a.Reload,flash&&o.recoil>.59f,false,false);
            o.recoil=Max(0,o.recoil-7*dt);
        }
        void SendPosition()
        {
            var pos=player.position;
            socket.Send(JsonUtility.ToJson(new RoomCommand{Op="move",Actor=role,Life=myState.Life,X=pos.x,Y=pos.y,Z=pos.z,Yaw=yaw%360,Pitch=pitch,Vehicle=IsDriving}));
            nextSend=Time.realtimeSinceStartup+.055f;
        }
        void SendOrder(string action,int gun=0,int site=0,Vector3 direction=default)
        {
            socket.Send(JsonUtility.ToJson(new RoomCommand{Op=action,Life=myState.Life,Gun=gun,Site=site,DX=direction.x,DY=direction.y,DZ=direction.z}));
        }
        void FireAcrossRoom(Ray ray)
        {
            float range=Ranges[encounter.gun]+4;
            if(Physics.Raycast(ray,out var hit,range,257,QueryTriggerInteraction.Ignore))range=hit.distance;
            if(coOp)range=HordeRange(ray,range);
            else foreach(var o in opponents.Values){
                if(o.state.HP<=0)continue;
                var diff=o.pivot.position-ray.origin;
                float t=Vector3.Dot(diff+Vector3.up,ray.direction);
                if(t<=0||t>=range)continue;
                var closest=ray.direction*t-diff;
                closest.y-=Clamp(closest.y,.21f,1.62f);
                if(closest.sqrMagnitude<.34f*.34f)range=t;
            }
            SurfaceShot(ray,range,hit);
            var direction=(ray.GetPoint(range)-player.position-Vector3.up*1.48f).normalized;
            SendPosition();SendOrder("fire",encounter.gun,direction:direction);
        }
        void RoomHUD(Encounter e)
        {
            Box(55,94,224,3,Slate);
            Box(55,94,2.24f*myState.Energy,3,exhausted?Ember:Copper);
            if(coOp)HordeHud();
            else Text(914,37,324,35,(opponents.Count+1)+" / "+RoomCapacity+"     ·     "+myState.Deaths+" CAÍDAS",16,Ivory,true,TextAnchor.MiddleRight);
            if(!endOfWaves){
                var rect=InviteArea;
                ShareControl(rect.x,rect.y,rect.width,rect.height,!chatOpen&&Cursor.lockState!=CursorLockMode.Locked);
                ChatHUD();
            }
            if(Event.current.type==EventType.Repaint&&(endOfWaves||chatOpen||!Held(Key.Tab)))ScoreHUD();
            if(!endOfWaves&&myState.Shield>0)Center(414,88,452,27,"Protección   "+CeilToInt(myState.Shield)+" s",17,Mint);
            if(e.hp<=0){
                if(coOp)return;
                Box(412,304,456,110,Alpha(Ink,.89f));
                Center(420,312,440,48,"Has caído",29,Ivory);
                Center(420,363,440,35,"Reaparición en "+Max(1,CeilToInt(myState.Dead))+" s",18,Mint);
                return;
            }
            if(Event.current.type==EventType.Repaint&&(chatOpen||!Held(Key.Tab))&&!endOfWaves)NamesHUD();
        }
    }
}
