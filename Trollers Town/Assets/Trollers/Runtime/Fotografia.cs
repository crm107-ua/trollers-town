using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static TT.Studio;

namespace TT
{
    public sealed partial class Friday
    {
        VolumeProfile optics;
        Material streets, air;
        DepthOfField focusPlane;
        Vignette falloff;
        Bloom halation;
        ColorAdjustments grade;
        Renderer airLayer;
        void Optics()
        {
            ClimateSetup();
            var lens=cam.GetUniversalAdditionalCameraData();
            cam.allowHDR=true;
            lens.renderPostProcessing=true;
            lens.requiresDepthTexture=true;
            lens.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            lens.antialiasingQuality=AntialiasingQuality.High;
#if UNITY_WEBGL && !UNITY_EDITOR
            lens.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
#endif
            var volume=Group(transform,"Luz y óptica").gameObject.AddComponent<Volume>();
            volume.isGlobal=true;volume.priority=22;
            volume.sharedProfile=optics=ScriptableObject.CreateInstance<VolumeProfile>();
            optics.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            grade=optics.Add<ColorAdjustments>();grade.contrast.Override(6);grade.saturation.Override(-9);
            halation=optics.Add<Bloom>();halation.threshold.Override(.91f);halation.scatter.Override(.59f);
            halation.highQualityFiltering.Override(true);halation.intensity.Override(.16f);
            falloff=optics.Add<Vignette>();falloff.intensity.Override(.27f);falloff.smoothness.Override(.52f);
            var grain=optics.Add<FilmGrain>();grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(.135f);grain.response.Override(.85f);
            focusPlane=optics.Add<DepthOfField>();focusPlane.mode.Override(DepthOfFieldMode.Bokeh);
            focusPlane.focalLength.Override(66);focusPlane.aperture.Override(2.2f);
            focusPlane.bladeCount.Override(8);
#if UNITY_WEBGL && !UNITY_EDITOR
            halation.highQualityFiltering.Override(false);
            grain.active=false;
            // The Gaussian URP pass is unavailable on GLES3. Keep the 3D
            // backdrop and skip that full-screen pass in the browser.
            focusPlane.mode.Override(DepthOfFieldMode.Off);
#endif
            sun.shadows=LightShadows.Soft;sun.shadowStrength=.91f;
            sun.shadowBias=.075f;sun.shadowNormalBias=.29f;
            // Keep the original artefact, renderers and colliders immutable outside Play.
            var painted=Resources.Load<Shader>("Patina");
            if(painted&&painted.isSupported)foreach(var mr in city.GetComponentsInChildren<MeshRenderer>()){
                var m=mr.sharedMaterial;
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
            }
        }
        void ReleaseLens()
        {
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
            bool portrait=n==null&&mode!=ScreenMode.Roster;
            focusPlane.active=portrait;
            falloff.intensity.value=portrait?.40f:.235f;
            halation.intensity.value=portrait?.24f:.148f;
            if(airLayer)airLayer.enabled=mode!=ScreenMode.Roster;
            if(shower){
                if(live)shower.UnPause();
                else shower.Pause();
            }
        }
        void Sky(float minutes)
        {
            WeatherStep(Time.deltaTime,ref minutes,out float low,out float darkness,out float dawn,out float altitude);
            float cloudDim=Rise(.18f,.95f,coverage);
            float amber=low*(1-darkness);
            float heading=-48+minutes*.24f;
            if(walk && minutes>660)heading=Mathf.LerpAngle(110.4f,-48,Rise(660,756,minutes));
            sun.transform.rotation=Quaternion.Euler(altitude,heading,0);
            Vector3 sunRay=-sun.transform.forward;
            sky.SetVector("_SunDir",sunRay);
            sky.SetFloat("_Night",darkness);sky.SetFloat("_Dawn",dawn);
            sky.SetFloat("_Evening",low);
            sky.SetVector("_Front",new Vector4(coverage,rain,soak,0));

            var dayColor=Color.Lerp(new Color(1,.876f,.711f),new Color(1,.583f,.32f),amber);
            dayColor=Color.Lerp(dayColor,new Color(1,.703f,.601f),dawn);
            dayColor=Color.Lerp(dayColor,new Color(.87f,.9f,.996f),cloudDim*.85f);
            sun.color=Color.Lerp(dayColor,new Color(.543f,.685f,1),darkness);
            sun.intensity=Mathf.Lerp(Mathf.Lerp(2.74f,1.93f,Mathf.Max(low,dawn)),.48f,darkness)*(1-.81f*cloudDim);
            sun.shadowStrength=.91f-.52f*cloudDim;
            Color zenith=Color.Lerp(new Color(.615f,.703f,.827f),new Color(.601f,.675f,.739f),cloudDim);
            Color horizon=Color.Lerp(new Color(.465f,.485f,.525f),new Color(.557f,.557f,.56f),cloudDim);
            horizon=Color.Lerp(horizon,new Color(.672f,.446f,.357f),amber*(1-cloudDim)*.66f);
            RenderSettings.ambientSkyColor=Color.Lerp(zenith,new Color(.232f,.297f,.44f),darkness);
            RenderSettings.ambientEquatorColor=Color.Lerp(horizon,new Color(.183f,.208f,.294f),darkness);
            RenderSettings.ambientGroundColor=Color.Lerp(new Color(.366f,.305f,.255f),new Color(.089f,.104f,.145f),darkness);
            var mist=Color.Lerp(new Color(.856f,.797f,.698f),new Color(.955f,.653f,.451f),amber);
            mist=Color.Lerp(mist,new Color(.581f,.639f,.719f),cloudDim);
            RenderSettings.fogColor=Color.Lerp(mist,new Color(.13f,.181f,.28f),darkness);
            float density=Mathf.Lerp(.0036f,.008f,darkness)+rain*.0081f;
            RenderSettings.fogDensity=(n!=null && n.drift>=60)?.024f:density;
            grade.postExposure.Override(Mathf.Lerp(n==null?-.035f:.015f,.64f,darkness)+cloudDim*.26f);
            if(air){
                var v=cam.WorldToViewportPoint(cam.transform.position+sunRay*60);
                float disc=Mathf.Clamp01(v.z*.022f)*(1-darkness)*(1-cloudDim);
                air.SetVector("_Source",new Vector4(v.x,v.y,disc,cam.aspect));
                air.SetFloat("_Twilight",darkness);
            }
            breeze?.Tick(Time.deltaTime,cam.transform.position,effectsVol,darkness);
            town.LightUp(minutes>=120&&minutes<636&&(n==null||n.decree!=3),darkness,cam.transform.position);
            WeatherScene(darkness);
        }
    }
}
