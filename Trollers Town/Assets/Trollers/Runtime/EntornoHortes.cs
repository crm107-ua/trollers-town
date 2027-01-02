using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static TT.LesHortes;

namespace TT
{
    internal static partial class LesHortes
    {
        internal enum Uso { Coche, Rampa, Banco, Tobogan, Muelle, Arbol, Cipres, Foco, Contenedor }
        // Ejes de las dos plataformas oblicuas. La distancia longitudinal
        // avanza hacia Banyeres en el aparcamiento y hacia el fondo en la plaza.
        internal static Vector3 Solar(float x,float z,float angulo,float lado,float fondo){
            var p=Quaternion.Euler(0,angulo,0)*new Vector3(lado,0,fondo);
            return PlazaSolids.Pie(x+p.x,z+p.z);
        }
        internal static Vector3 Oeste(float x,float d)=>Solar(-321,-80,36,x,d);
        internal static Vector3 Sarga(float x,float d)=>Solar(-235,2,22,x,d);

        // Una planta común para la malla, la física local y RoomBake.
        internal static IEnumerable<(Uso tipo,Vector3 pie,Quaternion giro,Vector3 talla,int color)> Equipamiento()
        {
            (Uso,Vector3,Quaternion,Vector3,int) Pieza(Uso tipo,Vector3 p,float yaw,float w,float h,float d,int color=0)
                =>(tipo,p,Quaternion.Euler(0,yaw,0),new Vector3(w,h,d),color);
            Vector3 Suelo(float x,float z)=>PlazaSolids.Pie(x,z);
            int[] pintura={0xE2DFD7,0x76828B,0xA13F34,0x354153,0xCAC9C4,0x434844};
            int k=0;
            foreach(var (fila,plazas) in new (int,int[])[]{
                (0,new[]{0,2,7,8,13,16,19}), (1,new[]{2,3,6,11,14,15,18}),
                (2,new[]{0,4,9,10,12,17}), (3,new[]{1,3,7,8,16,19}),
                (4,new[]{2,5,8,14,18})}){
                foreach(int i in plazas){
                    yield return Pieza(Uso.Coche,Oeste(Filas[fila],14.3f+2.6f*i),36+180*((i+fila)%2),
                        4.12f,1.42f,1.78f,pintura[k++%6]);
                }
            }
            foreach(int i in new[]{0,2,3,4,9,10})
                yield return Pieza(Uso.Coche,Suelo(-96,-151+2.8f*i),24,4.12f,1.42f,1.78f,pintura[k++%6]);
            foreach(int i in new[]{1,4,6,7,12,13,15})
                yield return Pieza(Uso.Coche,Suelo(-82,-153+2.6f*i),180,4.12f,1.42f,1.78f,pintura[k++%6]);
            foreach(float z in new[]{-162,-156})
                yield return Pieza(Uso.Rampa,Suelo(-133,z),0,4,1.6f,3.8f);
            yield return Pieza(Uso.Rampa,Suelo(-117,-159),180,4,1.6f,7);
            foreach(float z in new[]{-146f,-119f})
                yield return Pieza(Uso.Foco,Suelo(-79.2f,z),90,.19f,8,.19f,1);
            foreach(float x in new[]{-138f,-111f})
                yield return Pieza(Uso.Foco,Suelo(x,-168),0,.19f,8,.19f);
            foreach(float x in new[]{-108f,-115f})
                foreach(float z in new[]{-126f,-138f})
                    yield return Pieza(Uso.Cipres,Suelo(x,z),0,.32f,5,.32f);
            foreach(float z in new[]{-154f,-111f})
                foreach(float x in new[]{-97f,-82f})
                    yield return Pieza(Uso.Arbol,Suelo(x,z),0,.36f,5,.36f,0x8468A1);
            for(int i=0;i<4;i++)
                yield return Pieza(Uso.Contenedor,Suelo(-91+1.65f*i,-105),0,1.45f,1.59f,1.31f,
                    i<2?0x397450:i==2?0x426986:0xDAAF37);
            foreach(float d in new[]{5f,28,54})
                yield return Pieza(Uso.Arbol,Oeste(-2.2f,d),0,.39f,5,.39f,0x65853E);
            for(int i=0;i<10;i++){
                float a=i*PI/5;
                yield return Pieza(Uso.Arbol,Suelo(-125+15*Cos(a),-159+13*Sin(a)),0,.19f,3,.19f,0x86A94E);
            }
            foreach(int s in new[]{-1,1}){
                for(int i=0;i<3;i++){
                    yield return Pieza(Uso.Banco,Sarga(s*8,-4+i*5),22+90*s,1.91f,.86f,.58f);
                    yield return Pieza(Uso.Arbol,Sarga(s*10.4f,-5+i*6),0,.29f,4,.29f,0x709445);
                }
                yield return Pieza(Uso.Banco,Sarga(s*4.5f,8.5f),22,1.91f,.86f,.58f);
            }
            foreach(float x in new[]{-9f,4,9})
                yield return Pieza(Uso.Arbol,Sarga(x,-9),0,.32f,4,.32f,0x759149);
            yield return Pieza(Uso.Tobogan,Sarga(-1,1),22,5.4f,1.6f,1.08f);
            yield return Pieza(Uso.Muelle,Sarga(4,-2),-8,1,.92f,.45f);
        }
        internal static readonly float[] Filas={1.9f,11.1f,16.9f,27.1f,32.9f};
    }

    internal sealed partial class FacadeRelief
    {
        void BaseHortes(Vector3 centro,float giro)
        {
            o=centro;r=Quaternion.Euler(0,giro,0)*Vector3.right;f=Vector3.Cross(U,r);
        }

        // Rectángulos teselados sobre la rasante, incluidos pintura y alcorques.
        void PisoHortes(int color,float x,float d,float anchoP,float largo,float h=.045f,byte mat=0)
        {
            Vector2 Esquina(float u,float v){
                var p=P(x+u*anchoP,0,v*largo-d);
                return new Vector2(p.x,p.z);
            }
            rasante.Pavimentar(this,Esquina(-.5f,.5f),Esquina(-.5f,-.5f),
                Esquina(.5f,-.5f),Esquina(.5f,.5f),h,color,mat);
        }
        void BloqueHortes(int color,float x,float y,float z,float w,float h,float d,byte mat=0)
        {
            Box(color,x,y,z+d/2,w,h,d,mat);
            float a=z-d/2;
            Quad(color,P(x+w/2,y,a),P(x+w/2,y+h,a),P(x-w/2,y+h,a),P(x-w/2,y,a),mat);
        }
        void AparcarHortes()
        {
            const int asfalto=0x817E79,cal=0xE4DECC;
            BaseHortes(Oeste(0,0),36);
            PisoHortes(asfalto,19,39,40,64);
            BaseHortes(PlazaSolids.Pie(-278,-20),0);
            PisoHortes(asfalto,0,2.5f,7.8f,19,.061f);
            for(int i=-3;i<=3;i++)PisoHortes(cal,i,-5.7f,.45f,3.8f,.087f);
            BaseHortes(Oeste(0,0),36);
            PisoHortes(asfalto,9,4,20,6,.05f);
            foreach(float x in Filas)
                for(int i=0;i<=20;i++)PisoHortes(cal,x,13+2.6f*i,4.64f,.095f,.076f);
            foreach(float x in new[]{14f,30f}){
                PisoHortes(0xDCCEB9,x,39,1.21f,52,.077f);
                PisoHortes(0xA38966,x,39,.94f,51.7f,.092f);
            }
            // Hojas abiertas recogidas contra los lados de la entrada.
            foreach(int s in new[]{-1,1}){
                BaseHortes(PlazaSolids.Pie(-278+s*4,-18.5f),90);
                for(int j=0;j<=16;j++)
                    BloqueHortes(Dark,.18f*j,-.08f,0,.052f,2.52f,.065f,Metal);
                foreach(float h in new[]{.2f,1.08f,2.28f})
                    BloqueHortes(Dark,1.44f,h,0,2.96f,.09f,.074f,Metal);
            }
            // Entrada oriental con las plazas en espiga junto a la verja.
            BaseHortes(PlazaSolids.Pie(-89,-132),0);
            // La verja se quiebra al sur. Retirar también el asfalto del chaflán.
            Vector3 Borde(int i,int j){
                float d=j-24,l=-9.5f+.765f*Max(0,d-8);
                float x=Lerp(l,10.5f,i/15f);
                return P(x,Piso(x,-d)+.046f,-d);
            }
            for(int j=0;j<46;j++)
                for(int i=0;i<15;i++)
                    Quad(asfalto,Borde(i,j),Borde(i,j+1),Borde(i+1,j+1),Borde(i+1,j));
            PisoHortes(0xC68A69,-13,0,6,10,.065f,Tile);
            for(int i=0;i<=16;i++)PisoHortes(cal,7,-22.3f+i*2.6f,4.66f,.11f,.079f);
            for(int i=0;i<=11;i++){
                if(i>=6&&i<=8)continue;
                BaseHortes(PlazaSolids.Pie(-96,-152.4f+2.8f*i),24);
                PisoHortes(cal,0,0,5,.11f,.079f);
            }
            foreach(float z in new[]{-126f,-138f})
                for(int i=0;i<8;i++)MasaE(PlazaSolids.Pie(-107-i*1.41f,z),.89f,1.37f,.87f,0x63833C,i,true);
        }

        void TurismoHortes(int color)
        {
            BloqueHortes(0x292D30,0,.19f,0,4.13f,.23f,1.76f);
            BloqueHortes(color,0,.39f,0,4.15f,.48f,1.79f,Metal);
            BloqueHortes(0x39464E,-.19f,.86f,0,2.38f,.51f,1.56f,Pane);
            BloqueHortes(color,-.19f,1.36f,0,2.38f,.085f,1.59f,Metal);
            foreach(int s in new[]{-1,1}){
                float a=1.19f*s-.19f,b=a+s*.48f;
                var p=P(a,1.37f,.78f);var q=P(b,.86f,.78f);
                if(s<0)(p,q)=(q,p);
                Quad(0x445861,q,p,p-f*1.56f,q-f*1.56f,Pane);
                foreach(int t in new[]{-1,1}){
                    var u=P(s*1.32f,.34f,t*.74f);
                    Pipe(0x252326,u,u+t*f*.21f,.33f,12);
                    Pipe(0xA1A19B,u+t*f*.21f,u+t*f*.23f,.18f);
                    BloqueHortes(s==1?0xFFF2CD:0xAA2921,s*2.08f,.6f,t*.56f,.04f,.17f,.44f);
                    var v=P(a,1.37f,t*.78f);var w=P(b,.86f,t*.78f);
                    Pipe(color,v,w,.042f);
                    var c=P(a,.86f,t*.78f);
                    Quad(0x39464E,v,c,w,v,Pane);Quad(0x39464E,v,w,c,v,Pane);
                }
                BloqueHortes(color,-.2f,.86f,s*.79f,.083f,.51f,.042f);
                BloqueHortes(0xD7D1C0,s*2.09f,.48f,0,.04f,.12f,.47f);
            }
        }
        void RampaHortes(float fondo)
        {
            float d=fondo/2;
            BloqueHortes(0xB6AFA4,-1.55f,-.15f,0,.9f,1.79f,fondo);
            Pipe(0x777572,P(-1.11f,1.65f,-d),P(-1.11f,1.65f,d),.055f);
            Vector3 Curva(int i,float z){
                float a=i*PI/24;
                return P(2-3.1f*Cos(a),.12f+1.52f*(1-Sin(a)),z);
            }
            for(int i=0;i<12;i++){
                var a=Curva(i,-d);var b=Curva(i+1,-d);
                Quad(0xCDC7B9,a,b,b+f*fondo,a+f*fondo);
                for(int s=-1;s<=1;s+=2){
                    int j=s==1?i:i+1;
                    var u=Curva(j,d*s);var v=Curva(j+s,d*s);
                    Quad(0xE2DFD1,u,v,new Vector3(v.x,o.y-.15f,v.z),new Vector3(u.x,o.y-.15f,u.z));
                }
            }
        }

        void DragonSarga()
        {
            const int verde=0x5D9C46,amarillo=0xF5AE23;
            BloqueHortes(verde,-.7f,1.43f,0,1.44f,.13f,1.1f);
            for(int i=0;i<6;i++)BloqueHortes(amarillo,-2.61f+.2f*i,.12f+.23f*i,0,.24f,.08f,.96f);
            for(int s=-1;s<=1;s+=2){
                float z=.51f*s;
                Pipe(verde,P(-2.66f,.69f,z),P(-1.39f,2.13f,z),.068f);
                Pipe(verde,P(-2.66f,.69f,z),P(-2.66f,0,z),.068f);
                BloqueHortes(verde,-.77f,0,z,1.6f,2.03f,.12f);
                Pipe(amarillo,P(-.56f,1.85f,z),P(-.37f,2.71f,z),.26f);
                MasaE(P(-.17f,2.43f,z),.52f,.65f,.14f,amarillo,4,false);
                BloqueHortes(Ivory,-.21f,2.72f,z+s*.15f,.23f,.23f,.065f);
                BloqueHortes(Dark,-.18f,2.78f,z+s*.19f,.095f,.105f,.034f);
                BloqueHortes(amarillo,.24f,2.47f,z,.41f,.25f,.31f);
                BloqueHortes(verde,-.68f,1.9f,z,.64f,.35f,.2f);
                for(int j=0;j<3;j++)
                    Pipe(0xDC572E,P(-1.43f+.34f*j,2,z),P(-1.51f+.34f*j,2.29f,z),.092f);
                Pipe(verde,P(.03f,1.69f,z),P(2.16f,.45f,z),.12f);
                Pipe(verde,P(2.16f,.45f,z),P(2.67f,.42f,z),.12f);
            }
            var a=P(0,1.56f,-.5f);var b=P(2.16f,.32f,-.5f);
            Quad(amarillo,a,b,b+f,a+f);Quad(amarillo,a+f,b+f,b,a);
            BloqueHortes(amarillo,2.42f,.25f,0,.55f,.08f,1);
        }

        void EntornoHortes()
        {
            AparcarHortes();
            BaseHortes(Sarga(0,0),22);
            PisoHortes(0xB65445,0,0,14,15,.063f);
            PisoHortes(0x638271,0,0,10,9,.087f);
            foreach(float x in new[]{-10.4f,10.4f})PisoHortes(0x7B923F,x,0,2.8f,16,.059f);
            BaseHortes(PlazaSolids.Pie(-125,-159),0);
            Vector3 Arena(int i,int j){
                float a=i*PI/36,x=j*1.48f*Cos(a),z=j*1.48f*Sin(a);
                return P(x,Piso(x,z)+.051f,z);
            }
            for(int i=0;i<72;i++)
                for(int j=0;j<11;j++)
                    Quad(0xCCB895,Arena(i,j),Arena(i,j+1),Arena(i+1,j+1),Arena(i+1,j));
            PisoHortes(0xBCB9B0,0,0,21,11,.089f);
            int k=0;
            foreach(var pieza in Equipamiento()){
                o=pieza.pie;r=pieza.giro*Vector3.right;f=Vector3.Cross(U,r);
                int color=pieza.color;
                switch(pieza.tipo){
                    // Cars are runtime entities now. Keeping their baked mesh
                    // here would duplicate every vehicle and leave an
                    // un-drivable collider underneath the new fleet.
                    case Uso.Coche: break;
                    case Uso.Rampa: RampaHortes(pieza.talla.z);break;
                    case Uso.Tobogan: DragonSarga();break;
                    case Uso.Muelle:
                        for(int i=0;i<32;i++){
                            Vector3 Espira(int j)=>P(.11f*Cos(j*.78f),.09f+j*.013f,.11f*Sin(j*.78f));
                            Pipe(0x353639,Espira(i),Espira(i+1),.027f);
                        }
                        BloqueHortes(0xF1A62F,0,.49f,0,.91f,.14f,.38f);
                        MasaE(P(.33f,.54f,0),.21f,.54f,.13f,0xCC4939,3,false);
                        Pipe(0x383939,P(.31f,.85f,-.29f),P(.31f,.85f,.29f),.038f);
                        break;
                    case Uso.Banco:
                        foreach(float x in new[]{-.73f,.73f}){
                            BloqueHortes(Dark,x,0,0,.085f,.51f,.46f);
                            Pipe(Dark,P(x,.39f,-.2f),P(x,.95f,-.28f),.04f);
                        }
                        for(int j=0;j<4;j++){
                            BloqueHortes(0xAB5031,0,.49f,.2f-.12f*j,1.91f,.06f,.11f,Wood);
                            BloqueHortes(0xAC4930,0,.59f+.096f*j,-.21f-.02f*j,1.91f,.083f,.06f,Wood);
                        }
                        break;
                    case Uso.Arbol:
                        float tam=pieza.talla.y/5;
                        Pipe(0x72583D,o,o+U*(3.25f*tam),.164f*tam);
                        for(int j=0;j<5;j++){
                            float a=j*1.257f+k*.11f;
                            var p=o+(U*(2.85f+.37f*Sin(a*3))+r*Cos(a)*1.26f+f*Sin(a)*1.26f)*tam;
                            Pipe(0x705238,o+U*(2.25f*tam),p+U*tam,.086f*tam);
                            MasaE(p,1.91f*tam,2.91f*tam,1.95f*tam,j==0?0x58793D:color,k++,true);
                        }
                        break;
                    case Uso.Cipres:
                        Pipe(0x614A32,o,o+U*2,.15f);
                        MasaE(o+U*.72f,.94f,6.94f,.94f,0x52712D,k++,true);
                        break;
                    case Uso.Foco:
                        Pipe(Dark,o,o+U*8,.105f);
                        if(color==1){
                            for(int s=-1;s<=1;s+=2){
                                Pipe(Dark,P(0,8,0),P(s*.57f,8.52f,0),.053f);
                                Pipe(Dark,P(s*.57f,8.52f,0),P(s*1.46f,8.66f,0),.047f);
                                BloqueHortes(Dark,s*1.46f,8.55f,0,.81f,.19f,.44f);
                                BloqueHortes(Ivory,s*1.46f,8.49f,0,.69f,.08f,.36f,Warm);
                            }
                            break;
                        }
                        Pipe(Dark,P(-1,8,0),P(1,8,0),.056f);
                        for(int j=-1;j<=1;j++){
                            BloqueHortes(Dark,j*.76f,8,0,.58f,.41f,.25f);
                            BloqueHortes(Ivory,j*.76f,8.05f,-.14f,.49f,.31f,.04f,Warm);
                        }
                        break;
                    case Uso.Contenedor:
                        BloqueHortes(color,0,.02f,0,1.45f,1.21f,1.31f);
                        MasaE(o+U*.97f,.74f,.85f,.66f,color,3,false);
                        BloqueHortes(Dark,0,1.32f,-.65f,.56f,.19f,.065f);
                        break;
                }
            }
        }
    }
}
