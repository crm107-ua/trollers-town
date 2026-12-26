Shader "Trollers/Ibi/Placa"
{
    Properties
    {
        [MainTexture] _BaseMap ("Textura", 2D) = "white" {}
        [MainColor] _BaseColor ("Tono", Color) = (1,1,1,1)
        _IbiBase ("Acabado mineral", 2D) = "gray" {}
        _IbiNormal ("Relieve OpenGL", 2D) = "bump" {}
        [HideInInspector] _Parallax ("Escala de muestra", Float) = 0
        _IbiNoise ("Grano, vetas, desgaste y poros", 2D) = "gray" {}
        [HideInInspector] _DetailNormalMapScale ("Índice del material de Ibi", Float) = 19
        [HideInInspector] _Cutoff ("Recorte", Range(0,1)) = 0
        [HideInInspector] _Cull ("Caras", Float) = 2
        [HideInInspector] _Smoothness ("Pulido",Range(0,1)) = 0.18
        [HideInInspector] _Surface ("Superficie", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull [_Cull]
        HLSLINCLUDE
        #define _ALPHATEST_ON 1
        #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
        TEXTURE2D(_IbiBase); SAMPLER(sampler_IbiBase);
        TEXTURE2D(_IbiNormal); SAMPLER(sampler_IbiNormal);
        // Reuse a slot in the native Lit constant buffer. This material has
        // no detail normal map, all gradients are generated in world metres.
        #define IBI_KIND _DetailNormalMapScale
        TEXTURE2D(_IbiNoise); SAMPLER(sampler_IbiNoise);
        float4 _IbiWeather; // precipitation, retained water, darkness, cloud
        float4 _IbiHorizon;
        TEXTURE2D(_FootShade);
        float4 _FootFrame;
        TEXTURE2D(_IbiContacts);
        float4 _IbiContactFrame;
        float4 _IbiLamp[8];
        float4 mineral(float2 uv){return SAMPLE_TEXTURE2D(_IbiNoise,sampler_IbiNoise,uv);}
        void WindIbi(inout float4 vertex, float2 uv)
        {
            if(IBI_KIND>79.5){
                float3 p=TransformObjectToWorld(vertex.xyz);
                float t=_Time.y*1.73+p.x*.72+p.z*.54;
                vertex.x+=uv.y*(1+_IbiWeather.x*.74)*(.054*sin(t)+.024*sin(t*2.7+1.4));
                vertex.z+=uv.y*.035*cos(t*.85);
            }
        }
        ENDHLSL
        Pass
        {
            Name "Placa"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex PlacaVertex
            #pragma fragment PlacaFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            Varyings PlacaVertex(Attributes v)
            {
                WindIbi(v.positionOS,v.texcoord);
                return LitPassVertex(v);
            }
            float seed2(float2 x){
                float3 p=frac(x.xyx*float3(.1031,.1030,.0973));
                p+=dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            float reliefEdge(float v,float r)
            {
                float aa=max(.0006,.55*fwidth(v));
                return 1-smoothstep(r-aa,r+aa,v);
            }
            float3 surfaceNormal(float3 p, float3 n, float h)
            {
                float3 dx=ddx(p),dy=ddy(p);
                float3 u=cross(dy,n),v=cross(n,dx);
                float det=dot(dx,u);
                return normalize(n-clamp((u*ddx(h)+v*ddy(h))*sign(det)/max(abs(det),.0000005),-.64,.64));
            }
            // Normal perturbation and a fine crest from an expanding drop.
            float3 dropRing(float2 pointUV,float time)
            {
                float2 cell=floor(pointUV);
                float rate=seed2(cell+15.93);
                float2 offset=float2(seed2(cell),seed2(cell.yx+48.31));
                float2 v=frac(pointUV)-(.32+.36*offset);
                float age=frac(time*(1.37+rate*.87)+rate*16);
                float d=max(.001,length(v));
                float radial=(d-age*.313)*36;
                float crest=exp2(-radial*radial);
                float energy=crest*(1-age)*(1-age);
                return float3(v/d*energy*radial,energy);
            }
            // Streetlight streaks use actual lamp positions, including their
            // extinction during the blackout. No second camera or screen copy.
            float3 wetReflection(float3 p,float3 direction,float3 n,float ripple,float pool)
            {
                float3 ray=reflect(-direction,n);
                float rim=1-saturate(dot(direction,n));
                float fresnel=.072+.61*rim*rim*rim;
                float skyFade=smoothstep(.04,.65,ray.y);
                float3 horizon=lerp(_IbiHorizon.rgb,float3(.13,.229,.34),skyFade*(1-_IbiWeather.z));
                float3 sheen=horizon*(.16+.44*skyFade)*fresnel;
                float sunlight=saturate(dot(ray,_MainLightPosition.xyz));
                sheen+=_MainLightColor.rgb*pow(sunlight,87+pool*66)*.12;
                if(_IbiWeather.z>.18){
                    float2 along=normalize(ray.xz+float2(.0001,.0002));
                    float2 across=float2(along.y,-along.x);
                    float sum=0;
                    #if defined(SHADER_API_GLES3) || defined(SHADER_API_WEBGPU)
                    [unroll] for(int j=0;j<3;j++)
                    #else
                    [unroll] for(int j=0;j<6;j++)
                    #endif
                    {
                        float3 rel=_IbiLamp[j].xyz-p;
                        float t=dot(rel,ray);
                        float spread=.081+.025*max(t,0)+.16*(1-pool);
                        float dx=dot(rel.xz,across)/spread;
                        float dy=(t*ray.y-rel.y)/(.66+1.38*(1-pool));
                        float shine=exp2(-dx*dx*.69-dy*dy*.62);
                        sum+=_IbiLamp[j].w*shine*saturate(t*.67)/(1+.026*dot(rel,rel));
                    }
                    sheen+=float3(1,.476,.152)*sum*(.67+1.17*pool);
                }
                return sheen*.74+float3(.78,.89,1)*ripple*(.18-.092*_IbiWeather.z);
            }
            void PlacaFragment(Varyings i,out half4 result:SV_Target0)
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 p=i.positionWS;
                half4 tex=SampleBaseMap(i.uv);
                InputData input;
                InitializeInputData(i,half3(0,0,1),input);
                float kind=IBI_KIND;
                bool casco=kind==61;
                if(casco)kind=19;
                float3 n=input.normalWS;
                float dist=distance(_WorldSpaceCameraPos,p);
                float nearField=1-smoothstep(12,40,dist);
                float3 c=tex.rgb*_BaseColor.rgb;
                float gloss=.21, height=0, ao=1, metal=0;
                float3 glow=0;
                if(kind>79.5)
                {
                    // A translucent-looking canopy under back lighting.
                    clip(tex.a-_Cutoff);
                    n=normalize(n+float3(0,.35,0));
                    float3 root=TransformObjectToWorld(float3(0,0,0));
                    float treeHue=seed2(floor(root.xz*4.2));
                    float2 branchUv=p.xz*float2(.26,.32)+p.y*float2(.18,-.34);
                    float4 cluster=mineral(branchUv);
                    float hue=saturate(.14+.72*treeHue+.62*(cluster.r-.5)+.19*(cluster.g-.5));
                    float3 variations=lerp(float3(.64,.86,1.08),float3(1.39,1.12,.73),hue);
                    float heightAbove=p.y-root.y;
                    float h=distance(root.xz,float2(2.56,-27.91))<1.6 ? 11.6:5.7;
                    float ambient=.72+.35*smoothstep(.3*h,h,heightAbove);
                    c*=variations*ambient*(.84+.28*i.uv.y+.26*(cluster.g-.5));
                    float backLit=pow(saturate(dot(-input.viewDirectionWS,_MainLightPosition.xyz)),2);
                    glow=c*max(.007, dot(_MainLightColor.rgb,float3(.036,.054,.01)))*
                        (.37+1.29*backLit)*float3(1.04,1,.71);
                    c*=1-.16*_IbiWeather.y;
                    gloss=.11+.29*_IbiWeather.y;
                }
                else
                {
                    float2 uv=p.xz;
                    if(kind>=70) uv+=p.y*float2(.37,.84);
                    float4 a=mineral(uv*.182);
                    float4 b=mineral(uv*1.31+float2(.173,.006));
                    float4 d=mineral(uv*.039+float2(.27,.34));
                    float age=(a.r-.5)*.37+(d.r-.5)*.36+(b.g-.5)*.14;
                    float pore=smoothstep(.70,.92,b.a);
                    float wet=0;
                    float2 stoneSlope=0;
                    bool fountain=(kind==70 && i.uv.x>.1875);
                    float3 contact=0;
                    if(kind<64){
                        float2 stamp=(p.xz-_IbiContactFrame.xy)*_IbiContactFrame.z;
                        float2 edge=min(stamp,1-stamp);
                        float fade=smoothstep(.018,.19,min(edge.x,edge.y))*_IbiContactFrame.w;
                        contact=SAMPLE_TEXTURE2D(_IbiContacts,sampler_IbiNoise,stamp).rgb*fade;
                    }
                    if(kind==48 || fountain)
                    {
                        float4 ripple=mineral(p.xz*.87+float2(.038,.028)*_Time.y);
                        float4 ripple2=mineral(p.zx*.66+float2(.024,-.036)*_Time.y);
                        n=normalize(n+float3(ripple.g-.5,0,ripple2.g-.5)*.25);
                        float3 reflectDir=reflect(-input.viewDirectionWS,n);
                        float fresnel=pow(1-saturate(dot(input.viewDirectionWS,n)),3);
                        float sky=smoothstep(.03,.6,reflectDir.y+a.r*.34-.17);
                        c=lerp(float3(.025,.121,.137),float3(.079,.247,.245),saturate(ripple.r+ripple2.r-.44));
                        c=lerp(c,lerp(float3(.048,.092,.10),float3(.46,.59,.63),sky),.20+.65*fresnel);
                        c+=.04*pow(saturate(1-abs(ripple.g+ripple2.g-1)),19);
                        // Light concentrates where advected wavelets overlap.
                        float caustic=abs(ripple.g+ripple2.g-1);
                        float lineGlow=1-smoothstep(.003,.051,caustic);
                        c*=.81+.16*ripple.b+.18*ripple2.r;
                        c+=float3(.138,.224,.183)*lineGlow*(.18+.75*ripple2.g);
                        glow+=wetReflection(p,input.viewDirectionWS,n,0,.91)*.54;
                        gloss=.85;
                    }
                    else if(kind==70)
                    {
                        float2 vertical=float2(p.x+p.z,p.y*.16);
                        float stain=smoothstep(.46,.85,mineral(vertical).r);
                        float limescale=1-smoothstep(.006,.04,abs(p.y-.676+.019*(b.g-.5)));
                        float grit=smoothstep(.32,.44,b.a)*smoothstep(.59,.82,a.g);
                        float damp=1-smoothstep(.67,.92,p.y);
                        c*=.994+age*.78-.20*stain-.157*damp-.165*pore;
                        c*=float3(.94,.99,1.04);
                        c*=1+.124*limescale-.24*grit;
                        height=.0045*b.g+.0027*a.g-.0008*pore-.001*grit;
                        gloss=.24+damp*.37;
                        // Thin joints between stones of the elliptical basin.
                        float2 q=(p.xz-float2(4.45,-31.44))*float2(1,1.3624);
                        if(length(q)>1.65 && length(q)<2.57){
                            float joint=abs(frac(atan2(q.y,q.x)*3.8197186+.5)-.5);
                            float cut=reliefEdge(joint,.006);
                            c*=1-.47*cut; height-=.002*cut;
                            float patina=smoothstep(.51,.76,mineral(float2(joint*2,p.y*.13)).g);
                            c*=1-.13*patina*(1-smoothstep(.694,.8,p.y));
                        }
                    }
                    else if(kind==72)
                    {
                        float2 q=float2((p.x+p.z)*1.3,p.y*.24);
                        float4 wood=mineral(q+age*.16);
                        float slit=smoothstep(.55,.78,wood.g);
                        float peel=smoothstep(.38,.47,a.r+b.g*.16);
                        c=lerp(float3(.079,.056,.034),float3(.205,.153,.102),peel);
                        float3 root=TransformObjectToWorld(float3(0,0,0));
                        if(distance(root.xz,float2(2.56,-27.91))<1.6){
                            float patch=mineral(float2(p.x+p.z*.69,p.y*.64)*.39+a.g*.038).r;
                            float shadow=smoothstep(.31,.36,patch+.05*(wood.g-.5));
                            float sun=smoothstep(.64,.71,patch-.08*slit);
                            c=lerp(float3(.139,.111,.084),float3(.267,.254,.187),shadow);
                            c=lerp(c,float3(.437,.396,.316),sun);
                            float ridge=mineral(q*float2(2.4,.74)+.05*wood.g).r;
                            float furrow=smoothstep(.53,.69,ridge+.14*wood.b);
                            float deep=smoothstep(.15,.55,abs(p.x-root.x)+.31*abs(p.z-root.z));
                            c*= (.51+.49*smoothstep(.04,1.63,p.y-root.y))*(.21+.79*deep);
                            c*= 1.14-.51*furrow;
                            height-=.012*furrow;
                            height-=.008*(1-shadow);
                        }
                        c*=1+age*.89-.31*slit;
                        glow=c*float3(.033,.031,.023)*(1-.7*_IbiWeather.z);
                        gloss=.08; height+=.015*wood.g+.003*b.a-.008*slit;
                    }
                    else if(kind==74)
                    {
                        float oxide=smoothstep(.35,.76,b.r+b.a*.18);
                        c*=lerp(float3(1,.75,.49),float3(.43,.88,.78),oxide)*(.87+age);
                        gloss=.48; metal=.62; height=.002*b.g;
                    }
                    else if(kind==78)
                    {
                        float slot=floor(i.uv.x*16);
                        if(slot==8 && p.y>3.1 && p.y<4.1)glow+=float3(1,.79,.53)*smoothstep(.2,.72,_IbiWeather.z);
                        bool timber=slot>=5 && slot<=7;
                        float2 grainUV=float2((p.x+p.z)*2.6,p.y*.19);
                        float grain=mineral(grainUV+a.r*.086).g;
                        float wear=smoothstep(.57,.84,b.g+.12*grain);
                        c*=.93+age*.63+(b.a-.5)*.24;
                        if(timber){
                            c*=.7+.51*grain;
                            c=lerp(c,float3(.26,.205,.157),wear*.29);
                            gloss=.25;
                        }else{
                            c=lerp(c,float3(.141,.088,.054),wear*.28);
                            metal=(slot==8 || slot==4)?0:.38;gloss=.41-.18*wear;
                        }
                        height=.0016*b.a+.002*a.g+.0019*grain;
                    }
                    else if(kind==76)
                    {
                        bool iron=i.uv.x<.5;
                        c*=.93+age*.63+(b.a-.5)*.24;
                        if(iron){
                            c=lerp(c,float3(.12,.054,.023),smoothstep(.59,.83,b.r)*.36);
                            metal=.53;gloss=.417;
                        }else{
                            float4 mineralGrain=mineral(uv*1.863);
                            c*=1+.35*(mineralGrain.a-.5)-.27*pore;
                            gloss=.344;
                        }
                        height=.0016*b.a+.002*a.g;
                    }
                    else if(kind==19 || kind==20 || kind==21)
                    {
                        bool plaza=kind==19;
                        bool walk=kind==20;
                        float2 q=p.xz;
                        bool centro=plaza && q.x>9 && q.x<96 && q.y< -187 && q.y> -223;
                        if(centro)q=float2(dot(q,float2(.89,.456)),dot(q,float2(-.456,.89)));
                        bool palla=plaza && (casco || (abs(q.x)<16 && abs(q.y)<36));
                        if(palla) q=float2(dot(q,float2(.985,.172)),dot(q,float2(-.172,.985)));
                        float2 sz=centro?float2(.154,.104):palla?float2(.82,.41):plaza?float2(.86,.43):walk?float2(.375,.375):float2(.239,.139);
                        // Evaluate the physical pixel footprint BEFORE staggering
                        // rows. Derivatives across the half-block offset otherwise
                        // remove every second pixel of the horizontal joint.
                        float2 footprint=max(.0006,fwidth(q));
                        float2 tile=q/sz;
                        tile.x+=walk?0:frac(.5*floor(tile.y));
                        float2 cell=floor(tile);
                        float2 side=(.5-abs(frac(tile)-.5))*sz;
                        float radius=plaza?.004:walk?.007:.018;
                        float2 corner=max(0,radius-side);
                        float edge=length(corner)>0 ? radius-length(corner):min(side.x,side.y);
                        float key=seed2(cell), heat=seed2(cell.yx+79.08);
                        edge+=((b.g-.5)*.005+(b.a-.5)*.0015);
                        float seamWidth=plaza?.0035:walk?.0039:.006;
                        float2 across=side.x<side.y?float2(1,0):float2(0,1);
                        float aa=clamp(.58*dot(across,footprint),.0008,.075);
                        float mortar=(1-smoothstep(seamWidth-aa,seamWidth+aa,edge))*saturate(1.77*seamWidth/aa);
                        float bevelWidth=plaza?.014:walk?.012:.017;
                        float ramp=smoothstep(.0003,seamWidth+aa,edge)*(1-smoothstep(seamWidth,bevelWidth+aa,edge));
                        float2 pixelTile=footprint/sz;
                        float fine=1-smoothstep(.21,.57,max(pixelTile.x,pixelTile.y));
                        // Analytic edge normals retain a rounded lip even under
                        // oblique views, without differentiating a discontinuity.
                        float2 slope=across*sign(frac(tile)-.5);
                        if(centro)slope=float2(.89*slope.x-.456*slope.y,.456*slope.x+.89*slope.y);
                        if(palla)slope=float2(.985*slope.x-.172*slope.y,.172*slope.x+.985*slope.y);
                        stoneSlope=slope*ramp*fine*saturate(.009/aa)*(plaza?.29:.38);
                        float groove=0;
                        if(walk){
                            float2 seam=(.5-abs(frac(q*8)-.5))/8;
                            float width=max(.0008,.57*max(footprint.x,footprint.y));
                            groove=.43*(1-smoothstep(.0025-width,.0025+width,min(seam.x,seam.y)))*saturate(.004/width);
                        }
                        float3 stone=plaza?float3(.48,.419,.348):walk?float3(.24,.212,.176):float3(.348,.282,.213);
                        if(palla){
                            stone=lerp(float3(.126,.143,.152),float3(.191,.21,.222),.39+.34*heat);
                            // Piezas oscuras aisladas en la retícula de granito.
                            float2 offset=abs(frac(q/1.64+.5)-.5)*1.64;
                            float inset=1-smoothstep(.065,.083,max(offset.x,offset.y));
                            stone=lerp(stone,float3(.065,.074,.082),inset*fine);
                            // La tarima une la fuente y el plátano. Las tablas
                            // siguen la rasante y sustituyen las juntas del granito.
                            float2 delta=p.xz-float2(2.56,-27.91);
                            float2 tramo=float2(1.89,-3.53);
                            float radio=length(delta-tramo*saturate(dot(delta,tramo)/dot(tramo,tramo)));
                            float jardinSur=distance(p.xz,float2(-5.85,15.55));
                            float deck=1-min(smoothstep(3.21,3.26,radio),smoothstep(2.62,2.66,jardinSur));
                            float plank=floor(q.x*8);
                            float joint=smoothstep(.0,.046,abs(frac(q.x*8)-.5));
                            float3 timberDeck=float3(.112,.070,.051)*(.72+.39*seed2(float2(plank,9)));
                            stone=lerp(stone,timberDeck*(.47+.53*joint),deck);
                            mortar*=1-deck;
                            ramp*=1-deck;
                            stoneSlope*=1-deck;
                            float2 ellipse=(p.xz-float2(4.45,-31.44))*float2(1,1.3624);
                            float rim=length(ellipse);
                            float band=1-smoothstep(.15,.16,abs(rim-2.565));
                            stone=lerp(stone,float3(.206,.224,.241),band);
                            wet=(1-smoothstep(2.2,3.54,rim+age*1.48))*.85;
                            ao*=.52+.48*smoothstep(2.36,2.77,rim);
                            ao*=.57+.43*smoothstep(1.82,2.48,jardinSur);
                            ao*=.72+.28*smoothstep(.9,3.85,distance(p.xz,float2(2.56,-27.91)));
                        }
                        if(centro)stone=lerp(float3(.092,.087,.089),float3(.172,.171,.178),.19+.56*heat);
                        float shade=(heat-.5)*fine;
                        stone*=1+age+(key-.5)*.265*fine-.193*pore;
                        stone*=float3(1+shade*.104,1,1-shade*.107);
                        // Dark deposits in the joint, pale worn aggregate on
                        // the exposed shoulder. The noise already has mipmaps.
                        float erosion=saturate((.073-edge)*11)*(.067+.209*b.r)*fine;
                        float exposed=smoothstep(.54,.79,b.g+.13*(b.a-.5))*ramp*fine;
                        stone*=1-erosion+.152*exposed;
                        float cut=saturate(mortar+groove)*fine;
                        float3 grout=stone*float3(.526,.507,.488)*(.89+.22*a.g);
                        c=lerp(stone,grout,cut)*(1-.26*wet);
                        ao*=1-.28*cut-.125*pore;
                        height=.00083*b.a+.00195*b.g-.0013*pore;
                        gloss=.225+wet*.45+.114*shade-.108*cut+.058*exposed;
                    }
                    else if(kind==16 || kind==23)
                    {
                        float fleck=smoothstep(.85,.96,b.a);
                        float grain=(a.a-.5)*.58+(b.g-.5)*.48;
                        float crack=1-smoothstep(.002,.011,abs(a.r-.483+.064*(a.g-.5)+.018*(b.g-.5)));
                        crack*=smoothstep(.48,.77,d.g)*nearField;
                        float grit=smoothstep(.49,.81,b.g+.18*(a.a-.5))*nearField;
                        float3 bitumen=float3(.096,.094,.093)*(1+age*1.44+grain)+.066*fleck;
                        bitumen*=1-.69*crack+.115*grit-.091*pore;
                        ao*=1-.34*crack-.126*pore;
                        c=bitumen*(.78+tex.r*2.9);
                        if(kind==23){
                            float wear=smoothstep(.54,.71,a.g*.48+b.a*.35+d.r*.17);
                            c=lerp(float3(.71,.675,.57)*(1+age*.46+grain*.32),bitumen,wear*.83);
                        }
                        gloss=.20+.18*d.r-.12*crack+.054*grit;
                        height=.002*a.g+.0017*b.a-.0038*crack+.0006*grit;
                    }
                    else
                    {
                        c*=1+age*1.25+(b.a-.5)*.133;
                        if(kind==17){
                            float joint=reliefEdge(.5-abs(frac(p.x*.87+p.z*.71)-.5),.0046);
                            c*=1.24-.6*joint; height-=joint*.003;
                        }
                        if(kind>=32 && kind<=38){
                            c*=float3(.54,.68,.593);
                            c+=float3(.043,.029,.012)*smoothstep(.42,.68,a.r+.37*(d.g-.5));
                        }
                        height+=.005*b.g+.004*a.g;
                    }
                    if(kind<64){
                        // Concave contact at masonry, soft pooling beneath
                        // street furniture and the variegated shade of leaves.
                        float canopy=contact.b*(.66+.48*a.g+.22*(b.r-.5));
                        float grit=contact.g*(.46+.47*b.r+.13*a.a);
                        float2 foot=(p.xz-_FootFrame.xy)*_FootFrame.z;
                        float2 limit=min(foot,1-foot);
                        float weight=saturate(min(limit.x,limit.y)*13)*_FootFrame.w;
                        float occluder=SAMPLE_TEXTURE2D(_FootShade,sampler_IbiNoise,foot).r*weight;
                        float crevice=saturate(contact.r*1.12+grit*.17+occluder);
                        c*=1-.31*occluder;
                        c*=1-.49*crevice-.176*canopy;
                        ao*=1-.66*crevice-.18*canopy;
                        if(kind>=16 && kind<=23){
                            float fringe=smoothstep(.28,.92,grit);
                            float road=kind==16||kind==23?1:0;
                            float dust=fringe*road*(.84+.16*b.a);
                            float wear=fringe*(1-road);
                            c=lerp(c,c*float3(.69,.613,.53),.73*fringe);
                            c+=float3(.038,.03,.021)*dust*smoothstep(.59,.86,b.a);
                            c+=float3(.011,.010,.008)*wear;
                            height-=.0038*fringe;
                            // Short shadows from dry leaves settled at grilles,
                            // drains and kerbs. Physical scale, stable under motion.
                            float litter=max(contact.b,contact.g);
                            if(nearField>.08 && litter>.045){
                                float2 q=p.xz*1.95;
                                float2 k=floor(q);
                                float chance=seed2(k);
                                float2 offset=float2(seed2(k+7.019),seed2(k.yx+13.19));
                                float2 unit=normalize(offset-.5+float2(.001,.002));
                                float2 rel=frac(q)-(.21+.58*offset);
                                float2 leaf=float2(dot(rel,unit),dot(rel,float2(unit.y,-unit.x)));
                                float t=saturate((leaf.x+.105)*4.76);
                                float blade=4*t*(1-t)*(.044+.009*sin(t*19));
                                float outside=abs(leaf.y+blade*.13)-blade;
                                float alpha=(1-smoothstep(-.003,.009,outside))*step(chance,.51*litter);
                                alpha*=step(.002,blade)*(1-smoothstep(6,15,dist));
                                float3 palette=lerp(float3(.124,.056,.019),float3(.409,.213,.043),offset.y);
                                c=lerp(c,palette*(.79+.31*t+.16*step(0,leaf.y)),alpha);
                                height+=alpha*.0016;
                            }
                        }
                    }
                    n=surfaceNormal(p,n,height*nearField);
                    n=normalize(n+float3(stoneSlope.x,0,stoneSlope.y)*nearField);
                    if(_Parallax>.01 && !fountain)
                    {
                        float2 photoUv=uv/_Parallax;
                        if((kind==70 || kind==76) && abs(input.normalWS.y)<.68){
                            float slide=abs(input.normalWS.z)>.64?p.x:p.z;
                            photoUv=float2(slide,p.y)*.52;
                        }
                        float bias=-.39*nearField;
                        float3 photo=SAMPLE_TEXTURE2D_BIAS(_IbiBase,sampler_IbiBase,photoUv,bias).rgb;
                        float3 mapped=SAMPLE_TEXTURE2D_BIAS(_IbiNormal,sampler_IbiNormal,photoUv,bias).xyz*2-1;
                        float detail=dot(photo,float3(.26,.65,.09));
                        // Local contrast against a coarser mip of the same
                        // photograph. This replaces the old global average.
                        float average=dot(SAMPLE_TEXTURE2D_LOD(_IbiBase,sampler_IbiBase,photoUv,8-2.7*nearField).rgb,float3(.26,.65,.09));
                        float amount=kind==16?.90:kind==23?.56:kind==70?.69:.79;
                        float patina=clamp(1+(detail/max(.015,average)-1)*(1+.29*nearField),.37,2.13);
                        float valley=saturate((1-patina)*1.6)*nearField;
                        ao*=1-.197*valley;
                        float grain=1;
                        #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGPU)
                        float2 grainUV=float2(dot(photoUv,float2(2.94,1.58)),dot(photoUv,float2(-1.58,2.94)));
                        float grit=dot(SAMPLE_TEXTURE2D(_IbiBase,sampler_IbiBase,grainUV).rgb,float3(.26,.65,.09));
                        grain=1+nearField*.225*clamp(grit/max(.015,average)-1,-.72,.87);
                        #endif
                        c*=lerp(1,patina*grain,amount);
                        float3 pigment=photo/max(detail,.025);
                        c*=lerp(float3(1,1,1),clamp(pigment,.65,1.35),.47);
                        float3 axis=((kind==70 || kind==76) && abs(n.y)<.8)?normalize(cross(float3(0,1,0),n)):normalize(float3(1,0,0)-n*n.x);
                        float3 bitan=normalize(cross(axis,n));
                        float normalScale=amount*(1.07+.45*nearField);
                        n=normalize(n+(axis*mapped.x+bitan*mapped.y)*normalScale);
                        gloss=saturate(gloss+.112*(patina-1)-.047*valley);
                    }

                    // La cartografía antigua cubría roca y matorral con el
                    // mismo pavimento gris que los descampados. Se conservan
                    // los ejes asfaltados y las piezas de ambos senderos.
                    if(kind==22 || kind==35){
                        float2 sM=p.xz-float2(-640,-152),sL=p.xz-float2(232,-430);
                        float monte=min(dot(sM,sM)/13225.,dot(sL,sL)/7569.);
                        if(monte<1){
                            float hierba=smoothstep(.35,.68,.67*d.g+.33*a.r+.2*(b.g-.5));
                            float roca=saturate(1.83*(1-input.normalWS.y)+.41*(a.r-.38));
                            float3 esparto=lerp(float3(.293,.219,.136),float3(.122,.142,.054),hierba);
                            float3 caliza=lerp(float3(.193,.157,.127),float3(.531,.457,.346),a.g);
                            float3 mat=lerp(esparto,caliza,roca);
                            float veta=smoothstep(.28,.65,b.g+.12*sin(p.y*8.6+d.r*5));
                            float t=1-smoothstep(.58,1.,monte);
                            c=lerp(c,mat*(.69+.38*veta+.37*(a.g-.5)+.22*(b.r-.5)),t);
                            gloss=lerp(gloss,.124,t);
                        }
                    }
                    float film=_IbiWeather.y;
                    bool street=kind>=16 && kind<=23 && kind!=22;
                    bool poolWater=kind==48 || fountain;
                    if(film>.001 && (street || kind>=70 || poolWater)){
                        float level=smoothstep(.80,.995,input.normalWS.y);
                        float basin=a.r*.58+d.g*.31+b.r*.11+(a.g-.5)*.11+contact.g*.077;
                        float fill=smoothstep(.684,.747,basin+.179*film);
                        float pool=poolWater?1:fill*level*film*(street?1:.27);
                        if(!poolWater){
                            c*=1-film*(.31+.164*level)-pool*.118;
                            gloss=lerp(gloss,.653+.29*pool,film);
                        }
                        if((street || poolWater) && level>.15){
                            float3 drops=0;
                            if(_IbiWeather.x>.015 && nearField>.01){
                                drops=dropRing(p.xz*2.92,_Time.y);
                                #if !defined(SHADER_API_GLES3) && !defined(SHADER_API_WEBGPU)
                                drops+=dropRing(p.zx*4.11+16.29,_Time.y*.92).yxz*.74;
                                #endif
                                drops*=nearField*_IbiWeather.x*(.47+.53*pool);
                            }
                            float3 roadNormal=input.normalWS;
                            float3 tilted=normalize(n+float3(drops.x,0,drops.y)*.41);
                            n=normalize(lerp(tilted,roadNormal,pool*.48));
                            float3 mirror=normalize(lerp(n,roadNormal,.63));
                            float3 spec=wetReflection(p,input.viewDirectionWS,mirror,drops.z,pool);
                            glow+=spec*film*level*(.25+.84*pool);
                        }
                    }
                }
                input.normalWS=normalize(n);
                InitializeBakedGIData(i,input);
                SurfaceData surface=(SurfaceData)0;
                surface.albedo=max(c,0);
                surface.occlusion=ao;
                surface.smoothness=saturate(gloss);
                surface.metallic=metal;
                surface.emission=glow;
                surface.alpha=1;
                surface.normalTS=half3(0,0,1);
                half4 color=UniversalFragmentPBR(input,surface,false,true,false,false,true,false,true);
                float2 sm=p.xz-float2(-640,-152),sl=p.xz-float2(232,-430);
                float cerro=min(dot(sm,sm)/11664.,dot(sl,sl)/4624.);
                float relieveIbi=(1-smoothstep(.06,1.,cerro))*.68;
                result=half4(ClampExposed(input.preExposureMultiplier*lerp(BlendDistanceFog(color.rgb,i.positionCS),color.rgb,relieveIbi)),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex ShadowIbi
            #pragma fragment ShadowPassFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            Varyings ShadowIbi(Attributes v){WindIbi(v.positionOS,v.texcoord);return ShadowPassVertex(v);}
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex DepthIbi
            #pragma fragment DepthOnlyFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            Varyings DepthIbi(Attributes v){WindIbi(v.position,v.texcoord);return DepthOnlyVertex(v);}
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormalsOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex NormalsIbi
            #pragma fragment DepthNormalsFragment
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
            Varyings NormalsIbi(Attributes v){WindIbi(v.positionOS,v.texcoord);return DepthNormalsVertex(v);}
            ENDHLSL
        }
    }
    Fallback "Universal Render Pipeline/Lit"
}
