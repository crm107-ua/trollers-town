Shader "TT/Pátina"
{
    Properties
    {
        [MainTexture] _BaseMap("Atlas",2D)="white"{}
        _Grain("Piedra",2D)="white"{}
        [MainColor] _BaseColor("Color", Color)=(1,1,1,1)
        _Smoothness("Pulido",Range(0,1))=.2
        _Surface("Superficie",Float)=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
        TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
        int chip(float2 uv){int2 c=(int2)floor(uv*float2(8,16));return c.x+8*c.y;}
        // The large mesh also carries the park hedges. Keep them when switching the crowns to leaf clusters.
        void canopy(float3 p,float2 uv)
        {
            int k=chip(uv);
            if(k==39&&distance(p.xz,float2(2.56,-27.91))<5.8&&distance(p,_WorldSpaceCameraPos)<54)discard;
            if(k==32||k==33||k==34||k==37||k==38){
                float2 park=p.xz-float2(-846,548);
                if(p.y< -38.9 && dot(park,park)<1024)return;
                float r=distance(p,_WorldSpaceCameraPos);
                float speck=frac(52.982*frac(dot(floor(p.xz*32)+floor(p.y*27),float2(.06711,.005837))));
                clip(r-52-speck*9);
            }
        }
        struct AuxIn {float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0;};
        struct AuxOut {float4 p:SV_POSITION; float3 w:TEXCOORD0; float2 uv:TEXCOORD1; half3 n:TEXCOORD2;};
        AuxOut projectAux(AuxIn v){
            AuxOut o;
            o.w=TransformObjectToWorld(v.p.xyz);o.n=TransformObjectToWorldNormal(v.n);
            o.uv=v.uv;o.p=TransformWorldToHClip(o.w);return o;
        }
        half4 depthAux(AuxOut i):SV_Target {canopy(i.w,i.uv);return i.p.z;}
        half4 normalAux(AuxOut i):SV_Target {canopy(i.w,i.uv);return half4(normalize(i.n),0);}
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex LitPassVertex
            #pragma fragment lit
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            half4 lit(Varyings i):SV_Target
            {
                float3 w=i.positionWS;
                canopy(w,i.uv);
                InputData input;
                InitializeInputData(i,half3(0,0,1),input);
                float3 n=input.normalWS;
                float3 c=SampleBaseMap(i.uv).rgb;
                int k=chip(i.uv);
                float2 plane=abs(n.y)>.65?w.xz:float2(abs(n.z)>abs(n.x)?w.x:w.z,w.y);
                bool metal=k>=24&&k<=31;
                bool wood=k==39||k==9||k==10||k==56||k==57;
                float2 p=plane*(wood?float2(4,.25):float2(.33,.33));
                float a=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p).r;
                float b=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,plane*.062).g;
                float g=saturate(.6*a+.4*b);
                float micro=sin(plane.x*253+31*a+16*b);
                float grain=wood?(.92+.15*micro+.25*(g-.35)):(.77+.63*g);
                c*=grain;
                if(metal)c=lerp(c,float3(.196,.095,.047),.43*smoothstep(.33,.52,a-b));
                SurfaceData s=(SurfaceData)0;
                s.albedo=max(c,0);
                s.alpha=1;s.occlusion=1;s.normalTS=half3(0,0,1);
                s.metallic=metal?.52:.02;
                s.smoothness=saturate((metal?.43:wood?.27:.16)+.14*g);
                InitializeBakedGIData(i,input);
                half3 col=UniversalFragmentPBR(input,s,false,true,false,false,true,false,true).rgb;
                return half4(ClampExposed(input.preExposureMultiplier*BlendDistanceFog(col,i.positionCS)),1);
            }
            ENDHLSL
        }
        Pass {
            Tags {"LightMode"="DepthOnly"}
            ColorMask R
            HLSLPROGRAM
            #pragma vertex projectAux
            #pragma fragment depthAux
            ENDHLSL
        }
        Pass {
            Tags {"LightMode"="DepthNormalsOnly"}
            HLSLPROGRAM
            #pragma vertex projectAux
            #pragma fragment normalAux
            ENDHLSL
        }
        Pass {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            Offset 1,1
            HLSLPROGRAM
            #pragma vertex projectAux
            #pragma fragment depthAux
            ENDHLSL
        }
    }
}
