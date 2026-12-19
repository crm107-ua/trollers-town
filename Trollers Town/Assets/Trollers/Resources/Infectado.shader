Shader "TT/Infectado"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base", 2D) = "white" {}
        [MainColor] _BaseColor ("Base", Color) = (1,1,1,1)
        _Sores ("Manchas, venas, tejido, relieve", 2D) = "gray" {}
        [HideInInspector] _Cutoff ("Recorte",Float) = 0
        [HideInInspector] _Cull ("Caras",Float) = 2
        [HideInInspector] _Surface ("Superficie",Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Back
        Pass
        {
            Name "Infectado"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex BodyVertex
            #pragma fragment BodyFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            TEXTURE2D(_Sores); SAMPLER(sampler_Sores);
            float4 _IbiWeather;
            Varyings BodyVertex(Attributes v, float4 tint:COLOR0, out float4 pigment:TEXCOORD8)
            {
                pigment=tint;
                return LitPassVertex(v);
            }
            half4 BodyFragment(Varyings i,float4 pigment:TEXCOORD8):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                InputData input;
                InitializeInputData(i,half3(0,0,1),input);
                float kind=round(pigment.a*255);
                float strain=max(0,kind-10);
                if(kind>=11&&kind<=15)kind=6;
                bool lapels=kind==16;
                if(lapels)kind=10;
                float3 c=pigment.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    c=c*(c*(c*.305306011+.682171111)+.012522878);
                #endif
                bool shirt=kind==7||kind==9||kind==10;
                float2 texUV=kind==6 ? i.uv*.073+float2(.37,.32)+strain*float2(.231,.397) : shirt?i.uv*.029+float2(.25,.149):i.uv;
                float4 detail=SAMPLE_TEXTURE2D(_Sores,sampler_Sores,texUV);
                float4 stain=SAMPLE_TEXTURE2D(_Sores,sampler_Sores,texUV*.394+float2(.26,.64));
                float2 pixelSpan=fwidth(texUV);
                float closeUp=1-smoothstep(.011,.048,max(pixelSpan.x,pixelSpan.y));
                // Continuous wrinkles skew with the rest-pose UVs. Mipmapped
                // fibres fade before the projected cloth reaches subpixel size.
                float warp=stain.a*.54+detail.r*.28+detail.a*.18;
                float fold=abs(warp-.485);
                float crease=(1-smoothstep(.006,.057,fold))*smoothstep(.41,.69,stain.r);
                float3 n=normalize(input.normalWS);
                float3 v=normalize(input.viewDirectionWS);
                float rim=1-saturate(dot(n,v));
                float gloss=.21, height=.000054*detail.b;
                float3 extra=0;
                if(kind==1 || kind==6)
                {
                    float mottling=(detail.a-.5)*.27+(stain.b-.5)*.11;
                    float vessels=smoothstep(.10,.34,detail.g)*closeUp;
                    float bruise=smoothstep(.51,.73,detail.r+.11*detail.g);
                    float abrasion=smoothstep(.60,.755,stain.a+.11*detail.g+.064*(detail.r-.5));
                    c*=float3(.97,1.016,.972)*(1+mottling);
                    c=lerp(c,c*float3(.81,.47,.61),bruise);
                    c=lerp(c,c*float3(.49,.39,.62),.44*vessels);
                    c=lerp(c,float3(.093,.024,.021),.64*abrasion);
                    c*=.93+detail.r*.17;
                    height=.00029*detail.a+.00012*detail.g+.000063*detail.b-.00026*abrasion;
                    gloss=.284+.104*abrasion+.071*detail.a;
                    extra=(float3(.012,.006,.003)+c*.074)*rim*rim;
                    if(kind==6){
                        float x=abs(i.uv.x),y=i.uv.y;
                        float front=1-smoothstep(5.1,7.36,x);
                        // Pigment broken into fine hairs follows the orbital
                        // ridge. The medial end lowers into a fixed frown.
                        float lineY=4.09+.18*(x-2.6)-.145*(x-3.41)*(x-3.41)+.082*(detail.b-.5);
                        float arch=smoothstep(.71,1.62,x)*(1-smoothstep(3.96,5.87,x));
                        float hair=1-smoothstep(.058,.37,abs(y-lineY)+.097*(detail.a-.5));
                        float brow=arch*hair*(.57+.39*detail.b);
                        float under=1-smoothstep(.1,.76,abs(y-1.89+.107*(x-3)*(x-3)));
                        float fold=under*arch*.47;
                        float nostril=1-smoothstep(.08,.38,length(float2(x-.88,(y+1.79)*1.84)));
                        float stubble=smoothstep(3.3,6.14,-y)*smoothstep(.59,.82,detail.b)*front;
                        float scar=smoothstep(.51,.68,detail.r+.139*detail.g)*smoothstep(.43,.64,stain.r)*front;
                        c=lerp(c,float3(.026,.017,.013),brow);
                        c*=1-fold-.68*nostril-.39*stubble;
                        c=lerp(c,float3(.102,.024,.021),scar*.93);
                        // Different injuries, painted into the skinned face.
                        // Shift the tear track onto the injured side only.
                        float side=i.uv.x*(1-2*fmod(strain,2));
                        float streak=abs(side-3.18+.197*y+.216*(detail.a-.5));
                        float run=(1-smoothstep(.058,.49,streak))*smoothstep(-4.3,1.6,y)*(1-smoothstep(1.67,2.44,y));
                        float2 zone=float2(side-4.12,y-.86);
                        if(strain==1)zone=float2(side-3.37,y-2.67);
                        if(strain==2)zone=float2(side+4.24,y+2.36);
                        if(strain==3)zone=float2(side-2.43,y-5.18);
                        if(strain==4)zone=float2(side-2.59,y+4.68);
                        if(strain==5)zone=float2(side+.93,y+5.61);
                        float spread=1-smoothstep(.7,3.58,length(zone)+2.23*(detail.a-.5)-detail.g);
                        float wound=spread*smoothstep(.38,.62,detail.r+.29*detail.g+.041*detail.b);
                        c*=1-float3(.27,.53,.42)*spread;
                        c=lerp(c,float3(.099,.012,.014)*(.66+.62*detail.b),saturate(wound+.88*run));
                        c*=.93+.138*detail.b;
                        height-=.00069*wound+.00027*run;
                        height+=.00019*detail.b+.00029*hair*arch-.00034*scar;
                        gloss=.27+.15*scar-.12*brow+.23*run+.123*wound;
                    }
                }
                else if(kind==2 || shirt)
                {
                    float speck=stain.r+.168*detail.g+.077*(detail.b-.5);
                    float bloom=smoothstep(.478,.68,speck);
                    float dried=smoothstep(.612,.719,speck+detail.g*.067);
                    float grit=smoothstep(.60,.85,stain.b+.23*detail.r);
                    c*=.65+.42*detail.r+.24*detail.b;
                    c=lerp(c,c*float3(.66,.48,.41),bloom);
                    c=lerp(c,float3(.066,.015,.013),dried*.73);
                    c*=float3(.97,.989,1.031)*(.92+.19*stain.a-.237*crease);
                    c+=float3(.031,.024,.017)*grit;
                    height=.00039*detail.b+.00059*detail.r-.00178*crease;
                    gloss=.143+.11*dried;
                    extra=c*.067*rim;
                    if(shirt){
                        // Details use the same skinned surface as the cloth.
                        // No secondary geometry floats above sleeves or ribs.
                        float x=i.uv.x,y=i.uv.y;
                        float width=max(.055,.54*fwidth(x));
                        float facing=smoothstep(.08,.5,abs(dot(n,v)));
                        if(kind!=10){
                            float bands=min(abs(y-12.47),abs(y-26.38));
                            float tape=1-smoothstep(1.43-width,1.43+width,bands+.21*(detail.a-.5));
                            float3 baseTape=kind==7?float3(.65,.62,.345):float3(.055,.045,.032);
                            c=lerp(c,baseTape*(.71+.25*detail.b-.53*dried-.23*bloom),tape);
                            gloss+=.113*tape;
                            height+=.00074*tape;
                        }
                        float seamX=abs(x+.16*(stain.a-.5));
                        float tab=1-smoothstep(.74-width,.74+width,seamX);
                        float seam=1-smoothstep(.068,.161+width,abs(seamX-.79));
                        float zip=1-smoothstep(.062,.253+width,seamX);
                        float hem=1-smoothstep(.063,.23+width,abs(y+4.1));
                        c*=1-.32*seam-.36*zip+.074*tab-.18*hem;
                        height+=.00124*tab-.00062*zip-.00043*seam;
                        gloss+=.054*zip*facing;
                        if(lapels){
                            // The folded lapel, lining and cotton undershirt
                            // share the chest skin right through a lunge.
                            float t=saturate((y-23)*.048);
                            float opening=fwidth(x)*.63+.112;
                            float delta=seamX-t*6.37;
                            float vest=1-smoothstep(-opening,opening,delta);
                            float collar=1-smoothstep(-opening,opening,delta-5.1*t);
                            float notched=smoothstep(39.1,42.85,y);
                            collar*=1-smoothstep(.54,.91,t*notched);
                            float edge=1-smoothstep(.13,.41+opening,abs(delta));
                            float panel=smoothstep(22.9,24.1,y)*(1-smoothstep(42,44.6,y));
                            float3 lining=lerp(c*.41,float3(.34,.283,.211)*(.71+.34*detail.b-.34*bloom),vest);
                            c=lerp(c,lining,panel*max(collar,vest));
                            c*=1-.28*panel*edge;
                            height+=panel*(.0028*collar-.0021*vest);
                        }
                    }
                }
                else if(kind==17)
                {
                    float locks=SAMPLE_TEXTURE2D(_Sores,sampler_Sores,i.uv*float2(6.6,.79)).a;
                    c*=.47+detail.a*.53+locks*.76;
                    gloss=.227+.16*locks;
                    height=.00068*locks;
                }
                else if(kind==8)
                {
                    float weathering=smoothstep(.39,.66,stain.r+.124*detail.a);
                    float abrasion=smoothstep(.65,.78,detail.r+.12*detail.b);
                    c*=.91+.151*detail.a-.37*weathering;
                    c=lerp(c,float3(.48,.342,.166),.56*abrasion);
                    height=.000068*detail.b-.00018*abrasion;
                    gloss=.378+.084*detail.r-.094*weathering;
                    extra=c*.041*rim;
                }
                else if(kind==3)
                {
                    c*=.46+.76*detail.a+.29*detail.b;
                    gloss=.33+.22*detail.a;
                    height=.00029*detail.a;
                }
                else if(kind==4)
                {
                    // Almond-shaped corneas live inside the eyelid loops.
                    // Soft limbal ring, turbid iris and a minute wet catchlight.
                    float2 xy=(i.uv-float2(.515,.56))*float2(2.62,.84);
                    float radial=length(xy);
                    float angular=detail.b*.09;
                    float iris=1-smoothstep(.482,.596,radial);
                    float pupil=1-smoothstep(.168,.247,radial);
                    float lid=smoothstep(.015,.34,i.uv.y)*(1-smoothstep(.61,1.,i.uv.y));
                    float3 sclera=float3(.43,.354,.287);
                    float3 irisTone=lerp(float3(.107,.124,.110),float3(.246,.263,.236),
                        saturate(.33+detail.r*.57+angular));
                    irisTone*=1-.54*smoothstep(.34,.55,radial);
                    c=lerp(sclera,irisTone,iris);
                    c=lerp(c,float3(.047,.046,.039),pupil);
                    c*=.52+.48*lid;
                    float2 shine=(xy-float2(-.136,.123))*float2(1,1.23);
                    extra=c*.087+float3(.26,.26,.23)*exp2(-dot(shine,shine)*239)*closeUp;
                    gloss=.60;
                    height=0;
                }
                else if(kind==5)
                {
                    // A recessed oral cavity bounded by the animated lips.
                    // The enamel is a partial, shadowed strip behind the lip.
                    float u=i.uv.x,t=i.uv.y;
                    float tooth=abs(frac(u*7.83+.41)-.5);
                    float edge=smoothstep(.02,.24,u)*(1-smoothstep(.76,.98,u));
                    float enamel=smoothstep(.58,.68,t+.026*sin(31*u)+.043*detail.a);
                    enamel*=(1-smoothstep(.87,.982,t))*edge*(1-.63*smoothstep(.34,.5,tooth));
                    c=lerp(float3(.014,.005,.006),float3(.198,.146,.094),enamel*.89);
                    c+=float3(.061,.012,.014)*edge*(1-smoothstep(.025,.25,t));
                    gloss=.167;
                    height=0;
                }
                else c*=.79+.41*detail.b;
                float3 dp=ddx(input.positionWS),dq=ddy(input.positionWS);
                float3 u=cross(dq,n),w=cross(n,dp);
                float det=dot(dp,u);
                float3 slope=(u*ddx(height)+w*ddy(height))*sign(det)/max(abs(det),.00000001);
                input.normalWS=normalize(n-clamp(slope,-.145,.145));
                InitializeBakedGIData(i,input);
                SurfaceData surface=(SurfaceData)0;
                float rain=saturate(_IbiWeather.y*.54+_IbiWeather.x*.21)*saturate(.55+.55*n.y);
                surface.albedo=c*(1-.12*rain);
                surface.occlusion=1;
                surface.smoothness=saturate(gloss+(.67-gloss)*rain);
                surface.metallic=0;
                surface.emission=extra+c*((kind==1||kind==6)?.148:(kind==2||shirt)?.087:.021);
                // Cold grazing light gives the silhouettes separation from
                // dark doorways without making their eyes glow in the dark.
                float backlight=saturate(.58+.67*n.y-.33*n.x);
                surface.emission+=float3(.032,.068,.078)*(_IbiWeather.z*rim*rim*backlight);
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
