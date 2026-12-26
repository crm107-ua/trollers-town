using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    // A cached street layer with a separate live route. North is -Z in the local metre grid.
    public sealed partial class Friday
    {
        const int Mx=87, My=184, Mw=652, Mh=365;
        const int Retina=2, Pw=Mw*Retina, Ph=Mh*Retina;
        static readonly Rect MapRect=new Rect(Mx,My,Mw,Mh);
        static readonly Color RoadInk=new Color32(25,36,55,255);
        static readonly Color WaterBlue=new Color32(117,198,255,255);
        static readonly string[] MapSites={"Sede","Tartana","Máquinas","Derramador","Iglesia","Los Arge"};
        static readonly string[] Precincts={"Plaça de la Palla","Plaça de la Tartana","Carrer dels Reis Catòlics",
            "Parc del Derramador","Plaça de l'Església","Plaça de les Corts"};
        Texture2D streetLayer;
        Color32[] mapPixels;
        Vector2 mapOrigin,lastStreetAt,lastDestinationAt;
        Vector2 mapMin,mapMax;
        string currentStreet,destinationStreet;
        float mapScale,streetTime;
        float mapZoom=1f;
        bool map3D;
        float pauseMapZoom=1.04f;
        int viewMode=1,lastView=-1;
        bool lastMap3D;
        StreetInfo[] drawnRoads;
        readonly List<Caption> streetCaptions=new List<Caption>(120);
        readonly List<Rect> usedSpace=new List<Rect>(72);
        readonly HashSet<string> printed=new HashSet<string>();
        struct Caption
        {
            public float priority;
            public string label;
            public Vector2 pixel;
        }
        void OnDisable()
        {
            if(streetLayer) Destroy(streetLayer);
            streetLayer=null; mapPixels=null; drawnRoads=null; lastView=-1;
        }
        static Vector2 FlatMap(Vector3 p)=>new Vector2(p.x,p.z);
        Vector2 ProjectMap(Vector3 p)
        {
            Vector2 d=FlatMap(p)-mapOrigin;
            if(map3D)d.y*=.68f;
            return MapRect.center+d*mapScale;
        }
        static bool InFrame(Vector2 p,float margin=0) =>
            p.x>Mx+margin && p.x<Mx+Mw-margin && p.y>My+margin && p.y<My+Mh-margin;
        static string Compact(string name)
        {
            if(string.IsNullOrEmpty(name))return "";
            if(name.StartsWith("Carrer "))return "C. "+name.Substring(7);
            if(name.StartsWith("Avinguda "))return "Av. "+name.Substring(9);
            if(name.StartsWith("Plaça "))return "Pl. "+name.Substring(6);
            if(name.StartsWith("Carretera "))return "Ctra. "+name.Substring(10);
            return name;
        }
        static string Short(string s,int max)=>s.Length<=max?s:s.Substring(0,max-1)+"…";
        static string StreetAt(Vector2 p,StreetInfo[] streets,float limit,bool landmarks)
        {
            if(landmarks)
                for(int i=0;i<Points.Length && i<Precincts.Length;i++)
                    if((p-FlatMap(Points[i])).sqrMagnitude<(i==3?32*32:i==5?7*7:10*10))return Precincts[i];
            float best=limit*limit; string result="";
            if(streets!=null)foreach(var road in streets)
            {
                if(road==null || road.points==null || string.IsNullOrEmpty(road.title))continue;
                var pts=road.points;
                for(int j=1;j<pts.Length;j++){
                    var a=FlatMap(pts[j-1]);var b=FlatMap(pts[j]);
                    if(p.x<Mathf.Min(a.x,b.x)-limit || p.x>Mathf.Max(a.x,b.x)+limit ||
                       p.y<Mathf.Min(a.y,b.y)-limit || p.y>Mathf.Max(a.y,b.y)+limit)continue;
                    var v=b-a;
                    var delta=p-a-v*Mathf.Clamp01(Vector2.Dot(p-a,v)/Mathf.Max(.001f,v.sqrMagnitude));
                    float d=delta.sqrMagnitude;
                    if(d>=best)continue;
                    best=d; result=road.title;
                }
            }
            return result;
        }
        void StreetHUD(Color bg)
        {
            Vector2 here=FlatMap(player.position), there=FlatMap(Target);
            if(currentStreet==null || Time.unscaledTime>=streetTime || (lastStreetAt-here).sqrMagnitude>36)
            {
                if(currentStreet==null || (lastStreetAt-here).sqrMagnitude>1){
                    currentStreet=StreetAt(here,city?city.roads:null,22,true);
                    if(currentStreet=="")currentStreet="Ibi";
                    lastStreetAt=here;
                }
                if(destinationStreet==null || (lastDestinationAt-there).sqrMagnitude>1){
                    destinationStreet=StreetAt(there,city?city.roads:null,35,true);
                    lastDestinationAt=there;
                }
                streetTime=Time.unscaledTime+.32f;
            }
            if(phone)return;
            bool next=range>12 && destinationStreet!="" && currentStreet!=destinationStreet;
            float top=range>3.1f?74:22;
            Box(510,top,260,next?48:27,bg);
            Center(516,top,248,26,Short(Compact(currentStreet),27),14,White);
            if(next)Center(516,top+22,248,23,"A   /   "+Short(Compact(destinationStreet),24),13,Mint);
        }

        // Clip each segment before rasterising, including roads that cross both edges.
        static bool Bound(float delta,float room,ref float a,ref float b)
        {
            if(Mathf.Abs(delta)<.00001f)return room>=0;
            float t=room/delta;
            if(delta<0)a=Mathf.Max(a,t);else b=Mathf.Min(b,t);
            return a<=b;
        }
        static bool ClipStreet(ref Vector2 a,ref Vector2 b,float inset=0)
        {
            var d=b-a; float lo=0,hi=1;
            if(!Bound(-d.x,a.x-Mx-inset,ref lo,ref hi) || !Bound(d.x,Mx+Mw-inset-a.x,ref lo,ref hi) ||
               !Bound(-d.y,a.y-My-inset,ref lo,ref hi) || !Bound(d.y,My+Mh-inset-a.y,ref lo,ref hi))return false;
            b=a+d*hi; a+=d*lo;
            return (a-b).sqrMagnitude>.00001f;
        }
        void Raster(Vector2 a,Vector2 b,Color32 ink,int radius)
        {
            float x=(a.x-Mx)*Retina,y=(a.y-My)*Retina;
            float dx=(b.x-a.x)*Retina,dy=(b.y-a.y)*Retina;
            int steps=Mathf.Max(1,Mathf.CeilToInt(Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dy))));
            dx/=steps; dy/=steps;
            for(int i=0;i<=steps;i++,x+=dx,y+=dy){
                int cx=Mathf.RoundToInt(x), cy=Ph-1-Mathf.RoundToInt(y);
                for(int j=-radius;j<=radius;j++) {
                    int row=cy+j;
                    if(row<0 || row>=Ph) continue;
                    int cap=radius>1 && Mathf.Abs(j)==radius?radius-1:radius;
                    int start=Mathf.Max(0,cx-cap),end=Mathf.Min(Pw-1,cx+cap);
                    for(int k=start;k<=end;k++)mapPixels[row*Pw+k]=ink;
                }
            }
        }
        void StreetLayer()
        {
            var roads=city?city.roads:null;
            bool refresh=roads!=drawnRoads || !streetLayer;
            if(refresh)
            {
                drawnRoads=roads;
                mapMin=mapMax=FlatMap(Points[0]);
                foreach(var p in Points){mapMin=Vector2.Min(mapMin,FlatMap(p));mapMax=Vector2.Max(mapMax,FlatMap(p));}
                if(roads!=null) foreach(var road in roads)
                    if(road!=null && road.points!=null)foreach(var p in road.points){
                        mapMin=Vector2.Min(mapMin,FlatMap(p));mapMax=Vector2.Max(mapMax,FlatMap(p));
                    }
            }
            var min=FlatMap(player.position);var max=min;
            if(viewMode==0){min=Vector2.Min(min,mapMin); max=Vector2.Max(max,mapMax);}
            if(viewMode==1)foreach(var p in path) {min=Vector2.Min(min,FlatMap(p));max=Vector2.Max(max,FlatMap(p));}
            Vector2 centre=(min+max)*.5f;
            float scale=viewMode==2 ? 3.35f :
                Mathf.Min(2.35f,Mathf.Min((Mw-110)/Mathf.Max(1,max.x-min.x),(Mh-86)/Mathf.Max(1,max.y-min.y)));
            float desired=scale*Mathf.Clamp(mapZoom,.65f,3f);
            if(!refresh && viewMode==lastView && map3D==lastMap3D && Vector2.Distance(centre,mapOrigin)*mapScale<8 &&
                Mathf.Abs(desired-mapScale)<Mathf.Max(.035f,mapScale*.035f))return;
            lastView=viewMode;lastMap3D=map3D;mapOrigin=centre;mapScale=desired;
            if(!streetLayer){
                streetLayer=new Texture2D(Pw,Ph,TextureFormat.RGBA32,false);
                streetLayer.name="Ibi · Red viaria";streetLayer.wrapMode=TextureWrapMode.Clamp;
                streetLayer.filterMode=FilterMode.Bilinear;
                mapPixels=new Color32[Pw*Ph];
            }
            System.Array.Fill(mapPixels,(Color32)RoadInk);
            streetCaptions.Clear();
            float grid=ScaleBar()*mapScale;
            Vector2 zero=ProjectMap(Vector3.zero);
            Color32 tint=new Color32(32,46,66,255);
            for(float x=Mx+Mathf.Repeat(zero.x-Mx,grid);x<Mx+Mw;x+=grid)
                Raster(new Vector2(x,My),new Vector2(x,My+Mh),tint,0);
            for(float y=My+Mathf.Repeat(zero.y-My,grid);y<My+Mh;y+=grid)
                Raster(new Vector2(Mx,y),new Vector2(Mx+Mw,y),tint,0);
            if(roads!=null)foreach(var road in roads)
            {
                if(road==null || road.points==null || road.points.Length<2)continue;
                string name=road.title??"";
                bool main=name.StartsWith("Avinguda") || name.StartsWith("Carretera") || name.StartsWith("Passeig");
                Color32 ink=main?new Color32(103,125,147,255):name.Length>0?
                    new Color32(72,90,116,255):new Color32(48,66,90,255);
                int pen=mapScale<.23f?(main?1:0):mapScale<1.3f?(main?2:1):main?5:name.Length>0?3:2;
                float length=0,longest=0;Vector2 mid=default;
                for(int j=1;j<road.points.Length;j++) {
                    Vector2 a=ProjectMap(road.points[j-1]),b=ProjectMap(road.points[j]);
                    if(!ClipStreet(ref a,ref b))continue;
                    Raster(a,b,ink,pen);
                    float len=Vector2.Distance(a,b);length+=len;
                    if(len>longest){longest=len;mid=(a+b)*.5f;}
                }
                if(name.Length>0 && length>38 && InFrame(mid,18))
                    streetCaptions.Add(new Caption{priority=length*(main?1.5f:1f),label=Compact(name),pixel=mid});
            }
            if(roads==null || roads.Length==0)foreach(var e in edges){
                Vector2 a=ProjectMap(nodes[e.a]),b=ProjectMap(nodes[e.b]);
                if(ClipStreet(ref a,ref b))Raster(a,b,(Color32)Mist,2);
            }
            streetCaptions.Sort((a,b)=>b.priority.CompareTo(a.priority));
            streetLayer.SetPixels32(mapPixels);streetLayer.Apply(false,false);
        }
        int ScaleBar()
        {
            if(mapScale>=2.15f)return 20;
            if(mapScale>=.98f)return 50;
            if(mapScale>=.47f)return 100;
            if(mapScale>=.235f)return 200;
            if(mapScale>=.09f)return 500;
            return 1000;
        }
        bool Free(Rect r)
        {
            if(!InFrame(r.min,3) || !InFrame(r.max,3))return false;
            foreach(var reserved in usedSpace)if(r.Overlaps(reserved))return false;
            return true;
        }
        void Reserve(Vector2 p,float width)
        {
            usedSpace.Add(new Rect(p.x-width/2,p.y-width/2,width,width));
        }
        bool RoadLabel(Vector2 p,string label,Color c,bool important=false)
        {
            int size=important?14:13;
            var st=important?bold:regular;
            st.fontSize=size;
            float w=12+Mathf.Ceil(st.CalcSize(new GUIContent(label)).x);
            for(int i=0;i<4;i++){
                float x=i==0?p.x+11:i==1?p.x-11-w:p.x-w*.5f;
                float y=i==2?p.y+12:i==3?p.y-34:p.y-11;
                Rect box=new Rect(x,y,w,22);
                if(!Free(box))continue;
                usedSpace.Add(new Rect(x-3,y-2,w+6,26));
                Box(x,y,w,22,Alpha(Ink,important?.95f:.77f));
                Center(x,y,w,22,label,size,c,important);
                return true;
            }
            return false;
        }
        void Services(List<Vector3> service,string mark,Color c)
        {
            if(service==null)return;
            foreach(var p in service){
                if(walk&&(PlazaSolids.SurtidorHistoria(p)||PlazaSolids.CabinaHistoria(p)))continue;
                Vector2 pos=ProjectMap(p);
                float sz=viewMode==2?17:8;
                if(!Free(new Rect(pos.x-sz*.5f,pos.y-sz*.5f,sz,sz)))continue;
                Reserve(pos,sz+3);
                if(viewMode==2){
                    Box(pos.x-8,pos.y-8,16,16,c);
                    Center(pos.x-8,pos.y-8,16,16,mark,12,Ink);
                }else{Box(pos.x-5,pos.y-5,10,10,Ink);Box(pos.x-3,pos.y-3,6,6,c);}
            }
        }
        void DrawItinerary(Color color,float width)
        {
            for(int i=1;i<path.Count;i++){
                var a=ProjectMap(path[i-1]);var b=ProjectMap(path[i]);
                if(!ClipStreet(ref a,ref b,width*.5f+1))continue;
                Line(a,b,color,width); Diamond(b.x,b.y,width*.7f,color);
            }
        }
        Vector2 cursorSample;
        float cursorTime;
        string inspected="";
        void Map()
        {
            if(Button(Mx,141,130,35,"Todo Ibi",viewMode==0,15))viewMode=0;
            if(Button(223,141,151,35,"Trayecto",viewMode==1,15))viewMode=1;
            if(Button(380,141,153,35,"A mi alrededor",viewMode==2,15))viewMode=2;
            if(Button(540,101,44,31,"−",false,19))mapZoom=Mathf.Clamp(mapZoom-.2f,.65f,3f);
            if(Button(590,101,44,31,"+",false,19))mapZoom=Mathf.Clamp(mapZoom+.2f,.65f,3f);
            if(Button(640,101,99,31,map3D?"3D  RELIEVE":"2D  PLANO",map3D,13))map3D=!map3D;
            if(Event.current.type==EventType.ScrollWheel && MapRect.Contains(Event.current.mousePosition))
            {
                mapZoom=Mathf.Clamp(mapZoom-Event.current.delta.y*.08f,.65f,3f);
                Event.current.Use();
            }
            if(Event.current.type!=EventType.Repaint)return;
            Text(540,141,199,35,Mathf.RoundToInt(range)+" m   /   "+(mapZoom.ToString("0.0")+"×"),16,Mint,true,TextAnchor.MiddleRight);
            StreetLayer();
            GUI.color=Color.white;
            GUI.DrawTexture(MapRect,streetLayer);
            DrawItinerary(Ink,8);DrawItinerary(Mint,4);
            var me=ProjectMap(player.position);
            var dest=ProjectMap(Target);
            usedSpace.Clear();printed.Clear();
            Reserve(me,32);
            Reserve(dest,22);
            usedSpace.Add(new Rect(Mx,My,50,59));
            usedSpace.Add(new Rect(Mx,My+Mh-35,175,35));
            bool speaker=!walk && cargo!=null && n.stage>=2;
            var sound=speaker?ProjectMap(cargo.SpeakerPos):default;
            if(speaker && InFrame(sound,11))Reserve(sound,18);
            // Real points are shown at their projected coordinates. Only text labels shift.
            for(int i=0;i<Points.Length && i<MapSites.Length;i++){
                var p=ProjectMap(Points[i]);
                if(!InFrame(p,10))continue;
                Reserve(p,19); Diamond(p.x,p.y,17,Ink);Diamond(p.x,p.y,11,i==0?Orange:Peach);
            }
            if(InFrame(dest,11)){
                Diamond(dest.x,dest.y,17,Ink);Diamond(dest.x,dest.y,12,Mint);Diamond(dest.x,dest.y,5,Ink);
            }
            if(speaker && InFrame(sound,11)){
                Box(sound.x-6,sound.y-6,12,12,Orange);Box(sound.x-3,sound.y-3,6,6,Ink);
                RoadLabel(sound,"Altavoz",Orange,true);
            }
            if(viewMode!=0 && town!=null){
                Services(town.fountains,"F",WaterBlue);Services(town.benches,"B",Peach);Services(town.toilets,"W",Orange);
            }
            for(int i=0;i<Points.Length && i<MapSites.Length;i++){
                var p=ProjectMap(Points[i]);
                if(InFrame(p,10))RoadLabel(p,MapSites[i],i==0?Orange:Peach,true);
            }
            int cap=viewMode==0?4:viewMode==1?7:9;
            foreach(var road in streetCaptions){
                if(printed.Count>=cap)break;
                if(printed.Contains(road.label) || road.label.Length>32)continue;
                if(RoadLabel(road.pixel,road.label,Mist))printed.Add(road.label);
            }
            if(InFrame(me,24)){
                var front=FlatMap(player.forward).normalized;
                Line(me,me+front*21,Ink,7); Line(me,me+front*21,Red,3);
                Diamond(me.x,me.y,23,Ink);Diamond(me.x,me.y,17,Red);Diamond(me.x,me.y,6,White);
            }
            Box(Mx+8,My+8,31,43,Alpha(Ink,.89f));
            Center(Mx+8,My+9,31,18,"N",13,Peach);
            Line(new Vector2(Mx+23,My+29),new Vector2(Mx+23,My+44),Peach,2);
            Diamond(Mx+23,My+30,8,Peach);
            int metres=ScaleBar();float pixels=metres*mapScale;
            float scaleY=My+Mh-19;
            Box(Mx+8,scaleY-12,pixels+77,24,Alpha(Ink,.88f));
            Box(Mx+17,scaleY-1,pixels,2,White);
            Box(Mx+17,scaleY-4,2,8,White);Box(Mx+pixels+15,scaleY-4,2,8,White);
            Text(Mx+pixels+26,scaleY-11,58,22,metres+" m",13,White);
            Vector2 mouse=Event.current.mousePosition;
            if(InFrame(mouse) && (Time.unscaledTime>=cursorTime || (mouse-cursorSample).sqrMagnitude>80)){
                Vector2 delta=(mouse-MapRect.center)/mapScale;
                if(map3D)delta.y/=.68f;
                var q=mapOrigin+delta;
                inspected=StreetAt(q,drawnRoads,Mathf.Min(28,11/mapScale),false);
                cursorSample=mouse;cursorTime=Time.unscaledTime+.15f;
            }
            if(!InFrame(mouse))inspected="";
            Box(Mx,551,Mw,27,Slate);
            if(inspected!=""){
                Text(Mx+13,551,Mw-24,27,"EN EL MAPA    /    "+Short(inspected,51),14,White);
            }else{
                Diamond(Mx+16,564,11,Red);Text(Mx+29,551,80,27,"Tú",14,White);
                Diamond(Mx+79,564,11,Mint);Text(Mx+92,551,88,27,"Destino",14,Mint);
                if(viewMode==0)Text(Mx+202,551,424,27,"Pasa el cursor por una calle para ver su nombre.",14,Mist,false);
                else{
                    Text(Mx+211,551,123,27,"F   Fuente",14,WaterBlue);
                    Text(Mx+340,551,122,27,"B   Banco",14,Peach);
                    Text(Mx+467,551,140,27,"W   Aseo",14,Orange);
                }
            }
            Text(Mx,581,311,19,"ESTÁS EN",12,Mist);
            Text(Mx+329,581,316,19,"DESTINO",12,Mist);
            Text(Mx,599,311,26,Short(Compact(currentStreet??"Ibi"),32),16,White);
            Text(Mx+329,599,318,26,Short(Compact(string.IsNullOrEmpty(destinationStreet)?"Punto marcado":destinationStreet),32),16,Mint);
            Text(Mx,635,Mw,25,"© OpenStreetMap contributors (ODbL)   ·   Dirección General del Catastro   ·   Copernicus DEM",13,Mist,false);
        }
    }
}
