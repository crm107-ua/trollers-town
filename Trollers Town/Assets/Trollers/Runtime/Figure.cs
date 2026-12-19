using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // One common adult rig. Dimensions are production choices in metres, not
    // inferred physical measurements. Local +Z is forward, the root is at sole level.
    public sealed class Figure
    {
        public readonly Transform root,head,body;
        public Vector3? loadPoint;
        readonly Transform pelvis,neck;
        readonly Transform[] bones = new Transform[15];
        readonly Vector3[] feet = new Vector3[2];
        readonly Quaternion[] soles = new Quaternion[2];
        readonly float[] stance = new float[2];
        readonly float[] surface = new float[2];
        readonly int who;
        readonly float spread, breadth, offset;
        readonly bool ghost;
        readonly FigureRig geometry;
        const float Hip=.916f, Upper=.421f, Lower=.418f, Ankle=.086f;
        const float Arm=.304f, Radius=.267f;
        float cycle, t, pace, sprint, sit, hold, jump;
        Vector3 heading=Vector3.forward;

        public Figure(Transform parent,int who,bool green=false,bool badge=false,bool phantom=false)
        {
            this.who=Clamp(who,0,17);
            ghost=phantom;
            offset=who*2.399963f;
            float form=who==13?.907f:who==2?1.069f:who==0?1.035f:1f+.032f*Sin(offset);
            breadth=.202f*form;
            spread=who==13?.098f:.094f;
            root=Studio.Group(parent,phantom?"El Suplente":"Ministro "+(who+1));
            pelvis=bones[1]=Studio.Group(root,"Pelvis",Vector3.up*Hip);
            body=bones[0]=Studio.Group(root,"Columna",Vector3.up*Hip);
            neck=bones[2]=Studio.Group(body,"Cervical",new Vector3(0,1.475f-Hip,.006f));
            head=Studio.Group(neck,"Cabeza",new Vector3(0,.165f,.009f));
            for(int i=0;i<2;i++)
            {
                float s=i==0?-1:1;
                string side=i==0?" I":" D";
                int k=3+i*6;
                bones[k]=Studio.Group(pelvis,"Muslo"+side,new Vector3(spread*s,0,0));
                bones[k+1]=Studio.Group(bones[k],"Tibia"+side,Vector3.down*Upper);
                bones[k+2]=Studio.Group(bones[k+1],"Pie"+side,Vector3.down*Lower);
                bones[k+3]=Studio.Group(body,"Húmero"+side,new Vector3(s*breadth,1.413f-Hip,0));
                bones[k+4]=Studio.Group(bones[k+3],"Antebrazo"+side,Vector3.down*Arm);
                bones[k+5]=Studio.Group(bones[k+4],"Mano"+side,Vector3.down*Radius);
            }
            geometry=root.gameObject.AddComponent<FigureRig>();
            geometry.Dress(bones,this.who,form,spread,green,badge,phantom);
            Visage.Fit(head,this.who,phantom);
            Animate(0,0);
        }

        public void Dispose() { if(geometry) geometry.Release(); }

        // Geometric two-bone solver in root space. Set both absolute rotations
        // to retain the bend plane when the shoulder or pelvis counter-rotates.
        void Solve(int first,Vector3 goal,Vector3 bend,float a,float b)
        {
            var top=bones[first];
            Vector3 at=root.InverseTransformPoint(top.position);
            var toward=goal-at;
            float distance=Clamp(toward.magnitude,Abs(a-b)+.002f,a+b-.0005f);
            var line=toward.sqrMagnitude>1e-8f?toward.normalized:Vector3.down;
            var plane=Vector3.ProjectOnPlane(bend,line);
            if(plane.sqrMagnitude<1e-6f) plane=Vector3.ProjectOnPlane(Vector3.right,line);
            float along=(a*a + distance*distance - b*b)/(2*distance);
            var knee=line*along + plane.normalized*Sqrt(Max(0,a*a-along*along));
            top.rotation=root.rotation*Quaternion.FromToRotation(Vector3.down,knee);
            bones[first+1].rotation=root.rotation*Quaternion.FromToRotation(Vector3.down,line*distance-knee);
        }

        void Footfall(int i,float dt,float stride,float duty)
        {
            float s=i==0?-1:1;
            float phase=Repeat(cycle+.5f*i,1);
            float swing=Clamp01((phase-duty)/(1-duty));
            float arc=Sin(PI*swing);
            float reach=stride*duty*.5f;
            // While planted, advance the foot backwards at the ground speed.
            // While airborne, curl the trailing heel, then extend the knee.
            float longitudinal=phase<duty? reach-stride*phase :
                Lerp(-reach,reach,swing*swing*(3-2*swing)) - sprint*.125f*Sin(Tau*swing);
            float still=1-pace;
            stance[i]=longitudinal*pace;
            var point=new Vector3(s*(spread+.018f+.018f*still),Ankle,.04f*s*still);
            var step=heading * stance[i];
            step.x*=.8f;
            point+=step;
            point.z+=s*.073f*Abs(heading.x)*pace;
            point.y+=pace*arc*Lerp(.126f,.285f,sprint);
            float pitch=pace*arc*Lerp(17,48,sprint)*Cos(PI*(swing-.24f));
            float toe=s*6+Atan2(heading.x,Abs(heading.z)+.48f)*Rad2Deg*.41f*pace;
            if(phase<duty)
            {
                float progress=phase/duty;
                pitch=pace*(-6*Max(0,1-progress*5)+13*Max(0,(progress-.76f)/.24f));
                point.y+=Max(0,pitch)*.00265f;
            }
            point=Vector3.Lerp(point,new Vector3(s*.142f,Ankle,.402f+s*.039f),sit);
            point=Vector3.Lerp(point,new Vector3(s*.144f,.267f+.064f*s,s*.266f),jump);
            var tilt=Quaternion.identity;
            float ground=0;
            if(pace>.03f && jump<.08f && sit<.1f && !ghost)
            {
                Vector3 probe=root.TransformPoint(new Vector3(point.x,.5f,point.z));
                if(Physics.Raycast(probe,Vector3.down,out var hit,1,1<<8,QueryTriggerInteraction.Ignore))
                {
                    ground=Clamp(root.InverseTransformPoint(hit.point).y,-.18f,.18f);
                    var normal=root.InverseTransformDirection(hit.normal);
                    if(normal.y>.76f)
                        tilt=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(Vector3.up,normal),1-arc);
                }
            }
            surface[i]=Lerp(surface[i],ground,1-Exp(-23*dt));
            point.y+=surface[i];
            soles[i]=tilt*Quaternion.Euler(Lerp(pitch,19-10*s,jump),toe,0);
            feet[i]=point;
        }
        const float Tau=2*PI;

        void HandPose(int i,float breathe,float rest)
        {
            int k=6+6*i;
            float s=i==0?-1:1;
            float reach=-stance[i];
            var shoulder=root.InverseTransformPoint(bones[k].position);
            float forward=reach*(.62f+.27f*sprint)+.067f+.123f*sprint;
            if(sprint>0)forward=Lerp(forward,.185f+.52f*reach,sprint);
            var wrist=shoulder+new Vector3(s*(.055f+.026f*sprint+.008f*breathe),
                -.554f+.203f*sprint+Max(0,reach)*(.29f+.45f*sprint)+.024f*pace,forward);
            wrist += rest*new Vector3(.009f*Sin(offset+t*.93f),.006f*breathe,.014f*Cos(t*1.1f+offset+i));
            wrist = Vector3.Lerp(wrist,new Vector3(s*.156f,.69f,.286f),sit);
            wrist = Vector3.Lerp(wrist,shoulder+new Vector3(s*.295f,-.265f,-.133f*s),jump);
            Vector3 target = loadPoint.HasValue?root.InverseTransformPoint(loadPoint.Value):new Vector3(.075f,1.178f,.56f);
            target.x = Clamp(target.x,-.23f,.23f);
            target.y = Clamp(target.y,1.01f,1.58f);
            target.z = Clamp(target.z,.29f,.636f);
            wrist=Vector3.Lerp(wrist,target+new Vector3(s*.169f,-.053f,-.138f),hold);
            var elbow=new Vector3(s*(.38f+.25f*sprint),-.34f,-1);
            elbow=Vector3.Lerp(elbow,new Vector3(s*.7f,-1,-.38f),Max(sit,hold));
            Solve(k,wrist,elbow,Arm,Radius);
            var hand=bones[k+2];
            var relaxed=bones[k+1].rotation*Quaternion.Euler(8,s*4,-s*4);
            var active=root.rotation*Quaternion.Euler(-78,-s*17,-s*53);
            hand.rotation=Quaternion.Slerp(relaxed,active,Max(hold,sit*.79f));
        }

        // No dependence on Time.time or timeScale. The same rig can animate
        // during a paused character selection using the caller's unscaled delta.
        public void Animate(float dt,float speed,bool carrying=false,bool sitting=false,
                            Vector3 motion=default,bool airborne=false,float gaze=0)
        {
            dt=Clamp(dt,0,.1f);
            t+=dt;
            float blend=1-Exp(-12*dt);
            bool walking=speed>.05f && !sitting && !airborne;
            pace=Lerp(pace,walking?Clamp01(speed/.9f):0,blend);
            sprint=Lerp(sprint,walking?InverseLerp(3.43f,5.75f,speed):0,blend);
            hold=Lerp(hold,carrying?1:0,blend);
            jump=Lerp(jump,airborne?1:0,1-Exp(-17*dt));
            sit=Lerp(sit,sitting?1:0,1-Exp(-8*dt));
            motion.y=0;
            Vector3 desired=motion.sqrMagnitude>.001f?motion.normalized:Vector3.forward;
            heading=Vector3.RotateTowards(heading,desired,dt*11,0);
            heading.y=0;
            heading=heading.sqrMagnitude>.001f?heading.normalized:desired;
            float stride=Lerp(1.86f,3.16f,sprint);
            if(walking) cycle=Repeat(cycle+speed*dt/stride,1);
            float duty=Lerp(.442f,.279f,sprint);
            Footfall(0,dt,stride,duty);
            Footfall(1,dt,stride,duty);
            float wave=Cos(Tau*(cycle-duty*.5f))*pace;
            float torsion=Sin(Tau*(cycle-duty*.5f))*pace;
            float breathe=Sin(t*(1.72f+.08f*Sin(offset))+offset);
            float idle=Cos(t*.76f+offset);
            float rest=(1-pace)*(1-jump)*(1-sit);
            float shift=rest*.014f*idle-wave*.029f;
            float height=Hip - pace*(.012f+.024f*sprint)+(.033f+.029f*sprint)*pace*Cos(2*Tau*(cycle-.22f));
            height=Lerp(height,.538f,sit);
            height=Lerp(height,.895f,jump);
            var hips=Quaternion.Euler(0,torsion*6.1f,2.4f*wave);
            // Lower the hips at heel strike to keep both IK chains reachable.
            for(int i=0;i<2;i++)
            {
                var joint=hips*new Vector3(i==0?-spread:spread,0,0);
                var delta=feet[i]-joint-new Vector3(shift,0,0);
                float horizontal=delta.x*delta.x+delta.z*delta.z;
                height=Min(height,delta.y+Sqrt(Max(.0625f,.837f*.837f-horizontal)));
            }
            pelvis.localPosition=new Vector3(shift,height,0);
            pelvis.localRotation=hips;
            float lean=1.1f+4*pace+9.3f*sprint+4*hold+7.7f*sit+3*jump;
            body.localPosition=pelvis.localPosition+Vector3.up*(.004f*breathe);
            body.localRotation=Quaternion.Euler(lean+.5f*breathe,
                (-8-4*sprint)*torsion*(1-.66f*hold)+rest*idle*2, -wave*3+rest*idle*1.4f);
            float look=rest*(Sin(t*.69f+offset)*7+Cos(t*1.64f+offset)*2f);
            float tilt=ghost?-10:rest*2.6f*Sin(t*.53f+offset);
            neck.localRotation=Quaternion.Euler(Clamp(gaze,-54,51)*.65f-lean*.69f+1.65f*breathe,
                look+torsion*5.5f+.18f*Rad2Deg*heading.x*pace,tilt+1.6f*wave);
            for(int i=0;i<2;i++)
            {
                int k=3+6*i;
                var bend=Vector3.forward+Vector3.right*((i==0?-1:1)*.14f+heading.x*pace*.34f);
                Solve(k,feet[i],bend,Upper,Lower);
                bones[k+2].rotation=root.rotation*soles[i];
                HandPose(i,breathe,rest);
            }
        }
    }
}
