using System;
using System.Collections.Generic;

namespace TT
{
    public enum Product { Water, Cola, Monster, Coffee, Beer, Mix, Kebab, Sandwich, Chips, Pizza, Chocolate, Gum, Radler, SummerWine, Shot, Wine, LargeBeer, Cazalla }

    // Los efectos se expresan por envase completo. No se crean fichas por fotograma.
    public sealed class Recipe
    {
        public readonly Product id;
        public readonly string name, pack, color, detail;
        public readonly bool drink;
        public readonly int price, servings, hunger, thirst, fatigue, bladder, energy, sanity, alcohol;

        Recipe(Product id, string name, string pack, string color, int price, int servings, string detail,
               bool drink = false, int hunger = 0, int thirst = 0, int fatigue = 0, int bladder = 0,
               int energy = 0, int sanity = 0, int alcohol = 0)
        {
            this.id=id; this.name=name; this.pack=pack; this.color=color; this.price=price;
            this.servings=servings; this.detail=detail; this.drink=drink; this.hunger=hunger;
            this.thirst=thirst; this.fatigue=fatigue; this.bladder=bladder; this.alcohol=alcohol; this.energy=energy; this.sanity=sanity;
        }

        public static readonly IReadOnlyList<Recipe> All = Array.AsReadOnly(new[] {
            new Recipe(Product.Water, "Agua", "Cantimplora", "52D7E8", 1, 2, "Dos tragos. Rellena en la sede o en una fuente.", true, thirst:-70, bladder:40),
            new Recipe(Product.Cola, "Coca-Cola", "Lata", "EE5145", 2, 3, "El azúcar da sed más tarde.", true, thirst:-30, bladder:24, energy:12),
            new Recipe(Product.Monster, "Monster", "Lata", "A8E847", 3, 3, "El impulso va seguido de un bajón.", true, thirst:-15, fatigue:-30, bladder:30, energy:24),
            new Recipe(Product.Coffee, "Café", "Vaso", "C99461", 1, 2, "Despeja y llena la vejiga.", true, fatigue:-18, bladder:26, energy:10),
            new Recipe(Product.Beer, "Cerveza", "Lata", "F2B842", 2, 3, "Recupera algo de cordura.", true, thirst:-12, bladder:36, sanity:6, alcohol:8),
            new Recipe(Product.Mix, "Cubata", "Vaso", "AC88E0", 4, 3, "Alivio temporal del miedo.", true, thirst:6, bladder:30, sanity:15, alcohol:20),
            new Recipe(Product.Kebab, "Kebab", "Papel", "DB8155", 5, 4, "Muy saciante. Ten agua a mano.", hunger:-68, thirst:20),
            new Recipe(Product.Sandwich, "Bocadillo", "Papel", "E7B96A", 3, 3, "Manuel también recupera salud.", hunger:-45, thirst:6),
            new Recipe(Product.Chips, "Patatas", "Bolsa", "F6AF32", 1, 3, "Crujientes y muy saladas.", hunger:-18, thirst:21),
            new Recipe(Product.Pizza, "Pizza", "Caja", "F07953", 4, 3, "Una porción contundente. Da pesadez.", hunger:-54, thirst:9, fatigue:6),
            new Recipe(Product.Chocolate, "Chocolate", "Envoltorio", "9B70CA", 2, 3, "Energía extra durante un rato.", hunger:-15, energy:24),
            new Recipe(Product.Gum, "Chicles", "Paquete", "58D8A5", 1, 4, "Una pequeña mejora de ánimo.", sanity:4),
            new Recipe(Product.Radler, "Radler", "Lata", "EAD752", 2, 3, "Cerveza con limón.", true, thirst:-15, bladder:27, alcohol:5),
            new Recipe(Product.SummerWine, "Tinto de verano", "Vaso", "DD5871", 3, 3, "Vino con gaseosa y hielo.", true, thirst:-6, bladder:24, alcohol:12),
            new Recipe(Product.Shot, "Chupito", "Vasito", "98DCDD", 2, 1, "Un solo trago.", true, thirst:4, bladder:5, alcohol:15),
            new Recipe(Product.Wine, "Vino", "Botella", "842344", 5, 5, "Cinco tragos de vino tinto.", true, thirst:10, bladder:30, alcohol:25),
            new Recipe(Product.LargeBeer, "Litrona", "Botella", "62954B", 4, 6, "Seis tragos de cerveza.", true, thirst:-12, bladder:54, alcohol:28),
            new Recipe(Product.Cazalla, "Cazalla", "Vasito", "DAEFE6", 3, 1, "Anís fuerte de un trago.", true, thirst:7, bladder:6, alcohol:22)
        });
    }

    public sealed partial class Provision
    {
        public readonly Recipe recipe;
        public int Left { get; private set; }
        public string Label { get; private set; }
        public string UsingHint, CarryHint, TouchHint, HandLabel;
        public string Amount { get; private set; }
        public bool Empty => Left == 0;
        internal Provision(Product id)
        {
            recipe = Recipe.All[(int)id];
            SetLeft(recipe.servings);
        }
        internal void SetLeft(int left)
        {
            Left = left;
            Amount = left + " / " + recipe.servings;
            Label = Empty ? Residue : recipe.name + "  ·  " + Amount;
            UsingHint = Label + "   ·   Suelta para parar";
            CarryHint = Label + "   ·   F Guardar   Clic / Mantén para lanzar";
            TouchHint = Label + "   ·   GUARDAR / Mantén SOLTAR";
            HandLabel = "MANO   /   " + Label;
        }
    }

    public sealed partial class Night
    {
        public const int PocketSize = 8;
        readonly List<Provision> supplies = new List<Provision>(PocketSize + 3) {
            new Provision(Product.Water), new Provision(Product.Sandwich)
        };
        public IReadOnlyList<Provision> Supplies => supplies;
        public int ReserveForOrders => stage < 2 ? 6 - 2 * paidDrinks : 0;
        public int food {
            get {
                int count = 0;
                foreach (var item in supplies) if (item.recipe.id == Product.Sandwich && !item.Empty) count++;
                return count;
            }
        }
        public int drinks => FindSupply(Product.Water)?.Left ?? 0;
        public Provision FindSupply(Product id)
        {
            foreach (var item in supplies)
                if (item.recipe.id == id && (id == Product.Water || !item.Empty)) return item;
            return null;
        }
        public Provision QuickSupply(bool drink)
        {
            var preferred = FindSupply(drink ? Product.Water : Product.Sandwich);
            if (preferred != null && !preferred.Empty) return preferred;
            foreach (var item in supplies) if (item.recipe.drink == drink && !item.Empty && item.recipe.alcohol==0) return item;
            return null;
        }

        public string PurchaseBlock(Product id)
        {
            if (ended) return "Noche terminada";
            if (id == Product.Water && FindSupply(id) != null) return "Ya tienes cantimplora";
            if (supplies.Count >= PocketSize) return "Bolsillo lleno";
            if (cash - Recipe.All[(int)id].price < ReserveForOrders) return "Falta dinero libre";
            return null;
        }
        public bool BuySupply(Product id)
        {
            if (PurchaseBlock(id) != null) return false;
            cash -= Recipe.All[(int)id].price;
            supplies.Add(new Provision(id));
            return true;
        }

        internal bool DropSupply(Provision item) => !ended && supplies.Remove(item);
        internal bool RecoverSupply(Provision item)
        {
            if (ended || item == null || supplies.Count >= PocketSize || supplies.Contains(item)) return false;
            if (item.recipe.id == Product.Water && FindSupply(Product.Water) != null) return false;
            supplies.Add(item);
            return true;
        }

        // La cola, el bajón y los impulsos temporales vencen con el reloj de juego.
        readonly List<(double due, Product id, float amount)> delayed = new List<(double, Product, float)>();
        void ExpirePortions(double now)
        {
            for (int i = delayed.Count - 1; i >= 0; --i)
            {
                var effect = delayed[i];
                if (effect.due > now) continue;
                switch (effect.id)
                {
                    case Product.Cola: t = Increase(t, effect.amount, "Sed alta. Busca agua."); break;
                    case Product.Monster: f = Increase(f, effect.amount, "Bajón de energía. Busca un banco."); break;
                    case Product.Chocolate: stamina = Math.Max(0, stamina - effect.amount); break;
                    case Product.Mix: mind = Math.Max(0, mind - effect.amount); break;
                }
                delayed.RemoveAt(i);
            }
        }

        public bool Consume(Provision item)
        {
            if (ended || Incapacitated || item == null || item.Empty || !supplies.Contains(item)) return false;
            Recipe r = item.recipe;
            item.SetLeft(item.Left - 1);
            double share = 1.0 / r.servings;
            Digest(r, share);
            h = Clamp(h + r.hunger * share);
            t = Increase(t, r.thirst * share, "Sed alta. Busca agua.");
            f = Increase(f, r.fatigue * share, "Cansancio alto. Busca un banco.");
            b = Increase(b, r.bladder * share * (actor == Cabinet.Maria ? .5 : 1), "Vejiga llena. Busca un aseo.");
            double oldEnergy = stamina, oldMind = mind;
            stamina = Math.Min(energyCap, stamina + r.energy * share);
            if (stamina >= 12) winded = false;
            mind = Clamp(mind + r.sanity * share);
            if (r.id == Product.Sandwich && actor == Cabinet.Manuel) health = Math.Min(100, health + 4);
            switch (r.id)
            {
                case Product.Cola: delayed.Add((seconds + 45, r.id, 4)); break;
                case Product.Monster: delayed.Add((seconds + 60, r.id, 6)); break;
                case Product.Mix: delayed.Add((seconds + 30, r.id, (float)(mind - oldMind))); break;
                case Product.Chocolate: delayed.Add((seconds + 25, r.id, (float)Math.Max(0, stamina - oldEnergy))); break;
            }
            return true;
        }
    }
}
