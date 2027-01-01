using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // World-space momentum, independent of camera yaw. A reversal brakes
    // through zero. Air control leaves most of the take-off velocity intact.
    public struct Stride
    {
        public const float WalkSpeed=4.1f, RunSpeed=7.6f;
        Vector3 velocity;
        public Vector3 Step(Vector3 target,float dt,bool grounded,bool loaded)
        {
            target.y=0;
            dt=Clamp(dt,0,.1f);
            float square=target.sqrMagnitude;
            float dot=Vector3.Dot(target,velocity);
            float rate;
            if(!grounded)rate=square>.02f?5.8f:1.75f;
            else if(square<.02f)rate=36;
            else if(dot<0)rate=42;
            else if(square<velocity.sqrMagnitude)rate=26;
            else rate=loaded?19:square>19?26:29;
            velocity=Vector3.MoveTowards(velocity,target,rate*dt);
            return velocity;
        }
        public static float Length(float speed)
        {
            float walk=Lerp(1.13f,2.33f,InverseLerp(.6f,WalkSpeed,speed));
            return Lerp(walk,3.92f,InverseLerp(WalkSpeed,RunSpeed,speed));
        }
        public static float StepTime(float speed)=>Clamp(.5f*Figure.CycleLength(speed,out _,out _)/Max(.35f,speed),.23f,.67f);
    }
}
