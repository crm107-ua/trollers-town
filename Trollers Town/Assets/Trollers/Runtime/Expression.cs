using UnityEngine;
namespace TT
{
    // At portrait distance move upper/lower eyelid loops on the 3D surface.
    // Glasses, hats and facial accessories keep their own rigid transforms.
    public sealed class Expression : MonoBehaviour
    {
        public Mesh source {get; private set;}
        Mesh animated;
        MeshRenderer view;
        Vector3[] basePose, pose;
        float age,blink,seed,previous;
        bool lids;
        static readonly int[] high={246,161,160,159,158,157,173,466,388,387,386,385,384,398};
        static readonly int[] low={7,163,144,145,153,154,155,249,390,373,374,380,381,382};
        public void Prepare(int id){
            if(id==12)return;
            view=GetComponent<MeshRenderer>();
            seed=id*.976f;
            lids=id!=0 && id!=4 && id!=14 && id!=17 && id!=8;
            blink=2.7f+Mathf.Abs(Mathf.Cos(seed))*1.74f;
            source=GetComponent<MeshFilter>().sharedMesh;
        }
        void LateUpdate(){
            if(!view||!view.isVisible||!source)return;
            var cam=Camera.main;
            if(!cam||(cam.transform.position-transform.position).sqrMagnitude>38)return;
            age+=Mathf.Min(.08f,Time.unscaledDeltaTime);
            if(age-previous<.017f)return;
            previous=age;
            if(!animated){
                animated=Instantiate(source);animated.MarkDynamic();
                GetComponent<MeshFilter>().sharedMesh=animated;
                basePose=source.vertices;pose=(Vector3[])basePose.Clone();
            }
            float shut=lids?Mathf.SmoothStep(0,.94f,Mathf.Clamp01(1-Mathf.Abs(blink-age)/.112f)):0;
            if(age>blink+.14f)blink=age+2.7f+Mathf.Abs(Mathf.Sin(age+seed))*2.2f;
            for(int j=0;j<high.Length;j++){
                int a=high[j],b=low[j];
                var d=(basePose[a]-basePose[b])*shut;
                pose[a]=basePose[a]-.78f*d;pose[b]=basePose[b]+.22f*d;
            }
            float f=.5f+.5f*Mathf.Sin(age*1.737f+seed);
            float smile=Mathf.SmoothStep(0,1,Mathf.Sin(age*.87f+seed));
            for(int j=0;j<468;j++){
                var p=basePose[j];
                if(p.y>-.034f)continue;
                float inner=Mathf.Clamp01(1-Mathf.Abs(p.x)/.049f);
                float lip=Mathf.Clamp01(1-Mathf.Abs(p.y+.063f)/.03f);
                float chin=Mathf.Clamp01((-p.y-.055f)*71)*inner*lip;
                p.y-=.00135f*f*chin;
                p.y+=.00186f*smile*lip*Mathf.Clamp01(1-Mathf.Abs(Mathf.Abs(p.x)-.025f)/.019f);
                p.x*=1+.023f*smile*inner*lip;
                pose[j]=p;
            }
            animated.vertices=pose;animated.RecalculateNormals();
        }
        void OnDestroy(){if(animated)Destroy(animated);}
    }
}
