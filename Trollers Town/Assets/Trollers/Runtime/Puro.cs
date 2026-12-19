using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace TT
{
    // One transparent draw attached to Eduardo's actual cigar. Smoke is a
    // pair of short ribbons, with no simulation or particles left in the world.
    public sealed class Puro : MonoBehaviour
    {
        internal static Vector3 StartMM=>new Vector3(-14,-57,101);
        internal static Vector3 Axis=>new Vector3(-.49f,-.135f,.86f).normalized;
        MeshRenderer owner,draw;
        Mesh ash;
        Material heat;
        Vector3 previous,drift;
        float age;
        static readonly int Current=Shader.PropertyToID("_Current");

        internal void Attach(MeshRenderer hair)
        {
            owner=hair;
        }

        void OnDisable()=>Hide();
        void Hide()
        {
            if(draw)draw.enabled=false;
            age=0;
            drift=Vector3.zero;
        }
        void OnDestroy()
        {
            if(ash)Destroy(ash);
            if(heat)Destroy(heat);
        }
        void LateUpdate()
        {
            var cam=Camera.main;
            if(!owner||!owner.enabled||owner.forceRenderingOff||!cam||
                (cam.cullingMask&(1<<gameObject.layer))==0){Hide();return;}
            Vector3 at=transform.TransformPoint((StartMM+Axis*114)*.001f);
            float distance2=(at-cam.transform.position).sqrMagnitude;
            if(distance2>196||distance2<.036f){Hide();return;}
            var screen=cam.WorldToViewportPoint(at);
            if(screen.z<cam.nearClipPlane||screen.x<-.08f||screen.x>1.08f||screen.y<-.17f||screen.y>1.02f){
                Hide();return;
            }
            if(!draw){
                var shader=Resources.Load<Shader>("Puro");
                if(!shader||!shader.isSupported){enabled=false;return;}
                var tip=Studio.Group(transform,"Puro · brasa y volutas",(StartMM+Axis*114)*.001f);
                tip.localRotation=Quaternion.LookRotation(Axis,Vector3.up);
                tip.gameObject.layer=gameObject.layer;
                tip.gameObject.AddComponent<MeshFilter>().sharedMesh=ash=Geometry();
                heat=new Material(shader){name="Tabaco · ceniza"};
                draw=tip.gameObject.AddComponent<MeshRenderer>();
                draw.shadowCastingMode=ShadowCastingMode.Off;
                draw.receiveShadows=false;
                draw.lightProbeUsage=LightProbeUsage.Off;
                draw.reflectionProbeUsage=ReflectionProbeUsage.Off;
                draw.sharedMaterial=heat;
            }
            // Preview mode freezes the mission clock. Breathing and buoyancy
            // still use real time, just like the animation in the dressing room.
            float dt=Min(Time.unscaledDeltaTime,.067f);
            var delta=at-previous;
            if(!draw.enabled||age==0||delta.sqrMagnitude>.36f)drift=Vector3.zero;
            else{
                var pull=Vector3.ClampMagnitude(-delta*(.32f/Max(.001f,dt)),.152f);
                drift=Vector3.Lerp(drift,pull,1-Exp(-6*dt));
            }
            previous=at;age+=dt;
            draw.enabled=true;
            heat.SetVector(Current,new Vector4(drift.x,drift.z,age+1.9f,1-InverseLerp(30,196,distance2)));
        }
        static Mesh Geometry()
        {
            var pts=new List<Vector3>(227);
            var data=new List<Vector3>(227);
            var triangles=new List<int>(654);
            void Point(Vector3 p,float x,float y,float kind)
            {
                pts.Add(p);data.Add(new Vector3(x,y,kind));
            }
            void Quad(int i)
            {
                triangles.Add(i);triangles.Add(i+1);triangles.Add(i+2);
                triangles.Add(i+1);triangles.Add(i+3);triangles.Add(i+2);
            }
            // A rough coal seam behind the ash and a glowing recessed face.
            // Depth testing lets the solid pale flakes mask the coal beneath.
            const int count=32;
            for(int j=0;j<=count;j++){
                float a=j*(2*PI/count);
                Vector3 radial=new Vector3(Cos(a),Sin(a),0);
                float ripple=Sin(5*a)*.00068f+Sin(11*a)*.00044f;
                Point(radial*.01131f+Vector3.forward*(-.0143f+ripple),j/(float)count,0,0);
                Point(radial*.01139f+Vector3.forward*(-.0103f-ripple*.47f),j/(float)count,1,0);
                if(j>0)Quad(pts.Count-4);
            }
            int center=pts.Count;
            Point(Vector3.forward*.00051f,0,0,1);
            for(int j=0;j<=count;j++){
                float a=j*(2*PI/count);
                float x=Cos(a),y=Sin(a);
                Point(new Vector3(x*.0092f,y*.0092f,-.00059f),x,y,1);
                if(j>0){triangles.Add(center);triangles.Add(center+j);triangles.Add(center+j+1);}
            }
            for(int j=0;j<4;j++)Point(Vector3.zero,(j%2)*2-1,(j/2)*2-1,2);
            Quad(pts.Count-4);
            for(int strand=0;strand<2;strand++){
                for(int j=0;j<=30;j++){
                    Point(Vector3.zero,-1,j/30f,3+strand);
                    Point(Vector3.zero, 1,j/30f,3+strand);
                    if(j>0)Quad(pts.Count-4);
                }
            }
            var m=new Mesh{name="Puro · Eduardo"};
            m.SetVertices(pts);m.SetUVs(0,data);m.SetTriangles(triangles,0);
            m.bounds=new Bounds(Vector3.zero,Vector3.one*.91f);
            m.UploadMeshData(true);
            return m;
        }
    }
}
