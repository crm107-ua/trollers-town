Shader "TT/Aire de la Foia"
{
    Properties { _Source("Sol", Vector)=(0,0,0,1) _Twilight("Noche", Float)=0 }
    SubShader
    {
        Tags {"Queue"="Transparent+250" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
        Pass
        {
            Blend One One
            ColorMask RGB
            Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Source;
            float _Twilight;
            CBUFFER_END
            struct V {float4 p:SV_POSITION;};
            V vert(float4 p:POSITION){V o;o.p=float4(p.xy*2,0,1);return o;}
            float depthAt(float2 uv){return LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);}
            half4 frag(V i):SV_Target
            {
                float2 uv=GetNormalizedScreenSpaceUV(i.p);
                float z=depthAt(uv);
                float2 lightUV=_Source.xy;
                #if UNITY_UV_STARTS_AT_TOP
                lightUV.y=1-lightUV.y;
                #endif
                float2 dir=lightUV-uv;
                float2 d=dir*float2(_Source.w,1);
                float r=length(d);
                float depth=saturate(1-exp(-max(0,z-2)*.036));
                float3 color=lerp(float3(.029,.032,.037),float3(.009,.013,.024),_Twilight)*depth;
                if(_Source.z>.01 && r<1.6){
                    float j=frac(52.982*frac(dot(i.p.xy,float2(.06711,.005837))));
                    float shaft=0;
                    // Sample the visibility of the sky on the line to the solar disc.
                    #if defined(SHADER_API_GLES3) || defined(SHADER_API_WEBGPU)
                    const int taps=5;
                    #else
                    const int taps=10;
                    #endif
                    [unroll] for(int k=0;k<taps;k++){
                        float s=(k+j)*(.66/taps);
                        float2 p=uv+dir*s;
                        float visible=step(0,min(min(p.x,p.y),min(1-p.x,1-p.y)));
                        shaft+=visible*(1-s)*smoothstep(68,310,depthAt(saturate(p)));
                    }
                    float sun=step(0,min(min(lightUV.x,lightUV.y),min(1-lightUV.x,1-lightUV.y)))*smoothstep(400,1100,depthAt(saturate(lightUV)));
                    float rays=abs(cos(atan2(d.y,d.x+.00001)*5+.4));
                    float flare=(.047/(.12+r*6)+pow(rays,47)*.76*exp(-r*15))*sun;
                    color+=float3(1,.762,.416)*_Source.z*(1-smoothstep(.25,1.6,r))*((.259/taps)*shaft*depth+.79*flare);
                }
                return half4(color,0);
            }
            ENDHLSL
        }
    }
}
