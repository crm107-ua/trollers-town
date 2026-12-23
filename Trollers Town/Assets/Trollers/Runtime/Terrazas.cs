using UnityEngine;
using static TT.Studio;

namespace TT
{
    public sealed partial class Breeze
    {
        // Approximate dimensions from the public views of the northern end
        // of La Palla. Keep the existing walkable perimeter and centre lines.
        void Newsstand()
        {
            var p=PlazaSolids.Pie(PlazaSolids.QuioscoX,PlazaSolids.QuioscoZ);
            var q=Quaternion.Euler(0,PlazaSolids.Giro,0);
            var batch=new Batch(this,"La Palla · Quiosc i terrassa",fittings,false);
            var s=new Furniture(batch,p,q);
            s.Block(14,0,.043f,0,3.04f,.16f,2.31f);
            s.Block(15,0,.57f,0,2.93f,.96f,2.14f);
            s.Block(4,0,2.387f,0,3.04f,.33f,2.19f);
            s.Block(14,0,1.695f,0,2.74f,1.31f,2.01f);
            for(int i=-1;i<=1;i+=2){
                for(int j=-1;j<=1;j+=2){
                    s.Block(0,i*1.41f,1.29f,j*1.01f,.126f,2.58f,.126f);
                    s.Block(1,i*1.41f,2.246f,j*1.01f,.169f,.058f,.169f);
                    s.Block(15,i*1.41f,.18f,j*1.01f,.163f,.25f,.163f);
                }
                for(int j=0;j<23;j++){
                    float y=1.09f+.051f*j;
                    s.Block(6,i*1.388f,y,0,.036f,.048f,1.933f);
                    s.Block(j%9==0?1:6,0,y,i*1.028f,2.72f,.048f,.046f);
                }
                s.Block(4,0,2.393f,i*1.062f,3.13f,.318f,.145f);
                s.Block(12,0,2.415f,i*1.142f,2.69f,.243f,.018f);
                s.Block(0,i*1.5f,2.389f,0,.14f,.326f,2.31f);
                s.Block(2,i*1.43f,1.037f,0,.44f,.055f,2.34f);
                s.Block(7,i*1.43f,.986f,0,.41f,.059f,2.33f);
                s.Block(6,0,1.018f,i*1.13f,3.16f,.091f,.42f);
                s.Block(2,0,1.065f,i*1.13f,3.17f,.019f,.45f);
                for(int j=-14;j<=14;j++)
                    s.Block(13,.096f*j,.56f,1.078f*i,.012f,.83f,.017f);
            }
            Inscription("Q U I O S C O    A N T I C",s.At(0,2.418f,-1.161f),q,.143f,"6B3E29");
            s.Block(7,0,2.567f,0,3.78f,.11f,3.05f);
            s.Block(2,0,2.655f,0,3.76f,.155f,3.04f);
            s.Block(15,0,2.76f,0,3.85f,.067f,3.1f);
            for(int j=-1;j<=1;j+=2){
                for(int i=-14;i<14;i++){
                    float x=.133f*i;
                    s.Rod(0,V(x,2.576f,j*1.524f),V(x+.13f,2.749f,j*1.524f),.011f,4);
                    s.Rod(0,V(x,2.749f,j*1.524f),V(x+.13f,2.576f,j*1.524f),.011f,4);
                }
                var eave=V(1.91f*j,2.79f,1.54f);
                var peak=V(.25f*j,3.27f,0);
                s.Panel(3,eave,peak,peak,V(1.91f*j,2.79f,-1.54f));
                s.Panel(3,V(-1.91f,2.79f,1.54f*j),V(1.91f,2.79f,1.54f*j),V(.25f,3.27f,0),V(-.25f,3.27f,0));
                for(int i=-8;i<=8;i++){
                    s.Rod(2,V(.238f*i,2.792f,1.54f*j),V(.031f*i,3.274f,0),.014f);
                    s.Rod(2,V(1.91f*j,2.792f,.192f*i),peak,.014f);
                }
            }
            s.Block(15,0,3.27f,0,.57f,.039f,.056f);
            for(int k=0;k<2;k++){
                var barrel=new Furniture(batch,s.At(-.98f+.63f*k,0,-1.392f),q);
                for(int i=0;i<18;i++){
                    Vector3 a=Radial(i*Tau/18),b=Radial((i+1)*Tau/18);
                    int wood=5+(i%3==0?1:0);
                    var mid=Up*.49f;
                    barrel.Panel(wood,a*.253f,b*.253f,b*.297f+mid,a*.297f+mid);
                    barrel.Panel(wood,a*.297f+mid,b*.297f+mid,b*.253f+Up*.98f,a*.253f+Up*.98f);
                }
                barrel.Ring(14,.05f,.266f,.025f,18);
                barrel.Ring(13,.31f,.292f,.016f,18);
                barrel.Ring(13,.73f,.284f,.018f,18);
                barrel.Ring(14,.958f,.263f,.031f,18);
                TableTop(barrel,7,.98f,.257f);
            }
            PlazaSolids.Install(root);
            // Dos mesas contra el escaparate de Rico, fuera del eje de Major.
            CafeTable(batch,PlazaSolids.Pie(-7.09f,-29.1f),q);
            CafeTable(batch,PlazaSolids.Pie(-6.60f,-31.6f),q);
            s.Flush();
        }

        static void TableTop(Furniture table,int material,float y,float radius)
        {
            for(int i=0;i<12;i++){
                var a=Radial(i*Tau/24)*radius;
                var b=Radial((i+1)*Tau/24)*radius;
                table.Panel(material,b+Up*y,a+Up*y,Up*y,Up*y);
                table.Panel(material,-b+Up*y,-a+Up*y,Up*y,Up*y);
            }
            table.Ring(15,y-.013f,radius,.022f,24);
        }

        void CafeTable(Batch batch,Vector3 position,Quaternion orientation)
        {
            contacts?.Terrace(position,orientation*South);
            var table=new Furniture(batch,position,orientation);
            TableTop(table,3,.759f,.396f);
            table.Rod(13,Up*.025f,Up*.75f,.043f,9);
            for(int i=0;i<4;i++)table.Rod(13,Up*.092f,Radial(i*Tau/4)*.314f+Up*.026f,.022f);
            for(int j=-1;j<=1;j+=2){
                var chair=new Furniture(batch,table.At(j*.069f,0,.609f*j),orientation*Quaternion.Euler(0,j>0?14:168,0));
                for(int i=-1;i<=1;i+=2){
                    chair.Rod(15,V(.215f*i,0,-.23f),V(.193f*i,.47f,-.175f),.018f);
                    chair.Rod(15,V(.215f*i,0,.221f),V(.193f*i,.46f,.174f),.018f);
                    chair.Rod(15,V(.193f*i,.46f,.174f),V(.202f*i,.852f,.246f),.017f);
                    chair.Rod(15,V(.193f*i,.451f,-.13f),V(.205f*i,.617f,-.189f),.013f);
                    chair.Rod(15,V(.205f*i,.617f,-.189f),V(.199f*i,.653f,.214f),.016f);
                }
                chair.Block(13,0,.456f,0,.406f,.028f,.406f);
                for(int i=0;i<6;i++)chair.Block(13,0,.582f+.048f*i,.197f+.01f*i,.4f,.042f,.025f);
                chair.Rod(15,V(.205f,.852f,.246f),V(-.205f,.852f,.246f),.02f);
            }
        }
    }
}
