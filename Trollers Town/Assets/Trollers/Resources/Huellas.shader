Shader "TT/Huellas"
{
    Properties { [MainTexture] _BaseMap ("Fragmentos", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent-40" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite Off ZTest LEqual Offset -1,-1
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex StampVertex
            #pragma fragment StampFragment
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Fragment
            {
                float4 position:SV_POSITION;
                float2 uv:TEXCOORD0;
                half4 color:COLOR0;
            };
            Fragment StampVertex(float4 p:POSITION,float2 uv:TEXCOORD0,float3 facade:TEXCOORD1,half4 color:COLOR0)
            {
                Fragment f;
                f.position=TransformObjectToHClip(p.xyz);
                // Only stamped walls have a nonzero shell depth. Change the
                // depth comparison without moving the projected centre. Never
                // bypass ZTest or write into depth for other transparent props.
                float relief=length(facade);
                if(relief>.0001)
                {
                    float3 world=TransformObjectToWorld(p.xyz);
                    float3 sight=GetWorldSpaceNormalizeViewDir(world);
                    float facing=dot(sight,facade)/relief;
                    color.a*=smoothstep(.035,.22,facing);
                    float pull=min(.222,relief/max(.24,facing));
                    pull=min(pull,max(0,f.position.w-_ProjectionParams.y-.021));
                    float4 nearPoint=TransformWorldToHClip(world+sight*pull);
                    f.position.z=nearPoint.z*f.position.w/max(.0001,nearPoint.w);
                }
                f.uv=uv;
                float tile=floor(uv.x*4)+4*floor(uv.y*4);
                half3 daylight=GetMainLight().color;
                half level=tile==9||tile==10||tile==13||tile==14?3.15:
                    clamp(.235+.42*max(daylight.r,max(daylight.g,daylight.b)),.24,1.08);
                f.color=half4(color.rgb*level,color.a);
                return f;
            }
            half4 StampFragment(Fragment i):SV_Target
            {
                half4 value=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv)*i.color;
                return value;
            }
            ENDHLSL
        }
    }
}
