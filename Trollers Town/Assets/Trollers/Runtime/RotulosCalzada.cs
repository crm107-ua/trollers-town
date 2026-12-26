using UnityEngine;
using System.Collections.Generic;

namespace TT
{
    public sealed partial class Town
    {
        // Centros de las parejas de textos de GeoIbi.Nameplate en el área revisada.
        // Las placas de fachada y los rótulos interactivos tienen otro soporte.
        static readonly Vector2[] rotulosCalzada={
            new(-12.685f,28.065f),new(7.365f,-164.920f),new(17.270f,-24.245f),
            new(4.750f,-120.300f),new(22.995f,197.005f),new(-79.045f,70.275f),
            new(-67.470f,70.620f),new(-24.800f,129.080f),new(32.585f,225.315f),
            new(-68.850f,72.820f),new(-19.535f,160.265f),new(-49.720f,15.040f),
            new(-91.180f,50.535f),new(-33.725f,-32.940f),new(35.680f,180.360f),
            new(-632.255f,438.080f),new(-81.810f,28.980f),new(277.695f,-145.290f),
            new(-44.075f,-4.900f),new(115.735f,284.510f),new(45.970f,174.920f),
            new(80.195f,-6.075f),new(120.740f,-43.655f),new(66.465f,350.390f),
            new(32.685f,376.830f),new(-343.655f,-92.075f),new(-278.755f,-2.365f),
            new(-72.680f,-191.835f),new(89.850f,-4.280f),new(85.605f,3.390f),
            new(72.865f,57.805f),new(-75.125f,455.770f),new(220.500f,-160.125f),
            new(200.745f,-108.860f),new(302.315f,-210.020f),new(-287.580f,1.270f),
            new(229.045f,232.730f),new(271.715f,-139.040f),new(322.675f,-81.720f),
            new(288.495f,-144.950f),new(331.540f,-122.505f),new(344.900f,-282.345f),
            new(391.510f,-120.185f),new(355.355f,143.580f),new(393.010f,-9.320f),
            new(418.950f,101.475f),new(580.440f,-137.280f),new(567.965f,-0.820f),
            new(664.580f,-67.020f),new(697.585f,-90.035f),
        };

        // Obstáculos generados en calzada y columnas sin correspondencia en las vistas.
        // Confirmar el tipo y el pie de cada pieza antes de tocar su colisión.
        static readonly (int tipo,Vector2 pie)[] invasiones={
            // Mossèn Guillem, de la Palla al cruce de Conill.
            (1,new(-18.31f,14.16f)),(1,new(-48.04f,10.11f)),(7,new(-55.60f,8.41f)),
            // Juan Carlos I, paso junto al 79 y cruce frente a Rojas (junio de 2025).
            (1,new(52.96f,342.48f)),(1,new(215.69f,-162.13f)),
            (1,new(9.59f,-161.58f)),(1,new(325.19f,-61.64f)),
            (2,new(-367.56f,523.41f)),(0,new(-139.17f,484.27f)),
            (0,new(191.65f,254.5f)),(0,new(-627.57f,452.65f)),(0,new(-30.26f,-164.87f)),
            (0,new(-602.65f,452.29f)),(0,new(41.67f,179.24f)),(0,new(66.49f,327.27f)),
            (0,new(104f,310.02f)),(0,new(-81.65f,439.22f)),(0,new(-154.73f,502.43f)),
            (0,new(110.94f,295.21f)),(0,new(32.76f,370.74f)),(0,new(417.92f,92.43f)),
            (0,new(288.32f,181.19f)),(0,new(-126.06f,-14.73f)),(0,new(-281.29f,-5.45f)),
            (0,new(-1.09f,385.45f)),(0,new(-105.56f,-49.53f)),(0,new(170.34f,251.19f)),
            (0,new(161.96f,257.38f)),(0,new(-154.01f,507.95f)),(0,new(-174.25f,508.66f)),
            (0,new(346.95f,-306.1f)),(0,new(-312.1f,9.42f)),(0,new(-315.26f,10.88f)),
            (0,new(-165.77f,517.2f)),(0,new(-186.33f,529.01f)),(0,new(348.72f,133.42f)),
            (0,new(351.66f,131.56f)),(0,new(515.07f,18.97f)),(1,new(32.79f,352.7f)),
            (1,new(-118.92f,464.52f)),(1,new(27.6f,372.84f)),(1,new(167.58f,257.55f)),
            (1,new(-156.12f,-73.54f)),(1,new(-181.99f,20.41f)),(1,new(165.97f,261.31f)),
            (1,new(218.72f,216.04f)),(1,new(349.97f,122.57f)),(1,new(343f,-289.12f)),
            (1,new(523.81f,19.08f)),(1,new(697.7f,-103.29f)),(7,new(-451.65f,503.43f)),
            (7,new(37.57f,350.33f)),(7,new(-97.85f,-34.96f)),(7,new(-422.32f,510.59f)),
            (7,new(695.88f,-95.88f)),(8,new(-610.6f,460.72f)),
        };

        void DespejarCalzadas(BakedTown art)
        {
            LesHortes.MoverPies(art,ownedMeshes,"Església",new Bounds(new Vector3(88,10,-191),new Vector3(15,80,15)),
                new (float,float,float,float)[]{(88.79f,-190.78f,87,-194)},buscarTrasPiezasDesconocidas:true);
            LesHortes.MoverPies(art,ownedMeshes,"Isleta",new Bounds(new Vector3(51,5,342),new Vector3(15,80,15)),
                new (float,float,float,float)[]{(50.04f,340.25f,51.36f,341.74f)},buscarTrasPiezasDesconocidas:true);
            LesHortes.MoverPies(art,ownedMeshes,"Sorozábal",new Bounds(new Vector3(-328,0,-62),new Vector3(20,90,20)),
                new (float,float,float,float)[]{(-328.03f,-61.57f,-325,-65)},buscarTrasPiezasDesconocidas:true);
            var fuera=new HashSet<int>();
            var retirados=new HashSet<int>();
            int Buscar(Vector3 p,int tipo,float radio){
                for(int i=0;i<invasiones.Length;i++){
                    var inv=invasiones[i];
                    if(inv.tipo==tipo&&(inv.pie-new Vector2(p.x,p.z)).sqrMagnitude<radio*radio)return i;
                }
                return -1;
            }
            // Primero las piezas opacas. Solo retirar la luz si se retiró su columna.
            int apoyos=0;
            var filtros=art.GetComponentsInChildren<MeshFilter>(true);
            for(int id=0;id<=1;id++)foreach(var filtro in filtros){
                var src=filtro.sharedMesh;
                if(!src||!src.isReadable||filtro.gameObject.layer==8||!src.name.EndsWith(id==0?"[0]":"[1]"))continue;
                var b=src.bounds;
                bool Dentro(Vector2 p)=>p.x>=b.min.x-1&&p.x<=b.max.x+1&&p.y>=b.min.z-1&&p.y<=b.max.z+1;
                bool asentar=id==0&&b.min.x<760&&b.max.x> -760&&b.min.z<580&&b.max.z> -750;
                if(!asentar&&!System.Array.Exists(rotulosCalzada,Dentro)&&!System.Array.Exists(invasiones,e=>Dentro(e.pie)))continue;
                var uv=src.uv;
                if(uv.Length!=src.vertexCount||System.Array.Exists(uv,p=>p.y>=.5f))continue;
                var v=src.vertices;
                bool cambio=false;
                int Tono(int k)=>(int)(uv[k].x*8)+8*(int)(uv[k].y*16);
                for(int i=0;i+24<=v.Length;i+=4){
                    int n=CotaCasco.Pieza(id,v,uv,i,out var pie);
                    // Algunos lotes conservan el tablero sin el pie. Su centro
                    // se obtiene de las esquinas opuestas de la caja del fondo.
                    if(id==0&&i+72<=v.Length&&Tono(i)==15&&Tono(i+24)==28&&Tono(i+48)==28){
                        pie=(v[i]+v[i+6])*.5f;
                        var p=new Vector2(pie.x,pie.z);
                        int j=System.Array.FindIndex(rotulosCalzada,q=>(q-p).sqrMagnitude<.0004f);
                        if(j<0)continue;
                        retirados.Add(j);n=72;
                    }else if(id==0&&i+96<=v.Length&&Tono(i)==25&&Tono(i+24)==15&&Tono(i+48)==28&&Tono(i+72)==28){
                        pie=(v[i]+v[i+6])*.5f;
                        var p=new Vector2(pie.x,pie.z);
                        int j=System.Array.FindIndex(rotulosCalzada,q=>(q-p).sqrMagnitude<.0004f);
                        if(j<0)continue;
                        retirados.Add(j);n=96;
                    }else{
                        if(n==0||i+n>v.Length)continue;
                        int tipo=n==336&&Tono(i)==25?2:n==168||id==1&&Tono(i)==42?1:n==192?7:n==240?8:Tono(i)==20&&(n==280||n==336)?0:-1;
                        if(tipo<0)continue;
                        int j=Buscar(pie,tipo,id==0?.03f:.95f);
                        if(j<0){
                            if(!asentar||Mathf.Abs(pie.x)>760||pie.z< -750||pie.z>580)continue;
                            if(tipo==0&&Tono(i+64)!=39)continue;
                            // Ajustar solo los vértices inferiores después de las
                            // recolocaciones. No inclinar el banco ni el fuste.
                            bool ajustado=false;
                            void Apoyar(int inicio,int cantidad){
                                float baseY=v[inicio].y;
                                for(int k=inicio;k<inicio+cantidad;k++){
                                    if(Mathf.Abs(v[k].y-baseY)>.001f)continue;
                                    float suelo=Ground(v[k]);
                                    float aire=v[k].y-suelo;
                                    if(aire<=.012f||aire>.45f)continue;
                                    v[k].y=suelo-.006f;
                                    ajustado=true;
                                }
                            }
                            if(tipo==0)Apoyar(i,64);
                            if(tipo==1)Apoyar(i,48);
                            if(tipo==2){Apoyar(i,24);Apoyar(i+72,24);}
                            if(tipo==7)Apoyar(i,64);
                            if(tipo==8){Apoyar(i,24);Apoyar(i+48,24);}
                            if(ajustado){apoyos++;cambio=true;}
                            i+=n-4;
                            continue;
                        }
                        if(id==1&&!fuera.Contains(j))continue;
                        fuera.Add(j);
                    }
                    for(int k=i;k<i+n;k++)v[k]=pie;
                    cambio=true;i+=n-4;
                }
                if(!cambio)continue;
                var copia=Object.Instantiate(src);
                copia.name=src.name;copia.vertices=v;copia.RecalculateBounds();
                ownedMeshes.Add(copia);filtro.sharedMesh=copia;
            }
            foreach(var caja in art.GetComponentsInChildren<BoxCollider>(true)){
                foreach(int i in fuera){
                    var p=caja.transform.position;
                    if((invasiones[i].pie-new Vector2(p.x,p.z)).sqrMagnitude<.0009f)caja.enabled=false;
                }
            }
            art.trees=System.Array.FindAll(art.trees,p=>!fuera.Contains(Buscar(p,0,.03f)));
            art.benches=System.Array.FindAll(art.benches,p=>!fuera.Contains(Buscar(p,2,.03f)));
            art.lamps=System.Array.FindAll(art.lamps,p=>!fuera.Contains(Buscar(p,1,.95f)));
            foreach(var cartel in art.signs)if(cartel){
                var p=cartel.transform.position;
                foreach(var centro in rotulosCalzada)
                    if((centro-new Vector2(p.x,p.z)).sqrMagnitude<.01f){cartel.text="";break;}
            }
            Debug.Log($"[TT] Calzadas · {retirados.Count}/{rotulosCalzada.Length} carteles y {fuera.Count}/{invasiones.Length} obstáculos retirados · {apoyos} bases ajustadas");
        }
    }
}
