using UnityEngine;

namespace TT
{
    public sealed partial class Friday
    {
        int selectedSupply, cataloguePage;
        // El índice de Product se mantiene estable para los prefabs ya serializados.
        static readonly Product[] shopOrder = {
            Product.Water, Product.Cola, Product.Monster, Product.Coffee, Product.Kebab,
            Product.Sandwich, Product.Chips, Product.Pizza, Product.Chocolate, Product.Gum,
            Product.Beer, Product.Mix, Product.Radler, Product.SummerWine, Product.Shot,
            Product.Wine, Product.LargeBeer, Product.Cazalla
        };
        bool shop;
        string supplyNote = "";

        void OpenPocket(bool catalogue)
        {
            shop = catalogue;
            selectedSupply = cataloguePage = 0;
            if (!catalogue && inHand != null)
                for (int i = 0; i < n.Supplies.Count; i++)
                    if (n.Supplies[i] == HeldSupply) { selectedSupply = i; break; }
            supplyNote = "";
        }

        void SupplyPhone()
        {
            if (Button(88,139,320,43,"Bolsillo    " + n.Supplies.Count + " / " + Night.PocketSize,!shop)) OpenPocket(false);
            if (Button(416,139,320,43,Home ? "Comprar en la sede" : "Catálogo de la sede",shop)) OpenPocket(true);
            int first = shop ? cataloguePage * 10 : 0;
            int count = shop ? Mathf.Min(10, shopOrder.Length-first) : n.Supplies.Count;
            if(shop && Button(88,540,648,49,cataloguePage==0 ? "1 / 2      Bebidas con alcohol     >" : "<     Comida y refrescos     2 / 2"))
            {
                cataloguePage=1-cataloguePage;
                selectedSupply=0;supplyNote="";return;
            }
            selectedSupply = Mathf.Clamp(selectedSupply,0,Mathf.Max(0,count-1));
            if (count == 0)
                Text(95,210,630,65,"Bolsillo vacío. Recoge un producto o compra en la sede.",18,Mist);
            for (int i=0;i<count;i++)
            {
                var item = shop ? null : n.Supplies[i];
                var recipe = shop ? Recipe.All[(int)shopOrder[first+i]] : item.recipe;
                float x=88+328*(i%2), y=195+68*(i/2);
                bool selected = selectedSupply == i;
                if(Button(x,y,320,61,"",selected)) {selectedSupply=i; supplyNote="";}
                selected |= new Rect(x,y,320,61).Contains(Event.current.mousePosition);
                var ink = selected ? Ink : Peach;
                Box(x+8,y+7,5,47,Studio.Hex(recipe.color));
                VitalIcon(recipe.drink?Vital.Sed:Vital.Hambre,x+23,y+18,24,ink);
                Text(x+58,y+6,186,25,recipe.name,18,ink);
                Text(x+58,y+31,215,22,item!=null && item==HeldSupply?"EN MANO":recipe.alcohol>0?recipe.pack+"   /   +"+recipe.alcohol+" alc.":recipe.pack,14,selected?Ink:Mist,false);
                Text(x+227,y+9,80,40,shop?recipe.price+" EUR":item.Empty?"Vacío":item.Amount,16,
                    selected?Ink:item!=null && item.Empty?Orange:Mint,true,TextAnchor.MiddleRight);
            }
            Text(88,607,656,28,MobileTouchMode?"Mantén COMER o BEBER. GUARDAR devuelve el objeto al bolsillo.":
                "Mantén C o Q para consumir. F guarda el objeto y el clic lo suelta.",15,Mist,false);
            Text(88,636,649,24,"Saldo libre   "+Mathf.Max(0,n.cash-n.ReserveForOrders)+" EUR      ·      Reserva de encargos   "+n.ReserveForOrders+" EUR",16,Peach);
            if (count == 0) return;

            var current=shop?null:n.Supplies[selectedSupply];
            var r=shop?Recipe.All[(int)shopOrder[first+selectedSupply]]:current.recipe;
            Box(761,139,431,451,Alpha(Mist,.16f));
            Box(761,139,431,5,Studio.Hex(r.color));
            Text(784,154,390,42,r.name,26,Peach);
            Text(784,199,390,28,r.pack+"    /    "+(shop?r.servings.ToString():current.Amount)
                +(r.drink?(r.servings==1?" trago":" tragos"):r.id==Product.Gum?" unidades":" bocados"),16,Mint);
            Text(784,234,385,49,r.detail,16,White,false);
            bool empty=current!=null && current.Empty;
            Text(784,292,395,28,empty?"SIN CONTENIDO":"EFECTOS POR ENVASE COMPLETO",14,Mist);
            if(empty)
                Text(784,323,386,87,r.id==Product.Water?"Se rellena en las fuentes o en la sede.":
                    "Puedes conservarlo, soltarlo en la calle o reciclarlo en la sede.",17,White,false);
            else
            {
                int row=0;
                void Effect(string title, int value, bool good)
                {
                    if (value==0) return;
                    float y=322+28*row++;
                    Text(785,y,215,27,title,16,White,false);
                    Text(1010,y,151,27,(value>0?"+":"")+value,17,good?Mint:Orange,true,TextAnchor.MiddleRight);
                }
                Effect("Alcohol",r.alcohol,false);
                Effect("Hambre",r.hunger,true);
                Effect("Sed",r.thirst,r.thirst<0);
                Effect("Cansancio",r.fatigue,r.fatigue<0);
                Effect("Energía",r.energy,true);
                Effect("Cordura",r.sanity,true);
                Effect("Vejiga",n.actor==Cabinet.Maria?r.bladder/2:r.bladder,false);
                if(n.actor==Cabinet.Manuel && r.id==Product.Sandwich)Effect("Salud",12,true);
            }
            if(shop)
            {
                string reason=Home?n.PurchaseBlock(r.id):"Vuelve a la sede para comprar";
                if(reason!=null) Center(782,482,389,47,reason,17,Orange);
                else if(Button(782,482,389,47,"Comprar    /    "+r.price+" EUR",true) && n.BuySupply(r.id))
                {
                    Sound("coin");supplyNote=r.name+" en el bolsillo   ·   -"+r.price+" EUR";
                }
            }
            else
            {
                if(cargo.Loaded) Center(782,482,389,47,"Deja primero la carga de la mano",16,Orange);
                else if(Button(782,482,389,47,current==HeldSupply?"Guardar":"Sacar en la mano",true))
                {
                    if(current==HeldSupply) StowSupply(); else Equip(current);
                    phone=false;skipLook=true;LockCursor();return;
                }
                if(Home && empty && r.id!=Product.Water && Button(782,538,389,39,"Reciclar envase"))
                {
                    if(current==HeldSupply) StowSupply();
                    if(n.DropSupply(current))Street.Disposed++;
                    supplyNote="Envase reciclado.";
                }
                if(Home && r.id==Product.Water && current.Left<2 && Button(782,538,389,39,"Rellenar gratis"))
                {
                    n.Refill();
                    if (current==HeldSupply) UpdateModel(inHand);
                    Sound("water");supplyNote="Cantimplora llena.";
                }
            }
            Text(770,595,421,36,supplyNote,16,Mint);
            Text(770,634,420,26,started?"El reloj sigue en marcha.":"El reloj empieza al salir de la sede.",14,Mist,false);
        }
    }
}
