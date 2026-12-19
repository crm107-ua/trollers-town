using UnityEngine;

namespace TT
{
    internal sealed partial class FacadeRelief
    {
        // A common joinery palette along a single line of frontage. The
        // aperture index is intentionally independent: neighbours use the
        // same frames but live behind different blinds and curtains.
        static readonly int[] Frames={0xE0D9C6,0x79503B,0xD4C19D,0x6C4939,0xDBDDCF,0x56655E,0xF5ECD8,0x574843};
        static readonly int[] Blinds={0x325952,0x9B7C58,0xB7ABA0,0x90725D,0xB9B7AC,0x7B8782,0xD4C7AF,0x9A6552};
        static readonly int[] Reed={0x8B6B42,0x847350,0x587360,0x6B6750,0x876C54};
        static readonly int[] Linen={0xCBC4AB,0x6D8496,0xB9BFC6,0xBC8775,0x889590};
        int house;
        bool historic;
        void SetStreet()
        {
            int a=Mathf.RoundToInt(f.x*62),b=Mathf.RoundToInt(f.z*62);
            int k=Mathf.RoundToInt(Vector3.Dot(o,f)*2.1f);
            house=unchecked(((a*19349663)^(b*83492791)^(k*73856093))&0x7FFFFFFF)%8;
            historic=(o.x-48)*(o.x-48)+(o.z+102)*(o.z+102)<175*175;
        }

        // Real projecting surrounds, drip edges and relief below the cornice.
        // Dimensions are offsets from the already levelled window.
        void Lintel(float b)
        {
            bool raised=house==1 || house==3 || house==6;
            if(raised)
            {
                int stone=house==3?0xBBA58A:Chalk;
                for(int s=-1;s<=1;s+=2)
                {
                    Box(stone,s*(b+.011f),-.022f,.071f,.122f,h+.065f,.118f,Marble);
                    Face(Shade,s*(b-.044f),.015f,.074f,.013f,h-.009f);
                    Box(stone,s*(b+.014f),h-.118f,.117f,.15f,.135f,.16f,Marble);
                }
                Box(stone,0,h-.031f,.113f,w+.213f,.123f,.136f,Marble);
                Box(Shade,0,h+.075f,.152f,w+.284f,.032f,.181f,Marble);
                Box(stone,0,h+.104f,.18f,w+.331f,.055f,.205f,Marble);
                if(house==3)
                    Quad(Chalk,P(-.077f,h-.046f,.162f),P(-.12f,h+.153f,.184f),
                        P(.12f,h+.153f,.184f),P(.077f,h-.046f,.162f),Marble);
            }
            else if(house==0 || house==4)
            {
                Box(0xBCB3A5,0,h-.032f,.114f,w+.084f,.133f,.15f,Wood);
                Face(Shade,0,h-.036f,.117f,w+.065f,.018f,Zinc);
            }
        }

        // Pitched cane blind held off the sash on slotted supports. The raw
        // woven edges and ties are drawn into the same opaque street batch.
        void CaneBlind()
        {
            int reed=Reed[seed%Reed.Length];
            float b=w*.49f;
            float y=h*(.12f+((seed>>9)%5)*.084f);
            float lip=.165f+.053f*((seed>>3)%4);
            var a=P(-b,y,lip);var d=P(b,y,lip);
            var b1=P(-b,h,.093f);var c=P(b,h,.093f);
            Quad(reed,a,b1,c,d,15);Quad(reed,d,c,b1,a,15);
            Pipe(0x947553,a,d,.035f,6);
            Box(0x6F5135,0,h-.02f,.135f,w+.024f,.063f,.075f,Wood);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*w*.33f;
                Pipe(0x705238,P(x,y-.009f,lip+.018f),P(x,h,.112f),.009f,4);
                Pipe(Iron,P(s*b,y,.018f),P(s*b,y,lip),.011f,4);
            }
        }

        // Narrow French balconies have a massive stone apron and scrolled
        // ironwork. Shorter openings get only a shallow flower guard.
        void Balcony(bool full)
        {
            float end=full?Mathf.Min(.951f,w*.5f+.226f):w*.5f+.09f;
            float reach=full?.488f:.311f, top=full?.772f:.434f;
            int rail=(house&1)==0?0x323535:0x362F2B;
            int trim=house==2?0xBD9776:0xCCC2AC;
            Box(trim,0,full?-.247f:-.196f,reach+.063f,end*2+.166f,full?.231f:.18f,reach+.121f,Marble);
            Box(0x897761,0,full?-.26f:-.21f,reach+.074f,end*2+.192f,.038f,.099f,Marble);
            Box(0xA36A4D,0,-.037f,reach+.087f,end*2+.2f,.045f,reach+.123f,16);
            Box(rail,0,top,reach+.035f,end*2+.079f,.057f,.069f,Zinc);
            Box(rail,0,.074f,reach+.018f,end*2,.031f,.04f,Zinc);
            float scroll=top-.114f;
            Face(rail,0,scroll,reach+.018f,end*2,.024f,Zinc);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*end;
                Box(rail,x,0,reach+.023f,.047f,top,.048f,Zinc);
                Box(rail,x,top,reach,.051f,.055f,reach+.079f,Zinc);
                Box(rail,x,.073f,reach,.031f,.027f,reach+.079f,Zinc);
                for(float d=.104f;d<reach-.074f;d+=.124f)
                    Box(rail,x,.084f,d,.016f,top-.084f,.018f,Zinc);
                if(!full)continue;
                // Corbels project from the wall and taper down to a stone foot.
                Box(trim,x*.77f,-.292f,reach-.043f,.172f,.109f,reach,Marble);
                Box(trim,x*.77f,-.382f,reach-.123f,.144f,.095f,reach-.111f,Marble);
                Box(trim,x*.77f,-.478f,.221f,.12f,.117f,.267f,Marble);
            }
            int bars=full?9:Mathf.Clamp(Mathf.RoundToInt(end*14),8,15);
            float span=2*end/bars;
            for(int i=1;i<bars;i++)
            {
                float x=span*i-end;
                if(!full)Face(rail,x,.098f,reach+.008f,.018f,top-.098f,Zinc);
                if(!full || (i&1)==0)continue;
                float mid=top*.493f;
                for(int side=-1;side<=1;side+=2)
                {
                    float d=side*span*.75f;
                    Stroke(rail,x,mid,x+d,mid+.132f,reach+.012f,.02f,Zinc);
                    Stroke(rail,x+d,mid+.132f,x,scroll,reach+.012f,.02f,Zinc);
                    Stroke(rail,x,mid,x+d,mid-.132f,reach+.012f,.02f,Zinc);
                    Stroke(rail,x+d,mid-.132f,x,.081f,reach+.012f,.02f,Zinc);
                }
                Face(0x937453,x,mid-.029f,reach+.024f,.054f,.055f,Metal);
            }
            if(full && seed%4==1)
            {
                // A folded linen towel hung over the handrail.
                int tint=Linen[(seed>>6)%Linen.Length];
                float x=(seed%3-1)*.34f;
                Box(tint,x,.298f,reach+.073f,.499f,.592f,.153f,17);
                for(int i=0;i<2;i++)Face(Chalk,x,.34f+i*.054f,reach+.077f,.497f,.023f);
            }
            else if(full || seed%3!=0)
            {
                float x=full?0:(seed%3-1)*.31f;
                float y=full?.716f:.171f;
                Box(rail,x,y-.025f,reach+.245f,.61f,.031f,.263f,Zinc);
                for(int i=-1;i<=1;i+=2)
                    Box(rail,x+i*.219f,y-.107f,reach+.085f,.028f,.105f,.084f,Zinc);
                Planter(x,y,reach+.237f);
            }
        }

        // A radial fan behind the outer arch, contained in the original
        // transom. It never projects into the clear headroom of the street.
        void Fanlight(int timber)
        {
            float baseY=h*.809f,span=w*.5f-.102f, rise=h*.153f;
            float lastX=-span,lastY=baseY;
            const int segments=16;
            for(int i=1;i<=segments;i++)
            {
                float a=i*Mathf.PI/segments;
                float x=-span*Mathf.Cos(a),y=baseY+rise*Mathf.Sin(a);
                Quad(timber,P(lastX,lastY,.036f),P(lastX,h-.049f,.036f),
                    P(x,h-.049f,.036f),P(x,y,.036f),Wood);
                Stroke(timber,lastX,lastY,x,y,.054f,.041f,Wood);
                Stroke(0xAE834C,lastX,lastY-.022f,x,y-.022f,.051f,.009f,Metal);
                if(i%2==0 && i<segments)
                    Stroke(Iron,0,baseY,x,y-.01f,.046f,.024f,Zinc);
                lastX=x;lastY=y;
            }
            Box(timber,0,baseY-.037f,.086f,w-.137f,.044f,.057f,Wood);
            Box(Brass,0,baseY-.006f,.095f,.074f,.055f,.031f,Metal);
        }

        void RaisedPanel(float x,float y,float width,float height,int finish)
        {
            // Four mitred faces pick up the actual direction of sunlight.
            float half=width*.5f;
            var a=P(x-half,y,.061f);var b=P(x-half,y+height,.061f);
            var c=P(x+half,y+height,.061f);var d=P(x+half,y,.061f);
            float bevel=.029f;
            var i=a+(r+U+f)*bevel;var j=b+(r-U+f)*bevel;
            var k=c+(-r-U+f)*bevel;var l=d+(-r+U+f)*bevel;
            Quad(finish,a,b,j,i,Wood);Quad(finish,b,c,k,j,Wood);
            Quad(finish,c,d,l,k,Wood);Quad(finish,d,a,i,l,Wood);
            Quad(finish,i,j,k,l,Wood);
        }
        void Knocker(float x,float y)
        {
            Box(0x6C4C2B,x,y-.065f,.105f,.07f,.145f,.018f,Metal);
            Box(Brass,x,y+.029f,.144f,.082f,.028f,.039f,Metal);
            Box(Brass,x,y-.085f,.122f,.041f,.033f,.037f,Metal);
            Vector3 last=P(x+.055f,y-.01f,.144f);
            for(int i=1;i<=10;i++)
            {
                float a=i*.62831853f;
                Vector3 next=P(x+.055f*Mathf.Cos(a),y-.01f+.06f*Mathf.Sin(a),.144f);
                Pipe(Brass,last,next,.009f,4);last=next;
            }
        }

        // Break up long rooflines with boxed-out lime cornices, a dark
        // shadow course and repeated modillions on older street elevations.
        void Cornice(float eave)
        {
            if(!historic || house%3==2 || w>22 || eave<4.2f)return;
            int col=house%3==0?0xD7C6A7:0xB89A79;
            Box(col,0,eave-.238f,.134f,w,.118f,.195f,Marble);
            Box(Shade,0,eave-.142f,.181f,w,.034f,.218f,Marble);
            Box(col,0,eave-.108f,.215f,w,.065f,.248f,Marble);
            int count=Mathf.Clamp(Mathf.RoundToInt(w/.52f),3,30);
            for(int i=0;i<count;i++)
                Box(col,((i+.5f)/count-.5f)*w,eave-.305f,.162f,.149f,.167f,.21f,Marble);
        }
    }
}
