using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
namespace TT
{
    public sealed partial class Friday
    {
        readonly List<Vector3> nodes=new List<Vector3>(),path=new List<Vector3>();
        readonly List<(int a,int b)> edges=new List<(int,int)>();
        float[,] distance;
        int[,] via;
        int mapTab;
        float range;
        Vector3 nextTurn;
        string Goal=>walk?(walkStep>=3?"Paseo completado · Esc para salir":"Paseo  "+(walkStep+1)+"/3 · "+Places[Tour[walkStep]]):back?"Vuelve para cobrar en la mesa de la sede":cargo.Goal;
        Vector3 Target=>walk?Points[Tour[Mathf.Min(2,walkStep)]]:back?Points[0]:cargo.Target;
        int Index(Vector3 at){
            int i=nodes.IndexOf(at);
            if(i<0){i=nodes.Count;nodes.Add(at);}
            return i;
        }
        void BuildNetwork()
        {
            foreach(var pair in new[]{(0,1),(1,2),(2,3),(3,0),(2,0),(0,4),(4,5),(5,0)}){
                var way=Town.Route(pair.Item1,pair.Item2);
                for(int i=1;i<way.Length;i++){
                    int a=Index(way[i-1]),b=Index(way[i]);
                    if(!edges.Contains((a,b)) && !edges.Contains((b,a)))edges.Add((a,b));
                }
            }
            int size=nodes.Count;distance=new float[size,size];via=new int[size,size];
            for(int i=0;i<size;i++)for(int j=0;j<size;j++){distance[i,j]=i==j?0:1e6f;via[i,j]=j;}
            foreach(var e in edges)distance[e.a,e.b]=distance[e.b,e.a]=Vector3.Distance(nodes[e.a],nodes[e.b]);
            for(int k=0;k<size;k++)for(int i=0;i<size;i++)for(int j=0;j<size;j++){
                float cost=distance[i,k]+distance[k,j];
                if(cost<distance[i,j]){distance[i,j]=cost;via[i,j]=via[i,k];}
            }
        }
        (int a,int b,Vector3 p) Segment(Vector3 q)
        {
            float best=float.MaxValue; (int,int,Vector3) result=default;
            foreach(var e in edges){
                Vector3 u=nodes[e.a],v=nodes[e.b]-u;
                var p=u+v*Mathf.Clamp01(Vector3.Dot(q-u,v)/v.sqrMagnitude);
                float d=(q-p).sqrMagnitude;
                if(d<best){best=d;result=(e.a,e.b,p);}
            }
            return result;
        }
        void UpdateRoute()
        {
            var p=player.position;var end=Target;end.y=Town.Ground(end);
            var a=Segment(p);var b=Segment(end);
            path.Clear();path.Add(p);
            if(Vector3.Distance(p,end)>12){
                if((p-a.p).magnitude>6)path.Add(a.p);
                if(a.a!=b.a || a.b!=b.b){
                    float cost=1e7f;int x=0,y=0;
                    for(int i=0;i<2;i++)for(int j=0;j<2;j++){
                        int u=i==0?a.a:a.b,v=j==0?b.a:b.b;
                        float length=distance[u,v]+Vector3.Distance(a.p,nodes[u])+Vector3.Distance(b.p,nodes[v]);
                        if(length<cost){x=u;y=v;cost=length;}
                    }
                    path.Add(nodes[x]);
                    for(int i=0;x!=y && i<nodes.Count;i++){x=via[x,y];path.Add(nodes[x]);}
                }
                if(Vector3.Distance(b.p,end)>6)path.Add(b.p);
            }
            path.Add(end);
            nextTurn=end;range=0;
            for(int i=path.Count-1;i>0;i--){
                if(Vector3.Distance(p,path[i])>3.5f)nextTurn=path[i];
                range+=Vector3.Distance(path[i],path[i-1]);
            }
        }
        bool Nearby(List<Vector3> locations){
            foreach(var p in locations) if((player.position-p).sqrMagnitude<5.7f)return true;
            return false;
        }
        void Care(float dt,bool moving)
        {
            busy=false;prompt="";
            string action=""; float duration=0;
            if(walk)return;
            bool table=player.position.sqrMagnitude<2.8f*2.8f;
            bool market=(player.position-Points[2]).sqrMagnitude<20;
            if(table)prompt="E   Cerrar el viernes     H   Comer gratis     G   Rellenar";
            if(market && Down(Key.B)){
                Say(n.BuyFood()?"Bocadillo guardado  ·  −3 €":"Necesitas 3 € además del dinero para las bebidas.");Sound("coin");
            }
            if(Held(Key.Q) && n.drinks>0){action="Beber";duration=2;}
            else if(Held(Key.C) && n.food>0){action="Comer";duration=2;}
            else if(table && Held(Key.H)){action="Cena";duration=6;}
            else if(table && Held(Key.G)){action="Agua";duration=3;}
            else if(table && Down(Key.E)){SetMode(ScreenMode.Close);return;}
            else if(Nearby(town.benches)){action="Banco";duration=n.Has("C4")?4:8;prompt=cargo.Heavy?"Suelta la carga pesada para sentarte":"Mantén E   Descansar en el banco  ·  "+duration+" s";}
            else if(Nearby(town.fountains)){action="Agua";duration=3;prompt="Mantén E   Rellenar cantimplora  ·  3 s";}
            else if(Nearby(town.toilets)){action="Aseo";duration=4;prompt="Mantén E   Usar aseo  ·  4 s";}
            if(Down(Key.Q) && n.drinks==0)Say("Cantimplora vacía. Busca una fuente.");
            if(Down(Key.C) && n.food==0)Say("No te quedan bocadillos. En las máquinas, pulsa B para comprar.");
            if(service!=action){serviceTime=0;service=action;}
            if(moving || action=="" || (action=="Banco" && cargo.Heavy) ||
                (action!="Beber" && action!="Comer" && action!="Cena" && !(action=="Agua" && table) && !Held(Key.E))){
                serviceTime=0;return;
            }
            busy=true;
            serviceTime+=dt/duration;
            prompt=action+"   ·   "+Mathf.Max(0,Mathf.CeilToInt((1-serviceTime)*duration))+" s   ·   Suelta para cancelar";
            if(serviceTime<1)return;
            if(serviceTime-dt/duration>=1)return;
            Sound(action=="Agua"||action=="Beber"?"water":"zip");
            switch(action){
                case "Banco":n.Rest();Say("Descanso completo  ·  −35 de cansancio");break;
                case "Aseo":n.Toilet();Say("Ya puedes seguir.");break;
                case "Agua":n.Refill();Say("Cantimplora llena  ·  2 tragos");break;
                case "Beber":n.Drink();Say("Un trago  ·  −35 de sed");break;
                case "Comer":n.Eat();Say("Bocadillo  ·  −45 de hambre");break;
                case "Cena":n.EatHome();Say("Cena en la sede  ·  −45 de hambre");break;
            }
        }
#if UNITY_EDITOR
        void DebugControls(){
            if(!Held(Key.LeftAlt) && !Held(Key.RightAlt))return;
            for(int i=0;i<6;i++)if(Down((Key)((int)Key.F1+i)))Warp(Points[i]+new Vector3(0,.1f,-4));
            if(walk)return;
            if(Down(Key.F7)){started=true;n.SkipTo(Mathf.Min(660,(int)n.minutes+60));}
            if(Down(Key.F8))shadows.Double(true);
            if(Down(Key.F9)){started=true;n.ForceDecree((n.decree+1)%5);}
        }
#endif
    }
}
