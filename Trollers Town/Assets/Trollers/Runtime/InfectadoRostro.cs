using static TT.Anatomia;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    internal sealed partial class InfectadoForma
    {
        static float Spot(float x,float y,float a,float b,float w,float h)
        {
            float u=(x-a)/w,v=(y-b)/h;
            return Exp(-u*u-v*v);
        }
        static int Tone(int ink,int tint,float f)
        {
            int value=ink&0x0F000000;
            for(int j=0;j<=16;j+=8)value|=RoundToInt(Lerp((ink>>j)&255,(tint>>j)&255,f))<<j;
            return value;
        }

        // Join the open border to the back of the skull, carrying the jaw
        // weight under each ear. No detached chin or floating cheek pieces.
        void Visage()
        {
            Bone(2,3);
            int start=pos.Count;
            float width=k==1?.945f:k==2?1.044f:k==4?1.021f:.992f;
            float longFace=k==1?1.048f:k==5?1.14f:1.088f;
            for(int j=0;j<Neutral.Length/3;j++){
                float x=.01f*Neutral[j*3],y=.01f*Neutral[j*3+1],z=.01f*Neutral[j*3+2];
                float side=Abs(x),hurt=x*mark>0?1:0;
                float socket=Spot(side,y,3.21f,2.52f,1.98f,1.35f);
                float eye=Spot(side,y,3.16f,2.64f,1.42f,.80f);
                float arch=Spot(side,y,3.13f,3.98f,2.41f,.59f);
                float cheek=Spot(side,y,4.52f,-.21f,1.79f,1.13f);
                float hollow=Spot(side,y,4.55f,-2.62f,1.77f,2.17f);
                float fold=Spot(side+.33f*y,y,1.3f,-3.18f,.31f,1.64f);
                float mouth=Spot(side,y,0,-4.32f,2.58f,1.02f);
                float lip=Spot(side,y,0,-4.32f,2.61f,.96f);
                float jaw=SmoothStep(0,1,InverseLerp(-3.92f,-4.55f,y));
                jaw*=1-.78f*SmoothStep(0,1,InverseLerp(2.07f,5.78f,side))*Spot(0,y,0,-4.3f,1,2.32f);
                float chin=Spot(side,y,0,-7.76f,2.7f,1.46f);
                float stripe=Spot(x*mark+.33f*y,y,3.97f,.15f,.67f,2.47f);
                float split=Spot(x*mark,y,2.28f,-5.31f,.81f,1.96f);
                float stubble=SmoothStep(0,1,InverseLerp(-3.82f,-7.8f,y))*(k==0||k==4?.44f:.11f);
                int tone=Tone(flesh,0x41413C,stubble);
                tone=Tone(tone,0xC5B79C,.39f*cheek+.23f*chin);
                tone=Tone(tone,0x554240,.52f*hollow+.35f*fold);
                tone=Tone(tone,0x4A343E,(.61f+.21f*hurt)*socket);
                tone=Tone(tone,0x4B3031,.82f*lip);
                tone=Tone(tone,0x521F22,(.89f*stripe+.83f*split)*(.73f+.24f*Sin(y*4+x)));
                float yy=(y-2.64f)*longFace+1.07f;
                yy+=(y-2.64f)*eye*(.32f-.39f*hurt);
                yy-=.41f*arch+.19f*mouth*x*mark;
                float zz=4.46f+z*1.03f-.43f*socket+.44f*arch+.51f*cheek-.87f*hollow-.29f*fold+.32f*chin;
                zz+=.21f*mouth-.23f*stripe;
                Add(P(x*width,yy,zz),tone,jaw);
                // Face-local centimetres keep pores and eyebrows stationary
                // over the cheekbones, nose and lips while the jaw moves.
                uv[uv.Count-1]=new Vector2(x,y);
                var color=col[col.Count-1];color.a=6;col[col.Count-1]=color;
            }
            for(int i=0;i<SurfaceIndices.Length;i+=3)
                Tri(start+SurfaceIndices[i],start+SurfaceIndices[i+1],start+SurfaceIndices[i+2]);

            int count=Outline.Length;
            int skull=pos.Count;
            for(int ring=0;ring<5;ring++){
                float angle=ring*PI/10;
                for(int j=0;j<count;j++){
                    int slot=start+Outline[j];
                    Vector3 p=(pos[slot]-basePos[2])*100;
                    float a=Atan2((p.y+1.48f)*.76f,p.x);
                    float upper=Max(0,Sin(a)),lower=Max(0,-Sin(a));
                    Vector3 q=P(8.13f*width*Cos(a)*Cos(angle),1.32f+Sin(a)*10.92f*Cos(angle),
                        -1.16f-9.83f*Sin(angle)+lower*2.83f*Cos(angle));
                    if(ring==0){
                        q.x=Lerp(p.x,q.x,.67f);
                        q.y=Lerp(p.y,q.y,.62f);
                        q.z=Lerp(p.z,q.z,.53f);
                        q.z+=upper*.91f;
                    }
                    float mix=lower*lower*(ring==0?.72f:ring==1?.28f:0);
                    Add(q,Tone(flesh,hair,.21f*upper),mix);
                    Vector2 border=uv[slot];
                    uv[uv.Count-1]=border*(1.12f+.17f*ring);
                    var color=col[col.Count-1];color.a=6;col[col.Count-1]=color;
                }
                for(int j=0;j<count;j++){
                    int next=(j+1)%count;
                    int at=skull+ring*count;
                    int a=ring==0?start+Outline[j]:at-count+j;
                    int b=ring==0?start+Outline[next]:at-count+next;
                    Tri(a,at+j,b);Tri(at+j,at+next,b);
                }
            }
            int back=pos.Count;
            Add(P(0,1.33f,-11.03f),0x6000000+skins[k]);
            uv[uv.Count-1]=new Vector2(0,20);
            for(int j=0;j<count;j++)Tri(back-count+j,back,back-count+(j+1)%count);

            // Mirror each edge loop onto a convex patch. The eye and mouth
            // use their own continuous coordinates for iris and dental detail.
            void Aperture(short[] edge,bool eye)
            {
                int n=edge.Length/2,offset=pos.Count;
                for(int row=0;row<3;row++){
                    for(int t=0;t<=n;t++){
                        int lo=start+edge[t],hi=start+edge[(edge.Length-t)%edge.Length];
                        float u=(float)t/n,f=.5f*row;
                        Vector3 p=Vector3.Lerp(pos[lo],pos[hi],f);
                        float weight(int at)=>bind[at].boneIndex0==3?bind[at].weight0:bind[at].weight1;
                        float bend=eye?0:Lerp(weight(lo),weight(hi),f);
                        p.z+=row==1?Sin(u*PI)*(eye?.00182f:-.0028f):0;
                        Add((p-basePos[2])*100,eye?0x4ACA795:0x5291519,bend);
                        uv[uv.Count-1]=new Vector2(u,f);
                    }
                }
                for(int row=0;row<2;row++)for(int t=0;t<n;t++){
                    int i=offset+row*(n+1)+t;
                    if(t>0)Tri(i,i+1,i+n+1);
                    if(t<n-1)Tri(i+1,i+n+2,i+n+1);
                }
            }
            Aperture(LeftLid,true);Aperture(RightLid,true);Aperture(LipLine,false);

            Bone(2);
            for(int s=-1;s<2;s+=2){
                float x=s*7.71f*width;
                Oval(Tone(flesh,0x783E3D,.28f),x,.04f,1.15f,1.16f,2.84f,1.61f,10);
                if(low)continue;
                Oval(Shadow,x+s*.54f,.18f,2.1f,.6f,1.78f,.51f);
            }
        }
    }
}
