using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static TT.Studio;

namespace TT
{
    public sealed partial class Friday
    {
        VolumeProfile optics;
        Sierra sierra;
        Material streets, air, windowGlow;
        Light bounce;
        ShadowsMidtonesHighlights tones;
        DepthOfField focusPlane;
        Vignette falloff;
        Bloom halation;
        ColorAdjustments grade;
        Renderer airLayer;
        void Optics()
        {
            ClimateSetup();
            sierra=new Sierra(city,vapour);
            var lens=cam.GetUniversalAdditionalCameraData();
            cam.allowHDR=true;
            lens.renderPostProcessing=true;
            lens.requiresDepthTexture=true;
            lens.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            lens.antialiasingQuality=AntialiasingQuality.High;
#if UNITY_WEBGL && !UNITY_EDITOR
            lens.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
            // Keep the HUD at canvas resolution. Only the world resolution
            // reacts to sustained slow frames on the active browser tab.
            webPipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if(webPipeline!=null)webPipeline.renderScale=1f;
#endif
            var volume=Group(transform,"Luz y óptica").gameObject.AddComponent<Volume>();
            volume.isGlobal=true;volume.priority=22;
            volume.sharedProfile=optics=ScriptableObject.CreateInstance<VolumeProfile>();
            optics.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            grade=optics.Add<ColorAdjustments>();grade.contrast.Override(2.4f);grade.saturation.Override(-3.2f);
            // Lighten blue-grey shadows in the grading LUT while rolling off
            // lamp highlights. This reuses the existing colour grading pass.
            tones=optics.Add<ShadowsMidtonesHighlights>();
            tones.shadows.Override(new Vector4(1,.995f,.986f,.044f));
            tones.highlights.Override(new Vector4(1,.995f,.982f,-.065f));
            halation=optics.Add<Bloom>();halation.threshold.Override(.91f);halation.scatter.Override(.59f);
            halation.highQualityFiltering.Override(true);halation.intensity.Override(.16f);
            falloff=optics.Add<Vignette>();falloff.intensity.Override(.21f);falloff.smoothness.Override(.52f);
            var grain=optics.Add<FilmGrain>();grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(.041f);grain.response.Override(.81f);
            focusPlane=optics.Add<DepthOfField>();focusPlane.mode.Override(DepthOfFieldMode.Bokeh);
            focusPlane.focalLength.Override(66);focusPlane.aperture.Override(2.2f);
            focusPlane.bladeCount.Override(8);
#if UNITY_WEBGL && !UNITY_EDITOR
            halation.highQualityFiltering.Override(false);
            tones.shadows.Override(new Vector4(1,.995f,.99f,.062f));
            grade.contrast.Override(1.2f);
            grain.active=false;
            // The Gaussian URP pass is unavailable on GLES3. Keep the 3D
            // backdrop and skip that full-screen pass in the browser.
            focusPlane.mode.Override(DepthOfFieldMode.Off);
#endif
            sun.shadows=LightShadows.Soft;sun.shadowStrength=.846f;
            sun.shadowBias=.075f;sun.shadowNormalBias=.29f;
            if(city.pool!=null)foreach(var fixture in city.pool){
                if(!fixture)continue;
                fixture.color=new Color(1,.722f,.471f);
                fixture.intensity=6.9f;
                fixture.range=10.4f;
            }
            // Broad, dim bounce from the side of the view. No new shadow map.
            var diffuser=Group(cam.transform,"Luz reflejada",new Vector3(-1.43f,.74f,-.25f));
            diffuser.localRotation=Quaternion.Euler(12,21,0);
            bounce=diffuser.gameObject.AddComponent<Light>();
            bounce.type=LightType.Spot;bounce.shadows=LightShadows.None;
            bounce.spotAngle=103;bounce.innerSpotAngle=64;
            bounce.range=7.8f;bounce.enabled=false;
            // Keep the original artefact, renderers and colliders immutable outside Play.
            var painted=Resources.Load<Shader>("Patina");
            if(painted&&painted.isSupported)foreach(var mr in city.GetComponentsInChildren<MeshRenderer>()){
                var m=mr.sharedMaterial;
                if(!windowGlow && m && mr.name.EndsWith("[1]",System.StringComparison.Ordinal)
                   && m.HasProperty("_EmissionColor"))windowGlow=m;
                if(!m||m.name!="Fachadas"||!mr.name.EndsWith("[0]",System.StringComparison.Ordinal))continue;
                if(!streets){
                    streets=new Material(painted){name="Ibi · Fundición y piedra"};
                    streets.SetTexture("_BaseMap",m.GetTexture("_BaseMap"));
                    streets.SetTexture("_Grain",Resources.Load<Texture2D>("concrete_floor_worn_001"));
                }
                mr.sharedMaterial=streets;
            }
            var scattering=Resources.Load<Shader>("Bruma");
            if(scattering&&scattering.isSupported){
                var layer=GameObject.CreatePrimitive(PrimitiveType.Quad);
                layer.name="Aire de la Foia"; layer.transform.SetParent(cam.transform,false);
                layer.transform.localPosition=Vector3.forward;layer.transform.localScale=Vector3.one*10;
                if(layer.TryGetComponent<Collider>(out var quad)){quad.enabled=false;Destroy(quad);}
                airLayer=layer.GetComponent<Renderer>();
                airLayer.shadowCastingMode=ShadowCastingMode.Off;airLayer.receiveShadows=false;
                airLayer.sharedMaterial=air=new Material(scattering);
                air.SetTexture("_Ash",vapour);
            }
        }
        void ReleaseLens()
        {
            sierra?.Release();
            ClimateRelease();
            if(motes)Destroy(motes);
            if(streets)Destroy(streets);if(air)Destroy(air);
            if(!optics)return;
            foreach(var control in optics.components)Destroy(control);
            Destroy(optics);
        }
        Material motes;
        void Pollen()
        {
            var shader=Resources.Load<Shader>("Polen");
            if(!shader||!shader.isSupported)return;
            var t=Group(front,"Polen en contraluz",new Vector3(.6f,1.66f,-12.1f));
            var dust=t.gameObject.AddComponent<ParticleSystem>();
            dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=dust.main;
            main.duration=12;main.startLifetime=new ParticleSystem.MinMaxCurve(6,11);
            main.prewarm=true;main.loop=true;main.maxParticles=174;
            main.startSpeed=0;main.startSize=new ParticleSystem.MinMaxCurve(.003f,.019f);
            var emitter=dust.emission;emitter.rateOverTime=18;
            var zone=dust.shape;zone.shapeType=ParticleSystemShapeType.Box;zone.scale=new Vector3(6,3,7);
            var stream=dust.velocityOverLifetime;stream.enabled=true;
            stream.x=new ParticleSystem.MinMaxCurve(-.24f,-.044f);
            stream.y=new ParticleSystem.MinMaxCurve(-.058f,.069f);
            stream.z=new ParticleSystem.MinMaxCurve(-.046f,.06f);
            var drift=dust.noise;drift.enabled=true;drift.strength=.13f;drift.frequency=.7f;drift.scrollSpeed=.19f;
            var over=dust.colorOverLifetime;over.enabled=true;
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.73f,.23f),new GradientAlphaKey(.32f,.8f),new GradientAlphaKey(0,1)});
            over.color=gradient;
            var draw=dust.GetComponent<ParticleSystemRenderer>();
            draw.sharedMaterial=motes=new Material(shader);
            draw.shadowCastingMode=ShadowCastingMode.Off;
            dust.Play();
        }
        void LensMode()
        {
            OrientarLetras();
            bool portrait=n==null&&mode!=ScreenMode.Roster;
            focusPlane.active=portrait;
            falloff.intensity.value=portrait?.397f:.187f;
            halation.intensity.value=portrait?.185f:.117f;
            if(bounce && (n==null || mode==ScreenMode.Roster))bounce.enabled=false;
            if(airLayer)airLayer.enabled=mode!=ScreenMode.Roster;
            if(shower){
                if(live)shower.UnPause();
                else shower.Pause();
            }
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        UniversalRenderPipelineAsset webPipeline;
        float webSeconds;
        int webFrames;
        void WebResolution()
        {
            float dt=Time.unscaledDeltaTime;
            if(!live||!Application.isFocused||dt>.35f||webPipeline==null){webSeconds=0;webFrames=0;return;}
            webSeconds+=dt;webFrames++;
            if(webSeconds<5)return;
            float fps=webFrames/webSeconds;
            float scale=webPipeline.renderScale;
            if(fps<26&&scale>.72f)webPipeline.renderScale=Mathf.Max(.72f,scale-.14f);
            else if(fps>48&&scale<1)webPipeline.renderScale=Mathf.Min(1,scale+.14f);
            webSeconds=0;webFrames=0;
        }
#endif
        bool alteredLamps;
        void StreetLamps(float siege)
        {
            if(city.pool==null||(!alteredLamps && siege<=0))return;
            alteredLamps=siege>0;
            // Each fitting keeps its colour as the pool is reassigned nearby.
            // A few failing sodium lamps dim slowly, never strobe.
            foreach(var bulb in city.pool){
                if(!bulb)continue;
                var p=bulb.transform.position;
                float phase=.379f*p.x+.572f*p.z;
                float age=Mathf.Sin(phase);
                float dip=age>.36f?Rise(.54f,1,Mathf.Sin(weatherTime*1.14f+phase)):0;
                bulb.intensity=6.9f+siege*(.18f+.91f*age-3.85f*dip);
                bulb.color=Color.Lerp(new Color(1,.722f,.471f),
                    age<-.68f?new Color(.759f,.886f,1):new Color(1,.632f,.337f),siege);
            }
        }
        void Sky(float minutes)
        {
            #if UNITY_WEBGL && !UNITY_EDITOR
            WebResolution();
#endif
            WeatherStep(Time.deltaTime,ref minutes,out float low,out float darkness,out float dawn,out float altitude);
            float siege=coOp&&n!=null?Rise(.23f,.96f,darkness):0;
            float cloudDim=Rise(.18f,.95f,coverage);
            float amber=low*(1-darkness);
            float heading=-48+minutes*.24f;
            if(walk && minutes>660)heading=Mathf.LerpAngle(110.4f,-48,Rise(660,756,minutes));
            sun.transform.rotation=Quaternion.Euler(altitude,heading,0);
            Vector3 sunRay=-sun.transform.forward;
            sky.SetVector("_SunDir",sunRay);
            sky.SetFloat("_Night",darkness);sky.SetFloat("_Dawn",dawn);
            sky.SetFloat("_Evening",low);
            sky.SetVector("_Front",new Vector4(coverage,rain,soak,siege));

            var dayColor=Color.Lerp(new Color(1,.876f,.711f),new Color(1,.583f,.32f),amber);
            dayColor=Color.Lerp(dayColor,new Color(1,.703f,.601f),dawn);
            dayColor=Color.Lerp(dayColor,new Color(.87f,.9f,.996f),cloudDim*.85f);
            sun.color=Color.Lerp(dayColor,new Color(.543f,.685f,1),darkness);
            sun.intensity=Mathf.Lerp(Mathf.Lerp(2.48f,1.79f,Mathf.Max(low,dawn)),.438f,darkness)*(1-.78f*cloudDim);
            if(siege>0){
                sun.color=Color.Lerp(sun.color,new Color(.537f,.807f,.918f),siege);
                sun.intensity+=siege*(.124f+.108f*cloudDim);
            }
            sun.shadowStrength=Mathf.Lerp(.845f,.767f,darkness)-.44f*cloudDim;
            Color zenith=Color.Lerp(new Color(.681f,.749f,.858f),new Color(.635f,.694f,.757f),cloudDim);
            Color horizon=Color.Lerp(new Color(.55f,.561f,.584f),new Color(.595f,.601f,.617f),cloudDim);
            horizon=Color.Lerp(horizon,new Color(.672f,.446f,.357f),amber*(1-cloudDim)*.66f);
            RenderSettings.ambientSkyColor=Color.Lerp(zenith,new Color(.252f,.304f,.433f),darkness);
            RenderSettings.ambientEquatorColor=Color.Lerp(horizon,new Color(.213f,.237f,.307f),darkness);
            RenderSettings.ambientGroundColor=Color.Lerp(new Color(.422f,.368f,.322f),new Color(.121f,.132f,.167f),darkness);
            var mist=Color.Lerp(new Color(.856f,.797f,.698f),new Color(.955f,.653f,.451f),amber);
            mist=Color.Lerp(mist,new Color(.581f,.639f,.719f),cloudDim);
            RenderSettings.fogColor=Color.Lerp(mist,new Color(.13f,.181f,.28f),darkness);
            if(siege>0){
                RenderSettings.ambientSkyColor=Color.Lerp(RenderSettings.ambientSkyColor,new Color(.225f,.342f,.408f),siege);
                RenderSettings.ambientEquatorColor=Color.Lerp(RenderSettings.ambientEquatorColor,new Color(.244f,.268f,.294f),siege);
                RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,new Color(.168f,.254f,.273f),siege);
            }
            float density=Mathf.Lerp(.0036f,.008f,darkness)+rain*.0081f+siege*.0072f;
            RenderSettings.fogDensity=(n!=null && n.drift>=60)?.024f:density;
            grade.postExposure.Override(Mathf.Lerp(n==null?-.092f:.085f,.393f,darkness)+cloudDim*.25f);
            tones.highlights.value=new Vector4(1,.995f,.982f,Mathf.Lerp(-.065f,-.153f,darkness));
            if(bounce){
                bounce.enabled=n!=null && (third||encounter!=null) && mode!=ScreenMode.Roster;
                bounce.intensity=Mathf.Lerp(4.21f,2.1f+siege*.96f,darkness)*(third?1f:.46f+siege*.19f);
                bounce.color=Color.Lerp(new Color(1,.943f,.869f),new Color(.77f,.842f,1),darkness);
            }
            if(n==null && keyLight && edgeLight){
                keyLight.intensity=4.83f;
                edgeLight.intensity=6.49f;
            }
            if(air){
                var v=cam.WorldToViewportPoint(cam.transform.position+sunRay*60);
                float disc=Mathf.Clamp01(v.z*.022f)*(1-darkness)*(1-cloudDim);
                air.SetVector("_Source",new Vector4(v.x,v.y,disc,cam.aspect));
                air.SetFloat("_Twilight",darkness);
                air.SetVector("_HordeFog",new Vector4(siege,player?player.position.y:0,weatherTime,0));
            }
            breeze?.Tick(Time.deltaTime,cam.transform.position,darkness);
            bool lit=minutes>=120&&minutes<636&&(n==null||n.decree!=3);
            town.LightUp(lit,darkness,cam.transform.position);
            StreetLamps(siege);
            if(windowGlow && lit){
                float warm=.67f+.48f*darkness;
                windowGlow.SetColor("_EmissionColor",new Color(warm,warm*.872f,warm*.712f,1));
            }
            WeatherScene(darkness);
            sierra?.Frame(cam.transform.position,sunRay,sun.color,sun.intensity,Mathf.Max(amber,dawn));
        }
    }
}
