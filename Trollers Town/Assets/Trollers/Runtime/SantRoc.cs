using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        static bool ZocaloEscalonado(string codigo)=>codigo=="JC63"||codigo=="PPSRAZ"||codigo.StartsWith("PPB")||codigo.StartsWith("PPCT")||codigo.StartsWith("PPRV")||codigo.StartsWith("PPSE");

        // Los ejes t de cada paño se miden desde el extremo B. Los del
        // bloque azul aumentan desde el cruce inferior hacia la plaza.
        bool BajoSantRoc(string c,string tipo,float t,float x,float y,float b,float h)
        {
            if(!c.StartsWith("PPSR"))return false;
            if(c=="PPSRA"&&tipo=="vidrio"){
                Vitrina(x,y,b,h,Chalk,"escaparate");
                Toldo(x,3.10f,b+.28f,1.14f,null,rayasAzules:true);
                Box(0xBE5933,x,3.04f,.16f,b+.28f,.12f,.15f,Metal);
                return true;
            }
            if(c=="PPSRAZ"&&t>.92f){
                // Boca en sombra y jambas blancas del garaje. Todo el relieve
                // queda delante del muro de respaldo, sin abrir un paso falso.
                Face(0x312A28,x,y,.095f,b,h,Slat);
                for(int s=-1;s<=1;s+=2)
                    Box(0xE2DAD0,x+s*(b*.5f-.092f),y,.41f,.19f,h,.36f,Marble);
                Box(Chalk,x,y+h-.12f,.413f,b,.128f,.37f,Marble);
                Box(0xF9E6C7,x,y+h-.15f,.31f,.71f,.032f,.058f,14);
                return true;
            }
            if(tipo=="vidrio"){
                int perfil=c=="PPSRB"?Chalk:c=="PPSRD"?0x3A3036:0x56493E;
                Vitrina(x,y,b,h,perfil,"escaparate");
                if(c=="PPSR5")Box(0xD6B846,x,y+h-.23f,.456f,b+.09f,.38f,.17f,Metal);
                if(c=="PPSRAZ"||c=="PPSRG")
                    Face(0x53433D,x,y+h-.38f,.445f,b,.39f,Slat);
                return true;
            }
            if(tipo=="cancela"){
                int p=c=="PPSRA"?Chalk:Iron;
                Face(Dark,x,y,.084f,b,h,Pane);
                for(int s=-1;s<=1;s+=2)
                    Box(p,x+s*(b-.067f)*.5f,y,.18f,.067f,h,.112f,Metal);
                if(c=="PPSR9"&&t<.4f){
                    // Cierre de tijera del bajo junto a la casa de piedra.
                    for(int i=0;i<9;i++)for(int j=0;j<4;j++){
                        float l=x-b*.5f+i*b/9,r=l+b/9,v=y+h*j/4;
                        Stroke(0x706B67,l,v,r,v+h/4,.153f,.024f,Metal);
                        Stroke(0x706B67,r,v,l,v+h/4,.16f,.024f,Metal);
                    }
                }else{
                    int n=CeilToInt(b/.136f);
                    for(int i=1;i<n;i++)Face(p,x+b*(i/(float)n-.5f),y,.158f,.031f,h,Metal);
                    Box(p,x,y+h-.41f,.177f,b,.064f,.052f,Metal);
                    Box(p,x,y,.179f,b,.305f,.053f,Metal);
                    Box(Brass,x+.094f,y+1.02f,.213f,.029f,.216f,.072f,Metal);
                }
                return true;
            }
            if(tipo!="metal")return false;
            int lama=c=="PPSRAZ"||c=="PPSR11"?0x624739:0x97928B;
            Face(lama,x,y,.105f,b,h,Slat);
            for(int s=-1;s<=1;s+=2)
                Box(Iron,x+s*(b-.046f)*.5f,y,.148f,.048f,h,.082f,Metal);
            Box(Iron,x,y,.151f,b,.084f,.083f,Metal);
            return true;
        }

        void BloqueAzul(RegistroIbi.Frente casa,float top)
        {
            bool calle=casa.code=="PPSRAZ";
            var e=casa.axes;
            for(int k=0;k<e.Length;k++){
                float t=e[k],x=Eje(t),b=ancho/e.Length;
                // Tres tramos de forjado horizontales. La última planta
                // absorbe el desnivel residual hasta el alero cartográfico.
                float tramo=t<.375f?.1875f:t<.75f?.5625f:.875f;
                float inicio=calle?Piso(Eje(tramo))+3.78f:3.58f;
                float h=(top-.34f-inicio)/3;
                Box(Stone,x,inicio-.21f,.31f,b,.19f,.32f,Marble);
                Pipe(Dark,P(x-b*.5f,inicio-.235f,.16f),P(x+b*.5f,inicio-.235f,.16f),.027f,5);
                for(int j=0;j<3;j++){
                    float y=inicio+j*h;
                    if(!calle&&k==2&&j==0){
                        Box(Chalk,x,y,.59f,2.1f,h,.61f,Revestimiento);
                        VentanaBloque(x,y+.73f,.59f,1.94f,h-1,Chalk,.17f);
                        continue;
                    }
                    float a=Min(h-.42f,2.53f);
                    Marco(x,y+.054f,1.49f,a,0xDFD5BC,false);
                    VentanaBloque(x,y+.06f,.092f,1.46f,a-.04f,Chalk,
                        (k+2*j)%5==0?.86f:(k+j)%3==0?.38f:.09f);
                    bool vuelo=j==1||k%4==1||k%4==2;
                    if(vuelo)Balcon(x,y,b-.17f,false,j==0&&k%3==1);
                    else Hierro(x,y,1.56f,.92f,.246f,false);
                }
            }
        }

        bool PisosSantRoc(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            if(!c.StartsWith("PPSR"))return false;
            if(c=="PPSRAZ"||c=="PPSRG"){
                BloqueAzul(casa,top);
                return true;
            }
            const float inicio=3.48f;
            float alto=top-.30f-inicio;
            var e=casa.axes;
            if(c=="PPSRL"){
                // Medianera blanca junto al cruce, sin repetición de balcones.
                VentanaBloque(Eje(e[0]),inicio+1,.07f,.84f,1.18f,Stone,.74f);
                Pipe(Iron,P(-ancho*.5f,3.05f,.174f),P(ancho*.5f,3.05f,.174f),.034f,5);
                return true;
            }
            if(c=="PPSRB"){
                float x=Eje(e[0]),b=ancho*.676f;
                Box(0xE2E4DE,x,inicio-.21f,.76f,b,alto+.21f,.77f,Revestimiento);
                for(int j=0;j<2;j++){
                    float y=inicio+j*alto*.5f;
                    VentanaBloque(x,y+.66f,.76f,b-.51f,1.69f,Iron,0);
                    Face(0xB68B44,x,y+1.06f,.854f,b-.64f,1.26f,Slat);
                    Box(Iron,x,y+.66f,.871f,.073f,1.69f,.079f,Metal);
                }
                return true;
            }
            int pisos=casa.rows.Split(' ').Length;
            float h=alto/pisos;
            for(int j=0;j<pisos;j++){
                float y=inicio+h*j;
                if(c=="PPSRA"&&j==0){
                    Balcon(Eje(.326f),y,ancho*.636f,false);
                    for(int i=0;i<5;i++)Planter(Eje(.086f+i*.108f),y+.86f,.69f);
                }
                if(c=="PPSRF"){
                    Box(Chalk,0,y-.12f,.098f,ancho,.12f,.11f,Marble);
                    for(int s=-1;s<=1;s+=2)
                        Box(Chalk,s*(ancho*.5f-.072f),y-.12f,.101f,.135f,h,.11f,Marble);
                }
                for(int k=0;k<e.Length;k++){
                    float x=Eje(e[k]);
                    if(c=="PPSR7"){
                        // Persiana verde y pequeño antepecho calado.
                        Marco(x,y+.52f,1.19f,1.84f,0xCCBEA5,false);
                        Face(0x485448,x,y+.52f,.116f,1.19f,1.84f,Slat);
                        Box(0xCBB899,x,y+.33f,.175f,1.24f,.28f,.184f,Caravista);
                        for(int i=-4;i<=4;i++)Box(Stone,x+i*.134f,y+.61f,.171f,.041f,.22f,.114f,Marble);
                        Box(Stone,x,y+.83f,.19f,1.27f,.046f,.17f,Marble);
                        continue;
                    }
                    if(c=="PPSR9"){
                        float b=k==1?1.13f:2.48f;
                        Box(0xC0A693,x,y-.15f,.57f,b+.32f,h,.58f,Revestimiento);
                        VentanaBloque(x,y+.65f,.57f,b,h-1.08f,Stone,j%2==0?.48f:.91f);
                        Hierro(x,y+.61f,b,.37f,.728f,false);
                        continue;
                    }
                    if(c=="PPSR11"){
                        bool medio=k==1;
                        VentanaBloque(x,y+(medio?.66f:.19f),.084f,medio?2.54f:1.28f,
                            medio?1.62f:2.11f,Walnut,0);
                        Face(0x694335,x,y+1.46f,.185f,medio?2.48f:1.22f,.81f,Slat);
                        if(!medio){
                            Box(0xB86448,x,y,.245f,1.87f,.43f,.25f,Caravista);
                            Hierro(x,y+.43f,1.81f,.46f,.213f,false);
                        }
                        continue;
                    }
                    bool balcon=(c=="PPSRC"&&k==0)||(c=="PPSRF"&&j==0)||
                        (c=="PPSRH"&&j==0&&k==1)||(c=="PPSR13"&&j==0&&k==1);
                    bool puerta=balcon||(c=="PPSRA"&&j==0&&k==0)||(c=="PPSR15"&&j==0);
                    float anchoHueco=c=="PPSRA"?1.94f:c=="PPSRD"?1.47f:1.23f;
                    float v=y+(puerta?.065f:.79f),a=Min(h-.46f,puerta?2.18f:1.43f);
                    Marco(x,v,anchoHueco,a,c=="PPSR15"?0xBC7052:Chalk,false);
                    if(c=="PPSRF"&&j==1)Face(0xC8A783,x,v,.119f,anchoHueco,a,Revestimiento);
                    else VentanaBloque(x,v,.089f,anchoHueco,a,Walnut,(k+j)%2==0?.28f:.81f);
                    if(balcon)Balcon(x,y,1.86f,false);
                    if(c=="PPSR5"||c=="PPSR15")Hierro(x,v,anchoHueco,.38f,.247f,false);
                }
            }
            if(c=="PPSRD")FocoPalla(Eje(.89f),4.39f);
            if(c=="PPSR7")FocoPalla(Eje(.075f),3.79f);
            return true;
        }
    }
}
