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
        internal Transform Shoe(int i)=>bones[5+i*6];
        readonly Transform pelvis,neck;
        readonly Transform[] bones = new Transform[15];
        readonly Vector3[] feet = new Vector3[2];
        readonly Quaternion[] soles = new Quaternion[2];
        readonly float[] surface = new float[2];
        readonly Vector3[] anchors = new Vector3[2];
        readonly bool[] anchored = new bool[2];
        readonly Quaternion[] slopes = {Quaternion.identity,Quaternion.identity};
        float armSwing, chestHeight=Hip;
        Vector3 shoulderMotion, previousDrive;
        float neckHeight=Hip, spineFlex;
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
        float runBlend, hipHeight=Hip, hipSpring, aim, sideForce;
        float strideMemory=1.13f;
        Vector3 momentum;
        readonly Vector3[] residue=new Vector3[2];
        readonly float[] plantYaw=new float[2];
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
            breadth=.191f*form;
            spread=who==13?.098f:.094f;
            root=Studio.Group(parent,phantom?"El Suplente":"Ministro "+(who+1));
            pelvis=bones[1]=Studio.Group(root,"Pelvis",Vector3.up*Hip);
            body=bones[0]=Studio.Group(root,"Columna",Vector3.up*Hip);
            neck=bones[2]=Studio.Group(body,"Cervical",NeckRest);
            head=Studio.Group(neck,"Cabeza",new Vector3(0,who==2||who==6?.164f:.162f,.017f));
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

        static readonly Vector3 NeckRest=new Vector3(0,1.475f-Hip,.006f);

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
            // Zero vertical velocity at contact. Recover the heel early on a run.
            float arc=Sin(PI*(swing+(.035f+.075f*sprint)*Sin(PI*swing)));
            arc*=arc;
            float reach=stride*duty*.5f;
            // While planted, advance the foot backwards at the ground speed.
            // While airborne, curl the trailing heel, then extend the knee.
            float progress=Clamp01(phase/duty);
            float push=SmoothStep(0,1,InverseLerp(.48f+.1f*runBlend,1,progress));
            float forward=Clamp01(heading.z);
            float toeOff=Lerp(21,39,forward)+6*sprint;
            float strike=Lerp(-10-5*forward,-4,runBlend);
            // Hermite return. The toe continues backwards briefly after
            // push-off and is already travelling backwards at touchdown.
            float drift=stride*(1-duty);
            // Conservar la velocidad en los dos contactos sin proyectar el
            // talón fuera del alcance de la pierna al alargar la zancada.
            float travel=drift*swing*(1-swing);
            float longitudinal=phase<duty?reach-stride*phase:
                Lerp(-reach,reach,swing*swing*(3-2*swing))
                -travel*(1-2*swing)/(1+12*travel)
                -.055f*sprint*arc*Sin(Tau*swing);
            // El talón llega cerca del cuerpo. La parte larga del apoyo
            // queda detrás, donde el pie puede rodar sobre la punta.
            longitudinal-=reach*Lerp(.19f,.15f,runBlend)*forward;
            // Tras despegar la punta, el talón termina el impulso por detrás
            // antes de recogerse bajo el muslo. No desplazar el pie plantado.
            float recovery=runBlend*forward*arc;
            longitudinal-=recovery*(.16f+.065f*sprint)*(1-SmoothStep(0,1,InverseLerp(.22f,.62f,swing)));
            float still=1-pace;
            float lateral=Abs(heading.x);
            var point=new Vector3(s*(spread+.024f*still-.021f*pace),Ankle,.044f*s*still);
            var step=heading*(longitudinal*pace);
            // Open a second lane on sidesteps. Both shoes stay on their
            // own side of the centre line even in a full-speed reversal.
            float width=lateral*pace;
            point.x+=s*(.136f*width+.006f*arc*pace);
            point+=step;
            point.x=s*Max(.052f,s*point.x);
            point.z+=s*.062f*width;
            // Keep the contact point under the heel or forefoot as the ankle
            // rolls over the shoe. Match both endpoints on the swing arc.
            float pitch=phase<duty?
                strike*(1-SmoothStep(0,1,progress*(4.2f+2.6f*runBlend)))+toeOff*push:
                Lerp(toeOff,strike,SmoothStep(0,1,swing))+arc*Lerp(14,37,sprint)*Cos(PI*(swing-.14f));
            pitch*=pace*(1-.64f*lateral)*Lerp(1,-.42f,Clamp01(-heading.z));
            float pivot=pitch>=0?.186f:-.069f;
            float rot=pitch*Deg2Rad;
            point.y+=pivot*Sin(rot)+Ankle*(Cos(rot)-1);
            float roll=pivot*(1-Cos(rot))+Ankle*Sin(rot);
            point.y+=pace*arc*(.06f+.084f*runBlend+.116f*sprint)*(1+.22f*Cos(PI*swing));
            point.y+=pace*recovery*.068f*(1-swing);
            float toe=s*(6-3*pace)+Atan2(heading.x,Abs(heading.z)+.48f)*Rad2Deg*.41f*pace;
            float swivel=Sin(Tau*(turnSteps+i*.5f));
            float raised=Max(0,swivel)*pivoting;
            point.y+=.052f*raised;
            point.z+=s*.044f*Sign(turnRate)*Cos(Tau*(turnSteps+i*.5f))*pivoting;
            toe+=Sign(turnRate)*pivoting*(-15+31*raised);
            // Anchor the flat sole before applying the heel/toe pivot.
            // Carry the residual into the swing so a turn never snaps the
            // shoe back to its nominal trajectory on the release frame.
            var planar=root.position-lastRoot;planar.y=0;
            bool plant=phase<duty && pace>.35f && jump<.05f && sit<.1f && !ghost &&
                planar.sqrMagnitude>1e-8f && planar.sqrMagnitude<.49f;
            if(plant){
                if(!anchored[i]){
                    anchors[i]=root.TransformPoint(point);
                    plantYaw[i]=previousYaw+toe;
                }
                var locked=root.InverseTransformPoint(anchors[i]);
                locked.y=point.y;
                float grip=1-.62f*push*push;
                residue[i]=Vector3.ClampMagnitude(locked-point,.115f)*grip;
                toe+=Clamp(DeltaAngle(toe,plantYaw[i]-previousYaw),-23,23)*grip;
            }else residue[i]*=Exp(-22*dt);
            anchored[i]=plant;
            point+=residue[i];
            point.x=s*Max(.05f,s*point.x);
            point+=new Vector3(Sin(toe*Deg2Rad)*roll,0,Cos(toe*Deg2Rad)*roll);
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

        void HandPose(int i,float breathe,float rest,float drive,float follow)
        {
            int k=6+6*i;
            float s=i==0?-1:1;
            float reach=follow*.36f;
            var shoulder=root.InverseTransformPoint(bones[k].position);
            // Drive the hand on an arc about the shoulder. Elbow flexion
            // increases with effort and relaxes on the backswing.
            float effort=.68f*runBlend+.32f*sprint;
            // El húmero inicia el balanceo. El antebrazo lo sigue con inercia.
            float pump=Lerp(drive,follow,.36f);
            float upper=(-10-3*pace-21*effort+pump*(16+20*effort)+2*s*rest)*Deg2Rad;
            float lower=upper+(23+56*runBlend+12*sprint+6*follow+10*(follow-drive))*Deg2Rad;
            float forward=Arm*Sin(upper)+Radius*Sin(lower);
            float drop=Arm*Cos(upper)+Radius*Cos(lower);
            var wrist=shoulder+new Vector3(s*(.068f+.004f*breathe-.046f*Max(0,pump)),
                -drop,forward);
            wrist.x-=s*Max(0,pump)*.084f*effort;
            wrist += rest*new Vector3(.009f*Sin(offset+t*.93f),.006f*breathe,.014f*Cos(t*1.1f+offset+i));
            wrist = Vector3.Lerp(wrist,new Vector3(s*.156f,.69f,.286f),sit);
            wrist = Vector3.Lerp(wrist,shoulder+new Vector3(s*.295f,-.265f,-.133f*s),jump);
            Vector3 target = loadPoint.HasValue?root.InverseTransformPoint(loadPoint.Value):new Vector3(.075f,1.178f,.56f);
            target.x = Clamp(target.x,-.23f,.23f);
            target.y = Clamp(target.y,1.01f,1.58f);
            target.z = Clamp(target.z,.29f,.636f);
            var tray=target+new Vector3(s*.169f,-.053f,-.138f);
            var grip=target+(i==0?new Vector3(.089f,-.043f,-.039f):new Vector3(.169f,-.061f,-.145f));
            wrist=Vector3.Lerp(wrist,Vector3.Lerp(tray,grip,aim),hold);
            var elbow=new Vector3(s*(.40f-.13f*runBlend+.08f*sprint),-.32f,-1);
            elbow=Vector3.Lerp(elbow,new Vector3(s*(.7f-.32f*aim),-1,-.38f),Max(sit,hold));
            Solve(k,wrist,elbow,Arm,Radius);
            var hand=bones[k+2];
            var relaxed=bones[k+1].rotation*Quaternion.Euler(5+3*pace+8*reach-5*sprint,
                s*(6+11*sprint-8*reach),-s*(4+2*pace));

            var active=root.rotation*Quaternion.Euler(-78+aim*pitch*.6f,-s*17,-s*53);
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
            pace=Lerp(pace,walking?SmoothStep(0,1,speed/.9f):0,walking?blend:1-Exp(-9*dt));
            sprint=Lerp(sprint,walking?InverseLerp(Stride.WalkSpeed,Stride.RunSpeed-.25f,speed):0,blend);
            hold=Lerp(hold,carrying?1:0,blend);
            jump=Lerp(jump,airborne?1:0,1-Exp(-17*dt));
            sit=Lerp(sit,sitting?1:0,1-Exp(-8*dt));
            // The common weapon anchor sits 4 cm to the left of the
            // sternum. Trays are held to the right, with both palms level.
            bool sight=carrying&&loadPoint.HasValue&&Abs(root.InverseTransformPoint(loadPoint.Value).x+.04f)<.012f;
            aim=Lerp(aim,sight?1:0,blend);
            motion.y=0;
            Vector3 desired=root.TransformDirection(motion);
            momentum=Vector3.Lerp(momentum,desired,1-Exp(-7*dt));
            var change=root.InverseTransformDirection(desired-momentum);
            sideForce=Lerp(sideForce,Clamp(change.x,-2.3f,2.3f),1-Exp(-13*dt));
            float requested=motion.sqrMagnitude>.001f?Atan2(motion.x,motion.z)*Rad2Deg:0;
            if(walking)headingAngle=pace<.37f?requested:MoveTowardsAngle(headingAngle,requested,dt*625);
            heading=new Vector3(Sin(headingAngle*Deg2Rad),0,Cos(headingAngle*Deg2Rad));
            float planted=(1-pace)*(1-jump)*(1-sit);
            turnSteps=Repeat(turnSteps+dt*Abs(turnRate)/105,1);
            pivoting=Lerp(pivoting,planted*InverseLerp(33,135,Abs(turnRate)),1-Exp(-14*dt));
            // Short, loaded or sideways strides. Speed changes alter frequency
            // continuously rather than restarting the gait cycle.
            strideMemory=Lerp(strideMemory,Stride.Length(speed),1-Exp(-(walking?21:6)*dt));
            float stride=strideMemory*(1+.023f*Sin(offset));
            stride*=1-.14f*Abs(heading.x)-.08f*hold-.09f*Max(0,-heading.z);
            if(walking) cycle=Repeat(cycle+Min(2.23f,speed/stride)*dt,1);
            runBlend=Lerp(runBlend,walking?SmoothStep(0,1,InverseLerp(1.9f,Stride.WalkSpeed,speed)):0,1-Exp(-10*dt));
            float duty=Lerp(Lerp(.60f,.37f,runBlend),.235f,sprint);
            duty=Min(duty,Lerp(.808f,.735f,runBlend)/stride);
            Footfall(0,dt,stride,duty);
            Footfall(1,dt,stride,duty);
            lastRoot=root.position;
            float beat=Tau*(cycle-duty*.5f);
            float wave=Cos(beat)*pace;
            float torsion=Sin(beat)*pace;
            float breathe=Sin(t*(1.72f+.08f*Sin(offset))+offset);
            float idle=.73f*Cos(t*.73f+offset)+.27f*Sin(.37f*t+offset*2);
            float preference=Sin(offset+1.91f);
            float rest=(1-pace)*(1-jump)*(1-sit);
            // El peso llega al apoyo antes de que el tobillo pase por detrás.
            // Al correr se acorta el apoyo y se reduce la excursión lateral.
            float restShift=rest*(.016f*idle+.015f*preference);
            float support=wave-(.18f-.11f*runBlend)*torsion;
            float transfer=-support*(.044f-.014f*runBlend-.008f*sprint)*(1-.24f*Abs(heading.x));
            float shift=restShift+transfer;
            // El lado libre baja al aceptar la carga y se recupera al impulsar.
            float drop=.92f*wave-(.39f-.16f*runBlend)*torsion;
            // Al andar la pelvis pasa por encima del pie de apoyo. En carrera
            // amortigua la recepción y vuelve a elevarse durante el vuelo.
            // El pie cruza bajo la cadera antes de la mitad del apoyo.
            // Adelantar la subida compensa también el retardo del muelle.
            float airbornePhase=-Cos(2*beat+.84f*(1-runBlend)*Max(0,heading.z));
            float lift=Lerp(-.020f,.010f,runBlend)+.013f*sprint;
            float height=Hip+.005f+pace*(-.018f-.005f*runBlend-.012f*sprint+lift*airbornePhase);
            height-=landing;
            height=Lerp(height,.538f,sit);
            height=Lerp(height,.895f,jump);
            hipFacing=Lerp(hipFacing,heading.x*pace*27-aim*8-turnRate*(.068f+.031f*planted),1-Exp(-12*dt));
            shoulderFacing=Lerp(shoulderFacing,-turnRate*.026f,1-Exp(-19*dt));
            var hips=Quaternion.Euler(1.65f*pace*airbornePhase,hipFacing-torsion*(8.4f+1.6f*sprint)*heading.z,
                -(4.4f-1.2f*runBlend)*drop-rest*idle*1.6f);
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
            float lean=1.5f+rest*(.55f+.93f*preference)+(1.5f*pace+5*runBlend+6.3f*sprint+2.42f*acceleration)*heading.z*(heading.z<0?.45f:1)+aim*pitch*.16f
                +3*hold+9.7f*sit+3*jump+landing*75;
            // Traslación, giro y balanceo siguen al apoyo con inercia. Usar
            // el punto medio del intervalo reduce el desfase entre 30 y 120 Hz.
            var target=new Vector3(transfer,(5.9f+3.1f*sprint)*torsion*(1-.69f*hold)*heading.z,drop);
            float response=1-Exp(-(17+6*runBlend)*dt);
            shoulderMotion=Vector3.Lerp(shoulderMotion,(previousDrive+target)*.5f,response);
            previousDrive=target;
            float chestTurn=shoulderMotion.y;
            float twist=-(9+pitch*.035f)*aim+chestTurn+rest*(idle*2+4.1f*preference)+shoulderFacing;
            float bank=-(turnRate*.029f+heading.x*(4+4*sprint))*pace-sideForce*2.7f;
            // Absorber el impacto del paso en la cintura. El límite mantiene
            // la unión al sentarse, saltar o cambiar de altura en un bordillo.
            chestHeight=Lerp(chestHeight,hipHeight,1-Exp(-16*dt));
            float cushion=Clamp(chestHeight-hipHeight,-.014f,.014f)*pace;
            // Al inclinarse hacia delante el giro del pecho desplaza los
            // hombros lateralmente. Compensar solo la parte debida al paso.
            float arcOffset=.7f*shoulderLevel*(lean*Deg2Rad)*(chestTurn*Deg2Rad);
            // El pecho cede al recibir el peso y se extiende al subir.
            // Desplazar el pivote a la zona lumbar sin añadir otro hueso.
            float gait=pace*(1-sit)*(1-jump);
            float compression=cushion*(88+54*runBlend)*(1-.45f*hold);
            spineFlex=Lerp(spineFlex,compression,response);
            float flex=spineFlex*gait;
            float thoraxY=hipHeight+cushion;
            body.localPosition=new Vector3(restShift+.45f*shoulderMotion.x-arcOffset,thoraxY+.003f*breathe,
                -.19f*flex*Deg2Rad);
            float counterRoll=(.94f-.52f*runBlend)*shoulderMotion.z;
            body.localRotation=Quaternion.Euler(lean+flex+.5f*breathe,twist,
                bank+counterRoll+rest*(idle*1.46f+1.55f*preference));
            float look=rest*(1-aim)*(gazeShift+Cos(t*1.64f+offset)*1.6f);
            float tilt=ghost?-10:rest*2.1f*Sin(t*.53f+offset);
            // Filtrar sólo el rebote local. El límite evita estirar el cuello
            // en escalones y en las transiciones de salto o asiento.
            neckHeight=Lerp(neckHeight,thoraxY,response);
            float damping=Clamp(neckHeight-thoraxY,-.009f,.009f)*gait;
            var inverseChest=Quaternion.Inverse(body.localRotation);
            neck.localPosition=NeckRest+inverseChest*(Vector3.up*damping);
            // Estabilizar la mirada en el espacio del personaje. Así el giro
            // del tórax inclinado no se convierte en un ladeo de la cabeza.
            var gazePose=Quaternion.Euler(pitch*.65f+lean*.33f+flex*.18f+1.66f*breathe+3.1f*sit+2*hold,
                look+twist*.26f+.18f*Rad2Deg*heading.x*pace+turnRate*.042f,
                tilt+counterRoll*.35f+bank*.44f+rest*(idle*1.46f+1.55f*preference));
            neck.localRotation=inverseChest*gazePose;
            geometry.Flex(Max(hold,.18f+.13f*pace+.38f*runBlend),sprint,pace,airbornePhase,breathe);
            // Una sola fase opuesta a las piernas para ambos brazos, incluso
            // durante cambios de ritmo. En lateral se acorta el recorrido.
            float drive=Sin(beat+.13f)*pace*(1-.29f*Abs(heading.x))*
                Clamp(heading.z*1.35f+.38f*Abs(heading.x),-1,1);
            armSwing=Lerp(armSwing,drive,1-Exp(-21*dt));
            for(int i=0;i<2;i++)
            {
                int k=3+6*i;
                var bend=Vector3.forward+Vector3.right*((i==0?-1:1)*.06f+heading.x*pace*.34f);
                Solve(k,feet[i],bend,Upper,Lower);
                bones[k+2].rotation=root.rotation*soles[i];
                float side=i==0?1:-1;
                float shoulder=side*armSwing*(1-.82f*hold);
                bones[k+3].localPosition=new Vector3((i==0?-breadth:breadth),
                    shoulderLevel+shoulder*.009f+.0035f*breathe+.004f*rest*Cos(offset+t+i)
                        +(i==0?-1:1)*.006f*preference*rest,.016f*shoulder+.008f*rest);
                HandPose(i,breathe,rest,side*drive,side*armSwing);
            }
        }
    }
}
