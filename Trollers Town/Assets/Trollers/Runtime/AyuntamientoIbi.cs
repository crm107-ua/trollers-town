using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Les Eres 48. La esquina NO y la NE acotan la fachada a la calle.
        // +r es la izquierda de quien la mira una vez aplicada OrientacionIbi.
        static readonly Vector3 ConsNO=new Vector3(276.12f,0,-133.79f),
            ConsNE=new Vector3(290.69f,0,-130.04f),ConsSE=new Vector3(283.46f,0,-107.51f),
            ConsSO=new Vector3(269.35f,0,-112.78f);
        const int Albo=0xE2DFD9, GrisCons=0x99949F, Bronce=0x3D302F, Antracita=0x292931;
        const float CotaCons=25.462f;

        internal static bool PortalAyuntamiento(Vector3 a,Vector3 b)
        {
            a.y=b.y=0;
            return (a-ConsNO).sqrMagnitude<.0004f&&(b-ConsNE).sqrMagnitude<.0004f;
        }
        internal static bool EnAyuntamiento(Vector3 a,Vector3 b)
        {
            if(a.x<269||a.x>291||a.z< -134||a.z> -107)return false;
            a.y=b.y=0;
            return PortalAyuntamiento(a,b) ||
                (a-ConsSO).sqrMagnitude<.0004f&&(b-ConsNO).sqrMagnitude<.0004f ||
                (a-ConsNE).sqrMagnitude<.0004f&&(b-ConsSE).sqrMagnitude<.0004f ||
                (a-ConsSE).sqrMagnitude<.0004f&&(b-ConsSO).sqrMagnitude<.0004f;
        }

        void AyuntamientoIbi()
        {
            // La referencia de todas las plantas es común a los cuatro alzados.
            Vector3 eje=(ConsNE-ConsNO).normalized;
            float suelo=Town.Ground((ConsNO+ConsNE)*.5f+Vector3.Cross(U,eje)*.98f);
            float techo=CotaCons-suelo;
            void Plano(Vector3 a,Vector3 b)
            {
                o=(a+b)*.5f;o.y=suelo;r=(b-a).normalized;
                f=Vector3.Cross(U,r);ancho=Vector3.Distance(a,b);
            }
            Plano(ConsNO,ConsNE);
            Consistorio(techo);
            AceraConsistorial();
            Plano(ConsSO,ConsNO);
            CostadoConsistorial(techo,false);
            Plano(ConsNE,ConsSE);
            CostadoConsistorial(techo,true);
            Plano(ConsSE,ConsSO);
            // No se asignan huecos o rótulos sin identificar en la trasera.
            Box(0xCBC6BD,0,-1.7f,.035f,ancho,techo+1.70f,.052f,Revestimiento);
            Box(0xAD9780,0,-1.7f,.086f,ancho,2.0f,.074f,12);
            Box(GrisCons,0,techo-.116f,.102f,ancho,.12f,.117f,Metal);
        }

        void Consistorio(float techo)
        {
            float mitad=ancho*.5f;
            // Caja central y dos tramos de ático. Las bandas de vidrio se
            // leen en el retranqueo superior detrás de la cornisa continua.
            Box(0x827D83,0,9.43f,.013f,ancho,techo-9.43f,.04f,Revestimiento);
            for(int lado=-1;lado<=1;lado+=2)
            {
                float x=lado*3.79f;
                Box(Albo,x,10.38f,.135f,5.63f,techo-10.38f,.17f,Revestimiento);
                VentanalCons(x,10.57f,.155f,5.52f,.56f,6,false);
                Box(0xC8C5C6,x,techo-.064f,.21f,5.73f,.086f,.25f,Zinc);
            }
            Box(0x94909A,-7.03f,5.10f,.223f,.99f,5.63f,.28f,Revestimiento);
            Box(Albo,.49f,5.12f,.482f,ancho-.98f,5.59f,.51f,Revestimiento);
            Box(0xD5D1CF,.49f,10.65f,.554f,ancho-.92f,.079f,.153f,Metal);
            VentanalCons(-.11f,5.94f,.49f,3.98f,2.16f,4,true);
            VentanalCons(-4.46f,5.94f,.49f,3.81f,2.16f,4,false);
            Box(0xF5F2EB,.54f,8.205f,.659f,13.63f,.104f,.191f,Metal);
            PlacaLocal("ayto",4.10f,8.785f,.545f,5.28f,.33f);
            PlacaLocal("aytoEscudo",-5.11f,9.46f,.544f,.554f,.956f);
            for(int lado=-1;lado<=1;lado+=2)
            {
                float x=lado*5.91f;
                Pipe(Antracita,P(x,9.24f,.52f),P(x,9.24f,1.08f),.031f,7);
                Box(Antracita,x,9.04f,.59f,.115f,.37f,.131f,Metal);
                FarolCons(x,9.23f,1.083f,.85f);
            }
            // Tres paños de la balconada, dos enrasados y un vuelo central.
            for(int j=-1;j<=1;j++)
            {
                bool medio=j==0;
                float z=medio?1.69f:1.034f,x=j*5.08f,b=medio?5.06f:5.11f;
                Box(0x918D98,x,5.102f,z,b,1.776f,.248f,Revestimiento);
                Box(0x575361,x,6.818f,z+.038f,b,.070f,.309f,Zinc);
                Box(Albo,x,6.873f,z+.06f,b,.044f,.325f,Marble);
                Box(0x8B6B50,x,5.035f,z,b,.106f,z+(medio?1.72f:.13f),Wood);
                for(int k=0;k<2;k++)
                {
                    float d=x+(k==0?-1.42f:1.42f);
                    Box(0xFFDEAA,d,5.01f,z-.33f,.222f,.029f,.237f,14);
                    if(medio)Box(0xFFDBA8,d,5.01f,-.79f,.222f,.029f,.237f,14);
                }
                if(!medio)Box(GrisCons,j*2.479f,5.105f,1.68f,.098f,1.755f,.89f,Revestimiento);
                BanderaCons(j*4.06f,z,j);
            }
            ZaguanCons();
        }

        void VentanalCons(float x,float y,float z,float b,float a,int n,bool luz)
        {
            Box(0xF1EDE5,x,y-.12f,z+.082f,b+.24f,a+.24f,.093f,Marble);
            Box(Antracita,x,y,z+.101f,b,a,.032f,Metal);
            float paso=(b-.07f)/n;
            for(int i=0;i<n;i++)
            {
                float s=x-b*.5f+.035f+paso*(i+.5f);
                Face(0x919DA4,s,y+.067f,z+.113f,paso-.063f,a-.134f,luz?Warm:Pane);
            }
            Box(0xB4AAAA,x,y-.045f,z+.155f,b+.095f,.061f,.11f,Zinc);
        }

        void ZaguanCons()
        {
            const float pie=1.518f;
            // Dos líneas de luz de sótano con barrotes y cuatro jardineras
            // por costado. La piedra cubre también las jambas de la escalera.
            for(int lado=-1;lado<=1;lado+=2)
            {
                float x=4.82f*lado;
                Box(0xA9A6AA,x,-.56f,.103f,5.409f,5.608f,1.86f,Revestimiento);
                Box(0x89868E,lado*2.246f,1.43f,.22f,.268f,3.605f,1.911f,Revestimiento);
                Box(0x837F86,lado*7.367f,1.48f,.226f,.296f,3.559f,.228f,Revestimiento);
                VentanalCons(x-1.08f*lado,2.34f,.121f,2.45f,1.49f,3,lado<0);
                Box(0xDBC6AC,x,-.73f,.692f,5.418f,2.623f,.745f,12);
                Box(0xE4D7C2,x,1.883f,.744f,5.431f,.081f,.779f,Marble);
                Box(0x272B31,x,.598f,.726f,4.474f,.624f,.045f,Metal);
                Face(0x48525D,x,.628f,.733f,4.42f,.566f,Pane);
                for(int i=-14;i<=14;i++)
                    Box(0x373D42,x+i*.148f,.604f,.77f,.047f,.615f,.041f,Zinc);
                Box(0xAB9D8F,x,.553f,.795f,4.52f,.057f,.112f,Marble);
                for(int i=0;i<4;i++)
                {
                    float s=lado*(2.966f+i*1.117f);
                    Box(0xCBC1AD,s,1.969f,.657f,1.018f,.222f,.327f,Marble);
                    Box(0x807465,s,2.181f,.627f,.927f,.015f,.262f);
                    for(int k=-4;k<=4;k++)Face(0xAA9D8C,s+k*.105f,1.971f,.666f,.014f,.212f);
                }
            }
            Box(0x302728,0,1.39f,-1.584f,4.36f,3.72f,.175f,Wood);
            for(int i=-2;i<=2;i++)
            {
                float x=.803f*i;
                Face(0x8A999C,x,pie,-1.563f,.756f,2.502f,Shop);
                Face(0x617079,x,4.085f,-1.563f,.756f,.894f,Pane);
            }
            PlacaLocal(null,0,2.77f,-1.536f,3.982f,2.48f);
            for(int lado=-1;lado<=1;lado+=2)
                Pipe(0x9E8C73,P(lado*.362f,2.24f,-1.469f),P(lado*.362f,3.06f,-1.469f),.019f);
            Cartela("48",-2.232f,3.18f,.255f,.142f,.221f,Albo,Antracita);
            Box(0x80604F,-2.232f,2.502f,.26f,.222f,.51f,.043f,Metal);
            // El plano de colisión permanece en el eje del tramo. Se reparte
            // la profundidad entre un primer tramo exterior y el zaguán.
            Box(0xD5D0C8,0,-.55f,-.981f,4.264f,pie+.55f,.674f,Marble);
            for(int k=0;k<9;k++)
            {
                float z=1.118f-.236f*k,y=.087f+(pie-.087f)*(k+1)/9;
                float l=k==0?5.62f:k==1?4.94f:4.255f;
                Box(0xDCD9D4,0,-.407f,z,l,y+.407f,.258f,Marble);
                Box(0xF1EDE2,0,y-.045f,z+.019f,l,.048f,.072f,Marble);
                for(int n=-1;n<=1;n++)Face(0xA59F9B,n*1.16f+(k%2==0?0:.46f),y-.151f,z+.006f,.009f,.113f);
            }
            Pipe(0x794A39,P(-2.024f,1.16f,.966f),P(-2.024f,2.493f,-1.04f),.035f);
            for(int k=0;k<3;k++)
            {
                float z=.664f-.73f*k,y=1.364f+.482f*k;
                Pipe(Bronce,P(-2.024f,y,z),P(-2.137f,y-.103f,z),.018f,6);
            }
            Cartela("ascensor", 2.48f,1.746f,.766f,.153f,.626f,0x366687,Albo);
            Cartela("ascensor",-2.48f,1.746f,.766f,.153f,.626f,0x366687,Albo);
        }

        // Tela plegada alrededor del asta. Cada franja se dibuja a dos caras.
        void BanderaCons(float x,float z,int lado)
        {
            float fondo=z+.123f;
            Pipe(0xBFB9AE,P(x,5.25f,fondo),P(x,10.43f,fondo+.257f),.021f);
            for(int i=0;i<2;i++)Pipe(0xC1BCB3,P(x,5.43f+1.25f*i,z),P(x,5.43f+1.25f*i,fondo+.072f),.029f);
            Vector3 Tela(float t,float v)
            {
                float d=Sin(v*6.4f+t*3.86f);
                return P(x+v*(.112f+.558f*t)+.12f*t*d,
                    10.281f-v*2.636f-.07f*t+.082f*Sin(t*5f-v*3f),
                    fondo+.254f-v*.121f+.101f*Sin(t*11.41f+v*5.1f)+.217f*v);
            }
            int Rojo(int i)=>i==0||i==3?0xB32737:0xF5CD42;
            int n=lado==1?9:4;
            for(int i=0;i<n;i++)for(int j=0;j<7;j++)
            {
                float t0=(float)i/n,t1=(float)(i+1)/n,v0=j/7f,v1=(j+1)/7f;
                int col=lado==0?Rojo(i):lado==1?(j==0?0x304C94:i%2==1?0xB02633:0xECAF3A):
                    (j>=4?0xE2DFD7:i==1?0xAB3D42:0xD6B556);
                Vector3 a=Tela(t0,v0),b=Tela(t0,v1),c=Tela(t1,v1),d=Tela(t1,v0);
                Quad(col,a,b,c,d,17);Quad(col,d,c,b,a,17);
            }
        }

        // Luminarias troncocónicas de la reforma, en acera y sobre ménsulas.
        void FarolCons(float x,float y,float z,float escala)
        {
            void Tronco(float a,float b,float rb,float rt,int tono,byte mat)
            {
                Vector3 B(float t,float h,float rad)=>P(x+Cos(t)*rad*escala,y+h*escala,z+Sin(t)*rad*escala);
                for(int i=0;i<12;i++)
                {
                    float l=i*PI/6,t=(i+1)*PI/6;
                    Quad(tono,B(l,a,rb),B(t,a,rb),B(t,b,rt),B(l,b,rt),mat);
                }
            }
            Tronco(-.066f,.129f,.068f,.087f,Antracita,Metal);
            Tronco(.129f,.504f,.08f,.262f,0xF9E6BF,14);
            Tronco(.504f,.562f,.284f,.272f,0x504E4E,Metal);
            Tronco(.562f,.593f,.272f,.008f,0x726D6A,Zinc);
        }

        void AceraConsistorial()
        {
            Vector3 S(float x,float z,float dy)=>P(x,Piso(x,z)+dy,z);
            void Losas(int color,float a,float b,float cerca,float lejos,float dy,byte tipo)
            {
                int n=CeilToInt((b-a)/.68f);
                for(int i=0;i<n;i++)
                {
                    float x0=Lerp(a,b,(float)i/n),x1=Lerp(a,b,(i+1f)/n);
                    Quad(color,S(x0,cerca,dy),S(x1,cerca,dy),S(x1,lejos,dy),S(x0,lejos,dy),tipo);
                }
            }
            Losas(0x9E958C,-7.41f,7.53f,.296f,3.285f,.06f,Loseta);
            Losas(0xC79C42,-7.23f,7.36f,3.285f,3.456f,.07f,Marble);
            for(int i=-1;i<=1;i+=2)
            {
                float x=i==1?6.62f:-4.27f,z=2.953f,pie=Piso(x,z)+.057f;
                Pipe(Antracita,P(x,pie,z),P(x,pie+3.46f,z),.054f,9);
                Pipe(Antracita,P(x,pie,z),P(x,pie+.16f,z),.147f,10);
                Pipe(Antracita,P(x,pie+.16f,z),P(x,pie+.71f,z),.102f,9);
                Pipe(Antracita,P(x,pie+.71f,z),P(x,pie+.79f,z),.124f,10);
                FarolCons(x,pie+3.465f,z,1);
            }
            // Cruce con el paso peatonal por el este, junto a Les Eres 50.
            Losas(0xBE8D80,7.53f,10.41f,.252f,3.624f,.046f,Loseta);
            for(int j=0;j<9;j++)
                Losas(0xDEDBD0,7.65f,10.38f,3.86f+.839f*j,4.27f+.839f*j,.036f,Marble);
            // Rejilla de pluviales a ras del bordillo.
            Losas(0x343338,5.31f,5.968f,2.671f,2.99f,.072f,Metal);
            for(int i=0;i<9;i++)
                Losas(0x797470,5.334f+.071f*i,5.367f+.071f*i,2.683f,2.972f,.083f,Metal);
        }

        void CostadoConsistorial(float techo,bool este)
        {
            Box(0xC8C5C3,0,-1.78f,.036f,ancho,techo+1.79f,.054f,Revestimiento);
            Box(0xB6A999,0,-1.77f,.059f,ancho,2.81f,.065f,12);
            Box(0xB1ACAC,0,techo-.104f,.147f,ancho,.12f,.166f,Metal);
            if(!este)
            {
                Box(GrisCons,ancho*.5f-1.026f,1.02f,.072f,2.086f,9.68f,.089f,Revestimiento);
                return;
            }
            // Galería del ascensor visible inmediatamente al doblar la esquina.
            // Solo se representa el primer cuerpo documentado desde Les Eres.
            float x=-ancho*.5f+2.39f, pie=Piso(x,.26f);
            Box(0x73554D,x,pie-.26f,.257f,3.49f,10.82f-pie,.277f,Metal);
            for(int j=0;j<4;j++)
            {
                float y=j==0?pie+.074f:2.368f*(j-1)+2.22f;
                float alto=j==0?2.16f-y:2.281f;
                for(int s=-1;s<=1;s+=2)
                    Face(0x92ACB4,x+s*.833f,y,.275f,1.597f,alto,Pane);
                PlacaLocal(null,x,y+alto*.5f,.287f,3.273f,alto);
            }
            Box(0x9F816B,x,9.304f,.343f,3.56f,1.31f,.365f,Zinc);
            Box(0xD1CCC5,x,pie-.15f,.345f,3.51f,.20f,.377f,Marble);
        }
    }
}
