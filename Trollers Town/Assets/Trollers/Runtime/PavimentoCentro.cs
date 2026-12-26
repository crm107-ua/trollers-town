using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Detalles a ras del pavimento. El lote pertenece a la misma malla
        // que las fachadas del centro. No genera materiales ni colisiones.
        void CalzadaCentro(RegistroIbi registro)
        {
            PlataformaMajor(registro);
            PlataformaGuillem();
            // Bordes compartidos en los quiebros. Los solares abiertos
            // conservan la alineación de las casas contiguas.
            void Plataforma(Vector2[] filas,float margen,int centro,int lado){
                for(int i=2;i<filas.Length;i+=2){
                    var a=filas[i-2];var b=filas[i-1];var c=filas[i];var d=filas[i+1];
                    var u=(b-a).normalized*margen;var v=(d-c).normalized*margen;
                    rasante.Pavimentar(this,a,a+u,c+v,c,.028f,lado,Loseta);
                    rasante.Pavimentar(this,a+u,b-u,d-v,c+v,.028f,centro,23);
                    rasante.Pavimentar(this,b-u,b,d,d-v,.028f,lado,Loseta);
                }
            }
            Plataforma(new Vector2[]{
                new(-31.05f,-101.75f),new(-25.73f,-101.75f),new(-31.03f,-107.73f),new(-25.88f,-107.73f),
                new(-31.15f,-114.09f),new(-25.89f,-114.09f),new(-31.33f,-122.49f),new(-25.82f,-122.49f),
                new(-31.32f,-124.56f),new(-25.68f,-124.56f),new(-31.47f,-129.45f),new(-26.21f,-129.45f),
                new(-31.5f,-132.78f),new(-26.59f,-132.78f),new(-31.84f,-139.14f),new(-27.4f,-139.14f),
                new(-32.16f,-145.2f),new(-27.9f,-145.2f),new(-32.48f,-151.82f),new(-28.42f,-151.82f),
                new(-32.72f,-158.32f),new(-28.71f,-158.32f),new(-33.12f,-163.36f),new(-28.57f,-163.36f)
            },.54f,0x625B58,0xC1AF95);
            Plataforma(new Vector2[]{
                new(6.53f,-119.1f),new(12.81f,-119.1f),new(7.61f,-125.43f),new(12.94f,-125.43f),
                new(8.83f,-133.22f),new(13.1f,-133.22f),new(8.12f,-142.31f),new(12.91f,-142.31f),
                new(8.68f,-148.14f),new(12.37f,-148.14f),new(9.21f,-153.99f),new(12.61f,-153.99f),
                new(9.81f,-160.94f),new(13.78f,-160.94f),new(10.12f,-164.19f),new(14.29f,-164.19f),
                new(11.01f,-172.18f),new(15.27f,-172.18f),new(11.79f,-185.22f),new(16.53f,-185.22f),
                new(12.28f,-193),new(17.04f,-193)},.28f,0xA7A49B,0xB49E86);
            var suelo=new PavimentoCentro(this);
            suelo.Palla();
            suelo.SantVicent();
            suelo.Reservas();
            suelo.Desagües();
            suelo.Bandas();
            suelo.Encuentros();
        }

        // Plataforma única de la Palla a Conill. Los extremos de cada
        // sección siguen ambas fachadas, incluso donde cambia la anchura.
        static readonly (Vector2 norte,Vector2 sur)[] guillem={
            (new(-15.53f,13.61f),new(-16.68f,20.28f)),
            (new(-31.31f,11.05f),new(-32.21f,18.35f)),
            (new(-48.03f,8.31f),new(-49.61f,16.38f))
        };
        static IEnumerable<Vector2> HitosGuillem()
        {
            for(int i=1;i<guillem.Length;i++){
                var a=guillem[i-1];var b=guillem[i];
                for(int j=0;j<4;j++){
                    float t=(j+.5f)*.25f;
                    var n=Vector2.Lerp(a.norte,b.norte,t);
                    var s=Vector2.Lerp(a.sur,b.sur,t);
                    yield return Vector2.MoveTowards(n,s,1.56f);
                    yield return Vector2.MoveTowards(s,n,1.56f);
                }
            }
        }
        void PlataformaGuillem()
        {

            foreach(var p in HitosGuillem()){
                var pie=PlazaSolids.Pie(p.x,p.y);
                Pipe(0x373D40,pie-U*.04f,pie+U*.81f,.057f);
                Pipe(0x9B9D98,pie+U*.716f,pie+U*.75f,.059f);
                BaseHortes(pie,0);
                Box(Iron,0,.8f,.055f,.11f,.018f,.11f,Metal);
            }
        }

        // Tramo 2-0352-05. Las dos alineaciones avanzan hacia el sur.
        // En los huecos sin huella solo se interpola el borde del pavimento.
        void PlataformaMajor(RegistroIbi registro)
        {
            var oeste=new List<Vector3>();
            var este=new List<Vector3>();
            var cortes=new SortedSet<float>();
            foreach(var casa in registro.frentes){
                List<Vector3> lado;
                switch(casa.code){
                    case "M36":case "M38":case "M40":case "M42":case "M44":
                    case "MPR20":case "MPR19":lado=oeste;break;
                    case "M29":case "M33":case "M35":case "M37":lado=este;break;
                    default:continue;
                }
                lado.Add(casa.A);lado.Add(casa.B);
                cortes.Add(casa.az);cortes.Add(casa.bz);
            }
            if(oeste.Count!=14||este.Count!=8)return;
            oeste.Sort((a,b)=>a.z.CompareTo(b.z));
            este.Sort((a,b)=>a.z.CompareTo(b.z));
            float Borde(List<Vector3> lado,float z){
                for(int i=1;i<lado.Count;i++){
                    var a=lado[i-1];var b=lado[i];
                    if(z<=b.z)return Lerp(a.x,b.x,InverseLerp(a.z,b.z,z));
                }
                return lado[lado.Count-1].x;
            }
            // Una sola plataforma enrasada. Se comparten vértices entre
            // franjas y se muestrea el collider también en el centro.
            const byte losaMajor=23;
            const int lateral=4, centro=16, ultimo=2*lateral+2+centro;
            var anterior=new Vector3[ultimo+1];var fila=new Vector3[ultimo+1];
            bool primera=true;
            void Seccion(float z){
                float a=Borde(oeste,z),b=Borde(este,z);
                float margen=Min(.94f,(b-a)*.22f);
                for(int i=0;i<fila.Length;i++){
                    float x=i<=lateral?a+(margen-.13f)*i/lateral:
                        i>=ultimo-lateral?b-(margen-.13f)*(ultimo-i)/lateral:
                        Lerp(a+margen,b-margen,(float)(i-lateral-1)/centro);
                    fila[i]=PuntoJV(new Vector2(x,z),.015f);
                    if(primera||i==0)continue;
                    bool cenefa=i==lateral+1||i==ultimo-lateral;
                    int color=cenefa?0x82786C:i<=lateral||i>ultimo-lateral?0xBDAF99:0xA49886;
                    BandaJV(anterior[i-1],fila[i-1],fila[i],anterior[i],color,cenefa?Marble:losaMajor);
                }
                var tmp=fila;fila=anterior;anterior=tmp;primera=false;
            }
            float inicio=Max(oeste[0].z,este[0].z);
            float fin=Min(oeste[oeste.Count-1].z,este[este.Count-1].z);
            Seccion(inicio);
            foreach(float z in cortes){
                if(z<=inicio||z>fin)continue;
                int n=CeilToInt((z-inicio)/.20f);
                for(int j=1;j<=n;j++)Seccion(Lerp(inicio,z,(float)j/n));
                inicio=z;
            }
        }

        sealed class PavimentoCentro
        {
            readonly FacadeRelief obra;
            internal PavimentoCentro(FacadeRelief obra)=>this.obra=obra;
            const int Pintura=0xEBE8D9, Hierro=0x454644, Sombra=0x242423;
            static readonly int[] Granito={0xC4AB86,0xC0A787,0xB49D7F,0xC5AC8D,0xBDA789};
            static Vector2 Perpendicular(Vector2 eje)=>new Vector2(eje.y,-eje.x);

            // Se recortan las losetas con la misma superficie que las calles.
            void Pieza(Vector2 a,Vector2 b,Vector2 c,Vector2 d,float nivel,int rgb,byte clase=0)
                =>obra.rasante.Pavimentar(obra,a,b,c,d,nivel,rgb,clase);

            void Trazo(Vector2 a,Vector2 b,float ancho,float nivel,int rgb,byte clase=0)
            {
                var v=Perpendicular((b-a).normalized)*(ancho*.5f);
                Pieza(a-v,b-v,b+v,a+v,nivel,rgb,clase);
            }

            internal void SantVicent()
            {
                // Explanada del teatro y franja arbolada. Los límites se
                // acortan frente a las casas y al llegar al cruce de Castalla.
                var esquina=new Vector2(-93.12f,50.92f);
                var eje=new Vector2(7.37f,7.72f).normalized;
                var salida=Perpendicular(eje);
                Vector2 P(float x,float z)=>esquina+eje*x+salida*z;
                for(int fila=0;fila<62;fila++){
                    float z=fila*.46f;
                    float fin=Min(17.46f,23.1f-z*.77f);
                    for(int i=0;i<20;i++){
                        float x=i*.92f+.48f;
                        if(x+.91f>fin)break;
                        var c=P(x+.46f,z+.23f);
                        if((c-new Vector2(-78.4f,40.5f)).sqrMagnitude<.76f||
                           (c-new Vector2(-85.63f,43.89f)).sqrMagnitude<.76f||
                           (c-new Vector2(-71.1f,33.6f)).sqrMagnitude<.76f)continue;
                        int tono=(i*17+fila*7)%5;
                        int color=tono==1?0xC5BBAA:tono==2?0xD6CEBD:0xCEC5B6;
                        Pieza(P(x,z),P(x+.91f,z),P(x+.91f,z+.45f),P(x,z+.45f),.008f,color);
                    }
                }
            }

            internal void Empedrat(RegistroIbi registro)
            {
                // Cada alineación se recorre desde Manuel Soler hacia la iglesia.
                // Se interpola solo sobre las bocacalles, sin invadir las travesías.
                var oeste=new List<Vector2>{new Vector2(12.74f,-25)};
                var este=new List<Vector2>();
                foreach(var f in registro.frentes){
                    if(f.code=="PPEM34"||f.code=="PPEM10R")continue; // retornos perpendiculares
                    if(!f.code.StartsWith("PPEM")&&f.code!="PPMSO"&&f.code!="E10S"&&f.code!="E11S")continue;
                    var lado=f.az<f.bz?oeste:este;
                    lado.Add(new Vector2(f.ax,f.az));
                    lado.Add(new Vector2(f.bx,f.bz));
                }
                oeste.Sort((a,b)=>b.y.CompareTo(a.y));
                este.Sort((a,b)=>b.y.CompareTo(a.y));
                float Borde(List<Vector2> lado,float z){
                    for(int i=1;i<lado.Count;i++){
                        var a=lado[i-1];var b=lado[i];
                        if(z>=b.y)return Lerp(a.x,b.x,InverseLerp(a.y,b.y,z));
                    }
                    return lado[lado.Count-1].x;
                }

                // Retícula hexagonal. Las dos mitades de cada loseta se
                // recortan por la misma diagonal del terreno que las rejillas.
                const float radio=.19f,paso=.32909f;
                var motivos=new[]{new Vector2(31,-101),new Vector2(34.36f,-115.1f),
                    new Vector2(57.3f,-161),new Vector2(66.63f,-184)};
                for(int fila=0;;fila++){
                    float z=-33.28f-fila*1.5f*radio;
                    if(z< -193.3f)break;
                    float iz=Borde(oeste,z),de=Borde(este,z);
                    float offset=(fila&1)*paso*.5f;
                    for(int col=FloorToInt((iz-offset)/paso);col*paso+offset<de+paso*.5f;col++){
                        float x=col*paso+offset;
                        if(x+paso*.5f<=iz)continue;
                        int tono=(col*31+fila*17)&3;
                        int rgb=tono==0?0x92908D:tono==1?0x868787:0x8B8C8B;
                        foreach(var centro in motivos){
                            float d=Vector2.Distance(centro,new Vector2(x,z));
                            if(Abs(d-.33f)<.14f||Abs(d-.91f)<.14f)rgb=0xC2A392;
                        }
                        float l=x-paso*.488f,r=x+paso*.488f,h=radio*.488f;
                        var a=new Vector2(x,z-2*h);var b=new Vector2(x,fila==0?z+h:z+2*h);
                        Pieza(a,new Vector2(l,z-h),new Vector2(l,z+h),b,.009f,rgb);
                        Pieza(b,new Vector2(r,z+h),new Vector2(r,z-h),a,.009f,rgb);
                    }
                }
            }

            internal void Encuentros()
            {
                var centro=new Vector2(93.76f,-202.94f);
                var eje=new Vector2(.972f,.235f).normalized;
                var lado=Perpendicular(eje);
                // Las juntas se abren siguiendo el arco del frente de la
                // escalinata y no cambian la superficie de paso.
                Vector2 Pie(float t,float j)=>centro+lado*((3.27f+j*.14f)*t)+eje*(-3.593f+.325f*t*t-j*.38f);
                for(int i=0;i<16;i++)for(int j=0;j<4;j++){
                    float a=(i-8)*.125f,b=a+.123f;
                    Pieza(Pie(a,j),Pie(a,j+.98f),Pie(b,j+.98f),Pie(b,j),.008f,Granito[(i+2*j)%5],Marble);
                }
                var fuente=new Vector2(83,-210);
                Vector2 Anillo(float t,float r)=>fuente+r*new Vector2(Sin(t),Cos(t));
                for(int j=0;j<2;j++)for(int i=0;i<36;i++){
                    float a=(i+j*.5f)*PI/18,b=a+PI/18-.004f,d=1.469f+.258f*j;
                    Pieza(Anillo(a,d),Anillo(a,d+.251f),Anillo(b,d+.251f),Anillo(b,d),.011f,Granito[(i+j*3)%5],Marble);
                }
            }

            // Frente continuo de los números 12 y 11. Se respeta el hueco del
            // portón anterior, los 1,15 m de acera y la entrada de Empedrat.
            internal void Reservas()
            {
                var inicio=new Vector2(50.08f,-207.83f);
                var eje=(new Vector2(69.68f,-195.30f)-inicio).normalized;
                var lado=Perpendicular(eje);
                Vector2 P(float largo,float fondo)=>inicio+eje*largo+lado*fondo;
                const float desde=10.36f,largo=5.68f,hasta=desde+2*largo;
                const float borde=1.57f,exterior=3.81f,trazo=.076f;
                Trazo(P(desde,borde),P(hasta,borde),trazo,.009f,Pintura);
                Trazo(P(desde,exterior),P(hasta,exterior),trazo,.009f,Pintura);
                for(int i=0;i<3;i++){
                    float t=desde+largo*i;
                    Trazo(P(t,borde+trazo*.5f),P(t,exterior-trazo*.5f),trazo,.009f,Pintura);
                    if(i<2)Pictograma(P(t+largo*.5f,(borde+exterior)*.5f),eje,-lado);
                }
                // Canal de piedra entre la pintura y la acera.
                Encintado(P(9.78f,1.409f),P(22.21f,1.409f),.131f,20);
            }

            void Pictograma(Vector2 origen,Vector2 arriba,Vector2 derecha)
            {
                Vector2 Punto(float x,float y)=>origen+derecha*x+arriba*y;
                Vector2 Arco(float angulo,float radio)=>Punto(-.154f+Cos(angulo)*radio,-.173f+Sin(angulo)*radio);
                for(int i=0;i<28;i++){
                    float a=Deg2Rad*(115+i*9.54f),b=a+Deg2Rad*9.54f;
                    Pieza(Arco(a,.335f),Arco(b,.335f),Arco(b,.436f),Arco(a,.436f),.009f,Pintura);
                }
                var cabeza=Punto(-.224f,.527f);
                for(int i=0;i<16;i++){
                    Vector2 Borde(int j)=>cabeza+.121f*(derecha*Cos(j*PI/8)+arriba*Sin(j*PI/8));
                    Pieza(cabeza,Borde(i),Borde(i+1),cabeza,.009f,Pintura);
                }
                void Linea(float x,float y,float a,float b,float grosor)
                    =>Trazo(Punto(x,y),Punto(a,b),grosor,.009f,Pintura);
                Linea(-.207f,.366f,-.128f,-.096f,.12f);
                Linea(-.158f,.164f,.224f,.164f,.087f);
                Linea(-.165f,-.051f,.295f,-.051f,.112f);
                Linea(.243f,-.029f,.454f,-.479f,.11f);
                Linea(.403f,-.459f,.63f,-.359f,.09f);
            }

            // Adoquín y juntas dispuestas en dirección transversal a les Eres.
            internal void Bandas()
            {
                var dir=(new Vector2(.475f,-.88f)).normalized;
                void Banda(float x,float z,float izquierda,float derecha){
                    var p=new Vector2(x,z);
                    var a=p-dir*izquierda;
                    var b=p+dir*derecha;
                    Encintado(a,b,.226f,RoundToInt((b-a).magnitude/.465f));
                }
                Banda(72.76f,-199.05f,1.94f,3.54f);
                Banda(78,-196,2.32f,3.28f);
                Banda(84,-193,1.43f,3.18f);
            }

            void Encintado(Vector2 a,Vector2 b,float ancho,int piezas)
            {
                var paso=(b-a)/piezas;
                var junta=paso.normalized*.004f;
                for(int i=0;i<piezas;i++)
                    Trazo(a+paso*i+junta,a+paso*(i+1)-junta,ancho,.007f,Granito[i%Granito.Length],Marble);
            }

            internal void Palla()
            {
                var sur=new Vector2(-.162f,.987f);
                var este=new Vector2(sur.y,-sur.x);
                // Sumideros en el paso de servicio y pequeños ángulos de pintura
                // junto al cambio de pavimento, sin añadir desniveles.
                foreach(float z in new[]{-18.2f,-6.8f,5.3f,13.7f})
                    Rejilla(new Vector2(-9.18f-.164f*z,z),este,1);
                foreach(var p in new[]{new Vector2(-3.68f,-25.5f),new Vector2(-.43f,-24.4f),
                    new Vector2(1.46f,-21.5f),new Vector2(6.26f,-23.4f),new Vector2(-3.4f,5.7f)}){
                    Trazo(p,p+este*.38f,.067f,.009f,0xC99B32);
                    Trazo(p+sur*.034f,p+sur*.29f,.067f,.009f,0xC99B32);
                }
            }

            internal void Desagües()
            {
                // Dos canales transversales ajustados a los extremos libres
                // entre aceras. No hay relieves que enganchen al personaje.
                Rejilla(new Vector2(72.17f,-195.72f),new Vector2(.936f,.353f),6);
                Rejilla(new Vector2(35.13f,-214.48f),new Vector2(.166f,-.986f),9);
            }

            void Rejilla(Vector2 centro,Vector2 eje,int modulos)
            {
                eje.Normalize();
                var lado=Perpendicular(eje);
                const float paso=.471f;
                float ancho=modulos*paso*.5f;
                Vector2 P(float t,float v)=>centro+eje*t+lado*v;
                Trazo(P(-ancho,0),P(ancho,0),.309f,.006f,Sombra);
                for(int s=-1;s<=1;s+=2){
                    Trazo(P(-ancho,.137f*s),P(ancho,.137f*s),.029f,.009f,Hierro,Metal);
                    Trazo(P(-ancho,.15f*s),P(ancho,.15f*s),.006f,.012f,0x81796B,Zinc);
                }
                for(int j=0;j<=modulos;j++){
                    float x=j*paso-ancho;
                    Trazo(P(x,-.143f),P(x,.143f),.031f,.011f,Hierro,Metal);
                    if(j==modulos)break;
                    for(int i=1;i<10;i++){
                        float u=x+i*paso*.1f;
                        Trazo(P(u,-.124f),P(u,.124f),.019f,.009f,0x53504C,Metal);
                    }
                }
            }
        }
    }
}
