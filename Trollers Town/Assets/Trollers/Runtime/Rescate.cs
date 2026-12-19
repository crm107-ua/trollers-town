using UnityEngine;
using static TT.Studio;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        Transform MedicalCase(Drop d)
        {
            var t=Group(run,"Botiquín",locations.spots[d.Site]);
            t.localRotation=Quaternion.Euler(0,d.Site*137%360,0);
            Shape(t,"143438",0,.125f,0,.49f,.23f,.31f);
            Shape(t,"138D87",0,.229f,0,.51f,.075f,.33f);
            Shape(t,"091C21",0,.195f,0,.515f,.018f,.337f);
            for(int i=-1;i<=1;i+=2){
                Shape(t,"252D31",i*.176f,.145f,0,.042f,.281f,.342f);
                Shape(t,"A8C6C1",i*.176f,.18f,-.176f,.049f,.059f,.012f);
                Shape(t,"FFFFFF",0,.113f,i*.158f,.143f,.041f,.009f,0,true);
                Shape(t,"FFFFFF",0,.113f,i*.158f,.041f,.143f,.009f,0,true);
            }
            Shape(t,"FFFFFF",0,.269f,0,.177f,.008f,.056f,0,true);
            Shape(t,"FFFFFF",0,.269f,0,.056f,.008f,.177f,0,true);
            var icon=Group(t,"Asistencia");
            Shape(icon,"64FFDD",0,0,0,.24f,.071f,.054f,0,true);
            Shape(icon,"64FFDD",0,0,0,.071f,.24f,.054f,0,true);
            return t;
        }

        // Stable tie-break when two downed allies are equally close.
        Opponent ClosestAlly()
        {
            float best=3.2f*3.2f;
            Opponent target=null;
            foreach(var o in opponents.Values){
                if(o.state.HP>0)continue;
                var point=o.state.Position;
                float sq=(player.position-point).sqrMagnitude;
                if(sq>best||sq==best&&target!=null&&o.state.Id>target.state.Id)continue;
                if(Physics.Linecast(player.position+Vector3.up,point+Vector3.up,257))continue;
                best=sq;target=o;
            }
            return target;
        }
        void Rescue()
        {
            var o=ClosestAlly();
            if(o==null){Say("Acércate a un aliado caído");return;}
            if(myState.Kits<1){Say("Busca una cruz en el radar y recoge un botiquín con E");return;}
            SendPosition();
            socket.Send(JsonUtility.ToJson(new RoomCommand{Op="revive",Life=myState.Life,Target=o.state.Id}));
        }
        void RescueHUD()
        {
            Box(968,546,278,39,Alpha(Ink,.87f));
            Box(988,558,5,15,Mint);Box(983,563,15,5,Mint);
            Text(1011,550,162,30,"BOTIQUINES",15,Ivory);
            Text(1160,550,69,30,myState.Kits+" / 2",17,myState.Kits>0?Mint:Mist,true,TextAnchor.MiddleRight);
            if(myState.HP<=0)return;
            var target=ClosestAlly();
            if(target!=null){
                Box(412,524,456,46,Alpha(Ink,.92f));
                Center(412,524,456,46,myState.Kits>0?"F    Revivir a "+PlayerName(target.state):"Necesitas un botiquín para revivir",18,myState.Kits>0?Mint:Orange);
            }
            foreach(var o in opponents.Values){
                if(o.state.HP>0||o==target)continue;
                var screen=cam.WorldToViewportPoint(o.state.Position+Vector3.up*1.14f);
                if(screen.z<.1f||screen.z>90||screen.x<0||screen.x>1||screen.y<0||screen.y>1)continue;
                float x=(screen.x-.5f)*Max(1280,720*cam.aspect)+640;
                float y=(.5f-screen.y)*Max(720,1280/cam.aspect)+360;
                int distance=CeilToInt(Vector3.Distance(player.position,o.state.Position));
                Box(x-112,y-26,224,29,Alpha(Ink,.89f));
                Center(x-111,y-26,222,29,PlayerName(o.state)+"   ·   "+distance+" m",14,Ivory);
                Box(x-3,y+8,6,20,Orange);Box(x-10,y+15,20,6,Orange);
            }
        }
    }
}
