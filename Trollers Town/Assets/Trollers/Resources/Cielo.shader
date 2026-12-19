Shader "Trollers/Cielo"
{
 Properties { _Night ("Noche", Range(0,1))=0 _Dawn("Alba",Range(0,1))=0 }
 SubShader {
 Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Cull Off ZWrite Off
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct v2f { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
 float _Night, _Dawn;
 v2f vert(float4 vertex:POSITION) { v2f o; o.pos=TransformObjectToHClip(vertex.xyz); o.ray=vertex.xyz; return o; }
 float rnd(float2 p){float3 p3=frac(p.xyx*float3(.1031,.1030,.0973));p3+=dot(p3,p3.yzx+33.33);return frac((p3.x+p3.y)*p3.z);}
 float clouds(float2 p) {float2 i=floor(p), f=frac(p); f=f*f*(3-2*f); return lerp(lerp(rnd(i),rnd(i+float2(1,0)),f.x),lerp(rnd(i+float2(0,1)),rnd(i+1),f.x),f.y);}
 half4 frag(v2f input) : SV_Target {
 float3 d=normalize(input.ray); float h=saturate(d.y);
 float3 sky=lerp(lerp(float3(1,.39,.19),float3(1,.66,.42),_Dawn),float3(.051,.080,.15),_Night);
 float3 top=lerp(float3(.063,.165,.357),float3(.004,.006,.034),_Night);
 float3 col=lerp(sky,top,saturate(pow(h,.65)*1.48));
 float2 p=d.xz/(h+.04)*float2(1,2.4)+float2(_Time.y*.007,5.1);
 float c=clouds(p)*.65+clouds(p*2)*.24+clouds(p*5)*.11;
 col=lerp(col,lerp(float3(.99,.52,.32),float3(.046,.054,.107),_Night),smoothstep(.59,.82,c)*.45*smoothstep(.03,.25,h));
 float r=distance(d,normalize(float3(-.72,.29-.37*_Night,1)));
 col+=float3(1,.52,.17)*(.32/(1+20*r*r)+1-smoothstep(.051,.054,r))*(1-_Night);
 float m=distance(d,normalize(float3(.45,.49,1)));
 col+=float3(.72,.86,1)*(.13/(1+160*m*m)+1-smoothstep(.036,.038,m))*_Night;
 float2 cell=(d.xz/(h+.35))*97;
 float stars=step(.994,rnd(floor(cell)))*(1-smoothstep(.02,.13,length(frac(cell)-.5)));
 col+=stars*_Night*saturate(h*4)*.64;
 return half4(col,1);
 }
 ENDHLSL
 }
 }
}
