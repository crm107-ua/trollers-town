using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class WeaponSculpt
    {
        internal Mesh[] Extras()
        {
            var set=new Mesh[5];
            TriggerHand();set[0]=FinishMesh("Mano derecha");
            SupportHand();set[1]=FinishMesh("Mano izquierda");
            Sleeve(false);set[2]=FinishMesh("Manga derecha");
            Sleeve(true);set[3]=FinishMesh("Manga izquierda");
            Flash();set[4]=FinishMesh("Fogonazo");
            return set;
        }

        // Knuckles, leather gussets, reinforced fingertips and stitched cuffs.
        void Finger(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float r)
        {
            var axis=(d-c).normalized;
            Sweep(Glove,8,Y,0,Slice(a,r*1.04f),Slice(b,r),Slice(Vector3.Lerp(b,c,.55f),r*.86f),
                Slice(c,r*.97f),Slice(d-axis*3.4f,r*.84f),Slice(d,r*.47f));
            var mid=Vector3.Lerp(c,d,.56f);
            Sweep(Rubber,8,Y,0,Slice(mid,r*.91f),Slice(d-axis*3,r*.87f),Slice(d+axis,r*.36f));
            var joint=(c-b).normalized;
            Wire(Leather,b+joint*4,b+joint*6,r*.984f,8);
        }

        void TriggerHand()
        {
            Sweep(Glove,12,Y,0,R(-16,29,32,-1),R(3,31,34,0),R(24,28,40,-3,-5),
                R(52,25,43,-5,-3),R(77,23,41,-5,-4),R(91,16,30,-5,-8));
            // Outside the palm
            Case(Coal,16,-4,45,11,62,47,5,0,0,-6);
            for(int j=0;j<4;j++){
                float h=-31+j*17;
                Wire(Rubber,P(16,h,54),P(16,h+1,74),8.65f,8);
                Wire(Blue,P(23,h,55),P(23,h,65),1.37f,5);
            }
            for(int i=0;i<3;i++){
                float y=-34+i*18;
                Finger(P(-3,y,72),P(-14,y,86),P(-36,y+2,91),P(-62,y+2,82),8.94f);
            }
            Finger(P(-1,17,68),P(-8,24,94),P(-22,26,118),P(-39,27,128),9.35f);
            Finger(P(-14,13,16),P(-37,17,28),P(-58,24,47),P(-64,23,73),12.8f);
            Path(Seam,1.14f,P(15,-31,17),P(21,-26,45),P(22,-18,61));
        }

        void SupportHand()
        {
            Sweep(Glove,12,Y,0,R(-17,32,31,-6),R(3,35,29,-5),R(24,41,26,0,5),
                R(55,43,23,5,14),R(78,39,23,8,17),R(88,26,16,9,17));
            for(int i=0;i<4;i++){
                float z=25+18*i;
                float high=34+(i==2?10:i==3?6:-1);
                Finger(P(31,-3,z),P(53,2,z),P(67,14,z-2),P(65,high,z-7),8.8f);
                Wire(Coal,P(13,-15,z),P(33,-13,z),7.8f,7);
            }
            // The thumb and wrist are closest to the portrait camera.
            Finger(P(-7,1,16),P(-18,20,46),P(-15,36,70),P(-13,40,97),12.3f);
            Sweep(Rubber,9,Y,0,R(2,15,20,5,-12),R(18,16,19,11,-14),R(43,13,16,18,-16));
            Path(Seam,1.43f,P(-27,10,5),P(-28,17,24),P(-25,29,45),P(-23,34,65));
            Path(Coal,2.4f,P(-28,3,6),P(-32,10,24),P(-28,23,41));
            for(int i=0;i<5;i++){
                float y=11+3.1f*i;
                Wire(Leather,P(-29,y,20+i*4),P(-29,y+2,24+i*4),1.41f,5);
            }
        }

        void Sleeve(bool left)
        {
            float s=left?-1:1;
            Sweep(Cloth,14,Y,0,R(-473,62,64),R(-367,65,68),R(-318,61,64,-2,3*s),
                R(-263,66,64,2,-1*s),R(-222,58,60,-2,-2*s),R(-177,61,58),
                R(-164,58,54),R(-139,57,54,1,4*s),R(-124,51,50),R(-104,55,49,1,0),
                R(-91,49,48,-2,1),R(-82,51,48,1,-1),R(-66,44,43));
            Sweep(Glove,14,Y,0,R(-85,40,42),R(-73,47,46),R(-60,45,44),R(-40,39,39),R(-8,34,33),R(8,31,30));
            Ring(Rubber,0,0,-49,19,44,16);
            Ring(Coal,0,0,-59,3,45,16);
            Ring(Leather,0,0,-41,3,44,16);
            for(int i=0;i<7;i++){
                float a=i*Tau/7;
                Wire(Rubber,P(39*Sin(a),39*Cos(a),-36),P(33*Sin(a),33*Cos(a),-8),2.3f,5);
            }
            Path(Rubber,2.35f,P(0,53,-149),P(0,55,-128),P(0,49,-107),P(0,49,-88));
            for(int i=0;i<4;i++)
                Wire(Seam,P(5,53-i,-143+i*12),P(5,53-i,-137+i*12),1.1f,5);
            if(left){
                Case(Burn,0,42,-52,42,12,39,4);
                Case(Hot,0,48,-52,37,5,35,2);
                Case(Lens,0,51,-52,29,3,26,1);
                Case(Cyan,-3,53,-52,15,1,2,.25f);
                Case(Teal,7,53,-52,3,1,5,.25f);
                for(int s1=-1;s1<2;s1+=2)
                    for(int s2=-1;s2<2;s2+=2)
                        Wire(Tin,P(16*s1,50,-52+15*s2),P(16*s1,51.7f,-52+15*s2),1.25f,6);
            }else{
                Case(Rubber,0,43,-51,44,8,23,2);
                TopMark(47.2f,-51,Grey);
            }
        }

        void Flash()
        {
            Sweep(Flame,9,Y,0,R(-2,6,6),R(19,22,22),R(52,14,14),R(128,2,2));
            for(int i=0;i<9;i++){
                float a=i*Tau/9;
                var dir=P(Sin(a),Cos(a),0);
                float span=41+18*Sin(7.5f*i);
                float len=102+41*Sin(4.31f*i);
                Sweep(i%2==0?Fire:Glow,5,Y,0,Slice(dir*14,4),
                    Slice(dir*23+Z*19,9),Slice(dir*(span*.65f)+Z*(len*.56f),5.6f),
                    Slice(dir*span+Z*len,.42f));
                if(i%2==1)Wire(Flame,dir*(span+14)+Z*43,dir*(span+23)+Z*68,1.2f,4);
            }
        }
    }
}
