Shader "TT/FachadasIbi"
{
    Properties
    {
        [MainTexture] _BaseMap ("Paños", 2D) = "white" {}
        [MainColor] _BaseColor ("Base", Color) = (1,1,1,1)
        _Plaster ("Enlucido", 2D) = "gray" {}
        _PlasterN ("Enlucido normal", 2D) = "bump" {}
        _Tiles ("Teja", 2D) = "gray" {}
        _TilesN ("Teja normal", 2D) = "bump" {}
        [HideInInspector] _DetailNormalMapScale ("Lote de detalle", Float) = 0
        [HideInInspector] _Parallax ("Luz en interiores", Float) = 0
        [HideInInspector] _Cull ("Caras", Float) = 2
        [HideInInspector] _Cutoff ("Recorte", Float) = 0
        [HideInInspector] _Surface ("Superficie", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Back
        Pass
        {
            Name "Fachada"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex FacadeVertex
            #pragma fragment FacadeFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            TEXTURE2D(_Plaster); SAMPLER(sampler_Plaster);
            TEXTURE2D(_PlasterN); SAMPLER(sampler_PlasterN);
            TEXTURE2D(_Tiles); SAMPLER(sampler_Tiles);
            TEXTURE2D(_TilesN); SAMPLER(sampler_TilesN);

            float4 _IbiWeather; // precipitation, retained water, darkness, cloud

            // Reuse two unused native Lit properties throughout all passes.
            #define DETAIL_BATCH (_DetailNormalMapScale>.5)
            #define HOUSE_LIGHTS _Parallax

            Varyings FacadeVertex(Attributes v, float4 tint:COLOR0, out float4 pigment:TEXCOORD8)
            {
                pigment=tint;
                return LitPassVertex(v);
            }
            float fleck(float2 p)
            {
                float3 d=frac(p.xyx*float3(.1651,.1079,.1171));
                d+=dot(d,d.zyx+19.71);
                return frac((d.y+d.x)*d.z);
            }
            float cloud(float2 p)
            {
                float2 a=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(fleck(a),fleck(a+float2(1,0)),f.x),
                    lerp(fleck(a+float2(0,1)),fleck(a+1),f.x),f.y);
            }
            float luminanceIbi(float3 c){return max(.008,dot(c,float3(.26,.65,.09)));}
            float rim(float2 uv){return min(min(uv.x,1-uv.x),min(uv.y,1-uv.y));}

            void GlassIbi(float2 uv,float3 p,float3 n,float3 axis,float3 v,float kind,
                          inout float3 colour,out float3 light)
            {
                float2 eye=float2(dot(axis,v),v.y)/max(.29,dot(n,v));
                float2 rear=uv-eye*.28;
                float2 curtain=uv-eye*.045;
                float edge=rim(rear);
                // Apparent depth: shadowed reveals, a rear wall with picture
                // frames, and linen hung at a shallower plane than the room.
                float3 ochre=float3(.78,.59,.395);
                float3 room=lerp(ochre*.32,ochre,smoothstep(-.23,.43,edge));
                room*=.47+.53*smoothstep(-.1,.06,rear.y);
                room*=1-.56*smoothstep(.86,1.0,rear.y);
                float picture=rim((rear-float2(.36,.44))/float2(.26,.23));
                room=lerp(room,float3(.12,.154,.134)+.24*smoothstep(.03,.095,picture),
                    smoothstep(.0,.015,picture));
                float ceiling=length((rear-float2(.51,.81))*float2(1,1.5));
                room+=float3(1,.79,.53)*(.78/(1+128*ceiling*ceiling));
                float folds=abs(curtain.x-.5)+.22*abs(curtain.y-.4);
                float curtainPixel=max(.005,.51*fwidth(folds));
                float cloth=smoothstep(.325-curtainPixel,.325+curtainPixel,folds);
                float ripple=sin(99*curtain.x+5*curtain.y+sin(curtain.y*5));
                ripple*=1-smoothstep(.013,.052,fwidth(curtain.x));
                room=lerp(room,ochre*(.85+.22*ripple),cloth*.89);
                float internalLight=kind==4?HOUSE_LIGHTS:0;
                if(kind==11)
                {
                    room=lerp(float3(.077,.048,.042),ochre*.52,smoothstep(.25,1,rear.y));
                    float beads=length(float2(frac(rear.x*5)-.5,(rear.y-.794)*6));
                    room+=float3(1,.81,.56)*.39/(1+26*beads*beads);
                    internalLight=HOUSE_LIGHTS*.72;
                }
                // Reflected opposite frontage and the high sky move in the
                // opposite direction to the interior, even at grazing angles.
                float2 opposite=float2(dot(p,axis),p.y)-eye*7;
                float bx=floor(opposite.x/7.3);
                float parapet=4.2+fleck(float2(bx,1))*5.7;
                float above=smoothstep(-.1,.13,-eye.y*7-parapet);
                float wnd=smoothstep(.185,.24,rim(frac(opposite/float2(2.94,3.17))));
                float3 street=lerp(float3(.33,.295,.286)*(.95-.72*wnd),float3(.57,.81,.98),above);
                float fresnel=pow(1-saturate(dot(n,v)),4);
                float reveal=rim(uv);
                float vignette=.47+.53*smoothstep(-.009,.086,reveal);
                float bead=(1-smoothstep(.003,.018,reveal))*(1-smoothstep(.006,.026,fwidth(reveal)));
                // Glass is seated behind a narrow, dark glazing gasket.
                // Preserve reflected sky on the most oblique panes.
                vignette*=1-.56*bead;
                float glint=saturate(.31+.58*fresnel+.073*_IbiWeather.y);
                colour=vignette*lerp(room*float3(.22,.31,.39),street,glint);
                light=vignette*(room*internalLight*float3(1.48,.93,.56)*(1-.83*fresnel)+street*.049);
                light+=vignette*room*(kind==11?.16:.026)*(1-fresnel);
                light+=cloth*float3(.023,.018,.009)*(1+.63*ripple);
            }
            half4 FacadeFragment(Varyings i,float4 pigment:TEXCOORD8):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                InputData input;
                InitializeInputData(i,half3(0,0,1),input);
                float3 p=input.positionWS, n=normalize(input.normalWS);
                float2 uv=i.uv;
                float2 swatch=floor(uv*float2(8,16));
                float id=swatch.x+8*swatch.y;
                float kind=round(pigment.a*255);
                float3 axis=abs(n.y)>.96?float3(1,0,0):normalize(float3(-n.z,0,n.x));
                float3 up=normalize(cross(axis,n));
                float2 plane=float2(dot(p,axis),dot(p,up));
                float d=distance(p,_WorldSpaceCameraPos);
                float nearField=1-smoothstep(22,70,d);
                float2 pixelSpan=fwidth(plane);
                float grainFade=1-smoothstep(.004,.023,max(pixelSpan.x,pixelSpan.y));
                float3 c=0,glow=0;
                float gloss=.198,metal=0,occlusion=1;
                if(DETAIL_BATCH)
                {
                    c=pigment.rgb;
                    #ifndef UNITY_COLORSPACE_GAMMA
                        c=c*(c*(c*.305306011+.682171111)+.012522878);
                    #endif
                    if(kind==3 || kind==4 || kind==11)
                    {
                        GlassIbi(uv,p,n,axis,input.viewDirectionWS,kind,c,glow);
                        gloss=.82;metal=.27;
                    }
                    else if(kind==1)
                    {
                        float grain=cloud(plane*float2(18,1.13));
                        float vein=sin(plane.x*374+23*grain)*(1-smoothstep(.003,.009,pixelSpan.x));
                        c*=.96+.31*(grain-.5)+.095*vein;
                        c*=.84+.16*smoothstep(0,.084,rim(uv));
                        n=normalize(n+axis*(vein*.064));
                        gloss=.324+.16*_IbiWeather.y;
                    }
                    else if(kind==7)
                    {
                        float slat=p.y*18;
                        float t=frac(slat);
                        float sharp=1-smoothstep(.34,.87,fwidth(slat));
                        c*=lerp(.83,.37+.91*smoothstep(.05,.24,t)-.41*t,sharp);
                        c*=.93+.126*cloud(plane*float2(6.7,.638));
                        n=normalize(n+up*(.21-.56*smoothstep(.76,1,t))*sharp);gloss=.33;
                    }
                    else if(kind==2 || kind==9)
                    {
                        metal=kind==9?.77:.43;gloss=kind==9?.55:.34;
                        float speck=(cloud(plane*47)-.5)*grainFade;
                        float facing=1-saturate(dot(n,input.viewDirectionWS));
                        c*=1+.31*speck;
                        c+=float3(.017,.023,.029)*facing*facing;
                        gloss+=.087*speck+.14*_IbiWeather.y;
                    }
                    else if(kind==5)
                    {
                        float stripe=smoothstep(.22,.26,abs(frac(uv.x*10)-.5));
                        c=lerp(c,float3(.86,.78,.62),stripe);
                        c*=.93+.07*sin(uv.x*62.83);
                    }
                    else if(kind==8)
                    {
                        float mineral=cloud(plane*4.3);
                        c*=.85+.22*mineral+.18*(cloud(plane*111)-.5)*grainFade;
                        c*=.89+.11*smoothstep(0,.054,rim(uv));
                    }
                    else if(kind==10)glow=c*(.047+.28*HOUSE_LIGHTS);
                    else if(kind==12)
                    {
                        // Limestone or granite ashlar. Size in metres regardless
                        // of the cadastral frontage length or the slope below.
                        float2 block=plane/float2(.562,.232);
                        block.x+=.5*floor(block.y);
                        float2 tileUV=frac(block);
                        float2 border=min(tileUV,1-tileUV)*float2(.562,.232);
                        float bevel=min(border.x,border.y);
                        float aa=max(.001,.58*(border.x<border.y?pixelSpan.x:pixelSpan.y));
                        float joint=1-(1-smoothstep(.004-aa,.004+aa,bevel))*saturate(.007/aa);
                        float variation=fleck(floor(block));
                        float chips=lerp(.5,cloud(plane*111),grainFade);
                        float dirt=cloud(plane*float2(3.21,1.43));
                        float runoff=cloud(plane*float2(19,1.3));
                        float weather=smoothstep(.5,.91,dirt*.65+runoff*.24+chips*.18);
                        float3 mottled=SAMPLE_TEXTURE2D(_Plaster,sampler_Plaster,plane*.87).rgb;
                        float average=luminanceIbi(SAMPLE_TEXTURE2D_LOD(_Plaster,sampler_Plaster,plane*.87,8-2.1*nearField).rgb);
                        float pores=clamp(luminanceIbi(mottled)/average,.46,1.8);
                        c*=pores*(.74+.34*variation)*(.79+.39*chips);
                        c*=1-float3(.48,.45,.43)*weather;
                        c*=.57+.43*joint;
                        float3 gradient=border.x<border.y?axis*sign(tileUV.x-.5):up*sign(tileUV.y-.5);
                        float shoulder=(1-smoothstep(.003,.013+aa,bevel))*saturate(.011/aa);
                        n=normalize(n+.394*gradient*shoulder);
                        c*=1+.092*joint*shoulder-.154*_IbiWeather.y;
                        gloss=.18+.107*variation+.172*_IbiWeather.y;
                        occlusion=(.66+joint*.34)*(1-.29*saturate(1-pores));
                    }
                    else if(kind==13)
                    {
                        float stripe=smoothstep(.195,.204,abs(frac(uv.x*9)-.5));
                        c=lerp(c,float3(.69,.626,.483),stripe);
                        c*=.936+.06*sin(uv.x*56.55);
                    }
                    else if(kind==14)
                    {
                        glow=c*(.089+2.35*HOUSE_LIGHTS);
                        gloss=.52;
                    }
                }
                else c=SampleBaseMap(uv).rgb;

                if((DETAIL_BATCH && kind==6) || (!DETAIL_BATCH && (id==11 || id==12) && n.y>.55))
                {
                    float2 at=plane*.4;
                    float3 tile=SAMPLE_TEXTURE2D(_Tiles,sampler_Tiles,at).rgb;
                    float3 map=SAMPLE_TEXTURE2D(_TilesN,sampler_TilesN,at).xyz*2-1;
                    float l=luminanceIbi(tile);
                    float avg=luminanceIbi(SAMPLE_TEXTURE2D_LOD(_Tiles,sampler_Tiles,at,8).rgb);
                    c*=clamp(l/avg,.23,1.93);
                    c=lerp(c,tile,.42);
                    n=normalize(n+(axis*map.x+up*map.y)*1.24);
                }
                else if(!DETAIL_BATCH)
                {
                    if((id>=64 && id<72) || (id==18 && abs(n.y)<.1) || (id>=104 && id<=107))
                    {
                        float2 at=plane*.5;
                        float3 photo=SAMPLE_TEXTURE2D(_Plaster,sampler_Plaster,at).rgb;
                        float3 map=SAMPLE_TEXTURE2D(_PlasterN,sampler_PlasterN,at).xyz*2-1;
                        // A second grain at a different scale and rotation
                        // breaks the two-metre repetition on long party walls.
                        float2 fineAt=float2(plane.y,-plane.x)*1.121+float2(.37,.23);
                        float3 powder=SAMPLE_TEXTURE2D(_PlasterN,sampler_PlasterN,fineAt).xyz*2-1;
                        map.xy+=float2(-powder.y,powder.x)*(.41*nearField);
                        float l=luminanceIbi(photo);
                        float avg=luminanceIbi(SAMPLE_TEXTURE2D_LOD(_Plaster,sampler_Plaster,at,8-2.3*nearField).rgb);
                        float age=cloud(plane*.56)-.5;
                        float streak=cloud(plane*float2(11,.841))-.5;
                        // Use the nearby mip as local plaster tone. Recesses
                        // scatter less light than the exposed lime grains.
                        float finish=clamp(1+(l/avg-1)*(1+.39*nearField),.44,1.91);
                        float cavities=saturate((1-finish)*2.1+.23*dot(map.xy,map.xy))*nearField;
                        c*=finish*(.98+.213*age+.114*streak);
                        occlusion*=1-.26*cavities;
                        gloss=.19+.059*(finish-1)-.087*cavities;
                        n=normalize(n+(axis*map.x+up*map.y)*(1.02+.62*nearField));
                        if(id>=64 && id<72)
                        {
                            float2 wall=(frac(uv*float2(8,16))-.032)/.936;
                            float bleach=smoothstep(.02,.95,wall.y)*.093;
                            c=lerp(c,float3(.82,.723,.601),bleach);
                            // Warm lime, ochre, salmon and cream.
                            if(id==66)c*=float3(.941,1.08,1.13);
                            if(id==69)c*=float3(.903,.918,.84);
                            if(id==65)c*=float3(.941,.96,1.01);
                            float ground=1-smoothstep(.02,.23,wall.y+.045*age);
                            float cornice=smoothstep(.91,.996,wall.y+.025*streak);
                            float edge=1-smoothstep(.0,.043,min(wall.x,1-wall.x));
                            float dust=ground*(.23+.18*streak)+cornice*(.26+.18*age)+.061*edge;
                            float chipped=cloud(plane*float2(3.85,4.76));
                            float dirty=smoothstep(.416,.746,.65*chipped+.152*age+.21*streak+.14);
                            float peeling=dirty*smoothstep(.446,.699,chipped-streak*.65);
                            dust+=.093*dirty+.223*ground*peeling;
                            c*=1-float3(1,.96,.85)*dust;
                            c=lerp(c,float3(.21,.156,.132),peeling*ground*.49);
                            c=lerp(c,luminanceIbi(c).xxx,.094);
                            c+=float3(.018,.014,.009)*smoothstep(.53,.69,chipped);
                            float damp=_IbiWeather.y*ground*saturate(.74+.86*streak-.22*age);
                            c*=1-.21*damp;
                            gloss+=.18*damp;
                            occlusion*=1-.73*dust;
                        }
                        if(id>=104 && id<=106)
                        {
                            float2 block=plane/float2(.515,.263);
                            block.x+=.5*floor(block.y);
                            float joints=smoothstep(.0,.032,rim(frac(block)));
                            float variation=fleck(floor(block));
                            c*=lerp(1, (.79+.31*variation)*(.51+.49*joints),nearField);
                        }
                    }
                    else if(id==24 || id==25 || id==58)
                    {
                        if(id==24 || id==25)c*=float3(.67,.654,.561);
                        gloss=.387;metal=.36;
                    }
                }
                input.normalWS=normalize(n);
                InitializeBakedGIData(i,input);
                SurfaceData surface=(SurfaceData)0;
                surface.albedo=max(c,0);
                surface.occlusion=saturate(occlusion);
                surface.smoothness=gloss;
                surface.metallic=metal;
                surface.emission=glow;
                surface.alpha=1;
                surface.normalTS=half3(0,0,1);
                half4 color=UniversalFragmentPBR(input,surface,false,true,false,false,true,false,true);
                return half4(ClampExposed(input.preExposureMultiplier*BlendDistanceFog(color.rgb,i.positionCS)),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
    Fallback "Universal Render Pipeline/Lit"
}
