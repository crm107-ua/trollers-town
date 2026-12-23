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
                Varyings o=LitPassVertex(v);
                if(_DetailNormalMapScale>2.5){
                    // Misma transformación radial que Sierra.shader. De otro
                    // modo el valle lejano tapa una torre más próxima a cámara.
                    float3 ojo=GetCameraPositionWS();
                    float3 r=TransformObjectToWorld(v.positionOS.xyz)-ojo;
                    float longitud=max(.001,length(r));
                    float resto=max(longitud-1024,0);
                    float proy=min(longitud,1024)+resto*1860/(1860+resto);
                    o.positionCS=TransformWorldToHClip(ojo+r*(proy/longitud));
                }
                return o;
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

            // The blue vertex channel is a per-pane room number. A full
            // pane shares one layout, including when a cell is streamed back in.
            void GlassIbi(float2 uv,float3 p,float3 n,float3 axis,float3 v,float kind,
                          float roomKey,out float3 colour,out float3 light)
            {
                float3 variant=frac(roomKey*float3(43.19,79.7,101.3));
                float2 eye=float2(dot(axis,v),v.y)/max(.26,dot(n,v));
                float2 rear=uv-eye*float2(.7,.47)+float2(.13*(variant.x-.5),0);
                float2 curtain=uv-eye*float2(.078,.051);
                float wallEdge=rim(rear);
                // Diffuse rear and side walls, shaded ceiling, a shelf,
                // or an amber pendant at a different depth in each room.
                float3 linen=lerp(float3(.71,.64,.50),float3(.44,.55,.57),variant.x);
                float3 ochre=lerp(float3(.64,.42,.29),float3(.72,.67,.53),variant.z);
                float3 room=lerp(ochre*.218,ochre,smoothstep(-.41,.31,wallEdge));
                room*=.34+.66*smoothstep(-.09,.37,rear.y);
                room*=1-.62*smoothstep(.83,1.15,rear.y);
                float2 lampUV=(rear-float2(.186+.639*variant.x,.692+.19*variant.y))*float2(1,1.4);
                float lamp=dot(lampUV,lampUV);
                room+=float3(1,.82,.59)*((.38+.53*variant.z)/(1+156*lamp));
                float shelfHeight=.21+.19*variant.x;
                float shelf=(1-smoothstep(shelfHeight,shelfHeight+.017,rear.y))
                    *smoothstep(.0,.018,wallEdge)*smoothstep(.14,.19,rear.x);
                room*=1-shelf*.52;
                float folds=abs(curtain.x-(.448+.1*variant.y))+.21*abs(curtain.y-.42);
                float curtainPixel=max(.005,.51*fwidth(folds));
                float hem=variant.z<.24?-.05:.128+.39*variant.z;
                float cloth=smoothstep(hem-curtainPixel,hem+curtainPixel,folds);
                float ripple=sin((72+57*variant.x)*curtain.x+5*curtain.y+sin(curtain.y*5));
                ripple*=1-smoothstep(.013,.052,fwidth(curtain.x));
                room=lerp(room,linen*(.89+.272*ripple),cloth*.91);
                float internalLight=kind==4?HOUSE_LIGHTS:0;
                if(kind==11)
                {
                    room=lerp(float3(.045,.037,.034),ochre*.35,smoothstep(.25,1,rear.y));
                    float beads=length(float2(frac(rear.x*5)-.5,(rear.y-.794)*6));
                    room+=float3(1,.81,.56)*.39/(1+26*beads*beads);
                    internalLight=HOUSE_LIGHTS*.72;
                    cloth=0;
                }
                // Reflected casements are stable across adjacent panes. The
                // reflected ray points back towards the street, away from the
                // recessed curtains. Stronger sky reflection at grazing angles.
                float2 opposite=float2(dot(p,axis),p.y)-eye*7;
                float bx=floor(opposite.x/7.3);
                float block=fleck(float2(bx,1));
                float parapet=4.2+block*5.7;
                float above=smoothstep(-.22,.24,-eye.y*7-parapet);
                float2 grid=opposite/float2(2.94,3.17);
                float wnd=smoothstep(.218,.258,rim(frac(grid)));
                float fade=1-smoothstep(.14,.41,max(fwidth(grid.x),fwidth(grid.y)));
                float3 frontTone=lerp(float3(.29,.176,.132),float3(.44,.408,.35),block);
                frontTone*=.83-.64*lerp(.24,wnd,fade);
                float3 sky=lerp(float3(.63,.72,.74),float3(.26,.46,.74),saturate(-eye.y*.64));
                float3 street=lerp(frontTone,sky,above);
                float fresnel=pow(1-saturate(dot(n,v)),4);
                float reveal=rim(uv);
                float vignette=.23+.77*smoothstep(-.009,.095,reveal);
                float bead=(1-smoothstep(.003,.018,reveal))*(1-smoothstep(.006,.026,fwidth(reveal)));
                vignette*=1-.51*bead;
                float glint=saturate(.246+.68*fresnel+.073*_IbiWeather.y+.061*variant.z);
                colour=vignette*lerp(room*float3(.137,.175,.2),street,glint);
                light=vignette*(room*internalLight*float3(1.37,.896,.49)*(1-.83*fresnel)
                    +street*(.021+.102*above)*(1-.87*_IbiWeather.z));
                light+=vignette*room*(kind==11?.119:.016)*(1-fresnel);
                light+=cloth*linen*.025*(1+.66*ripple);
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
                // Major, eje 352. Las juntas continúan al cambiar la normal
                // del suelo y son independientes de las secciones de apoyo.
                if(DETAIL_BATCH && kind==23)
                {
                    axis=float3(.98484,0,.17348);
                    up=float3(-.17348,0,.98484);
                    plane=float2(dot(p,axis),dot(p,up));
                }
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
                        GlassIbi(uv,p,n,axis,input.viewDirectionWS,kind,pigment.b,c,glow);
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
                    else if(kind==15)
                    {
                        float across=plane.y*48;
                        float detail=1-smoothstep(.27,.75,fwidth(across));
                        float reeds=sin(across*6.2832);
                        float fibre=cloud(plane*float2(4,42));
                        c*=.81+.34*fibre+.32*reeds*detail;
                        n=normalize(n+up*.276*reeds*detail);
                        gloss=.14;
                    }
                    else if(kind==16)
                    {
                        // Hand-laid clay cap on thin projecting stone slabs.
                        float2 course=plane/float2(.226,.22);
                        float sharp=1-smoothstep(.011,.096,max(pixelSpan.x,pixelSpan.y));
                        float gap=smoothstep(.0,.025,rim(frac(course)));
                        c*=(.73+.36*fleck(floor(course)))*lerp(1,.57+.43*gap,sharp);
                    }
                    else if(kind==18 || kind==19 || kind==20 || kind==23)
                    {
                        // La escala está en metros, independiente del ancho de cada inmueble.
                        float2 at=plane*.54;
                        float pores=luminanceIbi(SAMPLE_TEXTURE2D(_Plaster,sampler_Plaster,at).rgb);
                        float mean=luminanceIbi(SAMPLE_TEXTURE2D_LOD(_Plaster,sampler_Plaster,at,7).rgb);
                        float3 detail=SAMPLE_TEXTURE2D(_PlasterN,sampler_PlasterN,at).xyz*2-1;
                        float worn=cloud(plane*float2(1.7,.64));
                        float stain=cloud(plane*float2(11,.76));
                        c*=clamp(pores/mean,.45,1.71)*(.83+.212*worn+.115*stain);
                        n=normalize(n+(axis*detail.x+up*detail.y)*.86);
                        if(kind!=18)
                        {
                            float2 size=kind==19?float2(.26,.061):float2(.176,.176);
                            if(kind==23)size=float2(.40,.30);
                            float2 atTile=plane/size;
                            if(kind==19)atTile.x+=floor(atTile.y)*.5;
                            float2 delta=(.5-abs(frac(atTile)-.5))*size;
                            float joint=min(delta.x,delta.y);
                            float edge=max(.0006,.5*(delta.x<delta.y?pixelSpan.x:pixelSpan.y));
                            float join=(1-smoothstep(.002-edge,.003+edge,joint))*saturate(.009/edge);
                            c*=.84+.27*fleck(floor(atTile));
                            c=lerp(c,kind==19?float3(.46,.31,.23):c*.35,join);
                            gloss+=.19*_IbiWeather.y;
                        }
                        float nearEdge=kind==23?0:1-smoothstep(0,.046,rim(uv));
                        c*=1-.121*nearEdge-.087*_IbiWeather.y;
                    }
                    else if(kind==17)
                    {
                        float weave=sin(plane.x*61+uv.y*1.6)+.53*sin(plane.x*95+uv.y);
                        c*=.91+.108*weave+.18*(cloud(plane*87)-.5)*grainFade;
                        n=normalize(n+axis*(weave*.097));
                    }
                    else if(kind==21)
                    {
                        // La respuesta de las acículas depende del plano de la
                        // rama, sin alterar la forma de la silueta lejana.
                        float2 hoja=p.xz+float2(.73,.41)*p.y;
                        float masa=cloud(hoja*2.7),aguja=cloud(hoja*19.3);
                        float env=1-smoothstep(29.,148.,distance(_WorldSpaceCameraPos,p));
                        c*=.77+.56*masa+env*(aguja-.5)*.81;
                        n=normalize(n+float3(masa-.5,.36,aguja-.5)*.91);
                        glow=c*float3(.07,.091,.032);
                        gloss=.08;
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
                            // Limewash has broader patches of repairs and
                            // faint streaks beneath the roof and wall returns.
                            float coat=cloud(plane*float2(.243,.378));
                            float deposit=(1-smoothstep(.36,.697,coat+.137*age+.062*streak))*ground;
                            c*=.93+.126*coat-.083*deposit;
                            if(id==70)
                            {
                                // Narrow clay courses with recessed pale mortar
                                // on some of the brick-red apartment blocks.
                                float2 bond=plane/float2(.266,.073);
                                bond.x+=.5*floor(bond.y);
                                float2 edgeUV=frac(bond);
                                float2 edgeD=min(edgeUV,1-edgeUV)*float2(.266,.073);
                                float joint=min(edgeD.x,edgeD.y);
                                float filterWidth=max(.001,max(pixelSpan.x,pixelSpan.y)*.51);
                                float brickDetail=1-smoothstep(.012,.062,filterWidth);
                                float clay=smoothstep(.004-filterWidth,.005+filterWidth,joint);
                                float variation=fleck(floor(bond));
                                float3 brick=c*float3(.92,.887,.826)*(.76+.39*variation);
                                brick=lerp(brick,float3(.322,.247,.185),1-clay);
                                c=lerp(c*.94,brick,brickDetail);
                                float3 shoulder=edgeD.x<edgeD.y?axis*sign(edgeUV.x-.5):up*sign(edgeUV.y-.5);
                                n=normalize(n+.31*shoulder*brickDetail*(1-smoothstep(.003,.011,joint)));
                            }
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
                // Luz indirecta de los dos apliques, los focos de la
                // balconada y las luminarias de acera. Solo Les Eres 48.
                if (DETAIL_BATCH && HOUSE_LIGHTS>.001 && abs(p.x-283.405)<9 && abs(p.z+131.915)<6)
                {
                    float2 delta=p.xz-float2(283.405,-131.915);
                    float ax=dot(delta,float2(.96843,.24925));
                    float az=dot(delta,float2(.24925,-.96843));
                    float ay=p.y-12.957;
                    float2 aplique=float2(abs(ax)-5.91,(ay-9.48)*.82);
                    float2 foco=float2(min(abs(abs(ax)-1.42),min(abs(abs(ax)-3.66),abs(abs(ax)-6.5))), (ay-4.64)*.63);
                    float2 farola=float2(min(abs(ax-6.62),abs(ax+4.27)),az-2.95);
                    float calido=.63/(1+1.66*dot(aplique,aplique))*saturate(1.38-az);
                    calido+=.51/(1+1.24*dot(foco,foco))*saturate(5.58-ay);
                    calido+=.31/(1+.43*dot(farola,farola))*saturate(2.4-ay);
                    glow+=c*float3(1,.79,.53)*calido*HOUSE_LIGHTS;
                }

                // Rebote de los paños de piedra y el pórtico, sin luces
                // dinámicas. Se limita al volumen de los dos monumentos.
                if(DETAIL_BATCH && HOUSE_LIGHTS>.001 && kind!=21)
                {
                    if(abs(p.x+647)<11 && abs(p.z+152)<9 && p.y>48){
                        float2 dm=p.xz-float2(-639.61,-152.975);
                        float u=dot(dm,float2(.128,.992));
                        float v=dot(dm,float2(.992,-.128));
                        float frente=saturate(1.7-abs(v));
                        float foco=1/(1+.24*pow(abs(abs(u)-4.3),2)+.052*pow(abs(p.y-51),2));
                        float torre=smoothstep(56.,61.,p.y);
                        glow+=c*float3(1,.72,.44)*(.047+frente*(.48*foco+.1)+torre*.22)*HOUSE_LIGHTS;
                    }
                    if(abs(p.x-228)<11 && abs(p.z+430)<14 && p.y>71.5){
                        float2 dl=p.xz-float2(230.445,-419.995);
                        float u=dot(dl,float2(-.979,.202));
                        float v=dot(dl,float2(.202,.979));
                        float lateral=saturate(2.-abs(v+2.25));
                        float vano=1/(1+.57*pow(abs(p.y-74.72),2));
                        float luz=saturate(1.-abs(v))*(.21+.13*cos((u+1.018)*2.887));
                        glow+=c*float3(1,.77,.49)*(.04+.43*lateral*vano+luz*vano+.14*smoothstep(77.,80.,p.y))*HOUSE_LIGHTS;
                    }
                }
                // Se conserva la geometría principal. Solo desaparece la segunda
                // capa (mampuesto, vegetación y senderos) mediante trama de píxel.
                if(_DetailNormalMapScale>1.5 && _DetailNormalMapScale<2.5){
                    float umbral=frac(52.982*frac(dot(i.positionCS.xy,float2(.06711056,.00583715))));
                    clip(275-distance(_WorldSpaceCameraPos,p)-umbral*68);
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
                float2 sm=p.xz-float2(-640,-152),sl=p.xz-float2(232,-430);
                float cerro=min(dot(sm,sm)/11664.,dot(sl,sl)/4624.);
                float relieveIbi=(1-smoothstep(.08,1.3,cerro))*.68;
                if(_DetailNormalMapScale>2.5){
                    float baseCerro=smoothstep(.12,1.12,cerro);
                    // El recorte de la malla de primer plano no debe producir
                    // una franja nítida entre el pueblo y la falda distante.
                    float aire=lerp(.24,.56,baseCerro)*smoothstep(230.,980.,d);
                    float luzHito=(kind==21 || kind==22)?0:.12;
                    relieveIbi=saturate(.67+(.17-baseCerro*.43)-aire*.5+luzHito);
                    if(kind==22){
                        float tierra=cloud(p.xz*.19);
                        color.rgb*=.91+.24*tierra;
                    }
                }
                return half4(ClampExposed(input.preExposureMultiplier*lerp(BlendDistanceFog(color.rgb,i.positionCS),color.rgb,relieveIbi)),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
    Fallback "Universal Render Pipeline/Lit"
}
