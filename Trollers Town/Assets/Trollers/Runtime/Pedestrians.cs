using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // Bounded population around the player. The existing street polylines
    // are the walking network, with extra crossings in the six open squares.
    // People yield visually. They have no colliders, objectives or receipts.
    public sealed partial class Pedestrians
    {
        const int Ground=1<<8;
        const int Obstacles=Physics.DefaultRaycastLayers & ~Ground;
        const QueryTriggerInteraction Query=QueryTriggerInteraction.Ignore;
        const float Radius=.282f;
        static readonly Vector3 Low=Vector3.up*.348f;
        static readonly Vector3 High=Vector3.up*1.49f;
        readonly Friday game;
        readonly Transform parent;
        readonly System.Random random;
        readonly List<Road> streets=new List<Road>(1200);
        readonly List<Span> local=new List<Span>(340);
        readonly List<Span> nearby=new List<Span>(80);
        readonly Resident[] people;
        int cursor;
        float age,spawnDelay;
        Vector3 sector,playerAt;
        bool started;
        static Vector3 Flat(Vector3 p)=>new Vector3(p.x,0,p.z);
        static Vector3 Right(Vector3 v)=>new Vector3(v.z,0,-v.x);
        static float DistanceSquared(Vector3 p,Vector3 q)=>Flat(p-q).sqrMagnitude;
        float Range(float lo,float hi)=>lo+(hi-lo)*(float)random.NextDouble();
        public int Count{get;private set;}
        internal void DrawContacts(Grounding map)
        {
            foreach(var resident in people)if(resident.active&&resident.model!=null)
                map.Walker(resident.model);
        }

        sealed class Resident
        {
            public Walker model;
            public readonly int appearance;
            public bool active;
            public Vector3 start, goal, position, velocity, target, threat, facing;
            public float attention;
            public Vector3 attentionPoint;
            public float pace, nextCheck, pause, thinkTime, poseTime, alarm, look, lane, blocked;
            public Resident(int id){appearance=id;}
        }
        readonly struct Road
        {
            public readonly Vector3[] points;
            public readonly Bounds bounds;
            public Road(Vector3[] p)
            {
                points=p;
                var box=new Bounds(Flat(p[0]),Vector3.zero);
                for(int j=1;j<p.Length;j++)box.Encapsulate(Flat(p[j]));
                bounds=box;
            }
        }
        readonly struct Span
        {
            public readonly Vector3 a,b;
            public Span(Vector3 from,Vector3 to){a=from;b=to;}
        }

        public Pedestrians(Friday g,Transform run,int seed)
        {
            game=g;
            parent=Studio.Group(run,"Vecindario");
            random=new System.Random(unchecked(seed*31+918721));
#if UNITY_WEBGL
            people=new Resident[7];
#else
            people=new Resident[12];
#endif
            int first=random.Next(12);
            for(int i=0;i<people.Length;i++)people[i]=new Resident((first+i*5)%12);
            foreach(var street in AtlasRoads.Streets)streets.Add(new Road(street));
            foreach(var road in g.town.roads)
                if(road!=null&&road.points!=null&&road.points.Length>1)streets.Add(new Road(road.points));
            // Follow the accessible apron in front of counters and stalls.
            // Every proposed step is still tested against the built scene.
            foreach(var centre in Town.Sites){
                var path=new Vector3[10];
                for(int j=0;j<9;j++){
                    float a=2*PI*j/9;
                    path[j]=centre+new Vector3(Sin(a)*5.14f,0,Cos(a)*4.72f-.55f);
                }
                path[9]=path[0];
                streets.Add(new Road(path));
                streets.Add(new Road(new[]{centre+new Vector3(-9,0,-2.62f),centre+new Vector3(9,0,-2.62f)}));
            }
            streets.Add(new Road(new[]{new Vector3(-10.43f,0,-1.56f),new Vector3(-5.4f,0,-7.2f),
                new Vector3(-5.82f,0,-32.53f)}));
            streets.Add(new Road(new[]{new Vector3(-13.26f,0,17.43f),new Vector3(-7.3f,0,6.2f),
                new Vector3(-4.65f,0,-3.8f),new Vector3(-1.6f,0,-14.8f)}));
        }

        void RoadsAroundPlayer()
        {
            sector=Flat(playerAt);
            nearby.Clear();local.Clear();
            foreach(var road in streets){
                if(road.bounds.SqrDistance(sector)>92*92)continue;
                var v=road.points;
                for(int k=1;k<v.Length;k++){
                    var a=Flat(v[k-1]);var b=Flat(v[k]);
                    var d=b-a;
                    if(d.sqrMagnitude<.49f)continue;
                    float t=Clamp01(Vector3.Dot(sector-a,d)/d.sqrMagnitude);
                    float radius=(a+d*t-sector).sqrMagnitude;
                    if(radius>92*92)continue;
                    var span=new Span(a,b);
                    local.Add(span);
                    if(radius<29*29)nearby.Add(span);
                }
            }
        }

        static bool Floor(ref Vector3 p,bool initial)
        {
            float lift=initial?1100:p.y+1.6f;
            var at=new Vector3(p.x,lift,p.z);
            if(!Physics.Raycast(at,Vector3.down,out var hit,initial?2200:3.24f,Ground,Query)
                ||hit.normal.y<.77f)return false;
            p.y=hit.point.y+.006f;
            return true;
        }
        static bool Free(Vector3 p)=>!Physics.CheckCapsule(p+Low,p+High,Radius,Obstacles,Query);

        static bool Clear(Vector3 p,Vector3 direction,float length)
        {
            Vector3 end=p+direction*length;
            if(!Floor(ref end,false)||Abs(end.y-p.y)>.16f+.48f*length)return false;
            Vector3 delta=end-p;
            return !Physics.CapsuleCast(p+Low,p+High,Radius,delta.normalized,delta.magnitude,Obstacles,Query)
                &&Free(end);
        }

        bool Arrange(Resident r,Vector3 a,Vector3 b,Vector3 at,bool opening)
        {
            var d=b-a;d.y=0;
            if(d.sqrMagnitude<.49f)return false;
            d.Normalize();
            float distance=DistanceSquared(at,playerAt);
            if(distance<18||distance>62*62)return false;
            if(!opening && distance<32*32 && Visible(at))return false;
            foreach(var other in people)
                if(other.active&&DistanceSquared(at,other.position)<5.4f)return false;
            if(!Floor(ref at,true)||!Free(at)||!Clear(at,d,1.35f))return false;
            r.active=true;r.start=Flat(a);r.goal=Flat(b);r.position=at;
            r.attention=0;r.facing=d;r.velocity=d*.76f;r.target=r.velocity;
            r.thinkTime=0;r.poseTime=.08f;r.look=0;r.pause=0;r.alarm=0;r.blocked=0;
            r.lane=Range(.18f,.76f);r.pace=Range(.94f,1.52f);
            r.nextCheck=age+Range(4,17);
            if(r.model==null)r.model=new Walker(parent,r.appearance);
            r.model.root.SetPositionAndRotation(at,Quaternion.LookRotation(d));
            r.model.root.gameObject.SetActive(true);
            r.model.Look=0;
            Count++;
            return true;
        }

        bool Place(Resident r,bool opening)
        {
            if(opening && DistanceSquared(playerAt,Town.Sites[0])<196){
                // Moving across, not towards the entry camera. These are also
                // valid local street vertices if a destination is obstructed.
                if(Count==0 && Arrange(r,new Vector3(-4.65f,0,-3.8f),new Vector3(-7.3f,0,6.2f),new Vector3(-5.9f,0,-1.93f),true))return true;
                if(Count==1 && Arrange(r,new Vector3(-5.82f,0,-32.53f),new Vector3(-5.4f,0,-7.2f),new Vector3(-5.9f,0,-18.45f),true))return true;
                if(Count==2 && Arrange(r,new Vector3(-13.26f,0,17.43f),new Vector3(-10.43f,0,-1.56f),new Vector3(-11.1f,0,1.8f),true))return true;
            }
            for(int i=0;i<15;i++){
                var pool=nearby.Count>0 && (i<7||Count<3)?nearby:local;
                if(pool.Count==0)return false;
                var span=pool[random.Next(pool.Count)];
                bool reverse=random.Next(2)==0;
                var a=reverse?span.b:span.a;var b=reverse?span.a:span.b;
                Vector3 v=b-a;
                float length=v.magnitude;
                Vector3 forward=v/length;
                float here=Clamp(Vector3.Dot(playerAt-a,forward),0,length);
                float from=Clamp(here+Range(-31,31),.06f*length,.93f*length);
                if(length<43)from=Range(.08f,.91f)*length;
                var q=a+forward*from+Right(forward)*Range(.06f,.68f);
                if(Arrange(r,a,b,q,opening))return true;
            }
            return false;
        }

        bool Visible(Vector3 at)
        {
            var ray=Flat(at-game.cam.transform.position);
            return Vector3.Dot(ray.normalized,Flat(game.cam.transform.forward).normalized)>.25f;
        }

        void Reverse(Resident r)
        {
            var p=r.start;r.start=r.goal;r.goal=p;
            r.lane=Range(.08f,.44f);
        }

        // Join contiguous street segments or take a nearby turn. Exact matches
        // get priority, but allow for slightly different cartographic endpoints.
        void Junction(Resident r)
        {
            Vector3 current=(r.goal-r.start).normalized;
            Vector3 joint=r.goal;
            float best=-10;
            Vector3 next=r.start;
            foreach(var edge in local){
                float a=(edge.a-joint).sqrMagnitude,b=(edge.b-joint).sqrMagnitude;
                float gap=Min(a,b);
                if(gap>1.8f)continue;
                Vector3 target=a<b?edge.b:edge.a;
                Vector3 onward=target-joint;
                if(onward.sqrMagnitude<.75f)continue;
                float forward=Vector3.Dot(onward.normalized,current);
                float score=forward+Range(0,1.42f)-.41f*gap;
                if(forward<-.82f || score<=best)continue;
                best=score;next=target;
            }
            if(best<=-10){
                r.pause=Range(.36f,1.29f);
                Reverse(r);
            }else{
                r.start=joint;r.goal=next;
                if(random.Next(8)==0)r.pause=Range(.55f,1.96f);
            }
        }

        public void Alert(Vector3 source,float radius=10f)
        {
            if(radius<=0)return;
            foreach(var person in people){
                if(!person.active||DistanceSquared(source,person.position)>radius*radius)continue;
                person.threat=Flat(source);
                if(Vector3.Dot(person.goal-person.start,Flat(person.position-source))<0)Reverse(person);
                person.pause=0;
                person.alarm=Max(person.alarm,Range(1.7f,3.8f));
                person.thinkTime=0;
            }
        }

        void Plan(Resident r)
        {
            var p=Flat(r.position);
            Vector3 axis=(r.goal-r.start).normalized;
            float remaining=Vector3.Dot(r.goal-p,axis);
            if(remaining<.52f){
                Junction(r);axis=(r.goal-r.start).normalized;
                remaining=Vector3.Dot(r.goal-p,axis);
            }
            float side=Vector3.Dot(p-r.start,Right(axis));
            float lane=r.lane*InverseLerp(.4f,2.4f,remaining);
            var preferred=axis+Right(axis)*Clamp((lane-side)*.84f,-1.23f,1.23f);
            float wanted=r.pace*(.98f+.045f*Sin(age*1.19f+r.appearance));
            var away=Flat(r.position-playerAt);
            float dist=away.magnitude;
            r.look=0;
            if(dist<5.4f){
                float angle=Vector3.SignedAngle(r.facing,-away,Vector3.up);
                if(Abs(angle)<113)r.look=Clamp(angle,-48,48);
            }
            if(dist<2.77f){
                var right=Right(r.facing);
                float evade=Vector3.Dot(right,away)<-.11f?-1:1;
                float proximity=1-InverseLerp(.36f,2.77f,dist);
                preferred+=right*(evade*1.17f*proximity)+away.normalized*proximity*1.09f;
                if(dist<1.5f)wanted*=1.28f;
            }
            foreach(var other in people){
                if(other==r||!other.active)continue;
                var separation=Flat(r.position-other.position);
                float sq=separation.sqrMagnitude;
                if(sq>4)continue;
                float proximity=1-Clamp01(Sqrt(sq)/2);
                preferred+=separation.normalized*(1.14f*proximity);
                if(Vector3.Dot(separation,r.facing)<0){
                    preferred+=Right(r.facing)*(.98f*proximity);
                    wanted*=1-.56f*proximity;
                }
                if(dist>5&&sq>1.14f)r.look=Clamp(Vector3.SignedAngle(r.facing,-separation,Vector3.up),-38,38);
            }
            if(r.alarm>.02f){
                preferred+=.78f*(p-r.threat).normalized;
                wanted=Lerp(wanted,3.28f,Clamp01(r.alarm));
                r.look*=.38f;
            }else if(age>r.nextCheck){
                r.nextCheck=age+Range(12,33);
                if(dist>3.9f)r.pause=Range(.6f,2.72f);
            }
            if(r.pause>0 && dist>1.8f && r.alarm<=0){
                r.target=Vector3.zero;
                return;
            }
            var direction=preferred.sqrMagnitude<.001f?axis:preferred.normalized;
            float clearance=Clamp(.56f+wanted*.45f,.85f,1.61f);
            if(!Clear(r.position,direction,clearance)){
                // Try progressively wider, walkable arcs before turning around.
                bool free=false;
                float sideStep=side>.18f?-1:1;
                for(int j=0;j<4;j++){
                    float angle=sideStep*(j<2?42:78)*(j%2==0?1:-1);
                    var candidate=Quaternion.Euler(0,angle,0)*direction;
                    if(!Clear(r.position,candidate,clearance))continue;
                    direction=candidate;
                    wanted*=.74f;
                    free=true;
                    break;
                }
                if(!free){
                    Reverse(r);r.target=Vector3.zero;
                    r.pause=.35f;
                    return;
                }
            }
            r.target=direction*wanted;
        }

        void Advance(Resident r,float dt,float range)
        {
            r.alarm=Max(0,r.alarm-dt);
            r.attention=Max(0,r.attention-dt);
            r.pause=Max(0,r.pause-dt);
            r.thinkTime-=dt;
            if(r.thinkTime<=0){
                Plan(r);
                r.thinkTime=r.alarm>0?.089f:range<13?.125f:range<32?.191f:.28f;
            }
            bool moving=r.target.sqrMagnitude>.0001f;
            Vector3 forward=moving?r.target.normalized:r.facing;
            float angle=Vector3.SignedAngle(r.facing,forward,Vector3.up);
            float rate=r.alarm>0?309:174;
            r.facing=Quaternion.Euler(0,Clamp(angle,-rate*dt,rate*dt),0)*r.facing;
            r.facing=Flat(r.facing).normalized;
            var desired=r.facing*r.target.magnitude*Clamp01(1-Abs(angle)*.0071f);
            r.velocity=Vector3.MoveTowards(r.velocity,desired,dt*(r.alarm>0?6.4f:3.4f));
            var q=r.position+r.velocity*dt;
            if(r.velocity.sqrMagnitude>.0001f){
                bool clear=Floor(ref q,false)&&Abs(q.y-r.position.y)<.2f+.5f*dt*r.velocity.magnitude;
                // Validate the actual step as well as the planned heading,
                // particularly during rapid avoidance changes around a wall.
                if(clear && (Abs(angle)>14||r.alarm>0||dt>.068f))clear=Free(q);
                if(clear){
                    r.position=q;
                    r.blocked=0;
                }else{
                    r.velocity=Vector3.zero;
                    r.thinkTime=0;
                    r.blocked+=dt;
                    if(r.blocked>.2f){Reverse(r);r.blocked=0;}
                }
            }
            r.model.root.SetPositionAndRotation(r.position,Quaternion.LookRotation(r.facing));
            r.poseTime+=dt;
            if(range<13||r.poseTime>=(range<31?.042f:.09f)){
                r.model.Look=r.attention>0?Clamp(Vector3.SignedAngle(r.facing,Flat(r.attentionPoint-r.position),Vector3.up),-57,57):r.look;
                r.model.Animate(r.poseTime,r.velocity);
                r.poseTime=0;
            }
        }

        public void Tick(float dt)
        {
            if(!parent||!game.player||dt<=0)return;
            dt=Min(dt,.084f);
            age+=dt;
            playerAt=game.player.position;
            if(!started||DistanceSquared(playerAt,sector)>16*16)RoadsAroundPlayer();
            foreach(var r in people){
                if(!r.active)continue;
                float square=DistanceSquared(r.position,playerAt);
                if(square>91*91 || (square>57*57&&!Visible(r.position))){
                    r.active=false;
                    r.model.root.gameObject.SetActive(false);
                    Count--;
                }else Advance(r,dt,Sqrt(square));
            }
            // Amortise mesh creation over the first second, then recycle
            // inactive residents outside the camera rather than respawn in view.
            spawnDelay-=dt;
            if(Count<people.Length && spawnDelay<=0){
                int amount=!started?3:1;
                for(int i=0;i<people.Length&&amount>0;i++){
                    var r=people[cursor++%people.Length];
                    if(r.active)continue;
                    if(Place(r,!started))amount--;
                }
                spawnDelay=age<1.4f?.078f:.24f;
            }
            started=true;
        }
    }
}
