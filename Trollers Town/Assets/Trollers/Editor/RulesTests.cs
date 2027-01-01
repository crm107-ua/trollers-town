using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using TT.Map;

namespace TT
{
    // Pure run-state checks. The receipt test gets a new directory every time.
    public static class RulesTests
    {
        [MenuItem("Trollers/Pruebas/Reglas de la noche")]
        public static void CheckInEditor() => Debug.Log(Run());

        public static string Run()
        {
            int assertions = 0;
            var hexOrigin = new HexMapCoordinate(0, 0);
            var policy = new MapStreamingPolicy(2, 1);
            Check(policy.Evaluate(hexOrigin, hexOrigin).visible && policy.Evaluate(hexOrigin, hexOrigin).collidable,
                "Mapa hexagonal · sector central");
            Check(policy.Evaluate(hexOrigin, new HexMapCoordinate(2, 0)).visible
                && !policy.Evaluate(hexOrigin, new HexMapCoordinate(2, 0)).collidable,
                "Mapa hexagonal · anillo visible");
            Check(!policy.Evaluate(hexOrigin, new HexMapCoordinate(3, 0)).visible,
                "Mapa hexagonal · sector fuera de precarga");
            foreach(int fps in new[]{30,60,120})
            {
                var stick=new StoryStick();
                var origin=new Vector2(260,620);
                stick.Begin(origin,0);
                stick.Drag(origin+Vector2.right*14,100);
                Check(stick.Value==Vector2.zero,"Zona muerta táctil");
                stick.Drag(origin+Vector2.up*57.5f,100);
                Check(Mathf.Abs(stick.Value.y-.5f)<.001f,"Marcha proporcional");
                stick.End(.1,false);
                stick.Begin(origin,.2);
                stick.Drag(origin+Vector2.one*120,100);
                Check(!stick.Sprint && Mathf.Abs(stick.Value.magnitude-1)<.001f,"Arrastre y diagonal");
                stick.End(.25,false);
                stick.Begin(origin,1);
                stick.End(1+2d/fps,false);
                stick.Begin(origin+Vector2.right*8,1.25);
                stick.Drag(origin+Vector2.up*120,100);
                Check(stick.Sprint,"Doble toque "+fps);
                stick.End(2,true);
                Check(!stick.Sprint && stick.Value==Vector2.zero,"Soltar al cancelar");
                stick.Begin(origin,3);
                stick.End(3.1,false);
                stick.Begin(origin,3.31);
                stick.Drag(origin+Vector2.up*100,100);
                Check(!stick.Sprint,"Segundo toque tardío");
            }
            void Check(bool ok, string description)
            {
                if (!ok) throw new InvalidOperationException("The Trollers · " + description);
                ++assertions;
            }
            void Near(float value, float expected, string description)
                => Check(Math.Abs(value - expected) < .001f, $"{description} ({value} ≠ {expected})");
            void Step(Night n, float dt, bool run = false, bool walk = false, bool chase = false, bool lit = false)
                => n.Tick(dt, run, walk || run, false, chase, lit, false);

            Night Projects(int count, int actor = 0)
            {
                var night = new Night(111, actor);
                for (int i = 0; i < count; ++i)
                {
                    night.Complete();
                    var offer = night.choices;
                    Check(offer.Length == 3 && new HashSet<string>(offer).Count == 3, "Tres ofertas distintas");
                    foreach (string key in offer)
                        Check(!night.Has(key) && Night.CardText(key).Length > 0, "Solo cartas disponibles");
                    string choice = Array.Find(offer, key => key != "E3" && key != "R6");
                    night.Choose(choice);
                    night.Choose(choice);
                    Check(night.cards.Count == i + 1, "Solo una elección");
                }
                return night;
            }

            var allCards = new HashSet<string>();
            var allRules = new HashSet<int>();
            for (int seed = 0; seed < 100; ++seed)
            {
                var a = new Night(seed, 0);
                var b = new Night(seed, 0);
                a.sanity = b.sanity = 75;
                for (int project = 0; project < 3; project++)
                {
                    a.Complete(); b.Complete();
                    Check(string.Join(",", a.choices) == string.Join(",", b.choices), "A01 · Semilla de mejoras");
                    allCards.UnionWith(a.choices);
                    a.Choose(a.choices[0]); b.Choose(b.choices[0]);
                }
                a.SkipTo(240); b.SkipTo(240);
                int rule = a.decree;
                Check(rule == b.decree && rule >= 0 && a.clock == "00:00", "A01 · Decreto a medianoche");
                a.SkipTo(360);
                Check(a.decree == -1, "Caducidad del BOE a las 02:00");
                a.SkipTo(420); b.SkipTo(420);
                Check(a.decree == b.decree && a.decree != rule && a.decree >= 0, "A01 · BOE sin reemplazo");
                allRules.Add(rule); allRules.Add(a.decree);
            }
            Check(allCards.Count == 15 && allRules.Count == 5, "Catálogo alcanzable");

            var n = new Night(123, 0);
            n.Complete(); n.Complete(); n.Complete();
            n.Choose("NULA");
            Step(n, 100);
            Check(n.stage == 1 && n.points == 30 && n.cash == 30 && n.drift == 10 && n.choices.Length == 3 &&
                n.cards.Count == 0 && n.minutes == 0, "A05 · Entrega única y pausa de cartas");

            n = new Night(1, 0);
            n.ForceDecree(0);
            Step(n, 9, walk: true);
            Check(n.drift == 0 && n.grace == 1, "A11 · Periodo de aviso");
            for (int i = 0; i < 45; ++i) Step(n, 1, walk: true);
            Check(n.drift == 10, "A11 · Infracción sostenida");
            Step(n, 1, walk: true, lit: true); Step(n, 1, walk: true);
            Check(n.drift == 20, "A11 · Reincidencia tras corrección");
            Step(n, 1); Step(n, 1, walk: true);
            Check(n.drift == 20, "A11 · Espera de 30 segundos");
            n.ForceDecree(1); n.cards.Add("E1");
            Step(n, 11, run: true, chase: true);
            Check(n.drift == 20 && !n.Spent("E1"), "Silencio · Persecución exenta");
            Step(n, 1, run: true);
            Check(n.drift == 20 && n.Spent("E1"), "Inmunidad · Una infracción anulada");

            n = new Night(2, 0);
            n.cards.Add("R3"); n.ForceDecree(2);
            Step(n, 240);
            Near(n.thirst, 15 + 22 * .975f, "A12 · Austeridad y Trago corto");
            Check(n.decree == -1, "A12 · Expiración del decreto");
            Step(n, 60);
            Near(n.thirst, 15 + 22 * .975f + 5.5f * .65f, "A12 · Solo Trago corto");

            for (int i = 0; i < 3; i++)
            {
                n = Projects(3, i);
                Check(n.points == 165 && n.Score(false) == 165 && n.cash == 70, "Recompensas de proyectos");
                Check(n.Close(true, true) == 205 && n.Close(true, true) == 0, "A13 · Cierre único con altavoz");
            }
            n = Projects(3);
            n.cards.Add("E3"); n.cards.Add("R6");
            Check(n.Score(true) == 302, "Fracción descartada antes de prima y altavoz");
            n = Projects(1);
            Check(n.Score(true) == 30, "Sin extra antes de Míchigan");

            n = new Night(9, 1);
            n.Hit(); n.Hit();
            Check(n.health == 80, "Defensa y cuatro segundos de protección");
            n.cards.Add("E2"); n.cards.Add("R5"); n.health = 10;
            Step(n, 4); n.Hit();
            Check(n.Spent("R5") && !n.Spent("E2") && n.health == 10, "R5 antes que E2");
            Step(n, 4); n.Hit();
            Check(n.health == 40 && n.Spent("E2"), "Supervivencia única");
            Step(n, 4); n.Hit(); Step(n, 4); n.Hit();
            Check(n.ended && n.health == 0 && n.Close(true, true) == 0, "Fin por daño letal");

            n = Projects(2);
            n.cards.Add("E2");
            var log = new List<string>();
            n.message = text => { if (text.StartsWith("05:") || text.StartsWith("06:")) log.Add(text.Substring(0, 5)); };
            n.SkipTo(659);
            Check(string.Join(",", log) == "05:00,06:00,06:45", "Orden de los avisos");
            Step(n, 2);
            n.Complete();
            Check(n.clock == "07:00" && n.ended && n.stage == 2 && n.decree == -1 && n.Close(true, true) == 0,
                "A14 · El amanecer precede a la entrega incluso con E2");
            var lost = n;
            n = new Night(n.seed, n.actor);
            Check(n.id != lost.id && n.clock == "20:00" && !n.ended && n.cards.Count == 0 && n.stage == 0 &&
                n.drift == 0 && n.cash == 20 && n.health == 100 && n.decree == -1, "A15 · Nueva partida limpia");

            string dir = Path.Combine(Path.GetTempPath(), "tt-reglas-" + Guid.NewGuid().ToString("N"));
            string file = Path.Combine(dir, "perfil.json");
            try
            {
                Profile p = Profile.Load(file);
                n = Projects(1);
                int first = n.Close(true, false);
                p.Credit(n, first); p.Credit(n, first);
                Check(p.prestige == 30 && p.lastError == null, "A16 · Escritura única en disco " + p.lastError);
                p = Profile.Load(file);
                p.Credit(n, first);
                Check(p.prestige == 30 && p.album && !p.green && !p.badge && p.wins == 1, "A16 · Primer hito");
                n = Projects(2);
                p.Credit(n, n.Close(true, false));
                p = Profile.Load(file);
                Check(p.prestige == 105 && p.green && !p.badge, "A16 · Mochila");
                n = Projects(3);
                p.Credit(n, n.Close(true, true));
                p.Credit(lost, 75);
                p = Profile.Load(file);
                Check(p.prestige == 310 && p.receipts.Count == 3 && p.best == 205 && p.badge, "A14/A16 · Progreso");
                File.WriteAllText(file, "{}");
                var recovered = Profile.Load(file);
                Check(recovered.prestige == 310 && recovered.lastError != null, "A16 · Restauración de respaldo");
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }

            // Select a seed with a non-austerity first decree to check base needs.
            int calm = 0;
            do { n = new Night(calm++, 0); n.SkipTo(240); } while (n.decree == 2);
            foreach (int fps in new[] { 30, 60 })
            {
                n = new Night(calm - 1, 0);
                for (int i = 0; i < 600 * fps; i++) Step(n, 1f / fps);
                Near(n.minutes, 300, "A17 · Reloj a " + fps + " fps");
                Near(n.hunger, 60, "A19 · Hambre");
                Near(n.thirst, 70, "A19 · Sed");
                Near(n.fatigue, 50, "A19 · Cansancio");
                Near(n.bladder, 35, "A19 · Vejiga");
                n.Drink(); n.Rest();
                Check(n.thirst < 40 && n.bladder > 50 && n.fatigue < 25, "A20 · Cantimplora y banco");
                for (int i = 600 * fps; i < 1320 * fps; i++) Step(n, 1f / fps);
                Check(n.ended && n.clock == "07:00", "A17 · Cierre a " + fps + " fps");
            }
            n = new Night(7, 0);
            n.cash = 9;
            Check(n.BuyFood() && !n.BuyFood() && n.cash == 6, "Reserva de 6 €");
            Check(n.PayDrink() && n.PayDrink() && n.PayDrink() && !n.PayDrink() && n.cash == 0, "Tres pagos de 2 €");
            n.Drink(); n.Drink(); n.Eat(); n.Eat();
            n.hunger = n.fatigue = 90;
            n.Refill(); n.Rest(); n.Toilet(); n.EatHome();
            Check(n.food == 0 && n.hunger == 45 && n.fatigue == 55 && n.bladder == 0 && n.drinks == 2 && n.cash == 0,
                "A21 · Servicios gratuitos");
            foreach (int fps in new[] { 30, 60, 120 })
            {
                var test = new Night(2712, Cabinet.Martin) { bladder = 90 };
                test.SkipTo(123);
                var action = new BladderAction();
                int reports = 0;
                var place = new Vector3(3, 5, 7);
                action.OutsideToilet += fact => {
                    reports++;
                    Check(fact.actor == test.actor && fact.nightId == test.id &&
                          fact.position == place && fact.minutesSinceStart == 123, "Lugar, hora y autor del aviso");
                };
                bool Hold(bool press = false, bool held = true, bool still = true, bool wc = false)
                    => action.Tick(test, 1f / fps, press, held, still, wc, place);
                Check(!Hold(true, still:false) && !Hold() && reports == 0, "Moverse impide iniciar la acción");
                for (int i = 0; i < fps; i++) Hold(i == 0);
                Near(test.bladder, 73, "Vaciado progresivo a " + fps + " fps");
                Check(action.Active && reports == 1 && action.Progress > 0, "Un solo aviso por acción");
                Check(!Hold(held:false) && !Hold() && !action.Active, "Soltar interrumpe hasta la próxima pulsación");
                Near(test.bladder, 73, "Se conserva el vaciado parcial");
                Hold(true, wc:true);
                Check(!Hold(still:false) && reports == 1, "Interrumpir en el aseo no genera avisos");
                Hold(true);
                action.Stop();
                Check(!Hold() && reports == 2, "Un menú interrumpe y no reinicia la acción");
                for (int i = 0; i < fps * 6; i++) Hold(i == 0);
                Check(test.bladder == 0 && !action.Active && !Hold(true) && reports == 3, "Sin desbordar ni repetir al vaciar");
                Check(test.drift == 0 && test.cash == 20 && test.cards.Count == 0, "Sin sanciones ni cambios de mejoras");
            }
            foreach (var r in Recipe.All)
            {
                var stock = new Night(2712, Cabinet.Martin) { hunger=80, thirst=80, fatigue=50, energy=30, sanity=50 };
                int before = stock.cash;
                if (r.id != Product.Water) Check(stock.BuySupply(r.id) && stock.cash==before-r.price, "Compra " + r.name);
                var item = stock.FindSupply(r.id);
                Check(item != null && item.Left==r.servings && stock.Consume(item), "Primera ración " + r.name);
                Check(item.Left==r.servings-1, "Cantidad restante " + r.name);
                for(int i=1;i<r.servings;i++) Check(stock.Consume(item), "Ración " + r.name);
                Check(item.Empty && !stock.Consume(item), "Envase agotado " + r.name);
                Check(item.Waste==(r.id!=Product.Water) && item.Label==item.Residue,"Residuo "+r.name);
                Check(!item.Actions.HasFlag(ObjectAction.Consume) && item.Actions.HasFlag(ObjectAction.Dispose)==item.Waste,
                    "Acciones del envase "+r.name);
                Near(stock.hunger,80+r.hunger,"Hambre " + r.name);
                Near(stock.thirst,Math.Min(100,80+r.thirst),"Sed " + r.name);
                Near(stock.bladder,10+r.bladder,"Vejiga " + r.name);
                Near(stock.fatigue,50+r.fatigue,"Cansancio " + r.name);
                Near(stock.energy,30+r.energy,"Energía " + r.name);
                Near(stock.sanity,50+r.sanity,"Cordura " + r.name);
            }
            Night Drinks(int shots, int hunger=20)
            {
                var night=new Night(2712,Cabinet.Martin){hunger=hunger,cash=100};
                for(int i=0;i<shots;i++){
                    Check(night.BuySupply(Product.Cazalla),"Compra de cazalla");
                    Check(night.Consume(night.FindSupply(Product.Cazalla)),"Trago de cazalla");
                }
                return night;
            }
            var emptyStomach=Drinks(1,90);
            var fullStomach=Drinks(1,90);
            fullStomach.EatHome();
            Step(emptyStomach,4);Step(fullStomach,4);
            Check(emptyStomach.Alcohol>fullStomach.Alcohol && fullStomach.Pending>0,"Absorción ralentizada por comida");
            var voluntary=Drinks(2);
            Check(voluntary.Vomit() && !voluntary.Vomit() && voluntary.Pending<44 && voluntary.Incapacitated,"Vómito voluntario sin repetición");
            Step(voluntary,3);
            Check(!voluntary.Incapacitated && !voluntary.CanVomit,"Recuperación y espera tras vomitar");
            foreach(int rate in new[]{30,60,120})
            {
                var party=Drinks(4);
                Near(party.Pending,88,"Dosis pendiente");
                Near(party.Alcohol,0,"Sin absorción instantánea");
                void WaitSeconds(int time,bool sprint=false){
                    for(int i=0;i<rate*time;i++)Step(party,1f/rate,sprint);
                }
                WaitSeconds(50);
                Near(party.Alcohol,76,"Metabolismo a "+rate+" fps");
                party.ChangeActor(Cabinet.Maria);
                Near(party.Alcohol,76,"Cambio de actor sin reinicio");
                party.Drink();
                Near(party.Alcohol,76,"Agua sin efecto sobre el alcohol");
                WaitSeconds(4,true);
                Check(party.Fallen>0 && !party.CanRun(false),"Caída al esprintar");
                WaitSeconds(330);
                Check(party.Alcohol==0 && party.Hangover>0,"Resaca independiente");
                float bad=party.Hangover;
                party.Rest();party.Drink();
                Check(party.Hangover<bad,"Recuperación con descanso y agua");
            }
            var automatic=Drinks(4);
            automatic.BuySupply(Product.Radler);
            var radler=automatic.FindSupply(Product.Radler);
            while(automatic.Consume(radler)) { }
            bool vomited=false;
            for(int j=0;j<1000;j++){
                Step(automatic,.1f);
                if(automatic.Vomiting>0){vomited=true;break;}
            }
            Check(vomited && automatic.Nausea<40,"Náuseas extremas y vómito automático");
            var safeDrink=new Night(7,0);
            safeDrink.Drink();safeDrink.Drink();safeDrink.BuySupply(Product.Beer);
            Check(safeDrink.QuickSupply(true)==null,"No elegir alcohol al agotar el agua");
            var extreme=Drinks(5,95);
            bool blackout=false;
            for(int i=0;i<800;i++){
                Step(extreme,.1f);
                if(extreme.Blackout>0){blackout=true;break;}
            }
            Check(blackout && !extreme.CanRun(false),"Desmayo por exceso");
            Step(extreme,5);
            Check(extreme.Blackout==0 && extreme.Hangover>0 && extreme.Alcohol>0,"Despertar con secuelas");
            var pocket = new Night(7, Cabinet.Maria);
            pocket.Drink();
            Near(pocket.bladder,20,"María conserva su ventaja al beber");
            var bread=pocket.FindSupply(Product.Sandwich);
            pocket.Consume(bread);
            pocket.ChangeActor(Cabinet.Manuel);
            pocket.health=60;
            pocket.Consume(bread);
            Check(pocket.health==64 && bread.Left==1,"Cambio de personaje entre bocados");
            pocket.cash=7;
            Check(!pocket.BuySupply(Product.Cola) && pocket.cash==7,"Reserva para encargos en la sede");
            pocket.cash=100;
            while(pocket.Supplies.Count<Night.PocketSize) Check(pocket.BuySupply(Product.Chips),"Hay hueco");
            int coins=pocket.cash;
            Check(!pocket.BuyFood() && pocket.cash==coins,"Sin cargo con bolsillo lleno");
            pocket.ChangeActor(Cabinet.David);
            int sandwiches=pocket.food;
            pocket.Complete();
            Check(pocket.food==sandwiches+1,"Se conserva el bocadillo extra de David");
            var crash=new Night(7,0) { fatigue=55 };
            crash.BuySupply(Product.Monster);
            crash.Consume(crash.FindSupply(Product.Monster));
            Step(crash,59);
            float tired=crash.fatigue;
            Step(crash,2);
            Check(crash.fatigue>tired+5,"Bajón tras la bebida energética");
            Check(!n.CanRun(true), "Carga pesada");
            n.cards.AddRange(new[] { "C1", "C2", "R1" });
            Check(n.CanRun(true), "Fuerza ministerial");
            Step(n, 5, run: true);
            Near(n.energy, 70, "Coste de Zapatillas de viernes");
            Step(n, 1);
            Near(n.energy, 77, "Recuperación tras seis décimas de espera");
            Step(n, 1);
            Near(n.energy, 94.5f, "Regeneración con Poleo bendecido");
            return $"Reglas de la noche · {assertions} comprobaciones correctas, 100 semillas, 3 ministros, 30 y 60 fps, vejiga también a 120 fps, perfil temporal.";
        }
    }
}
