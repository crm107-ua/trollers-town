using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed class Figure
    {
        public readonly Transform root,head,body;
        public Vector3? loadPoint;
        readonly FigureRig.Library data;
        readonly Transform[] bones=new Transform[FigureRig.Count];
        readonly Quaternion[] pose=new Quaternion[FigureRig.Count];
        float life,phase,speedBlend,move,seat,flight,carry,heading;
        // Orientaciones en el espacio del personaje. Así el movimiento de
        // la cámara y las correcciones de posición no arrastran la pose.
        Quaternion neckRotation,headRotation;
        struct Arm { public Quaternion upper,lower,hand; }
        Arm left,right;
        Vector3 grip;
        float pitch,pitchVelocity,curl,aim;
        bool initialized;
        readonly bool ghost;
        float lastYaw,bank,recovery,lateral,sideWeight;
        bool movingBack;
        Foot lFoot,rFoot;
        Vector3 lastPosition;
        internal Transform Shoe(int i)=>bones[16+i*4];

        public Figure(Transform parent,int who,bool green=false,bool badge=false,bool phantom=false)
        {
            int id=Clamp(who,0,Cabinet.Count-1);
            root=Studio.Group(parent,phantom?"El Suplente":"Ministro "+(id+1));
            data=root.gameObject.AddComponent<FigureRig>().Bind(bones,id,green,badge,phantom);
            ghost=phantom;
            body=bones[2];
            head=bones[5];
            life=id*.137f;
            Animate(0,0);
        }

        // Metros por ciclo completo de las tres pistas, también para el sonido.
        internal static float CycleLength(float speed,out float jog,out float sprint)
        {
            jog=SmoothStep(0,1,InverseLerp(1.7f,4.1f,speed));
            sprint=SmoothStep(0,1,InverseLerp(4.1f,7.35f,speed));
            return Lerp(Lerp(1.43f,3.31f,jog),5.57f,sprint);
        }

        public void Animate(float dt,float speed,bool carrying=false,bool sitting=false,
                            Vector3 motion=default,bool airborne=false,float gaze=0,bool preview=false)
        {
            dt=Clamp(dt,0,.1f);
            life=Repeat(life+dt,100);
            float response=1-Exp(-16*dt);
            move=MoveTowards(move,speed>.04f?1:0,dt*6.5f);
            seat=MoveTowards(seat,sitting?1:0,dt*4);
            flight=MoveTowards(flight,airborne?1:0,dt*9);
            if(carrying){
                var target=loadPoint.HasValue?root.InverseTransformPoint(loadPoint.Value):new Vector3(.072f,1.135f,.58f);
                float weapon=Abs(target.x+.04f)<.012f?1:0;
                // Al soltar, conservar el último agarre hasta que ceda su peso.
                grip=carry>0?Vector3.Lerp(grip,target,response):target;
                aim=carry>0?Lerp(aim,weapon,response):weapon;
            }
            carry=MoveTowards(carry,carrying?1:0,dt*4.2f);
            speedBlend=Lerp(speedBlend,speed,response);
            float distance=CycleLength(speedBlend,out float jog,out float sprint);
            // Una pequeña desviación al rozar la acera no invierte el ciclo.
            float threshold=Max(.01f,.12f*Abs(motion.x));
            bool reverse=motion.z< -threshold || (movingBack && motion.z<0);
            float angle=Atan2(motion.x,Abs(motion.z))*Rad2Deg*(reverse?-1:1);
            float side=SmoothStep(0,1,InverseLerp(30,83,Abs(angle)));
            if(speed>.04f)heading=MoveTowardsAngle(heading,Lerp(angle,Sign(motion.x)*28,side),dt*510);
            lateral=MoveTowards(lateral,speed>.04f?side*Sign(motion.x):0,dt*8);
            sideWeight=MoveTowards(sideWeight,speed>.04f?side:0,dt*7);
            float yaw=root.eulerAngles.y;
            float rate=dt>0&&!preview?DeltaAngle(lastYaw,yaw)/dt:0;
            lastYaw=yaw;
            bank=Lerp(bank,Clamp(-rate*.026f,-6,6)*move,1-Exp(-9*dt));
            // Una inversión cerca de cero deja el apoyo anterior demasiado
            // lejos para una zancada completa. Recoger antes el pie libre.
            if(speed>.04f){
                if(movingBack!=reverse && move>.8f && speedBlend<2.8f)recovery=.24f;
                movingBack=reverse;
            }else if(move==0)recovery=0;
            // Al frenar, el pie en vuelo aún tiene que terminar su recorrido.
            // Usar el ritmo de la pista que pierde peso hasta el nuevo apoyo.
            float cadence=Min(Max(speed,speedBlend)/distance,1.95f);
            cadence=Lerp(cadence,Min(2.05f,cadence*1.43f),sideWeight);
            if(recovery>0){
                cadence=Min(2.1f,cadence*(1+SmoothStep(0,1,recovery/.24f)));
                recovery=Max(0,recovery-dt);
            }
            phase=Repeat(phase+(movingBack?-1:1)*dt*cadence,1);

            var clips=data.clips;
            var at=Vector3.zero;
            if(move<1)at=clips[0].Sample(Repeat(life/2.5f,1),1,pose,at);
            if(move>0){
                // Mezclar dos marchas vecinas con el reposo sin aplicar dos veces la transición.
                int first=sprint>0?2:1;
                float mix=sprint>0?sprint:jog;
                if(mix<1)at=clips[first].Sample(phase,move*(1-mix)/(1-move*mix),pose,at);
                if(mix>0)at=clips[first+1].Sample(phase,mix*move,pose,at);
                // Mezclar ángulos puede alargar la pierna entre dos apoyos.
                // Corregir sólo la penetración, conservando el vuelo de carrera.
                if(move<1 || (mix>.001f && mix<.999f))
                    at.y-=Min(0,at.y+Min(Sole(14),Sole(18)));
            }
            if(flight>0)at=clips[4].Sample(Repeat(life/2.5f,1),flight,pose,at);
            if(seat>0)at=clips[5].Sample(Repeat(life*.6f,1),seat,pose,at);
            float hold=SmoothStep(0,1,carry);
            float facing=heading*move*(1-.76f*hold);
            var turn=Quaternion.Euler(0,facing,0);
            at=turn*at;
            pose[0]=turn*pose[0];
            pose[2]*=Quaternion.Euler(0,0,bank);
            var chest=pose[0]*pose[1]*pose[2]*pose[3];
            Look(chest,dt,gaze,facing);

            // Las manos tardan algo más que el codo en invertir el gesto.
            float armT=1-Exp(-38*dt);
            float handT=1-Exp(-25*dt);
            Follow(ref left,7,chest*pose[6],armT,handT);
            Follow(ref right,11,chest*pose[10],armT,handT);
            float effort=(14*jog+9*sprint)*move*(1-seat);
            float grasp=SmoothStep(0,1,InverseLerp(.30f,.93f,carry));
            curl=Lerp(curl,Lerp(effort,Lerp(27,34,aim),grasp),response);
            pose[22]=Quaternion.AngleAxis(curl,Vector3.forward);
            pose[23]=new Quaternion(0,0,-pose[22].z,pose[22].w);
            initialized=true;
            if(!preview&&!ghost&&flight==0&&seat==0&&root.gameObject.layer!=10&&root.gameObject.activeInHierarchy)
                Ground(dt,ref at,yaw+facing,speed<=.04f,cadence,jog,sprint);
            else lFoot=rFoot=default;
            bones[0].SetLocalPositionAndRotation(at,pose[0]);
            for(int i=1;i<bones.Length;i++)bones[i].localRotation=pose[i];
            if(hold>0){
                Hold(7,-1,hold);
                Hold(11,1,hold);
            }
        }

        // Altura relativa a la pelvis antes de escribir los Transform.
        // Centro del talón, metatarso y puntera según cuerpo.py, en metros.
        float Sole(int i)
        {
            var rest=data.rest;
            var thigh=pose[0]*pose[i];
            var shin=thigh*pose[i+1];
            var foot=shin*pose[i+2];
            var toe=foot*pose[i+3];
            float ankle=(pose[0]*(rest[i]-rest[0])).y+(thigh*(rest[i+1]-rest[i])).y+
                        (shin*(rest[i+2]-rest[i+1])).y;
            float bottom=-.018f-rest[i+2].y;
            var pivot=rest[i+3]-rest[i+2];
            float heel=(foot*new Vector3(0,bottom,-.068f)).y;
            float ball=(foot*new Vector3(0,bottom,.104f)).y;
            float joint=(foot*pivot).y;
            float pad=(toe*(new Vector3(0,bottom,.171f)-pivot)).y;
            float tip=(toe*(new Vector3(0,bottom+.015f,.227f)-pivot)).y;
            return ankle+Min(Min(heel,ball),joint+Min(pad,tip));
        }

        void Look(Quaternion chest,float dt,float gaze,float facing)
        {
            // Repartir la mirada sin sumar la inclinación del torso una segunda vez.
            if(dt>0)pitch=SmoothDamp(pitch,Clamp(gaze,-55,55),ref pitchVelocity,.105f,360,dt);
            var neck=chest*pose[4];
            var look=Quaternion.Euler(pitch*.56f,-facing*.42f,-.5f*bank);
            var target=look*neck*pose[5];
            neck=Quaternion.Lerp(Quaternion.identity,look,.58f)*neck;
            neckRotation=initialized?Quaternion.Lerp(neckRotation,neck,1-Exp(-23*dt)):neck;
            headRotation=initialized?Quaternion.Lerp(headRotation,target,1-Exp(-31*dt)):target;
            pose[4]=Quaternion.Inverse(chest)*neckRotation;
            pose[5]=Quaternion.Inverse(neckRotation)*headRotation;
        }

        void Follow(ref Arm arm,int i,Quaternion clavicle,float armT,float handT)
        {
            var upper=clavicle*pose[i];
            var lower=upper*pose[i+1];
            var hand=lower*pose[i+2];
            if(!initialized){
                arm.upper=upper;
                arm.lower=lower;
                arm.hand=hand;
                return;
            }
            arm.upper=Quaternion.Lerp(arm.upper,upper,armT);
            arm.lower=Quaternion.Lerp(arm.lower,lower,armT);
            arm.hand=Quaternion.Lerp(arm.hand,hand,handT);
            pose[i]=Quaternion.Inverse(clavicle)*arm.upper;
            pose[i+1]=Quaternion.Inverse(arm.upper)*arm.lower;
            pose[i+2]=Quaternion.Inverse(arm.lower)*arm.hand;
        }

        // Las pistas mandan sobre los ejes de torsión. Solo se corrige el
        // alcance hacia un objeto o la diferencia de cota entre las suelas.
        Vector3 Point(int i)=>root.InverseTransformPoint(bones[i].position);

        void Reach(int i,Vector3 target,Vector3 bend,float weight)
        {
            Vector3 from=Point(i),axis=(target-from).normalized;
            Vector3 pole=Vector3.ProjectOnPlane(bend,axis).normalized;
            if(axis==Vector3.zero||pole==Vector3.zero)return;
            var rest=data.rest;
            float a=(rest[i+1]-rest[i]).magnitude,b=(rest[i+2]-rest[i+1]).magnitude;
            float d=Clamp((target-from).magnitude,Abs(a-b)+.002f,a+b-.002f);
            float x=(a*a-b*b+d*d)/(2*d);
            Vector3 mid=axis*x+pole*Sqrt(Max(0,a*a-x*x));
            Aim(i,mid,weight);
            Aim(i+1,axis*d-mid,weight);
        }

        void Aim(int i,Vector3 direction,float weight)
        {
            Vector3 now=bones[i+1].position-bones[i].position;
            var delta=Quaternion.FromToRotation(now,root.TransformDirection(direction));
            bones[i].rotation=Quaternion.Lerp(Quaternion.identity,delta,weight)*bones[i].rotation;
        }

        void Hold(int i,int side,float weight)
        {
            Vector3 tray=new Vector3(side*.16f,-.03f,-.205f);
            Vector3 weapon=side<0?new Vector3(.08f,-.04f,-.17f):new Vector3(.18f,-.05f,-.26f);
            var wrist=bones[i+2];
            var free=wrist.rotation;
            // Separar las manos de los muslos en el recorrido de ida y vuelta.
            var target=grip+Vector3.Lerp(tray,weapon,aim);
            target.x+=side*.13f*(1-weight);
            Reach(i,target,new Vector3(side*.48f,-1,-.28f),weight);
            // Pulgar hacia arriba y palmas enfrentadas, con la torsión del
            // agarre independiente de la fase que lleve el braceo.
            Vector3 forward=new Vector3(-side*Lerp(.22f,.12f,aim),.035f,1).normalized;
            var inward=Vector3.Cross(forward,Vector3.up)*side;
            var grasp=Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.up,forward),-inward);
            var aligned=Quaternion.Lerp(bones[i+1].rotation,root.rotation*grasp,.79f);
            wrist.rotation=Quaternion.Lerp(free,aligned,weight);
        }

        // El punto que carga el peso cambia al rodar. Guardar la orientación
        // anterior permite comparar la misma marca en dos instantes sucesivos.
        struct Foot
        {
            public Vector3 ankle,offset,normal,landing,front;
            public Quaternion rotation,toe;
            public float heading,step,stepRate,floor;
            public bool planted,planned;
        }

        struct Leg
        {
            public Vector3 hip,knee,ankle,target;
            public Quaternion thigh,shin,foot;
            public float floor,limit;
        }

        void Ground(float dt,ref Vector3 at,float direction,bool stopped,float cadence,float jog,float sprint)
        {
            root.GetPositionAndRotation(out var position,out var rotation);
            if((position-lastPosition).sqrMagnitude>1 || dt<=0){
                lFoot=rFoot=default;
            }
            lastPosition=position;
            var pelvis=at;
            var inverse=Quaternion.Inverse(rotation);
            float release=Exp(-19*dt),tilt=1-Exp(-34*dt);
            float shuffle=sideWeight*move;
            float stance=Lerp(Lerp(.57f,.25f,jog),.19f,sprint);
            float stride=Min(.68f,Min(.16f*speedBlend+.08f,speedBlend*stance/Max(.5f,cadence)));
            var l=Contact(14,ref lFoot,rFoot.planted);
            var r=Contact(18,ref rFoot,lFoot.planted);
            // La pelvis solo baja lo necesario para alcanzar el apoyo inferior.
            float lift=Min((l.floor+r.floor)*.5f,Min(l.limit,r.limit));
            lift=Max(-.18f,lift);
            at.y+=lift;
            Solve(14,l,lift);
            Solve(18,r,lift);

            Leg Contact(int i,ref Foot state,bool otherPlanted)
            {
                var rest=data.rest;
                var hip=pelvis+pose[0]*(rest[i]-rest[0]);
                var thigh=pose[0]*pose[i];
                var shin=thigh*pose[i+1];
                var knee=hip+thigh*(rest[i+1]-rest[i]);
                var ankle=knee+shin*(rest[i+2]-rest[i+1]);
                var foot=shin*pose[i+2];
                var leg=new Leg{hip=hip,knee=knee,ankle=ankle,target=ankle,
                                thigh=thigh,shin=shin,foot=foot,limit=.2f};
                var toe=foot*pose[i+3];
                float bottom=-.018f-rest[i+2].y;
                var pivot=rest[i+3]-rest[i+2];
                var heel=new Vector3(0,bottom,-.068f);
                var ball=new Vector3(0,bottom,.171f)-pivot;
                var tip=new Vector3(0,bottom+.015f,.227f)-pivot;
                float back=(foot*heel).y;
                float pad=(foot*pivot).y+(toe*ball).y;
                float front=(foot*pivot).y+(toe*tip).y;
                float low=Min(back,Min(pad,front));
                float gap=ankle.y+low;
                float side=i==14?-1:1;
                float u=Repeat(phase+(i==14?0:.5f),1);
                if(shuffle>0){
                    // El pie exterior abre y el otro recoge. El recorrido de
                    // cada tobillo queda en su lado aun con el torso ocupado.
                    float travel=u<stance?.5f-u/stance:SmoothStep(-.5f,.5f,(u-stance)/(1-stance));
                    float spread=.073f+stride*.5f;
                    var step=new Vector3(side*spread+lateral*stride*travel,0,
                                         -.065f+.12f*travel+side*lateral*.055f);
                    ankle=Vector3.Lerp(ankle,step,shuffle);
                    foot=Quaternion.Lerp(foot,Quaternion.Euler(12-24*travel,side*13,0),shuffle);
                    pose[i+3]=Quaternion.Lerp(pose[i+3],Quaternion.identity,shuffle);
                    toe=foot*pose[i+3];
                    back=(foot*heel).y;
                    pad=(foot*pivot).y+(toe*ball).y;
                    front=(foot*pivot).y+(toe*tip).y;
                    low=Min(back,Min(pad,front));
                    gap*=1-.47f*shuffle;
                    ankle.y=gap-low;
                }
                bool fresh=state.normal.y==0;
                bool down=gap<(state.planted ? .016f : .012f);
                bool keep=state.planted && down;
                float turn=DeltaAngle(direction,state.heading);
                float yaw=keep?Clamp(turn,-28,28):turn*release;
                if(fresh)yaw=0;
                state.heading=direction+yaw;
                // La inclinación desaparece al recoger el pie. La rotación
                // de la puntera sigue siendo la de la pista de animación.
                float support=1-SmoothStep(0,1,InverseLerp(.015f,.15f,gap));
                var heading=Abs(yaw)<.001f?rotation:rotation*Quaternion.AngleAxis(yaw,Vector3.up);
                var axis=heading*Vector3.forward;
                // Elegir la huella una sola vez en el recobro de la marcha.
                // Si cae justo en una arista, acortar o alargar el paso antes
                // de cargarlo, sin desplazar el pie que ya soporta el peso.
                if(u<.55f || movingBack || shuffle>.01f || jog>.1f || move<1){
                    state.planned=false;
                    state.landing=default;
                }else if(!state.planned && u>.74f && u<.95f){
                    state.planned=true;
                    var end=position+heading*new Vector3(side*.085f,.2f,.235f+(1-u)*1.43f);
                    if(Surface(end+axis*.075f,out var mid)){
                        if(Surface(end+axis*.30f,out var ahead) && ahead.point.y-mid.point.y>.065f){
                            bool over=Surface(end+axis*.165f,out var ballHit) && ballHit.point.y-mid.point.y>.065f;
                            state.landing=axis*(over?.12f:-.145f);
                        }
                        else if(Surface(end-axis*.14f,out var behind) && behind.point.y-mid.point.y>.065f)
                            state.landing=axis*.13f;
                    }
                }
                if(state.planned && !keep)
                    ankle+=inverse*state.landing*SmoothStep(0,1,(u-.74f)/.21f);
                var probe=keep?state.ankle:position+rotation*ankle+state.offset*release;
                var fore=heading*(foot*pivot+toe*tip);
                var rear=heading*(foot*heel);
                var nose=probe+fore+axis*(stopped?.004f:.065f);
                bool found=Surface(nose,out var hit);
                if(!found || hit.point.y<position.y-.02f || (!fresh && state.floor>hit.point.y+.025f)
                   || movingBack || (shuffle>.01f && !keep)){
                    if(Surface(probe+rear-axis*.035f,out var edge) && (!found || edge.point.y>hit.point.y+.025f)){
                        hit=edge;
                        found=true;
                    }
                }
                if(!found){
                    state=default;
                    return leg;
                }
                var normal=hit.normal;
                if(!fresh)normal=Vector3.Lerp(state.normal,normal,tilt).normalized;
                state.normal=normal;
                var world=heading*foot;
                if(support>0 && normal.y<.999999f)
                    world=Quaternion.FromToRotation(Vector3.up,Vector3.Lerp(Vector3.up,normal,support))*world;
                var toes=world*pose[i+3];
                var offset=state.offset*release;
                if(keep){
                    var point=front<pad?tip:ball;
                    var delta=back<Min(pad,front)-.001f?state.rotation*heel-world*heel:
                        state.rotation*pivot+state.toe*point-(world*pivot+toes*point);
                    offset=(state.ankle-position)-rotation*ankle+delta;
                    offset.y=0;
                    offset=Vector3.ClampMagnitude(offset,stopped?.52f:.32f);
                }
                // Recolocar un pie cada vez, al parar o cuando el apoyo
                // anterior queda fuera de una zancada cómoda.
                float margin=stopped ? .05f : .23f;
                if(keep && (!stopped || otherPlanted) && state.step==0 && offset.sqrMagnitude>margin*margin){
                    state.step=1;
                    state.stepRate=stopped ? 5 : 7;
                }
                float extra=0;
                if(state.step>0){
                    float previous=state.step;
                    state.step=Max(0,state.step-dt*state.stepRate);
                    extra=.05f*Sin(PI*state.step);
                    offset=(keep?offset:state.offset)*(SmoothStep(0,1,state.step)/SmoothStep(0,1,previous));
                    down=false;
                }
                state.offset=offset;
                state.planted=down;
                state.rotation=world;
                state.toe=toes;
                var target=ankle+inverse*offset;
                var horizontal=rotation*target;
                horizontal.y=0;
                float ground=hit.point.y-position.y;
                float rise=-(normal.x*horizontal.x+normal.z*horizontal.z)/normal.y;
                var sample=position-hit.point;
                leg.floor=Clamp(ground-(normal.x*sample.x+normal.z*sample.z)/normal.y,-.34f,.34f);
                // Anticipar el borde mientras despega la punta. En bajada
                // limitar la caída de la zapatilla hasta que entre en apoyo.
                bool lifting=move==1 && !stopped && u>.56f && u<.74f && jog<.1f && shuffle==0 && !movingBack;
                if(!fresh && (!down || lifting)){
                    float prior=state.floor-position.y;
                    leg.floor=Max(leg.floor,prior-2.6f*dt);
                    var advance=nose-state.front;
                    advance.y=0;
                    if(dt>0 && (lifting || advance.sqrMagnitude>dt*dt) &&
                       Surface(nose+(lifting?axis*.26f:Vector3.ClampMagnitude(advance*(.065f/dt),.34f)),out var next)
                       && next.point.y>hit.point.y+.075f && next.point.y-hit.point.y<.34f)
                        leg.floor=Max(leg.floor,Min(next.point.y-position.y,prior+2.6f*dt));
                }
                state.front=nose;
                state.floor=position.y+leg.floor;
                target.y+=leg.floor+support*(Clamp(rise,-.18f,.18f)-low*(1/normal.y-1)-Min(0,gap))+extra;
                state.ankle=position+rotation*target;
                leg.target=target;
                leg.foot=inverse*world;
                var reach=target-hip;
                float length=(rest[i+1]-rest[i]).magnitude+(rest[i+2]-rest[i+1]).magnitude-.002f;
                leg.limit=reach.y+Sqrt(Max(0,length*length-reach.x*reach.x-reach.z*reach.z));
                return leg;
            }
        }

        static bool Surface(Vector3 p,out RaycastHit hit)
        {
            p.y+=.36f;
            return Physics.Raycast(p,Vector3.down,out hit,1.35f,1<<8,QueryTriggerInteraction.Ignore)
                   && hit.normal.y>=.64f;
        }

        void Solve(int i,Leg leg,float lift)
        {
            var target=leg.target-Vector3.up*lift;
            if((target-leg.ankle).sqrMagnitude<.000001f){
                pose[i+2]=Quaternion.Inverse(leg.shin)*leg.foot;
                return;
            }
            var upper=leg.knee-leg.hip;
            var lower=leg.ankle-leg.knee;
            var reach=target-leg.hip;
            float length=reach.magnitude;
            if(length<.01f)return;
            var axis=reach/length;
            float a=upper.sqrMagnitude,b=lower.sqrMagnitude;
            float d=Min(length,Sqrt(a)+Sqrt(b)-.002f);
            float x=(a-b+d*d)/(2*d);
            var bend=Vector3.ProjectOnPlane(upper,leg.ankle-leg.hip);
            var pole=Vector3.ProjectOnPlane(bend,axis).normalized;
            var knee=axis*x+pole*Sqrt(Max(0,a-x*x));
            var thigh=Quaternion.FromToRotation(upper,knee)*leg.thigh;
            var shin=Quaternion.FromToRotation(lower,axis*d-knee)*leg.shin;
            pose[i]=Quaternion.Inverse(pose[0])*thigh;
            pose[i+1]=Quaternion.Inverse(thigh)*shin;
            pose[i+2]=Quaternion.Inverse(shin)*leg.foot;
        }
    }
}
