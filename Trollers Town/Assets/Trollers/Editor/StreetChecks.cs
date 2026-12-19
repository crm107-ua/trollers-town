using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace TT
{
    // Tests the real collider layout. No teleportation, time advancement or changes to the game.
    public static class StreetChecks
    {
        const float Radius = .36f;
        const int Mask = Physics.DefaultRaycastLayers & ~(1<<8);
        const QueryTriggerInteraction Query = QueryTriggerInteraction.Ignore;
        static readonly Vector3 Low = Vector3.up * .39f;
        static readonly Vector3 High = Vector3.up * 1.43f;
        static readonly (int a,int b)[] Trips = {
            (0,1), (1,2), (2,3), (3,0), (2,0), (0,4), (4,5), (5,0)
        };

        [MenuItem("Trollers/Pruebas/Comprobar las calles en Play")]
        public static void CheckInEditor() => Debug.Log(Run(UnityEngine.Object.FindAnyObjectByType<Friday>()));

        static bool Ground(Vector3 p) =>
            Physics.Raycast(p + Vector3.up*.29f, Vector3.down, out var hit, .42f, 1<<8, Query)
            && hit.normal.y > .7f;

        static bool Access(Vector3 p)
        {
            // Search for a clear approach to within the in-game service radius (2.38 m).
            for(int i=0;i<16;i++)
            {
                var dir = Quaternion.Euler(0, i*22.5f, 0) * Vector3.forward;
                var q = p + dir*1.65f; q.y=Town.Ground(q);
                if (Ground(q) && !Physics.CheckCapsule(q + Low, q + High, Radius, Mask, Query) &&
                    !Physics.CapsuleCast(q + Low, q + High, Radius, dir, 1.25f, Mask, Query)) return true;
            }
            return false;
        }

        static List<Vector3> Approach(Vector3[] route)
        {
            var result = new List<Vector3>();
            for(int i=0;i<route.Length;i++)
            {
                var p=route[i]; int site=Array.IndexOf(Town.Sites,p);
                if(site==2 && i>0 && route[i-1].z>p.z)
                {
                    var v=route[i-1]-p;v.y=0;
                    result.Add(p+v.normalized*5.8f);
                    result.Add(p+new Vector3(4.63f,0,2.77f));
                    result.Add(p+new Vector3(4.63f,0,-1.94f));
                }
                result.Add(site>=0 && site<=3?p+Vector3.back*1.94f:p);
            }
            return result;
        }

        public static string Run(Friday game)
        {
            if(!Application.isPlaying || !game || game.town==null)
                throw new InvalidOperationException("Abre la escena de Trollers en Play Mode.");
            Physics.SyncTransforms();
            int legs=0, samples=0, services=0;
            float total=0, night=0, tour=0;
            var report=new StringBuilder("Ibi · Cápsula de 0,72 × 1,76 m y apoyo cada 2 m. ");
            var errors=new List<string>();
            foreach(var pair in Trips)
            {
                var route=Town.Route(pair.a,pair.b);
                var way=Approach(route);
                string name=pair.a+"→"+pair.b;
                float length=0;
                for(int i=1;i<way.Count;i++)
                {
                    var p=way[i-1]; var q=way[i]; var span=q-p;
                    float distance=span.magnitude;
                    if(distance<.001f) continue;
                    length+=distance;
                    ++legs;
                    p.y=Town.Ground(p);var contact=Physics.OverlapCapsule(p+Low, p+High, Radius, Mask, Query);
                    if(contact.Length>0) errors.Add($"{name} · salida {p:F2} dentro de {contact[0].name} {contact[0].bounds}");
                    var prev=p;
                    int n=Mathf.CeilToInt(distance/2);
                    for(int j=0;j<=n;j++)
                    {
                        Vector3 checkPoint=Vector3.Lerp(p,q,(float)j/n);
                        checkPoint.y=Town.Ground(checkPoint);
                        var step=checkPoint-prev;
                        if(j>0 && Physics.CapsuleCast(prev+Low,prev+High,Radius,step.normalized,out var hit,step.magnitude,Mask,Query))
                            errors.Add($"{name} · {prev:F2} → {checkPoint:F2} · obstáculo en {hit.point:F2} · {hit.collider.name} {hit.collider.bounds}");
                        prev=checkPoint;
                        ++samples;
                        if(Ground(checkPoint)) continue;
                        errors.Add($"{name} · falta suelo en {checkPoint:F2}");
                        break;
                    }
                }
                report.Append($"{name} {length:F0} m · ");
                total+=length;
                if(pair.a<4 && pair.b==(pair.a+1)%4) night+=length;
                if(pair.a>=4 || pair.b>=4) tour+=length;
            }
            void CheckServices(List<Vector3> points, string kind)
            {
                foreach(var p in points) {
                    if(!Access(p)) errors.Add($"Acceso bloqueado · {kind} {p:F2}");
                    ++services;
                }
                for(int i=0;i<Town.Sites.Length;i++)
                {
                    int site=i;
                    if(!points.Exists(p=>(p-Town.Sites[site]).sqrMagnitude<650))
                        errors.Add($"Falta {kind} a menos de 25 m del punto {i}");
                }
                report.Append($"{points.Count} {kind} · ");
            }
            CheckServices(game.town.benches,"bancos");
            CheckServices(game.town.fountains,"fuentes");
            CheckServices(game.town.toilets,"aseos");
            report.Append($"{legs} tramos, {samples} apoyos, {services} servicios. Total ensayado {total:F0} m, viernes {night:F0} m, paseo {tour:F0} m.");
            if(errors.Count>0) throw new InvalidOperationException(report+"\n"+string.Join("\n",errors));
            return report.ToString();
        }
    }
}
