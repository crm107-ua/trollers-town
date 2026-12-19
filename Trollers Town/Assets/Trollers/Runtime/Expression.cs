using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // Keep the 468 fitted landmarks as controls. Refine the surface in object
    // space only on visible heads. Its material and photo atlas remain shared.
    public sealed class Expression : MonoBehaviour
    {
        public Mesh source {get; private set;}
        Mesh animated;
        MeshRenderer view;
        Vector3[] basePose, pose;
        Edge[] edges;
        int actor;
        float age,blink,seed,previous;
        bool lids,doubleBlink;
        const int Face=468;
        static readonly int[] high={246,161,160,159,158,157,173,466,388,387,386,385,384,398};
        static readonly int[] low={7,163,144,145,153,154,155,249,390,373,374,380,381,382};
        static readonly int[] contour={10,338,297,332,284,251,389,356,454,323,361,288,397,365,379,378,400,377,152,148,176,149,150,136,172,58,132,93,234,127,162,21,54,103,67,109};

        public void Prepare(int id)
        {
            view=GetComponent<MeshRenderer>();
            actor=id;
            seed=id*.976f;
            lids=id!=0 && id!=4 && id!=14 && id!=17 && id!=8 && id!=12;
            blink=1.5f+Abs(Cos(seed))*2.4f;
            source=GetComponent<MeshFilter>().sharedMesh;
        }

        readonly struct Edge
        {
            public readonly int a,b;
            public readonly Vector3 curvature;
            public Edge(int i,int j,Vector3 c){a=i;b=j;curvature=c;}
        }

        void Refine()
        {
            var rest=source.vertices;
            var normal=source.normals;
            var uv=new List<Vector2>(source.uv);
            var triangles=source.triangles;
            var indices=new List<int>(triangles.Length*4);
            var mids=new List<Edge>(triangles.Length/2+96);
            var lookup=new Dictionary<int,int>(triangles.Length/2+96);
            // The hairline on the original atlas terminates before the crown.
            // Curve the first two skull rings gently into it, closing the UV
            // discontinuity with a narrow strip sampled at the actual perimeter.
            int n=contour.Length;
            if(actor==13){
                // The original group portrait has a hand across the middle of
                // the chin. Sample the unobstructed cheek at the same latitude.
                for(int j=0;j<Face;j++){
                    var q=uv[j];
                    float w=SmoothStep(0,1,InverseLerp(-.06f,-.069f,rest[j].y));
                    float side=q.x-.5f;
                    q.x=.5f+Sqrt(side*side+w*.041f*.041f);
                    uv[j]=q;
                }
            }
            if(actor==5){
                // The respirator stands clear of the lips and has a convex seam
                // down the middle. Preserve the eye sockets and the side ties.
                for(int j=0;j<Face;j++){
                    var p=rest[j];
                    float front=InverseLerp(.075f,.058f,Abs(p.x));
                    float mask=SmoothStep(0,1,InverseLerp(.001f,-.013f,p.y))*front;
                    float depth=.120f-Abs(p.x)*(.41f+4.7f*Abs(p.x))-.029f*Pow(Clamp01(-p.y/.109f),2);
                    p.z=Lerp(p.z,depth+.0007f*Sin(260*p.y),mask);rest[j]=p;
                }
                for(int j=0;j<n;j++)rest[Face+j]=rest[contour[j]];
            }
            for(int j=0;j<n;j++)
            {
                int i=contour[j];
                var a=rest[i];
                float forehead=SmoothStep(0,1,InverseLerp(.027f,.07f,a.y));
                float under=SmoothStep(0,1,InverseLerp(-.04f,-.104f,a.y));
                for(int r=1;r<=3;r++)
                {
                    int k=Face+j+r*n;
                    float t=r*.25f;
                    Vector3 b=rest[Face+j+4*n];
                    var p=Vector3.Lerp(a,b,t);
                    float bow=Sin(t*PI);
                    p.y+=bow*(.013f*forehead-.009f*under);
                    p.x+=bow*Sign(a.x)*.0032f*Clamp01(Abs(a.x)/.058f);
                    p.z+=bow*.008f*forehead;
                    rest[k]=p;
                }
                // Sample only the last few texels at the rim. A duplicate
                // edge carries the flat skull UVs on the second strip.
                uv[Face+j]=uv[i];
                float extension=Lerp(.016f,-.02f,forehead);
                uv[Face+j+n]=uv[i]+(uv[i]-Vector2.one*.5f).normalized*extension;
            }
            // Duplicate the second ring at identical positions for a clean UV
            // break. The rest of the cranium must never sample across the eyes.
            int count=rest.Length;
            System.Array.Resize(ref rest,count+n);
            System.Array.Resize(ref normal,count+n);
            for(int j=0;j<n;j++){
                int k=Face+n+j;
                rest[count+j]=rest[k];normal[count+j]=normal[k];
                uv.Add(new Vector2(.003f,.003f));
            }
            for(int f=0;f<triangles.Length;f+=3)
            {
                bool rear=triangles[f]>=Face+2*n||triangles[f+1]>=Face+2*n||triangles[f+2]>=Face+2*n;
                if(!rear)continue;
                for(int t=f;t<f+3;t++){
                    int j=triangles[t]-Face-n;
                    if(j>=0 && j<n)triangles[t]=count+j;
                }
            }
            int Mid(int a,int b)
            {
                int key=Min(a,b)*rest.Length+Max(a,b);
                if(lookup.TryGetValue(key,out var found))return found;
                // Quadratic Phong projection onto the endpoint tangent planes.
                // Cap displacement so nostrils, eyelids and lip corners retain
                // the particular profile of the photographic fit.
                Vector3 v=rest[b]-rest[a];
                Vector3 c=(normal[b]*Vector3.Dot(normal[b],v)-normal[a]*Vector3.Dot(normal[a],v))*.18f;
                int index=rest.Length+mids.Count;
                mids.Add(new Edge(a,b,Vector3.ClampMagnitude(c,.00165f)));
                uv.Add((uv[a]+uv[b])*.5f);
                lookup.Add(key,index);return index;
            }
            void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
            for(int i=0;i<triangles.Length;i+=3)
            {
                int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                int x=Mid(a,b),y=Mid(b,c),z=Mid(c,a);
                Tri(a,x,z);Tri(x,b,y);Tri(z,y,c);Tri(x,y,z);
            }
            edges=mids.ToArray();
            basePose=rest;
            pose=new Vector3[uv.Count];
            rest.CopyTo(pose,0);
            RefinePose();
            animated=new Mesh{name="Retrato · "+name};
            animated.MarkDynamic();
            animated.vertices=pose;animated.SetUVs(0,uv);
            animated.SetTriangles(indices,0);animated.RecalculateNormals();
            // The UV seam must share one continuous shading normal.
            var normals=animated.normals;
            void Weld(int i,int j){normals[i]=normals[j]=(normals[i]+normals[j]).normalized;}
            for(int j=0;j<n;j++)
            {
                int k=(j+1)%n;
                Weld(contour[j],Face+j);
                Weld(Face+n+j,count+j);
                Weld(Mid(contour[j],contour[k]),Mid(Face+j,Face+k));
                Weld(Mid(Face+n+j,Face+n+k),Mid(count+j,count+k));
            }
            animated.normals=normals;
            GetComponent<MeshFilter>().sharedMesh=animated;
        }

        void RefinePose()
        {
            int k=basePose.Length;
            for(int j=0;j<edges.Length;j++){
                var e=edges[j];
                pose[k++]=(pose[e.a]+pose[e.b])*.5f+e.curvature;
            }
        }

        void LateUpdate()
        {
            if(!view||!view.isVisible||!source||source.vertexCount!=900)return;
            var cam=Camera.main;
            if(!cam||(cam.transform.position-transform.position).sqrMagnitude>38)return;
            if(!animated)Refine();
            if(actor==12)return;
            age+=Min(.08f,Time.unscaledDeltaTime);
            if(age-previous<.015f)return;
            previous=age;
            float since=age-blink;
            float shut=lids?SmoothStep(0,.965f,1-Abs(since)/(since<0?.075f:.142f)):0;
            if(since>.15f){
                doubleBlink=!doubleBlink && Cos(age*3+seed)>.87f;
                blink=age+(doubleBlink?.17f:2.13f+Abs(Sin(age+seed))*2.93f);
            }
            float breathe=Sin(age*1.737f+seed);
            float smile=SmoothStep(0,1,Sin(age*.87f+seed));
            float brow=SmoothStep(0,1,(Sin(age*.937f+seed)+Sin(age*2.7f+seed)-.72f)*.8f);
            for(int j=0;j<Face;j++){
                var p=basePose[j];
                var x=Abs(p.x);
                if(p.y<-.034f && actor!=5){
                    float lip=Clamp01(1-Abs(p.y+.06f)/.026f);
                    float corner=Clamp01(1-Abs(x-.025f)/.019f);
                    float chin=Clamp01((-p.y-.055f)*71)*Clamp01(1-x/.052f)*lip;
                    p.y+=.00185f*smile*lip*corner-.00115f*breathe*chin;
                    p.x*=1+.025f*smile*lip*corner;
                }
                else if(p.y>.024f && p.z>.055f && lids){
                    float arch=Clamp01(1-Abs(p.y-.038f)/.018f)*Clamp01(1-Abs(x-.031f)/.033f);
                    p.y+=arch*(.00185f*brow*(p.x>0?1:.72f)-.00063f*shut);
                }
                pose[j]=p;
            }
            if(lids)for(int j=0;j<high.Length;j++){
                int a=high[j],b=low[j];
                var d=(basePose[a]-basePose[b])*shut;
                pose[a]=basePose[a]-.78f*d;
                pose[b]=basePose[b]+.22f*d;
            }
            RefinePose();
            animated.SetVertices(pose,0,pose.Length,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        }
        void OnDestroy(){if(animated)Destroy(animated);}
    }
}
