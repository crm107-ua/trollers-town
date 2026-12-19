Shader "TT/Infectado"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base", 2D) = "white" {}
        [MainColor] _BaseColor ("Base", Color) = (1,1,1,1)
        _Sores ("Manchas, venas, tejido, relieve", 2D) = "gray" {}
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
            Name "Infectado"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex BodyVertex
            #pragma fragment BodyFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            TEXTURE2D(_Sores); SAMPLER(sampler_Sores);
            float4 _IbiWeather;
            Varyings BodyVertex(Attributes v, float4 tint:COLOR0, out float4 pigment:TEXCOORD8)
            {
                pigment=tint;
                return LitPassVertex(v);
            }
            half4 BodyFragment(Varyings i,float4 pigment:TEXCOORD8):SV_Target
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
                float4 detail=SAMPLE_TEXTURE2D(_Sores,sampler_Sores,i.uv);
                float4 stain=SAMPLE_TEXTURE2D(_Sores,sampler_Sores,i.uv*.394+float2(.26,.64));
                float thread=sin(i.uv.y*63+sin(i.uv.x*9.5+stain.a*3)*2.1+stain.r*12);
                float crease=pow(saturate(.49+.51*thread),5)*smoothstep(.21,.76,stain.r);
                float3 n=normalize(input.normalWS);
                float3 v=normalize(input.viewDirectionWS);
                float rim=1-saturate(dot(n,v));
                float gloss=.21, height=.000054*detail.b;
                float3 extra=0;
                if(kind==1)
                {
                    // Pooling around lesions, translucent wax at grazing angles.
                    float bruises=smoothstep(.57,.74,detail.r+.146*detail.g);
                    c*=lerp(float3(.67,.75,.66),float3(1.33,1.22,1.09),detail.a);
                    c=lerp(c,c*float3(.51,.21,.33),bruises);
                    c=lerp(c,float3(.123,.018,.024),saturate(detail.g*.7));
                    c=lerp(c,float3(.044,.018,.016),smoothstep(.555,.74,stain.a+.09*detail.g)*.79);
                    c*=.81+detail.r*.44;
                    height=.00020*detail.a+.00044*detail.g;
                    gloss=.35+.26*detail.g;
                    extra=(float3(.046,.018,.013)+c*.11)*rim*rim;
                }
                else if(kind==2)
                {
                    c*=.47+.75*detail.r+.29*detail.b;
                    c=lerp(c,c*float3(.49,.13,.087),smoothstep(.55,.73,detail.r+detail.g*.19));
                    float damp=smoothstep(.49,.74,stain.r+.17*detail.g);
                    c=lerp(c,c*float3(.43,.14,.12),damp);
                    c*=float3(.92,.98,1.06)*(.87+.25*stain.a-.34*crease);
                    c+=float3(.043,.031,.023)*smoothstep(.65,.86,stain.b+.28*detail.r);
                    height=.00033*detail.b+.00057*detail.r-.0026*crease;
                    gloss=.15+.16*damp;
                    extra=c*.08*rim;
                }
                else if(kind==3)
                {
                    c*=.46+.76*detail.a+.29*detail.b;
                    gloss=.45+.3*detail.a;
                    height=.00036*detail.a;
                }
                else if(kind==4)
                {
                    extra=c*.95;
                    gloss=.81;
                }
                else c*=.75+.48*detail.b;
                float3 dp=ddx(input.positionWS),dq=ddy(input.positionWS);
                float3 u=cross(dq,n),w=cross(n,dp);
                float det=dot(dp,u);
                float3 slope=(u*ddx(height)+w*ddy(height))*sign(det)/max(abs(det),.00000001);
                input.normalWS=normalize(n-clamp(slope,-.145,.145));
                InitializeBakedGIData(i,input);
                SurfaceData surface=(SurfaceData)0;
                float rain=saturate(_IbiWeather.y*.54+_IbiWeather.x*.21)*saturate(.55+.55*n.y);
                surface.albedo=c*(1-.12*rain);
                surface.occlusion=1;
                surface.smoothness=saturate(gloss+(.87-gloss)*rain);
                surface.metallic=0;
                surface.emission=extra+c*(kind==1?.115:.076);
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
