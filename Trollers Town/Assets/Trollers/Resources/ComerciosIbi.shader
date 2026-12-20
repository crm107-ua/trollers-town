Shader "TT/ComerciosIbi"
{
    Properties { _MainTex ("Rótulos de Ibi", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float4 _IbiWeather;
            struct V { float4 clip:SV_POSITION; float3 uv:TEXCOORD0; float3 normal:TEXCOORD1; float3 eye:TEXCOORD2; };
            V vert(float4 p:POSITION,float3 uv:TEXCOORD0,float3 n:NORMAL)
            {
                V v;
                v.clip=TransformObjectToHClip(p.xyz);
                v.uv=uv;
                v.normal=TransformObjectToWorldNormal(n);
                v.eye=GetWorldSpaceViewDir(TransformObjectToWorld(p.xyz));
                return v;
            }
            half4 frag(V i):SV_Target
            {
                half night=saturate(_IbiWeather.z);
                float3 d=normalize(i.eye);
                float fade=saturate((98-length(i.eye))*.039);
                if(i.uv.z<-.5){
                    float3 refl=reflect(-d,i.normal);
                    half edge=1-abs(dot(d,i.normal));
                    half sky=smoothstep(.15,.43,refl.y);
                    half glint=smoothstep(.96,.995,sin(dot(refl,float3(6,4,9))));
                    half3 hue=lerp(half3(.09,.16,.17),half3(.61,.71,.83),sky);
                    return half4((hue+.14*glint)*(1-.8*night),fade*(.135+.47*edge*edge+.09*glint));
                }
                half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv.xy);
                if(i.uv.z>1.5)return half4(c.rgb*.94,c.a*fade*night);
                half gain=lerp(.87,.094,night)+i.uv.z*(.33+.94*night);
                if(i.uv.z>.9)gain*=1.24+.12*sin(2.6*_Time.y);
                return half4(c.rgb*gain,c.a*fade);
            }
            ENDHLSL
        }
    }
}
