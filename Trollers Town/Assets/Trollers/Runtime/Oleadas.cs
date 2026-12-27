using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
#pragma warning disable 0649
        [Serializable] sealed class ZombieState
        {
            public int Id,HP,MaxHP,Style,Attack;
            public float X,Y,Z,Yaw,Speed,Stun,Spawn;
            public int Entry;
            public Vector3 Pos=>new Vector3(X,Y,Z);
        }
#pragma warning restore 0649
        sealed class InfectedView
        {
            public Infectado body;
            public ZombieState last;
            public float swing,fall,nextCry,flinch,spawn;
            public int entry;
            public bool falling,seen;
        }
        readonly Dictionary<int,InfectedView> swarm=new Dictionary<int,InfectedView>();
        readonly List<int> vanished=new List<int>();
        int round,remaining,zombieScore;
        bool endOfWaves;
        float intermission,shoutTime,heartbeat;
        void ResetHorde()
        {
            swarm.Clear();round=remaining=zombieScore=0;
            intermission=heartbeat=shoutTime=0;endOfWaves=false;
            audioKit?.SilenceHorde();
        }
        void IngestHorde(RoomPacket p)
        {
            if(p.Over&&!endOfWaves){
                if(mode==ScreenMode.Roster)CloseRoster(false);
                if(!live)Resume();
                Sound("laststand");endOfWaves=true;PublishInvite("");
                encounter.weapon.root.gameObject.SetActive(false);
                avatar.root.gameObject.SetActive(false);
                Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
                toastTime=0;
            }
            if(!p.Over){
                if(p.Wave!=round||intermission>0&&p.Break<=0){
                    Sound(p.Break>0?"bell":"horde");shoutTime=2.15f;
                    if(p.Wave>1&&p.Break>0)Say("Zona despejada · Reagrupaos");
                    if(p.Wave>1&&p.Break<=0)Say("Nuevos suministros · Busca las cajas");
                }
            }
            round=p.Wave;remaining=p.Remaining;intermission=p.Break;
            zombieScore=0;
            foreach(var a in p.Players)zombieScore+=a.Score;
            foreach(var z in swarm.Values)z.seen=false;
            if(p.Zombies!=null)foreach(var a in p.Zombies){
                if(!swarm.TryGetValue(a.Id,out var z)){
                    var b=new Infectado(run,a.Style);
                    b.root.SetPositionAndRotation(a.Pos,Quaternion.Euler(0,a.Yaw,0));
                    z=new InfectedView{body=b,entry=Clamp(a.Entry,0,2),spawn=Clamp01(a.Spawn),nextCry=Time.unscaledTime+Repeat(.513f*a.Id,2.7f)};
                    swarm.Add(a.Id,z);
                }
                if(z.last!=null&&a.Attack>z.last.Attack){
                    z.swing=1;
                    audioKit.Growl(a.Pos,4+a.Id%3,.9f);
                }
                if(z.last!=null&&a.HP<z.last.HP)z.flinch=1;
                z.last=a;z.seen=true;
            }
            foreach(var z in swarm.Values)if(!z.falling&&!z.seen){
                z.falling=true;z.swing=0;
                audioKit.Growl(z.body.root.position,7,.71f);
            }
        }
        void AnimateHorde(float dt)
        {
            shoutTime-=dt;heartbeat-=dt;
            vanished.Clear();
            if(myState.HP>0&&myState.HP<=35&&heartbeat<0){
                Sound("heart");heartbeat=.68f+myState.HP*.01f;
            }
            foreach(var pair in swarm){
                var z=pair.Value;
                var a=z.last;
                var t=z.body.root;
                float sq=(a.Pos-player.position).sqrMagnitude;
                float amount=1-Exp(-17*dt);
                t.rotation=Quaternion.Slerp(t.rotation,Quaternion.Euler(0,a.Yaw,0),amount);
                z.spawn=Max(z.spawn,SmoothStep(0,1,Clamp01(a.Spawn)));
                var entryOffset=Vector3.zero;
                if(z.spawn<.999f){
                    // La entrada se presenta como suelo, puerta o ventana,
                    // manteniendo el ancla de calle sin atravesar colisiones.
                    float reveal=SmoothStep(0,1,z.spawn);
                    entryOffset=z.entry==1
                        ? t.right*Lerp(1.15f,0,reveal)
                        : z.entry==2
                            ? Vector3.up*Lerp(-1.35f,0,reveal)
                            : Vector3.up*Lerp(-.82f,0,reveal);
                    t.localScale=Vector3.one*Lerp(.54f,1,reveal);
                }else if(!z.falling)t.localScale=Vector3.one;
                t.position=Vector3.Lerp(t.position,a.Pos+entryOffset,amount);
                if(z.falling){
                    z.fall+=dt*1.41f;
                    float vanish=SmoothStep(.25f,1,Clamp01(z.fall/3.1f));
                    t.localScale=Vector3.one*Lerp(1,.05f,vanish);
                    if(z.fall>3.1f){
                        vanished.Add(pair.Key);Destroy(t.gameObject);continue;
                    }
                }
                bool show=sq<155*155;
                if(t.gameObject.activeSelf!=show)t.gameObject.SetActive(show);
                if(!show)continue;
                if(!endOfWaves&&!z.falling&&Time.unscaledTime>=z.nextCry&&sq<25*25){
                    audioKit.Growl(t.position,a.Id%4,.61f);
                    z.nextCry=Time.unscaledTime+4.1f+Repeat(a.Id*1.71f,5.4f);
                }
                z.swing=Max(0,z.swing-2.1f*dt);z.flinch=Max(0,z.flinch-4*dt);
                z.body.Animate(dt,z.falling||endOfWaves?0:a.Speed,Sin(PI*z.swing),Max(Clamp01(a.Stun*5),z.flinch),SmoothStep(0,1,Clamp01(z.fall)));
            }
            foreach(int id in vanished)swarm.Remove(id);
        }
        float HordeRange(Ray ray,float range)
        {
            foreach(var z in swarm.Values)if(!z.falling&&z.last!=null&&z.last.Spawn>.999f){
                var delta=z.body.root.position-ray.origin;
                float t=Vector3.Dot(delta+Vector3.up,ray.direction);
                if(t<=0||t>=range)continue;
                var closest=ray.direction*t-delta;
                closest.y-=Clamp(closest.y,.22f,1.66f);
                if(closest.sqrMagnitude<.36f*.36f)range=t;
            }
            return range;
        }
        // Every fifth cut crosses the four vertical strokes. Keep the latest
        // four groups visible in long sessions and print the absolute round.
        void Tally(float x,float y)
        {
            var c=new Color(.97f,.235f,.159f);
            int start=Max(0,(round-1)/5-3)*5;
            for(int i=start;i<round;i++){
                float group=x+((i-start)/5)*46;
                int n=i%5;
                float m=group+8*n;
                var a=n==4?new Vector2(group-5,y+26):new Vector2(m+2,y+(n%3)*1.5f);
                var b=n==4?new Vector2(group+34,y+3):new Vector2(m-1,y+29-n%2*4);
                Line(a+Vector2.down,b+Vector2.down,Alpha(Ink,.70f),4.6f);
                Line(a,b,c,3.8f);Line(a+Vector2.right*1.5f,b+Vector2.right*.6f,Ember,1);
            }
        }
        void HordeHud()
        {
            Box(24,636,220,65,Alpha(Ink,.86f));
            Text(37,639,182,21,"RONDA   "+round.ToString("00")+"    /    "+Level(roomDifficulty).ToUpperInvariant(),12,Ivory);
            Tally(44,664);
            Box(1000,34,242,73,Alpha(Ink,.81f));
            Text(1008,42,221,24,"EQUIPO  "+(opponents.Count+1)+"/"+RoomCapacity+"   ·   "+zombieScore+" BAJAS",14,Ivory,true,TextAnchor.MiddleRight);
            Text(1008,69,221,26,remaining+" INFECTADOS",16,Ember,true,TextAnchor.MiddleRight);
            if(endOfWaves){
                Box(0,0,1280,720,Alpha(Studio.Hex("090B0D"),.76f));
                Center(240,189,800,33,"L A   P A L L A     /     R O N D A   "+round,17,Ember);
                Center(180,237,920,97,"Ha caído el equipo",61,Ivory);
                Center(214,353,852,43,zombieScore+" bajas en equipo     ·     "+myState.Score+" tuyas",23,Peach);
                Center(300,473,680,38,"Intro o Esc    /    Volver a la portada",18,White);
                return;
            }
            RescueHUD();
            if(myState.HP<=0){
                Box(327,276,626,146,Alpha(Ink,.84f));
                Center(332,291,616,52,"Has caído",36,Ember);
                Center(332,346,616,30,"Un aliado puede reanimarte con un botiquín.",18,Ivory);
                Center(332,377,616,28,"Si el equipo sobrevive, volverás en la próxima ronda.",16,Mint);
            }
            if(intermission>0||shoutTime>0){
                Box(452,121,376,65,Alpha(Ink,.78f));
                Center(462,124,356,29,intermission>0?"PREPÁRATE    /    "+CeilToInt(intermission)+" s":"ENEMIGOS EN CAMINO",14,Ember);
                Center(462,151,356,30,"RONDA   "+round.ToString("00"),21,Ivory);
            }
            foreach(var z in swarm.Values){
                if(z.falling||z.last.HP==z.last.MaxHP)continue;
                var top=z.body.root.position+Vector3.up*1.96f;
                var screen=PosicionHUD(top);
                if(screen.z<.15f||screen.z>32||Physics.Linecast(cam.transform.position,top,257))continue;
                float x=(screen.x-.5f)*Max(1280,720*cam.aspect)+640;
                float y=(.5f-screen.y)*Max(720,1280/cam.aspect)+360;
                Box(x-21,y,42,3,Ink);Box(x-21,y,42f*z.last.HP/Max(1,z.last.MaxHP),3,Ember);
            }
        }
    }
}
