using UnityEngine;
using static TT.Studio;

namespace TT
{
    // Modular street props. All coordinates are local metres; fronts face -Z.
    public sealed partial class Cargo
    {
        const string Ink = "1D2133", Dark = "30364A", Steel = "879599", Paper = "FFE9BE",
                     Sea = "49D7C6", Gold = "FFAD48", Brick = "A83143", Red = "EB4F42";
        TextMesh Sign(Transform t, string value, float x, float y, float z, float size, string color)
            => g.Label(t, value, new Vector3(x, y, z), size, Hex(color));

        void BuildStands()
        {
            var stall = Group(parent, "Kansas · Asia Kebab", K);
            Shape(stall, "883138", 0,.49f,0, 5.2f,.98f,.92f, solid:true);
            Shape(stall, Paper, 0,.951f,0, 5.4f,.095f,1.08f, solid:true);
            Shape(stall, Ink, 0,.086f,-.46f, 5.23f,.16f,.12f);
            Shape(stall, Dark, 0,1.48f,1.91f, 5.24f,2.96f,.16f, solid:true);
            Shape(stall, "C4AB8C", 0,1.39f,1.81f, 4.93f,1.24f,.08f);
            Shape(stall, Steel, 0,.94f,1.46f, 5.11f,.17f,.78f);
            Shape(stall, Ink, 0,2.72f,.57f, 5.46f,.15f,2.91f);
            Shape(stall, Brick, 0,3.15f,-.79f, 5.46f,.77f,.18f);
            Shape(stall, Paper, 0,3.54f,-.8f, 5.5f,.046f,.21f, glow:true);
            Sign(stall, "ASIA  KEBAB", 0,3.16f,-.892f,.45f, Paper);
            for (int i = -1; i <= 1; i+=2)
            {
                Shape(stall, Ink, 2.55f*i,1.36f,.25f, .095f,2.72f,.095f);
                Shape(stall, Red, 2.55f*i,1.43f,.25f, .104f,.18f,.104f, glow:true);
                Shape(stall, Steel, 2.55f*i,1.36f,1.69f, .12f,2.72f,.12f);
                Shape(stall, Gold, 2.13f*i,3.16f,-.9f, .19f,.19f,.04f, glow:true, tilt:45);
                Shape(stall, Ink, 1.64f*i,2.53f,.12f, .034f,.32f,.034f);
                Shape(stall, Gold, 1.64f*i,2.32f,.12f, .31f,.13f,.31f,2);
                Shape(stall, Paper, 1.64f*i,2.23f,.12f, .19f,.14f,.19f,1,true);
            }
            for (int j = -8; j <= 8; j++)
            {
                var shade = Shape(stall, j%2==0?Red:Paper, j*.327f,2.57f,-.72f, .326f,.075f,.98f);
                shade.localRotation = Quaternion.Euler(-14,0,0);
                Shape(stall, j%2==0?Red:Paper,j*.327f,2.359f,-1.19f, .326f,.21f,.04f);
            }
            // Tile backsplash and menu.
            for (int j = -7; j <= 7; ++j)
                Shape(stall, Paper,j*.33f,1.5f,1.761f, .012f,1f,.01f);
            for (int j = 0; j < 3; ++j)
                Shape(stall, Paper,0,1.09f+j*.33f,1.76f, 4.94f,.012f,.01f);
            Shape(stall, "946238",-.63f,1.84f,1.71f, 2.48f,1.07f,.06f);
            Shape(stall, "203733",-.63f,1.84f,1.65f, 2.36f,.95f,.06f);
            Sign(stall, "MENÚ  VIERNES",-.63f,2.11f,1.61f,.177f,Gold);
            Sign(stall, "DÖNER  +  2 VASOS",-.63f,1.86f,1.61f,.132f,Paper);
            Sign(stall, "PEDIDOS   K    M    R",-.63f,1.59f,1.61f,.127f,Paper);
            for (int i = 0; i < 5; ++i)
            {
                float x = -1.72f+i*.26f;
                Shape(stall, i%2==0?Brick:Paper,x,1.17f,1.28f, .14f,.29f,.14f,2);
                Shape(stall, Gold,x,1.33f,1.28f, .07f,.084f,.07f,2);
            }
            // Distinct rotating layers of the spit in front of glowing heaters.
            Shape(stall, Ink,1.49f,1.69f,1.68f, 1.1f,1.34f,.09f);
            for (int j = 0; j < 4; ++j)
                Shape(stall, j%2==0?Gold:Red,1.08f+j*.267f,1.67f,1.62f, .13f,1.09f,.04f, glow:true);
            Shape(stall, Steel,1.47f,2.35f,1.46f, 1.17f,.17f,.7f);
            Shape(stall, Steel,1.47f,1.67f,1.23f, .048f,1.26f,.048f,2);
            Shape(stall, Steel,1.47f,1.07f,1.23f, .78f,.11f,.78f,2);
            spit = Group(stall, "Asador",new Vector3(1.47f,1.25f,1.23f));
            for (int j = 0; j < 14; ++j)
            {
                float d = .33f+j*.017f;
                var layer = Shape(spit, j%3==0?"92442B":j%3==1?"D78044":"B55C32",
                    .015f*Mathf.Sin(j),j*.067f,0, d,.089f,d*.86f, 2);
                layer.localRotation = Quaternion.Euler(0, j*11, (j%3-1)*3);
            }
            for (int i = 0; i < 2; ++i) Vending(i);
            var desk = Group(parent, "Mesa de encuentro", Table);
            Shape(desk, "835341",0,-.071f,0, 2.42f,.14f,1.07f, solid:true);
            Shape(desk, Gold,0,-.102f,-.549f, 2.4f,.03f,.025f, glow:true);
            for (int j = -1; j <= 1; j+=2)
                Shape(desk, Dark,j*.96f,-.55f,0, .13f,.88f,.93f, solid:true);
            Shape(desk, Ink,0,-.41f,-.463f, 1.92f,.45f,.085f);
            Sign(desk,"ENTREGA   K",0,-.4f,-.514f,.197f,Sea);
            Shape(desk, "AA765D",-.52f,.009f,0, 1.06f,.018f,.84f);
            Shape(desk, Paper,-.48f,.029f,.17f, .27f,.014f,.39f,tilt:0).localRotation=Quaternion.Euler(0,-14,0);
            Shape(desk, Red,-.39f,.045f,.13f,.038f,.019f,.3f).localRotation=Quaternion.Euler(0,23,0);
        }

        void Vending(int i)
        {
            var machine = Group(parent, i==0?"Latas":"Agua", Station(i) - Vector3.up);
            var color = i==0 ? "198C89" : "2B5888";
            var neon = i==0 ? Sea : "87DFFF";
            Shape(machine, Ink,0,1.18f,0, 1.41f,2.35f,.86f,solid:true);
            Shape(machine, color,0,1.22f,-.034f, 1.37f,2.24f,.86f);
            Shape(machine, Ink,0,2.17f,-.45f, 1.31f,.324f,.064f);
            Sign(machine, i==0 ? "LATAS" : "AGUA",0,2.17f,-.49f,.199f,neon);
            Shape(machine, neon,0,2.357f,-.453f, 1.42f,.045f,.11f,glow:true);
            Shape(machine, Ink,-.127f,1.41f,-.47f, .99f,1.091f,.035f);
            for (int j = -1; j <= 1; j+=2)
                Shape(machine, neon,j*.664f,1.21f,-.476f, .025f,2.2f,.027f,glow:true);
            // Products behind glass. Their silhouettes match those in the tray.
            for (int row = 0; row < 3; ++row)
            {
                float y = .984f+row*.344f;
                Shape(machine, Steel,-.134f,y-.072f,-.493f, .964f,.035f,.055f);
                for (int col = 0; col < 4; ++col)
                {
                    float x = -.48f+.23f*col;
                    Shape(machine,i==1?"518CBD":row==0?Red:row==1?"826696":Gold,x,y+.057f,-.51f,.15f,.206f,.086f,2,true);
                    Shape(machine,Paper,x,y+.042f,-.52f,.154f,.038f,.088f,2,true);
                    Shape(machine,i==1?neon:Steel,x,y+.176f,-.51f,i==1?.072f:.138f,.04f,.084f,2);
                }
            }
            Shape(machine, Dark,.51f,1.42f,-.489f, .25f,1.09f,.053f);
            Shape(machine, Ink,.51f,1.76f,-.518f, .238f,.17f,.022f);
            display[i] = Sign(machine,"2 €",.51f,1.764f,-.536f,.059f,neon);
            for (int j = 0; j < 6; ++j)
                Shape(machine, j==4?Gold:Steel,.46f+j%2*.095f,1.55f-j/2*.104f,-.53f,.062f,.068f,.026f,glow:j==4);
            Shape(machine, Ink,.51f,1.095f,-.53f,.146f,.025f,.019f);
            Shape(machine, Dark,0,.565f,-.489f, 1.01f,.537f,.049f);
            Shape(machine, Ink,0,.55f,-.522f, .923f,.451f,.031f);
            Shape(machine, Steel,0,.335f,-.547f, 1.06f,.076f,.265f);
            Shape(machine,neon,0,.365f,-.678f, 1.07f,.025f,.016f,glow:true);
            for (int j = 0; j < 3; j++)
                Shape(machine,Ink,0,.143f+j*.039f,-.468f, .9f,.024f,.024f);
            float s = i==0 ? -1 : 1;
            Shape(machine, Gold,s*.706f,1.42f,-.222f, .06f,.427f,.55f, glow:true);
            Shape(machine,Ink,s*.747f,1.42f,-.22f,.036f,.27f,.31f);
            Shape(machine,Red,s*.77f,1.42f,-.22f,.051f,.142f,.17f,glow:true);
        }

        void PaintOrder(int i, string mark)
        {
            var a = bags[i].transform;
            var b = trays[i].transform;
            var band = mark=="K" ? "027570" : mark=="M" ? "93354B" : "463777";
            var plate = Group(parent,"Pedido " + mark, Order(i));
            Shape(plate, band,0,-.459f,-.47f, 1.45f,.59f,.04f,glow:true);
            Sign(plate, mark,0,-.453f,-.499f,.42f,Paper);
            Shape(plate, band,0,.009f,0, 1.437f,.023f,.75f);
            Shape(a,"CB925A",0,-.034f,0, .398f,.398f,.28f);
            Shape(a,"B87C4D",0,.183f,0, .384f,.081f,.221f);
            Shape(a,"F2C382",0,.216f,-.096f, .42f,.071f,.068f);
            Shape(a,band,0,-.014f,-.143f, .289f,.29f,.018f,glow:true);
            Sign(a,mark,0,-.014f,-.156f,.203f,Paper);
            Shape(a,"E5B57D",0,-.208f,0, .409f,.063f,.294f);
            Shape(b,"A6744C",0,-.099f,0, .537f,.067f,.296f);
            Shape(b,"DCA46F",0,-.069f,-.144f, .539f,.068f,.019f);
            for (int j = -1; j <= 1; j+=2)
            {
                float x = j*.127f;
                Shape(b,Paper,x,.024f,0,.184f,.216f,.184f,2);
                Shape(b,band,x,.027f,0,.191f,.14f,.191f,2,true);
                Shape(b,Paper,x,.14f,0,.216f,.031f,.216f,2,true);
                Shape(b,"DFB985",x,.168f,0,.168f,.023f,.168f,2);
                Shape(b,Red,x,.211f,0,.025f,.111f,.025f,2,tilt:j*12);
                Sign(b,mark,x,.028f,-.1f,.102f,Paper);
            }
        }

        void PaintDrink(Parcel p, bool water)
        {
            var t = p.transform;
            float y = water ? -.044f : 0;
            Shape(t, water?"4E9ED0":Red,0,y,0,.139f,.245f,.139f,2);
            Shape(t, water?Sea:Gold,0,y,0,.143f,.123f,.143f,2,true);
            Shape(t,Steel,0,y-.123f,0,.137f,.023f,.137f,2);
            Sign(t,water?"A":"T",0,y,-.074f,.081f,Ink);
            if (water)
            {
                Shape(t,"86BAEA",0,.082f,0,.137f,.113f,.137f,1);
                Shape(t,"86BAEA",0,.139f,0,.077f,.086f,.077f,2);
                Shape(t,"F4EDC6",0,.18f,0,.089f,.046f,.089f,2);
            }
            else
            {
                Shape(t,Steel,0,.12f,0,.14f,.021f,.14f,2);
                Shape(t,Dark,0,.133f,.022f,.038f,.008f,.061f,2);
            }
        }

        void PaintParty()
        {
            var t = speaker.transform;
            Shape(t,Ink,0,0,0,.667f,.689f,.372f);
            Shape(t,Dark,0,0,-.182f,.597f,.626f,.038f);
            Shape(t,"111521",0,-.052f,-.214f,.501f,.501f,.058f,1);
            Shape(t,Sea,0,-.052f,-.23f,.421f,.421f,.049f,1,true);
            Shape(t,Ink,0,-.052f,-.25f,.386f,.386f,.046f,1);
            Shape(t,Steel,0,-.052f,-.266f,.159f,.159f,.04f,1);
            Sign(t,"TT",-.162f,.228f,-.208f,.092f,Paper);
            for (int i = 0; i < 3; ++i)
                Shape(t,i==2?Red:Steel,.056f+i*.084f,.243f,-.212f,.051f,.051f,.044f,1);
            pilot = Shape(t,Sea,0,.033f,.19f,.4f,.34f,.023f,glow:true);
            pilot.gameObject.SetActive(false);
            for (int j = -1; j <= 1; j+=2)
            {
                Shape(t,Steel,j*.149f,.39f,0,.043f,.088f,.063f);
                Shape(t,"0D1622",j*.313f,-.304f,0,.061f,.091f,.401f);
            }
            Shape(t,Dark,0,.44f,0,.336f,.056f,.083f);
            t = chair.transform;
            seat = Group(t,"Asiento plegable",new Vector3(0,-.085f,.226f));
            Shape(t,"25716C",0,.358f,.254f,.682f,.303f,.076f);
            Sign(t,"VIERNES",0,.355f,.211f,.081f,Paper);
            for (int i = -2; i <= 2; ++i)
                Shape(seat,i%2==0?"377771":Paper,.129f*i,0,-.25f,.129f,.06f,.536f);
            for (int i = -1; i <= 1; i+=2)
            {
                Shape(t,Steel,i*.327f,0,.25f,.042f,1.07f,.044f,2);
                Shape(seat,Steel,i*.327f,-.206f,-.498f,.042f,.49f,.042f,2);
                Shape(seat,Steel,i*.327f,-.16f,-.262f,.043f,.044f,.571f);
            }
            seat.localRotation = Quaternion.Euler(79,0,0);
            var grass = Group(parent,"Real Míchigan · zona del banco",P);
            for (int i = 0; i < 40; ++i)
            {
                var rot = Quaternion.Euler(0,i*9f,0);
                var tile = Shape(grass, i%4==0?Gold:Sea,0,0,0,.614f,.026f,.111f,glow:true);
                tile.localPosition = rot * new Vector3(0,.026f,5);
                tile.localRotation = rot;
            }
            Shape(grass,"A74541",0,.015f,0,3f,.03f,2.02f);
            for (int i = -2; i <= 2; ++i)
                Shape(grass,"D47754",i*.56f,.034f,0,.134f,.008f,2f);
            for(int i=-1; i<=1; i+=2)
            {
                Shape(grass,Paper,0,.038f,i*.87f,2.98f,.01f,.068f);
                Shape(grass,Dark,i*2.35f,.334f,1.34f,.114f,.66f,.114f);
                Shape(grass,Gold,i*2.35f,.74f,1.34f,.179f,.28f,.179f,2,true);
                Shape(grass,Dark,i*2.35f,.918f,1.34f,.234f,.077f,.234f,2);
            }
        }
    }
}
