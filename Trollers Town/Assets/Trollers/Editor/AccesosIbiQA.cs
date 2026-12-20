using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // Ejecutar en una copia de trabajo aislada, con -batchmode -nographics
    // -quit -executeMethod TT.AccesosIbiQA.Run. No guarda escenas ni prefabs.
    public static class AccesosIbiQA
    {
        const string Prefijo="[AccesosIbiQA] ";
        const BindingFlags Privado=BindingFlags.NonPublic|BindingFlags.Static;
        const int Obstaculos=Physics.DefaultRaycastLayers & ~(1<<8);
        const QueryTriggerInteraction Ignorar=QueryTriggerInteraction.Ignore;
        static Type Fachadas=>typeof(Town).Assembly.GetType("TT.FacadeRelief",true);
        static Func<Vector3,Vector3,float,Vector3> Deslizar=>
            (Func<Vector3,Vector3,float,Vector3>)Delegate.CreateDelegate(typeof(Func<Vector3,Vector3,float,Vector3>),
                typeof(Town).Assembly.GetType("TT.Termino",true).GetMethod("Slide",Privado));
        static Vector2[] Ruta(string clave)=>(Vector2[])Fachadas.GetField(clave,Privado).GetValue(null);
        static Vector3 Punto(Vector2 q)
        {
            var p=new Vector3(q.x,-100,q.y);
            p.y=Town.Ground(p);
            if(p.y< -90)throw new InvalidOperationException("Falta suelo en "+p.ToString("F3"));
            return p;
        }

        public static void Run()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("AccesosIbiQA requiere batchmode.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Trollers/IbiUrbano.prefab");
            if(!prefab)throw new InvalidOperationException("Falta el prefab IbiUrbano.");
            var ciudad=UnityEngine.Object.Instantiate(prefab,Vector3.zero,Quaternion.identity);
            ciudad.SetActive(true);
            var art=ciudad.GetComponent<BakedTown>();
            var town=new Town();
            town.Attach(art);
            Physics.SyncTransforms();
            var fallos=new List<string>();
            foreach(string clave in new[]{"SubidaLucia","SubidaMiquel","PistaLucia"}){
                var ruta=Ruta(clave);
                foreach(float velocidad in new[]{Stride.WalkSpeed,Stride.RunSpeed})
                foreach(bool vuelta in new[]{false,true}){
                    var copia=(Vector2[])ruta.Clone();
                    if(vuelta)Array.Reverse(copia);
                    string titulo=$"{clave} {(vuelta?"bajada":"subida")} {velocidad:F1} m/s";
                    Ensayar(titulo,()=>Recorrer(copia,titulo,velocidad),fallos);
                }
            }
            Ensayar("Empalmes de la plaza",Plaza,fallos);
            Ensayar("Puerta Santa Lucía",()=>Portal(true),fallos);
            Ensayar("Puerta Sant Miquel",()=>Portal(false),fallos);
            if(fallos.Count>0)throw new InvalidOperationException(Prefijo+string.Join("\n",fallos));
            Debug.Log(Prefijo+"APTO");
        }

        static void Plaza()
        {
            // Cambios de dirección de los perfiles 1A a 1C del registro.
            // Se miden tanto el eje como dos líneas a 0,75 m de él.
            Vector2[] recorrido={
                new Vector2(88.79f,-190.78f),new Vector2(72.76f,-199.05f),new Vector2(50.39f,-210.59f),
                new Vector2(35.25f,-216.07f),new Vector2(22.81f,-217.77f),new Vector2(12.36f,-217.44f),
                new Vector2(12.61f,-206.72f),new Vector2(12.83f,-197.43f),new Vector2(12.84f,-194.87f),
                new Vector2(12.33f,-166.04f)
            };
            int muestras=0;float maximo=0;
            for(int j=1;j<recorrido.Length;j++){
                var a=recorrido[j-1];var b=recorrido[j];
                var eje=(b-a).normalized;
                var normal=new Vector2(eje.y,-eje.x);
                int pasos=CeilToInt((b-a).magnitude/.05f);
                for(int s=-1;s<=1;s++){
                    float y=0;
                    for(int i=0;i<=pasos;i++){
                        var xz=Vector2.Lerp(a,b,i/(float)pasos)+normal*(.75f*s);
                        var p=new Vector3(xz.x,120,xz.y);
                        if(!Physics.Raycast(p,Vector3.down,out var hit,240,1<<8,Ignorar))
                            throw new InvalidOperationException("Suelo ausente en "+xz);
                        if(i>0)maximo=Max(maximo,Abs(hit.point.y-y));
                        y=hit.point.y;muestras++;
                    }
                }
            }
            Debug.Log(Prefijo+$"Empalmes 1A–1C · {muestras} muestras · desnivel máximo en 5 cm {maximo*1000:F1} mm");
            if(maximo>.035f)throw new InvalidOperationException("Discontinuidad en el eje peatonal");
        }

        static void Ensayar(string titulo,Action prueba,List<string> fallos)
        {
            try{prueba();}
            catch(Exception e){
                string error=titulo+" · "+e.Message;
                Debug.LogError(Prefijo+error);
                fallos.Add(error);
            }
        }

        static CharacterController CrearMotor(Vector3 inicio)
        {
            var cuerpo=new GameObject("QA de acceso");
            cuerpo.transform.position=inicio+Vector3.up*.067f;
            var motor=cuerpo.AddComponent<CharacterController>();
            motor.height=1.79f;motor.radius=.316f;motor.center=Vector3.up*.90f;
            motor.stepOffset=.355f;motor.skinWidth=.033f;motor.slopeLimit=50;motor.minMoveDistance=0;
            Physics.SyncTransforms();
            return motor;
        }

        static void Recorrer(Vector2[] linea,string titulo,float velocidad)
        {
            var motor=CrearMotor(Punto(linea[0]));
            var cuerpo=motor.gameObject;
            try{
                const float dt=1f/60f;
                float vertical=-2,recorrido=0,desvioMax=0,aireMax=0;
                var paso=new Stride();
                var deslizar=Deslizar;
                int muestras=0;
                float margenCurva=float.PositiveInfinity;
                var curva=new Vector2(-679.999f,-88.50f);
                Vector3 desvioEn=default;
                for(int i=1;i<linea.Length;i++){
                    var a=linea[i-1];var b=linea[i];
                    int max=CeilToInt((Vector2.Distance(a,b)/1.2f+3)/dt);
                    float tolerancia=i==linea.Length-1?.124f:.169f;
                    for(int j=0;;j++){
                        var p=cuerpo.transform.position;
                        var pos=new Vector2(p.x,p.z);
                        var rumbo=b-pos;
                        float dist=rumbo.magnitude;
                        if(dist<tolerancia)break;
                        if(j>=max){
                            string muro="sin contacto lateral detectado";
                            Vector3 hacia=new Vector3(rumbo.x,0,rumbo.y).normalized;
                            if(Physics.SphereCast(p+Vector3.up*.87f,.254f,hacia,out var golpe,1.52f,Obstaculos,Ignorar))
                                muro=golpe.collider.name+" en "+golpe.point.ToString("F3")+" "+golpe.collider.bounds;
                            throw new InvalidOperationException($"bloqueo al nodo {i} desde {p:F3}, faltan {dist:F2} m · {muro}");
                        }
                        float t=Clamp01(Vector2.Dot(pos-a,b-a)/(b-a).sqrMagnitude);
                        float apartamiento=Vector2.Distance(pos,Vector2.Lerp(a,b,t));
                        if(apartamiento>desvioMax){desvioMax=apartamiento;desvioEn=p;}
                        margenCurva=Min(margenCurva,Vector2.Distance(pos,curva));
                        if(motor.isGrounded)vertical=-2;
                        vertical=Max(-30,vertical-18*dt);
                        // Frenar con la misma inercia de Friday al llegar a los giros.
                        // En una bajada con giro pronunciado, soltar la carrera
                        // antes del vértice para no invertir el rumbo en el aire.
                        bool cerrado=i+1<linea.Length&&Vector2.Angle(b-a,linea[i+1]-b)>55;
                        float tope=cerrado&&dist<2.8f?Stride.WalkSpeed:velocidad;
                        float rapidez=Min(tope,Sqrt(33*dist));
                        var orden=new Vector3(rumbo.x,0,rumbo.y)*(rapidez/dist);
                        var avance=paso.Step(orden,dt,motor.isGrounded,false);
                        avance=deslizar(p,avance,dt);
                        motor.Move((avance+Vector3.up*vertical)*dt);
                        var q=cuerpo.transform.position;
                        recorrido+=Vector3.Distance(p,q);
                        float aire=q.y-Town.Ground(q);
                        aireMax=Max(aireMax,aire);
                        if(aire< -.11f||aire>1.3f)
                            throw new InvalidOperationException($"pérdida de apoyo en {q:F3} · {aire:F2} m al suelo");
                        muestras++;
                    }
                }
                Debug.Log(Prefijo+$"{titulo} · {muestras} pasos de simulación · {recorrido:F2} m · desvío {desvioMax:F3} en {desvioEn:F3} · vuelo {aireMax:F3}");
                if(desvioMax>.7f)throw new InvalidOperationException($"Fuera del recorrido en {desvioEn:F3}.");
                if(titulo.StartsWith("SubidaMiquel",StringComparison.Ordinal)){
                    if(margenCurva>.2f)throw new InvalidOperationException("No se alcanzó la curva de 1760.");
                    Debug.Log(Prefijo+$"Curva de 1760 · acercamiento al vértice {margenCurva:F3} m");
                }
            }finally{UnityEngine.Object.DestroyImmediate(cuerpo);}
        }

        // Inspeccionar las caras realmente generadas antes de UploadMeshData.
        // La reja lleva un zócalo de 1,825 m. El tablero de San Miguel mide
        // 2,101 m. Si cambia el diseño hay que renovar el criterio de lectura.
        static Vector3 UmbralVisible(bool lucia,Vector3 inicio)
        {
            const BindingFlags instancia=BindingFlags.Instance|BindingFlags.NonPublic;
            object lote=Activator.CreateInstance(Fachadas,true);
            var dibujar=Fachadas.GetMethod("Ermita",instancia);
            dibujar.Invoke(lote,new object[]{lucia,lucia});
            var v=(List<Vector3>)Fachadas.GetField("pos",instancia).GetValue(lote);
            var c=(List<Color32>)Fachadas.GetField("colour",instancia).GetValue(lote);
            float ancho=lucia?1.825f:2.101f,alto=lucia?.31f:3.666f;
            float menor=float.PositiveInfinity;
            Vector3 puerta=default;
            for(int i=0;i<v.Count;i+=4){
                var col=c[i];
                int rgb=(col.r<<16)+(col.g<<8)+col.b;
                if(rgb!=(lucia?0x373432:0x302524))continue;
                if(Abs(v[i+1].y-v[i].y-alto)>.002f||Abs(Vector3.Distance(v[i+3],v[i])-ancho)>.002f)continue;
                var frente=(v[i]+v[i+3])*.5f;
                float distancia=Vector3.Distance(inicio,frente);
                if(distancia<menor){menor=distancia;puerta=frente;}
            }
            if(float.IsInfinity(menor))throw new InvalidOperationException("No se reconoce la entrada visual.");
            return puerta;
        }

        // Recorre también el tramo del atrio entre el último punto del
        // sendero y la hoja cerrada. La prueba no cambia el modelo de colisión.
        static void Llegada(bool lucia,Vector3 inicio,Vector3 puerta,float distanciaMuro)
        {
            const BindingFlags instancia=BindingFlags.Instance|BindingFlags.NonPublic;
            object lote=Activator.CreateInstance(Fachadas,true);
            Fachadas.GetMethod("Ermita",instancia).Invoke(lote,new object[]{lucia,false});
            var v=(List<Vector3>)Fachadas.GetField("pos",instancia).GetValue(lote);
            var indice=(List<int>)Fachadas.GetField("index",instancia).GetValue(lote);
            // Superficie superior a la altura de los pies. Excluye dinteles y tejado.
            float Baldosa(Vector3 punto)
            {
                float altura=-100;
                for(int j=0;j<indice.Count;j+=3){
                    var a=v[indice[j]];var b=v[indice[j+1]]-a;var c=v[indice[j+2]]-a;
                    float det=b.x*c.z-b.z*c.x;
                    if(Abs(det)<.00001f)continue;
                    float u=((punto.x-a.x)*c.z-(punto.z-a.z)*c.x)/det;
                    float w=((punto.z-a.z)*b.x-(punto.x-a.x)*b.z)/det;
                    if(u<0||w<0||u+w>1)continue;
                    float y=a.y+u*b.y+w*c.y;
                    if(y<punto.y+1.052f)altura=Max(altura,y);
                }
                return altura;
            }
            var motor=CrearMotor(inicio);
            try{
                var dir=puerta-inicio;dir.y=0;dir.Normalize();
                float cubierto=float.NegativeInfinity;
                Vector3 donde=default;
                for(int j=0;j<180;j++){
                    var actual=motor.transform.position;
                    Vector3 delta=puerta-actual;delta.y=0;
                    motor.Move((delta.normalized*2.85f-Vector3.up*3f)/60f);
                    var p=motor.transform.position;
                    float superficie=Baldosa(p);
                    if(superficie< -90)continue;
                    float exceso=superficie-p.y;
                    if(exceso>cubierto){cubierto=exceso;donde=p;}
                }
                var ultimo=motor.transform.position;
                float margen=distanciaMuro-Vector3.Dot(ultimo-inicio,dir);
                if(float.IsNegativeInfinity(cubierto))throw new InvalidOperationException("No se encontró el firme visual bajo el jugador.");
                Debug.Log(Prefijo+$"Prueba de cierre {ultimo:F3} · holgura al muro {margen:F3} m · máximo firme sobre pies {cubierto:F3} m en {donde:F3}");
                if(cubierto>.145f)throw new InvalidOperationException($"La geometría cubre {cubierto:F3} m de pie en {donde:F3}.");
                if(margen<.12f||margen>.63f)throw new InvalidOperationException($"Detención anómala ante el muro en {ultimo:F3}");
            }finally{UnityEngine.Object.DestroyImmediate(motor.gameObject);}
        }

        // Las puertas están cerradas. La posición de la reja interior no es
        // la del comienzo de la huella de colisión, que sigue la cara exterior.
        static void Portal(bool lucia)
        {
            var inicio=Punto(Ruta(lucia?"SubidaLucia":"SubidaMiquel")[^1]);
            Vector3 exterior;
            if(lucia){
                var p=(Vector3[])Fachadas.GetField("PlantaLucia",Privado).GetValue(null);
                var normal=Vector3.Cross(Vector3.up,(p[7]-p[6]).normalized);
                exterior=p[7]-normal*1.42f;
            }else exterior=new Vector3(-639.61f,0,-152.975f);
            var puerta=UmbralVisible(lucia,inicio);
            exterior.y=inicio.y+1.49f;
            var origen=inicio+Vector3.up*1.49f;
            var dir=exterior-origen;
            if(!Physics.Raycast(origen,dir.normalized,out var hit,dir.magnitude+1.5f,Obstaculos,Ignorar))
                throw new InvalidOperationException($"falta muro ante {exterior:F3}");
            float error=hit.distance-dir.magnitude;
            Debug.Log(Prefijo+$"Portal {exterior:F3} · contacto {hit.point:F3} · delta {error:F3} m");
            if(Abs(error)>.39f)throw new InvalidOperationException($"desfase de fachada {error:F3} m");
            float nivel=puerta.y;
            puerta.y=origen.y;
            var hastaPuerta=puerta-origen;
            if(!Physics.Raycast(origen,hastaPuerta.normalized,out var contacto,hastaPuerta.magnitude+1,Obstaculos,Ignorar))
                throw new InvalidOperationException("La puerta visual carece de respaldo físico.");
            float retranqueo=hastaPuerta.magnitude-contacto.distance;
            Debug.Log(Prefijo+$"Entrada visible {puerta:F3} · cota del umbral {nivel:F3} · retranqueo respecto al collider {retranqueo:F3} m");
            if(Abs(retranqueo)>(lucia?.63f:.3f))throw new InvalidOperationException($"desfase de puerta {retranqueo:F3} m");
            Llegada(lucia,inicio,puerta,contacto.distance);
        }
    }
}
