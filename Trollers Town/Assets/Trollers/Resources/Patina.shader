Shader "TT/Pátina"
{
    Properties
    {
        [MainTexture] _BaseMap("Atlas",2D)="white"{}
        _Grain("Piedra",2D)="white"{}
        [MainColor] _BaseColor("Color", Color)=(1,1,1,1)
        _Smoothness("Pulido",Range(0,1))=.2
        _Surface("Superficie",Float)=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
        TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
        float4 _IbiWeather;
        int chip(float2 uv){int2 c=(int2)floor(uv*float2(8,16));return c.x+8*c.y;}
        // The large mesh also carries the park hedges. Keep them when switching the crowns to leaf clusters.
        void canopy(float3 p,float2 uv)
        {
            int k=chip(uv);
            // La hilera de la Palla se reconstruye desde sus nuevos pies.
            // Retirar los viejos troncos y copas del lote lejano.
            if(p.x>-13 && p.x<16 && p.z>-36 && p.z<21 &&
                (k==39||k==32||k==33||k==34||k==37||k==38))discard;
            if(k==39&&distance(p.xz,float2(2.56,-27.91))<5.8&&distance(p,_WorldSpaceCameraPos)<54)discard;
            if(k==32||k==33||k==34||k==37||k==38){
                float2 park=p.xz-float2(-846,548);
                if(p.y< -38.9 && dot(park,park)<1024)return;
                float r=distance(p,_WorldSpaceCameraPos);
                float speck=frac(52.982*frac(dot(floor(p.xz*32)+floor(p.y*27),float2(.06711,.005837))));
                clip(r-52-speck*9);
            }
        }
        struct AuxIn {float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0;};
        struct AuxOut {float4 p:SV_POSITION; float3 w:TEXCOORD0; float2 uv:TEXCOORD1; half3 n:TEXCOORD2;};
        AuxOut projectAux(AuxIn v){
            AuxOut o;
            o.w=TransformObjectToWorld(v.p.xyz);o.n=TransformObjectToWorldNormal(v.n);
            o.uv=v.uv;o.p=TransformWorldToHClip(o.w);return o;
        }
        half4 depthAux(AuxOut i):SV_Target {canopy(i.w,i.uv);return i.p.z;}
        half4 normalAux(AuxOut i):SV_Target {canopy(i.w,i.uv);return half4(normalize(i.n),0);}
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex LitPassVertex
            #pragma fragment lit
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            half4 lit(Varyings i):SV_Target
            {
                float3 w=i.positionWS;
                canopy(w,i.uv);
                InputData input;
                InitializeInputData(i,half3(0,0,1),input);
                float3 n=input.normalWS;
                float3 c=SampleBaseMap(i.uv).rgb;
                int k=chip(i.uv);
                float2 plane=abs(n.y)>.65?w.xz:float2(abs(n.z)>abs(n.x)?w.x:w.z,w.y);
                bool metal=k>=24&&k<=31;
                bool wood=k==39||k==9||k==10||k==56||k==57;
                // Project the existing mineral grain in metres, including the
                // ends of benches and the horizontal faces of castings.
                float2 p=plane*(wood?float2(2.27,.23):float2(.51,.51));
                float a=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p).r;
                float b=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,plane*.082).g;
                float2 fw=fwidth(plane);
                float close=1-smoothstep(.008,.047,max(fw.x,fw.y));
                float local=clamp((a-b)*1.48,-.52,.52);
                float cavity=saturate(-local*2.35);
                float patina=smoothstep(.09,.38,local);
                float fibre=0;
                if(wood){
                    // Filter the narrow grain before it reaches subpixel size.
                    float phase=plane.x*214+13*a+9*b;
                    fibre=sin(phase)*(1-smoothstep(.8,3.15,214*fw.x));
                }
                float grain=.86+.44*b+local*(metal?.36:.68)+.12*fibre;
                float3 baseTone=c;
                c*=grain;
                if(metal){
                    float3 oxide=lerp(float3(.061,.030,.018),float3(.194,.089,.041),b);
                    c=lerp(c,oxide,.59*patina);
                    // Broad cool edge on dark lacquered iron under the sky.
                    float rim=1-saturate(dot(n,input.viewDirectionWS));
                    c+=float3(.033,.038,.045)*rim*rim*(1-.74*patina);
                }
                // A surface gradient in world space avoids any dependency
                // on mesh tangents and remains stable on rotated furniture.
                float h=local*(metal?.00053:wood?.0014:.0021)+fibre*.00039;
                float3 dx=ddx(w),dy=ddy(w);
                float3 u=cross(dy,n),v=cross(n,dx);
                float det=dot(dx,u);
                float3 grad=(u*ddx(h)+v*ddy(h))*sign(det)/max(abs(det),.0000002);
                input.normalWS=normalize(n-close*clamp(grad,-.29,.29));
                float rain=_IbiWeather.y*(.18+.82*saturate(n.y));
                c*=1-rain*(metal?.11:.26);
                SurfaceData s=(SurfaceData)0;
                s.albedo=max(c,baseTone*.34);
                s.alpha=1;s.occlusion=1-.31*cavity*close;s.normalTS=half3(0,0,1);
                s.metallic=metal?.49*(1-.69*patina):.02;
                float finish=metal?.50-.24*patina:wood?.29:.21;
                s.smoothness=saturate(lerp(finish+.066*local-.092*cavity,.64,rain));
                InitializeBakedGIData(i,input);
                half3 col=UniversalFragmentPBR(input,s,false,true,false,false,true,false,true).rgb;
                return half4(ClampExposed(input.preExposureMultiplier*BlendDistanceFog(col,i.positionCS)),1);
            }
            ENDHLSL
        }
        Pass {
            Tags {"LightMode"="DepthOnly"}
            ColorMask R
            HLSLPROGRAM
            #pragma vertex projectAux
            #pragma fragment depthAux
            ENDHLSL
        }
        Pass {
            Tags {"LightMode"="DepthNormalsOnly"}
            HLSLPROGRAM
            #pragma vertex projectAux
            #pragma fragment normalAux
            ENDHLSL
        }
        Pass {
            Tags {"LightMode"="ShadowCaster"}
            ColorMask 0
            Offset 1,1
            HLSLPROGRAM
            #pragma vertex projectAux
            #pragma fragment depthAux
            ENDHLSL
        }
    }
}
