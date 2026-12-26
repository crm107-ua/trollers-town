using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    // One recyclable mesh per occupied block. These embellishments are local
    // scenery, not new obstacles, interactables or multiplayer collision.
    [DisallowMultipleComponent]
    public sealed class AmbienteUrbano : MonoBehaviour
    {
        const float Cell=34,Reach=99,Hold=126;
        const int Capacity=48;
        struct Sample
        {
            public Vector3 point,side;
            public int id;
        }
        sealed class Chunk
        {
            public Mesh mesh;
            public GameObject node;
        }
        sealed class Tile
        {
            public readonly List<Sample> samples=new List<Sample>();
            public Vector2 mid;
            public Chunk display;
            public float distance;
            public bool checkedOnce;
        }
        readonly Dictionary<Vector2Int,Tile> tiles=new Dictionary<Vector2Int,Tile>();
        readonly List<Tile> pending=new List<Tile>(),current=new List<Tile>();
        readonly List<Chunk> pool=new List<Chunk>();
        readonly Dictionary<Collider,int> surfaces=new Dictionary<Collider,int>();
        readonly Town tools=new Town();
        static readonly float[] offsets={2.44f,3.38f,2.93f,4.04f,4.87f,5.55f};
        Material finish;
        Camera eye;
        Vector2 anchor=Vector2.positiveInfinity;
        int made;
        AcerasIbi.Zona[] aceras;
        // Reservar el espacio de cada frente detallado para el mobiliario
        // dibujado expresamente. Consultar solo las aristas de la celda.
        readonly Dictionary<Vector2Int,List<RegistroIbi.Frente>> frentes=new();
        const float Margen=9;
        static Vector2Int Celda(float x,float z)=>new(FloorToInt(x/Cell),FloorToInt(z/Cell));
        void Reservar(RegistroIbi registro)
        {
            if(registro==null)return;
            foreach(var f in registro.frentes){
                var a=Celda(Min(f.ax,f.bx)-Margen,Min(f.az,f.bz)-Margen);
                var b=Celda(Max(f.ax,f.bx)+Margen,Max(f.az,f.bz)+Margen);
                for(int x=a.x;x<=b.x;x++)for(int z=a.y;z<=b.y;z++){
                    var clave=new Vector2Int(x,z);
                    if(!frentes.TryGetValue(clave,out var lista))frentes[clave]=lista=new();
                    lista.Add(f);
                }
            }
        }
        bool Reservado(Vector3 p)
        {
            if(!frentes.TryGetValue(Celda(p.x,p.z),out var lista))return false;
            p.y=0;
            foreach(var frente in lista){
                var v=frente.B-frente.A;
                var d=p-frente.A;
                float t=Clamp01(Vector3.Dot(d,v)/Max(.001f,v.sqrMagnitude));
                if((d-v*t).sqrMagnitude<Margen*Margen)return true;
            }
            return false;
        }

        public static void Install(BakedTown city,Camera cam)
        {
            if(!city||!cam||city.roads==null||!city.windows||city.GetComponent<AmbienteUrbano>())return;
            city.gameObject.AddComponent<AmbienteUrbano>().Index(city,cam);
        }

        static bool Protected(Vector3 p)
        {
            for(int i=0;i<Town.Sites.Length;i++){
                var d=Town.Sites[i]-p;
                float r=i==0?31:i==4?30:i==5?17:15;
                if(d.x*d.x+d.z*d.z<r*r)return true;
            }
            return false;
        }
        void Index(BakedTown city,Camera cam)
        {
            eye=cam;
            aceras=AcerasIbi.Leer();
            var fachadas=city.GetComponent<IbiFacades>();
            if(fachadas)Reservar(fachadas.Registro);
            finish=new Material(city.windows){name="Ibi · Equipamiento de calle"};
            finish.DisableKeyword("_EMISSION");finish.SetColor("_EmissionColor",Color.black);
            finish.SetFloat("_Smoothness",.22f);
            var random=new System.Random(81273);
            foreach(var street in city.roads){
                var path=street.points;
                if(path==null||path.Length<2)continue;
                // Continue spacing across OSM nodes to avoid piles near bends.
                float at=3.5f+(float)random.NextDouble()*4;
                for(int i=1;i<path.Length;i++){
                    var a=path[i-1];
                    var span=path[i]-a;span.y=0;
                    float length=span.magnitude;
                    if(length<.01f)continue;
                    var tangent=span/length;
                    for(;at<length;at+=8.7f+random.Next(6)){
                        var p=a+at*tangent;
                        if(Protected(p))continue;
                        var key=new Vector2Int(FloorToInt(p.x/Cell),FloorToInt(p.z/Cell));
                        if(!tiles.TryGetValue(key,out var t)){
                            t=new Tile{mid=new Vector2(key.x+.5f,key.y+.5f)*Cell};
                            tiles.Add(key,t);
                        }
                        var side=Vector3.Cross(Vector3.up,tangent)*(random.Next(2)==0?-1:1);
                        t.samples.Add(new Sample{point=p,side=side,id=random.Next(100000)});
                    }
                    at-=length;
                }
            }
        }

        // See GeoIbi and Town.Flush. The baked terrain partitions carriageway
        // [26], raised edging [27], foot pavement [30], crossings [33] etc.
        int Surface(Vector3 p,out RaycastHit hit)
        {
            p.y=1100;
            if(!Physics.Raycast(p,Vector3.down,out hit,2200,256,QueryTriggerInteraction.Ignore))return 0;
            if(!surfaces.TryGetValue(hit.collider,out var id)){
                var label=hit.collider.name;
                id=label.EndsWith("[30]",System.StringComparison.Ordinal)?30:
                   label.EndsWith("[26]",System.StringComparison.Ordinal)?26:0;
                surfaces.Add(hit.collider,id);
            }
            return id;
        }

        bool Furnish(Sample s,Vector3 side)
        {
            foreach(float distance in offsets){
                var p=s.point+side*distance;
                if(Surface(p,out var hit)!=30||hit.normal.y<.978f)continue;
                if(Surface(p-side*.81f,out var curb)!=26)continue;
                p=hit.point;
                if(Protected(p)||Reservado(p))return false;
                // No superponer macetas, armarios o bicicletas de relleno.
                var punto=new Vector2(p.x,p.z);
                foreach(var zona in aceras)
                    foreach(var banda in zona.bandas)
                        if(banda.Contiene(punto))return true;
                int style=s.id%14;
                float half=style==2?.91f:style==8?.64f:style==11?.52f:.34f;
                var along=Vector3.Cross(Vector3.up,side);
                var extent=new Vector3(half+.13f,1.08f,.48f);
                if(Physics.CheckBox(p+Vector3.up*1.1f,extent,Quaternion.LookRotation(side),
                    1,QueryTriggerInteraction.Ignore))return false;
                float slope=0;
                for(int i=-1;i<=1;i+=2){
                    Vector3 corner=p+along*(half*i);
                    if(Surface(corner,out var support)!=30||Abs(support.point.y-p.y)>.062f)return false;
                    slope+=i*(support.point.y-p.y)/(.001f+2*half);
                }
                if(s.id%3==0&&curb.normal.y>.983f)
                    tools.DrainCover(curb.point,curb.normal,side,false);
                tools.StreetObject(p,side,style,s.id/14,slope);
                return true;
            }
            return false;
        }

        void LateUpdate()
        {
            if(!eye||!finish)return;
            var view=eye.transform.position;
            var centre=new Vector2(view.x,view.z);
            if((centre-anchor).sqrMagnitude>16){
                anchor=centre;
                for(int i=current.Count-1;i>=0;i--){
                    Tile t=current[i];
                    if((t.mid-centre).sqrMagnitude<Hold*Hold)continue;
                    t.display.node.SetActive(false);pool.Add(t.display);
                    t.display=null;current.RemoveAt(i);
                }
                pending.Clear();
                int u=FloorToInt(view.x/Cell),v=FloorToInt(view.z/Cell);
                for(int x=u-3;x<=u+3;x++)for(int z=v-3;z<=v+3;z++){
                    if(!tiles.TryGetValue(new Vector2Int(x,z),out var t)||t.checkedOnce||t.display!=null)continue;
                    t.distance=(t.mid-centre).sqrMagnitude;
                    if(t.distance<Reach*Reach)pending.Add(t);
                }
                pending.Sort((a,b)=>b.distance.CompareTo(a.distance));
            }
            if(pending.Count==0||made>=Capacity&&pool.Count==0)return;
            int k=pending.Count-1;
            var tile=pending[k];pending.RemoveAt(k);
            tools.BeginStreet();
            int placed=0;
            foreach(var s in tile.samples){
                if(placed>=14)break;
                if(Reservado(s.point))continue;
                if(Surface(s.point,out var road)!=26)continue;
                if(s.id%5==1&&road.normal.y>.989f)tools.DrainCover(road.point,road.normal,s.side,true);
                if(Furnish(s,s.side)||Furnish(s,-s.side))placed++;
            }
            if(!tools.HasStreet){tile.checkedOnce=true;return;}
            if(pool.Count>0){
                int j=pool.Count-1;tile.display=pool[j];pool.RemoveAt(j);
            }else{
                var g=new GameObject("Ibi · Mobiliario "+(++made));
                g.transform.SetParent(transform,false);
                var mesh=new Mesh{name="Acera y calzada"};mesh.MarkDynamic();
                g.AddComponent<MeshFilter>().sharedMesh=mesh;
                var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=finish;
                r.lightProbeUsage=LightProbeUsage.Off;
                r.reflectionProbeUsage=ReflectionProbeUsage.Off;
                tile.display=new Chunk{node=g,mesh=mesh};
            }
            tools.EndStreet(tile.display.mesh);
            tile.display.node.SetActive(true);current.Add(tile);
        }

        void OnDestroy()
        {
            foreach(var tile in current){Destroy(tile.display.mesh);Destroy(tile.display.node);}
            foreach(var item in pool){Destroy(item.mesh);Destroy(item.node);}
            if(finish)Destroy(finish);
        }
    }

    // Reuse the same atlas and quad layout as the baked town. Only this
    // private builder touches its batch, never the active Town's mesh state.
    public sealed partial class Town
    {
        internal void BeginStreet()
        {
            if(batch==null)batch=new Batch();
            batch.pos.Clear();batch.norm.Clear();batch.uv.Clear();batch.idx.Clear();
        }
        internal bool HasStreet=>batch.pos.Count>0;
        internal void EndStreet(Mesh mesh)
        {
            for(int j=0;j<batch.uv.Count;j++){
                var uv=batch.uv[j];uv.y*=.5f;batch.uv[j]=uv;
            }
            mesh.Clear();
            if(batch.pos.Count>65000)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(batch.pos);mesh.SetNormals(batch.norm);mesh.SetUVs(0,batch.uv);
            mesh.SetTriangles(batch.idx,0);
        }

        internal void DrainCover(Vector3 p,Vector3 up,Vector3 side,bool round)
        {
            var a=Vector3.Cross(up,side).normalized;
            var c=Vector3.Cross(a,up);
            Vector3 pt=p+up*.005f;
            if(round){
                for(int i=0;i<16;i++){
                    float t=i*PI/8;
                    var r=a*Cos(t)+c*Sin(t);var q=a*Cos(t+PI/8)+c*Sin(t+PI/8);
                    Quad(24,pt,pt+q*.285f,pt+r*.285f,pt);
                    Quad(17,pt+r*.285f,pt+q*.285f,pt+q*.32f,pt+r*.32f);
                    Quad(25,pt+up*.002f,pt+up*.002f+q*.247f,pt+up*.002f+r*.247f,pt+up*.002f);
                }
                for(int i=-2;i<=2;i++)
                    Cuboid(17,pt+up*.004f+c*(i*.065f),a*(.2f-.015f*i*i),up*.002f,c*.006f);
            }else{
                Cuboid(24,pt,a*.236f,up*.004f,c*.134f);
                for(int i=-4;i<=4;i++)Cuboid(17,pt+up*.006f+a*(i*.05f),a*.009f,up*.003f,c*.124f);
                for(int i=-1;i<=1;i+=2)Cuboid(17,pt+up*.006f+c*(i*.122f),a*.233f,up*.004f,c*.012f);
            }
        }

        internal void StreetObject(Vector3 p,Vector3 side,int style,int seed,float slope)
        {
            o=p;zAxis=side;xAxis=Vector3.Cross(U,zAxis);
            int enamel=seed%3==0?28:seed%3==1?25:26;
            if(style==0||style==5||style==12){
                // Tapered stoneware with a rolled lip, exposed earth and
                // alternating leaf whorls. Each leaf has a folded centre vein.
                int clay=style==5?17:style==0?11:12;
                Disk(16,0,-.071f,0,.209f,.225f,.122f,10);
                Disk(clay,0,.038f,0,.213f,.305f,.35f,10);
                Disk(clay==17?18:13,0,.35f,0,.317f,.326f,.082f,10);
                Disk(39,0,.426f,0,.274f,.274f,.009f,10);
                for(int j=0;j<20;j++){
                    float a=seed+j*2.39996f,v=j/20f;
                    var d=Cos(a)*xAxis+Sin(a)*zAxis;
                    var start=At(0,.43f,0)+d*.069f;
                    var edge=Vector3.Cross(U,d)*(.032f+.042f*v);
                    var spine=start+U*(.235f+.14f*v)+d*(.231f-.151f*v);
                    var tip=spine+d*(.197f-.164f*v)+U*(.42f*v-.173f);
                    var l=spine+edge-U*.031f;var r=spine-edge-U*.031f;
                    int leaf=j%2==0?34:38;
                    Quad(leaf,start,l,tip,spine);Quad(33,start,spine,tip,r);
                    Quad(32,start,r,tip,l);
                    if(style!=5&&j%3==1){
                        int flower=style==12?44:42;
                        Disk(flower,Vector3.Dot(tip-p,xAxis),tip.y-p.y,Vector3.Dot(tip-p,zAxis),
                            .031f,.056f,.068f,5);
                    }
                }
            }else if(style==1){
                // Yellow cast post box with a fluted crown and collection card.
                Disk(25,0,-.075f,0,.236f,.23f,.27f,12);
                Disk(58,0,.173f,0,.231f,.203f,.11f,12);
                Disk(59,0,.27f,0,.203f,.211f,1.02f,12);
                Disk(58,0,1.25f,0,.248f,.227f,.078f,12);
                Disk(59,0,1.328f,0,.229f,.118f,.108f,12);
                Disk(58,0,1.436f,0,.118f,.047f,.025f);
                Box(24,0,1.103f,-.206f,.307f,.058f,.035f);
                Box(58,0,1.15f,-.231f,.32f,.026f,.111f);
                Box(46,0,.78f,-.196f,.222f,.323f,.042f);
                Box(47,0,.768f,-.22f,.196f,.236f,.012f);
                for(int j=0;j<4;j++)Box(26,0,.827f-j*.042f,-.228f,.144f,.011f,.006f);
            }else if(style==2){
                xAxis+=U*slope;
                Bicycle(seed%2==0?28:46);
            }else if(style==3||style==6){
                // Galvanised utility cabinet with louvres and brass locks.
                int tone=style==3?30:18;
                Box(17,0,.044f,0,.63f,.24f,.32f);
                Box(tone,0,.644f,0,.617f,1.01f,.303f);
                Box(25,0,.652f,-.151f,.56f,.919f,.02f);
                Box(tone,0,.652f,-.164f,.541f,.897f,.02f);
                Box(27,0,1.147f,0,.66f,.052f,.351f);
                for(int j=0;j<6;j++)for(int k=-1;k<=1;k+=2){
                    Box(25,k*.117f,.268f+j*.031f,-.176f,.192f,.018f,.012f);
                    Box(17,k*.117f,.278f+j*.031f,-.18f,.192f,.01f,.022f);
                }
                Box(24,.199f,.682f,-.185f,.037f,.098f,.033f);
                Box(58,.199f,.691f,-.204f,.021f,.031f,.012f);
                Box(47,-.116f,.931f,-.179f,.217f,.11f,.011f);
                Box(46,-.116f,.961f,-.187f,.184f,.031f,.01f);
                for(int i=0;i<5;i++)Box(24,-.193f+i*.031f,.906f,-.188f,.012f,.026f,.009f);
            }else if(style==4){
                // Slim payment terminal with a hooded panel and a parking P.
                Disk(17,0,-.077f,0,.199f,.189f,.16f);
                Box(25,0,.71f,0,.201f,1.35f,.159f);
                Box(26,0,1.20f,0,.361f,.801f,.235f);
                Box(46,0,1.68f,0,.362f,.244f,.233f);
                Box(24,0,1.814f,0,.399f,.05f,.375f);
                Box(47,-.04f,1.683f,-.12f,.026f,.15f,.015f);
                Box(47,.004f,1.744f,-.12f,.094f,.026f,.015f);
                Box(47,.004f,1.682f,-.12f,.094f,.026f,.015f);
                Box(47,.048f,1.713f,-.12f,.023f,.069f,.015f);
                Box(24,0,1.3f,-.125f,.302f,.43f,.026f);
                Box(31,0,1.386f,-.142f,.232f,.153f,.013f);
                Box(24,0,1.531f,-.173f,.353f,.031f,.133f);
                for(int j=-1;j<2;j++)Box(j==1?40:j==0?42:44,.075f*j,1.19f,-.141f,.043f,.038f,.032f);
                Box(16,0,.981f,-.129f,.267f,.054f,.055f);
            }else if(style==7||style==13){
                // Ribs leave the dark liner visible below the rain cap.
                Disk(25,0,-.08f,0,.156f,.147f,.31f);
                Disk(24,0,.22f,0,.192f,.224f,.527f,12);
                for(int i=0;i<12;i++){
                    var a=i*PI/6;
                    var d=xAxis*Cos(a)+zAxis*Sin(a);
                    var t=Vector3.Cross(U,d);
                    Cuboid(style==13?56+i%2:enamel,At(0,.49f,0)+d*.219f,t*.044f,U*.266f,d*.02f);
                }
                Disk(enamel,0,.216f,0,.251f,.251f,.065f,12);
                Disk(enamel,0,.725f,0,.26f,.26f,.058f,12);
                Disk(24,0,.779f,0,.227f,.227f,.01f,12);
                for(int j=-1;j<=1;j+=2)Box(enamel,.222f*j,.864f,0,.044f,.225f,.129f);
                Disk(enamel,0,.952f,0,.29f,.182f,.068f,12);
            }else if(style==8){
                // A compact timber flower trough in a galvanised cradle.
                Box(25,0,.124f,0,1.21f,.339f,.462f);
                Box(39,0,.375f,0,1.167f,.24f,.441f);
                for(int i=-1;i<=1;i+=2){
                    Box(27,.59f*i,.258f,0,.087f,.644f,.547f);
                    for(int j=0;j<4;j++)Box(56+j%2,0,.13f+.103f*j,.24f*i,1.169f,.097f,.035f);
                }
                for(int j=0;j<13;j++){
                    float u=(j-6)*.084f,w=Sin(seed+j*1.77f)*.114f;
                    float tall=.115f+.094f*Abs(Sin(j*2.32f+seed));
                    Disk(j%2==1?33:34,u,.477f,w,.109f,.052f,tall,6);
                    Disk(j%3==0?42:44,u,.47f+tall,w,.049f,.037f,.046f,5);
                }
            }else if(style==9){
                Disk(25,0,-.076f,0,.182f,.182f,.19f,10);
                Disk(45,0,.094f,0,.153f,.112f,.63f,10);
                Disk(44,0,.697f,0,.167f,.167f,.062f,10);
                Disk(45,0,.755f,0,.167f,.062f,.136f,10);
                Disk(17,0,.889f,0,.049f,.049f,.056f,6);
                for(int i=-1;i<=1;i+=2){
                    Box(45,i*.148f,.546f,0,.143f,.125f,.147f);
                    Box(18,i*.23f,.546f,0,.044f,.152f,.154f);
                    Box(24,i*.264f,.546f,0,.033f,.077f,.076f);
                }
                Disk(47,0,.248f,0,.161f,.159f,.079f,10);
            }else if(style==11){
                for(int j=-1;j<=1;j+=2){
                    float x=.46f*j;
                    Disk(16,x,-.083f,0,.068f,.067f,.153f);
                    Disk(27,x,.034f,0,.031f,.031f,.691f);
                    Line(27,At(x,.724f,0),At(j*.372f,.825f,0),.059f);
                    Disk(42,x,.499f,0,.034f,.034f,.073f);
                }
                Box(27,0,.824f,0,.781f,.061f,.061f);
            }else{
                Disk(17,0,-.067f,0,.163f,.147f,.148f);
                Disk(enamel,0,.064f,0,.133f,.069f,.164f);
                Disk(enamel,0,.22f,0,.074f,.082f,.487f);
                Disk(47,0,.622f,0,.085f,.085f,.052f);
                Disk(enamel,0,.702f,0,.105f,.101f,.065f);
                Disk(enamel,0,.761f,0,.097f,.021f,.061f);
            }
        }

        void Bicycle(int enamel)
        {
            // The centre stand and both tyres follow the local incline. The
            // narrow steel rack is aligned along the pavement, not across it.
            for(int j=-1;j<=1;j+=2){
                float x=.345f*j;
                Disk(17,x,-.083f,.14f,.069f,.069f,.137f);
                Disk(27,x,.045f,.14f,.029f,.029f,.735f);
                Disk(42,x,.591f,.14f,.033f,.033f,.082f);
            }
            Box(27,0,.781f,.14f,.749f,.055f,.054f);
            for(int j=-1;j<=1;j+=2){
                Vector3 hub=At(.536f*j,.332f,0);
                Box(17,.536f*j,.332f,0,.069f,.069f,.133f);
                for(int i=0;i<18;i++){
                    float a=PI*i/9,b=PI*(i+1)/9;
                    var d=Cos(a)*xAxis+Sin(a)*U;
                    var e=Cos(b)*xAxis+Sin(b)*U;
                    Line(24,hub+d*.317f,hub+e*.317f,.041f);
                    if(i%2==0)Line(18,hub,hub+d*.298f,.008f);
                }
            }
            Vector3 saddle=At(-.219f,.78f,0),crank=At(-.019f,.301f,0),
                fork=At(.392f,.819f,0),lower=At(.423f,.695f,0);
            Line(enamel,saddle,crank,.049f);
            Line(enamel,saddle,fork,.044f);
            Line(enamel,lower,crank,.056f);
            Line(17,saddle,At(-.266f,.904f,0),.038f);
            Box(24,-.255f,.914f,0,.222f,.058f,.138f);
            Box(44,-.381f,.883f,0,.031f,.042f,.094f);
            Line(27,fork,At(.367f,.99f,0),.034f);
            Line(25,At(.367f,.99f,0),At(.462f,.99f,0),.04f);
            Box(27,.462f,.99f,0,.029f,.029f,.501f);
            Box(47,.471f,.923f,0,.08f,.049f,.059f);
            for(int i=-1;i<=1;i+=2){
                var rear=At(-.536f,.332f,i*.052f);
                var foot=At(-.019f+i*.108f,.301f-i*.099f,i*.057f);
                Line(enamel,saddle,rear,.023f);
                Line(enamel,crank,rear,.023f);
                Line(enamel,fork,At(.536f,.332f,i*.051f),.034f);
                Box(24,.462f,.99f,.203f*i,.041f,.044f,.122f);
                Line(27,crank,foot,.021f);
                Box(24,-.019f+i*.108f,.301f-i*.099f,.102f*i,.085f,.023f,.101f);
            }
            Line(24,At(-.536f,.309f,-.062f),At(-.02f,.226f,-.062f),.012f);
            Line(24,At(-.536f,.363f,-.062f),At(-.02f,.374f,-.062f),.012f);
            Line(24,At(-.17f,.724f,0),At(-.17f,.85f,.165f),.028f);
        }
    }
}
