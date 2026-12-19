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
        public BakedTown city;
        Material letters;
        [NonSerialized] public Transform player;
        [NonSerialized] public Light lamp;
        [NonSerialized] public Night n;
        [NonSerialized] public Cargo cargo;
        [NonSerialized] public Town town;
        [NonSerialized] public Shadows shadows;
        [NonSerialized] public bool running,busy;
        public enum ScreenMode { Title, Play, Pause, Cards, Decree, Close, QuitRun, Results, Settings, Album, Instructions, Roster }
        ScreenMode mode,previous;
        CharacterController motor;
        Figure avatar;
        Figure[] cast;
        Transform run, front, desk;
        Profile profile;
        Soundtrack audioKit;
        Breeze breeze;
        Material sky;
        bool phone,started,third,walk,back,settled,endingBonus,skipLook;
        float pitch,yaw,floorSpeed,gait,stepDelay,invTimer,toastTime,serviceTime,totalTime,glitch;
        int role,walkStep,credits,readDecree;
        string seedField="2712",toast="",prompt="",service="";
        Vector3 safe;
        float sensitivity,musicVol,effectsVol;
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
        static bool Down(Key k) => Keyboard.current!=null && Keyboard.current[k].wasPressedThisFrame;
        static bool Held(Key k) => Keyboard.current!=null && Keyboard.current[k].isPressed;
        void Awake()
        {
            Application.targetFrameRate=60;
            profile=Profile.Load();
            ReadOptions();
            sky=new Material(Resources.Load<Shader>("Cielo"));
            RenderSettings.skybox=sky;RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.sun=sun;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
            var cull=new float[32]; cull[0]=395;cull[8]=780;cam.layerCullDistances=cull;cam.layerCullSpherical=true;
            cam.farClipPlane=3100;cam.nearClipPlane=.045f;cam.clearFlags=CameraClearFlags.Skybox;
            town=new Town();
            if(!city || city.roads==null || city.roads.Length==0){Debug.LogError("La escena requiere el prefab geográfico de Ibi.");enabled=false;return;}
            town.Attach(city);
            Debug.Log("[TT] "+Application.version+" • Ibi • "+city.roads.Length+" trazados • "+city.decorative.Length+" fuentes ornamentales");
            breeze=new Breeze(transform,town.decorative,town.trees,town.fountains,town.faces);
            letters=new Material(Resources.Load<Shader>("Letters"));
            letters.mainTexture=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").material.mainTexture;
            foreach(var t in GetComponentsInChildren<TextMesh>(true))t.GetComponent<MeshRenderer>().sharedMaterial=letters;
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
            var key=Group(front,"Luz de portada",new Vector3(-1.25f,2.4f,-5.75f)).gameObject.AddComponent<Light>();
            key.type=LightType.Point;key.range=7;key.intensity=11;key.color=new Color(1,.83f,.64f);
            var fill=Group(front,"Contraluz",new Vector3(1.7f,2.6f,-.2f)).gameObject.AddComponent<Light>();
            fill.type=LightType.Point;fill.range=6;fill.intensity=9;fill.color=new Color(.32f,.84f,1);
            role=Mathf.Clamp(PlayerPrefs.GetInt("tt_actor",0),0,Cabinet.Count-1);
            cast=new Figure[3];
            RefreshCover();
            audioKit=new Soundtrack(transform);
            BuildNetwork();
            if(oldTown)StartRun(2712,role,true,true);
            else Title();
        }
        void ReadOptions()
        {
            sensitivity=PlayerPrefs.GetFloat("tt_aim",.112f);
            effectsVol=PlayerPrefs.GetFloat("tt_fx",.67f); musicVol=PlayerPrefs.GetFloat("tt_tune",.35f);
            sway=PlayerPrefs.GetInt("tt_sway",1)==1; flash=PlayerPrefs.GetInt("tt_fxlight",1)==1;
        }
        void SaveOptions()
        {
            PlayerPrefs.SetFloat("tt_aim",sensitivity); PlayerPrefs.SetFloat("tt_fx",effectsVol); PlayerPrefs.SetFloat("tt_tune",musicVol);
            PlayerPrefs.SetInt("tt_sway",sway?1:0); PlayerPrefs.SetInt("tt_fxlight",flash?1:0); PlayerPrefs.Save();
        }
        void OnDestroy()
        {
            Time.timeScale=1; Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
            audioKit?.Dispose();breeze?.Dispose();town?.Dispose();Studio.Release(); if(sky) Destroy(sky);if(letters) Destroy(letters);if(fade)Destroy(fade);
        }
        void ResetRun()
        {
            if(run){run.gameObject.SetActive(false);Destroy(run.gameObject);}
            shadows=null; cargo=null;n=null;avatar=null;lamp.enabled=false;
            phone=started=third=back=running=busy=settled=endingBonus=false;
            service=toast=prompt="";toastTime=stepDelay=totalTime=serviceTime=floorSpeed=gait=invTimer=glitch=0;
            walkStep=credits=0;mapTab=0;
        }
        public void Title()
        {
            ResetRun();RefreshCover();walk=false;desk.gameObject.SetActive(false);front.gameObject.SetActive(true);SetMode(ScreenMode.Title);Stage();
        }
        public void StartRun(int seed,int actor,bool walk=false,bool chaseCam=false)
        {
            ResetRun(); this.walk=walk; role=actor=Mathf.Clamp(actor,0,Cabinet.Count-1); third=chaseCam;
            front.gameObject.SetActive(false);desk.gameObject.SetActive(true);
            run=Group(transform,walk?"Paseo · Casco antiguo":"Viernes · "+seed);
            n=new Night(seed,role);n.message=Say;
            n.announce=i=>{readDecree=i;Sound("radio");SetMode(ScreenMode.Decree);};
            player=Group(run,"Jugador");player.gameObject.layer=2;
            motor=player.gameObject.AddComponent<CharacterController>();motor.height=1.79f;motor.radius=.316f;
            motor.center=Vector3.up*.90f;motor.stepOffset=.355f;motor.skinWidth=.033f;motor.slopeLimit=50;motor.minMoveDistance=0;
            avatar=new Figure(player,role,profile.green,profile.badge);
            avatar.root.gameObject.SetActive(third);
            cargo=new Cargo();
            if(!walk){
                cargo.Build(this,Group(run,"Encargos"));
                shadows=new Shadows(this,Group(run,"Entidades"));
            }
            Warp(walk?new Vector3(-1,.091f,-8):new Vector3(0,.09f,-4.1f),walk?157:-76);
            Physics.SyncTransforms();
            Resume();
            Say(walk?"Sigue las flechas hasta la plaza de la Iglesia. Tab abre el mapa.":"Viernes, 20:00. El reloj arranca al salir de la plaza. Tab abre tu móvil.");
            UpdateRoute(); Sky(0);
        }
        public void Warp(Vector3 position,float yaw=0)
        {
            motor.enabled=false; player.position=safe=position; motor.enabled=true;
            this.yaw=yaw;pitch=third?9:4;floorSpeed=0;Look(0);
        }
        void SetMode(ScreenMode next)
        {
            mode=next;phone=false;
            Time.timeScale=(live || mode==ScreenMode.Title || n==null)?1:0;
            skipLook=true;LockCursor();
        }
        public void Resume()=>SetMode(ScreenMode.Play);
        void LockCursor()
        {
            bool locked=live && !phone;
            Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!locked;
        }
        void OnApplicationFocus(bool focus)
        {
            if(focus){skipLook=true;LockCursor();}
            else if(live)SetMode(ScreenMode.Pause);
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
        public void Noise(Vector3 pos,float radius)=>shadows?.Hear(pos,radius);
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
        void Sky(float minutes)
        {
            float dawn=Mathf.InverseLerp(595,659,minutes);
            float darkness=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,230,minutes))*(1-dawn);
            sky.SetFloat("_Night",darkness);sky.SetFloat("_Dawn",dawn);
            sun.transform.rotation=Quaternion.Euler(23+darkness*18,142+minutes*.185f,0);
            sun.color=Color.Lerp(new Color(1,.758f,.51f),new Color(.49f,.65f,.96f),darkness);
            sun.intensity=Mathf.Lerp(1.63f,.50f,darkness);
            RenderSettings.ambientSkyColor=Color.Lerp(new Color(.65f,.69f,.86f),new Color(.22f,.3f,.52f),darkness);
            RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.69f,.56f,.58f),new Color(.19f,.22f,.33f),darkness);
            RenderSettings.ambientGroundColor=Color.Lerp(new Color(.4f,.31f,.28f),new Color(.08f,.1f,.16f),darkness);
            RenderSettings.fogColor=Color.Lerp(new Color(.97f,.705f,.553f),new Color(.14f,.22f,.345f),darkness);
            RenderSettings.fogDensity=(n!=null && n.drift>=60)?.024f:Mathf.Lerp(.0013f,.0078f,darkness);
            breeze?.Tick(Time.deltaTime,cam.transform.position,effectsVol,darkness);
            town.LightUp(minutes>=120 && minutes<636 && (n==null || n.decree!=3),darkness,cam.transform.position);
        }
        void Stage()
        {
            cam.fieldOfView=37;
            float time=Time.unscaledTime;
            cam.transform.position=new Vector3(-.45f+Mathf.Sin(time*.14f)*.105f,1.24f,-7.55f);
            cam.transform.LookAt(new Vector3(-1.16f,.92f,-2.5f));
            for(int i=0;i<3;i++){
                int position=i;
                var p=cast[i];
                p.root.localPosition=new Vector3(position==0?0:position==1?1.01f:-1.01f,.01f,position==0?-3.32f:-2.46f);
                p.root.rotation=Quaternion.Euler(0,position==1?213:position==2?161:184,0);
                p.Animate(Time.unscaledDeltaTime,0);
            }
            Sky(135);
        }
        void Update()
        {
            audioKit.Tick(n==null,live && !walk && cargo.Music,live,n?.minutes??0,effectsVol,musicVol,cam.transform.position,cargo!=null && !walk?cargo.SpeakerPos:default);
            if(mode==ScreenMode.Roster){UpdateRoster();return;}
            if((live || mode==ScreenMode.Title || mode==ScreenMode.Pause) && Down(Key.P)){OpenRoster();return;}
            if(n==null)Stage();
            if(!live){
                if(Down(Key.Escape)){
                    if(mode==ScreenMode.Pause || mode==ScreenMode.Close || mode==ScreenMode.Decree)Resume();
                    else if(mode==ScreenMode.Settings || mode==ScreenMode.Instructions){SaveOptions();SetMode(previous);}
                    else if(mode==ScreenMode.Album)Title();
                    else if(mode==ScreenMode.QuitRun)SetMode(ScreenMode.Pause);
                }
                else if(Down(Key.Enter) || Down(Key.NumpadEnter)){
                    if(mode==ScreenMode.Title)Begin();
                    else if(mode==ScreenMode.Decree || mode==ScreenMode.Pause) Resume();
                    else if(mode==ScreenMode.Results)Title();
                }
                else if(mode==ScreenMode.Cards || mode==ScreenMode.Title){
                    int i=Down(Key.Digit1)?0:Down(Key.Digit2)?1:Down(Key.Digit3)?2:-1;
                    if(i>=0){if(mode==ScreenMode.Cards)SelectCard(i);else {role=i;RefreshCover();}}
                }
                return;
            }
            if(Down(Key.Escape)){if(phone){phone=false;LockCursor();skipLook=true;}else SetMode(ScreenMode.Pause);return;}
            if(Down(Key.Tab)){phone=!phone;skipLook=true;LockCursor();}
            float dt=Time.deltaTime;
            toastTime-=dt; invTimer-=dt;glitch-=dt;
            bool moving=!phone && (Held(Key.A)||Held(Key.D)||Held(Key.W)||Held(Key.S));
            running=moving && (Held(Key.LeftShift)||Held(Key.RightShift)) && (walk || n.CanRun(cargo.Heavy));
            if(!phone && Down(Key.L)){lamp.enabled=!lamp.enabled;Sound("switch");}
            if(!phone && Down(Key.V)){third=!third; avatar.root.gameObject.SetActive(third);}
            Look(dt);
            if(!Home)started=true;
            if(started && !walk)n.Tick(dt,running,moving,Home,shadows.chasing,lamp.enabled,service=="Banco" && busy);
            if(n.ended){Finish(false);return;}
            if(!live)return;
            Move(dt);
            TrackCamera();
            if(!phone){
                Care(dt,moving);
                if(!walk && live)cargo.Tick(dt);
            }else{serviceTime=0;busy=false;service="";if(!walk)cargo.Tick(dt,false);}
            if(!live)return;
            if(walk){
                if(walkStep<Tour.Length && Vector3.Distance(player.position,Points[Tour[walkStep]])<10){
                    Sound("reward");walkStep++;
                    Say(walkStep==1?"Iglesia de la Transfiguración. Sigue hacia Los Arge.":walkStep==2?"Plaza de las Cortes. Regresa a la Palla.":"Paseo completado. Pulsa Esc para volver.");
                }
            }else{
                float hp=n.health;
                shadows.Tick(dt);
                if(hp>n.health)invTimer=.55f;
                if(n.drift>=20 && glitch< -16)glitch=.2f;
                if(n.ended){Finish(false);return;}
            }
            UpdateRoute();Sky(n.minutes);
#if UNITY_EDITOR
            DebugControls();
#endif
        }
        void FixedUpdate(){ if(live && !walk) cargo.FixedTick(Time.fixedDeltaTime); }
        void Look(float dt)
        {
            var delta=Mouse.current!=null?Mouse.current.delta.ReadValue():Vector2.zero;
            if(!phone && !skipLook && (walk || !cargo.RotateHeld) && dt>0){
                yaw+=delta.x*sensitivity; pitch=Mathf.Clamp(pitch-delta.y*sensitivity,-79,79);
            }
            skipLook=false;
            player.rotation=Quaternion.Euler(0,yaw,0);
            TrackCamera();
        }
        void TrackCamera()
        {
            cam.fieldOfView=third?66:73;
            float y=1.577f+(sway?Mathf.Sin(gait)*.027f:0);
            Vector3 eye=player.position+Vector3.up*y;
            var rot=Quaternion.Euler(pitch,yaw,flash && glitch>0?Mathf.Sin(glitch*56)*1.3f:0);
            if(third){
                Vector3 offset=rot*new Vector3(.77f,-.015f,-3.55f);
                if(Physics.SphereCast(eye,.19f,offset.normalized,out var hit,offset.magnitude,1,QueryTriggerInteraction.Ignore))
                    offset=offset.normalized*Mathf.Max(.08f,hit.distance-.12f);
                eye+=offset;
                avatar.root.gameObject.SetActive(offset.magnitude>.62f);
            }
            cam.transform.SetPositionAndRotation(eye,rot);
        }
        void Move(float dt)
        {
            var axes=phone?Vector3.zero:new Vector3((Held(Key.D)?1:0)-(Held(Key.A)?1:0),0,(Held(Key.W)?1:0)-(Held(Key.S)?1:0)).normalized;
            float speed=running?6:3.34f;
            if(motor.isGrounded){floorSpeed=-2;safe=player.position;
                if(!phone && Down(Key.Space) && (walk || !cargo.Loaded))floorSpeed=5.1f;}
            floorSpeed=Mathf.Max(-30,floorSpeed-dt*18);
            motor.Move((player.rotation*axes*speed+Vector3.up*floorSpeed)*dt);
            if(floorSpeed< -20 || player.position.y< -410)Warp(safe+Vector3.up*.16f,yaw);
            float pace=axes.magnitude*speed;
            if(third){
                var velocity=motor.velocity;velocity.y=0;
                avatar.loadPoint=walk?null:cargo.HeldPosition;
                avatar.Animate(dt,Mathf.Min(velocity.magnitude,speed),!walk && cargo.Loaded,service=="Banco" && busy,
                    player.InverseTransformDirection(velocity),!motor.isGrounded&&Mathf.Abs(floorSpeed)>2.1f,pitch);
            }
            if(pace>0 && motor.isGrounded){
                gait+=dt*pace*3.1f;stepDelay-=dt;
                if(stepDelay<=0){
                    stepDelay=running?.285f:.432f;Sound("step");
                    if(running)Noise(player.position,n.Has("R4")?6:10);
                    if(n.bladder>=85){Sound("step");Noise(player.position,5);}
                    if(n.energy<23 && running)Sound("breath");
                }
            }else gait=0;
        }
    }
}
