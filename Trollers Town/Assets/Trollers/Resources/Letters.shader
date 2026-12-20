Shader "Trollers/Letters" {
 Properties { _MainTex ("Glyphs", 2D) = "white" {}
 [HideInInspector] _Sentido ("Sentido",Float) = 1
 [HideInInspector] _Cull ("Caras",Float) = 2
 }
 SubShader {
 Tags { "DisableBatching"="True" "Queue"="Transparent" "RenderType"="Transparent" }
 Lighting Off Cull [_Cull] ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 tint:COLOR;float d:TEXCOORD1;};
 TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
 float _Sentido;
 v2f vert(float4 vertex:POSITION,float2 uv:TEXCOORD0,half4 color:COLOR){
 v2f o; vertex.x*=_Sentido; o.pos=TransformObjectToHClip(vertex.xyz);o.tint=color;o.uv=uv;o.d=o.pos.w;return o;}
 half4 frag(v2f input):SV_Target{half4 c=input.tint;
 c.a*=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,input.uv).a*saturate((80-input.d)/30);return c;}
 ENDHLSL
 }
 }
}
