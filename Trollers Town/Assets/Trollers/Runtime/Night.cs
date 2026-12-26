using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace TT
{
    // One instance per Friday. The controller advances it only in active play.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed partial class Night
    {
        public readonly int seed;
        public int actor { get; private set; }
        public readonly string id = Guid.NewGuid().ToString("N");
        public int cash = 20;
        public int stage { get; private set; }
        public int points { get; private set; }
        public int drift { get; private set; }
        public int decree { get; private set; } = -1;
        public bool ended { get; private set; }
        public int paid { get; private set; }
        public float health = 100;
        public float minutes => (float)(seconds / 2);
        public float grace => (float)Math.Max(0, graceUntil - seconds);
        public float immune => (float)Math.Max(0, safeUntil - seconds);
        public string clock
        {
            get
            {
                int m = (1200 + (int)(seconds / 2)) % 1440;
                return $"{m / 60:00}:{m % 60:00}";
            }
        }
        // Keep sub-frame precision over the full 22 minutes, including at 120 Hz.
        double h = 20, t = 15, f = 10, b = 10, stamina = 100, mind = 100;
        static double Clamp(double x) => Math.Min(100, Math.Max(0, x));
        public float hunger { get => (float)h; set => h = Clamp(value); }
        public float thirst { get => (float)t; set => t = Clamp(value); }
        public float fatigue { get => (float)f; set => f = Clamp(value); }
        public float bladder { get => (float)b; set => b = Clamp(value); }
        public float energy { get => (float)stamina; set => stamina = Clamp(value); }
        public float sanity { get => (float)mind; set => mind = Clamp(value); }
        public int energyCap => fatigue >= 85 ? 65 : 100;

        public Action<string> message;
        public Action<int> announce;
        public readonly List<string> cards = new List<string>(3);
        public string[] choices { get; private set; } = Array.Empty<string>();
        public bool Has(string key) => cards.Contains(key);
        readonly HashSet<string> spent = new HashSet<string>();
        public bool Spent(string key) => spent.Contains(key);
        bool Use(string key) => Has(key) && spent.Add(key);
        readonly System.Random draw;
        readonly int midnight, three;
        int eventIndex, paidDrinks;
        double seconds, expires = double.PositiveInfinity, graceUntil, safeUntil;
        double nextFine, regenAfter;
        bool inViolation, winded;
        static readonly int[] Events = { 240, 360, 420, 540, 600, 645, 660 };
        const double Epsilon = 0.000001;

        public Night(int seed, int actor)
        {
            this.seed = seed;
            this.actor = Cabinet.Valid(actor) ? actor : Cabinet.Eduardo;
            draw = new System.Random(seed ^ 0x7F2018);
            var boe = new System.Random(seed ^ 0x257419);
            midnight = boe.Next(5);
            int next = boe.Next(4);
            three = next >= midnight ? next + 1 : next;
        }

        // A switch changes future actions only. The night, its cooldowns,
        // selected cards, purchases and receipt id all stay with the team.
        public bool ChangeActor(int newActor)
        {
            if (ended || !Cabinet.Valid(newActor)) return false;
            actor = newActor;
            return true;
        }

        public bool CanRun(bool heavy) => !ended && !winded && stamina > 0 && !Incapacitated && Alcohol < 85 && Hangover < 90
            && (!heavy || actor == Cabinet.Ezequiel || Has("R1"));

        public void Tick(float dt, bool running, bool moving, bool home, bool chase, bool light, bool resting)
        {
            if (ended || choices.Length > 0 || !(dt > 0)) return;
            if (health <= 0) { Close(false, false); return; }
            Advance(seconds + dt, false, running, moving, home, chase, light, resting);
        }

        public void SkipTo(int minutes)
        {
            if (!ended && minutes * 2.0 > seconds)
                Advance(minutes * 2.0, true, false, false, false, false, false, false);
        }

        // Split a long step at every event and at the exact end of a decree.
        void Advance(double target, bool skip, bool running, bool moving, bool home,
            bool chase, bool light, bool resting)
        {
            while (!ended && seconds < target)
            {
                int mark = Events[eventIndex];
                double end = Math.Min(target, Math.Min(expires, mark * 2.0));
                if (!skip) Simulate(end - seconds, running, moving, home, chase, light, resting);
                seconds = end;
                if (expires <= seconds + Epsilon)
                {
                    string name = DecreeName(decree);
                    ClearDecree();
                    message?.Invoke("Fin del decreto · " + name);
                }
                if (seconds + Epsilon < mark * 2.0) continue;
                seconds = mark * 2.0;
                eventIndex++;
                switch (mark)
                {
                    case 240: ForceDecree(midnight); break;
                    case 360: message?.Invoke("02:00 · El parque ya no es seguro."); break;
                    case 420: ForceDecree(three); break;
                    case 540: message?.Invoke("05:00 · Sirena de regreso. Vuelve a la sede antes de las 07:00."); break;
                    case 600: message?.Invoke("06:00 · Amanece. Quedan dos minutos reales para cobrar."); break;
                    case 645: message?.Invoke("06:45 · ¡Últimos 30 segundos!"); break;
                    case 660: Close(false, false); break;
                }
            }
        }

        void Simulate(double dt, bool running, bool moving, bool home, bool chase, bool light, bool resting)
        {
            ExpirePortions(seconds + dt);
            Metabolize(dt,running,moving,resting);
            if (Hangover >= 10) t = Clamp(t + dt * Hangover * .001);
            if (Hangover >= 70) f = Clamp(f + dt * .065);
            h = Increase(h, dt * 4 / 60 * (actor == Cabinet.Alejandro ? .70 : 1),
                "Hambre alta. Come para recuperar energía mejor.");
            t = Increase(t, dt * (running ? 9.5 : 5.5) / 60 * (Has("R3") ? .65 : 1)
                    * (decree == 2 ? 1.5 : 1) * (actor == Cabinet.Oltra ? .75 : 1),
                "Sed alta. Bebe de la cantimplora.");
            double exertion = running && actor == Cabinet.Juan ? .65
                : moving && !running && actor == Cabinet.Pepe ? .60 : 1;
            f = Increase(f, dt * (running ? 7 : 4) / 60 * exertion, "Cansancio alto. Busca un banco.");
            b = Increase(b, dt * 2.5 / 60, "Vejiga llena. Busca un aseo.");
            if (running)
            {
                stamina -= dt * 7.5 * (Has("C2") ? .8 : 1) * (thirst >= 85 ? 1.3 : 1)
                    * (actor == Cabinet.Martin ? .8 : 1);
                regenAfter = seconds + dt + .6;
                if (stamina <= 0) winded = true;
            }
            else
            {
                double active = Math.Max(0, seconds + dt - Math.Max(regenAfter, seconds));
                stamina += active * 14 * (Hangover >= 30 ? 1 - Hangover*.006 : 1) * (Has("C1") ? 1.25 : 1) * (hunger >= 85 ? .7 : 1)
                    * (actor == Cabinet.Ivan ? 1.25 : 1);
                if (stamina >= 12) winded = false;
            }
            stamina = Math.Min(energyCap, Math.Max(0, stamina));
            int fear = actor == Cabinet.Robles ? 1 : 2;
            mind = Clamp(mind + dt * (chase ? -fear * (blood >= 10 && blood < 55 ? .68 : 1) : home ? 4 : resting && Has("R2") ? 2 : 0));
            bool offense = (decree == 0 && moving && !home && !light) || (decree == 1 && running && !chase);
            if (!offense) { inViolation = false; return; }
            if (inViolation || seconds + dt + Epsilon < Math.Max(graceUntil, nextFine)) return;
            inViolation = true;
            nextFine = Math.Max(seconds, Math.Max(graceUntil, nextFine)) + 30;
            if (Use("E1")) message?.Invoke("Inmunidad diplomática · Sanción anulada.");
            else
            {
                message?.Invoke("Infracción · " + DecreeName(decree) + "   +10 de desfase");
                AddDrift(10);
            }
        }

        double Increase(double amount, double delta, string warning)
        {
            double after = Clamp(amount + delta);
            if (amount < 70 && after + Epsilon >= 70)
            {
                message?.Invoke("Aviso · " + warning);
                after = Math.Max(70, after);
            }
            return after;
        }

        void ClearDecree()
        {
            decree = -1;
            expires = double.PositiveInfinity;
            nextFine = graceUntil = 0;
            inViolation = false;
        }

        public void ForceDecree(int index)
        {
            if (ended) return;
            ClearDecree();
            if (index < 0 || index >= Rules.Length) return;
            decree = index;
            expires = seconds + 240;
            graceUntil = seconds + 10;
            announce?.Invoke(index);
        }

        void AddDrift(int delta)
        {
            int before = drift;
            drift = Math.Max(0, Math.Min(100, drift + delta));
            if (before < 100 && drift == 100)
                message?.Invoke("Desfase máximo · Abandona el parque y vuelve a la sede.");
        }

        public void BreakItem() { if (!ended) AddDrift(actor == Cabinet.Mico ? 2 : 5); }
        public void Hit()
        {
            if (ended || safeUntil > seconds + Epsilon) return;
            safeUntil = seconds + 4;
            if (Use("R5")) { message?.Invoke("Calma institucional · Golpe bloqueado."); return; }
            int damage = actor == Cabinet.Roberto ? 20 : 25;
            health = Math.Max(0, health - damage);
            if (health <= 0 && Use("E2"))
            {
                health = 40;
                message?.Invoke("Un último proyecto · Recuperas 40 de salud.");
            }
            else if (health <= 0) Close(false, false);
            else message?.Invoke("¡El Pato!   −" + damage + " de salud");
        }

        public void Drink() => Consume(FindSupply(Product.Water));
        public void Eat()
        {
            var item = FindSupply(Product.Sandwich);
            while (Consume(item)) { }
        }
        public void EatHome()
        {
            if (ended) return;
            h = Clamp(h - 45);
            Meal(45);
            if (actor == Cabinet.Manuel) health = Math.Min(100, health + 12);
        }
        public void Rest()
        {
            if (ended) return;
            f = Clamp(f - 35);
            debt = Math.Max(0,debt-9);
            if (actor == Cabinet.Alex) mind = Clamp(mind + 15);
        }
        public void Toilet() { if (!ended) b = 0; }
        public void Refill() { if (!ended) FindSupply(Product.Water)?.SetLeft(2); }
        public bool PayDrink()
        {
            if (ended || paidDrinks >= 3 || cash < 2) return false;
            paidDrinks++;
            cash -= 2;
            return true;
        }
        public bool BuyFood() => BuySupply(Product.Sandwich);

        public void Complete()
        {
            if (ended || stage >= 3 || choices.Length != 0) return;
            stage++;
            cash += stage == 1 ? 10 : stage == 2 ? 15 : 25;
            if (actor == Cabinet.Stivo) cash += 4;
            if (actor == Cabinet.David) supplies.Add(new Provision(Product.Sandwich));
            points += stage == 1 ? 30 : stage == 2 ? 45 : 90;
            int projectDrift = stage == 1 ? 10 : stage == 2 ? 15 : 25;
            AddDrift(projectDrift - (actor == Cabinet.Ruben ? 5 : 0));
            var pool = new List<string>(Deck.Keys);
            pool.Sort(StringComparer.Ordinal);
            pool.RemoveAll(k => Has(k) || (k == "C6" && sanity >= 100) || (k == "C3" && hunger <= 0)
                || (k == "E1" && minutes >= 420 && decree != 0 && decree != 1)
                || (stage == 3 && (k == "R4" || k == "R5")));
            choices = new string[3];
            for (int i = 0; i < choices.Length; ++i)
            {
                int weight = 0;
                foreach (string k in pool) weight += Weight(k);
                int ticket = draw.Next(weight);
                foreach (string k in pool)
                {
                    ticket -= Weight(k);
                    if (ticket < 0) { choices[i] = k; break; }
                }
                pool.Remove(choices[i]);
            }
        }

        static int Weight(string key) => key[0] == 'C' ? 6 : key[0] == 'R' ? 3 : 1;

        public void Choose(string key)
        {
            if (ended || Array.IndexOf(choices, key) < 0) return;
            cards.Add(key);
            choices = Array.Empty<string>();
            switch (key)
            {
                case "C3": h = Clamp(h - 35); break;
                case "C5": AddDrift(-15); break;
                case "C6": mind = Clamp(mind + 30); break;
            }
        }

        public int Score(bool bonus)
        {
            if (stage == 0) return 0;
            return (Has("E3") ? points * 3 / 2 : points)
                + (Has("R6") ? 15 : 0) + (bonus && stage == 3 ? 40 : 0);
        }

        public int Close(bool cashIn, bool bonus)
        {
            if (ended) return 0;
            ended = true;
            ClearDecree();
            choices = Array.Empty<string>();
            paid = cashIn && health > 0 && seconds < 1320 ? Score(bonus) : 0;
            return paid;
        }

        static readonly Dictionary<string, (string name, string text)> Deck =
            new Dictionary<string, (string, string)>
        {
            ["C1"] = ("Poleo bendecido", "Recuperas energía un 25 % más rápido."),
            ["C2"] = ("Zapatillas de viernes", "Correr cuesta un 20 % menos de energía."),
            ["C3"] = ("Merienda", "Reduces el hambre en 35 puntos."),
            ["C4"] = ("Siesta exprés", "Descansas en un banco en solo 4 s."),
            ["C5"] = ("Vuelta tranquila", "Reduces el desfase en 15 puntos."),
            ["C6"] = ("Manzanilla", "Recuperas 30 puntos de cordura."),
            ["R1"] = ("Fuerza ministerial", "Puedes correr con cargas de hasta 10 kg."),
            ["R2"] = ("Boleros eternos", "Sentado y a salvo, recuperas 2 de cordura por segundo."),
            ["R3"] = ("Trago corto", "La sed aumenta un 35 % más despacio."),
            ["R4"] = ("Suela blanda", "El Pato solo oye tus carreras a 6 m."),
            ["R5"] = ("Calma institucional", "Bloqueas el próximo golpe del Pato."),
            ["R6"] = ("Prima de regreso", "Ganas 15 puntos extra al cobrar."),
            ["E1"] = ("Inmunidad diplomática", "Se anula la próxima sanción del BOE."),
            ["E2"] = ("Un último proyecto", "Sobrevives una vez a un golpe mortal con 40 de salud."),
            ["E3"] = ("Presupuesto extraordinario", "Los puntos de los proyectos se multiplican por 1,5.")
        };
        static readonly (string name, string text)[] Rules =
        {
            ("Alumbrado obligatorio", "En la calle debes caminar con la linterna encendida. Pulsa L."),
            ("Silencio nocturno", "Solo puedes correr si te persiguen. Camina para evitar la multa."),
            ("Austeridad", "Tu sed aumenta un 50 % más rápido. Rellena la cantimplora en la fuente."),
            ("Crisis energética", "Se apagan las farolas. Pulsa L para encender la linterna."),
            ("Tregua de Tibi", "El Pato oye los ruidos a la mitad de distancia. Aprovecha para descargar.")
        };
        public static string CardName(string key) => Deck.TryGetValue(key, out var item) ? item.name : key;
        public static string CardText(string key) => Deck.TryGetValue(key, out var item) ? item.text : "";
        public static string DecreeName(int id) => id >= 0 && id < Rules.Length ? Rules[id].name : "Sin decreto";
        public static string DecreeText(int id) => id >= 0 && id < Rules.Length ? Rules[id].text : "No hay restricciones vigentes.";
    }

    [Serializable]
    public sealed class Receipt
    {
        public string id, time;
        public int seed, actor, stage, value;
    }

    [Serializable]
    public sealed class Profile
    {
        public int version = 1;
        public int prestige, best, wins;
        public List<Receipt> receipts = new List<Receipt>();
        public bool album => prestige >= 30;
        public bool green => prestige >= 100;
        public bool badge => prestige >= 200;
        [NonSerialized] public string lastError;
        [NonSerialized] string path;

        public static Profile Load() => Load(Path.Combine(Application.persistentDataPath, "viernes.json"));

        // A new profile is not written until the first successful return. Check
        // the ledger as well as the header so a truncated JSON object can't
        // silently replace the backup with a zeroed profile.
        bool Valid()
        {
            if (version != 1 || receipts == null || wins <= 0 || wins != receipts.Count) return false;
            var ids = new HashSet<string>();
            long total = 0;
            int record = 0;
            foreach (var r in receipts)
            {
                if (r == null || string.IsNullOrEmpty(r.id) || !ids.Add(r.id) ||
                    r.stage < 1 || r.stage > 3 || !Cabinet.Valid(r.actor) || r.value <= 0) return false;
                total += r.value;
                record = Math.Max(record, r.value);
            }
            return total == prestige && record == best;
        }

        // An explicit path lets editor tests use a unique temporary directory.
        public static Profile Load(string file)
        {
            string error = null;
            foreach (string candidate in new[] { file, file + ".bak" })
            {
                if (!File.Exists(candidate)) continue;
                try
                {
                    var p = JsonUtility.FromJson<Profile>(File.ReadAllText(candidate));
                    if (p == null || !p.Valid())
                        throw new InvalidDataException("Perfil ilegible.");
                    p.path = file;
                    p.lastError = error == null ? null : "Perfil recuperado de la copia de seguridad.";
                    return p;
                }
                catch (Exception ex) { error = ex.Message; }
            }
            return new Profile { path = file, lastError = error };
        }

        static void Store(string destination, string json)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // IDBFS writes are mirrored by the player. File.Replace has no
            // atomic equivalent there. Retain the independent backup file.
            File.WriteAllText(destination, json);
#else
            string temp = destination + ".tmp";
            File.WriteAllText(temp, json);
            if (File.Exists(destination)) File.Replace(temp, destination, null);
            else File.Move(temp, destination);
#endif
        }

        public void Credit(Night n, int value)
        {
            if (!n.ended || value <= 0 || n.paid != value || receipts.Exists(r => r.id == n.id)) return;
            receipts.Add(new Receipt { id = n.id, seed = n.seed, time = n.clock, actor = n.actor, stage = n.stage, value = value });
            prestige += value;
            wins++;
            best = Math.Max(best, value);
            try
            {
                if (path == null) path = Path.Combine(Application.persistentDataPath, "viernes.json");
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                string json = JsonUtility.ToJson(this, true);
                Store(path, json);
                Store(path + ".bak", json);
                lastError = null;
            }
            catch (Exception ex) { lastError = "Error al guardar el perfil · " + ex.Message; }
        }
    }
}
