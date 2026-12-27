using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static TT.Studio;

namespace TT
{
    public sealed partial class Friday
    {
        // Selector radial compartido por armas, botiquines y utilidades. Se
        // activa con la rueda del ratón y desaparece suavemente al dejar de
        // usarla, sin abrir una pantalla que congele la partida.
        bool weaponWheelOpen;
        int weaponWheelSlot = -1;
        float weaponWheelLife;
        Texture2D weaponWheelDisc;

        void WeaponWheelInput(Encounter e, float dt)
        {
            var mouse = Mouse.current;
            float delta = mouse == null ? 0 : mouse.scroll.ReadValue().y;
            if (Abs(delta) > .01f)
            {
                if (!weaponWheelOpen) weaponWheelSlot = e.gun;
                weaponWheelOpen = true;
                weaponWheelLife = 1.18f;
                int direction = delta > 0 ? -1 : 1;
                int slot = weaponWheelSlot;
                for (int step = 0; step < 7; step++)
                {
                    slot = (slot + direction + 7) % 7;
                    if (WheelAvailable(e, slot)) break;
                }
                weaponWheelSlot = slot;
                if (slot < 5 && (e.bag & (1 << slot)) != 0 && slot != e.gun)
                {
                    if (e.online) SendOrder("equip", slot); else Equip(e, slot);
                    e.delay = .23f;
                    Sound("switch");
                }
                else if (slot == 5)
                    Say(e.online && myState != null && myState.Kits > 0 ?
                        "Botiquín seleccionado · F para reanimar" : "No llevas botiquines");
                else if (slot == 6)
                {
                    var item = n == null ? null : n.QuickSupply(false) ?? n.QuickSupply(true);
                    if (item != null)
                    {
                        Equip(item);
                        Say(item.recipe.drink ? "Bebida preparada · Q para usar" : "Comida preparada · C para usar");
                    }
                    else Say("Sin objetos disponibles");
                }
            }
            if (weaponWheelOpen)
            {
                weaponWheelLife -= dt;
                if (weaponWheelLife <= 0) weaponWheelOpen = false;
            }
        }

        bool WheelAvailable(Encounter e, int slot)
        {
            if (slot < 5) return (e.bag & (1 << slot)) != 0;
            if (slot == 5) return e.online ? myState != null && myState.Kits > 0 : false;
            return n != null && (n.QuickSupply(false) != null || n.QuickSupply(true) != null);
        }

        void DrawWeaponWheel()
        {
            if (!weaponWheelOpen || encounter == null) return;
            if (!weaponWheelDisc) weaponWheelDisc = MakeWheelDisc();
            float alpha = SmoothStep(0, 1, Min(1, weaponWheelLife * 6));
            // Filtro de fondo compatible con WebGL. El velo oscuro y las
            // bandas translúcidas conservan el contraste sin otro blit de
            // cámara, con un resultado de desenfoque suave y barato.
            Box(0, 0, 1280, 720, Alpha(Ink, .43f * alpha));
            for (int i = 0; i < 6; i++)
                Box(0, 70 + i * 105, 1280, 1, Alpha(Mist, .025f * alpha));
            const float cx = 640, cy = 360, radius = 158, disc = 94;
            Box(cx - 3, cy - radius - 18, 6, radius * 2 + 36, Alpha(Mint, .22f * alpha));
            Box(cx - radius - 18, cy - 3, radius * 2 + 36, 6, Alpha(Mint, .22f * alpha));
            for (int i = 0; i < 7; i++)
            {
                float angle = -90 + i * 360f / 7f;
                float rad = angle * Deg2Rad;
                float x = cx + Cos(rad) * radius - disc * .5f;
                float y = cy + Sin(rad) * radius - disc * .5f;
                bool available = WheelAvailable(encounter, i);
                bool selected = weaponWheelSlot == i;
                Color tint = selected ? Peach : available ? Mint : Alpha(Mist, .35f);
                GUI.color = Alpha(tint, alpha * (selected ? .98f : .84f)).linear;
                GUI.DrawTexture(new Rect(x, y, disc, disc), weaponWheelDisc, ScaleMode.StretchToFill, true);
                GUI.color = Color.white;
                string title = i < 5 ? WeaponView.Name(i).ToUpperInvariant() : i == 5 ? "BOTIQUÍN" : "OBJETO";
                string detail = i < 5 ? ((encounter.bag & (1 << i)) != 0 ? "ARMADO" : "VACÍO") :
                    i == 5 ? (available ? "F · REVIVIR" : "SIN KIT") : (available ? "C / Q · USAR" : "SIN OBJETO");
                Center(x - 5, y + 22, disc + 10, 22, title, i < 5 ? 13 : 11, tint, true);
                Center(x - 5, y + 47, disc + 10, 20, detail, 10, selected ? Peach : Mist, false);
                if (i < 5) Center(x - 5, y + 66, disc + 10, 17, (i + 1).ToString(), 12, tint, true);
            }
            GUI.color = Alpha(Ink, .94f * alpha).linear;
            GUI.DrawTexture(new Rect(cx - 59, cy - 59, 118, 118), weaponWheelDisc, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;
            Center(cx - 110, cy - 26, 220, 28, "SELECCIÓN RÁPIDA", 15, Mint, true);
            Center(cx - 110, cy + 6, 220, 23, "Rueda para cambiar · suelta para cerrar", 11, Mist, false);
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
