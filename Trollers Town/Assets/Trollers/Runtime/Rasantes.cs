using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    // One small world-aligned map for contact darkening, curb edges and
    // canopy shade. Work is amortised across frames as the observer moves.
    public sealed partial class Breeze
    {
        sealed class StreetContacts
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            const int Pixels=320;
#else
            const int Pixels=448;
#endif
            const float Span=64, Density=Pixels/Span;
            const int Tile=4,KBorder=8;
            readonly Texture2D map;
            readonly Color32[] pixels=new Color32[Pixels*Pixels];
            readonly List<Mesh> nearby=new List<Mesh>();
            readonly List<Vector3> corners=new List<Vector3>(6400);
            readonly List<Contact> marks=new List<Contact>(1000);
            readonly List<Contact> fixtures=new List<Contact>(5000);
            readonly List<Contact> active=new List<Contact>();
            static readonly int ContactMap=Shader.PropertyToID("_IbiContacts");
            static readonly int ContactFrame=Shader.PropertyToID("_IbiContactFrame");
            Vector2 origin,centre;
            bool prepared,painting;
            int cursor;

            struct Contact
            {
                public Vector2 a,b;
                public float width,weight;
                public int channel;
            }
            static Vector2 Plan(Vector3 p)=>new Vector2(p.x,p.z);
            public StreetContacts(Breeze owner,BakedTown city)
            {
                map=owner.Keep(new Texture2D(Pixels,Pixels,TextureFormat.RGBA32,false,true){
                    name="Ibi · Luz de contacto",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear});
                foreach(var collider in city.GetComponentsInChildren<MeshCollider>(true)){
                    var mesh=collider.sharedMesh;
                    if(!mesh || !mesh.isReadable)continue;
                    if(mesh.name.EndsWith("[4]",System.StringComparison.Ordinal)
                        ||mesh.name.EndsWith("[27]",System.StringComparison.Ordinal))nearby.Add(mesh);
                }
                foreach(var p in city.trees){
                    bool specimen=PlaneTree(p);
                    Place(p,p,specimen?2.54f:.81f,.71f,0);
                    Place(p,p,specimen?5.8f:2.91f,specimen?.68f:.49f,2);
                }
                foreach(var p in city.lamps)Place(p,p,1.08f,.18f,0);
                foreach(var p in city.benches)Place(p,p,1.37f,.33f,0);
            }

            public void Terrace(Vector3 p,Vector3 axis)
            {
                Place(p-axis*.69f,p+axis*.69f,.79f,.45f,0);
                Place(p,p,.43f,.68f,0);
            }
            public void Fixture(BoxCollider box)
            {
                var size=box.size;
                if(size.x>8||size.z>8||size.y>6)return;
                Vector3 p=box.transform.position;
                Vector3 axis=size.x>size.z?box.transform.right:box.transform.forward;
                float r=.5f*Mathf.Min(size.x,size.z);
                Vector3 end=axis*(.5f*Mathf.Max(size.x,size.z)-r);
                Place(p-end,p+end,.49f+1.4f*r,.74f,0);
            }
            void Place(Vector3 a,Vector3 b,float width,float strength,int channel)
            {
                fixtures.Add(new Contact{a=Plan(a),b=Plan(b),width=width,weight=strength,channel=channel});
            }
            void Edge(Vector3 start,Vector3 end,bool curb)
            {
                float width=curb?.50f:1.75f;
                Vector2 a=Plan(start)-origin,b=Plan(end)-origin;
                if(Mathf.Min(a.x,b.x)>Span+width || Mathf.Max(a.x,b.x)<-width ||
                   Mathf.Min(a.y,b.y)>Span+width || Mathf.Max(a.y,b.y)<-width)return;
                marks.Add(new Contact{a=a,b=b,width=width,weight=curb?1:.76f,channel=curb?1:0});
            }
            void Gather(Vector2 here)
            {
                centre=new Vector2(Mathf.Round(here.x/Tile),Mathf.Round(here.y/Tile))*Tile;
                origin=centre-Vector2.one*(Span*.5f);
                marks.Clear();active.Clear();
                foreach(var stamp in fixtures){
                    var d=stamp.a-centre;
                    if(Mathf.Abs(d.x)>Span*.5f+KBorder||Mathf.Abs(d.y)>Span*.5f+KBorder)continue;
                    var item=stamp;
                    item.a-=origin;item.b-=origin;
                    active.Add(item);
                }
                foreach(var mesh in nearby){
                    var b=mesh.bounds;
                    if(b.max.x<origin.x-2||b.max.z<origin.y-2||b.min.x>origin.x+Span+2||b.min.z>origin.y+Span+2)continue;
                    mesh.GetVertices(corners);
                    bool curb=mesh.name.EndsWith("[27]",System.StringComparison.Ordinal);
                    // Baked collision walls use four adjacent vertices per
                    // facade. Curb triangles delimit the kerb's 18 cm strip.
                    if(!curb){
                        for(int i=0;i+3<corners.Count;i+=4)Edge(corners[i],corners[i+3],false);
                    }else{
                        for(int i=0;i+2<corners.Count;i+=3){
                            var x=corners[i];var y=corners[i+1];var z=corners[i+2];
                            float a=(x-y).sqrMagnitude,b2=(x-z).sqrMagnitude,c=(y-z).sqrMagnitude;
                            if(a>=b2 && a>=c)Edge(x,y,true);
                            else if(b2>=c)Edge(x,z,true);
                            else Edge(y,z,true);
                        }
                    }
                }
                marks.AddRange(active);
                System.Array.Clear(pixels,0,pixels.Length);
                painting=true;cursor=0;
            }

            void Stamp(Contact item)
            {
                Vector2 a=item.a*Density-Vector2.one*.5f;
                Vector2 b=item.b*Density-Vector2.one*.5f;
                float r=item.width*Density;
                int x0=Mathf.Max(0,Mathf.FloorToInt(Mathf.Min(a.x,b.x)-r));
                int x1=Mathf.Min(Pixels-1,Mathf.CeilToInt(Mathf.Max(a.x,b.x)+r));
                int y0=Mathf.Max(0,Mathf.FloorToInt(Mathf.Min(a.y,b.y)-r));
                int y1=Mathf.Min(Pixels-1,Mathf.CeilToInt(Mathf.Max(a.y,b.y)+r));
                var axis=b-a;
                float inv=1/Mathf.Max(.0001f,axis.sqrMagnitude);
                float unit=1/(r*r);
                float gain=item.weight*255;
                for(int y=y0;y<=y1;y++){
                    float v=y-a.y;
                    for(int x=x0;x<=x1;x++){
                        float u=x-a.x;
                        float t=Mathf.Clamp01((axis.x*u+axis.y*v)*inv);
                        float dx=u-axis.x*t,dy=v-axis.y*t;
                        float d=(dx*dx+dy*dy)*unit;
                        if(d>=1)continue;
                        float s=1-Mathf.Sqrt(d);
                        int idx=x+Pixels*y;
                        byte value=(byte)(gain*(item.channel==0?s*s:1-d*(2-d)));
                        if(item.channel==0){if(value>pixels[idx].r)pixels[idx].r=value;}
                        else if(item.channel==1){if(value>pixels[idx].g)pixels[idx].g=value;}
                        else if(value>pixels[idx].b)pixels[idx].b=value;
                    }
                }
            }

            public void Tick(Vector3 viewer)
            {
                Vector2 here=Plan(viewer);
                float delta=(centre-here).sqrMagnitude;
                bool jump=!prepared || delta>20*20;
                if(jump || (!painting&&delta>8*8))Gather(here);
                if(!painting)return;
                int end=jump?marks.Count:Mathf.Min(marks.Count,cursor+128);
                while(cursor<end)Stamp(marks[cursor++]);
                if(cursor<marks.Count)return;
                map.SetPixels32(pixels);map.Apply(false,false);
                Shader.SetGlobalTexture(ContactMap,map);
                Shader.SetGlobalVector(ContactFrame,new Vector4(origin.x,origin.y,1/Span,1));
                painting=false;prepared=true;
            }
            public void Release()
            {
                Shader.SetGlobalVector(ContactFrame,Vector4.zero);
                Shader.SetGlobalTexture(ContactMap,null);
            }
        }
        StreetContacts contacts;
        struct StreetItem
        {
            public Vector3 feet;
            public Quaternion orientation;
            public int type;
        }
        readonly List<StreetItem> streetItems=new List<StreetItem>();
        Batch hardware;
        Vector3 hardwareAt=Vector3.positiveInfinity;
        void RegisterStreetDetail(BoxCollider box)
        {
            Vector3 s=box.size;
            int type;
            if(Mathf.Abs(s.y-4)<.002f && Mathf.Abs(s.x-.2f)<.002f)type=0;
            else if(Mathf.Abs(s.x-2.04f)<.002f && Mathf.Abs(s.z-.58f)<.002f)type=1;
            else if(Mathf.Abs(s.x-1.69f)<.002f && Mathf.Abs(s.y-2.54f)<.002f)type=2;
            else return;
            streetItems.Add(new StreetItem{feet=box.transform.position-Up*(s.y*.5f),orientation=box.transform.rotation,type=type});
        }
        // Fittings for the closest real lamp posts and seats share one draw
        // call. All of them inherit the orientation of the existing prop.
        void UpdateStreetDetails(Vector3 viewer)
        {
            if(hardware==null || (viewer-hardwareAt).sqrMagnitude<100)return;
            hardwareAt=viewer;
            foreach(var item in streetItems){
                if((item.feet-viewer).sqrMagnitude>36*36)continue;
                var m=new Furniture(hardware,item.feet,item.orientation);
                if(item.type==0){
                    m.Block(13,0,4.222f,-.91f,.575f,.032f,.796f);
                    for(int i=-1;i<=1;i+=2){
                        m.Block(15,i*.275f,4.006f,-.91f,.033f,.16f,.753f);
                        m.Block(15,0,4.006f,-.91f+i*.361f,.552f,.16f,.034f);
                        m.Block(14,i*.052f,3.966f,-.25f,.015f,.088f,.674f);
                        m.Block(13,i*.054f,3.94f,0,.027f,.306f,.136f);
                    }
                    // Vented lamp housing, diffuser and a service hatch.
                    for(int i=-3;i<=3;i++){
                        m.Block(14,0,4.248f,-.91f+i*.082f,.455f,.026f,.019f);
                        m.Block(7,0,3.932f,-.91f+i*.088f,.542f,.012f,.012f);
                    }
                    m.Block(15,0,.306f,-.15f,.144f,.347f,.031f);
                    m.Block(14,0,.302f,-.168f,.124f,.309f,.017f);
                    m.Block(5,0,.342f,-.18f,.024f,.024f,.014f);
                    m.Ring(15,.082f,.18f,.017f,10);
                    m.Ring(15,.644f,.124f,.015f,10);
                }else if(item.type==1){
                    for(int side=-1;side<=1;side+=2){
                        float x=side*.82f;
                        m.Block(14,x,.041f,0,.18f,.079f,.591f);
                        m.Rod(15,V(x,.092f,.19f),V(x,.44f,-.194f),.023f);
                        m.Rod(15,V(x,.47f,-.271f),V(x,.65f,-.279f),.027f);
                        m.Rod(15,V(x,.65f,-.279f),V(x,.686f,.19f),.027f);
                        for(int j=0;j<4;j++){
                            m.Block(15,x,.511f,-.24f+.14f*j,.026f,.01f,.026f);
                            m.Block(15,x,.63f+.136f*j,.162f,.027f,.027f,.011f);
                        }
                    }
                }else{
                    for(int i=-1;i<=1;i+=2){
                        m.Block(15,i*.84f,1.26f,.814f,.064f,2.52f,.065f);
                        m.Block(15,i*.84f,1.26f,-.81f,.064f,2.52f,.065f);
                        m.Block(13,i*.852f,1.96f,0,.022f,.549f,.84f);
                        for(int j=0;j<8;j++)m.Block(15,i*.865f,1.756f+.058f*j,0,.026f,.023f,.81f);
                    }
                    m.Block(15,0,.145f,0,1.739f,.28f,1.711f);
                    for(int j=-8;j<=8;j++)m.Block(15,j*.092f,1.34f,.829f,.018f,2.25f,.024f);
                }
            }
            hardware.Flush();
        }
    }
}
