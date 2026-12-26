using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        const float PendienteCT=.254f,SemicalzadaCT=2.95f;
        static Vector2 PieBanco=>new(48.54f,170.18f);
        static Vector2 PieConstitucio(float z,int lado)=>
            new(83-PendienteCT*z+lado*(SemicalzadaCT+.19f),z);

        // Coordenadas sobre la recta de la avenida. Una sección común da
        // continuidad al bordillo y llega hasta el retranqueo de cada finca.
        void CalzadaConstitucio()
        {
            const float pendiente=PendienteCT, mitad=SemicalzadaCT;
            Vector2 Punto(float s,float t){
                float z=(s+t*pendiente)/(1+pendiente*pendiente);
                return new Vector2(83+t-pendiente*z,z);
            }
            void Banda(float a,float b,float l,float r,float u,float v,float h,int tono,byte mat=0)=>
                rasante.Pavimentar(this,Punto(a,l),Punto(a,r),Punto(b,v),Punto(b,u),h,tono,mat);
            // La boca de Doctor Marañón comparte plano con Waksman y Sant Roc.
            BaseHortes(PlazaSolids.Pie(41.16f,171.8f),-86);
            for(int j=-3;j<=3;j++)PisoHortes(Ivory,0,j*.82f,3.11f,.42f,.052f);
            BaseHortes(PlazaSolids.Pie(49.34f,174.13f),33.5f);
            for(int j=-3;j<=3;j++)PisoHortes(Ivory,0,j*.82f,3.02f,.42f,.052f);
            BaseHortes(PlazaSolids.Pie(PieBanco.x,PieBanco.y),-14);
            Box(Stone,0,-.07f,.26f,.52f,.29f,.52f,Marble);

            Banda(113,138.9f,2.85f,mitad,2.85f,mitad,.034f,0xD4AF59);
        }

        void PasoConstitucio()
        {
            // Paso frente al encuentro con los bajos de cierre verde.
            BaseHortes(PlazaSolids.Pie(50.7f,129.8f),-104.2f);
            for(int i=-3;i<=3;i++)PisoHortes(Ivory,0,i*.83f,3.05f,.4f,.062f);
        }

        bool BajoConstitucio(RegistroIbi.Frente casa,int j,float x,float y,float b,float a)
        {
            string c=casa.code;
            string tipo=casa.entry[j].style;
            if(c=="PPCT42"&&j>=2){
                Marco(x,y,b,a,0x423C3B,false);
                Face(0xD6CEC1,x,y,.12f,b,a,Slat);
                return true;
            }
            if(c=="PPCT48"&&j==1){
                Marco(x,y,b,a,0xA08A78,false);
                Face(Dark,x,y,.121f,b,a);
                for(int i=0;i<20;i++)Box(Stone,x,y+a*i/20,.164f,b,.037f,.041f,Metal);
                for(int i=-5;i<=5;i++)Box(Stone,x+i*b/11,y,.163f,.029f,a,.04f,Metal);
                return true;
            }
            if(c=="PPCT50"&&j==0){
                Marco(x,y,b,a,0x514A46,false);
                Tablero(x,y,b,a,0x312B29,2);
                Hierro(x,y+.41f,b-.13f,a-.53f,.215f,true);
                return true;
            }
            if(tipo=="metal"&&(c is "PPCT53" or "PPCT55" or "PPCT59" or "PPCT35")){
                Marco(x,y,b,a,Stone,false);
                Face(c=="PPCT35"?0x50403B:0x588073,x,y,.121f,b,a,Slat);
                return true;
            }
            if(tipo!="vidrio")return false;
            if(c=="PPCT61"){
                Marco(x,y,b,a,0x44474C,false);
                CristalRio(x,y,b,a,3,1,.175f);
                for(int s=-1;s<=1;s+=2)Box(Stone,x+s*.16f,y+.82f,.24f,.042f,.49f,.081f,Metal);
                return true;
            }
            bool banco=c=="PPCT58";
            bool ventana=c=="PPCT58"&&j>=3;
            if(c=="PPCT42"&&j<2){
                Face(Ivory,x,y-.39f,.067f,ancho/4,3.54f,Marble);
                CristalRio(x,y,b,a,2,1,.18f);
                if(j==0)for(int l=1;l<4;l++){
                    Box(Ivory,x,y+l*.4f,.235f,b-.08f,.041f,.12f,Metal);
                    for(int m=0;m<8;m++)
                        Face((l+m)%3==0?0x74B5A2:0xE2DAAD,x+(m-3.5f)*.34f,y+l*.4f+.05f,.219f,.25f,.2f);
                }
                return true;
            }
            if(ventana){y+=.69f;a-=.76f;}
            int marco=banco?0xBFB4A8:c=="PPCT31"?0xC19645:c=="PPCT43"?0x894E36:Dark;
            Marco(x,y,b,a,marco,false);
            CristalRio(x,y,b,a-.06f,banco?1:b<2?2:3,ventana?1:2,.163f);
            if(ventana)Face(0x46668A,x,y+.09f,.208f,b-.14f,a-.22f,Pane);
            return true;
        }

        void LocalesConstitucio(string c)
        {
            void Letras(string texto,float t,float b,int fondo,int tinta){
                float x=Eje(t);
                Cartela(texto,x,Piso(x)+3,.34f,.51f,b,fondo,tinta);
            }
            switch(c){
                case "PPCT5":Letras("C. MANUEL SOLER",.08f,1.36f,0x273753,Ivory);break;
                case "PPCT17":Letras("VIDAL",.26f,2.77f,Ivory,0xB23236);break;
                case "PPCT31":Letras("OLCINA",.73f,4.35f,0x243674,Ivory);break;
                case "PPCT21":
                    Letras("DRUNI",.73f,6.05f,0x216867,Ivory);
                    Letras("PLUMIER",4.5f/11,3.24f,Ivory,0x714398);
                    Letras("5",3.5f/11,.31f,Stone,Dark);
                    break;
                case "PPCT24":Letras("di blu",.74f,5.51f,0x634D46,Ivory);break;
                case "PPCT35":Letras("Keca",.125f,3.21f,Dark,Ivory);break;
                case "PPCT36":Letras("VietNam Nails",.203f,4.52f,0xBC4670,Ivory);break;
                case "PPCT43":Letras("sanjuan",.5f,7.86f,0xE2CF99,0xB34534);break;
                case "PPCT48":Letras("ONIX",.5f,2.52f,0x272326,Stone);break;
                case "PPCT50":Letras("MASTER   RADIO AMORÓS",.5f,7.42f,0x203C78,Ivory);break;
                case "PPCT42":
                    Letras("CALZADOS BIENVE",.763f,6.97f,0x242968,Ivory);
                    Letras("farmacia central",.256f,7.36f,Ivory,0x06874A);
                    float x=Eje(.09f),y=Piso(x)+4.38f;
                    Box(Dark,x,y,.97f,.11f,.12f,.96f,Metal);
                    for(int i=0;i<2;i++){
                        float h=i==0?1.12f:.43f,w=i==0?.43f:1.12f;
                        Box(0x155342,x,y-h/2,1.14f+w/2,.19f,h,w,Metal);
                        Box(0x53F254,x,y-h/2+.03f,1.11f+w/2,.21f,h-.06f,w-.06f,14);
                    }
                    break;
                case "PPCT61":Letras("BBVA",.5f,4.31f,0x173481,Ivory);break;
                case "PPCT58":
                    Letras("BBVA",.862f,8.41f,0x173481,Ivory);
                    Letras("BBVA",.61f,6.94f,0x173481,Ivory);
                    break;
            }
        }

        // El extremo de la losa describe un cuarto de círculo en la esquina.
        void CurvaConstitucio(float x,float y,float b)
        {
            float radio=Min(.96f,b*.44f),centro=x+b/2-radio;
            Vector3 Arco(int i,float h){
                float t=PI*.5f*i/10;
                return P(centro+radio*Sin(t),h,.18f+radio*Cos(t));
            }
            float l=x-b/2;
            Box(Stone,(l+centro)/2,y-.19f,radio+.18f,centro-l,.21f,radio+.18f,Marble);
            BarandaBanus((l+centro)/2,y,centro-l,radio+.16f,Ivory);
            for(int i=0;i<10;i++){
                var a=Arco(i,y);var b1=Arco(i+1,y);var eje=P(centro,y,.18f);
                Quad(Stone,a-U*.19f,a,b1,b1-U*.19f,Marble);
                Quad(Stone,eje,b1,a,eje,Marble);
                Quad(Stone,eje-U*.19f,a-U*.19f,b1-U*.19f,eje-U*.19f,Marble);
                Pipe(Ivory,a,a+U*.93f,.018f,4);
                Pipe(Ivory,a+U*.93f,b1+U*.93f,.034f,5);
            }
        }

        void AlzadoConstitucio(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            LocalesConstitucio(c);
            if(casa.rows=="local")return;
            int pisos=casa.rows.Split(' ').Length,n=casa.axes.Length;
            bool torre=c is "PPCT30" or "PPCT31";
            bool corrido=c is "PPCT21" or "PPCT24" or "PPCT25";
            bool banco=c is "PPCT58" or "PPCT61";
            bool piedra=torre||c is "PPCT17" or "PPCT43" or "PPCT48" or "PPCT27";
            int tono=Pigmento(casa.paint);
            float inicio=3.33f+Max(0,Max(Piso(-ancho/2),Piso(ancho/2)));
            float alto=(top-inicio-.18f)/pisos;
            // Continuar el revestimiento hasta el forjado en el extremo bajo.
            if(banco||c=="PPB118")
                for(int j=0;j<casa.entry.Length;j++){
                    float x=Eje(casa.entry[j].x),h=Piso(x)+3.27f;
                    if(h<inicio)Face(0xD6CFBE,x,h,.058f,ancho/casa.entry.Length,inicio-h,Marble);
                }
            float b=ancho/n;
            for(int k=0;k<pisos;k++){
                float y=inicio+k*alto;
                bool bajo=k==0&&(torre||banco||c=="PPB118");
                int basePiso=bajo&&!torre?0xE2D1B6:tono;
                int metal=c is "PPCT24" or "PPCT25" or "PPCT35" or "PPCT9"?Iron:Ivory;
                Box(basePiso,0,y-.08f,.106f,ancho,alto,.11f,piedra||bajo?Revestimiento:Caravista);
                if(corrido){
                    Box(c=="PPCT21"?tono:Stone,0,y-.135f,1.14f,ancho,.2f,1.14f,Marble);
                    BarandaBanus(0,y+.045f,ancho-.08f,1.11f,metal);
                }
                for(int j=0;j<n;j++){
                    float x=Eje(casa.axes[j]);
                    bool balcon=!bajo&&(c switch{
                        "PPCT5" or "PPCT30" or "PPCT61"=>false,
                        "PPCT8"=>j==0||j==4,
                        "PPCT31"=>j!=2,
                        "PPCT58"=>j%3!=1,
                        "PPCT17"=>j==2,
                        "PPCT55" or "PPCT53"=>j==0,
                        "PPCT9" or "PPCT12"=>j==0,
                        "PPCT48"=>j==0,
                        "PPCT39" or "PPCT26"=>j==1,
                        _=>corrido||j>0&&j<n-1
                    });
                    float vuelo=balcon?.12f:bajo?.15f:torre?.95f:.81f;
                    if(!balcon)Box(basePiso,x,y-.08f,vuelo,b-.012f,alto,vuelo,piedra||bajo?Revestimiento:Caravista);
                    float anchoHueco=Min(b*.74f,balcon?2.45f:2.16f);
                    int v=(j*23+k*11+seed)%13;
                    HuecoBanus(x,y+(balcon?.09f:.74f),anchoHueco,Min(alto-.92f,1.46f)+(balcon?.58f:0),
                        vuelo,banco?Walnut:Ivory,v<2?.98f:v<6?.37f:.04f,anchoHueco>2?3:2);
                    if(!balcon)continue;
                    if(c=="PPCT48")CurvaConstitucio(x,y,b);
                    else if(!corrido){
                        int canto=c is "PPCT55" or "PPCT59"?Dark:c=="PPCT35"?tono:Stone;
                        Box(canto,x,y-.16f,1.14f,b,.21f,1.14f,Marble);
                        BarandaBanus(x,y+.04f,b-.06f,1.1f,metal);
                        if(c=="PPCT42"||c=="PPCT36"){
                            for(int l=1;l<4;l++)Face(metal,x,y+.21f*l,1.12f,b,.029f,Metal);
                        }
                    }
                    if(v==4||c=="PPCT36"&&k==2||c=="PPCT24"&&k==0)
                        BrazoBanus(x,y+alto-.83f,b-.18f,c=="PPCT24"?0x829FD8:c=="PPCT21"?Ivory:0x238A7E);
                    if(v==7&&b>2.86f)ClimaBanus(x+b*.31f,y+alto-.74f,.17f);
                }
            }
            Box(Stone,0,top-.24f,1.18f,ancho,.24f,1.18f,Marble);
        }
    }
}
