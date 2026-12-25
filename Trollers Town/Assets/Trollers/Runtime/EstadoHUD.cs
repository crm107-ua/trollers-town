using UnityEngine;

namespace TT
{
    public sealed partial class Friday
    {
        // El orden enlaza la columna del HUD, las filas del móvil y el atlas.
        enum Vital { Salud, Energia, Cordura, Desfase, Hambre, Sed, Cansancio, Vejiga, Escudo }
        static readonly string[] vitalNames = {
            "Salud", "Energía", "Cordura", "Desfase", "Hambre", "Sed", "Cansancio", "Vejiga"
        };
        static readonly string[] alertNames = { "Normal", "Alerta leve", "Alerta moderada", "Alerta grave", "Alerta crítica" };
        static readonly Color mild = new Color32(255, 219, 100, 255);
        static readonly Color critical = new Color32(211, 149, 255, 255);

        // Límites de presentación. El móvil y el HUD leen la noche sin modificarla.
        static int AlertLevel(Vital stat, float value, int cap)
        {
            switch (stat)
            {
                case Vital.Salud:
                    return value <= 20 ? 4 : value <= 40 ? 3 : value <= 60 ? 2 : value < 100 ? 1 : 0;
                case Vital.Energia:
                    return value <= 0 ? 4 : value < 12 ? 3 : value <= cap * .25f ? 2 : value <= cap * .4f ? 1 : 0;
                case Vital.Cordura:
                    return value < 15 ? 4 : value < 35 ? 3 : value < 50 ? 2 : value < 70 ? 1 : 0;
                case Vital.Desfase:
                    return value >= 100 ? 4 : value >= 60 ? 3 : value >= 40 ? 2 : value >= 20 ? 1 : 0;
                default:
                    return value >= 95 ? 4 : value >= 85 ? 3 : value >= 80 ? 2 : value >= 70 ? 1 : 0;
            }
        }

        static Color SeverityColor(int level) => level switch {
            1 => mild, 2 => Orange, 3 => Red, 4 => critical, _ => Mint
        };

        float VitalValue(Vital stat) => stat switch {
            Vital.Salud => n.health, Vital.Energia => n.energy, Vital.Cordura => n.sanity,
            Vital.Desfase => n.drift, Vital.Hambre => n.hunger, Vital.Sed => n.thirst,
            Vital.Cansancio => n.fatigue, Vital.Vejiga => n.bladder, _ => 0
        };

        void DrawStatusIcons()
        {
            if (Event.current.type != EventType.Repaint) return;
            // Debajo del BOE. En táctil se reservan los 292 px inferiores para los botones.
            int rows = MobileTouchMode ? 5 : 9;
            int slot = 0;
            for (int i = 0; i < vitalNames.Length; ++i)
            {
                var stat = (Vital)i;
                int level = AlertLevel(stat, VitalValue(stat), n.energyCap);
                if (level > 0) StatusBadge(slot++, rows, stat, level);
            }
            if (n.immune > 0) StatusBadge(slot, rows, Vital.Escudo, 0);
        }

        void StatusBadge(int slot, int rows, Vital stat, int level)
        {
            float x = 1214 - 48 * (slot / rows), y = 172 + 46 * (slot % rows);
            Color tint = SeverityColor(level);
            bool shield = stat == Vital.Escudo;
            Box(x, y, 42, 42, Alpha(Ink, .94f));
            if (level == 4 && flash)
                Box(x, y, 42, 42, Alpha(tint, .13f + .09f * Mathf.Sin(Time.unscaledTime * 4)));
            VitalIcon(stat, x + 9, y + (shield ? 9 : 5), 24, tint);
            // Las marcas permiten distinguir la gravedad incluso sin percibir los colores.
            if (!shield)
                for (int i = 0; i < 4; ++i)
                    Box(x + 6 + 8 * i, y + 33, 6, 4, i < level ? tint : Alpha(White, .24f));
        }

        string CareHint(Vital stat, float value, bool touch)
        {
            if (walk) return stat switch {
                Vital.Salud => "Los golpes del Pato te quitan salud.",
                Vital.Energia => "Se gasta al correr y se recupera al caminar.",
                Vital.Cordura => "Baja si te persiguen. Se recupera en la sede.",
                Vital.Desfase => "Aumenta al romper objetos e infringir decretos.",
                Vital.Hambre => "El hambre hace que recuperes energía más despacio.",
                Vital.Sed => "Si tienes mucha sed, correr cuesta más energía.",
                Vital.Cansancio => "El cansancio reduce tu energía máxima.",
                Vital.Vejiga => "Con la vejiga llena, tus pasos hacen más ruido.",
                _ => ""
            };
            switch (stat)
            {
                case Vital.Salud:
                    if (n.immune > 0) return "Escudo activo · Protección temporal tras el golpe.";
                    return n.actor == Cabinet.Manuel ? "Comer recupera hasta 12 de salud." : "Evita al Pato. Sin salud termina la noche.";
                case Vital.Energia:
                    if (!n.CanRun(false)) return "Sin aliento. Vuelve a 12 de energía para correr.";
                    return n.energyCap == 65 ? "El cansancio limita tu energía. Busca un banco." : "Deja de correr para recuperar energía.";
                case Vital.Cordura:
                    return value < 35 ? "Puedes oír pasos falsos. Vuelve a la sede." : "Se recupera en la sede si nadie te persigue.";
                case Vital.Desfase:
                    if (value >= 100) return "Desfase máximo. Sal del parque y vuelve a la sede.";
                    if (value >= 80) return "Niebla y apariciones más frecuentes del Suplente.";
                    if (value >= 60) return "La niebla reduce la visibilidad.";
                    if (value >= 40) return "Tras Kansas, el Pato ya puede estar activo.";
                    return "Las roturas y las infracciones aumentan el desfase.";
                case Vital.Hambre:
                    if (touch) return value >= 85 ? "Recuperación de energía −30 %. Busca comida." :
                        n.food > 0 ? "Un bocadillo quita 45 de hambre." : "Hay cena gratis en la sede.";
                    return (value >= 85 ? "Recuperación de energía −30 %. " : "") +
                           (n.food > 0 ? "Mantén C para comer." : "Cena gratis en la sede con H.");
                case Vital.Sed:
                    if (touch) return value >= 85 ? "Correr cuesta un 30 % más de energía. Bebe agua." :
                        n.drinks > 0 ? "Cada trago quita 35 de sed y llena la vejiga." : "Rellena la cantimplora en una fuente.";
                    return (value >= 85 ? "Correr cuesta un 30 % más. " : "") +
                           (n.drinks > 0 ? "Mantén Q para beber." : "Rellena en una fuente con E.");
                case Vital.Cansancio:
                    return (value >= 85 ? "Energía máxima 65. " : "") +
                           (cargo.Heavy ? "Suelta el peso y usa un banco." : touch ? "Descansa en un banco." : "Descansa en un banco con E.");
                case Vital.Vejiga:
                    if (touch) return value >= 85 ? "El Pato oye tus pasos a 5 m. Mantén MEAR." : "Mantén MEAR sin moverte. Suelta para parar.";
                    return value >= 85 ? "El Pato oye tus pasos a 5 m. Mantén M o usa el aseo con E." : "Mantén M sin moverte o usa el aseo con E.";
                default: return "";
            }
        }

        void DrawPhoneStatus()
        {
            if (Event.current.type != EventType.Repaint) return;
            bool touch = MobileTouchMode;
            Text(88, 132, 530, 34, "ESTADO    /    " + Names[role], 17, Mint);
            Text(650, 132, 540, 34, "NECESIDADES    /    Aviso al 70 % · Efecto al 85 %", 16, Mint);
            for (int i = 0; i < vitalNames.Length; ++i)
            {
                var stat = (Vital)i;
                float value = VitalValue(stat);
                int max = stat == Vital.Energia ? n.energyCap : 100;
                int level = AlertLevel(stat, value, max);
                Color tint = SeverityColor(level);
                float x = i < 4 ? 88 : 650, y = 175 + (i % 4) * 92;
                Box(x, y, 542, 84, Alpha(Mist, .16f));
                VitalIcon(stat, x + 15, y + 15, 36, tint);
                Text(x + 66, y + 6, 166, 27, vitalNames[i], 19, Peach);
                Text(x + 235, y + 6, 159, 27, alertNames[level], 15, tint);
                Text(x + 395, y + 6, 131, 27, Mathf.FloorToInt(value) + " / " + max, 18, White, true, TextAnchor.MiddleRight);
                Box(x + 66, y + 37, 460, 5, Alpha(White, .16f));
                Box(x + 66, y + 37, 460 * Mathf.Clamp01(value / max), 5, tint);
                Text(x + 66, y + 44, 467, 36, CareHint(stat, value, touch), 15, White, false);
            }
            if (walk)
            {
                Text(88, 556, 1030, 30, "PASEO LIBRE    /    Sin desgaste. Estos efectos se aplican al jugar el viernes.", 17, Peach);
                return;
            }
            Text(88, 556, 658, 30, "Cantimplora    " + n.drinks + " / 2      ·      Bocadillos    " + n.food, 18, Peach);
            string use = n.food == 0 && n.drinks == 0 ? "Sin provisiones. Vuelve a la sede para reponer fuerzas." :
                         touch ? "Mantén USA durante 2 s sin moverte. Si hay agua, bebes primero." :
                         n.food == 0 ? "Cierra el móvil y mantén Q durante 2 s para beber sin moverte." :
                         n.drinks == 0 ? "Cierra el móvil y mantén C durante 2 s para comer sin moverte." :
                         "Cierra el móvil y mantén C o Q durante 2 s sin moverte.";
            Text(88, 590, 662, 29, use, 16, White, false);
            string restock = !touch ? "En la sede puedes cenar gratis con H y rellenar agua con G." :
                             n.food == 0 && n.drinks == 0 ? "Mantén USA junto a una fuente para rellenar la cantimplora." :
                             "Cuando se acaben las provisiones, usa el mismo botón en bancos, fuentes y aseos.";
            Text(88, 623, 665, 28, restock, 15, Mist, false);
        }

        // Atlas de pictogramas de 12 × 12. Se crea una vez y no requiere fuentes de emoji.
        const int IconSide = 12;
        Texture2D vitalAtlas;

        void VitalIcon(Vital stat, float x, float y, float side, Color tint)
        {
            if (!vitalAtlas)
            {
                vitalAtlas = MakeVitalAtlas();
                destroyCancellationToken.Register(() => Destroy(vitalAtlas));
            }
            float step = IconSide / (float)vitalAtlas.width;
            Color previous = GUI.color;
            GUI.color = tint.linear;
            GUI.DrawTextureWithTexCoords(new Rect(x, y, side, side), vitalAtlas,
                new Rect((int)stat * step, 0, step, 1));
            GUI.color = previous;
        }

        static Texture2D MakeVitalAtlas()
        {
            string[] rows = {
                // Salud
                "............", "..###..###..", ".##########.", "###.########",
                "##.#########", "############", ".##########.", "..########..",
                "...######...", "....####....", ".....##.....", "............",
                // Energía
                "......####..", ".....####...", "....####....", "...####.....",
                "..####......", ".##########.", ".#########..", ".....####...",
                "....####....", "...####.....", "...##.......", "..#.........",
                // Cordura
                "....#..#....", "..###..###..", ".####..####.", ".##.#..#.##.",
                "###.#..#.###", "#.###..###.#", "##..#..#..##", "#####..#####",
                ".##.#..#.##.", ".####..####.", "..###..###..", "....#..#....",
                // Desfase
                ".....##.....", "...######...", "..###..###..", ".##......##.",
                "###..##..###", "##..####..##", "##..####..##", "###..##..###",
                ".##......##.", "..###..###..", "...######...", ".....##.....",
                // Hambre
                "............", "....####....", "..########..", ".###.##.###.",
                "############", "............", ".###..###...", "##..###..###",
                "............", "############", ".##########.", "............",
                // Sed
                ".....##.....", ".....##.....", "....####....", "...######...",
                "...######...", "..########..", ".##########.", ".##.#######.",
                ".##.#######.", "..##..####..", "...######...", "....####....",
                // Cansancio
                "....###.....", "..####......", ".####...#...", ".###...###..",
                "####....#...", "####........", "####........", ".####......#",
                ".#####...###", "..#########.", "...#######..", ".....###....",
                // Vejiga
                "............", "####........", "####........", "####........",
                "####........", "############", ".##########.", "..########..",
                "....####....", "....####....", "...######...", "............",
                // Escudo
                ".....##.....", "..########..", "############", "##...##...##",
                "##...##...##", "##.######.##", ".#.######.#.", ".##..##..##.",
                "..##.##.##..", "...######...", "....####....", ".....##.....",
            };
            int width = rows.Length;
            var pixels = new Color32[width * IconSide];
            for (int i = 0; i < rows.Length; i++)
            {
                int offset = (IconSide - 1 - i % IconSide) * width + i / IconSide * IconSide;
                for (int x = 0; x < IconSide; x++)
                    if (rows[i][x] == '#') pixels[offset + x] = new Color32(255, 255, 255, 255);
            }
            var atlas = new Texture2D(width, IconSide, TextureFormat.RGBA32, false) {
                name = "Estado HUD", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point
            };
            atlas.SetPixels32(pixels);
            atlas.Apply(false, true);
            return atlas;
        }
    }
}
