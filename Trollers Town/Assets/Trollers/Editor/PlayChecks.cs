using UnityEngine;
using UnityEditor;
using System;
namespace TT
{
    public static class PlayChecks
    {
        [MenuItem("Trollers/Pruebas/Recorrido completo en Play")]
        public static void CheckInEditor()=>Debug.Log(Run());
        public static string Run()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("Requiere Play Mode.");
            var g=UnityEngine.Object.FindAnyObjectByType<Friday>();
            if(!g)throw new InvalidOperationException("Abre Viernes.");
            string log="";
            try{
                g.StartRun(2712,0);
                log=StreetChecks.Run(g)+"\n";
                for(int actor=0;actor<3;actor++)log+=Cargo.Verify(g,23193+actor,actor)+"\n";
                g.StartRun(1122,1);
                var site=Friday.Points[3];
                g.Warp(site+new Vector3(0,.05f,-5),180);
                Physics.SyncTransforms();
                g.shadows.Double(true);
                if(!g.shadows.seen)throw new Exception("Falta Suplente.");
                g.lamp.enabled=true;
                for(int i=0;i<122;i++)g.shadows.Tick(1/60f);
                if(g.shadows.seen || g.n.sanity!=100)throw new Exception("A08 El haz no disipa la aparición.");
                g.lamp.enabled=false;g.shadows.Double(true);
                g.Warp(site+new Vector3(0,.05f,-12.1f),180);
                for(int i=0;i<80;i++)g.shadows.Tick(.02f);
                if(g.shadows.seen || g.n.sanity!=80)throw new Exception("A09 El contacto no se limita a una vez.");
                g.n.Complete();g.n.Choose(g.n.choices[0]);g.n.SkipTo(360);g.Resume();
                g.Warp(g.shadows.duck+Vector3.left*5);
                Physics.SyncTransforms();
                for(int i=0;i<162;i++)g.shadows.Tick(.02f);
                if(!g.shadows.chasing)throw new Exception("El Pato no persigue.");
                g.Warp(site+Vector3.left*25);
                for(int i=0;i<256;i++)g.shadows.Tick(.02f);
                if(g.shadows.chasing)throw new Exception("A10 El Pato no vuelve al agua.");
                g.StartRun(2712,2);
                if(g.shadows.chasing || g.shadows.seen || g.n.cards.Count>0 || g.n.decree!=-1 || g.n.drift!=0)
                    throw new Exception("A15 Reinicio incompleto.");
                return log+"A08, A09, A10, A15 correctas. Sin cambios en el perfil.";
            }
            finally{g.Title();}
        }
    }
}
