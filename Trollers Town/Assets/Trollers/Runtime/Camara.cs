using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        // ViewMode is the player's preference, not the momentary override.
        // ThirdPerson still reports the effective view used by cargo and rigs.
        public int ViewMode { get; private set; }
        public bool IsAiming { get; private set; }
        float focusWeight,viewAngle,armLength,armStep;
        int armFrame;
        bool rotateGesture;
        Texture2D scopeMask;
        const float FreeAngle=68,FollowAngle=58;
        static readonly float[] magnifiers={1.6f,1.3f,1.45f,4.5f,2.4f};
        static readonly float[] speeds={21,17,25,14,18};
        float LookScale=>Clamp(Tan(viewAngle*Deg2Rad*.5f)/Tan((third?FollowAngle:FreeAngle)*Deg2Rad*.5f),.16f,1);
        bool SightReady=>encounter!=null&&encounter.hp>0&&!encounter.Done&&!endOfWaves;
        bool Magnified=>SightReady&&IsAiming&&encounter.gun>=3&&encounter.reload<=0;

        void ResetCamera(bool follow)
        {
            third=follow;
            ViewMode=follow?0:1;
            IsAiming=rotateGesture=false;
            focusWeight=0;
            viewAngle=follow?FollowAngle:FreeAngle;
            armLength=3.68f;
            armStep=0;
            armFrame=-1;
        }

        void CameraInput(float dt)
        {
            var mouse=Mouse.current;
            bool held=(mouse!=null&&mouse.rightButton.isPressed)||MobileAimHeld;
            ChangeView(!phone&&Down(Key.V),held,dt);
            RecoverAim(Clamp(dt,0,.25f));
        }

        // Separate the input sampling from the mode transition. Warps and the
        // second camera pass after movement must never consume another press.
        void ChangeView(bool cycle,bool held,float dt)
        {
            bool loaded=!walk&&cargo!=null&&cargo.Loaded;
            bool enabledView=encounter==null||SightReady;
            if(!held)rotateGesture=false;
            else if(loaded||phone||!enabledView)rotateGesture=true;
            if(cycle&&!phone&&enabledView)ViewMode=(ViewMode+1)%3;
            bool momentary=held&&!rotateGesture&&!loaded;
            bool focus=enabledView&&!phone&&(ViewMode==2||momentary);
            bool follow=ViewMode==0&&!focus;
            if(!third&&follow)armLength=3.68f;
            third=follow;
            IsAiming=focus;
            if(encounter!=null)encounter.aim=focus;

            // Interpolate the actual focal angle rather than changing the
            // simulation's angular direction or the ray used for hits.
            float step=Clamp(dt,0,.1f);
            int id=encounter==null?-1:Clamp(encounter.gun,0,4);
            bool reload=encounter!=null&&encounter.reload>0;
            float zoom=id<0?loaded?1.19f:2.1f:magnifiers[id];
            float target=third?FollowAngle:FreeAngle;
            if(focus&&!reload)target=2*Rad2Deg*Atan(Tan(FreeAngle*.5f*Deg2Rad)/zoom);
            float speed=focus&&!reload&&id>=0?speeds[id]:19;
            float ease=1-Exp(-speed*step);
            viewAngle=Lerp(viewAngle,target,ease);
            if(Abs(viewAngle-target)<.015f)viewAngle=target;
            focusWeight=Lerp(focusWeight,focus&&!reload?1:0,ease);
            if(third)focusWeight=0;
            if(focusWeight>.999f)focusWeight=1;
            if(focusWeight<.001f)focusWeight=0;
            armStep=step;
        }

        void PlaceCamera()
        {
            cam.fieldOfView=viewAngle;
            float weight=1-focusWeight;
            float bob=sway&&!third?Sin(gait)*.024f*weight:0;
            var eye=player.position+Vector3.up*(1.577f+bob);
            var rot=Quaternion.Euler(pitch,yaw,flash&&glitch>0?Sin(glitch*56)*1.3f:0);
            if(!walk && live && n!=null) SymptomCamera(ref rot,ref eye);
            bool visible=false;
            if(third){
                Vector3 arm=rot*new Vector3(-.77f,-.015f,-3.55f);
                float wanted=arm.magnitude;
                Vector3 axis=arm/wanted;
                if(Physics.SphereCast(eye,.19f,axis,out var hit,wanted,257,QueryTriggerInteraction.Ignore))
                    wanted=Max(.065f,hit.distance-.103f);
                // Retract at once near walls. Ease back out only once per frame,
                // even though Look() and Move() can both call PlaceCamera().
                if(wanted<armLength)armLength=wanted;
                else if(armFrame!=Time.frameCount)armLength=Lerp(armLength,wanted,1-Exp(-10*armStep));
                armFrame=Time.frameCount;
                eye+=axis*armLength;
                visible=armLength>.64f;
            }
            if(endOfWaves||encounter!=null&&encounter.online&&encounter.hp<=0)visible=false;
            if(avatar!=null&&avatar.root&&avatar.root.gameObject.activeSelf!=visible)
                avatar.root.gameObject.SetActive(visible);
            // Rotate around the eye after the boom collision test. The centre
            // ray and weapon retain perfect alignment even through a scope.
            if(sway&&encounter!=null&&encounter.hp>0){
                float scale=third?.66f:LookScale*Lerp(1,.68f,focusWeight);
                rot*=Quaternion.Euler(encounter.rise*scale);
            }
            cam.transform.SetPositionAndRotation(eye,rot);
        }

        // The circular aperture is an overlay on the real main camera. A
        // second camera or render texture would double scene work on WebGL.
        static Texture2D GrindLens()
        {
            const int size=512;
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,false){
                name="Ibi · Aro óptico",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
            };
            var pixels=new Color32[size*size];
            var rim=new Color32[1024];
            for(int j=0;j<rim.Length;j++){
                float r=j/1024f;
                Color c;
                if(r<.894f){
                    float border=InverseLerp(.51f,.899f,r);
                    c=new Color(.025f,.055f,.079f,.019f+.37f*border*border);
                }else if(r<.914f)c=new Color(.018f,.024f,.028f,.97f);
                else if(r<.923f)c=new Color(.18f,.31f,.34f,1);
                else if(r<.958f){
                    float shine=.16f+.048f*Cos((r-.926f)*406);
                    c=new Color(shine*.85f,shine,shine*1.07f,1);
                }else if(r<.967f)c=new Color(.32f,.298f,.263f,1);
                else if(r<.99f)c=new Color(.048f,.059f,.068f,1);
                else c=Color.black;
                rim[j]=c;
            }
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float u=(x+.5f)*2/size-1,v=(y+.5f)*2/size-1;
                float r=u*u+v*v;
                if(r>=1){pixels[x+size*y]=new Color32(0,0,0,255);continue;}
                var ct=rim[(int)(Sqrt(r)*1024)];
                if(r>.812f&&r<.954f){
                    float light=Clamp01(.44f+.61f*v-.34f*u);
                    float glint=Max(0,1-Abs(u+.48f)*11)*Max(0,v);
                    float scale=.43f+light+glint*1.56f;
                    ct.r=(byte)Min(255,ct.r*scale);ct.g=(byte)Min(255,ct.g*scale);
                    ct.b=(byte)Min(255,ct.b*scale);
                }
                pixels[x+size*y]=ct;
            }
            tex.SetPixels32(pixels);tex.Apply(false,true);
            return tex;
        }

        void ReleaseScope()
        {
            if(scopeMask)Destroy(scopeMask);
            scopeMask=null;
        }

        float ThroughGlass=>Magnified?SmoothStep(0,1,InverseLerp(.56f,.92f,focusWeight)):0;

        void LensOverlay(float dx,float dy)
        {
            float alpha=ThroughGlass;
            if(alpha<=.001f||Event.current.type!=EventType.Repaint)return;
            if(!scopeMask)scopeMask=GrindLens();
            bool longLens=encounter.gun==3;
            float radius=(longLens?337:372)*Lerp(.91f,1,alpha);
            var outside=Alpha(Color.black,alpha);
            var tint=GUI.color;
            float left=640-radius,top=360-radius;
            float right=640+radius,bottom=360+radius;
            Box(-dx,-dy,dx+left+.5f,720+2*dy,outside);
            Box(right-.5f,-dy,1280+dx-right+.5f,720+2*dy,outside);
            Box(left,-dy,2*radius,top+dy+.5f,outside);
            Box(left,bottom-.5f,2*radius,720+dy-bottom+.5f,outside);
            GUI.color=Alpha(Color.white,alpha);
            GUI.DrawTexture(new Rect(left,top,radius*2,radius*2),scopeMask);
            GUI.color=tint;
        }

        // A black edge under every marker keeps it legible against either a
        // white facade or a dark sky. Coordinates use the centred HUD space.
        static void SightBox(float x,float y,float width,float height,Color tint)
        {
            float l=640+x-width*.5f,t=360+y-height*.5f;
            Box(l-1,t-1,width+2,height+2,Alpha(Color.black,.79f*tint.a));
            Box(l,t,width,height,tint);
        }
        static void SightStroke(float x,float y,float u,float v,float width,Color tint)
        {
            var a=new Vector2(640+x,360+y);
            var b=new Vector2(640+u,360+v);
            Line(a,b,Alpha(Color.black,.81f*tint.a),width+2.2f);
            Line(a,b,tint,width);
        }
        void FocusReticle()
        {
            if(!IsAiming){
                Diamond(640,360,7,Ink);Diamond(640,360,4,White);
                return;
            }
            float gap=Lerp(31,15,focusWeight);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2){
                SightBox(i*(gap-3),j*(gap-4),9,1.7f,Mint);
                SightBox(i*(gap+1),j*(gap-7),1.7f,7,Mint);
            }
            Diamond(640,360,5,Ink);Diamond(640,360,2.7f,White);
        }

        void GlassReticle(bool longLens)
        {
            if(longLens){
                var edge=Alpha(White,.69f);
                for(int s=-1;s<2;s+=2){
                    SightBox(s*186,0,231,1.6f,edge);
                    SightBox(0,s*186,1.6f,231,edge);
                    Box(640+(s<0?-73:6),359.25f,67,1.5f,Color.black);
                    Box(639.25f,360+(s<0?-73:6),1.5f,67,Color.black);
                    for(int t=1;t<=5;t++){
                        float off=t*14*s;
                        Box(639+off,356,2,8,Color.black);
                        Box(636,359+off,8,2,Color.black);
                    }
                }
                for(int t=0;t<3;t++){
                    float y=82+t*19;
                    SightBox(0,y,17+t*11,1.25f,Alpha(Mist,.62f));
                }
                SightBox(0,0,3.8f,3.8f,Orange);
            }else{
                for(int s=-1;s<2;s+=2){
                    SightStroke(0,0,9*s,8,2.1f,Orange);
                    SightBox(s*71,0,88,2,Peach);
                    SightBox(s*132,0,18,3,Orange);
                    SightBox(s*160,0,18,3,Orange);
                }
                SightBox(0,39,2,22,Peach);
                SightBox(0,63,2,8,Orange);
                SightBox(0,84,2,8,Orange);
                SightBox(0,0,3.4f,3.4f,Orange);
            }
        }

        void WeaponReticle(Encounter e)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(ThroughGlass>.39f)GlassReticle(e.gun==3);
            else if(!IsAiming||focusWeight<.52f||e.reload>0||e.gun>=3){
                float gap=(e.gun==1?13:7)+8*e.recoil;
                for(int s=-1;s<2;s+=2){
                    SightBox(0,gap*s,1.7f,5,White);
                    SightBox(gap*s,0,5,1.7f,White);
                }
            }else if(e.gun==0){
                SightBox(0,0,3.5f,3.5f,Orange);
                for(int s=-1;s<2;s+=2)SightBox(12*s,0,5,1.7f,Mint);
            }else if(e.gun==1){
                for(int s=-1;s<2;s+=2){
                    float gap=23+12*e.recoil;
                    SightBox(s*gap,0,2,16,Peach);
                    SightStroke(s*gap,8,s*(gap-7),15,2,Peach);
                    SightStroke(s*gap,-8,s*(gap-7),-15,2,Peach);
                }
                SightBox(0,0,4,3,Orange);
            }else{
                SightBox(0,0,3,3,Orange);
                for(int s=-1;s<2;s+=2)SightBox(10*s,4,3,3,Mint);
            }
            if(e.marker>0)for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                SightStroke(i*7,j*7,i*14,j*14,2.25f,Red);
        }
    }
}
