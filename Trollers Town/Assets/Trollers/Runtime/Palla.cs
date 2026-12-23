using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // PP usa la arista de la cartografía local como identificador, no el
        // número postal. Los ejes se leen de izquierda a derecha desde la plaza.
        // Los ejes de planta baja se miden desde B. Mantener el umbral
        // calculado por PlantaBaja incluso en las persianas de una sola pieza.
        bool BajoPalla(string codigo,string tipo,float x,float y,float b,float h)
        {
            if(codigo=="PPEM34"||codigo=="PPEM35"){
                Marco(x,y,b,h,0x353238,false);
                if(tipo=="metal")Face(0x656060,x,y,.113f,b,h,Slat);
                else Vitrina(x,y,b,h,0x29272C,"escaparate");
                return true;
            }
            if(codigo=="PP3033"&&tipo!="madera"){
                bool puerta=tipo=="nogal";
                float a=h-.22f;
                const int caliza=0xD6C7AD;
                for(int s=-1;s<=1;s+=2){
                    float u=x+s*(b*.5f+.107f);
                    Box(caliza,u,y,.19f,.21f,a+.06f,.18f,Marble);
                    Box(Stone,u,y,.224f,.253f,.36f,.225f,Marble);
                    Box(caliza,u,y+a-.13f,.241f,.27f,.16f,.19f,Marble);
                }
                Arco(x,y+a,b*.5f,.19f,caliza,puerta?Walnut:Dark,.175f);
                Box(caliza,x,y+a+.125f,.23f,.22f,.211f,.16f,Marble);
                if(puerta){
                    Face(0x482818,x,y,.095f,b,a,Wood);
                    for(int s=-1;s<=1;s+=2){
                        float u=x+s*b*.25f;
                        for(int j=0;j<3;j++){
                            float v=y+a*(j==0?0:j==1?.18f:.79f);
                            float alto=a*(j==0?.18f:j==1?.61f:.21f);
                            Box(0x7C4928,u,v+.02f,.124f,b*.49f,alto-.04f,.035f,Wood);
                            Box(0x522E20,u,v+.083f,.147f,b*.49f-.155f,alto-.166f,.036f,Wood);
                            Box(0x966040,u,v+.11f,.165f,b*.49f-.21f,alto-.22f,.03f,Wood);
                        }
                        Box(Brass,u,y+1.12f,.214f,.056f,.23f,.055f,Metal);
                    }
                }else{
                    Face(Dark,x,y,.089f,b,a,Pane);
                    for(int j=-5;j<=5;j++){
                        float u=x+j*b/11;
                        Box(Iron,u,y,.155f,.03f,a,.044f,Metal);
                        Stroke(Iron,u,y+a-.33f,x+j*b*.083f,y+a+.16f*(1-j*j/25f),.18f,.024f,Metal);
                    }
                    for(int j=0;j<3;j++){
                        float v=y+a*(.14f+j*.347f);
                        for(int k=0;k<2;k++)Box(Iron,x,v+k*.104f,.19f,b,.031f,.05f,Metal);
                    }
                }
                return true;
            }
            if(!codigo.StartsWith("PPMS"))return false;
            bool carbon=codigo=="PPMSN"||codigo=="PPMSC"||codigo=="PPMSO";
            int perfil=carbon?0x393638:codigo=="PPMS8"?0x943E30:0x66544A;
            for(int s=-1;s<=1;s+=2)
                Box(perfil,x+s*(b*.5f+.046f),y,.205f,.092f,h,.17f,Metal);
            Box(perfil,x,y+h,.206f,b+.18f,.115f,.17f,Metal);
            if(tipo=="metal"||tipo=="porton"){
                bool nave=codigo=="PPMS8";
                Face(nave?0xA04937:carbon?0x747B80:0x615B56,x,y,.108f,b,h,nave?Metal:Slat);
                if(nave)for(int j=1;j<8;j++)Face(0x71372B,x+b*(j/8f-.5f),y,.124f,.02f,h,Metal);
                if(codigo=="PPMS1"){
                    for(int j=1;j<16;j++)Face(Iron,x+b*(j/16f-.5f),y,.152f,.032f,h,Metal);
                    for(int j=1;j<13;j++)Face(Iron,x,y+h*j/13,.156f,b,.035f,Metal);
                }
                Box(Iron,x,y,.143f,b,.074f,.067f,Metal);
            }else if(tipo=="madera")Tablero(x,y,b,h,Walnut,2);
            else{
                bool acceso=tipo=="cancela";
                Face(acceso?Dark:Glass,x,y,.092f,b,h,Pane);
                int n=acceso?10:Max(2,RoundToInt(b/1.26f));
                for(int j=1;j<n;j++)
                    Box(perfil,x+b*(j/(float)n-.5f),y,.141f,.043f,h,.059f,Metal);
                Box(perfil,x,y+h-.42f,.152f,b,.06f,.063f,Metal);
                Box(perfil,x,y,.153f,b,.157f,.069f,Metal);
                if(acceso){
                    Box(Brass,x+.095f,y+.94f,.207f,.032f,.30f,.072f,Metal);
                    Box(0xAAA9A0,x-b*.5f-.049f,y+1.23f,.23f,.099f,.21f,.042f,Metal);
                }
            }
            return true;
        }

        void FocoPalla(float x,float y)
        {
            Box(Iron,x,y,.13f,.12f,.29f,.14f,Metal);
            Pipe(Iron,P(x,y,.10f),P(x,y+.13f,.38f),.036f,5);
            Box(Dark,x,y,.45f,.40f,.31f,.18f,Metal);
            Box(0xFFEAC6,x,y+.04f,.46f,.31f,.22f,.02f,14);
        }

        // El balcón del retranqueo recoge el vuelo en curva junto al testero.
        void TerrazaSoler(float y,float b,bool curva)
        {
            float Vuelo(float t)=>curva?.39f+.69f*Sqrt(1-Pow(Max(0,1-t*3),2)): .88f;
            int pasos=curva?18:12;
            for(int i=0;i<pasos;i++){
                float t=i/(float)pasos,u=(i+1f)/pasos;
                float x=b*(.5f-t),q=b*(.5f-u),d=Vuelo(t),e=Vuelo(u);
                Quad(Stone,P(q,y-.18f,e),P(q,y,e),P(x,y,d),P(x,y-.18f,d),Marble);
                Quad(Chalk,P(q,y,e),P(q,y,0),P(x,y,0),P(x,y,d),Marble);
                Quad(Shade,P(q,y-.18f,0),P(q,y-.18f,e),P(x,y-.18f,d),P(x,y-.18f,0),Marble);
                Box(0x725D49,x,y,d,.028f,.91f,.039f,Metal);
                Pipe(0x765741,P(x,y+.91f,d),P(q,y+.91f,e),.031f,5);
            }
            for(int s=-1;s<=1;s+=2){
                float x=s*b*.5f,d=Vuelo(s==1?0:1);
                Box(Stone,x,y-.18f,d,.033f,.18f,d,Marble);
                Box(0x725D49,x,y,d,.033f,.91f,.039f,Metal);
                Box(0x725D49,x,y+.89f,d,.043f,.043f,d,Metal);
            }
        }

        void EnsancheSoler(string codigo,float[] e,float y0,float alto,int color)
        {
            if(codigo=="PPMS8"){
                // Nave frente al retranqueo, franja horizontal de luz y
                // revestimiento de chapa sobre el zócalo de color óxido.
                Box(color,0,y0-.18f,.155f,ancho,alto+.18f,.16f,Metal);
                int n=CeilToInt(ancho/.174f);
                for(int i=0;i<n;i++)
                    Box(0xBDAD91,Eje((i+.5f)/n),y0-.18f,.193f,.043f,alto+.18f,.052f,Metal);
                Box(Iron,0,y0+2.03f,.219f,ancho,.83f,.08f,Metal);
                for(int i=0;i<11;i++)
                    Face(Glass,Eje((i+.5f)/11),y0+2.09f,.228f,ancho/11-.102f,.71f,Pane);
                return;
            }
            bool banco=codigo=="PPMS4"||codigo=="PPMS5"||codigo=="PPMS6";
            if(banco)Box(0x2A6A93,0,2.95f,.29f,ancho,.46f,.30f,Metal);
            float h=alto/5;
            for(int i=0;i<5;i++){
                float y=y0+i*h;
                if(codigo=="PPMS2"){
                    VentanaBloque(Eje(.63f),y+.86f,.087f,1.22f,1.46f,Chalk,.75f);
                    continue;
                }
                if(codigo=="PPMS3"||codigo=="PPMS1"){
                    VentanaBloque(0,y+.075f,.091f,ancho*.66f,h-.75f,Walnut,i==0?.51f:.19f);
                    TerrazaSoler(y,ancho-.11f,codigo=="PPMS3");
                    continue;
                }
                foreach(float t in e){
                    float x=Eje(t),b=ancho/e.Length;
                    bool galeria=codigo=="PPMS4"||codigo=="PPMS6"||(codigo=="PPMS7"&&t>.7f);
                    if(galeria){
                        Box(color,x,y-.15f,.84f,b-.04f,h,.85f,Revestimiento);
                        VentanaBloque(x,y+.62f,.84f,b-.27f,h-.88f,Chalk,.04f);
                        for(int k=-1;k<=1;k+=2)
                            Box(Chalk,x+k*b*.23f,y+.62f,.938f,.05f,h-.88f,.076f,Metal);
                    }else{
                        VentanaBloque(x,y+.08f,.098f,b*.67f,h-.69f,Chalk,i%2==0?.41f:.13f);
                        Balcon(x,y,b-.17f,false);
                    }
                }
            }
        }

        bool PisosPalla(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            if(!c.StartsWith("PP"))return false;
            const float inicio=3.48f;
            float disponible=top-.298f-inicio;
            var e=casa.axes;
            int color=Pigmento(casa.paint);
            switch(c){
            case "PPEM34":case "PPEM35":{
                // El bajo antracita dobla la esquina y sube hasta la
                // entreplanta. Los pisos de ladrillo vuelan sobre ella.
                float paso=disponible/5;
                Face(0x353238,0,inicio-.21f,.071f,ancho,paso+.21f,Metal);
                foreach(float t in e)
                    VentanaBloque(Eje(t),inicio+1.23f,.09f,1.42f,.76f,Iron,0);
                Box(color,0,inicio+paso,.47f,ancho,4*paso,.48f,Caravista);
                for(int j=1;j<5;j++){
                    float y=inicio+j*paso;
                    Box(Chalk,0,y-.18f,.54f,ancho,.18f,.55f,Marble);
                    foreach(float t in e)
                        VentanaBloque(Eje(t),y+.77f,.47f,1.64f,1.53f,Chalk,j%2==0?.79f:.27f);
                }
                return true;
            }
            case "PPEM28":{
                float paso=disponible/4;
                for(int j=0;j<4;j++){
                    float y=inicio+j*paso;
                    if(j<2)TerrazaBloque(0,y,ancho-.14f,.82f,0xC8B99D,.47f);
                    foreach(float t in e){
                        VentanaBloque(Eje(t),y+.09f,.09f,1.91f,2.24f,Chalk,.33f);
                        if(j>=2)Hierro(Eje(t),y+.08f,1.92f,.86f,.21f,false);
                    }
                }
                return true;
            }
            case "PPMS1":case "PPMS2":case "PPMS3":case "PPMS4":
            case "PPMS5":case "PPMS6":case "PPMS7":case "PPMS8":
                EnsancheSoler(c,e,inicio,disponible,color);
                return true;
            case "PP3036":{
                // El paño rojo tiene vuelo solo en el primer piso.
                float h=disponible*.5f;
                for(int i=0;i<e.Length;i++){
                    float x=Eje(e[i]);
                    Balcon(x,inicio,2.28f,false);
                    for(int j=0;j<2;j++){
                        float y=inicio+h*j+.09f;
                        Marco(x,y,1.42f,2.14f,Chalk,false);
                        Bastidor(x,y,1.42f,2.14f,Iron,false);
                        if(j==0)continue;
                        Hierro(x,y,1.43f,.78f,.164f,false);
                        if(i==1||i==2)Planter(x,y+.79f,.25f);
                    }
                }
                return true;
            }
            case "PP3565":{
                float h=disponible*.5f;
                for(int j=0;j<2;j++){
                    float y=inicio+h*j;
                    VentanaBloque(Eje(e[1]),y+.79f,.088f,1.43f,1.50f,Chalk,.88f);
                    VentanaBloque(Eje(e[0]),y+.07f,.088f,1.58f,2.23f,Iron,.33f);
                    Balcon(Eje(e[0]),y,2.91f,false,true);
                }
                return true;
            }
            case "PPMSO":
            case "PPMSC":
            case "PPMSN":{
                // Manuel Soler, lado norte. Basamento oscuro y entresuelo
                // continuo claro que dobla por el chaflán bajo el vuelo.
                float h=disponible/8;
                Box(Chalk,0,inicio-.21f,.16f,ancho,h+.21f,.17f,Revestimiento);
                foreach(float t in e)VentanaBloque(Eje(t),inicio+.93f,.16f,ancho*.61f/e.Length,h-1.42f,Chalk,.89f);
                for(int j=1;j<8;j++){
                    float y=inicio+h*j;
                    Box(0xBEB6A7,0,y-.20f,1.01f,ancho,.2f,1.02f,Marble);
                    Box(0xB6AD98,0,y,.93f,ancho,h-.20f,.94f,Revestimiento);
                    foreach(float t in e)
                        VentanaBloque(Eje(t),y+.73f,.93f,ancho*.71f/e.Length,h-1.14f,Iron,(j%3)*.33f);
                }
                for(int j=1;j<=4;j++)
                    Face(0xBFBABD,0,j*.63f,.061f,ancho,.018f,Metal);
                if(c=="PPMSN"){
                    float x=Eje(.14f);
                    Pipe(Iron,P(x,3.54f,.17f),P(x,4.11f,.86f),.034f,6);
                    Box(Iron,x,4.08f,.99f,.25f,.08f,.27f,Metal);
                    Box(0xFFE7AA,x,4.16f,1,.26f,.39f,.29f,14);
                    for(int k=-1;k<=1;k+=2)Box(Iron,x+.14f*k,4.16f,1.01f,.025f,.4f,.03f,Metal);
                    Box(Iron,x,4.55f,1.07f,.42f,.09f,.43f,Metal);
                    Box(Iron,x,4.64f,.97f,.21f,.12f,.24f,Metal);
                }
                return true;
            }
            case "PPMSE":{
                float h=disponible/5;
                for(int j=0;j<5;j++){
                    float y=inicio+j*h;
                    if(j==0){
                        Box(0x736D61,0,y-.16f,.21f,ancho,h+.16f,.22f,Metal);
                        foreach(float t in e){
                            VentanaBloque(Eje(t),y+.29f,.21f,ancho/e.Length-.35f,h-.57f,Iron,0);
                            Box(Iron,Eje(t),y+h*.61f,.31f,ancho/e.Length-.32f,.048f,.09f,Metal);
                        }
                        continue;
                    }
                    Box(Stone,0,y-.17f,.91f,ancho,.17f,.92f,Marble);
                    foreach(float t in e){
                        VentanaBloque(Eje(t),y+.08f,.10f,3.61f,h-.44f,Iron,.12f);
                        Hierro(Eje(t),y,ancho/e.Length-.08f,.87f,.82f,false);
                    }
                }
                return true;
            }
            case "PPMSS":
            case "PP3569":
            case "PP3569C":{
                // El volumen de ladrillo gira sobre la esquina de Manuel Soler.
                // El entresuelo claro comparte dintel con el paño achaflanado.
                float h=disponible/5;
                Box(0xE2DFD1,0,inicio-.21f,.54f,ancho,h+.21f,.55f,Revestimiento);
                VentanaBloque(0,inicio+.58f,.54f,ancho*.9f,h-.97f,Chalk,.04f);
                int n=CeilToInt(ancho/.27f);
                for(int j=1;j<n;j++)
                    Box(Chalk,Eje(.05f+.90f*j/n),inicio+.58f,.67f,.049f,h-.97f,.11f,Metal);
                Box(color,0,inicio+h,.84f,ancho,h*4,.85f,Caravista);
                for(int j=1;j<=4;j++){
                    float y=inicio+j*h;
                    float b=ancho*(c=="PP3569C"?.77f:.91f);
                    VentanaBloque(0,y+.89f,.84f,b,h-1.42f,Chalk,j==2?.59f:.12f);
                    int hojas=Max(2,RoundToInt(b/1.16f));
                    for(int i=1;i<hojas;i++)
                        Box(Chalk,b*(.5f-i/(float)hojas),y+.89f,.933f,.058f,h-1.42f,.065f,Metal);
                }
                Box(Stone,0,top-.33f,.98f,ancho,.14f,.99f,Marble);
                return true;
            }
            case "PP3568":{
                float h=disponible/6;
                Box(0xC59B78,0,inicio-.17f,.96f,ancho,disponible+.17f,.97f,Caravista);
                for(int j=0;j<6;j++){
                    float y=inicio+j*h;
                    foreach(float t in e)
                        VentanaBloque(Eje(t),y+.62f,.96f,ancho*.435f,h-1.01f,Chalk,j==0?.09f:.89f);
                    Box(0xDBC4AB,0,y-.12f,1.015f,ancho,.11f,.12f,Marble);
                }
                return true;
            }
            case "PP3566":{
                Arco(0,2.77f,2.475f,.41f,0x96432C,Dark,.193f);
                float h=(disponible-1.69f)/2;
                for(int j=0;j<2;j++){
                    float y=inicio+h*j;
                    Box(Chalk,0,y-.175f,.72f,ancho*.91f,.18f,.73f,Marble);
                    Hierro(0,y,ancho*.9f,.93f,.66f,false);
                    foreach(float t in e)
                        VentanaBloque(Eje(t),y+.08f,.095f,1.27f,h-.62f,Walnut,j==1?.86f:.24f);
                }
                Box(0xD5BFA2,0,top-.68f,.39f,ancho,.16f,.41f,Marble);
                return true;
            }
            case "PP3033":{
                // La huella agrupa la casa de ladrillo del 14 y un paño salmón.
                Face(0xC77460,Eje(.846f),3.22f,.063f,ancho*.308f,top-3.49f,Revestimiento);
                Box(Stone,Eje(.692f),3.21f,.14f,.14f,top-3.52f,.14f,Marble);
                float h=(disponible-1.77f)/2;
                for(int i=0;i<e.Length;i++){
                    float x=Eje(e[i]);
                    for(int j=0;j<2;j++){
                        float y=inicio+j*h;
                        float b=i==3?1.42f:1.24f;
                        Marco(x,y+.07f,b,2.17f,0xD5BC9D,false);
                        Bastidor(x,y+.07f,b,2.17f,Walnut,false);
                        if(i<3)Arco(x,y+2.24f,b/2,.17f,0xD5BC9D,Walnut,.149f);
                        Balcon(x,y,b+.54f,false);
                        if(i<3)for(int l=-1;l<=1;l+=2){
                            float u=x+l*.67f;
                            Box(Stone,u,y-.43f,.31f,.157f,.30f,.32f,Marble);
                            Box(Stone,u,y-.30f,.47f,.185f,.13f,.48f,Marble);
                        }
                    }
                    Bastidor(x,top-1.48f,.79f,.69f,Walnut,false);
                }
                return true;
            }
            case "PP3031":{
                float h=(disponible-1.81f)/2;
                MiradorMajor(0,inicio,ancho*.94f,h,false);
                Box(Chalk,0,inicio+h-.16f,.69f,ancho*.97f,.16f,.70f,Marble);
                Hierro(0,inicio+h,ancho*.92f,.9f,.6f,false);
                VentanaBloque(0,inicio+h+.06f,.085f,ancho*.77f,h-.54f,Walnut,.44f);
                Bastidor(0,top-1.52f,1.53f,.74f,Walnut,false);
                return true;
            }
            case "PP3030":
                Box(0x332D30,0,3.01f,.69f,ancho,.33f,.71f,Metal);
                break;
            case "PP3043":
                FocoPalla(Eje(.92f),4.61f);
                Cartela("PLAÇA DE LA PALLA",Eje(.104f),2.98f,.198f,.224f,1.54f,0xE7DED2,0x394467);
                break;
            }
            return false;
        }
    }
}
