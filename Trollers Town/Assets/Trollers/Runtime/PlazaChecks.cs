#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEditor;

namespace TT
{
    public sealed partial class Friday
    {
        [MenuItem("Trollers/Pruebas/Plaza, clima y combate en Play")]
        public static void CheckPlaza()=>Debug.Log(VerifyPlaza());

        public static string VerifyPlaza()
        {
            var game=FindAnyObjectByType<Friday>();
            if(!Application.isPlaying||!game||game.n!=null||game.mode!=ScreenMode.Title)
                throw new InvalidOperationException("Empieza en la portada de Viernes en Play.");
            var weather=game.weatherChoice;
            var light=game.lightChoice;
            try{return game.CheckSquare();}
            finally{
                game.SetWeather(weather);
                game.SetLight(light);
                game.Title();
            }
        }

        string CheckSquare()
        {
            void Require(bool good,string message){
                if(!good)throw new InvalidOperationException("Plaza · "+message);
            }
            StartRun(2712,role,true,true);
            for(int j=0;j<110;j++)gente.Tick(1/60f);
            int count=gente.Count;
            Require(count>0,"Sin vecinos");
            var crowd=run.Find("Vecindario");
            var first=crowd.GetChild(0);
            var position=first.position;
            gente.Alert(position,32);
            for(int j=0;j<100;j++)gente.Tick(1/60f);
            Require((first.position-position).sqrMagnitude>.002f,"Falta de movimiento");
            var clock=n.minutes;
            void Simulate(int weather,int light,int frames){
                SetWeather(weather);SetLight(light);
                for(int j=0;j<frames;j++){
                    float minutes=0;
                    WeatherStep(1/30f,ref minutes,out _,out _,out _,out _);
                }
            }
            Simulate(4,2,130);
            Require(rain>.9f&&soak>.9f,"Aguacero");
            Simulate(1,4,1020);
            Require(rain<.01f&&soak<.01f&&clock==n.minutes,"Secado o reloj");
            int receipts=profile.wins;
            foreach(bool effects in new[]{false,true}){
                StartEncounter(effects);
                var e=encounter;
                var eye=player.position+Vector3.up*1.46f;
                var enemies=(Rival[])e.group.Clone();
                Array.Sort(enemies,(a,b)=>(a.model.root.position-eye).sqrMagnitude.CompareTo((b.model.root.position-eye).sqrMagnitude));
                // Interpose a wall, then repeat the same shot with a clear line.
                Vector3 target=enemies[0].model.head.position;
                var barrier=new GameObject("Obstáculo de prueba");
                barrier.transform.position=(eye+target)*.5f;
                var box=barrier.AddComponent<BoxCollider>();
                try{
                    Physics.SyncTransforms();
                    Strike(new Ray(eye,target-eye),true);
                    Require(e.hits==0,"Oclusión");
                }finally{box.enabled=false;Destroy(barrier);Physics.SyncTransforms();}
                foreach(var enemy in enemies){
                    Strike(new Ray(eye,enemy.model.head.position-eye),true);
                    Require(enemy.hp<=0&&(enemy.model.Part(0)==null)==effects,"Impacto y preferencia gráfica");
                }
                Require(e.Done&&e.hits==3&&profile.wins==receipts,"Fin de combate");
                for(int j=0;j<44;j++)foreach(var enemy in enemies)RivalStep(enemy,1/60f);
                Require(enemies[0].fall==1,"Caída");
            }
            return "OK plaza · "+count+" peatones · lluvia, secado y reloj · oclusión, 2 encuentros y 6 impactos · sin cobro";
        }
    }
}
#endif
