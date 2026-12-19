Shader "TT/Puro"
{
    Properties { [HideInInspector] _Current ("Deriva y tiempo",Vector)=(0,0,0,0) }
    SubShader
    {
        Tags { "Queue"="Transparent+38" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off ZTest LEqual
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Current;
            CBUFFER_END
            struct V {float4 p:SV_POSITION;float3 uv:TEXCOORD0; half2 intensity:TEXCOORD1;};
            V vert(float3 p:POSITION,float3 uv:TEXCOORD0)
            {
                V o;
                float t=_Current.z;
                float draw=saturate(.49+.51*sin(t*1.14+.52*sin(.65*t)));
                float heat=.61+.69*draw*draw*draw+.047*sin(12.1*t)+.028*cos(t*17);
                float3 ws=TransformObjectToWorld(p);
                float3 right=UNITY_MATRIX_V[0].xyz;
                float alpha=_Current.w;
                if(uv.z==2){
                    ws+=(right*uv.x+UNITY_MATRIX_V[1].xyz*uv.y)*.031;
                }
                if(uv.z>=3){
                    // Two plumes leave a single point. As the smoke rises
                    // each curl advects upwards instead of rotating with the head.
                    float strand=uv.z-3;
                    float h=uv.y;
                    float delay=t-h*1.61;
                    float wave=sin(5.43*delay+strand*1.92);
                    float roll=sin(9.64*delay+.63*wave+strand*1.78);
                    float width=(.0048+.024*h+.026*h*h)*(.87+.22*roll)*(1-.28*strand);
                    float2 eddy=float2(wave+.39*roll,cos(4.6*delay)+.43*sin(8.7*delay+strand));
                    float2 wind=float2(.032+.028*sin(1.43*t),.021*cos(.91*t));
                    ws.xz+=h*(wind+_Current.xy*(1.55-.55*h)+eddy*(.008+.015*h));
                    ws.y+=.004+h*(.337-.072*strand);
                    ws+=right*(width*uv.x);
                    alpha*=smoothstep(0,.026,h)*(1-smoothstep(.22,1,h));
                    alpha*=(.19-.097*strand)*(.89+.16*wave+.15*roll)*(.78+.26*heat);
                    alpha*=1-smoothstep(.041,.15,length(_Current.xy))*.65;
                }
                o.intensity=half2(alpha,heat);o.uv=uv;o.p=TransformWorldToHClip(ws);return o;
            }
            float coalHash(float2 p)
            {
                float3 n=frac(p.xyx*float3(.1031,.1030,.0973));
                n+=dot(n,n.yzx+33.33);
                return frac((n.x+n.y)*n.z);
            }
            half4 frag(V i):SV_Target
            {
                float2 uv=i.uv.xy;
                float k=i.uv.z,a=i.intensity.x,heat=i.intensity.y;
                if(k>2.5){
                    float shift=uv.y*1.61-_Current.z;
                    float x=uv.x+.108*sin(shift*16+i.uv.z);
                    float body=exp2(-5.4*x*x);
                    float core=exp2(-36*(x+.27)*(x+.27));
                    float opacity=a*(body*.74+core*.23)*saturate((1-abs(uv.x))*4);
                    float3 smoke=lerp(float3(.71,.55,.44),float3(.474,.521,.575),smoothstep(.0,.13,uv.y));
                    return half4(smoke*opacity,opacity);
                }
                if(k>1.5){
                    float halo=exp2(-6.9*dot(uv,uv));
                    return half4(float3(.38,.059,.006)*halo*heat*a,0);
                }
                float2 cell=uv*(k<.5?float2(51,4):float2(8,8));
                float amount=coalHash(floor(cell));
                float charred=smoothstep(.19,.81,amount);
                float gleam=smoothstep(.73,.97,amount);
                float rim=k<.5?smoothstep(0,.29,uv.y)*(1-smoothstep(.66,1,uv.y)):
                    1-smoothstep(.61,1,length(uv));
                float3 coal=lerp(float3(.24,.014,.002),float3(2.51,.294,.014),charred);
                coal+=float3(1.17,.77,.13)*gleam;
                float coverage=a*rim*(.52+.48*charred);
                return half4(coal*heat*coverage,coverage*.81);
            }
            ENDHLSL
        }
    }
}
