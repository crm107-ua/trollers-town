using UnityEngine;
using static TT.Studio;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        // La recogida y el gasto del botiquín tienen una presentación breve,
        // pero nunca bloquean el CharacterController. El servidor valida la
        // distancia en el instante de la orden y el cliente mantiene la
        // animación mientras el jugador puede seguir corriendo.
        const float MedkitPickupDuration = .52f;
        const float MedkitUseDuration = .86f;
        float medkitPickupTime, medkitUseTime;
        int medkitPickupSite = -1, medkitTargetId = -1;

        void ResetMedkitAnimation()
        {
            medkitPickupTime = medkitUseTime = 0;
            medkitPickupSite = medkitTargetId = -1;
        }

        void TickMedkitAnimation(float dt)
        {
            if (medkitPickupTime > 0)
            {
                medkitPickupTime = Mathf.Max(0, medkitPickupTime - dt);
                if (medkitPickupTime <= 0) medkitPickupSite = -1;
            }
            if (medkitUseTime > 0)
            {
                medkitUseTime = Mathf.Max(0, medkitUseTime - dt);
                if (medkitUseTime <= 0)
                {
                    medkitTargetId = -1;
                    Sound("reward");
                }
            }
        }

        bool MedkitBusy => medkitPickupTime > 0 || medkitUseTime > 0;

        void DrawMedkitAnimation()
        {
            if (!MedkitBusy) return;
            bool usingKit = medkitUseTime > 0;
            float total = usingKit ? MedkitUseDuration : MedkitPickupDuration;
            float left = usingKit ? medkitUseTime : medkitPickupTime;
            float progress = 1 - Mathf.Clamp01(left / total);
            float x = 968, y = 492;
            Box(x, y, 278, 42, Alpha(Ink, .91f));
            Box(x, y, 4, 42, usingKit ? Orange : Mint);
            Text(x + 16, y + 4, 190, 18, usingKit ? "REANIMANDO" : "BOTIQUÍN", 13, Ivory, true);
            Text(x + 16, y + 21, 190, 16, usingKit ? "Puedes seguir moviéndote" : "Recogiendo…", 11, Mist, false);
            Box(x + 213, y + 16, 49, 5, Alpha(Slate, .95f));
            Box(x + 213, y + 16, 49 * progress, 5, usingKit ? Orange : Mint);
            // Pulso de asistencia visible incluso en primera persona.
            float pulse = .65f + .35f * Mathf.Sin(Time.unscaledTime * 9);
            Box(x + 249, y + 7, 11, 11, Alpha(usingKit ? Orange : Mint, pulse));
            Box(x + 253, y + 3, 3, 19, Alpha(usingKit ? Orange : Mint, pulse));
            Box(x + 245, y + 11, 19, 3, Alpha(usingKit ? Orange : Mint, pulse));
        }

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
            if (medkitUseTime > 0) return;
            var o=ClosestAlly();
            if(o==null){Say("Acércate a un aliado caído");return;}
            if(myState.Kits<1){Say("Busca una cruz en el radar y recoge un botiquín con E");return;}
            SendPosition();
            socket.Send(JsonUtility.ToJson(new RoomCommand{Op="revive",Life=myState.Life,Target=o.state.Id}));
            medkitTargetId=o.state.Id;
            medkitUseTime=MedkitUseDuration;
            Sound("zip");
            Say("Reanimando · puedes seguir moviéndote");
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
            DrawMedkitAnimation();
        }
    }
}
