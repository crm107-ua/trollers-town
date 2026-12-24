using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        const int Burdeos=0x853C3C, ArenaBanus=0xEAD9C1, OcreSocial=0xE5AD52;

        void DetalleBanus(string codigo)
        {
            void Banda(string texto,float t,float b,int fondo,int tinta,float a=.41f){
                float x=Eje(t);
                Cartela(texto,x,Piso(x)+3,.31f,a,b,fondo,tinta);
            }
            switch(codigo){
                case "PPB132":
                    Banda("CARRER DE SANT ROC",.735f,1.22f,Ivory,Dark,.23f);
                    break;
                case "PPB148":
                    Banda("IBRAHEEM 24 HORAS",.915f,3.98f,0x366396,Ivory);
                    Banda("EL JAMONCITO",.687f,7.53f,0xD69857,0x743D2A);
                    for(int i=1;i<=2;i++){
                        float x=Eje(i==1?.185f:.324f);
                        BrazoBanus(x,Piso(x)+2.66f,3.42f,0xEEDDBF);
                    }
                    break;
                case "PPB167":
                    Banda("Sirvent",.255f,8.35f,0x4C5048,Ivory,.63f);
                    break;
                case "PPB107":
                    Banda("PAYÁ",.82f,7.36f,0xF0EEE0,0x244373,.58f);
                    break;
                case "PPB146":
                    Banda("GEMMA ESTÉTICA",.833f,3.48f,Ivory,0x695343);
                    break;
                case "PPB155":
                    Banda("WORKSHOP",.1f,3.52f,0x663B36,Ivory);
                    BrazoBanus(Eje(.63f),Piso(Eje(.63f))+2.54f,5.84f,0x952F3A);
                    break;
                case "PPB173":
                    Banda("Cheese",.399f,2.77f,0xD48637,Ivory);
                    break;
                case "PPB176":
                    Banda("Moda home",.285f,6.42f,0xE5DCD3,0x614A39);
                    Banda("ZURICH",.812f,4.01f,0x255897,Ivory);
                    break;
                case "PPB177":
                    Banda("EUROCAJA RURAL",.153f,4.22f,0x226554,Ivory,.56f);
                    Banda("EUROCAJA RURAL",.724f,7.82f,0x226554,Ivory,.56f);
                    break;
            }
        }

        void Mercat(string codigo,float h)
        {
            Face(0xBE885A,0,-2,.052f,ancho,h+2,Caravista);
            Face(0xB07652,0,h-3.18f,.077f,ancho,2.81f,Loseta);
            Box(Burdeos,0,h-.5f,.238f,ancho,.59f,.26f,Metal);
            if(codigo=="PPB147"){
                CubiertaMercat(h);
                // Pavimento del umbral y la banda de servicio junto a los locales.
                for(int i=-12;i<12;i++)
                    for(int j=0;j<7;j++){
                        int tono=Abs(i+.5f)<2.1f?0xB4806D:j==6?0xD6BF9C:0xC9B6A2;
                        PisoHortes(tono,i+.5f,-.5f-j,1,1,.057f,Marble);
                    }
                // Frente a Waksman. Dos paños de escalera descienden al dintel.
                float y=Piso(0);
                // Vestíbulo con puertas correderas, fijos laterales y banderola.
                Box(Burdeos,0,y+.03f,.152f,4.78f,3.07f,.13f,Metal);
                for(int j=0;j<4;j++){
                    float x=(j-1.5f)*1.13f;
                    Face(j==0||j==3?0x4D5554:0x343D40,x,y+.09f,.178f,1.101f,2.95f,Pane);
                    Face(0x9B9A91,x,y+1.14f,.201f,1.09f,.058f);
                    Face(0xBDB7A5,x,y+.08f,.207f,1.1f,.117f,Metal);
                }
                Box(0x373230,0,y+2.99f,.38f,.46f,.15f,.21f,Metal);
                Box(Burdeos,0,y+3.24f,.171f,5.92f,1.11f,.141f,Metal);
                Face(0x414442,0,y+3.34f,.192f,5.71f,.91f,Pane);
                for(int k=0;k<8;k++)
                    Face(0x644940,0,h-.68f-k*.081f,.136f,15.78f,.048f,Metal);
                for(int k=0;k<38;k++)
                    Face(0x855646,(k-18.5f)*.41f,h-1.29f,.138f,.054f,.69f,Metal);
                Box(Burdeos,0,y+3.09f,.48f,4.93f,.17f,.42f,Metal);
                Cartela("MERCAT CENTRAL",0,y+4.94f,.42f,1.04f,7.19f,Burdeos,0xFBD07A);
                Cartela("M",0,y+6.04f,.22f,1.06f,1.03f,0xAF7045,0xF9CF79);
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<5;i++){
                        float x=s*(3.58f+i*1.09f);
                        float Alto(float a)=>y+4.58f+(Abs(a)-3.58f)*.49f;
                        float iz=x+Min(0,s)*1.09f,de=iz+1.09f;
                        float a=Alto(iz),b=Alto(de);
                        Quad(0x48484A,P(iz,a-2,.135f),P(iz,a,.135f),P(de,b,.135f),P(de,b-2,.135f),Pane);
                        Quad(Burdeos,P(iz,a-.08f,.41f),P(iz,a+.85f,.41f),P(de,b+.85f,.41f),P(de,b-.08f,.41f),Metal);
                        Stroke(Burdeos,iz,a-2,de,b-2,.18f,.11f,Metal);
                        Box(Burdeos,x,Alto(x)-2,.21f,.09f,2,.09f,Metal);
                    }
                    float lateral=10.56f*s;
                    Box(Burdeos,lateral,y+3.69f,.25f,3.4f,3.53f,.18f,Metal);
                    CristalRio(lateral,y+3.78f,3.17f,3.23f,2,1,.28f);
                    float u=2.61f*s;
                    Box(0x674338,u,Piso(u),.91f,.64f,.58f,.63f);
                    MasaE(P(u,Piso(u)+.5f,.57f),.42f,1.02f,.44f,0x727D42,s+2,true);
                }
                float cafe=Piso(9.7f);
                CristalRio(9.7f,cafe,4.61f,2.88f,4,1,.18f);
                Quad(0xDEBD8E,P(6.76f,cafe+2.57f,2.39f),P(6.76f,cafe+3.25f,.19f),
                    P(12.24f,cafe+3.25f,.19f),P(12.24f,cafe+2.57f,2.39f),Cloth);
                Box(ArenaBanus,9.5f,cafe+2.4f,2.41f,5.48f,.17f,.076f,Cloth);
                for(int s=-1;s<=1;s+=2)
                    Pipe(Ivory,P(9.5f+s*2.52f,cafe+2.2f,.25f),P(9.5f+s*2.52f,cafe+2.51f,2.32f),.036f);
                float cartel=Piso(-10.3f);
                Box(Burdeos,-10.3f,cartel+.74f,.182f,3.5f,1.89f,.13f,Metal);
                Face(0x434044,-10.3f,cartel+.81f,.201f,3.34f,1.72f,Pane);
                Cartela("Ajuntament d'Ibi",-10.3f,cartel+3.02f,.234f,.62f,3.52f,0x956A48,0xEBCD8B);
                Face(Burdeos,-5.24f,Piso(-5.24f)+.32f,.13f,1.72f,1.73f,Slat);
                Face(Burdeos,-7.33f,Piso(-7.33f)+.79f,.13f,.89f,.72f,Slat);
            }else if(codigo=="PPB131"||codigo=="PPB156"){
                CristalRio(0,Piso(0),7.23f,2.81f,6,1,.16f);
                Box(Burdeos,0,2.86f,.29f,7.4f,.24f,.27f);
                Pipe(0xBFB9AF,P(-4,-.54f,.24f),P(-4,h,.24f),.112f);
            }else if(ancho>12){
                int n=ancho>30?5:3;
                for(int j=0;j<n;j++){
                    float x=Eje((j+.5f)/n);
                    Face(0x635653,x,h-1.42f,.113f,ancho/n-.66f,.66f,Slat);
                    if(j==0||j==n-1){
                        Face(0x584447,x,Piso(x),.15f,4.84f,2.94f,Slat);
                        Box(Burdeos,x,Piso(x)+2.92f,.27f,5,.18f,.22f);
                    }
                }
            }
        }

        void Polivalente(string codigo,float h)
        {
            Box(OcreSocial,0,-1.7f,.06f,ancho,h+1.7f,.073f,Revestimiento);
            Box(ArenaBanus,0,-1.61f,.104f,ancho,2.25f,.11f,Marble);
            Box(Ivory,0,h-.27f,.34f,ancho,.25f,.36f);
            if(ancho<4)return;
            bool calle=codigo=="PPB194",norte=codigo=="PPB186",patio=codigo=="PPB202";
            int n=calle?10:patio?8:norte?6:3;
            float puerta=patio?Eje(.56f):0;
            for(int j=0;j<n;j++){
                float x=Eje((j+.5f)/n),b=calle?2.54f:1.55f;
                if(norte&&j<3)continue;
                for(int piso=0;piso<2;piso++){
                    if((patio||norte)&&piso==0&&Abs(x-puerta)<2.1f)continue;
                    float a=calle&&piso==0?1.18f:1.97f;
                    float y=piso==0?Piso(x)+.79f:h-3.26f;
                    Box(Ivory,x,y-.14f,calle&&piso==0?.089f:.177f,b+.34f,a+.28f,.08f);
                    if(calle&&piso==0)VentanaSalut(x,y,b,a);
                    else{
                        Face(0x5C5751,x,y,.191f,b,a,Pane);
                        Box(Ivory,x,y,.224f,.083f,a,.05f);
                        Face(0xEAE5DC,x,y+a*.43f,.236f,b,a*.57f,Slat);
                    }
                }
                if(patio&&(j==2||j==4||j==5)){
                    Box(0xD0CAC1,x+.73f,h-3.98f,.54f,.91f,.64f,.43f,Metal);
                    Face(0x7C7A76,x+.73f,h-3.9f,.56f,.62f,.47f,Slat);
                }
                if(j%3==1)Pipe(0xD69D4B,P(x+b*.62f,-.5f,.16f),P(x+b*.62f,h,.16f),.074f);
            }
            if(!patio&&!norte)return;
            float p=Piso(puerta);
            Box(Ivory,puerta,p,.191f,2.63f,2.76f,.14f);
            for(int j=-1;j<=1;j+=2)
                for(int i=0;i<5;i++)
                    Face(0x414D4D,puerta+j*.61f,p+.17f+i*.51f,.217f,1.11f,.407f,Pane);
            Box(Ivory,puerta,p+2.66f,.29f,2.62f,.143f,.2f);
            Face(0xB74C38,puerta-1.69f,p+1.63f,.143f,.34f,.33f);
            Face(0xEBE3C5,puerta-1.69f,p+.81f,.144f,.5f,.64f);
            for(int i=0;i<5;i++)Face(0x99624C,puerta-1.69f,p+1.29f-i*.073f,.15f,.38f,.026f);
            for(int i=0;i<3;i++)
                Face(0x765530,0,h-3.49f-.055f*i,.27f,ancho,.036f);
            Box(Ivory,puerta,p+2.94f,2.05f,5.69f,.34f,2.08f);
            if(norte){
                // Faldones sobre la planta principal, dejando libre el ala de JC52.
                Vector3 V(float x,float z,float y)=>new Vector3(x,o.y+h+y,z);
                var a0=V(61.89f,258.53f,.12f);var b0=V(83.46f,251.09f,.12f);
                var c0=V(105.86f,285.06f,.12f);var d0=V(72.87f,291.52f,.12f);
                var l=V(87.21f,286.72f,.12f);
                var cima=V(75.31f,260.5f,2.44f);var fin=V(83.5f,282.7f,2.44f);
                Quad(0xB07959,a0,d0,fin,cima,16);
                Quad(0xBD8767,b0,a0,cima,b0,16);
                Quad(0xC08E6B,c0,b0,cima,fin,16);
                Quad(0xB78364,d0,l,fin,d0,16);
                Quad(0xB78364,l,c0,fin,l,16);
                Pipe(0xDFB28E,cima,fin,.136f);
                for(int i=0;i<32;i++){
                    float a=PI*i/16,b=PI*(i+1)/16;
                    Vector3 Centro(float t)=>P(6.13f+3.46f*Cos(t),2.33f+3.4f*Sin(t),.195f);
                    var c=P(6.13f,2.33f,.195f);
                    Quad(0x915B46,c,Centro(b),Centro(a),c);
                }
                CristalRio(puerta,p+3.32f,2.19f,h-3.47f,3,8,.18f);
                Cartela("CENTRE SOCIAL",6.13f,3.27f,.23f,.58f,5.16f,0x915B46,Ivory);
                Cartela("CARME GARRIGÓS",6.13f,2.52f,.23f,.88f,5.16f,0x915B46,0xF6CE76);
            }else{
                for(int s=-1;s<=1;s+=2)
                    Pipe(OcreSocial,P(puerta+s*2.35f,-.5f,1.64f),P(puerta+s*2.35f,p+3,1.64f),.19f);
                for(int i=0;i<12;i++){
                    Vector3 Borde(int j)=>P(puerta+2.84f*Cos(j*PI/12),p+3.28f,2+1.33f*Sin(j*PI/12));
                    var a=Borde(i);var b=Borde(i+1);
                    Quad(Ivory,a,b,b-U*.34f,a-U*.34f);
                    Quad(Ivory,P(puerta,p+3.28f,2),a,b,P(puerta,p+3.28f,2));
                }
            }
        }
        // Planta común para el dibujo y los obstáculos exportados a las salas.
        internal static void ObstaculosBanus(BakedTown art,System.Collections.Generic.List<Mesh> propios)
        {
            var ciudad=art.transform;
            // Despejar los ejes de la puerta, el paso de Pocotu y la plaza.
            LesHortes.MoverPies(art,propios,"Banus",new Bounds(new Vector3(49,-8,220),new Vector3(75,38,77)),
                new (float,float,float,float)[]{
                    (60.54f,201.08f,54.1f,188.5f),
                    (71.44f,229.89f,59,249),
                    (25.52f,199.7f,23,197),
                    (26.13f,208.4f,30,225.7f)
                });
            var grupo=Studio.Group(ciudad,"Banús · mobiliario");
            void Caja(float x,float z,float b,float a,float d,float giro=0){
                var t=Studio.Group(grupo,"Mobiliario");
                t.SetPositionAndRotation(PlazaSolids.Pie(x,z)+Vector3.up*(a/2),Quaternion.Euler(0,giro,0));
                t.gameObject.AddComponent<BoxCollider>().size=new Vector3(b,a,d);
            }
            foreach(var p in Pinos)Caja(p.x,p.y,.49f,6,.49f);
            foreach(var p in MesasBanus)Caja(p.x,p.y,1.14f,.83f,1.14f);
            Caja(20,216,7.35f,2.1f,2.27f,31);
            Caja(53,235,5.6f,1.65f,1.16f,18);
            Caja(57,232,1.18f,1.65f,3.8f,18);
            foreach(var (a,b,_) in Bordes){
                Vector2 v=b-a,c=(a+b)*.5f;
                Caja(c.x,c.y,v.magnitude,1.05f,.19f,-Atan2(v.y,v.x)*Rad2Deg);
            }
            Physics.SyncTransforms();
        }

        static readonly Vector2[] Pinos={new(63,238),new(66,241),new(60,243),new(65,235),new(58,247)};
        static readonly Vector2[] MesasBanus={new(8,212),new(11,209),new(14,206),new(7,218),new(8,222)};
        static readonly (Vector2 a,Vector2 b,bool ondas)[] Bordes={
            (new(20,195),new(24,199),false),(new(30,206),new(33,215),false),
            (new(34,220),new(36,226),false),(new(50,227),new(61,225),true),
            (new(62,225),new(65,230),true),(new(68,235),new(76,247),true),
            (new(48,232),new(53,247),false),
            (new(55,258),new(59,270),false),(new(61,276),new(66,290),false)
        };

        void RejaBanus(Vector2 a,Vector2 b,bool ondas)
        {
            var v=(b-a).normalized;
            o=PlazaSolids.Pie(a.x,a.y);r=new Vector3(v.x,0,v.y);f=Vector3.Cross(U,r);
            int n=CeilToInt((b-a).magnitude/.17f);
            float paso=(b-a).magnitude/n;
            for(int i=0;i<n;i++){
                float x=i*paso,u=x+paso,y=Piso(x,0),w=Piso(u,0);
                if(ondas){
                    BloqueHortes(Ivory,x+paso/2,y-.19f,0,paso+.003f,1.12f,.29f);
                    for(int j=0;j<2;j++){
                        float Onda(float t)=>.45f+.21f*Sin(t*2.35f+j*PI);
                        Stroke(j==0?0x284482:0x5495B1,x,y+Onda(x),u,w+Onda(u),.16f,.12f,Marble);
                    }
                }else{
                    BloqueHortes(Dark,x,y-.07f,0,.033f,1.12f,.036f,Metal);
                    for(int j=0;j<4;j++)Stroke(Dark,x,y+.31f+j*.24f,u,w+.31f+j*.24f,.015f,.039f,Metal);
                }
            }
        }

        void FarolBanus(float x,float z)
        {
            BaseHortes(PlazaSolids.Pie(x,z),0);
            Pipe(Dark,o,P(0,3.45f,0),.071f);
            Pipe(Dark,o,P(0,.61f,0),.14f);
            for(int i=-1;i<=1;i++){
                float h=i==0?3.77f:3.47f;
                Pipe(Dark,P(0,3,0),P(i*.51f,h,0),.046f);
                Vector3 Globo(int j,int k){
                    float radio=.223f*Sin(PI*k/6);
                    return P(i*.51f+radio*Cos(j*PI/6),h+.26f-.26f*Cos(PI*k/6),radio*Sin(j*PI/6));
                }
                for(int j=0;j<12;j++)for(int k=0;k<6;k++)
                    Quad(0xEFD9AC,Globo(j,k),Globo(j+1,k),Globo(j+1,k+1),Globo(j,k+1),Warm);
                Pipe(Dark,P(i*.51f,h+.46f,0),P(i*.51f,h+.59f,0),.088f);
            }
        }

        void PlazaBanus()
        {
            // Las bandas de piedra se cortan en la diagonal de Sant Roc.
            BaseHortes(PlazaSolids.Pie(0,0),0);
            Vector3 Loseta(int x,int z){
                float iz=Max(1.3f,18-(z-193)*.87f,1.3f+(z-212)*.22f);
                float de=Min(18+(z-191)*.94f,25+(z-193)*.31f);
                return PlazaSolids.Pie(Clamp(x,iz,de),z)+U*.057f;
            }
            for(int z=193;z<233;z++){
                for(int x=1;x<38;x++){
                    var a=Loseta(x,z);var b=Loseta(x,z+1);
                    var c=Loseta(x+1,z+1);var d=Loseta(x+1,z);
                    if(a.x==d.x&&b.x==c.x)continue;
                    bool franja=x%6<2||z%6<2;
                    int color=franja?0xC79E88:((x+z)%3==0?0xD5C9B6:0xE2D9CB);
                    if(a.x==d.x)Quad(color,a,b,c,a,Marble);
                    else Quad(color,d,a,b,c,Marble);
                }
            }
            foreach(var (a,b,ondas) in Bordes)if(a.x<40)RejaBanus(a,b,ondas);
            FarolBanus(31,215.6f);FarolBanus(12,224);FarolBanus(60,197);FarolBanus(71,214);
            foreach(var p in MesasBanus){
                BaseHortes(PlazaSolids.Pie(p.x,p.y),-42);
                Pipe(Dark,o,P(0,2.97f,0),.043f);
                BloqueHortes(Ivory,0,.76f,0,1.15f,.08f,1.15f);
                for(int i=0;i<8;i++){
                    Vector3 Borde(int k)=>P(1.67f*Cos(k*PI/4),2.48f,1.67f*Sin(k*PI/4));
                    var a=Borde(i);var b=Borde(i+1);var c=P(0,3,0);
                    Quad(Ivory,c,a,b,c,Cloth);Quad(ArenaBanus,c,b,a,c,Cloth);
                    Quad(Ivory,a,a-U*.14f,b-U*.14f,b,Cloth);
                }
                foreach(int s in new[]{-1,1}){
                    BloqueHortes(Dark,s*.89f,.46f,0,.49f,.07f,.48f);
                    BloqueHortes(Dark,s*1.1f,.5f,0,.055f,.45f,.48f);
                    foreach(float d in new[]{-.21f,.21f})
                        BloqueHortes(Dark,s*.89f,0,d,.36f,.51f,.041f);
                }
            }
            // Carro de juego con dos ruedas caladas y escalera de madera.
            BaseHortes(PlazaSolids.Pie(20,216),31);
            PisoHortes(0x86524B,0,0,10,5.1f,.09f);
            BloqueHortes(0x824A2B,0,.83f,0,4,.22f,2.02f,Wood);
            for(int s=-1;s<=1;s+=2){
                BloqueHortes(0x79A54B,0,1.02f,s*.98f,4.12f,.81f,.13f);
                BloqueHortes(Ivory,0,1.82f,s*.98f,4.06f,.89f,.13f);
                for(int j=-1;j<=1;j+=2){
                    Vector3 Llanta(int i)=>P(j*1.23f+.82f*Cos(i*PI/9),.94f+.82f*Sin(i*PI/9),s*1.12f);
                    for(int k=0;k<18;k++){
                        Pipe(0xE5A039,Llanta(k),Llanta(k+1),.115f);
                        if(k%3==0)Pipe(0xE5A039,P(j*1.23f,.94f,s*1.12f),Llanta(k),.073f);
                    }
                }
                Pipe(0x7B4326,P(1.91f,1.77f,s*.69f),P(3.83f,.79f,s*.69f),.081f);
                Pipe(0xEB9931,P(-2,1.18f,s*.51f),P(-3.87f,.3f,s*.51f),.12f);
            }
            for(int i=0;i<6;i++)BloqueHortes(0x875233,2.13f+i*.31f,.92f-i*.154f,0,.32f,.11f,1.37f,Wood);
            Quad(0xECA135,P(-3.9f,.22f,-.5f),P(-2,1.04f,-.5f),P(-2,1.04f,.5f),P(-3.9f,.22f,.5f));
            // Pasos de cebra en la conexión con Ferran y en Doctor Ochoa.
            BaseHortes(PlazaSolids.Pie(33,203),-72);
            for(int i=-4;i<=4;i++)PisoHortes(Ivory,0,i*.87f,3.34f,.42f,.061f);
            BaseHortes(PlazaSolids.Pie(-27,115),-90);
            for(int i=-2;i<=2;i++)PisoHortes(Ivory,0,i*.81f,2.31f,.4f,.058f);
        }
        // Dos faldones de chapa y el campo fotovoltaico sobre la nave.
        void CubiertaMercat(float h)
        {
            Vector3 V(float x,float z,float y)=>new Vector3(x,o.y+h+y,z);
            var a=V(58.83f,174.78f,.11f);var b=V(78.79f,161.58f,.11f);
            var c=V(109.41f,207.87f,.11f);var d=V(89.46f,221.07f,.11f);
            var p=Vector3.Lerp(a,b,.5f)+U*2.15f;var q=Vector3.Lerp(d,c,.5f)+U*2.15f;
            Quad(0xAB5549,a,d,q,p,Metal);Quad(0xA85149,p,q,c,b,Metal);
            Quad(Burdeos,a,p,b,a);Quad(Burdeos,c,q,d,c);
            for(int i=1;i<34;i++){
                float t=i/34f;
                Pipe(0x934740,Vector3.Lerp(a,d,t),Vector3.Lerp(p,q,t),.039f,4);
                Pipe(0x934740,Vector3.Lerp(p,q,t),Vector3.Lerp(b,c,t),.039f,4);
            }
            Vector3 Panel(float s,float t)=>Vector3.Lerp(Vector3.Lerp(p,q,t),Vector3.Lerp(b,c,t),s)+U*.096f;
            for(int i=0;i<8;i++)for(int j=0;j<4;j++){
                float s=.04f+j*.124f,t=.41f+i*.019f;
                Quad(0x35445B,Panel(s,t),Panel(s,t+.018f),Panel(s+.118f,t+.018f),Panel(s+.118f,t),Metal);
            }
        }

        void PatioSocial()
        {
            // Murete y barandilla paralelos a Doctor Ferran, con dos pasos.
            foreach(var (a,b,ondas) in Bordes)
                if(a.x>40)RejaBanus(a,b,ondas);
            BaseHortes(PlazaSolids.Pie(60,273),18);
            PisoHortes(0xCBAC94,0,0,10,31,.062f,Marble);
            BaseHortes(PlazaSolids.Pie(73,251),19);
            PisoHortes(0xCEAC91,0,0,21,6,.059f,Marble);
        }
        void ParquePocotu()
        {
            PatioSocial();
            BaseHortes(PlazaSolids.Pie(56,237),18);
            PisoHortes(0xBEAC92,0,0,16,20,.055f);
            PisoHortes(0xCEBFAB,11,3,6,16,.059f);
            PisoHortes(0x4D7988,0,-1.7f,12,12,.079f);
            for(int i=0;i<Pinos.Length;i++){
                var p=Pinos[i];
                BaseHortes(PlazaSolids.Pie(p.x,p.y),i*42);
                Pipe(0x765540,o,P(.41f,7,0),.24f);
                for(int j=0;j<6;j++){
                    var punta=P(.41f+2.18f*Cos(j*PI/3),6.31f+.3f*j,2.18f*Sin(j*PI/3));
                    Pipe(0x765540,P(.32f,4.7f,0),punta+U,.098f);
                    MasaE(punta,2.84f,3.54f,2.77f,j%2==0?0x48642B:0x546F34,i+j,true);
                }
            }
            BaseHortes(PlazaSolids.Pie(53,235),18);
            BloqueHortes(0xAC673D,0,1.27f,0,1.48f,.16f,1.31f);
            for(int s=-1;s<=1;s+=2){
                for(int j=-1;j<=1;j+=2)Pipe(0x496488,P(j*.63f,0,s*.58f),P(j*.63f,2.65f,s*.58f),.057f);
                Pipe(0xC34532,P(.68f,1.48f,s*.52f),P(2.83f,.32f,s*.52f),.123f);
                Pipe(0xEDAD42,P(-.67f,1.62f,s*.51f),P(-2.61f,.13f,s*.51f),.074f);
                var a=P(0,3.11f,-.89f);var b=P(.96f*s,2.58f,-.89f);
                if(s<0)(a,b)=(b,a);
                Quad(0xE2A036,a,b,b+f*1.78f,a+f*1.78f);
            }
            Quad(0xE8503C,P(.68f,1.38f,-.51f),P(2.81f,.23f,-.51f),P(2.81f,.23f,.51f),P(.68f,1.38f,.51f));
            for(int i=0;i<6;i++)BloqueHortes(0x5274A2,-2.36f+i*.29f,.22f+i*.186f,0,.32f,.11f,1);
            BaseHortes(PlazaSolids.Pie(57,232),18);
            Pipe(0x467CA6,P(0,2.53f,-1.89f),P(0,2.53f,1.89f),.084f);
            foreach(int s in new[]{-1,1}){
                foreach(int j in new[]{-1,1}){
                    Pipe(0x467CA6,P(.75f*j,0,1.84f*s),P(0,2.53f,1.84f*s),.061f);
                    Pipe(Dark,P(0,.52f,.83f*s+j*.29f),P(0,2.51f,.83f*s+j*.29f),.017f);
                }
                BloqueHortes(0xDA783A,0,.49f,.83f*s,.38f,.09f,.64f);
            }
        }
    }
}
