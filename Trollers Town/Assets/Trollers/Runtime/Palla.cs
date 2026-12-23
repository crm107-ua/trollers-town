using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // PP usa la arista de la cartografía local como identificador, no el
        // número postal. Los ejes se leen de izquierda a derecha desde la plaza.
        void FocoPalla(float x,float y)
        {
            Box(Iron,x,y,.13f,.12f,.29f,.14f,Metal);
            Pipe(Iron,P(x,y,.10f),P(x,y+.13f,.38f),.036f,5);
            Box(Dark,x,y,.45f,.40f,.31f,.18f,Metal);
            Box(0xFFEAC6,x,y+.04f,.46f,.31f,.22f,.02f,14);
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
                if(c=="PPMSN"){
                    float x=Eje(.86f);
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
