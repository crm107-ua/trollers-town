Shader "Trollers/Ibi/Lluvia"
{
    Properties
    {
        _Shower ("Intensidad, oscuridad, tiempo y desplazamiento",Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Aguacero"
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            Cull Off ZWrite Off ZTest LEqual
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex RainVertex
            #pragma fragment RainFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Shower;
            CBUFFER_END
            float4 _IbiLamp[8];
            struct V {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 col:TEXCOORD1;};
            V RainVertex(float3 seed:POSITION,float2 uv:TEXCOORD0)
            {
                V o;
                float rain=_Shower.x, night=_Shower.y, t=_Shower.z;
                float weight=frac(seed.x*23.98+seed.z*13.462);
                float speed=lerp(7.7,13.3,weight);
                float gust=.69+.16*sin(.49*t)+.06*sin(1.47*t);
                float3 dir=float3(gust*(1.07+rain*2.7),-speed,.54+gust*(1.07+rain*2.7)*.18);
                float3 origin=_WorldSpaceCameraPos;
                #if defined(SHADER_API_GLES3) || defined(SHADER_API_WEBGPU)
                float3 box=float3(17,12,17);
                #else
                float3 box=float3(26,15,26);
                #endif
                float3 travel=float3(_Shower.w,-speed*t,.54*t+.18*_Shower.w);
                float3 rel=(frac(seed+(travel-origin)/box)-.5)*box;
                float d=length(rel);
                float3 ray=rel/max(.001,d);
                float3 side=normalize(cross(dir,ray)+float3(.0001,0,0));
                float glow=frac(seed.x*73.22+seed.y*14.77);
                float width=.0019+.00165*weight+d*.00094;
                float3 p=origin+rel+side*((uv.x*2-1)*width)+dir*(uv.y-.5)*(.012+.008*rain);
                o.pos=TransformWorldToHClip(p);
                float alpha=smoothstep(.57,2.4,d)*(1-smoothstep(.28*box.x,.49*box.x,d));
                float density=saturate(rain*1.24-.03);
                alpha*=smoothstep(glow-.079,glow+.079,density)*saturate(rain*6);
                float3 tone=lerp(float3(.71,.81,.89),float3(.22,.32,.50),night);
                if(night>.2){
                    [unroll] for(int j=0;j<3;j++){
                        float3 delta=origin+rel-_IbiLamp[j].xyz;
                        tone+=_IbiLamp[j].w*float3(.99,.52,.217)/(1+dot(delta,delta)*.17);
                    }
                }
                o.col=half4(tone,alpha*(.22+.29*weight));
                o.uv=uv;
                return o;
            }
            half4 RainFragment(V i):SV_Target
            {
                float2 q=i.uv*2-1;
                float falloff=saturate(1-dot(q,q));
                return half4(i.col.rgb*(.82+.24*i.uv.y),i.col.a*falloff);
            }
            ENDHLSL
        }
    }
}
