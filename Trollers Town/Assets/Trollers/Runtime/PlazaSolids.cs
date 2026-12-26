using UnityEngine;

namespace TT
{
    // One source of truth for the runtime physics and the offline server
    // export. Keep the low parapet separate from the tall central shaft.
    public static class PlazaSolids
    {
        // Coordenadas locales X este, Z sur. El plátano conserva el anclaje
        // original. El paso de Major discurre al oeste del quiosco.
        public const float FuenteX=4.45f, FuenteZ=-31.44f;
        public const float QuioscoX=-1.60f, QuioscoZ=-27.10f, Giro=170f;
        static readonly Vector2[] anteriores={
            new Vector2(-2,-32),new Vector2(9.5f,-30),new Vector2(-1.5f,-25),
            new Vector2(2.4f,-6),new Vector2(12.246567f,-22.85754f),
            new Vector2(-8.6f,9),new Vector2(-3.3f,16)
        };
        static readonly float[] fila={-20.6f,-14.8f,-9.3f,-3.2f,2.5f,9f,17.4f};
        public static Vector3 Pie(float x,float z)
        {
            var p=new Vector3(x,0,z);
            p.y=Town.Ground(p);
            return p;
        }
        static float Eje(float z)=>-5.56f-.164f*z;
        public static bool EnFila(Vector3 p)=>p.z>=fila[0]-.01f && p.z<=fila[fila.Length-1]+.01f
            && Mathf.Abs(p.x-Eje(p.z))<.015f;
        public static Vector3 Asiento(Vector3 pie)=>pie+Quaternion.Euler(0,-9.31f,0)*new Vector3(.65f,0,.98f);

        // Se ejecuta también al exportar. Los índices de árboles y de reparto
        // no cambian. Una segunda aplicación no vuelve a desplazar los troncos.
        public static Vector3 Jardin=>Pie(-5.85f,15.55f);
        public static bool DelHotel(Vector3 p)=>Mathf.Abs(p.x+5.85f)<.01f&&Mathf.Abs(p.z-15.55f)<.01f;
        public static readonly Vector2[] Columnas={
            new Vector2(.48f,-21.96f),new Vector2(-1.68f,-6.98f),new Vector2(-4.21f,8.48f)
        };
        // Pies originales de Lamp, distintos del centro del difusor en art.lamps.
        static readonly Vector2[] antiguos={
            new Vector2(-10,19),new Vector2(-6,-6.5f),new Vector2(7,-17),
            new Vector2(7.33244f,-32.48236f),new Vector2(2.7f,5.4f),
            new Vector2(-10.61041f,16.98516f),new Vector2(-6.18402f,-12.69484f),
            new Vector2(12.88368f,-26.22499f),new Vector2(-4,-21)
        };
        static bool Cerca(Vector3 p,float radio){
            if(p.x< -13||p.x>15||p.z< -35||p.z>21)return false;
            var q=new Vector2(p.x,p.z);
            foreach(var pie in antiguos)if((q-pie).sqrMagnitude<radio*radio)return true;
            return false;
        }
        // Solo se modifican copias de los lotes de mobiliario. Conservar
        // los índices de fachada para la sustitución posterior de alzados.
        internal static bool SurtidorHistoria(Vector3 p)=>Mathf.Abs(p.x+5.8f)<.025f&&Mathf.Abs(p.z-5.1f)<.025f;
        internal static bool CabinaHistoria(Vector3 p,float margen=.025f)=>new Vector2(p.x+7,p.z-12).sqrMagnitude<margen*margen;

        static void Extraer(BakedTown city,MeshFilter lote,Vector3[] vertices,Vector2[] uv,int inicio,int cantidad,
            System.Collections.Generic.List<Mesh> propias)
        {
            // Town.Quad usa cuatro vértices independientes por cara. Se
            // conservan ambos lados del atlas, incluidos los emisores.
            var src=lote.sharedMesh;
            var pieza=new Mesh{name=src.name+" · Historia"};
            pieza.SetVertices(vertices,inicio,cantidad);
            pieza.SetNormals(src.normals,inicio,cantidad);
            pieza.SetUVs(0,uv,inicio,cantidad);
            var indices=new int[cantidad/4*6];
            for(int i=0,k=0;i<cantidad;i+=4){
                indices[k++]=i;indices[k++]=i+1;indices[k++]=i+2;
                indices[k++]=i;indices[k++]=i+2;indices[k++]=i+3;
            }
            pieza.triangles=indices;
            propias.Add(pieza);
            var nodo=Studio.Group(city.Historia,pieza.name).gameObject;
            nodo.AddComponent<MeshFilter>().sharedMesh=pieza;
            var original=lote.GetComponent<MeshRenderer>();
            var renderer=nodo.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=original.sharedMaterial;
            renderer.shadowCastingMode=original.shadowCastingMode;
        }
        public static void Alumbrado(BakedTown city,System.Collections.Generic.List<Mesh> propias)
        {
            foreach(var f in city.GetComponentsInChildren<MeshFilter>()){
                Mesh src=f.sharedMesh;
                if(!src||!src.isReadable||f.gameObject.layer==8||
                   !(src.name.EndsWith("[0]")||src.name.EndsWith("[1]")||src.name.EndsWith("[2]"))||
                   !src.bounds.Intersects(new Bounds(new Vector3(1,2,-7),new Vector3(29,6,57))))continue;
                var uv=src.uv;
                var v=src.vertices;
                bool cambio=false;
                int Tono(int i)=>(int)(uv[i].x*8)+8*(int)(uv[i].y*16);
                // GeoIbi termina con las dos cajas del cartel central. El
                // surtidor de Town.Fountain separa cuerpo, luz y chorro.
                bool opaco=src.name.EndsWith("[0]");
                for(int j=0;j+24<=uv.Length;j+=4){
                    var centro=(v[j]+v[j+6])*.5f;
                    int n=0;
                    if(opaco&&j+144<=uv.Length&&Tono(j)==27&&Tono(j+24)==31&&CabinaHistoria(centro))n=144;
                    if(!opaco&&Tono(j)==40&&CabinaHistoria(centro,.9f))n=24;
                    if(opaco&&j+48<=uv.Length&&Tono(j)==28&&Tono(j+24)==25&&
                       Mathf.Abs(centro.x+3.2f)<.01f&&Mathf.Abs(centro.z-3.1f)<.01f)n=48;
                    if(opaco&&j+416<=uv.Length&&Tono(j)==17&&Tono(j+64)==28&&SurtidorHistoria(v[j+4]))n=416;
                    if(!opaco&&j+48<=uv.Length&&Tono(j)==40&&Tono(j+24)==50&&
                       new Vector2(centro.x+5.8f,centro.z-5.1f).sqrMagnitude<.04f)n=48;
                    // El arbolado próximo ya usa la nueva fila. Retirar también
                    // el alcorque del árbol antiguo, que no oculta el shader.
                    bool arbol=false;
                    if(opaco&&Tono(j)==20&&j+280<=uv.Length&&Tono(j+64)==39){
                        int tam=Town.CotaCasco.Pieza(0,v,uv,j,out var pie);
                        foreach(var p in anteriores)
                            if((new Vector2(pie.x,pie.z)-p).sqrMagnitude<.0001f&&j+tam<=v.Length){
                                n=tam;arbol=true;break;
                            }
                    }
                    if(n==0)continue;
                    if(!arbol)Extraer(city,f,v,uv,j,n,propias);
                    for(int k=j;k<j+n;k++)v[k]=centro;
                    cambio=true;j+=n-4;
                }
                if(src.name.EndsWith("[2]")&&!cambio)continue;
                for(int i=0;i<uv.Length;i++){
                    int k=(int)(uv[i].x*8)+8*(int)(uv[i].y*16);
                    if(k!=24&&k!=25&&k!=42&&k!=58)continue;
                    if(!Cerca(v[i],k==24||k==42?1.43f:1.04f))continue;
                    v[i].y-=8;
                    cambio=true;
                }
                if(!cambio)continue;
                Mesh m=Object.Instantiate(src);
                m.name=src.name;
                m.vertices=v;
                propias.Add(m);
                f.sharedMesh=m;
            }
        }

        public static void Replantear(BakedTown city)
        {
            if(!city.Historia){
                city.Historia=Studio.Group(city.transform,"La Palla · Historia");
                city.Historia.gameObject.SetActive(false);
                foreach(var caja in city.GetComponentsInChildren<BoxCollider>(true)){
                    var p=caja.transform.position;
                    if((SurtidorHistoria(p)&&Mathf.Abs(caja.size.y-1.6f)<.001f)||
                       (CabinaHistoria(p)&&Mathf.Abs(caja.size.y-2.54f)<.001f))
                    {
                        // La instancia de Viernes mantiene su jerarquía también en el editor.
                        Object.Instantiate(caja,city.Historia,true);
                        caja.gameObject.SetActive(false);
                    }
                }
                for(int i=0;i<city.signs.Length;i++){
                    var cartel=city.signs[i];
                    if(!cartel)continue;
                    var p=cartel.transform.position;
                    if((cartel.text=="WC"&&CabinaHistoria(p,1))||
                       (cartel.text=="AIGUA"&&new Vector2(p.x+5.8f,p.z-5.1f).sqrMagnitude<.04f)||
                       (cartel.text=="PLAÇA DE LA PALLA"&&new Vector2(p.x+3.2f,p.z-3.1f).sqrMagnitude<.04f))
                    {
                        city.signs[i]=Object.Instantiate(cartel,city.Historia,true);
                        cartel.gameObject.SetActive(false);
                    }
                }
            }
            BoxCollider[] cajas=null;
            if(System.Array.Exists(city.lamps,p=>Cerca(p,.93f))){
                cajas=city.GetComponentsInChildren<BoxCollider>(true);
                foreach(var c in cajas)
                    if(Cerca(c.transform.position,.02f)&&(c.size-new Vector3(.2f,4,.2f)).sqrMagnitude<.0001f)
                        c.gameObject.SetActive(false);
                var luces=new System.Collections.Generic.List<Vector3>(city.lamps);
                luces.RemoveAll(p=>Cerca(p,.93f));
                foreach(var q in Columnas)luces.Add(Pie(q.x,q.y)+Vector3.up*3.71f);
                // Proyectores de Major y farol mural de Manuel Soler.
                luces.Add(Pie(-1.22f,-35.28f)+Vector3.up*4.74f);
                luces.Add(Pie(-8.04f,-29.03f)+Vector3.up*4.37f);
                luces.Add(Pie(23.51f,-20.71f)+Vector3.up*4.38f);
                city.lamps=luces.ToArray();
            }
            if(city.decorative!=null)for(int j=0;j<city.decorative.Length;j++){
                var p=city.decorative[j];
                if(Mathf.Abs(p.x-3)>.01f||Mathf.Abs(p.z+18)>.01f)continue;
                // El prisma rectangular de GeoIbi también está horneado.
                // Lo sustituye el pretil de cinco secciones de Install.
                cajas=city.GetComponentsInChildren<BoxCollider>(true);
                foreach(var caja in cajas)
                    if((caja.transform.position-p-Vector3.up*.42f).sqrMagnitude<.0004f &&
                       (caja.size-new Vector3(2.48f,.86f,2.45f)).sqrMagnitude<.0001f)
                        caja.gameObject.SetActive(false);
                city.decorative[j]=Pie(FuenteX,FuenteZ);
            }
            if(city.trees==null)return;
            if(!System.Array.Exists(city.trees,DelHotel)){
                System.Array.Resize(ref city.trees,city.trees.Length+1);
                city.trees[city.trees.Length-1]=Jardin;
            }
            for(int j=0;j<city.trees.Length;j++){
                var p=city.trees[j];
                if(Mathf.Abs(p.x)>13||Mathf.Abs(p.z)>33)continue;
                for(int k=0;k<fila.Length;k++){
                    if((new Vector2(p.x,p.z)-anteriores[k]).sqrMagnitude>.0001f)continue;
                    var destino=Pie(Eje(fila[k]),fila[k]);
                    if(cajas==null)cajas=city.GetComponentsInChildren<BoxCollider>(true);
                    foreach(var caja in cajas){
                        if((caja.transform.position-p-Vector3.up*1.52f).sqrMagnitude>.0004f)continue;
                        caja.transform.position+=destino-p;
                        break;
                    }
                    city.trees[j]=destino;
                    break;
                }
            }
        }

        public static readonly Vector2[] Piedra={
            new Vector2(1.37f,-24.12f),new Vector2(2.91f,-23.93f),
            new Vector2(4.44f,-24.35f),new Vector2(5.76f,-25.13f)
        };
        public static void Install(Transform parent)
        {
            void Body(string label,float x,float z,float width,float height,float depth,float yaw=0)
            {
                var t=new GameObject(label).transform;
                t.SetParent(parent,false);
                t.position=Pie(x,z)+Vector3.up*(height*.5f);
                t.rotation=Quaternion.Euler(0,yaw,0);
                t.gameObject.AddComponent<BoxCollider>().size=new Vector3(width,height,depth);
            }
            foreach(var q in Columnas)Body("La Palla · luminaria",q.x,q.y,.15f,3.98f,.15f);
            var jardin=Jardin;
            Body("La Palla · tronco sur",jardin.x,jardin.z,.67f,9,.67f);
            for(int i=0;i<4;i++)Body("La Palla · jardinera",jardin.x,jardin.z,3.68f,.65f,1.52f,i*45);
            Body("La Palla · banco del plátano",2.56f,-27.91f,3.83f,.46f,1.42f);
            Body("La Palla · banco del plátano",2.56f,-27.91f,2.77f,.46f,2.77f);
            Body("La Palla · banco del plátano",2.56f,-27.91f,1.42f,.46f,3.83f);
            foreach(float z in fila){
                var p=Asiento(Pie(Eje(z),z));
                Body("La Palla · banco",p.x,p.z,1.93f,.44f,.56f,-9.31f);
            }
            foreach(var p in Piedra)Body("La Palla · piedra",p.x,p.y,.58f,.47f,.58f,-9.31f);
            // Five intersecting sections fit the ellipse to within a step.
            Body("La Palla · pretil",FuenteX,FuenteZ,4.44f,.79f,1.18f);
            Body("La Palla · pretil",FuenteX,FuenteZ,4.03f,.79f,1.91f);
            Body("La Palla · pretil",FuenteX,FuenteZ,3.54f,.79f,2.38f);
            Body("La Palla · pretil",FuenteX,FuenteZ,2.68f,.79f,2.91f);
            Body("La Palla · pretil",FuenteX,FuenteZ,1.51f,.79f,3.25f);
            Body("La Palla · columna",FuenteX,FuenteZ,.83f,2.04f,.83f);
            Body("Quiosc · mostrador",QuioscoX,QuioscoZ,2.94f,2.50f,2.15f,Giro);
        }
    }
}
