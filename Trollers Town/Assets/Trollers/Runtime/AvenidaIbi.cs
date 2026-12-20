using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Geometría de lectura a pie de calle. Ver docs/IBI-AVENIDA.md.
        // Se incorpora al lote de fachadas sin reemplazar el asfalto ni editar colisiones.
        void AvenidaIbi()
        {
            var avenida=new JuanCarlosI(this);
            avenida.Glorietas();
            avenida.Separadores();
            avenida.Marcas();
        }

        sealed class JuanCarlosI
        {
            readonly FacadeRelief g;
            internal JuanCarlosI(FacadeRelief lote)=>g=lote;
            const int Hormigon=0xC6C1AE, Borde=0x827E71, Hierba=0x677340,
                      Zahorra=0xB9AA8C, Pintura=0xEEECE1;
            const float Alto=.108f;
            static Vector2 V(float x,float z)=>new Vector2(x,z);
            static Vector2 Derecha(Vector2 u)=>V(-u.y,u.x);
            readonly Dictionary<Vector2,float> suelo=new Dictionary<Vector2,float>();

            Vector3 Nivel(Vector2 p,float h)
            {
                if(!suelo.TryGetValue(p,out float y)){
                    y=Town.Ground(new Vector3(p.x,-100,p.y));
                    if(y< -99)y=Town.Ground(new Vector3(p.x+.002f,-100,p.y+.002f));
                    suelo.Add(p,y);
                }
                return new Vector3(p.x,y+h,p.y);
            }

            // Pintura en la rasante, subdividida al encontrar una arista entre
            // triángulos. La cota real se obtiene también en cada extremo.
            void Raya(Vector2 a,Vector2 b,float ancho,int profundidad=0,int color=Pintura)
            {
                var m=(a+b)*.5f;
                if(profundidad<4 && Abs(Nivel(m,0).y-(Nivel(a,0).y+Nivel(b,0).y)*.5f)>.005f){
                    Raya(a,m,ancho,profundidad+1,color);
                    Raya(m,b,ancho,profundidad+1,color);
                    return;
                }
                var v=Derecha((b-a).normalized)*(ancho*.5f);
                const float y=.012f;
                g.Quad(color,Nivel(a-v,y),Nivel(a+v,y),Nivel(b+v,y),Nivel(b-v,y),Revestimiento);
            }

            void Paso(float x,float z,float dx,float dz,int n,bool rojo=false)
            {
                var centro=V(x,z);
                var eje=V(dx,dz).normalized;
                var lado=Derecha(eje);
                for(int j=0;j<n;j++){
                    var punto=centro+lado*((j-(n-1)*.5f)*.96f);
                    if(rojo && j+1<n){
                        var entre=punto+lado*.48f;
                        Raya(entre-eje*1.78f,entre+eje*1.78f,.48f,0,0xB66453);
                    }
                    Raya(punto-eje*1.78f,punto+eje*1.78f,.48f);
                }
            }

            void Ceda(float x,float z,float dx,float dz)
            {
                var eje=V(dx,dz).normalized;
                var lado=Derecha(eje);
                var c=V(x,z);
                var l=c-lado*.71f;
                var r=c+lado*.71f;
                var punta=c-eje*1.92f;
                Raya(l,r,.15f);
                Raya(l+eje*.07f,punta,.15f);
                Raya(r+eje*.07f,punta,.15f);
                for(int j=-2;j<=2;j++){
                    var p=c+eje*.79f+lado*(j*.62f);
                    Raya(p-lado*.17f,p+lado*.17f,.29f);
                }
            }

            void Flecha(float x,float z,float dx,float dz)
            {
                var eje=V(dx,dz).normalized;
                var lado=Derecha(eje);
                var punta=V(x,z);
                Raya(punta-eje*3.35f,punta,.174f);
                for(int j=-1;j<=1;j+=2)Raya(punta-eje*1.24f+lado*(j*.56f),punta,.21f);
            }

            // P1 · Rafael Alberti y Reis Catòlics. Báculos curvos en las
            // medianas laterales y repetidores de pequeño formato en acera.
            void Semaforos()
            {
                var origen=g.o;var derecha=g.r;var frontal=g.f;
                var eje=V(.81f,-.59f).normalized;
                var lado=Derecha(eje);
                for(int s=-1;s<=1;s+=2){
                    Vector2 Posicion(float lateral)=>V(-72.5f,436)+s*(lado*lateral-eje*2.7f);
                    Poste(Posicion(3.8f),-s*eje,true);
                    Poste(Posicion(10.6f),-s*eje,false);
                }
                g.o=origen;g.r=derecha;g.f=frontal;
            }

            void Poste(Vector2 pie,Vector2 normal,bool baculo)
            {
                const int Verde=0x30443D;
                g.o=Nivel(pie,0);
                g.f=new Vector3(normal.x,0,normal.y);
                g.r=Vector3.Cross(g.f,U);
                var a=g.P(0,-.045f,0);
                var b=g.P(0,baculo?3.92f:2.86f,0);
                g.Pipe(Verde,a,b,baculo?.085f:.058f);
                g.Pipe(Verde,a,g.P(0,.27f,0),baculo?.135f:.097f);
                Cabezal(0,2.38f);
                if(!baculo)return;
                // En cada sentido la ménsula vuela sobre el carril del conductor.
                for(int i=1;i<=7;i++){
                    float t=i*PI/14;
                    var c=g.P(3.1f*(1-Cos(t)),3.92f+1.55f*Sin(t),0);
                    g.Pipe(Verde,b,c,.069f,6);
                    b=c;
                }
                Cabezal(3.1f,5.08f);
            }

            void Cabezal(float x,float y)
            {
                const int Carcasa=0x202426;
                g.Box(Carcasa,x,y,.3f,.365f,1.005f,.225f,Zinc);
                g.Quad(Carcasa,g.P(x+.18f,y,.074f),g.P(x+.18f,y+1,.074f),
                               g.P(x-.18f,y+1,.074f),g.P(x-.18f,y,.074f),Zinc);
                for(int j=0;j<3;j++){
                    float nivel=y+.185f+j*.315f;
                    int color=j==0?0x183A2F:j==1?0x483320:0xF04D32;
                    g.Box(Carcasa,x,nivel+.125f,.48f,.284f,.026f,.18f);
                    Vector3 BordeLente(int i){
                        float t=i*PI/6;
                        return g.P(x+.115f*Cos(t),nivel+.115f*Sin(t),.309f);
                    }
                    var centro=g.P(x,nivel,.322f);
                    for(int i=0;i<12;i++)
                        g.Quad(color,centro,BordeLente(i+1),BordeLente(i),centro,j==2?Light:(byte)0);
                }
            }

            internal void Marcas()
            {
                // P1 a P10. Los 16 nodos de paso occidentales ya se pintaron
                // en IbiCartografia. Tampoco se duplica la discontinua del eje.
                Paso(-72.5f,436,.81f,-.59f,20,true);
                Semaforos();
                Paso(54.5f,342,.81f,-.59f,21);
                Paso(131.5f,287,.81f,-.59f,20);
                Paso(212.2f,229,.81f,-.59f,20);
                Paso(293,170.8f,.824f,-.566f,20);
                Paso(355.8f,124,.824f,-.566f,11);
                Paso(423.6f,86.6f,.824f,-.566f,11);
                Paso(489,37,.824f,-.566f,21);
                Paso(524,12,.824f,-.566f,21);
                Paso(681,-98,.835f,-.55f,11);
                Ceda(-691.53f,447.05f,-.994f,-.111f);
                Ceda(-192.48f,530.17f,.948f,-.319f);
                Ceda(-164.64f,501.98f,-.821f,.571f);
                Ceda(-174.34f,500.91f,-.494f,.87f);
                // Las dos entradas a la glorieta oriental y el embudo de Repsol.
                Flecha(482.4f,43.5f,.824f,-.566f);
                Flecha(529.6f,5.9f,-.824f,.566f);
                Flecha(723,-118.6f,.82f,-.57f);
                Flecha(711,-116.1f,-.82f,.57f);
            }

            // Cuatro aristas por sección, con dos piezas de bordillo y una
            // banda interior. Las juntas comparten posición incluso en curva.
            readonly Vector3[] anterior=new Vector3[4], actual=new Vector3[4];
            void Remate(Vector3 a,Vector3 b)
            {
                var hunde=U*(Alto+.053f);
                g.Quad(Borde,a-hunde,a,b,b-hunde,Revestimiento);
            }

            void Mediana(float ancho,int material,params Vector2[] eje)
            {
                float radio=ancho*.5f;
                for(int j=1;j<eje.Length;j++){
                    var a=eje[j-1];var b=eje[j];
                    var dir=(b-a).normalized;
                    var lado=Derecha(dir);
                    int n=CeilToInt(Vector2.Distance(a,b)/2.8f);
                    for(int i=j==1?0:1;i<=n;i++){
                        var c=Vector2.Lerp(a,b,(float)i/n);
                        bool inicio=i==0,fin=j==eje.Length-1 && i==n;
                        var v=lado;
                        if(i==n&&!fin){
                            v=(lado+Derecha((eje[j+1]-b).normalized)).normalized;
                            v/=Max(.8f,Vector2.Dot(v,lado));
                        }
                        float d=inicio||fin?Max(.20f,radio*.61f):radio;
                        actual[0]=Nivel(c-v*d,Alto);
                        actual[1]=Nivel(c-v*(d-.145f),Alto);
                        actual[2]=Nivel(c+v*(d-.145f),Alto);
                        actual[3]=Nivel(c+v*d,Alto);
                        if(inicio)Remate(actual[3],actual[0]);
                        else{
                            for(int k=0;k<3;k++){
                                int rgb=k==1?material:Hormigon;
                                g.Quad(rgb,anterior[k],anterior[k+1],actual[k+1],actual[k],Revestimiento);
                            }
                            Remate(anterior[0],actual[0]);
                            Remate(actual[3],anterior[3]);
                        }
                        if(fin)Remate(actual[0],actual[3]);
                        for(int k=0;k<4;k++)anterior[k]=actual[k];
                    }
                }
            }

            internal void Separadores()
            {
                // Oeste. Los cortes liberan los ocho pasos dobles de OSM.
                Mediana(.74f,Zahorra,V(-683.8f,451.5f),V(-656.4f,449.6f),V(-640.9f,448.1f));
                Mediana(.88f,Zahorra,V(-595.2f,461.3f),V(-580.9f,466.1f),V(-467.6f,495));
                Mediana(.92f,Zahorra,V(-400.3f,511.9f),V(-344,525.2f),V(-278,540.2f),V(-262,541.2f));
                Mediana(.84f,Hierba,V(-256.8f,541.3f),V(-232.3f,540),V(-216.4f,534.1f));
                Mediana(1.46f,Hierba,V(-211.2f,532.3f),V(-193.6f,525.7f));
                Mediana(.84f,Hierba,V(-165.7f,508.5f),V(-156.8f,500.3f));

                // Dos franjas arboladas separan el tronco de las vías de servicio.
                // Tramos interrumpidos en calles laterales, pasos y ramales.
                Mediana(1.18f,Hierba,V(-122,469),V(-86,442.4f));
                Mediana(1.24f,Hierba,V(-67,428.6f),V(23.4f,362.5f));
                Mediana(1.28f,Hierba,V(-67.4f,437.5f),V(-7.3f,394.4f));
                Mediana(1.28f,Hierba,V(2.4f,387.1f),V(21.3f,373.3f));
                Mediana(1.24f,Hierba,V(33,364.8f),V(54.5f,349.1f));

                // Isla de la Tartana, estrechamiento central y dos cabeceras.
                Mediana(1.04f,Zahorra,V(66.2f,333.8f),V(91.9f,315.2f),V(117.1f,297.2f));
                Mediana(1.39f,Hierba,V(132,282.7f),V(159,263));
                Mediana(1.39f,Hierba,V(174.2f,252.2f),V(207.8f,227.7f));
                Mediana(1.32f,Hierba,V(136.1f,288.8f),V(212.3f,233.1f));
                Mediana(1.34f,Hierba,V(222.5f,217.2f),V(273.1f,181.6f));
                Mediana(1.29f,Hierba,V(226.5f,223.1f),V(282.7f,183.3f));
                Mediana(1.36f,Hierba,V(293.5f,166.4f),V(343.6f,131.4f));
                Mediana(1.31f,Hierba,V(297.6f,172.5f),V(348.6f,137.9f));
                Mediana(1.44f,Hierba,V(358.8f,121.8f),V(413.2f,84.2f));
                Mediana(1.28f,Hierba,V(359.4f,130.3f),V(412,94.9f));
                Mediana(1.31f,Hierba,V(430.1f,73.4f),V(484,36.1f));
                Mediana(1.36f,Hierba,V(427.7f,84.3f),V(487.4f,43.4f));
                Mediana(1.25f,Hierba,V(524.5f,8.5f),V(607.2f,-48.3f),V(668.6f,-90.7f));
                Mediana(1.32f,Hierba,V(528.2f,13.7f),V(556.4f,-4.4f));
                Mediana(1.34f,Hierba,V(568.3f,-12.1f),V(661,-76.4f));
                Mediana(.89f,Hierba,V(696.5f,-102.3f),V(722.2f,-119.7f));
            }

            // Corona de fábrica y relleno por anillos. Cada anillo sigue la
            // inclinación del terreno. El punto central es compartido.
            void Isla(float x,float z,float largo,float ancho,float giro,int relleno)
            {
                var c=V(x,z);
                var u=V(Cos(giro*Deg2Rad),Sin(giro*Deg2Rad));
                var v=Derecha(u);
                int n=largo>6?32:20;
                Vector2 Radio(int i){
                    float t=(i%n)*(2*PI/n);
                    return u*(largo*Cos(t))+v*(ancho*Sin(t));
                }
                float borde=1-.29f/ancho;
                int anillos=CeilToInt(largo/2.1f);
                for(int i=0;i<n;i++){
                    var a=Radio(i);var b=Radio(i+1);
                    var p=Nivel(c+a,Alto);var q=Nivel(c+b,Alto);
                    Remate(p,q);
                    for(int j=anillos;j>=0;j--){
                        float k=borde*j/anillos;
                        var r=Nivel(c+a*k,Alto);
                        var s=Nivel(c+b*k,Alto);
                        int color=j==anillos?Hormigon:relleno;
                        if(j==0)g.Quad(color,p,r,q,p,Revestimiento);
                        else g.Quad(color,p,r,s,q,Revestimiento);
                        p=r;q=s;
                    }
                }
            }

            internal void Glorietas()
            {
                Isla(-715,457.6f,15.4f,5.1f,-34,Hierba);
                Isla(-615.1f,448.2f,8.52f,8.45f,0,Hierba);
                Isla(-435.9f,505.1f,10.87f,7.73f,-25,Zahorra);
                Isla(-177.5f,519.9f,7.08f,6.99f,0,0xC1B5A2);
                Isla(62.5f,336.4f,3.54f,2.38f,-36,Zahorra);
                Isla(120.9f,294.5f,3.65f,2.46f,-36,Zahorra);
                Isla(508.6f,24.5f,4.87f,3.6f,-26,0xCFC6AF);
                Isla(735.1f,-132,6.95f,4.65f,-20,0x948057);
            }
        }
    }
}
