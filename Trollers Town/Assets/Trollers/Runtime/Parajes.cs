using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Breeze
    {
        public void Plant(BakedTown city,Camera view)
        {
            if(!city||!view||crowns.Count<7||species[0]==null)return;
            var map=Resources.Load<TextAsset>("Bancales");
            var shader=Resources.Load<Shader>("Parajes");
            if(map&&shader&&shader.isSupported)
                Studio.Group(root,"Ibi · Pinares, huertos y jardines").gameObject.AddComponent<Parajes>()
                    .Prepare(map.bytes,view,shader,species,crowns,city.trees);
        }
    }

    // Municipal vegetation. The OSM land uses and row directions are real;
    // individual stems are deterministic placements inside those boundaries.
    // Elevations come from the actual ground triangles. No physics or AI objects.
    public sealed class Parajes:MonoBehaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        const int Distance=132,Limit=13,Radius=21;
#else
        const int Distance=202,Limit=24,Radius=32;
#endif
        const int Size=80;
        struct Plant
        {
            internal Vector3 p;
            internal int kind;
            internal float angle,size;
            internal bool Tree=>kind==0||kind==1||kind==4||kind==6||kind==8;
        }
        sealed class Cluster
        {
            internal Mesh mesh;
            internal MeshFilter filter;
            internal int family=-1;
            internal MeshRenderer draw;
            internal Vector2Int tile;
        }
        readonly Dictionary<Vector2Int,List<Plant>> lots=new Dictionary<Vector2Int,List<Plant>>();
        readonly List<Cluster> patches=new List<Cluster>(),near=new List<Cluster>();
        readonly List<Plant> chosen=new List<Plant>();
        readonly List<Vector3> pos=new List<Vector3>(6400),data=new List<Vector3>(6400);
        readonly List<int> indices=new List<int>(9600);
        readonly List<Color32> tint=new List<Color32>(6400);
        readonly HashSet<Vector2Int> loaded=new HashSet<Vector2Int>();
        Material field;
        Material[][] leaves;
        List<Mesh> trees;
        Camera eye;
        Vector3 viewer;
        float next;
        static Vector2Int Tile(Vector3 p)=>new Vector2Int(FloorToInt(p.x/Size),FloorToInt(p.z/Size));
        static int Value(byte[] data,int j)=>unchecked((short)(data[j]|data[j+1]<<8));
        internal void Prepare(byte[] bytes,Camera view,Shader shader,Material[][] foliage,List<Mesh> models,Vector3[] existentes)
        {
            eye=view;leaves=foliage;trees=models;
            field=new Material(shader){name="Ibi · Cultivos y monte"};
            field.SetFloat("_Range",Distance);
            field.SetTexture("_BaseMap",leaves[0][1].GetTexture("_BaseMap"));
            // Signed x,y,z (1/8,1/32,1/8 m), crop, row orientation.
            for(int j=0;j+7<bytes.Length;j+=8){
                var p=new Vector3(Value(bytes,j)*.125f,Value(bytes,j+2)*.03125f,Value(bytes,j+4)*.125f);
                var cell=Tile(p);
                if(!lots.TryGetValue(cell,out var group))lots[cell]=group=new List<Plant>();
                int k=bytes[j+6];
                float height=k==0?7.46f:k==1?4.13f:k==2?1.31f:k==3?1.15f:k==4?5.84f:k==5?1.14f:k==6?4.95f:.77f;
                float variation=unchecked((uint)(j*7919))&255;
                group.Add(new Plant{p=p,kind=k,angle=bytes[j+7]*PI/128,size=height*(.84f+variation*.00124f)});
            }
            foreach(var zona in AcerasIbi.Leer()){
                var datos=zona.arboles;
                for(int i=0;i<datos.Length;i+=3){
                    var pie=new Vector3(datos[i],-100,datos[i+1]);
                    pie.y=Town.Ground(pie);
                    if(pie.y< -90)continue;
                    // Sustituir solo ejemplares decorativos de calle o hilera.
                    // Los árboles del prefab tienen colisión y se conservan.
                    var celda=Tile(pie);
                    for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++)
                        if(lots.TryGetValue(celda+new Vector2Int(x,z),out var vecinos))
                            vecinos.RemoveAll(t=>(t.kind==4||t.kind==6)&&(t.p-pie).sqrMagnitude<9);
                    if(existentes!=null&&System.Array.Exists(existentes,p=>(p-pie).sqrMagnitude<4))continue;
                    if(!lots.TryGetValue(celda,out var grupo))lots[celda]=grupo=new List<Plant>();
                    grupo.Add(new Plant{p=pie,kind=8,size=Clamp(datos[i+2]/.387f,3.8f,8.5f)});
                }
            }
        }
        Cluster Slot(bool detailed)
        {
            var obj=Studio.Group(transform,detailed?"Ramas":"Bancal").gameObject;
            var slot=new Cluster{filter=obj.AddComponent<MeshFilter>(),draw=obj.AddComponent<MeshRenderer>()};
            slot.draw.lightProbeUsage=LightProbeUsage.Off;
            slot.draw.reflectionProbeUsage=ReflectionProbeUsage.Off;
            if(!detailed){
                slot.draw.sharedMaterial=field;
                slot.draw.shadowCastingMode=ShadowCastingMode.Off;
                slot.mesh=new Mesh{name="Bancal agrupado"};
                slot.mesh.MarkDynamic();slot.filter.sharedMesh=slot.mesh;
            }
            return slot;
        }
        void Quad(Vector3 a,Vector3 b,Vector3 left,Vector3 right,Color32 ink,float wood)
        {
            int k=pos.Count;
            pos.Add(a-left);pos.Add(a+left);pos.Add(b+right);pos.Add(b-right);
            data.Add(new Vector3(0,0,wood));data.Add(new Vector3(1,0,wood));
            data.Add(new Vector3(1,1,wood));data.Add(new Vector3(0,1,wood));
            for(int j=0;j<4;j++)tint.Add(ink);
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            indices.Add(k);indices.Add(k+2);indices.Add(k+3);
        }
        void Build(Mesh mesh,List<Plant> group)
        {
            pos.Clear();data.Clear();tint.Clear();indices.Clear();
            foreach(var t in group){
                int k=t.kind;
                bool pine=k==0,olive=k==1,vine=k==2;
                float h=t.size;
                Vector3 p=t.p-Vector3.up*.067f;
                Vector3 axis=new Vector3(Cos(t.angle),0,Sin(t.angle));
                float seed=Sin(p.x*.317f+p.z*1.14f);
                float rise=t.Tree?(pine?.17f:olive?.26f:.39f):vine?.25f:0;
                float width=h*(pine?.274f:olive?.56f:t.Tree?.387f:vine?.94f:.71f);
                var fork=p+Vector3.up*(rise*h)+axis*(t.Tree?0:seed*.034f*h);
                var wood=new Color32(122,97,72,255);
                if(t.Tree||vine){
                    var baseWidth=axis*h*(olive?.021f:vine?.029f:.015f);
                    var perpendicular=Vector3.Cross(baseWidth,Vector3.up);
                    var top=fork+Vector3.up*h*.27f;
                    Quad(p,top,baseWidth,baseWidth*.44f,wood,1);
                    Quad(p,top,perpendicular,perpendicular*.44f,wood,1);
                    if(vine)Quad(fork-axis*.91f,fork+axis*.91f,Vector3.up*.027f,Vector3.up*.018f,wood,1);
                }
                Color32 ink=pine?new Color32(126,161,179,255):olive?new Color32(196,202,235,255):
                    k==7?new Color32(250,195,102,255):k==3&&seed>.38f?new Color32(244,181,174,255):
                    new Color32(183,202,149,255);
                int cards=t.Tree?6:4;
                for(int j=0;j<cards;j++){
                    float a=t.angle+(t.Tree?j*2.39f:j*PI/cards);
                    var side=new Vector3(Cos(a),0,Sin(a));
                    var reach=Vector3.Cross(side,Vector3.up)*width;
                    float tall=(1-rise)*h*(1.04f+.087f*Sin(j+seed*3));
                    var top=fork+Vector3.up*tall+reach*(t.Tree?.53f:.29f);
                    if(t.Tree&&j>=3)top-=Vector3.up*(h*.22f);
                    if(vine||k==5)top+=axis*(j%2==0?.52f:-.52f);
                    var extent=side*width;
                    Quad(fork,top,extent,extent*(pine?.63f:1.04f),ink,0);
                }
            }
            mesh.Clear();
            mesh.SetVertices(pos);mesh.SetColors(tint);mesh.SetUVs(0,data);mesh.SetTriangles(indices,0);
        }
        int Compare(Plant a,Plant b)=>(a.p-viewer).sqrMagnitude.CompareTo((b.p-viewer).sqrMagnitude);
        void LateUpdate()
        {
            if(!eye||Time.unscaledTime<next)return;
            next=Time.unscaledTime+.26f;viewer=eye.transform.position;
            Vector2Int center=Tile(viewer);
            loaded.Clear();chosen.Clear();
            const int radius=Distance/Size+1;
            for(int x=-radius;x<=radius;x++)for(int z=-radius;z<=radius;z++){
                var cell=center+new Vector2Int(x,z);
                if(!lots.TryGetValue(cell,out var plants))continue;
                float dx=Max(0,Abs((cell.x+.5f)*Size-viewer.x)-Size*.5f);
                float dz=Max(0,Abs((cell.y+.5f)*Size-viewer.z)-Size*.5f);
                if(dx*dx+dz*dz>Distance*Distance)continue;
                loaded.Add(cell);
                if(dx*dx+dz*dz<Radius*Radius)foreach(var t in plants)
                    if(t.Tree&&(t.p-viewer).sqrMagnitude<Radius*Radius)chosen.Add(t);
            }
            foreach(var region in patches)if(region.draw.enabled){
                if(!loaded.Remove(region.tile))region.draw.enabled=false;
            }
            int free=0;
            foreach(var key in loaded){
                while(free<patches.Count&&patches[free].draw.enabled)free++;
                if(free==patches.Count)patches.Add(Slot(false));
                var section=patches[free++];section.tile=key;
                Build(section.mesh,lots[key]);section.draw.enabled=true;
            }
            if(chosen.Count>Limit)chosen.Sort(Compare);
            int used=Min(Limit,chosen.Count);
            for(int j=0;j<used;j++){
                if(j==near.Count)near.Add(Slot(true));
                var t=chosen[j];var item=near[j];
                int id=t.kind==0?5:t.kind==1?3:t.kind==6?2:1;
                int family=id==5?2:id==3?1:0;
                if(item.family!=family){item.draw.sharedMaterials=leaves[family];item.family=family;}
                if(item.filter.sharedMesh!=trees[id])item.filter.sharedMesh=trees[id];
                var tr=item.draw.transform;
                tr.SetPositionAndRotation(t.p-Vector3.up*.065f,Quaternion.Euler(0,123+t.p.x*69,0));
                float broad=t.kind==1?1.13f:.81f;
                tr.localScale=new Vector3(broad,1,broad)*(t.size/6.1f);
                item.draw.enabled=true;
            }
            for(int j=used;j<near.Count;j++)near[j].draw.enabled=false;
        }
        void OnDestroy()
        {
            foreach(var patch in patches)if(patch.mesh)Destroy(patch.mesh);
            if(field)Destroy(field);
        }
    }
}
