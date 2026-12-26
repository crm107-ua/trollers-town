using System;
using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    public enum Offence { Wrapper, Can, Bottle, Vomit, Urination, BrokenGlass, HitPerson, Damage }
    public enum Seriousness { Minor, Moderate, Serious }
    public enum Packaging { Paper, Can, Glass, Cup, Cardboard, Bag, Flask }
    [Flags] public enum ObjectAction { Store=1, Drop=2, Throw=4, Consume=8, Dispose=16 }

    public sealed partial class Provision
    {
        public Packaging Material => recipe.id switch {
            Product.Water => Packaging.Flask,
            Product.Cola or Product.Beer or Product.Monster or Product.Radler => Packaging.Can,
            Product.Wine or Product.LargeBeer => Packaging.Glass,
            Product.Coffee or Product.Shot or Product.Mix or Product.SummerWine or Product.Cazalla => Packaging.Cup,
            Product.Pizza or Product.Gum => Packaging.Cardboard,
            Product.Chips or Product.Chocolate => Packaging.Bag,
            _ => Packaging.Paper
        };
        public bool Waste => Empty && Material!=Packaging.Flask;
        public ObjectAction Actions => ObjectAction.Store | ObjectAction.Drop | ObjectAction.Throw |
            (Waste ? ObjectAction.Dispose : Empty ? 0 : ObjectAction.Consume);
        public string Residue => recipe.id switch {
            Product.Pizza=>"Caja de pizza", Product.Gum=>"Paquete de chicles",
            Product.Chips=>"Bolsa de patatas", Product.Chocolate=>"Envoltorio",
            _=>Material switch {
                Packaging.Glass=>"Botella vacía",Packaging.Can=>"Lata vacía",Packaging.Cup=>"Vaso vacío",
                Packaging.Flask=>"Cantimplora vacía", _=>"Papel de aluminio"
            }
        };
        internal Incident litter;
    }

    public sealed class Incident
    {
        public readonly Offence type;
        public readonly int actor, minute, witnesses, heard;
        public readonly Vector3 position;
        public readonly float radius;
        public readonly string night;
        public bool Collected {get;internal set;}
        public Seriousness Severity => type>=Offence.HitPerson?Seriousness.Serious:
            type>=Offence.Urination?Seriousness.Moderate:Seriousness.Minor;
        public int ReferenceFine => type switch {
            Offence.Wrapper=>5, Offence.Urination=>25, Offence.BrokenGlass=>20,
            Offence.HitPerson=>50, Offence.Damage=>75, _=>10
        };
        public string Title => type switch {
            Offence.Wrapper=>"Tirar un envase",Offence.Can=>"Tirar una lata",Offence.Bottle=>"Tirar una botella",
            Offence.Vomit=>"Vomitar en público",Offence.Urination=>"Mear en la calle",
            Offence.BrokenGlass=>"Romper una botella",Offence.HitPerson=>"Impacto a un peatón",_=>"Daños al mobiliario"
        };
        public float Attention => witnesses==0?0:Severity==Seriousness.Serious?24:Severity==Seriousness.Moderate?12:5;
        internal Incident(Night n,Offence kind,Vector3 at,float noise,int seen,int listeners,int responsible)
        {
            type=kind;position=at;radius=noise;witnesses=seen;heard=listeners;actor=responsible;
            minute=(1200+(int)n.minutes)%1440;night=n.id;
        }
    }

    // Evidencias para la policía futura. No hay transacciones ni sanciones en este registro.
    public sealed class StreetRecord
    {
        readonly List<Incident> events=new List<Incident>(100);
        public IReadOnlyList<Incident> History=>events;
        public event Action<Incident> Reported;
        public event Action<Incident> Cleaned;
        public event Action<Vector3,float> Noise;
        public float Suspicion {get;private set;}
        public int Seen {get;private set;}
        public int Picked {get;private set;}
        public int Disposed {get;internal set;}
        public int Generated {get;internal set;}
        public string State => Suspicion>=80?"Alborotador":Suspicion>=60?"Problemático":
            Suspicion>=40?"Sospechoso":Suspicion>=20?"Llamando la atención":"Desapercibido";
        float grace;
        internal void Emit(Vector3 p,float radius)=>Noise?.Invoke(p,radius);
        internal Incident Record(Night n,Offence type,Vector3 p,float radius,int seen,int heard,int actor)
        {
            var entry=new Incident(n,type,p,radius,seen,heard,actor);
            if(events.Count==100)events.RemoveAt(0);
            events.Add(entry);
            if(seen>0){Seen++;Suspicion=Mathf.Min(100,Suspicion+entry.Attention);grace=12;}
            Reported?.Invoke(entry);
            return entry;
        }
        internal void Recover(Provision item)
        {
            var entry=item.litter;
            if(entry==null || entry.Collected)return;
            item.litter=null;entry.Collected=true;Picked++;
            Suspicion=Mathf.Max(0,Suspicion-entry.Attention*.5f);
            Cleaned?.Invoke(entry);
        }
        internal void Tick(float dt)
        {
            float quiet=Mathf.Max(0,dt-grace);
            grace=Mathf.Max(0,grace-dt);
            Suspicion=Mathf.Max(0,Suspicion-quiet*.35f);
        }
    }
}
