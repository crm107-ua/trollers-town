Shader "TT/Polen"
{
    SubShader
    {
        Tags { "Queue"="Transparent+50" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend One One ColorMask RGB
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float4 p:SV_POSITION; float2 uv:TEXCOORD0; half alpha:TEXCOORD1;};
            V vert(float4 p:POSITION,float2 uv:TEXCOORD0,half4 c:COLOR)
            {
                V o;o.p=TransformObjectToHClip(p.xyz);o.alpha=c.a*smoothstep(.72,1.85,o.p.w);o.uv=uv*2-1;return o;
            }
            half4 frag(V i):SV_Target
            {
                float a=saturate(1-dot(i.uv,i.uv));
                return half4(half3(2.91,2.14,1.17)*a*a*i.alpha,0);
            }
            ENDHLSL
        }
    }
}
