using UnityEngine;
namespace TT
{
    // Convex outline of playable districts in metres from La Palla, +Z south.
    // Keep in sync with server/termino.go. The outer terrain is scenery.
    static class Termino
    {
        internal static readonly Vector2[] Ring = {
            new Vector2(-2520,100),
            new Vector2(-830,-980),
            new Vector2(840,-980),
            new Vector2(1540,-300),
            new Vector2(1540,1170),
            new Vector2(770,1970),
            new Vector2(-1830,2330),
            new Vector2(-2620,1550)
        };
        static readonly Vector2[] normal = Normals();
        static Vector2[] Normals()
        {
            var n = new Vector2[Ring.Length];
            for(int i=0;i<n.Length;i++){
                var d=Ring[(i+1)%n.Length]-Ring[i];
                n[i]=new Vector2(-d.y,d.x).normalized;
            }
            return n;
        }
        internal static float Margin(Vector3 p)
        {
            var v=new Vector2(p.x,p.z);
            float best=float.MaxValue;
            for(int i=0;i<Ring.Length;i++)
                best=Mathf.Min(best,Vector2.Dot(v-Ring[i],normal[i]));
            return best;
        }
        // Keep tangential motion. Fade the outward component over the last
        // four metres. A second projection handles adjacent corner planes.
        internal static Vector3 Slide(Vector3 p, Vector3 velocity, float dt)
        {
            if(dt<=0 || Margin(p)>8)return velocity;
            Vector2 start=new Vector2(p.x,p.z), step=new Vector2(velocity.x,velocity.z)*dt;
            for(int pass=0;pass<2;pass++)
                for(int i=0;i<Ring.Length;i++){
                    var n=normal[i];
                    float room=Vector2.Dot(start-Ring[i],n)-.5f;
                    float outwards=-Vector2.Dot(step,n);
                    if(outwards<=0)continue;
                    float allowed=Mathf.Max(0,room);
                    if(pass==0)allowed=Mathf.Min(allowed,outwards*Mathf.Lerp(.30f,1,room*.25f));
                    if(outwards>allowed)step+=n*(outwards-allowed);
                }
            return new Vector3(step.x/dt,velocity.y,step.y/dt);
        }
    }
}
