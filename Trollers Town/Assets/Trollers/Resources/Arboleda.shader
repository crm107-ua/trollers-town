Shader "Trollers/Ibi/Arboleda"
{
    Properties
    {
        [MainTexture] _BaseMap("Fronda", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1,1,1,1)
        [HideInInspector] _DetailNormalMapScale("Follaje",Float)=80
        [HideInInspector] _Cutoff("Recorte",Float)=.39
        [HideInInspector] _Cull("Caras",Float)=0
        [HideInInspector] _Surface("Superficie",Float)=0
    }
    SubShader
    {
        Tags {"RenderType"="TransparentCutout" "Queue"="AlphaTest" "RenderPipeline"="UniversalPipeline"}
        Cull Off
        Pass
        {
            Name "Arboleda"
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex FoliageVertex
            #pragma fragment FoliageFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            float4 _IbiWeather;
            float4 _IbiLamp[8];
            struct V
            {
                float4 positionCS:SV_POSITION;
                float2 uv:TEXCOORD0;
                float3 world:TEXCOORD1;
                half3 sky:TEXCOORD2;
                half3 transmitted:TEXCOORD3;
            };
            // Broad colour variation and local light falloff are interpolated
            // over the bent branch instead of evaluating a BRDF at every leaf.
            V FoliageVertex(float3 vertex:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0)
            {
                V o;
                float3 p=TransformObjectToWorld(vertex);
                float t=_Time.y*1.73+p.x*.72+p.z*.54;
                vertex.x+=uv.y*(1+_IbiWeather.x*.74)*(.054*sin(t)+.024*sin(t*2.7+1.4));
                vertex.z+=uv.y*.035*cos(t*.85);
                p=TransformObjectToWorld(vertex);
                o.world=p;o.positionCS=TransformWorldToHClip(p);o.uv=uv;
                float3 trunk=TransformObjectToWorld(float3(0,0,0));
                float3 radial=p-trunk;
                float total=distance(trunk.xz,float2(2.56,-27.91))<1.6?11.8:5.7;
                float high=saturate(radial.y/total);
                float exposed=saturate(length(radial.xz)*3/total);
                float mixHue=frac(dot(trunk.xz,float2(.17345,.52769)));
                float variety=.12*sin(dot(p,float3(1.39,1.71,2.52)))+.095*cos(dot(p,float3(3.84,.77,.71)));
                float hue=saturate(.17+.49*mixHue+variety+.15*high);
                float3 pigment=lerp(float3(.64,.859,1.21),float3(1.38,1.06,.699),hue);
                pigment*=(.73+.24*high+.13*exposed)*(.83+.25*uv.y)*(1-.18*_IbiWeather.y);
                half3 n=normalize(TransformObjectToWorldNormal(normal)+float3(radial.x*.2,.21,radial.z*.2));
                half3 sun=_MainLightPosition.xyz;
                half3 view=normalize(p-_WorldSpaceCameraPos);
                half wrap=saturate((dot(sun,n)+.28)*.78);
                half diffuse=.098+.29*wrap;
                half forward=pow(saturate(dot(view,sun)),4)*(.12+.37*exposed);
                float3 indirect=lerp(float3(.377,.456,.509),float3(.091,.142,.258),_IbiWeather.z);
                indirect*=.79+.15*saturate(n.y)+.08*uv.y;
                if(_IbiWeather.z>.18){
                    [unroll] for(int j=0;j<3;j++){
                        float3 l=_IbiLamp[j].xyz-p;
                        indirect+=_IbiLamp[j].w*float3(.675,.365,.162)/(1+.45*dot(l,l));
                    }
                }
                o.sky=pigment*indirect;
                o.transmitted=pigment*_MainLightColor.rgb*(diffuse+forward*float3(1.12,1,.59));
                return o;
            }
            half4 FoliageFragment(V i):SV_Target
            {
                half4 leaf=SampleBaseMap(i.uv);
                clip(leaf.a-_Cutoff);
                float4 shadowCoord=TransformWorldToShadowCoord(i.world,false);
                half shade=SampleMainLightRealtimeShadow(shadowCoord,false);
                shade=lerp(shade,1,GetMainLightShadowFade(i.world));
                half3 col=leaf.rgb*(i.sky+i.transmitted*shade);
                return half4(ClampExposed(GetPreExposureMultiplier()*BlendDistanceFog(col,i.positionCS)),1);
            }
            ENDHLSL
        }
        UsePass "Trollers/Ibi/Placa/SHADOWCASTER"
        UsePass "Trollers/Ibi/Placa/DEPTHONLY"
        UsePass "Trollers/Ibi/Placa/DEPTHNORMALS"
    }
}
