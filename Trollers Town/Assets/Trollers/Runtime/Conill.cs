using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // PPGL y PPCN son identificadores de paños, no números de portal.
        static bool FrenteOeste(string c)=>c.StartsWith("PPGL")||c.StartsWith("PPCN");
        static bool LadrilloGuillem(string c)=>c=="PPGL05"||c=="PPGL06"||
            c=="PPGL04"||c=="PPGL02"||c=="PPGL01";

        bool BajoOeste(string c,string tipo,float x,float y,float b,float h)
        {
            if(!FrenteOeste(c))return false;
            if(c=="PPCN58"){
                Marco(x,y,b,h,0xCFC6B3,false);
                Tablero(x,y,b,h,0x302620,2);
                for(int lado=-1;lado<=1;lado+=2){
                    float eje=x+lado*b*.25f;
                    Face(0x171719,eje,y+.51f,.18f,b*.38f,h-.68f);
                    Hierro(eje,y+.51f,b*.38f,h-.68f,.21f,true);
                    Face(Brass,eje,y+.32f,.187f,.29f,.055f,Metal);
                }
                return true;
            }
            if(c=="PPCN59"&&tipo=="reja"){
                float nivel=Piso(x)+.37f;
                Face(Iron,x,nivel,.099f,.48f,.25f,Metal);
                for(int i=-2;i<=2;i++)Face(Stone,x+i*.084f,nivel,.108f,.018f,.25f,Metal);
                return true;
            }
            if(c=="PPCN13"){
                // Dos portones con montantes de madera y una serie de
                // ventanales altos sobre respiraderos a ras de calle.
                bool puerta=tipo=="porton";
                float pie=puerta?y:y-.16f;
                float remate=puerta?y+2.25f:pie;
                if(puerta){
                    Face(0x945E38,x,y,.109f,b,2.25f,Wood);
                    for(int i=1;i<20;i++)
                        Face(0x6C452C,x+b*(i/20f-.5f),y,.124f,.018f,2.25f,Wood);
                    Box(Walnut,x,y+1.24f,.148f,b,.052f,.05f,Wood);
                }else{
                    Face(Iron,x,pie-.42f,.092f,b*.67f,.23f,Metal);
                    Hierro(x,pie,b,.86f,.215f,false);
                }
                Bastidor(x,remate,b,4.62f-remate,0x864723,false);
                if(puerta)for(int i=0;i<6;i++)
                    Face(0x7B4A2A,x,remate+.065f+i*.082f,.155f,b,.053f,Wood);
                return true;
            }
            if(tipo=="tabicado"){
                Box(Chalk,x,y+h,.247f,b+.21f,.14f,.22f,Marble);
                for(int s=-1;s<=1;s+=2)
                    Box(Chalk,x+s*(b/2+.065f),y,.245f,.134f,h,.21f,Marble);
                Face(0xB96C4B,x,y,.097f,b,h,Caravista);
                for(int j=0;j<3;j++)
                    for(int k=-2;k<=2;k++)
                        Face(Dark,x+(k+(j%2)*.5f)*b/6,y+h-.29f-j*.19f,.105f,b*.077f,.148f);
                return true;
            }
            if(tipo=="arcoMadera"){
                Tablero(x,y,b,h-.23f,0x543322,2);
                for(int s=-1;s<=1;s+=2){
                    float u=x+s*(b*.5f+.09f);
                    Box(0xD4B493,u,y,.211f,.18f,h-.20f,.2f,Marble);
                    Box(Stone,u,y+h-.35f,.254f,.25f,.19f,.22f,Marble);
                }
                Arco(x,y+h-.23f,b*.5f,.236f,0xD4B493,Walnut,.186f);
                Box(Stone,x,y+h-.06f,.23f,.22f,.22f,.21f,Marble);
                return true;
            }
            if(tipo=="tijera"){
                Face(0x696759,x,y,.094f,b,h,Metal);
                for(int i=0;i<10;i++)for(int j=0;j<5;j++){
                    float l=x+b*(i*.1f-.5f),r=l+b*.1f,v=y+h*j*.2f;
                    Stroke(AceroPlata,l,v,r,v+h*.2f,.147f,.019f,Metal);
                    Stroke(AceroPlata,r,v,l,v+h*.2f,.154f,.019f,Metal);
                }
                return true;
            }
            if(c=="PPCN70"){
                // Dos máquinas retranqueadas frente al testero blanco.
                // Sin atribuir un operador actual al rótulo de la foto.
                Box(0xB74220,x,y,.176f,b,h,.11f,Metal);
                Box(Dark,x,y+h-.38f,.285f,b+.18f,.51f,.27f,Metal);
                for(int s=-1;s<=1;s+=2){
                    float u=x+s*b*.23f;
                    Box(0xDB5428,u,y,.218f,b*.417f,h-.39f,.102f,Metal);
                    Face(0x252A2D,u-.106f,y+.53f,.231f,b*.298f,h-1.11f,Pane);
                    for(int i=0;i<5;i++)
                        Face(0x737371,u-.106f,y+.66f+i*.29f,.24f,b*.29f,.041f,Metal);
                    Box(Iron,u+b*.154f,y+.82f,.258f,.19f,.81f,.059f,Metal);
                    Face(0xBDD2C7,u+b*.154f,y+1.41f,.26f,.131f,.107f,14);
                }
                return true;
            }
            if(tipo=="vidrio"){
                // Los huecos en la curva son demasiado estrechos para
                // superponer una caja de escaparate por cada segmento.
                if(LadrilloGuillem(c)){
                    Face(Glass,x,y,.102f,b,h,Pane);
                    for(int s=-1;s<=1;s+=2)
                        Box(0x51332E,x+s*(b-.05f)*.5f,y,.154f,.05f,h,.074f,Metal);
                    Box(0x51332E,x,y+h-.05f,.158f,b,.052f,.079f,Metal);
                    Box(Stone,x,y,.172f,b,.18f,.15f,Marble);
                }else Vitrina(x,y,b,h,0x443938,"escaparate");
                return true;
            }
            return false;
        }

        // Las barandillas sencillas de la calle estrecha comparten la
        // misma malla. Se reserva la forja ornamentada para balcones concretos.
        void VueloConill(float x,float y,float b,float vuelo)
        {
            Box(Stone,x,y-.145f,vuelo,b,.146f,vuelo+.01f,Marble);
            Hierro(x,y,b-.059f,.88f,vuelo-.043f,false);
            for(int s=-1;s<=1;s+=2)
                Box(Iron,x+s*(b*.5f-.029f),y+.853f,vuelo,.027f,.035f,vuelo,Metal);
        }

        void PisosGuillem(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            bool rojo=c=="PPGL07"||c=="PPGL10",ladrillo=LadrilloGuillem(c);
            float h=(top-3.78f)*.5f;
            for(int j=0;j<2;j++){
                float y=3.48f+j*h;
                if(ladrillo)Box(0xD2BEA9,0,y-.18f,.141f,ancho,.179f,.15f,Marble);
                for(int k=0;k<casa.axes.Length;k++){
                    float x=Eje(casa.axes[k]);
                    if(rojo){
                        float a=Min(2.17f,h-.38f);
                        Marco(x,y+.07f,1.39f,a,Chalk,false);
                        VentanaBloque(x,y+.073f,.087f,1.39f,a,Walnut,k%4==0?.79f:.27f);
                        if(j==0)VueloConill(x,y,2.12f,.58f);
                        else Hierro(x,y+.08f,1.39f,.79f,.206f,false);
                        if(k%5==1)Planter(x,y+.82f,j==0?.64f:.25f);
                    }else if(ladrillo){
                        if(c=="PPGL05"&&k==2){
                            Box(Shade,x,y,.087f,1.9f,h-.21f,.07f);
                            Bastidor(x,y+.044f,1.18f,h-.4f,Walnut,false);
                            Hierro(x,y,1.86f,.92f,.184f,false);
                        }else{
                            float b=Min(1.69f,ancho/casa.axes.Length-.49f);
                            Marco(x,y+.63f,b,1.56f,Stone,false);
                            VentanaBloque(x,y+.63f,.088f,b,1.56f,Walnut,.96f);
                        }
                    }else if(k==0){
                        Box(0xB5A08A,x,y-.17f,.67f,3.06f,h,.68f,Revestimiento);
                        VentanaBloque(x,y+.63f,.67f,2.89f,h-1,Iron,.73f);
                    }else{
                        bool balcon=k%2==1;
                        VentanaBloque(x,y+(balcon?.06f:.71f),.074f,1.39f,balcon?2.16f:1.55f,Walnut,.73f);
                        if(balcon)Balcon(x,y,1.88f,false);
                    }
                }
            }
            if(c=="PPGL07"){
                FocoPalla(Eje(.24f),4.48f);
                FocoPalla(Eje(.71f),4.48f);
            }
            if(c=="PPGL03")Cartela("MOSSÈN GUILLEM",Eje(.073f),2.97f,.235f,.206f,1.68f,Chalk,Iron);
        }

        bool PisosOeste(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            if(!FrenteOeste(c))return false;
            if(c.StartsWith("PPGL")){
                PisosGuillem(casa,top);
                return true;
            }
            if(c=="PPCN13"){
                for(int i=0;i<casa.axes.Length;i++){
                    float x=Eje(casa.axes[i]),b=i<4?1.52f:2.59f;
                    Bastidor(x,5.21f,b,2.38f,Walnut,false);
                    Hierro(x,5.22f,b,.9f,.188f,false);
                    VentanaBloque(x,top-2.59f,.071f,b*.87f,1.66f,Walnut,.19f);
                }
                return true;
            }
            if(c=="PPCN55"){
                for(int s=-1;s<=1;s+=2){
                    Box(Stone,s*(ancho*.5f-.128f),.02f,.126f,.242f,top-.24f,.13f,Marble);
                    Box(Stone,s*1.67f,2.93f,.49f,.26f,.39f,.48f,Marble);
                    Box(Stone,s*1.67f,3.14f,.62f,.34f,.23f,.61f,Marble);
                }
            }
            if(c=="PPCN56")Cartela("JOSÉ NOMDEDEU",Eje(.13f),2.93f,.214f,.18f,1.31f,Chalk,Iron);
            if(c=="PPCN59"){
                for(int i=0;i<2;i++)Box(Chalk,0,1.27f+i*1.76f,.089f,ancho,.058f,.06f,Marble);
                Box(0x60443A,Eje(.46f),1.23f,.22f,.33f,.39f,.17f,Metal);
                Face(Stone,Eje(.46f),1.53f,.225f,.26f,.032f,Metal);
            }
            if(c=="PPCN43")Box(0xB85442,0,-1.84f,.071f,ancho,2.96f,.057f,Revestimiento);
            if(c=="PPCN38")Box(0x494447,0,2.92f,.23f,ancho,.36f,.24f,Marble);
            if(c=="PPCN26")for(int s=-1;s<=1;s+=2)
                Box(0x9B4F38,s*(ancho*.5f-.28f),3.29f,.126f,.54f,top-3.59f,.13f,Caravista);
            var filas=casa.rows.Split(' ');
            var e=casa.axes;
            float h=(top-3.78f)/filas.Length;
            for(int j=0;j<filas.Length;j++){
                float y=3.48f+j*h;
                string estilo=filas[j];
                if(estilo=="mirador"){
                    Box(0xD6BCA7,0,y-.18f,.61f,ancho-.14f,h,.62f,Revestimiento);
                    foreach(float t in e)
                        VentanaBloque(Eje(t),y+.51f,.61f,ancho/e.Length-.192f,h-.97f,Iron,.1f);
                    continue;
                }
                if(estilo=="corrido"){
                    if(c=="PPCN55")Balcon(0,y,ancho-.32f,false);
                    else VueloConill(0,y,ancho-.22f,.66f);
                    if(c=="PPCN38")Planter(Eje(.15f),y+.84f,.719f);
                }
                for(int k=0;k<e.Length;k++){
                    float x=Eje(e[k]);
                    bool ventana=estilo=="ventana";
                    float b=Min(ancho/e.Length*.61f,ventana?1.38f:1.28f);
                    float v=ventana?Min(.78f,h*.28f):.072f;
                    float a=Min(ventana?1.49f:2.19f,h-v-.26f);
                    if(c=="PPCN55"||c=="PPCN43"||c=="PPCN59")
                        Marco(x,y+v,b,a,c=="PPCN55"?0xD9B58D:Chalk,c=="PPCN55");
                    if(c=="PPCN14"||c=="PPCN69"){
                        Face(Shade,x,y+v,.07f,b,a,Revestimiento);
                        Face(Dark,x,y+v+.081f,.077f,b-.14f,a-.16f,Pane);
                    }else{
                        int perfil=c=="PPCN35"||c=="PPCN38"||c=="PPCN43"?Chalk:Walnut;
                        float persiana=c=="PPCN43"?.93f:((k+2*j+seed)%5)*.198f;
                        VentanaBloque(x,y+v,.079f,b,a,perfil,persiana);
                    }
                    if(estilo=="flores")Balcon(x,y,Min(1.86f,ancho/e.Length-.12f),false,true);
                    if(c=="PPCN59"&&j==0){
                        if(k==0){
                            Box(Chalk,x,y,.43f,1.61f,.095f,.46f,Marble);
                            BarandaBanus(x,y+.095f,1.55f,.42f,Chalk);
                        }
                    }else if(estilo=="balcon")VueloConill(x,y,Min(1.81f,ancho/e.Length-.16f),.506f);
                    if(estilo=="antepecho")Hierro(x,y+.073f,b,.85f,.178f,false);
                }
            }
            return true;
        }
    }
}
