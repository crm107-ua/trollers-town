using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using static TT.Studio;

namespace TT
{
    // Visual atmosphere. Neither the weather nor a light preview advances the
    // mission clock, consumes random numbers from the game or changes a save.
    public sealed partial class Friday
    {
        static readonly string[] weatherModes={"Automático","Sol","Nublado","Lluvia","Aguacero"};
        static readonly string[] lightModes={"Automática","Atardecer","Noche","Amanecer","Día"};
        int weatherChoice,lightChoice;
        // Each co-op run begins at night. A preview in this room is local
        // to the current run and never overwrites the free-walk light.
        Night lightRun;
        int siegeLight;
        int ActiveLight=>coOp&&n!=null?(lightRun==n?siegeLight:2):lightChoice;
        public string WeatherName=>weatherModes[weatherChoice];
        public string LightName=>lightModes[ActiveLight];
        public void SetWeather(int index)
        {
            weatherChoice=Mathf.Clamp(index,0,weatherModes.Length-1);
            // El modo automático queda bajo la autoridad del manager central.
            // Los cuatro modos clásicos siguen siendo presets manuales rápidos
            // para conservar los controles y las pruebas históricas.
            if(environment==null)return;
            if(weatherChoice==0){environment.SetAutomaticWeather(true);return;}
            environment.RequestWeather(weatherChoice switch{
                1=>EnvironmentManager.WeatherPreset.Clear,
                2=>EnvironmentManager.WeatherPreset.Cloudy,
                3=>EnvironmentManager.WeatherPreset.LightRain,
                _=>EnvironmentManager.WeatherPreset.Thunderstorm},false);
        }
        public void SetLight(int index)
        {
            index=Mathf.Clamp(index,0,lightModes.Length-1);
            if(coOp && n!=null){lightRun=n;siegeLight=index;}
            else lightChoice=index;
        }
        public void NextWeather()=>SetWeather((weatherChoice+1)%weatherModes.Length);
        public void NextLight()=>SetLight((ActiveLight+1)%lightModes.Length);

        Night weatherRun;
        float weatherTime,coverage,rain,soak,rainTravel;
        Material streaks;
        Mesh curtain;
        MeshRenderer rainDraw;
        Texture2D vapour;
        AudioSource shower;
        readonly Vector4[] lampGlow=new Vector4[8];
        static readonly int AirState=Shader.PropertyToID("_IbiWeather");
        static readonly int LampGlow=Shader.PropertyToID("_IbiLamp");
        static readonly int SurfaceTint=Shader.PropertyToID("_IbiHorizon");

        void ClimateSetup()
        {
            // Periodic texture noise is shared by the low cloud deck, cirrus,
            // lunar surface and star fields. No external data or downloads.
            var rng=new System.Random(624161);
            var noise=new Color32[256*256];
            for(int i=0;i<noise.Length;i++)
                noise[i]=new Color32((byte)rng.Next(256),(byte)rng.Next(256),(byte)rng.Next(256),(byte)rng.Next(256));
            vapour=new Texture2D(256,256,TextureFormat.RGBA32,true,true){
                name="Foia · Detalle atmosférico", filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Repeat};
            vapour.SetPixels32(noise);
            vapour.Apply(true,true);
            sky.SetTexture("_CloudGrain",vapour);
            Shader.SetGlobalVectorArray(LampGlow,lampGlow);
            var effect=Resources.Load<Shader>("Lluvia");
            if(effect && effect.isSupported){
                streaks=new Material(effect){name="Ibi · Cortina de agua"};
                var field=Group(transform,"Lluvia · Gotas en coordenadas del mundo").gameObject;
                curtain=RainVolume(rng);
                field.AddComponent<MeshFilter>().sharedMesh=curtain;
                rainDraw=field.AddComponent<MeshRenderer>();
                rainDraw.sharedMaterial=streaks;
                rainDraw.shadowCastingMode=ShadowCastingMode.Off;
                rainDraw.lightProbeUsage=LightProbeUsage.Off;
                rainDraw.receiveShadows=false;
                rainDraw.enabled=false;
            }
        }

        static Mesh RainVolume(System.Random random)
        {
            // Each droplet is four vertices in a fixed mesh. The GPU projects
            // the motion into the camera plane and wraps each stream in space.
#if UNITY_WEBGL && !UNITY_EDITOR
            const int count=1250;
#else
            const int count=3600;
#endif
            var pos=new Vector3[count*4];
            var uv=new Vector2[pos.Length];
            var index=new int[count*6];
            for(int i=0;i<count;i++){
                var seed=new Vector3((float)random.NextDouble(),(float)random.NextDouble(),(float)random.NextDouble());
                int v=4*i,j=6*i;
                pos[v]=pos[v+1]=pos[v+2]=pos[v+3]=seed;
                uv[v]=Vector2.zero;uv[v+1]=Vector2.right;
                uv[v+2]=Vector2.one;uv[v+3]=Vector2.up;
                index[j]=v;index[j+1]=v+1;index[j+2]=v+2;
                index[j+3]=v;index[j+4]=v+2;index[j+5]=v+3;
            }
            var m=new Mesh{name="Foia · Gotas de lluvia",vertices=pos,uv=uv,triangles=index};
            m.bounds=new Bounds(Vector3.zero,new Vector3(44,34,44));
            m.UploadMeshData(true);
            return m;
        }

        void RainSound()
        {
            // Multiple scales of hiss, plus discrete impacts on hard surfaces.
            // End envelopes overlap so that the ambience loops continuously.
            const int rate=22050,count=rate*8,overlap=rate/4;
            var samples=new float[count+overlap];
            var rng=new System.Random(2046);
            float a=0,b=0,c=0;
            for(int i=0;i<samples.Length;i++){
                float s=(float)rng.NextDouble()*2-1;
                a+=(s-a)*.53f;b+=(a-b)*.14f;c+=(b-c)*.034f;
                samples[i]=.33f*(a-b)+.62f*(b-c)+.41f*c;
            }
            for(int i=0;i<1250;i++){
                int k=rng.Next(samples.Length-490);
                float rateHz=.15f+1.6f*(float)rng.NextDouble();
                float strength=.013f+.176f*Mathf.Pow((float)rng.NextDouble(),3);
                float t=0;
                for(int j=0;j<485;j++){
                    t+=rateHz;rateHz*=1.0011f;
                    samples[j+k]+=Mathf.Sin(t)*strength;
                    strength*=.985f;
                }
            }
            for(int j=0;j<overlap;j++)
                samples[j]=Mathf.Lerp(samples[count+j],samples[j],j/(float)overlap);
            System.Array.Resize(ref samples,count);
            var clip=AudioClip.Create("Ibi · Gotas sobre piedra",count,1,rate,false);
            clip.SetData(samples,0);
            shower=Group(transform,"Agua · Lluvia").gameObject.AddComponent<AudioSource>();
            shower.clip=clip;shower.loop=true;shower.playOnAwake=false;
            shower.spatialBlend=0;shower.volume=0;
        }

        static float Rise(float a,float b,float value)
            =>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,value));

        void WeatherStep(float dt,ref float minutes,out float low,out float dark,out float dawn,out float sunHeight)
        {
            bool play=n!=null;
            bool changed=weatherRun!=n;
            if(changed){
                if(lightRun!=n)lightRun=null;
                weatherRun=n;weatherTime=rainTravel=0;
                rain=soak=0;coverage=.26f;
            }
            if(play && live && !Held(Key.LeftAlt)&&!Held(Key.RightAlt)){
                if(Down(Key.Y)||(Application.platform!=RuntimePlatform.WebGLPlayer&&Down(Key.F5))){NextWeather();Say("Clima · "+WeatherName);}
                if(Down(Key.U)||(Application.platform!=RuntimePlatform.WebGLPlayer&&Down(Key.F6))){NextLight();Say("Luz · "+LightName);}
            }
            // Cuando el manager central está activo es la única fuente de
            // tiempo y clima. Los controles manuales solo cambian el preset
            // solicitado en EnvironmentManager, nunca vuelven a activar el
            // reloj heredado de Friday.
            if(environment!=null && environment.IsActive)
            {
                // Friday aplica estos valores al cielo, la niebla, las
                // farolas y la cortina de lluvia. El estado lo decide el
                // EnvironmentManager, evitando dos relojes de clima.
                // Estos valores se derivan de la fuente central en cada paso.
                // Así los shaders conservan una fase estable sin que Friday
                // mantenga un reloj paralelo que pueda desincronizarse.
                weatherTime=environment.GameMinutes;
                rainTravel=environment.GameMinutes*(1.07f+rain*2.7f)+environment.WindAngle*8f;
                minutes=environment.GameMinutes;
                coverage=environment.CloudCoverage;
                rain=environment.RainIntensity;
                soak=environment.Wetness;
                low=environment.Twilight;
                dark=environment.Darkness;
                dawn=environment.Dawn;
                sunHeight=environment.SunAltitude;
                if(ActiveLight!=0)
                {
                    switch(ActiveLight){
                        case 1:low=1;dark=.074f;dawn=0;sunHeight=8;break;
                        case 2:low=1;dark=1;dawn=0;sunHeight=37;break;
                        case 3:low=0;dark=.174f;dawn=1;sunHeight=10;break;
                        case 4:low=dark=dawn=0;sunHeight=52;break;
                    }
                }
                return;
            }
            if(play)weatherTime+=dt;
            // Each seeded front brings sun, gathering clouds, a shower,
            // a short downpour and finally a clearing sky over wet streets.
            float intensity=0,cloud=.26f;
            if(play){
                float shift=(n.seed&31)*.52f;
                float front=Mathf.Repeat(weatherTime+shift,194);
                cloud=.19f+.11f*Mathf.Sin(weatherTime*.116f)+.70f*(Rise(21,62,front)-Rise(111,157,front));
                intensity=.5f*(Rise(55,74,front)-Rise(105,122,front))
                          +.5f*(Rise(77,88,front)-Rise(92,105,front));
                switch(weatherChoice){
                    case 1:cloud=.074f;intensity=0;break;
                    case 2:cloud=.75f;intensity=0;break;
                    case 3:cloud=.83f;intensity=.54f;break;
                    case 4:cloud=.97f;intensity=1;break;
                }
                if(walk)minutes=Mathf.Repeat(weatherTime*2.15f,756);
            }
            bool quick=weatherChoice!=0;
            if(!play){rain=soak=0;coverage=cloud;}
            else{
                coverage=Mathf.MoveTowards(coverage,Mathf.Clamp01(cloud),dt*(quick?.48f:.11f));
                rain=Mathf.MoveTowards(rain,intensity,dt*(quick?.63f:.12f));
                float amount=Mathf.Clamp01(rain*1.72f);
                soak=Mathf.MoveTowards(soak,amount,dt*(amount>soak?.32f:.033f));
            }

            float gust=.69f+.16f*Mathf.Sin(.49f*weatherTime)+.06f*Mathf.Sin(1.47f*weatherTime);
            rainTravel+=dt*gust*(1.07f+rain*2.7f);

            // In free walks the final 96 visual minutes carry the dawn
            // across a bright day before the next sunset. Walk time is local.
            float twilight=Rise(0,104,minutes);
            dark=Rise(72,166,minutes)*(1-Rise(580,651,minutes));
            dawn=Rise(585,644,minutes)*(1-Rise(656,710,minutes));
            low=twilight*(1-Rise(574,624,minutes));
            sunHeight=Mathf.Lerp(34.5f,5.3f,twilight)+dark*28+Rise(587,660,minutes)*9;
            if(minutes>660)sunHeight+=Rise(660,708,minutes)*37-Rise(708,756,minutes)*16.8f;
            if(play)switch(ActiveLight){
                case 1:minutes=91;low=1;dark=.074f;dawn=0;sunHeight=8;break;
                case 2:minutes=388;low=1;dark=1;dawn=0;sunHeight=37;break;
                case 3:minutes=640;low=0;dark=.174f;dawn=1;sunHeight=10;break;
                case 4:minutes=0;low=dark=dawn=0;sunHeight=52;break;
            }
        }

        void WeatherScene(float darkness)
        {
            var viewer=cam.transform.position;
            Shader.SetGlobalVector(AirState,new Vector4(rain,soak,darkness,coverage));
            Shader.SetGlobalColor(SurfaceTint,RenderSettings.fogColor.linear);
            if(rainDraw){
                rainDraw.enabled=rain>.003f;
                if(rainDraw.enabled){
                    rainDraw.transform.position=viewer;
                    streaks.SetVector("_Shower",new Vector4(rain,darkness,weatherTime,rainTravel));
                }
            }
            if(rain>.01f&&!shower)RainSound();
            if(shower){
                shower.pitch=.88f+.22f*rain;
                if(rain>.005f && !shower.isPlaying)shower.Play();
                if(rain<=.005f && shower.isPlaying)shower.Stop();
            }
            if(soak>.001f || darkness>.03f){
                for(int i=0;i<lampGlow.Length;i++){
                    var point=city.pool!=null && i<city.pool.Length?city.pool[i]:null;
                    lampGlow[i]=point&&point.enabled?(Vector4)point.transform.position:Vector4.zero;
                    lampGlow[i].w=point&&point.enabled?1:0;
                }
                Shader.SetGlobalVectorArray(LampGlow,lampGlow);
            }
        }

        void ClimateRelease()
        {
            if(curtain)Destroy(curtain);
            if(streaks)Destroy(streaks);
            if(vapour)Destroy(vapour);
            if(shower&&shower.clip)Destroy(shower.clip);
            Shader.SetGlobalVector(AirState,Vector4.zero);
        }
    }
}
