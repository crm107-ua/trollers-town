using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;

namespace TT
{
    public sealed partial class Friday
    {
        public event System.Action<Vector3> Vomited;
        float effectClock, retchHold, nextNoise;
        bool posing;
        bool wasDown, wasSick, wasOut, touchRetch;
        Vector3 delayedAxis;
        Transform[] spray, stains;
        readonly float[] fadeAt = new float[3];
        int stainIndex;

        void ResetSymptoms()
        {
            effectClock=retchHold=nextNoise=0;
            posing=wasDown=wasSick=wasOut=touchRetch=false;
            delayedAxis=default; spray=stains=null;stainIndex=0;
        }

        void UpdateSymptoms(float dt)
        {
            effectClock+=dt;
            if(!phone && n.CanVomit && (Held(Key.X)||touchRetch))
            {
                retchHold+=dt;
                if(retchHold>=1.1f){n.Vomit();retchHold=0;}
            }
            else retchHold=0;
            bool outCold=n.Blackout>0, down=n.Fallen>0||outCold, sick=n.Vomiting>0;
            if((down&&!wasDown)||(sick&&!wasSick)||(outCold&&!wasOut))
            {
                if(phone){phone=false;LockCursor();skipLook=true;}
                EndPortion();StopRelief();busy=false;service=prompt="";serviceTime=0;
                if(down)
                {
                    Street?.Emit(player.position,12);
                    if(inHand!=null)DropHeld();
                    if(cargo.Loaded)cargo.Drop();
                }
                if(sick)
                {
                    StowSupply();Sound("retch");
                    Vomited?.Invoke(player.position);
                    StartSpray();
                }
                else Sound("groan");
            }
            if(sick && spray!=null)
            {
                for(int i=0;i<spray.Length;i++)
                {
                    float t=Mathf.Repeat((2.2f-n.Vomiting)*2.1f+i*.119f,1);
                    spray[i].position=player.TransformPoint(-.18f-.26f*t+Mathf.Sin(i*19)*.10f*t,1.32f-1.29f*t*t,.53f+t*.75f);
                }
            }
            if(!sick && wasSick && spray!=null)
                foreach(var drop in spray)drop.gameObject.SetActive(false);
            if(stains!=null)for(int i=0;i<3;i++)
                if(stains[i].gameObject.activeSelf && effectClock>=fadeAt[i])stains[i].gameObject.SetActive(false);
            if(!n.Incapacitated && !phone && effectClock>=nextNoise && (n.Nausea>=45 || n.Hangover>=30))
            {
                Sound(n.Nausea>=45?"retch":flash && n.Hangover>=50?"ring":"groan");
                nextNoise=effectClock+23;
            }
            wasOut=outCold;wasDown=down;wasSick=sick;
        }

        void StartSpray()
        {
            if(spray==null)
            {
                spray=new Transform[9];stains=new Transform[3];
                for(int i=0;i<spray.Length;i++)
                    spray[i]=Shape(run,i%2==0?"B7A455":"84733F",0,0,0,.046f,.084f,.047f);
                for(int i=0;i<3;i++)
                {
                    stains[i]=Shape(run,"817439",0,0,0,.44f,.008f,.38f);
                    stains[i].gameObject.SetActive(false);
                }
            }
            foreach(var drop in spray)drop.gameObject.SetActive(true);
            var p=player.position+player.forward*1.14f-player.right*.41f+Vector3.up;
            if(Physics.Raycast(p,Vector3.down,out var hit,2.1f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.normal.y>.65f)
            {
                var stain=stains[stainIndex];stain.gameObject.SetActive(true);
                stain.SetPositionAndRotation(hit.point+.012f*hit.normal,Quaternion.FromToRotation(Vector3.up,hit.normal)*player.rotation);
                fadeAt[stainIndex]=effectClock+45;stainIndex=(stainIndex+1)%3;
            }
        }

        void ImpairedMovement(ref Vector3 axes,ref float speed,float dt)
        {
            if(n.Incapacitated || phone)
            {
                axes=delayedAxis=Vector3.zero;stride=default;running=false;return;
            }
            if(n.Hangover>=70)speed*=.81f;
            float amount=n.Impairment;
            if(amount<=0){delayedAxis=axes;return;}
            if(n.Alcohol>=45)
            {
                delayedAxis=Vector3.Lerp(delayedAxis,axes,1-Mathf.Exp(-dt*8/amount));
                axes=delayedAxis;
            }else delayedAxis=axes;
            axes=Quaternion.Euler(0,amount*29*Mathf.Sin(2.37f*effectClock),0)*axes;
            speed*=1-amount*((cargo.Loaded?.22f:.11f)+(running?.24f:0));
        }

        float Collapse => n.Blackout>0?1:Mathf.Clamp01(Mathf.Min(n.Fallen,1.65f-n.Fallen)*3.3f);
        void SymptomPose()
        {
            if(!posing && !n.Incapacitated && n.Impairment<=0)return;
            posing=n.Incapacitated || n.Impairment>0;
            float bow=Mathf.Clamp01(Mathf.Min(n.Vomiting,2.2f-n.Vomiting)*3);
            avatar.body.localRotation*=Quaternion.Euler(38*bow,0,13*bow);
            avatar.root.localRotation=Quaternion.Euler(0,0,79*Collapse+6*n.Impairment*Mathf.Sin(effectClock*2));
        }
        void SymptomCamera(ref Quaternion rot,ref Vector3 eye)
        {
            if(!sway || phone)return;
            float amount=Mathf.InverseLerp(24,92,n.Alcohol);
            if(amount==0 && !n.Incapacitated)return;
            rot*=Quaternion.Euler(amount*1.9f*Mathf.Sin(2*effectClock)+12*Mathf.Min(1,n.Vomiting),
                amount*2.5f*Mathf.Sin(effectClock*1.35f),Mathf.InverseLerp(39,92,n.Alcohol)*5*Mathf.Cos(effectClock*1.7f)+Collapse*17);
            cam.fieldOfView+=Mathf.InverseLerp(50,90,n.Alcohol)*3*Mathf.Sin(effectClock);
            if(!third)eye.y-=Collapse*.98f;
        }
    }
}
