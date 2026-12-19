Shader "TT/Parajes"
{
    Properties
    {
        _BaseMap ("Ramas mediterráneas",2D)="white" {}
        _Range ("Alcance",Float)=200
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest+6" "RenderType"="TransparentCutout" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Bancales"
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareExposureTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Range;
            CBUFFER_END
            TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
            float4 _IbiWeather;
            float4 _IbiLamp[8];
            struct V
            {
                float4 p:SV_POSITION;
                float3 uv:TEXCOORD0;
                half3 tint:TEXCOORD1;
                half fade:TEXCOORD2;
            };
            V vert(float3 vertex:POSITION,float3 uv:TEXCOORD0,float4 tint:COLOR)
            {
                V o;
                float3 p=TransformObjectToWorld(vertex);
                float t=p.x*.49+p.z*.29+_Time.y*1.93;
                float phase=sin(t)+.24*sin(t*3.47);
                float distanceToEye=distance(p,GetCameraPositionWS());
                float flutter=(1-uv.z)*uv.y*(.058+_IbiWeather.x*.034);
                p.x+=phase*flutter;p.z+=sin(t*.72)*flutter*.58;
                float day=1-_IbiWeather.z;
                float3 sky=lerp(float3(.083,.138,.202),float3(.373,.432,.489),day);
                float sun=saturate(_MainLightPosition.y);
                float diffuse=(.21+.23*sun)*(.67+.33*uv.y);
                if(_IbiWeather.z>.18){
                    [unroll] for(int j=0;j<2;j++){
                        float3 rel=_IbiLamp[j].xyz-p;
                        sky+=_IbiLamp[j].w*float3(.68,.35,.15)/(1+.42*dot(rel,rel));
                    }
                }
                float brightness=(.74+.38*uv.y+.076*sin(p.x*3.84+p.y*1.78))*(1-.18*_IbiWeather.y);
                float3 pigment=uv.z>.5?tint.rgb*tint.rgb*.81:tint.rgb*1.27;
                o.tint=brightness*pigment*(sky+diffuse*_MainLightColor.rgb);
                o.p=TransformWorldToHClip(p);o.uv=uv;
                o.fade=smoothstep(_Range*.69,_Range-.9,distanceToEye);
                return o;
            }
            half4 frag(V i):SV_Target
            {
                half4 leaf=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv.xy);
                half foliage=1-i.uv.z;
                half a=lerp(1,leaf.a,foliage);
                clip(a-.327-.68*i.fade);
                half3 c=i.tint*lerp(half3(1,1,1),leaf.rgb,foliage);
                return half4(ClampExposed(GetPreExposureMultiplier()*BlendDistanceFog(c,i.p)),1);
            }
            ENDHLSL
        }
    }
}
