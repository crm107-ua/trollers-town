using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        const int CremaSalut=0xEACBA9, RejaSalut=0xE4DED2, RojoHortes=0xB85E40;

        void VentanaSalut(float x,float y,float b,float h)
        {
            Face(0x484F4F,x,y,.095f,b,h,Pane);
            int columnas=CeilToInt(b/.174f),filas=CeilToInt(h/.158f);
            for(int i=0;i<=columnas;i++)
                Face(RejaSalut,x+b*((float)i/columnas-.5f),y,.142f,.026f,h,Metal);
            for(int i=0;i<=filas;i++)
                Face(RejaSalut,x,y+h*i/filas,.148f,b,.026f,Metal);
            Box(Stone,x,y-.08f,.216f,b+.14f,.08f,.19f,Marble);
        }

        void Salut(string codigo,float alero)
        {
            float h=alero-o.y;
            Box(CremaSalut,0,-2,.054f,ancho,h+2,.06f,Revestimiento);
            Box(0xCEAF8A,0,h-.16f,.138f,ancho,.14f,.16f,Marble);
            if(codigo=="PPHS4")return; // mampara del fondo del pórtico
            if(codigo=="PPHS5"||codigo=="PPHS6"){
                VentanaSalut(-1.36f,2.52f,1.12f,.62f);
                VentanaSalut(1.38f,2.52f,1.12f,.62f);
                return;
            }
            if(codigo=="PPHS3"||codigo=="PPHS7"){
                bool oeste=codigo=="PPHS7";
                for(int j=0;j<(oeste?1:3);j++){
                    float x=Eje(oeste?.83f:.24f+j*.269f);
                    Face(0xA6A09A,x,Piso(x)+.16f,.094f,1.18f,.61f,Slat);
                }
                if(oeste)Cartela("CENTRE DE SALUT",Eje(.91f),3.22f,.13f, .69f,1.56f,0xBB493C,Ivory);
                return;
            }
            bool norte=codigo=="PPHS0",este=codigo=="PPHS1";
            int n=norte?9:este?14:15;
            for(int j=0;j<n;j++){
                float x=Eje((j+.5f)/n),p=Piso(x);
                if((este&&j==3)||(norte&&j==4)){
                    float b=norte?1.69f:1.04f;
                    Marco(x,p,b,2.28f,CremaSalut,false);
                    Face(norte?0x858787:RejaSalut,x,p,.113f,b,2.28f,Metal);
                    if(norte)Box(0xCDB18C,x,p+2.56f,.91f,3.2f,.15f,.89f,Cloth);
                    else Cartela("AMBULÀNCIES",x,p+1.79f,.145f,.23f,.86f,RejaSalut,Dark);
                    continue;
                }
                bool alto=norte&&(j==1||j==6);
                VentanaSalut(x,p+(alto?.21f:1.43f),alto?.98f:j%4==0?1.92f:2.68f,alto?1.98f:.84f);
            }
        }

        void PortalSalut()
        {
            // Marco entre las dos aristas exteriores del patio de acceso.
            var a=new Vector3(-111.62f,0,-35.63f);
            var b=new Vector3(-118.88f,0,-30.12f);
            r=(b-a).normalized;f=Vector3.Cross(U,r);
            o=(a+b)*.5f;o.y=Town.Ground(o);
            const float pie=1.19f;
            foreach(float x in new[]{-4.39f,-1.84f,1.84f,4.39f})
                Box(CremaSalut,x,-.36f,.25f,.37f,6.99f,1.55f,Revestimiento);
            Box(CremaSalut,0,6.52f,.26f,9.16f,.38f,1.58f,Revestimiento);
            Box(Stone,0,-.52f,-2.14f,8.94f,1.71f,3.58f,Marble);
            for(int i=0;i<7;i++)
                Box(0xBDAD99,0,-.23f,.048f-i*.315f,3.36f,.23f+(i+1)*pie/7,.36f,Marble);
            Box(CremaSalut,-3.12f,-.46f,.09f,2.43f,pie+.46f,2.32f,Marble);
            for(int j=0;j<3;j++)
                Pipe(RejaSalut,P(-4.3f,pie+.41f+j*.29f,.19f),P(-1.84f,pie+.41f+j*.29f,.19f),.031f);
            for(int j=0;j<2;j++)
                Pipe(RejaSalut,P(-3.89f+j*1.52f,pie,.19f),P(-3.89f+j*1.52f,pie+1,.19f),.036f);
            Quad(Stone,P(2.08f,pie,-2.16f),P(4.23f,pie,-2.16f),P(4.23f,-.08f,.12f),P(2.08f,-.08f,.12f),Marble);
            Box(0xE7DDD0,0,pie,-5.24f,8.87f,4.89f,.65f,Revestimiento);
            CristalRio(0,pie,6.08f,2.77f,8,1,-5.14f);
            Box(RejaSalut,0,4.01f,-4.41f,7.44f,.17f,1.1f,Metal);
            CristalRio(0,4.6f,7.1f,1.3f,12,1,-5.14f);
            // Volumen de consultas retranqueado de las alas bajas.
            Box(CremaSalut,0,5.74f,-9.6f,19,2.37f,16,Revestimiento);
            Quad(CremaSalut,P(9.5f,5.74f,-25.6f),P(9.5f,8.11f,-25.6f),
                P(-9.5f,8.11f,-25.6f),P(-9.5f,5.74f,-25.6f),Revestimiento);
            CristalRio(0,6.12f,15.2f,1.29f,20,1,-9.51f);
            foreach(float x in new[]{-3.23f,8.14f}){
                float y=Piso(x,.8f);
                for(int j=0;j<4;j++)Box(0xB97648,x,y+.44f,1.1f-j*.135f,1.71f,.074f,.13f,Wood);
                for(int j=0;j<3;j++)Box(0xC48456,x,y+.6f+j*.124f,.61f,1.71f,.113f,.08f,Wood);
                for(int s=-1;s<=1;s+=2)Box(0x935434,x+s*.68f,y-.11f,1.05f,.12f,.58f,.52f,Wood);
            }
            // Frente de la avenida. La banda de los bancos es rojiza y las
            // piezas claras se prolongan hasta el rebaje del paso de peatones.
            Vector3 Baldosa(float x,float d)=>P(x,Piso(x,d)+.039f,d);
            for(int i=-18;i<18;i++)
                for(int j=0;j<6;j++){
                    float x=i*.89f,d=j*.76f;
                    int tono=j<2?0xC18376:(i+19)%6<3?0xD4BA9F:0xE2D6BA;
                    if(i>=-2&&i<2)tono=0xE2CA9D;
                    Quad(tono,Baldosa(x,d),Baldosa(x+.88f,d),Baldosa(x+.88f,d+.75f),Baldosa(x,d+.75f),Tile);
                }
            foreach(float x in new[]{-11.7f,-6.8f,6.42f,12.25f}){
                var p=Baldosa(x,3.8f);
                Pipe(0x7D6142,p-U*.14f,p+U*2.9f,.096f);
                for(int i=0;i<4;i++){
                    var q=p+U*(2.15f+.17f*i)+r*(Cos(i*1.6f)*.51f)+f*(Sin(i*1.6f)*.47f);
                    Pipe(0x735B38,p+U*1.76f,q+U*.52f,.046f);
                    MasaE(q,1.04f,1.74f,.99f,0x557A32,i,true);
                }
            }
        }

        void VerjaHortes()
        {
            int k=0;
            Vector3 ultimo=Vector3.positiveInfinity;
            foreach(var (a,b) in LesHortes.Tramos()){
                bool puerta=(a-ultimo).sqrMagnitude>1;
                if(puerta&&k>0)Box(RojoHortes,0,-.17f,.26f,.57f,3.06f,.52f,Caravista);
                ultimo=b;
                o=a;r=b-a;r.y=0;float l=r.magnitude;
                r/=l;f=Vector3.Cross(U,r);
                float subida=b.y-a.y;
                float Nivel(float x)=>subida*x/l;
                // Zócalo de fábrica de dos caras con remate continuo.
                for(int s=-1;s<=1;s+=2){
                    float x=s==1?0:l,u=l-x,d=s*.128f;
                    Quad(RojoHortes,P(x,Nivel(x)-.27f,d),P(x,Nivel(x)+.65f,d),
                        P(u,Nivel(u)+.65f,d),P(u,Nivel(u)-.27f,d),Caravista);
                }
                Quad(0xDB8359,P(0,.65f,-.13f),P(l,subida+.65f,-.13f),
                    P(l,subida+.65f,.13f),P(0,.65f,.13f),Caravista);
                bool farol=puerta||k%6==0;
                float anchoP=farol?.53f:.29f;
                Box(RojoHortes,0,-.17f,.23f,anchoP,farol?3.11f:2.73f,.46f,Caravista);
                Quad(RojoHortes,P(anchoP/2,-.17f,-.23f),P(anchoP/2,farol?2.94f:2.56f,-.23f),
                    P(-anchoP/2,farol?2.94f:2.56f,-.23f),P(-anchoP/2,-.17f,-.23f),Caravista);
                // La acera discurre por el exterior de la verja.
                Vector3 AceraHortes(float x,float d)=>P(x,Piso(x,d)+.047f,d);
                for(int j=0;j<6;j++)
                    for(int i=0;i<4;i++){
                        float x=j*l/6,u=x+l/6-.008f,d=-1.876f+i*.434f;
                        Quad(((i+j)&1)==0?0xD8CFB9:0xBA786A,AceraHortes(x,d),AceraHortes(u,d),
                            AceraHortes(u,d+.427f),AceraHortes(x,d+.427f),Tile);
                    }
                for(int j=0;j<3;j++){
                    float x=l*(j+.5f)/3;
                    Box(0x804332,x,Nivel(x)+.19f,.14f,l*.224f,.28f,.28f);
                    Box(0xD18A63,x,Nivel(x)+.26f,.148f,l*.156f,.136f,.296f);
                    Quad(0x804332,P(x+.112f*l,Nivel(x)+.19f,-.14f),P(x+.112f*l,Nivel(x)+.47f,-.14f),
                        P(x-.112f*l,Nivel(x)+.47f,-.14f),P(x-.112f*l,Nivel(x)+.19f,-.14f));
                }
                Vector3 Arco(float t)=>P(l*t,subida*t+2.42f-.38f*Sin(t*PI),0);
                for(int j=1;j<=12;j++){
                    float t=j/12f;
                    if(j!=12)Pipe(Iron,P(l*t,subida*t+.62f,0),P(l*t,subida*t+2.48f,0),.021f,4);
                    Pipe(Iron,Arco(t-1/12f),Arco(t),.024f,4);
                }
                if(farol){
                    bool alto=a.z< -104;
                    float h=alto?6.3f:3.37f;
                    Pipe(Iron,P(0,2.88f,0),P(0,h,0),.063f,6);
                    for(int s=-1;s<=1;s+=2){
                        Pipe(Iron,P(0,h,0),P(s*.57f,h-.09f,0),.035f,5);
                        if(alto)Box(Iron,s*.57f,h-.13f,.32f,.31f,.09f,.64f,Metal);
                        else Pipe(0xFFEBBB,P(s*.57f,h-.09f,0),P(s*.65f,h+.33f,0),.101f);
                    }
                }
                if(a.x> -164&&a.x< -149&&a.z< -24&&a.z> -79)
                    for(int i=0;i<4;i++)MasaE(P(l*i/4,subida*i/4,.17f),.8f,1.9f+.44f*Sin(i+k),.46f,0x446427,k+i,true);
                k++;
                o=b;
            }
            Box(RojoHortes,0,-.17f,.26f,.57f,3.06f,.52f,Caravista);
        }

        void PaseosHortes()
        {
            // Trazar sobre la superficie de GeoIbi, fuera de la retícula del casco.
            Vector3 Suelo(Vector2 p,float h=.026f)=>PlazaSolids.Pie(p.x,p.y)+U*h;
            void Paseo(Vector2 a,Vector2 b,float anchoP){
                var eje=(b-a).normalized;
                var v=new Vector2(eje.y,-eje.x);
                int n=CeilToInt((b-a).magnitude);
                int m=CeilToInt(anchoP);
                for(int j=0;j<m;j++){
                    Vector2 lado=v*anchoP*((float)j/m-.5f);
                    Vector3 p=Suelo(a+lado),q=Suelo(a+lado+v*anchoP/m);
                    for(int i=1;i<=n;i++){
                        var centro=Vector2.Lerp(a,b,(float)i/n)+lado;
                        var u=Suelo(centro);var w=Suelo(centro+v*anchoP/m);
                        Quad(0xD6C3A6,p,u,w,q,Marble);
                        p=u;q=w;
                    }
                }
            }
            var plaza=new Vector2(-169,-100);
            Paseo(new Vector2(-196,-141),new Vector2(-178,-116),3.7f);
            Paseo(new Vector2(-147,-88),new Vector2(-155,-91),3.8f);
            Paseo(new Vector2(-187,-96),new Vector2(-207,-88),4.4f);
            Paseo(new Vector2(-194,-93),new Vector2(-197,-65),3.6f);
            Paseo(new Vector2(-197,-65),new Vector2(-216,-27),4.2f);
            Paseo(new Vector2(-159,-21),new Vector2(-197,-41),4.4f);
            Paseo(new Vector2(-241,-57),new Vector2(-206,-48),3.4f);
            Paseo(new Vector2(-248,-86),new Vector2(-244,-69),3.1f);
            Paseo(new Vector2(-244,-69),new Vector2(-241,-57),3.1f);
            Paseo(new Vector2(-248,-86),new Vector2(-262,-99),3.1f);
            Paseo(new Vector2(-206,-48),new Vector2(-197,-65),3.4f);
            Paseo(new Vector2(-197,-65),new Vector2(-185,-65),4.2f);
            Paseo(new Vector2(-185,-65),new Vector2(-179,-82),3.4f);
            Paseo(new Vector2(-157,-117),new Vector2(-139,-134),3.2f);
            Paseo(new Vector2(-139,-134),new Vector2(-110,-130),3.2f);
            Paseo(new Vector2(-110,-130),new Vector2(-112,-154),3.2f);
            Paseo(new Vector2(-110,-130),new Vector2(-101,-132),5.2f);
            Paseo(new Vector2(-112,-154),new Vector2(-140,-164),3.2f);
            Paseo(new Vector2(-140,-164),new Vector2(-165,-144),3.2f);
            Paseo(new Vector2(-165,-144),new Vector2(-181,-123),3.2f);
            Paseo(new Vector2(-181,-123),new Vector2(-179,-116),3.2f);
            Paseo(new Vector2(-110,-130),new Vector2(-127,-111),3.2f);
            Paseo(new Vector2(-127,-111),new Vector2(-151,-105),3.2f);
            Paseo(new Vector2(-248,-86),new Vector2(-226,-92),3.2f);
            Paseo(new Vector2(-226,-92),new Vector2(-207,-88),3.2f);
            Paseo(new Vector2(-248,-86),new Vector2(-236,-107),3.2f);
            // Solera del escenario y pasillos entre los tres sectores de gradas.
            var foco=new Vector2(-222,-72);
            for(int i=0;i<92;i++){
                float a=i*PI/46,b=a+PI/46;
                var va=new Vector2(Cos(a),-Sin(a));var vb=new Vector2(Cos(b),-Sin(b));
                for(int j=0;j<10;j++){
                    float d=j*1.15f;
                    Quad(j<6?0xB8785D:0xD5B794,Suelo(foco+va*d,.044f),Suelo(foco+va*(d+1.15f),.044f),
                        Suelo(foco+vb*(d+1.15f),.044f),Suelo(foco+vb*d,.044f),Marble);
                }
            }
            foreach(float a in new[]{.39f,1.29f}){
                var eje=new Vector2(Cos(a),-Sin(a));
                Paseo(foco+eje*11,foco+eje*21,1.29f);
            }
            // Bandas concéntricas de adoquín, con juntas de piedra clara.
            var borde=new[]{0f,2f,4f,6f,8f,8.36f,10f,11.8f,12.18f,14f,16f,16.4f,18f,20.2f};
            var anterior=new Vector3[borde.Length];
            for(int i=0;i<=112;i++){
                float a=i*PI/56;
                var radial=new Vector2(Cos(a),-Sin(a));
                Vector3 previo=default;
                for(int j=0;j<borde.Length;j++){
                    var actual=Suelo(plaza+radial*borde[j],.041f);
                    if(i>0&&j>0){
                        int tono=j==5||j==8||j==11?0xE2CCAF:j<=4?0xB67458:
                            j<=7?0x916D5D:j<=10?0xCFAC88:0xB87B60;
                        if(j==1)Quad(tono,previo,anterior[j],actual,previo,Marble);
                        else Quad(tono,previo,anterior[j-1],anterior[j],actual,Marble);
                    }
                    if(j>0)anterior[j-1]=previo;
                    previo=actual;
                }
                anterior[borde.Length-1]=previo;
            }
        }

        void ParqueHortes()
        {
            PaseosHortes();
            // Escenario hacia el nordeste, con gradas concéntricas frente a él.
            o=PlazaSolids.Pie(-230,-66);r=Vector3.right;f=Vector3.back;
            Vector3 Punta(int i,float y){
                float a=i*PI/6+.19f,d=(i&1)==0?14.1f:7.8f;
                return P(d*Cos(a),y,d*Sin(a));
            }
            for(int i=0;i<12;i++){
                var a=Punta(i,3.8f);var b=Punta(i+1,3.8f);
                Quad(0xB96952,o+U*4.86f,a,b,o+U*4.86f,16);
                Quad(0xD8BD9B,o+U*4.64f,b-U*.22f,a-U*.22f,o+U*4.64f);
                Quad(0xD8BD9B,a,a-U*.22f,b-U*.22f,b,Caravista);
                if((i&1)==0){
                    var p=LesHortes.Pilar(i/2);
                    Pipe(RojoHortes,p,p+U*(a.y-p.y),.28f);
                }
            }
            MasaE(o+U*4.56f,2.83f,1.84f,2.83f,0x958B76,5,false);
            // Las huellas siguen el desnivel. Se conserva libre el acceso radial.
            Vector3 Grada(float a,float radio,float h){
                var p=PlazaSolids.Pie(-222+Cos(a)*radio,-72-Sin(a)*radio);
                return p+U*h;
            }
            for(int j=0;j<7;j++)
                for(int i=0;i<56;i++){
                    if(i==17||i==18||i==37||i==38)continue;
                    float a=-.42f+i*.045f,b=a+.045f,d=11.4f+j*.97f,h=.17f*(j+1);
                    var p=Grada(a,d,h);var q=Grada(b,d,h);
                    var u=Grada(a,d+.97f,h);var v=Grada(b,d+.97f,h);
                    Quad(0xCE9976,p,u,v,q,Marble);
                    Quad(0xAC6949,p-U*.18f,p,q,q-U*.18f,Caravista);
                    if(j==6)Quad(RojoHortes,v-U*h,v,u,u-U*h,Caravista);
                }
            // Pérgola de ladrillo junto al pabellón bajo.
            o=LesHortes.Pabellon;r=LesHortes.Giro*Vector3.right;f=Vector3.Cross(U,r);
            Box(0xB5A08B,0,-1.1f,5.7f,15,4.4f,11.4f,Revestimiento);
            Quad(0xBEA895,P(7.5f,-1,-5.7f),P(7.5f,3.3f,-5.7f),P(-7.5f,3.3f,-5.7f),P(-7.5f,-1,-5.7f));
            CristalRio(0,.42f,12.7f,2.61f,9,1,5.8f);
            for(int j=-4;j<=4;j++){
                float x=j*2.15f;
                Box(RojoHortes,x,-.8f,9.3f,.33f,4.32f,.33f,Caravista);
                Box(0x96452D,x,3.42f,9.55f,.19f,.24f,4.24f,Wood);
            }
            for(int i=0;i<8;i++)Box(0xA8583D,0,3.66f,6+i*.49f,17.92f,.12f,.18f,Wood);
        }
    }
}
