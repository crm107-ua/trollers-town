using UnityEngine;
using UnityEngine.InputSystem;
using static TT.Studio;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Friday
    {
        // Selector radial compartido por armas, botiquines y utilidades. Se
        // activa con la rueda del ratón y desaparece suavemente al dejar de
        // usarla, sin congelar el movimiento del jugador.
        bool weaponWheelOpen;
        int weaponWheelSlot = -1;
        float weaponWheelLife;
        float weaponWheelFocus;
        Texture2D weaponWheelDisc;

        static readonly string[] WheelGlyphs = { "R", "M", "C", "B", "T", "+", "•" };
        static readonly string[] WheelNames = { "RÁFAGA", "MARTILLO", "CENTELLA", "BRUMA", "TRUENO", "BOTIQUÍN", "OBJETO" };

        void WeaponWheelInput(Encounter e, float dt)
        {
            var mouse = Mouse.current;
            float delta = mouse == null ? 0 : mouse.scroll.ReadValue().y;
            bool changed = false;
            if (Abs(delta) > .01f)
            {
                OpenWeaponWheel(e);
                int direction = delta > 0 ? -1 : 1;
                int slot = weaponWheelSlot < 0 ? e.gun : weaponWheelSlot;
                for (int step = 0; step < 7; step++)
                {
                    slot = (slot + direction + 7) % 7;
                    if (WheelAvailable(e, slot)) break;
                }
                changed = SetWeaponWheelSlot(e, slot);
            }

            // El cursor también puede apuntar a un segmento. El cambio se
            // aplica al entrar en el segmento, sin exigir otro clic.
            if (weaponWheelOpen && mouse != null)
            {
                Vector2 pointer = mouse.position.ReadValue();
                // Input System usa origen abajo-izquierda y OnGUI arriba-izquierda.
                pointer.y = Screen.height - pointer.y;
                Vector2 screen = new Vector2(Screen.width * .5f, Screen.height * .5f);
                Vector2 d = pointer - screen;
                float scale = Min(Screen.width / 1280f, Screen.height / 720f);
                d /= Max(.01f, scale);
                d -= new Vector2(640, 360);
                // Input System usa origen inferior izquierdo y OnGUI origen
                // superior izquierdo. Invertimos Y para que el segmento bajo
                // el cursor coincida con el que se dibuja en pantalla.
                d.y = -d.y;
                float radius = d.magnitude;
                if (radius > 86 && radius < 258)
                {
                    float angle = Atan2(d.y, d.x) * Rad2Deg + 90;
                    if (angle < 0) angle += 360;
                    int slot = FloorToInt((angle + 180f / 7f) / (360f / 7f)) % 7;
                    if (WheelAvailable(e, slot) && slot != weaponWheelSlot)
                        changed = SetWeaponWheelSlot(e, slot) || changed;
                }
            }

            // Teclas numéricas y cruceta permiten usar la misma rueda sin
            // depender del ratón en portátil, mando o accesibilidad.
            if (Down(Key.Digit1)) { OpenWeaponWheel(e); changed = SetWeaponWheelSlot(e, 0) || changed; }
            else if (Down(Key.Digit2)) { OpenWeaponWheel(e); changed = SetWeaponWheelSlot(e, 1) || changed; }
            else if (Down(Key.Digit3)) { OpenWeaponWheel(e); changed = SetWeaponWheelSlot(e, 2) || changed; }
            else if (Down(Key.Digit4)) { OpenWeaponWheel(e); changed = SetWeaponWheelSlot(e, 3) || changed; }
            else if (Down(Key.Digit5)) { OpenWeaponWheel(e); changed = SetWeaponWheelSlot(e, 4) || changed; }
            if (Gamepad.current != null)
            {
                var pad = Gamepad.current;
                if (pad.dpad.up.wasPressedThisFrame) { OpenWeaponWheel(e); changed = StepWeaponWheel(e, -1) || changed; }
                else if (pad.dpad.down.wasPressedThisFrame) { OpenWeaponWheel(e); changed = StepWeaponWheel(e, 1) || changed; }
            }
            if (changed) weaponWheelLife = 1.55f;

            if (weaponWheelOpen)
            {
                weaponWheelLife -= dt;
                float target = weaponWheelLife > .28f ? 1f : 0f;
                weaponWheelFocus = Lerp(weaponWheelFocus, target, 1 - Exp(-dt * 16));
                if (weaponWheelLife <= 0 && weaponWheelFocus < .015f)
                {
                    weaponWheelOpen = false;
                    weaponWheelFocus = 0;
                }
            }
        }

        void OpenWeaponWheel(Encounter e)
        {
            if (!weaponWheelOpen)
            {
                weaponWheelSlot = e.gun;
                weaponWheelFocus = 0;
            }
            weaponWheelOpen = true;
            weaponWheelLife = 1.55f;
        }

        bool StepWeaponWheel(Encounter e, int direction)
        {
            int slot = weaponWheelSlot < 0 ? e.gun : weaponWheelSlot;
            for (int step = 0; step < 7; step++)
            {
                slot = (slot + direction + 7) % 7;
                if (WheelAvailable(e, slot)) return SetWeaponWheelSlot(e, slot);
            }
            return false;
        }

        bool SetWeaponWheelSlot(Encounter e, int slot)
        {
            if (slot < 0 || slot > 6 || !WheelAvailable(e, slot)) return false;
            bool changed = weaponWheelSlot != slot;
            weaponWheelSlot = slot;
            if (!changed) return false;
            if (slot < 5 && (e.bag & (1 << slot)) != 0 && slot != e.gun)
            {
                if (e.online) SendOrder("equip", slot); else Equip(e, slot);
                e.delay = .23f;
                Sound("switch");
            }
            else if (slot == 5)
                Say(e.online && myState != null && myState.Kits > 0 ?
                    "Botiquín listo · F para usar" : "No llevas botiquines");
            else if (slot == 6)
            {
                var item = n == null ? null : n.QuickSupply(false) ?? n.QuickSupply(true);
                if (item != null)
                {
                    Equip(item);
                    Say(item.recipe.drink ? "Bebida lista · Q para usar" : "Comida lista · C para usar");
                }
                else Say("Sin objetos disponibles");
            }
            return true;
        }

        bool WheelAvailable(Encounter e, int slot)
        {
            if (slot < 5) return (e.bag & (1 << slot)) != 0;
            if (slot == 5) return e.online ? myState != null && myState.Kits > 0 : false;
            return n != null && (n.QuickSupply(false) != null || n.QuickSupply(true) != null);
        }

        void DrawWeaponWheel()
        {
            if (!weaponWheelOpen || encounter == null || weaponWheelFocus <= .005f) return;
            if (!weaponWheelDisc) weaponWheelDisc = MakeWheelDisc();
            float a = weaponWheelFocus;
            const float cx = 640, cy = 360, radius = 177, iconRadius = 84;
            const float inner = 101, outer = 232;

            // Filtro de fondo y panel de lectura. El tratamiento es barato en
            // WebGL y conserva el movimiento del jugador bajo la rueda.
            Box(0, 0, 1280, 720, Alpha(Ink, .56f * a));
            Box(0, 0, 1280, 4, Alpha(Mint, .65f * a));
            Box(0, 696, 1280, 24, Alpha(Mint, .16f * a));

            // Anillo principal y separadores de segmentos.
            GUI.color = Alpha(Slate, .92f * a).linear;
            GUI.DrawTexture(new Rect(cx - outer, cy - outer, outer * 2, outer * 2), weaponWheelDisc, ScaleMode.StretchToFill, true);
            GUI.color = Alpha(Ink, .94f * a).linear;
            GUI.DrawTexture(new Rect(cx - inner, cy - inner, inner * 2, inner * 2), weaponWheelDisc, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;
            for (int i = 0; i < 7; i++)
            {
                float angle = (-90 + i * 360f / 7f) * Deg2Rad;
                Vector2 from = new Vector2(cx + Cos(angle) * inner, cy + Sin(angle) * inner);
                Vector2 to = new Vector2(cx + Cos(angle) * outer, cy + Sin(angle) * outer);
                Line(from, to, Alpha(Mint, .16f * a), 2);
            }

            for (int i = 0; i < 7; i++)
            {
                float angle = (-90 + i * 360f / 7f) * Deg2Rad;
                float x = cx + Cos(angle) * radius;
                float y = cy + Sin(angle) * radius;
                bool available = WheelAvailable(encounter, i);
                bool selected = weaponWheelSlot == i;
                float pop = selected ? 1.08f + .035f * Sin(Time.time * 6f) : 1f;
                float size = iconRadius * pop;
                Color tint = selected ? Peach : available ? Mint : Alpha(Mist, .36f);
                GUI.color = Alpha(tint, a * (selected ? .98f : .76f)).linear;
                GUI.DrawTexture(new Rect(x - size * .5f, y - size * .5f, size, size), weaponWheelDisc, ScaleMode.StretchToFill, true);
                GUI.color = Color.white;
                if (selected)
                {
                    Line(new Vector2(x - 30, y - size * .5f - 9), new Vector2(x + 30, y - size * .5f - 9), Alpha(Peach, a), 4);
                    Diamond(x, y - size * .5f - 18, 10, Alpha(Peach, a));
                }
                DrawWheelIcon(i, new Vector2(x, y - 3), size * .62f, selected ? Ink : available ? Ink : Alpha(Mist, .6f), a);
                Center(x - size * .5f, y + 15, size, 21, i < 5 ? (encounter.bag & (1 << i)) != 0 ?
                    encounter.ammo.ToString("00") : "—" : i == 5 ? (myState == null ? "—" : myState.Kits.ToString("00")) :
                    available ? "LISTO" : "—", 11, selected ? Ink : available ? Peach : Mist, true);
                Center(x - 67, y + size * .5f + 7, 134, 20, WheelNames[i], 10, selected ? Peach : available ? Mint : Alpha(Mist, .48f), true);
            }

            // Centro de información. Indica el cambio instantáneo y la ayuda
            // sin tapar la retícula ni el personaje.
            GUI.color = Alpha(Ink, .97f * a).linear;
            GUI.DrawTexture(new Rect(cx - 102, cy - 102, 204, 204), weaponWheelDisc, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;
            Box(cx - 46, cy - 44, 92, 3, Alpha(selectedColor(), a));
            string selectedName = weaponWheelSlot >= 0 ? WheelNames[weaponWheelSlot] : "EQUIPO";
            Center(cx - 90, cy - 22, 180, 31, selectedName, 17, Peach, true);
            Center(cx - 86, cy + 14, 172, 22, weaponWheelSlot >= 0 ? WheelGlyphs[weaponWheelSlot] : "•", 28, Mint, true);
            Center(cx - 140, cy + 219, 280, 24, "RUEDA · CAMBIA AL INSTANTE", 12, Peach, true);
            Center(cx - 180, cy + 244, 360, 20, "Mueve el cursor o usa 1–5 · sigue caminando", 11, Mist, false);
        }

        Color selectedColor() => weaponWheelSlot >= 0 && WheelAvailable(encounter, weaponWheelSlot) ? Mint : Orange;

        // Iconos vectoriales pequeños y legibles. Se dibujan con primitivas de
        // IMGUI para no añadir atlas ni dependencias y se ven igual en WebGL,
        // Mac, Windows y móvil.
        void DrawWheelIcon(int slot, Vector2 c, float size, Color color, float alpha)
        {
            color = Alpha(color, alpha);
            float h = size * .5f, w = size * .5f, line = Max(3, size * .055f);
            if (slot == 0) // carabina
            {
                Box(c.x - w * .58f, c.y - line * .55f, w * .7f, line, color);
                Box(c.x + w * .1f, c.y - line * .2f, w * .52f, line * .42f, color);
                Box(c.x - w * .33f, c.y + line * .2f, w * .18f, size * .18f, color);
                Line(new Vector2(c.x - w * .48f, c.y + line), new Vector2(c.x - w * .2f, c.y + h * .55f), color, line);
            }
            else if (slot == 1) // martillo
            {
                Line(new Vector2(c.x - w * .42f, c.y + h * .42f), new Vector2(c.x + w * .32f, c.y - h * .34f), color, line * 1.25f);
                Box(c.x + w * .14f, c.y - h * .48f, w * .66f, line * 1.9f, color);
            }
            else if (slot == 2) // mira / centella
            {
                Line(new Vector2(c.x - w * .42f, c.y), new Vector2(c.x + w * .42f, c.y), color, line);
                Line(new Vector2(c.x, c.y - h * .42f), new Vector2(c.x, c.y + h * .42f), color, line);
                Box(c.x - line * .4f, c.y - line * .4f, line * .8f, line * .8f, color);
            }
            else if (slot == 3) // nube de humo
            {
                GUI.color = color.linear;
                GUI.DrawTexture(new Rect(c.x - w * .38f, c.y - h * .1f, size * .3f, size * .3f), weaponWheelDisc, ScaleMode.StretchToFill, true);
                GUI.DrawTexture(new Rect(c.x - w * .03f, c.y - h * .34f, size * .42f, size * .42f), weaponWheelDisc, ScaleMode.StretchToFill, true);
                GUI.DrawTexture(new Rect(c.x + w * .28f, c.y - h * .02f, size * .25f, size * .25f), weaponWheelDisc, ScaleMode.StretchToFill, true);
                GUI.color = Color.white;
            }
            else if (slot == 4) // rayo
            {
                Line(new Vector2(c.x + w * .16f, c.y - h * .5f), new Vector2(c.x - w * .22f, c.y + h * .02f), color, line * 1.3f);
                Line(new Vector2(c.x - w * .22f, c.y + h * .02f), new Vector2(c.x + w * .08f, c.y - h * .02f), color, line * 1.3f);
                Line(new Vector2(c.x + w * .08f, c.y - h * .02f), new Vector2(c.x - w * .15f, c.y + h * .5f), color, line * 1.3f);
            }
            else if (slot == 5) // botiquín
            {
                Box(c.x - w * .42f, c.y - h * .27f, w * .84f, h * .54f, color);
                Box(c.x - line * .55f, c.y - h * .22f, line * 1.1f, h * .44f, Ink);
                Box(c.x - w * .22f, c.y - line * .55f, w * .44f, line * 1.1f, Ink);
            }
            else // objeto
            {
                Diamond(c.x, c.y, size * .52f, color);
                Box(c.x - line * .55f, c.y - line * .55f, line * 1.1f, line * 1.1f, Ink);
            }
        }

        static Texture2D MakeWheelDisc()
        {
            const int side = 96;
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, false, true)
            { name = "Selector radial · disco", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color32[side * side];
            float centre = (side - 1) * .5f, radius = side * .47f;
            for (int y = 0; y < side; y++) for (int x = 0; x < side; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(centre, centre));
                byte alpha = (byte)(Clamp01((radius + 1 - distance) * 255) * .9f);
                pixels[y * side + x] = new Color32(255, 255, 255, alpha);
            }
            texture.SetPixels32(pixels); texture.Apply(false, true);
            return texture;
        }
    }
}
