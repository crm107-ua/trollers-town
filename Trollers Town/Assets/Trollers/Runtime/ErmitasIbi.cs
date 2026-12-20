using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        const int CalErmita=0xE9E5D9, SombraCal=0xABA499, PiedraErmita=0xC0A387,
                  TejaErmita=0xB28A65, PuertaErmita=0x4D3025, ForjaErmita=0x373432;
        static readonly Vector3[] PlantaLucia={
            new Vector3(220.11f,0,-432),new Vector3(223.94f,0,-432.32f),
            new Vector3(223.67f,0,-441.75f),new Vector3(236.48f,0,-442.17f),
            new Vector3(236.78f,0,-437.83f),new Vector3(235.4f,0,-437.7f),
            new Vector3(236.19f,0,-421.18f),new Vector3(224.70f,0,-418.81f),
            new Vector3(224.22f,0,-421.36f),new Vector3(220.43f,0,-421.12f)
        };
        // La huella antigua de 1759 coincidía aproximadamente con el atrio,
        // al este de la nave real. El eje nuevo sigue la ortofoto del PNOA.
        static readonly Vector3[] AtrioMiguel={
            new Vector3(-634.92f,0,-147.70f),new Vector3(-640.85f,0,-146.79f),
            new Vector3(-642.35f,0,-156.67f),new Vector3(-636.43f,0,-157.58f)
        };
        internal static bool EnErmita(Vector3 a,Vector3 b)
        {
            Vector3[] p;
            if(a.x>219 && a.x<237 && a.z> -443 && a.z< -418)p=PlantaLucia;
            else if(a.x> -643 && a.x< -634 && a.z> -158 && a.z< -146)p=AtrioMiguel;
            else return false;
            a.y=b.y=0;
            for(int j=0;j<p.Length;j++)
                if((p[j]-a).sqrMagnitude<.0004f&&(p[(j+1)%p.Length]-b).sqrMagnitude<.0004f)return true;
            return false;
        }

        // Dos lotes aditivos. El primero conserva perfil, vanos y tejados a
        // cualquier distancia. El segundo añade solo carpintería y detalle.
        void Ermita(bool lucia,bool detalle)
        {
            if(lucia)
            {
                MarcoErmita(PlantaLucia[6],PlantaLucia[7],0);
                SantaLucia(detalle);
            }
            else
            {
                MarcoErmita(new Vector3(-640.40f,0,-159.11f),new Vector3(-638.82f,0,-146.84f),0);
                o.y=Town.Ground(P(0,0,.088f))+.087f;
                SanMiguel(detalle);
            }
        }

        void MarcoErmita(Vector3 a,Vector3 b,float y)
        {
            a.y=b.y=0;
            ancho=(b-a).magnitude;
            o=(a+b)*.5f;o.y=y;
            r=(b-a)/ancho;f=Vector3.Cross(U,r);
        }

        // A diferencia de los herrajes adosados, estos prismas son visibles
        // desde la cara de atrás, también al mirar por los arcos del porche.
        void SolidoE(int color,float x,float y,float z,float b,float a,float fondo,byte tipo=0)
        {
            Box(color,x,y,z,b,a,fondo,tipo);
            float l=x-b*.5f,d=l+b,p=z-fondo;
            Quad(color,P(d,y,p),P(d,y+a,p),P(l,y+a,p),P(l,y,p),tipo);
        }
        void RoscaE(int color,float x,float arranque,float radio,float yMax,float z,float fondo,int n,byte tipo)
        {
            var v=f*fondo;
            Vector3 ArcoE(int k)=>P(x-Cos(k*PI/n)*radio,arranque+Sin(k*PI/n)*radio,z);
            for(int i=0;i<n;i++)
            {
                var a=ArcoE(i);var d=ArcoE(i+1);
                var b=a;var c=d;b.y=c.y=o.y+yMax;
                Quad(color,a,b,c,d,tipo);
                Quad(color,d-v,c-v,b-v,a-v,tipo);
                Quad(color,a,d,d-v,a-v,tipo);
            }
            var l=P(x-radio,yMax,z);
            var t=P(x+radio,yMax,z);
            Quad(color,l,l-v,t-v,t,tipo);
        }

        // Caballete longitudinal. La bóveda termina en hastiales triangulares.
        void CubiertaE(int muro,float x,float b,float frente,float testero,float alero,float alto,byte tipo)
        {
            float l=x-b*.5f,d=x+b*.5f;
            void Hastial(float z,bool inverso)
            {
                var a=P(l,alero,z);var pico=P(x,alto,z);var c=P(d,alero,z);
                if(inverso)Quad(muro,c,pico,a,a,tipo);
                else Quad(muro,a,pico,c,c,tipo);
            }
            Hastial(frente,false);Hastial(testero,true);
            float caida=(alto-alero)*.22f/(b*.5f);
            var L=P(l-.22f,alero-caida,frente+.18f);
            var M=P(x,alto,frente+.18f);
            var D=P(d+.22f,alero-caida,frente+.18f);
            var v=f*(frente-testero+.36f);
            var capa=U*.116f;
            void Faldon(Vector3 a,Vector3 b)
            {
                Quad(TejaErmita,a-v+capa,b-v+capa,b+capa,a+capa,16);
                Quad(0x87705D,a,b,b-v,a-v,Wood);
                Quad(TejaErmita,a,a+capa,b+capa,b,16);
                Quad(TejaErmita,b-v,b-v+capa,a-v+capa,a-v,16);
            }
            Faldon(L,M);Faldon(M,D);
            Quad(TejaErmita,L-v,L-v+capa,L+capa,L,16);
            Quad(TejaErmita,D,D+capa,D-v+capa,D-v,16);
            Pipe(0xB79672,M+capa,M+capa-v,.098f,7);
        }

        void CampanaE(float x,float y,float z,float s)
        {
            // Perfil de revolución con panza, labio, badajo y yugo.
            Vector3 q=P(x,y,z);
            void Aro(float h0,float h1,float r0,float r1,int color)
            {
                Vector3 A(int j,float rad,float h)=>q+s*(U*h+(r*Cos(j*PI/6)+f*Sin(j*PI/6))*rad);
                for(int i=0;i<12;i++)
                    Quad(color,A(i,r0,h0),A(i+1,r0,h0),A(i+1,r1,h1),A(i,r1,h1),Metal);
            }
            Aro(0,.086f,.314f,.292f,0x9B7641);
            Aro(.086f,.235f,.292f,.216f,0x694B30);
            Aro(.235f,.477f,.216f,.162f,0x795E3C);
            Aro(.477f,.531f,.162f,.035f,0x9E7C43);
            Pipe(0x332D28,q-U*(s*.095f),q+U*(s*.656f),s*.034f);
            Aro(-.106f,-.024f,.049f,.059f,0x57432B);
            SolidoE(0x744030,x,y+.51f*s,z+.12f*s,.712f*s,.205f*s,.244f*s,Wood);
            SolidoE(0x603427,x,y+.716f*s,z+.11f*s,.513f*s,.129f*s,.22f*s,Wood);
            Pipe(ForjaErmita,q+s*(U*.58f-r*.62f),q+s*(U*.58f+r*.62f),s*.043f);
        }

        void MuroE(Vector3 a,Vector3 b,float anchoM,float bajo,int col,byte tipo)
        {
            Vector3 v=Vector3.Cross(U,b-a).normalized*(anchoM*.5f);
            var izq=a-v;var der=a+v;var fin=b-v;var ext=b+v;var suelo=U*bajo;
            Quad(col,der-suelo,der,ext,ext-suelo,tipo);
            Quad(col,fin-suelo,fin,izq,izq-suelo,tipo);
            Quad(col,izq-suelo,izq,der,der-suelo,tipo);
            Quad(col,ext-suelo,ext,fin,fin-suelo,tipo);
            Quad(col,izq,fin,ext,der,tipo);
        }

        // Anillos irregulares de canto calizo, copa de pino o follaje de
        // ciprés. Cada macizo queda anclado por debajo de la cota del MDT.
        void MasaE(Vector3 c,float rx,float h,float rz,int col,int semilla,bool hoja)
        {
            const int caras=9;
            int pasos=hoja?7:4;
            Vector3 Perfil(int i,int j)
            {
                float t=(float)j/pasos;
                float a=i%caras*(2*PI/caras)+semilla*1.41f+.146f*j;
                float rnd=Sin(a*13.4f+semilla+j*27.37f);
                float k=(hoja?Pow(Sin(PI*t)*.9993f+.001f,.48f)*(1.25f-.55f*t):
                    (.86f+.18f*Sin(PI*t)-.46f*Pow(t,4)))*(1+rnd*.129f);
                if(j==pasos)k=.001f;
                return c+r*(rx*(k*Cos(a)+.082f*t))+f*(rz*k*Sin(a))+
                     U*(h*(t+.044f*rnd*Sin(t*PI)));
            }
            for(int j=0;j<pasos;j++)for(int i=0;i<caras;i++)
            {
                int tono=col+((i*3+j*13+semilla)&7)*0x020202;
                Quad(tono,Perfil(i,j),Perfil(i+1,j),Perfil(i+1,j+1),Perfil(i,j+1),hoja?(byte)21:(byte)8);
            }
        }
        void CipresE(float x,float z,float h)
        {
            var pie=P(x,Piso(x,z)-.23f,z);
            Pipe(0x64523B,pie,pie+U*(h*.62f),.117f,7);
            MasaE(pie+U*.42f,h*.087f,h,h*.083f,0x334225,RoundToInt(x*3),true);
        }
        void PinoE(float x,float z,float h)
        {
            var q=P(x,Piso(x,z)-.45f,z);
            var horquilla=q+(U*.68f+r*.097f)*h;
            Pipe(0x604C39,q,horquilla,.24f);
            for(int i=0;i<5;i++)
            {
                float a=i*2.39f;
                var copa=horquilla+(r*Cos(a)+f*Sin(a))*(h*.212f)+U*(i*.319f);
                Pipe(0x5D4635,horquilla-U*.57f,copa+U*.24f,.078f,6);
                MasaE(copa-U*.64f,h*.266f,h*.37f,h*.24f,0x43532D,i+1,true);
            }
        }
        void RocaE(float x,float z,float s,int seed)
        {
            var pie=P(x,Piso(x,z),z);
            MasaE(pie-U*(s*.65f),s,s*1.67f,s*.82f,0x9F9282,seed,false);
            var matojo=pie+r*(s*.635f)+U*(s*.517f);
            for(int i=0;i<9;i++)
            {
                float a=i*2.39f;
                var d=(f*Cos(a)+r*Sin(a))*.154f;
                var v=matojo+d*(1.18f+i*.29f)+U*(.145f+.034f*(i%4));
                var w=Vector3.Cross(U,d)*.38f;
                Quad(0x968447,matojo-w,v,v+w*.18f,matojo+w);
                Quad(0x716C37,matojo+w,v+w*.18f,v,matojo-w);
            }
        }

        // San Miguel. Nave al oeste y explanada de acceso al este, sobre
        // el promontorio que el antiguo polígono 1759 tomaba por iglesia.
        void SanMiguel(bool detalle)
        {
            const float alero=8.21f,cima=10.42f,largo=17.51f;
            float b=ancho;
            if(!detalle)
            {
                SolidoE(PiedraErmita,0,-6,0,b,alero+6,largo,12);
                CubiertaE(PiedraErmita,0,b,0,-largo,alero,cima,12);
                // El enjalbegado se limita al pie del frente.
                Box(CalErmita,0,-2.61f,.042f,b,4.87f,.051f,Revestimiento);
                Box(0xEDE6D7,0,.026f,.093f,3.064f,4.304f,.083f,Marble);
                Box(0x302524,0,.086f,.121f,2.101f,3.666f,.055f,Wood);
                EspadanaMiguel();
                ExplanadaMiguel();
                CipresE(1.37f,7.77f,6.08f);
                PinoE(-10.32f,-7.72f,6.81f);
                PinoE(-11.49f,-14.14f,7.24f);
                PinoE(10.27f,-13.95f,5.67f);
                return;
            }
            MampuestoMiguel();
            for(int lado=-1;lado<=1;lado+=2)
            {
                // Sillares mayores en las dos esquinas y ventilaciones altas.
                for(int j=0;j<12;j++)
                {
                    float d=j%2==0?.474f:.623f;
                    Box(0xD4B89A,lado*(b-d)*.5f,2.284f+j*.49f,.081f,d,.475f,.116f,Marble);
                }
                Box(0x544941,lado*3.989f,7.81f,.093f,.079f,.485f,.124f,Metal);
                Box(0x43332C,lado*3.989f,8.207f,.116f,.111f,.114f,.111f,Zinc);
                for(int k=0;k<6;k++)
                {
                    float x=lado*(.097f+k*.172f);
                    Face(k%2==0?0x4B3126:0x55382D,x,.147f,.145f,.165f,3.564f,Wood);
                    for(int j=0;j<4;j++)Face(0x937557,x,.462f+.954f*j,.158f,.031f,.036f,Metal);
                }
                for(int i=0;i<6;i++)Face(0xA0998B,lado*1.286f,.533f+i*.541f,.116f,.473f,.015f);
                for(int j=0;j<4;j++)
                {
                    float x=lado*(.192f+.366f*j);
                    Stroke(0xAEA693,x*.837f,3.762f,x,4.32f,.11f,.014f);
                }
            }
            // La antigua hornacina conserva el arco y dos jambas de ladrillo.
            Face(0xBD9776,0,5.284f,.076f,1.485f,2.46f,Marble);
            for(int j=0;j<15;j++)
                for(int lado=-1;lado<=1;lado+=2)
                    Face(j%3==0?0xAA694A:0x9B553F,lado*.676f,6.143f+.103f*j,.102f,.254f,.087f,Marble);
            for(int j=0;j<19;j++)
            {
                var a=(j+.5f)*PI/19;
                Stroke(j%2==0?0x935039:0xBB7752,.568f*Cos(a),7.656f+.37f*Sin(a),
                    .853f*Cos(a),7.656f+.72f*Sin(a),.109f,.106f,Marble);
            }
            Box(0x543520,0,5.873f,.113f,.303f,.409f,.059f);
            Box(0xF5D29A,0,5.924f,.12f,.119f,.177f,.04f,Light);
            Box(0xBF9260,-.17f,1.31f,.216f,.141f,.071f,.077f,Metal);
            Box(0xCFBFA7,0,.017f,.32f,2.35f,.131f,.381f,Marble);
            // Ventanuco de la pared meridional visible desde el camino bajo.
            Vector3 origen=o,rr=r,ff=f;
            MarcoErmita(origen+rr*(b*.5f),origen+rr*(b*.5f)-ff*largo,origen.y);
            Box(0xA68364,-5.62f,5.339f,.087f,1.072f,1.921f,.114f,Marble);
            Face(0x493932,-5.62f,5.417f,.109f,.686f,1.581f);
            for(int s=-1;s<=1;s++)Box(ForjaErmita,-5.62f+s*.16f,5.414f,.142f,.024f,1.584f,.042f,Metal);
            o=origen;r=rr;f=ff;ancho=b;
            for(int j=0;j<9;j++)
            {
                RocaE(6.78f+Sin(j*.79f)*.514f,6.24f-j*2.15f,.67f+.24f*Cos(j*1.5f),j);
                RocaE(-6.43f+Sin(j)*.67f,6.83f-j*1.83f,.78f+.36f*Sin(j*2.3f),j+4);
            }
            RocaE(3.41f,7.98f,1.038f,12);
            RocaE(-3.931f,7.483f,.617f,9);
        }

        // Hiladas irregulares con cantos quebrados, estables al cambiar de LOD.
        void MampuestoMiguel()
        {
            var azar=new System.Random(1759);
            float Azar()=>(float)azar.NextDouble();
            int[] tonos={0xCDB397,0xC3A78B,0xC9AB93,0xDEC3A8,0xC2A084,0xD0B498};
            for(int j=0;j<24;j++)
            {
                float y=2.28f+.329f*j,fin=Min(5.58f,(10.394f-y-.306f)*2.74f);
                for(float x=-fin;x<fin-.241f;)
                {
                    float w=Min(fin-x,.336f+.481f*Azar());
                    float z=.018f+.028f*Azar();
                    int tono=tonos[azar.Next(tonos.Length)];
                    var a=P(x+.017f,y+.048f,z);
                    var b=P(x+.066f*Azar(),y+.259f,z);
                    var c=P(x+.135f,y+.301f,z);
                    var d=P(x+w-.05f,y+.294f,z);
                    var e=P(x+w-.01f,y+.071f,z);
                    var k=P(x+w*.6f,y+.006f,z);
                    Quad(tono,a,b,c,k,Marble);
                    Quad(tono,k,c,d,e,Marble);
                    x+=w;
                }
            }
        }

        void EspadanaMiguel()
        {
            const float z=.124f;
            // Mampostería escalonada y hueco real en vez de una mancha negra.
            SolidoE(PiedraErmita,0,9.816f,z,3.374f,.812f,1.306f,12);
            for(int s=-1;s<=1;s+=2)
            {
                SolidoE(PiedraErmita,s*1.042f,10.627f,z,1.078f,1.337f,1.306f,12);
                SolidoE(PiedraErmita,s*.858f,11.961f,z,.711f,.448f,1.306f,12);
                SolidoE(PiedraErmita,s*.761f,12.407f,z,.518f,.487f,1.306f,12);
            }
            RoscaE(PiedraErmita,0,12.345f,.503f,12.903f,z,1.306f,12,12);
            SolidoE(PiedraErmita,0,12.891f,z,1.648f,.221f,1.306f,12);
            SolidoE(PiedraErmita,0,13.105f,z,1.065f,.124f,1.306f,12);
            CampanaE(0,10.98f,-.351f,1.21f);
        }

        void ExplanadaMiguel()
        {
            const float entrada=-.763f;
            // El eje del sendero 782691348 llega a la ranura del pretil este.
            // La explanada de piedra se ajusta al MDT en los dos extremos.
            float yA=Piso(entrada,5.81f)+.091f;
            float Nivel(float x,float z)=>Max(Piso(x,z)+.043f,Lerp(.081f,yA,z/5.73f));
            for(int j=0;j<10;j++)
            {
                float z0=.573f*j,z1=z0+.573f;
                Vector3 A(float x,float z)=>P(x,Nivel(x,z),z);
                for(int k=-4;k<4;k++)
                {
                    float x=k*1.27f;
                    Quad(0xCEBAA2,A(x,z0),A(x+1.27f,z0),A(x+1.27f,z1),A(x,z1),Marble);
                }
            }
            for(int lado=-1;lado<=1;lado+=2)
            {
                float x=lado*5.06f;
                for(int j=0;j<5;j++)
                {
                    float z0=j*1.146f,z1=z0+1.146f;
                    Vector3 a=P(x,Nivel(x,z0),z0),b=P(x,Nivel(x,z1),z1);
                    MuroE(a,b,.41f,4.15f,0x998267,12);
                    MuroE(a+U*.72f,b+U*.72f,.377f,.731f,CalErmita,Revestimiento);
                }
                var inicio=P(x,Nivel(x,5.73f),5.73f);
                var fin=P(entrada+lado*1.074f,Nivel(entrada+lado*1.074f,5.73f),5.73f);
                MuroE(inicio,fin,.416f,3.79f,0x9D856A,12);
                MuroE(inicio+U*.72f,fin+U*.72f,.383f,.739f,CalErmita,Revestimiento);
            }
            for(int j=0;j<4;j++)
            {
                float z=5.948f+j*.294f;
                float y=Max(Piso(entrada,z)+.016f,yA-j*.12f);
                Box(0xCDB99F,entrada,y-.486f,z,2.138f,.49f,.334f,Marble);
            }
        }

        // Santa Lucía. Tres arcos abiertos hacia el pueblo y entrada por el
        // costado de poniente. Las fachadas de la casa y de la nave tienen
        // alineaciones distintas. No se prolonga la del pórtico al castillo.
        void SantaLucia(bool detalle)
        {
            // Eje del sendero desplazado hacia el centro del hueco para no
            // terminar en el testero de la casa. Se mide el borde más alto.
            float piso=Town.Ground(new Vector3(222.67f,o.y,-420.89f))+.651f;
            o.y=piso;
            float mitad=ancho*.5f;
            if(!detalle)
            {
                NaveLucia(P(-mitad,0,-2.83f),P(mitad,0,-2.83f),PlantaLucia[2],PlantaLucia[3],
                    5.41f,7.079f);
                NaveLucia(PlantaLucia[8],PlantaLucia[9],PlantaLucia[0],PlantaLucia[1],
                    5.083f,5.936f);
                // El paño escalonado del testero oriental se asoma al pinar.
                MuroE(PlantaLucia[4]+U*(piso+5.33f),PlantaLucia[3]+U*(piso+5.33f),.41f,13.55f,
                    CalErmita,Revestimiento);
                PorticoLucia(mitad);
                TorreLucia(mitad);
                PasoLucia(mitad,false);
                PretilLucia(mitad);
                CipresE(3.43f,2.44f,7.73f);
                CipresE(-5.71f,2.78f,6.716f);
                PinoE(12.96f,-3.82f,6.818f);
                PinoE(-10.67f,-4.411f,6.899f);
                return;
            }
            PasoLucia(mitad,true);
            DetalleLucia(mitad);
        }

        // Dos hastiales y cuatro paños, incluso cuando la planta no es
        // rectangular. Las cotas del caballete no siguen la ladera.
        void NaveLucia(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float alero,float altura)
        {
            a.y=b.y=c.y=d.y=o.y+alero;
            MuroE(a,b,.18f,alero+9,CalErmita,Revestimiento);
            MuroE(b,c,.18f,alero+9,CalErmita,Revestimiento);
            MuroE(c,d,.18f,alero+9,CalErmita,Revestimiento);
            MuroE(d,a,.18f,alero+9,CalErmita,Revestimiento);
            Vector3 frente=(a+b)*.5f+U*(altura-alero);
            Vector3 testero=(c+d)*.5f+U*(altura-alero);
            Quad(CalErmita,a,frente,b,b,Revestimiento);
            Quad(CalErmita,c,testero,d,d,Revestimiento);
            var fuera=(frente-testero).normalized*.197f;
            var ala=(b-a).normalized*.197f;
            a+=fuera-ala;b+=fuera+ala;
            c+=ala-fuera;d-=ala+fuera;
            frente+=fuera;testero-=fuera;
            var espesor=U*.124f;
            void Borde(Vector3 p,Vector3 q)
                =>Quad(TejaErmita,p,p+espesor,q+espesor,q,16);
            Quad(TejaErmita,d+espesor,testero+espesor,frente+espesor,a+espesor,16);
            Quad(TejaErmita,testero+espesor,c+espesor,b+espesor,frente+espesor,16);
            Borde(a,frente);Borde(frente,b);Borde(b,c);
            Borde(c,testero);Borde(testero,d);Borde(d,a);
            Pipe(0xB59368,frente+espesor,testero+espesor,.106f,8);
        }

        void PorticoLucia(float mitad)
        {
            const float antepecho=1.016f, arranque=1.901f, alto=3.506f, radio=.842f;
            SolidoE(CalErmita,0,-9,0,ancho,9.0f,2.971f,Revestimiento);
            SolidoE(CalErmita,0,0,0,ancho,antepecho,.527f,Revestimiento);
            // Laterales de la galería. El hueco occidental se abre en PasoLucia.
            SolidoE(CalErmita,-mitad+.146f,antepecho,0,.292f,alto-antepecho,2.89f,Revestimiento);
            float previo=-mitad;
            for(int j=0;j<3;j++)
            {
                float x=-3.194f+j*2.176f;
                SolidoE(CalErmita,(previo+x-radio)*.5f,antepecho,0,x-radio-previo,
                    alto-antepecho,.527f,Revestimiento);
                RoscaE(CalErmita,x,arranque,radio,alto,0,.527f,15,Revestimiento);
                previo=x+radio;
            }
            SolidoE(CalErmita,(previo+mitad)*.5f,antepecho,0,mitad-previo,
                alto-antepecho,.527f,Revestimiento);
            // El zócalo de la galería es un antepecho, no una caja maciza.
            // La cara de acceso queda encalada contra la ladera.
            SolidoE(0xCDBBA8,0,-.165f,-.513f,ancho-.19f,.184f,2.521f,Marble);
            SolidoE(0xD6CCB9,0,alto-.119f,.193f,ancho+.331f,.151f,3.376f,Revestimiento);
            SolidoE(0xE0D9C8,0,alto-.034f,.243f,ancho+.428f,.102f,3.421f,Marble);
            SolidoE(TejaErmita,0,alto+.067f,.284f,ancho+.521f,.143f,3.528f,16);
        }

        void TorreLucia(float mitad)
        {
            const float baseT=3.663f,cornisa=7.059f;
            float cx=mitad-1.465f;
            // Dos vanos. El principal contiene la campana y el lateral está vacío.
            SolidoE(CalErmita,cx,baseT,-.163f,2.935f,.793f,2.764f,Revestimiento);
            SolidoE(SombraCal,cx,baseT+.79f,-2.684f,2.926f,2.616f,.253f,Revestimiento);
            SolidoE(SombraCal,cx-1.339f,baseT+.79f,-.221f,.254f,2.613f,2.563f,Revestimiento);
            for(int j=-1;j<=1;j+=2)
            {
                SolidoE(CalErmita,cx+j*1.013f,4.445f,-.162f,.903f,cornisa-4.445f,.456f,Revestimiento);
                Box(Albo,cx+j*1.013f,5.728f,-.065f,.924f,.167f,.487f,Marble);
                Box(Albo,cx+j*1.013f,5.893f,-.022f,.937f,.062f,.4f,Marble);
            }
            RoscaE(CalErmita,cx,5.86f,.5615f,cornisa,-.162f,.456f,16,Revestimiento);
            CampanaE(cx,4.78f,-.77f,1.312f);
            SolidoE(CalErmita,cx,6.841f,-.051f,3.158f,.191f,2.949f,Marble);
            SolidoE(Albo,cx,7.031f,.037f,3.312f,.124f,3.066f,Marble);
            SolidoE(TejaErmita,cx,7.153f,.117f,3.48f,.159f,3.232f,16);
            SolidoE(CalErmita,cx,7.306f,.113f,3.457f,.055f,3.214f,Marble);
            Pipe(ForjaErmita,P(cx-.616f,7.351f,-1.62f),P(cx-.616f,8.474f,-1.62f),.019f,6);
        }

        void PasoLucia(float mitad,bool detalle)
        {
            var origen=o;var rr=r;var ff=f;float b=ancho;
            // Frente occidental. La reja curva y el descansillo se leen
            // desde el camino, incluso con la puerta cerrada.
            MarcoErmita(P(mitad,0,0),P(mitad,0,-2.84f),o.y);
            const float radio=.902f;
            if(!detalle)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    SolidoE(CalErmita,1.16f*s,-.233f,.035f,.522f,3.716f,.482f,Revestimiento);
                    SolidoE(CalErmita,.943f*s,4.44f,.001f,.828f,2.41f,.317f,Revestimiento);
                    Box(Albo,1.148f*s,1.826f,.105f,.566f,.102f,.501f,Marble);
                    Box(Albo,.943f*s,5.745f,.044f,.843f,.152f,.421f,Marble);
                }
                RoscaE(CalErmita,0,1.89f,radio,3.493f,.035f,.482f,16,Revestimiento);
                SolidoE(CalErmita,0,4.438f,0,1.068f,.759f,.303f,Revestimiento);
                RoscaE(CalErmita,0,5.777f,.529f,6.879f,.001f,.304f,13,Revestimiento);
                // Los cinco peldaños absorben el desnivel al terminar
                // el sendero. La cara inferior arranca bajo el apoyo más bajo.
                float llegada=Piso(.267f,1.694f)+.024f;
                for(int j=0;j<5;j++)
                {
                    float y=Lerp(Min(llegada,-.086f),0,(j+1)*.2f),z=1.752f-j*.345f;
                    Box(0xD4B8A0,0,-2.731f,z,2.279f,2.739f+y,.421f,Marble);
                    Box(0xE2CCB4,0,y-.045f,z+.017f,2.286f,.054f,.123f,Marble);
                }
            }
            else
            {
                SolidoE(ForjaErmita,0,.018f,-.431f,1.825f,.31f,.079f,Metal);
                for(int j=-7;j<=7;j++)
                {
                    float x=j*.117f;
                    float cima=1.89f+Sqrt(Max(0,radio*radio-x*x));
                    SolidoE(ForjaErmita,x,.301f,-.441f,j==0?.047f:.023f,cima-.308f,.037f,Metal);
                }
                for(int i=0;i<2;i++)SolidoE(ForjaErmita,0,1.037f+.85f*i,-.435f,1.807f,.031f,.067f,Metal);
                for(int i=0;i<12;i++)
                {
                    float a=PI*i/12,d=a+PI/12;
                    Pipe(ForjaErmita,P(.88f*Cos(a),1.89f+.88f*Sin(a),-.417f),
                                      P(.88f*Cos(d),1.89f+.88f*Sin(d),-.417f),.021f,6);
                }
            }
            o=origen;r=rr;f=ff;ancho=b;
        }

        void PretilLucia(float mitad)
        {
            Vector3 a=P(mitad,.898f,.016f);
            // Desciende siguiendo el borde sur de la rampa de poniente.
            for(int j=1;j<=12;j++)
            {
                float t=j/12f;
                var b=Vector3.Lerp(P(mitad,0,0),new Vector3(210.90f,0,-413.364f),t);
                b.y=Town.Ground(b)+.941f;
                MuroE(a,b,.389f,5.426f,CalErmita,Revestimiento);
                MuroE(a+U*.037f,b+U*.037f,.416f,.089f,0xF5EFE1,Marble);
                a=b;
            }
        }

        void DetalleLucia(float mitad)
        {
            // Galería en sombra con luz interior cálida, cable sobre el blanco,
            // remate de teja y las tres hileras de la placa de reconstrucción.
            for(int j=-1;j<=1;j++)
            {
                float x=-1.017f+j*2.176f;
                Box(SombraCal,x,.077f,-2.654f,1.673f,2.433f,.135f,Marble);
                if(j<=0)
                {
                    Face(0x503427,x,.079f,-2.637f,1.419f,2.162f,Wood);
                    Box(0x745944,x,.105f,-2.567f,.043f,2.095f,.074f,Wood);
                }
                Box(0xFECA8F,x,3.258f,-1.185f,.234f,.121f,.261f,14);
                Box(CalErmita,x,1.002f,.065f,1.765f,.064f,.601f,Marble);
            }
            float px=1.16f;
            Box(0x325171,px,1.124f,-2.592f,1.418f,1.025f,.117f,Marble);
            Box(0xC9AB64,px,1.157f,-2.572f,1.356f,.963f,.093f,Marble);
            Box(0xE9DFC8,px,1.178f,-2.553f,1.304f,.919f,.118f,Marble);
            if(raiz)
            {
                Cartela("ERMITA SANTA LUCÍA",px,1.866f,-2.539f,.173f,1.265f,0xE9DFC8,0x272737);
                Cartela("RECONSTRUIDA ENTRE 1976-79",px,1.622f,-2.539f,.153f,1.265f,0xE9DFC8,0x272737);
                Cartela("POR EL PUEBLO DE IBI",px,1.403f,-2.539f,.159f,1.265f,0xE9DFC8,0x272737);
            }
            for(int j=0;j<57;j++)
            {
                float x=-(mitad+.151f)+.215f*j;
                Pipe(0xC3A78A,P(x,3.708f,.326f),P(x,3.737f,-.043f),.087f,6);
            }
            for(int j=-8;j<=8;j++)
                Pipe(0xBC9D7D,P(mitad-1.465f+j*.202f,7.28f,.159f),
                               P(mitad-1.465f+j*.202f,7.301f,-.26f),.081f,6);
            var a=P(-mitad,2.173f,.18f);
            for(int i=1;i<=8;i++)
            {
                float t=i*.125f;
                var b=P(Lerp(-mitad,mitad,t),2.173f-.547f*t*(1-t),.18f);
                Pipe(0x4C4239,a,b,.012f,5);a=b;
            }
            var origen=o;var rr=r;var ff=f;var anchoPrevio=ancho;
            MarcoErmita(PlantaLucia[8],PlantaLucia[9],o.y);
            Box(0xC6B9A5,0,3.361f,.213f,1.267f,.966f,.151f,Marble);
            Face(0x382F28,0,3.399f,.228f,1.134f,.867f,Pane);
            Face(0x77523D,0,4.086f,.24f,1.145f,.186f,Slat);
            float pie=Piso(.59f,.248f);
            Box(0x604B3C,.59f,pie+.059f,.17f,.862f,2.17f,.152f,Wood);
            for(int j=-2;j<=2;j++)Box(ForjaErmita,.59f+j*.137f,pie+.059f,.206f,.029f,2.17f,.041f,Metal);
            o=origen;r=rr;f=ff;ancho=anchoPrevio;
            for(int j=0;j<14;j++)
            {
                float x=-6.581f+j*1.169f;
                RocaE(x,1.112f+.467f*Sin(j),.805f+.29f*Cos(j*1.761f),j);
            }
            for(int j=0;j<5;j++)RocaE(-6.516f-.452f*j,-j*1.967f,.804f+.21f*Sin(j),j+4);
        }
    }
}
