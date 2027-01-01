using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;
namespace TT
{
    public sealed partial class Friday
    {
        int coverRole=-1, candidate, demonstration;
        bool fullLook;
        float turn;
        Transform booth;
        Figure model;
        ScreenMode origin;
        Vector3 savedEye;
        Quaternion savedLook;
        float savedFov;
        int savedLayers;
        CameraClearFlags savedFlags;
        Color savedBackdrop;
        bool savedFog;

        static void Retire(Figure figure){
            if(figure==null || !figure.root)return;
            figure.root.gameObject.SetActive(false);Destroy(figure.root.gameObject);
        }
        void CoverStep(int direction){
            role=(role+direction+Cabinet.Count)%Cabinet.Count;
            RefreshCover();Stage();
        }
        void RefreshCover(){
            if(coverRole==role)return;
            coverRole=role;
            for(int i=0;i<3;i++){
                Retire(cast[i]);
                int actor=(role+i)%Cabinet.Count;
                cast[i]=new Figure(front,actor,profile.green,profile.badge);
                cast[i].root.name=Names[actor];
            }
        }
        // The motor and run are never replaced when a teammate takes over.
        public bool SwitchActor(int id){
            if(!Cabinet.Valid(id)||n==null||n.ended||!player)return false;
            if(id==n.actor)return true;
            var next=new Figure(player,id,profile.green,profile.badge);
            next.root.name=Names[id];
            if(!n.ChangeActor(id)){Retire(next);return false;}
            role=id;Retire(avatar);avatar=next;
            avatar.root.gameObject.SetActive(third);
            avatar.loadPoint=walk?null:cargo.HeldPosition;
            for(int j=0;j<5;j++)avatar.Animate(.05f,0,!walk && cargo.Loaded,service=="Banco" && busy,default,false,pitch);
            shadows?.Recast();
            Say(Names[id]+"   /   "+(walk?Roles[id]:Skills[id]));
            return true;
        }
        public void OpenRoster(){
            if(mode!=ScreenMode.Title&&mode!=ScreenMode.Pause&&mode!=ScreenMode.Lobby&&!live)return;
            origin=mode;
            savedEye=cam.transform.position;savedLook=cam.transform.rotation;savedFov=cam.fieldOfView;
            savedLayers=cam.cullingMask;savedFlags=cam.clearFlags;savedBackdrop=cam.backgroundColor;savedFog=RenderSettings.fog;
            SetMode(ScreenMode.Roster);Time.timeScale=0;RenderSettings.fog=false;
            cam.cullingMask=1<<10;cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=Hex("304157");
            booth=Group(transform,"Probador",new Vector3(0,440,0));
            void Spot(Vector3 p,Color c,float power){
                var l=Group(booth,"Foco",p).gameObject.AddComponent<Light>();
                l.type=LightType.Point;l.cullingMask=1<<10;l.range=5;l.color=c;l.intensity=power;
            }
            Spot(new Vector3(-1.36f,2.24f,-1.62f),new Color(1,.87f,.75f),3.7f);
            Spot(new Vector3(1.34f,1.56f,-1.2f),new Color(.74f,.85f,1f),1.95f);
            Spot(new Vector3(.69f,2.41f,1.07f),new Color(.54f,1f,.96f),5.65f);
            Shape(booth,"1E2B41",0,-.055f,0,1.38f,.099f,1.38f,2).gameObject.layer=10;
            Shape(booth,"56E0CD",0,-.047f,0,1.4f,.011f,1.4f,2,true).gameObject.layer=10;
            demonstration=0;fullLook=false;ChoosePreview(role);
        }
        public void ChoosePreview(int id){
            if(!booth)return;
            Retire(model);candidate=(id+Cabinet.Count)%Cabinet.Count;turn=0;
            model=new Figure(booth,candidate,profile.green,profile.badge);
            foreach(var tr in model.root.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=10;
            PosePreview();
        }
        void PosePreview(){
            float height=Mathf.Max(720,1280/cam.aspect);
            float visible=(fullLook?3.04f:.76f)*height/720;
            float dist=fullLook?3.9f:1.55f;
            float x=-(924-640)*visible/height;
            cam.fieldOfView=2*Mathf.Atan2(visible*.5f,dist)*Mathf.Rad2Deg;
            float focus=fullLook?.80f:candidate==Cabinet.Maria?1.47f:1.55f;
            cam.transform.SetPositionAndRotation(booth.position+new Vector3(x,focus,-dist),Quaternion.identity);
            model.root.localRotation=Quaternion.Euler(0,180+turn,0);
            float speed=demonstration==1?1.5f:demonstration==2?Stride.WalkSpeed:demonstration==3?Stride.RunSpeed:0;
            model.Animate(Time.unscaledDeltaTime,speed,demonstration==4,false,Vector3.forward*speed,preview:true);
        }
        void UpdateRoster(){
            if(Down(Key.Escape)||Down(Key.P)){CloseRoster(false);return;}
            if(Down(Key.Enter)||Down(Key.NumpadEnter)){CloseRoster(true);return;}
            if(Down(Key.UpArrow))ChoosePreview(candidate-1);
            if(Down(Key.DownArrow))ChoosePreview(candidate+1);
            if(Down(Key.LeftArrow)||Down(Key.RightArrow))ChoosePreview(candidate+9);
            if(Down(Key.V))fullLook=!fullLook;
            if(Held(Key.A))turn-=Time.unscaledDeltaTime*88;
            if(Held(Key.D))turn+=Time.unscaledDeltaTime*88;
            if(Mouse.current!=null&&Mouse.current.leftButton.isPressed&&Mouse.current.position.ReadValue().x>Screen.width*.53f)
                turn-=Mouse.current.delta.ReadValue().x*.34f;
            PosePreview();
        }
        public void CloseRoster(bool apply){
            if(mode!=ScreenMode.Roster)return;
            if(apply&&Unavailable(candidate)){Sound("click");return;}
            booth.gameObject.SetActive(false);Destroy(booth.gameObject);booth=null;model=null;
            cam.cullingMask=savedLayers;cam.clearFlags=savedFlags;cam.backgroundColor=savedBackdrop;
            RenderSettings.fog=savedFog;cam.fieldOfView=savedFov;cam.transform.SetPositionAndRotation(savedEye,savedLook);
            if(apply){
                if(roomNumber>0)ChangeSeat(candidate);
                else if(n!=null)SwitchActor(candidate);
                else {role=candidate;RefreshCover();roomStatus="";}
                PlayerPrefs.SetInt("tt_actor",role);PlayerPrefs.Save();
            }
            SetMode(origin);if(n==null)Stage();else TrackCamera();
        }
        void RosterPanel(float dx,float dy){
            Box(-dx,-dy,605+dx,720+dy*2,Ink);
            Box(38,33,38,5,Mint);Box(81,33,12,5,Orange);
            Text(104,23,376,25,"THE TROLLERS     /     IBI",14,Mist);
            Text(36,48,530,61,"Elige personaje",39,Peach);
            Text(38,107,527,24,roomNumber>0||origin==ScreenMode.Lobby?"EN LÍNEA     /     Un jugador por personaje":n==null?"18 DISPONIBLES     /     GABINETE":"EN PAUSA     /     Conservas la misión y todo el inventario.",15,Mint);
            for(int i=0;i<Cabinet.Count;i++){
                float x=38+268*(i/9),y=147+48*(i%9);
                bool selected=candidate==i;
                var r=new Rect(x,y,260,42);
                bool hover=r.Contains(Event.current.mousePosition);
                Box(x,y,260,42,selected?Peach:hover?Hex("394A61"):Slate);
                if(role==i)Box(x,y,4,42,Orange);
                Text(x+12,y,31,42,(i+1).ToString("00"),13,selected?Ink:Mint);
                bool used=Unavailable(i);
                Text(x+45,y,211,used?22:42,Names[i],Names[i].Length>18?15:16,selected?Ink:White);
                if(used)Text(x+45,y+20,211,20,"Ya elegido",13,selected?Ink:Ember);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){ChoosePreview(i);Sound("switch");}
            }
            if(Unavailable(candidate))Center(38,591,528,56,"Ya elegido · Elige otro personaje",19,Ember);
            else if(Button(38,591,528,56,n==null?"Elegir y volver     /     Enter":"Tomar el relevo     /     Enter",true,18)){CloseRoster(true);return;}
            if(Button(38,659,528,37,"Cancelar     /     Esc",false,15)){CloseRoster(false);return;}
            if(Button(634,25,156,39,fullLook?"Primer plano":"Cuerpo entero",false,15))fullLook=!fullLook;
            Center(817,25,442,39,"Gira con el ratón o con A y D",15,Peach);
            for(int i=0;i<5;i++){
                string label=i==1?"Caminar":i==2?"Correr":i==3?"Esprint":i==4?"Carga":"Reposo";
                if(Button(636+i*123,564,117,37,label,demonstration==i,15)){demonstration=i;fullLook=true;}
            }
            Box(636,613,609,81,Alpha(Ink,.96f));Box(636,613,4,81,Orange);
            Text(654,618,573,24,Roles[candidate].ToUpperInvariant(),14,Mint);
            Text(654,640,576,43,Skills[candidate],19,Peach);
        }
    }
}
