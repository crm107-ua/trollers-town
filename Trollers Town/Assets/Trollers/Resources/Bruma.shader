Shader "TT/Aire de la Foia"
{
    Properties { _Source("Sol", Vector)=(0,0,0,1) _Twilight("Noche", Float)=0
        _HordeFog("Bruma baja",Vector)=(0,0,0,0)
        _Ash("Niebla",2D)="gray" {} }
    SubShader
    {
        Tags {"Queue"="Transparent+250" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
        Pass
        {
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            Cull Off ZWrite Off ZTest Always
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Source, _HordeFog;
            float _Twilight;
            CBUFFER_END
            TEXTURE2D(_Ash); SAMPLER(sampler_Ash);
            float4 _IbiLamp[8];
            struct V {float4 p:SV_POSITION;};
            V vert(float4 p:POSITION){V o;o.p=float4(p.xy*2,0,1);return o;}
            float depthAt(float2 uv){return LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);}
            half4 frag(V i):SV_Target
            {
                float2 uv=GetNormalizedScreenSpaceUV(i.p);
                float raw=SampleSceneDepth(uv);
                float z=LinearEyeDepth(raw,_ZBufferParams);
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
                // Single-scattering approximation in the existing depth pass.
                // Keep the gun and nearby faces clear. Sample in world space
                // so the wisps stay on the street when the viewer turns.
                float fog=0;
                if(_HordeFog.x>.001){
                    #if !UNITY_REVERSED_Z
                    raw=lerp(UNITY_NEAR_CLIP_VALUE,1,raw);
                    #endif
                    float3 origin=GetCameraPositionWS();
                    float3 delta=ComputeWorldSpacePosition(uv,raw,UNITY_MATRIX_I_VP)-origin;
                    float dist=max(.001,length(delta));
                    float3 ray=delta/dist;
                    float t=min(23,dist);
                    float3 pt=origin+ray*t*.82;
                    float2 shift=_HordeFog.z*float2(.21,-.087);
                    float2 fogUV=(pt.xz-shift)*.204;
                    float drift=SAMPLE_TEXTURE2D_LOD(_Ash,sampler_Ash,fogUV/256,0).g;
                    float wisps=SAMPLE_TEXTURE2D_LOD(_Ash,sampler_Ash,(fogUV*3.1-shift*.17)/256,0).r;
                    float layer=1-smoothstep(.15,2.4,pt.y-_HordeFog.y+.44*(wisps-.5));
                    fog=smoothstep(1.7,14,t)*layer*(.048+.205*drift+.063*wisps)*_HordeFog.x;
                    color+=float3(.084,.137,.157)*fog;
                    // Scattered fixture light: reject lamps obscured by walls.
                    float glow=0;
                    [unroll] for(int j=0;j<3;j++){
                        float3 rel=_IbiLamp[j].xyz-origin;
                        float along=dot(rel,ray);
                        float3 toLamp=rel-ray*along;
                        float reach=saturate(along*.71)*saturate((dist-along+.28)*1.8);
                        float pool=exp2(-dot(toLamp,toLamp)*.47);
                        glow+=_IbiLamp[j].w*reach*(.041*pool+.115*pow(pool,8));
                    }
                    color+=float3(1,.486,.177)*glow*_HordeFog.x;
                }
                return half4(color,fog);
            }
            ENDHLSL
        }
    }
}
