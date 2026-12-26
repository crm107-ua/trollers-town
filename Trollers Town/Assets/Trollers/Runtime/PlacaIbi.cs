using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;
using static TT.Studio;

namespace TT
{
    // Runtime finish for the existing cartographic prefab. Neither the meshes
    // stored on disk nor the colliders involved in navigation are modified.
    public sealed partial class Breeze
    {
        readonly List<Object> finishAssets = new List<Object>();
        readonly Dictionary<int,Material> floors = new Dictionary<int,Material>();
        Shader finish;
        Texture2D weather,asphalt,asphaltN,concrete,concreteN;
        Material stone,bronze,bark;
        readonly Material[][] species=new Material[3][];
        readonly List<MeshRenderer> foliagePool=new List<MeshRenderer>();
        readonly List<int> currentSpecies=new List<int>();
        readonly List<Mesh> farCrowns=new List<Mesh>(7);
        readonly List<Transform> treePool = new List<Transform>();
        readonly List<MeshFilter> poolFilters = new List<MeshFilter>();
        readonly List<Vector3> visibleTrees = new List<Vector3>(170);
        readonly Dictionary<Vector3,float> scaleAt = new Dictionary<Vector3,float>();
        readonly List<Mesh> crowns = new List<Mesh>(7);
        readonly System.Random weatherSeed=new System.Random(81427);

        T Keep<T>(T asset) where T:Object { finishAssets.Add(asset); return asset; }
        static float Cell(int x,int y,int k)
        {
            unchecked{
                uint a=(uint)x*0x85ebca6bu+(uint)y*0xc2b2ae35u+(uint)k*0x27d4eb2du;
                a=(a^(a>>15))*0x2c1b3c6du;
                a=(a^(a>>12))*0x297a2d39u;
                return ((a^(a>>15))&65535)/65535f;
            }
        }
        static float Layer(int x,int y,int width,int key)
        {
            int u=x/width,v=y/width, mask=256/width-1;
            float dx=x%width/(float)width,dz=y%width/(float)width;
            dx*=dx*(3-2*dx); dz*=dz*(3-2*dz);
            float a=Cell(u,v,key);
            float b=Cell((u+1)&mask,v,key);
            float c=Cell(u,(v+1)&mask,key);
            float d=Cell((u+1)&mask,(v+1)&mask,key);
            return Mathf.LerpUnclamped(Mathf.LerpUnclamped(a,b,dx),Mathf.LerpUnclamped(c,d,dx),dz);
        }
        static Texture2D NoiseMap()
        {
            var t=new Texture2D(256,256,TextureFormat.RGBA32,true,true){
                name="Ibi · Pátinas minerales", wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4};
            var px=new Color32[256*256];
            for(int y=0;y<256;y++) for(int x=0;x<256;x++){
                float a=Layer(x,y,32,1),b=Layer(x,y,16,3);
                float c=Layer(x,y,8,7),d=Layer(x,y,4,91),e=Cell(x,y,134);
                px[x+y*256]=new Color(a*.60f+b*.23f+c*.11f+d*.06f,
                    c*.58f+d*.33f+e*.09f,b,e);
            }
            t.SetPixels32(px);t.Apply(true,true);return t;
        }

        Material Finish(int kind,Texture baseMap=null,bool both=false)
        {
            Material m=Keep(new Material(finish){name="Ibi · Superficie "+kind});
            if(baseMap)m.SetTexture("_BaseMap",baseMap);
            m.SetTexture("_IbiNoise",weather);
            m.SetFloat("_Cull",both?0:2);
            m.SetFloat("_DetailNormalMapScale",kind);
            bool road=kind==16||kind==23;
            Texture2D photo=road?asphalt:concrete;
            Texture2D normal=road?asphaltN:concreteN;
            if(photo && normal && (road || (kind>=17 && kind<=22) || kind==70 || kind==76)){
                m.SetTexture("_IbiBase",photo);
                m.SetTexture("_IbiNormal",normal);
                m.SetFloat("_Parallax",road?4:3);
            }
            return m;
        }
        void InstallFinish(Transform parent)
        {
            var city=parent.GetComponentInChildren<BakedTown>(true);
            finish=Resources.Load<Shader>("PlacaIbi");
            if(!finish || !finish.isSupported){
                Debug.LogWarning("Ibi · Material de detalle no disponible. Se conservan las superficies de la escena.");
                return;
            }
            weather=Keep(NoiseMap());
            asphalt=Resources.Load<Texture2D>("asphalt_04");
            asphaltN=Resources.Load<Texture2D>("asphalt_04_n");
            concrete=Resources.Load<Texture2D>("concrete_floor_worn_001");
            concreteN=Resources.Load<Texture2D>("concrete_floor_worn_001_n");
            stone=Finish(70,swatches,true);
            bronze=Finish(74);
            bronze.color=Hex("988555");
            bark=Finish(72);
            var leafShader=Resources.Load<Shader>("Arboleda");
            for(int j=0;j<species.Length;j++){
                var spray=Keep(BranchTexture(j));
                Material leaves;
                if(leafShader && leafShader.isSupported){
                    leaves=Keep(new Material(leafShader){name="Ibi · Hojas "+j});
                    leaves.SetTexture("_BaseMap",spray);
                }
                else leaves=Finish(80,spray,true);
                leaves.SetFloat("_Cutoff",j==0?.408f:j==1?.281f:.327f);
                leaves.renderQueue=(int)RenderQueue.AlphaTest;
                species[j]=new[]{bark,leaves};
            }
            if(city){
                contacts=new StreetContacts(this,city);
                foreach(var renderer in city.GetComponentsInChildren<MeshRenderer>(true)){
                    if(renderer.gameObject.layer!=8 || !renderer.sharedMaterial)continue;
                    string tag=renderer.name;
                    int start=tag.LastIndexOf('['),end=tag.LastIndexOf(']');
                    if(start<0||end<=start||!int.TryParse(tag.Substring(start+1,end-start-1),out int id))continue;
                    id-=10;
                    if(id<0 || id>=64)continue;
                    if(!floors.TryGetValue(id,out var m)){
                        m=Finish(id,renderer.sharedMaterial.GetTexture("_BaseMap"));
                        floors.Add(id,m);
                    }
                    renderer.sharedMaterial=m;
                }
                if(floors.TryGetValue(16,out var firme)&&floors.TryGetValue(20,out var losa)&&
                   floors.TryGetValue(19,out var granito)){
                    city.TryGetComponent<IbiFacades>(out var fachadas);
                    var plano=new SueloCasco(fachadas?fachadas.Registro:null);
                    var bordillo=Keep(new Material(losa));
                    bordillo.SetFloat("_DetailNormalMapScale",17);
                    var plaza=Keep(new Material(granito));
                    plaza.SetFloat("_DetailNormalMapScale",61);
                    var materiales=new Material[]{null,firme,bordillo,losa,plaza};
                    foreach(var renderer in city.GetComponentsInChildren<MeshRenderer>(true)){
                        if(renderer.gameObject.layer!=8||!renderer.sharedMaterial)continue;
                        var nuevo=plano.Revestir(renderer,materiales);
                        if(nuevo)Keep(nuevo);
                    }
                }
                // Identify the exact placement scale from each baked tree's
                // narrow collision box. Tree positions and collisions stay put.
                foreach(var box in city.GetComponentsInChildren<BoxCollider>(true)){
                    // Las piezas sustituidas conservan su caja desactivada en
                    // la escena. No reconstruir la carcasa ni su sombra.
                    if(!box.enabled||!box.gameObject.activeInHierarchy)continue;
                    contacts.Fixture(box);
                    RegisterStreetDetail(box);
                    var s=box.size;
                    if(s.x>.19f && s.x<.7f && Mathf.Abs(s.x-s.z)<.001f){
                        float scale=s.y/3.04f;
                        if(Mathf.Abs(s.x-.3f*scale)<.002f){
                            var p=box.transform.position;
                            p.y-=1.52f;
                            scaleAt[new Vector3(p.x,0,p.z)]=scale;
                        }
                    }
                }
            }
            for(int i=0;i<7;i++)crowns.Add(TreeMesh(i));
            PlazaFurniture();
            hardware=new Batch(this,"Ibi · Herrajes de calle",fittings,true);
            if(contacts!=null)foreach(var box in root.GetComponentsInChildren<BoxCollider>(true))contacts.Fixture(box);
        }

        // Paint a branching spray, not a cut-out photograph. Area coverage
        // is kept through mipmapping. Dark leaf backs sit behind new growth.
        Texture2D BranchTexture(int family)
        {
            const int d=512;
            var pigment=new System.Random(671+family*329);
            var px=new Color32[d*d];
            for(int i=0;i<px.Length;i++)px[i]=new Color32(93,118,51,0);
            float R()=> (float)pigment.NextDouble();
            void Brush(Vector2 a,Vector2 b,float radius,Color color,bool leaf)
            {
                var delta=b-a;
                float length=delta.magnitude;
                if(length<.1f)return;
                var dir=delta/length;
                var side=new Vector2(-dir.y,dir.x);
                int x0=Mathf.Max(1,(int)(Mathf.Min(a.x,b.x)-radius-1));
                int x1=Mathf.Min(d-2,(int)(Mathf.Max(a.x,b.x)+radius+1));
                int y0=Mathf.Max(1,(int)(Mathf.Min(a.y,b.y)-radius-1));
                int y1=Mathf.Min(d-2,(int)(Mathf.Max(a.y,b.y)+radius+1));
                float curl=(R()-.5f)*.49f;
                for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
                    var rel=new Vector2(x,y)-a;
                    float t=Vector2.Dot(rel,dir)/length;
                    if(t<0||t>1)continue;
                    float u=Vector2.Dot(rel,side)/radius;
                    if(leaf){
                        float bell=4*t*(1-t);
                        u-=curl*bell;
                        float margin;
                        if(family==0){
                            float lobes=.72f+.19f*Mathf.Cos(17*t)+.055f*Mathf.Sin(67*t);
                            margin=Mathf.Sqrt(bell)*lobes*(1.24f-.55f*t);
                        }else if(family==1)margin=bell*(1-.18f*t);
                        else margin=Mathf.Sqrt(bell)*(.82f+.15f*Mathf.Sin(34*t));
                        if(Mathf.Abs(u)>margin)continue;
                        float veins=Mathf.Repeat(t*6-Mathf.Abs(u)*.9f,1)<.073f?.095f:0;
                        float light=.84f+.23f*t+u*.175f+(u>0?.11f:0)+veins+(Mathf.Abs(u)<.036f?.27f:0);
                        var shade=color*light;shade.a=1;px[y*d+x]=shade;
                    }
                    else if(Mathf.Abs(u)<1-.44f*t)px[y*d+x]=color;
                }
            }
            var wood=Hex("6F6043");
            // Gradually taper the spray, leaving a fully transparent margin
            // all around it, even at the level of the outermost leaf.
            Vector2 trunk=new Vector2(256,0);
            for(int row=0;row<8;row++){
                var a=new Vector2(256+Mathf.Sin(row*.73f)*11,25+row*49);
                Brush(trunk,a,3.8f-row*.33f,wood,false);
                trunk=a;
                for(int sign=-1;sign<=1;sign+=2){
                    float span=(.73f+.27f*R())*(162-row*row*2.48f);
                    Vector2 b=a+new Vector2(sign*span,36+33*R());
                    Brush(a,b,2.1f,wood,false);
                    int twigs=7-row/3;
                    for(int j=0;j<twigs;j++){
                        Vector2 c=Vector2.Lerp(a,b,.12f+.88f*j/(twigs-1));
                        float angle=(j%2==0?1.06f:-.64f)+R()*.61f-.33f;
                        Vector2 twig=new Vector2(sign*Mathf.Cos(angle),Mathf.Sin(angle));
                        Vector2 end=c+twig*(26+20*R());
                        Brush(c,end,1.3f,wood,false);
                        for(int k=0;k<4;k++){
                            Vector2 start=Vector2.Lerp(c,end,.11f+k*.285f);
                            float turn=angle+(k==3?0:k%2==0?1:-1)*(.35f+.82f*R());
                            Vector2 tip=start+new Vector2(sign*Mathf.Cos(turn),Mathf.Sin(turn))*(23+29*R());
                            if(tip.x<12 || tip.x>d-12 || tip.y<12 || tip.y>d-12) continue;
                            float tone=R()*.62f+.309f*row/7f;
                            Color col=family==0?Color.Lerp(Hex("355924"),Hex("B6D06A"),tone):
                                family==1?Color.Lerp(Hex("38523B"),Hex("BAC493"),tone):
                                Color.Lerp(Hex("234E36"),Hex("759750"),tone);
                            float spread=family==0?10+8*R():family==1?6+4*R():6.8f+4*R();
                            Brush(start,tip,spread,col,true);
                        }
                    }
                }
            }
            var tex=new Texture2D(d,d,TextureFormat.RGBA32,true){name="Ibi · Rama y nervaduras "+family,wrapMode=TextureWrapMode.Clamp,
                filterMode=FilterMode.Trilinear,anisoLevel=2};
            tex.SetPixels32(px);tex.Apply(true,true);
            return tex;
        }

        Mesh TreeMesh(int index)
        {
            // Different silhouettes share a mesh across the entire town.
            var pos=new List<Vector3>();
            var norm=new List<Vector3>();
            var uv=new List<Vector2>();
            var trunks=new List<int>();
            var sprays=new List<int>();
            var reducedWood=new List<int>();
            var reducedLeaves=new List<int>();
            bool hero=index==0, pine=index>=5;
            float R()=> (float)weatherSeed.NextDouble();
            void Quad(List<int> tris,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 na,Vector3 nb)
            {
                int k=pos.Count;
                pos.Add(a);pos.Add(b);pos.Add(c);pos.Add(d);
                norm.Add(na);norm.Add(nb);norm.Add(nb);norm.Add(na);
                uv.Add(Vector2.zero);uv.Add(Vector2.right);uv.Add(Vector2.one);uv.Add(Vector2.up);
                tris.Add(k);tris.Add(k+1);tris.Add(k+2);
                tris.Add(k);tris.Add(k+2);tris.Add(k+3);
            }
            void Limb(Vector3 a,Vector3 b,float ra,float rb,int sides=5)
            {
                int begin=trunks.Count;
                Vector3 dir=(b-a).normalized;
                Vector3 u=Vector3.Cross(dir,Mathf.Abs(dir.y)>.96f?South:Up).normalized;
                Vector3 v=Vector3.Cross(dir,u);
                var n=u;
                for(int i=1;i<=sides;i++){
                    var w=u*Mathf.Cos(i*Tau/sides)+v*Mathf.Sin(i*Tau/sides);
                    Quad(trunks,a+n*ra,a+w*ra,b+w*rb,b+n*rb,n,w);
                    n=w;
                }
                if(ra>.055f)for(int j=begin;j<trunks.Count;j++)reducedWood.Add(trunks[j]);
            }
            void Spray(Vector3 origin,Vector3 outwards,float size)
            {
                var heading=(outwards+Up*(R()*.89f-.37f)+Radial(Tau*R())*.38f).normalized;
                var side=Vector3.Cross(heading,Up).normalized;
                side=Quaternion.AngleAxis(150*R()-75,heading)*side;
                var half=side*(size*(.40f+R()*.19f));
                var n=(heading+Up*.75f).normalized;
                var mid=origin+heading*size*.48f+Up*.083f*size;
                var tip=origin+heading*size-Up*size*(.044f+.246f*R());
                if(index==3||index==4)tip-=Up*.23f*size;
                var arc=Quaternion.AngleAxis(R()*63-31,heading)*half;
                // Two facets per frond allow the outside of a branch to
                // bend towards the pavement without a billboard silhouette.
                int k=uv.Count;
                Quad(sprays,origin-half,origin+half,mid+half,mid-half,(n-side*.44f).normalized,(n+side*.44f).normalized);
                uv[k+2]=new Vector2(1,.48f);uv[k+3]=new Vector2(0,.48f);
                Quad(sprays,mid-half,mid+half,tip+arc,tip-arc,(n-side*.56f).normalized,(n+side*.56f).normalized);
                uv[k+4]=new Vector2(0,.48f);uv[k+5]=new Vector2(1,.48f);
                // The distant mesh keeps the outline but drops the flexion joint.
                if((sprays.Count/12)%3!=0){
                    reducedLeaves.Add(k);reducedLeaves.Add(k+1);reducedLeaves.Add(k+6);
                    reducedLeaves.Add(k);reducedLeaves.Add(k+6);reducedLeaves.Add(k+7);
                }
            }

            if(hero){
                // The old pollarded plane has two uneven living sides around a
                // decayed core. Ribs spiral up from the roots into the forks.
                for(int sign=-1;sign<=1;sign+=2){
                    Vector3 heel=V(sign*.34f,.03f,sign*.15f);
                    Vector3 waist=V(sign*.51f+.13f,1.27f,sign*.18f);
                    Vector3 neck=V(sign*.59f-.11f,2.38f,sign*.06f);
                    Vector3 top=V(sign*.56f+.06f,3.54f+sign*.22f,-sign*.29f);
                    Limb(heel,waist,.735f,.522f,13);
                    Limb(waist-Up*.19f,neck,.543f,.426f,12);
                    Limb(neck-Up*.22f,top,.454f,.513f,13);
                    for(int i=0;i<9;i++){
                        float phi=i*Tau/9+.41f*sign;
                        var toe=heel+Radial(phi)*(.76f+R()*.38f);
                        var bend=waist+Radial(phi+.44f)*(.41f+R()*.11f);
                        var knot=neck+Radial(phi+.17f)*(.35f+R()*.08f);
                        Limb(toe,bend,.207f+R()*.083f,.073f+R()*.115f,7);
                        Limb(bend-Up*.12f,knot,.125f,.122f,6);
                        Limb(knot-Up*.08f,top+Radial(phi+.6f)*.49f,.142f,.048f,6);
                    }
                    var stump=neck+V(sign*.69f,.71f,sign*.12f);
                    Limb(neck,stump,.32f,.21f,11);
                    Limb(stump,stump+Up*.089f,.214f,.005f,11);
                }
            }
            else Limb(Up*.05f,Up*3.59f,.18f,.119f,9);

            if(pine){
                float extent=index==5?.84f:1.04f;
                for(int i=0;i<59;i++){
                    float y=i*.082f+1.23f;
                    Vector3 dir=Radial(i*2.39f+.67f*R());
                    float radius=extent*(1-(y-1.23f)*.164f)*(.77f+R()*.47f);
                    var t=Up*y+dir*radius*.68f;
                    Limb(Up*(y-.15f),t,.039f,.013f,4);
                    for(int j=0;j<3;j++)
                        Spray(t,dir*(radius+.1f)+Up,1.03f+R()*.38f);
                }
                Limb(Up*3.43f,Up*6.16f,.12f,.033f);
            }
            else{
                int branches=hero?13:9;
                for(int i=0;i<branches;i++){
                    var dir=Radial(2.39996f*i+R()*.56f);
                    var across=Vector3.Cross(dir,Up);
                    float y=hero?3.22f+.26f*R():1.68f+R();
                    float h=hero?5.24f+5.25f*i/branches+R()*.69f:2.86f+R()*1.23f;
                    float reach=hero?3.28f+R()*1.72f:.44f+.84f*R();
                    if(i>=branches-3){reach*=.41f;h+=hero?1.55f:.35f;}
                    var elbow=dir*reach*.52f+Up*Mathf.Lerp(y,h,.49f)+across*(R()-.5f)*(hero?1.28f:.54f);
                    var end=dir*reach+Up*h;
                    var shoulder=(elbow+end)*.5f+across*(R()-.5f)*(hero?1.23f:.44f)+Up*.25f;
                    var fork=hero?V(dir.x>0?.56f:-.49f,y,dir.x>0?-.26f:.27f):Up*y;
                    Limb(fork,elbow,hero?.302f:.106f,hero?.201f:.074f,hero?11:6);
                    Limb(elbow,shoulder,hero?.203f:.079f,hero?.127f:.05f,hero?9:5);
                    Limb(shoulder,end,hero?.132f:.063f,hero?.074f:.039f,hero?8:5);
                    int splits=hero?7:5;
                    for(int k=0;k<splits;k++){
                        Vector3 f=(dir*.48f+Radial(k*Tau/splits+i)+Up*(R()*1.65f-.41f)).normalized;
                        var q=end+f*(hero?.74f+R()*.84f:.44f+R()*.34f);
                        Limb(end,q,hero?.074f:.043f,hero?.032f:.016f);
                        int fans=hero?8:4;
                        for(int j=0;j<fans;j++){
                            var sprayDir=(Radial(Tau*j/fans+i)+f*.69f).normalized;
                            Spray(q,sprayDir,hero?.97f+R()*.77f:.61f+R()*.59f);
                        }
                    }
                    // Airy secondary growth, including the dropping twigs
                    // below the crown, softens the transition into the trunk.
                    for(int k=0;k<(hero?4:2);k++){
                        float sign=k%2==0?-1:1;
                        var low=(dir*.73f+across*(R()*.77f+.45f)*sign+Up*(R()*.77f-.32f)).normalized;
                        var basePos=Vector3.Lerp(elbow,shoulder,R());
                        var last=basePos+low*(hero?1.11f+R()*.91f:.32f+R()*.37f);
                        Limb(basePos,last,hero?.074f:.028f,hero?.031f:.013f);
                        for(int u=-1;u<=1;u++)Spray(last,low+across*u*.65f,hero?.93f+R()*.67f:.58f+R()*.33f);
                    }
                }
            }
            var distant=Keep(new Mesh{name="Arbolado · Lejano "+index});
            distant.SetVertices(pos);distant.SetNormals(norm);distant.SetUVs(0,uv);
            distant.subMeshCount=2;distant.SetTriangles(reducedWood,0);distant.SetTriangles(reducedLeaves,1);
            distant.RecalculateBounds();distant.UploadMeshData(true);
            farCrowns.Add(distant);
            var mesh=Keep(new Mesh{name=hero?"Plàtan de la Plaça de la Palla":"Árbol urbano "+index});
            mesh.SetVertices(pos);mesh.SetNormals(norm);mesh.SetUVs(0,uv);
            mesh.subMeshCount=2;mesh.SetTriangles(trunks,0);mesh.SetTriangles(sprays,1);
            mesh.RecalculateBounds();mesh.UploadMeshData(true);
            return mesh;
        }

        void RefreshGroves(Vector3 viewer)
        {
            if(crowns.Count==0)return;
            UpdateStreetDetails(viewer);
            visibleTrees.Clear();
            foreach(var tree in trees)
                if((tree-viewer).sqrMagnitude<68*68)visibleTrees.Add(tree);
            // Dense parks can exceed the normal number of active props.
            if(visibleTrees.Count>195)
                visibleTrees.Sort((a,b)=>(a-viewer).sqrMagnitude.CompareTo((b-viewer).sqrMagnitude));
            int used=Mathf.Min(visibleTrees.Count,195);
            for(int i=0;i<used;i++){
                var tree=visibleTrees[i];
                if(i==treePool.Count){
                    var tr=Group(root,"Arbolado próximo");
                    var filter=tr.gameObject.AddComponent<MeshFilter>();
                    var renderer=tr.gameObject.AddComponent<MeshRenderer>();
                    foliagePool.Add(renderer);currentSpecies.Add(-1);
                    renderer.lightProbeUsage=LightProbeUsage.Off;
                    treePool.Add(tr);poolFilters.Add(filter);
                }
                bool sur=PlazaSolids.DelHotel(tree);
                bool hero=PlaneTree(tree)||sur;
                if(!scaleAt.TryGetValue(new Vector3(tree.x,0,tree.z),out float size))size=1.12f;
                float seed=Cell(Mathf.RoundToInt(tree.x*11),Mathf.RoundToInt(tree.z*11),81);
                int key=hero?0:PlazaSolids.EnFila(tree)?1+(int)(seed*3):seed<.78f?1+(int)(seed*5.12f):5+(seed>.89f?1:0);
                var t=treePool[i];
                t.localPosition=tree;
                t.localRotation=Quaternion.AngleAxis(seed*360,Up);
                t.localScale=Vector3.one*(sur?.70f:hero?1:PlazaSolids.EnFila(tree)?1.21f:size);
                int family=key>=5?2:(key==3||key==4)?1:0;
                if(currentSpecies[i]!=family){
                    foliagePool[i].sharedMaterials=species[family];
                    currentSpecies[i]=family;
                }
#if UNITY_WEBGL && !UNITY_EDITOR
                const int detail=26;
#else
                const int detail=37;
#endif
                float range=hero?48:detail+4*seed;
                Mesh mesh=(tree-viewer).sqrMagnitude>range*range?farCrowns[key]:crowns[key];
                if(poolFilters[i].sharedMesh!=mesh)poolFilters[i].sharedMesh=mesh;
                if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
            }
            for(int i=used;i<treePool.Count;i++)
                if(treePool[i].gameObject.activeSelf)treePool[i].gameObject.SetActive(false);
        }
    }
}

namespace TT
{
    public sealed partial class Breeze
    {
        // Compact batch of fitted furniture. All geometry uses the same
        // swatch strip, including the thin metalwork around the plane tree.
        readonly struct Furniture
        {
            readonly Batch mesh;
            readonly Vector3 pos;
            readonly Quaternion rot;
            public Furniture(Breeze b,string name,Material m,Vector3 position,Quaternion rotation)
            {
                mesh=new Batch(b,name,m,false);
                pos=position;rot=rotation;
            }
            public Furniture(Batch source,Vector3 position,Quaternion rotation)
            {
                mesh=source;pos=position;rot=rotation;
            }
            public Vector3 At(float x,float y,float z)=>pos+rot*new Vector3(x,y,z);
            public void Panel(int swatch,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
                =>mesh.Quad(pos+rot*a,pos+rot*b,pos+rot*c,pos+rot*d,swatch);
            public void Block(int swatch,float x,float y,float z,float w,float h,float d)
            {
                var a=new Vector3(x-w*.5f,y-h*.5f,z-d*.5f);
                var b=a+East*w;
                var c=b+South*d;
                var e=c-East*w;
                Vector3 v=Up*h;
                Panel(swatch,a,a+v,b+v,b);
                Panel(swatch,b,b+v,c+v,c);
                Panel(swatch,c,c+v,e+v,e);
                Panel(swatch,e,e+v,a+v,a);
                Panel(swatch,a+v,e+v,c+v,b+v);
                Panel(swatch,a,b,c,e);
            }
            public void Rod(int swatch,Vector3 a,Vector3 b,float r,int sides=5)
            {
                var forward=(b-a).normalized;
                var s=Vector3.Cross(forward,Mathf.Abs(forward.y)>.96f?South:Up).normalized*r;
                var v=Vector3.Cross(forward,s);
                var u=s;
                for(int i=1;i<=sides;i++){
                    var n=s*Mathf.Cos(i*Tau/sides)+v*Mathf.Sin(i*Tau/sides);
                    Panel(swatch,a+u,a+n,b+n,b+u);
                    u=n;
                }
            }
            public void Ring(int swatch,float y,float radius,float thickness,int steps=48)
            {
                var p=East*radius+Up*y;
                for(int i=1;i<=steps;i++){
                    var next=Radial(i*Tau/steps)*radius+Up*y;
                    Rod(swatch,p,next,thickness);p=next;
                }
            }
            public void Flush()=>mesh.Flush();
        }
        Material fittings;
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        void PlazaFurniture()
        {
            string[] colors={
                "493432","6A5750","A29C90","C2BCAF","CDC1AC","957459","6D5040","413433",
                "EEE9DA","603B30","AA8960","426161","D6CBBA","38383A","201F20","64605E"
            };
            var strip=Keep(new Texture2D(colors.Length,1,TextureFormat.RGBA32,false){name="Ibi · Quiosc",filterMode=FilterMode.Point});
            for(int j=0;j<colors.Length;j++) strip.SetPixel(j,0,Hex(colors[j]));
            strip.Apply(false,true);
            fittings=Finish(78,strip,true);
            fittings.name="La Palla · Madera, chapa y hierro";
            foreach(var tree in trees) if(PlaneTree(tree)){
                GraniteAndIron();
                TreeBench(tree);
                TreeBench(PlazaSolids.Jardin,true);
                ColumnasPalla();
                Newsstand();
                break;
            }
        }

        // Fitted grilles, twin inspection covers and free-standing granite
        // seats in the local paving frame. The exact offsets are estimates.
        void GraniteAndIron()
        {
            string[] tones={"1D2225","3B4244","555C5E","70777B","4F4540","6B655F","858887","A0A3A1",
                "565B61","6C7176","80888E","99A3A7","ADB5B7","B5BBBC","C1C3C4","C6CBCE"};
            var strip=Keep(new Texture2D(N,1,TextureFormat.RGBA32,false){name="Granito y fundición",filterMode=FilterMode.Point});
            for(int j=0;j<N;j++)strip.SetPixel(j,0,Hex(tones[j]));
            strip.Apply(false,true);
            var material=Finish(76,strip,true);
            var orient=Quaternion.Euler(0,-9.31f,0);
            // Entarimado en L con un hueco de tierra para el tronco y banco
            // perpendicular al paso. El pie y la caja comparten el mismo giro.
            var madera=new Batch(this,"La Palla · listones y alcorques",fittings,false);
            var chapa=new Batch(this,"La Palla · chapa perforada",material,false);
            foreach(var t in trees){
                if(!PlazaSolids.EnFila(t))continue;
                var giro=Quaternion.Euler(0,-9.31f,0);
                var baseArbol=new Furniture(madera,t,giro);
                baseArbol.Block(0,.49f,.011f,.24f,2.38f,.046f,2.24f);
                for(int j=0;j<20;j++){
                    bool hueco=j<10;
                    baseArbol.Block(j%4==0?6:7,-.64f+.119f*j,.042f,hueco?.99f:.24f,
                        .113f,.018f,hueco?.74f:2.23f);
                }
                var asiento=PlazaSolids.Asiento(t);
                var caja=new Furniture(chapa,asiento,giro);
                var liston=new Furniture(madera,asiento,giro);
                caja.Block(6,0,.224f,0,1.90f,.37f,.54f);
                for(int l=-1;l<=1;l+=2){
                    liston.Block(0,l*.962f,.24f,0,.045f,.4f,.58f);
                    for(int j=-12;j<=12;j++)for(int k=0;k<4;k++)
                        caja.Block(1,j*.072f,.121f+.073f*k,l*.272f,.034f,.037f,.008f);
                }
                for(int k=0;k<6;k++)
                    liston.Block(k%3==0?6:7,0,.429f,(k-2.5f)*.099f,1.97f,.056f,.092f);
            }
            madera.Flush();
            chapa.Flush();
            foreach(var p in new[]{PlazaSolids.Pie(-.88f,-10.7f),PlazaSolids.Pie(5.41f,-21.24f),PlazaSolids.Pie(-3.88f,7.88f)}){
                var g=new Furniture(this,"La Palla · Registro doble",material,p,orient);
                g.Block(0,0,.007f,0,1.32f,.018f,.725f);
                for(int sign=-1;sign<=1;sign+=2){
                    float x=.319f*sign;
                    g.Block(1,x,.017f,0,.621f,.013f,.666f);
                    for(int j=-6;j<=6;j++){
                        float offset=j*.043f;
                        g.Block(2,x+offset,.026f,0,.008f,.005f,.562f);
                        g.Block(2,x,.025f,offset,.546f,.005f,.009f);
                    }
                    g.Block(3,x,.03f,0,.22f,.01f,.098f);
                    g.Block(0,x,.036f,0,.132f,.005f,.033f);
                }
                g.Flush();
            }
            foreach(var punto in PlazaSolids.Piedra){
                var p=PlazaSolids.Pie(punto.x,punto.y);
                var g=new Furniture(this,"La Palla · Asiento de granito",material,p,orient);
                g.Block(8,0,.047f,0,.56f,.103f,.56f);
                g.Block(10,0,.234f,0,.65f,.317f,.65f);
                g.Block(8,0,.386f,0,.674f,.037f,.674f);
                g.Block(12,0,.438f,0,.73f,.088f,.73f);
                g.Block(13,0,.484f,0,.71f,.018f,.71f);
                g.Flush();
            }
        }

        // Circular seat with radial ties around the landmark tree.
        void ColumnasPalla()
        {
            var lote=new Batch(this,"La Palla · columnas con difusor y lamas",fittings,false);
            foreach(var p in PlazaSolids.Columnas){
                var g=new Furniture(lote,PlazaSolids.Pie(p.x,p.y),Quaternion.identity);
                g.Rod(15,Up*.01f,Up*3.23f,.077f,10);
                g.Rod(13,Up*.01f,Up*.15f,.106f,10);
                g.Rod(8,Up*3.19f,Up*3.96f,.105f,12);
                g.Rod(13,Up*3.95f,Up*4.02f,.135f,12);
                for(int j=0;j<5;j++)g.Ring(15,3.69f+j*.068f,.128f,.019f,12);
                g.Ring(13,3.19f,.104f,.018f,12);
            }
            lote.Flush();
        }

        void TreeBench(Vector3 position,bool jardin=false)
        {
            var frame=new Furniture(this,"Plàtan · Banco circular",fittings,position,Quaternion.identity);
            if(!jardin){
                frame.Ring(0,1.05f,1.39f,.033f);
                frame.Ring(0,.964f,1.39f,.015f);
            }else{
                // El banco sur rodea una jardinera baja sin respaldo.
                var seto=new Furniture(this,"La Palla · arbustos del hotel",lit,position,Quaternion.identity);
                var rng=new System.Random(3565);
                float Azar()=>(float)rng.NextDouble();
                for(int j=0;j<480;j++){
                    var eje=Radial(j*2.39996f);
                    var pie=eje*(.28f+1.01f*Mathf.Sqrt(Azar()))+Up*.44f;
                    var punta=pie+eje*.1f+Up*(.25f+Azar()*.27f);
                    var lado=Vector3.Cross(Up,eje)*.106f;
                    seto.Panel(5+j%2,pie-lado,pie+lado,punta+lado*.42f,punta-lado*.42f);
                    seto.Panel(j%5==0?7:6,punta-lado,punta+eje*.17f,punta+lado,punta-eje*.17f);
                }
                seto.Flush();
            }
            frame.Ring(0,.448f,1.96f,.032f);
            frame.Ring(0,.449f,1.42f,.031f);
            frame.Ring(0,.585f,1.432f,.018f);
            for(int j=0;j<128;j++){
                Vector3 d=Radial(j*Tau/128),n=Vector3.Cross(Up,d)*.031f;
                Vector3 a=d*1.41f+Up*.463f, b=d*1.95f+Up*.463f;
                frame.Panel(j%3==0?6:7,a-n,a+n,b+n,b-n);
                var lado=Radial((j+1)*Tau/128);
                frame.Panel(15,d*1.93f+Up*.04f,d*1.93f+Up*.44f,lado*1.93f+Up*.44f,lado*1.93f+Up*.04f);
                if(!jardin)frame.Rod(0,d*1.43f+Up*.453f,d*1.39f+Up*1.05f,j%8==0?.023f:.009f);
                if(j%8==0){
                    var foot=d*1.861f+Up*.03f;
                    frame.Rod(0,foot,d*1.831f+Up*.45f,.037f);
                    frame.Rod(0,d*1.431f+Up*.41f,d*1.95f+Up*.414f,.033f);
                }
            }
            // The dark lattice overlaps the upper and lower rails.
            for(int j=0;j<160;j++){
                Vector3 a=Radial(j*Tau/160),b=Radial((j+3)*Tau/160);
                if(!jardin)frame.Rod(0,a*1.433f+Up*.52f,b*1.395f+Up*1.02f,.0095f,4);
                if(!jardin)frame.Rod(1,b*1.435f+Up*.52f,a*1.397f+Up*1.02f,.0095f,4);
                frame.Rod(1,a*1.94f+Up*.08f,a*1.94f+Up*.43f,.014f,4);
            }
            frame.Ring(0,.071f,1.94f,.038f);
            frame.Flush();
        }
        void Inscription(string words,Vector3 p,Quaternion rotation,float height,string color)
        {
            var t=Group(root,words,p);
            t.localRotation=rotation;
            var text=t.gameObject.AddComponent<TextMesh>();
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize=64;text.text=words;text.characterSize=height/4.7f;
            text.fontStyle=FontStyle.Bold;text.alignment=TextAlignment.Center;
            text.anchor=TextAnchor.MiddleCenter;text.color=Hex(color);
            var r=t.GetComponent<MeshRenderer>();r.sharedMaterial=text.font.material;
            r.shadowCastingMode=ShadowCastingMode.Off;
        }
    }
}
