using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace TT
{
    // An opening is a rigid horizontal run, not a point sample at its centre.
    // Ground triangles come directly from the baked rendering surface. Cutting
    // them by the footprint gives the exact maximum (piecewise affine terrain),
    // even with a kerb, a ramp or a crest between the ends of the opening.
    internal sealed class IbiGrade
    {
        internal RegistroIbi registro;

        const float Cell=12f;
        readonly List<Vector3> triangles=new List<Vector3>();
        readonly Dictionary<Vector2Int,List<int>> grid=new Dictionary<Vector2Int,List<int>>();
        readonly List<Mesh> paving=new List<Mesh>();
        Vector3 min=new Vector3(float.MaxValue,float.MaxValue,float.MaxValue);
        Vector3 max=new Vector3(float.MinValue,float.MinValue,float.MinValue);
        readonly List<Vector3> scratch=new List<Vector3>();
        readonly Vector3[] one=new Vector3[12],two=new Vector3[12];
        int[] stamps;
        int ticket;
        internal readonly Dictionary<int,Grade> openings=new Dictionary<int,Grade>();
        internal const float ValanceDrop=.427f;
        internal static int SquareShop(Vector3 p)
        {
            if(Mathf.Abs(p.x-4.2f)<.67f && Mathf.Abs(p.z+1.5f)<.67f)return 4;
            if(Mathf.Abs(p.x-.7f)<.67f && Mathf.Abs(p.z-11.2f)<.67f)return 3;
            if(Mathf.Abs(p.x+11.2f)<.67f && Mathf.Abs(p.z+14.2f)<.67f)return 0;
            return -1;
        }
        internal readonly List<Vector2> uv=new List<Vector2>();
        internal readonly List<Vector3> day=new List<Vector3>(),night=new List<Vector3>();

        internal void AddTerrain(Mesh mesh)
        {
            if(!mesh || !mesh.isReadable)return;
            paving.Add(mesh);
            min=Vector3.Min(min,mesh.bounds.min);
            max=Vector3.Max(max,mesh.bounds.max);
        }
        static int X(float x)=>Mathf.FloorToInt(x/Cell);
        void Terrain(Bounds bounds)
        {
            bounds.Expand(new Vector3(6,5000,6));
            for(int i=paving.Count-1;i>=0;i--)
            {
                Mesh mesh=paving[i];
                if(!mesh.bounds.Intersects(bounds))continue;
                paving.RemoveAt(i);
                mesh.GetVertices(scratch);
                Feed(scratch);
            }
            if(stamps==null || stamps.Length<triangles.Count/3)
                stamps=new int[Mathf.NextPowerOfTwo(Mathf.Max(1,triangles.Count/3))];
        }
        internal void Feed(List<Vector3> positions)
        {
            // GeoIbi.Surface writes three independent vertices per triangle.
            int offset=triangles.Count;
            triangles.AddRange(positions);
            for(int i=offset;i+2<triangles.Count;i+=3)
            {
                Vector3 a=triangles[i],b=triangles[i+1],c=triangles[i+2];
                Vector3 lo=Vector3.Min(a,Vector3.Min(b,c)),hi=Vector3.Max(a,Vector3.Max(b,c));
                int endX=X(hi.x),endZ=X(hi.z);
                for(int x=X(lo.x);x<=endX;x++)for(int z=X(lo.z);z<=endZ;z++)
                {
                    var key=new Vector2Int(x,z);
                    if(!grid.TryGetValue(key,out var indices))grid.Add(key,indices=new List<int>(8));
                    indices.Add(i);
                }
            }
        }
        static int Clip(Vector3[] src,Vector3[] dst,int count,bool horizontal,float limit,float sign)
        {
            if(count==0)return 0;
            int k=0;
            Vector3 a=src[count-1];
            float da=sign*((horizontal?a.x:a.z)-limit);
            for(int i=0;i<count;i++)
            {
                Vector3 b=src[i];
                float db=sign*((horizontal?b.x:b.z)-limit);
                if((da<0)!=(db<0))dst[k++]=a+(b-a)*(da/(da-db));
                if(db>=0)dst[k++]=b;
                a=b;da=db;
            }
            return k;
        }
        // Recorte convexo en XZ. Al interpolar también Y se conserva cada quiebro
        // del terreno, incluso cuando una baldosa atraviesa varias pendientes.
        static int Borde(Vector3[] src,int n,Vector3[] dst,Vector2 a,Vector2 b,float signo)
        {
            if(n<3)return 0;
            Vector2 v=b-a;
            float Distancia(Vector3 p)=>signo*(v.x*(p.z-a.y)-v.y*(p.x-a.x));
            int k=0;
            var p=src[n-1];
            float dp=Distancia(p);
            for(int j=0;j<n;j++){
                var q=src[j];
                float dq=Distancia(q);
                if((dp<0&&dq>0)||(dp>0&&dq<0))dst[k++]=p+(q-p)*(dp/(dp-dq));
                if(dq>=0)dst[k++]=q;
                p=q;dp=dq;
            }
            return k;
        }

        internal void Pavimentar(FacadeRelief obra,Vector2 a,Vector2 b,Vector2 c,Vector2 d,float h,int tono,byte mat)
        {
            Vector2 lo=Vector2.Min(Vector2.Min(a,b),Vector2.Min(c,d));
            Vector2 hi=Vector2.Max(Vector2.Max(a,b),Vector2.Max(c,d));
            var centro=(lo+hi)*.5f;
            Terrain(new Bounds(new Vector3(centro.x,0,centro.y),new Vector3(hi.x-lo.x,1,hi.y-lo.y)));
            float signo=Mathf.Sign((b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x));
            ticket++;
            for(int x=X(lo.x);x<=X(hi.x);x++)for(int z=X(lo.y);z<=X(hi.y);z++){
                if(!grid.TryGetValue(new Vector2Int(x,z),out var caras))continue;
                foreach(int i in caras){
                    if(stamps[i/3]==ticket)continue;
                    stamps[i/3]=ticket;
                    one[0]=triangles[i];one[1]=triangles[i+1];one[2]=triangles[i+2];
                    int n=Borde(one,3,two,a,b,signo);
                    n=Borde(two,n,one,b,c,signo);
                    n=Borde(one,n,two,c,d,signo);
                    n=Borde(two,n,one,d,a,signo);
                    if(n>=3)obra.PoligonoSuelo(one,n,h,tono,mat);
                }
            }
        }

        internal struct Grade
        {
            internal float low,high,roof;
            internal bool marginal;
            internal bool Found=>high>=low;
        }
        Grade Sweep(Vector3 centre,Vector3 right,float width,float depth=.94f)
        {
            float half=width*.5f+.18f;
            float dx=Mathf.Abs(right.x)*half+Mathf.Abs(right.z)*depth;
            float dz=Mathf.Abs(right.z)*half+Mathf.Abs(right.x)*depth;
            var grade=new Grade{low=float.MaxValue,high=float.MinValue};
            int xe=X(centre.x+dx),ze=X(centre.z+dz);
            ticket++;
            for(int x=X(centre.x-dx);x<=xe;x++)
            for(int z=X(centre.z-dz);z<=ze;z++)
            {
                if(!grid.TryGetValue(new Vector2Int(x,z),out var faces))continue;
                foreach(int i in faces)
                {
                    if(stamps[i/3]==ticket)continue;
                    stamps[i/3]=ticket;
                    for(int j=0;j<3;j++)
                    {
                        Vector3 point=triangles[i+j];
                        float u=point.x-centre.x,v=point.z-centre.z;
                        one[j]=new Vector3(u*right.x+v*right.z,point.y,u*right.z-v*right.x);
                    }
                    int n=Clip(one,two,3,true,-half,1);
                    n=Clip(two,one,n,true,half,-1);
                    n=Clip(one,two,n,false,-.10f,1);
                    n=Clip(two,one,n,false,depth,-1);
                    for(int j=0;j<n;j++)
                    {
                        grade.low=Mathf.Min(grade.low,one[j].y);
                        grade.high=Mathf.Max(grade.high,one[j].y);
                    }
                }
            }
            return grade;
        }
        // One lower bay carries its joinery, valance, sign, blinds and all
        // upper windows above it. Keep the eaves on the source roof datum.
        struct Bay
        {
            internal Vector3 centre;
            internal int i,id,skip;
            internal float level,head,first,pitch,width;
            internal Grade ground;
        }
        readonly List<Bay> bays=new List<Bay>();
        readonly Dictionary<Vector2Int,List<int>> lights=new Dictionary<Vector2Int,List<int>>();
        readonly Stack<List<int>> recycled=new Stack<List<int>>();
        static Vector2Int Bin(Vector3 p)=>new Vector2Int(Mathf.FloorToInt(p.x),Mathf.FloorToInt(p.z));
        static int Tile(Vector2 p)=>(int)(p.x*8)+8*(int)(p.y*16);
        int Tag(int i)=>Tile(uv[i]);
        static bool GroundOpening(int id)=>id>=72 && id<80 || id>=92 && id<104 ||
                                            id>=108 && id<112 || id==116;
        static bool Wall(int tag)=>tag==18 || tag==27 || tag>=64 && tag<72;

        internal void Read(Mesh primary,Mesh emissive,Review report=null)
        {
            Terrain(primary.bounds);
            primary.GetUVs(0,uv);primary.GetVertices(day);
            night.Clear();
            if(emissive)emissive.GetVertices(night);
            Correct(report);
            if(registro!=null && primary.bounds.Intersects(new Bounds(new Vector3(-7,5,50),new Vector3(26,41,12))))
                FacadeRelief.CoronarParking(day);
            if(registro!=null && primary.bounds.Intersects(new Bounds(new Vector3(80,13,-188),new Vector3(23,45,19)))){
                for(int i=0;i<day.Count;i++){
                    var p=day[i];
                    if(p.y>10.51f&&RegistroIbi.Solar(p))SetY(day,i,10.51f);
                }
            }
        }
        internal void Correct(Review report)
        {
            foreach(var pair in lights){pair.Value.Clear();recycled.Push(pair.Value);}
            lights.Clear();openings.Clear();
            // The lit panes were emitted in a parallel material batch in
            // exactly the same 134 m cell. Match by X/Z rather than draw order.
            for(int i=0;i+3<night.Count;i+=4)
            {
                var cell=Bin((night[i]+night[i+3])*.5f);
                if(!lights.TryGetValue(cell,out var items))
                    lights.Add(cell,items=recycled.Count>0?recycled.Pop():new List<int>());
                items.Add(i);
            }
            int begin=-1;
            for(int i=0;i+2<day.Count;)
            {
                if(uv[i].x!=uv[i+1].x)
                {
                    if(begin>=0)Front(begin,i,report);
                    begin=-1;i+=3;continue;
                }
                int tag=Tag(i);
                if(Wall(tag) && day[i+1].y-day[i].y>1.5f)
                {
                    if(begin>=0)Front(begin,i,report);
                    int skirt=i+7<day.Count?Tag(i+4):-1;
                    begin=(tag>=64 ? skirt>=104 && skirt<=107 : skirt==17)?i:-1;
                }
                if(report!=null && GroundOpening(tag))report.inventory++;
                i+=4;
            }
            if(begin>=0)Front(begin,day.Count,report);
        }
        float bottom,roof,first,pitch,oldHead;
        int floors;
        bool industrial;
        Vector3 axis;
        void Front(int start,int end,Review review)
        {
            Vector3 a=day[start],b=day[start+3];
            axis=b-a;axis.y=0;axis.Normalize();
            if(registro!=null && registro.Sustituir(a,b)){
                // Ocultar también el vidrio luminoso, en el lote paralelo.
                float length=(b-a).magnitude;
                Vector3 normal=Vector3.Cross(Vector3.up,axis);
                for(int k=0;k+3<night.Count;k+=4){
                    Vector3 d=(night[k]+night[k+3])*.5f-a;
                    float t=Vector3.Dot(d,axis);
                    if(t>0 && t<length && Mathf.Abs(Vector3.Dot(d,normal))<.32f)Hide(night,k);
                }
                if(FacadeRelief.PortalAyuntamiento(a,b))Hide(day,start);
                for(int k=start+4;k+3<end;k+=4)Hide(day,k);
                return;
            }
            bottom=a.y;roof=day[start+1].y;
            float height=roof-bottom;
            industrial=Tag(start)<64;
            if(!industrial)
            {
                // A limewashed block is one coat of paint, not a gradient.
                // Keep one atlas column across all four corners of each wall.
                var mid=(a+b)*.5f;
                int swatch=Tag(start),colour=swatch;
                if(mid.x*mid.x+mid.z*mid.z<26*26)
                {
                    if(mid.x< -6 && mid.z< -8 && mid.z> -17)colour=66;
                    else if(mid.x< -6 && mid.z>=-8 && mid.z<3)colour=65;
                    else if(mid.x< -6 && mid.z>=3)colour=71;
                    else if(mid.x>=0 && mid.z< -6)colour=68;
                    else if(mid.x>=0 && mid.z<0)colour=69;
                    else if(mid.x>=0 && mid.z<7)colour=66;
                }
                else if(swatch==71 && (Mathf.RoundToInt((bottom+roof)*64)&3)==1)colour=64;
                if(swatch!=colour)
                {
                    for(int j=start;j<start+4;j++)
                        uv[j]=new Vector2(uv[j].x+(colour-swatch)*.125f,uv[j].y);
                }
            }
            floors=industrial?1:Mathf.Clamp(Mathf.RoundToInt(height/3.08f),1,10);
            first=floors==1?height:Mathf.Min(height/floors+.22f,3.54f);
            pitch=(height-first)/Mathf.Max(1,floors-1);
            oldHead=Mathf.Min(first*.81f,2.68f);
            bays.Clear();
            for(int i=start+8;i+3<end;i+=4)
            {
                int id=Tag(i);
                if(!GroundOpening(id))continue;
                Vector3 centre=(day[i]+day[i+3])*.5f;
                float width=(day[i+3]-day[i]).magnitude;
                Grade ground=Sweep(centre,axis,width);
                if(!ground.Found)
                {
                    if(review!=null)
                    {
                        if(centre.x<min.x || centre.z<min.z || centre.x>max.x || centre.z>max.z)
                            review.outside++;
                        else review.holes++;
                    }
                    ground.low=ground.high=bottom;ground.marginal=true;
                }
                ground.roof=roof;
                openings[i]=ground;
                float level=ground.high+.034f;
                float room=roof-level;
                float target=id==116?5.25f:industrial?Mathf.Min(4.5f,height*.785f):oldHead;
                float minimum=id>=92 && id<100?2.59f:2.17f;
                float head=Mathf.Max(minimum,Mathf.Min(target,room-.289f));
                float lintel=Mathf.Max(head+.415f,Mathf.Min(first,head+.81f));
                // Remove only complete buried storeys; do not make a half
                // balcony or stack a second frame inside the ground opening.
                int keep=Mathf.Clamp(Mathf.FloorToInt((room-lintel+.025f)/2.30f),0,floors-1);
                var bay=new Bay{
                    i=i,id=id,width=width,centre=centre,ground=ground,level=level,head=head,
                    first=lintel,skip=floors-1-keep,pitch=keep==0?0:(room-lintel)/keep
                };
                bays.Add(bay);
                if(review!=null)review.lost+=bay.skip;
            }
            if(review!=null)review.fronts++;
            if(bays.Count==0)return;

            // Adjust the foot of the wall to cover the exposed sides of a
            // downhill portal. Do not shift the cadastral outline or roof.
            float lo=bottom;
            foreach(Bay bay in bays)lo=Mathf.Min(lo,bay.ground.low-.15f);
            SetY(day,start,lo);SetY(day,start+3,lo);
            int next=0,active=-1;
            for(int i=start+4;i+3<end;i+=4)
            {
                int id=Tag(i);
                bool primary=next<bays.Count && bays[next].i==i;
                if(primary)active=next++;
                Vector3 center=(day[i]+day[i+1]+day[i+2]+day[i+3])*.25f;
                float y=center.y-bottom;
                if(active<0)
                {
                    // Retain full-width plinths at the street, but remove a
                    // former belt if it would pass across the new doors.
                    if(i==start+4 || (!industrial && Mathf.Abs(y-.71f)<.014f && i==start+8))
                    {
                        for(int j=i;j<i+4;j++)
                        {
                            float d=(bays[0].level+bays[bays.Count-1].level)*.5f;
                            SetY(day,j,day[j].y-bottom+d);
                        }
                        continue;
                    }
                    if(industrial && id==24 && next<bays.Count && bays[next].i==i+4)
                        FitPrimary(i,bays[next],id);
                    else if(Mathf.Abs(y-first+.066f)<.071f && y<height-.27f && (floors>1 || industrial))
                        Hide(day,i);
                    else if(!industrial && id==28 && Mathf.Abs(y-first+.275f)<.02f)
                        Hide(day,i);
                    continue;
                }
                Bay focus=bays[active];
                if(industrial && next<bays.Count && i+4==bays[next].i && id==24)focus=bays[next];
                if(primary || industrial || y<first-.24f || id==124 || id==126 || id>=120 && id<=123)
                {
                    FitPrimary(i,focus,id);
                    if(review!=null && primary)
                        review.Sample(id,focus.centre,day[i].y,focus.ground,day[i+1].y-day[i].y);
                    if(review!=null && id>=120 && id<=123 && day[i+1].x==day[i].x && day[i+1].z==day[i].z)
                        review.Canopy(day[i].y,focus.ground.high,focus.centre);
                }
                else Upper(day,i,focus,review);
            }
            if(night.Count>0)foreach(Bay bay in bays)
            {
                var key=Bin(bay.centre);
                for(int x=key.x-1;x<=key.x+1;x++)
                for(int z=key.y-1;z<=key.y+1;z++)
                {
                    if(!lights.TryGetValue(new Vector2Int(x,z),out var windows))continue;
                    for(int j=windows.Count-1;j>=0;j--)
                    {
                        int i=windows[j];
                        Vector3 d=(night[i]+night[i+3])*.5f-bay.centre;
                        if(d.x*d.x+d.z*d.z>.0016f || night[i].y<bottom || night[i].y>roof)continue;
                        Upper(night,i,bay,review);
                        windows.RemoveAt(j);
                        if(review!=null)review.lights++;
                    }
                }
            }
        }
        static void SetY(List<Vector3> positions,int i,float y)
        {
            var p=positions[i];p.y=y;positions[i]=p;
        }
        static void Hide(List<Vector3> vertices,int i)
        {
            vertices[i+1]=vertices[i+2]=vertices[i+3]=vertices[i];
        }
        void FitPrimary(int i,Bay bay,int id)
        {
            float original=industrial?Mathf.Min(4.5f,(roof-bottom)*.785f):id==116?Mathf.Min(5.25f,roof-bottom-.4f):oldHead;
            for(int j=i;j<i+4;j++)
            {
                float y=day[j].y-bottom,y2;
                if(industrial && id>=108 && id<=111)y2=y<1?bay.level+.42f:Mathf.Max(bay.level+1.94f,roof-.29f);
                else if(industrial && id==25 && y>original+.25f)y2=roof-.18f;
                else if(id>=120 && id<=123 || y>=original-.16f)y2=bay.level+bay.head+y-original;
                else y2=bay.level+y*(bay.head/Mathf.Max(.1f,original));
                SetY(day,j,y2);
            }
        }
        void Upper(List<Vector3> vertices,int i,Bay bay,Review review)
        {
            float center=(vertices[i].y+vertices[i+1].y+vertices[i+2].y+vertices[i+3].y)*.25f;
            int level=Mathf.Clamp(Mathf.FloorToInt((center-bottom-first+.22f)/Mathf.Max(.01f,pitch)),0,Mathf.Max(0,floors-2));
            if(level<bay.skip || bay.pitch<=0){Hide(vertices,i);return;}
            float src=bottom+first+level*pitch;
            float dst=bay.level+bay.first+(level-bay.skip)*bay.pitch;
            for(int j=i;j<i+4;j++)SetY(vertices,j,dst+(vertices[j].y-src)*(bay.pitch/pitch));
            if(review!=null)
            {
                review.upper++;
                float clearance=Mathf.Min(Mathf.Min(vertices[i].y,vertices[i+1].y),Mathf.Min(vertices[i+2].y,vertices[i+3].y))-bay.ground.high;
                review.lowUpper=Mathf.Min(review.lowUpper,clearance);
                if(clearance<2.04f)review.failures++;
            }
        }
        internal sealed class Review
        {
            internal int inventory,fronts,outside,holes,lost,lights,expectedLights,upper,failures;
            internal float lowUpper=float.MaxValue;
            readonly int[] counts=new int[6],sunk=new int[6],stillSunk=new int[6],edge=new int[6];
            readonly float[] worst=new float[6],lowest=new float[6];
            readonly string[] example=new string[6];
            static readonly string[] groups={"portales","garajes","escaparates","ventanas bajas","naves","iglesias"};
            int awnings,displays;
            float awningMin=float.MaxValue,displayMin=float.MaxValue;
            readonly List<string> errors=new List<string>();
            internal void Sample(int id,Vector3 original,float corrected,Grade ground,float height)
            {
                int k=id<80?0:id<96?1:id<100?2:id<104?3:id<112?4:5;
                counts[k]++;
                if(ground.marginal){edge[k]++;return;}
                float clearance=corrected-ground.high;
                if(k==2 || k==1 && SquareShop(original)>=0)
                {
                    float low=clearance+height-ValanceDrop;
                    displays++;
                    displayMin=Mathf.Min(displayMin,low);
                    if(low<2.10f)failures++;
                }
                float error=ground.high-original.y;
                if(error>.001f)sunk[k]++;
                if(counts[k]-edge[k]==1 || clearance<lowest[k])lowest[k]=clearance;
                if(counts[k]-edge[k]==1 || error>worst[k])
                {
                    worst[k]=error;
                    example[k]=FormattableString.Invariant(
                        $"x {original.x:F2} z {original.z:F2}, acera {ground.high:F3}, antes {original.y:F3}, ahora {corrected:F3} m");
                }
                if(clearance<.005f || (k<3 && height<2.1f))
                {
                    failures++;stillSunk[k]++;
                    if(errors.Count<6)errors.Add($"ID {id} en {original}: holgura {clearance:F3} altura {height:F3}");
                }
            }
            internal void Canopy(float y,float ground,Vector3 origin)
            {
                awnings++;
                awningMin=Mathf.Min(y-ground,awningMin);
                if(y-ground<2.10f)
                {
                    failures++;
                    if(errors.Count<6)errors.Add($"Toldo en {origin}, altura {y-ground:F3}");
                }
            }
            public override string ToString()
            {
                int total=0;
                foreach(int n in counts)total+=n;
                var result=new StringBuilder("Rasantes de Ibi · comprobación de la malla de toda la ciudad\n");
                result.AppendLine($"{fronts} fachadas · {total}/{inventory} vanos clasificados · {lights}/{expectedLights} ventanas luminosas asociadas");
                for(int k=0;k<counts.Length;k++)
                {
                    if(counts[k]==0)continue;
                    result.AppendLine($"{groups[k]} {counts[k]} (periferia sin acera {edge[k]}) · bajo rasante antes {sunk[k]}, después {stillSunk[k]} · mínimo {lowest[k]:F3} m · peor caso {example[k]}");
                }
                result.AppendLine($"{awnings} toldos base · altura libre mínima {awningMin:F3} m · {displays} toldos de detalle en terreno, mínimo {displayMin:F3} m · {upper} elementos superiores, mínimo {lowUpper:F3} m");
                result.AppendLine($"Plantas altas ocultas por falta de gálibo, medidas por vano {lost} · decorados fuera de los límites del terreno {outside} (cota de base, sin acera) · huecos interiores {holes} · errores {failures}");
                foreach(string error in errors)result.AppendLine(error);
                bool ok=fronts>0 && inventory>0 && inventory==total && lights==expectedLights && holes==0 && failures==0;
                result.Append(ok?"APTO":"REVISAR");
                return result.ToString();
            }
        }
    }
}
