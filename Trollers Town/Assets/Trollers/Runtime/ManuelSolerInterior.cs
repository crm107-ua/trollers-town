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
        static readonly Vector3 SolerPortal = new Vector3(31.50f, 0, -19.26f);
        sealed class SolerDoorState
        {
            public int floor, side;
            public Transform hinge, leaf;
            public float amount;
            public bool targetOpen;
            public float closeDelay;
        }
        Transform solerRoot, solerLift, solerLiftLabel, solerGate;
        Transform solerLiftDoorLeft, solerLiftDoorRight;
        Transform solerLiftBarrier;
        readonly List<SolerDoorState> solerDoors = new List<SolerDoorState>(10);
        SolerDoorState solerPendingDoor;
        bool solerDoorBusy, solerDoorEnter, solerDoorExit;
        float solerDoorWait;
        bool solerInside;
        int solerFloor;
        int solerRoomSide;
        float solerBaseY;
        bool solerBuilt;
        float solerGateAmount;
        bool solerGateTargetOpen;
        float solerLiftDoorAmount;
        bool solerLiftDoorTargetOpen;
        bool solerLiftMoving, solerLiftRiding;
        int solerLiftTargetFloor;
        float solerLiftStartY, solerLiftTargetY, solerLiftTravel;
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
            solerGate = Group(solerRoot, "Cancela · apertura automática");
            Shape(solerGate, "303238", 0, 1.44f, -.115f, 2.44f, 2.72f, .07f);
            for (int i = -10; i <= 10; i++)
                Shape(solerGate, "14171B", i * .112f, 1.45f, -.18f, .035f, 2.67f, .05f);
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
            // A continuous, slightly oversized landing closes the former gaps
            // between the portal, the stair flight and both apartments.
            // The stairwell is a real opening through floors 0–3. The four
            // slabs around it leave a 1.98 m clear lane for the 1.48 m stair
            // flight, while the top landing and both side strips remain solid.
            if (floor < 4)
            {
                Shape(solerRoot, "6E574C", 0, y - .045f, 2.25f, 6.30f, .09f, 4.50f, 0, false, true);
                Shape(solerRoot, "6E574C", -2.85f, y - .045f, 6.65f, .60f, .09f, 4.30f, 0, false, true);
                // The lift has a real shaft opening. Keep the public path in
                // front of it and return the floor around the rear of the
                // cabin so the landing never intersects the moving cabin.
                Shape(solerRoot, "6E574C", 1.13f, y - .045f, 5.42f, 4.04f, .09f, 1.84f, 0, false, true);
                Shape(solerRoot, "6E574C", -.245f, y - .045f, 7.42f, 1.29f, .09f, 2.76f, 0, false, true);
                Shape(solerRoot, "6E574C", 2.855f, y - .045f, 7.42f, .59f, .09f, 2.76f, 0, false, true);
                Shape(solerRoot, "6E574C", 0, y - .045f, 9.05f, 6.30f, .09f, .50f, 0, false, true);
                // Hidden safety deck below the stair flight. It catches a
                // missed edge without changing the visible stair profile.
                ColliderOnly(solerRoot, -1.72f, y - .075f, 6.75f, 1.66f, .04f, 4.50f);
                // Low plaster curbs define the stairwell edge and stop the
                // capsule from slipping sideways into the shaft.
                Shape(solerRoot, "B8A99A", -2.57f, y + .48f, 6.75f, .10f, .96f, 4.50f, 0, false, true);
                Shape(solerRoot, "B8A99A", -.87f, y + .48f, 6.75f, .10f, .96f, 4.50f, 0, false, true);
            }
            else Shape(solerRoot, "6E574C", 0, y - .045f, 4.65f, 6.30f, .09f, 9.30f, 0, false, true);
            // A restrained terrazzo grid makes each landing read as a real
            // shared hall while stopping before the open stairwell.
            if (floor < 4)
            {
                for (int ix = -5; ix <= 5; ix++)
                    Shape(solerRoot, "8C7466", ix * .52f, y + .012f, 2.25f, .012f, .018f, 4.18f);
                for (int iz = 0; iz <= 4; iz++)
                    Shape(solerRoot, "8C7466", 0, y + .012f, .42f + iz * .86f, 5.96f, .018f, .012f);
            }
            Shape(solerRoot, "B8A99A", -2.57f, y + .13f, 1.20f, .08f, .16f, 2.40f);
            Shape(solerRoot, "B8A99A", -2.57f, y + .13f, 6.35f, .08f, .16f, 5.30f);
            Shape(solerRoot, "B8A99A", 2.57f, y + .13f, 1.20f, .08f, .16f, 2.40f);
            Shape(solerRoot, "B8A99A", 2.57f, y + .13f, 6.35f, .08f, .16f, 5.30f);
            Shape(solerRoot, "B8A99A", 0, y + .13f, 8.86f, 5.18f, .16f, .08f);
            Shape(solerRoot, "E1DDD2", -2.34f, y + 2.80f, 4.65f, .52f, .08f, 9.30f);
            Shape(solerRoot, "E1DDD2", .96f, y + 2.80f, 4.65f, 3.28f, .08f, 9.30f);
            // Side walls leave a real door opening at z=3.18. The stair lane
            // remains bounded at the back so a missed step cannot become a
            // fall through all floors.
            Wall(solerRoot, "D8D1C4", -2.66f, y + 1.38f, 1.20f, .16f, 2.76f, 2.40f);
            Wall(solerRoot, "D8D1C4", -2.66f, y + 1.38f, 6.35f, .16f, 2.76f, 5.30f);
            Wall(solerRoot, "D8D1C4", 2.66f, y + 1.38f, 1.20f, .16f, 2.76f, 2.40f);
            Wall(solerRoot, "D8D1C4", 2.66f, y + 1.38f, 6.35f, .16f, 2.76f, 5.30f);
            Wall(solerRoot, "D8D1C4", 0, y + 1.38f, 9.02f, 5.28f, 2.76f, .16f);
            Wall(solerRoot, "D8D1C4", -1.84f, y + 1.38f, .92f, 1.48f, 2.76f, .16f);
            Wall(solerRoot, "D8D1C4", 1.84f, y + 1.38f, .92f, 1.48f, 2.76f, .16f);
            Door(floor, -1, y);
            Door(floor, 1, y);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 3.10f;
                Shape(solerRoot, "B8A99A", x, y + 1.42f, 2.58f, .13f, 2.82f, .13f, 0, false, true);
                Shape(solerRoot, "B8A99A", x, y + 1.42f, 3.78f, .13f, 2.82f, .13f, 0, false, true);
                Shape(solerRoot, "EEE3CF", x, y + 2.78f, 3.18f, .18f, .14f, 1.42f);
            }
            Shape(solerRoot, "FFF0C2", 0, y + 2.72f, 4.40f, 1.15f, .06f, .18f, 1, true);
            Shape(solerRoot, "FFF0C2", 0, y + 2.77f, 4.40f, .25f, .05f, .25f, 1, true);
            // Warm wall sconces make the hall readable in first person and
            // keep the stair edge visible without flattening the night mood.
            for (int side = -1; side <= 1; side += 2)
            {
                Shape(solerRoot, "3A302C", side * 2.48f, y + 1.84f, 2.02f, .07f, .34f, .12f, 0, false, true);
                Shape(solerRoot, "FFF0C2", side * 2.48f, y + 1.87f, 1.93f, .12f, .22f, .04f, 1, true);
                Shape(solerRoot, "3A302C", side * 2.48f, y + 1.84f, 5.22f, .07f, .34f, .12f, 0, false, true);
                Shape(solerRoot, "FFF0C2", side * 2.48f, y + 1.87f, 5.13f, .12f, .22f, .04f, 1, true);
            }
            Shape(solerRoot, "5B4A40", 0, y + .045f, 4.44f, .12f, .018f, 8.28f);
            Shape(solerRoot, "A9A094", 0, y + .09f, .87f, 4.12f, .035f, .06f);
            Shape(solerRoot, "A9A094", 0, y + 2.60f, .87f, 4.12f, .035f, .06f);
            Label(solerRoot, floorName, new Vector3(0, y + 2.45f, .79f), .08f, SolerWarm);
        }

        void Door(int floor, int side, float y)
        {
            float x = side * 3.10f;
            var hinge = Group(solerRoot, $"Puerta {floor}º {(side > 0 ? "derecha" : "izquierda")} · bisagra",
                new Vector3(x, y + 1.22f, 3.18f));
            var leaf = Shape(hinge, floor == 4 && side > 0 ? "5B4437" : "6D625B",
                0, 0, -side * .58f, .09f, 2.28f, 1.16f, 0, false, true);
            var state = new SolerDoorState { floor = floor, side = side, hinge = hinge, leaf = leaf };
            solerDoors.Add(state);
            Shape(hinge, "B48A56", -side * .06f, -.11f, -side * .58f, .04f, .12f, .05f, 2);
            Shape(hinge, "C3A06B", -side * .07f, .12f, -side * .58f, .025f, .32f, .025f, 2);
        }

        void Wall(Transform parent, string material, float x, float y, float z, float w, float h, float d)
            => Shape(parent, material, x, y, z, w, h, d, 0, false, true);

        void ColliderOnly(Transform parent, float x, float y, float z, float w, float h, float d)
        {
            var floor = Shape(parent, "403834", x, y, z, w, h, d, 0, false, true);
            var renderer = floor ? floor.GetComponent<Renderer>() : null;
            if (renderer) renderer.enabled = false;
        }

        void BuildApartment(int floor, int side, float y)
        {
            float cx = side * 5.25f;
            string room = side > 0 ? "Derecha" : "Izquierda";
            Transform r = Group(solerRoot, $"{floor}º {room}", new Vector3(cx, y, 5.35f));
            Shape(r, "746050", 0, -.04f, 0, 4.45f, .08f, 7.55f, 0, false, true);
            Shape(r, "E0DBD0", 0, 2.79f, 0, 4.45f, .08f, 7.55f);
            Wall(r, "D9D0C3", 0, 1.38f, 3.77f, 4.45f, 2.76f, .16f);
            Wall(r, "D9D0C3", side > 0 ? 2.15f : -2.15f, 1.38f, 0, .16f, 2.76f, 7.55f);
            // The inner wall is split around the doorway that meets the
            // landing at z=3.18. This removes the old floating door illusion.
            float innerX = side > 0 ? -2.15f : 2.15f;
            Wall(r, "D9D0C3", innerX, 1.38f, -3.25f, .16f, 2.76f, 1.00f);
            Wall(r, "D9D0C3", innerX, 1.38f, 1.09f, .16f, 2.76f, 5.36f);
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
                // A continuous collision ramp makes the flight reliable for
                // CharacterController and touch controls. The visible treads
                // remain separate geometry, but their risers no longer trap
                // the capsule at the first step.
                var ramp = Shape(solerRoot, "806A5C", -1.72f, y + 1.51f, 6.75f,
                    1.48f, .14f, 4.50f, 0, false, true);
                ramp.localRotation = Quaternion.Euler(-41.9f, 0, 0);
                for (int i = 0; i < 15; i++)
                {
                    float h = (i + 1) * .201f;
                    Shape(solerRoot, "806A5C", -1.72f, y + h * .5f, 4.90f + i * .27f,
                        1.48f, h, .30f, 0, false, false);
                }
                // A top landing ends before the rear wall and bridges cleanly
                // to the next continuous slab.
                Shape(solerRoot, "806A5C", -1.72f, y + 3.00f, 8.92f, 1.48f, .08f, .42f, 0, false, true);
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    float x = -1.72f + sign * .76f;
                    Shape(solerRoot, "8C7868", x, y + 1.48f, 6.88f, .045f, 1.0f, .045f, 2, false, true);
                    Shape(solerRoot, "8C7868", x, y + 1.0f, 4.90f, .045f, .045f, 4.0f, 0, false, true);
                    var handrail = Shape(solerRoot, "8C7868", x, y + 1.92f, 6.75f,
                        .07f, .07f, 4.50f, 0, false, true);
                    handrail.localRotation = Quaternion.Euler(-41.9f, 0, 0);
                }
            }
        }

        void BuildLift()
        {
            solerLift = Group(solerRoot, "Ascensor · Cabina", new Vector3(1.48f, .08f, 7.16f));
            // Open-front cabin with a solid floor, back and side walls. The
            // former single solid box trapped the controller inside a collider.
            Shape(solerLift, "222329", 0, .05f, 0, 2.05f, .10f, 1.78f, 0, false, true);
            Shape(solerLift, "222329", 0, 1.35f, .83f, 2.05f, 2.70f, .08f, 0, false, true);
            Shape(solerLift, "222329", -.98f, 1.35f, 0, .08f, 2.70f, 1.78f, 0, false, true);
            Shape(solerLift, "222329", .98f, 1.35f, 0, .08f, 2.70f, 1.78f, 0, false, true);
            Shape(solerLift, "69757A", 0, 2.68f, 0, 1.97f, .08f, 1.70f);
            solerLiftDoorLeft = Shape(solerLift, "69757A", -.50f, 1.35f, -.86f, .96f, 2.56f, .055f, 0, false, true);
            solerLiftDoorRight = Shape(solerLift, "69757A", .50f, 1.35f, -.86f, .96f, 2.56f, .055f, 0, false, true);
            Shape(solerLift, "C7A66A", -.48f, 1.28f, -.90f, .035f, .18f, .035f, 2);
            Shape(solerLift, "C7A66A", .48f, 1.28f, -.90f, .035f, .18f, .035f, 2);
            for (int f = 0; f < 5; f++)
                Label(solerLift, f.ToString(), new Vector3(-.48f, .42f + f * .33f, -.76f), .045f,
                    f == 4 ? SolerWarm : Alpha(White, .55f));
            solerLiftLabel = Group(solerLift, "Ascensor · flecha", new Vector3(0, 2.72f, -.78f));
            Label(solerLiftLabel, "ASCENSOR", Vector3.zero, .065f, SolerWarm);
            // The closed landing doors are a real barrier. It is disabled only
            // after the animated leaves have cleared the opening, so a player
            // cannot slip sideways into the shaft or get the camera inside a
            // closed panel.
            solerLiftBarrier = Shape(solerRoot, "222329", 1.48f, 1.36f, 6.24f,
                2.18f, 2.72f, .08f, 0, false, true);
            var barrierRenderer = solerLiftBarrier ? solerLiftBarrier.GetComponent<Renderer>() : null;
            if (barrierRenderer) barrierRenderer.enabled = false;
            // Fixed shaft cheeks close the void around the moving cabin while
            // leaving the front opening controlled by the barrier above.
            Wall(solerRoot, "292A2E", .34f, 1.36f, 7.16f, .08f, 2.72f, 1.84f);
            Wall(solerRoot, "292A2E", 2.62f, 1.36f, 7.16f, .08f, 2.72f, 1.84f);
            Wall(solerRoot, "292A2E", 1.48f, 1.36f, 8.05f, 2.36f, 2.72f, .08f);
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
            for (int ix = -3; ix <= 3; ix += 2)
                for (int iz = -6; iz <= 6; iz += 2)
                    Shape(r, "E7E4DA", ix * .47f, 2.805f, iz * .47f, .32f, .012f, .32f);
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
            Sofa(r, -.10f, .53f, 2.38f, 2.25f, .68f, .92f);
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

            // Dark wooden side window and roller shutter on the left wall.
            Shape(r, "4A3025", -2.09f, 1.44f, -1.35f, .08f, 1.76f, 1.34f, 0, false, true);
            Shape(r, "79513A", -2.03f, 1.44f, -1.35f, .035f, 1.50f, 1.17f);
            for (int i = -5; i <= 5; i++)
                Shape(r, "2D2525", -2.01f, 1.44f + i * .12f, -1.35f, .025f, .035f, 1.06f);
            Shape(r, "A7AFAC", -1.96f, .60f, -1.35f, .035f, .70f, .16f);
            // Radiator, skirting and tactile wall bands keep the room closed
            // and give the plaster/paper finish depth under the window.
            Shape(r, "B8B8B0", 1.38f, .43f, 3.48f, 1.28f, .60f, .12f, 0, false, true);
            for (int i = 0; i < 7; i++) Shape(r, "D1D0C8", 1.38f - .51f + i * .17f, .43f, 3.40f, .035f, .48f, .03f);
            Shape(r, "B9A894", 0, .13f, 0, 4.12f, .13f, .06f);
            Shape(r, "B9A894", 0, .13f, 3.69f, 4.12f, .13f, .06f);
            Shape(r, "B9A894", -2.08f, .13f, 0, .06f, .13f, 7.25f);
            Shape(r, "B9A894", 2.08f, .13f, 0, .06f, .13f, 7.25f);

            // Walnut TV unit, devices and framed prints on the right wall.
            Shape(r, "5B3F2B", 1.49f, .44f, .98f, .38f, .66f, 2.15f, 0, false, true);
            Shape(r, "111316", 1.49f, 1.40f, .84f, 1.62f, .88f, .06f, 0, false, true);
            Shape(r, "2F3438", 1.49f, 1.40f, .79f, 1.42f, .70f, .025f);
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
            Shape(p, "80736B", x, y + h * .70f, z + d * .48f, w * .92f, h * .70f, .14f);
            for (int i = -1; i <= 1; i += 2) Shape(p, "6E625C", x + i * w * .43f, y + h * .30f, z, .13f, h * .84f, d * .88f);
        }
        void Cushion(Transform p, float x, float y, float z, float size)
            => Shape(p, "927B6D", x, y, z, size, size * .72f, size * .26f, 0, false, true);
        void Ottoman(Transform p, float x, float y, float z)
        {
            Shape(p, "B5A16D", x, y, z, .58f, .28f, .58f, 0, false, true);
            Shape(p, "8E7657", x, y + .18f, z, .51f, .08f, .51f);
        }

        SolerDoorState FindSolerDoor(int floor, int side)
        {
            return solerDoors.Find(d => d.floor == floor && d.side == side);
        }

        void AnimateSoler(float dt)
        {
            solerGateAmount = MoveTowards(solerGateAmount, solerGateTargetOpen ? 1f : 0f, dt / .55f);
            if (solerGate) solerGate.localPosition = new Vector3(Lerp(0, -2.35f, solerGateAmount), 0, 0);
            foreach (var door in solerDoors)
            {
                float target = door.targetOpen ? 1f : 0f;
                door.amount = MoveTowards(door.amount, target, dt / .42f);
                // Both leaves swing into the hall and clear the threshold.
                door.hinge.localRotation = Quaternion.Euler(0, 82f * door.amount, 0);
                var doorCollider = door.leaf ? door.leaf.GetComponent<Collider>() : null;
                if (doorCollider) doorCollider.enabled = door.amount < .16f;
                if (!door.targetOpen && door.amount <= .001f) door.closeDelay = 0;
                if (door.closeDelay > 0 && !solerDoorBusy)
                {
                    door.closeDelay -= dt;
                    if (door.closeDelay <= 0) door.targetOpen = false;
                }
            }
            float liftTarget = solerLiftDoorTargetOpen ? 1f : 0f;
            solerLiftDoorAmount = MoveTowards(solerLiftDoorAmount, liftTarget, dt / .42f);
            if (solerLiftDoorLeft)
                solerLiftDoorLeft.localPosition = new Vector3(Lerp(-.50f, -1.12f, solerLiftDoorAmount), 1.35f, -.86f);
            if (solerLiftDoorRight)
                solerLiftDoorRight.localPosition = new Vector3(Lerp(.50f, 1.12f, solerLiftDoorAmount), 1.35f, -.86f);
            if (solerLiftBarrier)
            {
                var barrierCollider = solerLiftBarrier.GetComponent<Collider>();
                if (barrierCollider) barrierCollider.enabled = solerLiftDoorAmount < .96f;
            }

            if (solerDoorBusy && solerPendingDoor != null)
            {
                solerDoorWait -= dt;
                if (solerPendingDoor.amount >= .96f && solerDoorWait <= 0)
                {
                    var door = solerPendingDoor;
                    bool enter = solerDoorEnter, exit = solerDoorExit;
                    solerPendingDoor = null; solerDoorBusy = false; solerDoorEnter = solerDoorExit = false;
                    door.targetOpen = false; door.closeDelay = .65f;
                    if (enter) EnterApartment(door.side);
                    else if (exit) ExitApartment();
                }
            }

            if (!solerLiftMoving || !solerLift) return;
            float step = dt / Max(.35f, solerLiftTravel);
            float y = MoveTowards(solerLift.localPosition.y, solerLiftTargetY, Abs(solerLiftTargetY - solerLiftStartY) * step + .002f);
            solerLift.localPosition = new Vector3(1.48f, y, 7.16f);
            if (solerLiftRiding && player)
            {
                if (motor) motor.enabled = false;
                player.position = solerRoot.TransformPoint(new Vector3(1.48f, y + .16f, 7.16f));
            }
            if (Abs(y - solerLiftTargetY) < .004f)
            {
                solerLift.localPosition = new Vector3(1.48f, solerLiftTargetY, 7.16f);
                solerLiftMoving = false; solerLiftRiding = false; solerFloor = solerLiftTargetFloor;
                if (motor) motor.enabled = true;
                // Leave the landing doors open at the destination so the
                // player can step out. They close after the cabin is left.
                solerLiftDoorTargetOpen = true;
                Say($"Ascensor · planta {solerFloor} · puertas abiertas");
            }
        }

        void OpenSolerDoor(int floor, int side, bool enter, bool exit)
        {
            if (solerDoorBusy || solerLiftMoving) return;
            var door = FindSolerDoor(floor, side);
            if (door == null) return;
            solerPendingDoor = door; solerDoorBusy = true; solerDoorEnter = enter; solerDoorExit = exit; solerDoorWait = .08f;
            door.targetOpen = true; door.closeDelay = 0;
            Sound("switch");
        }

        void InteriorTick(float dt)
        {
            if (!solerBuilt) return;
            AnimateSoler(dt);
            if (!live || !player) return;
            Vector3 local = solerRoot.InverseTransformPoint(player.position);
            if (solerLiftMoving)
            {
                prompt = "Ascensor en movimiento · espera a la parada";
                return;
            }
            if (solerDoorBusy)
            {
                prompt = "Puerta abriéndose · espera un momento";
                return;
            }
            if (solerInside && (local.y < -1.0f || local.y > 16.4f))
            {
                // Recovery point for a missed stair edge or a bad collision.
                Warp(solerRoot.TransformPoint(new Vector3(0, solerFloor * SolerFloorHeight + .16f, 1.85f)), 167);
                Say($"Rellano {solerFloor}º · posición recuperada");
                return;
            }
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
            bool nearLift = Abs(local.x - 1.48f) < 1.70f && Abs(local.z - 7.16f) < 1.75f;
            if (!nearLift && solerLiftDoorAmount > .02f) solerLiftDoorTargetOpen = false;
            if (solerRoomSide != 0)
            {
                if (Abs(local.x - solerRoomSide * 3.85f) < 1.05f && Abs(local.z - 3.18f) < 1.18f)
                {
                    prompt = "E   Abrir puerta · volver al rellano";
                    if (Down(Key.E)) OpenSolerDoor(solerFloor, solerRoomSide, false, true);
                }
                else prompt = "Manuel Soler nº1 · vivienda · explora el interior";
                return;
            }
            if (Abs(local.x - 1.48f) < 1.65f && Abs(local.z - 7.16f) < 1.70f)
            {
                int next = (solerFloor + 1) % 5;
                prompt = $"E   Ascensor   ·   planta {next}";
                if (Down(Key.E)) UseSolerLift(next);
                return;
            }
            if (Abs(local.x) > 2.25f && Abs(local.x) < 3.75f && Abs(local.z - 3.18f) < 1.18f)
            {
                int side = local.x > 0 ? 1 : -1;
                prompt = $"E   Abrir puerta {solerFloor}º {(side > 0 ? "derecha" : "izquierda")}";
                if (Down(Key.E)) OpenSolerDoor(solerFloor, side, true, false);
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
            solerGateTargetOpen = true; Sound("switch");
            Warp(solerRoot.TransformPoint(new Vector3(0, .16f, 1.85f)), 167);
            Say("Manuel Soler nº1 · portal · rellano 0º");
        }
        void ExitSoler()
        {
            solerInside = false; solerRoomSide = 0;
            solerGateTargetOpen = false; Sound("switch");
            Warp(new Vector3(SolerPortal.x, solerBaseY, SolerPortal.z) + Quaternion.Euler(0, 167, 0) * new Vector3(0, .16f, -1.60f), -13);
            Say("Has salido al portal de Manuel Soler nº1");
        }
        void EnterApartment(int side)
        {
            solerRoomSide = side;
            Vector3 local = new Vector3(side * 3.85f, solerFloor * SolerFloorHeight + .16f, 3.18f);
            Warp(solerRoot.TransformPoint(local), side > 0 ? 257 : 77);
            Say(solerFloor == 4 && side > 0 ? "4º derecha · salón de referencia" : $"{solerFloor}º {(side > 0 ? "derecha" : "izquierda")}");
        }
        void ExitApartment()
        {
            int floor = solerFloor;
            solerRoomSide = 0;
            Warp(solerRoot.TransformPoint(new Vector3(0, floor * SolerFloorHeight + .16f, 3.18f)), 167);
            Say($"Rellano {floor}º");
        }
        void UseSolerLift(int floor)
        {
            if (solerLiftMoving || !solerLift) return;
            solerRoomSide = 0;
            int current = Clamp(solerFloor, 0, 4);
            solerLiftTargetFloor = Clamp(floor, 0, 4);
            solerLiftStartY = current * SolerFloorHeight + .08f;
            solerLiftTargetY = solerLiftTargetFloor * SolerFloorHeight + .08f;
            solerLiftTravel = Max(.65f, Abs(solerLiftTargetY - solerLiftStartY) * .42f);
            solerLift.localPosition = new Vector3(1.48f, solerLiftStartY, 7.16f);
            solerLiftDoorTargetOpen = false;
            solerLiftMoving = true; solerLiftRiding = true; solerInside = true;
            Sound("switch");
            Warp(solerRoot.TransformPoint(new Vector3(1.48f, solerLiftStartY + .16f, 7.16f)), -13);
            Say($"Ascensor · planta {solerLiftTargetFloor} · puertas abriendo");
        }
    }
}
