using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Town
    {
        // The nave, stairs and both towers already have collision volumes in the
        // shipped map. Replace only the matching run of independent visual quads.
        // Look for both ends so a changed bake cannot erase an unrelated sector.
        void RestoreChurch(BakedTown city)
        {
            o=new Vector3(93.76f,Sites[4].y,-202.94f);
            zAxis=P(.972f,.235f).normalized;
            xAxis=Vector3.Cross(U,zAxis);
            Vector3 first=At(-8,0,0),last=At(-8.56f,26.53f,4);
            bool SameXZ(Vector3 a,Vector3 b)=>Abs(a.x-b.x)<.015f&&Abs(a.z-b.z)<.015f;
            foreach(var filter in city.GetComponentsInChildren<MeshFilter>(true)){
                Mesh src=filter.sharedMesh;
                if(!src||!src.isReadable||src.name!="Ibi 0 · -2 [0]"||src.vertexCount%4!=0)continue;
                var v=new List<Vector3>();src.GetVertices(v);
                int start=-1,end=-1;
                for(int i=0;i<v.Count;i+=4){
                    if(start<0){
                        if(SameXZ(v[i],first)&&SameXZ(v[i+1],first)&&
                           Abs(v[i+1].y-v[i].y-12.46f)<.03f&&SameXZ(v[i+3],At(8,0,0)))start=i;
                    }else if(SameXZ(v[i],last)&&SameXZ(v[i+3],last)){
                        end=i+4;
                    }
                }
                if(start<0||end-start<1200||end-start>8000)continue;
                var b=batch=new Batch();
                b.pos=v;src.GetNormals(b.norm);src.GetUVs(0,b.uv);
                if(b.norm.Count!=v.Count||b.uv.Count!=v.Count){batch=null;continue;}
                b.pos.RemoveRange(start,end-start);
                b.norm.RemoveRange(start,end-start);
                b.uv.RemoveRange(start,end-start);
                int keep=b.pos.Count;
                for(int i=0;i<keep;i+=4){
                    // Retire only the generic blue AIGUA board and pole. Leave the
                    // interactive spout in place for Breeze and the water pickup.
                    var point=(b.pos[i]+b.pos[i+1]+b.pos[i+2]+b.pos[i+3])*.25f;
                    if(Abs(point.x-83)<.56f&&Abs(point.z+210.13f)<.084f&&
                       point.y>8.38f&&point.y<10.76f){
                        int tile=FloorToInt(b.uv[i].x*8)+8*FloorToInt(b.uv[i].y*16);
                        if(tile==28||tile==25)for(int j=1;j<4;j++)b.pos[i+j]=b.pos[i];
                    }
                    b.idx.Add(i);b.idx.Add(i+1);b.idx.Add(i+2);
                    b.idx.Add(i);b.idx.Add(i+2);b.idx.Add(i+3);
                }
                // Anchor the new flight at its centreline, not the old flat plaza.
                o.y=Ground(At(0,0,-3.58f));
                Parish();
                Forecourt(city);
                for(int i=keep;i<b.uv.Count;i++){var uv=b.uv[i];uv.y*=.5f;b.uv[i]=uv;}
                var mesh=new Mesh{name=src.name};
                if(v.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(v);mesh.SetNormals(b.norm);mesh.SetUVs(0,b.uv);
                mesh.SetTriangles(b.idx,0);
                ownedMeshes.Add(mesh);filter.sharedMesh=mesh;
                batch=null;
                foreach(var t in labels){
                    if(!t)continue;
                    var point=t.transform.position;
                    if(t.text=="L'ESGLÉSIA"||(t.text=="AIGUA"&&Abs(point.x-83)<.2f&&Abs(point.z+210)<.2f))
                        t.text="";
                }
                return;
            }
        }

        const int Lime=7, Marble=23, Stone=19, Cement=18, Oxide=25, Glaze=46;
        void Pediment(float width,float y,float rise,float z,float trim,int count)
        {
            Vector3 top=At(0,y+rise,z),a=At(-width,y,z),b=At(width,y,z);
            Quad(Lime,a,top,b,a);
            Quad(Stone,b,top,a,b);
            for(int s=-1;s<=1;s+=2){
                Line(Stone,At(width*s,y,z),top,trim*1.35f);
                Line(Marble,At(width*s,y+trim*.62f,z-.07f),top+U*trim*.62f-zAxis*.07f,trim*.73f);
                for(int k=0;k<count;k++){
                    float t=(k+.5f)/count;
                    Box(Marble,s*width*t,y+rise*(1-t)-trim*.67f,z-.015f,
                        trim*.49f,trim*.6f,trim*.71f);
                }
            }
            Box(Marble,0,y,z,width*2+.15f,trim,trim*1.6f);
        }

        void Parish()
        {
            // Warm lime render, dressed stone plinth and stepped nave.
            Box(Lime,0,5.96f,10,16,14.4f,20);
            Box(Lime,0,5.1f,33,24,15,29);
            Box(Stone,0,12.62f,33,24.46f,.28f,29.52f);
            Box(11,0,12.86f,33,24.7f,.26f,29.8f);
            Box(Lime,0,13.43f,25,11,2.52f,43);
            Box(Stone,0,14.63f,25,11.38f,.25f,43.32f);
            for(int s=-1;s<=1;s+=2){
                var edge=At(s*5.79f,14.76f,25);
                var peak=At(0,16.76f,25);
                Vector3 slope=(edge-peak)*(.5f*s);
                Cuboid(11,(edge+peak)*.5f,slope,Vector3.Cross(zAxis,slope).normalized*.125f,zAxis*21.78f);
                for(int j=0;j<5;j++){
                    float z=20.96f+5.88f*j;
                    Box(Stone,s*12.01f,6.14f,z-2.27f,.24f,12.35f,.48f);
                    Box(Cement,s*12.04f,9.3f,z,.084f,2.84f,1.63f);
                    Box(26,s*12.09f,9.35f,z,.064f,2.51f,1.34f);
                    for(int k=-1;k<=1;k++)Box(Stone,s*12.15f,9.35f+k*.64f,z,.075f,.062f,1.34f);
                    Box(Stone,s*12.15f,9.35f,z,.075f,2.54f,.076f);
                }
                for(int j=0;j<3;j++){
                    float z=8.88f+j*4.4f;
                    Box(Stone,s*8,6,z,.31f,12,.55f);
                    Box(26,s*8,10.56f,z+1.79f,.063f,1.75f,.91f);
                    Box(Stone,s*8,9.65f,z+1.79f,.26f,.13f,1.18f);
                }
            }
            // The surveyed front shows shallow, curved nosings. Retain the five
            // levels of the collision mesh, tapering the last two to the jambs.
            for(int j=0;j<5;j++){
                float h=.134f*(j+1),w=3.27f-.205f*j;
                Vector3 Edge(int i,float y,float lip){
                    float t=(i-10)*.1f;
                    return At(w*t,y,-3.575f+.54f*j+.325f*t*t+lip);
                }
                for(int i=0;i<20;i++){
                    var a=Edge(i,h,-.025f);var b=Edge(i+1,h,-.025f);
                    var aa=Edge(i,0,0);var bb=Edge(i+1,0,0);
                    aa.y=Min(o.y,Ground(aa))-.06f;bb.y=Min(o.y,Ground(bb))-.06f;
                    var c=Edge(i,h,-.007f);var d=Edge(i+1,h,-.007f);
                    // Bisel y goterón. Ninguna cara comparte plano con la
                    // tabica y el remate inferior sigue la rasante del atrio.
                    Quad(Stone,aa,a-U*.044f,b-U*.044f,bb);
                    Quad(Marble,a-U*.044f,a-U*.014f,b-U*.014f,b-U*.044f);
                    Quad(Lime,a-U*.014f,c,d,b-U*.014f);
                    Quad(i%3==0?Stone:Cement,c,Edge(i,h,.68f),Edge(i+1,h,.68f),d);
                    if(i>0&&i%2==0)Line(Cement,c+U*.002f,Edge(i,h+.002f,.52f),.005f);
                    if(i==0||i==19){
                        var t=i==0?a:b;
                        Quad(Cement,t,t+zAxis*.72f,t+zAxis*.72f-U*(h+.2f),t-U*(h+.2f));
                        Quad(Cement,t-U*(h+.2f),t+zAxis*.72f-U*(h+.2f),t+zAxis*.72f,t);
                    }
                }
            }
            Box(Stone,0,.25f,-.41f,6.28f,.84f,.92f);
            Box(Stone,0,.65f,-.08f,16,3.8f,.25f);
            for(int j=0;j<6;j++){
                Box(Cement,0,.13f+j*.421f,-.213f,16,.014f,.02f);
                for(int k=-8;k<8;k++){
                    float x=k+(j%2)*.5f;
                    if(Abs(x)>1.65f)Box(Cement,x,.34f+j*.421f,-.214f,.014f,.41f,.02f);
                }
            }
            Box(Marble,0,2.62f,-.11f,16,.17f,.43f);
            // Double door. Studded inset panels and a limestone surround.
            Box(24,0,3.23f,-.21f,3.64f,5.23f,.22f);
            for(int s=-1;s<=1;s+=2){
                Box(24,s*.8f,3.19f,-.34f,1.56f,5.01f,.096f);
                for(int j=0;j<7;j++)for(int k=0;k<2;k++){
                    float x=s*(.405f+.776f*k),y=1.06f+j*.711f;
                    Box(20,x,y,-.395f,.655f,.595f,.057f);
                    Box(25,x,y,-.428f,.549f,.505f,.041f);
                    for(int r=-1;r<=1;r+=2)for(int t=-1;t<=1;t+=2)
                        Line(17,At(x+.183f*r,y,-.46f),At(x,y+.181f*t,-.46f),.022f);
                    Box(20,x,y,-.455f,.061f,.061f,.032f);
                }
                Box(20,.132f*s,1.83f,-.49f,.057f,.34f,.078f);
                Box(Marble,s*1.93f,3.63f,-.37f,.55f,5.91f,.41f);
                Box(Stone,s*1.74f,3.23f,-.612f,.125f,5.2f,.09f);
                Box(Marble,s*1.97f,5.92f,-.44f,.67f,.23f,.57f);
                Box(Lime,s*5.23f,6.45f,-.075f,1.38f,2.64f,.18f);
                for(int j=0;j<2;j++){
                    float x=s*(3.52f+j*3.23f);
                    Box(Stone,x,1.27f,-.28f,1.17f,2.83f,.77f);
                    Box(Marble,x,2.71f,-.35f,1.23f,.19f,.99f);
                    Disk(Stone,x,2.79f,-.413f,.565f,.468f,.29f,16);
                    Disk(Marble,x,3.08f,-.413f,.468f,.387f,5.82f,20);
                    Disk(Stone,x,8.9f,-.413f,.402f,.572f,.29f,16);
                    Box(Marble,x,9.23f,-.41f,1.18f,.21f,1.12f);
                    Box(Marble,x,12.5f,-.13f,.61f,3.94f,.33f);
                }
                Box(Marble,s*5.18f,14.12f,-.13f,3.78f,.48f,.33f);
            }
            Box(Marble,0,6.23f,-.37f,4.52f,.82f,.42f);
            Box(Stone,0,6.35f,-.61f,.41f,.65f,.14f);
            for(int s=-1;s<=1;s+=2){
                Box(Stone,s*1.08f,6.24f,-.591f,1.421f,.416f,.06f);
                Box(Marble,s*1.08f,6.24f,-.624f,1.297f,.285f,.06f);
                for(int i=0;i<4;i++)Box(Stone,s*(1.79f+.1f*i),4.09f,-.586f,.042f,3.36f,.076f);
            }
            Pediment(2.46f,6.75f,.96f,-.53f,.17f,15);
            CrossFinial(0,7.77f,-.45f,1.16f,Stone);
            Box(Lime,0,10.03f,-.24f,15.92f,1.38f,.53f);
            for(int j=-7;j<=7;j++){
                float x=j*1.03f;
                Box(Stone,x,10.03f,-.523f,.61f,.78f,.088f);
                Box(Marble,x,10.03f,-.578f,.534f,.691f,.05f);
                Box(Stone,x,10.03f,-.64f,.19f,.19f,.105f);
                for(int k=-1;k<=1;k++)Box(Marble,x+.512f+k*.084f,10.03f,-.55f,.053f,.88f,.16f);
            }
            Box(Stone,0,10.72f,-.38f,16.26f,.23f,.98f);
            Box(Marble,0,10.91f,-.38f,16.3f,.145f,1.11f);
            // Enclose the clerestory behind the frieze, including both returns.
            Box(Lime,0,12.63f,1.93f,15.88f,3.98f,3.86f);
            for(int s=-1;s<=1;s+=2){
                float a=s*5.15f;
                Box(Stone,a,12.57f,-.044f,3.025f,2.81f,.095f);
                Box(Lime,a,12.57f,-.11f,2.824f,2.624f,.085f);
                Box(Marble,a,11.122f,-.14f,3.61f,.077f,.25f);
                Box(Marble,a,10.866f,-.502f,4.38f,.173f,1.234f);
                Box(Stone,a,10.994f,-.493f,4.51f,.125f,1.306f);
            }
            Box(25,0,12.68f,-.055f,1.69f,2.69f,.12f);
            Box(26,0,12.68f,-.136f,1.42f,2.43f,.079f);
            for(int j=-2;j<=2;j++)Box(24,0,12.68f+j*.432f,-.202f,1.42f,.042f,.07f);
            for(int j=-1;j<=1;j++)Box(24,j*.39f,12.68f,-.202f,.046f,2.43f,.07f);
            for(int s=-1;s<=1;s+=2)Box(Marble,s*1.08f,12.68f,-.157f,.42f,3.41f,.4f);
            for(int i=0;i<16;i++){
                Vector3 Rose(int k,float r,float dz)=>At(Sin(k*PI/8)*r,13.13f+Cos(k*PI/8)*r,dz);
                Quad(i%2==0?27:26,Rose(0,0,-.246f),Rose(i,.56f,-.246f),Rose(i+1,.56f,-.246f),Rose(0,0,-.246f));
                Line(20,Rose(i,.564f,-.259f),Rose(i+1,.564f,-.259f),.032f);
                Line(24,Rose(i,.172f,-.259f),Rose(i+1,.564f,-.259f),.017f);
            }
            Box(Stone,0,14.23f,-.21f,16.51f,.35f,.73f);
            Pediment(8.06f,14.46f,4.32f,-.23f,.34f,35);
            for(int i=0;i<30;i++){
                Vector3 Arch(int k)=>At(3.13f*Cos(k*PI/30),14.6f+2.94f*Sin(k*PI/30),-.296f);
                Line(Marble,Arch(i),Arch(i+1),.124f);
            }
            CrossFinial(0,18.86f,-.19f,1.27f,Oxide);
            Belfry(-8.56f,4.86f,6.1f,true);
            Belfry(9.9f,5.7f,6.3f,false);
            Cupola();

        }

        void CrossFinial(float x,float y,float z,float h,int m)
        {
            Box(m,x,y+h*.5f,z,h*.066f,h,h*.066f);
            Box(m,x,y+h*.71f,z,h*.56f,h*.067f,h*.065f);
        }

        void Belfry(float x,float w,float d,bool clock)
        {
            float face=4-d*.5f;
            Box(Lime,x,9.23f,4,w,20.86f,d);
            Box(Stone,x,.62f,4,w+.17f,3.8f,d+.17f);
            for(int i=0;i<3;i++){
                float h=i==0?2.54f:i==1?14.36f:19.5f;
                Box(Stone,x,h,4,w+.36f,.25f,d+.36f);
                Box(Marble,x,h+.19f,4,w+.54f,.17f,d+.54f);
            }
            for(int s=-1;s<=1;s+=2)for(int j=0;j<20;j++){
                float span=j%2==0?.58f:.33f;
                Box(Marble,x+s*(w-span)*.5f,3.18f+j*.816f,face-.051f,span,.77f,.125f);
            }
            // The northern dial is a blind roundel. The other has a pale
            // blue face, dark hour markers and a double stone surround.
            for(int i=0;i<48;i++){
                Vector3 Edge(int j,float r,float dz)=>At(x+r*Sin(j*PI/24),17.28f+r*Cos(j*PI/24),face-dz);
                Quad(clock?27:Lime,Edge(0,0,.066f),Edge(i,1,.066f),Edge(i+1,1,.066f),Edge(0,0,.066f));
                Line(Marble,Edge(i,1.076f,.08f),Edge(i+1,1.076f,.08f),.177f);
                Line(Stone,Edge(i,1.222f,.08f),Edge(i+1,1.222f,.08f),.064f);
                if(!clock)continue;
                Line(24,Edge(i,.945f,.106f),Edge(i+1,.945f,.106f),.062f);
                if(i%4==0)Line(24,Edge(i,.688f,.121f),Edge(i,.925f,.121f),.079f);
                else Line(24,Edge(i,.862f,.121f),Edge(i,.925f,.121f),.029f);
            }
            if(clock){
                Line(24,At(x,17.28f,face-.17f),At(x-.43f,17.57f,face-.17f),.091f);
                Line(24,At(x,17.28f,face-.19f),At(x+.44f,17.96f,face-.19f),.058f);
            }
            // Open through-arches. Each face has two jambs, a curved
            // soffit, voussoirs and an actual suspended bronze bell.
            var centre=At(x,0,4);
            var oldO=o;var oldX=xAxis;var oldZ=zAxis;
            const float r=.81f;
            for(int i=0;i<4;i++){
                float width=(i%2==0?w:d)-.28f,depth=(i%2==0?d:w)-.28f;
                zAxis=Quaternion.AngleAxis(i*90,U)*oldZ;
                xAxis=Vector3.Cross(U,zAxis);
                o=centre-zAxis*(depth*.5f);
                float jamb=width*.5f-r;
                for(int s=-1;s<=1;s+=2){
                    Box(Lime,s*(r+jamb*.5f),22.34f,.376f,jamb,5.28f,.752f);
                    Box(Marble,s*.89f,21.82f,-.044f,.19f,3.01f,.16f);
                    Box(Stone,s*(width*.5f-.25f),22.4f,-.056f,.28f,4.92f,.21f);
                }
                Box(Stone,0,20.15f,.376f,width,.98f,.76f);
                for(int k=0;k<16;k++){
                    Vector3 A(int t,float z)=>At(r*Cos(t*PI/16),23.31f+r*Sin(t*PI/16),z);
                    var a=A(k,0);var b=A(k+1,0);
                    var c=a+U*(25-a.y+o.y);var e=b+U*(25-b.y+o.y);
                    Quad(Lime,b,e,c,a);
                    Quad(Stone,a,A(k,.74f),A(k+1,.74f),b);
                    Line(Marble,a-zAxis*.045f,b-zAxis*.045f,.177f);
                }
                Box(8,0,22.64f,.41f,1.81f,.24f,.25f);
                Disk(20,0,21.2f,.41f,.572f,.41f,.34f,16);
                Disk(9,0,21.54f,.41f,.41f,.29f,.75f,16);
                Disk(20,0,22.29f,.41f,.29f,.175f,.27f,16);
                Disk(Oxide,0,20.98f,.41f,.085f,.06f,.29f);
            }
            o=oldO;xAxis=oldX;zAxis=oldZ;
            Box(Stone,x,25,4,w+.31f,.29f,d+.31f);
            Box(Marble,x,25.25f,4,w+.57f,.23f,d+.57f);
            var tip=At(x,26.56f,4);
            Vector3 Corner(int a,int b)=>At(x+a*w*.53f,25.36f,4+b*d*.53f);
            for(int s=-1;s<=1;s+=2){
                Quad(Glaze,Corner(s,s),tip,Corner(-s,s),Corner(s,s));
                Quad(Glaze,Corner(-s,s),tip,Corner(-s,-s),Corner(-s,s));
                Line(26,Corner(s,s),tip,.122f);
                Line(26,Corner(-s,s),tip,.122f);
            }
            CrossFinial(x,26.52f,4,1.09f,Oxide);
        }

        void Cupola()
        {
            Disk(Stone,0,13,27,7.26f,7.26f,4.53f,16);
            for(int j=0;j<8;j++){
                float angle=(j+.25f)*PI/4;
                var dir=P(Sin(angle),Cos(angle));
                var side=Vector3.Cross(U,dir);
                var center=At(0,16.18f,27)+dir*7.26f;
                Vector3 Port(int k)=>center+side*(1.076f*Sin(k*PI/10))+U*(.642f*Cos(k*PI/10));
                for(int k=0;k<20;k++){
                    Quad(24,center,Port(k+1),Port(k),center);
                    Line(13,Port(k),Port(k+1),.124f);
                }
            }
            Disk(Marble,0,17.53f,27,7.34f,7.72f,.42f,16);
            for(int j=0;j<12;j++){
                float a=j*PI/24,b=(j+1)*PI/24;
                Disk(Glaze,0,17.95f+6.67f*Sin(a),27,7.65f*Cos(a),7.65f*Cos(b),6.67f*(Sin(b)-Sin(a)),32);
                for(int i=0;i<8;i++){
                    Vector3 Rib(float f)=>At(7.7f*Cos(f)*Sin(i*PI/4),17.95f+6.68f*Sin(f),27+7.7f*Cos(f)*Cos(i*PI/4));
                    Line(23,Rib(a),Rib(b),.134f);
                }
            }
            Disk(Glaze,0,24.42f,27,.36f,.118f,.31f,12);
            Disk(Oxide,0,24.73f,27,.079f,.209f,.266f,12);
            Disk(Oxide,0,24.996f,27,.209f,.07f,.245f,12);
            CrossFinial(0,25.187f,27,1.63f,Oxide);
            Line(Oxide,At(-.862f,25.64f,27),At(.741f,25.64f,27),.053f);
            Quad(Oxide,At(-.862f,25.42f,27),At(-.862f,25.86f,27),At(-.525f,25.64f,27),At(-.862f,25.42f,27));
        }

        void Forecourt(BakedTown city)
        {
            // Access from les Eres. Sample at each corner, including on slopes.
            Vector3 Paint(float x,float z){
                var p=At(x,0,z);
                p.y=Ground(p)+.019f;
                return p;
            }
            for(int i=0;i<5;i++){
                float x=-15.92f+1.01f*i;
                for(int j=0;j<5;j++){
                    float a=-.85f+.46f*j;
                    Quad(47,Paint(x,a),Paint(x,a+.46f),Paint(x+.51f,a+.46f),Paint(x+.51f,a));
                }
            }
            // The southern corner is on the other side of the crossing.
            var entrance=P(94.20f,-187.21f);entrance.y=Ground(entrance);
            var westTree=Paint(-5.09f,-2.16f);
            var eastTree=Paint(5.13f,-2.23f);
            var bollards=new[]{Paint(7.21f,-1.34f),Paint(8.69f,-1.34f),Paint(10.17f,-1.34f)};
            o=entrance;
            Box(17,0,2.37f,.274f,.046f,.064f,.63f);
            PolygonSign(25,32,.369f,-.052f);
            PolygonSign(45,32,.353f,-.063f);
            Box(47,0,2.37f,-.075f,.523f,.132f,.014f);

            // The pre-construction pair of trees. Their upper leaves
            // share the animated canopy pool of other trees in the plaza.
            void TreePit(Vector3 p){
                o=p;trees.Add(p);
                Vector3 Reja(int j,float r){
                    var q=p+(xAxis*Cos(j*PI/12)+zAxis*Sin(j*PI/12))*r;
                    q.y=Ground(q)+.025f;return q;
                }
                for(int j=0;j<24;j++){
                    var a=Reja(j,.59f);var b=Reja(j+1,.59f);
                    Quad(17,p-U*.013f,a-U*.009f,b-U*.009f,p-U*.013f);
                    Line(25,a,b,.023f);Line(25,Reja(j,.19f),a,.012f);
                    for(int t=0;t<3;t++)Line(25,Reja(j,.19f+t*.128f),Reja(j+1,.19f+t*.128f),.013f);
                }
                Disk(39,0,-.026f,0,.113f,.076f,2.46f,9);
                for(int i=0;i<8;i++){
                    var a=2.4f*i;
                    var dir=xAxis*Sin(a)+zAxis*Cos(a);
                    var tip=p+dir*(.53f+.116f*(i%3))+U*(2.63f+.34f*(i%4));
                    var elbow=p+dir*.27f+U*(2.12f+.164f*(i%5));
                    Line(39,p+U*(1.55f+.102f*i),elbow,.103f);
                    Line(39,elbow,tip,.059f);
                    float x=Vector3.Dot(tip-p,xAxis),z=Vector3.Dot(tip-p,zAxis);
                    Disk(32+i%3,x,tip.y-p.y-.21f,z,.25f,.71f,.49f,7);
                    Disk(34+i%3,x,tip.y-p.y+.28f,z,.71f,.16f,.74f,7);
                }
            }
            foreach(var post in bollards){
                o=post;
                Disk(25,0,-.071f,0,.067f,.054f,.94f);
                Disk(31,0,.785f,0,.058f,.058f,.036f);
                Disk(25,0,.865f,0,.054f,.016f,.033f);
            }
            TreePit(westTree);TreePit(eastTree);
            xAxis=Vector3.right;zAxis=Vector3.forward;
            // Keep the baked points of light and embellish the ironwork around
            // the two columns at the north side of the plaza.
            Lanterns(P(80.94f,-211.49f));
            Lanterns(P(92.63f,-214.02f));
            // Herrajes de los asientos existentes, en la orientación exacta
            // del collider. Las patas y tarimas originales conservan su uso.
            foreach(var asiento in city.GetComponentsInChildren<BoxCollider>(true)){
                var q=asiento.transform.position;
                if(Abs(q.x-81)>16||Abs(q.z+204)>15||Abs(asiento.size.x-2.04f)>.01f||Abs(asiento.size.z-.58f)>.01f)continue;
                o=q-U*.53f;zAxis=asiento.transform.forward;xAxis=asiento.transform.right;
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<4;j++)Disk(25,s*.821f,.508f,-.24f+.14f*j,.018f,.012f,.008f,6);
                    for(int j=0;j<10;j++){
                        Vector3 Curva(int k)=>At(s*.821f,.64f+.108f*Sin(k*PI/10),-.045f-.248f*Cos(k*PI/10));
                        Line(25,Curva(j),Curva(j+1),.027f);
                    }
                }
            }
            xAxis=Vector3.right;zAxis=Vector3.forward;
            Patroness(city);
            // Retain the tap, interaction distance and baked footprint. The
            // cast-iron bowls are above head height, clear of the player's path.
            for(int j=0;j<fountains.Count;j++){
                var p=fountains[j];
                if(Abs(p.x-83)>.5f||Abs(p.z+210)>.5f)continue;
                p.y=Ground(p);fountains[j]=p;
                o=p;zAxis=Vector3.forward;xAxis=Vector3.right;
                // Low stone basin, stepped footing and four cast finials.
                Disk(Cement,0,-.42f,0,1.48f,1.48f,.456f,36);
                Disk(Stone,0,.036f,0,1.364f,1.35f,.131f,36);
                Disk(Stone,0,.167f,0,1.108f,1.042f,.111f,36);
                Disk(Cement,0,.278f,0,1.042f,1.011f,.25f,36);
                Disk(Stone,0,.528f,0,1.011f,1.106f,.14f,36);
                Disk(Cement,0,.668f,0,1.106f,1.083f,.073f,36);
                Disk(48,0,.742f,0,.97f,.97f,.008f,36);
                for(int k=0;k<4;k++){
                    float a=k*PI*.5f+PI*.25f,x=.913f*Cos(a),z=.913f*Sin(a);
                    Disk(25,x,.74f,z,.114f,.081f,.122f);
                    Disk(28,x,.862f,z,.078f,.044f,.19f);
                    Disk(25,x,1.052f,z,.059f,.088f,.061f);
                    Disk(25,x,1.113f,z,.088f,.029f,.092f);
                }
                Disk(Stone,0,.752f,0,.293f,.217f,.524f,12);
                Disk(Cement,0,1.276f,0,.278f,.306f,.108f,12);
                Disk(25,0,1.384f,0,.207f,.134f,.252f,12);
                Disk(25,0,1.52f,0,.138f,.105f,.94f,12);
                Disk(Oxide,0,2.4f,0,.23f,.914f,.38f,24);
                Disk(20,0,2.78f,0,.942f,.956f,.064f,24);
                Disk(48,0,2.844f,0,.895f,.895f,.017f,24);
                Disk(25,0,2.86f,0,.19f,.095f,.56f,12);
                Disk(25,0,3.42f,0,.177f,.518f,.22f,20);
                Disk(20,0,3.64f,0,.522f,.532f,.062f,20);
                Disk(25,0,3.7f,0,.121f,.044f,.47f,12);
                Disk(28,0,4.17f,0,.05f,.122f,.18f,12);
                Disk(28,0,4.35f,0,.122f,.003f,.326f,12);
                for(int i=0;i<12;i++){
                    var n=P(Sin(i*PI/6),Cos(i*PI/6));
                    Line(20,p+U*2.39f+.23f*n,p+U*2.8f+.92f*n,.047f);
                    Line(49,p+U*3.67f+.51f*n,p+U*2.85f+.59f*n,.012f);
                }
            }
        }

        void Lanterns(Vector3 foot)
        {
            o=foot+U*Ground(foot);
            Disk(25,0,-.07f,0,.216f,.141f,.51f);
            Disk(25,0,.44f,0,.137f,.089f,2.78f);
            for(int k=0;k<4;k++){
                float h=.364f+k*.054f;
                Disk(k==1?28:25,0,h,0,.164f,.158f,.031f,16);
                Disk(25,0,3.073f+k*.054f,0,.124f,.138f,.028f,16);
            }
            Disk(25,0,3.22f,0,.141f,.071f,1.36f);
            for(int j=0;j<5;j++){
                float h=j==0?4.56f:3.853f;
                var dir=P(Sin((j-.5f)*PI/2),Cos((j-.5f)*PI/2));
                var p=j==0?Vector3.zero:dir*.744f;
                if(j>0){
                    Vector3 Bend(int i)=>o+U*(3.46f+.34f*Cos(i*PI/6))+dir*(.38f+.364f*Sin(i*PI/6));
                    for(int i=0;i<6;i++)Line(25,Bend(i+3),Bend(i+4),.038f);
                    Line(25,o+p+U*3.46f,o+p+U*h,.046f);
                    Line(25,o+dir*.37f+U*3.125f,o+U*3.76f,.044f);
                }
                Disk(25,p.x,h,p.z,.094f,.187f,.083f,6);
                Disk(41,p.x,h+.083f,p.z,.157f,.217f,.424f,6);
                for(int i=0;i<6;i++){
                    var n=P(Cos(i*PI/3),Sin(i*PI/3));
                    Line(25,o+p+U*(h+.083f)+n*.157f,o+p+U*(h+.507f)+n*.217f,.019f);
                }
                Disk(25,p.x,h+.507f,p.z,.27f,.067f,.174f,6);
                Disk(25,p.x,h+.681f,p.z,.064f,.009f,.124f,6);
            }
        }

        // North court. A simplified bronze silhouette on a pink stone pedestal.
        // Leave the through route in front of it and both side streets unobstructed.
        void Patroness(BakedTown city)
        {
            var centre=P(97,-228);
            centre.y=Ground(centre);
            o=centre;zAxis=Vector3.back;xAxis=Vector3.left;
            void Pier(string name,float x,float y,float z,float w,float h,float d){
                var g=new GameObject(name);
                g.transform.SetParent(city.transform,false);
                g.transform.position=At(x,y,z);
                g.AddComponent<BoxCollider>().size=new Vector3(w,h,d);
            }
            for(int i=0;i<3;i++){
                float z=2.28f+i*.54f,h=1.41f+i*.83f;
                Box(Stone,0,(h-1)*.5f,z,12.34f,h+1,.55f);
                Box(Marble,0,h,z,12.53f,.12f,.653f);
            }
            Pier("Muro del monumento",0,1,2.83f,12.35f,3.77f,1.63f);
            for(int i=0;i<4;i++){
                float w=4.52f-.17f*i,h=.111f*(i+1);
                Box(Stone,0,h-.422f,.04f,w,.844f,w*.86f);
                Box(Marble,0,h,.04f,w+.025f,.036f,w*.86f+.025f);
                Pier("Escalón",0,h-.412f,.04f,w,.858f,w*.86f);
            }
            Box(21,0,.59f,0,1.76f,.28f,1.43f);
            Box(57,0,1.55f,0,1.54f,1.71f,1.275f);
            Box(21,0,2.439f,0,1.62f,.068f,1.316f);
            Pier("Monumento",0,2.17f,0,1.56f,3.35f,1.26f);
            const int bronze=25;
            Disk(bronze,0,2.468f,0,.464f,.811f,.27f,18);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<10;i++){
                    Vector3 Drape(int j,float r,float y){
                        float a=j*PI*.065f;
                        return At(s*r*(.61f+.58f*Sin(a)),y,-r*.51f*Cos(a));
                    }
                    var lo=Drape(i,1,2.88f);var next=Drape(i+1,1,2.88f);
                    var top=Drape(i,.351f,4.61f);var last=Drape(i+1,.351f,4.61f);
                    Quad(bronze,lo,next,last,top);
                    Quad(bronze,top,last,next,lo);
                    Quad(bronze,lo,At(0,2.61f,0),next,lo);
                    Quad(bronze,next,At(0,2.61f,0),lo,next);
                }
                float x=s*.229f;
                Disk(24,x,2.72f,-.342f,.206f,.149f,.734f,10);
                Disk(17,x,3.454f,-.342f,.173f,.224f,.319f,10);
                Disk(bronze,x,3.773f,-.342f,.136f,.122f,.21f,10);
                Disk(17,x,3.983f,-.342f,.156f,.04f,.092f,10);
                Line(bronze,At(2*x,3.737f,-.36f),At(x,3.391f,-.612f),.104f);
                Line(20,At(x,3.49f,-.615f),At(x,2.765f,-.615f),.043f);
                for(int j=0;j<2;j++){
                    var p=At(s*(5.34f+.92f*j),0,.41f+.86f*j);
                    float y=Ground(p)-o.y;
                    Disk(39,s*(5.34f+.92f*j),y-.062f,.41f+.86f*j,.144f,.082f,1.4f,8);
                    Disk(32,s*(5.34f+.92f*j),y+1.27f,.41f+.86f*j,.47f,.59f,2.41f,9);
                    Disk(37,s*(5.34f+.92f*j),y+3.68f,.41f+.86f*j,.59f,.034f,5.08f-j,9);
                }
            }
            Disk(bronze,0,4.207f,0,.464f,.18f,.412f,16);
            Disk(bronze,0,4.619f,-.094f,.144f,.176f,.247f,12);
            Disk(bronze,0,4.866f,-.094f,.168f,.214f,.263f,10);
            Disk(bronze,.162f,4.488f,-.221f,.105f,.088f,.193f,10);
            for(int i=0;i<24;i++){
                Vector3 Halo(int index,float r)=>At(r*Cos(index*PI/12),4.883f+r*Sin(index*PI/12),.108f);
                Line(20,Halo(i,.332f),Halo(i+1,.332f),.062f);
                Line(20,Halo(i,.302f),Halo(i,i%2==0?.48f:.413f),.028f);
            }
        }
    }
}
