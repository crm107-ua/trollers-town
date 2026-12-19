using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // Adults designed for the town. They use no Cabinet indices, portrait
    // resources, inventory or random draws from the player's Night.
    public sealed class Walker
    {
        const float Tau=2*PI;
        public readonly Transform root,head;
        public readonly bool enemy;
        internal Transform Shoe(int i)=>end[3+i];
        public readonly int style;
        public readonly float height;
        readonly Transform hips,chest;
        readonly Transform[] part=new Transform[5], distal=new Transform[5], end=new Transform[5];
        readonly Vector3[] feet=new Vector3[2], lastPlant=new Vector3[2];
        readonly bool[] planted=new bool[2];
        readonly float[] footPitch=new float[2];
        readonly float phaseSeed, size, halfShoulder;
        float age, stridePhase, effort, pace, speedLag, facing, turn, attention, idleLook, nextGaze;
        float hipLevel=.912f, hipVelocity, leanLag, stepLength=1.13f;
        float travelAngle;
        bool first=true;
        Vector3 previous;
        public float Look {get;set;}

        public Walker(Transform parent,int id,bool enemy=false)
        {
            this.enemy=enemy;
            var suit=new WalkerSkin.Pattern(id,enemy);
            style=suit.style;
            phaseSeed=(style+1)*2.399963f;
            stridePhase=Repeat(phaseSeed,1);
            size=enemy?1.012f+.024f*style:.988f+.062f*Sin(phaseSeed);
            height=size*1.78f;
            halfShoulder=.182f*suit.build;
            root=Studio.Group(parent,(enemy?"Rival ":"Viandante ")+(style+1));
            hips=Studio.Group(root,"Cadera",Vector3.up*.912f);
            chest=Studio.Group(hips,"Torso",Vector3.up*.114f);
            head=part[0]=Studio.Group(chest,"Cabeza",new Vector3(0,.61f,.014f));
            for(int i=0;i<2;i++){
                string side=i==0?" I":" D";
                float s=i==0?-1:1;
                part[i+1]=Studio.Group(chest,"Brazo"+side,new Vector3(halfShoulder*s,.373f,0));
                distal[i+1]=Studio.Group(part[i+1],"Codo"+side,Vector3.down*.304f);
                end[i+1]=Studio.Group(distal[i+1],"Mano"+side,Vector3.down*.267f);
                part[i+3]=Studio.Group(hips,"Muslo"+side,new Vector3(.093f*s,0,0));
                distal[i+3]=Studio.Group(part[i+3],"Rodilla"+side,Vector3.down*.421f);
                end[i+3]=Studio.Group(distal[i+3],"Pie"+side,Vector3.down*.418f);
            }

            // Keep each detachable limb self-contained. Neutral walkers share
            // a single renderer including their head, hands and footwear.
            suit.Begin(enemy?hips:root);
            suit.Torso(hips,chest);
            if(enemy)suit.Finish();
            for(int i=0;i<part.Length;i++){
                if(enemy)suit.Begin(part[i]);
                if(i==0)suit.Portrait(head);
                else if(i<3)suit.Arm(part[i],distal[i],end[i],i==1?-1:1);
                else suit.Leg(part[i],distal[i],end[i]);
                if(enemy)suit.Finish();
            }
            if(!enemy)suit.Finish();
            root.localScale=Vector3.one*size;
            Animate(0,Vector3.zero);
        }

        public Transform Part(int index)
        {
            if(index<0||index>=part.Length||!root)return null;
            var branch=part[index];
            if(!branch||branch.parent!=(index<3?chest:hips))return null;
            return branch;
        }

        // Only the optional combat actors use independent branch meshes.
        // The combat owner manages the lifetime of a returned transform.
        public Transform Detach(int index)
        {
            if(!enemy)return null;
            var branch=Part(index);
            if(!branch)return null;
            part[index]=null;
            branch.SetParent(null,true);
            return branch;
        }

        // Rotate both segments in absolute space so that the pole vector
        // controls the elbow or knee even while the chest counter-rotates.
        void Reach(int index,Vector3 destination,Vector3 pole,float a,float b)
        {
            var top=part[index];
            Vector3 from=root.InverseTransformPoint(top.position);
            Vector3 to=destination-from;
            float d=Clamp(to.magnitude,Abs(a-b)+.002f,a+b-.0004f);
            var axis=to.sqrMagnitude<1e-8f?Vector3.down:to.normalized;
            float along=(a*a+d*d-b*b)/(2*d);
            var bend=Vector3.ProjectOnPlane(pole,axis);
            if(bend.sqrMagnitude<1e-6f)bend=Vector3.ProjectOnPlane(Vector3.right,axis);
            var firstBone=axis*along+bend.normalized*Sqrt(Max(.000001f,a*a-along*along));
            top.rotation=root.rotation*Quaternion.FromToRotation(Vector3.down,firstBone);
            distal[index].rotation=root.rotation*Quaternion.FromToRotation(Vector3.down,axis*d-firstBone);
        }

        void Contact(int i,float stride,float duty,Vector3 heading,bool travelled)
        {
            float s=i==0?-1:1;
            float phase=Repeat(stridePhase+.5f*i,1);
            float push=Clamp01(phase/duty), swing=Clamp01((phase-duty)/(1-duty));
            float arc=Sin(PI*(swing+.09f*effort*Sin(PI*swing)));
            arc*=.38f+.62f*arc;
            float reach=stride*duty*.5f;
            float z=phase<duty?reach-phase*stride:
                Lerp(-reach,reach,SmoothStep(0,1,swing))-Min(.84f,stride*(1-duty))*swing*(1-swing)*(1-2*swing);
            float toe=Lerp(16,33,effort);
            float pitch=phase<duty?-7*(1-SmoothStep(0,1,push*4))+toe*SmoothStep(0,1,InverseLerp(.68f,1,push)):
                Lerp(toe,-7,SmoothStep(0,1,swing))+arc*(14+21*effort)*Cos(PI*(swing-.18f));
            pitch*=pace*(1-.64f*Abs(heading.x))*Lerp(1,-.38f,Clamp01(-heading.z));
            footPitch[i]=pitch;
            var ankle=new Vector3(s*(.116f-.033f*pace+.017f*arc),.086f,s*.031f*(1-pace));
            ankle+=heading*(z*pace);
            float lateral=Abs(heading.x)*pace;
            ankle.x+=s*.127f*lateral;
            ankle.x=s*Max(.053f,s*ankle.x);
            ankle.z+=s*.06f*lateral;
            ankle.y+=(pitch>0?.152f:-.058f)*Sin(pitch*Deg2Rad)+pace*arc*(.057f+.159f*effort)*(1+.25f*Cos(PI*swing));

            if(travelled && phase<duty && pace>.78f){
                if(!planted[i])lastPlant[i]=root.TransformPoint(ankle);
                var contact=root.InverseTransformPoint(lastPlant[i]);
                contact.y=ankle.y;
                float flat=1-SmoothStep(0,1,InverseLerp(.78f,1,push));
                ankle+=Vector3.ClampMagnitude(contact-ankle,.09f)*flat;
                planted[i]=true;
            }else planted[i]=false;
            ankle.z+=.086f*Sin(pitch*Deg2Rad)+(pitch>0?.152f:-.058f)*(1-Cos(pitch*Deg2Rad));
            feet[i]=ankle;
        }

        // Velocity is in world m/s. All three reactions are weights in 0..1.
        // The caller owns root translation, rotation and collision policy.
        public void Animate(float dt,Vector3 velocity,float attack=0,float hurt=0,float fall=0)
        {
            if(!root)return;
            dt=Clamp(dt,0,.14f);
            age+=dt;
            attack=Clamp01(attack);hurt=Clamp01(hurt);fall=Clamp01(fall);
            float standing=1-fall;
            float yaw=root.eulerAngles.y;
            float yawRate=first||dt<.0001f?0:Clamp(DeltaAngle(facing,yaw)/dt,-145,145);
            facing=yaw;
            turn=Lerp(turn,yawRate,1-Exp(-9*dt));
            velocity.y=0;
            float speed=Min(6.7f,velocity.magnitude/size);
            var direction=root.InverseTransformDirection(velocity);
            direction.y=0;
            if(direction.sqrMagnitude>.001f){
                float requested=Atan2(direction.x,direction.z)*Rad2Deg;
                travelAngle=first||pace<.28f?requested:MoveTowardsAngle(travelAngle,requested,dt*610);
            }
            direction=new Vector3(Sin(travelAngle*Deg2Rad),0,Cos(travelAngle*Deg2Rad));
            float blend=1-Exp(-12*dt);
            pace=Lerp(pace,Clamp01(speed/.83f),blend)*standing;
            effort=Lerp(effort,InverseLerp(1.7f,4.6f,speed),blend);
            speedLag=Lerp(speedLag,speed,1-Exp(-6*dt));
            stepLength=Lerp(stepLength,Stride.Length(speed),1-Exp(-20*dt));
            float stride=stepLength*(1+.044f*Sin(phaseSeed))*(1-.14f*Abs(direction.x));
            float duty=Min(.76f/stride,Lerp(.589f,.302f,effort));
            stridePhase=Repeat(stridePhase+dt*Min(2.24f,speed/stride),1);
            float beat=Tau*(stridePhase-.5f*duty);
            float support=Cos(beat)*pace;
            float torsion=Sin(beat)*pace*direction.z;
            float idle=Sin(age*.78f+phaseSeed)*(1-pace);
            float breath=Sin(age*(1.55f+effort*1.7f)+phaseSeed);
            float delta=(root.position-previous).sqrMagnitude;
            bool travelled=!first&&delta>.000001f&&delta<.64f;
            first=false;
            previous=root.position;
            for(int i=0;i<2;i++)Contact(i,stride,duty,direction,travelled);
            float hipX=.014f*idle-support*(.03f-.016f*effort);
            float hipY=.912f-(.025f+.036f*effort)*pace-(.016f+.023f*effort)*Cos(2*beat)*pace;
            hips.localRotation=Quaternion.Euler(-83*fall,standing*(-7.8f*torsion-turn*.054f+22*direction.x*pace),
                2.45f*support+idle*1.4f+5*hurt);
            for(int i=0;i<2;i++){
                if(!Part(3+i))continue;
                var d=feet[i]-hips.localRotation*new Vector3(i==0?-.093f:.093f,0,0)-Vector3.right*hipX;
                hipY=Min(hipY,d.y+Sqrt(Max(.16f,.836f*.836f-d.x*d.x-d.z*d.z)));
            }
            if(dt>0)hipLevel=SmoothDamp(hipLevel,hipY,ref hipVelocity,.047f,4,dt);
            hipLevel=Min(hipLevel,hipY);
            hips.localPosition=new Vector3(hipX,Lerp(hipLevel-.066f*hurt-.034f*attack,.155f,fall),-.042f*fall);
            leanLag=Lerp(leanLag,Clamp(speed-speedLag,-1.7f,2.1f),blend);
            float lean=2+(2.6f*pace+9*effort+2*leanLag)*Max(-.42f,direction.z)+7*attack-12*hurt;
            chest.localPosition=new Vector3(0,.114f+.0035f*breath,0);
            chest.localRotation=Quaternion.Euler(lean*standing,15.4f*torsion-15*direction.x*pace+2.2f*idle-15*attack+9*hurt,
                -4*support-(.031f*turn+direction.x*6)*pace-5*attack);
            if(age>nextGaze){
                idleLook=Sin(age*2.7f+phaseSeed)*12;
                nextGaze=age+1.6f+1.9f*Abs(Cos(age+phaseSeed));
            }
            float look=Clamp(Look,-58,58);
            attention=Lerp(attention,Abs(look)>.5f?look:idleLook,1-Exp(-7*dt));
            if(Part(0))head.localRotation=Quaternion.Euler(-.74f*lean+breath*1.3f-11*hurt,
                attention-6.6f*torsion+.081f*turn+12*attack,1.9f*support+1.3f*idle);
            for(int i=0;i<2;i++){
                int leg=i+3,arm=i+1;
                float side=i==0?-1:1;
                if(Part(leg)){
                    var ankle=Vector3.Lerp(feet[i],new Vector3(side*.172f,.105f,.786f),fall);
                    Reach(leg,ankle,new Vector3(side*.15f+direction.x*pace*.32f,.84f*fall,standing),.421f,.418f);
                    end[leg].rotation=root.rotation*Quaternion.Euler(footPitch[i]-74*fall,side*7+21*direction.x*pace,0);
                }
                if(!Part(arm))continue;
                float swing=(i==0?1:-1)*Sin(beat-.16f)*pace*Clamp(direction.z*1.35f+.33f*Abs(direction.x),-1,1);
                part[arm].localPosition=new Vector3(side*halfShoulder,.373f+.009f*swing,.014f*swing);
                var shoulder=root.InverseTransformPoint(part[arm].position);
                float upper=(-5-19*effort+swing*(22+19*effort))*Deg2Rad;
                float forearm=upper+(24+57*effort+10*swing)*Deg2Rad;
                float forward=.304f*Sin(upper)+.267f*Sin(forearm);
                float down=.304f*Cos(upper)+.267f*Cos(forearm);
                var wrist=shoulder+new Vector3(side*(.058f+.006f*breath-(.04f+.037f*effort)*Max(0,swing)),-down,forward);
                if(enemy){
                    var guard=shoulder+new Vector3(-side*.076f,-.076f+.018f*breath,.247f);
                    wrist=Vector3.Lerp(wrist,guard,.38f+.21f*(1-pace));
                    wrist=Vector3.Lerp(wrist,shoulder+(i==1?new Vector3(-.092f,.014f,.572f):
                        new Vector3(.105f,-.029f,.221f)),attack);
                }
                wrist=Vector3.Lerp(wrist,shoulder+new Vector3(.176f*side,-.18f,.15f),hurt);
                wrist=Vector3.Lerp(wrist,new Vector3(side*.48f,.081f,-.105f),fall);
                Reach(arm,wrist,new Vector3(side*.42f,-.73f,-1),.304f,.267f);
                end[arm].localRotation=Quaternion.Euler(7,side*4,-side*3);
            }
        }
    }
}
