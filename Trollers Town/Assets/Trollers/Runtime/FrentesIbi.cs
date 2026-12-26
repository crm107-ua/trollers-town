using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    // Frentes medidos en los mismos vértices que el modelo base. Los ejes de
    // ventana siguen el orden de la vista desde la calle, X este y Z sur.
    [Serializable]
    internal sealed class RegistroIbi
    {
        [Serializable] internal sealed class Bajo
        {
            public float x,width;
            public string style;
        }
        [Serializable] internal sealed class Frente
        {
            public string code,paint,@base,rows,number;
            public float ax,az,bx,bz,roof;
            public float[] axes,lamps;
            public Bajo[] entry;
            public Vector3 A=>new Vector3(ax,0,az);
            public Vector3 B=>new Vector3(bx,0,bz);
        }
        public Frente[] frentes;

        // Solo se retira la carpintería previa del paño identificado por sus
        // dos extremos. No se toca el resto del lote ni sus colisionadores.
        public bool Sustituir(Vector3 a,Vector3 b)
        {
            if(FacadeRelief.EnHotel(a,b)||FacadeRelief.EnAyuntamiento(a,b)||FacadeRelief.EnErmita(a,b))return true;
            if(a.x< -820||a.x>850||a.z< -760||a.z>590)return false;
            a.y=b.y=0;
            foreach(var item in frentes)
                if((item.A-a).sqrMagnitude<.0004f&&(item.B-b).sqrMagnitude<.0004f)return true;
            // Las dos medianeras descubiertas del número 9 se quedan sin huecos.
            return Es(a,87.91f,-188.86f)&&Es(b,85.65f,-181.48f) ||
                   Es(a,85.65f,-181.48f)&&Es(b,82.57f,-182.56f);
        }
        static bool Es(Vector3 p,float x,float z)=>Abs(p.x-x)<.012f&&Abs(p.z-z)<.012f;

        // Solo las dos coronaciones identificadas en Catastro. El vértice
        // compartido con un vecino a otra cota conserva la altura del vecino.
        public static bool Solar(Vector3 p)
        {
            if(p.x<71.94f||p.x>87.99f||p.z< -193.6f||p.z> -181.4f)return false;
            bool comun=Es(p,84.63f,-189.90f)||Es(p,82.57f,-182.56f);
            if(Abs(p.y-19.796f)<.012f)return comun||Es(p,74.06f,-193.54f)||Es(p,77,-184.6f)
                ||Es(p,77.95f,-187.22f)||Es(p,71.99f,-188.90f);
            return Abs(p.y-16.808f)<.012f&&(comun||Es(p,87.91f,-188.86f)||Es(p,85.65f,-181.48f));
        }
    }

    internal sealed partial class FacadeRelief
    {
        const byte Revestimiento=18, Caravista=19, Loseta=20;
        Transform raiz;
        float ancho;
        static int Pigmento(string s)=>Convert.ToInt32(s,16);
        IbiGrade rasante;
        internal void PoligonoSuelo(Vector3[] puntos,int n,float h,int tono,byte mat)
        {
            var destino=index;
            int k=pos.Count;
            var color=new Color32((byte)(tono>>16),(byte)(tono>>8),(byte)tono,mat);
            var arriba=Vector3.zero;
            for(int j=2;j<n;j++){
                var cara=Vector3.Cross(puntos[j-1]-puntos[0],puntos[j]-puntos[0]);
                if(Mathf.Abs(cara.y)<1e-8f)continue;
                destino.Add(k);
                destino.Add(k+(cara.y>0?j-1:j));
                destino.Add(k+(cara.y>0?j:j-1));
                arriba+=cara.y>0?cara:-cara;
            }
            if(arriba.y==0)return;
            arriba/=arriba.magnitude;
            for(int j=0;j<n;j++){
                var p=puntos[j];
                pos.Add(p+U*h);normal.Add(arriba);colour.Add(color);
                uv.Add(new Vector2(p.x,p.z)*.25f);
            }
        }

        internal static RegistroIbi Centro(Transform parent, Material material, List<Mesh> owned, List<MeshRenderer> cercanos, IbiGrade terreno, out Material tinta)
        {
            tinta=null;
            var json=Resources.Load<TextAsset>("FrentesIbi");
            if(!json)return null;
            var registro=JsonUtility.FromJson<RegistroIbi>(json.text);
            var avenida=Resources.Load<TextAsset>("FrentesAvenida");
            if(avenida){
                var datos=new List<RegistroIbi.Frente>(registro.frentes);
                datos.AddRange(JsonUtility.FromJson<RegistroIbi>(avenida.text).frentes);
                registro.frentes=datos.ToArray();
            }
            var g=new FacadeRelief{rasante=terreno,raiz=Studio.Group(parent,"Ibi · Conjunto urbano")};
            g.LeerLocales();
            int total=0,vertices=0;
            void Lote(string nombre,bool cercano=true,bool sendero=false)
            {
                if(g.pos.Count==0)return;
                var mesh=new Mesh{name=nombre};
                vertices+=g.pos.Count;
                if(g.pos.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(g.pos);mesh.SetNormals(g.normal);mesh.SetColors(g.colour);
                mesh.SetUVs(0,g.uv);
                mesh.SetTriangles(g.index,0);
                mesh.UploadMeshData(true);
                owned.Add(mesh);
                var go=Studio.Group(g.raiz,nombre).gameObject;
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                var mr=go.AddComponent<MeshRenderer>();
                mr.sharedMaterial=material;
                mr.lightProbeUsage=LightProbeUsage.Off;mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
                if(cercano)cercanos.Add(mr);
                else {
                    // Capa del horizonte sin el recorte de 285 m de los
                    // edificios ni el de 560 m del suelo de WebGL.
                    go.layer=9;
                    var horizonte=new MaterialPropertyBlock();
                    horizonte.SetFloat("_DetailNormalMapScale",3);mr.SetPropertyBlock(horizonte);
                }
                if(sendero){
                    var props=new MaterialPropertyBlock();
                    props.SetFloat("_DetailNormalMapScale",2);mr.SetPropertyBlock(props);
                    mr.shadowCastingMode=ShadowCastingMode.Off;
                }
                g.pos.Clear();g.normal.Clear();g.colour.Clear();g.uv.Clear();g.index.Clear();
            }
            // Un solo atlas compartido. Los paños se agrupan por sector para
            // que mirar a la iglesia no envíe toda la avenida a la GPU.
            for(int zona=0;zona<25;zona++){
                foreach(var frente in registro.frentes){
                    int id=frente.code.StartsWith("PPSE")?18+Mathf.Clamp((int)((frente.ax-90)/93),0,6):
                        frente.code.StartsWith("PPRV")?(frente.ax<146?15:frente.ax<199?16:17):
                        frente.code.StartsWith("PPCT")?(frente.az<85?13:14):
                        frente.code.StartsWith("PPB")?(frente.ax<35?11:12):
                        frente.code.StartsWith("PPH")?10:frente.code.StartsWith("PPSV")?9:frente.code.StartsWith("PPEM")?8:
                        FrenteOeste(frente.code)?(frente.code.StartsWith("PPGL")?5:frente.az< -86?7:6):
                        frente.code.StartsWith("JV")?1:!frente.code.StartsWith("JC")?0:
                        frente.ax<85?2:frente.ax<422?3:4;
                    if(id!=zona)continue;
                    g.Alzado(frente);total+=frente.entry.Length;
                }
                if(zona==0){
                    g.CalzadaCentro(registro);
                    if(g.locales.TryGetValue("HOTEL",out var hotel)&&hotel.tipo=="hotel"&&hotel.modelo=="plata")g.HotelPlata();
                }
                if(zona==1){g.Vilanova();g.AyuntamientoIbi();}
                if(zona==5){Lote("Mossèn Guillem y Sant Vicent");continue;}
                if(zona==6){Lote("Conill sur");continue;}
                if(zona==7){Lote("Conill norte");continue;}
                if(zona==11){
                    Lote("Banús · Sant Roc y viviendas");
                    g.PlazaBanus();
                    Lote("Banús · plaza");
                    continue;
                }
                if(zona>=18){
                    Lote("Sant Josep y Les Eres · sector "+(zona-17));
                    if(zona==18)g.CalleEres(Lote);
                    continue;
                }
                if(zona>=15){
                    Lote(zona==15?"Ravalet · Manuel Soler":zona==16?"Ravalet · subida":"Ravalet · Sant Josep y Les Eres");
                    if(zona==17)g.CalleRavalet(Lote);
                    continue;
                }
                if(zona==13){Lote("Constitució · cabecera y torre");continue;}
                if(zona==14){
                    g.PasoConstitucio();
                    Lote("Constitució · farmacia y banco");
                    continue;
                }
                if(zona==12){
                    Lote("Banús · Waksman y Mercado Central");
                    g.ParquePocotu();
                    Lote("Banús · Pocotú");
                    continue;
                }
                if(zona==10){
                    g.PortalSalut();
                    Lote("Ibi I · ambulatorio y viviendas");
                    g.VerjaHortes();
                    Lote("Les Hortes · verja y luminarias");
                    g.ParqueHortes();
                    Lote("Les Hortes · escenario y pérgola");
                    g.EntornoHortes();
                    Lote("Les Hortes · aparcamientos y juegos");
                    continue;
                }
                if(zona==9){
                    g.PlazaSantVicent();
                    Lote("Sant Vicent · Teatro Río y ermita");
                    continue;
                }
                if(zona==8){
                    Lote("Empedrat · fachadas");
                    new PavimentoCentro(g).Empedrat(registro);
                    Lote("Empedrat · losetas");
                    continue;
                }
                Lote(zona==0?"Iglesia, Corts y Major":zona==1?"Vilanova y les Eres":"Juan Carlos I · "+(zona-1));
            }
            g.AvenidaIbi();Lote("Viales · Juan Carlos I");
            foreach(var zona in AcerasIbi.Leer()){
                foreach(var banda in zona.bandas)g.AceraFoto(banda);
                g.AlcorquesFoto(zona);
                g.AlumbradoFoto(zona.postes);
                Lote("Aceras · "+zona.nombre);
            }
            g.PerfilCerro(-640,-152,148);g.PerfilCerro(232,-430,128);
            g.PinarIbi();g.Ermita(false,false);g.Ermita(true,false);
            Lote("San Miguel y Santa Lucía · siluetas",false);
            foreach(bool lucia in new[]{false,true}){
                g.Ermita(lucia,true);g.SenderosIbi(lucia);
                Lote(lucia?"Santa Lucía · acceso":"San Miguel · acceso",true,true);
            }
            tinta=g.MontarRotulos(owned);
            Debug.Log("[TT] Ibi · "+registro.frentes.Length+" frentes · "+total+" huecos · "+vertices+" vértices en "+(cercanos.Count+1)+" lotes opacos");
            return registro;
        }

        // La Foia se dibuja a 50 m por muestra en el centro. Conservar la
        // forma local debajo de las ermitas cuando se retiran los sectores de
        // suelo. Se comparte la silueta y se evita otra llamada de dibujo.
        void PerfilCerro(int cx,int cz,int radio)
        {
            const int paso=4;
            int n=radio/paso+2;
            var fila=new Vector3[2*n+1];
            for(int j=-n;j<=n;j++){
                var previo=Vector3.zero;
                for(int i=-n;i<=n;i++){
                    var p=new Vector3(cx+i*paso,0,cz+j*paso+1);
                    float d=Sqrt(i*i+j*j)*paso;
                    // El pie del perfil se prolonga hasta solapar la sierra
                    // de 50 m. La copa más exterior conserva terreno debajo.
                    p.y=Town.Ground(p)-.38f-45*SmoothStep(0,1,InverseLerp(radio-30,radio,d));
                    var arriba=fila[i+n];
                    if(i> -n&&j> -n&&d<radio+6){
                        var iz=fila[i+n-1];
                        int color=(i+j)%3==0?0x857754:0x797051;
                        Quad(color,previo,iz,arriba,previo,22);
                        Quad(color,iz,p,arriba,iz,22);
                    }
                    fila[i+n]=p;previo=arriba;
                }
            }
        }

        // Las abscisas son fracciones de la longitud real de cada paño.
        float Eje(float t)=>ancho*(.5f-t);
        float Piso(float x,float z=.24f)=>Town.Ground(P(x,0,z))-o.y;
        void Cartela(string texto,float x,float y,float z,float alto,float largo,int fondo,int tinta)
        {
            if(string.IsNullOrEmpty(texto))return;
            Box(fondo,x,y-alto*.5f,z,largo,alto,.082f,Marble);
            var t=Studio.Group(raiz,texto,P(x,y-alto*.055f,z+.023f));
            t.gameObject.layer=26; // Placas legibles solo a pie de calle.
            t.rotation=Quaternion.LookRotation(-f);
            var m=t.gameObject.AddComponent<TextMesh>();
            m.anchor=TextAnchor.MiddleCenter;m.alignment=TextAlignment.Center;
            m.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");m.fontSize=72;
            m.fontStyle=FontStyle.Bold;
            m.characterSize=Min(alto*.121f,largo/(texto.Length*4.6f));
            Color tintaSrgb=new Color32((byte)(tinta>>16),(byte)(tinta>>8),(byte)tinta,255);
            m.color=QualitySettings.activeColorSpace==ColorSpace.Linear?tintaSrgb.linear:tintaSrgb;
            m.text=texto;
            var mr=t.GetComponent<MeshRenderer>();mr.sharedMaterial=m.font.material;
            mr.shadowCastingMode=ShadowCastingMode.Off;
        }
        void Acera(string code)
        {
            if(code=="E11S"||code=="E10S"||code.StartsWith("PP")||code.StartsWith("M")||code.StartsWith("JV")||code.StartsWith("JC"))return; // calle de plataforma única
            float fondo=code=="C1"?2.19f:code=="E2S"?.61f:1.15f;
            int pasos=CeilToInt(ancho/.54f);
            Vector3 Suelo(float x,float d,float dy){
                var p=P(x,0,d);p.y=Town.Ground(p)+dy;return p;
            }
            for(int j=0;j<pasos;j++){
                float a=Eje((j+1f)/pasos),b=Eje((float)j/pasos);
                var l=Suelo(a,0,.048f);var ll=Suelo(a,fondo,.042f);
                var rr=Suelo(b,fondo,.042f);var right=Suelo(b,0,.048f);
                int tono=code=="C1"?0x9E9588:0xA97E68;
                Quad(tono,l,right,rr,ll,Loseta);
                var x=Suelo(a,fondo+.123f,.038f);var y=Suelo(b,fondo+.123f,.038f);
                Quad(0xB49B83,ll,rr,y,x,Marble);
                Quad(0x99846E,x-U*.12f,x,y,y-U*.12f,Marble);
            }
        }
        void Arco(float x,float y,float radio,float flecha,int piedra,int interior,float z)
        {
            for(int i=0;i<16;i++){
                float a=PI*i/16f,b=PI*(i+1)/16f;
                Vector3 Q(float t,float d)=>P(x-Cos(t)*(radio+d),y+Sin(t)*(flecha+d),z);
                var l=Q(a,0);var q=Q(b,0);
                Quad(interior,P(x,y,z),l,q,P(x,y,z),Pane);
                Quad(piedra,l,Q(a,.094f),Q(b,.094f),q,Marble);
            }
        }
        void Hierro(float x,float y,float anch,float alt,float salida,bool dibujo)
        {
            int n=Max(4,RoundToInt(anch/.135f));
            for(int j=0;j<=n;j++){
                float u=x+anch*((float)j/n-.5f);
                Face(Dark,u,y,salida,.027f,alt,Metal);
                if(dibujo && j<n && j%2==0){
                    float radio=anch/n;
                    for(int i=0;i<8;i++){
                        float a=PI*i*.25f,b=PI*(i+1)*.25f;
                        Stroke(Iron,u+radio*(1+Cos(a)),y+alt*.55f+.229f*Sin(a),
                            u+radio*(1+Cos(b)),y+alt*.55f+.229f*Sin(b),salida+.008f,.021f,Metal);
                    }
                }
            }
            Box(Iron,x,y+alt-.047f,salida+.023f,anch+.06f,.052f,.061f,Metal);
            Face(Iron,x,y+.095f,salida+.009f,anch,.032f,Metal);
            for(int sign=-1;sign<=1;sign+=2){
                float at=x+anch*.5f*sign;
                Box(Iron,at,y,salida+.014f,.043f,alt,.053f,Metal);
                Box(Dark,at,y+alt-.049f,salida,.042f,.044f,salida-.07f,Metal);
                for(float z=.21f;z<salida-.03f;z+=.13f)
                    Box(Iron,at,y,z,.021f,alt,.027f,Metal);
            }
        }
        void Balcon(float x,float y,float anchoB,bool piedra,bool flores=false)
        {
            float d=piedra?.80f:.595f;
            Box(Shade,x,y-.202f,d-.045f,anchoB-.085f,.122f,d,Marble);
            Box(0xD4C7AF,x,y-.091f,d,anchoB,.121f,d+.01f,Marble);
            if(piedra){
                for(int i=0;i<17;i++){
                    float a=x+anchoB*(i/17f-.47f);
                    Box(Stone,a,y,d-.094f,.087f,.882f,.102f,Marble);
                    Box(Chalk,a,y+.19f,d-.061f,.147f,.282f,.155f,Marble);
                }
                Box(Stone,x,y+.83f,d,anchoB,.113f,.229f,Marble);
                for(int i=0;i<4;i++)Box(Stone,x+anchoB*(i*.254f-.38f),y-.49f,d*.68f,.24f,.31f,d*.71f,Marble);
            }else Hierro(x,y,anchoB-.09f,.94f,d-.067f,true);
            if(flores)Planter(x+.2f,y+.87f,d+.11f);
        }
        void Marco(float x,float y,float b,float a,int piedra,bool moldura)
        {
            Box(piedra,x,y-.07f,.148f,b+.21f,.105f,.141f,Marble);
            for(int s=-1;s<=1;s+=2)Box(piedra,x+s*(b*.5f+.045f),y,.138f,.105f,a+.052f,.14f,Marble);
            Box(piedra,x,y+a,.145f,b+.23f,.096f,.15f,Marble);
            if(moldura){
                Box(Shade,x,y+a+.117f,.176f,b+.295f,.05f,.159f,Marble);
                Box(Chalk,x,y+a+.166f,.212f,b+.409f,.061f,.228f,Marble);
            }
        }
        void Bastidor(float x,float y,float b,float a,int marco,bool luz)
        {
            Face(Dark,x,y,.086f,b,a);
            Face((int)(Abs(x)*1048)%254,x,y+.052f,.091f,b-.118f,a-.107f,luz?Warm:Pane);
            for(int i=-1;i<=1;i++)Box(marco,x+i*(b-.065f)*.5f,y,.116f,.055f,a,.049f,Wood);
            for(int i=0;i<=3;i++)Face(marco,x,y+(a-.052f)*i/3f,.122f,b,.052f,Wood);
        }
        void Tablero(float x,float y,float b,float a,int tono,int n)
        {
            Face(0x402A1F,x,y,.096f,b,a,Wood);
            for(int i=0;i<n;i++)for(int j=0;j<4;j++){
                float u=x+b*((i+.5f)/n-.5f),v=y+j*a*.25f;
                Box(tono,u,v+.028f,.123f,b/n-.047f,a/4-.052f,.05f,Wood);
                Box(tono+0x100C06,u,v+.09f,.144f,b/n-.164f,a/4-.18f,.035f,Wood);
            }
            Box(Brass,x+.1f,y+.98f,.198f,.045f,.21f,.093f,Metal);
        }
        void PlantaBaja(RegistroIbi.Frente casa,RegistroIbi.Bajo vano)
        {
            string tipo=vano.style;
            float x=Eje(vano.x),b=vano.width;
            float low=100,high=-100;
            for(int i=0;i<=6;i++){
                float s=x+b*(i/6f-.5f);
                for(int j=0;j<2;j++){
                    float a=Piso(s,.155f+.27f*j);
                    low=Min(low,a);high=Max(high,a);
                }
            }
            // La pendiente transversal junto al muro cambia en los rebajes.
            if(casa.code.StartsWith("PPSE")||casa.code.StartsWith("PPRV")||casa.code.StartsWith("PPCT"))
                for(int i=0;i<=12;i++){
                    float s=x+b*(i/12f-.5f);
                    high=Max(high,Max(Piso(s,.085f),Piso(s,.31f)));
                }
            float y=high+.087f;
            float alto=ZocaloEscalonado(casa.code)?2.755f:Min(2.755f,3.10f-y);
            int cerco=casa.code=="E5"?0xDBCCB8:0xD5C6AE;
            bool reja=tipo=="reja"||tipo=="persiana";
            if(reja){y+=.74f;alto-=.84f;}
            else Box(Stone,x,low-.084f,.309f,b+.2f,y-low+.084f,.32f,Marble);
            int indice=Array.IndexOf(casa.entry,vano);
            if(casa.code=="PPSE64"){
                int tono=tipo=="metal"?0x825741:0x743C32;
                Box(0x482D27,x,y,.095f,b,alto,.07f);
                Face(tono,x,y,.112f,b-.14f,alto-.11f,tipo=="metal"?Slat:Wood);
                Box(Iron,x+b*.29f,y+1.01f,.159f,.057f,.25f,.066f,Metal);
                return;
            }
            if(casa.code=="PPSE118"){
                Face(0x535A5C,x,y,.123f,b,alto);
                Hierro(x,y,b,alto,.19f,false);
                Marco(x,y,b,alto,0xAE4235,false);
                return;
            }
            if(casa.code=="PPSE52"){
                // Dos hojas de madera y la reja de la casa frente al lateral de la iglesia.
                float radio=b*.5f,baseArco=y+alto-radio;
                Face(0x39271F,x,y,.095f,b,alto-radio);
                for(int j=0;j<20;j++){
                    Vector3 V(int i,float r,float d)=>P(x+r*Cos(i*PI/20),baseArco+r*Sin(i*PI/20),d);
                    Quad(0x43332B,P(x,baseArco,.094f),V(j+1,radio,.094f),V(j,radio,.094f),P(x,baseArco,.094f));
                    Quad(0xBC9670,V(j,radio,.14f),V(j+1,radio,.14f),V(j+1,radio+.18f,.14f),V(j,radio+.18f,.14f),Caravista);
                }
                if(reja)Hierro(x,y,b,alto-radio,.17f,true);
                else Tablero(x,y,b,alto-radio,0x805136,2);
                return;
            }
            if(casa.code=="PPRV28"){
                Box(0x484039,x,y,.11f,b,alto,.12f);
                Face(0x302926,x,y+.08f,.118f,b-.56f,alto-.25f,Slat);
                for(int lado=-1;lado<=1;lado+=2){
                    float u=x+lado*(b*.5f-.14f);
                    Box(Ivory,u,y,.26f,.28f,alto,.16f,Revestimiento);
                    for(int i=0;i<2;i++)Face(0x9E3D35,u,y+.92f+i*.29f,.265f,.28f,.14f);
                }
                return;
            }
            if(casa.code=="PPRV33"&&(indice==1||indice==3)||casa.code=="PPRV30"&&reja){
                Marco(x,y,b,alto,cerco,false);
                Face(casa.code=="PPRV33"?0xAD3941:0xCA903A,x,y,.118f,b,alto,Slat);
                if(casa.code=="PPRV30")Hierro(x,y,b,.39f,.17f,false);
                return;
            }
            if(BajoLocal(indice,x,y,b,alto))return;
            if(casa.code.StartsWith("PPCT")&&BajoConstitucio(casa,indice,x,y,b,alto))return;
            if(BajoBanus(casa,indice,x,y,b,alto))return;
            if(BajoOeste(casa.code,tipo,x,y,b,alto))return;
            if(BajoSantRoc(casa.code,tipo,vano.x,x,y,b,alto))return;
            if(BajoPalla(casa.code,tipo,x,y,b,alto))return;
            if(tipo=="ojiva"){PortalVilanova(x,y,b,alto);return;}
            Marco(x,y,b,alto,cerco,tipo=="casal"||tipo=="archivo");
            if(tipo=="vidrio")Vitrina(x,y,b,alto,0x444A4D,"escaparate");
            if(tipo=="reja"||tipo=="cancela"||tipo=="arge"){
                Bastidor(x,y,b,alto,0x56362A,false);
                Hierro(x,y,b,alto,.169f,true);
                Face(Iron,x,y+alto*.61f,.19f,b,.056f,Metal);
            }
            if(tipo=="madera"||tipo=="casal"||tipo=="porton"||tipo=="nogal"||tipo=="cuarterones")
                Tablero(x,y,b,alto,tipo=="casal"?0x95623C:tipo=="porton"?0x84786C:0x633822,b>2.2f?5:2);
            if(tipo=="metal"||tipo=="asociacion"||tipo=="persiana"||tipo=="cerrado")
                Face(casa.code=="M18B"?0xAD5031:tipo=="persiana"?0xD4C9B6:tipo=="cerrado"?0xEBE8E1:0x8B8A88,x,y,.104f,b,alto,tipo=="cerrado"?Revestimiento:Slat);
            if(tipo=="tablones"){
                int n=CeilToInt(b/.154f);
                for(int i=0;i<n;i++)
                    Face(i%2==0?0x925434:0x864B30,x+(i-(n-1)*.5f)*b/n,y,.112f,b/n-.003f,alto,Wood);
                Box(Iron,x,y,.134f,b,.053f,.06f,Metal);
            }
            if(tipo=="archivo"){
                Bastidor(x,y,b,alto,Walnut,true);
                float mid=alto+y+1.65f;
                for(int i=0;i<32;i++){
                    float t=i*PI/16,v=t+PI/16;
                    Vector3 Bord(float ang,float radius)=>P(x+Cos(ang)*radius,mid+Sin(ang)*radius,.136f);
                    Quad(Walnut,Bord(t,.72f),Bord(t,.838f),Bord(v,.838f),Bord(v,.72f),Wood);
                    Quad(Glass,P(x,mid,.096f),Bord(v,.72f),Bord(t,.72f),P(x,mid,.096f),Pane);
                }
                Face(Walnut,x,mid-.72f,.148f,.058f,1.44f,Wood);
                Face(Walnut,x,mid,.148f,1.44f,.055f,Wood);
                for(int side=-1;side<=1;side+=2)
                    Box(Chalk,x+side*1.38f,y,.201f,.209f,mid+1.02f-y,.22f,Marble);
                Box(Chalk,x,mid+1.02f,.23f,3.14f,.177f,.236f,Marble);
            }
            if(tipo=="reja"&&(casa.code=="PP3033"||casa.code=="C5"||casa.code=="E2")){
                // Arco rebajado y radios de la reja del piso de calle.
                float h=y+alto-.012f;
                Arco(x,h,b*.5f,.219f,cerco,Dark,.172f);
                for(int i=-4;i<=4;i++){
                    float t=i*.21f;
                    Face(Iron,x+t*b*.5f,h,.187f,.023f,.219f*Sqrt(1-t*t),Metal);
                }
            }
            if(casa.code=="C5")ForjaArge(x,y,b,alto,tipo=="arge");
            RemateLocal(indice,x,y,b,alto);
        }
        void PersianaCorts(float x,float y,float anchoHueco,float h,float vuelo)
        {
            // Caída curvada hasta la barandilla, con guías y envés visto.
            float w=anchoHueco*.49f;
            Vector3 Guia(float u,float t)=>P(x+u*w,y+h-(h-.738f)*t,.15f+vuelo*SmoothStep(0,1,Pow(t,1.67f)));
            for(int j=0;j<12;j++){
                float t=j/12f,q=(j+1)/12f;
                Vector3 a=Guia(-1,q),b=Guia(-1,t),c=Guia(1,t),d=Guia(1,q);
                Quad(0xB38D5F,a,b,c,d,Slat);Quad(0x715038,d,c,b,a,Slat);
                for(int s=-1;s<=1;s+=2){
                    Pipe(0x664A2D,Guia(s,t),Guia(s,q),.012f,4);
                    Pipe(0x7F5E3A,Guia(s*.66f,t)+f*.007f,Guia(s*.66f,q)+f*.007f,.007f,3);
                }
            }
            Pipe(0x664328,Guia(-1,1),Guia(1,1),.027f,6);
        }

        // Les Corts 5. Nueve arcos, impostas, pilastras y ménsulas bajo el
        // vierteaguas. Los huecos se abren al mismo plano que las jambas.
        void GaleriaArge(float y,float alto)
        {
            float paso=(ancho-1.42f)/9,radio=paso*.362f,h=alto-.56f-radio;
            Box(Stone,0,y-.103f,.235f,ancho,.136f,.233f,Marble);
            for(int i=0;i<9;i++){
                float x=(i-4)*paso;
                Face(0x231A18,x,y,.089f,2*radio,h,Pane);
                Arco(x,y+h,radio,radio,0xF5E3C9,0x261E1B,.116f);
                for(int j=0;j<12;j++){
                    Vector3 B(int k,float z)=>P(x-radio*Cos(k*PI/12),y+h+radio*Sin(k*PI/12),z);
                    Quad(0xB89A79,B(j,.113f),B(j,.222f),B(j+1,.222f),B(j+1,.113f),Marble);
                }
                Hierro(x,y+.045f,radio*1.95f,.48f,.229f,true);
                for(int s=-1;s<=1;s+=2){
                    Box(Stone,x+s*(radio+.04f),y,.223f,.084f,h,.17f,Marble);
                    Box(Chalk,x+s*(radio+.05f),y+h-.048f,.257f,.153f,.062f,.136f,Marble);
                }
            }
            for(int j=0;j<=9;j++){
                float x=paso*(j-4.5f);
                Box(0xE9D7BE,x,y,.238f,.17f,alto-.19f,.186f,Marble);
                Box(Stone,x,y-.26f,.19f,.204f,.153f,.145f,Marble);
                Box(Chalk,x,y-.36f,.134f,.119f,.113f,.102f,Marble);
                for(int k=0;k<3;k++)Box(Stone,x,y+alto-.39f+k*.046f,.249f+k*.016f,.221f+.061f*k,.047f,.116f,Marble);
            }
        }

        void ForjaArge(float x,float y,float b,float a,bool entrada)
        {
            int color=entrada?0x233541:0x282421;
            if(entrada)Face(0x425C66,x,y,.132f,b-.075f,a-.026f,Metal);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<7;j++){
                    float v=y+j*a/7;
                    Box(j%2==0?0xC5AC8B:0xD6BFA2,x+s*(b*.5f+.09f),v,.189f,.176f,a/7-.005f,.133f,Marble);
                }
                for(int j=0;j<6;j++){
                    float u=x+s*(j+.5f)*b/12;
                    Face(color,u,y,.223f,.019f,a-.023f,Metal);
                    if(j%2==1)Face(0x795E3A,u,y+a*.28f,.238f,.038f,.077f,Metal);
                }
                for(int j=0;j<2;j++)for(int k=0;k<22;k++){
                    Vector3 Voluta(int i){
                        float t=i/22f,ang=t*PI*2.35f;
                        return P(x+s*b*(.206f+.198f*(1-.79f*t)*Cos(ang)),y+a*(.52f+(j==0?1:-1)*.259f*(1-.65f*t)*Sin(ang)),.241f);
                    }
                    Pipe(color,Voluta(k),Voluta(k+1),.012f,4);
                }
            }
            for(int k=0;k<20;k++){
                float t=k*PI/10;
                Stroke(0x85623D,x+.123f*Cos(t),y+a*.51f+.217f*Sin(t),
                    x+.123f*Cos(t+PI/10),y+a*.51f+.217f*Sin(t+PI/10),.259f,.029f,Metal);
            }
        }
        // Major, noviembre de 2018. Los ejes crecen de izquierda a derecha
        // mirando desde la calle. Vuelos estimados sobre la alineación catastral.
        void MiradorMajor(float x,float y,float b,float alto,bool completo)
        {
            float d=completo?.76f:.61f, antepecho=completo?1.06f:.72f;
            float vidrio=alto-antepecho-.30f;
            int marco=0xEFE8D9, ladrillo=completo?0xB96843:0xA7563D;
            Box(marco,x,y-.16f,d+.035f,b,.16f,d+.04f,Marble);
            Box(ladrillo,x,y,d,b,antepecho,d,Caravista);
            Box(ladrillo,x,y+alto-.30f,d,b,.14f,d,Caravista);
            float baseV=y+antepecho;
            Box(Glass,x,baseV,d-.084f,b-.03f,vidrio,d-.09f,Pane);
            float borde=completo?.29f:.13f;
            for(int lado=-1;lado<=1;lado+=2){
                Box(completo?ladrillo:marco,x+lado*(b-borde)*.5f,baseV,d,borde,vidrio,.18f,completo?Caravista:Marble);
                Box(marco,x+lado*(b-.09f)*.5f,baseV,.13f,.09f,vidrio,.12f,Metal);
            }
            float paso=(b-2*borde)/3;
            for(int j=0;j<=3;j++){
                float u=x+(j-1.5f)*paso;
                Box(marco,u,baseV,d+.01f,.075f,vidrio,.119f,Metal);
                if(j==3)continue;
                float caida=vidrio*(j==1?.26f:.69f);
                Face(completo?0x948E83:0xDFDAD0,u+paso*.5f,baseV+vidrio-caida,d-.043f,paso-.07f,caida,Slat);
            }
            for(int j=0;j<2;j++)
                Box(marco,x,baseV+j*vidrio-.045f,d+.04f,b-2*borde+.13f,.09f,.16f,Marble);
            if(!completo)Hierro(x,baseV,b-.08f,.36f,d+.08f,false);
        }

        void EsquinaRico(float top)
        {
            const float y=3.48f, inicio=5.52f, d=.96f;
            float h=(top-inicio)/3, b=ancho*.62f, x=Eje(.69f);
            Face(Chalk,0,y-.18f,.061f,ancho,inicio-y+.18f,Revestimiento);
            Box(Chalk,0,y-.14f,.38f,ancho,.14f,.39f,Marble);
            Bastidor(0,y+.34f,ancho*.87f,1.22f,Iron,false);
            Box(0xA85439,x,inicio,d,b,top-inicio, d,Caravista);
            for(int i=0;i<=3;i++){
                float piso=inicio+i*h;
                Box(Chalk,0,piso-.17f,d+.07f,ancho,.17f,d+.08f,Marble);
                if(i==3)break;
                float balcon=Eje(.19f),w=ancho-b;
                Bastidor(balcon,piso+.04f,w*.76f,h*.73f,Chalk,false);
                Box(0xAB593C,balcon,piso,d,w,.51f,.17f,Caravista);
                Hierro(balcon,piso+.51f,w-.09f,.51f,d-.06f,false);
                float hueco=b*.78f;
                Face(Glass,x,piso+.86f,d+.016f,hueco,h-.86f-.46f,Pane);
                for(int k=-1;k<=1;k++)
                    Box(Iron,x+k*hueco*.5f,piso+.86f,d+.079f,.067f,h-1.32f,.08f,Metal);
                Box(Chalk,x,piso+.79f,d+.11f,hueco+.15f,.075f,.13f,Marble);
                Box(Iron,x,piso+h-.48f,d+.07f,hueco+.07f,.06f,.08f,Metal);
            }
        }

        void HuecoMajor(float t,float y,float b,float alto,int piedra=0xE5D9C6)
        {
            float x=Eje(t);
            Marco(x,y,b,alto,piedra,false);
            Bastidor(x,y,b,alto,Walnut,false);
        }

        bool PisosMajor(RegistroIbi.Frente casa,float top)
        {
            const float inicio=3.48f;
            float disponible=top-inicio-.298f;
            var e=casa.axes;
            switch(casa.code){
            case "MPR19":
                EsquinaRico(top);
                FocoPalla(Eje(.78f),4.25f);
                return true;
            case "M36":
                for(int i=0;i<4;i++)MiradorMajor(0,inicio+i*disponible/4,ancho,disponible/4,true);
                Box(Chalk,0,top-.458f,.83f,ancho,.23f,.84f,Marble);
                return true;
            case "M29R":{
                // El paño entre la farmacia y M33 tiene un solo balcón por planta.
                const int rosa=0xC68F7D;
                for(int lado=-1;lado<=1;lado+=2){
                    for(float y=inicio;y<top-.54f;y+=.53f)
                        Box(rosa,lado*(ancho*.5f-.245f),y,.086f,.49f,.51f,.065f,Marble);
                }
                for(int j=0;j<2;j++){
                    float y=inicio+j*disponible*.5f;
                    for(int lado=-1;lado<=1;lado+=2)
                        Box(rosa,lado*.875f,y,.102f,.18f,2.64f,.08f,Marble);
                    Bastidor(0,y+.04f,1.57f,2.39f,Walnut,true);
                    Box(rosa,0,y+2.6f,.151f,2.04f,.107f,.14f,Marble);
                    Balcon(0,y,2.58f,false);
                }
                return true;
            }
            case "M33":{
                float h=disponible/3;
                for(int i=0;i<3;i++){
                    float y=inicio+i*h;
                    MiradorMajor(Eje(e[2]),y,2.66f,h,false);
                    if(i==0)Balcon(Eje(.334f),y,ancho*.595f,false);
                    for(int j=0;j<2;j++){
                        HuecoMajor(e[j],y+.075f,i==2?1.04f:1.28f,h*(i==2?.59f:.74f));
                        if(i==1)Balcon(Eje(e[j]),y,1.77f,false);
                        if(i==2){
                            Box(Stone,Eje(e[j]),y-.09f,.32f,1.37f,.12f,.33f,Marble);
                            Hierro(Eje(e[j]),y,1.28f,.83f,.28f,false);
                        }
                    }
                }
                Box(Chalk,Eje(e[2]),top-.458f,.74f,2.82f,.25f,.75f,Marble);
                return true;
            }
            case "M35":
            case "M37":{
                bool esquina=casa.code=="M37";
                int n=esquina?4:2;
                float h=(disponible-1.81f)/2;
                if(esquina)Balcon(Eje(.62f),inicio,ancho*.705f,false);
                for(int j=0;j<n;j++){
                    float t=esquina?(j+.5f)/4:e[j];
                    bool ventana=esquina?j==0:j==1;
                    for(int i=0;i<2;i++){
                        float y=inicio+i*h;
                        HuecoMajor(t,y+(ventana?.78f:.07f),ventana?1.13f:1.32f,ventana?1.46f:2.22f);
                        if(ventana||esquina&&i==0)continue;
                        if(esquina)Balcon(Eje(t),y,1.61f,false);
                        else{
                            Box(Chalk,Eje(t),y-.14f,.57f,1.86f,.16f,.58f,Marble);
                            Hierro(Eje(t),y,1.77f,.93f,.52f,false);
                        }
                    }
                    HuecoMajor(t,top-1.63f,.79f,.67f);
                }
                Box(esquina?Chalk:Walnut,0,top-.24f,.52f,ancho,.09f,.53f,Wood);
                return true;
            }
            case "M38":
                for(int i=0;i<2;i++){
                    float y=inicio+i*disponible/2;
                    Balcon(Eje(.538f),y,ancho*(i==0?.91f:.72f),false);
                    foreach(float t in e)HuecoMajor(t,y+.07f,.93f,2.52f,0xBB8058);
                }
                Box(Chalk,0,top-.285f,.46f,ancho,.29f,.47f,Marble);
                Hierro(0,top,ancho-.12f,.97f,.21f,false);
                return true;
            case "M40":
                Balcon(Eje(.32f),inicio,2.03f,false);
                HuecoMajor(.32f,inicio+.07f,1.31f,2.51f,0xC27651);
                HuecoMajor(.18f,top-2.31f,.68f,.78f,0xBC623E);
                HuecoMajor(.41f,top-2.31f,.84f,.83f,0xBC623E);
                HuecoMajor(.80f,top-2.31f,.87f,.85f,0xBC623E);
                return true;
            case "M42":
            case "M44":{
                bool doble=casa.code=="M42";
                Balcon(0,inicio,doble?ancho*.92f:1.75f,false);
                foreach(float t in e){
                    HuecoMajor(t,inicio+.07f,1.21f,2.24f,Chalk);
                    float y=inicio+disponible*.5f+(doble?.18f:.79f);
                    HuecoMajor(t,y,1.05f,doble?2.16f:1.13f,Chalk);
                    if(doble)Hierro(Eje(t),y,1.12f,.78f,.193f,false);
                }
                return true;
            }
            default:return false;
            }
        }

        void Plantas(RegistroIbi.Frente casa,string clase,float y,float alto)
        {
            if(clase=="ojiva"){OjivasVilanova(casa,y,alto);return;}
            if(clase=="galeria"){
                if(casa.code=="C5"){GaleriaArge(y,alto);return;}
                int n=casa.code=="E2"?9:11;
                float b=(ancho-.81f)/n;
                Box(Stone,0,y-.095f,.18f,ancho,.12f,.181f,Marble);
                for(int j=0;j<n;j++){
                    float x=b*(j-(n-1)*.5f),a=alto-.83f;
                    Bastidor(x,y+.063f,b*.69f,a,0x4A332B,false);
                    Arco(x,y+a+.063f,b*.345f,.361f,Chalk,Glass,.109f);
                    Hierro(x,y+.039f,b*.68f,.82f,.164f,false);
                }
                return;
            }
            bool bajoTecho=clase=="camara",regular=clase=="ventana";
            bool corrido=clase=="corrido";
            if(corrido)Balcon(0,y,ancho*.921f,false);
            if(casa.code=="C5"){
                Box(0xAF8756,0,y-.125f,.816f,ancho*.923f,.043f,.057f,Marble);
                for(int k=-39;k<=39;k++){
                    float xx=k*ancho*.0114f;
                    for(int i=0;i<8;i++){
                        float t=i*.25f*PI,q=t+.25f*PI;
                        Stroke(0x624838,xx+.054f*Cos(t),y+.14f+.081f*Sin(t),xx+.054f*Cos(q),y+.14f+.081f*Sin(q),.752f,.013f,Metal);
                    }
                }
            }
            int count=casa.axes.Length;
            for(int j=0;j<count;j++){
                float x=Eje(casa.axes[j]);
                float b=Min(ancho/count*.53f,bajoTecho?.95f:regular?1.26f:clase=="mirador"?2.84f:1.43f);
                float bottom=y+(bajoTecho?.38f:regular?.58f:.069f);
                float a=Min(bajoTecho?.72f:regular?1.45f:2.28f,alto-.43f-(bottom-y));
                a=Max(.36f,a);
                Marco(x,bottom,b,a,casa.code=="E11"?0xE0B363:0xDED0B8,
                    !bajoTecho&&(casa.code=="E2"||casa.code=="E12"||casa.code=="C5"));
                Bastidor(x,bottom,b,a,0x613B2B,(j+(int)y)%3==0);
                if(casa.code=="M17"){
                    Face(0x763B29,x,bottom,.138f,b-.048f,a,Slat);
                    Face(0x45231B,x,bottom,.148f,.049f,a);
                }
                else if(casa.code=="C5"){
                    Arco(x,bottom+a-.06f,b*.49f,.123f,Stone,0x553A28,.159f);
                    PersianaCorts(x,bottom,b,a,j==0?.568f:j==1?.585f:.554f);
                }
                else if(casa.code=="E5"||casa.code=="E11"||casa.code=="M1"||clase=="mirador"||clase=="mallorquina"){
                    float drop=clase=="mallorquina"?.97f:j==0?.79f:.36f;
                    Face(clase=="mirador"?0x776451:0xD3CDBE,x,bottom+a*(1-drop),.133f,b-.07f,a*drop,Slat);
                    if(clase=="mallorquina")Face(Stone,x,bottom,.143f,.053f,a);
                }
                if(bajoTecho||regular||corrido)continue;
                if(clase=="antepecho"&&casa.code.StartsWith("PPEM")){
                    Hierro(x,bottom,b,.84f,.18f,false);
                    continue;
                }
                if(clase=="balustrada"&&j!=1)Hierro(x,y+.064f,b,.73f,.188f,false);
                else Balcon(x,y,clase=="balustrada"?4.16f:Min(b+.292f,ancho/count-.12f),clase=="balustrada",clase=="flores");
            }
        }
        void Alzado(RegistroIbi.Frente casa)
        {
            Vector3 a=casa.A,b=casa.B;
            r=(b-a).normalized;f=Vector3.Cross(U,r);ancho=(b-a).magnitude;
            o=(a+b)*.5f;o.y=Town.Ground(o+f*.42f);
            if(casa.rows=="mercat"){Mercat(casa.code,casa.roof-o.y);return;}
            if(casa.rows=="polivalent"){Polivalente(casa.code,casa.roof-o.y);return;}
            if(casa.rows=="singular"){FrenteSantVicent(casa.code);return;}
            if(casa.code=="PPSV66"){GaleriaAlicante(casa);return;}
            if(casa.code=="PPEM10R"){
                // Retorno de Quatre Cantons. Sólo se ve la esquina en la panorámica.
                float h=casa.roof-o.y;
                Face(Pigmento(casa.paint),0,-2,.037f,ancho,h+2,Revestimiento);
                Face(Pigmento(casa.@base),0,-2,.052f,ancho,3.06f,Marble);
                Box(Stone,Eje(.973f),-1,.086f,.52f,h+1,.071f,Marble);
                float tubo=Eje(.917f);
                Pipe(0x86544A,P(tubo,.03f,.138f),P(tubo,h,.138f),.053f);
                Box(Stone,0,h-.238f,.19f,ancho,.152f,.17f,Marble);
                return;
            }
            if(casa.rows=="ambulatorio"){Salut(casa.code,casa.roof);return;}
            int color=Pigmento(casa.paint),pie=Pigmento(casa.@base);
            bool obra=casa.rows.Length==0;
            float top=obra?10.51f-o.y:casa.roof-o.y;
            locales.TryGetValue(casa.code,out local);
            float zocalo=AlturaZocalo(casa.code);
            seed=(int)(ancho*203);
            Acera(casa.code);
            // Carrier strip below grade closes the downhill end of long runs.
            bool ladrillo=LadrilloEres(casa.code)||casa.code=="PPB82"||casa.code=="PPB87"||casa.code=="PPB107"||
                casa.code=="PPB151"||casa.code=="PPB155"||casa.code=="PPB177"||casa.code=="PPSV23"||casa.code=="PPSV26"||casa.code=="PPEM34"||casa.code=="PPEM35"||LadrilloGuillem(casa.code)||casa.code=="PP3033"||casa.code=="E5"||casa.code=="M36"||casa.code=="MPR19";
            Face(color,0,-3.3f,.029f,ancho,top+3.3f,ladrillo?Caravista:Revestimiento);
            bool largo=ZocaloEscalonado(casa.code);
            if(largo){
                // En Juan Carlos I y Sant Roc la calle baja varios metros. Cada
                // escaparate conserva el dintel horizontal y su propio arranque.
                for(int j=0;j<casa.entry.Length;j++){
                    var actual=casa.entry[j];
                    float iz=j==0?0:(casa.entry[j-1].x+actual.x)*.5f;
                    float de=j+1==casa.entry.Length?1:(actual.x+casa.entry[j+1].x)*.5f;
                    float u=Eje((iz+de)*.5f),w=(de-iz)*ancho,arranque=Piso(Eje(actual.x));
                    Face(pie,u,arranque-2,.046f,w,5.21f,12);
                    Box(Stone,u,arranque+3.21f,.113f,w,.088f,.131f,Marble);
                }
            }else{
                Face(pie,0,-3.31f,.046f,ancho,zocalo+3.31f,12);
                Box(pie,0,zocalo,.062f,ancho,.065f,.081f,Marble);
            }
            if(casa.code=="E13"){
                float x=Eje(.747f);
                Face(0xEEDBC1,x,-1.7f,.06f,ancho*.5f,top+1.7f,Revestimiento);
                for(int i=-1;i<=1;i++){
                    float u=x+3.56f*i;
                    if(i!=0)Bastidor(u,3.56f,1.06f,1.84f,Walnut,true);
                    Bastidor(u,top-1.42f,.76f,.79f,Walnut,false);
                }
            }
            if(casa.code=="E2"||casa.code=="E12"||casa.code=="E5"){
                for(int j=1;j<=6;j++)Face(0x94816B,0,.402f+j*.421f,.074f,ancho,.018f);
            }
            RevestirLocal(casa.code);
            foreach(var item in casa.entry)PlantaBaja(casa,item);
            if(casa.code.StartsWith("PPB"))DetalleBanus(casa.code);
            if(casa.code=="PPHD27"||casa.code=="PPHD41"){
                float y=3.48f+2*(top-3.78f)/casa.rows.Split(' ').Length;
                foreach(float t in new[]{.22f,.69f}){
                    float x=Eje(t);
                    Quad(0x428270,P(x-1.6f,y-.52f,1.34f),P(x-1.6f,y,.11f),
                        P(x+1.6f,y,.11f),P(x+1.6f,y-.52f,1.34f),Cloth);
                    Box(0x38795E,x,y-.69f,1.35f,3.2f,.17f,.06f,Cloth);
                }
            }
            if(obra){
                Box(Chalk,0,top-.036f,.105f,ancho,.115f,.138f,Marble);
                return;
            }
            if(casa.code.StartsWith("PPSE"))AlzadoEres(casa,top);
            else if(casa.code.StartsWith("PPRV"))AlzadoRavalet(casa,top);
            else if(casa.code.StartsWith("PPCT")||casa.code=="PPB118")AlzadoConstitucio(casa,top);
            else if(!PisosBanus(casa,top)&&!PisosOeste(casa,top)&&!PisosSantRoc(casa,top)&&
                !PisosPalla(casa,top)&&!PisosMajor(casa,top)&&!PisosAvenidas(casa,top)){
                var plantas=casa.rows.Split(' ');
                float y=largo?6.75f:3.48f;
                if(casa.code.StartsWith("PPB"))
                    y=3.33f+Max(0,Max(Piso(-ancho*.5f),Piso(ancho*.5f)));
                float available=top-y-.298f;
                bool attic=plantas[plantas.Length-1]=="camara";
                float cam=attic?1.81f:0;
                float paso=(available-cam)/(plantas.Length-(attic?1:0));
                for(int j=0;j<plantas.Length;j++){
                    float alto=plantas[j]=="camara"?cam:paso;
                    Plantas(casa,plantas[j],y,alto);y+=alto;
                }
            }
            if(casa.code.StartsWith("JV"))FormasVilanova(casa,top);
            if(casa.code!="M38"&&casa.code!="MPR19"){
                Box(0xB49D82,0,top-.278f,.163f,ancho,.162f,.174f,Marble);
                Box(Chalk,0,top-.137f,.297f,ancho,.122f,.308f,Marble);
                Box(0x986047,0,top-.013f,.354f,ancho,.126f,.36f,16);
            }
            if(!largo&&casa.code!="PPCN13")Box(Stone,0,3.249f,.104f,ancho,.071f,.121f,Marble);
            Pipe(0x685954,P(ancho*.5f-.098f,Piso(ancho*.5f-.098f),.134f),P(ancho*.5f-.098f,top-.16f,.134f),.047f,7);
            for(int i=0;!largo&&casa.code!="PPCN13"&&i<8;i++){
                float t=i/8f,q=(i+1)/8f;
                Stroke(Dark,Eje(t),3.171f-.118f*Sin(t*PI),Eje(q),3.171f-.118f*Sin(q*PI),.151f,.026f,Zinc);
            }
            foreach(float t in casa.lamps){
                float x=Eje(t);
                PortalLamp(x,3.55f);
                Pipe(Dark,P(x,3.27f,.119f),P(x,3.703f,.529f),.024f,5);
                Box(0xFFE4A8,x,3.55f,.634f,.236f,.341f,.239f,14);
                Box(Iron,x,3.888f,.71f,.421f,.073f,.377f,Zinc);
                for(int k=-1;k<=1;k+=2)Box(Iron,x+k*.123f,3.55f,.657f,.025f,.341f,.028f,Zinc);
            }
            if(!largo)Cartela(casa.number,Eje(casa.code=="M2"?.438f:casa.code=="M29"?.063f:.238f),2.975f,.143f,.186f,.229f,0xEDE6D1,0x283858);
            if(casa.code=="E11S"){
                Prohibida(Eje(.906f),2.4f);
                Cartela("CARRER EMPEDRAT",Eje(.826f),3.51f,.142f,.27f,1.43f,0xF5EFE1,0x284572);
            }
            if(casa.code=="E2")Cartela("PLAÇA DE L’ESGLÉSIA",Eje(.878f),3.037f,.205f,.262f,1.67f,0xF5EFE1,0x284572);
            if(casa.code=="E2S")Cartela("CARRER DE SANT ANTONI",Eje(.079f),3.034f,.201f,.265f,1.89f,0xF5EFE1,0x284572);
            if(casa.code=="C1")Cartela("CARRER DE LA MITJA VOLTA",Eje(.088f),3.01f,.203f,.28f,2.14f,0xF5EFE1,0x284572);
            if(casa.code=="C3")Cartela("PLAÇA DE LES CORTS",Eje(.103f),2.85f,.145f,.27f,1.68f,0xF5EFE1,0x284572);
            if(casa.code=="M1")Cartela("CARRER MAJOR",Eje(.143f),3.05f,.148f,.265f,1.27f,0xF5EFE1,0x284572);
            if(casa.code=="E2S")Prohibida(Eje(.928f),2.65f);
            if(casa.code=="E3"){
                float x=Eje(.112f);
                Pipe(Iron,P(x,Piso(x,.75f),.75f),P(x,2.52f,.75f),.028f,6);
                Disco(x,2.51f,.75f,.308f,0xB53536);
                Disco(x,2.51f,.762f,.253f,0x253D90);
                for(int k=-1;k<=1;k+=2)
                    Stroke(0xC83931,x-.179f,2.51f+.179f*k,x+.179f,2.51f-.179f*k,.775f,.052f);
            }
        }
        void Disco(float x,float y,float z,float radio,int c)
        {
            for(int i=0;i<24;i++){
                float a=i*PI/12,b=a+PI/12;
                Quad(c,P(x,y,z),P(x+Cos(b)*radio,y+Sin(b)*radio,z),P(x+Cos(a)*radio,y+Sin(a)*radio,z),P(x,y,z));
            }
        }
        void Prohibida(float x,float y)
        {
            Pipe(Iron,P(x,Piso(x,.53f),.53f),P(x,y,.53f),.028f,6);
            Disco(x,y,.551f,.311f,0xEFEBDA);
            Disco(x,y,.56f,.29f,0xCA3025);
            Face(0xFFFDED,x,y-.049f,.571f,.425f,.105f);
        }
    }
}
