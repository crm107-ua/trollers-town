Shader "TT/Retrato"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base", 2D) = "white" {}
        [MainColor] _BaseColor ("Base", Color) = (1,1,1,1)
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
            Name "Retrato"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex PortraitVertex
            #pragma fragment PortraitFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            float4 _IbiWeather;
            Varyings PortraitVertex(Attributes v, float4 tint:COLOR0, out float4 pigment:TEXCOORD8)
            {
                pigment=tint;
                return LitPassVertex(v);
            }
            half4 PortraitFragment(Varyings i,float4 pigment:TEXCOORD8):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                InputData input;
                InitializeInputData(i,half3(0,0,1),input);
                // One atlas per outfit, one material pass. The face atlas is
                // kept intact. Foreground eyes use their own corneal surface.
                float kind=round(_BaseColor.a*10);
                float tag=round(pigment.a*255);
                float3 n=normalize(input.normalWS);
                float3 v=normalize(input.viewDirectionWS);
                float rim=1-saturate(dot(n,v));
                float glow=0,gloss=.285,metal=0,relief=0;
                float3 extra=0;
                float3 c=SampleBaseMap(i.uv).rgb;
                float2 tileUV=frac(i.uv*4);
                float2 tu=floor(i.uv*4);
                float tile=tu.x+4*tu.y;
                float2 threadUV=tileUV*float2(196,158)*6.2831853;
                float2 rate=1-smoothstep(1.0,3.8,fwidth(threadUV));
                float weave=.48*rate.x*sin(threadUV.x+1.6*sin(threadUV.y*.17))+
                            .36*rate.y*cos(threadUV.y-.52*threadUV.x);
                float fold=sin(tileUV.x*49+tileUV.y*5+sin(28*tileUV.y));
                float grain=sin(425*tileUV.x+258*tileUV.y);
                float3 dp=ddx(input.positionWS),dq=ddy(input.positionWS);
                float3 lockAxis=dp*ddy(i.uv.x)-dq*ddx(i.uv.x);
                if(kind==4)
                {
                    if(tile==6 || tile==7 || tile==11){
                        c*=pigment.rgb;
                        c*=.98+.027*grain*rate.x;
                        glow=.097;
                        extra=c*float3(.091,.054,.031)*rim*rim;
                        gloss=.262;
                    }else if(tile==10){
                        float2 lens=(tileUV-.5)*float2(4.65,1.31);
                        float iris=1-smoothstep(.55,1.04,length(lens));
                        c=lerp(float3(.41,.36,.33),c,iris)*(.67-.37*lens.y);
                        extra=pow(saturate(1-length(lens+float2(.26,-.19))),13)*.43;
                        gloss=.45;
                    }else{
                        float strand=tile==8||tile==9?1:0;
                        float detail=lerp(weave,rate.x*sin(threadUV.x+fold),strand);
                        relief=detail*.000166+fold*.00028;
                        c*=.96+.152*detail+.062*fold;
                        extra=(.019+.026*strand)*rim*rim;
                        gloss=tile==15?.57:.209;
                    }
                }
                else if(kind==1)
                {
                    if(tile==4)
                    {
                        // Skin has softer transitions and a warm grazing angle.
                        float contact=saturate(pigment.r);
                        c*=lerp(float3(1,.74,.66),float3(1,.97,.94),contact);
                        c*=contact*(.99+.017*grain*rate.x);
                        gloss=.16+.096*contact;
                        glow=.103;
                        relief=.000028*grain*rate.x;
                        extra=c*float3(.142,.069,.045)*rim*rim;
                    }
                    else if(tile==8)
                    {
                        metal=.73;gloss=.64;
                    }
                    else
                    {
                        float textile=tile==12||tile==5||tile==13?1.32:1;
                        float denim=tile==5?1:0;
                        float leather=tile==10||tile==11?1:0;
                        float ao=pigment.r;
                        float crease=(.55+.45*sin(tileUV.y*21+tileUV.x*4))*fold;
                        c*=ao*(.99+.164*weave*textile+.054*crease);
                        relief=(weave*.000156*textile+crease*.00041)*(1-.55*leather);
                        float fibre=pow(rim,2.4)*(.055+.045*denim);
                        extra=c*.059+fibre*(.36+c*.82);
                        gloss=.168+leather*.26;
                    }
                }
                else if(kind==2)
                {
                    if(tag==1)
                    {
                        // The highlight follows the lock's UV direction. A
                        // second broad lobe breaks up the silhouette in shade.
                        float3 axis=lockAxis;
                        axis*=rsqrt(max(1e-21,dot(axis,axis)));
                        float3 h=normalize(v+float3(-.27,.82,.39));
                        float a=dot(axis,h);
                        float band=exp2(-17*(a+.19)*(a+.19));
                        float broad=exp2(-5.4*(a-.13)*(a-.13));
                        float strand=4360*i.uv.x+3.1*sin(6.72*i.uv.y+37*i.uv.x);
                        float streak=.49+.38*sin(strand)*rate.x+.13*cos(strand*1.63)*rate.x;
                        float lift=saturate(n.y*.5+.5);
                        c*=.82+.37*streak;
                        extra=(c+.041)*(.19*band+.17*broad+.44*rim*rim)*(.47+streak*.67)*lift;
                        relief=.000032*streak;
                        gloss=.127;
                    }
                    else if(tag==2)
                    {
                        float3 reflected=reflect(-v,n);
                        float horizon=smoothstep(-.13,.34,reflected.y);
                        float stripe=1-smoothstep(.02,.23,abs(reflected.x+.75*reflected.y+.24));
                        c*=.25;
                        extra=lerp(float3(.013,.009,.006),float3(.081,.115,.147),horizon)
                            +stripe*float3(.045,.054,.067)+rim*rim*.23;
                        gloss=.58;metal=.32;
                    }
                    else if(tag==3)
                    {
                        extra=c*(.152+rim*rim*.079);gloss=.225;
                    }
                    else gloss=.27;
                }
                else
                {
                    float2 p=(i.uv-.5)*4.76;
                    float dist=length(p);
                    float iris=1-smoothstep(.89,1.04,dist);
                    float pupil=1-smoothstep(.42,.51,dist);
                    float theta=atan2(p.y,p.x+.00001);
                    float rays=sin(33*theta+dist*5)*sin(21*theta-dist*4);
                    float grainI=.79+.17*rays+.08*cos(46*theta);
                    float3 sclera=lerp(float3(.318,.261,.219),float3(.146,.081,.072),smoothstep(1.3,2.46,dist));
                    float3 hazel=lerp(_BaseColor.rgb*grainI*1.35,float3(.016,.01,.009),smoothstep(.72,.94,dist));
                    float edge=saturate(pigment.r);
                    float shade=.32+.68*(1-smoothstep(.33,.965,edge));
                    c=lerp(sclera,hazel,iris);
                    c=lerp(c,float3(.004,.003,.004),pupil)*shade;
                    c=lerp(c,float3(.054,.019,.016),1-smoothstep(.015,.102,min(edge,1-edge)));
                    float2 glint=p-float2(-.34,.32)+.33*v.xy;
                    float lightSpot=1-smoothstep(.067,.16,length(glint));
                    float second=1-smoothstep(.016,.07,length(glint-float2(.36,.03)));
                    float sky=smoothstep(.15,.43,p.y)*(1-smoothstep(.43,.88,p.y));
                    extra=c*.21+(lightSpot*.59+second*.27+sky*.051)*float3(.88,.96,1)*iris;
                    gloss=.26;
                }
                float3 u=cross(dq,n),w=cross(n,dp);
                float det=dot(dp,u);
                float3 slope=(u*ddx(relief)+w*ddy(relief))*sign(det)/max(abs(det),.00000001);
                input.normalWS=normalize(n-clamp(slope,-.145,.145));
                InitializeBakedGIData(i,input);
                SurfaceData surface=(SurfaceData)0;
                float rain=saturate(_IbiWeather.y*.54+_IbiWeather.x*.21)*saturate(.55+.55*n.y);
                surface.albedo=c*(1-.12*rain);
                surface.occlusion=1;
                surface.smoothness=saturate(gloss+(.87-gloss)*rain);
                surface.metallic=metal;
                surface.emission=extra+c*glow;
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
