using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal static partial class LesHortes
    {
        internal static Vector3 Pabellon=>PlazaSolids.Pie(-186,-56);
        internal static Quaternion Giro=>Quaternion.Euler(0,10.9f,0);
        internal static Vector3 Pilar(int i)
        {
            float a=i*PI/3+.19f;
            return PlazaSolids.Pie(-230+11.703f*Cos(a),-66-11.703f*Sin(a));
        }
        // Tramos de verja independientes. Las interrupciones mantienen los
        // accesos desde el ambulatorio, Banyeres y el Camí Vell d'Onil.
        internal static IEnumerable<(Vector3 a,Vector3 b)> Tramos()
        {
            var lados=new (float x,float z,float u,float v)[]{
                (-310,-94,-325,-91),(-325,-91,-328,-83),(-328,-83,-282,-19),
                (-274,-18,-219,-29),(-211,-30,-203,-31),
                (-196,-27,-178,8),(-172,8,-159,-3),(-159,-3,-161,-17),
                (-157,-25,-152,-34),(-152,-34,-154,-50),(-154,-50,-162,-70),
                (-162,-70,-164,-79),(-164,-79,-150,-86),(-144,-90,-130,-98),
                (-130,-98,-113,-73),(-113,-73,-86,-73),
                (-83,-78,-83,-91),(-83,-91,-88,-106),(-88,-106,-101,-123),
                (-101,-123,-101,-127),(-101,-137,-101,-150),(-101,-150,-97,-161),(-97,-161,-83,-171),
                (-88,-178,-141,-177),(-141,-177,-173,-158),(-173,-158,-193,-144),
                (-200,-139,-228,-120),(-228,-120,-265,-102),(-265,-102,-310,-94)
            };
            foreach(var l in lados){
                var a=new Vector3(l.x,0,l.z);var b=new Vector3(l.u,0,l.v);
                int n=Max(1,RoundToInt(Vector3.Distance(a,b)/2.94f));
                var p=PlazaSolids.Pie(a.x,a.z);
                for(int i=1;i<=n;i++){
                    var q=Vector3.Lerp(a,b,(float)i/n);q.y=Town.Ground(q);
                    yield return (p,q);
                    p=q;
                }
            }
        }

        // Cada pie horneado se identifica en centímetros. Conservar los
        // índices usados por Breeze y mover también la luz y su volumen.
        internal static void Replantear(BakedTown art,List<Mesh> propios)
        {
            var cambios=new (float x,float z,float u,float v)[]{
                (-308.39f,-72.08f,-314.73f,-69.69f),
                (-305.83f,-67.05f,-309.42f,-62.4f),
                (-302.08f,-77.38f,-300.22f,-75.3f),
                (-297.87f,-68.55f,-295.5f,-68.82f),
                (-296.59f,-79.81f,-287.26f,-84.74f),
                (-292.79f,-49.8f,-294.67f,-42.15f),
                (-290.37f,-62f,-290.78f,-62.34f),
                (-289.74f,-83.02f,-284.9f,-81.5f),
                (-288.77f,-75.96f,-293.14f,-65.58f),
                (-288.64f,-89.41f,-291.39f,-90.41f),
                (-285.82f,-54.96f,-283.7f,-52.62f),
                (-283.04f,-65.61f,-276.64f,-70.16f),
                (-282.13f,-73.64f,-281.95f,-77.45f),
                (-279.73f,-27.45f,-286.85f,-28.01f),
                (-279.42f,-38.61f,-276.03f,-42.09f),
                (-279.33f,-53.85f,-268.97f,-59.63f),
                (-273.59f,-37.75f,-272.49f,-37.23f),
                (-272.87f,-32.01f,-263f,-26f),
                (-261.31f,-39.24f,-256f,-27f),
                (-253.67f,-42.51f,-250f,-32f),
                (-298.6f,-50.66f,-301f,-49f),
                (-270.74f,-46.23f,-263.66f,-52.34f),
                (-264.7f,-57.08f,-258.94f,-45.86f),
                (-262.72f,-61.32f,-258.88f,-64.5f),
                (-115.65f,-159.84f,-110f,-161f),
                (-131.72f,-155.38f,-138f,-152f),
                (-128.98f,-162.67f,-112f,-166f),
                (-125.36f,-153.25f,-125f,-145f),
                (-101.84f,-130.68f,-105f,-125f),
                (-133.35f,-150.25f,-136f,-148f),
                (-105.01f,-136.07f,-106f,-140f),
                (-245.01f,-63.39f,-253,-64),
                (-244.59f,-71.4f,-255,-71),
                (-239.98f,-83.19f,-247,-98),
                (-238.21f,-67.97f,-245,-47),
                (-237.8f,-54.05f,-232,-42),
                (-235.85f,-87.2f,-234,-104),
                (-230.78f,-66.1f,-226,-43),
                (-229.61f,-78.81f,-220,-105),
                (-228.92f,-56.13f,-220,-43),
                (-227.7f,-85.01f,-213,-103),
                (-224.75f,-75.3f,-206,-100),
                (-222.3f,-63.02f,-214,-43),
                (-222.18f,-94.05f,-200,-95),
                (-219.04f,-66.17f,-208,-43),
                (-210.05f,-75.13f,-194,-89),
                (-202.47f,-60.16f,-196,-43),
                (-200.75f,-64.63f,-189,-83),
                (-200.63f,-75.85f,-183,-78),
                (-199.59f,-48.25f,-184,-38),
                (-191.86f,-53.0f,-168,-61),
                (-187.56f,-94.33f,-185,-121),
                (-184.23f,-54.44f,-171,-68),
                (-183.19f,-114.49f,-171,-131),
                (-177.4f,-99.94f,-142,-101),
                (-176.49f,-113.45f,-164,-134),
                (-167.46f,-108.08f,-157,-135),
                (-166.68f,-97.87f,-134,-111),
                (-163.82f,-90.65f,-136,-117),
                (-161.8f,-111.01f,-150,-134),
                (-160.18f,-84.96f,-166,-46),
                (-157.01f,-89.02f,-138,-123),
                (-155.53f,-94.1f,-143,-130),
                (-153.95f,-112.13f,-166,-39),
                (-149.48f,-102.76f,-257,-90),
            };
            MoverPies(art,propios,"Les Hortes",new Bounds(new Vector3(-206,-7,-96),new Vector3(220,50,148)),cambios);
            var raiz=Studio.Group(art.transform,"Les Hortes · perímetro");
            var pabellon=Studio.Group(raiz,"Pabellón");
            pabellon.SetPositionAndRotation(Pabellon+Vector3.up*1.1f,Giro);
            pabellon.gameObject.AddComponent<BoxCollider>().size=new Vector3(15,4.4f,11.4f);
            for(int i=0;i<6;i++){
                var pilar=Studio.Group(raiz,"Pilar");
                var pie=Pilar(i);
                float altura=Town.Ground(new Vector3(-230,0,-66))+3.8f-pie.y;
                pilar.position=pie+Vector3.up*(altura*.5f);
                pilar.gameObject.AddComponent<BoxCollider>().size=new Vector3(.51f,altura,.51f);
            }
            foreach(var (a,b) in Tramos()){
                var eje=b-a;eje.y=0;
                var pieza=Studio.Group(raiz,"Verja");
                pieza.SetPositionAndRotation((a+b)*.5f+Vector3.up*1.12f,Quaternion.LookRotation(eje));
                pieza.gameObject.AddComponent<BoxCollider>().size=new Vector3(.26f,2.38f+Abs(a.y-b.y),eje.magnitude);
            }
            foreach(var pieza in Equipamiento()){
                // VehicleWorld owns the complete interactive car body and
                // collider. Do not leave a second static BoxCollider at the
                // authored parking coordinate.
                if(pieza.tipo==Uso.Coche)continue;
                var cuerpo=Studio.Group(raiz,pieza.tipo.ToString());
                cuerpo.SetPositionAndRotation(pieza.pie+Vector3.up*(pieza.talla.y*.5f),pieza.giro);
                cuerpo.gameObject.AddComponent<BoxCollider>().size=pieza.talla;
            }
            Physics.SyncTransforms();
        }

        internal static void MoverPies(BakedTown art,List<Mesh> propios,string nombre,Bounds zona,
            (float x,float z,float u,float v)[] cambios,bool buscarTrasPiezasDesconocidas=false)
        {
            var deltas=new Vector3[cambios.Length];
            for(int j=0;j<cambios.Length;j++){
                var c=cambios[j];
                deltas[j]=PlazaSolids.Pie(c.u,c.v)-PlazaSolids.Pie(c.x,c.z);
            }
            int Buscar(Vector3 p,float margen=.03f){
                if(!zona.Contains(p))return -1;
                for(int j=0;j<cambios.Length;j++){
                    var c=cambios[j];
                    if(Abs(p.x-c.x)<margen&&Abs(p.z-c.z)<margen)return j;
                }
                return -1;
            }
            var usados=new HashSet<int>();
            foreach(var filtro in art.GetComponentsInChildren<MeshFilter>(true)){
                var src=filtro.sharedMesh;
                if(!src||!src.isReadable||filtro.gameObject.layer==8||!zona.Intersects(src.bounds))continue;
                int id=src.name.EndsWith("[0]")?0:src.name.EndsWith("[1]")?1:-1;
                if(id<0||src.vertexCount%4!=0)continue;
                var uv=src.uv;
                if(uv.Length!=src.vertexCount||System.Array.Exists(uv,t=>t.y>=.5f))continue;
                var v=src.vertices;
                bool cambio=false;
                for(int i=0;i<v.Length;){
                    int n=Town.CotaCasco.Pieza(id,v,uv,i,out var pie);
                    if(n==0||i+n>v.Length){
                        if(!buscarTrasPiezasDesconocidas)break;
                        i+=4;continue;
                    }
                    int j=Buscar(pie,id==1?1.05f:.03f);
                    if(j>=0){
                        for(int k=i;k<i+n;k++)v[k]+=deltas[j];
                        cambio=true;
                        if(id==0)usados.Add(j);
                    }
                    i+=n;
                }
                if(!cambio)continue;
                var mesh=Object.Instantiate(src);
                mesh.name=src.name;mesh.vertices=v;mesh.RecalculateBounds();
                propios.Add(mesh);filtro.sharedMesh=mesh;
            }
            if(usados.Count!=cambios.Length)
                Debug.LogWarning($"[TT] {nombre} · {usados.Count}/{cambios.Length} elementos identificados");
            foreach(var caja in art.GetComponentsInChildren<BoxCollider>(true)){
                int j=Buscar(caja.transform.position);
                if(usados.Contains(j))caja.transform.position+=deltas[j];
            }
            void Anclas(Vector3[] puntos,float margen){
                for(int i=0;i<puntos.Length;i++){
                    int j=Buscar(puntos[i],margen);
                    if(usados.Contains(j))puntos[i]+=deltas[j];
                }
            }
            Anclas(art.trees,.03f);Anclas(art.lamps,1.05f);
            Anclas(art.benches,.03f);
            foreach(var cartel in art.signs)if(cartel){
                int j=Buscar(cartel.transform.position,.14f);
                if(usados.Contains(j))cartel.transform.position+=deltas[j];
            }
            Debug.Log($"[TT] {nombre} - {usados.Count} elementos recolocados");
        }
    }
}
