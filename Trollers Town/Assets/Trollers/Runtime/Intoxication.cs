using System;

namespace TT
{
    // Unidades de juego. Paso fijo independiente del refresco y del generador de la noche.
    public sealed partial class Night
    {
        double dose, blood, debt, peak, upset, balance = 100, coat, remainder, reliefTime;
        double vomitTime, fallenTime, blackoutTime, fallCooldown, queasyCooldown;
        bool passedOut;
        public float Alcohol => (float)blood;
        public float Pending => (float)dose;
        public float Nausea => (float)upset;
        public float Balance => (float)balance;
        public float Hangover => (float)Math.Max(0, debt - blood * .64 - reliefTime);
        public float Blackout => (float)blackoutTime;
        public float Fallen => (float)fallenTime;
        public float Vomiting => (float)vomitTime;
        public bool Incapacitated => blackoutTime > 0 || fallenTime > 0 || vomitTime > 0;
        public bool CanVomit => !ended && !Incapacitated && queasyCooldown <= 0 && (dose >= 1 || upset >= 15);
        public float Impairment => (float)Math.Max(0,(blood-35)/65);
        public string AlcoholState => blood >= 95 ? "Riesgo de desmayo" : blood >= 85 ? "Al límite" :
            blood >= 70 ? "Perjudicado" : blood >= 55 ? "Muy borracho" : blood >= 40 ? "Borracho" :
            blood >= 25 ? "Alegre" : blood >= 10 ? "Contentillo" : "Sobrio";
        public string HangoverState => Hangover >= 90 ? "No vuelvo a beber" : Hangover >= 70 ? "Hecho mierda" :
            Hangover >= 50 ? "Resacón" : Hangover >= 30 ? "Dolor de cabeza" : Hangover >= 10 ? "Mal cuerpo" : "Normal";

        void Meal(double amount)
        {
            coat = Math.Min(50, coat + amount);
            debt = Math.Max(0, debt - amount * .15);
        }

        void Digest(Recipe r, double share)
        {
            dose += r.alcohol * share;
            if (r.hunger < 0) Meal(-r.hunger * share);
            if (r.id == Product.Water) debt = Math.Max(0, debt - 12 * share);
            if (r.id == Product.Coffee || r.id == Product.Monster)
                reliefTime = Math.Min(12, reliefTime + 10 * share);
        }

        public bool Vomit()
        {
            if (!CanVomit) return false;
            dose *= .55;
            upset = Math.Max(0, upset - 58);
            debt = Clamp(debt + 7);
            t = Clamp(t + 11); h = Clamp(h + 7);
            vomitTime = 2.2; queasyCooldown = 32;
            return true;
        }

        internal void LoseBalance(float turn)
        {
            if (blood >= 55 && fallCooldown <= 0 && !Incapacitated)
                balance = Math.Max(0,balance - turn * Impairment * .19);
        }

        internal void Metabolize(double dt, bool running, bool moving, bool resting)
        {
            if (dose + blood + debt + upset + coat + reliefTime <= 0 && !Incapacitated && balance >= 100 && queasyCooldown <= 0) return;
            remainder += dt;
            while (remainder + Epsilon >= .1)
            {
                remainder -= .1;
                coat = Math.Max(0,coat-.05);
                reliefTime = Math.Max(0,reliefTime-.04);
                vomitTime = Math.Max(0,vomitTime-.1);
                fallenTime = Math.Max(0,fallenTime-.1);
                fallCooldown = Math.Max(0,fallCooldown-.1);
                queasyCooldown = Math.Max(0,queasyCooldown-.1);
                bool asleep = blackoutTime > 0;
                blackoutTime = Math.Max(0,blackoutTime-.1);
                double portion = Math.Min(dose, (.15+h*.0015)/(1+coat*.035));
                dose -= portion;
                double before = blood;
                blood = Clamp(blood + portion - .024);
                peak = Math.Max(peak,blood);
                debt = Clamp(debt + portion * (.45 + peak*.003 + (h+t+f)*.0009));
                if (blood < before || blood == 0)
                    debt = Math.Max(0, debt - (resting ? .055 : .012));
                if (blood == 0 && debt == 0) peak = 0;
                if (blood < 65) passedOut = false;
                if (blood >= 95 && !passedOut)
                {
                    passedOut = true;
                    blackoutTime = 4;
                    vomitTime = fallenTime = 0;
                    debt = Clamp(debt + 14);
                    balance = 0;
                }
                if (asleep && blackoutTime == 0)
                {
                    blood = Math.Min(62,blood);
                    balance = 50;
                    message?.Invoke("Te has desmayado. Descansa y busca agua.");
                }
                if (blackoutTime > 0) continue;
                double nauseaRate = blood >= 65 ? (blood-60)*.15 : Hangover >= 90 ? 1.65 : Hangover >= 50 ? .42 : -1.6;
                if (queasyCooldown > 0 || (Hangover < 90 && blood < 65 && upset >= 52)) nauseaRate = Math.Min(0,nauseaRate);
                double previous = upset;
                upset = Clamp(upset + .1*nauseaRate);
                if (previous < 45 && upset >= 45) message?.Invoke("Náuseas. Mantén X para vomitar o consulta Efectos.");
                if (upset >= 90) Vomit();
                if (Incapacitated) continue;
                double strain = blood >= 55 && moving ? (running ? 42 : 6) * Impairment * (1+f*.006) : 0;
                balance = Clamp(balance + .1*(strain>0 ? -strain : 14));
                if (balance == 0 && fallCooldown == 0)
                {
                    fallenTime = 1.65; fallCooldown = 6; balance = 58;
                    message?.Invoke("Has perdido el equilibrio.");
                }
            }
        }
    }
}
