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
        static readonly int[] ClipSize={24,5,12,6,30},Damage={21,72,32,82,28};
        static readonly float[] LoadSeconds={1.3f,1.82f,1.02f,2.1f,1.54f},Cadence={.117f,.72f,.265f,1.06f,.148f},Ranges={53,25,65,164,102};
        [Serializable] sealed class Locations { public int central; public Vector3[] spots; }
        [Serializable] sealed class Drop { public int Site,Kind; }
        Locations locations;
        RadarIbi radar;
        Drop nearby;
        readonly List<Drop> drops=new List<Drop>();
        readonly Dictionary<int,Transform> cases=new Dictionary<int,Transform>();
        readonly List<int> retired=new List<int>();
        readonly HashSet<int> visible=new HashSet<int>();
        float scan;
        void Arm(Encounter e)
        {
            if(locations==null)locations=JsonUtility.FromJson<Locations>(Resources.Load<TextAsset>("Armeros").text);
            e.weapon=new WeaponView(run);
        }
        void ClearField()
        {
            drops.Clear();cases.Clear();nearby=null;scan=0;
            weaponWheelOpen=false;weaponWheelSlot=-1;weaponWheelLife=0;
            ResetMedkitAnimation();
            opponents.Clear();remoteMarkers.Clear();myState=null;roomNumber=0;coOp=exhausted=false;ResetHorde();
        }
        void Scatter()
        {
            var random=new System.Random();
            var used=new HashSet<int>();
            while(used.Count<14){
                int site=random.Next(8,locations.central);
                if(used.Add(site))drops.Add(new Drop{Site=site,Kind=used.Count>8?5:(used.Count-1)%5});
            }
            var cells=new HashSet<Vector2Int>();
            int count=locations.spots.Length-locations.central;
            int[] order=new int[count];
            for(int i=0;i<count;i++){
                int k=random.Next(i+1);order[i]=order[k];order[k]=locations.central+i;
            }
            foreach(int i in order){
                var p=locations.spots[i];
                if(Termino.Margin(p)<2)continue;
                if(cells.Add(new Vector2Int(FloorToInt(p.x/181),FloorToInt(p.z/181))))
                    drops.Add(new Drop{Site=i,Kind=random.Next(10)<4?5:random.Next(5)});
            }
        }
        static void Equip(Encounter e,int slot)
        {
            e.gun=slot;e.ammo=e.clips[slot];e.reserve=e.stores[slot];e.reload=0;
        }
        static void Give(Encounter e,int slot)
        {
            if(slot<5){
                if((e.bag&(1<<slot))==0)e.clips[slot]=ClipSize[slot];
                e.bag|=1<<slot;
            }
            for(int j=0;j<5;j++)if((slot==5||slot==j)&&(e.bag&(1<<j))!=0)
                e.stores[j]=Min(5*ClipSize[j],e.stores[j]+ClipSize[j]);
            Equip(e,slot==5?e.gun:slot);
        }
        Transform MakeCase(Drop d)
        {
            if(d.Kind==6)return MedicalCase(d);
            bool ammo=d.Kind==5;
            float w=ammo?.49f:.98f;
            var t=Group(run,ammo?"Munición":WeaponView.Name(d.Kind),locations.spots[d.Site]);
            t.localRotation=Quaternion.Euler(0,d.Site*137%360,0);
            Shape(t,"21292C",0,.117f,0,w,.214f,.36f);
            Shape(t,ammo?"685839":"3A4948",0,.23f,0,w+.01f,.062f,.371f);
            string hue=ammo?"FFB352":"56E0CD";
            foreach(int sign in new[]{-1,1}){
                Shape(t,"10181A",sign*w*.375f,.141f,0,.041f,.252f,.38f);
                Shape(t,hue,0,.152f,sign*.182f,w*.54f,.024f,.012f,0,true);
            }
            var item=ammo?Group(t,"Cartuchos"):WeaponView.Pickup(t,d.Kind);
            if(ammo){
                for(int j=-1;j<2;j++)Shape(item,"B78C4F",j*.057f,0,0,.042f,.127f,.042f,2);
            }
            return t;
        }
        void Requisition(Encounter e)
        {
            if(coOp&&Down(Key.F))Rescue();
            scan-=Time.deltaTime;
            if(scan<=0){
                scan=.1f;nearby=null;float best=2.46f*2.46f;visible.Clear();
                foreach(var d in drops){
                    Vector3 p=locations.spots[d.Site];
                    float dist=(player.position-p).sqrMagnitude;
                    if(dist>42*42)continue;
                    int key=d.Site*7+d.Kind;
                    visible.Add(key);
                    if(!cases.ContainsKey(key))cases.Add(key,MakeCase(d));
                    if(dist<best&&!Physics.Linecast(player.position+Vector3.up,p+Vector3.up*.55f,257)){
                        best=dist;nearby=d;
                    }
                }
                retired.Clear();
                foreach(var pair in cases)if(!visible.Contains(pair.Key))retired.Add(pair.Key);
                foreach(int key in retired){Destroy(cases[key].gameObject);cases.Remove(key);}
            }
            foreach(var pair in cases){
                var t=pair.Value;
                var item=t.GetChild(t.childCount-1);
                item.localPosition=new Vector3(0,.481f+.041f*Sin(Time.time*2.5f+pair.Key),0);
                item.localRotation=Quaternion.Euler(0,80+Time.time*26,0);
            }
            if(nearby==null||!Down(Key.E))return;
            if(e.online){
                if(nearby.Kind==6&&myState.Kits>=2){Say("Ya tienes dos botiquines");return;}
                SendPosition();
                if(nearby.Kind==6){
                    // La orden se envía al estar junto al objeto. La barra y
                    // el pulso continúan mientras el jugador se mueve.
                    medkitPickupSite=nearby.Site;
                    medkitPickupTime=MedkitPickupDuration;
                    Sound("zip");Say("Recogiendo botiquín · puedes moverte");
                }
                SendOrder("take",site:nearby.Site);
            }else{
                Give(e,nearby.Kind);drops.Remove(nearby);
                Sound("reward");Say(nearby.Kind==5?"Munición recogida":WeaponView.Name(nearby.Kind)+" equipada");
            }
            scan=0;nearby=null;
        }
        void RefreshRadar(float dt)
        {
            radar.ClearMarkers();
            if(encounter==null){
                if(!walk||walkStep<Tour.Length)radar.Mark(Target,3);
            }else{
                foreach(var item in drops)radar.Mark(locations.spots[item.Site],item.Kind==6?5:item.Kind==5?1:0);
                if(encounter.online){
                    foreach(var o in opponents.Values){
                        if(o.state.HP>0){
                            if(coOp||VisibleInRoom(o))radar.Mark(o.pivot.position,coOp?4:2);
                        }
                        else if(coOp)radar.Mark(o.state.Position,6);
                    }
                    // Competitive peers outside the detailed interest radius
                    // are represented by a cheap radar marker only. No Unity
                    // hierarchy or animation state is created for them.
                    if(!coOp)foreach(var marker in remoteMarkers.Values)
                        radar.Mark(marker.Position,marker.HP>0?2:6);
                    if(coOp)foreach(var z in swarm.Values)if(!z.falling&&z.last!=null&&z.last.Spawn>.999f)radar.Mark(z.body.root.position,2);
                }else foreach(var a in encounter.group)if(a.hp>0)radar.Mark(a.model.root.position,2);
            }
            radar.Tick(dt);
        }
        void Loadout(Encounter e)
        {
            const float x=968,y=590;
            Box(x,y,278,98,Alpha(Ink,.87f));
            Box(x,y,2,98,Mint);
            Text(x+17,y+9,141,32,WeaponView.Name(e.gun).ToUpperInvariant(),17,Ivory);
            Text(x+145,y+4,112,38,e.ammo.ToString("00")+"  /  "+e.reserve,23,e.ammo>0?White:Orange,true,TextAnchor.MiddleRight);
            Box(x+18,y+47,241,2,Slate);
            Box(x+18,y+47,241*(e.reload>0?1-e.reload:(float)e.ammo/ClipSize[e.gun]),2,e.reload>0?Orange:Mint);
            for(int j=0;j<5;j++){
                bool held=(e.bag&(1<<j))!=0;
                float px=x+17+33*j;
                if(j==e.gun)Box(px,y+60,27,24,Mint);
                Center(px,y+60,27,24,(j+1).ToString(),15,j==e.gun?Ink:held?Ivory:Alpha(Mist,.43f));
            }
            Text(x+181,y+60,79,24,e.reload>0?"CARGA":"R   /   G",13,Mist,true,TextAnchor.MiddleRight);
            if(nearby!=null&&!e.Done&&e.hp>0){
                Box(491,602,298,45,Alpha(Ink,.92f));
                string label=nearby.Kind==6?(myState.Kits>=2?"Botiquines completos":"E    Guardar botiquín"):
                    "E    Recoger "+(nearby.Kind==5?"munición":WeaponView.Name(nearby.Kind));
                Center(491,602,298,45,label,18,nearby.Kind==5?Orange:Mint);
            }
        }
    }
}
