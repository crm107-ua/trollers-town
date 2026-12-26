Shader "TT/Malestar"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            float4 _Symptoms;
            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv=input.texcoord;
                half4 col=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv);
                if(_Symptoms.y>0)
                    col.rgb=lerp(col.rgb,SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,uv+float2(_Symptoms.y,0)).rgb,.29h);
                half light=dot(col.rgb,half3(.2126h,.7152h,.0722h));
                col.rgb=lerp(light.xxx,col.rgb,_Symptoms.x);
                col.rgb*=1+_Symptoms.z*saturate(light)-_Symptoms.w;
                return col;
            }
            ENDHLSL
        }
    }
}
