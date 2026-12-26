using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Cotas absolutas del modelo. Los aleros originales de estos dos
        // edificios son los de una sola planta y solo se usan para la selección.
        const float RioAlto=6.4f, VicentAlero=3.85f;
        const int CalizaRio=0xE0BF8C, Aluminio=0xA6A7A2, CalVicent=0xDBCAA9;

        void FrenteSantVicent(string codigo)
        {
            switch(codigo){
                case "PPSV51": TeatroRio(true);break;
                case "PPSV64": TeatroRio(false);break;
                case "PPSV90": LateralAlicante();break;
                case "PPSV39": PortadaVicent();break;
                case "PPSV30": FuenteVicent();break;
                case "PPSV35": HiedraVicent();break;
            }
        }

        // Calle Alicante, frente posterior a la plaza. Despiece horizontal
        // y huecos pequeños, sin repetir las puertas de la fachada principal.
        void LateralAlicante()
        {
            float h=RioAlto-o.y;
            Face(0xB29D86,0,-3,.044f,ancho,h+3,Marble);
            int columnas=RoundToInt(ancho/1.36f);
            float paso=ancho/columnas;
            for(int j=0;j<28;j++){
                float y=h-(j+1)*.57f;
                for(int k=0;k<columnas;k++)
                    Face((k+3*j)%4==0?0xD6BFA2:0xE2CDAE,(k+.5f)*paso-ancho*.5f,y,.057f,paso-.012f,.56f,Marble);
            }
            Box(Aluminio,0,3.54f,.28f,ancho,.14f,.29f,Metal);
            Box(Aluminio,0,h-.19f,.44f,ancho,.18f,.45f,Metal);
            for(int j=0;j<2;j++)
                for(int k=0;k<10;k++){
                    float x=Eje(.054f+k*.097f),y=4.83f+j*2.96f;
                    Box(0xBFA78B,x,y,.095f,.85f,.95f,.054f,Marble);
                    Face(0x484441,x,y+.095f,.102f,.63f,.78f);
                    Box(Stone,x,y,.159f,.85f,.065f,.115f,Marble);
                }
            foreach(float t in new[]{.07f,.31f,.58f,.85f})
                Face(0x53463C,Eje(t),.27f,.071f,.37f,2.95f);
        }

        void GaleriaAlicante(RegistroIbi.Frente casa)
        {
            float h=casa.roof-o.y;
            int cal=Pigmento(casa.paint);
            Face(cal,0,-2,.033f,ancho,h+2,Revestimiento);
            Face(Pigmento(casa.@base),0,-2,.052f,ancho,2.94f,Marble);
            locales.TryGetValue(casa.code,out local);
            PlantaBaja(casa,casa.entry[0]);
            float x=Eje(casa.axes[0]),paso=(h-3.68f)/4;
            for(int j=0;j<4;j++){
                float y=3.48f+j*paso;
                Face(0x6C5846,x,y,.068f,2.83f,paso);
                Bastidor(x,y+.04f,1.52f,2.12f,Walnut,true);
                for(int lado=-1;lado<=1;lado+=2)
                    Box(cal,x+lado*1.52f,y,.46f,.24f,paso,.43f,Revestimiento);
                Box(cal,x,y+paso-.19f,.46f,3.28f,.19f,.43f,Revestimiento);
                Pipe(Iron,P(x-1.42f,y+.94f,.4f),P(x+1.42f,y+.94f,.4f),.027f);
                for(int k=-9;k<=9;k++)
                    Pipe(Iron,P(x+k*.151f,y,.4f),P(x+k*.151f,y+.94f,.4f),.014f);
            }
            Box(cal,0,h-.2f,.47f,ancho,.2f,.46f,Revestimiento);
        }

        void TeatroRio(bool principal)
        {
            float alto=RioAlto-o.y;
            // Piezas de piedra a matajunta, continuas en el encuentro con Castalla.
            Face(0xA88F71,0,-2,.034f,ancho,alto+2,Marble);
            int columnas=RoundToInt(ancho/1.26f);
            float paso=ancho/columnas;
            for(int j=-4;j<20;j++){
                float y=alto+(j-20)*.57f;
                float inicio=(j&1)*.5f;
                for(int i=0;i<columnas+inicio;i++){
                    float a=Max(0,i-inicio),b=Min(columnas,i+1-inicio);
                    int tono=(i+3*j+20)%5;
                    Face(tono==1?0xD5B487:tono==2?0xE7C99D:CalizaRio,
                        (a+b-columnas)*paso*.5f,y,.045f,(b-a)*paso-.012f,.56f,Marble);
                }
            }
            Box(Aluminio,0,alto-.16f,.46f,ancho+.08f,.18f,.48f,Metal);
            float visera=-1.52f-o.y;
            if(principal){
                // Portal retranqueado entre dos grandes jambas, tres puertas dobles.
                float pie=Piso(0,.35f)+.08f;
                const float luz=6.36f;
                for(int s=-1;s<=1;s+=2){
                    float w=(ancho-luz)*.5f;
                    Box(CalizaRio,s*(luz+w)*.5f,-.8f,.78f,w,alto+.8f,.77f,Marble);
                }
                Box(CalizaRio,0,6.42f,.78f,luz,alto-6.42f,.77f,Marble);
                Box(Stone,0,pie-.34f,.78f,luz,.34f,.78f,Marble);
                CristalRio(0,pie,luz,6.42f-pie,6,3,.12f);
                for(int i=-1;i<=1;i++)
                    for(int s=-1;s<=1;s+=2)
                        Pipe(Aluminio,P(i*2.12f+s*.104f,pie+.73f,.25f),P(i*2.12f+s*.104f,pie+1.49f,.25f),.025f);
                Box(Aluminio,0,visera,1.81f,ancho+.35f,.17f,1.82f,Metal);
                Box(Aluminio,ancho*.5f-.19f,visera,.94f,.39f,alto-visera,.94f,Metal);
                Cartela("TEATRO RÍO",0,8.48f,.89f,1.28f,7.36f,CalizaRio,0x423D38);
            }else{
                Box(Aluminio,0,visera,.34f,ancho,.14f,.35f,Metal);
                // El extremo B es la esquina de la plaza.
                foreach(float t in new[]{.07f,.15f,.29f,.37f})
                    Box(0x645343,Eje(t),visera-.87f,.095f,.58f,.78f,.065f,Marble);
                float centro=Eje(.59f);
                Box(0x984E39,centro,-1,.12f,12,visera+1,.12f,Metal);
                for(int i=-5;i<=5;i++)Face(0x673C30,centro+i,-1,.13f,.032f,visera+1,Metal);
                Box(Aluminio,centro,visera,.79f,18.3f,alto-visera,.79f,Metal);
                CristalRio(centro,visera+.15f,18,alto-visera-.34f,10,5,.82f);
            }
        }

        void CristalRio(float x,float y,float b,float h,int n,int filas,float d)
        {
            for(int i=0;i<n;i++)
                for(int j=0;j<filas;j++)
                    Face(j==0?0x354647:j==1?0x53676B:0x70849A,x+b*((i+.5f)/n-.5f),
                        y+h*j/filas,d,b/n,h/filas,Pane);
            for(int i=0;i<=n;i++)Box(Aluminio,x+b*((float)i/n-.5f),y,d+.062f,.066f,h,.08f,Metal);
            for(int i=0;i<=filas;i++)Box(Aluminio,x,y+h*i/filas,d+.064f,b,.067f,.08f,Metal);
        }

        void PortadaVicent()
        {
            float alto=VicentAlero-o.y, pie=.52f;
            Box(CalVicent,0,-2,.065f,ancho,alto+2,.07f,Revestimiento);
            for(int s=-1;s<=1;s+=2){
                for(int j=-2;j<18;j++)
                    Box(0xD1BA99,s*(ancho*.5f-.31f),j*.5f,.113f,.63f,.491f,.12f,Marble);
                Box(Stone,s*1.36f,pie,.211f,.56f,3.98f,.17f,Marble);
                Box(Chalk,s*1.31f,pie+2.42f,.29f,.63f,.15f,.24f,Marble);
                Box(0xB29B7D,s*1.23f,pie+4.03f,.25f,.82f,.16f,.21f,Marble);
            }
            Box(Stone,0,pie+2.54f,.137f,3.26f,1.47f,.09f,Marble);
            Box(Chalk,0,pie+4.07f,.37f,3.64f,.19f,.32f,Marble);
            Face(Walnut,0,pie,.22f,2.14f,2.54f,Wood);
            Arco(0,pie+2.54f,1.07f,1.07f,0xBFA680,Walnut,.223f);
            for(int i=-7;i<=7;i++){
                float x=i*.14f;
                Face(0x5E3826,x,pie,.231f,.013f,2.54f+Sqrt(1.07f*1.07f-x*x),Wood);
            }
            for(int s=-1;s<=1;s+=2)Box(Iron,s*.13f,pie+1.13f,.29f,.06f,.34f,.07f,Metal);
            VentanaBloque(0,alto-2.67f,.103f,1.09f,1.41f,Walnut,0);
            Face(Dark,-3.12f,pie+.73f,.118f,.84f,1.13f);
            Hierro(-3.12f,pie+.73f,.84f,1.13f,.156f,false);
            // Rampa hacia la fuente, con descansillo y pasamanos de cuatro barras.
            float Nivel(float x)=>Lerp(Piso(-6,1.2f)+.025f,pie,InverseLerp(-6,-1.7f,x));
            for(int i=0;i<=12;i++){
                float x=i-6,y=Nivel(x);
                Pipe(Aluminio,P(x,y,1.52f),P(x,y+.94f,1.52f),.033f);
                if(i==12)break;
                float u=x+1,v=Nivel(u);
                Quad(Stone,P(x,y,.05f),P(u,v,.05f),P(u,v,1.59f),P(x,y,1.59f),Marble);
                Quad(0x9E876E,P(x,-1,1.59f),P(x,y,1.59f),P(u,v,1.59f),P(u,-1,1.59f),Marble);
                for(int j=1;j<=4;j++)Pipe(Aluminio,P(x,y+.233f*j,1.52f),P(u,v+.233f*j,1.52f),.024f);
            }
        }

        void FuenteVicent()
        {
            Box(0xBFA587,0,-2,.05f,ancho,VicentAlero-o.y+2,.06f,Marble);
            float x=ancho*.5f-3.1f,y=Piso(x,.65f);
            Box(0xA28D77,x,y-.26f,1.14f,3.8f,1.06f,1.13f,Marble);
            Box(Stone,x,y+.8f,1.19f,3.92f,.1f,1.21f,Marble);
            Box(0x4B7777,x,y+.9f,1.05f,3.58f,.012f,.89f,Pane);
            Box(0xAB9884,x,y+.88f,.28f,2.1f,1.18f,.24f,Marble);
            Box(Stone,x,y+2.06f,.39f,2.34f,.13f,.36f,Marble);
            Box(Stone,x,y+2.19f,.24f,1.09f,.89f,.21f,Marble);
            for(int s=-1;s<=1;s+=2)
                Pipe(Brass,P(x+s*.49f,y+1.6f,.26f),P(x+s*.49f,y+1.54f,.56f),.055f);
        }

        void HiedraVicent()
        {
            float h=VicentAlero-o.y;
            Box(CalVicent,0,-2,.05f,ancho,h+2,.06f,Marble);
            for(int i=0;i<42;i++){
                float x=(i+.5f)*ancho/42-ancho*.5f;
                float y=Piso(x)-.06f;
                for(int j=0;j<8;j++){
                    float a=(h-y-.29f-.21f*Sin(i*2.7f))/8;
                    Box((i+j*3)%5<2?0x405426:0x516331,x,y+j*a,
                        .22f+.081f*Sin(i*12+j*3.4f),ancho/42+.034f,a+.04f,.28f);
                }
            }
        }

        void PlazaSantVicent()
        {
            // Cierre superior del teatro sobre el perímetro real, con la
            // medianera del bloque contiguo en el lado de la plaza.
            var rio=new[]{
                new Vector3(-93.12f,RioAlto,50.92f),new Vector3(-85.75f,RioAlto,58.64f),
                new Vector3(-80.42f,RioAlto,63.94f),new Vector3(-90.49f,RioAlto,80.2f),
                new Vector3(-94.54f,RioAlto,84.99f),new Vector3(-117.6f,RioAlto,112.99f),
                new Vector3(-139.99f,RioAlto,86.81f)};
            var centro=new Vector3(-110,RioAlto,79);
            for(int i=0;i<rio.Length;i++){
                var a=rio[i];var b=rio[(i+1)%rio.Length];
                Quad(0xAC9D8F,centro,b,a,centro);
                if(i==1||i==2||i==3||i==5)
                    Quad(CalizaRio,a-U*9,a,b,b-U*9,Marble);
            }
            // Caja escénica y cuerpo elevado sobre la entrada.
            r=(rio[1]-rio[0]).normalized;f=Vector3.Cross(U,r);
            o=(rio[0]+rio[1])*.5f;
            void Cuerpo(float x,float z,float b,float largo,float h){
                Box(CalizaRio,x,-.03f,z,b,h,largo,Marble);
                Quad(CalizaRio,P(x+b/2,0,z-largo),P(x+b/2,h,z-largo),
                    P(x-b/2,h,z-largo),P(x-b/2,0,z-largo),Marble);
            }
            Cuerpo(0,-.8f,10.36f,8,2.85f);
            Cuerpo(7,-34,17,14,5.6f);

            var iz=new Vector3(-87.55f,VicentAlero,34.75f);
            var de=new Vector3(-96.26f,VicentAlero,42.86f);
            var fondoIz=new Vector3(-96.21f,VicentAlero,25.66f);
            var fondoDe=new Vector3(-108.65f,VicentAlero,29.32f);
            var punta=(iz+de)*.5f+U*1.98f;
            var final=(fondoIz+fondoDe)*.5f+U*1.98f;
            Quad(CalVicent,iz,punta,de,iz,Revestimiento);
            Quad(CalVicent,fondoDe,final,fondoIz,fondoDe,Revestimiento);
            Quad(CalVicent,fondoDe-U*8,fondoDe,fondoIz,fondoIz-U*8,Revestimiento);
            Quad(0xA3694C,iz,fondoIz,final,punta,16);
            Quad(0xA3694C,punta,final,fondoDe,de,16);
            Pipe(0xB17A55,punta,final,.135f);
            for(int j=0;j<=32;j++){
                float t=j/32f;
                Pipe(0xB97E5A,Vector3.Lerp(iz,punta,t),Vector3.Lerp(fondoIz,final,t),.047f,5);
                Pipe(0xB97E5A,Vector3.Lerp(de,punta,t),Vector3.Lerp(fondoDe,final,t),.047f,5);
            }

            // La alineación de bolardos deja libre el paso entre la ermita y el teatro.
            r=(rio[1]-rio[0]).normalized;f=Vector3.Cross(U,r);
            for(int i=0;i<8;i++){
                var p=rio[0]+r*(1.15f+i*1.51f)+f*5.18f;
                p.y=Town.Ground(p);
                Pipe(Aluminio,p,p+U*.81f,.061f);
                Pipe(Chalk,p+U*.68f,p+U*.74f,.063f);
            }
            // Los dos ejemplares intermedios completan la fila hasta el
            // plátano ya horneado frente a la ermita.
            foreach(var p in new[]{new Vector3(-71.1f,0,33.6f),new Vector3(-78.4f,0,40.5f),
                new Vector3(-79.4f,0,58.4f),new Vector3(-108.2f,0,59.7f),new Vector3(-115.6f,0,65.6f)}){
                o=p;o.y=Town.Ground(o);
                bool plaza=p.z<50;
                Pipe(0x87785E,o-U*.08f,o+U*3.25f,plaza?.24f:.148f);
                for(int j=0;j<5;j++){
                    float a=j*2.4f;
                    var copa=o+(r*Cos(a)+f*Sin(a))*(plaza?1.32f:.68f)+U*(3.46f+.32f*j);
                    Pipe(0x81725D,o+U*2.47f,copa,.092f,6);
                    float radio=plaza?2.16f:1.28f;
                    MasaE(copa-U*.61f,radio,radio*1.77f,radio,0x47612E,j+3,true);
                }
            }
            foreach(var p in new[]{new Vector3(-73.83f,0,36.58f),new Vector3(-81.53f,0,44.73f)}){
                o=p;o.y=Town.Ground(o);
                for(int i=0;i<5;i++)Box(Walnut,0,.43f,.27f-i*.108f,1.68f,.052f,.097f,Wood);
                for(int i=0;i<3;i++)Box(Walnut,0,.59f+i*.119f,-.21f,1.68f,.106f,.05f,Wood);
                for(int s=-1;s<=1;s+=2){
                    Pipe(Iron,P(.62f*s,-.09f,-.24f),P(.62f*s,.91f,-.24f),.036f);
                    Pipe(Iron,P(.62f*s,-.09f,.21f),P(.62f*s,.43f,.21f),.036f);
                }
            }
        }
    }
}
