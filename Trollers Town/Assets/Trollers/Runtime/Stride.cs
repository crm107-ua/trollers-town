using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // World-space momentum, independent of camera yaw. A reversal brakes
    // through zero. Air control leaves most of the take-off velocity intact.
    public struct Stride
    {
        Vector3 velocity;
        public Vector3 Step(Vector3 target,float dt,bool grounded,bool loaded)
        {
            target.y=0;
            dt=Clamp(dt,0,.1f);
            float square=target.sqrMagnitude;
            float dot=Vector3.Dot(target,velocity);
            float rate;
            if(!grounded)rate=square>.02f?5.8f:1.75f;
            else if(square<.02f)rate=29;
            else if(dot<0)rate=32;
            else if(square<velocity.sqrMagnitude)rate=26;
            else rate=loaded?14:square>16?18.5f:21;
            velocity=Vector3.MoveTowards(velocity,target,rate*dt);
            return velocity;
        }
        public static float Length(float speed)
        {
            float walk=Lerp(1.13f,2.035f,InverseLerp(.6f,3.34f,speed));
            return Lerp(walk,3.33f,InverseLerp(3.34f,6,speed));
        }
        public static float StepTime(float speed)=>Clamp(.5f*Length(speed)/Max(.35f,speed),.23f,.67f);
    }
}
