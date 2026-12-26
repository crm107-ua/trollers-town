using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TT
{
    // Offline export of legal pickup sites and static sight blockers.
    public static class RoomBake
    {
        [Serializable] sealed class Places { public List<Vector3> spots=new List<Vector3>(); }
        // Generar puntos.txt con auditar_suelo.py en la raíz de la copia de pruebas.
        public static void AuditarSuelo()
        {
            var root=Path.GetFullPath(Application.dataPath+"/../../");
            var puntos=File.ReadAllLines(Path.Combine(root,"puntos.txt"));
            Export();
            using var salida=new StreamWriter(Path.Combine(root,"reales.txt"));
            foreach(var linea in puntos){
                var datos=linea.Split(' ');
                float Leer(int j)=>float.Parse(datos[j],System.Globalization.CultureInfo.InvariantCulture);
                var p=new Vector3(Leer(1),-100,Leer(2));
                var eje=new Vector3(Leer(3),0,Leer(4));
                var lado=new Vector3(-eje.z,0,eje.x);
                float error=0;
                int huecos=0;
                for(int k=-1;k<=1;k++){
                    var a=p+lado*k;
                    float y=Town.Ground(a);
                    void Medir(Vector3 d){
                        float u=Town.Ground(a-d*.5f),v=Town.Ground(a+d*.5f);
                        if(Mathf.Min(y,Mathf.Min(u,v))< -90){huecos++;return;}
                        error=Mathf.Max(error,Mathf.Abs(y-(u+v)*.5f));
                    }
                    Medir(eje);
                    Medir(lado);
                }
                salida.WriteLine(linea+" "+Mathf.RoundToInt(error*1000)+" "+huecos);
            }
        }

        public static void Export()
        {
            if(!Application.isBatchMode)throw new InvalidOperationException("Usa una copia cerrada en batch.");
            EditorSceneManager.OpenScene(Workshop.Game);
            var city=UnityEngine.Object.FindAnyObjectByType<BakedTown>();
            Physics.SyncTransforms();
            var places=new Places();
            var cells=new HashSet<Vector2Int>();
            bool Add(Vector3 p,bool plaza=false){
                if(!Physics.Raycast(new Vector3(p.x,1100,p.z),Vector3.down,out var h,2200,1<<8)||h.normal.y<.85f)return false;
                p=h.point;
                if(Physics.CheckCapsule(p+Vector3.up*.51f,p+Vector3.up*1.52f,.47f,1))return false;
                if(!plaza && (p.sqrMagnitude<35*35 || !cells.Add(new Vector2Int(Mathf.RoundToInt(p.x/31),Mathf.RoundToInt(p.z/31)))))return false;
                for(int i=0;i<places.spots.Count;i++)if((places.spots[i]-p).sqrMagnitude<(plaza?3.5f:225))return false;
                places.spots.Add(new Vector3(Mathf.Round(p.x*100)/100,Mathf.Round(p.y*100)/100,Mathf.Round(p.z*100)/100));return true;
            }
            Add(new Vector3(-1,0,-8),true);Add(new Vector3(-1,0,-13),true);
            foreach(var spot in new[]{new Vector3(6,0,-10),new Vector3(-6,0,-22),new Vector3(-5,0,-9),new Vector3(7,0,-26),new Vector3(0,0,-29),new Vector3(-3,0,-33)})Add(spot,true);
            // The two north-east grid points lie on the far side of the
            // building front. Keep their network indices but move both into
            // the open approach by the desk. A capsule alone misses interiors.
            for(int j=0;j<15;j++)for(int i=0;i<7;i++){
                var spot=i==6&&j<2?new Vector3(-2.3f+j*2.35f,0,-3.95f):
                    new Vector3(-7+i*2.35f,0,-6-j*2.05f);
                Add(spot,true);
            }
            int central=places.spots.Count;
            // Keep existing spawn/pickup IDs stable when correcting the
            // walkable rim. Rehome only slots that intersect a new solid.
            PlazaSolids.Replantear(city);
            PlazaSolids.Install(city.transform);
            Physics.SyncTransforms();
            for(int i=0;i<central;i++){
                var site=places.spots[i];
                if(!Physics.CheckCapsule(site+Vector3.up*.51f,site+Vector3.up*1.52f,.47f,1))continue;
                if(i<8)throw new Exception("Aparición bloqueada en "+i);
                bool moved=false;
                for(int ring=1;ring<=45&&!moved;ring++)for(int k=0;k<32;k++){
                    float a=k*Mathf.PI/16;
                    var point=site+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(ring*.65f);
                    // Banda peatonal entre fachadas. El lado este se estrecha
                    // al sur de Manuel Soler y el oeste al entrar en Major.
                    float este=point.z< -20?10f:2.5f-.28f*point.z;
                    float oeste=point.z< -27?-6.65f:-8.15f;
                    if(point.x<oeste||point.x>este||point.z> -3||point.z< -34)continue;
                    // The single capsule only tests the destination. Also
                    // require a clear approach from a known outdoor anchor.
                    bool acceso=false;
                    for(int ancla=1;ancla<7&&!acceso;ancla++)
                        acceso=!Physics.Linecast(places.spots[ancla]+Vector3.up,point+Vector3.up,1);
                    if(!acceso||!Add(point,true))continue;
                    places.spots[i]=places.spots[central];
                    places.spots.RemoveAt(central);
                    moved=true;
                    break;
                }
                if(!moved)throw new Exception("Sin sitio libre para "+i);
            }
            foreach(var road in city.roads){
                for(int j=1;j<road.points.Length;j++){
                    var a=road.points[j-1];var b=road.points[j];
                    int n=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(a,b)/22));
                    for(int i=0;i<n;i++)Add(Vector3.Lerp(a,b,(i+.5f)/n));
                }
            }
            if(central<24||places.spots.Count<500)throw new Exception("Faltan puntos de reparto");
            // La selección conserva los índices de red y las coordenadas del
            // callejero horneado. Ejecutamos después el ajuste del cliente para
            // exportar los muros y las alturas de los objetos de la misma escena.
            new Town().Attach(city);
            Physics.SyncTransforms();
            int corregidos=0;
            for(int i=central;i<places.spots.Count;i++){
                var site=places.spots[i];
                var punto=new Vector2(site.x,site.z);
                bool cerro=Vector2.Distance(punto,new Vector2(-640,-152))<116
                    ||Vector2.Distance(punto,new Vector2(232,-430))<76;
                if(!cerro&&(site.x< -44 || site.x>156 || site.z< -267 || site.z> -119))continue;
                bool Libre(float x,float z,out RaycastHit suelo){
                    if(!Physics.Raycast(new Vector3(x,1100,z),Vector3.down,out suelo,2200,1<<8)
                        ||suelo.normal.y<.85f)return false;
                    return !Physics.CheckCapsule(suelo.point+Vector3.up*.51f,suelo.point+Vector3.up*1.52f,.47f,1);
                }
                if(!Libre(site.x,site.z,out var hit)){
                    bool libre=false;
                    // Los índices forman parte del protocolo de red. Buscar la
                    // primera repisa transitable sin cambiar el orden del mapa.
                    for(int j=1;cerro&&j<=24&&!libre;j++)for(int k=0;k<32;k++){
                        float ang=k*Mathf.PI/16;
                        float x=Mathf.Round((site.x+j*.5f*Mathf.Cos(ang))*100)/100;
                        float z=Mathf.Round((site.z+j*.5f*Mathf.Sin(ang))*100)/100;
                        if(!Libre(x,z,out hit))continue;
                        libre=true;
                        for(int l=central;l<places.spots.Count;l++)if(l!=i){
                            var otro=places.spots[l];
                            if((otro.x-x)*(otro.x-x)+(otro.z-z)*(otro.z-z)<144){libre=false;break;}
                        }
                        if(!libre)continue;
                        Debug.Log("[TT] Repisa "+i+" · "+site+" → "+hit.point);
                        site.x=x;site.z=z;break;
                    }
                    if(!libre)throw new Exception("Revisar el reparto en la nueva rasante de "+i+" · "+site);
                }
                float y=Mathf.Round(hit.point.y*100)/100;
                if(site.y!=y)corregidos++;
                site.y=y;
                places.spots[i]=site;
            }
            Debug.Log("[TT] Red · "+corregidos+" cotas de reparto actualizadas");
            var outDir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../server"));
            Directory.CreateDirectory(outDir);
            File.WriteAllText(Path.Combine(Application.dataPath,"Trollers/Resources/Armeros.json"),
                "{\"central\":"+central+","+JsonUtility.ToJson(places).Substring(1)+"\n");
            int walls=0;
            using(var output=new BinaryWriter(File.Create(Path.Combine(outDir,"paredes.bin")))){
                void Wall(Vector3 a,Vector3 b,float min,float max){
                    foreach(float v in new[]{a.x,a.z,b.x,b.z,min,max})output.Write(Mathf.RoundToInt(v*100));
                    walls++;
                }
                foreach(var collider in city.GetComponentsInChildren<MeshCollider>()){
                    if(collider.gameObject.layer!=0||!collider.sharedMesh)continue;
                    var v=collider.sharedMesh.vertices;
                    for(int i=0;i+3<v.Length;i+=4){
                        var t=collider.transform;
                        var a=t.TransformPoint(v[i]);var b=t.TransformPoint(v[i+2]);
                        Wall(a,b,Mathf.Min(a.y,b.y),Mathf.Max(a.y,b.y));
                    }
                }
                foreach(var collider in city.GetComponentsInChildren<BoxCollider>()){
                    if(!collider.enabled||collider.gameObject.layer!=0)continue;
                    Vector3 size=collider.size*.5f;
                    Vector3 P(int j)=>collider.transform.TransformPoint(collider.center+new Vector3(j%4<2?size.x:-size.x,0,(j+1)%4<2?size.z:-size.z));
                    for(int j=0;j<4;j++)Wall(P(j),P(j+1),collider.bounds.min.y,collider.bounds.max.y);
                }
            }
            Debug.Log("[TT] Red · "+places.spots.Count+" ubicaciones · "+central+" centrales · "+walls+" segmentos");
        }
    }
}
