using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class WeaponSculpt
    {
        internal Mesh[] Build(int id)
        {
            var result=new Mesh[4];
            for(int i=0;i<4;i++){
                switch(id){
                    case 0:Compact(i);break;
                    case 1:Twin(i);break;
                    case 2:Sidearm(i);break;
                    case 3:Long(i);break;
                    case 4:Assault(i);break;
                }
                result[i]=FinishMesh(WeaponView.Name(id)+" "+i);
            }
            return result;
        }

        void Grip(int id)
        {
            bool small=id==2;
            bool wood=id==1;
            var shell=wood?Walnut:small?Rubber:Burn;
            var flank=wood?Burl:small?Blue:id==4?Tan:Rubber;
            float drift=small?-18:-22;
            float q=small?-50:-56;
            Sweep(shell,12,Z,7,
                new Cut(P(0,-153,q+drift),20,29),
                new Cut(P(0,-146,q+drift),23,32),
                new Cut(P(0,-126,q+.88f*drift),22,31),
                new Cut(P(0,-86,q+.37f*drift),20,29),
                new Cut(P(0,-62,q-1),22,28),
                new Cut(P(0,-33,q+3),24,35),
                new Cut(P(0,-21,q),26,38));
            for(int s=-1;s<=1;s+=2){
                Case(flank,s*21,-97,q-9,5,85,41,2,10);
                if(wood){
                    for(int j=0;j<7;j++){
                        Case(Rose,s*24,-117+j*7,q-11+j*.7f,1,1.4f,29,.2f,23);
                        Case(Rose,s*24,-117+j*7,q-11+j*.7f,1,1.4f,29,.2f,-23);
                    }
                }else Grooves(Coal,s*23.9f,-97,q-21,6,5,48,1.64f,10);
                Screw(24*s,-128,q-15,3.8f,wood?Gold:Tin);
                Screw(24*s,-65,q-4,3.5f,Dark);
            }
            if(!small)Case(wood?Rose:Coal,0,-152,q+drift,46,8,64,3,7);
            Path(Dark,4,P(0,-72,q+25),P(0,-74,-4),P(0,-72,29),P(0,-65,39),P(0,-36,43));
            Path(Tin,3.7f,P(0,-28,-5),P(0,-42,0),P(0,-53,-6),P(0,-57,-11));
        }

        void RoundSight(float x,float y,float z,float radius,Color32 signal)
        {
            // An open ring keeps the play-space reticle visible while aiming.
            const int count=22;
            var hoop=new Vector3[count+1];
            for(int i=0;i<=count;i++)hoop[i]=P(x+radius*Cos(Tau*i/count),y+radius*Sin(Tau*i/count),z);
            Path(Burn,3.24f,hoop);
            for(int i=0;i<=count;i++)hoop[i]+=P(0,0,9);
            Path(Hot,2.1f,hoop);
            for(int s=-1;s<2;s+=2){
                Wire(Blue,P(s*radius,y,z),P(s*radius,y,z+9),2.46f,6);
                Wire(signal,P(s*(radius-4.1f),y,z-2),P(s*(radius-2),y,z-2),1.08f,6);
            }
            Wire(Dark,P(0,y-radius,z+3),P(0,y-3,z+3),1.73f,7);
            Ring(signal,0,y-3,z+3,4,1.7f,8);
        }

        void Reflex()
        {
            Case(Dark,0,58,-19,44,13,64,3);
            Case(Blue,0,67,-19,49,11,52,3);
            for(int s=-1;s<2;s+=2){
                Case(Hot,s*21,84,-15,6,35,24,2.3f,-8);
                Path(Hot,3.3f,P(s*21,96,-25),P(s*20,104,-24),P(s*16,110,-24),
                    P(s*13,111,-24),P(s*9,111,-24));
                Case(Rubber,s*24,83,-12,4,17,13,1.7f,-8);
                Screw(s*26,82,-12,3);
                Case(Cyan,s*14,71,-45,6,2,2,.5f);
            }
            Case(Hot,0,111,-17,27,6,18,2.5f);
            Case(Teal,0,114.4f,-17,16,1.34f,15,.55f);
            Case(Glass,0,72,-31,31,2,11,.48f);
            Case(Ink,0,64,-51,22,6,2.36f,.3f);
            TopMark(70,-38,Cyan);
            Wire(Dark,P(-21,62,-4),P(-32,62,-4),7,12);
            Screw(-32,62,-4,5,Tin);
        }

        void Drum(float x,float y,float z,int side,Color32 colour)
        {
            float s=side;
            Wire(Burn,P(x,y,z),P(x+8*s,y,z),13,14);
            Wire(colour,P(x+6*s,y,z),P(x+15*s,y,z),11,14);
            Wire(Dark,P(x+15*s,y,z),P(x+16.5f*s,y,z),7.4f,12);
            for(int j=0;j<12;j++){
                float angle=Tau*j/12;
                float h=y+11*Cos(angle),q=z+11*Sin(angle);
                Wire(Grey,P(x+7*s,h,q),P(x+14*s,h,q),.67f,4);
            }
            Case(Paper,x+16.9f*s,y,z,1,1,9,.3f,25);
        }

        void Porthole(float y,float z,Color32 trim)
        {
            Ring(Dark,0,y,z,12,25);
            Ring(trim,0,y,z-6,3,25.8f);
            Ring(Tin,0,y,z-7.64f,1,23.1f);
            Ring(Ink,0,y,z-8.3f,1,21);
            Ring(Lens,0,y,z-9,1,19.65f,24);
            Ring(Red,0,y,z-9.57f,1,1.65f,8);
            for(int s=-1;s<2;s+=2){
                Case(Ink,s*12,y,z-10,13,.85f,.55f,.1f);
                Case(Ink,0,y+s*12,z-10,.85f,13,.55f,.1f);
                Case(Cyan,s*5.7f,y,z-10,2.4f,.85f,.65f,.1f);
            }
            Ring(Amber,0,y,z-10.4f,1,.97f,8);
        }

        void Vent(float x,float y,float z,float depth,float h,Color32 surround)
        {
            float s=Sign(x);
            Case(surround,x,y,z,2.6f,h+3,depth+4,.9f);
            Case(Ink,x+1.35f*s,y,z,1.3f,h,depth,.46f);
            Case(Dark,x+1.96f*s,y-h*.28f,z,.84f,1.16f,depth-2,.35f);
        }

        void Magazine(bool longBody)
        {
            float z=longBody?102:74;
            Color32 cover=longBody?Burn:Blue;
            Sweep(cover,12,Z,5,
                new Cut(P(0,-197,z+33),19,32),
                new Cut(P(0,-185,z+30),21,34),
                new Cut(P(0,-160,z+19),21,34),
                new Cut(P(0,-115,z+5),21,34),
                new Cut(P(0,-64,z),21,34),
                new Cut(P(0,-15,z),20,33));
            Case(Coal,0,-194,z+32,46,14,76,3,-18);
            Case(longBody?Sand:Teal,0,-186,z+30,46,4,73,1,-17);
            for(int s=-1;s<2;s+=2){
                for(int j=-1;j<2;j++){
                    float a=z+j*16;
                    Path(Dark,2.6f,P(s*21,-63,a),P(s*21,-108,a+4),P(s*21,-151,a+16),P(s*21,-180,a+28));
                }
                for(int i=0;i<4;i++)Case(Tin,s*21,-80-i*10,z-24+i*1.6f,2,4,3,.6f);
            }
        }

        void Butt(Color32 finish,float last)
        {
            Sweep(finish,12,Y,9,R(last,25,61,-22),R(last+11,27,63,-22),
                R(last+61,24,49,-13),R(last+113,20,28,2),R(-94,17,19,3));
            Case(Rubber,0,-24,last-5,57,127,18,6,-3);
            Case(Coal,0,-21,last+3,56,124,5,2,-3);
            for(int i=0;i<8;i++)Case(Ink,0,-69+i*13,last-14,41,4,3,.5f);
            for(int s=-1;s<2;s+=2){
                Screw(26*s,-50,last+26,4);
                Case(Leather,s*23,8,last+55,8,44,85,3);
            }
        }

        void Compact(int stage)
        {
            switch(stage){
                case 0:
                    Grip(0);
                    Sweep(Blue,12,Y,7,R(-134,28,36),R(-121,34,41),R(109,34,41),R(152,29,34,5));
                    Case(Burn,0,-34,27,61,24,184,5);
                    Case(Teal,0,-48,75,56,12,84,3);
                    Case(Coal,0,-39,77,59,12,92,4);
                    Case(Hot,0,26,10,69,27,227,6);
                    Case(Dark,0,11,-132,59,49,14,4);
                    Case(Hot,0,10,-140,40,25,5,2);
                    Case(Burn,0,10,-143,32,17,3,1);
                    Case(Teal,0,11,-145,24,2,1.2f,.4f);
                    Rail(44,14,19);
                    Reflex();
                    Tube(Burn,0,10,128,375,18);
                    Case(Burn,0,1,206,61,68,152,8);
                    Case(Rubber,0,-25,209,65,41,131,8);
                    for(int i=0;i<8;i++){
                        Case(Blue,0,-29,158+14*i,67,35,7,2.5f);
                        Case(Hot,0,32,158+14*i,59,8,8,2);
                    }
                    Ring(Hot,0,10,286,23,26);
                    Ring(Teal,0,10,298,9,26.8f);
                    Tube(Dark,0,10,303,373,23);
                    for(int i=0;i<3;i++)Ring(Blue,0,10,312+22*i,9,24);
                    Bore(0,10,381,25.5f,Hot);
                    for(int s=-1;s<2;s+=2){
                        Case(Dark,34*s,-12,-11,5,31,211,2);
                        Case(Teal,37*s,-9,-38,3,8,84,1);
                        Vent(s*34,14,62,69,14,Tin);
                        Grooves(Coal,s*35,12,-95,8,7,19,3,18);
                        Case(Teal,31*s,8,205,4,42,126,2);
                        for(int j=0;j<5;j++)Vent(34*s,11,162+j*21,14,19,Burn);
                        Screw(s*37,-16,75);Screw(s*36,15,-111);
                        Mark(38*s,-13,15,Paper);
                    }
                    break;
                case 1:
                    Case(Tin,0,20,-7,51,29,149,5);
                    Case(Burn,-37,17,61,15,10,43,3);
                    Case(Rubber,-46,17,51,9,15,28,3);
                    Grooves(Hot,-51,17,43,5,4,9,1.3f);
                    break;
                case 2: Magazine(false);break;
                case 3:
                    for(int s=-1;s<2;s+=2)Wire(Hot,P(s*19,3,-125),P(s*19,3,-286),7,8);
                    Case(Rubber,0,-18,-288,55,107,19,7,5);
                    Case(Dark,0,-10,-281,58,39,26,5);
                    Case(Teal,0,-20,-298,35,3,2,.5f);
                    break;
            }
        }

        void Twin(int stage)
        {
            switch(stage){
                case 0:
                    Grip(1);
                    Sweep(Walnut,12,Y,7,R(-139,25,33,-7),R(-90,30,39,-4),R(-35,34,42,-2),R(-7,33,40));
                    Sweep(Tin,12,Y,8,R(-36,33,40),R(-11,44,38),R(58,46,37),R(85,39,30));
                    Case(Hot,0,-27,34,75,31,112,9);
                    Case(Brass,0,33,6,23,9,101,3);
                    Case(Burn,0,38,-56,13,6,94,2,3);
                    Ring(Amber,0,41,-93,4,2.34f,8);
                    for(int s=-1;s<2;s+=2){
                        Case(Hot,s*45,0,21,5,46,85,2.2f);
                        for(int j=0;j<3;j++){
                            var scroll=new Vector3[12];
                            for(int k=0;k<scroll.Length;k++){
                                float t=k/11f,a=t*Tau*1.19f,r=12*(1-.82f*t);
                                scroll[k]=P(s*48,.6f+r*Cos(a),-5+24*j+r*Sin(a));
                            }
                            Path(Gold,1.13f,scroll);
                        }
                        Wire(Brass,P(s*32,-25,57),P(s*47,-25,57),10,13);
                        Screw(s*47,-25,57,7,Dark);
                        Screw(s*46,7,58,4,Gold);
                        Screw(s*31,-4,-81,5,Gold);
                        Case(Gold,s*29,3,-102,3,4,51,1.2f,7);
                    }
                    break;
                case 1:
                    for(int s=-1;s<2;s+=2){
                        float x=s*22.2f;
                        Tube(Dark,x,10,76,501,21.5f,20);
                        Ring(Hot,x,10,105,58,22);
                        Ring(Brass,x,10,144,6,22);
                        Ring(Tin,x,10,452,6,21.88f);
                        Bore(x,10,511,22.4f,Burn);
                    }
                    Case(Burn,0,26,301,13,8,404,2.1f);
                    Case(Tin,0,31,295,5,2,394,.6f);
                    for(int i=0;i<17;i++)Case(Grey,0,32,105+i*22,10,1.6f,3,.4f);
                    Ring(Amber,0,37,493,9,3.5f,9);
                    Sweep(Burl,12,Y,8,R(122,31,17,-16),R(146,41,25,-20),R(298,40,23,-25),R(362,25,13,-21));
                    for(int s=-1;s<=1;s+=2){
                        for(int i=0;i<14;i++){
                            float z=158+i*10;
                            Case(Rose,s*40,-21,z,3,22,1.7f,.5f,29);
                            Case(Walnut,s*40,-21,z,3,22,1.7f,.5f,-29);
                        }
                        Screw(s*39,-24,299,5,Gold);
                    }
                    break;
                case 2:
                    for(int s=-1;s<=1;s+=2){
                        Tube(Red,s*22.2f,10,69,136,16.3f);
                        Ring(Gold,s*22.2f,10,76,15,17);
                        Ring(Brass,s*22.2f,10,68,4,18.3f);
                        Ring(Tin,s*22.2f,10,65,2.5f,4);
                    }
                    break;
                case 3: Butt(Walnut,-376);break;
            }
        }

        void Sidearm(int stage)
        {
            switch(stage){
                case 0:
                    Grip(2);
                    Case(Dark,0,-16,35,47,38,227,6);
                    Case(Burn,0,-25,-33,54,30,107,6);
                    Case(Rubber,0,-29,101,44,22,88,4);
                    Rail(-40,102,6,10,36);
                    Tube(Coal,0,17,83,183,16);
                    Bore(0,17,184,16,Burn);
                    for(int s=-1;s<=1;s+=2){
                        Case(Hot,s*23,-17,54,5,7,159,1.8f);
                        Screw(s*27,-21,-21,4,Copper);
                        Case(Orange,s*29,-20,-53,7,11,21,2.3f,15);
                        Mark(s*25,-26,92,Copper);
                    }
                    break;
                case 1:
                    Sweep(Steel,12,Y,5,R(-104,19,19,17),R(-94,25,24,17),R(136,25,24,17),R(161,20,20,16));
                    Case(Dark,0,17,-102,36,32,8,3);
                    Case(Blue,0,15,-107,28,24,4,1);
                    Case(Burn,0,37,30,28,11,177,3);
                    Case(Copper,0,43,41,22,3,56,1);
                    Case(Ink,0,44.5f,41,12,2,37,.5f);
                    Case(Dark,0,42,-77,43,8,22,2);
                    for(int s=-1;s<2;s+=2){
                        Grooves(Burn,s*25,15,-84,7,8,29,3,15);
                        Grooves(Blue,s*25,15,97,8,6,25,3,19);
                        Case(Copper,s*24,17,29,4,15,64,2);
                        Vent(s*26,17,25,46,9,Dark);
                        Case(Hot,s*13,49,-80,14,14,13,2.6f);
                        Ring(Cyan,s*13,50,-87,2,2.55f,8);
                    }
                    Case(Hot,0,47,137,6,14,19,1.6f);
                    Ring(Amber,0,51,128,2,2.4f,8);
                    break;
                case 2:
                    Case(Tin,0,-102,-61,32,104,44,6,10);
                    Case(Burn,0,-155,-70,46,16,61,5,5);
                    Case(Orange,0,-161,-71,41,5,58,2,5);
                    break;
            }
        }

        void Long(int stage)
        {
            switch(stage){
                case 0:
                    Grip(3);
                    Sweep(Green,12,Y,10,R(-156,21,27,-4),R(-112,35,36,-6),R(169,33,32,-6),
                        R(231,28,24,-15),R(412,23,20,-15));
                    Tube(Burn,0,14,-111,654,19,20);
                    Ring(Hot,0,14,-97,34,24);
                    Ring(Dark,0,14,149,98,23);
                    Tube(Blue,0,14,404,575,17,14);
                    Ring(Brass,0,14,592,6,17);
                    Ring(Burn,0,14,661,95,24);
                    Ring(Olive,0,14,677,47,24.5f);
                    Bore(0,14,711,24,Hot);
                    Case(Olive,0,-30,274,54,30,197,6);
                    Case(Rubber,0,-32,51,59,40,134,6);
                    for(int s=-1;s<=1;s+=2){
                        Wire(Dark,P(24*s,-44,214),P(28*s,-42,396),5,8);
                        Wire(Rubber,P(24*s,-44,218),P(24*s,-44,244),8,8);
                        for(int j=0;j<5;j++)Vent(27*s,-18,203+j*35,24,7,Olive);
                        Case(Olive,31*s,-9,24,8,42,184,3);
                        Case(Sand,35*s,-12,23,1.5f,3,98,.4f);
                        Mark(s*35,-8,-49,Paper);
                        Screw(s*35,-12,92,5);
                        Screw(s*33,-16,-98,4);
                    }
                    Rail(39,44,18,11,37);
                    // Coated telescopic glass and two scope saddles.
                    for(int i=0;i<2;i++){
                        float z=i==0?-17:115;
                        Case(Hot,0,60,z,53,28,24,4);
                        Ring(Burn,0,92,z,24,29,20);
                        Ring(Tin,0,92,z-10,2,29.3f,20);
                        for(int s=-1;s<=1;s+=2){
                            Case(Burn,s*28,89,z,9,16,22,2);
                            Screw(s*33,89,z,4);
                        }
                    }
                    Tube(Blue,0,92,-111,209,23,20);
                    Ring(Olive,0,92,-76,53,28,20);
                    Porthole(92,-103,Brass);
                    Sweep(Dark,20,Y,0,R(141,24,24,92),R(177,32,32,92),R(205,32,32,92));
                    Ring(Gold,0,92,201,3,32.4f,20);
                    Ring(Glass,0,92,207,2,29,20);
                    for(int i=0;i<20;i++){
                        float a=i*Tau/20;
                        Wire(Hot,P(Cos(a)*28,92+Sin(a)*28,-92),P(Cos(a)*28,92+Sin(a)*28,-66),1.45f,5);
                    }
                    Drum(-20,92,49,-1,Hot);
                    Wire(Dark,P(0,109,49),P(0,132,49),16,16);
                    Wire(Olive,P(0,129,49),P(0,135,49),17,16);
                    TopMark(135.5f,49,Paper);
                    break;
                case 1:
                    Case(Tin,26,15,-12,16,23,104,3);
                    Path(Hot,5,P(31,16,-53),P(47,13,-53),P(62,-15,-62));
                    Wire(Burn,P(59,-10,-61),P(66,-23,-64),11,12);
                    break;
                case 2:
                    Case(Blue,0,-71,55,47,79,91,5,3);
                    Case(Rubber,0,-110,53,51,12,93,3,3);
                    for(int s=-1;s<2;s+=2)Grooves(Dark,24*s,-80,31,14,5,38,4,3);
                    break;
                case 3: Butt(Green,-407);break;
            }
        }

        void Assault(int stage)
        {
            switch(stage){
                case 0:
                    Grip(4);
                    Case(Tan,0,1,14,68,79,296,8);
                    Case(Olive,0,-25,-23,70,44,169,6);
                    Case(Blue,0,17,-135,54,36,12,3);
                    Case(Dark,0,-38,104,57,45,91,4);
                    Case(Sand,0,-54,104,61,16,91,3);
                    Tube(Hot,0,10,129,512,17);
                    Sweep(Tan,12,Y,8,R(138,31,37,4),R(179,33,37,4),R(364,29,33,7),R(381,23,28,8));
                    Case(Dark,0,-27,265,54,28,178,7);
                    Rail(43,114,42,11,33);
                    Ring(Burn,0,10,409,66,21);
                    Ring(Brass,0,10,444,8,19);
                    Ring(Burn,0,10,481,66,23);
                    for(int i=0;i<5;i++)Ring(Blue,0,10,456+i*11,5,24);
                    Bore(0,10,518,24,Coal);
                    for(int s=-1;s<=1;s+=2){
                        Case(Blue,s*34,9,-14,5,26,198,2.5f);
                        Case(Sand,s*36,-19,78,4,28,108,2);
                        Vent(s*37,9,12,87,14,Dark);
                        for(int i=0;i<6;i++)Vent(33*s,13,169+32*i,21,12,Dust());
                        Grooves(Hot,34*s,-12,188,11,14,14,6,-14);
                        Case(Orange,s*39,-12,-56,7,14,27,3,14);
                        Screw(37*s,13,-94,4);Screw(s*38,-16,121,4);
                        Mark(38*s,-19,45,Coal);
                    }
                    Case(Burn,0,61,13,43,26,85,3);
                    Case(Blue,0,73,16,33,22,56,4);
                    Tube(Dark,0,95,-38,59,25,20);
                    Porthole(95,-38,Sand);
                    Drum(-21,95,7,-1,Blue);
                    Ring(Sand,0,95,59,7,26);
                    Ring(Glass,0,95,63,2,23);
                    Case(Hot,0,54,363,18,46,14,3,-7);
                    RoundSight(0,91,366,17,Cyan);
                    break;
                case 1:
                    Case(Tin,-35,9,19,7,14,71,2);
                    Case(Burn,-48,10,-6,26,11,13,3);
                    Case(Rubber,-60,10,-6,11,17,21,3);
                    break;
                case 2: Magazine(true);break;
                case 3:
                    Tube(Burn,0,4,-338,-113,18);
                    Sweep(Tan,12,Y,7,R(-365,24,61,-24),R(-334,26,54,-22),
                        R(-294,24,28,4),R(-205,22,24,4));
                    Case(Blue,0,-48,-277,24,17,111,3,23);
                    Case(Rubber,0,-23,-369,55,129,18,5,3);
                    Case(Leather,0,20,-283,52,33,138,7);
                    break;
            }
        }
        static Color32 Dust()=>Finish(0x736047,3);
    }
}
