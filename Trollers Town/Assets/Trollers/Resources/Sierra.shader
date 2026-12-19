Shader "TT/Sierra"
{
    Properties
    {
        _Stone("Grano",2D)="gray" {}
        _LightRay("Dirección del sol",Vector)=(0,1,0,0)
        _LightTint("Luz",Vector)=(1,1,1,0)
        _Evening("Luz rasante",Float)=0
    }
    SubShader
    {
        Tags { "Queue"="Geometry+465" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "La Foia"
            Tags { "LightMode"="SRPDefaultUnlit" }
            ZWrite On ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _LightRay,_LightTint;
                float _Evening;
            CBUFFER_END
            TEXTURE2D(_Stone); SAMPLER(sampler_Stone);
            float4 _IbiWeather,_IbiHorizon;

            struct V
            {
                float4 position:SV_POSITION;
                float3 metres:TEXCOORD0;
                float3 field:TEXCOORD1;
                float3 extent:TEXCOORD2;
            };
            V vert(float3 p:POSITION,float4 info:COLOR)
            {
                V o;
                // The real urban mesh is drawn on top of a continuous valley
                // floor. A shallow recess in the overlap prevents a coarse DEM
                // triangle from resurfacing through a street or a building.
                float3 eye=GetCameraPositionWS();
                float d=distance(eye.xz,p.xz);
                float border=max(max(-3720-p.x,p.x-2160),max(-1920-p.z,p.z-3000));
                float overlap=1-smoothstep(-90,48,border);
                bool building=info.a<.5;
                p.y-=building ? (1-smoothstep(176,280,d))*46+.32 :
                    overlap*((1-smoothstep(152,435,d))*13+2.7);
                o.metres=p;
                o.field=building?info.rgb:(info.rgb*255-128)/127;
                o.extent=float3(overlap,d,building?1:0);
                // Map only radial distance. Angles, parallax and world-space
                // surface shading retain the original geography. Near depths
                // and all playable geometry keep their normal projection.
                float3 v=p-eye;
                float radius=max(length(v),.001);
                float extra=max(radius-1024,0);
                float projected=min(radius,1024)+extra*1860/(1860+extra);
                o.position=TransformWorldToHClip(eye+v*(projected/radius));
                return o;
            }

            half4 frag(V i):SV_Target
            {
                float3 p=i.metres;
                float3 eye=GetCameraPositionWS();
                float d=i.extent.y;
                float3 ray=normalize(p-eye);
                float cloud=_IbiWeather.w,night=_IbiWeather.z,rain=_IbiWeather.x;
                if(i.extent.z>.5){
                    clip(d-155);
                    float roof=step(.90,i.field.z);
                    float grey=1-step(.002,abs(i.field.y-1./255.));
                    float seed=i.field.x;
                    float3 stucco=lerp(float3(.29,.194,.121),float3(.74,.665,.513),seed);
                    float3 tiles=lerp(float3(.217,.074,.032),float3(.49,.243,.139),seed);
                    float3 pigment=lerp(stucco*(.43+.94*i.field.z),tiles,roof);
                    pigment=lerp(pigment,float3(.34,.353,.36)*(.52+.3*i.field.z),grey);
                    float2 bay=float2(p.x+p.z,p.y)*float2(.33,.32)+seed;
                    float2 edge=abs(frac(bay)-.5);
                    float pane=(1-roof)*(1-grey)*(1-smoothstep(.15,.26,max(edge.x,edge.y)));
                    float lamp=step(.78,frac(dot(floor(bay),float2(.714,.153))+seed));
                    pigment*=1-pane*.69;
                    float3 sun=lerp(float3(.65,.72,.83)+_LightTint.rgb*.23,float3(.035,.044,.086),night);
                    float3 city=pigment*sun+pane*lamp*night*float3(.92,.44,.112);
                    float3 haze=lerp(float3(.435,.517,.597),float3(.048,.059,.089),night);
                    float fade=1-exp2(-d*(.00069+.002*rain+.00026*cloud));
                    return half4(lerp(city,haze,fade),1);
                }
                float2 slopes=i.field.xy;
                float elevation=i.field.z;
                float3 n=normalize(float3(slopes.x,sqrt(saturate(1-dot(slopes,slopes))),slopes.y));

                // World-locked patches of pine, pale limestone escarpments,
                // terraces and scrub. Sample the existing sky noise at three
                // scales with mip filtering, including on mobile WebGL.
                float2 plan=p.xz+float2(.33,-.21)*p.y;
                float4 grove=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,plan/24600);
                float4 scrub=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,(plan+grove.rg*18)/3570);
                float4 stone=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,
                    float2(dot(p.xz,float2(.81,.59)),p.y+.08*p.x-.17*p.z)/1380);
                float foliage=.53*grove.r+.34*scrub.g+.13*stone.b;
                float slope=1-n.y;
                float cliffs=smoothstep(.058,.213,slope+.073*(grove.a-.52)+.051*(scrub.r-.5)+.043*elevation);
                float sunward=saturate(dot(n,_LightRay.xyz));
                float warmth=saturate(.48+.71*n.z+.34*elevation);
                float3 pine=lerp(float3(.036,.054,.041),float3(.103,.124,.058),warmth);
                float3 thicket=lerp(float3(.111,.129,.072),float3(.232,.173,.089),warmth);
                float3 c=lerp(pine,thicket,smoothstep(.28,.76,foliage+.085*elevation));
                float3 lime=lerp(float3(.205,.172,.143),float3(.417,.364,.279),stone.b*.46+.54*scrub.a);
                c=lerp(c,lime,cliffs);
                c*=.81+.21*scrub.b+.15*stone.g;
                c*=1-.18*_IbiWeather.y;
                float exposure=clamp(1+.39*elevation,.55,1.35);
                float3 ambient=lerp(float3(.457,.546,.65),float3(.073,.098,.155),night);
                float shadow=smoothstep(-.16,.63,dot(n,_LightRay.xyz)+elevation*.36);
                float direct=(.086+sunward*.714)*lerp(.42,1,shadow);
                float3 terrain=c*(ambient*exposure+direct*_LightTint.rgb)*(.86+.14*exposure);

                // Valley haze is denser below the ridges. Retain the mountain
                // profile when streets have already reached full scene fog.
                float valley=1-smoothstep(20,412,p.y-eye.y);
                float facing=saturate(dot(ray,_LightRay.xyz));
                float glow=facing*facing;glow*=glow;
                float3 haze=lerp(float3(.409,.542,.663),float3(.513,.571,.625),cloud);
                haze=lerp(haze,float3(.824,.431,.223),_Evening*(.59+.40*glow));
                haze+=float3(.19,.132,.068)*glow*(1-rain);
                haze=lerp(haze,float3(.036,.051,.089)+float3(.023,.011,.003)*valley,night);
                float optical=d*(.000092+.000067*cloud+.000033*night+.000425*rain);
                float aerial=1-exp2(-optical*(1+.59*valley));
                aerial=saturate(aerial+.117*valley+.104*rain);
                float3 color=lerp(terrain,haze,aerial);
                float flatFog=i.extent.x*(1-smoothstep(262,795,d))*.78;
                color=lerp(color,_IbiHorizon.rgb,flatFog);
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
