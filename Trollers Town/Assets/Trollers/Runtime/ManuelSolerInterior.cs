using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static TT.Studio;

namespace TT
{
    // Procedural, enterable interpretation of Manuel Soler nº1. The street
    // shell follows the PPMS frontage. Interior furniture uses the supplied
    // living-room photo as an authored reference and remains independent from
    // the private source image at runtime.
    public sealed partial class Friday
    {
        const float SolerFloorHeight = 3.02f;
        // PPMSN is the Manuel Soler frontage. The previous anchor sat in the
        // carriageway, which made the portal and interior slabs render as an
        // obstacle in the middle of the street. This point is the measured
        // facade position of the central 0.493 entry bay.
        static readonly Vector3 SolerPortal = new Vector3(31.44f, 0, -19.02f);
        Transform solerRoot, solerLift, solerLiftLabel;
        readonly List<Transform> solerDoors = new List<Transform>(10);
        bool solerInside;
        int solerFloor;
        int solerRoomSide;
        float solerBaseY;
        bool solerBuilt;
        static readonly Color SolerWarm = Hex("F5D7A5");
        static readonly Color SolerCold = Hex("B7D3DE");

        void BuildManuelSolerInterior()
        {
            if (!run || solerBuilt) return;
            solerBaseY = Town.Ground(SolerPortal);
            solerRoot = Group(run, "Calle Manuel Soler 1 · Portal e interiores", SolerPortal);
            solerRoot.localRotation = Quaternion.Euler(0, 167, 0);
            solerRoot.localPosition = new Vector3(SolerPortal.x, solerBaseY, SolerPortal.z);
            solerBuilt = true;
            BuildSolerPortal();
            for (int floor = 0; floor < 5; floor++)
            {
                float y = floor * SolerFloorHeight;
                BuildLanding(floor, y);
                BuildApartment(floor, -1, y);
                BuildApartment(floor, 1, y);
            }
            BuildStairs();
            BuildLift();
            BuildSolerDetailedSalon(4, SolerFloorHeight * 4);
        }

        void BuildSolerPortal()
        {
            // Exterior reading from the supplied street capture. A stone
            // surround, dark vertical gate and the broad shutter to the right.
            Shape(solerRoot, "74777A", -1.62f, 1.46f, .02f, .26f, 2.92f, .22f, 0, false, true);
            Shape(solerRoot, "74777A", 1.62f, 1.46f, .02f, .26f, 2.92f, .22f, 0, false, true);
            Shape(solerRoot, "74777A", 0, 2.82f, .02f, 3.50f, .20f, .22f, 0, false, true);
            Shape(solerRoot, "303238", 0, 1.44f, -.115f, 2.44f, 2.72f, .07f);
            for (int i = -10; i <= 10; i++)
                Shape(solerRoot, "14171B", i * .112f, 1.45f, -.18f, .035f, 2.67f, .05f);
            Shape(solerRoot, "B88A4B", .24f, 1.27f, -.24f, .05f, .28f, .045f, 2);
            Shape(solerRoot, "B7B8B8", -2.45f, 1.42f, -.02f, 1.82f, 2.82f, .08f);
            for (int i = 0; i < 17; i++)
                Shape(solerRoot, "25282D", 1.84f, .23f + i * .145f, -.16f, 3.65f, .035f, .055f);
            Shape(solerRoot, "5E6267", 0, 2.92f, -.02f, 3.74f, .16f, .31f);
            Shape(solerRoot, "5B504A", 0, -.04f, .35f, 6.7f, .10f, 2.15f, 0, false, true);
            Label(solerRoot, "MANUEL SOLER · 1", new Vector3(0, 3.12f, -.27f), .095f, SolerWarm);
        }

        void BuildLanding(int floor, float y)
        {
            string floorName = floor == 0 ? "Bajo" : floor + "º";
            Shape(solerRoot, "6E574C", 0, y - .045f, 5.2f, 5.25f, .09f, 7.9f, 0, false, true);
            // Leave a vertical opening above the stair flight so the
            // controller can actually climb between landings.
            Shape(solerRoot, "E1DDD2", -2.34f, y + 2.80f, 5.2f, .52f, .08f, 7.9f);
            Shape(solerRoot, "E1DDD2", .96f, y + 2.80f, 5.2f, 3.28f, .08f, 7.9f);
            // Side walls are split around the two apartment doors.
            Wall(solerRoot, "D8D1C4", -2.66f, y + 1.38f, 1.42f, .16f, 2.76f, 3.90f);
            Wall(solerRoot, "D8D1C4", -2.66f, y + 1.38f, 7.08f, .16f, 2.76f, 1.95f);
            Wall(solerRoot, "D8D1C4", 2.66f, y + 1.38f, 1.42f, .16f, 2.76f, 3.90f);
            Wall(solerRoot, "D8D1C4", 2.66f, y + 1.38f, 7.08f, .16f, 2.76f, 1.95f);
            Wall(solerRoot, "D8D1C4", 0, y + 1.38f, 9.02f, 5.28f, 2.76f, .16f);
            Wall(solerRoot, "D8D1C4", -1.84f, y + 1.38f, .92f, 1.48f, 2.76f, .16f);
            Wall(solerRoot, "D8D1C4", 1.84f, y + 1.38f, .92f, 1.48f, 2.76f, .16f);
            // Right and left apartment door leaves, with brass handles.
            Door(floor, -1, y);
            Door(floor, 1, y);
            Shape(solerRoot, "A9A094", 0, y + .09f, .87f, 4.12f, .035f, .06f);
            Shape(solerRoot, "A9A094", 0, y + 2.60f, .87f, 4.12f, .035f, .06f);
            Label(solerRoot, floorName, new Vector3(0, y + 2.45f, .79f), .08f, SolerWarm);
        }

        void Door(int floor, int side, float y)
        {
            float x = side * 2.69f;
            var d = Shape(solerRoot, floor == 4 && side > 0 ? "5B4437" : "6D625B",
                x, y + 1.22f, 3.18f, .09f, 2.28f, 1.16f, 0, false, true);
            solerDoors.Add(d);
            Shape(solerRoot, "B48A56", x - side * .06f, y + 1.11f, 3.18f, .04f, .12f, .05f, 2);
            Shape(solerRoot, "C3A06B", x - side * .07f, y + 1.34f, 3.18f, .025f, .32f, .025f, 2);
        }

        void Wall(Transform parent, string material, float x, float y, float z, float w, float h, float d)
            => Shape(parent, material, x, y, z, w, h, d, 0, false, true);

        void BuildApartment(int floor, int side, float y)
        {
            float cx = side * 5.25f;
            string room = side > 0 ? "Derecha" : "Izquierda";
            Transform r = Group(solerRoot, $"{floor}º {room}", new Vector3(cx, y, 5.35f));
            Shape(r, "746050", 0, -.04f, 0, 4.45f, .08f, 7.55f, 0, false, true);
            Shape(r, "E0DBD0", 0, 2.79f, 0, 4.45f, .08f, 7.55f);
            Wall(r, "D9D0C3", 0, 1.38f, 3.77f, 4.45f, 2.76f, .16f);
            Wall(r, "D9D0C3", side > 0 ? 2.15f : -2.15f, 1.38f, 0, .16f, 2.76f, 7.55f);
            Wall(r, "D9D0C3", -side * 2.15f, 1.38f, 0, .16f, 2.76f, 7.55f);
            // Keep the doorway open towards the central landing.
            Wall(r, "D9D0C3", 0, 1.38f, -3.77f, 1.48f, 2.76f, .16f);
            if (floor != 4 || side < 0) GenericApartment(r, floor, side);
        }

        void GenericApartment(Transform r, int floor, int side)
        {
            Shape(r, "5F4A3E", side * .45f, .72f, .8f, 1.55f, .10f, .72f);
            Shape(r, "5F4A3E", side * .95f, .72f, 1.12f, .72f, .10f, 1.40f);
            Shape(r, "4A3A32", -side * .62f, .56f, -1.35f, 1.65f, 1.04f, .43f);
            Label(r, "VIVIENDA", new Vector3(0, 2.55f, 3.65f), .06f, Alpha(SolerWarm, .65f));
        }

        void BuildStairs()
        {
            for (int floor = 0; floor < 4; floor++)
            {
                float y = floor * SolerFloorHeight;
                for (int i = 0; i < 15; i++)
                {
                    float h = (i + 1) * .201f;
                    Shape(solerRoot, "806A5C", -1.72f, y + h * .5f, 5.18f + i * .31f,
                        1.48f, h, .34f, 0, false, true);
                }
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    float x = -1.72f + sign * .76f;
                    Shape(solerRoot, "8C7868", x, y + 1.48f, 7.18f, .045f, 1.0f, .045f, 2, false, true);
                    Shape(solerRoot, "8C7868", x, y + 1.0f, 5.18f, .045f, .045f, 4.3f, 0, false, true);
                }
            }
        }

        void BuildLift()
        {
            solerLift = Group(solerRoot, "Ascensor · Cabina", new Vector3(1.48f, .08f, 7.16f));
            Shape(solerLift, "222329", 0, 1.35f, 0, 1.46f, 2.72f, 1.42f, 0, false, true);
            Shape(solerLift, "69757A", 0, 1.27f, -.75f, 1.10f, 2.44f, .045f);
            Shape(solerLift, "C7A66A", -.35f, 1.28f, -.79f, .035f, .18f, .035f, 2);
            Shape(solerLift, "C7A66A", .35f, 1.28f, -.79f, .035f, .18f, .035f, 2);
            for (int f = 0; f < 5; f++)
                Label(solerLift, f.ToString(), new Vector3(-.48f, .42f + f * .33f, -.80f), .045f,
                    f == 4 ? SolerWarm : Alpha(White, .55f));
            solerLiftLabel = Group(solerLift, "Ascensor · flecha", new Vector3(0, 2.72f, -.78f));
            Label(solerLiftLabel, "ASCENSOR", Vector3.zero, .065f, SolerWarm);
        }

        void BuildSolerDetailedSalon(int floor, float y)
        {
            Transform r = Group(solerRoot, "4º derecha · salón de referencia", new Vector3(5.25f, y, 5.35f));
            // Hydraulic tile floor and low skirting.
            for (int ix = -4; ix <= 4; ix++) for (int iz = -7; iz <= 7; iz++)
            {
                int c = ((ix + iz) & 1) == 0 ? 0x76513F : 0x654331;
                Shape(r, c.ToString("X6"), ix * .47f, .012f, iz * .47f, .455f, .024f, .455f);
            }
            Shape(r, "E4DED2", 0, 2.78f, 0, 4.45f, .08f, 7.55f);
            for (int ix = -4; ix <= 4; ix++) for (int iz = -7; iz <= 7; iz++)
                Shape(r, "F3F0E7", ix * .47f, 2.82f, iz * .47f, .43f, .018f, .43f);
            // Textured plaster wall bands and suspended ceiling grid.
            Shape(r, "E8E2D6", 0, 1.36f, 3.77f, 4.45f, 2.7f, .12f);
            Shape(r, "E8E2D6", -2.15f, 1.36f, 0, .12f, 2.7f, 7.55f);
            Shape(r, "E8E2D6", 2.15f, 1.36f, 0, .12f, 2.7f, 7.55f);
            for (int ix = -4; ix <= 4; ix++) Shape(r, "D6D1C6", ix * .47f, 2.80f, 0, .018f, .018f, 7.35f);
            for (int iz = -7; iz <= 7; iz++) Shape(r, "D6D1C6", 0, 2.80f, iz * .47f, 4.25f, .018f, .018f);
            Shape(r, "DDD8CC", 0, 2.88f, 0, .50f, .08f, .50f, 1, false, true);
            Shape(r, "FFF0C2", 0, 2.87f, 0, .33f, .04f, .33f, 1, true);

            // Three-pane rear window, roller shutter, curtain folds and view.
            float z = 3.66f;
            Shape(r, "AFC1C8", 0, 1.65f, z, 3.24f, 1.48f, .045f, 0, true);
            for (int x = -1; x <= 1; x++) Shape(r, "BFC5C4", x * 1.08f, 1.65f, z - .04f, .045f, 1.52f, .08f);
            Shape(r, "B8B1A5", 0, 2.36f, z - .08f, 3.30f, .055f, .06f);
            for (int i = 0; i < 11; i++) Shape(r, "6E7070", 0, 2.41f - i * .075f, z - .11f, 3.10f, .026f, .03f);
            for (int sign = -1; sign <= 1; sign += 2)
                for (int i = 0; i < 7; i++) Shape(r, "CBB5A2", sign * (1.72f + i * .055f), 1.62f, z - .15f,
                    .07f, 1.62f, .22f);
            Shape(r, "A7AFAC", 1.66f, .50f, z - .16f, .18f, .72f, .11f);
            // Mountain/rooftop silhouette through the glass.
            Shape(r, "7C8D72", 0, .82f, z + .08f, 2.55f, .54f, .04f, 0, true);
            Shape(r, "AF4D3D", -.55f, .58f, z + .06f, 1.05f, .35f, .04f);

            // Sofa and armchairs with floral cushions.
            Sofa(r, -.10f, .53f, 1.22f, 2.25f, .68f, .56f);
            Sofa(r, -1.66f, .53f, .88f, .68f, .68f, 1.72f);
            Shape(r, "6D5545", 1.32f, .39f, -.08f, .72f, .62f, .72f);
            Cushion(r, -.50f, 1.03f, 1.22f, .28f);
            Cushion(r, .43f, 1.03f, 1.22f, .28f);
            Cushion(r, -1.66f, .96f, .86f, .25f);
            // Coffee table with tray, cups, paper roll and controllers.
            Shape(r, "6C432B", -.05f, .39f, .30f, 1.56f, .09f, .72f);
            for (int side = -1; side <= 1; side += 2) Shape(r, "4A3025", -.05f + side * .58f, .18f, .30f, .07f, .36f, .07f, 0, false, true);
            Shape(r, "C2B49A", -.04f, .47f, .28f, .74f, .028f, .32f);
            Shape(r, "F2ECE0", -.23f, .53f, .25f, .12f, .08f, .12f, 1);
            Shape(r, "F2ECE0", .22f, .53f, .34f, .12f, .08f, .12f, 1);
            Shape(r, "EDE5D4", .42f, .53f, .10f, .12f, .17f, .12f);
            Shape(r, "D3D3CB", .00f, .54f, .48f, .34f, .04f, .10f);

            // Round dining table and cluttered tablecloth on the left.
            Shape(r, "4D3329", -1.47f, .49f, -1.88f, 1.25f, .09f, 1.25f, 1, false, true);
            Shape(r, "B8A487", -1.47f, .44f, -1.88f, 1.36f, .03f, 1.36f, 1);
            Shape(r, "4D3329", -1.47f, .18f, -1.88f, .10f, .52f, .10f, 0, false, true);
            for (int i = 0; i < 6; i++) Shape(r, i % 2 == 0 ? "A54731" : "D9B778", -1.82f + (i % 3) * .30f, .54f, -2.02f + (i / 3) * .20f, .10f, .10f, .10f, 1);
            for (int side = -1; side <= 1; side += 2) Shape(r, "8C715B", -1.47f + side * .88f, .36f, -1.88f, .42f, .72f, .42f);

            // Walnut TV unit, devices and framed prints on the right wall.
            Shape(r, "5B3F2B", 1.49f, .44f, .98f, .38f, .66f, 2.15f, 0, false, true);
            Shape(r, "241D1A", 1.27f, .48f, .98f, .04f, .25f, 1.55f);
            Shape(r, "241D1A", 1.70f, .48f, .98f, .04f, .25f, 1.55f);
            Shape(r, "2A2F36", 1.49f, .86f, .98f, .18f, .06f, .32f);
            Shape(r, "C9B89B", 1.49f, .90f, .98f, .06f, .03f, .10f);
            for (int i = 0; i < 3; i++)
            {
                float zz = 1.10f + i * .72f;
                Shape(r, "3A2D28", 2.08f, 1.72f - i * .46f, zz, .045f, .54f, .52f);
                Shape(r, i == 1 ? "8A99A4" : "C6B9A3", 2.05f, 1.72f - i * .46f, zz - .03f, .012f, .43f, .41f);
            }
            // Three low ottomans like the reference photo.
            Ottoman(r, .70f, .25f, -1.34f);
            Ottoman(r, 1.60f, .25f, -.98f);
            Ottoman(r, .72f, .25f, -2.84f);
        }

        void Sofa(Transform p, float x, float y, float z, float w, float h, float d)
        {
            Shape(p, "68625E", x, y, z, w, h, d, 0, false, true);
            Shape(p, "80736B", x, y + h * .70f, z - d * .48f, w * .92f, h * .70f, .14f);
            for (int i = -1; i <= 1; i += 2) Shape(p, "6E625C", x + i * w * .43f, y + h * .30f, z, .13f, h * .84f, d * .88f);
        }
        void Cushion(Transform p, float x, float y, float z, float size)
            => Shape(p, "927B6D", x, y, z, size, size * .72f, size * .26f, 0, false, true);
        void Ottoman(Transform p, float x, float y, float z)
        {
            Shape(p, "B5A16D", x, y, z, .58f, .28f, .58f, 0, false, true);
            Shape(p, "8E7657", x, y + .18f, z, .51f, .08f, .51f);
        }

        void InteriorTick(float dt)
        {
            if (!live || !player || !solerBuilt) return;
            Vector3 local = solerRoot.InverseTransformPoint(player.position);
            bool inside = local.x > -8.0f && local.x < 8.0f && local.z > -.4f && local.z < 10.1f && local.y > -.8f && local.y < 15.4f;
            if (!inside)
            {
                solerInside = false; solerRoomSide = 0;
                if ((player.position - (SolerPortal + Vector3.up * solerBaseY)).sqrMagnitude < 3.4f * 3.4f)
                {
                    prompt = "E   Entrar en Manuel Soler nº1";
                    if (Down(Key.E)) EnterSoler();
                }
                return;
            }
            solerInside = true;
            solerFloor = Clamp(FloorToInt((local.y + .08f) / SolerFloorHeight), 0, 4);
            if (solerRoomSide != 0)
            {
                prompt = "E   Volver al rellano   ·   Salón 4º derecha";
                if (Down(Key.E) && Abs(local.x) > 2.1f && local.z < 2.0f) ExitApartment();
                return;
            }
            if (Abs(local.x - 1.48f) < 1.25f && Abs(local.z - 7.16f) < 1.35f)
            {
                int next = (solerFloor + 1) % 5;
                prompt = $"E   Ascensor   ·   planta {next}";
                if (Down(Key.E)) UseSolerLift(next);
                return;
            }
            if (Abs(local.x) > 2.15f && Abs(local.x) < 3.2f && Abs(local.z - 3.18f) < 1.1f)
            {
                int side = local.x > 0 ? 1 : -1;
                prompt = $"E   Abrir puerta {solerFloor}º {(side > 0 ? "derecha" : "izquierda")}";
                if (Down(Key.E)) EnterApartment(side);
                return;
            }
            if (solerFloor == 0 && local.z < 1.65f)
            {
                prompt = "E   Salir al portal";
                if (Down(Key.E)) ExitSoler();
                return;
            }
            prompt = $"Manuel Soler nº1   ·   rellano {solerFloor}º   ·   Escaleras / ascensor";
        }

        void EnterSoler()
        {
            solerInside = true; solerRoomSide = 0; solerFloor = 0;
            Warp(solerRoot.TransformPoint(new Vector3(0, .12f, 1.45f)), 167);
            Say("Manuel Soler nº1 · portal · rellano 0º");
        }
        void ExitSoler()
        {
            solerInside = false; solerRoomSide = 0;
            Warp(new Vector3(SolerPortal.x, solerBaseY, SolerPortal.z) + Quaternion.Euler(0, 167, 0) * new Vector3(0, .12f, -.90f), 167);
            Say("Has salido al portal de Manuel Soler nº1");
        }
        void EnterApartment(int side)
        {
            solerRoomSide = side;
            Vector3 local = new Vector3(side * 5.25f, solerFloor * SolerFloorHeight + .12f, 1.05f);
            Warp(solerRoot.TransformPoint(local), side > 0 ? 167 : -13);
            Say(solerFloor == 4 && side > 0 ? "4º derecha · salón de referencia" : $"{solerFloor}º {(side > 0 ? "derecha" : "izquierda")}");
        }
        void ExitApartment()
        {
            int floor = solerFloor;
            solerRoomSide = 0;
            Warp(solerRoot.TransformPoint(new Vector3(0, floor * SolerFloorHeight + .12f, 3.18f)), 167);
            Say($"Rellano {floor}º");
        }
        void UseSolerLift(int floor)
        {
            solerFloor = floor; solerRoomSide = 0;
            if (solerLift) solerLift.localPosition = new Vector3(1.48f, floor * SolerFloorHeight + .08f, 7.16f);
            Warp(solerRoot.TransformPoint(new Vector3(1.48f, floor * SolerFloorHeight + .12f, 7.16f)), 167);
            Say($"Ascensor · planta {floor}");
        }
    }
}
