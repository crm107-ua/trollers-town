using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        static readonly Vector2[] emisoresEres={
            new(275.96f,-141.33f),new(247.28f,-150.87f),new(160.16f,-172.98f),new(130.36f,-177.71f),
            new(102.28f,-188.8f),new(230.48f,-98.24f),new(256.28f,-82.92f),new(282.11f,-67.68f),
            new(307.95f,-52.44f),new(332.79f,-35.09f),new(360.94f,-24.71f),new(389.09f,-14.34f),
            new(419.16f,-9.39f),new(447.57f,0.25f),new(474.33f,14.75f),new(275.43f,-136.84f),
            new(668.85f,-141.18f),new(518.87f,-135.03f),new(489.17f,-125.96f),new(458.86f,-132.54f),
            new(429.31f,-122.97f),new(398.94f,-129.46f),new(369.11f,-128.97f),new(340.01f,-130.14f),
            new(309.17f,-129.54f),new(280.4f,-148.9f),new(335.1f,-120.85f),new(397.57f,-119.26f),
            new(397.97f,-89.27f),new(393.23f,-59.2f),new(398.76f,-29.27f),new(399.08f,-8.44f),
        };
        static readonly Vector2[] piesEres={
            new(153,-180.45f),new(247,-156.3f),new(271,-150),
            new(282,-136),new(309,-139),new(337,-133),new(351,-121),
            new(376,-131),new(392,-131),new(403,-120.7f),new(426,-133),
            new(436,-122),new(460,-134),new(488,-135),new(488,-124),
            new(520,-137),new(520,-125),new(550,-138),new(550,-126),
            new(579,-139),new(579,-127),new(608,-140),new(608,-129),
            new(639,-141),new(639,-130),new(670,-142),new(670,-131),
            new(698,-143),new(698,-132),new(340,-31),new(359,-33),
            new(381,-16),new(409,-15),new(430,1.3f),new(451,-1),
            new(468,14),new(487,12),new(393,-55),new(399,-94),
        };
        // Alineación de los dos árboles frente a los garajes.
        static readonly Vector2[] arbolesEres={new(161.2f,-167.1f),new(169.95f,-164.6f),new(230.35f,-149.25f),new(228.9f,-161.55f)};
        static readonly Vector2[] hitosEres={
            new(100,-190),new(100,-186.6f),new(106,-188.3f),new(106,-185),
            new(112,-186.6f),new(112,-183.3f),new(118,-185),new(118,-181.6f),
            new(124,-183.3f),new(124,-180),new(130,-181.7f),new(130,-178.3f),
            new(136,-180),new(136,-176.7f),new(141,-178.6f),new(141,-175.3f),
        };

        internal static void ReplantearEres(BakedTown art,List<Mesh> propios)
        {
            var zona=new Bounds(new Vector3(407,10,-88),new Vector3(654,80,254));
            LesHortes.MoverPies(art,propios,"Sant Josep",zona,new (float,float,float,float)[]{
            (121.43f,-179.21f,144,-180),(316.17f,-48.65f,349,-23),(347.49f,-28.7f,357,-20),(371.48f,-27.28f,369,-16),
            (399.56f,-16.99f,405,-16),(425.74f,-0.77f,422,-1.3f),(454.15f,8.87f,458,10.9f),(484.79f,11.91f,477,8),
            (489.19f,20.75f,486,22),(630.15f,-130.64f,630,-143),(570.15f,-127.86f,571,-142),(510.19f,-125.78f,508,-139),
            (479.79f,-134.53f,475,-138),(450.33f,-123.14f,441,-121),(442.84f,-132.63f,438,-136),(419.87f,-131.45f,420,-119),
            (360.21f,-119.92f,363,-135),(329.26f,-123.35f,321,-137.4f),(302.73f,-140.48f,302,-142),(392.83f,-20.19f,389,-11),
            (399.39f,-50.28f,403,-51),(150.37f,-171.3f,149,-170.65f),(266.92f,-142.33f,264,-152.15f),(261.16f,-148.8f,260,-153),
            (173.906f,-170.165f,174,-175.18f),
            },buscarTrasPiezasDesconocidas:true);
            var grupo=Studio.Group(art.transform,"Les Eres · mobiliario");
            var luces=SustituirColumnas(art,propios,zona,grupo,"Les Eres",emisoresEres,piesEres,hitosEres);
            foreach(var p in new Vector2[]{new(102,-190),new(156,-170),new(235,-95),new(269,-77),
                new(300,-59),new(316,-49),new(324,-136),new(324,-65),new(328,-91),new(333,-114)})
                luces.Add(PlazaSolids.Pie(p.x,p.y)+U*3.55f);
            art.lamps=luces.ToArray();
            var arboles=new List<Vector3>(art.trees);
            foreach(var p in arbolesEres){
                var pie=PlazaSolids.Pie(p.x,p.y);
                arboles.Add(pie);
                var tronco=Studio.Group(grupo,"Árbol de acera");
                tronco.position=pie+U*1.35f;
                tronco.gameObject.AddComponent<BoxCollider>().size=new Vector3(.26f,2.7f,.26f);
            }
            art.trees=arboles.ToArray();
            JardinesEres(grupo,null);
        }

        static bool LadrilloEres(string c)=>c is "PPSE52" or "PPRV30" or "PPSE1" or "PPSE4" or "PPSE7" or "PPSE11" or
            "PPRV100" or "PPRV103" or
            "PPSE40" or "PPSE41" or "PPSE43" or "PPSE44" or "PPSE69" or "PPSE73" or
            "PPSE99" or "PPSE129" or "PPSE130" or "PPSE131";

        // La nave mantiene una sola cubierta. Los antepechos siguen la pendiente por módulos.
        void NaveEres(float top)
        {
            const int n=32;
            float b=ancho/n;
            for(int i=0;i<n;i++){
                float x=Eje((i+.5f)/n),p=Piso(x),cota=Lerp(p,top,.51f);
                Box(0x9E6045,x-b*.5f,p,.144f,.22f,top-p,.15f,Caravista);
                Box(Stone,x,cota,.17f,b,.18f,.18f,Marble);
                for(int k=0;k<2;k++){
                    if(k==0&&i==12)continue;
                    float y=k==0?p+1.04f:cota+.72f,h=Min(2.23f,(k==0?cota:top)-y-.39f);
                    if(h<.5f)continue;
                    Face(Iron,x,y,.125f,b-.36f,h,Metal);
                    Face(k==0?0x505054:0x81919F,x,y+.07f,.14f,b-.52f,h-.14f,Pane);
                    for(int j=-2;j<=2;j++)Face(Iron,x+j*(b-.48f)/6,y,.16f,.053f,h,Metal);
                    Face(Iron,x,y+h*.63f,.17f,b-.42f,.055f,Metal);
                    Box(Stone,x,y-.08f,.21f,b-.3f,.1f,.2f,Marble);
                }
            }
        }

        void AlzadoEres(RegistroIbi.Frente casa,float top)
        {
            string c=casa.code;
            if(c=="PPSE99"){NaveEres(top);return;}
            if(c=="PPSE34")Cartela("PASTELERÍA BLAT I SUCRE",0,3.17f,.68f,.48f,7.8f,0x56372F,Ivory);
            if(casa.number.Length>0){
                float x=Eje(casa.entry[0].x);
                Cartela(casa.number,x,Piso(x)+2.93f,.34f,.32f,.46f,Stone,Dark);
            }
            if(c is "PPSE70" or "PPSE102"){
                int nTiras=CeilToInt(ancho/.24f);
                for(int i=0;i<nTiras;i++){
                    int tono=i%2==0?Ivory:0x694A3B;
                    float x=Eje((i+.5f)/nTiras);
                    Box(tono,x,2.83f,1.31f,ancho/nTiras,.085f,1.3f,Cloth);
                    Face(tono,x,2.63f,1.32f,ancho/nTiras,.21f,Cloth);
                }
            }
            if(casa.rows=="local")return;
            bool corrido=c is "PPSE64" or "PPSE44" or "PPSE56" or "PPSE68" or "PPSE70" or "PPSE102";
            bool plano=c is "PPSE114" or "PPSE118" or "PPSE90" or "PPSE94" or "PPSE95" or "PPSE100" or "PPSE113" or "PPSE132";
            int n=casa.axes.Length,pisos=casa.rows.Split(' ').Length;
            float inicio=3.23f+Max(0,Max(Piso(-ancho/2),Piso(ancho/2))),h=(top-inicio-.25f)/pisos;
            for(int k=0;k<pisos;k++){
                float y=inicio+h*k;
                if(h<1.38f)break;
                if(c=="PPSE64"){
                    Face(0x6C4037,0,y,.077f,ancho-.43f,h-.33f,Wood);
                    Box(Stone,0,y+h-.29f,.85f,ancho,.27f,.86f,Marble);
                }
                if(corrido){
                    Box(Stone,0,y,.82f,ancho-.08f,.14f,.83f,Marble);
                    BarandaBanus(0,y+.14f,ancho-.21f,.79f,Iron);
                }
                for(int j=0;j<n;j++){
                    float x=Eje(casa.axes[j]),b=Min(ancho/n*.58f,plano?1.64f:1.26f);
                    bool vuelo=!plano&&!corrido&&(LadrilloEres(c)||k==0&&j%2==0);
                    float a=Min(h-.52f,plano?1.21f:2.16f);
                    HuecoBanus(x,y+(plano?.87f:.18f),b,a,.137f,Ivory,
                        ((k+j+seed)%5)*.18f);
                    if(vuelo){
                        float w=Min(ancho/n-.21f,b+.49f);
                        Box(Stone,x,y,.53f,w,.13f,.54f,Marble);
                        BarandaBanus(x,y+.13f,w,.51f,Iron);
                    }else if(!plano&&!corrido)Hierro(x,y+.14f,b,.57f,.21f,false);
                    if(k==0&&(c=="PPSE41"&&j<5||c=="PPSE44"&&j>3||c=="PPSE32")){
                        for(int t=0;t<6;t++)
                            Box(0xC68A62,x,y+a+.21f-t*.086f,.26f+t*.135f,b+.34f,.102f,.16f,Cloth);
                        Face(0x9C6047,x,y+a-.39f,.95f,b+.34f,.24f,Cloth);
                    }
                }
            }
        }

        // Tramos separados en los accesos. La malla y los sólidos comparten rasante.
        static readonly (Vector2 a,Vector2 b,bool reja,int color)[] jardinesEres={
            (new(336,-30f),new(352,-24f),true,0xAAA1A1),
            (new(353,-23.6f),new(365,-19f),true,0xAAA1A1),
            (new(370,-17.4f),new(389,-10.3f),true,0xAAA1A1),
            (new(352,-134f),new(365,-133.7f),true,0xD7C2A4),
            (new(374,-133.5f),new(388,-133f),true,0xB37B58),
            (new(400,-133f),new(418,-134f),true,0xC08968),
            (new(425,-134f),new(439,-135f),false,0xE6DDC5),
            (new(490,-138f),new(509,-139f),false,0xEEE4D3),
            (new(557,-140f),new(571,-141f),false,0xC7AB92),
            (new(583,-141f),new(652,-144f),false,0xC7AB92),
            (new(594,-126f),new(625,-127f),true,0xBD8761),
            (new(675,-145f),new(692,-146f),false,0xF0E7D7),
            (new(401,-42f),new(401,-69f),false,0xD2B696),
        };

        static void JardinesEres(Transform grupo,FacadeRelief dibujo)
        {
            foreach(var (a,b,reja,color) in jardinesEres){
                float largo=(b-a).magnitude,giro=-Atan2(b.y-a.y,b.x-a.x)*Rad2Deg;
                int n=CeilToInt(largo/3.3f);
                float w=largo/n;
                for(int i=0;i<n;i++){
                    var p=Vector2.Lerp(a,b,(i+.5f)/n);
                    var pie=PlazaSolids.Pie(p.x,p.y);
                    if(grupo){
                        var t=Studio.Group(grupo,"Tapia");
                        t.SetPositionAndRotation(pie+U*.81f,Quaternion.Euler(0,giro,0));
                        t.gameObject.AddComponent<BoxCollider>().size=new Vector3(w,2.1f,.24f);
                        continue;
                    }
                    dibujo.BaseHortes(pie,giro);
                    float h=reja?.96f:1.86f;
                    dibujo.BloqueHortes(color,0,-.37f,0,w,h+.37f,.24f,Revestimiento);
                    dibujo.BloqueHortes(Stone,0,h,0,w,.09f,.31f,Marble);
                    if(!reja)continue;
                    float x=.5f*w-.16f;
                    dibujo.BloqueHortes(color,x,-.18f,0,.33f,2.16f,.34f,Revestimiento);
                    dibujo.BloqueHortes(Stone,x,1.98f,0,.41f,.12f,.41f,Marble);
                    dibujo.BloqueHortes(Iron,0,1.77f,0,w,.059f,.061f,Metal);
                    for(int j=0;j<16;j++){
                        float s=w*(j/16f-.5f);
                        dibujo.Pipe(Iron,dibujo.P(s,1,0),dibujo.P(s,1.86f,0),.018f,4);
                    }
                }
            }
        }

        void CalleEres(System.Action<string,bool,bool> lote)
        {

            void Paso(float x,float z,float giro,int lado){
                BaseHortes(PlazaSolids.Pie(x,z),giro);
                for(int i=-lado;i<=lado;i++)PisoHortes(Ivory,0,i*.8f,2.7f,.4f,.057f);
            }
            LineaBorde(new(258,-79.2f),new(315,-45.22f),5.06f);
            LineaBorde(new(323,-41.43f),new(348,-32.6f),5.6f);
            Paso(251,-83.3f,-30,3);Paso(323,-41.4f,-21,3);
            Paso(390,-16,-21,4);Paso(490,18,-19,4);
            lote("Sant Josep · aceras",true,true);
            LineaBorde(new(256.3f,-84.7f),new(264.7f,-109),4.57f);
            LineaBorde(new(267,-115),new(274,-137),4.57f);
            LineaBorde(new(396,-19),new(395,-120),5.36f);
            Paso(273,-134,-71,2);Paso(395,-116,90,3);
            lote("Escoleta, Carme y Santiago Rico",true,true);
            Paso(267,-145.6f,-14,5);
            lote("Les Eres · iglesia y terraza",true,true);
            Paso(404,-125.4f,3,5);
            lote("Les Eres · jardines",true,true);
            Paso(488,-130,2,5);
            lote("Les Eres · nave de ladrillo",true,true);
            BaseHortes(PlazaSolids.Pie(587,-133.57f),2.3f);
            for(int i=0;i<34;i++){
                if(i==23||i==24)continue;
                for(int s=-1;s<=1;s+=2)PisoHortes(Ivory,i*3.1f,s*2.83f,1.34f,.09f,.042f);
            }
            Paso(580,-133,2,5);Paso(698,-138,2,5);
            lote("Les Eres · salida este",true,true);
            JardinesEres(null,this);
            lote("Les Eres · jardines y tapias",true,false);
            MobiliarioEres(hitosEres,piesEres);
            foreach(var p in arbolesEres){
                var pie=PlazaSolids.Pie(p.x,p.y);
                Pipe(0x735C47,pie-U*.07f,pie+U*2.7f,.13f,8);
                for(int i=0;i<5;i++){
                    float a=i*1.257f+p.x;
                    var rama=pie+new Vector3(Cos(a)*.67f,2.53f+Sin(3*a)*.28f,Sin(a)*.57f);
                    Pipe(0x705238,pie+U*1.89f,rama+U*.63f,.056f);
                    MasaE(rama,.99f,1.89f,.91f,i%2==0?0x527535:0x62823F,i+17,true);
                }
            }
            lote("Les Eres · farolas y bolardos",true,false);
        }
    }
}
