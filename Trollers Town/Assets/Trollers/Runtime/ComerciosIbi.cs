using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        [Serializable] sealed class Local
        {
            public string frente,tipo,modelo,arte,soporte,marco;
            public int vano,puerta;
            public float eje,cota,ancho,alto,vuelo;
        }
        [Serializable] sealed class Recorte { public string id; public int x,y,w,h; }
        [Serializable] sealed class Guia { public Local[] locales; public Recorte[] rotulos; }

        // Los demás lotes de FacadeRelief no necesitan ni las tablas ni este material.
        Dictionary<string,Local> locales;
        Dictionary<string,Recorte> recortes;
        Local local;
        List<Vector3> paneles;
        List<Vector3> caras;
        List<Vector3> muestras;
        List<int> triangulos;
        Texture2D rotulos;

        void LeerLocales()
        {
            var guia=JsonUtility.FromJson<Guia>(Resources.Load<TextAsset>("LocalesIbi").text);
            rotulos=Resources.Load<Texture2D>("Rotulos");
            locales=new Dictionary<string,Local>();
            recortes=new Dictionary<string,Recorte>();
            foreach(var ficha in guia.locales)locales.Add(ficha.frente,ficha);
            foreach(var pieza in guia.rotulos)recortes.Add(pieza.id,pieza);
            paneles=new List<Vector3>();caras=new List<Vector3>();
            muestras=new List<Vector3>();triangulos=new List<int>();
        }

        Material MontarRotulos(List<Mesh> owned)
        {
            var mat=new Material(Resources.Load<Shader>("ComerciosIbi")){name="Ibi · Cristal y rótulos"};
            mat.SetTexture("_MainTex",rotulos);
            var mesh=new Mesh{name="Ibi · Oficios de calle"};
            mesh.SetVertices(paneles);mesh.SetNormals(caras);
            mesh.SetUVs(0,muestras);mesh.SetTriangles(triangulos,0);
            mesh.UploadMeshData(true);owned.Add(mesh);
            var go=Studio.Group(raiz,"Comercios").gameObject;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var mr=go.AddComponent<MeshRenderer>();mr.sharedMaterial=mat;
            mr.shadowCastingMode=ShadowCastingMode.Off;
            mr.lightProbeUsage=LightProbeUsage.Off;mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
            Debug.Log("[TT] Ibi · "+locales.Count+" fichas · "+recortes.Count+" piezas de atlas");
            return mat;
        }

        // Vista final con norte hacia -Z. La coordenada cero de la ficha queda a la izquierda
        // del observador, tras la corrección este-oeste de OrientacionIbi.
        void Panel(string id,Vector3 centro,Vector3 derecha,Vector3 arriba)
        {
            bool vidrio=string.IsNullOrEmpty(id);
            float u=0,v=0,w=1,h=1;
            if(!vidrio){
                var q=recortes[id];
                u=(q.x+1f)/rotulos.width;w=(q.w-2f)/rotulos.width;
                v=1-(q.y+q.h-1f)/rotulos.height;h=(q.h-2f)/rotulos.height;
            }
            float emision=vidrio?-1:id=="argeNoche"?2:id=="farmacia"?1:id=="pizza"?.35f:id.StartsWith("plata")?.18f:0;
            int k=paneles.Count;
            var n=Vector3.Cross(derecha,arriba).normalized;
            void V(float a,float b){
                paneles.Add(centro+derecha*(a-.5f)+arriba*(b-.5f));caras.Add(n);
                muestras.Add(new Vector3(u+a*w,v+b*h,emision));
            }
            V(0,0);V(0,1);V(1,1);V(1,0);
            triangulos.Add(k);triangulos.Add(k+1);triangulos.Add(k+2);
            triangulos.Add(k);triangulos.Add(k+2);triangulos.Add(k+3);
        }
        void PlacaLocal(string id,float x,float y,float z,float b,float a)
            =>Panel(id,P(x,y,z),-r*b,U*a);

        void Banderola(string id,float x,float y,float z,float b,float a,bool recortada=false)
        {
            // Dos caras de lectura independiente en una ménsula transversal.
            Box(Iron,x,y-.154f,.163f,.114f,.308f,.145f,Metal);
            foreach(int s in new[]{-1,1}){
                Pipe(Iron,P(x,y+s*.109f,.14f),P(x,y+s*.109f,z-b*.43f),.024f);
                Panel(id,P(x+.061f*s,y,z),s*f*b,U*a);
            }
            if(!recortada)Box(0x5C5955,x,y-a*.5f,z+b*.499f,.115f,a,b,Metal);
            else if(id=="farmacia"){
                Box(0x14553A,x,y-a*.16f,z+b*.48f,.108f,a*.32f,b*.96f,Metal);
                Box(0x14553A,x,y-a*.48f,z+b*.16f,.108f,a*.96f,b*.32f,Metal);
            }
        }

        static float AlturaZocalo(string code)
        {
            if(LadrilloGuillem(code)||code=="PPGL07"||code=="PPGL10")return 3.22f;
            switch(code){
                case "PPSV48":case "PPEM00":case "PPEM02":case "PPEM03":case "PPEM09":
                case "PPEM26":case "PPEM27":case "PPEM28":case "PPEM29":
                case "PPEM34":case "PPEM35":case "PPEM36":case "PPEM43":
                case "PPEM44":case "PPEM50":return 3.21f;
                case "PPSRD":case "PPSR9":case "PPSRG":return 3.21f;
                case "E5":case "M6":case "M29":return 3.42f;
                case "M9":case "M11":case "M42":return 3.2f;
                case "E2":return 1.03f;
                case "M16":case "M17":return 1.15f;
                case "M18A":case "M18B":return 1.4f;
                default:return .798f;
            }
        }
        void RevestirLocal(string code)
        {
            if(code=="M17"){
                for(int i=0;i<24;i++)for(int j=0;j<6;j++)
                    Face(((i+j)&1)==0?0xB0614C:0xDFD0B8,Eje((i+.5f)/24),1.22f+j*.323f,.073f,ancho/24-.01f,.31f,Marble);
            }
            if(code=="M11"||code=="M6"||code=="M35")
                for(int i=0;i<7;i++)Face(code=="M6"?0xAD9076:0xB6A893,0,.24f+i*.479f,.071f,ancho,.013f);
            if(local==null)return;
            switch(local.modelo){
                case "maseros":
                    Face(0x559BC3,0,-1,.064f,ancho,4.23f,Revestimiento);
                    Face(0xDAC5B6,0,-1,.065f,ancho,2.088f);
                    for(int i=0;i<13;i++)for(int j=0;j<5;j++)
                        Face((i+j)%3==0?0x682F32:0x793537,Eje((i+.5f)/13),-.69f+j*.352f,.073f,ancho/13-.018f,.337f,Marble);
                    break;
                case "farmacia":
                    Face(0x504941,0,-1,.064f,ancho,4.36f);
                    for(int i=0;i<9;i++)for(int j=0;j<8;j++)
                        Face((i+j)%3==0?0x3D3B3B:0x393834,Eje((i+.5f)/9),-.9f+j*.53f,.074f,ancho/9-.012f,.522f,Zinc);
                    for(int i=0;i<3;i++)Planter((i-1)*1.02f,4.24f,.62f);
                    break;
                case "rico":case "cafe":
                    Face(0xA09686,0,-.8f,.064f,ancho,4.05f,Marble);
                    for(int i=0;i<22;i++)Face(0x887D6A,Eje((i+.5f)/22),-.63f,.068f,.011f,3.8f);
                    break;
            }
        }
        bool BajoLocal(int i,float x,float y,float b,float a)
        {
            if(local==null)return false;
            if(local.modelo=="ficha"){
                if(i!=local.vano && i!=local.puerta)return false;
                int tono=Pigmento(local.marco);
                string m=local.tipo=="pharmacy"?"botica":local.tipo=="pastry"?"dulces":local.tipo=="shop"?"tienda":"despacho";
                Vitrina(x,y,b,a,tono,i==local.puerta?"puerta":m);
                if(i!=local.vano)return true;
                float px=Eje(local.eje),h=y+local.cota,z=local.vuelo;
                switch(local.soporte){
                    case "banderola":case "cruz":
                        Banderola(local.arte,px,h,z,local.ancho,local.alto,local.soporte=="cruz");break;
                    case "toldo":
                        Toldo(px,h+.489f+local.alto*.5f,local.ancho,z,local.arte,local.alto);break;
                    default:
                        Box(tono,px,h-local.alto*.5f,z,local.ancho,local.alto,.085f,Metal);
                        PlacaLocal(local.arte,px,h,z+.008f,local.ancho,local.alto);break;
                }
                return true;
            }
            if(local.tipo=="archive"&&local.soporte=="galeria"){
                GaleriaArchivo(i,x,y,b);return true;
            }
            if(local.tipo=="pharmacy"){
                Vitrina(x,y,b,a,0x211F20,i==0?"botica":"puerta");
                if(i==local.puerta && local.soporte=="cruz"){
                    Banderola(local.arte,Eje(local.eje),4.73f,.857f,.968f,.968f,true);
                    // Letras metálicas y terminal del paño entre los dos vanos.
                    PlacaLocal("botica",Eje(.452f),y+1.574f,.143f,.233f,2.067f);
                    float u=Eje(.514f);
                    Box(0x949795,u,y+.847f,.168f,.269f,.782f,.093f,Metal);
                    Face(0x1B252D,u,y+1.36f,.175f,.205f,.181f);
                    Face(0xB42926,u,y+1.16f,.177f,.109f,.052f);
                    Box(0x383839,u,y+.93f,.191f,.17f,.067f,.026f,Metal);
                    for(int j=0;j<2;j++)Box(0x45473F,Eje(local.eje),4.629f+j*.059f,.41f,.112f,.041f,.347f,Metal);
                }
                return true;
            }
            if(local.soporte=="escaparate"&&i==local.vano){
                Vitrina(x,y,b,a-.18f,0x312F2C,"anuncios");
                Box(0x292925,x,y+a-.174f,.302f,b+.075f,.497f,.263f,Metal);
                PlacaLocal(local.arte,x,y+a+.071f,.311f,b,.467f);
                return true;
            }
            if(local.soporte=="toldo"){
                bool tienda=local.tipo=="pastry";
                Vitrina(x,y,b,a-.1f,0x244D3E,tienda?"dulces":"puerta");
                if(i==local.vano)Toldo(x,3.19f,b+.296f,tienda?1.46f:1.04f,local.arte);
                if(!tienda&&i==1)Planter(x-.49f,y+.06f,.49f);
                if(tienda)Mesas(x,y,b);
                return true;
            }
            if(local.modelo=="rnb"){
                Vitrina(x,y,b,a,0x71412A,i==0?"puerta":"despacho");
                if(i==local.vano)Banderola(local.arte,Eje(local.eje),2.72f,.657f,.864f,.753f);
                return true;
            }
            if(local.modelo=="maseros"&&i==local.vano){
                Vitrina(x,y,b,a,0x512A1E,"puerta");
                Toldo(Eje(.277f),3.12f,2.56f,.87f,null);
                float u=Eje(.458f);
                Box(0x29465E,u,y+.88f,.183f,.29f,1.725f,.129f,Metal);
                PlacaLocal(local.arte,u,y+1.743f,.19f,.262f,1.694f);
                Banderola("medallon",Eje(.285f),4.88f,.744f,.682f,.682f,true);
                return true;
            }
            return false;
        }

        void RemateLocal(int i,float x,float y,float b,float a)
        {
            if(local==null)return;
            switch(local.modelo){
                case "casal" when i==local.vano:
                    float u=x+1.566f;
                    Box(0x9E815F,u,y+1.033f,.198f,.942f,.447f,.137f,Marble);
                    PlacaLocal(local.arte,u,y+1.26f,.205f,.923f,.425f);
                    Arco(x,y+a,b*.5f,.172f,Stone,0x684A30,.203f);
                    for(int s=-1;s<=1;s+=2){
                        float t=x+s*.446f;
                        Box(0x6E452A,t,y+1.24f,.171f,.407f,.671f,.064f,Wood);
                        Face(0x251C17,t,y+1.29f,.182f,.32f,.578f);
                        for(int j=-1;j<2;j++)Face(0x83684D,t+j*.087f,y+1.29f,.19f,.021f,.578f,Metal);
                        for(int j=0;j<3;j++)Face(0x83684D,t,y+1.318f+j*.244f,.196f,.323f,.026f,Metal);
                        Box(Brass,x+.153f*s,y+.942f,.226f,.053f,.224f,.115f,Metal);
                        for(int j=0;j<4;j++)Stroke(Stone,x,y+a+.21f,x+s*(.11f+j*.06f),y+a+.62f-j*.058f,.209f,.062f,Marble);
                    }
                    Box(0xB69666,x,y+a+.147f,.25f,.295f,.282f,.173f,Marble);
                    break;
                case "arge" when i==local.vano:
                    // Verja de forja en arco y placa colgada bajo el balcón.
                    for(int j=0;j<3;j++){
                        float rad=b*(.47f-.052f*j);
                        for(int k=0;k<16;k++){
                            float t=k*PI/16,tt=t+PI/16;
                            Stroke(Iron,x+rad*Cos(t),y+a-.92f+rad*Sin(t),
                                x+rad*Cos(tt),y+a-.92f+rad*Sin(tt),.215f,.037f,Metal);
                        }
                    }
                    float h=2.60f;
                    Panel(local.arte,P(x,h,.57f),-r*1.064f,(U+.223f*f)*.684f);
                    Panel("argeNoche",P(x,h,.574f),-r*1.064f,(U+.223f*f)*.684f);
                    for(int s=-1;s<=1;s+=2)Pipe(Dark,P(x+s*.382f,3.389f,.524f),P(x+s*.382f,h+.252f,.612f),.012f);
                    Pipe(Dark,P(x,3.352f,.473f),P(x,3.111f,.876f),.024f);
                    Box(Dark,x,3.018f,.919f,.261f,.115f,.192f,Metal);
                    Box(0xFFEAC1,x,3.011f,.897f,.216f,.032f,.144f,14);
                    break;
                case "aocd" when i==local.vano:
                    Box(0x837E73,x,y+a-.69f,.175f,b+.043f,.711f,.121f,Metal);
                    PlacaLocal(local.arte,x,y+a-.421f,.18f,b-.073f,.41f);
                    for(int j=-8;j<=8;j++)Face(0x343338,x+j*b/18f,y+a-.204f,.181f,.014f,.203f,Metal);
                    break;
                case "pizza" when i==local.vano:
                    Box(0x457647,Eje(local.eje),3.499f,.641f,2.658f,.685f,.241f,Metal);
                    PlacaLocal(local.arte,Eje(local.eje),3.842f,.653f,2.639f,.662f);
                    break;
            }
        }

        // La pared de colisión permanece intacta. El fondo, la mercancía y
        // los montantes están en planos distintos, detrás del vidrio exterior.
        void Vitrina(float x,float y,float b,float a,int marco,string interior)
        {
            float d=interior=="puerta"?.279f:.424f;
            Box(0x241F1D,x,y,.113f,b,a,.06f,Wood);
            Box(0x4C4032,x,y,d,b,.091f,d-.067f,Marble);
            Box(marco,x,y+a-.09f,d,b,.094f,d-.06f,Metal);
            for(int s=-1;s<=1;s+=2)Box(marco,x+s*(b-.083f)*.5f,y,d,.092f,a,d-.066f,Metal);
            Box(0xFFE2AD,x,y+a-.111f,d-.036f,b-.223f,.022f,.091f,14);
            float eje=x+b*(interior=="anuncios"?-.151f:interior=="dulces"?.206f:0);
            Box(marco,eje,y,d+.011f,.068f,a,.082f,Metal);
            Box(marco,x,y+a-.455f,d+.01f,b,.072f,.076f,Metal);
            Box(marco,x,y+.089f,d,b,.189f,.079f,Metal);
            if(interior=="puerta"||interior=="despacho"){
                // Fondo en sombra, reflejo lateral del acceso y pavimento.
                Face(0x433833,x,y+.743f,.128f,b*.84f,a-.82f,Wood);
                Face(0x282425,x+b*.081f,y+.758f,.135f,b*.651f,a-.939f,Wood);
                for(int s=-1;s<=1;s+=2)Box(0x8B6C51,x+s*b*.328f,y+.77f,.15f,.021f,a-.88f,.027f,Wood);
                Face(0xC5AC88,x-.05f,y+a-.291f,.137f,.297f,.049f,14);
                Box(marco,x,y,d-.033f,b-.1f,.724f,.052f,Wood);
                for(int s=-1;s<=1;s+=2){
                    Box(0x110E0C,x+s*b*.238f,y+.088f,d-.02f,b*.38f,.521f,.042f,Wood);
                    Box(marco,x+s*b*.238f,y+.109f,d-.005f,b*.36f,.483f,.05f,Wood);
                    Box(0xAC9D84,x+s*.098f,y+.882f,d+.071f,.031f,.374f,.088f,Metal);
                }
            }else if(interior=="escaparate"||interior=="tienda"){
                // Dos planos de vidrio y una segunda crujía oscura, sin
                // atribuir productos ni nombres a los huecos sin identificar.
                Face(0x171C1D,x,y+.31f,.126f,b-.19f,a-.51f,Pane);
                int n=Max(1,RoundToInt(b/1.26f));
                for(int j=1;j<n;j++)Box(marco,x+b*(j/(float)n-.5f),y,d,.041f,a,.082f,Metal);
                if(interior=="tienda"){
                    for(int k=0;k<3;k++){
                        float nivel=y+.45f+k*.43f;
                        Box(0xA29984,x,nivel,.335f,b-.21f,.031f,.196f,Metal);
                        for(int j=-4;j<=4;j++){
                            float u=x+j*(b-.35f)/9,h=.134f+Abs((7*j+k*11)%4)*.042f;
                            Box((j+k)%2==0?0xD4B682:0xBB9781,u,nivel+.033f,.273f,Min(.125f,b*.064f),h,.103f);
                            Face(0xF2E4C0,u,nivel+.088f,.282f,Min(.113f,b*.062f),.055f);
                        }
                    }
                }
            }else if(interior=="anuncios"){
                for(int i=-2;i<=2;i++)for(int j=0;j<5;j++){
                    int k=Abs(i*19+j*7);
                    float u=x+i*b*.181f,v=y+.353f+j*.346f;
                    Box(0xDAD6C2,u,v,.261f,b*.149f,.304f,.033f);
                    Face(k%2==0?0x887563:0x9D7854,u,v+.117f,.268f,b*.131f,.123f);
                    Face(k%3==0?0x607880:0x9FA8BF,u,v+.199f,.273f,b*.131f,.038f);
                    Face(0x3D635A,u,v+.269f,.269f,b*.149f,.035f);
                    for(int l=0;l<3;l++)Face(0x635548,u,v+.03f+l*.025f,.271f,b*(.106f-.012f*l),.009f);
                    for(int l=0;l<=k%3;l++)Face(0x3C3938,u-.112f+.097f*l,v+.146f,.278f,.056f,.032f);
                }
            }else{
                bool botica=interior=="botica";
                int estantes=botica?4:3;
                for(int j=0;j<estantes;j++){
                    float v=y+.428f+j*.388f;
                    Box(botica?0xE2DFCE:0xB7976C,x,v,.329f,b-.227f,.047f,.206f,Metal);
                    int n=botica?11:14;
                    for(int i=1;i<=n;i++){
                        if(!botica&&i>9)continue;
                        float t=x+b*(i/(n+1f)-.5f),h=.14f+.034f*((i+j)%3);
                        if(botica){
                            Box(0xDBDDCE,t,v+.05f,.284f,.105f,h,.073f);
                            Face((i+j)%3==0?0x4A7C78:0x83B359,t,v+.094f,.289f,.106f,.049f);
                        }else{
                            Box(0x965132,t,v+.05f,.286f,.207f,.098f,.129f,Wood);
                            Box((i+j)%3==0?0x67402B:0xD69D58,t,v+.147f,.278f,.18f,.049f,.113f);
                            Box(0xFFE2AC,t,v+.194f,.251f,.085f,.018f,.076f);
                        }
                    }
                }
            }
            PlacaLocal(null,x,y+a*.5f,d-.041f,b-.11f,a-.098f);
        }

        void GaleriaArchivo(int i,float x,float y,float b)
        {
            float a=Max(1.75f,3.33f-y-b*.5f),rad=b*.5f;
            Face(0x634A38,x,y,.106f,b,a,Wood);
            Arco(x,y+a,rad,rad,Stone,0x372F29,.117f);
            for(int j=0;j<16;j++){
                float t=j*PI/16,v=t+PI/16;
                Vector3 A(float ang,float z,float dr=0)=>P(x-(rad+dr)*Cos(ang),y+a+(rad+dr)*Sin(ang),z);
                Quad(Stone,A(t,.14f),A(t,.464f),A(v,.464f),A(v,.14f),Marble);
                Quad(0xE1CFAF,A(t,.465f),A(t,.465f,.121f),A(v,.465f,.121f),A(v,.465f),Marble);
                if(j%4==0)Pipe(0x7E7767,P(x,y+a,.371f),A(t,.371f),.014f);
            }
            for(int s=-1;s<=1;s+=2){
                Box(Stone,x+s*(rad+.057f),y,.464f,.137f,a,.384f,Marble);
                Box(0xE1CFAF,x+s*(rad+.057f),y+a-.126f,.502f,.236f,.139f,.415f,Marble);
            }
            Box(0xB57651,x,y,.458f,b,.055f,.382f,Marble);
            for(int j=-1;j<=1;j++){
                float u=x+j*.733f;
                Box(0x2F241D,u,y+.948f,.179f,.603f,.816f,.068f,Wood);
                Face(0xE5DBC3,u,y+.976f,.19f,.532f,.757f);
                Face((i+j)%2==0?0x617887:0xC6A777,u,y+1.051f,.192f,.464f,.609f);
                for(int k=-1;k<=1;k++)Face(Abs(i+j+k)%2==0?0x725244:0x9D7957,u+k*.142f,y+1.051f,.194f,.146f,.173f+.085f*(k+1));
            }
            if(i==1){
                for(int s=-1;s<=1;s+=2)Stroke(Walnut,x+s*.353f,y+.047f,x,y+1.693f,.285f,.051f,Wood);
                Box(0x3A2414,x,y+.649f,.32f,.746f,.824f,.049f,Wood);
                Face(0xD1BA94,x,y+.686f,.326f,.67f,.744f);
                Face(0x89583F,x,y+.821f,.331f,.549f,.528f);
            }else{
                Box(Walnut,x,y+.74f,.334f,1.776f,.106f,.146f,Wood);
                for(int s=-1;s<=1;s+=2)Box(0x4A2814,x+.733f*s,y,.302f,.071f,.745f,.092f,Wood);
            }
            PlacaLocal(null,x,y+a*.5f,.373f,b,a);
            Box(0x483329,x,y+a-.039f,.402f,b,.054f,.073f,Wood);
            Box(0x483329,x,y,.402f,.047f,a,.073f,Wood);
            Box(Iron,x,y+a+rad+.16f,.586f,.208f,.133f,.571f,Metal);
            Box(0xFFE1AD,x,y+a+rad+.136f,.563f,.182f,.027f,.152f,14);
        }

        void Toldo(float x,float y,float b,float vuelo,string arte,float alto=.219f,bool rayasAzules=false)
        {
            int n=CeilToInt(b/.174f);
            float caida=arte==null?.43f:.489f;
            for(int j=0;j<n;j++){
                float l=x-b*.5f+b*j/n,h=l+b/n;
                int col=rayasAzules?(j%2==0?0x22395F:0x758BA4):arte=="nouClavel"?(j%2==0?0x982129:0xA61D26):
                    arte=="morToldo"?(j%2==0?0xA33043:0xE3BFA0):arte==null&&j%2==0?0xC4AD7B:0xE0DAD0;
                var A=P(l,y,.107f);var B=P(l,y-caida,vuelo);
                var C=P(h,y-caida,vuelo);var D=P(h,y,.107f);
                Quad(col,A,B,C,D,Cloth);Quad(col,D,C,B,A,Cloth);
                float fleco=arte==null?.083f:alto;
                Face(col,(l+h)*.5f,y-caida-fleco,vuelo,b/n,fleco,Cloth);
                for(int k=0;k<4;k++){
                    Vector3 Borde(int t,float f)=>P(l+b*t/(4*n),y-caida-fleco-f,vuelo);
                    Quad(col,Borde(k,.062f*Sin(k*PI/4)),Borde(k,0),Borde(k+1,0),Borde(k+1,.062f*Sin((k+1)*PI/4)),Cloth);
                }
            }
            for(int s=-1;s<=1;s+=2){
                float u=x+s*(b-.067f)*.5f;
                Pipe(Iron,P(u,y,.123f),P(u,y-caida,vuelo),.019f,5);
                Pipe(Iron,P(u,y-caida-.147f,.123f),P(u,y-caida,vuelo),.014f,5);
            }
            if(arte!=null)PlacaLocal(arte,x,y-caida-alto*.5f,vuelo+.01f,b-.075f,alto-.006f);
        }

        void Mesas(float x,float y,float b)
        {
            // En Trinquet quedan libres las dos hojas de la izquierda.
            for(int j=0;j<2;j++){
                float u=x-(.09f+.286f*j)*b,d=1.044f,pie=Piso(u,d);
                Box(0xC5B599,u,pie+.704f,d+.293f,.645f,.042f,.591f,Metal);
                Pipe(Iron,P(u,pie,d),P(u,pie+.715f,d),.039f);
                Box(Iron,u,pie,d+.192f,.432f,.034f,.388f,Metal);
                for(int s=-1;s<=1;s+=2){
                    float t=u+s*.451f,v=Piso(t,d);
                    Box(0x24574D,t,v+.412f,d+.167f,.362f,.041f,.365f,Metal);
                    Box(0x24574D,t+s*.168f,v+.57f,d+.162f,.036f,.247f,.346f,Metal);
                    for(int k=-1;k<=1;k+=2)for(int m=-1;m<=1;m+=2){
                        float px=t+k*.164f,pz=d+m*.149f;
                        Pipe(0xB6B6B6,P(px,Piso(px,pz),pz),P(px,v+(k==s?.837f:.421f),pz),.015f,5);
                    }
                }
            }
        }
    }
}
