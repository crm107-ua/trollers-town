Shader "TT/PlanoIbi"
{
    Properties
    {
        _Stone ("Pavimento", 2D) = "gray" {}
        _Clay ("Teja", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Relieve"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZTest LEqual ZWrite On
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DrawMap
            #pragma fragment PaintMap
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Stone);SAMPLER(sampler_Stone);
            TEXTURE2D(_Clay);SAMPLER(sampler_Clay);

            struct ToMap
            {
                float4 pos:SV_POSITION;
                float3 local:TEXCOORD0;
                float2 screen:TEXCOORD1;
                float4 ink:COLOR0;
            };
            ToMap DrawMap(float4 vertex:POSITION,float4 ink:COLOR0)
            {
                ToMap o;
                o.pos=TransformObjectToHClip(vertex.xyz);
                o.local=vertex.xyz;
                o.screen=o.pos.xy/max(o.pos.w,.001);
                o.ink=ink;
                return o;
            }
            half4 PaintMap(ToMap p):SV_Target
            {
                float kind=round(p.ink.a*255);
                float3 colour=p.ink.rgb;
                float2 world=p.local.xz;
                float2 stepSize=max(fwidth(world),.005);
                float slope=.5+.5*cos(p.local.y*1.14);
                if(kind==5 || kind==6)
                {
                    // Enlarged material samples retain some roof courses and
                    // stone grain at the scale of a compact navigation panel.
                    float stone=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,world*.067).r;
                    float tile=SAMPLE_TEXTURE2D(_Clay,sampler_Clay,world*.059).r;
                    float reflectance=kind==5?tile:stone;
                    colour*=.933+.25*reflectance+.064*slope;
                    if(kind==6)
                    {
                        float ribs=.5+.5*cos(world.x*3.1);
                        colour*=.935+.067*ribs;
                    }
                }
                else if(kind==1 || kind==2)
                {
                    float stone=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,world*.082).g;
                    colour*=.951+.184*stone;
                    // Faint 10 m survey lines, continuous across sector edges.
                    float2 at=abs(frac(world*.1+.5)-.5)*10;
                    float2 grid=1-smoothstep(float2(0,0),stepSize*1.25,at);
                    colour+=float3(.025,.034,.045)*max(grid.x,grid.y);
                }
                else if(kind==4)
                    colour*=.94+.07*sin(p.local.x*2.7+p.local.z*4.11);
                else if(kind==7)
                {
                    float storey=frac(p.local.y/3.08);
                    colour*=.88+.12*smoothstep(.04,.31,storey);
                }
                // Vignette the perimeter so the route and position are clear.
                float2 s=abs(p.screen);
                colour*=1-.275*smoothstep(.60,1.06,max(s.x,s.y));
                #ifndef UNITY_COLORSPACE_GAMMA
                    colour=colour*(colour*(colour*.305306011+.682171111)+.012522878);
                #endif
                return half4(colour,1);
            }
            ENDHLSL
        }
    }
}
