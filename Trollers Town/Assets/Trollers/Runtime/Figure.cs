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
        readonly Vector3[] anchors = new Vector3[2];
        readonly bool[] anchored = new bool[2];
        readonly Quaternion[] slopes = {Quaternion.identity,Quaternion.identity};
        readonly float[] wristCycle = new float[2];
        readonly int who;
        readonly float spread, breadth, offset;
        readonly bool ghost;
        readonly FigureRig geometry;
        const float Hip=.916f, Upper=.421f, Lower=.418f, Ankle=.086f;
        const float Arm=.304f, Radius=.267f;
        float cycle, t, pace, sprint, sit, hold, jump;
        Vector3 heading=Vector3.forward;
        float turnRate, pitch, speedMemory, acceleration, impact, landing, airTime;
        float gazeShift, previousYaw, nextLook, targetLook;
        float headingAngle, turnSteps, pivoting, hipFacing, shoulderFacing;
        float runBlend, hipHeight=Hip, hipSpring;
        readonly float shoulderLevel=1.402f-Hip;
        bool inAir;
        int attention;
        Vector3 lastRoot;

        public Figure(Transform parent,int who,bool green=false,bool badge=false,bool phantom=false)
        {
            this.who=Clamp(who,0,Cabinet.Count-1);
            ghost=phantom;
            offset=who*2.399963f;
            float form=this.who switch{
                0=>1.035f,1=>.973f,2=>1.069f,3=>.972f,4=>1.057f,5=>1.03f,6=>.956f,
                7=>1.044f,8=>1.012f,9=>.977f,10=>.959f,11=>.943f,12=>1.012f,
                13=>.907f,14=>.964f,15=>1.041f,16=>1.006f,_=>.97f};
            breadth=.182f*form;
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
                bones[k+3]=Studio.Group(body,"Húmero"+side,new Vector3(s*breadth,1.402f-Hip,0));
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
            float progress=Clamp01(phase/duty);
            float push=SmoothStep(0,1,InverseLerp(.65f,1,progress));
            float toeOff=Lerp(18,36,sprint);
            float strike=Lerp(-9,-5,sprint);
            // Hermite return. The toe continues backwards briefly after
            // push-off and is already travelling backwards at touchdown.
            float drift=Min(.9f,stride*(1-duty));
            float longitudinal=phase<duty?reach-stride*phase:
                Lerp(-reach,reach,swing*swing*(3-2*swing))
                -drift*swing*(1-swing)*(1-2*swing)
                -.062f*sprint*Sin(Tau*swing);
            float still=1-pace;
            stance[i]=longitudinal*pace;
            float lateral=Abs(heading.x);
            var point=new Vector3(s*(spread+.024f*still-.021f*pace),Ankle,.044f*s*still);
            var step=heading*stance[i];
            step.x*=.72f;
            // Keep the crossing foot clear of the support knee during strafes.
            float crossing=Max(0,-s*step.x);
            step.z+=s*crossing*(.5f+.22f*arc);
            point+=step;
            point.x+=s*.017f*arc*pace;
            point.z+=s*.048f*lateral*pace;
            // Keep the contact point under the heel or forefoot as the ankle
            // rolls over the shoe. Match both endpoints on the swing arc.
            float pitch=phase<duty?
                strike*(1-SmoothStep(0,1,progress*4.2f))+toeOff*push:
                Lerp(toeOff,strike,SmoothStep(0,1,swing))+arc*Lerp(14,37,sprint)*Cos(PI*(swing-.14f));
            pitch*=pace*(1-.64f*lateral)*Lerp(1,-.42f,Clamp01(-heading.z));
            float pivot=pitch>=0?.174f:-.068f;
            float rot=pitch*Deg2Rad;
            point.y+=pivot*Sin(rot)+Ankle*(Cos(rot)-1);
            point.z+=pivot*(1-Cos(rot))+Ankle*Sin(rot);
            point.y+=pace*arc*Lerp(.057f,.162f,sprint)*(1-.18f*Cos(PI*swing));
            float toe=s*6+Atan2(heading.x,Abs(heading.z)+.48f)*Rad2Deg*.41f*pace;
            float swivel=Sin(Tau*(turnSteps+i*.5f));
            float raised=Max(0,swivel)*pivoting;
            point.y+=.052f*raised;
            point.z+=s*.044f*Sign(turnRate)*Cos(Tau*(turnSteps+i*.5f))*pivoting;
            toe+=Sign(turnRate)*pivoting*(-15+31*raised);
            bool plant=phase<duty && pace>.72f && jump<.05f && sit<.1f && !ghost;
            if(plant){
                // Preview rigs march in place. Only pin on real displacement.
                var planar=root.position-lastRoot;planar.y=0;
                if(planar.sqrMagnitude>1e-8f && planar.sqrMagnitude<.49f){
                    if(!anchored[i])anchors[i]=root.TransformPoint(point);
                    var locked=root.InverseTransformPoint(anchors[i]);
                    locked.y=point.y;
                    Vector3 correction=Vector3.ClampMagnitude(locked-point,.071f);
                    point+=correction*(1-push)*SmoothStep(0,1,progress*4);
                    anchored[i]=true;
                }else anchored[i]=false;
            }else anchored[i]=false;
            point=Vector3.Lerp(point,new Vector3(s*.142f,Ankle,.402f+s*.039f),sit);
            float flight=SmoothStep(0,1,InverseLerp(.16f,.54f,airTime));
            var airborneFoot=new Vector3(s*.126f,Lerp(.28f+.061f*s,.182f+.017f*s,flight),
                Lerp(s*.215f-.062f,s*.119f+.018f,flight));
            point=Vector3.Lerp(point,airborneFoot,jump);
            var tilt=Quaternion.identity;
            float ground=0;
            if(jump<.08f && sit<.1f && !ghost && root.gameObject.activeInHierarchy && root.gameObject.layer!=10)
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
            slopes[i]=Quaternion.Slerp(slopes[i],tilt,1-Exp(-23*dt));
            soles[i]=slopes[i]*Quaternion.Euler(Lerp(pitch,19-10*s,jump),toe,0);
            feet[i]=point;
        }
        const float Tau=2*PI;

        void HandPose(int i,float breathe,float rest)
        {
            int k=6+6*i;
            float s=i==0?-1:1;
            float reach=wristCycle[i];
            var shoulder=root.InverseTransformPoint(bones[k].position);
            float forward=reach*(.71f+.085f*sprint)+.081f+.137f*sprint+.024f*s*rest;
            float crossing=Max(0,reach)*(.17f*sprint+.04f*pace);
            float lift=Max(0,reach)*(.19f+.31f*sprint)+reach*reach*.37f;
            var wrist=shoulder+new Vector3(s*(.053f+.018f*sprint+.006f*breathe-.04f*reach),
                -.55f+.159f*sprint+lift+.029f*pace,forward);
            wrist.x-=s*crossing;
            wrist += rest*new Vector3(.009f*Sin(offset+t*.93f),.006f*breathe,.014f*Cos(t*1.1f+offset+i));
            wrist = Vector3.Lerp(wrist,new Vector3(s*.156f,.69f,.286f),sit);
            wrist = Vector3.Lerp(wrist,shoulder+new Vector3(s*.295f,-.265f,-.133f*s),jump);
            Vector3 target = loadPoint.HasValue?root.InverseTransformPoint(loadPoint.Value):new Vector3(.075f,1.178f,.56f);
            target.x = Clamp(target.x,-.23f,.23f);
            target.y = Clamp(target.y,1.01f,1.58f);
            target.z = Clamp(target.z,.29f,.636f);
            wrist=Vector3.Lerp(wrist,target+new Vector3(s*.169f,-.053f,-.138f),hold);
            var elbow=new Vector3(s*(.31f+.14f*sprint),-.32f,-1);
            elbow=Vector3.Lerp(elbow,new Vector3(s*.7f,-1,-.38f),Max(sit,hold));
            Solve(k,wrist,elbow,Arm,Radius);
            var hand=bones[k+2];
            var relaxed=bones[k+1].rotation*Quaternion.Euler(7+3*pace+8*reach-5*sprint,
                s*(6+11*sprint-8*reach),-s*(4+2*pace));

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
            float yaw=root.eulerAngles.y;
            float yawSpeed=dt>0?Clamp(DeltaAngle(previousYaw,yaw)/dt,-175,175):0;
            previousYaw=yaw;
            turnRate=Lerp(turnRate,yawSpeed,1-Exp(-8*dt));
            speedMemory=Lerp(speedMemory,speed,1-Exp(-7*dt));
            acceleration=Lerp(acceleration,Clamp(speed-speedMemory,-2.8f,2.8f),1-Exp(-16*dt));
            pitch=Lerp(pitch,Clamp(gaze,-54,51),1-Exp(-11*dt));
            if(!airborne && inAir)impact=Min(.105f,airTime*.24f);
            if(airborne)airTime=inAir?airTime+dt:0;
            inAir=airborne;
            landing=Lerp(landing,impact,1-Exp(-28*dt));
            impact*=Exp(-13*dt);
            if(t>nextLook){
                attention++;
                targetLook=Sin(attention*3.93f+offset)*8.6f;
                nextLook=t+1.55f+Abs(Cos(attention*.956f+offset))*2.2f;
            }
            gazeShift=Lerp(gazeShift,targetLook,1-Exp(-6.3f*dt));
            float blend=1-Exp(-12*dt);
            bool walking=speed>.05f && !sitting && !airborne;
            pace=Lerp(pace,walking?Clamp01(speed/.9f):0,blend);
            sprint=Lerp(sprint,walking?InverseLerp(3.43f,5.75f,speed):0,blend);
            hold=Lerp(hold,carrying?1:0,blend);
            jump=Lerp(jump,airborne?1:0,1-Exp(-17*dt));
            sit=Lerp(sit,sitting?1:0,1-Exp(-8*dt));
            motion.y=0;
            float requested=motion.sqrMagnitude>.001f?Atan2(motion.x,motion.z)*Rad2Deg:0;
            if(walking)headingAngle=pace<.37f?requested:MoveTowardsAngle(headingAngle,requested,dt*625);
            heading=new Vector3(Sin(headingAngle*Deg2Rad),0,Cos(headingAngle*Deg2Rad));
            float planted=(1-pace)*(1-jump)*(1-sit);
            turnSteps=Repeat(turnSteps+dt*Abs(turnRate)/105,1);
            pivoting=Lerp(pivoting,planted*InverseLerp(33,135,Abs(turnRate)),1-Exp(-14*dt));
            // Short, loaded or sideways strides. Speed changes alter frequency
            // continuously rather than restarting the gait cycle.
            float stride=Stride.Length(speed)*(1+.023f*Sin(offset));
            stride*=1-.14f*Abs(heading.x)-.08f*hold-.09f*Max(0,-heading.z);
            if(walking) cycle=Repeat(cycle+speed*dt/stride,1);
            runBlend=Lerp(runBlend,InverseLerp(1.71f,3.34f,speed),1-Exp(-13*dt));
            float duty=Lerp(Lerp(.583f,.397f,runBlend),.267f,sprint);
            Footfall(0,dt,stride,duty);
            Footfall(1,dt,stride,duty);
            lastRoot=root.position;
            float wave=Cos(Tau*(cycle-duty*.5f))*pace;
            float torsion=Sin(Tau*(cycle-duty*.5f))*pace;
            float breathe=Sin(t*(1.72f+.08f*Sin(offset))+offset);
            float idle=Cos(t*.76f+offset);
            float rest=(1-pace)*(1-jump)*(1-sit);
            float shift=rest*.022f*idle-wave*(.033f-.011f*runBlend-.009f*sprint);
            float airbornePhase=-Cos(2*Tau*(cycle-duty*.5f));
            float height=Hip - pace*(.023f+.02f*runBlend+.016f*sprint)
                +(.016f+.009f*runBlend+.013f*sprint)*pace*airbornePhase;
            height-=landing;
            height=Lerp(height,.538f,sit);
            height=Lerp(height,.895f,jump);
            hipFacing=Lerp(hipFacing,heading.x*pace*16-turnRate*(.068f+.031f*planted),1-Exp(-12*dt));
            shoulderFacing=Lerp(shoulderFacing,-turnRate*.026f,1-Exp(-19*dt));
            var hips=Quaternion.Euler(1.65f*pace*airbornePhase,hipFacing+torsion*(7.4f+1.6f*sprint)*heading.z,
                2.6f*wave-rest*idle*1.6f);
            // Lower the hips at heel strike to keep both IK chains reachable.
            for(int i=0;i<2;i++)
            {
                var joint=hips*new Vector3(i==0?-spread:spread,0,0);
                var delta=feet[i]-joint-new Vector3(shift,0,0);
                float horizontal=delta.x*delta.x+delta.z*delta.z;
                height=Min(height,delta.y+Sqrt(Max(.0625f,.837f*.837f-horizontal)));
            }
            // Rising pelvis follows a spring. The downward reach limit always
            // wins so the stance foot remains planted on ramps and kerbs.
            if(dt>0)hipHeight=SmoothDamp(hipHeight,height,ref hipSpring,.042f,7,dt);
            hipHeight=Min(hipHeight,height);
            pelvis.localPosition=new Vector3(shift,hipHeight,0);
            pelvis.localRotation=hips;
            float lean=2.3f+(4*pace+8.8f*sprint+2.42f*acceleration)*heading.z
                +3*hold+9.7f*sit+3*jump+landing*75;
            float twist=(-8.6f-4.8f*sprint)*torsion*(1-.69f*hold)*heading.z
                +rest*idle*2+shoulderFacing;
            float bank=-(turnRate*.029f+heading.x*(5+4*sprint))*pace;
            body.localPosition=pelvis.localPosition+Vector3.up*(.003f*breathe+.0024f*wave);
            body.localRotation=Quaternion.Euler(lean+.5f*breathe,twist,
                bank-wave*2+rest*idle*1.86f);
            float look=rest*(gazeShift+Cos(t*1.64f+offset)*1.6f);
            float tilt=ghost?-10:rest*2.1f*Sin(t*.53f+offset);
            neck.localRotation=Quaternion.Euler(pitch*.65f-lean*.67f+1.16f*breathe+3.1f*sit+2*hold,
                look-twist*.74f+.18f*Rad2Deg*heading.x*pace+turnRate*.042f,tilt+1.6f*wave-bank*.56f);
            geometry.Flex(hold,sprint,pace,airbornePhase,breathe);
            for(int i=0;i<2;i++)
            {
                int k=3+6*i;
                var bend=Vector3.forward+Vector3.right*((i==0?-1:1)*.14f+heading.x*pace*.34f);
                Solve(k,feet[i],bend,Upper,Lower);
                bones[k+2].rotation=root.rotation*soles[i];
                float swing=Sin(Tau*(cycle+i*.5f-duty*.5f+.023f));
                float amount=pace*Lerp(.335f,.407f,sprint)*(1-.29f*Abs(heading.x));
                amount*=Lerp(.72f,1,runBlend)*(heading.z<0?-1:1);
                float shoulder=swing*pace*(1-.82f*hold);
                bones[k+3].localPosition=new Vector3((i==0?-breadth:breadth),
                    shoulderLevel+shoulder*.009f+.0035f*breathe+.004f*rest*Cos(offset+t+i),.016f*shoulder);
                wristCycle[i]=Lerp(wristCycle[i],swing*amount,1-Exp(-29*dt));
                HandPose(i,breathe,rest);
            }
        }
    }
}
