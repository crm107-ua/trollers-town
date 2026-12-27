using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace TT
{
    /// <summary>
    /// Fuente única de estado ambiental. El render existente de Friday usa los
    /// valores expuestos aquí, mientras que este componente mantiene el reloj,
    /// las transiciones, la predicción y los efectos que no dependen de una
    /// escena concreta.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class EnvironmentManager : MonoBehaviour
    {
        public enum WeatherPreset
        {
            Clear,
            Cloudy,
            LightRain,
            Thunderstorm,
            DenseFog,
            GoldenHour,
            ClearNight,
            ColdDawn,
            Calima,
            LightSnow
        }

        public enum PipelineKind { BuiltIn, URP, HDRP }

        [Serializable]
        struct WeatherProfile
        {
            public float cloud, rain, fog, wind, humidity, temperature, wetness, particles;
            public bool storm;
            public WeatherProfile(float cloud, float rain, float fog, float wind,
                float humidity, float temperature, float wetness, float particles, bool storm = false)
            {
                this.cloud = cloud; this.rain = rain; this.fog = fog; this.wind = wind;
                this.humidity = humidity; this.temperature = temperature;
                this.wetness = wetness; this.particles = particles; this.storm = storm;
            }
        }

        public static EnvironmentManager Instance { get; private set; }

        [Header("Reloj ambiental")]
        [Tooltip("Minutos de juego que transcurren por cada segundo real. 1.0 equivale a una hora de juego por minuto real.")]
        [Min(0.01f)] public float gameMinutesPerRealSecond = 1f;
        [Tooltip("Hora inicial si no existe un estado guardado.")]
        [Range(0, 1439)] public float defaultGameMinutes = 8.5f * 60f;
        [Tooltip("El reloj solo avanza cuando Friday está en una partida activa.")]
        public bool pauseClockOutsidePlay = true;

        [Header("Transiciones de clima")]
        [Range(30, 120)] public float minimumTransitionSeconds = 30f;
        [Range(30, 120)] public float maximumTransitionSeconds = 120f;
        [Tooltip("Tiempo entre decisiones automáticas de clima.")]
        [Range(60, 600)] public float predictionIntervalSeconds = 180f;
        public bool automaticWeather = true;

        [Header("Calidad adaptativa")]
        [Tooltip("Si los FPS sostenidos bajan de este valor se reduce la carga ambiental.")]
        [Range(20, 60)] public float lowFpsThreshold = 45f;
        [Tooltip("Por encima de este valor se recupera la calidad ambiental.")]
        [Range(45, 120)] public float highFpsThreshold = 60f;
        public bool adaptiveQuality = true;

        public WeatherPreset CurrentWeather { get; private set; } = WeatherPreset.Clear;
        public WeatherPreset TargetWeather { get; private set; } = WeatherPreset.Clear;
        public float WeatherBlend { get; private set; } = 1f;
        public float GameMinutes { get; private set; }
        public float CloudCoverage { get; private set; } = .12f;
        public float RainIntensity { get; private set; }
        public float FogDensity { get; private set; } = .0036f;
        public float WindStrength { get; private set; } = .22f;
        public float Humidity { get; private set; } = .48f;
        public float TemperatureC { get; private set; } = 22f;
        public float Wetness { get; private set; }
        public float ParticleIntensity { get; private set; }
        public float WindAngle { get; private set; } = .35f;
        public float CloudOffset { get; private set; }
        public float QualityScale { get; private set; } = 1f;
        public float CurrentFps { get; private set; } = 60f;
        public bool IsStorm => Profile(CurrentWeather).storm || Profile(TargetWeather).storm;
        public bool IsNight => DarknessAt(GameMinutes) > .35f;
        public float Darkness => DarknessAt(GameMinutes);
        public float Dawn => DawnAmount(GameMinutes);
        public float Twilight => TwilightAmount(GameMinutes);
        public float SunAltitude => SolarAltitude(GameMinutes);
        public PipelineKind Pipeline { get; private set; }
        public Transform FollowTarget { get; private set; }
        public bool IsActive { get; private set; }

        public event Action<WeatherPreset> OnWeatherChanged;
        public event Action<float> OnTimeChanged;
        public event Action OnStormStarted;
        public event Action<float> OnQualityChanged;

        const string MinutesKey = "tt_environment_minutes";
        const string WeatherKey = "tt_environment_weather";
        const string AutomaticKey = "tt_environment_automatic";
        const string QualityKey = "tt_environment_quality";
        float transitionElapsed, transitionDuration, predictionTimer, stateTimer, qualityTimer, saveTimer;
        float fpsTime, fpsFrames;
        bool configured, stormLatched, debugOpen;
        WeatherProfile from, to;
        ParticleSystem ambientParticles;
        ParticleSystemRenderer ambientRenderer;
        WindZone windZone;
        AudioSource windAudio, thunderAudio;
        AudioClip windClip, thunderClip;
        Transform fxRoot;
        float audioGain = .67f;
        float baseShadowDistance;

        public static EnvironmentManager Ensure()
        {
            if (Instance) return Instance;
            var existing = FindFirstObjectByType<EnvironmentManager>();
            if (existing) { Instance = existing; return existing; }
            var go = new GameObject("Environment Manager · Ibi");
            return go.AddComponent<EnvironmentManager>();
        }

        void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Pipeline = DetectPipeline();
            GameMinutes = PlayerPrefs.HasKey(MinutesKey)
                ? Mathf.Repeat(PlayerPrefs.GetFloat(MinutesKey), 1440f) : defaultGameMinutes;
            bool savedWeather = PlayerPrefs.HasKey(WeatherKey);
            CurrentWeather = savedWeather
                ? (WeatherPreset)Mathf.Clamp(PlayerPrefs.GetInt(WeatherKey), 0, Enum.GetValues(typeof(WeatherPreset)).Length - 1)
                : WeatherPreset.Clear;
            TargetWeather = CurrentWeather;
            automaticWeather = PlayerPrefs.GetInt(AutomaticKey, 1) != 0;
            QualityScale = PlayerPrefs.GetFloat(QualityKey, 1f);
            from = to = Profile(CurrentWeather);
            ApplyState(1f);
            baseShadowDistance = QualitySettings.shadowDistance;
            BuildEffects();
        }

        public void Configure(Transform follow = null)
        {
            FollowTarget = follow;
            configured = true;
        }

        public void SetFollowTarget(Transform target) => FollowTarget = target;
        public void SetActive(bool active) => IsActive = active;
        public void SetAudioGain(float gain) => audioGain = Mathf.Clamp01(gain);

        public void SetTimeOfDay(float minutes, bool save = true)
        {
            GameMinutes = Mathf.Repeat(minutes, 1440f);
            OnTimeChanged?.Invoke(GameMinutes);
            if (save) SaveState();
        }

        public void SetAutomaticWeather(bool automatic = true)
        {
            automaticWeather = automatic;
            if (automatic) predictionTimer = 0;
            PlayerPrefs.SetInt(AutomaticKey, automatic ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void RequestWeather(WeatherPreset preset, bool smooth = true)
        {
            preset = (WeatherPreset)Mathf.Clamp((int)preset, 0, 9);
            SetAutomaticWeather(false);
            TargetWeather = preset;
            from = BlendProfiles(from, to, Mathf.SmoothStep(0, 1, WeatherBlend));
            to = Profile(preset);
            transitionElapsed = 0;
            transitionDuration = smooth
                ? UnityEngine.Random.Range(Mathf.Min(minimumTransitionSeconds, maximumTransitionSeconds),
                    Mathf.Max(minimumTransitionSeconds, maximumTransitionSeconds)) : 0;
            WeatherBlend = transitionDuration <= 0 ? 1f : 0f;
            if (transitionDuration <= 0) { CurrentWeather = preset; from = to; ApplyState(1); }
            OnWeatherChanged?.Invoke(preset);
            if (Profile(preset).storm && !stormLatched) { stormLatched = true; OnStormStarted?.Invoke(); PlayThunder(); }
            if (!Profile(preset).storm) stormLatched = false;
        }

        public void ForceStorm() => RequestWeather(WeatherPreset.Thunderstorm, true);
        public void ForceClear() => RequestWeather(WeatherPreset.Clear, true);
        public void ForceNight() => SetTimeOfDay(23f * 60f);
        public void ForceDawn() => SetTimeOfDay(6.5f * 60f);

        public string WeatherLabel(WeatherPreset preset)
        {
            switch (preset)
            {
                case WeatherPreset.Cloudy: return "Nublado";
                case WeatherPreset.LightRain: return "Lluvia ligera";
                case WeatherPreset.Thunderstorm: return "Tormenta eléctrica";
                case WeatherPreset.DenseFog: return "Niebla densa";
                case WeatherPreset.GoldenHour: return "Atardecer dorado";
                case WeatherPreset.ClearNight: return "Noche despejada";
                case WeatherPreset.ColdDawn: return "Amanecer frío";
                case WeatherPreset.Calima: return "Calima / calor extremo";
                case WeatherPreset.LightSnow: return "Nieve ligera";
                default: return "Despejado";
            }
        }

        void Update()
        {
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0, .25f);
            if (Keyboard.current != null && Keyboard.current[Key.F1].wasPressedThisFrame) debugOpen = !debugOpen;
            if (IsActive || !pauseClockOutsidePlay) GameMinutes = Mathf.Repeat(GameMinutes + dt * gameMinutesPerRealSecond, 1440f);
            stateTimer += dt;
            predictionTimer += dt;
            qualityTimer += dt;
            saveTimer += dt;
            CloudOffset = Mathf.Repeat(CloudOffset + dt * (.005f + WindStrength * .014f), 1f);
            WindAngle = Mathf.Repeat(WindAngle + dt * (.02f + WindStrength * .04f), Mathf.PI * 2f);
            if (stateTimer >= .1f)
            {
                float step = stateTimer; stateTimer = 0;
                UpdateClimate(step);
                OnTimeChanged?.Invoke(GameMinutes);
            }
            if (qualityTimer >= .5f)
            {
                float step = qualityTimer; qualityTimer = 0;
                UpdateQuality(step);
            }
            UpdateEffects(dt);
            if (saveTimer >= 5f) { saveTimer = 0; SaveState(); }
        }

        void UpdateClimate(float dt)
        {
            if (automaticWeather && predictionTimer >= predictionIntervalSeconds)
            {
                predictionTimer = 0;
                RequestAutomaticWeather();
            }
            if (transitionDuration > 0 && WeatherBlend < 1)
            {
                transitionElapsed += dt;
                WeatherBlend = Mathf.Clamp01(transitionElapsed / transitionDuration);
                float eased = Mathf.SmoothStep(0, 1, WeatherBlend);
                ApplyState(eased);
                if (WeatherBlend >= .999f)
                {
                    CurrentWeather = TargetWeather;
                    from = to;
                    WeatherBlend = 1;
                }
            }
            else ApplyState(1);
        }

        void RequestAutomaticWeather()
        {
            float hour = GameMinutes / 60f;
            float roll = UnityEngine.Random.value;
            WeatherPreset next;
            if (hour >= 5 && hour < 8 && roll < .24f) next = WeatherPreset.DenseFog;
            else if (hour >= 15 && hour < 21 && roll < .22f) next = WeatherPreset.Thunderstorm;
            else if (hour >= 15 && hour < 21 && roll < .48f) next = WeatherPreset.Cloudy;
            else if (hour < 9 && roll < .14f) next = WeatherPreset.ColdDawn;
            else if (roll < .58f) next = WeatherPreset.Clear;
            else if (roll < .80f) next = WeatherPreset.Cloudy;
            else if (roll < .94f) next = WeatherPreset.LightRain;
            else next = WeatherPreset.Calima;
            if (next != TargetWeather) RequestWeatherInternal(next);
        }

        void RequestWeatherInternal(WeatherPreset preset)
        {
            TargetWeather = preset;
            from = BlendProfiles(from, to, Mathf.SmoothStep(0, 1, WeatherBlend));
            to = Profile(preset);
            transitionElapsed = 0;
            transitionDuration = UnityEngine.Random.Range(Mathf.Min(minimumTransitionSeconds, maximumTransitionSeconds),
                Mathf.Max(minimumTransitionSeconds, maximumTransitionSeconds));
            WeatherBlend = 0;
            OnWeatherChanged?.Invoke(preset);
            bool storm = Profile(preset).storm;
            if (storm && !stormLatched) { stormLatched = true; OnStormStarted?.Invoke(); PlayThunder(); }
            if (!storm) stormLatched = false;
        }

        void ApplyState(float blend)
        {
            var p = BlendProfiles(from, to, blend);
            float morning = Mathf.InverseLerp(4.5f, 8f, GameMinutes / 60f);
            float night = DarknessAt(GameMinutes);
            CloudCoverage = Mathf.Clamp01(p.cloud + (p.fog > .5f ? .08f : 0));
            RainIntensity = Mathf.Clamp01(p.rain);
            FogDensity = Mathf.Lerp(.0036f, .028f, Mathf.Clamp01(p.fog + morning * .18f));
            WindStrength = Mathf.Clamp01(p.wind + (p.storm ? .18f : 0));
            Humidity = Mathf.Clamp01(p.humidity);
            TemperatureC = p.temperature;
            Wetness = Mathf.Clamp01(Mathf.Max(p.wetness, RainIntensity * .92f));
            ParticleIntensity = Mathf.Clamp01(p.particles);
            if (p.storm && RainIntensity > .12f && UnityEngine.Random.value < .004f) PlayThunder();
            if (ambientParticles)
            {
                var emission = ambientParticles.emission;
                bool snow = TargetWeather == WeatherPreset.LightSnow && WeatherBlend > .5f;
                emission.rateOverTime = (snow ? 70f : 24f) * ParticleIntensity * QualityScale;
                var main = ambientParticles.main;
                main.startColor = snow
                    ? new Color(.83f,.91f,1f,.68f) : new Color(.86f,.73f,.48f,.30f);
            }
            UpdateSunVisuals(night);
        }

        void UpdateSunVisuals(float night)
        {
            if (!configured) return;
            if (windZone) { windZone.windMain = .05f + WindStrength * .55f; windZone.windTurbulence = .03f + WindStrength * .32f; }
        }

        void UpdateEffects(float dt)
        {
            if (ambientParticles)
            {
                var pos = FollowTarget ? FollowTarget.position : transform.position;
                ambientParticles.transform.position = pos + Vector3.up * 8f;
                ambientParticles.transform.rotation = Quaternion.Euler(0, WindAngle * Mathf.Rad2Deg, 0);
                ambientParticles.gameObject.SetActive(ParticleIntensity > .01f && (TargetWeather == WeatherPreset.LightSnow || TargetWeather == WeatherPreset.Calima));
            }
            if (windAudio)
            {
                windAudio.volume = audioGain * Mathf.Lerp(.02f, .24f, WindStrength) * (IsActive ? 1 : 0);
                windAudio.pitch = .86f + WindStrength * .28f;
                if (windAudio.volume > .001f && !windAudio.isPlaying) windAudio.Play();
                if (windAudio.volume <= .001f && windAudio.isPlaying) windAudio.Stop();
            }
        }

        void UpdateQuality(float dt)
        {
            if (!adaptiveQuality) return;
            fpsTime += dt; fpsFrames += 1;
            CurrentFps = 1f / Mathf.Max(.001f, Time.unscaledDeltaTime);
            if (fpsTime < .5f) return;
            float average = fpsFrames / fpsTime;
            fpsTime = fpsFrames = 0;
            float before = QualityScale;
            if (average < lowFpsThreshold) QualityScale = Mathf.MoveTowards(QualityScale, .72f, .08f);
            else if (average > highFpsThreshold) QualityScale = Mathf.MoveTowards(QualityScale, 1f, .04f);
            if (Mathf.Abs(before - QualityScale) > .001f)
            {
                if (baseShadowDistance > 0) QualitySettings.shadowDistance = baseShadowDistance * QualityScale;
                OnQualityChanged?.Invoke(QualityScale);
            }
        }

        void BuildEffects()
        {
            fxRoot = new GameObject("Environment FX · viento, nieve y calima").transform;
            fxRoot.SetParent(transform, false);
            windZone = fxRoot.gameObject.AddComponent<WindZone>();
            windZone.mode = WindZoneMode.Directional;
            windZone.windMain = .12f; windZone.windTurbulence = .08f; windZone.windPulseMagnitude = .05f; windZone.windPulseFrequency = .13f;
            var go = new GameObject("Partículas ambientales · nieve y calima");
            go.transform.SetParent(fxRoot, false);
            ambientParticles = go.AddComponent<ParticleSystem>();
            var main = ambientParticles.main;
            main.loop = true; main.playOnAwake = false; main.maxParticles = 700; main.startLifetime = new ParticleSystem.MinMaxCurve(4, 9);
            main.startSpeed = new ParticleSystem.MinMaxCurve(.05f, .35f); main.startSize = new ParticleSystem.MinMaxCurve(.012f, .042f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var shape = ambientParticles.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = 34; shape.radiusThickness = 1;
            var emission = ambientParticles.emission; emission.rateOverTime = 0;
            var noise = ambientParticles.noise; noise.enabled = true; noise.strength = .22f; noise.frequency = .32f; noise.scrollSpeed = .12f;
            ambientRenderer = go.GetComponent<ParticleSystemRenderer>();
            ambientRenderer.renderMode = ParticleSystemRenderMode.Billboard;
            ambientRenderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default"));
            ambientParticles.Play();
            windClip = MakeNoiseClip("Viento ambiental", 8, .018f, .14f);
            thunderClip = MakeNoiseClip("Trueno lejano", 3, .04f, .72f);
            windAudio = fxRoot.gameObject.AddComponent<AudioSource>();
            windAudio.clip = windClip; windAudio.loop = true; windAudio.spatialBlend = 0; windAudio.playOnAwake = false;
            thunderAudio = fxRoot.gameObject.AddComponent<AudioSource>();
            thunderAudio.clip = thunderClip; thunderAudio.spatialBlend = .25f; thunderAudio.volume = 0;
        }

        static AudioClip MakeNoiseClip(string name, int seconds, float low, float high)
        {
            const int rate = 22050; int count = rate * seconds;
            var data = new float[count]; float slow = 0, fast = 0; var rng = new System.Random(name.GetHashCode());
            for (int i = 0; i < count; i++)
            {
                float n = (float)rng.NextDouble() * 2 - 1;
                fast += (n - fast) * high; slow += (fast - slow) * low;
                float envelope = Mathf.SmoothStep(0, 1, Mathf.Min(1, i / (float)(rate / 2))) *
                    Mathf.SmoothStep(1, 0, Mathf.Min(1, (count - i) / (float)(rate / 2)));
                data[i] = (fast - slow) * envelope;
            }
            var clip = AudioClip.Create(name, count, 1, rate, false); clip.SetData(data, 0); return clip;
        }

        void PlayThunder()
        {
            if (!thunderAudio || !IsActive) return;
            thunderAudio.volume = audioGain * .38f;
            thunderAudio.PlayOneShot(thunderClip, audioGain * .38f);
        }

        static WeatherProfile Profile(WeatherPreset preset)
        {
            switch (preset)
            {
                case WeatherPreset.Cloudy: return new WeatherProfile(.72f, 0, .12f, .32f, .68f, 19, .06f, .02f);
                case WeatherPreset.LightRain: return new WeatherProfile(.82f, .38f, .20f, .44f, .82f, 17, .50f, .03f);
                case WeatherPreset.Thunderstorm: return new WeatherProfile(.98f, .94f, .42f, .91f, .94f, 15, .95f, .04f, true);
                case WeatherPreset.DenseFog: return new WeatherProfile(.66f, .03f, .92f, .18f, .96f, 11, .13f, .02f);
                case WeatherPreset.GoldenHour: return new WeatherProfile(.22f, 0, .05f, .20f, .54f, 24, 0, .08f);
                case WeatherPreset.ClearNight: return new WeatherProfile(.12f, 0, .07f, .16f, .58f, 15, 0, .01f);
                case WeatherPreset.ColdDawn: return new WeatherProfile(.30f, .02f, .30f, .25f, .79f, 8, .04f, .02f);
                case WeatherPreset.Calima: return new WeatherProfile(.58f, 0, .46f, .48f, .31f, 34, 0, .22f);
                case WeatherPreset.LightSnow: return new WeatherProfile(.88f, .06f, .25f, .38f, .76f, 1, .22f, .75f);
                default: return new WeatherProfile(.12f, 0, .02f, .22f, .48f, 22, 0, 0);
            }
        }

        static WeatherProfile BlendProfiles(WeatherProfile a, WeatherProfile b, float t)
        {
            return new WeatherProfile(
                Mathf.Lerp(a.cloud, b.cloud, t), Mathf.Lerp(a.rain, b.rain, t), Mathf.Lerp(a.fog, b.fog, t),
                Mathf.Lerp(a.wind, b.wind, t), Mathf.Lerp(a.humidity, b.humidity, t), Mathf.Lerp(a.temperature, b.temperature, t),
                Mathf.Lerp(a.wetness, b.wetness, t), Mathf.Lerp(a.particles, b.particles, t), t > .5f ? b.storm : a.storm);
        }

        public static float DarknessAt(float minutes)
        {
            float hour = Mathf.Repeat(minutes, 1440f) / 60f;
            if (hour >= 21 || hour < 5.5f) return 1f;
            if (hour < 7f) return 1f - Mathf.InverseLerp(5.5f, 7f, hour);
            if (hour > 19.5f) return Mathf.InverseLerp(19.5f, 21f, hour);
            return 0;
        }
        public static float DawnAmount(float minutes) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(5.5f * 60, 8f * 60, minutes)) *
            Mathf.SmoothStep(1, 0, Mathf.InverseLerp(8f * 60, 9.2f * 60, minutes));
        public static float TwilightAmount(float minutes) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(17.5f * 60, 20.5f * 60, minutes)) *
            (1 - DarknessAt(minutes));
        public static float SolarAltitude(float minutes)
        {
            float hour = Mathf.Repeat(minutes, 1440f) / 60f;
            return Mathf.Lerp(-18f, 58f, Mathf.Clamp01(Mathf.Sin((hour - 6f) / 14f * Mathf.PI)));
        }

        PipelineKind DetectPipeline()
        {
            var rp = GraphicsSettings.currentRenderPipeline;
            if (!rp) return PipelineKind.BuiltIn;
            return rp.GetType().Name.IndexOf("HD", StringComparison.OrdinalIgnoreCase) >= 0 ? PipelineKind.HDRP : PipelineKind.URP;
        }

        void SaveState()
        {
            PlayerPrefs.SetFloat(MinutesKey, GameMinutes);
            PlayerPrefs.SetInt(WeatherKey, (int)TargetWeather);
            PlayerPrefs.SetInt(AutomaticKey, automaticWeather ? 1 : 0);
            PlayerPrefs.SetFloat(QualityKey, QualityScale);
            PlayerPrefs.Save();
        }

        void OnApplicationPause(bool paused) { if (paused) SaveState(); }
        void OnApplicationQuit() => SaveState();

        void OnGUI()
        {
            if (!debugOpen) return;
            float x = Mathf.Max(12, Screen.width - 360), y = 18, w = 340;
            GUI.color = new Color(.035f, .055f, .08f, .94f); GUI.DrawTexture(new Rect(x, y, w, 236), Texture2D.whiteTexture);
            GUI.color = Color.white; GUI.Label(new Rect(x + 14, y + 10, w - 24, 22), "ENVIRONMENT MANAGER · F1");
            GUI.Label(new Rect(x + 14, y + 37, w - 24, 20), $"{GameMinutes / 60:00}:{GameMinutes % 60:00} · {WeatherLabel(TargetWeather)} · {CurrentFps:0} FPS");
            float time = GUI.HorizontalSlider(new Rect(x + 14, y + 65, w - 28, 18), GameMinutes, 0, 1439);
            if (Mathf.Abs(time - GameMinutes) > .5f) SetTimeOfDay(time, false);
            float speed = GUI.HorizontalSlider(new Rect(x + 14, y + 88, w - 28, 18), gameMinutesPerRealSecond, .1f, 4f);
            gameMinutesPerRealSecond = speed;
            if (GUI.Button(new Rect(x + 14, y + 116, 98, 28), "Tormenta")) ForceStorm();
            if (GUI.Button(new Rect(x + 120, y + 116, 98, 28), "Noche")) ForceNight();
            if (GUI.Button(new Rect(x + 226, y + 116, 98, 28), "Amanecer")) ForceDawn();
            if (GUI.Button(new Rect(x + 14, y + 150, 152, 28), automaticWeather ? "Auto: sí" : "Auto: no")) SetAutomaticWeather(!automaticWeather);
            if (GUI.Button(new Rect(x + 172, y + 150, 152, 28), "Despejado")) ForceClear();
            GUI.Label(new Rect(x + 14, y + 184, w - 28, 20), $"Lluvia {RainIntensity:P0} · Niebla {FogDensity:0.000} · Viento {WindStrength:P0}");
            GUI.Label(new Rect(x + 14, y + 207, w - 28, 20), "Velocidad del tiempo: " + gameMinutesPerRealSecond.ToString("0.0") + " min/s");
            GUI.color = Color.white;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            SaveState();
            if (windClip) Destroy(windClip); if (thunderClip) Destroy(thunderClip);
            if (ambientRenderer && ambientRenderer.sharedMaterial) Destroy(ambientRenderer.sharedMaterial);
        }
    }
}
