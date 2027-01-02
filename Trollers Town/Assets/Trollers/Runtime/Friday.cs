using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static TT.Studio;

namespace TT
{
    [DefaultExecutionOrder(-50)]
    public sealed partial class Friday : MonoBehaviour
    {
        public static readonly Vector3[] Points=Town.Sites;
        public Camera cam;
        public Light sun;
        public Shader[] shaders;
        public bool oldTown;
        // When enabled the scene does not reference the 193 MB baked prefab.
        // The same authored cartography is rebuilt from the compact source at
        // runtime, which keeps the WebGL data peak below mobile heap limits.
        public bool runtimeWorld;
        public BakedTown city;
        Material letters;
        [NonSerialized] public Transform player;
        [NonSerialized] public Light lamp;
        [NonSerialized] public Night n;
        [NonSerialized] public Cargo cargo;
        [NonSerialized] public Town town;
        [NonSerialized] public Shadows shadows;
        [NonSerialized] public bool running,busy;
        MobileMapSectorLoader sectorLoader;
        // The runtime sector loader remains available for the next validated
        // rollout. It is deliberately disabled in production until a complete
        // terrain hand-off has passed mobile soak tests without changing the
        // ground datum under the player.
        const bool experimentalSectorStreaming=false;
        public enum ScreenMode { Title, Play, Pause, Cards, Decree, Close, QuitRun, Results, Settings, Album, Instructions, Roster, Lobby }
        ScreenMode mode,previous;
        CharacterController motor;
        Stride stride;
        Pedestrians gente;
        Figure avatar;
        Figure[] cast;
        Transform run, front, desk;
        Profile profile;
        Soundtrack audioKit;
        Breeze breeze;
        Material sky;
        EnvironmentManager environment;
        bool phone,started,third,walk,back,settled,endingBonus,skipLook;
        float pitch,yaw,floorSpeed,gait,stepDelay,invTimer,toastTime,serviceTime,totalTime,glitch,groundGuardTimer;
        int puntoCentro=-1;
        int puntoAcera=-1;
        // Recorrido oeste independiente para mantener las paradas J y N.
        static readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasOeste={
            (-31f,14.7f,-82f,-9f,"Mossèn Guillem · Hacia Sant Vicent"),
            (-52f,12.4f,98f,-10f,"Mossèn Guillem · Hacia la Palla"),
            (-46f,-6f,156f,-9f,"Conill · Portones"),
            (-32f,-38f,169f,-8f,"Conill · Curva"),
            (-28f,-87f,-19f,-10f,"Conill · Balcones corridos"),
            (-28.6f,-120f,-160f,-13f,"Conill · Ménsulas"),
            (-29.6f,-144f,178f,-9f,"Conill · Salida norte")
        };
        readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasEmpedrat={
            (17.05f,-34.53f,-12f,-8f,"Salida a Manuel Soler"),
            (20.67f,-52.21f,168f,-10f,"Farol y terrazas"),
            (26.98f,-81.54f,164f,-11f,"Esquina de ladrillo"),
            (31.96f,-104.05f,-13f,-8f,"Persianas y roseta"),
            (34.36f,-115.10f,157f,-9f,"Balcones con jardineras"),
            (46.9f,-141.1f,-28f,-9f,"Ensanche"),
            (55.07f,-156.36f,156f,-9f,"Subida a la iglesia"),
            (63.8f,-177.5f,158f,-9f,"Fachada violeta y plaza")
        };
        readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasVicent={
            (-62f,15f,-54f,-9f,"Desde Mossèn Guillem"),
            (-75f,30f,26f,-7f,"Árboles y casas de la plaza"),
            (-82f,37f,-116f,-8f,"Fuente lateral"),
            (-89f,46f,-159f,-12f,"Portada de la ermita"),
            (-78f,45f,-51f,-14f,"Teatro Río"),
            (-109f,58f,112f,-9f,"Castalla y la Foia")
        };
        readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasHortes={
            (-108f,-22f,-145f,-9f,"Centre de Salut · Pórtico"),
            (-104f,-49f,-78f,-6f,"Acceso de ambulancias"),
            (-130f,-90f,-44f,-6f,"Esquina del parque"),
            (-151f,-59f,118f,-8f,"Consultas y aparcamiento"),
            (-220f,-23f,145f,-7f,"Banyeres · Verja"),
            (-199f,-54f,71f,-6f,"Pérgola"),
            (-206f,-76f,-56f,-5f,"Gradas y escenario"),
            (-180f,-103f,71f,9f,"Plaza circular"),
            (-199f,-141f,34f,-4f,"Camí Vell d’Onil"),
            (-130,-148,155,4,"Palafanga · Rampas"),
            (-89,-132,-90,-4,"Riu de les Caixes · Acceso"),
            (-242,-16,17,4,"Banyeres · La Sarga"),
            (-278,-14,-168,0,"Entrada del aparcamiento"),
            (-310,-54,-75,-9,"Sorozábal")
        };
        readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasEres={
            (228,-96,60,-9,"Sant Josep"),
            (254,-81,60,-9,"Escoleta"),
            (318,-44,66,-9,"Carme"),
            (396,-14,69,-9,"Santiago Rico"),
            (489,18,-110,-9,"Avenida"),
            (158,-172,-105,-9,"Les Eres"),
            (250,-149,76,-9,"Terraza"),
            (335,-127,90,-9,"Viviendas"),
            (396,-125,92,-9,"Jardines"),
            (482,-130,92,-9,"Velázquez"),
            (576,-133,92,-9,"Sempere"),
            (640,-136,93,-9,"Salida este"),
            (700,-138,-88,-9,"Cruce"),
            (326,-77,169,-9,"Carme · subida"),
            (396,-70,0,-9,"Santiago Rico · subida"),
            (266,-112,-19,-9,"Escoleta · subida"),
        };
        readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasRavalet={
            (82,5,148,-10,"Constitució"),
            (83,-3,-104,-10,"Manuel Soler"),
            (102,-16,134,-10,"Arcadas"),
            (131,-43,134,-10,"Tramo central"),
            (163,-80,134,-10,"Subida"),
            (193,-109,99,-10,"Sant Josep"),
            (198,-114,90,-10,"Miralles"),
            (204,-123,161,-10,"Bolardos"),
            (217,-158,-106,-10,"Les Eres"),
            (217,-158,75,-10,"Terrazas"),
            (188,-104,-46,-10,"Bajada")
        };
        readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasConstitucio={
            (80,9,-14,-14,"Cabecera"),
            (72,37,163,-12,"Galerías"),
            (69,55,13,-27,"Torre"),
            (59,93,-27,-15,"Locales"),
            (52,120,88,-12,"Farmacia Central"),
            (47,147,110,-12,"Banco"),
            (43,170,165,-19,"Doctor Marañón")
        };
        readonly (float x,float z,float giro,float inclinacion,string nombre)[] vistasBanus={
            (-27,109,24,-10,"Sant Roc · Doctor Ochoa"),
            (-17,159,130,-9,"Sant Roc · Último tramo"),
            (28,198,-57,-5,"Sanchis Banús"),
            (59,207,122,-7,"Mercat Central"),
            (74,229,-75,-7,"Parque Pocotú"),
            (79,244,-16,-8,"Centre Social Carme Garrigós"),
            (53,270,109,-9,"Doctor Ferran"),
            (98,264,-58,-8,"Waksman")
        };
        int puntoOeste=-1,puntoEmpedrat=-1,puntoVicent=-1,puntoHortes=-1,puntoEres=-1,puntoRavalet=-1,puntoConstitucio=-1,puntoBanus=-1;

        int role,walkStep,credits,readDecree;
        string seedField="2712",toast="",prompt="",service="";
        Vector3 safe;
        float sensitivity;
        bool audioMuted;
        AudioFader music, ambience, notices, effects;
        // A temporary mute never overwrites the user's level. Older saves
        // share tt_fx across every non-musical source until first adjustment.
        struct AudioFader
        {
            readonly string key;
            readonly float defaultLevel;
            public float level;
            public bool muted;
            public AudioFader(string key,float defaultLevel,float fallback)
            {
                this.key=key;
                this.defaultLevel=defaultLevel;
                level=Mathf.Clamp01(PlayerPrefs.GetFloat(key,fallback));
                muted=PlayerPrefs.GetInt(key+"_mute",0)!=0;
            }
            public float Gain=>muted?0:level;
            public void Reset(){muted=false;level=defaultLevel;}
            public void Toggle()
            {
                if(level<=0)Reset();
                else muted=!muted;
            }
            public void Save()
            {
                PlayerPrefs.SetFloat(key,level);
                PlayerPrefs.SetInt(key+"_mute",muted?1:0);
            }
        }
        bool MixSilent=>music.Gain+ambience.Gain+notices.Gain+effects.Gain<=0;
        bool SoundOff=>audioMuted||MixSilent;
        float AmbienceGain=>audioMuted?0:ambience.Gain;
        void ToggleSound()
        {
            if(MixSilent){
                // If all four tracks were switched off separately the home
                // speaker must still be able to bring back audible sound.
                music.Toggle();ambience.Toggle();notices.Toggle();effects.Toggle();
                audioMuted=false;
            }else audioMuted=!audioMuted;
            SaveOptions();
        }
        bool sway,flash;
        static string[] Names=>Cabinet.Names;
        static string[] Roles=>Cabinet.Roles;
        static string[] Skills=>Cabinet.Skills;
        public bool ThirdPerson=>third;
        static readonly string[] Places={"Sede · La Palla","Asia Kebab · La Tartana","Máquinas · Vodafone","Parque Derramador","Plaza de la Iglesia","Los Arge"};
        static readonly string[] Chapters={"KANSAS","VODAFONE","REAL MÍCHIGAN","LA VUELTA"};
        static readonly int[] Tour={4,5,0};
        bool Home => player.position.sqrMagnitude<8.5f*8.5f;
        bool live => mode==ScreenMode.Play;
        bool Bonus => !walk && cargo.Bonus;
        bool Down(Key k) => (Keyboard.current!=null && Keyboard.current[k].wasPressedThisFrame) || MobileDown(k);
        bool Held(Key k) => (Keyboard.current!=null && Keyboard.current[k].isPressed) || MobileHeld(k);
        void Awake()
        {
            Application.targetFrameRate=60;Application.runInBackground=true;
            profile=Profile.Load();
            ReadOptions();
            environment=EnvironmentManager.Ensure();
            environment.Configure(transform);
            sky=new Material(Resources.Load<Shader>("Cielo"));
            RenderSettings.skybox=sky;RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.sun=sun;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
            var cull=new float[32]; cull[0]=395;cull[8]=780;
#if UNITY_WEBGL && !UNITY_EDITOR
            cull[0]=285;cull[8]=560;
#endif
            cull[26]=37;
            cam.layerCullDistances=cull;
            cam.farClipPlane=4700;cam.nearClipPlane=.045f;cam.clearFlags=CameraClearFlags.Skybox;
            town=new Town();
            if(!city && runtimeWorld){
                var mapSource=Resources.Load<TextAsset>("IbiCartografia");
                if(!mapSource){Debug.LogError("Falta Resources/IbiCartografia.bytes para el mapa runtime.");enabled=false;return;}
                var block=new GameObject("Ibi · Mundo runtime");
                block.transform.SetParent(transform,false);
                city=block.AddComponent<BakedTown>();
                Debug.Log("[TT] runtime map: begin build");
                if(IsConstrainedWebGL()){
                    var startArea=new Bounds(new Vector3(0,0,-4),new Vector3(384,2600,384));
                    // Keep the entire authored terrain and road relief in the
                    // physics world. Buildings and heavy props remain the
                    // adaptive part of this first pass. Leaving the plaza can
                    // never expose a missing floor.
                    town.Build(block.transform,mapSource,null,true,false,true);
                    // Sector expansion is enabled after the first stable frame by
                    // the explicit profile flag. This keeps the bootstrap scene
                    // free of synchronous facade spikes on constrained browsers.
                    if(experimentalSectorStreaming && (Application.absoluteURL??string.Empty).IndexOf("tt_sectors=1",StringComparison.OrdinalIgnoreCase)>=0){
                        sectorLoader=block.AddComponent<MobileMapSectorLoader>();
                        sectorLoader.Configure(mapSource,block.transform,startArea);
                    }
                }else town.Build(block.transform,mapSource);
                Debug.Log("[TT] runtime map: build complete");
                // Export only populates the metadata arrays and material
                // references. No editor asset is created in the player.
                town.Export(city,_=>{});
                Debug.Log("[TT] runtime map: export complete");
            }
            if(!city || city.roads==null || city.roads.Length==0){Debug.LogError("La escena requiere el prefab geográfico de Ibi.");enabled=false;return;}
            // The navigation network, mission anchors and terrain use the same metre frame.
            // Reset the runtime instance only. Preserve unsaved placement experiments in the editor.
            var map=city.transform;
            if(map.position.sqrMagnitude>.000001f || Quaternion.Angle(map.rotation,Quaternion.identity)>.01f ||
                (map.localScale-Vector3.one).sqrMagnitude>.000001f){
                map.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                map.localScale=Vector3.one;
                Physics.SyncTransforms();
                Debug.Log("[TT] Ibi alineado en Play con el origen de la Palla.");
            }
            Debug.Log("[TT] runtime map: attach begin");
            town.Attach(city);
            Debug.Log("[TT] runtime map: attach complete");
            radar=new RadarIbi(this);
            int signCount=town.InstallRoadSigns(city);
            IbiFacades.Install(city,cam);
            AmbienteUrbano.Install(city,cam);
            Optics();
            Debug.Log("[TT] "+Application.version+" • Ibi • "+city.roads.Length+" trazados • "+city.decorative.Length+" fuentes ornamentales • "+signCount+" señales");
            breeze=new Breeze(transform,town.decorative,town.trees,town.fountains,town.faces);
            breeze.Plant(city,cam);
            letters=new Material(Resources.Load<Shader>("Letters"));
            letters.mainTexture=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.mainTexture;
            foreach(var t in GetComponentsInChildren<TextMesh>(true))t.GetComponent<MeshRenderer>().sharedMaterial=letters;
            InstalarOrientacion();
            desk=Group(transform,"Sede · Registro");
            Shape(desk,"61433A",0,.45f,.34f,2.38f,.9f,.79f,0,false,true);
            Shape(desk,"C88F58",0,.94f,.34f,2.61f,.1f,.91f,0,false,true);
            Shape(desk,"173646",0,.56f,-.062f,2.3f,.39f,.033f);
            Label(desk,"S E D E    /    07:00",new Vector3(0,.57f,-.085f),.158f,Hex("8FFFE6"));
            Shape(desk,"EFE7BD",.5f,1.016f,.2f,.43f,.049f,.35f);
            Shape(desk,"233249",-.65f,1.13f,.29f,.42f,.27f,.198f);
            Shape(desk,"63E9D1",-.65f,1.17f,.18f,.31f,.059f,.01f,0,true);
            lamp=Group(cam.transform,"L · Linterna").gameObject.AddComponent<Light>();
            lamp.type=LightType.Spot;lamp.spotAngle=52;lamp.innerSpotAngle=27;lamp.range=29;
            lamp.intensity=55;lamp.color=new Color(1,.96f,.82f);lamp.enabled=false;
            lamp.transform.localPosition=new Vector3(-.2f,-.1f,0);
            front=Group(transform,"Portada");
            var key=keyLight=Group(front,"Luz de portada",new Vector3(-1.25f,2.4f,-5.75f)).gameObject.AddComponent<Light>();
            key.type=LightType.Point;key.range=4.2f;key.intensity=5.1f;key.color=new Color(1,.89f,.76f);
            var fill=edgeLight=Group(front,"Contraluz",new Vector3(1.7f,2.6f,-.2f)).gameObject.AddComponent<Light>();
            fill.type=LightType.Point;fill.range=3.65f;fill.intensity=6.9f;fill.color=new Color(1,.76f,.47f);
            Pollen();
            role=Mathf.Clamp(PlayerPrefs.GetInt("tt_actor",0),0,Cabinet.Count-1);
            cast=new Figure[3];
            RefreshCover();
            audioKit=new Soundtrack(transform);
            BuildNetwork();
            if(oldTown)StartRun(2712,role,true,true);
            else {Title();ReadInvite();}
        }
        static bool IsConstrainedWebGL()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(Application.isMobilePlatform)return true;
            var url=Application.absoluteURL??string.Empty;
            return url.IndexOf("tt_mobile=1",StringComparison.OrdinalIgnoreCase)>=0 ||
                   url.IndexOf("tt_safari=1",StringComparison.OrdinalIgnoreCase)>=0;
#else
            return false;
#endif
        }
        void ReadOptions()
        {
            sensitivity=PlayerPrefs.GetFloat("tt_aim",.112f);
            touchSensitivity=PlayerPrefs.GetFloat("tt_story_touch",.16f);
            audioMuted=PlayerPrefs.GetInt("tt_mute",0)!=0;
            music=new AudioFader("tt_tune",.35f,.35f);
            effects=new AudioFader("tt_fx",.67f,.67f);
            ambience=new AudioFader("tt_environment",.67f,effects.level);
            notices=new AudioFader("tt_notices",.67f,effects.level);
            sway=PlayerPrefs.GetInt("tt_sway",1)==1; flash=PlayerPrefs.GetInt("tt_fxlight",1)==1;
        }
        void SaveOptions()
        {
            PlayerPrefs.SetFloat("tt_aim",sensitivity);
            PlayerPrefs.SetFloat("tt_story_touch",touchSensitivity);
            PlayerPrefs.SetInt("tt_mute",audioMuted?1:0);
            music.Save();ambience.Save();notices.Save();effects.Save();
            PlayerPrefs.SetInt("tt_sway",sway?1:0); PlayerPrefs.SetInt("tt_fxlight",flash?1:0); PlayerPrefs.Save();
        }
        void OnDestroy()
        {
            models?.Dispose();
            if(weaponWheelDisc)Destroy(weaponWheelDisc);
            if(canBounce)Destroy(canBounce);
            if (drunkMaterial) Destroy(drunkMaterial);
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering-=PrepararCamara;
            Time.timeScale=1; Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
            grounding?.Dispose();DisconnectRoom();ReleaseScope();radar?.Dispose();ReleaseLens();audioKit?.Dispose();breeze?.Dispose();town?.Dispose();Studio.Release(); if(sky) Destroy(sky);if(letters) Destroy(letters);if(fade)Destroy(fade);
        }
        void ResetRun()
        {
            ResetSymptoms();
            if(StoryTouch)ClearStoryTouches();
            EndStreet();StowSupply(); bottles.Clear(); distant.Clear(); pointed=null; useFire=false; selectedSupply=0; shop=false;
            StopRelief();stream=null;splashes=null;
            if(run){run.gameObject.SetActive(false);Destroy(run.gameObject);}
            solerRoot=null;solerLift=null;solerLiftLabel=null;solerGate=null;solerLiftDoorLeft=null;solerLiftDoorRight=null;solerLiftBarrier=null;
            solerDoors.Clear();solerPendingDoor=null;solerDoorBusy=false;solerDoorEnter=false;solerDoorExit=false;solerDoorWait=0;
            solerGateAmount=0;solerGateTargetOpen=false;solerLiftDoorAmount=0;solerLiftDoorTargetOpen=false;solerLiftMoving=false;solerLiftRiding=false;solerLiftTargetFloor=0;solerLiftStartY=0;solerLiftTargetY=0;solerLiftTravel=0;
            solerBuilt=false;solerInside=false;solerRoomSide=0;
            environment?.SetActive(false);
            ClearField();gente=null;encounter=null;stride=default;
            shadows=null; cargo=null;n=null;avatar=null;lamp.enabled=false;
            phone=started=third=back=running=busy=settled=endingBonus=false;
            service=toast=prompt="";toastTime=stepDelay=totalTime=serviceTime=floorSpeed=gait=invTimer=glitch=groundGuardTimer=0;
            puntoEres=puntoRavalet=puntoConstitucio=puntoBanus=puntoHortes=puntoVicent=puntoEmpedrat=puntoOeste=puntoAcera=puntoCentro=-1;walkStep=credits=0;mapTab=0;
        }
        public void Title()
        {
            DisconnectRoom();ClearInvite();ResetRun();Page(false);RefreshCover();walk=false;MostrarHistoria(false);front.gameObject.SetActive(true);SetMode(ScreenMode.Title);Stage();
        }
        void MostrarHistoria(bool activa)
        {
            desk.gameObject.SetActive(activa);
            if(city.Historia)city.Historia.gameObject.SetActive(activa);
        }
        public void StartRun(int seed,int actor,bool walk=false,bool chaseCam=false)
        {
            ResetRun(); this.walk=walk; role=actor=Mathf.Clamp(actor,0,Cabinet.Count-1); ResetCamera(chaseCam);
            front.gameObject.SetActive(false);MostrarHistoria(!walk);
            run=Group(transform,walk?"Paseo · Casco antiguo":"Viernes · "+seed);
            BuildManuelSolerInterior();
            n=new Night(seed,role);n.message=Say;
            n.announce=i=>{readDecree=i;Sound("radio");SetMode(ScreenMode.Decree);};
            player=Group(run,"Jugador");player.gameObject.layer=2;
            motor=player.gameObject.AddComponent<CharacterController>();motor.height=1.79f;motor.radius=.316f;
            motor.center=Vector3.up*.90f;motor.stepOffset=.355f;motor.skinWidth=.033f;motor.slopeLimit=50;motor.minMoveDistance=0;
            avatar=new Figure(player,role,profile.green,profile.badge);
            avatar.root.gameObject.SetActive(third);
            environment?.Configure(player);
            environment?.SetFollowTarget(player);
            environment?.SetActive(true);
            cargo=new Cargo();
            if(!walk){
                BeginStreet();
                cargo.Build(this,Group(run,"Encargos"));
                shadows=new Shadows(this,Group(run,"Entidades"));
            }
            var spawn=walk?new Vector3(-1,0,-8):new Vector3(0,0,-4.1f);
            spawn.y=Town.Ground(spawn)+.09f;
            Warp(spawn,walk?157:-76);
            if(sectorLoader)StartCoroutine(BeginSectorFollow());
            Physics.SyncTransforms();
            gente=new Pedestrians(this,run,seed);
            Resume();
            Say(walk?"Paseo libre   ·   J  Recorrer Ibi   /   N  Aceras   /   K  Mirador   /   Tab  Mapa":"Viernes, 20:00. El reloj arranca al salir de la plaza. Tab abre tu móvil.");
            UpdateRoute(); Sky(0);
        }
        System.Collections.IEnumerator BeginSectorFollow()
        {
            // Let the authored bootstrap floor settle for a few frames before
            // the first sector query. This avoids changing the physics island
            // during CharacterController activation on Safari.
            yield return new WaitForSeconds(4f);
            if(sectorLoader && player)sectorLoader.Prime(player);
        }
        public void Warp(Vector3 position,float yaw=0)
        {
            StowSupply();
            if(Relief.Active)StopRelief();
            // Resolve the floor before enabling the CharacterController. This
            // also makes a sector hand-off deterministic on touch devices.
            if(float.IsNaN(position.y)||float.IsInfinity(position.y)) position.y=0;
            var floor=Town.Ground(new Vector3(position.x,0,position.z));
            if(floor>position.y-8f && floor<position.y+32f) position.y=floor+.09f;
            stride=default;motor.enabled=false; player.position=safe=position; motor.enabled=true;
            this.yaw=yaw;pitch=third?9:4;floorSpeed=0;Look(0);
        }
        void SetMode(ScreenMode next)
        {
            if(next!=ScreenMode.Play)weaponWheelOpen=false;
            charge=0;
            if(StoryTouch)ClearStoryTouches();
            EndPortion();
            if(Relief.Active)StopRelief();
            mode=next;phone=false;LensMode();
            Time.timeScale=(live || mode==ScreenMode.Title || n==null)?1:0;
            skipLook=true;LockCursor();
        }
        public void Resume()=>SetMode(ScreenMode.Play);
        void LockCursor()
        {
            bool locked=live && !phone && !endOfWaves;
            Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!locked;
        }
        void OnApplicationFocus(bool focus)
        {
            if(!focus && StoryTouch)ClearStoryTouches();
            if(focus){skipLook=true;LockCursor();}
            else if(live&&!endOfWaves)SetMode(ScreenMode.Pause);
        }
        public TextMesh Label(Transform parent,string text,Vector3 localPos,float height,Color color)
        {
            var t=Group(parent,text,localPos).gameObject.AddComponent<TextMesh>();
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.characterSize=height/4.7f;t.fontSize=64;
            t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;t.fontStyle=FontStyle.Bold;
            t.text=text;t.color=color;
            var rend=t.GetComponent<MeshRenderer>();rend.sharedMaterial=letters;rend.shadowCastingMode=ShadowCastingMode.Off;
            return t;
        }
        public void Sound(string id)=>audioKit?.Play(id);
        public void Noise(Vector3 pos,float radius){shadows?.Hear(pos,radius);gente?.Alert(pos,radius);}
        public void Broke()=>n.BreakItem();
        public void Say(string text){
            if(text.StartsWith("05:")||text.StartsWith("06:")||text.StartsWith("Aviso"))Sound("radio");
            toast=text; toastTime=4.4f;
        }
        public void Complete(){
            int before=n.stage;n.Complete();
            if(before==n.stage)return;
            Sound("reward");SetMode(ScreenMode.Cards);
        }
        void Finish(bool redeem)
        {
            if(settled)return;
            settled=true; endingBonus=Bonus;
            credits=n.Close(redeem,endingBonus);
            if(credits>0)profile.Credit(n,credits);
            SetMode(ScreenMode.Results);Sound(credits>0?"reward":"double");
        }
        public bool Focus(Vector3 worldPos,float maxDist=2.3f)
        {
            var delta=worldPos-player.position;
            delta.y=0;
            return delta.sqrMagnitude<maxDist*maxDist &&
                Vector3.Dot(cam.transform.forward,(worldPos-cam.transform.position).normalized)>(third?.89f:.77f);
        }
        float NearbyThreat()
        {
            if(n==null)return 0;
            if(encounter==null)return shadows!=null&&shadows.chasing?1:0;
            float closest=32*32;
            Vector3 p=player.position;
            if(coOp){
                foreach(var z in swarm.Values)if(!z.falling)closest=Mathf.Min(closest,(z.last.Pos-p).sqrMagnitude);
            }else if(encounter.online){
                foreach(var o in opponents.Values)if(o.state.HP>0)closest=Mathf.Min(closest,(o.state.Position-p).sqrMagnitude);
            }else{
                foreach(var a in encounter.group)if(a!=null&&a.hp>0)closest=Mathf.Min(closest,(a.model.root.position-p).sqrMagnitude);
            }
            float approach=Mathf.InverseLerp(coOp?20:32,3,Mathf.Sqrt(closest));
            return Mathf.Max(approach,invTimer>0?1:encounter.hp<=35?.68f:0);
        }
        void Update()
        {
            UpdateMobileControls();
            environment?.SetActive(live);
            environment?.SetAudioGain(AmbienceGain);
            audioKit.SetEffects(audioMuted?0:effects.Gain,audioMuted?0:notices.Gain);
            RoomPump();
            audioKit.Score(encounter!=null&&encounter.online,coOp,NearbyThreat(),intermission,endOfWaves);
            // Sky() can be suspended while the settings panel is open.
            // Keep the entire mix, including the last rain and fountain, live.
            breeze.SetAudioLevel(AmbienceGain);
            if(shower)shower.volume=AmbienceGain*rain*.55f;
            audioKit.Tick(n==null,live && !walk && cargo.Music,live,n?.minutes??0,
                AmbienceGain,audioMuted?0:music.Gain,
                cam.transform.position,cargo!=null && !walk?cargo.SpeakerPos:default);
            if(ChatInput())return;
            if(mode==ScreenMode.Roster){UpdateRoster();return;}
            if(!endOfWaves&&(live || mode==ScreenMode.Title || mode==ScreenMode.Pause) && Down(Key.P)){OpenRoster();return;}
            if(n==null)Stage();
            if(mode==ScreenMode.Title){CoverKeys();return;}
            if(mode==ScreenMode.Lobby){
                if(editingNick)return;
                if(Down(Key.Escape))Title();
                else if(Down(Key.P)&&!joining)OpenRoster();
                else if(inviteRoom>0&&(Down(Key.Enter)||Down(Key.NumpadEnter)))ConnectSlot(inviteRoom);
                else if(Down(Key.Digit1))ConnectSlot(1);
                else if(Down(Key.Digit2))ConnectSlot(2);
                else if(Down(Key.Digit3))ConnectSlot(3);
                return;
            }
            if(roomNumber>0&&!endOfWaves&&(live||mode==ScreenMode.Pause)&&Down(Key.I))ShareRoom();
            if(!live){
                if(Down(Key.Escape)){
                    if(mode==ScreenMode.Pause || mode==ScreenMode.Close || mode==ScreenMode.Decree)Resume();
                    else if(mode==ScreenMode.Settings || mode==ScreenMode.Instructions){SaveOptions();SetMode(previous);}
                    else if(mode==ScreenMode.Album)Title();
                    else if(mode==ScreenMode.QuitRun)SetMode(ScreenMode.Pause);
                }
                else if(Down(Key.Enter) || Down(Key.NumpadEnter)){
                    if(mode==ScreenMode.Decree || mode==ScreenMode.Pause) Resume();
                    else if(mode==ScreenMode.Results)Title();
                }
                else if(mode==ScreenMode.Cards){
                    int i=Down(Key.Digit1)?0:Down(Key.Digit2)?1:Down(Key.Digit3)?2:-1;
                    if(i>=0)SelectCard(i);
                }
                return;
            }
            if(coOp&&endOfWaves){
                if(Down(Key.Enter)||Down(Key.Escape)||Down(Key.NumpadEnter)){Title();return;}
                return;
            }
            if(Down(Key.Escape)){if(phone){phone=false;LockCursor();skipLook=true;}else SetMode(ScreenMode.Pause);return;}
            bool pocketKey = encounter==null && !walk && Down(Key.I);
            if(encounter==null && (walk || !n.Incapacitated) && (Down(Key.Tab) || pocketKey)){
                EndPortion();
                if(Relief.Active)StopRelief();
                phone=pocketKey && mapTab!=2 || !phone;
                if(pocketKey){mapTab=2;OpenPocket(false);}
                skipLook=true;LockCursor();
            }
            float dt=Time.deltaTime;
            toastTime-=dt; invTimer-=dt;glitch-=dt;
            bool moving=(walk || !n.Incapacitated) && !phone && (TouchMoving || Held(Key.A)||Held(Key.D)||Held(Key.W)||Held(Key.S));
            running=moving && !exhausted && (Held(Key.LeftShift)||Held(Key.RightShift)) && (walk || n.CanRun(cargo.Heavy));
            if(!phone && Down(Key.L)){lamp.enabled=!lamp.enabled;Sound("switch");}
            CameraInput(dt);
            Look(dt);
            if(!Home)started=true;
            if(!walk){
                if(started)n.Tick(dt,running,moving,Home,shadows.chasing,lamp.enabled,service=="Banco" && busy);
                else n.Metabolize(dt,running,moving,false);
                if(!n.ended && live) UpdateSymptoms(dt);
            }
            if(n.ended){Finish(false);return;}
            if(!live)return;
            if(encounter!=null&&encounter.online&&encounter.hp<=0){
                CombatTick(dt);Sky(n.minutes);RefreshRadar(dt);return;
            }
            if(walk && !phone && encounter==null && myState==null){
                if(Down(Key.Digit6))Inspeccion(vistasBanus,ref puntoBanus,"Sanchis Banús","6");
                if(Down(Key.Digit7))Inspeccion(vistasConstitucio,ref puntoConstitucio,"Constitució","7");
                if(Down(Key.Digit9))Inspeccion(vistasEres,ref puntoEres,"Sant Josep y Les Eres","9");
                if(Down(Key.Digit8))Inspeccion(vistasRavalet,ref puntoRavalet,"Ravalet","8");
                else if(Down(Key.Z))Inspeccion(vistasHortes,ref puntoHortes,"Les Hortes","Z");
                else if(Down(Key.X))Inspeccion(vistasVicent,ref puntoVicent,"Sant Vicent","X");
                else if(Down(Key.T))Inspeccion(vistasEmpedrat,ref puntoEmpedrat,"Empedrat","T");
                else if(Down(Key.O))Inspeccion(vistasOeste,ref puntoOeste,"Oeste","O");
            }
            void Inspeccion((float x,float z,float giro,float inclinacion,string nombre)[] vistas,
                ref int indice,string ruta,string tecla){
                bool volver=Held(Key.LeftShift)||Held(Key.RightShift);
                int n=vistas.Length;
                indice=volver?(Mathf.Max(0,indice)+n-1)%n:(indice+1)%n;
                var vista=vistas[indice];
                var punto=new Vector3(vista.x,0,vista.z);
                punto.y=Town.Ground(punto)+.12f;
                Warp(punto,vista.giro);pitch=vista.inclinacion;
                Say($"{ruta} {indice+1}/{n} · {vista.nombre}   /   {tecla} · Siguiente   Mayús {tecla} · Anterior");
            }
            if(walk && !phone && encounter==null && myState==null && Down(Key.N)){
                bool volver=Held(Key.LeftShift)||Held(Key.RightShift);
                puntoAcera=volver?(Mathf.Max(0,puntoAcera)+6)%7:(puntoAcera+1)%7;
                var (x,z,angulo,nombre)=puntoAcera switch {
                    0=>(179f,85f,51f,"Centro"),
                    1=>(906f,246f,111f,"Rotonda este"),
                    2=>(-389f,1011f,170f,"Cruce oeste"),
                    3=>(171f,480f,28f,"Arbolado sur"),
                    4=>(-537f,641f,144f,"Avenida"),
                    5=>(1f,-66f,230f,"Major"),
                    _=>(311f,-218f,157f,"Vilanova")
                };
                var vista=new Vector3(x,0,z);
                vista.y=Town.Ground(vista)+.12f;
                Warp(vista,angulo);
                Say($"Aceras {puntoAcera+1}/7 · {nombre}   /   N · Siguiente   Mayús N · Anterior");
            }
            if(walk && !phone && encounter==null && myState==null && (Down(Key.J)||Down(Key.K))){
                if(Down(Key.K))puntoEres=puntoRavalet=puntoConstitucio=puntoBanus=puntoHortes=puntoVicent=puntoEmpedrat=puntoOeste=puntoAcera=-1;
                // J recorre el sector en orden. K deja la iglesia como próxima parada.
                const int paradas=42;
                bool volver=Held(Key.LeftShift)||Held(Key.RightShift);
                puntoCentro=Down(Key.K)?-1:volver?(Mathf.Max(0,puntoCentro)+paradas-1)%paradas:(puntoCentro+1)%paradas;
                Vector3 view;
                float angle,tilt;
                string place;
                switch(puntoCentro){
                    case 0:view=new Vector3(74.88f,7.58f,-208.24f);angle=74;tilt=-20;place="1A   ·   Iglesia de la Transfiguración";break;
                    case 1:view=new Vector3(72.76f,7,-199.05f);angle=-113;tilt=-7;place="1A   ·   Plaça de l’Església";break;
                    case 2:view=new Vector3(49.6f,7,-209.55f);angle=-145;tilt=-14;place="1A   ·   Casal Fester y Sant Antoni";break;
                    case 3:view=new Vector3(19,6.8f,-209.6f);angle=170;tilt=-13;place="1B   ·   Plaça de les Corts";break;
                    case 4:view=new Vector3(15.85f,0,-208.97f);angle=61;tilt=-6;place="1B   ·   Archivo Municipal";break;
                    case 5:view=new Vector3(14.55f,6.8f,-196.4f);angle=-19;tilt=-6;place="1C   ·   Carrer Major";break;
                    case 6:view=new Vector3(14.44f,0,-181.84f);angle=-42;tilt=-8;place="1C   ·   Major 6";break;
                    case 7:view=new Vector3(12.18f,0,-162.04f);angle=-3.56f;tilt=-6;place="Major   ·   Pedro Montagur";break;
                    case 8:view=new Vector3(9.74f,0,-122.87f);angle=176.4f;tilt=-9;place="Major   ·   Quatre Cantons";break;
                    case 9:view=new Vector3(2.84f,0,-81.5f);angle=20;tilt=-12;place="Major   ·   Maseros y farmacia";break;
                    case 10:view=new Vector3(1.05f,0,-67.31f);angle=146;tilt=-9;place="Major   ·   Farmacia Olivares";break;
                    case 11:view=new Vector3(-1.88f,0,-58.56f);angle=23;tilt=-6;place="Major   ·   Inmobiliaria Guillem";break;
                    case 12:view=new Vector3(-2.51f,0,-49.33f);angle=-153;tilt=-18;place="Major   ·   Boca Pizza";break;
                    case 13:view=new Vector3(-4.60f,0,-25.7f);angle=-127;tilt=-8;place="La Palla   ·   Pastelería Rico";break;
                    case 14:view=new Vector3(-15.55f,0,16.3f);angle=23;tilt=-19;place="La Palla   ·   Hotel Plata";break;
                    case 15:view=new Vector3(-16.29f,0,29.24f);angle=15;tilt=-18;place="Sant Roc   ·   Hotel Plata";break;
                    case 16:view=new Vector3(85.82f,0,-204.03f);angle=81f;tilt=-11f;place="Iglesia   ·   Escalinata";break;
                    case 17:view=new Vector3(19.12f,0,-210.17f);angle=170f;tilt=-16f;place="Les Corts   ·   Los Arge";break;
                    case 18:view=new Vector3(287.393f,0,-147.41f);angle=-14.433f;tilt=-12f;place="Les Eres   ·   Ayuntamiento";break;
                    case 19:view=new Vector3(272.56f,0,-141.934f);angle=47.266f;tilt=-13f;place="Les Eres   ·   Ayuntamiento de perfil";break;
                    case 20:view=new Vector3(300.13f,0,-189.96f);angle=158f;tilt=-6f;place="Joaquín Vilanova   ·   Subida";break;
                    case 21:view=new Vector3(326.655f,0,-253.612f);angle=-106f;tilt=-6f;place="Vilanova   ·   La Morenilla";break;
                    case 22:view=new Vector3(391.34f,0,-417.37f);angle=179f;tilt=-6f;place="Vilanova   ·   Hacia la sierra";break;
                    case 23:view=new Vector3(700f,0,-105f);angle=-56f;tilt=-4f;place="Juan Carlos I   ·   Inicio";break;
                    case 24:view=new Vector3(585f,0,-19f);angle=46f;tilt=-7f;place="Juan Carlos I   ·   Este";break;
                    case 25:view=new Vector3(175f,0,257f);angle=57f;tilt=-6f;place="Juan Carlos I   ·   Centro";break;
                    case 26:view=new Vector3(-88f,0,442f);angle=108f;tilt=-5f;place="Juan Carlos I   ·   Rafael Alberti";break;
                    case 27:view=new Vector3(-245f,0,544f);angle=158f;tilt=-5f;place="Juan Carlos I   ·   Oeste";break;
                    case 28:view=new Vector3(-448.93f,0,-145.24f);angle=-95f;tilt=-14f;place="San Miguel   ·   Camino";break;
                    case 29:view=new Vector3(-660.99f,0,-96.82f);angle=-66.2f;tilt=-8f;place="San Miguel   ·   Curva";break;
                    case 30:view=new Vector3(-620f,0,-155f);angle=-84.12f;tilt=-24.59f;place="San Miguel   ·   Explanada";break;
                    case 31:view=new Vector3(-627f,0,-151f);angle=108f;tilt=3f;place="San Miguel   ·   Mirador";break;
                    case 32:view=new Vector3(250.1f,0,-329.94f);angle=-174f;tilt=-19f;place="Santa Lucía   ·   Subida";break;
                    case 33:view=new Vector3(241.23f,0,-383.2f);angle=-163f;tilt=-20f;place="Santa Lucía   ·   Última rampa";break;
                    case 34:view=new Vector3(232f,0,-404f);angle=-174f;tilt=-25f;place="Santa Lucía   ·   Atrio";break;
                    case 35:view=new Vector3(222.7f,0,-420.12f);angle=-29f;tilt=4f;place="Santa Lucía   ·   Mirador";break;
                    case 36:view=new Vector3(31.03f,0,-17.28f);angle=167f;tilt=-7f;place="Manuel Soler · Cancela";break;
                    case 37:view=new Vector3(51f,0,-11.6f);angle=172f;tilt=-17f;place="Manuel Soler · Balcones";break;
                    case 38:view=new Vector3(-8.7f,0,-3.3f);angle=-70f;tilt=-5f;place="La Palla · Portal 14";break;
                    case 39:view=new Vector3(-24.4f,0,76.1f);angle=87f;tilt=-9f;place="Sant Roc · Dos cancelas";break;
                    case 40:view=new Vector3(-20.1f,0,51f);angle=-24f;tilt=-18f;place="Sant Roc · Bloque azul";break;
                    case 41:view=new Vector3(-8.9f,0,24.3f);angle=83f;tilt=-8f;place="La Palla · Toldo y mirador";break;
                    default:view=new Vector3(-145.24f,93.22f,-968.76f);angle=9;tilt=5;place="Mirador norte";break;
                }
                view.y=Town.Ground(view)+.12f;
                Warp(view,angle);pitch=tilt;
                Say(place+(puntoCentro<0?"   /   J   Iglesia":"   /   J   Siguiente   ·   Mayús J   Anterior"));
            }
            Move(dt);
            gente?.Tick(dt);
            TrackCamera();
            if(encounter!=null){CombatTick(dt);Sky(n.minutes);RefreshRadar(dt);return;}
            if(!walk) ScanSupplies(dt);
            if(!phone && (walk || !n.Incapacitated)){
                if(!walk && Down(Key.M))StowSupply();
                bool handling = !walk && (TryRelief(dt,moving) || SupplyInput(dt,moving));
                if(!handling)Care(dt,moving);
                if(!walk && live)cargo.Tick(dt,!handling);
            }else{serviceTime=0;busy=false;service="";if(!walk)cargo.Tick(dt,false);}
            InteriorTick(dt);
            if(!live)return;
            if(walk){
                if(walkStep<Tour.Length && Vector3.Distance(player.position,Points[Tour[walkStep]])<10){
                    Sound("reward");walkStep++;
                    Say(walkStep==1?"Iglesia de la Transfiguración. Sigue hacia Los Arge.":walkStep==2?"Plaza de las Cortes. Regresa a la Palla.":"Paseo completado. Pulsa Esc para volver.");
                }
            }else{
                float hp=n.health;
                shadows.Tick(dt);
                if(hp>n.health){
                    invTimer=.55f;
                    EndPortion();
                    if(Relief.Active)StopRelief();
                }
                if(n.drift>=20 && glitch< -16)glitch=.2f;
                if(n.ended){Finish(false);return;}
            }
            UpdateRoute();Sky(n.minutes);RefreshRadar(dt);
#if UNITY_EDITOR
            DebugControls();
#endif
        }
        void FixedUpdate(){ if(live && !walk){cargo.FixedTick(Time.fixedDeltaTime);CheckThrows();} }
        void Look(float dt)
        {
            var delta=Mouse.current!=null?Mouse.current.delta.ReadValue():Vector2.zero;
            if(StoryTouch && storyTouchFrame)
                delta=MobileLook*(touchSensitivity/Mathf.Max(.03f,sensitivity));
            else if(MobileTouchMode)delta+=MobileLook;
            if(!phone && !skipLook && (walk || !cargo.RotateHeld) && dt>0){
                float turnRate=120*LookScale;delta*=LookScale;
                float horizontal=(Held(Key.RightArrow)?1:0)-(Held(Key.LeftArrow)?1:0);
                float vertical=(Held(Key.DownArrow)?1:0)-(Held(Key.UpArrow)?1:0);
                float turn=delta.x*sensitivity+horizontal*turnRate*dt;
                if(!walk)n.LoseBalance(Mathf.Abs(turn));
                yaw-=turn;
                pitch=Mathf.Clamp(pitch-delta.y*sensitivity+vertical*turnRate*.60f*dt,-79,79);
            }
            skipLook=false;
            player.rotation=Quaternion.Euler(0,yaw,0);
            TrackCamera();
        }
        void TrackCamera()=>PlaceCamera();
        void Move(float dt)
        {
            // Interior lift and door transitions own the controller while the
            // cabin or leaf is moving. Avoid feeding a disabled controller a
            // second Move call on the same frame.
            if (solerLiftMoving || solerDoorBusy) { stride = default; return; }
            var axes=Vector3.zero;
            if(!phone && !chatOpen)
            {
                if(TouchMoving)
                {
                    axes=new Vector3(MobileMove.x,0,MobileMove.y);
                    if(walk)axes.Normalize();
                }
                else axes=new Vector3((Held(Key.A)?1:0)-(Held(Key.D)?1:0),0,(Held(Key.W)?1:0)-(Held(Key.S)?1:0)).normalized;
            }
            float speed=running?Stride.RunSpeed:Stride.WalkSpeed;
            if(!walk) ImpairedMovement(ref axes,ref speed,dt);
            if(motor.isGrounded){floorSpeed=-2;safe=player.position;
                if((walk || !n.Incapacitated) && !phone && !chatOpen && Down(Key.Space) && (walk || !cargo.Loaded))floorSpeed=5.1f;}
            floorSpeed=Mathf.Max(-30,floorSpeed-dt*18);
            if(phone||chatOpen)stride=default;
            var travel=stride.Step(player.rotation*axes*speed,dt,motor.isGrounded,!walk&&cargo.Loaded);
            travel=Termino.Slide(player.position,travel,dt);
            var prior=player.position;
            motor.Move((travel+Vector3.up*floorSpeed)*dt);
            // A WebGL physics island can briefly lose contact while meshes
            // are uploaded. Recover against the authored terrain before the
            // capsule can visibly sink or fall through a street.
            groundGuardTimer-=dt;
            if(groundGuardTimer<=0){
                groundGuardTimer=.12f;
                var authoredFloor=Town.Ground(new Vector3(player.position.x,0,player.position.z));
                if(authoredFloor>-410 && player.position.y<authoredFloor-.65f){
                    Warp(new Vector3(player.position.x,authoredFloor+.12f,player.position.z),yaw);
                }
            }
            // A glancing collision can push the controller sideways past the edge.
            if(Termino.Margin(player.position)<.08f && Termino.Margin(prior)>=.08f)
                motor.Move(prior-player.position);
            bool warped=floorSpeed< -20 || player.position.y< -410;
            if(warped)Warp(safe+Vector3.up*.16f,yaw);
            float pace=new Vector2(motor.velocity.x,motor.velocity.z).magnitude;
            if(third){
                // Incluir la inercia de Stride y la corrección del borde,
                // excluyendo el desplazamiento artificial de un rescate.
                var velocity=dt>0 && !warped?(player.position-prior)/dt:Vector3.zero;
                velocity.y=0;
                // Al bajar un peldaño la cápsula puede perder suelo durante
                // unos fotogramas. Mantener el paso sin alterar la gravedad.
                bool stepDown=floorSpeed<=-2 && floorSpeed>=-4 && prior.y<=safe.y+.02f &&
                              player.position.y>=safe.y-.28f;
                avatar.loadPoint=encounter!=null?Grip():walk?null:inHand!=null?SupplyTarget:cargo.HeldPosition;
                avatar.Animate(dt,Mathf.Min(velocity.magnitude,Stride.RunSpeed),encounter!=null || (!walk && (cargo.Loaded || inHand!=null)),service=="Banco" && busy,
                    player.InverseTransformDirection(velocity),!motor.isGrounded&&!stepDown&&Mathf.Abs(floorSpeed)>2.1f,pitch);
                if(!walk) SymptomPose();
            }
            if(pace>.08f && motor.isGrounded){
                gait+=dt*pace*3.1f;stepDelay-=dt;
                if(stepDelay<=0){
                    stepDelay=Stride.StepTime(pace);Sound("step");
                    if(running)Noise(player.position,n.Has("R4")?6:10);
                    if(n.bladder>=85){Sound("step");Noise(player.position,5);}
                    if(n.energy<23 && running)Sound("breath");
                }
            }else gait=0;
        }
    }
}
