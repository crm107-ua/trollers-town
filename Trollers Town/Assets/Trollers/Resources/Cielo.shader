Shader "Trollers/Cielo"
{
    Properties
    {
        _Night ("Noche", Range(0,1))=0
        _Dawn ("Alba",Range(0,1))=0
        _Evening ("Ocaso",Range(0,1))=0
        _SunDir("Luz de Ibi",Vector)=(.72,.29,-.65,0)
        _Front("Nubosidad y lluvia",Vector)=(.27,0,0,0)
        _CloudGrain("Turbulencia",2D)="gray"{}
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex SkyVertex
            #pragma fragment SkyFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float4 pos:SV_POSITION; float3 ray:TEXCOORD0;};
            CBUFFER_START(UnityPerMaterial)
            float _Night,_Dawn,_Evening;
            float4 _SunDir,_Front;
            CBUFFER_END
            TEXTURE2D(_CloudGrain);SAMPLER(sampler_CloudGrain);

            V SkyVertex(float4 vertex:POSITION)
            {
                V o;o.pos=TransformObjectToHClip(vertex.xyz);o.ray=vertex.xyz;return o;
            }
            float4 field(float2 p)
            {
                float2 f=frac(p);
                float2 uv=(floor(p)+f*f*(3-2*f)+.5)/256;
                return SAMPLE_TEXTURE2D(_CloudGrain,sampler_CloudGrain,uv);
            }
            float2 octave(float2 p){return float2(p.x*1.72+p.y*1.16,p.y*1.72-p.x*1.16);}
            float baseCloud(float2 p)
            {
                float a=.54*field(p).r;
                p=octave(p)+2.6;
                a+=.29*field(p).g;
                return a+.17*field(octave(p)).b;
            }
            float cloudMass(float2 p)
            {
                float a=baseCloud(p);
                #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGPU)
                p=octave(octave(octave(p)));
                a=.855*a+.097*field(p).a+.048*field(octave(p)).g;
                #endif
                return a;
            }
            float randomStar(float2 q)
            {
                float3 p=frac(q.xyx*float3(.1031,.103,.0973));
                p+=dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            // Stars are drawn on a continuous stereographic sky, never on a
            // screen-space overlay. Stable apparent flux at subpixel radii.
            float3 starField(float2 q,float chance,float radius,float gain)
            {
                float2 cell=floor(q);
                float seed=randomStar(cell);
                float2 spread=float2(randomStar(cell+.31),randomStar(cell+15.11));
                float2 p=frac(q)-(.15+.7*spread);
                float pix=max(.001,.53*length(fwidth(q)));
                float r=max(radius,pix*.85);
                float d=length(p);
                float core=1-smoothstep(max(0,r-pix),r+pix,d);
                float shine=.25*exp(-d/(r*2.35));
                float pulse=.93+.07*sin(_Time.y*(1.9+3*spread.x)+spread.y*91);
                float power=saturate(radius/(.78*pix))*(core+shine)*step(1-chance,seed);
                float3 tint=lerp(float3(.59,.757,1),float3(1,.862,.624),spread.y);
                return tint*gain*pulse*power*(.35+.65*spread.x);
            }
            float3 lunar(float3 d,float3 moon,float radius)
            {
                float size=.0168+.0107*_Front.w;
                float3 right=normalize(cross(float3(0,1,0),moon));
                float2 uv=float2(dot(d,right),dot(d,cross(moon,right)))/size;
                float z=sqrt(saturate(1-dot(uv,uv)));
                float phase=smoothstep(-.13,.14,dot(float3(uv,z),float3(.58,.17,.77)));
                float relief=field(uv*3+12).b*.7+field(uv*14+16).a*.30;
                float rock=.68+.46*relief-.21*smoothstep(.43,.64,relief);
                float disc=(1-smoothstep(size*.935,size*1.04,radius));
                float halo=.23/(1+radius*radius*189)+.085/(1+radius*radius*19);
                return lerp(float3(.68,.803,1),float3(.74,.956,.93),_Front.w)*(halo+disc*(.028+2.34*rock*phase));
            }
            half4 SkyFragment(V input):SV_Target
            {
                float3 d=normalize(input.ray);
                float h=saturate(d.y);
                float time=_Time.y;
                float deck=_Front.x,rain=_Front.y;
                float twilight=_Evening*(1-_Night);
                float3 sun=normalize(_SunDir.xyz);
                float r=distance(d,sun);
                float burn=exp(-r*1.72);
                float3 horizon=lerp(float3(1.13,1.016,.86),float3(1.72,.593,.206),twilight);
                float3 zenith=lerp(float3(.051,.219,.502),float3(.107,.159,.36),twilight);
                horizon=lerp(horizon,float3(1.43,.693,.495),_Dawn);
                zenith=lerp(zenith,float3(.093,.217,.43),_Dawn);
                float3 base=lerp(horizon,zenith,1-exp(-h*4.74));
                base+=float3(.74,.188,.095)*twilight*burn*exp(-h*2.19);
                base=lerp(base,lerp(float3(.56,.614,.67),float3(.115,.187,.245),h),rain*.87);
                float3 night=lerp(float3(.069,.084,.144),float3(.0019,.0044,.015),1-exp(-h*6.44));
                // Muted amber glow below the mountain line from the valley.
                night+=float3(.045,.021,.009)*exp(-h*17)*(.5+.5*sin(d.z*7+d.x*5));
                night=lerp(night,night*float3(.64,1.02,.76)+float3(.108,.029,.012)*exp(-h*12)*saturate(d.x*.8+.17),_Front.w);
                base=lerp(base,night,_Night);

                float2 ground=d.xz/(h+.135);
                float2 wind=float2(time*.0139,time*.0042);
                float2 cloudPos=ground*float2(2.36,1.97)-wind;
                float2 warp=field(cloudPos*.62-wind*.57).rg-.5;
                cloudPos+=warp*.45;
                float cloud=cloudMass(cloudPos);
                float back=baseCloud(cloudPos+sun.xz*.19+.027);
                float threshold=.699-deck*.417;
                float opacity=smoothstep(threshold-.068,threshold+.104,cloud);
                opacity*=smoothstep(.005,.15,h);
                float2 veilPos=ground*float2(.7,3.8)-wind*.49;
                float veil=field(veilPos).a*.63+field(veilPos*3.4).r*.37;
                veil=smoothstep(.49,.85,veil)*smoothstep(.05,.4,h)*(.22+.12*deck);
                float depth=saturate((cloud-threshold)*3);
                float edge=saturate((cloud-back)*6.7+.51);
                float3 cloudColor=lerp(float3(.43,.544,.686),float3(1.23,1.15,.975),edge);
                cloudColor=lerp(cloudColor,lerp(float3(.242,.216,.33),float3(1.35,.588,.282),edge),twilight);
                cloudColor=lerp(cloudColor,float3(1.4,.818,.654)*(.63+.45*edge),_Dawn*.71);
                float3 silver=float3(1.24,.863,.59)*(1-depth)*burn*(1-_Night);
                cloudColor+=silver*1.45;
                cloudColor=lerp(cloudColor,float3(.288,.353,.448)*(.75+.47*edge),rain*.94);
                cloudColor*=1-.28*depth;
                cloudColor=lerp(cloudColor,float3(.024,.043,.09)*(.58+edge)*(.8+burn),_Night);

                if(_Night>.003){
                    float2 coords=d.xz/(1+h);
                    float az=time*.00044;
                    float2 sphere=float2(dot(coords,float2(cos(az),sin(az))),dot(coords,float2(-sin(az),cos(az))));
                    float3 stars=starField(sphere*56.1,.145,.028,2.4);
                    stars+=starField(sphere*113.7+24.46,.111,.028,.924);
                    #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGPU)
                    float band=abs(dot(d,normalize(float3(.88,.16,-.49)))+.037*(field(sphere*20).b-.5));
                    float galaxy=exp(-band*band*53);
                    float lane=field(sphere*14.1).g*.69+field(sphere*48.5).a*.31;
                    stars+=galaxy*(starField(sphere*194.3+6.05,.25,.043,.54)+float3(.027,.033,.052)*lane);
                    #endif
                    base+=stars*_Night*_Night*smoothstep(.035,.28,h);
                    float3 moon=normalize(lerp(float3(-.25,.62,-.69),sun,smoothstep(.4,.96,_Night)));
                    base+=lunar(d,moon,distance(d,moon))*smoothstep(.5,.996,_Night);
                }
                float core=1-smoothstep(.0096,.0114,r);
                float3 direct=lerp(float3(1,.853,.652),float3(1,.511,.172),twilight);
                base+=direct*(1-_Night)*(1-rain)*(.39*burn+1.39/(1+r*r*57)+4.71/(1+r*r*1540)+core*19);
                base=lerp(base,cloudColor,veil);
                base=lerp(base,cloudColor,opacity*(.85+.144*deck));
                return half4(max(base,0),1);
            }
            ENDHLSL
        }
    }
}
