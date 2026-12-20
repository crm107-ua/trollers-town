using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Esquina de la Palla y Sant Roc. Coordenadas de los paños 6/7 del
        // sólido 3561 y del 5 de 3560, sin redondear a la rejilla de suelo.
        static readonly Vector3 ChaflanPlata=new Vector3(-13.11f,0,32.81f),
            PlazaPlata=new Vector3(-.29f,0,33.49f), LateralPlata=new Vector3(-15.11f,0,46.89f),
            GarajeSur=new Vector3(-16.44f,0,53.36f), GarajeNorte=new Vector3(-15.40f,0,46.90f),
            PatioNorte=new Vector3(1.65f,0,46.50f), PatioSur=new Vector3(1.50f,0,53.77f);
        const int Pizarra=0x46484D, AceroPlata=0xBEBDB9, PerfilPlata=0x222329;
        const float VueloPlata=5.56f;

        internal static bool EnHotel(Vector3 a,Vector3 b)
        {
            if(a.x< -16.48f||a.x>1.67f||a.z<32.8f||a.z>53.4f)return false;
            a.y=b.y=0;
            return (a-LateralPlata).sqrMagnitude<.0004f&&(b-ChaflanPlata).sqrMagnitude<.0004f ||
                   (a-ChaflanPlata).sqrMagnitude<.0004f&&(b-PlazaPlata).sqrMagnitude<.0004f ||
                   (a-GarajeSur).sqrMagnitude<.0004f&&(b-GarajeNorte).sqrMagnitude<.0004f ||
                   (a-PatioNorte).sqrMagnitude<.0004f&&(b-PatioSur).sqrMagnitude<.0004f;
        }

        // Todos los forjados tienen la misma referencia Y, incluso al girar
        // la esquina. Cada hoja de planta baja sí lee la rasante del portal.
        void MarcoPlata(Vector3 a,Vector3 b,float baseY)
        {
            ancho=Vector3.Distance(a,b);
            o=(a+b)*.5f;o.y=baseY;
            r=(b-a)/ancho;f=Vector3.Cross(U,r);
        }

        void HotelPlata()
        {
            Vector3 norte=Vector3.Cross(U,(PlazaPlata-ChaflanPlata).normalized);
            Vector3 oeste=Vector3.Cross(U,(ChaflanPlata-LateralPlata).normalized);
            float baseY=Town.Ground((ChaflanPlata+PlazaPlata)*.5f+norte*.45f);
            float fin=18.90f-baseY;
            MarcoPlata(ChaflanPlata,PlazaPlata,baseY);
            // Intersección de ambos vuelos, no ortogonales en la planta.
            float borde=-ancho*.5f+(.64f-.84f*Vector3.Dot(norte,oeste))/Vector3.Dot(r,oeste);
            var arista=P(borde,0,.84f);
            ZocaloPlata();
            AccesoPlata(4.32f,3.54f,0);
            AccesoPlata(.16f,3.20f,1);
            AccesoPlata(-3.87f,3.14f,2);
            Cartela("Plaza de",2.24f,3.24f,.148f,.179f,.75f,Pizarra,0xFDF8EF);
            Cartela("la Palla",2.24f,3.06f,.148f,.179f,.75f,Pizarra,0xFDF8EF);
            Cartela("Nº 10",2.24f,2.88f,.148f,.179f,.75f,Pizarra,0xFDF8EF);
            MarquesinaPlata();
            // El último cuerpo claro queda retranqueado respecto a la chapa.
            Box(0xC4A88E,(2.08f+borde)*.5f,fin-1.11f,.081f,2.08f-borde-.91f,1.12f,.081f,Marble);
            Box(0xDECAB4,(2.08f+borde)*.5f,fin-.14f,.155f,2.08f-borde-.79f,.18f,.155f,Marble);
            Face(PerfilPlata,-.72f,fin-.96f,.105f,2.43f,.58f,Slat);
            CuerpoPlata(borde,2.08f,.84f,fin-.98f,0x636468);
            CuerpoPlata(2.08f,ancho*.5f,.14f,fin,0x414248);
            for(int j=0;j<4;j++)
            {
                CuartoPlata(4.22f,2.66f,.14f,j,j+2);
                CuartoPlata(-.54f,2.64f,.84f,j,j);
                CuartoPlata(borde+.90f,1.63f,.84f,j,4-j);
            }
            PlacaLocal("plata",-2.32f,14.53f,.874f,5.97f,1.106f);
            PlacaLocal("plata",-3.31f,8.85f,.874f,4.92f,.91f);
            FocoPlata(.81f,14.49f,.85f);
            FocoPlata(-5.46f,14.49f,.85f);
            FocoPlata(-6.19f,9.21f,.85f);
            FocoPlata(4.17f,5.82f,.15f);
            MarcoPlata(LateralPlata,ChaflanPlata,baseY);
            ZocaloPlata();
            AccesoPlata(-3.02f,4.93f,3);
            Box(0xB9AA98,0,fin-1.11f,.066f,ancho,1.12f,.067f,Marble);
            Box(0xC6B9A6,0,fin-.14f,.155f,ancho,.18f,.155f,Marble);
            // Los tres dientes sobre la calle dejan dos caras orientadas
            // hacia la plaza, cada una con su propia inscripción vertical.
            Vector3 s=P(-ancho*.5f,0,.115f), d=P(-2.45f,0,1.36f),
                    c=P(-2.45f,0,.115f), b=P(2.38f,0,1.36f), a=P(2.38f,0,.115f);
            AlaPlata(a,arista,fin-.98f,0);
            AlaPlata(c,b,fin-.98f,1);
            AlaPlata(s,d,fin-.98f,2);
            AletaPlata(b,a,fin-.98f,"plataH");
            AletaPlata(d,c,fin-.98f,"plataP");
            MarcoPlata(GarajeSur,GarajeNorte,baseY);
            PortonPlata();
            // El otro extremo del patio es también un frente generado por
            // la plantilla. No deben quedar ahí ventanas sobre el nuevo muro.
            MarcoPlata(PatioNorte,PatioSur,baseY);
            Box(0xB69D80,0,-2.16f,.052f,ancho,CotaPorton-baseY+2.17f,.064f,12);
            Box(0xAEA28F,0,CotaPorton-baseY-.055f,.093f,ancho,.117f,.178f,Marble);
        }

        void ZocaloPlata()
        {
            Box(0x38393E,0,-1.7f,.06f,ancho,VueloPlata+1.70f,.061f,Zinc);
            for(float y=1.34f;y<VueloPlata;y+=1.38f)
                Face(PerfilPlata,0,y,.069f,ancho,.018f);
        }

        void CuerpoPlata(float x0,float x1,float z,float alto,int color)
        {
            float x=(x0+x1)*.5f,l=x1-x0;
            Box(color,x,VueloPlata,z,l,alto-VueloPlata,z+.003f,Zinc);
            for(int j=0;j<8;j++)Face(0x282A2F,x,6.51f+1.425f*j,z+.008f,l,.022f);
            Box(0x93908A,x,alto-.083f,z+.08f,l,.118f,.145f,Metal);
        }

        void AlaPlata(Vector3 a,Vector3 b,float alto,int tramo)
        {
            MarcoPlata(a,b,o.y);
            // Cerrar el intradós hasta el muro sin taponar las aletas.
            var fondo=Vector3.Cross(U,(ChaflanPlata-LateralPlata).normalized);
            var a0=a-fondo*Vector3.Dot(a-LateralPlata,fondo);
            var b0=b-fondo*Vector3.Dot(b-LateralPlata,fondo);
            Vector3 v=U*VueloPlata;
            Quad(0x353639,a0+v,a+v,b+v,b0+v);
            v=U*alto;
            Quad(0xA29B91,a0+v,b0+v,b+v,a+v);
            CuerpoPlata(-ancho*.5f,ancho*.5f,.009f,alto,0x585B61);
            float x=tramo==0?ancho*.5f-.84f:0;
            for(int j=0;j<4;j++)CuartoPlata(x,tramo==0?1.49f:2.22f,.009f,j,tramo+j+1);
        }

        void AletaPlata(Vector3 a,Vector3 b,float alto,string nombre)
        {
            MarcoPlata(a,b,o.y);
            CuerpoPlata(-ancho*.5f,ancho*.5f,.012f,alto,0x48494F);
            PlacaLocal(nombre,0,11.31f,.047f,1.105f,6.851f);
            FocoPlata(0,14.96f,.023f);
            FocoPlata(0,7.66f,.023f);
        }

        void FocoPlata(float x,float y,float z)
        {
            Box(PerfilPlata,x,y,z+.25f,.054f,.055f,.25f,Metal);
            Box(PerfilPlata,x,y-.045f,z+.315f,.193f,.148f,.122f,Metal);
            Face(0xF6F0DE,x,y-.029f,z+.319f,.158f,.082f,14);
        }

        void CuartoPlata(float x,float l,float z,int fila,int estado)
        {
            float y=6.66f+2.85f*fila;
            Box(0x25262B,x,y-.07f,z+.076f,l,1.65f,.077f,Metal);
            Face(0x95ABB7,x,y,z+.084f,l-.104f,1.50f,estado%3==0?Warm:Pane);
            float caida=estado%4==0?1.49f:estado%4==1?.17f:.88f;
            Face(0x454954,x-l*.24f,y+1.5f-caida,z+.09f,l*.46f,caida,Slat);
            if(estado%3==0)Face(0x3B3D44,x+l*.24f,y,z+.09f,l*.46f,1.50f,Slat);
            Box(AceroPlata,x,y,z+.118f,.055f,1.50f,.038f,Metal);
            Box(0x6B6A69,x,y-.076f,z+.173f,l+.095f,.076f,.174f,Metal);
        }

        // 0, portón a la plaza. 1, recepción. 2, vitrina. 3, paso de Sant Roc.
        void AccesoPlata(float x,float l,int uso)
        {
            float pie=Max(Piso(x),Max(Piso(x-l*.49f),Piso(x+l*.49f)))+.031f;
            float dintel=uso==3?pie+2.80f:2.73f;
            float alto=dintel-pie;
            Box(PerfilPlata,x,pie-.88f,.104f,l+.16f,6.32f-pie,.056f,Metal);
            Face(uso==0?0x606C76:0x93989C,x,dintel+.09f,.116f,l,5.25f-dintel,uso==0?Pane:Shop);
            Box(PerfilPlata,x,dintel+.09f,.138f,.054f,5.25f-dintel,.029f,Metal);
            Box(AceroPlata,x,dintel,.238f,l+.19f,.087f,.142f,Metal);
            Box(0x7C7A77,x,pie-.77f,.199f,l,.769f,.147f,Marble);
            if(uso==2)
            {
                Vestibulo(x,pie,l,alto,false);
                return;
            }
            if(uso==1 || uso==3)
            {
                float centro=uso==1?x:x-1.11f;
                Vestibulo(centro,pie,1.97f,alto,true);
                for(int lado=-1;lado<=1;lado+=2)
                {
                    float d=centro+lado*1.03f;
                    float borde=x+lado*l*.5f;
                    float largo=Abs(d-borde);
                    Box(uso==1?0x73706E:0x46474C,(d+borde)*.5f,pie,.177f,largo,alto,.076f,Zinc);
                    Face(AceroPlata,(d+borde)*.5f,pie+alto*.5f,.188f,largo,.017f,Metal);
                    TiradorPlata(d,pie,dintel,.225f);
                }
                if(uso==3)
                {
                    PlacaLocal("plata",x,4.19f,.151f,3.83f,.71f);
                    PlacaLocal("plata",x+1.24f,dintel-.48f,.201f,1.92f,.355f);
                }
            }
            else
            {
                Face(0x262731,x,pie,.119f,l,alto,Zinc);
                Face(0x19191D,x,pie,.156f,.029f,alto);
                PlacaLocal("plata",x+.92f,dintel-.48f,.153f,1.41f,.261f);
                for(int lado=-1;lado<=1;lado+=2)TiradorPlata(x+lado*.19f,pie,dintel,.227f);
            }
        }

        // Interior escénico interpretado. El acceso sigue cerrado al jugador.
        void Vestibulo(float x,float y,float b,float a,bool entrada)
        {
            Box(0x473E37,x,y,.135f,b,a,.037f,Wood);
            Face(0x88735B,x,y+.437f,.141f,b*.761f,a-.693f,Wood);
            for(int j=-5;j<=5;j++)
                Face(0x574438,x+j*b*.069f,y+.479f,.144f,.017f,a-.768f,Wood);
            Box(0x6E6860,x,y,.299f,b,.052f,.188f,Marble);
            Box(PerfilPlata,x,y+a-.096f,.342f,b,.093f,.236f,Metal);
            Box(0xFFE0A6,x,y+a-.112f,.283f,b*.902f,.022f,.071f,14);
            if(entrada){
                Box(0x2D2721,x,y+.045f,.243f,b*.659f,.926f,.089f,Wood);
                Box(0xD5B585,x,y+.963f,.254f,b*.689f,.048f,.117f,Marble);
                Box(0x332D2A,x-.284f,y+1.014f,.191f,.316f,.204f,.051f,Metal);
                Box(0x191819,x,y+1.507f,.158f,b*.687f,.274f,.026f,Metal);
                PlacaLocal("plata",x,y+1.643f,.162f,b*.659f,.242f);
            }else{
                Box(0x4C3830,x,y+.094f,.236f,b*.854f,.609f,.089f,Wood);
                Box(0xA28C71,x,y+.686f,.25f,b*.87f,.047f,.108f,Marble);
                for(int j=-1;j<=1;j++){
                    float t=x+b*j*.238f;
                    Pipe(Brass,P(t,y+a-.126f,.213f),P(t,y+a-.624f,.213f),.011f,5);
                    Box(0xF5CE8B,t,y+a-.753f,.254f,.202f,.183f,.099f,14);
                }
            }
            PlacaLocal(null,x,y+a*.5f,.297f,b,a);
            for(int j=-1;j<=1;j++)Box(PerfilPlata,x+j*b*.5f,y,.34f,.048f,a,.065f,Metal);
            Box(PerfilPlata,x,y,.34f,b,.093f,.067f,Metal);
            if(entrada)for(int j=-1;j<=1;j+=2)
                Pipe(AceroPlata,P(x+j*.092f,y+.791f,.371f),P(x+j*.092f,y+1.61f,.371f),.017f);
        }

        void TiradorPlata(float x,float pie,float alto,float z)
        {
            Pipe(AceroPlata,P(x,pie+.21f,z),P(x,alto-.17f,z),.025f);
            for(int j=0;j<2;j++)
            {
                float y=j==0?pie+.43f:alto-.41f;
                Pipe(0x9E9B93,P(x,y,.111f),P(x,y,z),.019f,6);
            }
        }

        void MarquesinaPlata()
        {
            // Tres módulos curvados de la visera de la recepción.
            for(int j=0;j<3;j++)
            {
                float a=-6.28f+j*2.76f;
                for(int k=0;k<8;k++)
                {
                    float x0=a+k*.345f,x1=x0+.345f;
                    float y0=4.96f+.38f*Sin(PI*k/8),y1=4.96f+.38f*Sin(PI*(k+1)/8);
                    var p=P(x0,y0,.149f);var q=P(x1,y1,.149f);
                    var t=P(x1,y1-.16f,1.16f);var s=P(x0,y0-.16f,1.16f);
                    Quad(0xE2D2B9,p,s,t,q,14);
                    Quad(0x998F7F,p,q,t,s,Metal);
                    Stroke(AceroPlata,x0,y0-.16f,x1,y1-.16f,1.176f,.046f,Metal);
                }
                Pipe(0x686966,P(a,5.39f,.104f),P(a,4.80f,1.16f),.024f,6);
                Pipe(0x888684,P(a,4.96f,.105f),P(a,4.80f,1.16f),.024f,6);
            }
        }

        // La foto de acceso muestra un patio tras las dos hojas. La
        // coronación de la malla visible se limita al dintel del portón.
        const float CotaPorton=2.91f;
        internal static void CoronarParking(List<Vector3> day)
        {
            for(int i=0;i<day.Count;i++)
            {
                Vector3 p=day[i];
                if(Abs(p.y-6.094f)>.022f||p.x< -16.46f||p.x>1.67f||p.z<46.47f||p.z>53.80f)continue;
                p.y=0;
                if((p-GarajeNorte).sqrMagnitude<.0004f||(p-GarajeSur).sqrMagnitude<.0004f||
                   (p-PatioNorte).sqrMagnitude<.0004f||
                   (p-PatioSur).sqrMagnitude<.0004f||
                   (p-new Vector3(-2.07f,0,53.78f)).sqrMagnitude<.0004f||
                   (p-new Vector3(-2.07f,0,53.32f)).sqrMagnitude<.0004f)
                {
                    p.y=CotaPorton;
                    day[i]=p;
                }
            }
        }

        void PortonPlata()
        {
            float limite=ancho*.5f,dintel=CotaPorton-o.y;
            float pie=Max(Piso(limite-.74f),Piso(-limite+.74f))+.024f;
            float l=ancho-1.44f;
            Box(PerfilPlata,0,-1.85f,.065f,ancho,dintel+1.87f,.068f,Metal);
            for(int lado=-1;lado<=1;lado+=2)
            {
                float x=(limite-.36f)*lado;
                Box(0x555559,x,-1.84f,.282f,.72f,dintel+2.57f,.352f,Marble);
                Box(0x747273,x,dintel+.675f,.323f,.76f,.065f,.416f,Metal);
                FocoPlata(x,dintel+.71f,.275f);
                Box(0x242630,l*.25f*lado,pie,.112f,l*.5f-.023f,dintel-pie+.047f,.060f,Zinc);
                Face(0x34363D,l*.25f*lado,pie+1.65f,.127f,l*.5f-.022f,.023f);
                TiradorPlata(lado*.175f,pie,dintel,.238f);
            }
            // Tendido observado en la boca del patio y placa del nº 3.
            var ultimo=P(-limite+.19f,dintel+.70f,.092f);
            for(int i=1;i<=8;i++)
            {
                float t=i/8f;
                var siguiente=P((2*t-1)*(limite-.19f),dintel+.70f-1.42f*t*(1-t),.092f);
                Pipe(0x27262B,ultimo,siguiente,.021f,6);
                ultimo=siguiente;
            }
            Cartela("Nº 3",.36f-limite,dintel+.23f,.311f,.183f,.37f,0x535254,0xDDD8D1);
            PlacaLocal("plata",l*.253f,dintel-.609f,.154f,2.01f,.373f);
            Cartela("Aparcamiento",l*.316f,dintel-1.11f,.141f,.226f,1.59f,0x242630,0xF5EFE1);
        }
    }
}
