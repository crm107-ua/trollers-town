using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // The controller owns the ground transform and attack timing. This rig
    // uses no physics or random state, and never modifies that transform.
    public sealed class Infectado
    {
        public readonly Transform root;
        readonly Transform[] bone=new Transform[16];
        readonly Vector3[] feet=new Vector3[2];
        readonly float[] flex=new float[2];
        readonly int kind;
        readonly float seed;
        readonly SkinnedMeshRenderer skin;
        float age,phase,pace,surge,lag,inspect,delay;
        bool far;
        static uint count;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);

        public Infectado(Transform parent,int style)
        {
            kind=Clamp(style,0,5);
            seed=Repeat(++count*2.399963f+kind,6.283185f);
            age=seed*1.5f;
            phase=Repeat(seed,1);
            root=Studio.Group(parent,"Infectado · "+(kind+1));
            void Joint(int index,int pivot,string label,Vector3 position)
            {
                bone[index]=Studio.Group(pivot<0?root:bone[pivot],label,position);
            }
            Joint(0,-1,"Pelvis",P(0,.914f,0));
            Joint(1,0,"Columna",P(0,.133f,0));
            Joint(2,1,"Cráneo",P(0,.612f,.058f));
            Joint(3,2,"Mandíbula",P(0,-.044f,.017f));
            for(int i=0;i<2;i++){
                float s=i*2-1;
                int a=4+i*6;
                Joint(a,1,"Hombro",P(s*.188f,.378f,.012f));
                Joint(a+1,a,"Codo",P(0,-.307f,0));
                Joint(a+2,a+1,"Carpo",P(0,-.265f,0));
                Joint(a+3,0,"Cadera",P(s*.092f,0,0));
                Joint(a+4,a+3,"Rodilla",P(0,-.423f,0));
                Joint(a+5,a+4,"Tobillo",P(0,-.418f,0));
            }
            skin=InfectadoPiel.Wear(root,bone,kind);
            Animate(0,0,0,0,0);
        }

        // Two-segment IK in rig coordinates. Knee and elbow poles stay
        // independent of the pronounced twists of the pelvis and spine.
        void Bend(int i,Quaternion parent,Vector3 goal,Vector3 pole,float a,float b,Quaternion end)
        {
            float len=Max(goal.magnitude,.0001f);
            var axis=goal/len;
            float d=Clamp(len,Abs(a-b)+.004f,a+b-.0003f);
            float h=(a*a+d*d-b*b)/(2*d);
            var u=axis*h+Vector3.ProjectOnPlane(pole,axis).normalized*Sqrt(Max(0,a*a-h*h));
            Quaternion q=Quaternion.FromToRotation(Vector3.down,u),
                r=Quaternion.FromToRotation(Vector3.down,axis*d-u);
            bone[i].localRotation=Quaternion.Inverse(parent)*q;
            bone[i+1].localRotation=Quaternion.Inverse(q)*r;
            bone[i+2].localRotation=Quaternion.Inverse(r)*end;
        }

        public void Animate(float dt,float speed,float attack,float stun,float fall)
        {
            if(!root)return;
            dt=Clamp(dt,0,.2f);
            inspect-=dt;
            if(inspect<=0){
                inspect=.246f+.021f*seed;
                var cam=Camera.main;
                float dist=cam?(cam.transform.position-root.position).sqrMagnitude:0;
                bool low=dist>(far?144:196);
                if(low!=far){
                    far=low;
                    skin.sharedMesh=InfectadoPiel.Surface(kind,far,bone);
                }
            }
            delay+=dt;
            if(far&&delay<.047f&&attack<=0&&stun<=0&&fall<=0)return;
            dt=delay;delay=0;
            speed=Clamp(speed,0,7);
            attack=Clamp01(attack);stun=Clamp01(stun);fall=Clamp01(fall);
            float live=1-fall;
            age+=dt*live;
            float hand=kind%2==0?1:-1;
            float sprint=InverseLerp(1.7f,4.35f,speed);
            lag=Lerp(lag,speed,1-Exp(-6*dt));
            pace=Lerp(pace,Clamp01(speed/.62f),1-Exp(-13*dt));
            surge=Lerp(surge,attack,1-Exp(-13*dt));
            float stride=Lerp(.96f,1.34f,Clamp01(speed*.58f))+sprint*.95f;
            float duty=Lerp(.602f,.332f,sprint);
            phase=Repeat(phase+speed*dt/stride*live,1);
            float beat=2*PI*(phase-.5f*duty), load=Cos(beat)*pace, twist=Sin(beat)*pace;
            float breath=Sin(age*2.87f+seed), drift=Sin(age*1.61f+seed);
            float tick=Pow(Max(0,Sin(age*3.22f+seed)),14)*Sin(age*23);
            float weight=.028f*drift*(1-pace)-load*(.039f-.025f*sprint);
            float level=.898f-.042f*pace-(.021f+.021f*sprint)*Cos(2*beat)*pace-.011f*load*hand;
            for(int i=0;i<2;i++){
                float s=2*i-1;
                float p=Repeat(phase+.5f*i,1);
                float mid=Clamp01((p-duty)/(1-duty)),arc=Sin(PI*mid);
                float f=p<duty?stride*(.5f*duty-p):stride*duty*(SmoothStep(0,1,mid)-.5f);
                float toe=p<duty?18*InverseLerp(.75f,1,p/duty)-5*Clamp01(1-5*p/duty):20*(1-mid)+9*arc;
                flex[i]=toe*pace;
                float lift=arc*((s==hand?.05f:.097f)+.115f*sprint);
                var ankle=P(s*(.132f-.04f*pace+.029f*arc),.086f+pace*(lift+Max(0,toe)*.00265f),
                    f*pace+.055f*s*(1-pace));
                feet[i]=ankle;
                level=Min(level,ankle.y+Sqrt(Max(.15f,.7f-ankle.z*ankle.z-Pow(ankle.x-s*.092f-weight,2))));
            }
            float crouch=Sin(PI*fall);
            Vector3 hips=P(weight*live,Lerp(level-.062f*stun-.046f*attack,.135f,fall)-crouch*.105f,
                live*(.024f*attack-.065f*stun)-.09f*fall);
            var pelvis=Quaternion.Euler(-87*fall,9*twist*live,live*(3.3f*load+stun*7*hand));
            bone[0].SetLocalPositionAndRotation(hips,pelvis);
            float lean=15+kind%3*3+5*pace+6*sprint+Clamp(speed-lag,-2,2)*3+breath*1.9f+attack*15-stun*31;
            var spine=Quaternion.Euler(lean*live,live*(-18*twist+4*drift-19*attack*hand+stun*23),
                live*(-7*load+hand*(3+attack*5)+3*drift+tick*2));
            bone[1].localRotation=spine;
            var chest=pelvis*spine;
            Vector3 origin=hips+pelvis*bone[1].localPosition;
            bone[2].localRotation=Quaternion.Euler((-lean*.86f+breath*4+10*tick-19*stun)*live+8*fall,
                live*(drift*8+9*twist+attack*hand*13)+42*hand*fall,
                live*(hand*(8+3*breath)-drift*5+tick*9));
            bone[3].localRotation=Quaternion.Euler(13+(breath*6+19*attack+13*surge+tick*4)*live,0,0);
            for(int i=0;i<2;i++){
                float s=2*i-1;
                int a=4+i*6;
                var foot=Vector3.Lerp(feet[i],P(.203f*s,.083f,.704f-.052f*s),fall);
                Bend(a+3,pelvis,foot-hips-pelvis*bone[a+3].localPosition,P(.22f*s,fall,live),
                    .423f,.418f,Quaternion.Euler(flex[i]*live-77*fall,s*(10+20*fall),fall*s*15));
                float swing=-s*Sin(beat-.32f)*pace;
                bool leading=s==hand;
                var reach=P(s*(.103f-.044f*swing),leading?-.305f:-.473f,leading?.348f:.153f);
                reach+=P(.028f*drift,.094f*swing+.078f*sprint+.033f*breath,.139f*swing+.088f*sprint);
                reach=Vector3.Lerp(reach,leading?P(-s*.09f,.111f,.552f):P(s*.119f,-.062f,.43f),attack);
                reach=Vector3.Lerp(reach,P(s*.28f,-.325f,-.06f),stun);
                reach=Vector3.Lerp(reach,P(s*.451f,.063f,-.21f-s*.18f)-origin-chest*bone[a].localPosition,fall);
                var wrist=Quaternion.Euler(live*(-21-14*swing-42*attack+(leading?-18:0)+breath*6)+fall*42,
                    s*(19+8*drift),s*(34+25*surge-14*stun));
                Bend(a,chest,reach,P(s*.62f,-.92f+fall,-1),.307f,.265f,wrist);
            }
        }
    }
}
