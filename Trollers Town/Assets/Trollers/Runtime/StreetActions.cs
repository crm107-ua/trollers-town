using UnityEngine;
using static TT.Studio;

namespace TT
{
    public sealed partial class Friday
    {
        StreetBin[] bins;
        StreetBin nearest;
        PhysicsMaterial canBounce;
        float charge;
        float Power=>Mathf.InverseLerp(.18f,1.25f,charge);
        readonly Transform[] spills=new Transform[5], shards=new Transform[5];
        int spillIndex, shardIndex;

        void BeginStreet()
        {
            Street=new StreetRecord();
            Relief.OutsideToilet+=Urinated;
            Vomited+=SickOutside;
            if(!canBounce)canBounce=new PhysicsMaterial("Lata"){bounciness=.5f,bounceCombine=PhysicsMaterialCombine.Maximum};
            bins=Object.FindObjectsByType<StreetBin>(FindObjectsSortMode.None);
            foreach(var bin in bins)bin.Show(true);
        }

        void EndStreet()
        {
            Relief.OutsideToilet-=Urinated;
            Vomited-=SickOutside;
            if(bins!=null)foreach(var bin in bins)if(bin)bin.Show(false);
            bins=null;nearest=null;Street=null;
            nextComplaint=groundCheck=charge=0;
            streetTab=false;streetPage=0;
            System.Array.Clear(spills,0,5);
            System.Array.Clear(shards,0,5);
        }

        void FindBin()
        {
            nearest=null;
            if(HeldSupply==null || !HeldSupply.Waste)return;
            float best=2.2f*2.2f;
            Vector3 eye=player.position+Vector3.up*1.35f;
            foreach(var bin in bins)
            {
                if(!bin || !bin.isActiveAndEnabled)continue;
                Vector3 target=bin.Target;
                float d=(eye-target).sqrMagnitude;
                if(d>best || !Focus(target,2.4f))continue;
                if(Physics.Linecast(eye,target,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    && hit.transform!=bin.transform)continue;
                best=d;nearest=bin;
            }
        }

        void CheckThrows()
        {
            foreach(var b in bottles)
            {
                if(b.item==null || b==inHand || b.parked || b.broken || !b.thrown || b.struck || b.landed)continue;
                CheckPerson(b,b.body.position);
            }
        }

        void CheckPerson(SupplyBody b,Vector3 p)
        {
            if(gente!=null && gente.Struck(b.previous,p))
            {
                b.struck=true;
                Report(Offence.HitPerson,p,12,b.actor);
            }
            b.previous=p;
        }

        void Litter(SupplyBody b,Vector3 p,float radius,bool broken=false)
        {
            Observe(p,radius,out int seen,out int heard);
            if(broken)Street.Record(n,Offence.BrokenGlass,p,radius,seen,heard,b.actor);
            else if(b.item.Waste)
            {
                var kind=b.item.Material switch {
                    Packaging.Can=>Offence.Can, Packaging.Glass=>Offence.Bottle, _=>Offence.Wrapper
                };
                b.item.litter=Street.Record(n,kind,p,radius,seen,heard,b.actor);
            }
        }

        void Impact(SupplyBody b,Collision collision)
        {
            if(Street==null || b.item==null || b==inHand || b.broken || b.parked || collision.contactCount==0)return;
            Vector3 p=collision.GetContact(0).point;
            if(!b.landed && b.thrown && !b.struck)CheckPerson(b,p);
            var material=b.item.Material;
            float speed=collision.relativeVelocity.magnitude;
            if(!b.landed && b.thrown && speed>11 && (material==Packaging.Glass || !b.item.Empty)
               && collision.collider.TryGetComponent<StreetBin>(out _))Report(Offence.Damage,p,16,b.actor);
            if(material==Packaging.Glass && speed>6)
            {
                b.broken=true;
                b.box.enabled=false;
                Sound("shatter");
                Litter(b,p,25,true);
                for(int i=-1;i<=1;i++)Mark(p+player.right*(.09f*i),true);
                return;
            }
            if(b.landed)return;
            b.landed=true;
            bool metal=material==Packaging.Can;
            Sound(metal?"tin":material==Packaging.Glass?"clink":"rustle");
            Litter(b,p,metal?10:material==Packaging.Glass?7:b.item.Waste?2:4);
        }

        void Spill(SupplyBody b,Vector3 p)
        {
            b.item.SetLeft(0);Street.Generated++;
            UpdateModel(b);
            b.box.enabled=false;
            Mark(p,false);
            b.box.enabled=true;
            Physics.IgnoreCollision(b.box,motor,true);
            Sound("splashCup");
            Litter(b,p,4);
        }

        void Mark(Vector3 pos,bool glass)
        {
            if(!Physics.Raycast(pos+Vector3.up*.25f,Vector3.down,out var hit,12,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return;
            var pool=glass?shards:spills;
            int k=glass?shardIndex++%5:spillIndex++%5;
            if(!pool[k])pool[k]=glass?Shape(run,"9ecbc3",0,0,0,.045f,.014f,.085f):
                Shape(run,"674432",0,0,0,.44f,.009f,.32f,2);
            pool[k].SetPositionAndRotation(hit.point+hit.normal*.007f,
                Quaternion.FromToRotation(Vector3.up,hit.normal)*Quaternion.Euler(0,k*67,0));
        }
    }
}
