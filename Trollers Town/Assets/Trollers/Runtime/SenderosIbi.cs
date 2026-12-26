using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Town
    {
        // El volumen original de Santa Lucía solo contiene el muro. Los cinco
        // escalones se representan con una rampa de colisión, sin renderizador.
        // El rellano gana altura en el lado bajo de la ladera. La línea de
        // medición del peldaño queda en la cota original del borde superior.
        void AlinearAccesoLucia(BakedTown art)
        {
            var a=new Vector3(236.19f,0,-421.18f);
            var b=new Vector3(224.70f,0,-418.81f);
            var lateral=-Vector3.Cross(Vector3.up,(b-a).normalized);
            var frente=Vector3.Cross(Vector3.up,lateral);
            var origen=b+lateral*1.42f;
            Vector3 Local(float x,float z,float y)=>origen+lateral*x+frente*z+Vector3.up*y;
            // Proyecciones en el marco del pórtico de poniente.
            // La referencia de nave está a x=1,027 y la base a z=1,694.
            float piso=Ground(new Vector3(222.67f,0,-420.89f))+.651f;
            float llegada=Min(Ground(Local(.96f,1.694f,0))+.024f,piso-.086f);
            const float mitad=.899f;
            const int filas=12;
            var v=new Vector3[8+2*filas];
            var caras=new List<int>{0,2,3,0,3,1, 2,4,5,2,5,3, 4,6,7,4,7,5};
            void Fila(int i,float d,float h){
                v[i]=Local(-mitad,d,h);
                v[i+1]=Local(mitad,d,h);
            }
            Fila(0,1.675f,llegada-.6f);
            Fila(2,1.675f,llegada-.024f);
            Fila(4,.294f,piso+.009f);
            Fila(6,.019f,piso+.009f);
            var m=new Mesh{name="Santa Lucía · superficie de los escalones"};
            // Mismas secciones que el tramo de baldosa, desde la boca
            // hasta recuperar el peralte natural 3,6 m antes del pórtico.
            int previo=2;
            for(int j=1;j<=filas;j++){
                float t=j/(float)filas;
                int k=6+2*j;
                for(int s=0;s<2;s++){
                    var q=Local((s*2-1)*mitad-t*.94f,1.675f+t*3.6f,0);
                    q.y=Lerp(llegada-.024f,Ground(q),t);
                    v[k+s]=q;
                }
                caras.AddRange(new[]{k,previo,previo+1,k,previo+1,k+1});
                previo=k;
            }
            m.vertices=v;
            m.SetTriangles(caras,0);
            m.RecalculateBounds();
            ownedMeshes.Add(m);
            var soporte=new GameObject(m.name){layer=8};
            soporte.transform.SetParent(art.transform,false);
            soporte.AddComponent<MeshCollider>().sharedMesh=m;
        }
    }

    internal sealed partial class FacadeRelief
    {
        // © OpenStreetMap contributors (ODbL). Ejes y excepciones en IBI-SENDEROS.md.
        // Las abscisas siguen el sentido de subida, desde el pie hasta el atrio.
        static readonly Vector2[] SubidaLucia={
            new Vector2(249.171f,-327.091f),new Vector2(252.462f,-337.226f),
            new Vector2(247.325f,-339.546f),new Vector2(247.098f,-342.111f),
            new Vector2(253.638f,-341.178f),new Vector2(254.570f,-343.742f),
            new Vector2(248.265f,-345.363f),new Vector2(248.491f,-347.461f),
            new Vector2(254.099f,-346.529f),new Vector2(254.570f,-349.548f),
            new Vector2(247.098f,-351.413f),new Vector2(245.461f,-358.862f),
            new Vector2(242.483f,-366.577f),new Vector2(238.747f,-380.076f),
            new Vector2(241.551f,-382.163f),new Vector2(234.759f,-404.343f),
            new Vector2(233.714f,-404.387f),new Vector2(221.462f,-403.555f),
            new Vector2(229.639f,-412.158f),new Vector2(207.120f,-412.047f),
            new Vector2(210.446f,-414.378f),new Vector2(222.700f,-420.120f),
        };
        static readonly Vector2[] PistaLucia={
            new Vector2(351.150f,-448.758f),new Vector2(341.685f,-445.972f),
            new Vector2(332.994f,-440.887f),new Vector2(326.219f,-434.726f),
            new Vector2(319.732f,-427.011f),new Vector2(312.556f,-414.722f),
            new Vector2(307.871f,-412.635f),new Vector2(285.100f,-409.882f),
            new Vector2(263.739f,-405.187f),new Vector2(254.918f,-404.787f),
            new Vector2(234.759f,-404.343f),
        };
        static readonly Vector2[] SubidaMiquel={
            new Vector2(-447.130f,-142.837f),new Vector2(-452.537f,-150.074f),
            new Vector2(-458.380f,-156.069f),new Vector2(-473.428f,-160.121f),
            new Vector2(-481.396f,-157.479f),new Vector2(-491.837f,-150.430f),
            new Vector2(-497.105f,-148.853f),new Vector2(-501.746f,-149.364f),
            new Vector2(-509.009f,-155.181f),new Vector2(-516.445f,-154.482f),
            new Vector2(-533.966f,-150.430f),new Vector2(-539.887f,-150.086f),
            new Vector2(-546.619f,-151.296f),new Vector2(-549.187f,-149.897f),
            new Vector2(-555.388f,-142.492f),new Vector2(-571.671f,-133.145f),
            new Vector2(-582.287f,-131.913f),new Vector2(-603.003f,-122.566f),
            new Vector2(-612.913f,-118.870f),new Vector2(-631.678f,-110.411f),
            new Vector2(-654.154f,-99.831f),new Vector2(-669.375f,-92.570f),
            new Vector2(-679.999f,-88.500f),new Vector2(-686.050f,-89.820f),
            new Vector2(-686.370f,-93.830f),new Vector2(-684.960f,-96.180f),
            new Vector2(-691.102f,-98.932f),new Vector2(-693.627f,-101.940f),
            new Vector2(-694.837f,-104.272f),new Vector2(-702.718f,-111.410f),
            new Vector2(-711.235f,-110.999f),new Vector2(-711.957f,-116.683f),
            new Vector2(-693.601f,-125.719f),new Vector2(-684.214f,-135.366f),
            new Vector2(-676.420f,-155.159f),new Vector2(-661.190f,-169.290f),
            new Vector2(-647.126f,-171.688f),new Vector2(-637.347f,-169.756f),
            new Vector2(-627.037f,-163.729f),new Vector2(-618.625f,-156.147f),
            new Vector2(-615.403f,-149.664f),new Vector2(-615.290f,-144.946f),
            new Vector2(-633.133f,-144.280f),new Vector2(-631.426f,-147.466f),
            new Vector2(-628.665f,-151.862f),new Vector2(-628.665f,-154.892f),
            new Vector2(-633.920f,-154.610f),
        };

        // Una instancia por cerro. Todo se añade al lote de fachadas de su
        // ermita. El suelo y las colisiones pertenecen a Town.CotaCasco.
        void SenderosIbi(bool lucia)
        {
            var p=new CaminoErmita(this,lucia);
            if(lucia){
                p.Tramar(SubidaLucia,.78f);
                p.Tramar(PistaLucia,1.05f);
            }else p.Tramar(SubidaMiquel,.82f);
        }

        sealed class CaminoErmita
        {
            readonly FacadeRelief g;
            readonly bool lucia;
            readonly Vector2 centro;
            readonly float limite;
            readonly Dictionary<Vector2,float> cotas=new Dictionary<Vector2,float>();
            // Al cortar una pieza convexa por un plano se añade como mucho
            // una esquina. Reutilizamos los mismos polígonos para toda la obra.
            readonly Vector3[][] cortes=new Vector3[10][];
            readonly Vector3[] baseVia=new Vector3[4];
            const int Cal=0xE2DFD1,Acero=0x504E42;
            const float Solera=.024f,SubidaMax=.067f;

            internal CaminoErmita(FacadeRelief grupo,bool santa)
            {
                g=grupo;lucia=santa;
                centro=lucia?new Vector2(232,-430):new Vector2(-640,-152);
                limite=lucia?68:108;
                for(int i=0;i<cortes.Length;i++)cortes[i]=new Vector3[15];
            }
            float Altura(Vector2 p)
            {
                if(cotas.TryGetValue(p,out float y))return y;
                var q=new Vector3(p.x,-100,p.y);
                y=Town.Ground(q);
                if(y< -90)y=Town.Ground(q+new Vector3(.001f,0,.001f));
                cotas.Add(p,y);return y;
            }
            static Vector3 Vert(Vector2 p,float h)=>new Vector3(p.x,h,p.y);
            Vector3 Suelo(Vector2 p,float h)=>Vert(p,Altura(p)+h);
            Vector3 Apoyar(Vector3 v)=>Suelo(new Vector2(v.x,v.z),v.y);

            // Misma cuadrícula y diagonal (X+Z) del relieve de 4 metros.
            // La coordenada Y guarda solo el suplemento sobre la superficie.
            // Tras recortar, se proyecta cada polígono en su propio triángulo.
            static float Componente(Vector3 q,int eje)=>eje==0?q.x:eje==1?q.z:q.x+q.z;
            static int Cortar(Vector3[] p,int n,Vector3[] dst,int eje,float nivel,int signo)
            {
                var a=p[n-1];
                float da=signo*(Componente(a,eje)-nivel);
                int cuenta=0;
                for(int i=0;i<n;i++){
                    var b=p[i];
                    float db=signo*(Componente(b,eje)-nivel);
                    if((da<0&&db>0)||(da>0&&db<0))dst[cuenta++]=a+(b-a)*(da/(da-db));
                    if(db>=0)dst[cuenta++]=b;
                    a=b;da=db;
                }
                return cuenta;
            }
            void Superficie(Vector3[] p,int n,int nivel,int desde,int color,byte material)
            {
                if(n<3)return;
                if(nivel<cortes.Length){
                    for(int eje=desde;eje<3;eje++){
                        float lo=Componente(p[0],eje),hi=lo;
                        for(int i=1;i<n;i++){
                            float v=Componente(p[i],eje);
                            lo=Min(lo,v);hi=Max(hi,v);
                        }
                        float origen=eje==0?0:-203;
                        float frontera=origen+4*(FloorToInt((lo-origen+.0001f)/4)+1);
                        if(frontera>=hi-.0001f)continue;
                        var dst=cortes[nivel];
                        int inf=Cortar(p,n,dst,eje,frontera,-1);
                        Superficie(dst,inf,nivel+1,eje,color,material);
                        int sup=Cortar(p,n,dst,eje,frontera,1);
                        Superficie(dst,sup,nivel+1,eje,color,material);
                        return;
                    }
                }
                var inicio=Apoyar(p[0]);var anterior=Apoyar(p[1]);
                for(int i=2;i<n;i++){
                    var actual=Apoyar(p[i]);
                    if(Vector3.Cross(anterior-inicio,actual-inicio).y>1e-8f){
                        var fin=i+1<n?Apoyar(p[++i]):actual;
                        if(Min(Min(inicio.y,anterior.y),Min(actual.y,fin.y))> -90)
                            g.Quad(color,inicio,anterior,actual,fin,material);
                        anterior=fin;
                    }else anterior=actual;
                }
            }
            void Faja(Vector2 a,Vector2 b,Vector2 c,Vector2 d,float bajo,float alto,int color,byte material)
            {
                baseVia[0]=Vert(a,bajo);baseVia[1]=Vert(b,bajo);
                baseVia[2]=Vert(c,alto);baseVia[3]=Vert(d,alto);
                int eje=(a-centro).sqrMagnitude<(limite+7)*(limite+7)?0:3;
                Superficie(baseVia,4,0,eje,color,material);
            }
            static Vector2 Normal(Vector2 dir)=>new Vector2(-dir.y,dir.x);
            static Vector2 Encuentro(Vector2[] linea,int i)
            {
                var d=(linea[Max(1,i)]-linea[Max(0,i-1)]).normalized;
                var e=(linea[Min(i+1,linea.Length-1)]-linea[Min(i,linea.Length-2)]).normalized;
                return Normal(d+e)/(1+Vector2.Dot(d,e));
            }
            void Contrahuella(Vector2 a,Vector2 b,float alto,int color)
            {
                if(alto<.002f)return;
                // La cara de la contrahuella se subdivide transversalmente
                // para que también en el interior del giro llegue al suelo.
                var izq=Suelo(a,Solera);
                for(int i=1;i<=5;i++){
                    var der=Suelo(Vector2.Lerp(a,b,i*.2f),Solera);
                    g.Quad(color,izq,izq+U*alto,der+U*alto,der,Marble);
                    izq=der;
                }
            }

            // El eje y las esquinas de cada tramo se resuelven por separado.
            // Así se mantienen unidos los bordes al cambiar de rumbo, incluso
            // en las lazadas estrechas del pie de Santa Lucía.
            internal void Tramar(Vector2[] puntos,float semiancho)
            {
                bool pista=puntos==PistaLucia;
                for(int i=0;i<puntos.Length-1;i++){
                    var a=puntos[i];var b=puntos[i+1];
                    var aL=Encuentro(puntos,i)*semiancho;
                    var bL=Encuentro(puntos,i+1)*semiancho;
                    // Terminar paralelo al frente del primer peldaño. Si una
                    // esquina pisa la rampa invisible, levanta media baldosa.
                    if(puntos==SubidaLucia&&i==puntos.Length-2){
                        b=new Vector2(222.73f,-419.85f);
                        bL=new Vector2(.202f,.9794f)*.899f;
                    }
                    float longitud=(b-a).magnitude;
                    bool tramoEscalon=!pista&&(lucia?i<15:i==31||i==32);
                    bool atrio=!pista&&(lucia?i==20:i>=42);
                    bool murete=lucia&&!pista&&i>=16&&i<20;
                    int suelo=atrio?(lucia?0xCFAB96:0xCDB498):
                        tramoEscalon?(lucia?0xB49E86:0xBBA482):
                        pista?0xAE9978:lucia?0xC2B398:0xB19A7C;
                    byte clase=atrio?Loseta:tramoEscalon?Marble:Revestimiento;
                    int n=CeilToInt(longitud/(tramoEscalon?.323f:atrio?.398f:.733f));
                    if(atrio&&lucia)n=CeilToInt(longitud/.18f);
                    g.r=new Vector3(b.x-a.x,0,b.y-a.y).normalized;
                    g.f=Vector3.Cross(U,g.r);
                    Vector2 Pos(int j,float lado){
                        float t=j/(float)n;
                        return Vector2.Lerp(a,b,t)+Vector2.Lerp(aL,bL,t)*lado;
                    }
                    for(int j=0;j<n;j++){
                        bool rellano=tramoEscalon&&(j==0||j==n-1||(n>16&&j%15<3));
                        float pendiente=Altura(Pos(j+1,0))-Altura(Pos(j,0));
                        float salto=tramoEscalon&&!rellano?Min(SubidaMax,Abs(pendiente)):0;
                        // En el empalme, la pista continúa bajo el acceso
                        // principal. Evitar dos firmes coplanares en la unión.
                        float basePiso=pista?Solera-.008f:Solera;
                        float h1=basePiso+(pendiente>0?salto:0);
                        float h2=basePiso+(pendiente<0?salto:0);
                        var izq=Pos(j,-.87f);var der=Pos(j,.87f);
                        var izq2=Pos(j+1,-.87f);var der2=Pos(j+1,.87f);
                        int tono=rellano?0xCAB99F:j%5==1?suelo-0x030403:suelo;
                        Faja(izq,der,der2,izq2,h1,h2,tono,clase);
                        if(salto>0){
                            if(pendiente>0)Contrahuella(der,izq,salto,0x806957);
                            else Contrahuella(izq2,der2,salto,0x806957);
                        }
                        int borde=tramoEscalon?0x887563:atrio?0xBC9E80:0x958366;
                        float cota=tramoEscalon?.058f:pista?.019f:.032f;
                        Faja(Pos(j,-1),izq,izq2,Pos(j+1,-1),cota,cota,borde,Marble);
                        Faja(der,Pos(j,1),Pos(j+1,1),der2,cota,cota,borde,Marble);
                    }
                    if(pista||atrio)continue;
                    if(tramoEscalon||murete){
                        // La unión de la pista lateral y la escalinata
                        // permanece abierta. El último pretil es del atrio.
                        if(murete||i!=14)Baranda(a+aL*.94f,b+bL*.94f,murete);
                        if(tramoEscalon&&(!lucia||i>=10))
                            Baranda(a-aL*.94f,b-bL*.94f,false);
                    }else if(!lucia&&i>=41)
                        Baranda(a+aL*.94f,b+bL*.94f,false);
                }
            }

            void Baranda(Vector2 a,Vector2 b,bool piedra)
            {
                int n=Max(1,CeilToInt((b-a).magnitude/1.704f));
                int esmalte=lucia?Cal:Acero;
                var anterior=Suelo(a,.052f);
                for(int i=0;i<=n;i++){
                    var actual=Suelo(Vector2.Lerp(a,b,i/(float)n),.052f);
                    if(actual.y< -90)continue;
                    bool pilar=piedra&&i<n&&i%3==0;
                    if(pilar){
                        g.o=actual;
                        g.Box(0xE8E2CD,0,-.116f,.148f,.318f,1.33f,.301f,Revestimiento);
                        g.Box(0x878175,0,1.202f,.183f,.383f,.068f,.365f,Marble);
                        g.Box(0xE4D7B5,0,.828f,.159f,.248f,.273f,.016f,Marble);
                        g.Face(0x303B53,0,.851f,.165f,.204f,.228f,Revestimiento);
                    }else g.Pipe(esmalte,actual-U*.098f,actual+U*.949f,.026f,6);
                    if(i>0&&anterior.y> -90){
                        g.Pipe(esmalte,anterior+U*.928f,actual+U*.928f,.035f,7);
                        g.Pipe(esmalte,anterior+U*.482f,actual+U*.482f,.021f,5);
                        if(piedra){
                            var u=g.f*.084f;
                            var h=U*.124f;
                            g.Quad(0xA89980,anterior+u-U*.26f,anterior+u+h,actual+u+h,actual+u-U*.26f,12);
                            g.Quad(0xBAA786,anterior-u+h,actual-u+h,actual+u+h,anterior+u+h,Marble);
                            g.Quad(0x998365,actual-u-U*.26f,actual-u+h,anterior-u+h,anterior-u-U*.26f,12);
                        }
                    }
                    anterior=actual;
                }
            }
        }
    }
}
