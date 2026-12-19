using System;
using System.Collections.Generic;

namespace TT
{
    // Original score, "La última luz". Everything is rendered off the audio
    // callback. The iterator lets the main thread work in small slices on WebGL.
    internal sealed class Partitura
    {
        internal const int Rate=18000;
        const double Tau=2*Math.PI;
        readonly Random random=new Random(122712);
        readonly float[][] piano=new float[3][], arco=new float[3][];
        readonly float[] body=new float[Rate],brush=new float[Rate/3];
        readonly float[] sine=new float[8192];
        readonly Action<int,string,float[],int> publish;
        float[] dry;
        double beat;
        int n;
        double RandomUnit()=>random.NextDouble();
        float Wave(double cycle)=>sine[(int)(cycle*8192)&8191];
        public Partitura(Action<int,string,float[],int> callback){publish=callback;}

        // Strike and sympathetic strings have different decay rates. Stretch
        // the upper partials, double the centre strings and damp the hammer.
        IEnumerable<int> Key(int zone)
        {
            double hz=110*(1<<zone);
            var key=piano[zone]=new float[Rate*5];
            double[] levels={1,.52,.33,.13,.057,.105,.041,.018,.036,.014,.018,.012,.008,.007};
            for(int j=0;j<levels.Length;j++){
                double h=j+1, f=hz*h*Math.Sqrt(1+.00013*(1+.58*zone)*(h*h-1))/Rate;
                double db=.93+.26*zone+.224*j+.033*j*j;
                double g=levels[j]*.64,d=Math.Exp(-db/Rate);
                double p=.013*j;
                int count=Math.Min(key.Length,(int)(Rate*7.0/db));
                for(int i=0;i<count;i++){
                    key[i]+=(float)((Wave(p)+.44*Wave(p*1.00161+.038*j)+.27*Wave(p*.99854))*g);
                    p+=f;g*=d;
                }
                if(j<5||j%3==0)yield return j;
            }
            double wood=0;
            for(int i=0;i<key.Length;i++){
                if((i&16383)==0)yield return i;
                double t=(double)i/Rate;
                wood+=.24*(RandomUnit()-.5-wood);
                double soft=i<2200?Math.Exp(-46*t)*(.32*wood+.073*Wave(128*t)+.06*Wave(243*t)):0;
                key[i]=(float)((key[i]+soft)*Math.Min(1,t*177)*Math.Min(1,(5-t)*4));
            }
        }

        // Three bowed voices with independent vibrato rates. Build one
        // periodic spectrum per register before rendering the ensemble.
        IEnumerable<int> Section(int zone)
        {
            double hz=110*(1<<zone);
            var bow=arco[zone]=new float[Rate*7];
            var table=new float[4096];
            for(int i=0;i<table.Length;i++){
                double x=(double)i/table.Length;
                double f=0;
                for(int h=1;h<=14;h++){
                    double mid=(h*hz-630)/250;
                    f+=(1+.76*Math.Exp(-mid*mid))*
                        Wave(h*x+.032*h*h)*Math.Exp(-h*(.119+zone*.067))/h;
                }
                table[i]=(float)(f*.48);
            }
            double a=0,b=.14,c=.79,step=hz/Rate;
            for(int j=0;j<bow.Length;j++){
                if((j&16383)==0)yield return j;
                double t=(double)j/Rate;
                a+=step*(1+.0024*Wave(t*4.92));
                b+=step*(.9965+.00318*Wave(t*5.31+.51));
                c+=step*(1.0043+.0029*Wave(t*4.74+.2));
                bow[j]=(float)((table[(int)(a*4096)&4095]+table[(int)(b*4096)&4095]+
                    table[(int)(c*4096)&4095])*(.91+.09*Wave(t*.73)));
            }
        }
        void Percussion()
        {
            double p=0,lo=0,hi=0;
            for(int i=0;i<body.Length;i++){
                double t=(double)i/Rate;
                p+=(54+69*Math.Exp(-34*t))/Rate;
                body[i]=(float)((Wave(p)+.37*Wave(1.61*p)*Math.Exp(-17*t)+
                    .19*Wave(2.57*p)*Math.Exp(-24*t))*Math.Exp(-8.1*t)*Math.Min(1,370*t));
                if(i>=brush.Length)continue;
                double v=RandomUnit()-.5;
                hi+=.41*(v-hi);lo+=.084*(v-lo);
                brush[i]=(float)((hi-lo+.14*Wave(175*t)*Math.Exp(-15*t))*Math.Exp(-19*t)*Math.Min(1,180*t));
            }
        }

        void Play(double at,int note,double gain,double beats,bool stringed=false)
        {
            int k=note<51?0:note<63?1:2;
            double speed=Math.Pow(2,(note-45-12*k)/12.0)*(1+.0017*(RandomUnit()-.5));
            var sample=stringed?arco[k]:piano[k];
            double human=(RandomUnit()-.5)*(stringed?.062:.018);
            double swell=stringed?Math.Min(.38,beat*beats*.42):.001;
            Mix(sample,speed,beat*at+human,gain*(.93+.14*RandomUnit()),beat*beats,swell,stringed?.56:.176);
        }
        void Mix(float[] sample,double speed,double seconds,double gain,double length,double rise,double tail)
        {
            int o=((int)(Rate*seconds)+n)%n;
            int width=Math.Min((int)(Rate*length),(int)((sample.Length-2)/speed));
            double a=1/Math.Max(1,Math.Min(width*.49,rise*Rate));
            double b=1/Math.Max(1,Math.Min(width*.45,tail*Rate));
            double cursor=0;
            for(int j=0;j<width;j++){
                int p=(int)cursor;
                double v=sample[p]+(sample[p+1]-sample[p])*(cursor-p);
                double env=Math.Min(1,j*a)*Math.Min(1,(width-j-1)*b);
                dry[o]+=(float)(v*gain*env);
                cursor+=speed;
                if(++o==n)o=0;
            }
        }
        void Drum(double at,double amplitude,bool light=false,double ratio=1)
        {
            Mix(light?brush:body,ratio,beat*at,amplitude,1,.002,.025);
        }

        // D minor, the outer voices descend independently from bar to bar.
        // Slots 1..4 are the left hand. The right hand rests between phrases.
        static readonly int[,] chords={
            {38,45,53,57,64},{34,41,50,57,62},{33,41,48,57,65},{31,43,48,55,64},
            {31,43,50,58,65},{29,41,50,57,62},{34,41,50,57,60},{33,45,52,55,61},
            {38,45,53,57,64},{40,48,52,55,62},{29,41,48,57,64},{31,43,50,58,65},
            {34,41,50,57,62},{33,41,48,55,60},{36,43,52,55,62},{33,45,52,57,62}
        };
        static readonly int[,] melody={
            {69,0,72,0,0,69,67,0},{65,0,0,0,62,0,65,67},
            {69,0,0,72,0,0,76,0},{74,0,72,0,67,0,0,0},
            {0,0,65,67,70,0,0,69},{69,0,0,65,62,0,0,0},
            {60,0,62,0,65,0,69,0},{67,0,64,0,61,0,0,0},
            {0,0,69,72,77,0,0,76},{74,0,72,0,0,67,72,0},
            {76,0,77,0,72,0,69,0},{70,0,0,69,67,0,65,0},
            {62,0,65,0,0,0,60,62},{65,0,0,0,67,0,69,0},
            {67,0,64,0,60,0,0,0},{62,0,0,0,0,0,0,0}
        };
        static readonly int[,] arp={{0,1,2,3,4,0,3,-1},{0,1,2,4,0,3,-1,2},
            {0,-1,2,1,3,4,3,-1},{0,1,-1,2,4,-1,3,-1}};
        static readonly int[] cello={50,53,57,52,50,45,46,49,53,55,57,58,53,48,52,45};
        void Bar(int layer,int index)
        {
            int j=index%16;
            double t=index*4;
            double intensity=.83+.17*Math.Sin((index-.8)*Tau/8);
            int bass=chords[j,0];
            if(layer==0){
                Play(t,bass,.57*intensity,4.52);
                for(int s=0;s<8;s++){
                    int p=arp[(j+(j/4))%4,s],m=melody[j,s];
                    double when=t+s*.5+(s%2)*.027+.015*Math.Sin(s*.78);
                    if(p>0&&(j!=15||s<4))Play(when,chords[j,p],(.23+.065*(s%3))*intensity,2.9-s*.145);
                    if(m>0){
                        double stress=s%4==0?.79:.61;
                        Play(when+.022,m,stress*intensity,2.31);
                        if(j>=8&&j<13&&s%4==0)Play(when+.055,m-12,.29,2.04);
                    }
                }
            }
            if(layer==1){
                bool rise=index>=16;
                double glow=.77+.23*Math.Cos((index-2)*Tau/12);
                Play(t-.19,bass,.42,4.89,true);
                Play(t-.13,chords[j,2],.32*glow,4.91,true);
                if(index%8!=7)Play(t+.21,chords[j,3],.24*glow,4.31,true);
                if(rise||index%8>3){
                    Play(t+.04,cello[j]+(rise?12:0),.44,3.54,true);
                    if(rise&&j%4!=3){
                        int answer=chords[(j+1)%16,2]+12;
                        Play(t+2.66,answer,.32,1.66,true);
                        Play(t+3.46,chords[j,3],.28,1.47);
                    }
                }
            }
            if(layer==2){
                Play(t-.1,bass,.49,4.27,true);
                for(int s=0;s<8;s++){
                    bool pulse=s==0||s==3||s==6;
                    double pos=t+s*.5+(s%2)*.035;
                    if(s!=7||j%2==1)Play(pos,pulse?bass+12:chords[j,s%3+1],
                        pulse?.66:.32,s%2==1?.37:.5,true);
                    if(pulse)Drum(pos,s==0?.94:.61,false,s==3?1.26:.94);
                    if(s==4||s==7&&j%2==1)Drum(pos,.37,true,.73);
                    if(j%4==3&&s>=6)Drum(pos+.25,.37,false,1.65);
                }
                if(j%4==2)Play(t+1,chords[j,4],.23,3.77,true);
            }
            if(layer==3){
                int line=(j+8)%16;
                Play(t,chords[line,0],.72,2.51);
                Play(t+2.52,chords[line,1],.46,1.42);
                for(int s=0;s<8;s++){
                    double u=t+s*.5+.047*(s%2);
                    if(s%2==0)Drum(u,s==0?.72:.51,false,1.08);
                    if(s==2||s==6)Drum(u,.82,true,1.3);
                    if(s%2==1)Drum(u,.21,true,1.93);
                    if(s==1||s==4||s==7)for(int a=2;a<=4;a++)
                        Play(u+.027*(a-2),chords[line,a],.27,.84);
                    int m=melody[line,s];
                    if(m>0)Play(u,m,.74,1.5);
                }
            }
        }

        // Four damped delay lines mixed by an orthogonal matrix. Feed the
        // preceding two seconds before sample zero so each tail crosses the
        // loop boundary. The stereo return is different on the two sides.
        sealed class Room
        {
            readonly float[] a=new float[557],b=new float[727],c=new float[997],d=new float[1171];
            int i,j,k,l;
            float u,v,w,x;
            public void Step(float input,out float left,out float right)
            {
                u+=.67f*(a[i]-u);v+=.62f*(b[j]-v);w+=.53f*(c[k]-w);x+=.59f*(d[l]-x);
                a[i]=input+.389f*(u+v+w+x);
                b[j]=input+.389f*(u-v+w-x);
                c[k]=-input+.389f*(u+v-w-x);
                d[l]=input+.389f*(u-v-w+x);
                left=.24f*(u+v-w+x);right=.24f*(u-v-w-x);
                if(++i==a.Length)i=0;if(++j==b.Length)j=0;
                if(++k==c.Length)k=0;if(++l==d.Length)l=0;
            }
        }
        static readonly string[] names={"La Palla","Hebras de luz","A contrarreloj","Derramador"};
        public IEnumerable<int> Render()
        {
            for(int i=0;i<sine.Length;i++)sine[i]=(float)Math.Sin(Tau*i/sine.Length);
            for(int i=0;i<3;i++){
                foreach(int v in Key(i))yield return v;
                foreach(int v in Section(i))yield return v;
            }
            Percussion();
            for(int layer=0;layer<4;layer++){
                beat=layer==3?.6:.75;
                int bars=layer==1?32:16;
                n=(int)Math.Round(bars*4*beat*Rate);
                dry=new float[n];
                for(int index=0;index<bars;index++){Bar(layer,index);yield return index;}
                var hall=new Room();
                int channels=layer==0?2:1;
                float mix=layer==0?.33f:layer==1?.46f:.17f;
                var data=new float[n*channels];
                float peak=.001f,dc=0,smooth=0;
                // Filter the warm-up in the same pass to keep the DC blocker
                // and the treble roll-off continuous at the loop point.
                for(int j=-Rate*2;j<n;j++){
                    float a=dry[j<0?j+n:j];
                    dc+=.0064f*(a-dc);
                    smooth+=.69f*(a-dc-smooth);
                    a=smooth;
                    hall.Step(a,out float l,out float r);
                    if(j>=0){
                        float m=a+mix*l;
                        data[j*channels]=m;
                        peak=Math.Max(peak,Math.Abs(m));
                        if(channels==2){
                            data[j*2+1]=a+mix*r;
                            peak=Math.Max(peak,Math.Abs(data[j*2+1]));
                        }
                    }
                    if((j&16383)==0)yield return j;
                }
                dry=null;
                float scale=(layer==2?1.26f:1.55f)/peak;
                for(int j=0;j<data.Length;j++){
                    float f=data[j]*scale;
                    data[j]=f/(1+.43f*Math.Abs(f));
                    if((j&32767)==0)yield return j;
                }
                yield return layer;
                publish(layer,names[layer],data,channels);
                data=null;
                yield return layer;
            }
        }
    }
}
