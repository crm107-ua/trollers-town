using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Pedestrians
    {
        readonly Resident[] closest=new Resident[6];
        readonly float[] distances=new float[6];

        // Ningún collider nuevo en la red peatonal. Barrido corto solo durante un vuelo.
        internal bool Struck(Vector3 a,Vector3 b)
        {
            Vector3 segment=b-a;
            float length=segment.sqrMagnitude;
            if(length<.000001f)return false;
            foreach(var r in people)
            {
                if(!r.active)continue;
                float u=Clamp01(Vector3.Dot(r.position+Vector3.up*.92f-a,segment)/length);
                Vector3 p=a+segment*u;
                if(p.y<r.position.y || p.y>r.position.y+1.85f || DistanceSquared(r.position,p)>.135f)continue;
                if(Physics.Linecast(p,r.position+Vector3.up*.94f,Obstacles,Query))continue;
                r.threat=Flat(a);r.alarm=1.6f;r.thinkTime=0;
                return true;
            }
            return false;
        }

        internal void Observe(Vector3 at,float noise,bool bright,out int seen,out int heard)
        {
            seen=heard=0;
            int count=0;
            float sight=bright?16:9;
            float radius=Max(sight,noise);
            foreach(var r in people){
                if(!r.active)continue;
                float d=(r.position-at).sqrMagnitude;
                if(d>radius*radius)continue;
                int j=count;
                while(j>0 && distances[j-1]>d){
                    if(j<6){distances[j]=distances[j-1];closest[j]=closest[j-1];}
                    j--;
                }
                if(j>=6)continue;
                distances[j]=d;closest[j]=r;count=Min(count+1,6);
            }
            for(int i=0;i<count;i++){
                var r=closest[i];
                Vector3 eye=r.position+High, delta=at-eye;
                float d=distances[i];
                bool face=d<=sight*sight && Vector3.Dot(r.facing,Flat(delta).normalized)>.32f;
                bool audible=d<=noise*noise;
                if(!face && !audible)continue;
                // El propio envase y el pavimento en el punto de contacto no tapan al testigo.
                bool clear=!Physics.Linecast(eye,Vector3.MoveTowards(at,eye,.18f),Physics.DefaultRaycastLayers,Query);
                bool saw=face && clear;
                bool listened=audible && (clear || d<noise*noise*.09f);
                if(!saw && !listened)continue;
                if(saw)seen++;
                if(listened)heard++;
                r.attentionPoint=at;r.attention=1.8f;
                if(noise>=10 || d<2.25f){r.threat=Flat(at);r.alarm=1.4f;r.thinkTime=0;}
            }
        }

        internal void Reactions()
        {
            foreach(var r in people){
                if(!r.active || r.attention<=0)continue;
                game.WitnessMark(r.position+Vector3.up*2.08f);
            }
        }
    }

    public sealed partial class Friday
    {
        public StreetRecord Street {get;private set;}
        internal void WitnessMark(Vector3 at)
        {
            var v=PosicionHUD(at);
            if(v.z<=0 || v.z>20)return;
            float x=(v.x-.5f)*Max(1280,720*cam.aspect)+640;
            float y=(.5f-v.y)*Max(720,1280/cam.aspect)+360;
            if(x<22 || x>1258 || y<125 || y>610)return;
            Box(x-10,y-15,20,30,Ink);Center(x-10,y-15,20,30,"!",21,Orange);
        }

        void Observe(Vector3 p,float noise,out int seen,out int heard)
        {
            Street.Emit(p,noise);seen=heard=0;
            bool bright=lamp.enabled || (sun && sun.enabled && sun.intensity>.38f);
            gente?.Observe(p,noise,bright,out seen,out heard);
            if(seen>0 && effectClock>=nextComplaint)
            {
                nextComplaint=effectClock+10;
                Say("¡Eh! ¿Qué haces?");
            }
        }
        float nextComplaint;
        void Urinated(PublicUrination action)=>Report(Offence.Urination,action.position+Vector3.up,3,action.actor);
        void SickOutside(Vector3 p)
        {
            if(!Nearby(town.toilets))Report(Offence.Vomit,p+Vector3.up,8,n.actor);
        }
        void Report(Offence type,Vector3 p,float noise,int actor)
        {
            if(Street==null)return;
            Observe(p,noise,out int seen,out int heard);
            Street.Record(n,type,p,noise,seen,heard,actor);
        }
    }
}
