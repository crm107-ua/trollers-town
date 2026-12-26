using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TT
{
    // Partición del terreno de GeoIbi. Cada fragmento conserva su plano y
    // pertenece a un único acabado. El collider original no se modifica.
    internal sealed class SueloCasco
    {
        const int Original=0, Asfalto=1, Bordillo=2, Losa=3, Granito=4;
        readonly List<Recinto> plano=new();
        readonly List<Recinto> locales=new();
        readonly List<Recinto> relleno=new();

        [System.Serializable] sealed class RedPeatonal
        {
            [System.Serializable] internal sealed class Tramo
            {
                public float ax,az,bx,bz,boca,margen;
            }
            public Tramo[] tramos;
        }
        readonly Stack<List<Vector3>> libres=new();
        readonly List<Vector3> puntos=new();
        readonly List<int>[] caras={new(),new(),new(),new(),new()};

        sealed class Recinto
        {
            internal readonly int tipo;
            internal readonly Vector2[] vertices;
            internal readonly Rect limites;
            internal Recinto(int tipo,Vector2[] vertices)
            {
                this.tipo=tipo;
                this.vertices=vertices;
                var min=vertices[0];var max=min;
                foreach(var p in vertices){min=Vector2.Min(min,p);max=Vector2.Max(max,p);}
                limites=Rect.MinMaxRect(min.x,min.y,max.x,max.y);
            }
        }

        internal void SeccionVial(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Vector2 e,Vector2 f,bool cruce)
        {
            void Banda(int tipo,Vector2 p,Vector2 q,Vector2 r,Vector2 s){
                var u=q-p;var v=s-p;
                plano.Add(new Recinto(tipo,u.x*v.y>u.y*v.x?new[]{p,q,r,s}:new[]{s,r,q,p}));
            }
            // El carril continúa por la intersección. A partir del límite
            // del aparcamiento se conserva la entrada de la vía transversal.
            Banda(Asfalto,a,b,e,d);
            if(cruce)return;
            var i=Vector2.MoveTowards(b,c,.16f);var j=Vector2.MoveTowards(e,f,.16f);
            Banda(Bordillo,b,i,j,e);
            Banda(Losa,i,c,f,j);
        }

        // Las calzadas se unen antes de calcular sus bordes. Un ramal
        // atraviesa el bordillo de la calle receptora sin dejar isletas.
        internal SueloCasco(RegistroIbi registro)
        {
            void Secciones(int tipo,float margen,params (float x,float z,float radio)[] estaciones){
                Vector2 Punto(int i)=>new(estaciones[i].x,estaciones[i].z);
                Vector2 Normal(int i){
                    var e=(Punto(i+1)-Punto(i)).normalized;
                    return new Vector2(-e.y,e.x);
                }
                var anterior=Normal(0)*(estaciones[0].radio+margen);
                for(int i=1;i<estaciones.Length;i++){
                    var a=Punto(i-1);var b=Punto(i);
                    var n=Normal(i-1);
                    var bis=i==estaciones.Length-1?n:n+Normal(i);
                    var fin=bis*((estaciones[i].radio+margen)/Vector2.Dot(n,bis));
                    plano.Add(new Recinto(tipo,new[]{a-anterior,b-fin,b+fin,a+anterior}));
                    anterior=fin;
                }
            }
            void Eje(int tipo,float ancho,params Vector2[] eje)=>
                Secciones(tipo,0,System.Array.ConvertAll(eje,p=>(p.x,p.y,ancho)));
            var recurso=Resources.Load<TextAsset>("RedPeatonal");
            var tramos=JsonUtility.FromJson<RedPeatonal>(recurso.text).tramos;
            void Red(int tipo,float margen){
                // Semiancho de calzada en cada estación. En un chaflán ambos
                // tramos terminan en la misma sección, incluso si cambia la vía.
                void Calle(params (float x,float z,float radio)[] estaciones)=>Secciones(tipo,margen,estaciones);
                // Conill, Sant Vicent, Castalla y entrada de les Ànimes.
                Eje(tipo,1.92f+margen,new(-31.1f,-40.4f),new(-48.44f,-1.37f),new(-54.3f,11.8f),
                    new(-80.3f,34.4f),new(-91.4f,44.5f),new(-144.9f,83.5f));
                Eje(tipo,1.92f+margen,new(-91.4f,44.5f),new(-73.2f,68.5f));
                Eje(tipo,1.83f+margen,new(-66.6f,-9.71f),new(-48.44f,-1.37f));
                // Sant Roc enlaza la plaza con Doctor Ochoa y Sanchis Banús.
                Calle((-16.1f,32,1.72f),(-24.5f,76.8f,1.75f),(-28.4f,111.6f,1.86f),
                    (-29.2f,124.9f,1.96f),(-21.2f,154.4f,2.1f),(27.3f,193.9f,2.35f),
                    (38.3f,227.5f,2.6f),(49.9f,262.1f,2.85f),(62.4f,296.5f,2.85f));
                Eje(tipo,2.54f+margen,new(-29.2f,124.9f),new(48.5f,136.58f));
                Eje(tipo,2.85f+margen,new(38.3f,227.5f),new(-9.6f,239.2f));
                Eje(tipo,2.85f+margen,new(27.3f,193.9f),new(41.7f,179.2f),new(77.3f,155.6f));
                Eje(tipo,3.35f+margen,new(41.7f,179.2f),new(68.9f,219.7f),new(115.57f,290.6f));
                // Constitución, Ravalet y Sant Josep.
                Calle((41.7f,179.2f,2.86f),(40.76f,166.32f,2.86f),(83.76f,-3,2.86f),
                    (91,-3.95f,2.57f),(118,-30.8f,2.57f),(128,-40.45f,2.52f),(139,-51.7f,2.475f),
                    (164,-78.6f,2.525f),(198.6f,-114.45f,2.57f));
                Eje(tipo,2.44f+margen,new(84,-3),new(105.8f,18.5f));
                Eje(tipo,2.63f+margen,new(69.15f,54.55f),new(104,83));
                Calle((198.6f,-114.45f,2.525f),(226,-97.5f,2.525f),(255,-81,2.53f),
                    (319.15f,-42.85f,2.53f),(348,-32.6f,2.8f),(352,-31,3.76f),
                    (396.4f,-14.4f,3.76f),(400,-12.7f,3.53f),(500.9f,21.7f,3.53f));
                Calle((198.6f,-114.45f,2.525f),(201.5f,-119.1f,1.625f),
                    (207.1f,-128,1.625f),(217,-158.58f,1.625f));
                Eje(tipo,2.285f+margen,new(255,-81),new(276,-143));
                Eje(tipo,2.68f+margen,new(396.4f,-14.4f),new(395,-125));
                // Les Eres pasa de plataforma estrecha a doble sentido.
                Calle((89,-191,1.62f),(141,-177,1.62f),(144,-176.54f,2.1f),
                    (148,-176.4f,4.14f),(151,-175.6f,4.6f),
                    (177,-168.7f,4.6f),(217,-158.58f,4.6f),(240,-152.5f,4.6f),
                    (276,-143,4.6f),(335,-127,4.61f),(395,-125,4.65f),
                    (483,-129.8f,4.59f),(576,-133,4.725f),(662,-137,4.78f),(705,-138,4.78f));
                foreach(var t in tramos)if(t.boca>0&&tipo!=Losa)
                    Eje(tipo,t.boca+margen,new(t.ax,t.az),new(t.bx,t.bz));
            }
            Red(Asfalto,0);
            FacadeRelief.TrazarVilanova(this);
            Red(Bordillo,.16f);
            // Plataforma peatonal entre fachadas. Las bandas incluyen los
            // retranqueos de los bajos y se cortan contra la red anterior.
            Eje(Granito,6,new(-54.3f,11.8f),new(-12.7f,17.4f));
            Eje(Granito,8.5f,new(-36.2f,-33.5f),new(-7,-26));
            // Paso de Conill a Major entre las dos medianeras de MPR20 y M44.
            Eje(Granito,7,new(-31,-46),new(-3,-43));
            Eje(Granito,9,new(-31.1f,-36),new(-29,-54));
            Eje(Granito,5.6f,new(-29,-54),new(-28.25f,-68),new(-28.12f,-102));
            // Quatre Cantons enlaza las dos plataformas peatonales.
            Eje(Granito,3.8f,new(9.4f,-118.94f),new(34.36f,-115.1f));
            Eje(Granito,4.35f,new(.4f,-69),new(9.4f,-118.94f),new(12.33f,-166.04f),new(12.83f,-197.43f));
            Eje(Granito,4.25f,new(13.9f,-19.86f),new(20.67f,-52.22f),new(34.36f,-115.1f),
                new(40.5f,-128.7f),new(55.07f,-156.36f),new(72.76f,-199.05f));
            Eje(Granito,13,new(4,-35.3f),new(-7.3f,31.8f));
            Eje(Granito,8,new(14,-34.5f),new(12.6f,-20));
            Eje(Granito,6.5f,new(8,-22.3f),new(84,-3.6f));
            // Ensanche entre PPMS2 y PPMS8, hasta el testero de PPCT5.
            Eje(Granito,12,new(41,-13),new(66,-7));
            Eje(Granito,3.2f,new(319.15f,-42.85f),new(324.11f,-63),new(326.78f,-77),
                new(326.86f,-83.3f),new(335,-127));
            Red(Losa,4.7f);
            // Completar retranqueos desde las fachadas registradas. El vector
            // exterior coincide con el de Alzado y no cruza la calzada original.
            if(registro!=null)foreach(var frente in registro.frentes){
                var a=new Vector2(frente.ax,frente.az);var b=new Vector2(frente.bx,frente.bz);
                var eje=(b-a).normalized;
                var exterior=new Vector2(eje.y,-eje.x);
                a-=eje*.4f;b+=eje*.4f;
                relleno.Add(new Recinto(Losa,new[]{a+exterior*5,b+exterior*5,b-exterior*.3f,a-exterior*.3f}));
            }
            // El triángulo entre Ferran y Waksman incluye la entrada del mercado.
            relleno.Add(new Recinto(Losa,new Vector2[]{new(27,194),new(42,178),new(70,220),new(38,229)}));
            foreach(var t in tramos)if(t.boca>0){
                var a=new Vector2(t.ax,t.az);var b=new Vector2(t.bx,t.bz);
                var dir=(b-a).normalized;
                var d=new Vector2(-dir.y,dir.x)*(t.boca+3.4f);
                relleno.Add(new Recinto(Losa,new[]{a-d,b-d,b+d,a+d}));
            }
            // En avenidas y accesos con trazado propio sólo rellenar el
            // terreno urbano sobrante. Conservar jardines, isletas y pasos.
            foreach(var t in tramos)if(t.margen>0&&t.boca==0){
                var a=new Vector2(t.ax,t.az);var b=new Vector2(t.bx,t.bz);
                var u=(b-a).normalized;
                var d=new Vector2(-u.y,u.x)*t.margen;
                a-=u*2;b+=u*2;
                relleno.Add(new Recinto(Losa,new[]{a-d,b-d,b+d,a+d}));
            }
        }

        List<Vector3> Pedir()=>libres.Count==0?new List<Vector3>(8):libres.Pop();
        void Devolver(List<Vector3> p){p.Clear();libres.Push(p);}
        void Emitir(List<Vector3> p,int tipo)
        {
            int k=puntos.Count;
            puntos.AddRange(p);
            for(int i=2;i<p.Count;i++){
                if(Vector3.Cross(p[i-1]-p[0],p[i]-p[0]).y<=0)continue;
                var cara=caras[tipo];
                cara.Add(k);cara.Add(k+i-1);cara.Add(k+i);
            }
        }

        static bool Separados(List<Vector3> cara,Vector2[] borde)
        {
            // Comprobar los ejes de ambas figuras. Las caras del terreno
            // tienen sentido horario en XZ y los recintos, antihorario.
            var u=cara[cara.Count-1];
            foreach(var v in cara){
                float x=v.x-u.x,z=v.z-u.z;
                if(x!=0||z!=0){
                    bool separado=true;
                    foreach(var q in borde)
                        if(x*(q.y-u.z)<z*(q.x-u.x)){separado=false;break;}
                    if(separado)return true;
                }
                u=v;
            }
            for(int j=0;j<borde.Length;j++){
                var a=borde[j];var d=borde[(j+1)%borde.Length]-a;
                bool fuera=true;
                foreach(var q in cara)
                    if(d.x*(q.z-a.y)>d.y*(q.x-a.x)){fuera=false;break;}
                if(fuera)return true;
            }
            return false;
        }

        // Recorte convexo. Al cortar una arista se comparte exactamente el
        // mismo vértice entre ambas partes, con su altura interpolada.
        void Repartir(List<Vector3> p,int desde)
        {
            if(p.Count<3)return;
            var min=p[0];var max=min;
            foreach(var v in p){min=Vector3.Min(min,v);max=Vector3.Max(max,v);}
            var caja=Rect.MinMaxRect(min.x,min.z,max.x,max.z);
            for(int i=desde;i<locales.Count;i++){
                var zona=locales[i];
                if(!zona.limites.Overlaps(caja))continue;
                var borde=zona.vertices;
                // Una diagonal larga puede cruzar la caja del triángulo sin
                // tocarlo. Descartarla antes de producir fragmentos exteriores.
                if(Separados(p,borde))continue;
                var resto=p;
                bool fuera=false;
                for(int j=0;j<borde.Length;j++){
                    var a=borde[j];var d=borde[(j+1)%borde.Length]-a;
                    float Lado(Vector3 q)=>d.x*(q.z-a.y)-d.y*(q.x-a.x);
                    int dentro=0;
                    foreach(var q in resto)if(Lado(q)>=0)dentro++;
                    if(dentro==resto.Count)continue;
                    if(dentro==0){
                        if(resto==p){fuera=true;break;}
                        Repartir(resto,i+1);Devolver(resto);
                        return;
                    }
                    var si=Pedir();var no=Pedir();
                    var u=resto[resto.Count-1];float du=Lado(u);
                    foreach(var v in resto){
                        float dv=Lado(v);
                        if(du<0&&dv>0||du>0&&dv<0){
                            var corte=Vector3.LerpUnclamped(u,v,du/(du-dv));
                            si.Add(corte);no.Add(corte);
                        }
                        if(dv<=0)no.Add(v);
                        if(dv>=0)si.Add(v);
                        u=v;du=dv;
                    }
                    Repartir(no,i+1);Devolver(no);
                    if(resto!=p)Devolver(resto);
                    resto=si;
                }
                if(fuera)continue;
                Emitir(resto,zona.tipo);
                if(resto!=p)Devolver(resto);
                return;
            }
            Emitir(p,Original);
        }

        internal Mesh Revestir(MeshRenderer renderer,Material[] materiales)
        {
            var filtro=renderer.GetComponent<MeshFilter>();
            var src=filtro?filtro.sharedMesh:null;
            // Sólo lotes triangulados por GeoIbi.Surface y CotaCasco.
            if(!src||!src.isReadable||src.subMeshCount!=1||src.vertexCount%3!=0||
               src.GetIndexCount(0)!=src.vertexCount||src.GetTopology(0)!=MeshTopology.Triangles)return null;
            var b=src.bounds;
            var limites=Rect.MinMaxRect(b.min.x,b.min.z,b.max.x,b.max.z);
            locales.Clear();
            foreach(var r in plano)if(r.limites.Overlaps(limites))locales.Add(r);
            int clase=(int)renderer.sharedMaterial.GetFloat("_DetailNormalMapScale");
            if(clase==22||clase==54)
                foreach(var r in relleno)if(r.limites.Overlaps(limites))locales.Add(r);
            if(locales.Count==0||clase==48||clase==34||clase==38)return null;
            puntos.Clear();
            foreach(var lista in caras)lista.Clear();
            var v=src.vertices;
            var tri=Pedir();
            for(int i=0;i<v.Length;i+=3){
                tri.Clear();tri.Add(v[i]);tri.Add(v[i+1]);tri.Add(v[i+2]);
                Repartir(tri,0);
            }
            Devolver(tri);
            if(caras[Original].Count==puntos.Count&&puntos.Count==v.Length)return null;
            var mesh=new Mesh{name=src.name+" · pavimento"};
            if(puntos.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(puntos);
            var uv=new List<Vector2>(puntos.Count);
            foreach(var q in puntos)uv.Add(new Vector2(q.x,q.z)*.25f);
            mesh.SetUVs(0,uv);
            var usados=new List<Material>();
            int total=0;
            foreach(var lista in caras)if(lista.Count>0)total++;
            mesh.subMeshCount=total;
            for(int j=0;j<caras.Length;j++)if(caras[j].Count>0){
                mesh.SetTriangles(caras[j],usados.Count,false);
                usados.Add(j==Original?renderer.sharedMaterial:materiales[j]);
            }
            mesh.RecalculateBounds();mesh.RecalculateNormals();
            filtro.sharedMesh=mesh;
            renderer.sharedMaterials=usados.ToArray();
            return mesh;
        }
    }
}
