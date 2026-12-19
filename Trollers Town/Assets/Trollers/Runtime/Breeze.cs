using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static TT.Studio;
using Object = UnityEngine.Object;

namespace TT
{
    // Geometry is in world metres. Jets, cloth and foliage share three dynamic
    // meshes, so the number of particle systems never grows with the map.
    public sealed partial class Breeze : IDisposable
    {
        const float Tau = Mathf.PI * 2;
        static readonly Vector3 Up = Vector3.up;
        static readonly Vector3 East = Vector3.right;
        static readonly Vector3 South = Vector3.forward;
        readonly Transform root;
        readonly List<Vector3> trees, taps, faces;
        readonly List<Jet> jets = new List<Jet>();
        readonly List<Vector3> near = new List<Vector3>(48);
        readonly List<Vector3> lines = new List<Vector3>();
        readonly List<Mesh> owned = new List<Mesh>();
        readonly AudioSource wind, stream;
        readonly Texture2D swatches;
        readonly Material lit, bright;
        readonly Batch water, cloth, litter;
        readonly Vector3[] leaves = new Vector3[72];
        readonly System.Random random = new System.Random(3487);
        float time, distance, gust, check, ground, targetGround;
        Vector3 last;
        const int N = 16;
        struct Jet
        {
            public Vector3 start, end;
            public float rise;
        }

        sealed class Batch
        {
            readonly List<Vector3> vertices = new List<Vector3>();
            readonly List<int> indices = new List<int>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly Mesh mesh;
            public Batch(Breeze owner, string name, Material material, bool dynamic)
            {
                var obj = Group(owner.root,name).gameObject;
                mesh = new Mesh { name=name, indexFormat=IndexFormat.UInt32 };
                if (dynamic) mesh.MarkDynamic();
                owner.owned.Add(mesh);
                obj.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = obj.AddComponent<MeshRenderer>();
                r.sharedMaterial = material;
                r.lightProbeUsage = LightProbeUsage.Off;
                if(dynamic) r.shadowCastingMode = ShadowCastingMode.Off;
            }
            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color)
            {
                int i = vertices.Count;
                vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
                var swatch = new Vector2((color+.5f)/N,.5f);
                uv.Add(swatch); uv.Add(swatch); uv.Add(swatch); uv.Add(swatch);
                indices.Add(i); indices.Add(i+1); indices.Add(i+2);
                indices.Add(i); indices.Add(i+2); indices.Add(i+3);
            }
            public void Beam(Vector3 a,Vector3 b,Vector3 side,int color)
                => Quad(a-side,a+side,b+side,b-side,color);

            public void Flush(bool normals=true)
            {
                mesh.Clear();
                if (vertices.Count==0) return;
                mesh.SetVertices(vertices); mesh.SetUVs(0,uv);
                mesh.SetTriangles(indices,0);
                if(normals) mesh.RecalculateNormals();
                vertices.Clear(); indices.Clear(); uv.Clear();
            }
        }

        public Breeze(Transform parent,List<Vector3> decorative,List<Vector3> trees,List<Vector3> taps,
                      List<Vector3> faces = null)
        {
            this.trees = trees ?? new List<Vector3>();
            this.taps = taps ?? new List<Vector3>();
            this.faces = faces;
            root = Group(parent,"Ibi · Aigua i vent");
            string[] colors = {
                "9E8370","C7AB8F","E9D1AB","62B5B0", // limestone, pool
                "544338","476540","6C873C","A8AC57", // twigs and foliage
                "CE6E39","DDA732","CA3735","248D94", // leaves and bunting
                "FAE3A7","79A09F","A0BBB9","D9E7E1"
            };
            swatches = new Texture2D(N,1,TextureFormat.RGBA32,false) { filterMode=FilterMode.Point };
            for(int i=0;i<N;i++) swatches.SetPixel(i,0,Hex(colors[i]));
            swatches.Apply(false,true);
            lit = MaterialFor(false);
            bright = MaterialFor(true);
            InstallFinish(parent);
            water = new Batch(this,"Corriente · Ondas y gotas",bright,true);
            cloth = new Batch(this,"Ráfagas · Banderines",lit,true);
            string[] tints = {
                "496030","687939","94A45D","ABBA72", "6B7F36","8E9C45","B6AD5F","C3CD83",
                "9E843B","C6A257","DABB68","F5D778", "88522D","AC6B38","C58643","DEAE65"
            };
            var tones=Keep(new Texture2D(N,1,TextureFormat.RGBA32,false){filterMode=FilterMode.Point});
            for(int i=0;i<N;i++)tones.SetPixel(i,0,Hex(tints[i]));
            tones.Apply(false,true);
            var tint=Keep(new Material(lit){ name="Ibi · Peciolos y nervios" });
            tint.SetTexture("_BaseMap",tones);
            litter=new Batch(this,"Ráfagas · Hojarasca",tint,true);
            if(decorative != null)
            {
                int main = -1;
                float closest = 70*70;
                for(int i=0;i<decorative.Count;i++)
                {
                    float d = decorative[i].sqrMagnitude;
                    if(d<closest) { closest=d; main=i; }
                }
                for(int i=0;i<decorative.Count;i++) Basin(decorative[i],i==main);
            }
            // Temporary festival bunting across the narrower end of Plaça de
            // la Palla, anchored to two removable poles beside the façades.
            foreach(var tree in this.trees)
            {
                if (!PlaneTree(tree)) continue;
                var a=new Vector3(-6.31f,tree.y,-14.76f);
                var b=new Vector3(7.84f,tree.y,-12.56f);
                foreach(var post in new[]{a,b})
                {
                    var iron=Group(root,"Banderoles",post);
                    Shape(iron,"485953",0,2.7f,0,.082f,5.4f,.082f,2);
                    Shape(iron,"2B4540",0,.44f,0,.177f,.88f,.177f,2);
                    Shape(iron,"B88D45",0,5.412f,0,.178f,.19f,.178f,1);
                    lines.Add(post+Up*5.31f);
                }
                lines.Add(a+Up*5.22f);
                lines.Add(tree+Up*5.36f);
                break;
            }
            var paired = new HashSet<int>();
            int count = this.trees.Count;
            for(int i=0;i<count && lines.Count<140;i++)
            {
                if (paired.Contains(i) || (this.trees[i].sqrMagnitude>75*75 && i%10!=0)) continue;
                var a=this.trees[i];
                float best=17*17;
                int pick=-1;
                for(int j=i+1;j<count;j++)
                {
                    if (paired.Contains(j)) continue;
                    float d=(a-this.trees[j]).sqrMagnitude;
                    if(d<7*7 || d>=best) continue;
                    best=d;pick=j;
                }
                if(pick<0) continue;
                paired.Add(i); paired.Add(pick);
                lines.Add(a+Up*4.27f); lines.Add(this.trees[pick]+Up*4.27f);
            }
            for(int i=0;i<leaves.Length;i++) leaves[i]=new Vector3(Rand()*36,Rand(),Rand()*36);
            wind = Loop(false);
            stream = Loop(true);
        }

        Material MaterialFor(bool luminous)
        {
            var material=new Material(Paint("FFFFFF",luminous));
            material.name=luminous?"Espuma":"Piedra y follaje";
            material.SetTexture("_BaseMap",swatches);
            material.SetFloat("_Cull",0);
            return material;
        }

        static Vector3 Radial(float a) => new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
        float Rand() => (float)random.NextDouble();
        static void Profile(Batch batch,Vector3 center,float aspect,int sides,params Vector3[] profile)
        {
            // Profile keys are radius, elevation and the colour of the following band.
            for(int i=0;i<sides;i++)
            {
                Vector3 a=Radial((i+.5f)*Tau/sides), b=Radial((i+1.5f)*Tau/sides);
                a.z*=aspect; b.z*=aspect;
                for(int j=1;j<profile.Length;j++)
                {
                    var p=profile[j-1];var q=profile[j];
                    batch.Quad(center+a*p.x+Up*p.y,center+a*q.x+Up*q.y,
                               center+b*q.x+Up*q.y,center+b*p.x+Up*p.y,(int)p.z);
                }
            }
        }
        static Vector3 Key(float radius,float y,int mat=1) => new Vector3(radius,y,mat);

        // Silhouette based on Ajuntament d'Ibi, CATLG-11. The elliptical cup,
        // octagonal shaft and fish are hand-modelled here. Dimensions estimated.
        // https://ibi.es/wp-content/uploads/2024/08/CATLG-11.pdf
        void Basin(Vector3 p,bool main)
        {
            float aspect=main?.734f:1;
            float radius=main?2.16f:1.41f;
            var shell=new Batch(this,main?"Plaça de la Palla · Font monumental":"Font de plaça",stone?stone:lit,false);
            Profile(shell,p,aspect,main?96:40,
                Key(radius+.23f,.016f,0),Key(radius+.23f,.146f),Key(radius+.19f,.20f,2),
                Key(radius-.12f,.20f,0),Key(radius-.12f,.26f),Key(radius-.04f,.32f),
                Key(radius-.01f,.56f,0),Key(radius+.03f,.59f,2),Key(radius+.06f,.66f),
                Key(radius+.06f,.76f,2),Key(radius+.01f,.79f,2),Key(radius-.16f,.79f,0),
                Key(radius-.19f,.71f,0),Key(radius-.19f,.64f,3),Key(0,.64f));
            Profile(shell,p,1,8,
                Key(.58f,.635f),Key(.58f,.78f,2),Key(.54f,.85f),Key(.46f,.85f,0),Key(.42f,.94f),
                Key(.42f,1.10f,2),Key(.48f,1.145f),Key(.48f,1.23f,0),Key(.42f,1.27f),Key(.42f,1.74f),
                Key(.49f,1.81f,2),Key(.49f,1.92f,2),Key(.39f,1.92f,0),Key(.39f,2),Key(0,2));
            if(main)
            {
                Profile(shell,p,1,8,
                    Key(.385f,1.995f),Key(.33f,2.52f,0),Key(.38f,2.555f),
                    Key(.36f,2.64f,2),Key(.51f,2.74f),Key(.51f,2.82f,2),
                    Key(.4f,2.87f,2),Key(.29f,2.92f),Key(.29f,3.015f,2),Key(0,3.015f));
                // Small standing stone figure with a draped tunic and ewer.
                var top=Group(root,"Aguadora",p+Up*3.015f);
                top.localRotation=Quaternion.Euler(0,164f,0);
                if(stone){
                    var carvings=new Furniture(this,"Font · Talla y molduras",stone,p,Quaternion.identity);
                    for(int i=0;i<8;i++){
                        float a=i*Tau/8;
                        for(int j=-1;j<=1;j++){
                            Vector3 v=Radial(a+.206f*j);
                            carvings.Rod(1,v*.36f+Up*2,v*.31f+Up*2.52f,.018f,7);
                            carvings.Rod(2,v*.399f+Up*2.686f,v*.424f+Up*2.732f,.031f,7);
                        }
                    }
                    for(int j=0;j<15;j++){
                        Vector3 v=Radial(j*Tau/15);
                        carvings.Rod(j%3==0?1:2,v*.16f+Up*3.025f,v*.119f+Up*3.38f,.017f,6);
                    }
                    carvings.Flush();
                    Profile(shell,p,1,8,Key(.388f,1.995f),Key(.402f,2.01f,2),Key(.402f,2.045f,2),Key(.368f,2.061f));
                    Profile(shell,p,1,8,Key(.336f,2.48f),Key(.365f,2.495f,2),Key(.365f,2.521f,2),Key(.33f,2.529f));
                }
                Profile(shell,top.position,1,10,Key(.166f,0,1),Key(.125f,.365f,2),Key(.111f,.48f),Key(.12f,.553f),Key(0,.595f));
                Shape(top,"DCC8A6",0,.66f,0,.269f,.307f,.19f,1);
                Shape(top,"ECD9BA",0,.865f,-.015f,.18f,.216f,.183f,1);
                Shape(top,"B49775",0,.911f,.019f,.198f,.171f,.173f,1);
                Shape(top,"D4B997",.15f,.661f,-.033f,.079f,.266f,.082f,2,false,false,24);
                Shape(top,"D4B997",-.145f,.615f,-.024f,.078f,.274f,.077f,2,false,false,-14);
                Shape(top,"B89D76",.17f,.537f,-.121f,.191f,.24f,.186f,1);
                Shape(top,"E1CCA8",.17f,.659f,-.121f,.14f,.043f,.14f,2);
            }
            else Shape(root,"668879",p.x,p.y+2.104f,p.z,.305f,.324f,.305f,1);
            for(int i=0;i<4;i++)
            {
                var dir=Radial(i*Tau/4);
                var outlet=Group(root,main?"Pez de bronce":"Caño",p);
                outlet.localRotation=Quaternion.LookRotation(dir);
                if(main)
                {
                    Shape(outlet,"397469",0,1.52f,.451f,.271f,.292f,.419f,1);
                    Shape(outlet,"6F9982",0,1.682f,.453f,.068f,.148f,.219f,1);
                    for(int s=-1;s<=1;s+=2)
                    {
                        Shape(outlet,"315B50",s*.132f,1.495f,.419f,.097f,.18f,.219f,1,false,false,29*s);
                        Shape(outlet,"DBAF60",s*.088f,1.559f,.577f,.055f,.054f,.071f,1);
                    }
                }
                Shape(outlet,"927547",0,1.49f,.527f,.128f,.136f,.319f);
                Shape(outlet,"253B37",0,1.49f,.69f,.091f,.091f,.025f,1);
                if(main && bronze){
                    foreach(var renderer in outlet.GetComponentsInChildren<MeshRenderer>())
                        if(renderer.name!="DBAF60" && renderer.name!="253B37") renderer.sharedMaterial=bronze;
                    var fins=new Furniture(this,"Font · Aletas y branquias",bronze,p,outlet.localRotation);
                    for(int flank=-1;flank<=1;flank+=2){
                        for(int j=0;j<4;j++){
                            float z=.415f+.032f*j;
                            fins.Rod(0,V(flank*.073f,1.63f,z),V(flank*.131f,1.533f,z+.023f),.011f);
                            fins.Rod(0,V(flank*.131f,1.533f,z+.023f),V(flank*.113f,1.446f,z+.018f),.011f);
                        }
                    }
                    for(int j=0;j<7;j++){
                        float z=.378f+j*.029f;
                        fins.Rod(0,V(0,1.632f,z),V(0,1.70f+.06f*Mathf.Sin(j*.54f),z-.045f),.013f);
                    }
                    fins.Flush();
                }
                float r=(radius-.535f)*(i%2==0?1:aspect);
                jets.Add(new Jet{start=p+Up*1.49f+dir*.697f,end=p+dir*r+Up*.653f,rise=main?.33f:.17f});
            }
            shell.Flush();
        }

        // Surface waves grow outwards at constant speed. Highlights travel
        // down a ballistic arc, then fragment into short parabolic splashes.
        void Flow(Vector3 a,Vector3 b,float rise,float phase,bool tap)
        {
            float scale=tap?.35f:1;
            Vector3 tangent=Vector3.Cross(Up,b-a).normalized;
            if(tangent.sqrMagnitude<.1f)tangent=East;
            Vector3 prior=a;
            int segments=tap?10:21;
            for(int i=1;i<=segments;i++)
            {
                float u=i/(float)segments;
                float wave=phase+u*21-time*16;
                Vector3 point=Vector3.Lerp(a,b,u)+Up*((b.y-a.y-rise)*(u*u-u))
                    +tangent*(scale*.012f*Mathf.Sin(wave)*u);
                float width=.0129f*(1+.12f*Mathf.Cos(wave))*Mathf.Sqrt(scale);
                int color=Mathf.Sin(wave)>.54f?15:13;
                water.Beam(prior,point,tangent*width,color);
                water.Beam(prior,point,Vector3.Cross((point-prior).normalized,tangent)*width,14);
                prior=point;
            }
            for(int ring=0;ring<2;ring++)
            {
                float t=Mathf.Repeat(time*1.17f+phase+ring*.5f,1);
                float radius=(.041f+.231f*t)*scale;
                float thickness=(.019f-.016f*t)*scale;
                Vector3 x=East;
                for(int j=1;j<=16;j++)
                {
                    var y=Radial(j*Tau/16);
                    if(t<.68f || j%3!=1)
                        water.Quad(b+x*radius,b+y*radius,b+y*(radius+thickness),b+x*(radius+thickness),ring==0?14:13);
                    x=y;
                }
            }
            for(int j=0;j<10;j++)
            {
                float t=Mathf.Repeat(phase+j*.371f+time*(2.5f+.18f*(j%3)),1);
                var dir=Radial(j*2.39f+phase);
                var drop=b+scale*(dir*(t*.165f)+Up*(t*(1-t)*(.46f+.12f*(j%3))));
                var streak=(dir*.004f+Up*((.5f-t)*.029f))*scale;
                var side=Vector3.Cross(Up,dir)*(.0055f*scale);
                water.Quad(drop-streak,drop+side,drop+streak,drop-side,j%3==1?14:15);
            }
        }

        void Water(Vector3 viewer,float vol)
        {
            float closest=19*19;
            Vector3 soundAt=viewer;
            bool small=false;
            for(int i=0;i<jets.Count;i++)
            {
                var jet=jets[i];
                float d=(viewer-jet.end).sqrMagnitude;
                if(d>56*56) continue;
                Flow(jet.start,jet.end,jet.rise,i*.34f,false);
                if(d>=closest) continue;
                closest=d;soundAt=jet.end;
            }
            for(int i=0;i<taps.Count;i++)
            {
                var axis=faces!=null && faces.Count>i ? faces[i] : East;
                var spout=taps[i]-axis*.39f+Up*1.058f;
                float d=(viewer-spout).sqrMagnitude;
                if(d>24*24) continue;
                Flow(spout,spout-Up*.268f,-.08f,i*.43f,true);
                if(d>=closest) continue;
                closest=d;soundAt=spout;small=true;
            }
            water.Flush(false);
            if(closest<19*19) stream.transform.position=soundAt;
            float aim=vol*(small?.22f:.41f)*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.5f,small?8:19,Mathf.Sqrt(closest))));
            stream.volume=Mathf.MoveTowards(stream.volume,aim,Time.unscaledDeltaTime*2);
        }

        static bool PlaneTree(Vector3 p) => Mathf.Abs(p.x-2.56f)<1.9f && Mathf.Abs(p.z+27.91f)<1.9f;

        void Canopy(Vector3 tree)
        {
            float phase=tree.x*.482f+tree.z*.73f;
            float bend=Mathf.Sin(time*1.7f+phase)+.47f*Mathf.Sin(time*2.8f+phase);
            bool plane=PlaneTree(tree);
            int sprays=plane?40:8;
            float scale=plane?1.66f:1;
            for(int i=0;i<sprays;i++)
            {
                var dir=Radial(i*Tau/sprays+phase);
                var side=Vector3.Cross(Up,dir);
                var start=tree+dir*(plane?2.16f:.46f)
                    +Up*(plane?5.76f+(i%4)*1.17f:3.25f+(i%3)*.42f);
                var tip=start+scale*(dir*((plane?1.58f:1.16f)+.28f*Mathf.Sin(i+phase))+Up*(.32f+.3f*Mathf.Sin(2*i+phase))
                    +East*(.22f*gust*(1+bend)) + Up*(.08f*Mathf.Sin(phase+time*3+i)));
                cloth.Beam(start,tip,Up*.029f,4);
                for(int j=0;j<5;j++)
                {
                    float sign=j%2==0?1:-1;
                    Vector3 middle=Vector3.Lerp(start,tip,.54f+.13f*j);
                    Vector3 end=middle+scale*(side*sign*.378f+dir*.343f+Up*(.157f*Mathf.Sin(time*4.7f+phase+i+j)-.16f));
                    Vector3 half=(middle+end)*.5f;
                    Vector3 radius=(dir*.226f+Up*.081f)*scale;
                    cloth.Quad(middle,half+radius,end,half-radius,5+(i+j)%3);
                }
            }
        }

        void Bunting(Vector3 a,Vector3 b)
        {
            int steps=Mathf.CeilToInt((b-a).magnitude/.89f);
            Vector3 across=Vector3.Cross((b-a).normalized,Up);
            var prior=a;
            for(int i=1;i<=steps;i++)
            {
                float u=i/(float)steps;
                var point=Vector3.Lerp(a,b,u)-Up*(2.72f*u*(1-u));
                cloth.Beam(prior,point,Up*.014f,4);
                var left=Vector3.Lerp(prior,point,.18f);var right=Vector3.Lerp(prior,point,.82f);
                var phase=time*4.4f-i*.93f;
                float tilt=gust*(.55f+.32f*Mathf.Sin(phase)+.13f*Mathf.Sin(phase*2.4f));
                var mid=(left+right)*.5f;
                var hem=mid+across*Mathf.Sin(tilt)*.255f-Up*Mathf.Cos(tilt)*.255f;
                float flap=tilt+.3f*Mathf.Sin(phase-.54f);
                var tip=hem+across*Mathf.Sin(flap)*.255f-Up*Mathf.Cos(flap)*.255f;
                var w=(right-left)*.25f;
                int dye=9+i%4;
                var fold=mid+across*(.047f*Mathf.Sin(phase*.79f));
                var crease=hem+across*(.046f*Mathf.Sin(phase*.79f-.66f));
                cloth.Quad(left,fold,crease,hem-w,dye);
                cloth.Quad(fold,right,hem+w,crease,dye);
                cloth.Quad(hem-w,crease,tip,tip,dye);
                cloth.Quad(crease,hem+w,tip,tip,dye);
                prior=point;
            }
        }

        // A folded blade with a short stem, alternate lobes and a central vein.
        // The small splashes of ochre use the same fixed pool as green leaves.
        static readonly float[] margin={.05f,.52f,.83f,.65f,.98f,.54f,.66f,.31f,0};
        void Leaf(Vector3 p,float phase,float size,int dye,bool lobed)
        {
            Vector3 axis=(Radial(phase)+Up*(.63f*Mathf.Cos(phase*1.3f))).normalized*size;
            Vector3 width=(Radial(phase+1.57f)+Up*Mathf.Sin(phase*1.8f)).normalized*(size*(lobed?.83f:.45f));
            Vector3 bend=Vector3.Cross(axis,width).normalized*size;
            Vector3 mid=p-axis+bend*.215f;
            Vector3 a=mid-width*.05f,b=mid+width*.05f;
            litter.Beam(mid-.52f*axis-bend*.17f,mid,width*.035f,dye);
            for(int j=1;j<margin.Length;j++){
                float r=j*.125f, t=r*2-1;
                float edge=lobed?margin[j]:Mathf.Pow(1-t*t,.73f)*(1.07f-.3f*r);
                Vector3 side=(width+bend*(.16f*Mathf.Sin(phase+t)))*edge;
                Vector3 m=p+axis*t+bend*(t*t*.215f);
                Vector3 left=m-side+bend*edge*.29f,right=m+side+bend*edge*.21f;
                litter.Quad(mid,a,left,m,dye+1);
                litter.Quad(mid,m,right,b,dye+2);
                litter.Beam(mid,m,width*(.043f-.033f*r),dye+3);
                mid=m;a=left;b=right;
            }
        }
        void Debris(Vector3 viewer)
        {
            for(int i=0;i<leaves.Length;i++)
            {
                var seed=leaves[i];
                float phase=seed.x+time*(2.21f+seed.y*3);
                float drift=distance*(.68f+seed.y*.54f);
                float x=Mathf.Repeat(seed.x+drift+Mathf.Sin(phase)*.22f-viewer.x,36)-18;
                float z=Mathf.Repeat(seed.z+drift*.31f+.47f*Mathf.Sin(phase*.5f)-viewer.z,36)-18;
                float cycle=Mathf.Repeat(seed.y-time*(.09f+.015f*(i%4)),1);
                float y=cycle*4.5f+.17f*Mathf.Sin(phase)+.21f;
                float sq=x*x+z*z;
                if(sq<2.25f || sq>225) continue;
                float fade=Mathf.Clamp01((sq-2.25f)*.16f)*Mathf.Clamp01((225-sq)*.016f);
                float size=(.036f+.038f*seed.y)*Mathf.Clamp01(7*cycle)*Mathf.Clamp01(7*(1-cycle))*fade;
                if(size<.005f)continue;
                Leaf(new Vector3(viewer.x+x,y+ground,viewer.z+z),phase,size,(i%4)*4,i%3!=1);
            }
            litter.Flush();
        }

        AudioSource Loop(bool splash)
        {
            const int rate=16000;
            const int len=rate*10;
            var data=new float[len];
            float low=0,high=0,peak=.0001f;
            for(int i=0;i<len;i++)
            {
                float hiss=Rand()*2-1;
                low+=(hiss-low)*(splash?.068f:.0025f);
                high+=(hiss-high)*(splash?.72f:.064f);
                float envelope=.74f+.22f*Mathf.Sin(Tau*i/len*(splash?17:3));
                data[i]=(high-low)*envelope;
            }
            for(int j=0;j<(splash?390:28);j++)
            {
                int start=(int)(Rand()*len);
                float frequency=splash?390+Rand()*1480:78+Rand()*118;
                int period=splash?1350:12800;
                float phase=0;
                for(int i=0;i<period;i++)
                {
                    float u=i/(float)period;
                    phase+=Tau*frequency/rate*(1+u*(splash?.68f:.037f));
                    data[(start+i)%len]+=(splash?.065f:.012f)*Mathf.Sin(phase)*Mathf.Sin(u*Mathf.PI);
                }
            }
            for(int i=0;i<len;i++)
            {
                data[i]*=Mathf.Clamp01(Mathf.Min(i,len-i)/320f);
                peak=Mathf.Max(peak,Mathf.Abs(data[i]));
            }
            for(int i=0;i<len;i++) data[i]*=.68f/peak;
            string name=splash?"Agua · Caños":"Viento · Costeretes";
            var clip=AudioClip.Create(name,len,1,rate,false);
            clip.SetData(data,0);
            var audio=Group(root,name).gameObject.AddComponent<AudioSource>();
            audio.clip=clip; audio.loop=true; audio.dopplerLevel=0; audio.volume=0;
            audio.spatialBlend=splash?.92f:0;
            audio.rolloffMode=AudioRolloffMode.Linear;
            audio.minDistance=2;audio.maxDistance=30;
            audio.Play();
            return audio;
        }

        public void Tick(float dt,Vector3 viewer,float vol,float night01)
        {
            contacts?.Tick(viewer);
            time+=dt;
            gust=.56f+.23f*Mathf.Sin(time*.81f)+.16f*Mathf.Sin(time*1.23f+.31f)+.14f*night01;
            distance+=dt*(.31f+gust*1.58f);
            wind.volume=vol*(.055f+.14f*gust);
            wind.panStereo=.34f*Mathf.Sin(time*.36f);
            wind.pitch=.83f+.21f*gust;
            if((check-=dt)<=0 || (viewer-last).sqrMagnitude>144)
            {
                if (Physics.Raycast(viewer,Vector3.down,out var hit,32,1<<8,QueryTriggerInteraction.Ignore))
                {
                    targetGround=hit.point.y;
                    if ((viewer-last).sqrMagnitude>144) ground=targetGround;
                }
                last=viewer;check=.64f;near.Clear();
                RefreshGroves(viewer);
                for(int i=0;i<trees.Count && near.Count<48;i++)
                    if((trees[i]-viewer).sqrMagnitude<39*39) near.Add(trees[i]);
            }
            ground=Mathf.MoveTowards(ground,targetGround,dt*1.25f);
            if(crowns.Count==0) foreach(var tree in near) Canopy(tree);
            for(int i=0;i<lines.Count;i+=2)
                if((lines[i]-viewer).sqrMagnitude<58*58) Bunting(lines[i],lines[i+1]);
            Debris(viewer);
            cloth.Flush();
            Water(viewer,vol);
        }

        public void Dispose()
        {
            contacts?.Release();
            if(wind) Object.Destroy(wind.clip);
            if(stream) Object.Destroy(stream.clip);
            if(root) Object.Destroy(root.gameObject);
            foreach(var mesh in owned) if(mesh) Object.Destroy(mesh);
            foreach(var item in finishAssets) if(item) Object.Destroy(item);
            if(lit) Object.Destroy(lit);
            if(bright) Object.Destroy(bright);
            if(swatches) Object.Destroy(swatches);
        }
    }
}
