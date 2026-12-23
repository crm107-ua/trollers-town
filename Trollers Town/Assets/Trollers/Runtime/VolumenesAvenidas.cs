using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Un mÃ³dulo ocupa la franja entre dos ejes. El plano de fondo sigue
        // en la alineaciÃ³n original incluso cuando se adelanta la habitaciÃ³n.
        void VentanaBloque(float x,float y,float d,float b,float h,int perfil,float bajada)
        {
            Box(perfil,x,y,d+.046f,b,h,.061f,Metal);
            Face(Glass,x,y+.05f,d+.054f,b-.10f,h-.10f,Pane);
            Box(perfil,x,y,d+.079f,.048f,h,.04f,Metal);
            if(bajada>0)Face(0xDDD9CF,x,y+h*(1-bajada),d+.086f,b-.078f,h*bajada,Slat);
            Box(Chalk,x,y-.048f,d+.118f,b+.09f,.058f,.13f,Marble);
        }

        void TerrazaBloque(float x,float y,float b,float d,int color,float peto)
        {
            Box(color,x,y-.20f,d,b,.20f,d+.01f,Marble);
            if(peto>0)Box(color,x,y,d-.015f,b,peto,.135f,Revestimiento);
            for(int i=0;i<3;i++)
                Box(0xC5C3BA,x,y+peto+(.96f-peto)*(i+1)/3,d-.04f,b,.038f,.045f,Metal);
            int n=CeilToInt(b/1.26f);
            for(int i=0;i<=n;i++)
                Box(Iron,x+b*(.5f-i/(float)n),y+peto,d-.052f,.034f,.97f-peto,.04f,Metal);
            for(int l=-1;l<=1;l+=2)
                Box(Iron,x+l*(b*.5f-.015f),y+.96f,d-.04f,.035f,.04f,d-.10f,Metal);
        }

        // Las diferencias de profundidad se estiman a partir de las vistas
        // de calle. Se conserva la cota superior del volumen de Catastro.
        bool PisosAvenidas(RegistroIbi.Frente casa,float top)
        {
            const float inicio=3.48f;
            float alto=top-.298f-inicio;
            string c=casa.code;
            int color=Pigmento(casa.paint);
            var e=casa.axes;
            void Alero(float d,int tono)=>Box(tono,0,top-.36f,d,ancho,.14f,d+.01f,Marble);
            switch(c){
            case "JV2":
                Balcon(0,inicio,ancho*.92f,false);
                foreach(float t in e)Bastidor(Eje(t),inicio+.06f,1.22f,Min(2.31f,alto-.35f),Walnut,false);
                Alero(.63f,Stone);
                return true;
            case "JV9":
                for(int i=0;i<2;i++){
                    float y=inicio+i*alto/2;
                    TerrazaBloque(Eje(.407f),y,ancho*.792f,.93f,0xCCB393,.45f);
                    for(int j=0;j<3;j++)
                        VentanaBloque(Eje(.125f+.27f*j),y+.05f,.09f,1.51f,Min(2.23f,alto/2-.34f),Chalk,i==1?.76f:.22f);
                }
                Alero(.96f,Stone);
                return true;
            case "JV11":
                Face(Chalk,0,3.21f,.077f,ancho,top-3.5f,Revestimiento);
                Box(Chalk,0,inicio-.21f,1.03f,ancho,.72f,1.04f,Revestimiento);
                for(int j=0;j<3;j++)VentanaBloque(Eje(e[j]),inicio+.11f,.12f,j==1?ancho*.36f:1.13f,alto*.7f,Iron,0);
                for(int k=0;k<22;k++)
                    Box(0x373636,0,inicio+.53f+k*(alto-.57f)/22,1.01f,ancho*.39f,(alto-.57f)/34,.114f,Metal);
                Box(0xA7BEC3,0,inicio+.51f,.98f,ancho,.48f,.035f,Pane);
                Alero(1.13f,Chalk);
                return true;
            case "JV10":
                for(int i=0;i<2;i++){
                    float y=inicio+i*alto/3;
                    Box(Chalk,0,y-.18f,.89f,ancho,.18f,.9f,Marble);
                    Hierro(0,y,ancho-.08f,.95f,.84f,false);
                    foreach(float t in e)VentanaBloque(Eje(t),y+.09f,.07f,1.53f,Min(2.32f,alto/3-.36f),Chalk,.5f);
                }
                // El Ãºltimo nivel se lee como terraza, con la pared al fondo.
                Box(Chalk,0,inicio+2*alto/3-.16f,.89f,ancho,.16f,.9f,Marble);
                Hierro(0,inicio+2*alto/3,ancho-.08f,1.03f,.84f,false);
                Face(0xBEBEB8,0,inicio+2*alto/3,.07f,ancho,alto/3,Revestimiento);
                return true;
            case "JV17":case "JV19":case "JV21":case "JV23":
                for(int i=0;i<3;i++){
                    float h=alto/3,y=inicio+i*h;
                    bool corrido=c=="JV23";
                    if(corrido)TerrazaBloque(0,y,ancho,1.08f,Chalk,.45f);
                    for(int j=0;j<4;j++){
                        float x=Eje((j+.5f)/4),b=ancho/4;
                        if(!corrido&&(j==1||j==2)){
                            Box(color,x,y-.20f,.935f,b,h,.95f,Revestimiento);
                            VentanaBloque(x,y+.76f,.935f,b*.62f,h-1.31f,Chalk,(j+i)%2==0?.97f:.37f);
                        }else{
                            if(!corrido)TerrazaBloque(x,y,b,1.05f,Chalk,.35f);
                            VentanaBloque(x,y+.07f,.09f,b*.65f,h-.58f,Chalk,.16f);
                            if(corrido?j<2+i%2:(j==0&&i!=1)||(j==3&&i==1))
                                LonaJV(x,y+h-.38f,b-.08f);
                        }
                    }
                    Box(0xBE7655,0,y-.21f,1.10f,ancho,.115f,1.11f,Marble);
                }
                Alero(1.18f,Chalk);
                return true;
            case "JC29":{
                float h=alto*.68f;
                float b=ancho*.77f;
                Box(Stone,0,inicio-.26f,1.32f,ancho,.13f,1.33f,Marble);
                float extremo=ancho*.5f;
                Quad(0x945039,P(-extremo,inicio-.13f,1.32f),P(-extremo,inicio+.18f,.04f),
                    P(extremo,inicio+.18f,.04f),P(extremo,inicio-.13f,1.32f),Tile);
                Box(0x674A3D,Eje(.396f),inicio+.04f,.31f,b,h,.32f,Wood);
                for(int j=0;j<10;j++)
                    VentanaBloque(Eje(.396f)+b*(j-4.5f)/10,inicio+.12f,.31f,b/10-.09f,h-.17f,Walnut,0);
                Box(Stone,Eje(.396f),inicio+h,.58f,b+.18f,.15f,.59f,Marble);
                return true;
            }
            case "JC22":case "JC22A":case "JC22B":case "JC22D":
            case "JC28":case "JC28A":case "JC28B":case "JC28D":case "JC28E":
            case "JC23":case "JC23A":case "JC23B":case "JC23C":
            case "JC25":case "JC25A":case "JC25S":
            case "JC45":case "JC47":case "JC49":
            case "JC61":case "JC61A":case "JC61B":case "JC61D":case "JC61E":case "JC61S":
            case "JC68":case "JC69":case "JC71":
            case "JC100":case "JC102":case "JC104":case "JC104A":case "JC104B":case "JC104C":
                break;
            default:return false;
            }

            bool bandas=c.StartsWith("JC23")||c.StartsWith("JC25");
            bool rojo=c.StartsWith("JC22")||c.StartsWith("JC28");
            bool esquina=c.StartsWith("JC61");
            bool bajo=c=="JC45"||c=="JC47"||c=="JC49";
            bool continuo=c=="JC69"||c=="JC71"||c=="JC100";
            bool claro=c.StartsWith("JC104");
            int filas=1;
            foreach(char separador in casa.rows)if(separador==' ')filas++;
            float paso=alto/filas;
            float vuelo=bandas?.64f:rojo?.78f:claro?.48f:.72f;
            int material=bandas?0xE2DFD6:claro?0xE2D6C7:color;
            int linea=bandas?0x383942:rojo?color:Chalk;
            byte acabado=rojo||esquina||continuo||c=="JC102"?Caravista:Revestimiento;
            for(int i=0;i<filas;i++){
                float y=inicio+paso*i;
                if(continuo){
                    TerrazaBloque(0,y,ancho,1.04f,c=="JC100"?Chalk:0xD6B38B,c=="JC100"?.78f:.44f);
                    for(int j=0;j<e.Length;j++){
                        bool cerrado=c=="JC71"&&i==2||c=="JC100"&&(j==0||j==3);
                        float anchoV=cerrado?ancho/e.Length*.88f:1.62f;
                        VentanaBloque(Eje(e[j]),y+(cerrado?.83f:.08f),cerrado?.91f:.11f,
                            anchoV,paso-(cerrado?1.19f:.56f),cerrado?Chalk:Walnut,.27f);
                    }
                    for(int lado=-1;lado<=1;lado+=2)
                        Box(color,lado*(ancho*.5f-.11f),y,1.02f,.22f,paso-.2f,1.03f,Caravista);
                    continue;
                }
                for(int j=0;j<e.Length;j++){
                    float a=j==0?0:(e[j-1]+e[j])*.5f;
                    float b=j==e.Length-1?1:(e[j]+e[j+1])*.5f;
                    float x=Eje((a+b)*.5f),w=(b-a)*ancho;
                    bool exterior=j==0||j==e.Length-1;
                    bool terraza=rojo&&exterior&&e.Length>=3||bajo&&j==(c=="JC49"?3:1)||
                        c=="JC68"&&(j==1||j==2)||claro&&c=="JC104B"&&exterior||
                        (c=="JC25"||c=="JC23")&&j==0;
                    bool galeria=rojo&&!terraza&&e.Length<=3||esquina&&(c=="JC61B"||c=="JC61D");
                    if(terraza){
                        VentanaBloque(x,y+.06f,.096f,w*.72f,paso-.53f,Iron,.32f);
                        TerrazaBloque(x,y,w,vuelo+.05f,linea,rojo||bandas?.67f:.16f);
                        continue;
                    }
                    float d=galeria?vuelo+.11f:vuelo;
                    bool balcon=esquina&&!galeria;
                    Box(galeria?Chalk:material,x,y-.2f,d,w,paso,d+.01f,galeria?Marble:acabado);
                    float antepecho=balcon?.09f:bandas?1.03f:galeria?.49f:.82f;
                    float anchoHueco=Min(w-.18f,galeria?w*.91f:Min(w*.76f,1.83f));
                    float persiana=(j+2*i)%5==0?.97f:galeria?.61f:.16f;
                    VentanaBloque(x,y+antepecho,d,anchoHueco,paso-antepecho-.49f,galeria?Chalk:Iron,persiana);
                    if(balcon){
                        float l=Min(w-.08f,1.68f);
                        Box(Chalk,x,y-.13f,d+.42f,l,.155f,.45f,Marble);
                        Hierro(x,y,l-.08f,.89f,d+.36f,false);
                    }
                }
                if(bandas)Box(linea,0,y-.21f,vuelo+.065f,ancho,1.15f,.16f,Caravista);
                if(c=="JC102")Box(Stone,0,y-.24f,vuelo+.048f,ancho,.13f,.10f,Marble);
            }
            Alero(continuo?1.12f:vuelo+.25f,rojo?color:Chalk);
            return true;
        }
    }
}
