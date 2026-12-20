using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    public sealed partial class Town
    {
        // La nave de San Miguel estaba representada por un rectángulo en el
        // atrio. Sustituimos los cuatro ángulos, conservando el orden del anillo.
        // RoomBake y la física local leen exactamente estos mismos triángulos.
        void ReubicarErmitas(BakedTown art,float subida)
        {
            var antes=new[]{P(-634.92f,-147.70f),P(-640.85f,-146.79f),P(-642.35f,-156.67f),P(-636.43f,-157.58f)};
            var ahora=new[]{P(-638.82f,-146.84f),P(-656.19f,-144.54f),P(-657.75f,-156.71f),P(-640.40f,-159.11f)};
            Mesh Rehacer(Mesh src,bool muros)
            {
                if(!src||!src.isReadable)return src;
                var b=src.bounds;
                bool oeste=b.min.x< -630&&b.max.x> -687&&b.min.z< -87&&b.max.z> -161;
                bool este=muros&&b.min.x<238&&b.max.x>219&&b.min.z< -418&&b.max.z> -444;
                if(!oeste&&!este)return src;
                var v=src.vertices;
                bool cambio=false;
                for(int i=0;i<v.Length;i++){
                    var a=v[i];
                    if(oeste&&a.x> -686&&a.x< -662&&a.z> -107&&a.z< -88&&a.y>=13.52f&&a.y<26.5f){
                        v[i].y+=subida;cambio=true;
                    }else if(muros&&oeste&&a.x> -643&&a.x< -634&&a.z> -158&&a.z< -146){
                        for(int k=0;k<4;k++){
                            if((P(a.x,a.z)-antes[k]).sqrMagnitude>.0005f)continue;
                            v[i]=ahora[k]+Vector3.up*(a.y>25?58.2f:44f);
                            cambio=true;break;
                        }
                    }else if(este&&a.x>220&&a.x<237&&a.z> -443&&a.z< -418
                          &&(Abs(a.y-49.54f)<.02f||Abs(a.y-56.83f)<.02f)){
                        v[i].y=a.y>53?79.7f:64;
                        cambio=true;
                    }
                }
                if(!cambio)return src;
                var m=Object.Instantiate(src);
                m.name=src.name;m.vertices=v;m.RecalculateBounds();
                ownedMeshes.Add(m);return m;
            }
            foreach(var f in art.GetComponentsInChildren<MeshFilter>(true))
                if(f.gameObject.layer!=8)f.sharedMesh=Rehacer(f.sharedMesh,false);
            foreach(var c in art.GetComponentsInChildren<MeshCollider>(true))
                if(c.gameObject.layer==0)c.sharedMesh=Rehacer(c.sharedMesh,true);
            Physics.SyncTransforms();
        }
    }
}
