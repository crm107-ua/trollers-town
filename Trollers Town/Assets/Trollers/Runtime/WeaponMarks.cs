using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    // One world-space batch for the whole match. No colliders, simulated
    // projectiles, network commands or per-impact GameObjects are created.
    public sealed class WeaponMarks : MonoBehaviour
    {
        const int Capacity=144,Particles=192;
        struct Stamp
        {
            public Vector3 point,x,y,facade;
            public Color32 tone;
            public int tile;
        }
        struct Puff
        {
            public Vector3 start,velocity;
            public float duration,age,radius,length,gravity,spread,angle,spin;
            public int tile;
            public Color color;
            public bool streak;
        }
        readonly Stamp[] history=new Stamp[Capacity];
        readonly Puff[] motes=new Puff[Particles];
        readonly List<Vector3> pos=new List<Vector3>((Capacity+Particles)*4);
        readonly List<int> tri=new List<int>((Capacity+Particles)*6);
        readonly List<Color32> colors=new List<Color32>((Capacity+Particles)*4);
        readonly List<Vector2> uv=new List<Vector2>((Capacity+Particles)*4);
        readonly List<Vector3> facade=new List<Vector3>((Capacity+Particles)*4);
        int next,index;
        Camera eye;
        Material ink;
        Mesh mesh;
        Texture2D atlas;
        Light glow;
        float pulse,power;
        bool dirty;
        uint state=218903;
        float Unit()
        {
            state^=state<<13;state^=state>>17;state^=state<<5;
            return (state&65535)/65535f;
        }
        float R(float a,float b)=>Lerp(a,b,Unit());
        static readonly float[] force={.77f,1.42f,.66f,1.26f,1};
        static readonly Color ash=new Color(.64f,.56f,.48f),silver=new Color(.44f,.49f,.52f),
            bark=new Color(.63f,.371f,.166f),hot=new Color(1,.51f,.125f),
            cloud=new Color(.76f,.79f,.84f,.34f);
        public static WeaponMarks Create(Transform run,Camera view)
        {
            var obj=Studio.Group(run,"Huellas · superficie").gameObject;
            var fx=obj.AddComponent<WeaponMarks>();
            fx.eye=view;
            var shader=Resources.Load<Shader>("Huellas");
            if(!shader||!shader.isSupported)return fx;
            fx.mesh=new Mesh{name="Huellas y partículas"};
            fx.mesh.MarkDynamic();
            fx.atlas=fx.Texture();
            fx.ink=new Material(shader){name="Huellas · calle",mainTexture=fx.atlas};
            obj.AddComponent<MeshFilter>().sharedMesh=fx.mesh;
            var renderer=obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=fx.ink;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            return fx;
        }
        void OnDestroy()
        {
            if(mesh)Destroy(mesh);
            if(ink)Destroy(ink);
            if(atlas)Destroy(atlas);
        }
        Texture2D Texture()
        {
            const int side=64,size=side*4;
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,true){
                name="Desconchones · escamas y nube",wrapMode=TextureWrapMode.Clamp,
                filterMode=FilterMode.Trilinear,anisoLevel=4
            };
            var pixels=new Color32[size*size];
            for(int id=0;id<16;id++)for(int y=0;y<side;y++)for(int x=0;x<side;x++){
                float u=(x+.5f)*2/side-1,v=(y+.5f)*2/side-1;
                float r=Sqrt(u*u+v*v);
                if(r>.985f)continue;
                float grain=Unit(),a=Atan2(v,u);
                float p=PerlinNoise(id*3+x*.125f,y*.114f);
                float m=p*.6f+grain*.4f;
                Color c=Color.white;
                if(id<6){
                    // Fractured dark core, bevel on the exposed substrate,
                    // rays and spall. Wood has longer grooves in the grain.
                    float d=r*(1+.13f*Sin(a*5+id)+.085f*Cos(a*13)+.29f*(m-.5f));
                    if(id==4)d=Sqrt(u*u*2.7f+v*v*.63f)+.063f*Sin(u*31);
                    float gouge=Clamp01((.271f-d)*22);
                    float rim=Clamp01(1-Abs(d-.34f)*7);
                    float scratch=Pow(Abs(Sin(a*(4+id)+2*p)),24)*Clamp01(1-r);
                    float bevel=Clamp01(.34f+.77f*v*.97f-.21f*u);
                    float b=.25f+.45f*m+bevel*.46f;
                    if(id==3)b=.38f+.5f*bevel+.29f*grain;
                    if(id==5)b*=.7f;
                    c=Color.Lerp(new Color(b,b*.973f,b*.905f),new Color(.072f,.058f,.047f),gouge);
                    c.a=Clamp01(gouge+rim+scratch*2.1f+.49f*(1-r)*(m+.25f));
                    if(scratch>.093f&&r>.44f)c*=new Color(.32f,.27f,.25f,1);
                }else if(id==6||id==7){
                    float amount=Clamp01(1.11f-r-.16f*Sin(3*a)-.19f*Cos(5*a));
                    float b=.58f+.4f*grain+.31f*v;
                    c=new Color(b,b,b,Clamp01(amount*9));
                }else if(id==8||id==15){
                    float d=Clamp01(1-r+(p-.5f)*.39f+.082f*Sin(5*a));
                    if(id==8){
                        // Fold several scales of noise into a soft turbulent
                        // edge. Tile 15 remains smooth for fountain droplets.
                        float curl=PerlinNoise(4+u*1.89f+p,7+v*1.67f+.21f*Sin(u*7));
                        float detail=PerlinNoise(11+u*5.7f+curl,20+v*5.7f);
                        d=Clamp01(1-r*r+(curl-.63f)*.65f+(p-.5f)*.32f);
                        c.a=d*d*Clamp01(.11f+.76f*curl+.47f*detail)*Clamp01((1-r)*4);
                    }else c.a=d*d*(.64f+p*.47f);
                }else if(id==9||id==13){
                    c.a=Pow(1-r*r,1.6f);
                }else if(id==10||id==14){
                    float x1=Pow(Abs(Cos(3*a+.16f*Sin(7*a))),7);
                    c.a=Clamp01(Pow(1-r,2.4f)+x1*(1-r)*.49f);
                }else{
                    c.a=Clamp01((1-r)*14);
                    c*=new Color(.84f+.42f*u,.76f+.28f*u,.64f+.31f*u,1);
                }
                c.a*=Clamp01((.969f-r)*14);
                pixels[(id/4*side+y)*size+id%4*side+x]=c;
            }
            tex.SetPixels32(pixels);tex.Apply(true,true);return tex;
        }

        // The baked city uses sector [4] for building collision. Ground
        // swatches are ten higher than their material number (Town.Flush).
        // Street props use the dimensions authored in Town and PlacaIbi.
        internal static int Surface(Collider col)
        {
            if(col.name.StartsWith("La Palla · ",System.StringComparison.Ordinal))return 1;
            if(col.name.StartsWith("Quiosc · ",System.StringComparison.Ordinal))return 4;
            if(col.gameObject.layer==8){
                string key=col.name;
                if(key.EndsWith("[58]"))return 6;
                if(key.EndsWith("[26]")||key.EndsWith("[33]"))return 2;
                if(key.EndsWith("[29]")||key.EndsWith("[30]")||key.EndsWith("[31]"))return 1;
                return 5;
            }
            if(col is BoxCollider box){
                Vector3 q=box.size;
                bool Nearly(float a,float b)=>Abs(a-b)<.008f;
                if(Nearly(q.y,3.04f)&&q.x<.6f||Nearly(q.x,2.04f)&&Nearly(q.z,.58f))return 4;
                if(Nearly(q.y,4)&&Nearly(q.x,.2f)||Nearly(q.x,.46f)&&Nearly(q.y,.74f)||
                   Nearly(q.x,1.62f)&&Nearly(q.z,.38f)||Nearly(q.x,.63f)&&Nearly(q.y,1.6f))return 3;
                if(Nearly(q.x,.71f)&&Nearly(q.y,.49f))return 1;
            }
            return 0;
        }

        void Emit(int tile,Vector3 start,Vector3 velocity,float radius,float length,
                  float duration,Color tint,float gravity=0,float spread=0,bool streak=false)
        {
            motes[index]=new Puff{tile=tile,start=start,velocity=velocity,radius=radius,
                length=length,duration=duration,color=tint,gravity=gravity,spread=spread,
                angle=Unit()*PI*2,spin=R(-6,6),streak=streak};
            index=(index+1)%Particles;
            dirty=true;
        }

        internal void Impact(RaycastHit hit,Vector3 travel,int gun,int surface,bool flash)
        {
            if(!mesh)return;
            var n=hit.normal;
            var axis=Vector3.Cross(n,Abs(n.y)<.96f?Vector3.up:Vector3.forward).normalized;
            var vertical=Vector3.Cross(n,axis);
            float weight=force[gun];
            Vector3 p=hit.point+n*.006f;
            if(surface==6){
                var mist=new Color(.65f,.91f,1,.73f);
                for(int j=0;j<13;j++){
                    var drop=n*R(.47f,2.77f)+axis*R(-.68f,.68f)+vertical*R(-.68f,.68f);
                    Emit(15,p,drop,.014f,.036f,R(.24f,.56f),mist,9.81f,.46f,true);
                }
                Emit(8,p,n*.36f,.063f,.084f,.41f,mist,0,3.8f);
                return;
            }
            float radius=R(.051f,.073f)*weight;
            float spin=surface==4?R(-.25f,.25f):R(0,PI*2);
            var x=axis*Cos(spin)+vertical*Sin(spin);
            var y=Vector3.Cross(n,x);
            var color=surface==0?new Color(.91f,.83f,.73f):surface==1?ash:surface==2?silver:
                surface==3?new Color(.76f,.81f,.86f):surface==4?bark:new Color(.46f,.34f,.23f);
            // Narrow poles and benches have approximate collision bounds.
            // Emit chips on them without leaving a floating square in space.
            bool fixedSurface=hit.collider is MeshCollider||hit.collider is BoxCollider box&&
                (surface==1||box.size.x>3&&box.size.z>3);
            Vector3 relief=Vector3.zero;
            if(fixedSurface&&!hit.rigidbody){
                for(int s=0;s<4;s++){
                    Vector3 off=(s<2?x:y)*(s%2==0?radius:-radius);
                    if(!hit.collider.Raycast(new Ray(p+off+n*.034f,-n),out var edge,.051f)
                         ||Vector3.Dot(edge.normal,n)<.98f||Abs(edge.distance-.04f)>.009f)radius*=.68f;
                }
                // Only the cadastral wall mesh [4] has a second, visual
                // skin. The inset panels and frames in FacadeRelief extend
                // about 6 to 17 centimetres out from the physical footprint.
                // Keep the footprint as our anchor, even at grazing angles.
                if(surface==0&&Abs(n.y)<.05f&&hit.collider is MeshCollider wall&&wall.sharedMesh&&
                    wall.sharedMesh.name.EndsWith("[4]",System.StringComparison.Ordinal)){
                    float front=.169f;
                    if(Physics.Raycast(p,n,out var obstruction,front+.014f,257,QueryTriggerInteraction.Ignore))
                        front=Max(0,obstruction.distance-.014f);
                    relief=n*front;
                }
                history[next]=new Stamp{point=p,x=x*radius,y=y*radius*R(.87f,1.18f),
                    tone=color,tile=surface,facade=relief};
                next=(next+1)%Capacity;
            }
            // Start the plume in front of raised facade trim.
            Vector3 source=p+relief*.85f;
            Vector3 reflected=Vector3.Reflect(travel,n);
            int count=RoundToInt(7*weight)+(gun==1?4:0);
            for(int j=0;j<count;j++){
                var d=n*R(.48f,1.72f)+axis*R(-1.32f,1.32f)+vertical*R(-1.32f,1.32f);
                float r=R(.003f,.014f)*weight;
                if(surface==3&&flash){
                    Emit(9,p,(d+reflected)*2.34f,r*.35f,r*5.7f,R(.093f,.236f),hot,7,0,true);
                }else{
                    Emit(surface==4?7:6,p,d*weight,r,surface==4?r*3.4f:r*1.17f,R(.16f,.48f),color,9.81f);
                }
            }
            int clouds=surface==3?3:gun==1?7:5;
            for(int j=0;j<clouds;j++){
                var v=n*R(.36f,1.14f)+Vector3.up*R(.12f,.58f)+axis*R(-.65f,.65f)+vertical*R(-.33f,.33f);
                var dust=Color.Lerp(color,cloud,R(.13f,.61f));
                dust.a=surface==3?.29f:j==0?.64f:.45f;
                float r=R(.075f,.132f)*Sqrt(weight);
                Emit(8,source,v,r,r*1.21f,j==0?.24f:R(.61f,1.14f),dust,0,3.6f);
            }
            if(flash&&surface!=5)Emit(10,p,n*.62f,.099f*weight,.115f*weight,.063f,hot);
        }

        // A brief compression of dust and loose fibres, with no persistent
        // geometry on animated models or additional collision processing.
        internal void Contact(Vector3 point,Vector3 direction,int gun,bool infected)
        {
            if(!mesh)return;
            var side=Vector3.Cross(Vector3.up,direction).normalized;
            var tone=infected?new Color(.47f,.36f,.25f):new Color(.56f,.58f,.64f);
            float scale=Sqrt(force[gun]);
            for(int i=0;i<8;i++){
                var v=-direction*R(.25f,1.8f)+Vector3.up*R(-.62f,1.6f)+side*R(-1.43f,1.43f);
                var tint=Color.Lerp(tone,new Color(.12f,.105f,.084f),R(.06f,.78f));
                Emit(7,point,v*scale,.005f*scale,R(.011f,.027f)*scale,R(.13f,.35f),tint,8.4f,0,true);
            }
            for(int i=0;i<4;i++){
                var v=-direction*R(.26f,.89f)+Vector3.up*R(-.32f,.58f)+side*R(-.71f,.71f);
                var dust=Color.Lerp(tone,cloud,i*.23f);
                dust.a=i==0?.69f:.46f;
                Emit(8,point,v,.085f*scale,.11f*scale,R(.28f,.61f),dust,0,2.38f);
            }
        }

        internal void Launch(int gun,Vector3 muzzle,Vector3 direction,Vector3 finish,bool local,bool flash,bool scope)
        {
            if(!mesh||!eye)return;
            float weight=force[gun];
            Vector3 right=Vector3.Cross(Vector3.up,direction).normalized;
            if(!scope){
                int wisps=gun==1?5:gun==2?2:3;
                for(int j=0;j<wisps;j++){
                    var v=direction*R(.43f,1.67f)+Vector3.up*R(.24f,.56f)+right*R(-.33f,.33f);
                    float r=R(.034f,.062f)*weight;
                    var tint=cloud;
                    tint.a=local?.255f:.37f;
                    Emit(8,muzzle+direction*(.041f*j),v,r,r*1.39f,R(.41f,.84f),tint,0,3.3f);
                }
                if(flash){
                    float size=.123f*weight;
                    Emit(14,muzzle,direction*.084f,size,size,.068f,new Color(1,.54f,.195f,.84f));
                    if(gun==1)Emit(10,muzzle+right*.041f,direction*.094f,size,size,.056f,hot);
                    for(int i=0;i<3;i++){
                        var d=direction*R(1.7f,3.8f)+Vector3.up*R(-.74f,.79f)+right*R(-1,1);
                        Emit(9,muzzle,d,.002f,.021f,.086f,hot,0,0,true);
                    }
                }
            }
            Vector3 travel=finish-muzzle;
            if(flash&&travel.sqrMagnitude>3&&!scope){
                // A short, faint light streak stops before the contact point.
                float reach=Min(travel.magnitude,17);
                var dir=travel.normalized;
                Emit(13,muzzle+dir*(reach*.54f),dir*(reach*1.1f),.006f*weight,
                    reach*.342f,.055f,new Color(1,.68f,.27f,.32f),0,0,true);
            }
            if(flash&&local){
                if(!glow){
                    glow=Studio.Group(transform,"Reflejo de disparo").gameObject.AddComponent<Light>();
                    glow.type=LightType.Point;glow.shadows=LightShadows.None;
                    glow.color=new Color(1,.57f,.227f);
                    glow.cullingMask=eye.cullingMask;
                }
                glow.transform.position=muzzle-direction*.063f;
                glow.range=2.26f*weight;
                power=1.86f*weight;pulse=.072f;
            }
        }

        void Quad(Vector3 p,Vector3 x,Vector3 y,Color32 tone,int tile,Vector3 depth=default)
        {
            int k=pos.Count;
            facade.Add(depth);facade.Add(depth);facade.Add(depth);facade.Add(depth);
            pos.Add(p-x-y);pos.Add(p+x-y);pos.Add(p+x+y);pos.Add(p-x+y);
            float a=tile%4*.25f+.003f,b=tile/4*.25f+.003f;
            uv.Add(new Vector2(a,b));uv.Add(new Vector2(a+.244f,b));
            uv.Add(new Vector2(a+.244f,b+.244f));uv.Add(new Vector2(a,b+.244f));
            colors.Add(tone);colors.Add(tone);colors.Add(tone);colors.Add(tone);
            tri.Add(k);tri.Add(k+1);tri.Add(k+2);tri.Add(k);tri.Add(k+2);tri.Add(k+3);
        }

        void LateUpdate()
        {
            if(!mesh||!eye)return;
            float dt=Min(Time.deltaTime,.083f);
            if(glow){
                glow.enabled=pulse>0;
                if(glow.enabled)glow.intensity=power*Pow(pulse/.072f,2);
                pulse=Max(0,pulse-dt);
            }
            if(!dirty)return;
            pos.Clear();uv.Clear();colors.Clear();tri.Clear();facade.Clear();
            dirty=false;
            foreach(var q in history)if(q.tone.a>0)Quad(q.point,q.x,q.y,q.tone,q.tile,q.facade);
            var view=eye.transform;
            var up=view.up;var right=view.right;var front=view.forward;
            for(int j=0;j<motes.Length;j++){
                ref Puff q=ref motes[j];
                if(q.age>=q.duration)continue;
                float age=q.age,t=age/q.duration;
                q.age+=dt;dirty=true;
                var p=q.start+q.velocity*age-Vector3.up*(.5f*q.gravity*age*age);
                float size=1+t*q.spread;
                var c=q.color;c.a*=1-t*t;
                if(q.tile==8){
                    // Slow the expanding plume while buoyancy and a sideways
                    // curl take over. Ease out opacity as the vapour thins.
                    float drift=age/(1+1.36f*age);
                    p=q.start+q.velocity*drift+Vector3.up*(age*age*.22f)
                        +new Vector3(Sin(q.angle+age*4),0,Cos(q.angle+age*3))*age*.104f;
                    size=1+t*(1.72f-.72f*t)*q.spread;
                    c.a*=1-.76f*t;
                    c.a*=Clamp01(((p-view.position).sqrMagnitude-.028f)*5.8f);
                }
                float a=q.angle+q.spin*age*(q.tile==8?.33f:1);
                var axis=q.streak?Vector3.Cross(q.velocity,front).normalized:right*Cos(a)+up*Sin(a);
                var span=q.streak?q.velocity.normalized:Vector3.Cross(front,axis);
                Quad(p,axis*q.radius*size,span*q.length*size,c,q.tile);
            }
            mesh.Clear();
            if(pos.Count==0)return;
            mesh.SetVertices(pos);mesh.SetColors(colors);mesh.SetUVs(0,uv);mesh.SetUVs(1,facade);mesh.SetTriangles(tri,0);
        }
    }
}
