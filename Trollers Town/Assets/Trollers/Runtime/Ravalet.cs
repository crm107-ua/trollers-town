using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // Emisores de la malla original. Están desplazados 91 cm respecto al pie.
        static readonly Vector2[] lucesAntiguas={
            new(40.18f,172.88f),new(45.41f,143.34f),new(57.45f,115.29f),new(60.08f,84.97f),
            new(67.68f,55.95f),new(74.77f,26.85f),new(111.33f,-26.65f),new(132.72f,-47.68f),
            new(154.11f,-68.72f),new(175.5f,-89.75f),new(196.89f,-110.79f),new(212.3f,-136.82f),
            new(90.57f,-.21f),new(204.69f,-113.56f),new(217.25f,-154),new(189.1f,-165.07f)
        };
        static readonly Vector2[] columnas={
            PieBanco,PieConstitucio(153,1),PieConstitucio(142,1),PieConstitucio(123,-1),PieConstitucio(116,1),
            PieConstitucio(102,-1),PieConstitucio(90,1),PieConstitucio(73,-1),PieConstitucio(44,1),
            PieConstitucio(29,-1),PieConstitucio(20,1),PieConstitucio(4,1),
            new(212.1f,-153.1f),new(226.2f,-162.6f),new(190.2f,-157.9f),new(232.5f,-148)
        };
        static readonly Vector2[] bolardos={
            new(203.2f,-117.8f),new(205.55f,-122.48f),new(205.3f,-127.6f),new(207,-132),
            new(208.6f,-136.8f),new(210.2f,-141.6f),new(211.8f,-146.5f),new(213.1f,-150.7f),
            new(209.1f,-127.4f),new(211.6f,-134.5f),new(214.1f,-142),new(216.5f,-149.5f)
        };
        internal static void ReplantearRavalet(BakedTown art,List<Mesh> propios)
        {
            var zona=new Bounds(new Vector3(139,4,0),new Vector3(219,70,366));
            LesHortes.MoverPies(art,propios,"Ravalet",zona,new (float,float,float,float)[]{
                (77.62f,11.08f,184,-161.6f),(53.88f,105.06f,192,-159.7f),
                (44.42f,139.55f,198,-157.9f),(40.85f,163.86f,206,-154.8f),
                (162.87f,-77.4f,196,-169.4f),(96.98f,-11.29f,202,-168),
                (49.18f,136.75f,187,-161),(166.16f,-79.29f,209,-166.4f),
                (231.84f,-155.14f,235,-149.5f)
            },buscarTrasPiezasDesconocidas:true);
            var grupo=Studio.Group(art.transform,"Ravalet · mobiliario");
            var hitos=new List<Vector2>(bolardos);
            hitos.AddRange(HitosGuillem());
            var luces=SustituirColumnas(art,propios,zona,grupo,"Ravalet",lucesAntiguas,columnas,hitos.ToArray());
            foreach(int s in new[]{-1,1}){
                var t=Studio.Group(grupo,"Terraza");
                t.SetPositionAndRotation(CentroTerraza(s)+U*.5f,Quaternion.Euler(0,-15,0));
                t.gameObject.AddComponent<BoxCollider>().size=new Vector3(8,1,2);
            }
            // Los brazos de pared sustituyen a los postes a lo largo de la subida.
            foreach(var p in new Vector2[]{new(94,-11),new(117,-33),new(136,-53),new(156,-75),
                new(166,-84),new(177,-96),new(194,-114),new(206,-131),new(210,-143)})
                luces.Add(PlazaSolids.Pie(p.x,p.y)+U*3.54f);
            art.lamps=luces.ToArray();
        }

        static List<Vector3> SustituirColumnas(BakedTown art,List<Mesh> propios,Bounds zona,Transform grupo,
            string nombre,Vector2[] antiguas,Vector2[] nuevas,Vector2[] hitos)
        {
            // Sustituir solo las columnas identificadas y sus cajas de luz.
            bool Cerca(Vector3 p,float radio){
                if(!zona.Contains(p))return false;
                var q=new Vector2(p.x,p.z);
                foreach(var a in antiguas)if((a-q).sqrMagnitude<radio*radio)return true;
                return false;
            }
            var pies=new List<Vector3>();
            foreach(var mf in art.GetComponentsInChildren<MeshFilter>(true)){
                var src=mf.sharedMesh;
                if(!src||!src.isReadable||mf.gameObject.layer==8||!zona.Intersects(src.bounds))continue;
                int id=src.name.EndsWith("[0]")?0:src.name.EndsWith("[1]")?1:-1;
                if(id<0||src.vertexCount%4!=0)continue;
                var uv=src.uv;
                if(uv.Length!=src.vertexCount||System.Array.Exists(uv,t=>t.y>=.5f))continue;
                var v=src.vertices;
                bool cambio=false;
                for(int i=0;i+24<=v.Length;){
                    int n=Town.CotaCasco.Pieza(id,v,uv,i,out var pie);
                    if(n==0||i+n>v.Length){i+=4;continue;}
                    if((id==0&&n==168&&Cerca(pie,1.01f))||(id==1&&n==24&&Cerca(pie,.09f))){
                        if(id==0)pies.Add(pie);
                        for(int k=i;k<i+n;k++)v[k]=pie;
                        cambio=true;
                    }
                    i+=n;
                }
                if(!cambio)continue;
                var m=Object.Instantiate(src);m.name=src.name;m.vertices=v;m.RecalculateBounds();
                propios.Add(m);mf.sharedMesh=m;
            }
            foreach(var caja in art.GetComponentsInChildren<BoxCollider>(true)){
                var p=caja.transform.position;
                if(pies.Exists(q=>Abs(q.x-p.x)<.035f&&Abs(q.z-p.z)<.035f))caja.enabled=false;
            }
            Debug.Log($"[TT] {nombre} · {pies.Count} columnas sustituidas");
            var luces=new List<Vector3>(art.lamps);
            luces.RemoveAll(p=>Cerca(p,.07f));
            void Caja(Vector2 p,float h,float b){
                var t=Studio.Group(grupo,"Mobiliario");
                t.position=PlazaSolids.Pie(p.x,p.y)+U*(h/2);
                t.gameObject.AddComponent<BoxCollider>().size=new Vector3(b,h,b);
            }
            foreach(var p in nuevas){
                luces.Add(PlazaSolids.Pie(p.x,p.y)+U*3.47f);
                Caja(p,3.55f,.19f);
            }
            foreach(var p in hitos)Caja(p,.81f,.12f);
            return luces;
        }

        void MobiliarioEres(Vector2[] hitos,Vector2[] nuevas)
        {
            foreach(var p in hitos){
                var pie=PlazaSolids.Pie(p.x,p.y);
                Pipe(Iron,pie,pie+U*.84f,.064f);
                Pipe(Stone,pie+U*.66f,pie+U*.71f,.067f);
            }
            foreach(var p in nuevas){
                var pie=PlazaSolids.Pie(p.x,p.y);
                Pipe(Iron,pie,pie+U*.32f,.145f);
                Pipe(Iron,pie+U*.31f,pie+U*.69f,.105f);
                Pipe(Iron,pie+U*.68f,pie+U*3.23f,.053f);
                for(int i=0;i<12;i++){
                    Vector3 V(int j,float a,float radio)=>pie+new Vector3(Cos(j*PI/6)*radio,a,Sin(j*PI/6)*radio);
                    Quad(0xE6DFCD,V(i,3.2f,.068f),V(i,3.65f,.34f),V(i+1,3.65f,.34f),V(i+1,3.2f,.068f),14);
                    Pipe(Iron,V(i,3.65f,.34f),V(i+1,3.65f,.34f),.032f,4);
                }
            }
        }

        static Vector3 CentroTerraza(int s)=>PlazaSolids.Pie(229-s*.91f,-155.7f+s*3.54f);

        void AlzadoRavalet(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            void Rotulo(string texto,float t,float b,int fondo,int tinta){
                float x=Eje(t);
                Cartela(texto,x,Piso(x)+3.09f,.39f,.48f,b,fondo,tinta);
            }
            switch(c){
                case "PPRV6":Rotulo("ÍTACA INMOBILIARIA",.5f,4.14f,0x293660,Ivory);break;
                case "PPRV12":Rotulo("ÍTACA",.23f,3.26f,0x33394E,Ivory);break;
                case "PPRV33":Rotulo("The Ravalet, 52",.627f,2.52f,0x402C21,Ivory);break;
                case "PPRV47":Rotulo("Paco Crespo",.244f,2.55f,0xAB4F48,Ivory);break;
                case "PPRV82":Rotulo("Miralles",.5f,2.42f,Ivory,0xA72138);break;
                case "PPRV86":Rotulo("Miralles",.845f,3.28f,Ivory,0xA72138);break;
                case "PPRV91":Rotulo("Miralles",.84f,3.36f,Ivory,0xA72138);break;
                case "PPRV90":Rotulo("CUATRE",.49f,2.79f,0x962940,Ivory);break;
            }
            if(casa.number.Length>0)Rotulo(casa.number,casa.entry[0].x,.46f,Stone,Dark);
            if(c=="PPRV17"){
                // Portadas de madera bajo los arcos de la casa crema.
                foreach(var hueco in casa.entry){
                    float x=Eje(hueco.x),y=Piso(x)+2.71f;
                    Vector3 Arco(int j,float d)=>P(x+Cos(j*PI/16)*d,y+Sin(j*PI/16)*d*.32f,.242f);
                    for(int i=0;i<16;i++)Quad(Stone,Arco(i,1.42f),Arco(i,1.56f),Arco(i+1,1.56f),Arco(i+1,1.42f),Marble);
                }
            }
            if(c=="PPRV19"){
                Face(0xDBBD88,0,-1,.29f,ancho,top+.95f,Revestimiento);
                Face(0x99928B,0,-1,.30f,ancho,1.86f,Marble);
                foreach(var puerta in casa.entry){
                    float x=Eje(puerta.x);
                    Face(0x6E6864,x,Piso(x)+.09f,.318f,puerta.width,2.47f,Slat);
                }
            }
            if(casa.rows=="local")return;
            int n=casa.axes.Length,pisos=casa.rows.Split(' ').Length;
            float inicio=3.31f+Max(0,Max(Piso(-ancho/2),Piso(ancho/2))),h=(top-inicio-.18f)/pisos;
            bool miralles=c is "PPRV82" or "PPRV86" or "PPRV91";
            int tono=Pigmento(casa.paint);
            if(c=="PPRV23")for(int i=0;i<5;i++){
                float x=Eje(.08f+i*.182f);
                Pipe(Stone,P(x,Piso(x,1),1),P(x,inicio,1),.17f,10);
            }
            if(c=="PPRV48"){
                float x=Eje(.48f);
                Box(Stone,x,3.98f,.39f,.94f,1.32f,.38f,Marble);
                Face(0xB78F6D,x,4.07f,.41f,.76f,1.11f,Tile);
                Box(0x9F573A,x,5.3f,.53f,1.16f,.12f,.54f);
            }
            if(c=="PPRV70"){
                for(int j=4;j<8;j++){
                    float x=Eje(casa.entry[j].x);
                    for(int i=0;i<10;i++)Box(0x716C68,x,Piso(x)+.9f+i*.151f,.244f,1.46f,.082f,.107f,Metal);
                }
            }
            if(c=="PPRV98"){
                BarandaBanus(0,top,ancho-.18f,.04f,Ivory);
                for(int i=-1;i<=1;i++)Box(Ivory,i*2.7f,top-.12f,-.46f,.13f,2.18f,.13f);
                Box(Ivory,0,top+2,-.44f,5.6f,.14f,.16f);
                Box(Ivory,0,top+2,-2.61f,5.6f,.14f,.16f);
                for(int i=-5;i<=5;i++)Box(Ivory,i*.54f,top+2.12f,-.31f,.09f,.12f,2.58f);
                for(int i=-1;i<=1;i+=2)Box(Ivory,i*2.7f,top-.12f,-2.62f,.13f,2.18f,.13f);
            }
            if(c=="PPRV100"){
                BarandaBanus(0,top,ancho-.18f,.04f,Iron);
                Box(0xD78667,0,top-.36f,.81f,ancho,.14f,.83f,Cloth);
                Box(0x57443B,Eje(.75f),inicio-.63f,.25f,3.54f,.41f,.25f,Slat);
            }
            for(int k=0;k<pisos;k++){
                float y=inicio+k*h;
                bool continuo=c is "PPRV100" or "PPRV103"||c=="PPRV98"&&k==0;
                if(continuo){
                    Box(Stone,0,y-.12f,.72f,ancho-.45f,.17f,.74f,Marble);
                    BarandaBanus(0,y+.04f,ancho-.55f,.69f,Iron);
                    if(c=="PPRV103"&&k==0)for(int i=-1;i<=1;i++){
                        Box(0xA85B43,i*.79f,y+.05f,.58f,.67f,.23f,.27f);
                        Box(0x537346,i*.79f,y+.28f,.61f,.69f,.22f,.33f);
                    }
                }
                if(c=="PPRV23"||miralles||c=="PPRV4"||c=="PPRV12")
                    Box(Stone,0,y-.15f,.88f,ancho,.2f,.9f,Marble);
                for(int j=0;j<n;j++){
                    float x=Eje(casa.axes[j]),b=ancho/n;
                    bool galeria=c=="PPRV33"||c=="PPRV82"||c=="PPRV12"&&j==1||c=="PPRV4"&&j!=1||c=="PPRV71";
                    bool balcon=c switch{
                        "PPRV30"=>j==1,
                        "PPRV33"=>false,
                        "PPRV48"=>j!=1,
                        "PPRV17" when k==1=>false,
                        "PPRV70"=>j==3||j==4||j>7&&k==1,
                        "PPRV17"=>k==0,
                        "PPRV35" or "PPRV79"=>k==0&&j==0,
                        "PPRV90" or "PPRV101"=>false,
                        "PPRV98" or "PPRV94"=>k==0,
                        "PPRV103"=>true,
                        "PPRV23" or "PPRV42" or "PPRV49" or "PPRV100"=>true,
                        _=>!miralles&&(j+k)%2==0
                    };
                    float d=galeria?.96f:miralles?.67f:.106f;
                    if(d>.15f)Box(tono,x,y-.08f,d,b-.008f,h,d,Revestimiento);
                    if(c=="PPRV48"&&j==1&&k==0)continue;
                    float anchoHueco=Min(b-.41f,galeria?2.36f:balcon?1.19f:1.55f);
                    float cierre=((j*7+k*3+seed)%9) switch{0=>.97f,1=>.56f,2=>.31f,_=>.035f};
                    if(c=="PPRV100")cierre=k==0?.84f:.95f;
                    if(c=="PPRV101")anchoHueco=Min(b-.41f,2.07f);
                    bool corto=c=="PPRV98"&&k==1;
                    HuecoBanus(x,y+(balcon?.09f:corto?1.09f:.72f),anchoHueco,Min(h-.77f,balcon?2.23f:corto?1.07f:1.48f),d,
                        galeria||miralles||c is "PPRV101" or "PPRV90"?Ivory:Walnut,corto?.83f:cierre);
                    if(c=="PPRV90")for(int i=0;i<3;i++)Box(Iron,x,y+.74f+i*.12f,.24f,anchoHueco,.035f,.09f,Metal);
                    if(c=="PPRV82"){
                        for(int l=0;l<3;l++)Box(0x29544A,x,y+.11f+l*.13f,1.14f,b,.045f,.11f,Metal);
                    }else if(balcon&&!galeria&&!continuo){
                        float w=Min(b-.12f,anchoHueco+.72f);
                        Box(c=="PPRV39"?0x9E4934:Stone,x,y-.12f,.72f,w,.17f,.74f,Marble);
                        BarandaBanus(x,y+.04f,w-.06f,.69f,c=="PPRV23"?Ivory:Iron);
                    }
                    if(c=="PPRV39"&&j==0&&k==0){
                        Box(0x8B503B,x,y+.82f,.83f,1.3f,.21f,.31f);
                        for(int l=-3;l<=3;l++)Box(0x577742,x+l*.17f,y+1,.8f,.164f,.14f+(l&1)*.13f,.24f);
                    }
                    if(c=="PPRV49"&&j==0)BrazoBanus(x,y+h-.83f,b-.06f,0x398D99);
                }
            }
        }

        // La acera y la calzada se recortan en SueloCasco. Sólo la pintura
        // queda por encima de la rasante y se interrumpe en las bocacalles.
        void LineaBorde(Vector2 a,Vector2 b,float ancho,float fin=0,bool izquierda=true)
        {
            var eje=(b-a).normalized;
            var normal=new Vector2(-eje.y,eje.x);
            for(int lado=izquierda?-1:1;lado<=1;lado+=2){
                var d=normal*lado;
                var p=a+d*(ancho*.5f-.15f);
                var q=b+d*((fin>0?fin:ancho)*.5f-.15f);
                rasante.Pavimentar(this,p,q,q+d*.088f,p+d*.088f,.039f,0xDDB453,0);
            }
        }

        void CalleRavalet(System.Action<string,bool,bool> lote)
        {

            CalzadaConstitucio();
            void Paso(float x,float z,float giro,int lado,float ancho=2.6f,float intervalo=.8f){
                BaseHortes(PlazaSolids.Pie(x,z),giro);
                for(int i=-lado;i<=lado;i++)PisoHortes(Ivory,0,i*intervalo,ancho,intervalo*.494f,.057f);
            }

            Paso(82.65f,2.5f,76,3);
            BaseHortes(PlazaSolids.Pie(79.4f,-1.47f),-14);
            Pipe(Iron,P(-1,0,0),P(-1,.8f,0),.052f);
            Pipe(Iron,P(-1,.8f,0),P(1,.8f,0),.052f);
            Pipe(Iron,P(1,0,0),P(1,.8f,0),.052f);
            lote("Constitució · aceras y cruce",true,false);
            LineaBorde(new(94,-6.93f),new(118,-30.8f),5.14f);
            LineaBorde(new(118,-30.8f),new(128,-40.45f),5.14f,5.04f,false);
            LineaBorde(new(132,-44.54f),new(139,-51.7f),5.04f,4.95f);
            LineaBorde(new(139,-51.7f),new(161,-75.37f),4.95f,5.05f);
            LineaBorde(new(167,-81.7f),new(195,-110.72f),5.05f,5.14f);
            BaseHortes(PlazaSolids.Pie(93,-5.95f),45);
            PisoHortes(0x47423F,0,0,.24f,5.08f,.048f,Metal);
            for(int i=-31;i<=31;i++)PisoHortes(0x938B7E,0,i*.08f,.21f,.028f,.055f,Metal);
            for(int j=0;j<10;j++){
                float x=8+j*1.52f;
                PisoHortes(Ivory,x,-1.71f,.083f,1.46f,.047f);
                PisoHortes(Ivory,x,-1,.49f,.077f,.047f);
            }
            Paso(192.5f,-108,46,3);
            lote("Ravalet · aceras y motos",true,false);
            Paso(203.8f,-110.45f,-30,3);
            Paso(215.12f,-150.7f,72,2,2,.68f);
            Paso(218.79f,-164.6f,78.4f,2,2,.78f);
            Paso(211.6f,-159.9f,-14,5);
            Paso(222.5f,-157.3f,-14,5);
            MobiliarioEres(bolardos,columnas);
            for(int s=-1;s<=1;s+=2){
                BaseHortes(CentroTerraza(s),-15);
                Box(Ivory,0,2.32f,1.04f,8.2f,.14f,2.08f,Cloth);
                for(int j=-1;j<2;j++){
                    float x=j*2.57f;
                    Pipe(Iron,P(x,Piso(x,0)-.02f,0),P(x,.78f,0),.064f);
                    Box(Stone,x,.78f,.36f,1.09f,.078f,.72f,Marble);
                }
                for(int lado=-1;lado<=1;lado+=2){
                    for(int j=-2;j<=2;j++){
                        float x=j*2;
                        Pipe(Ivory,P(x,Piso(x,lado),lado),P(x,2.4f,lado),.04f);
                    }
                    // En el lado norte hay listones, en el sur se ve entre los tubos.
                    int barras=s<0?2:5;
                    for(int i=0;i<barras;i++){
                        float y=.1f+i*.76f/(barras-1);
                        Box(Iron,lado*4,y,1,.065f,.052f,2,Metal);
                        Box(Iron,0,y,lado+.03f,8,.052f,.06f,Metal);
                    }
                    if(s<0){
                        for(int i=-24;i<=24;i++)Box(0xB59065,i*.16f,.04f,lado+.019f, .119f,.88f,.038f,Wood);
                        for(int i=-5;i<=5;i++)Box(0xB59065,lado*4,.04f,i*.17f+.06f,.038f,.88f,.12f,Wood);
                        Box(0xB5B4B0,0,2.27f,lado+.05f,8.2f,.15f,.09f,Metal);
                        Box(Ivory,0,2.03f,lado+.03f,8,.25f,.06f,Cloth);
                        for(int i=-19;i<=19;i++)Box(0xDF8B45,i*.2f,2.03f,lado+.034f,.1f,.25f,.068f,Cloth);
                    }else Box(0xE9DABF,0,1.45f,lado+.03f,8,.89f,.06f,Cloth);
                }
            }
            lote("Sant Josep y Les Eres · pasos y luminarias",true,false);
        }
    }
}
