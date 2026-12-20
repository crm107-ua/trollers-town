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
            public string code,paint,@base,rows,plate,number;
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
            if(a.x<7||a.x>90||a.z< -240||a.z> -170)return false;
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
        internal static RegistroIbi Centro(Transform parent, Material material, List<Mesh> owned)
        {
            var json=Resources.Load<TextAsset>("FrentesIbi");
            if(!json)return null;
            var registro=JsonUtility.FromJson<RegistroIbi>(json.text);
            var g=new FacadeRelief{raiz=Studio.Group(parent,"Ibi · Iglesia, Corts y Major")};
            int total=0;
            foreach(var frente in registro.frentes){
                g.Alzado(frente);
                total+=frente.entry.Length;
            }
            g.CalzadaCentro();
            var mesh=new Mesh{name="Ibi · Alzados del sector 1"};
            if(g.pos.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(g.pos);mesh.SetNormals(g.normal);mesh.SetColors(g.colour);
            mesh.SetUVs(0,g.uv);mesh.SetTriangles(g.index,0);mesh.UploadMeshData(true);
            owned.Add(mesh);
            var go=g.raiz.gameObject;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=material;
            mr.lightProbeUsage=LightProbeUsage.Off;mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
            Debug.Log("[TT] Sector 1 · "+registro.frentes.Length+" frentes · "+total+" huecos de calle");
            return registro;
        }

        // Las abscisas son fracciones de la longitud real de cada paño.
        float Eje(float t)=>ancho*(.5f-t);
        float Piso(float x,float z=.24f)=>Town.Ground(P(x,0,z))-o.y;
        void Cartela(string texto,float x,float y,float z,float alto,float largo,int fondo,int tinta)
        {
            if(string.IsNullOrEmpty(texto))return;
            Box(fondo,x,y-alto*.5f,z,largo,alto,.082f,Marble);
            var t=Studio.Group(raiz,texto,P(x,y-alto*.055f,z+.023f));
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
            if(code.StartsWith("M"))return; // calle de plataforma única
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
            float y=high+.087f;
            float alto=Min(2.755f,3.10f-y);
            int cerco=casa.code=="E5"?0xDBCCB8:0xD5C6AE;
            bool reja=tipo=="reja"||tipo=="persiana";
            if(reja){y+=.74f;alto-=.84f;}
            else Box(Stone,x,low-.084f,.309f,b+.2f,y-low+.084f,.32f,Marble);
            if(tipo=="arco"){
                float altura=Max(1.75f,3.33f-y-b*.5f);
                Face(Glass,x,y,.095f,b,altura,Pane);
                Arco(x,y+altura,b*.5f,b*.5f,Stone,Glass,.105f);
                for(int s=-1;s<2;s+=2)Box(Stone,x+b*.52f*s,y,.159f,.123f,altura,.172f,Marble);
                Box(Dark,x,y+.38f,.135f,b-.05f,.114f,.081f,Wood);
                for(int i=-2;i<=2;i++){
                    int k=Convert.ToInt32(vano.x*8)+i;
                    Box(0x583D32,x+i*.38f,y+.51f,.126f,.287f,.38f,.026f,Wood);
                    Face(k%2==0?0xA16343:0x70858B,x+i*.38f,y+.54f,.139f,.23f,.32f);
                }
                return;
            }
            Marco(x,y,b,alto,cerco,tipo=="casal"||tipo=="archivo");
            if(tipo=="reja"||tipo=="cancela"||tipo=="arge"){
                Bastidor(x,y,b,alto,0x56362A,false);
                Hierro(x,y,b,alto,.169f,true);
                Face(Iron,x,y+alto*.61f,.19f,b,.056f,Metal);
            }
            if(tipo=="madera"||tipo=="casal"||tipo=="porton"||tipo=="nogal"||tipo=="cuarterones")
                Tablero(x,y,b,alto,tipo=="casal"?0x95623C:tipo=="porton"?0x84786C:0x633822,b>2.2f?5:2);
            if(tipo=="metal"||tipo=="asociacion"||tipo=="persiana"||tipo=="cerrado")
                Face(tipo=="persiana"?0xD4C9B6:tipo=="cerrado"?0xEBE8E1:0x8B8A88,x,y,.104f,b,alto,tipo=="cerrado"?Revestimiento:Slat);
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
            if(tipo=="reja"&&(casa.code=="C5"||casa.code=="E2")){
                // Arco rebajado y radios de la reja del piso de calle.
                float h=y+alto-.012f;
                Arco(x,h,b*.5f,.219f,cerco,Dark,.172f);
                for(int i=-4;i<=4;i++){
                    float t=i*.21f;
                    Face(Iron,x+t*b*.5f,h,.187f,.023f,.219f*Sqrt(1-t*t),Metal);
                }
            }
            if(tipo=="casal"){
                Cartela(casa.plate,x+1.72f,y+1.38f,.167f,.37f,1.07f,0xC6B89C,0x514330);
                Box(Stone,x,alto+y+.29f,.22f,.415f,.407f,.23f,Marble);
            }
            if(tipo=="arge")
                Cartela(casa.plate,x,y+alto+.189f,.362f,.345f,1.54f,0xF5B731,0x11151C);
            if(tipo=="asociacion")
                Cartela(casa.plate,x,y+alto-.16f,.164f,.364f,b-.04f,0xE2DFCF,0x294975);
        }
        void PersianaCorts(float x,float y,float anchoHueco,float h,float vuelo)
        {
            // Persiana alicantina apoyada sobre la baranda. La cara inferior
            // se ve desde la acera, con las guías de madera en los extremos.
            float z=.145f+vuelo;
            float baseY=y+.96f;
            float medio=y+h*.66f;
            float w=anchoHueco*.49f;
            Face(0xB28A5D,x,medio,.139f,2*w,y+h-medio,Slat);
            Vector3 a=P(x-w,baseY,z),b=P(x-w,medio,.139f),
                    c=P(x+w,medio,.139f),d=P(x+w,baseY,z);
            Quad(0xB28A5D,a,b,c,d,Slat);
            Quad(0x78523B,d,c,b,a,Slat);
            Pipe(0x67412B,a,b,.018f,5);Pipe(0x67412B,c,d,.018f,5);
            Pipe(0x795137,a,d,.031f,6);
            for(int k=-1;k<=1;k+=2){
                float bx=x+k*w*.69f;
                Pipe(0x7C5333,P(bx,baseY,z+.013f),P(bx,medio,.152f),.012f,4);
            }
        }
        void Plantas(RegistroIbi.Frente casa,string clase,float y,float alto)
        {
            if(clase=="galeria"){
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
                if(casa.code=="C5")PersianaCorts(x,bottom,b,a,j==0?.528f:j==1?.585f:.483f);
                else if(casa.code=="E5"||casa.code=="E11"||casa.code=="M1"||clase=="mirador"||clase=="mallorquina"){
                    float drop=clase=="mallorquina"?.97f:j==0?.79f:.36f;
                    Face(clase=="mirador"?0x776451:0xD3CDBE,x,bottom+a*(1-drop),.133f,b-.07f,a*drop,Slat);
                    if(clase=="mallorquina")Face(Stone,x,bottom,.143f,.053f,a);
                }
                if(bajoTecho||regular||corrido)continue;
                if(clase=="balustrada"&&j!=1)Hierro(x,y+.064f,b,.73f,.188f,false);
                else Balcon(x,y,clase=="balustrada"?4.16f:Min(b+.292f,ancho/count-.12f),clase=="balustrada",clase=="flores");
            }
        }
        void Alzado(RegistroIbi.Frente casa)
        {
            Vector3 a=casa.A,b=casa.B;
            r=(b-a).normalized;f=Vector3.Cross(U,r);ancho=(b-a).magnitude;
            o=(a+b)*.5f;o.y=Town.Ground(o+f*.42f);
            int color=Pigmento(casa.paint),pie=Pigmento(casa.@base);
            bool obra=casa.rows.Length==0;
            float top=obra?10.51f-o.y:casa.roof-o.y;
            float zocalo=casa.code=="E5"?3.42f:casa.code=="E2"?1.03f:.798f;
            seed=(int)(ancho*203);
            Acera(casa.code);
            // Carrier strip below grade closes the downhill end of long runs.
            Face(color,0,-3.3f,.029f,ancho,top+3.3f,casa.code=="E5"?Caravista:Revestimiento);
            Face(pie,0,-3.31f,.046f,ancho,zocalo+3.31f,12);
            Box(pie,0,zocalo,.062f,ancho,.065f,.081f,Marble);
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
            foreach(var item in casa.entry)PlantaBaja(casa,item);
            if(obra){
                Box(Chalk,0,top-.036f,.105f,ancho,.115f,.138f,Marble);
                return;
            }
            var plantas=casa.rows.Split(' ');
            float y=3.48f,available=top-y-.298f;
            bool attic=plantas[plantas.Length-1]=="camara";
            float cam=attic?1.81f:0;
            float paso=(available-cam)/(plantas.Length-(attic?1:0));
            for(int j=0;j<plantas.Length;j++){
                float alto=plantas[j]=="camara"?cam:paso;
                Plantas(casa,plantas[j],y,alto);y+=alto;
            }
            Box(0xB49D82,0,top-.278f,.163f,ancho,.162f,.174f,Marble);
            Box(Chalk,0,top-.137f,.297f,ancho,.122f,.308f,Marble);
            Box(0x986047,0,top-.013f,.354f,ancho,.126f,.36f,16);
            Box(Stone,0,3.249f,.104f,ancho,.071f,.121f,Marble);
            Pipe(0x685954,P(ancho*.5f-.098f,Piso(ancho*.5f-.098f),.134f),P(ancho*.5f-.098f,top-.16f,.134f),.047f,7);
            for(int i=0;i<8;i++){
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
            Cartela(casa.number,Eje(.238f),2.975f,.143f,.186f,.229f,0xEDE6D1,0x283858);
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
