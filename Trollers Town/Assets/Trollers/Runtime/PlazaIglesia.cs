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
            foreach(var filter in city.GetComponentsInChildren<MeshFilter>(true)){
                Mesh src=filter.sharedMesh;
                if(!src||!src.isReadable||src.name!="Ibi 0 · -2 [0]"||src.vertexCount%4!=0)continue;
                var v=new List<Vector3>();src.GetVertices(v);
                int start=-1,end=-1;
                for(int i=0;i<v.Count;i+=4){
                    if(start<0){
                        if((v[i]-first).sqrMagnitude<.001f&&
                           (v[i+1]-At(-8,12.46f,0)).sqrMagnitude<.001f&&
                           (v[i+3]-At(8,0,0)).sqrMagnitude<.001f)start=i;
                    }else if((v[i]-last).sqrMagnitude<.001f&&(v[i+3]-last).sqrMagnitude<.001f){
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
                    b.idx.Add(i);b.idx.Add(i+1);b.idx.Add(i+2);
                    b.idx.Add(i);b.idx.Add(i+2);b.idx.Add(i+3);
                }
                Parish();
                for(int i=keep;i<b.uv.Count;i++){var uv=b.uv[i];uv.y*=.5f;b.uv[i]=uv;}
                var mesh=new Mesh{name=src.name};
                if(v.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(v);mesh.SetNormals(b.norm);mesh.SetUVs(0,b.uv);
                mesh.SetTriangles(b.idx,0);
                ownedMeshes.Add(mesh);filter.sharedMesh=mesh;
                batch=null;
                foreach(var t in labels)if(t&&t.text=="L'ESGLÉSIA")t.text="";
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
            // Five treads match the baked stair run. Projecting nosings and
            // a landing close the gap between the last tread and timber door.
            for(int i=0;i<5;i++){
                float h=(i+1)*.134f,z=-3.3f+i*.54f;
                Box(Stone,0,.5f*h-.18f,z,6.3f,h+.36f,.55f);
                Box(Marble,0,h-.032f,z-.027f,6.36f,.065f,.57f);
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
                Box(8,s*.8f,3.19f,-.34f,1.56f,5.01f,.096f);
                for(int j=0;j<7;j++)for(int k=0;k<2;k++){
                    float x=s*(.405f+.776f*k),y=1.06f+j*.711f;
                    Box(9,x,y,-.395f,.655f,.595f,.057f);
                    Box(8,x,y,-.428f,.549f,.505f,.041f);
                    Box(20,x,y,-.455f,.046f,.046f,.032f);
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
                for(int j=0;j<2;j++){
                    float a=s*(2.49f+j*3.13f);
                    Box(Stone,a,12.57f,-.044f,1.53f,2.25f,.095f);
                    Box(Lime,a,12.57f,-.11f,1.38f,2.11f,.085f);
                    Box(Marble,a,11.44f,-.14f,1.6f,.077f,.25f);
                }
            }
            Box(25,0,12.68f,-.055f,1.69f,2.69f,.12f);
            Box(26,0,12.68f,-.136f,1.42f,2.43f,.079f);
            for(int j=-2;j<=2;j++)Box(24,0,12.68f+j*.432f,-.202f,1.42f,.042f,.07f);
            for(int j=-1;j<=1;j++)Box(24,j*.39f,12.68f,-.202f,.046f,2.43f,.07f);
            for(int s=-1;s<=1;s+=2)Box(Marble,s*1.08f,12.68f,-.157f,.42f,3.41f,.4f);
            Box(Stone,0,14.23f,-.21f,16.51f,.35f,.73f);
            Pediment(8.06f,14.46f,4.32f,-.23f,.34f,35);
            for(int i=0;i<30;i++){
                Vector3 Arch(int k)=>At(3.13f*Cos(k*PI/30),14.6f+2.94f*Sin(k*PI/30),-.296f);
                Line(Marble,Arch(i),Arch(i+1),.124f);
            }
            CrossFinial(0,18.86f,-.19f,1.27f,Oxide);
            Belfry(-8.56f,4.86f,6.1f,false);
            Belfry(9.9f,5.7f,6.3f,true);
            Cupola();
            ChurchSquare();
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
            if(clock){
                for(int i=0;i<48;i++){
                    Vector3 Edge(int j,float r,float dz)=>At(x+r*Sin(j*PI/24),17.28f+r*Cos(j*PI/24),face-dz);
                    Quad(25,Edge(0,0,.066f),Edge(i,1,.066f),Edge(i+1,1,.066f),Edge(0,0,.066f));
                    Line(Marble,Edge(i,1.076f,.08f),Edge(i+1,1.076f,.08f),.17f);
                    if(i%4==0)Line(23,Edge(i,.77f,.121f),Edge(i,.925f,.121f),.062f);
                }
                Line(23,At(x,17.28f,face-.17f),At(x-.43f,17.57f,face-.17f),.091f);
                Line(23,At(x,17.28f,face-.19f),At(x+.44f,17.96f,face-.19f),.058f);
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
            var tip=At(x,27.56f,4);
            Vector3 Corner(int a,int b)=>At(x+a*w*.53f,25.36f,4+b*d*.53f);
            for(int s=-1;s<=1;s+=2){
                Quad(Glaze,Corner(s,s),tip,Corner(-s,s),Corner(s,s));
                Quad(Glaze,Corner(-s,s),tip,Corner(-s,-s),Corner(-s,s));
                Line(26,Corner(s,s),tip,.122f);
                Line(26,Corner(-s,s),tip,.122f);
            }
            CrossFinial(x,27.52f,4,1.09f,Oxide);
        }

        void Cupola()
        {
            Disk(Stone,0,13,27,7.26f,7.26f,4.53f,16);
            Disk(Marble,0,17.53f,27,7.34f,7.72f,.42f,16);
            for(int j=0;j<12;j++){
                float a=j*PI/24,b=(j+1)*PI/24;
                Disk(Glaze,0,17.95f+6.67f*Sin(a),27,7.65f*Cos(a),7.65f*Cos(b),6.67f*(Sin(b)-Sin(a)),32);
                for(int i=0;i<8;i++){
                    Vector3 Rib(float f)=>At(7.7f*Cos(f)*Sin(i*PI/4),17.95f+6.68f*Sin(f),27+7.7f*Cos(f)*Cos(i*PI/4));
                    Line(23,Rib(a),Rib(b),.134f);
                }
            }
            Disk(Stone,0,24.42f,27,.83f,.57f,1.31f,12);
            Disk(Glaze,0,25.73f,27,.69f,.16f,.61f,12);
            CrossFinial(0,26.24f,27,1.34f,Oxide);
        }

        void ChurchSquare()
        {
            // Limestone borders follow the surveyed slope instead of a
            // horizontal pad. Leave the existing ground visible between bands.
            for(int j=0;j<4;j++){
                float h=j<2?-4.12f-j*.31f:-14.34f-(j-2)*.31f;
                Vector3 Edge(float x,float z){
                    var a=At(x,0,z);
                    a.y=Ground(a)+.018f;
                    return a;
                }
                var a=Edge(-8,h);var b=Edge(-8,h+.18f);
                for(int k=1;k<=32;k++){
                    var c=Edge(-8+k*.5f,h+.18f);var d=Edge(-8+k*.5f,h);
                    Quad(j%2==0?Stone:17,a,b,c,d);
                    a=d;b=c;
                }
            }
            // Retain the tap, interaction distance and baked footprint. The
            // cast-iron bowls are above head height, clear of the player's path.
            foreach(var p in fountains){
                if(Abs(p.x-83)>.5f||Abs(p.z+210)>.5f)continue;
                o=p;zAxis=Vector3.forward;xAxis=Vector3.right;
                Disk(Stone,0,-.021f,0,.81f,.72f,.107f,16);
                Disk(Cement,0,.085f,0,.646f,.526f,.163f,16);
                Disk(25,0,.248f,0,.348f,.288f,.263f,16);
                Disk(25,0,1.52f,0,.138f,.105f,.94f,12);
                Disk(Oxide,0,2.4f,0,.23f,.914f,.38f,24);
                Disk(20,0,2.78f,0,.942f,.956f,.064f,24);
                Disk(48,0,2.844f,0,.895f,.895f,.017f,24);
                Disk(25,0,2.86f,0,.19f,.095f,.56f,12);
                Disk(25,0,3.42f,0,.177f,.518f,.22f,20);
                Disk(20,0,3.64f,0,.522f,.532f,.062f,20);
                Disk(25,0,3.7f,0,.121f,.044f,.47f,12);
                for(int i=0;i<12;i++){
                    var n=P(Sin(i*PI/6),Cos(i*PI/6));
                    Line(20,p+U*2.39f+.23f*n,p+U*2.8f+.92f*n,.047f);
                    Line(49,p+U*3.67f+.51f*n,p+U*2.85f+.59f*n,.012f);
                }
            }
        }
    }
}
