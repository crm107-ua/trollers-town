using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        const int PiedraBanus=0xEBDECA, SalmonWaksman=0xDC967F, GrisWaksman=0xCDC7BF;

        // Fondo relativo a la cara del muro. Los paños adelantados dejan
        // las terrazas en sombra sin excavar el edificio de IbiUrbano.
        void HuecoBanus(float x,float y,float b,float a,float d,int marco,float cierre,int hojas=2)
        {
            Box(marco,x,y,d+.046f,b,a,.072f,Metal);
            Face(0x485962,x,y+.066f,d+.061f,b-.14f,a-.13f,Pane);
            for(int j=1;j<hojas;j++)
                Face(marco,x+b*((float)j/hojas-.5f),y+.04f,d+.087f,.058f,a-.08f,Metal);
            if(cierre>.01f)
                Face(0xD6C7AB,x,y+a*(1-cierre),d+.107f,b-.065f,a*cierre,Slat);
            Box(marco,x,y+a-.074f,d+.14f,b+.044f,.113f,.147f,Metal);
            Box(PiedraBanus,x,y-.056f,d+.168f,b+.077f,.075f,.172f,Marble);
        }

        void BrazoBanus(float x,float y,float b,int tono)
        {
            float u=x-b/2,v=x+b/2;
            Quad(tono,P(u,y,1.26f),P(u,y+.61f,.22f),P(v,y+.61f,.22f),P(v,y,1.26f),Cloth);
            Quad(tono,P(v,y,1.26f),P(v,y+.61f,.22f),P(u,y+.61f,.22f),P(u,y,1.26f),Cloth);
            Box(tono,x,y-.16f,1.28f,b,.17f,.057f,Cloth);
            foreach(float a in new[]{u,v})
                Pipe(GrisWaksman,P(a,y-.38f,.19f),P(a,y,1.22f),.024f,5);
        }

        void ClimaBanus(float x,float y,float d)
        {
            Box(0xE2D6C7,x,y,d+.39f,.79f,.54f,.41f,Metal);
            Face(0x756D63,x-.08f,y+.048f,d+.402f,.49f,.435f,Slat);
            for(int i=-1;i<=1;i+=2)
                Box(Iron,x+i*.27f,y-.04f,d+.36f,.044f,.05f,.38f,Metal);
        }

        void BarandaBanus(float x,float y,float b,float d,int tono,bool vidrio=false)
        {
            Box(tono,x,y+.91f,d,b,.061f,.09f,Metal);
            Box(tono,x,y+.091f,d,b,.047f,.064f,Metal);
            if(vidrio)Face(0x566373,x,y+.12f,d-.043f,b,.79f,Pane);
            int n=CeilToInt(b/(vidrio?1.41f:.156f));
            for(int j=0;j<=n;j++)
                Face(tono,x+b*((float)j/n-.5f),y,d+.006f,vidrio?.046f:.029f,.933f,Metal);
            for(int s=-1;s<=1;s+=2){
                float a=x+s*b*.5f;
                Box(tono,a,y,d,.046f,.92f,.075f,Metal);
                Box(tono,a,y+.91f,d,.053f,.056f,d-.1f,Metal);
            }
        }

        // Los módulos se miden desde el extremo B igual que los portales.
        void GaleriasBanus(RegistroIbi.Frente casa,int planta,float y,float alto)
        {
            string c=casa.code;
            Box(PiedraBanus,0,y-.12f,1.09f,ancho,.22f,1.10f,Marble);
            for(int j=0;j<casa.axes.Length;j++){
                float iz=j==0?0:(casa.axes[j]+casa.axes[j-1])*.5f;
                float de=j==casa.axes.Length-1?1:(casa.axes[j]+casa.axes[j+1])*.5f;
                float x=Eje((iz+de)*.5f),b=ancho*(de-iz);
                bool terraza=c switch{
                    "PPB132"=>j!=1,
                    "PPB148"=>j==1||j==4,
                    "PPB167"=>j==1||j==3,
                    _=>j==0||j==3
                };
                if(terraza){
                    Face(0xAA9279,x,y+.1f,.082f,b,alto-.22f);
                    HuecoBanus(x,y+.13f,b*.76f,alto*.69f,.12f,0x806654,.09f,3);
                    Box(PiedraBanus,x,y+.09f,1.057f,b,.73f,.17f,Marble);
                    Box(0xBBAB92,x,y+.78f,1.09f,b,.07f,.23f);
                    Box(0x96826D,x,y+1.092f,1.047f,b,.059f,.068f,Metal);
                    for(int k=-1;k<=1;k++)Face(0x96826D,x+k*b*.47f,y+.83f,1.037f,.043f,.29f,Metal);
                    if((j+planta*3)%5==0)BrazoBanus(x,y+alto-.91f,b-.16f,0xF5E9CD);
                    if((planta+j)%7==0)ClimaBanus(x-b*.33f,y+alto-.83f,.22f);
                }else{
                    Box(PiedraBanus,x,y+.08f,1,b,alto-.16f,.98f,Marble);
                    float a=alto*.49f;
                    HuecoBanus(x,y+.89f,Min(b*.74f,2.38f),a,1.023f,0xAD9479,
                        (j+planta)%4==0?.93f:(j+planta)%3==0?.44f:.09f);
                    Face(0xB7A58D,x,y+.76f,1.012f,b,.027f);
                    Face(0xB7A58D,x,y+alto-.36f,1.012f,b,.027f);
                    Face(0xCDBFAE,x-b*.5f+.01f,y+.1f,1.015f,.024f,alto-.24f);
                }
            }
        }

        void CelosiaWaksman(float x,float b,float y,float alto)
        {
            Face(0x615B52,x,y,.96f,b,alto);
            int columnas=Max(2,RoundToInt(b/.35f)),filas=Max(1,RoundToInt(alto/.19f));
            for(int j=0;j<=filas;j++)
                Face(Ivory,x,y+alto*j/filas,1.01f,b,.076f);
            for(int j=0;j<=columnas;j++)
                Face(Ivory,x+b*((float)j/columnas-.5f),y,1.014f,.081f,alto);
        }

        void BloqueFerran(RegistroIbi.Frente casa,int planta,float y,float alto)
        {
            string c=casa.code;
            bool waksman=c=="PPB151",giro=c=="PPB146"||c=="PPB155";
            if(!waksman&&!giro){
                Box(0xBE7860,0,y,.72f,ancho,alto,.7f,Caravista);
                for(int j=0;j<casa.axes.Length;j++)
                    HuecoBanus(Eje(casa.axes[j]),y+1.08f,Min(1.84f,ancho/casa.axes.Length*.64f),
                        1.21f,.743f,0x826D5A,(planta+j)%3==0?.75f:.12f);
                return;
            }
            if(giro&&planta==0){
                Box(0xE9C597,0,y,.42f,ancho,alto,.41f,Revestimiento);
                foreach(var t in casa.axes)
                    HuecoBanus(Eje(t),y+.93f,2.8f,1.46f,.438f,0x886E59,.8f);
                ClimaBanus(Eje(.44f),y+.27f,.46f);
                return;
            }
            float extremo=waksman?5.78f:0;
            float b=ancho-2*extremo;
            Face(0xEACB9E,0,y,.098f,b,alto,Revestimiento);
            Box(SalmonWaksman,0,y-.11f,1.17f,b,.31f,1.17f,Marble);
            BarandaBanus(0,y+.19f,b-.1f,1.106f,0xE1D2BF);
            int n=RoundToInt(b/3.55f);
            for(int j=0;j<n;j++){
                float x=b*((j+.5f)/n-.5f);
                HuecoBanus(x,y+.21f,b/n*.66f,alto*.69f,.155f,0x815E48,
                    (j+planta)%5==0?.64f:.11f);
                if(j>0&&j%2==0)Box(0xC6BC9C,x-b/(2*n),y+.18f,.99f,.09f,2.08f,.9f);
            }
            if(planta==2||planta==4)BrazoBanus(b*.28f,y+alto-.87f,b*.37f,0xE6C692);
            if(waksman)for(int s=-1;s<=1;s+=2){
                float x=s*(ancho/2-1.94f);
                Box(0xB97360,x,y,.973f,3.88f,alto,.98f,Caravista);
                HuecoBanus(x,y+1.08f,1.98f,1.17f,.988f,0x674F43,(planta+s+1)%3==0?.86f:.16f);
                CelosiaWaksman(s*(b*.5f+.95f),1.9f,y+.07f,alto-.14f);
                Box(SalmonWaksman,s*(b*.5f+.95f),y-.07f,1.04f,1.9f,.162f,1.04f);
            }
        }

        void ViviendaBanus(RegistroIbi.Frente casa,int planta,float y,float alto)
        {
            string c=casa.code;
            bool roc=c=="PPB73"||c=="PPB75"||c=="PPB82"||c=="PPB98"||c=="PPB107";
            bool claro=c=="PPB181"||c=="PPB188"||c=="PPB193"||c=="PPB198"||c=="PPB200";
            bool naranja=c=="PPB176"||c=="PPB179",banco=c=="PPB177"||c=="PPB169";
            bool zocalo=planta==0&&(banco||c=="PPB82"||c=="PPB73"||c=="PPB75"||c=="PPB173");
            int color=zocalo?(banco?0xECC479:0xDFD5C9):Pigmento(casa.paint);
            int n=casa.axes.Length;
            for(int j=0;j<n;j++){
                float iz=j==0?0:(casa.axes[j]+casa.axes[j-1])*.5f;
                float de=j==n-1?1:(casa.axes[j]+casa.axes[j+1])*.5f;
                float x=Eje((iz+de)*.5f),b=ancho*(de-iz);
                bool balcon=!zocalo&&(c switch{
                    "PPB107"=>j==1||j==4||j==7,
                    "PPB82" or "PPB73" or "PPB176" or "PPB177" or "PPB179"=>j==0||j==n-1,
                    "PPB188"=>j==0||j==3,
                    "PPB198" or "PPB193"=>true,
                    "PPB75" or "PPB181" or "PPB200"=>false,
                    _=>j%3==1
                });
                float cierre=(planta*3+j)%7==1?.97f:(planta+j)%3==0?.46f:.08f;
                if(!balcon){
                    float fondo=claro||naranja?.92f:roc&&!zocalo&&j%3==1?.68f:.31f;
                    Box(color,x,y,fondo,b,alto,fondo-.02f,zocalo||naranja?Revestimiento:Caravista);
                    float luz=Min(b*.74f,zocalo&&roc?1.31f:2.41f);
                    float hueco=Min(1.59f,alto*.52f);
                    HuecoBanus(x,y+.9f,luz,hueco,fondo+.02f,roc?0x805B42:0xE2DAD0,cierre,luz>2?3:2);
                    if(zocalo&&roc)Hierro(x,y+.88f,luz,hueco,fondo+.18f,false);
                    if((planta+j*2)%11==3&&b>3.1f)ClimaBanus(x+b*.28f,y+.17f,fondo+.03f);
                    continue;
                }
                float vuelo=roc?.94f:1.13f;
                int canto=claro||roc?color:Ivory;
                Box(canto,x,y-.12f,vuelo,b,.27f,vuelo,roc||claro?Caravista:Marble);
                Face(naranja?Ivory:0xD6B997,x,y+.14f,.086f,b,alto-.16f,Revestimiento);
                HuecoBanus(x,y+.17f,b*.67f,Min(alto*.73f,2.4f),.14f,roc?0x795442:Ivory,cierre);
                if(claro){
                    Box(color,x,y+.1f,vuelo,b,.66f,.19f,Caravista);
                    Face(0x536689,x,y+.77f,vuelo-.035f,b,.37f,Pane);
                    Box(0x696B74,x,y+1.12f,vuelo,b,.058f,.077f,Metal);
                    if(planta==1)ClimaBanus(x+b*.34f,y+.66f,.2f);
                }else BarandaBanus(x,y+.14f,b-.075f,vuelo-.06f,roc?Iron:Ivory);
                if((j+planta)%4==2)
                    BrazoBanus(x,y+alto-.94f,b-.06f,banco?0x408B73:0xE1C39A);
            }
        }

        bool PisosBanus(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            if(!c.StartsWith("PPB"))return false;
            bool piedra=c=="PPB132"||c=="PPB148"||c=="PPB167"||c=="PPB170";
            bool ferran=c=="PPB140"||c=="PPB146"||c=="PPB151"||c=="PPB155"||c=="PPB161"||c=="PPB166";
            if(!piedra&&!ferran&&c!="PPB73"&&c!="PPB75"&&c!="PPB82"&&c!="PPB98"&&
                c!="PPB107"&&c!="PPB169"&&c!="PPB173"&&c!="PPB175"&&c!="PPB176"&&
                c!="PPB177"&&c!="PPB179"&&c!="PPB181"&&c!="PPB184"&&c!="PPB188"&&
                c!="PPB193"&&c!="PPB198"&&c!="PPB200")return false;
            float inicio=3.41f+Max(0,Max(Piso(-ancho*.5f),Piso(ancho*.5f)));
            int n=casa.rows.Split(' ').Length;
            float alto=(top-.21f-inicio)/n;
            for(int j=0;j<n;j++){
                float y=inicio+j*alto;
                if(piedra)GaleriasBanus(casa,j,y,alto);
                else if(ferran)BloqueFerran(casa,j,y,alto);
                else ViviendaBanus(casa,j,y,alto);
            }
            Box(piedra?PiedraBanus:ferran?SalmonWaksman:Ivory,0,top-.24f,1.21f,ancho,.27f,1.24f,Marble);
            return true;
        }

        bool BajoBanus(RegistroIbi.Frente casa,int j,float x,float y,float b,float a)
        {
            string c=casa.code;
            if(!c.StartsWith("PPB"))return false;
            string tipo=casa.entry[j].style;
            if((c=="PPB151"||c=="PPB161"||c=="PPB166")&&tipo=="reja"){
                HuecoBanus(x,y+.93f,b,.92f,.104f,0x765040,j%2==0?.82f:.07f);
                Face(0x968F83,x,y-.52f,.121f,b,.58f,Slat);
                for(int k=0;k<6;k++)Face(GrisWaksman,x,y-.51f+k*.094f,.147f,b,.031f);
                return true;
            }
            if(c=="PPB132"&&tipo=="cancela"){
                Marco(x,y,b,a,0x554F45,false);
                Face(0x2F2826,x,y,.152f,b,a);
                Hierro(x,y,b,a,.183f,true);
                for(int s=-1;s<=1;s+=2)
                    Face(0xC5A779,x+s*b*.13f,y+.84f,.22f,.038f,.47f,Metal);
                Cartela(casa.number,x,y+a-.34f,.231f,.25f,.42f,Dark,0xD8B160);
                return true;
            }
            if(c=="PPB82"&&tipo=="reja"){
                Marco(x,y,b,1.44f,Ivory,false);
                Face(0x51483B,x,y,.125f,b,1.44f,Pane);
                Hierro(x,y,b,1.44f,.153f,false);
                return true;
            }
            if(tipo!="vidrio")return false;
            if(c=="PPB176"&&j==2){
                CristalRio(x,y,b,a,2,2,.128f);
                Cartela(casa.number,x,y+a+.13f,.181f,.21f,.31f,Ivory,Dark);
                return true;
            }
            if(c=="PPB177"||c=="PPB188"||c=="PPB167"||c=="PPB132"){
                int tono=c=="PPB177"?0x45403D:c=="PPB188"?0x375369:Ivory;
                Marco(x,y,b,a,tono,false);
                CristalRio(x,y,b,a-.088f,b>2.6f?3:2,1,.173f);
                Box(tono,x,y+a-.14f,.226f,b+.18f,.18f,.157f);
                if(c=="PPB177"&&j>=2)Face(0xABB4B0,x,y+.14f,.245f,b-.12f,1.69f,Pane);
                if(c=="PPB132"){
                    for(int i=0;i<6;i++)Face(i%2==0?0xD29536:0x745489,x+b*(i-2.5f)/6,y+.37f,.256f,b/6-.02f,.39f);
                    Face(0xA7A299,x,y+a-.45f,.251f,b,.35f,Slat);
                }
                return true;
            }
            return false;
        }
    }
}
