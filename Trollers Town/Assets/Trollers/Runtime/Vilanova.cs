using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Perfil del eje 309 del callejero, coordenadas locales en metros.
        // Las anchuras laterales son de trabajo. El replanteo parte del eje y
        // se ensancha junto a las alineaciones medidas en el modelo catastral.
        static readonly Vector2[] ejeJV={
            new Vector2(282.17f,-141.90f),new Vector2(292.71f,-171.39f),
            new Vector2(306.77f,-206.60f),new Vector2(322.86f,-244.36f),
            new Vector2(338.92f,-283.51f),new Vector2(346.94f,-302.52f),
            new Vector2(368.44f,-349.03f),new Vector2(387.17f,-393.04f),
            new Vector2(389.86f,-402.46f),new Vector2(391.26f,-413.97f),
            new Vector2(392.152f,-451.91f),new Vector2(393.316f,-501.442f),
            new Vector2(393.54f,-510.98f),new Vector2(395.121f,-550.953f),
            new Vector2(397.08f,-600.46f),new Vector2(398.30f,-617.50f),
            new Vector2(398.62f,-620.69f),new Vector2(406.09f,-667.415f),
            new Vector2(413.56f,-714.14f)
        };
        // Abscisa acumulada y distancias a los bordes oeste y este.
        static readonly Vector3[] seccionesJV={
            new Vector3(0,9.3f,10.6f),new Vector3(26,9.3f,10.6f),
            new Vector3(36,10.6f,8.6f),new Vector3(69,10.4f,8.7f),
            new Vector3(103,11.1f,7.8f),new Vector3(130,11.5f,7.5f),
            new Vector3(168,11.6f,7.4f),new Vector3(180,7.5f,7.3f),
            new Vector3(223,7.1f,6.45f),new Vector3(245,7.3f,7.4f),
            new Vector3(281,7,7.2f),new Vector3(305,6.8f,9.3f),
            new Vector3(323,6.35f,6.5f),new Vector3(478,6.4f,6.45f),
            new Vector3(500,6.4f,6.2f),new Vector3(535,6.4f,6.9f),
            new Vector3(596,6.4f,6.9f)
        };

        static float AnchoJV(float s,int lado)
        {
            for(int i=1;i<seccionesJV.Length;i++){
                var a=seccionesJV[i-1];var b=seccionesJV[i];
                if(s<=b.x)return Lerp(lado>0?a.z:a.y,lado>0?b.z:b.y,(s-a.x)/(b.x-a.x));
            }
            return 6.4f;
        }
        static readonly float[] pasosJV={6.57f,74.9f,104.1f,167.3f,230.1f};
        // Abrir el paso únicamente en las bocacalles del lado correspondiente.
        static readonly (float centro,float radio,int lado)[] bocasJV={
            (0,5.2f,0),(69.23f,3.05f,0),(173.224f,4.04f,0),
            (31.317f,4.1f,-1),(110.276f,4.6f,-1),(224.463f,3.45f,1),
            (282.089f,4.16f,1),(480.271f,3.7f,1),(497.355f,3.5f,1)
        };
        static bool CruceJV(float s,int lado){
            if(s>590.6f)return true;
            foreach(var boca in bocasJV)
                if((boca.lado==0||boca.lado==lado)&&Abs(s-boca.centro)<boca.radio)return true;
            return false;
        }
        static Vector3 PuntoJV(Vector2 q,float nivel)
        {
            var p=new Vector3(q.x,-100,q.y);
            float altura=Town.Ground(p);
            if(altura< -90)altura=Town.Ground(p+new Vector3(.003f,0,.002f));
            p.y=altura+nivel;return p;
        }
        void BandaJV(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,byte material)
        {
            if(Min(Min(a.y,b.y),Min(c.y,d.y))< -90)return;
            if(Vector3.Cross(b-a,c-a).y>0)Quad(color,a,b,c,d,material);
            else Quad(color,a,d,c,b,material);
        }
        // Los dos brazos se apoyan en un pie común. La lámpara pertenece al
        // lote de geometría, sin luces de tiempo real ni colliders nuevos.
        void FarolaJV(Vector3 pie,Vector3 eje)
        {
            if(pie.y< -90)return;
            var lado=Vector3.Cross(U,eje);
            Pipe(Iron,pie-U*.06f,pie+U*.52f,.118f);
            Pipe(Dark,pie+U*.47f,pie+U*3.925f,.052f);
            Pipe(Iron,pie+U*.46f,pie+U*.565f,.152f);
            Pipe(Iron,pie+U*3.18f,pie+U*3.31f,.092f);
            for(int signo=-1;signo<=1;signo+=2){
                var baseLuz=pie+U*3.67f+eje*(.61f*signo);
                Vector3 ArcoJV(float a)=>pie+U*(3.28f+.39f*(1-Cos(a)))+eje*(signo*.61f*Sin(a));
                for(int j=0;j<6;j++)Pipe(Iron,ArcoJV(j*PI/12),ArcoJV((j+1)*PI/12),.026f,5);
                Pipe(Iron,baseLuz-U*.038f,baseLuz+U*.09f,.111f);
                Pipe(Iron,baseLuz+U*.459f,baseLuz+U*.525f,.078f);
                Vector3 Globo(int i,int j){
                    float a=PI*i/4,theta=PI*j/4;
                    return baseLuz+U*(.267f-.208f*Cos(theta))+
                           .15f*Sin(theta)*(eje*Cos(a)+lado*Sin(a));
                }
                for(int i=0;i<8;i++)
                for(int j=0;j<4;j++)
                    Quad(0xF5E9C9,Globo(i,j),Globo(i,j+1),Globo(i+1,j+1),Globo(i+1,j),14);
            }
        }
        void PasoJV(Vector2 centro,Vector2 eje,Vector2 normal)
        {
            for(int i=-4;i<=4;i++){
                var p=centro+normal*(i*.87f);
                var a=p-eje*1.5f;var b=p+eje*1.5f;
                var v=normal*.219f;
                rasante.Pavimentar(this,a-v,b-v,b+v,a+v,.016f,0xE2DFD1,0);
            }
        }
        // Las secciones y los cruces comparten un único recorte con Les Eres.
        internal static void TrazarVilanova(SueloCasco plano)
        {
            Vector2 Normal(int j){
                var d=(ejeJV[j+1]-ejeJV[j]).normalized;
                return new Vector2(-d.y,d.x);
            }
            Vector2 Seccion(int j){
                if(j==0)return Normal(0);
                if(j==ejeJV.Length-1)return Normal(j-1);
                var m=Normal(j-1)+Normal(j);
                return m/Vector2.Dot(m,Normal(j));
            }
            float s=0;
            for(int i=1;i<ejeJV.Length;i++){
                var a=ejeJV[i-1];var b=ejeJV[i];
                float largo=Vector2.Distance(a,b);
                for(int lado=-1;lado<=1;lado+=2){
                    // Sólo los cambios de sección y extremos de cruces exigen corte.
                    var cortes=new System.Collections.Generic.SortedSet<float>{s,s+largo};
                    void Corte(float m){if(m>s+.01f&&m<s+largo-.01f)cortes.Add(m);}
                    foreach(var tramo in seccionesJV)Corte(tramo.x);
                    foreach(var boca in bocasJV)if(boca.lado==0||boca.lado==lado){
                        float inicio=boca.centro-boca.radio,fin=boca.centro+boca.radio;
                        Corte(inicio-6);Corte(inicio-2.8f);Corte(inicio);
                        Corte(fin);Corte(fin+2.8f);Corte(fin+6);
                    }
                    foreach(float paso in pasosJV){
                        Corte(paso-5);Corte(paso-2);Corte(paso+2);Corte(paso+5);
                    }
                    Corte(172);Corte(181);Corte(590.6f);
                    Vector2 origen=default,borde=default,exterior=default;
                    float anterior=s;
                    foreach(float d in cortes){
                        float t=(d-s)/largo;
                        var p=Vector2.Lerp(a,b,t);
                        var v=Vector2.Lerp(Seccion(i-1),Seccion(i),t)*lado;
                        float ancho=AnchoJV(d,lado);
                        // Retirar el aparcamiento antes de la esquina y del paso de peatones.
                        float factor=1;
                        foreach(var boca in bocasJV)if(boca.lado==0||boca.lado==lado)
                            factor=Min(factor,Clamp01((Abs(d-boca.centro)-boca.radio-2.8f)/3.2f));
                        foreach(float paso in pasosJV)factor=Min(factor,Clamp01((Abs(d-paso)-2)/3));
                        float radio=4.225f+Clamp(ancho-6.55f,0,2.035f)*Clamp01((181-d)/9)*factor;
                        var q=p+v*radio;
                        var fondo=p+v*ancho;
                        if(d>anterior)
                            plano.SeccionVial(origen,borde,exterior,p,q,fondo,CruceJV((anterior+d)*.5f,lado));
                        anterior=d;
                        origen=p;borde=q;exterior=fondo;
                    }
                }
                s+=largo;
            }
        }

        void Vilanova()
        {
            float s=0;
            // Solo se montan pasos y farolas en los entornos observados.
            float[] postes={-20.4f,44.9f,61.34f,-77.3f,105.5f,-98.6f,-119.4f,
                -132.4f,-145.7f,-160.9f,238.4f,302.1f};
            for(int i=1;i<ejeJV.Length;i++){
                Vector2 a=ejeJV[i-1],b=ejeJV[i],eje=(b-a).normalized;
                Vector2 normal=new Vector2(-eje.y,eje.x);
                float largo=(b-a).magnitude;

                foreach(float d in pasosJV)if(s<=d&&d<s+largo)PasoJV(a+eje*(d-s),eje,normal);
                foreach(float d in postes)if(s<=Abs(d)&&Abs(d)<s+largo){
                    float x=Sign(d)*Min(AnchoJV(Abs(d),d>0?1:-1)-.68f,6.83f);
                    FarolaJV(PuntoJV(a+eje*(Abs(d)-s)+normal*x,.027f),new Vector3(eje.x,0,eje.y));
                }
                s+=largo;
            }
        }

        // Dos arcos de circunferencia de radio dos veces el semiancho,
        // con juntas radiales en el ladrillo de los vanos de El Patronato.
        void PortalVilanova(float x,float y,float b,float alto)
        {
            float radio=Min(.5f*b,alto*.278f),flecha=Sqrt(3f)*radio;
            float recta=alto-flecha;
            bool puerta=b>1.82f;
            int teja=0x9E5637,marco=0x5C3527;
            Bastidor(x,y,2*radio,recta,marco,false);
            if(puerta)Tablero(x,y,2*radio,recta,0x69402C,2);
            for(int lado=-1;lado<=1;lado+=2){
                float jamba=x+(radio+.069f)*lado;
                Box(teja,jamba,y,.17f,.145f,recta,.143f,Caravista);
                Box(Stone,jamba,y+recta-.062f,.195f,.235f,.096f,.16f,Marble);
                Vector3 Borde(int paso,float grueso,float fondo){
                    float a=PI*paso/36;
                    return P(x+lado*(radio+grueso)*(2*Cos(a)-1),y+recta+2*(radio+grueso)*Sin(a),fondo);
                }
                for(int i=0;i<12;i++){
                    int l=lado>0?i+1:i,q=lado>0?i:i+1;
                    var centro=P(x,y+recta,.104f);
                    Quad(0x3B3935,centro,Borde(l,0,.104f),Borde(q,0,.104f),centro,Pane);
                    Quad(i%3==0?0xB26B4C:teja,Borde(l,0,.168f),Borde(l,.11f,.168f),
                        Borde(q,.11f,.168f),Borde(q,0,.168f),Caravista);
                    Pipe(marco,Borde(l,-.017f,.135f),Borde(q,-.017f,.135f),.025f,4);
                }
            }
            Box(marco,x,y,.164f,.062f,alto,.091f,Wood);
            Box(Stone,x,y-.083f,.195f,b+.284f,.091f,.152f,Marble);
        }
        void OjivasVilanova(RegistroIbi.Frente casa,float y,float alto)
        {
            foreach(float t in casa.axes){
                float x=Eje(t),a=Min(2.06f,alto-.52f);
                for(int lado=-1;lado<=1;lado+=2)PortalVilanova(x+lado*.382f,y+.226f,.583f,a);
            }
        }
        void LonaJV(float x,float y,float b)
        {
            const int verde=0x2F6959;
            var a=P(x-b*.5f,y,.164f);var c=P(x+b*.5f,y,.164f);
            var bajar=1.032f*f-.36f*U;
            Quad(verde,a,a+bajar,c+bajar,c,Cloth);
            Quad(0x345045,c,c+bajar,a+bajar,a,Cloth);
            Face(verde,x,y-.524f,1.197f,b,.17f,Cloth);
            Pipe(Chalk,a+bajar,c+bajar,.024f,5);
            Pipe(Chalk,a-U*.802f,a+bajar,.016f,4);
            Pipe(Chalk,c-U*.802f,c+bajar,.016f,4);
        }
        void FormasVilanova(RegistroIbi.Frente casa,float top)
        {
            string codigo=casa.code;
            // Faja de encuentro medida desde cada frente. Su perfil a ambos
            // lados es el mismo que usa el control de umbrales en la prueba.
            int piezas=CeilToInt(ancho/.54f);
            Vector3 PieJV(int j,float d,float dy){
                var p=P(Eje(1-j/(float)piezas),0,d);
                return PuntoJV(new Vector2(p.x,p.z),dy);
            }
            var interior=PieJV(0,0,.048f);var exterior=PieJV(0,1.15f,.042f);
            for(int j=1;j<=piezas;j++){
                var a=PieJV(j,0,.048f);var b=PieJV(j,1.15f,.042f);
                BandaJV(interior,a,b,exterior,0xC4AD96,Loseta);
                interior=a;exterior=b;
            }
            int color=Pigmento(casa.paint);
            void Franja(float y,float altura,int col)=>Box(col,0,y,.102f,ancho,altura,.071f,Marble);
            void Ladrillo(float y,float alto,int col)=>Face(col,0,y,.071f,ancho,alto,Caravista);
            if(codigo=="JV15"||codigo=="JV15C"||codigo=="JV2"){
                Ladrillo(.826f,top-1.10f,color);
                Franja(3.14f,.104f,Stone);
                if(codigo!="JV2"){
                    Franja((top+3.1f)*.5f,.132f,Stone);
                    Franja(top-.827f,.109f,Stone);
                }
            }else if(codigo=="JV3"){
                Face(0x525259,0,-.8f,.07f,ancho,4.048f,Revestimiento);
                for(int i=0;i<5;i++){
                    float x=Eje(.091f+.203f*i);
                    Box(Walnut,x,top,.172f,.105f,1.74f,.143f,Wood);
                    Box(Walnut,x,top+1.655f,.469f,.12f,.105f,2.078f,Wood);
                }
                Box(Walnut,0,top+1.651f,.321f,ancho,.136f,.15f,Wood);
            }else if(codigo=="JV4"){
                // Dos franjas acristaladas separadas por un paño ciego.
                for(int j=0;j<2;j++){
                    float y=j==0?5.25f:top-2.612f;
                    for(int k=0;k<8;k++){
                        if(j==1&&k<4)continue;
                        float x=Eje(.054f+(k+.5f)*.1115f);
                        Bastidor(x,y,ancho*.108f,1.49f,0x706D65,false);
                    }
                    Franja(y-.175f,.149f,Stone);
                }
                Franja(top*.572f,.103f,Shade);
                Franja(top*.774f,.089f,Shade);
                Box(0xABA9A0,0,top-.691f,.857f,ancho,.193f,.829f,Marble);
            }else if(codigo=="JV5"){
                for(int l=-1;l<=1;l+=2)Box(0x985139,l*ancho*.245f,3.271f,.18f,.316f,top-3.53f,.149f,Caravista);
            }else if(codigo=="JV9"||codigo=="JV11"){
                Ladrillo(.821f,2.349f,codigo=="JV9"?0xA8583D:0x9C5147);
            }else if(codigo=="JV10"){
                Face(0x51453A,0,-1.7f,.071f,ancho,4.937f,Revestimiento);
            }else if(codigo=="JV13"||codigo=="JV13C"){
                Face(0xBAA383,0,-1.035f,.069f,ancho,3.441f,12);
            }else if(codigo=="JV14"||codigo=="JV14A"){
                Face(0xD2B393,0,.81f,.068f,ancho,top-1.05f,12);
                if(codigo=="JV14"){
                    float centro=Eje(.516f);
                    for(int l=-1;l<=1;l+=2){
                        Box(0x9B5B43,centro+2.05f*l,.465f,.233f,.355f,top-.48f,.19f,Caravista);
                        Stroke(0x935039,centro+2.18f*l,top,centro,top+.959f,.394f,.169f,Wood);
                    }
                    var c=P(centro,top+.96f,.195f);
                    Quad(0xC8A782,P(centro-2.2f,top,.195f),c,P(centro+2.2f,top,.195f),c-U*.96f,12);
                }
            }else if(codigo=="JV23C"){
                for(int j=0;j<3;j++)Franja(3.297f+j*(top-3.778f)/3,.123f,0xB56145);
            }else if(codigo=="JV24"||codigo=="JV27"){
                float y=top-.039f;
                Box(Chalk,0,y+.706f,.197f,ancho,.075f,.125f,Marble);
                int n=CeilToInt(ancho/.218f);
                for(int i=0;i<n;i++)Box(Stone,Eje((i+.5f)/n),y,.161f,.081f,.714f,.092f,Marble);
            }else if(codigo=="JV31"){
                Ladrillo(.843f,top-1.14f,color);
                for(int i=0;i<7;i++)Bastidor(Eje(.094f+i*.133f),top-1.552f,1.748f,.958f,0x5D6768,false);
            }else if(codigo=="JV30"){
                Face(0x974035,0,-1.12f,.068f,ancho,2.324f,Revestimiento);
                for(int j=0;j<14;j++){
                    float x=Eje((j+.5f)/14);
                    Bastidor(x,top*.561f,ancho/14-.503f,1.923f,0x694A3F,false);
                    if(j!=0&&j!=6&&j!=13){
                        Bastidor(x,1.318f,ancho/14-.675f,1.357f,0x774938,false);
                        Hierro(x,1.294f,ancho/14-.66f,1.38f,.152f,false);
                    }
                    Box(0xBA694B,x-ancho/28,.29f,.182f,.194f,top-.565f,.123f,Revestimiento);
                }
                Franja(top*.535f,.227f,0xC57051);
                Cartela("CLR",Eje(.621f),4.723f,.224f,.747f,2.33f,0xD78160,0xB84236);
            }
        }
    }
}
