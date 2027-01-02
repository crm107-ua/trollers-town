using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using FingerPhase = UnityEngine.InputSystem.TouchPhase;

namespace TT
{
    // Coordenadas del HUD. El segundo toque se mide desde el inicio del primero.
    public struct StoryStick
    {
        public Vector2 Origin { get; private set; }
        public Vector2 Value { get; private set; }
        public bool Sprint { get; private set; }
        double start;
        bool tap, pending, second;

        public void Begin(Vector2 p,double now)
        {
            second=pending && now-start<=.30 && (Origin-p).sqrMagnitude<=64*64;
            pending=false;
            tap=!second;
            start=now;
            Origin=p;
            Value=Vector2.zero;
            Sprint=false;
        }

        public void Drag(Vector2 p,float radius)
        {
            Vector2 offset=p-Origin;
            float length=offset.magnitude;
            float amount=Mathf.InverseLerp(.15f*radius,radius,length);
            if(amount>0)tap=false;
            Value=amount>0?offset*(amount/length):Vector2.zero;
            Sprint=second && amount>.05f;
        }

        public void End(double now,bool canceled)
        {
            pending=!canceled && tap && now-start<=.22;
            Value=Vector2.zero;
            Sprint=second=tap=false;
        }
    }

    // Touch input stays beside the IMGUI HUD so every device uses the same
    // 1280 × 720 safe area. Keyboard and mouse remain valid fallbacks.
    public sealed partial class Friday
    {
        enum MobileButton { Fire, Aim, Jump, Reload, Action, Pause, Swap, Sprint, Kit, Chat, Lamp, View, Relief, Retch }
        static readonly Vector2 reliefButton = new Vector2(753, 530);
        bool mobileReliefDown, mobileReliefHeld;
        bool mobilePickDown, mobileEat, mobileDrink, mobileEatDown, mobileDrinkDown;
        bool SupplyButtons => live && !walk && encounter == null && cargo != null && !cargo.Loaded;
        readonly Dictionary<int, MobileButton> mobileButtons = new Dictionary<int, MobileButton>(8);
        readonly HashSet<int> activeTouches = new HashSet<int>();
        int mobileMoveFinger = -1, mobileLookFinger = -1;
        Vector2 mobileMoveValue, mobileLookValue, mobileLookLast;
        bool mobileFire, mobileAim, mobileJumpDown, mobileReloadDown, mobileActionDown,
            mobilePauseDown, mobileSwapDown, mobileSprint, mobileKitDown, mobileChatDown,
            mobileLampDown, mobileCycleDown, mobileActionHeld;
        Vector2 mobileMoveOrigin = new Vector2(142, 575);
        const float MobileStickRadius = 82;
        StoryStick storyStick;
        Vector2 lookRemainder;
        float touchSensitivity;
        readonly List<int> vanishedButtons=new List<int>(10);
        bool StoryTouch => !walk && encounter==null && n!=null;
        bool TouchMoving => !StoryTouch ? MobileMove.sqrMagnitude>.0144f : MobileMove.sqrMagnitude>0;
        bool storyTouchFrame;
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern int TTStoryTouches(int enabled, [System.Runtime.InteropServices.Out] float[] samples);
        readonly float[] webSamples=new float[10*5];
        bool bridgeActive;
#endif

        void ClearStoryTouches()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(bridgeActive)TTStoryTouches(0,webSamples);
            bridgeActive=false;
#endif
            storyStick=default;
            mobileButtons.Clear();
            mobileMoveFinger=mobileLookFinger=-1;
            mobileLookValue=mobileMoveValue=lookRemainder=Vector2.zero;
            mobileSprint=storyTouchFrame=false;
        }

        public bool MobileTouchMode => Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld || Touchscreen.current != null;
        public bool MobileVisible => MobileTouchMode && live && !phone && !chatOpen;
        public bool MobileFireHeld => mobileFire;
        public bool MobileAimHeld => mobileAim;
        public bool MobileActionHeld => mobileActionHeld;
        public bool MobileActionDown => mobileActionDown;
        public bool MobileReloadDown => mobileReloadDown;
        public bool MobileKitDown => mobileKitDown;
        // The touch HUD is top-down while world forward is +Z. Normalize this
        // conversion for every mode so dragging up always moves forward.
        public Vector2 MobileMove => new Vector2(mobileMoveValue.x,-mobileMoveValue.y);
        public Vector2 MobileLook => mobileLookValue;

        Vector2 MobileGuiPoint(Vector2 screenPosition)
        {
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            float dx = Screen.width / scale * .5f - 640;
            float dy = Screen.height / scale * .5f - 360;
            return new Vector2(screenPosition.x / scale - dx,
                (Screen.height - screenPosition.y) / scale - dy);
        }

        static bool MobileCircle(Vector2 p, Vector2 center, float radius)
            => (p - center).sqrMagnitude <= radius * radius;

        MobileButton? MobileButtonAt(Vector2 p)
        {
            if (MobileVisible && !walk && encounter == null && n.CanVomit && MobileCircle(p,new Vector2(753,440),39)) return MobileButton.Retch;
            if (MobileVisible && !walk && encounter == null && MobileCircle(p, reliefButton, 39)) return MobileButton.Relief;
            if (MobileCircle(p, new Vector2(1110, 574), 66)) return MobileButton.Fire;
            if (MobileCircle(p, new Vector2(1017, 615), 48)) return MobileButton.Aim;
            if (MobileCircle(p, new Vector2(965, 514), 44)) return MobileButton.Jump;
            if (MobileCircle(p, new Vector2(1115, 470), 42)) return MobileButton.Reload;
            if (MobileCircle(p, new Vector2(1196, 470), 42)) return MobileButton.Swap;
            if (MobileCircle(p, new Vector2(860, 586), 43)) return MobileButton.Action;
            if (MobileCircle(p, new Vector2(860, 485), 38)) return MobileButton.Kit;
            if (!StoryTouch && MobileCircle(p, new Vector2(255, 635), 38)) return MobileButton.Sprint;
            if (new Rect(1035, 28, 102, 39).Contains(p)) return MobileButton.Chat;
            if (new Rect(1147, 28, 105, 39).Contains(p)) return MobileButton.Pause;
            if (new Rect(795, 28, 104, 39).Contains(p)) return MobileButton.View;
            if (new Rect(915, 28, 104, 39).Contains(p)) return MobileButton.Lamp;
            return null;
        }

        bool MobileDown(Key key)
        {
            switch (key)
            {
                case Key.Escape: return mobilePauseDown;
                case Key.Tab: return mobileChatDown;
                case Key.M: return mobileReliefDown;
                case Key.C: return mobileEatDown;
                case Key.Q: return mobileDrinkDown;
                case Key.V: return mobileCycleDown;
                case Key.Space: return mobileJumpDown;
                case Key.R: return mobileReloadDown;
                case Key.G: return mobileSwapDown;
                case Key.E: return mobileActionDown;
                case Key.F: return mobileKitDown;
                case Key.L: return mobileLampDown;
                case Key.Enter:
                case Key.NumpadEnter: return mobileActionDown || mobileChatDown;
                default: return false;
            }
        }

        bool MobileHeld(Key key)
        {
            switch (key)
            {
                case Key.W: return mobileMoveValue.y > .12f;
                case Key.S: return mobileMoveValue.y < -.12f;
                case Key.D: return mobileMoveValue.x > .12f;
                case Key.A: return mobileMoveValue.x < -.12f;
                case Key.LeftShift:
                case Key.RightShift: return mobileSprint;
                case Key.M: return mobileReliefHeld;
                case Key.Q: return mobileDrink;
                case Key.C: return mobileEat;
                case Key.E:
                case Key.H: return mobileActionHeld;
                default: return false;
            }
        }

        void UpdateMobileControls()
        {
            touchRetch = mobileReliefDown = mobileReliefHeld = false;
            mobilePickDown = mobileEat = mobileDrink = mobileEatDown = mobileDrinkDown = false;
            mobileJumpDown = mobileReloadDown = mobileActionDown = mobilePauseDown = false;
            mobileSwapDown = mobileKitDown = mobileChatDown = mobileLampDown = mobileCycleDown = false;
            mobileLookValue = Vector2.zero;
            mobileFire = mobileAim = mobileSprint = mobileActionHeld = false;
            bool story=StoryTouch;
            if(story && !MobileVisible)
            {
                ClearStoryTouches();
                return;
            }
            storyTouchFrame=false;
            if (!MobileTouchMode) return;

            var screen = Touchscreen.current;
            int count=screen==null?0:screen.touches.Count;
#if UNITY_WEBGL && !UNITY_EDITOR
            if(story)
            {
                bridgeActive=true;
                count=TTStoryTouches(1,webSamples);
            }
            else if(bridgeActive)ClearStoryTouches();
            if(!story && screen==null)return;
#else
            if(screen==null){if(story)ClearStoryTouches();return;}
#endif
            var active = activeTouches;
            active.Clear();
            for (int i = 0; i < count; i++)
            {
                int id;
                FingerPhase phase;
                Vector2 p;
                bool pressed;
                double timestamp=Time.unscaledTimeAsDouble;
#if UNITY_WEBGL && !UNITY_EDITOR
                if(story)
                {
                    int k=5*i;
                    id=(int)webSamples[k];
                    phase=(int)webSamples[k+1] switch {
                        1=>FingerPhase.Began,2=>FingerPhase.Moved,3=>FingerPhase.Ended,_=>FingerPhase.Canceled
                    };
                    pressed=phase==FingerPhase.Began || phase==FingerPhase.Moved;
                    p=MobileGuiPoint(new Vector2(webSamples[k+2]*Screen.width,webSamples[k+3]*Screen.height));
                    timestamp=webSamples[k+4];
                }
                else
#endif
                {
                    var touch=screen.touches[i];
                    id=touch.touchId.ReadValue();
                    phase=touch.phase.ReadValue();
                    pressed=touch.press.isPressed;
                    if(!pressed && phase!=FingerPhase.Ended && phase!=FingerPhase.Canceled)continue;
                    p=MobileGuiPoint(touch.position.ReadValue());
                }
                active.Add(id);
                if(story)storyTouchFrame=true;

                if (phase == UnityEngine.InputSystem.TouchPhase.Began && !mobileButtons.ContainsKey(id) && !phone)
                {
                    var button = MobileButtonAt(p);
                    if (button.HasValue)
                    {
                        mobileButtons[id] = button.Value;
                        MobileButtonPressed(button.Value);
                    }
                    else if (p.x < 390 && p.y > 395 && (!story || mobileMoveFinger<0))
                    {
                        mobileMoveFinger = id;
                        if(story)storyStick.Begin(p,timestamp);
                        mobileMoveValue = Vector2.zero;
                    }
                    else if (p.x > 420 && p.y > 90 && (!story || mobileLookFinger<0))
                    {
                        mobileLookFinger = id;
                        mobileLookLast = p;
                    }
                }

                bool released = !pressed || phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled;
                if (mobileButtons.TryGetValue(id, out var heldButton))
                {
                    if (!released || (heldButton != MobileButton.Relief && !SupplyButtons))
                        MobileButtonHeld(heldButton);
                }
                else if(story && id==mobileMoveFinger)
                {
                    if(released)storyStick.End(timestamp,phase==FingerPhase.Canceled);
                    else storyStick.Drag(p,MobileStickRadius);
                    mobileMoveValue=storyStick.Value;
                    mobileSprint=storyStick.Sprint;
                }
                else if (id == mobileMoveFinger)
                {
                    Vector2 delta = p - mobileMoveOrigin;
                    float length = delta.magnitude;
                    if (length > MobileStickRadius) delta = delta / length * MobileStickRadius;
                    mobileMoveValue = delta / MobileStickRadius;
                    if (mobileMoveValue.magnitude < .12f) mobileMoveValue = Vector2.zero;
                }
                else if (id == mobileLookFinger)
                {
                    if(!story)mobileLookValue+=p-mobileLookLast;
                    else if(!released)
                    {
                        // El HUD crece hacia abajo, la cámara recibe desplazamientos hacia arriba.
                        var delta=p-mobileLookLast;
                        delta=-delta;
                        lookRemainder+=Vector2.ClampMagnitude(delta,100);
                        float blend=1-Mathf.Exp(-Time.unscaledDeltaTime*42);
                        mobileLookValue=lookRemainder*blend;
                        lookRemainder-=mobileLookValue;
                    }
                    mobileLookLast = p;
                }

                if (released)
                {
                    mobileButtons.Remove(id);
                    if (id == mobileMoveFinger) { mobileMoveFinger = -1; mobileMoveValue = Vector2.zero; }
                    if (id == mobileLookFinger) { mobileLookFinger = -1; mobileLookLast = lookRemainder = default; }
                }
            }
            if(story)
            {
                if(mobileMoveFinger>=0 && !active.Contains(mobileMoveFinger))storyStick=default;
                if(!active.Contains(mobileLookFinger))lookRemainder=Vector2.zero;
                // Un navegador puede perder un contacto sin emitir Ended.
                vanishedButtons.Clear();
                foreach(var pair in mobileButtons)
                    if(!active.Contains(pair.Key))vanishedButtons.Add(pair.Key);
                foreach(int missing in vanishedButtons)mobileButtons.Remove(missing);
            }
            if (mobileMoveFinger >= 0 && !active.Contains(mobileMoveFinger)) { mobileMoveFinger = -1; mobileMoveValue = Vector2.zero; }
            if (mobileLookFinger >= 0 && !active.Contains(mobileLookFinger)) { mobileLookFinger = -1; mobileLookLast = default; }
        }

        void MobileButtonPressed(MobileButton button)
        {
            switch (button)
            {
                case MobileButton.Jump: mobileJumpDown = true; break;
                case MobileButton.Fire: mobilePickDown = true; break;
                case MobileButton.Reload: if(SupplyButtons) mobileEatDown=true; else mobileReloadDown=true; break;
                case MobileButton.Action: mobileActionDown = true; break;
                case MobileButton.Pause: mobilePauseDown = true; break;
                case MobileButton.Swap: if(SupplyButtons) mobileDrinkDown=true; else mobileSwapDown=true; break;
                case MobileButton.Kit: mobileKitDown = true; break;
                case MobileButton.Chat: mobileChatDown = true; break;
                case MobileButton.Relief: mobileReliefDown = true; break;
                case MobileButton.Lamp: mobileLampDown = true; break;
                case MobileButton.View: mobileCycleDown = true; break;
            }
        }

        void MobileButtonHeld(MobileButton button)
        {
            switch (button)
            {
                case MobileButton.Fire: mobileFire = true; break;
                case MobileButton.Aim: mobileAim = true; break;
                case MobileButton.Sprint: mobileSprint = true; break;
                case MobileButton.Action: mobileActionHeld = true; break;
                case MobileButton.Retch: touchRetch=true; break;
                case MobileButton.Relief: mobileReliefHeld = true; break;
                case MobileButton.Reload: mobileEat = SupplyButtons; break;
                case MobileButton.Swap: mobileDrink = SupplyButtons; break;
            }
        }

        void MobileControlsGui()
        {
            if (!MobileVisible || Event.current.type != EventType.Repaint) return;
            Vector2 basePoint = StoryTouch && mobileMoveFinger>=0 ? storyStick.Origin : mobileMoveOrigin;
            Vector2 knob = basePoint + mobileMoveValue * MobileStickRadius * .78f;
            // Glass rails keep the controls legible over streets without
            // hiding the world. The active sector and all of its materials
            // remain visible beneath the controls.
            Box(34, 494, 330, 204, Alpha(Ink, .34f));
            Box(34, 494, 330, 2, Alpha(Mint, .36f));
            Box(924, 414, 322, 284, Alpha(Ink, .30f));
            Box(924, 414, 322, 2, Alpha(Peach, .34f));
            MobileRing(basePoint, MobileStickRadius + 14, Alpha(Ink, .62f), 7);
            MobileRing(basePoint, MobileStickRadius + 10, Alpha(Mist, .58f), 2);
            MobileRing(basePoint, MobileStickRadius * .64f, Alpha(Mint, .23f), 2);
            MobileRing(knob, 32, Alpha(mobileMoveFinger >= 0 ? Mint : White, .88f), 4);
            MobileRing(knob, 23, Alpha(Ink, .64f), 2);
            if(StoryTouch)
                Center(Mathf.Max(0,basePoint.x-108),Mathf.Min(692,basePoint.y+88),216,21,
                    mobileSprint && running?"CORRIENDO":mobileMoveFinger>=0?"MOVER":"DOBLE TOQUE PARA CORRER",13,
                    mobileSprint && running?Orange:White);
            else Center(basePoint.x - 70, basePoint.y + 88, 140, 21, "MOVER", 13, Alpha(White, .70f));
            Center(447, 607, 250, 22, "DESLIZA PARA MIRAR", 12, Alpha(White, .40f));

            MobileCircleButton(new Vector2(1110, 574), 66, !walk && encounter==null ?
                (inHand!=null || cargo.Loaded ? "SOLTAR" : "COGER") : "FUEGO", mobileFire, Red);
            MobileCircleButton(new Vector2(1017, 615), 48, "MIRA", mobileAim, Mint);
            MobileCircleButton(new Vector2(965, 514), 44, "SALTA", false, Peach);
            MobileCircleButton(new Vector2(1115, 470), 42, IsDriving?"RADIO":SupplyButtons?"COMER":"REC", mobileEat, Orange);
            MobileCircleButton(new Vector2(1196, 470), 42, IsDriving?"BAJAR":SupplyButtons?"BEBER":"ARMA", mobileDrink, Mist);
            MobileCircleButton(new Vector2(860, 586), 43, "USA", mobileActionHeld, Mint);
            if(!walk && encounter==null && n.CanVomit) MobileCircleButton(new Vector2(753,440),39,"VOMITAR",touchRetch,Orange);
            if (!walk && encounter == null) MobileCircleButton(reliefButton, 39, "MEAR", Relief.Active, Peach);
            MobileCircleButton(new Vector2(860, 485), 38, inHand!=null?"GUARDAR":"BOT", false, Peach);
            if(!StoryTouch)MobileCircleButton(new Vector2(255, 635), 38, "CORRE", mobileSprint, Orange);
            MobileTopButton(new Rect(795, 28, 104, 39), "VISTA", mobileCycleDown);
            MobileTopButton(new Rect(915, 28, 104, 39), "LUZ", mobileLampDown);
            MobileTopButton(new Rect(1035, 28, 102, 39), encounter == null ? "MÓVIL" : "CHAT", mobileChatDown);
            MobileTopButton(new Rect(1147, 28, 105, 39), "PAUSA", mobilePauseDown);
        }

        static void MobileRing(Vector2 center, float radius, Color color, float width)
        {
            const int segments = 28;
            Vector2 previous = center + new Vector2(radius, 0);
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2 / segments;
                Vector2 next = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                Line(previous, next, color, width);
                previous = next;
            }
        }

        void MobileCircleButton(Vector2 center, float radius, string text, bool active, Color tone)
        {
            Color edge = active ? tone : Alpha(White, .64f);
            MobileRing(center, radius + 5, Alpha(Ink, .52f), 5);
            MobileRing(center, radius, Alpha(edge, active ? .96f : .74f), active ? 4 : 2);
            MobileRing(center, radius * .76f, Alpha(active ? tone : Mist, active ? .25f : .16f), 2);
            Center(center.x - radius, center.y - 13, radius * 2, 26, text, radius > 50 ? 14 : 12,
                active ? White : Alpha(Peach, .90f));
        }

        void MobileTopButton(Rect rect, string text, bool active)
        {
            Box(rect.x, rect.y, rect.width, rect.height, Alpha(active ? Mint : Ink, .72f));
            Center(rect.x, rect.y, rect.width, rect.height, text, 12, active ? Ink : Peach);
        }
    }
}
