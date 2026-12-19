using UnityEngine;
namespace TT
{
    public sealed partial class Friday
    {
        void Gauge(float x,float y,float width,string title,float value,Color color)
        {
            Text(x,y,width-26,24,title,13,Mist);
            Text(x+width-36,y,36,24,Mathf.CeilToInt(value).ToString(),15,White,true,TextAnchor.MiddleRight);
            Box(x,y+27,width,5,Slate);Box(x,y+27,width*Mathf.Clamp01(value/100),5,color);
        }
        void Pointer(float x,float y,Vector3 direction,Color c,float size)
        {
            float angle=Vector3.SignedAngle(player.forward,direction,Vector3.up)*Mathf.Deg2Rad;
            var u=new Vector2(Mathf.Sin(angle),-Mathf.Cos(angle))*size;
            var v=new Vector2(-u.y,u.x);
            var p=new Vector2(x,y);
            Line(p-u*.7f+v*.78f,p+u,c,4);Line(p-u*.7f-v*.78f,p+u,c,4);
        }
        void HUD()
        {
            if(flash && (invTimer>0 || glitch>0)){
                Box(0,0,1280,720,Alpha(invTimer>0?Red:Mint,.22f*Mathf.Max(invTimer,glitch)));
                if(glitch>0)for(int j=0;j<8;j++)Box(0,Mathf.Repeat(j*159+glitch*381,720),1280,2,Alpha(Mint,.33f));
            }
            Color dark=Alpha(Ink,.89f);
            Box(24,22,475,91,dark); Box(24,22,5,91,Mint);
            Text(45,32,423,25,walk?"IBI   /   CASCO ANTIGUO":"0"+(n.stage+1)+"    /    "+Chapters[n.stage]+"      ·      "+n.points+" PTS",15,Mint);
            Text(45,57,446,50,Goal,18,Peach);
            Box(1070,22,186,91,dark);Center(1070,29,186,47,walk?LightName:n.clock,walk?24:35,n.minutes>=540?Orange:Peach);
            Center(1070,76,186,25,walk?WeatherName.ToUpperInvariant():!started?"PREPARACIÓN":"DESFASE    "+n.drift+" %",15,n.drift>=60?Red:Mint);
            if(!walk && n.decree>=0){
                Box(885,123,371,39,dark); Center(885,123,371,39,"BOE  /  "+Night.DecreeName(n.decree)+(n.grace>0?"   "+Mathf.CeilToInt(n.grace)+" s":""),16,Orange);
            }
            StreetHUD(dark);
            if(range>3.1f){
                Box(568,22,144,47,dark);Pointer(594,46,nextTurn-player.position,Mint,10);
                Center(608,23,96,46,Mathf.RoundToInt(range)+" m",18,White);
                Vector3 point=cam.WorldToViewportPoint(nextTurn+Vector3.up*1.83f);
                float wx=(point.x-.5f)*Mathf.Max(1280,720*cam.aspect)+640;
                float wy=(.5f-point.y)*Mathf.Max(720,1280/cam.aspect)+360;
                if(point.z>0 && wx>28 && wx<1252 && wy>123 && wy<538){
                    float off=Mathf.Sin(Time.time*3)*3;
                    Diamond(wx,wy+off,21,Ink);Diamond(wx,wy+off,15,Mint);Diamond(wx,wy+off,6,Ink);
                }
            }
            if(!phone){
                Diamond(640,360,7,Ink);Diamond(640,360,4,White);
                string hint=!string.IsNullOrEmpty(prompt)?prompt:walk?"":cargo.Hint;
                if(!string.IsNullOrEmpty(hint)){
                    float width=Mathf.Clamp(36+hint.Length*9.7f,247,720);
                    Box(640-width/2,418,width,51,dark);
                    Center(650-width/2,418,width-20,49,hint,17,Peach);
                    float fill=busy?serviceTime:walk?0:cargo.Hold01;
                    Box(640-width/2,465,width*Mathf.Clamp01(fill),4,Mint);
                }
                if(toastTime>0){
                    float y=third?190:536;Box(196,y,888,49,dark);Center(207,y,866,49,toast,18,White);
                }
            }
            if(!walk){
                if(shadows.beam>0){Box(575,384,130,6,Slate);Box(575,384,130*shadows.beam,6,Mint);}
                if(shadows.chasing || shadows.warning){
                    Box(471,145,338,38,Red);Center(471,145,338,38,shadows.chasing?"¡CORRE!    /    ROMPE LA VISIÓN":"EL PATO TE HA OÍDO",17,Ink);
                }
                Box(24,633,460,63,dark);
                Gauge(41,646,130,"SALUD",n.health,Red);Gauge(187,646,130,"ENERGÍA",n.energy,Orange);Gauge(333,646,132,"CORDURA",n.sanity,Mint);
                string warning=(n.hunger>=70?"HAMBRE   ":"")+(n.thirst>=70?"SED   ":"")+(n.fatigue>=70?"CANSANCIO   ":"")+(n.bladder>=70?"ASEO   ":"");
                if(warning.Length>0){Box(24,592,390,34,dark);Text(41,592,360,34,warning,16,Orange);}
                Box(786,633,470,63,dark);
                Text(802,636,440,23,cargo.Loaded?"MANO   /   "+cargo.Hand+(cargo.Heavy?"   ·   PESADO":""):"MOCHILA     /     F",14,Peach);
                for(int i=0;i<3;i++){
                    float x=802+i*148;Box(x,663,139,25,i==cargo.Selected?Mint:Slate);
                    Center(x,663,139,25,(i+1)+"    "+(cargo.Slots[i].Length==0?"—":cargo.Slots[i]),14,i==cargo.Selected?Ink:White);
                }
                if((player.position-Points[2]).magnitude<4.4f){Box(935,592,321,34,dark);Center(935,592,321,34,"B   Comprar bocadillo    /    3 €",15,Peach);}
            }
            Box(495,633,280,63,dark);Center(495,638,280,23,"P     /     "+Names[role],15,Mint);
            Center(495,662,280,25,"TAB   Móvil     V   Cámara     ESC   Pausa",13,Peach);
        }
        void Phone()
        {
            Box(60,48,1160,630,Ink);Box(60,48,1160,5,Mint);
            Text(87,71,561,49,"VIERNES    /    "+n.clock+"     ·     "+n.cash+" €",24,Peach);
            if(Button(662,74,148,42,"Ruta",mapTab==0))mapTab=0;
            if(Button(821,74,159,42,"Cuidados",mapTab==1))mapTab=1;
            if(Button(991,74,201,42,"Cerrar    /    Tab")){phone=false;LockCursor();skipLook=true;}
            if(mapTab==0)Map();
            else{
                Text(94,147,618,44,"Necesidades",27,Peach);
                string[] labels={"HAMBRE","SED","CANSANCIO","VEJIGA"};
                float[] values={n.hunger,n.thirst,n.fatigue,n.bladder};
                string[] tips={"Mantén C y come. Al 85 % recuperas energía más despacio.","Mantén Q para beber. Al 85 % correr consume más energía.","Descansa en un banco con E. Al 85 % la energía se limita a 65.","Mantén E en el WC. Al 85 % el Pato oye tus pasos."};
                for(int i=0;i<4;i++){
                    float y=207+i*84;Gauge(94,y,603,labels[i],values[i],values[i]>=70?Red:Mint);
                    Text(94,y+35,613,39,tips[i],16,White,false);
                }
                Text(94,554,620,66,walk?"En el paseo libre no hay desgaste.":"Cantimplora    "+n.drinks+"/2      ·      Bocadillos    "+n.food+"\nMantén la tecla 2 s sin moverte. Hay comida gratis en la sede.",17,Orange,false);
            }
            Text(781,149,400,29,walk?"PASEO LIBRE":Chapters[n.stage]+"      /      "+n.points+" PTS",16,Mint);
            Text(781,186,400,88,Goal,23,Peach,true,TextAnchor.UpperLeft);
            Text(781,276,406,72,walk?"La Palla, plaza de la Iglesia y Los Arge.":n.stage==0?"Pedido K    /    Una bolsa en la mochila y dos vasos K en la mano.":n.stage==1?"2 latas y 1 agua. Cada unidad cuesta 2 €. Mantén E si la máquina se atasca.":n.stage==2?"Reúne las bebidas, el altavoz y la silla. Aguanta 180 s a menos de 20 m.":"El altavoz suma 40 puntos si lo llevas de vuelta.",17,White,false,TextAnchor.UpperLeft);
            Text(781,357,404,28,"BOE    /    "+Night.DecreeName(n.decree),17,Orange);
            Text(781,392,400,62,Night.DecreeText(n.decree),16,White,false,TextAnchor.UpperLeft);
            Text(781,468,404,29,"MEJORAS     /     "+n.cards.Count,15,Mint);
            for(int i=0;i<n.cards.Count;i++)Text(781,501+i*24,404,24,Night.CardName(n.cards[i])+(n.Spent(n.cards[i])?"    ·   Usada":""),16,White,false);
            if(!walk && n.stage<3 && Button(781,589,406,47,back?"Retomar el encargo":"Marcar el regreso a la sede")){back=!back;UpdateRoute();}
            Text(781,641,403,22,walk?"Recorrido de prueba":"El reloj sigue en marcha. Cierre a las 07:00.",14,Mist);
        }
    }
}
