using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TT
{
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

        public bool MobileTouchMode => Application.isMobilePlatform || SystemInfo.deviceType == DeviceType.Handheld || Touchscreen.current != null;
        public bool MobileVisible => MobileTouchMode && live && !phone && !chatOpen;
        public bool MobileFireHeld => mobileFire;
        public bool MobileAimHeld => mobileAim;
        public bool MobileActionHeld => mobileActionHeld;
        public bool MobileActionDown => mobileActionDown;
        public bool MobileReloadDown => mobileReloadDown;
        public bool MobileKitDown => mobileKitDown;
        public Vector2 MobileMove => mobileMoveValue;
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
            if (MobileCircle(p, new Vector2(255, 635), 38)) return MobileButton.Sprint;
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
            if (!MobileTouchMode) return;

            var screen = Touchscreen.current;
            if (screen == null) return;
            var active = activeTouches;
            active.Clear();
            for (int i = 0; i < screen.touches.Count; i++)
            {
                var touch = screen.touches[i];
                int id = touch.touchId.ReadValue();
                var phase = touch.phase.ReadValue();
                bool pressed = touch.press.isPressed;
                if (!pressed && phase != UnityEngine.InputSystem.TouchPhase.Ended && phase != UnityEngine.InputSystem.TouchPhase.Canceled)
                    continue;
                Vector2 p = MobileGuiPoint(touch.position.ReadValue());
                active.Add(id);

                if (phase == UnityEngine.InputSystem.TouchPhase.Began && !mobileButtons.ContainsKey(id) && !phone)
                {
                    var button = MobileButtonAt(p);
                    if (button.HasValue)
                    {
                        mobileButtons[id] = button.Value;
                        MobileButtonPressed(button.Value);
                    }
                    else if (p.x < 390 && p.y > 395)
                    {
                        mobileMoveFinger = id;
                        mobileMoveValue = Vector2.zero;
                    }
                    else if (p.x > 420 && p.y > 90)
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
                    mobileLookValue += p - mobileLookLast;
                    mobileLookLast = p;
                }

                if (released)
                {
                    mobileButtons.Remove(id);
                    if (id == mobileMoveFinger) { mobileMoveFinger = -1; mobileMoveValue = Vector2.zero; }
                    if (id == mobileLookFinger) { mobileLookFinger = -1; mobileLookLast = default; }
                }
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
            Vector2 basePoint = mobileMoveOrigin;
            Vector2 knob = basePoint + mobileMoveValue * MobileStickRadius * .78f;
            MobileRing(basePoint, MobileStickRadius, Alpha(Mist, .36f), 3);
            MobileRing(basePoint, MobileStickRadius * .62f, Alpha(Ink, .46f), 2);
            MobileRing(knob, 31, Alpha(mobileMoveFinger >= 0 ? Mint : White, .70f), 3);
            Center(basePoint.x - 70, basePoint.y + 88, 140, 21, "MOVER", 13, Alpha(White, .70f));
            Center(447, 607, 250, 22, "DESLIZA PARA MIRAR", 12, Alpha(White, .40f));

            MobileCircleButton(new Vector2(1110, 574), 66, !walk && encounter==null ?
                (inHand!=null || cargo.Loaded ? "SOLTAR" : "COGER") : "FUEGO", mobileFire, Red);
            MobileCircleButton(new Vector2(1017, 615), 48, "MIRA", mobileAim, Mint);
            MobileCircleButton(new Vector2(965, 514), 44, "SALTA", false, Peach);
            MobileCircleButton(new Vector2(1115, 470), 42, SupplyButtons?"COMER":"REC", mobileEat, Orange);
            MobileCircleButton(new Vector2(1196, 470), 42, SupplyButtons?"BEBER":"ARMA", mobileDrink, Mist);
            MobileCircleButton(new Vector2(860, 586), 43, "USA", mobileActionHeld, Mint);
            if(!walk && encounter==null && n.CanVomit) MobileCircleButton(new Vector2(753,440),39,"VOMITAR",touchRetch,Orange);
            if (!walk && encounter == null) MobileCircleButton(reliefButton, 39, "MEAR", Relief.Active, Peach);
            MobileCircleButton(new Vector2(860, 485), 38, inHand!=null?"GUARDAR":"BOT", false, Peach);
            MobileCircleButton(new Vector2(255, 635), 38, "CORRE", mobileSprint, Orange);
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
            Box(center.x - radius * .52f, center.y - radius * .52f, radius * 1.04f, radius * 1.04f,
                Alpha(active ? tone : Ink, active ? .56f : .45f));
            MobileRing(center, radius, Alpha(active ? tone : White, .80f), active ? 3 : 2);
            Center(center.x - radius, center.y - 13, radius * 2, 26, text, radius > 50 ? 14 : 12, active ? White : Peach);
        }

        void MobileTopButton(Rect rect, string text, bool active)
        {
            Box(rect.x, rect.y, rect.width, rect.height, Alpha(active ? Mint : Ink, .72f));
            Center(rect.x, rect.y, rect.width, rect.height, text, 12, active ? Ink : Peach);
        }
    }
}
