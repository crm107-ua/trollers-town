Shader "TT/Arsenal"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base", 2D) = "white" {}
        [MainColor] _BaseColor ("Base", Color) = (1,1,1,1)
        _Arsenal ("Grano, veta, tejido, pátina", 2D) = "gray" {}
        [HideInInspector] _Cutoff ("Recorte",Float) = 0
        [HideInInspector] _Cull ("Caras",Float) = 2
        [HideInInspector] _Surface ("Superficie",Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Back
        Pass
        {
            Name "Arsenal"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ArmVertex
            #pragma fragment ArmFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            TEXTURE2D(_Arsenal); SAMPLER(sampler_Arsenal);
            float4 _IbiWeather;
            Varyings ArmVertex(Attributes v, float4 tint:COLOR0, out float4 pigment:TEXCOORD8)
            {
                pigment=tint;
                return LitPassVertex(v);
            }
            half4 ArmFragment(Varyings i,float4 pigment:TEXCOORD8):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                InputData input;
                InitializeInputData(i,half3(0,0,1),input);
                float kind=round(pigment.a*255);
                float3 c=pigment.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    c=c*(c*(c*.305306011+.682171111)+.012522878);
                #endif
                float4 detail=SAMPLE_TEXTURE2D(_Arsenal,sampler_Arsenal,i.uv);
                float3 n=normalize(input.normalWS);
                float3 v=normalize(input.viewDirectionWS);
                float rim=1-saturate(dot(n,v));
                float glow=0,gloss=.285,metal=.055,relief=0;
                float3 extra=0;
                // Narrow bevels catch a glancing highlight even when the
                // camera is close enough to resolve the brushed grain.
                if(kind==1||kind==2||kind==3)
                {
                    metal=kind==1?.69:kind==2?.90:.81;
                    gloss=kind==1?.56:kind==2?.73:.51;
                    gloss+=.13*(detail.r-.5)-.24*detail.a;
                    c*=.81+.38*detail.r;
                    c=lerp(c,float3(.41,.44,.49),detail.a*(kind==2?.19:.39));
                    relief=.000028*(detail.r-.62*detail.a);
                    extra=c*(.05+.096*rim)+float3(.032,.039,.043)*rim*rim;
                }
                else if(kind==4)
                {
                    c*=.55+.93*detail.g;
                    c+=float3(.18,.12,.064)*detail.a;
                    gloss=.28+.23*detail.g;
                    relief=.000068*detail.g;
                }
                else if(kind==5)
                {
                    // A coated lens with an off-axis reflection and a vignette.
                    float lens=saturate(length(i.uv-.5)*1.98);
                    float band=1-smoothstep(.014,.25,abs(i.uv.y+.18*i.uv.x-.78+.24*v.y));
                    float3 sky=lerp(float3(.03,.07,.092),float3(.21,.49,.59),band);
                    extra=sky*(.16+.31*rim+.25*band)*(1-.81*lens)+.13*c;
                    c=c*(.95-.68*lens);
                    metal=.34;gloss=.93;
                }
                else if(kind==6||kind==10)
                {
                    glow=kind==6?2.36:7.8;
                    gloss=.64;
                }
                else if(kind==7||kind==8)
                {
                    c*=kind==7?.72+.54*detail.b:.92+.16*detail.r;
                    relief=(kind==7?.000084*detail.b:.000053*detail.r);
                    gloss=kind==7?.171:.248;
                }
                else
                {
                    c*=.85+.28*detail.b;
                    c+=detail.a*.038;
                    relief=.000034*detail.b;
                }
                float3 dp=ddx(input.positionWS),dq=ddy(input.positionWS);
                float3 u=cross(dq,n),w=cross(n,dp);
                float det=dot(dp,u);
                float3 slope=(u*ddx(relief)+w*ddy(relief))*sign(det)/max(abs(det),.00000001);
                input.normalWS=normalize(n-clamp(slope,-.145,.145));
                InitializeBakedGIData(i,input);
                SurfaceData surface=(SurfaceData)0;
                float rain=saturate(_IbiWeather.y*.54+_IbiWeather.x*.21)*saturate(.55+.55*n.y);
                surface.albedo=c*(1-.12*rain);
                surface.occlusion=1;
                surface.smoothness=saturate(gloss+(.87-gloss)*rain);
                surface.metallic=metal;
                surface.emission=extra+c*glow;
                surface.alpha=1;
                surface.normalTS=half3(0,0,1);
                half4 color=UniversalFragmentPBR(input,surface,false,true,false,false,true,false,true);
                return half4(ClampExposed(input.preExposureMultiplier*BlendDistanceFog(color.rgb,i.positionCS)),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
    Fallback "Universal Render Pipeline/Lit"
}
