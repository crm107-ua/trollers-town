using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Town
    {
        // Las cotas del MDT son ortométricas. En el mundo local conservamos
        // la altura de misión y reconstruimos solo los desniveles respecto a ella.
        internal sealed class CotaCasco
        {
            readonly int nx,nz;
            readonly float x0,z0,paso;
            readonly byte[] datos;
            readonly float referencia;
            readonly int xMin=-44,xMax=156,zMin=-267,zMax=-119;
            readonly int cx,cz,radio,nucleo;
            readonly CotaCasco casco;
            public CotaCasco(TextAsset asset,int monte,CotaCasco anterior=null)
            {
                casco=anterior;
                if(monte!=0){
                    cx=monte==1?-640:232;cz=monte==1?-152:-430;
                    radio=monte==1?108:68;nucleo=monte==1?21:18;
                    xMin=cx-radio-8;xMax=cx+radio+8;
                    zMin=FloorToInt((cz-radio-8+203)/4f)*4-203;
                    zMax=CeilToInt((cz+radio+8+203)/4f)*4-203;
                }
                if(monte==0){
                    var calles=Resources.Load<TextAsset>("RasantesIbi");
                    if(calles){
                        using var lector=new BinaryReader(new MemoryStream(calles.bytes));
                        while(lector.BaseStream.Position<lector.BaseStream.Length){
                            int x=lector.ReadInt16(),z=lector.ReadInt16();
                            float y=lector.ReadSingle();
                            if(x%Paso!=0||(z+203)%Paso!=0||Margen(x,z)<44)
                                throw new InvalidDataException("RasantesIbi · nodo fuera de la retícula");
                            nodos.Add(new Vector2Int(x,z),new Vector2(y,1));
                            xMin=Min(xMin,x-Paso);xMax=Max(xMax,x+Paso);
                            zMin=Min(zMin,z-Paso);zMax=Max(zMax,z+Paso);
                            for(int i=-1;i<=0;i++)for(int j=-1;j<=0;j++)
                                callesActivas.Add(new Vector2Int(x/Paso+i,(z+203)/Paso+j));
                        }
                    }
                }
                datos=asset.bytes;
                using var r=new BinaryReader(new MemoryStream(datos));
                if(r.ReadUInt32()!=0x315A5454)throw new InvalidDataException("CotasIbi · cabecera TTZ1");
                nx=r.ReadInt32();nz=r.ReadInt32();
                x0=r.ReadSingle();z0=r.ReadSingle();paso=r.ReadSingle();
                r.ReadSingle(); // Nivel del mar en el origen. Se cancela en la diferencia.
                if(nx<2||nz<2||paso<=0||datos.Length!=28+2*nx*nz)
                    throw new InvalidDataException("CotasIbi · malla incompleta");
                referencia=Cota(Sites[4].x,Sites[4].z);
            }
            float Nodo(int i,int j)
            {
                int k=28+2*(i+nx*j);
                return unchecked((short)(datos[k]|datos[k+1]<<8))*.01f;
            }
            float Cota(float x,float z)
            {
                float u=(x-x0)/paso,v=(z-z0)/paso;
                int i=FloorToInt(u),j=FloorToInt(v);
                if(i<0||j<0||i+1>=nx||j+1>=nz)throw new InvalidDataException("CotasIbi · punto sin cobertura");
                return Lerp(Lerp(Nodo(i,j),Nodo(i+1,j),u-i),Lerp(Nodo(i,j+1),Nodo(i+1,j+1),u-i),v-j);
            }

            // La cuadrícula de triangulación pasa por Sites[4] (84,-203).
            // Paso de representación de 4 m sobre la fuente IGN de 5 m.
            const int Paso=4;
            static float Margen(float x,float z)=>Max(Max(2-x,x-110),Max(-223-z,z+164));
            readonly HashSet<Vector2Int> callesActivas=new HashSet<Vector2Int>();
            bool Toca(Vector3 lo,Vector3 hi)
            {
                if(lo.x>=xMax||hi.x<=xMin||lo.z>=zMax||hi.z<=zMin)return false;
                if(radio>0||lo.x<156&&hi.x> -44&&lo.z< -119&&hi.z> -267)return true;
                for(int i=FloorToInt(lo.x/Paso);i<=FloorToInt(hi.x/Paso);i++)
                for(int j=FloorToInt((lo.z+203)/Paso);j<=FloorToInt((hi.z+203)/Paso);j++)
                    if(callesActivas.Contains(new Vector2Int(i,j)))return true;
                return false;
            }
            bool Dentro(Vector3 p)=>radio==0?Margen(p.x,p.z)<46||
                callesActivas.Contains(new Vector2Int(FloorToInt(p.x/Paso),FloorToInt((p.z+203)/Paso))):
                (p.x-cx)*(p.x-cx)+(p.z-cz)*(p.z-cz)<(radio+5)*(radio+5);

            // Cada vértice de la retícula comparte una altura entre materiales.
            // La transición conserva la superficie anterior al llegar al borde.
            readonly Dictionary<Vector2Int,Vector2> nodos=new Dictionary<Vector2Int,Vector2>();
            float Ladera(int x,int z)
            {
                float d=Sqrt((x-cx)*(x-cx)+(z-cz)*(z-cz));
                float t=Clamp01((d-nucleo)/(radio-nucleo));
                float k=t<.15f?t*t/.255f:t>.85f?1-(1-t)*(1-t)/.255f:(t-.075f)/.85f;
                float y=Cota(x,z);
                if(k<=0)return y;
                // En la costura, leer el nodo exacto. Un rayo sobre una
                // arista compartida puede devolver la cara equivocada.
                var baseY=casco.Nivel(x,z);
                return Lerp(y,baseY.y>0?baseY.x:Ground(new Vector3(x,y,z)),k);
            }

            Vector2 Nivel(int x,int z)
            {
                var llave=new Vector2Int(x,z);
                if(nodos.TryGetValue(llave,out var previo))return previo;
                if(radio>0){
                    float d=Sqrt((x-cx)*(x-cx)+(z-cz)*(z-cz));
                    // Conservar los dos extremos de una cara ya proyectada.
                    // Dejar uno a peso cero duplicaría la interpolación.
                    if(d>=radio+Paso)return casco.Nivel(x,z);
                    // MDT relativo al mismo cero altimétrico del pueblo. La
                    // banda de empalme conserva una derivada nula en los bordes
                    // sin concentrar la pendiente en mitad de la ladera.
                    // Suavizar el enlace con el relieve horneado sin afectar
                    // a las plataformas de las ermitas ni al borde exterior.
                    float y=Ladera(x,z);
                    // Plataforma occidental de Santa Llúcia. Reducir el peralte
                    // junto a los peldaños, pivotando en la cota de la nave.
                    if(cx==232&&x>=216&&x<=228&&z>=-423&&z<=-419){
                        float influencia=x==216||x==228?.45f:1;
                        y+=(z==-419?.46f:-.514f)*influencia;
                    }
                    float peso=SmoothStep(0,1,(d-nucleo)/12)*SmoothStep(0,1,(radio+Paso-d)/8);
                    if(peso>0){
                        float media=(Ladera(x-Paso,z)+Ladera(x+Paso,z)+Ladera(x,z-Paso)+Ladera(x,z+Paso))*.25f;
                        y+=Clamp((media-y)*.65f,-.16f,.16f)*peso;
                    }
                    return nodos[llave]=new Vector2(y,1);
                }
                float margen=Margen(x,z);
                if(margen>=44)return Vector2.zero;
                float h=Sites[4].y+(Cota(x,z)-referencia);
                float w=1-SmoothStep(0,1,margen/40f);
                // Una arista de pocos cm no puede absorber todo el desnivel
                // de un triángulo muy alargado de la malla de origen. Se toma
                // la cota anterior en los nodos comunes, sin mezclar colisiones
                // viejas y nuevas. El MDT se desvanece en 40 m. Una fila extra
                // de la retícula enlaza con las caras originales usando solo la
                // geometría antigua. No se prolongan las cotas IGN en esa fila.
                if(margen>0)h=Lerp(Ground(new Vector3(x,h,z)),h,w);
                var nivel=new Vector2(h,1);
                nodos.Add(llave,nivel);
                return nivel;
            }

            // El suelo horneado contiene franjas muy estrechas, a veces de decenas
            // de metros de largo. Recortarlo por líneas de retícula y diagonales
            // evita interpolar una calle completa de esquina a esquina. El corte
            // de una arista se evalúa siempre del extremo menor al mayor.
            static float Eje(Vector3 p,int eje)=>eje==0?p.x:eje==1?p.z:p.x+p.z;
            static int Corte(Vector3[] src,int n,Vector3[] dst,int eje,int linea,bool mayor)
            {
                if(n<3)return 0;
                int k=0;
                Vector3 a=src[n-1];
                float da=Eje(a,eje)-linea;
                for(int i=0;i<n;i++){
                    var b=src[i];
                    float db=Eje(b,eje)-linea;
                    if((da<0&&db>0)||(da>0&&db<0)){
                        var l=da<db?a:b;
                        var r=da<db?b:a;
                        float t=Min(da,db)/(Min(da,db)-Max(da,db));
                        var q=l+(r-l)*t;
                        if(eje==0)q.x=linea;
                        if(eje==1)q.z=linea;
                        dst[k++]=q;
                    }
                    if(mayor?db>=0:db<=0)dst[k++]=b;
                    a=b;da=db;
                }
                return k;
            }
            readonly Vector3[] baseTri=new Vector3[12],temp=new Vector3[12],franja=new Vector3[12],
                               celda=new Vector3[12],trozo=new Vector3[12];
            static void Emitir(Batch b,Vector3 a,Vector3 c,Vector3 d)
            {
                var n=Vector3.Cross(c-a,d-a);
                if(n.y<=1e-6f)return;
                n/=n.magnitude;
                int k=b.pos.Count;
                b.pos.Add(a);b.pos.Add(c);b.pos.Add(d);
                b.norm.Add(n);b.norm.Add(n);b.norm.Add(n);
                b.uv.Add(new Vector2(a.x*.25f,a.z*.25f));
                b.uv.Add(new Vector2(c.x*.25f,c.z*.25f));
                b.uv.Add(new Vector2(d.x*.25f,d.z*.25f));
                b.idx.Add(k);b.idx.Add(k+1);b.idx.Add(k+2);
            }
            void Plano(Batch b,int n,int x,int z,bool alto)
            {
                int cuantos=Corte(celda,n,trozo,2,x+z+Paso,alto);
                if(cuantos<3)return;
                int s=alto?-Paso:Paso;
                if(alto){x+=Paso;z+=Paso;}
                var h=Nivel(x,z);
                var dx=(Nivel(x+s,z)-h)/s;
                var dz=(Nivel(x,z+s)-h)/s;
                for(int i=0;i<cuantos;i++){
                    var p=trozo[i];
                    var w=h+dx*(p.x-x)+dz*(p.z-z);
                    p.y=p.y*(1-w.y)+w.x;
                    trozo[i]=p;
                }
                for(int i=2;i<cuantos;i++)Emitir(b,trozo[0],trozo[i-1],trozo[i]);
            }
            // Conservar sin subdivisiones el exterior de los triángulos que
            // cruzan el límite. La retícula concluye sobre las caras antiguas.
            int Borde(Batch b,int n,int eje,int linea,bool mayor)
            {
                int fuera=Corte(baseTri,n,temp,eje,linea,!mayor);
                for(int i=2;i<fuera;i++)Emitir(b,temp[0],temp[i-1],temp[i]);
                int dentro=Corte(baseTri,n,temp,eje,linea,mayor);
                for(int i=0;i<dentro;i++)baseTri[i]=temp[i];
                return dentro;
            }
            void Partir(Batch b,Vector3 a,Vector3 c,Vector3 d)
            {
                var lo=Vector3.Min(a,Vector3.Min(c,d));
                var hi=Vector3.Max(a,Vector3.Max(c,d));
                if(!Toca(lo,hi)){Emitir(b,a,c,d);return;}
                baseTri[0]=a;baseTri[1]=c;baseTri[2]=d;
                int nBase=3;
                if(lo.x< xMin)nBase=Borde(b,nBase,0,xMin,true);
                if(hi.x>xMax)nBase=Borde(b,nBase,0,xMax,false);
                if(lo.z< zMin)nBase=Borde(b,nBase,1,zMin,true);
                if(hi.z> zMax)nBase=Borde(b,nBase,1,zMax,false);
                if(nBase<3)return;
                int inicioX=Max(xMin,FloorToInt(lo.x/Paso)*Paso);
                int inicioZ=Max(zMin,FloorToInt((lo.z+203)/Paso)*Paso-203);
                for(int x=inicioX;x<hi.x&&x<xMax;x+=Paso){
                    int filas=Corte(baseTri,nBase,temp,0,x,true);
                    filas=Corte(temp,filas,franja,0,x+Paso,false);
                    if(filas<3)continue;
                    for(int z=inicioZ;z<hi.z&&z< zMax;z+=Paso){
                        int n=Corte(franja,filas,temp,1,z,true);
                        n=Corte(temp,n,celda,1,z+Paso,false);
                        if(n<3)continue;
                        Plano(b,n,x,z,false);
                        Plano(b,n,x,z,true);
                    }
                }
            }

            // Town.Flush guarda todas las piezas en coordenadas mundiales.
            // IbiGrade y StreetContacts leen tres vértices consecutivos por cara.
            Mesh Calzada(Mesh src)
            {
                var v=src.vertices;
                var b=new Batch();
                for(int i=0;i+2<v.Length;i+=3)Partir(b,v[i],v[i+1],v[i+2]);
                // Dos extremos de una marca de 18 cm se perdieron al cortar
                // el mapa en x=420 y x=660. Cerrar solo el lote con el vértice
                // interior de cada hueco, tanto en el dibujo como en la física.
                void Cerrar(Vector3 a,Vector3 c,Vector3 d,Vector3 e){
                    if(!src.bounds.Contains(c)||!System.Array.Exists(v,p=>p==c))return;
                    Partir(b,a,c,d);Partir(b,a,d,e);
                }
                if(radio==0){
                    Cerrar(new(420,4.506f,84.74449f),new(419.88199f,4.509f,84.82936f),
                        new(419.9871f,4.496f,84.97549f),new(420,4.495f,84.96621f));
                    Cerrar(new(660,14.049f,-137.09219f),new(659.88025f,14.044f,-137.08751f),
                        new(659.88733f,14.038f,-136.90765f),new(660,14.043f,-136.91206f));
                }
                var mesh=new Mesh{name=src.name};
                if(b.pos.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(b.pos);mesh.SetNormals(b.norm);mesh.SetUVs(0,b.uv);
                mesh.SetTriangles(b.idx,0);
                return mesh;
            }

            struct Apoyo
            {
                internal Vector3 p;
                internal float delta;
                internal Transform volumen;
            }
            readonly List<Apoyo> apoyos=new List<Apoyo>();
            void Anotar(BakedTown art)
            {
                foreach(var box in art.GetComponentsInChildren<BoxCollider>(true)){
                    var p=box.transform.position;
                    if(!Dentro(p))continue;
                    // Los cinco peldaños se desplazan como una sola pieza.
                    if(Abs(box.size.x-6.3f)<.01f&&Abs(box.size.z-.55f)<.01f){
                        p=P(93.76f,-202.94f)-P(.972f,.235f).normalized*3.58f;
                    }else if(box.size.y>6||box.size.x>3)continue;
                    p.y=Ground(p);
                    apoyos.Add(new Apoyo{p=p,volumen=box.transform});
                }
                // Los carteles de calle no tienen colisión. El poste se apoya
                // entre las dos caras de texto, a 7 cm del rótulo.
                foreach(var label in art.signs)if(label&&Dentro(label.transform.position)){
                    var p=label.transform.position;
                    if(Abs((p.y-Ground(p))-2.6f)>.035f)continue;
                    p+=label.transform.forward*.07f;
                    p.y=Ground(p);
                    apoyos.Add(new Apoyo{p=p});
                }
            }
            float Desplazamiento(Vector3 p)
            {
                float distancia=9,delta=0;
                foreach(var a in apoyos){
                    float dx=a.p.x-p.x,dz=a.p.z-p.z;
                    float t=dx*dx+dz*dz;
                    if(t<distancia){distancia=t;delta=a.delta;}
                }
                return delta;
            }
            // Longitudes de las secuencias de Quad de Town.cs. Al mover el
            // bloque completo, los apliques, las tablas y las copas no se doblan.
            internal static int Pieza(int id, Vector3[] v,Vector2[] uv,int i,out Vector3 pie)
            {
                int tono=(int)(uv[i].x*8)+8*(int)(uv[i].y*16);
                pie=v[i];
                if(i+24>v.Length)return 0;
                if(id!=0){
                    if(tono!=40 && tono!=42 && tono!=50)return 0;
                    pie=(v[i]+v[i+6])*.5f;
                    return 24;
                }
                float alto=v[i+1].y-v[i].y;
                if(tono==25&&Abs(alto-.45f)<.002f&&i+336<=v.Length){
                    pie=(v[i]+v[i+6]+v[i+72]+v[i+78])*.25f;
                    return 336; // banco
                }
                if(tono==25&&Abs(alto-2.76f)<.002f){
                    pie=(v[i]+v[i+6])*.5f;
                    return 96;
                }
                if(tono==27&&Abs(alto-2.54f)<.002f){
                    pie=(v[i]+v[i+6])*.5f;
                    return 144;
                }
                if(tono==24&&Abs(alto-.46f)<.002f&&i+240<=v.Length){
                    pie=(v[i]+v[i+6]+v[i+48]+v[i+54])*.25f;
                    return 240;
                }
                pie=v[i+4]; // centro de la primera tapa de Disk
                if(tono==25&&Abs(alto-.64f)<.002f)return 168;
                if(tono==25&&Abs(alto-.61f)<.002f)return 192;
                if(tono==17&&Abs(alto-.14f)<.002f)return 416;
                if(tono==20&&i+280<=v.Length){
                    int hoja=(int)(uv[i+168].x*8)+8*(int)(uv[i+168].y*16);
                    return hoja==37?280:336;
                }
                if(tono==39&&Abs(alto-4.1f)<.002f)return 2000;
                return 0; // templo, edificación o formato desconocido
            }
            // Los rótulos del cruce de Sant Antoni y de la Mitja Volta se
            // trasladan del centro de la calzada a las placas de las fachadas.
            static bool PosteSustituido(Vector3 p)
            {
                bool Aqui(float x,float z)=>Abs(p.x-x)<.13f&&Abs(p.z-z)<.13f;
                return Aqui(40.82f,-216.77f)||Aqui(34.13f,-221.56f)||
                       Aqui(30.64f,-219.28f)||Aqui(18.005f,-197.07f);
            }
            void MoverMobiliario(MeshFilter filtro,List<Mesh> propios)
            {
                Mesh src=filtro.sharedMesh;
                int id=src.name.EndsWith("[0]")?0:src.name.EndsWith("[1]")?1:src.name.EndsWith("[2]")?2:-1;
                if(id<0||src.vertexCount%4!=0)return;
                var uv=src.uv;
                if(uv.Length!=src.vertexCount)return;
                // Los lotes arquitectónicos comparten sufijo con el mobiliario.
                // Sus coordenadas UV usan la mitad superior del atlas.
                foreach(var texel in uv)if(texel.y>=.5f)return;
                var v=src.vertices;
                bool cambio=false;
                for(int i=0;i<v.Length;){
                    int n=Pieza(id,v,uv,i,out var pie);
                    if(n==0||i+n>v.Length)break;
                    if(id==0&&n==96&&PosteSustituido(pie)){
                        for(int j=i;j<i+n;j++)v[j]=pie;
                        cambio=true;
                    }else if(Dentro(pie)){
                        float delta=Desplazamiento(pie);
                        for(int j=i;j<i+n;j++)v[j].y+=delta;
                        // MoverPies y SustituirColumnas reconocen las piezas por
                        // la altura del primer módulo. Conservarla en los ejes nuevos.
                        if(id==0&&(radio>0||Margen(pie.x,pie.z)<46)){
                            // Alargar solo los pies hacia el terreno. El asiento,
                            // el cuerpo del kiosco y el tronco conservan la vertical.
                            float suelo=Ground(pie);
                            for(int j=i;j<i+n;j++){
                                if(v[j].y>suelo+.032f)continue;
                                v[j].y=Min(v[j].y,Ground(v[j])-.012f);
                            }
                        }
                        cambio=true;
                    }
                    i+=n;
                }
                if(!cambio)return;
                var mesh=Object.Instantiate(src);
                mesh.name=src.name;
                mesh.vertices=v;
                mesh.RecalculateBounds();
                propios.Add(mesh);
                filtro.sharedMesh=mesh;
            }

            Vector3[] Situar(Vector3[] original)
            {
                if(original==null)return null;
                Vector3[] copia=null;
                for(int i=0;i<original.Length;i++){
                    if(!Dentro(original[i]))continue;
                    if(copia==null)copia=(Vector3[])original.Clone();
                    copia[i].y=Ground(copia[i]);
                }
                return copia??original;
            }
            // En los tres encuentros entre el casco y las calles nuevas, filtrar
            // la cuadrícula ya mezclada. Nunca reutilizar un vecino filtrado.
            void EnlazarCalles()
            {
                var cambios=new Dictionary<Vector2Int,Vector2>();
                foreach(var centro in new Vector2Int[]{new(12,-159),new(-28,-131),new(148,-175)}){
                    for(int i=-2;i<=2;i++)for(int j=-2;j<=2;j++){
                        var p=centro+new Vector2Int(i*Paso,j*Paso);
                        var h=Nivel(p.x,p.y);
                        if(h.y==0||Margen(p.x,p.y)<=0)continue;
                        float media=0;
                        for(int u=-1;u<=1;u++)for(int v=-1;v<=1;v++){
                            var q=Nivel(p.x+u*Paso,p.y+v*Paso);
                            media+=(q.y==0?h.x:q.x)*(u==0?2:1)*(v==0?2:1);
                        }
                        float peso=1-SmoothStep(0,1,(i*i+j*j)/9f);
                        cambios[p]=new Vector2(h.x+Clamp(media/16-h.x,-.12f,.12f)*peso,1);
                    }
                }
                foreach(var par in cambios)nodos[par.Key]=par.Value;
            }
            public void Aplicar(BakedTown art,List<Mesh> propios)
            {
                var filtros=art.GetComponentsInChildren<MeshFilter>(true);
                Physics.SyncTransforms();
                Anotar(art);
                // El resto de nodos ya llega muestreado. Leer la transición
                // original antes de sustituir el primer colisionador.
                for(int x=(radio==0?-44:xMin)+Paso;x<(radio==0?156:xMax);x+=Paso)
                for(int z=(radio==0?-267:zMin)+Paso;z<(radio==0?-119:zMax);z+=Paso)Nivel(x,z);
                if(radio==0)EnlazarCalles();
                foreach(var f in filtros){
                    var src=f.sharedMesh;
                    if(!src||!src.isReadable||f.gameObject.layer!=8||!Toca(src.bounds.min,src.bounds.max))continue;
                    var col=f.GetComponent<MeshCollider>();
                    if(!col||col.sharedMesh!=src||src.vertexCount%3!=0)continue;
                    var mesh=Calzada(src);
                    propios.Add(mesh);
                    f.sharedMesh=mesh;
                    col.sharedMesh=mesh;
                }
                Physics.SyncTransforms();
                for(int i=0;i<apoyos.Count;i++){
                    var a=apoyos[i];
                    a.delta=Ground(a.p)-a.p.y;
                    if(a.volumen)a.volumen.position+=U*a.delta;
                    apoyos[i]=a;
                }
                foreach(var f in filtros){
                    var src=f.sharedMesh;
                    if(!src||!src.isReadable||f.gameObject.layer==8||!Toca(src.bounds.min,src.bounds.max))continue;
                    MoverMobiliario(f,propios);
                }
                foreach(var label in art.signs)if(label&&Dentro(label.transform.position)){
                    if(PosteSustituido(label.transform.position))label.text="";
                    else label.transform.position+=U*Desplazamiento(label.transform.position);
                }
                art.lamps=(Vector3[])art.lamps.Clone();
                for(int i=0;i<art.lamps.Length;i++)if(Dentro(art.lamps[i]))
                    art.lamps[i].y+=Desplazamiento(art.lamps[i]);
                art.trees=Situar(art.trees);
                art.decorative=Situar(art.decorative);
                art.benches=Situar(art.benches);
                art.toilets=Situar(art.toilets);
                art.fountains=Situar(art.fountains);
                foreach(var calle in art.roads)calle.points=Situar(calle.points);
                Physics.SyncTransforms();
            }
        }

        void AjustarCotas(BakedTown art)
        {
            var mdt=Resources.Load<TextAsset>("CotasIbi");
            if(mdt){
                Physics.SyncTransforms();
                var p=P(-674,-98);
                float y=Ground(p);
                var casco=new CotaCasco(mdt,0);
                casco.Aplicar(art,ownedMeshes);
                for(int monte=1;monte<3;monte++)new CotaCasco(mdt,monte,casco).Aplicar(art,ownedMeshes);
                ReubicarErmitas(art,Ground(p)-y);
            }
            else Debug.LogWarning("[TT] Falta CotasIbi. Se conserva el terreno del prefab.");
        }
    }
}
