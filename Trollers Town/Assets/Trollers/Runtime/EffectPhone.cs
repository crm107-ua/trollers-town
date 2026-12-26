using UnityEngine;

namespace TT
{
    public sealed partial class Friday
    {
        Material drunkMaterial;
        Material SymptomFilter()
        {
            if(!live || walk || phone || !flash || (n.Alcohol<30 && n.Hangover<30))return null;
            if(!drunkMaterial)
            {
                var shader=Resources.Load<Shader>("Malestar");
                if(!shader || !shader.isSupported)return null;
                drunkMaterial=new Material(shader);
            }
            float pain=Mathf.InverseLerp(29,90,n.Hangover);
            float offset=sway && n.Alcohol>=65 ? (.005f+.015f*n.Impairment)*(.8f+.2f*Mathf.Sin(effectClock*2)):0;
            drunkMaterial.SetVector("_Symptoms",new Vector4(1+.26f*Mathf.InverseLerp(29,85,n.Alcohol)-.68f*pain,offset,
                .38f*Mathf.InverseLerp(49,90,n.Hangover),pain*(.05f+.045f*Mathf.Sin(effectClock*3))));
            return drunkMaterial;
        }

        void EffectOverlay()
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(retchHold>0)
            {
                Box(491,398,298,36,Ink);
                Center(491,398,298,32,"Mantén para vomitar",16,Peach);
                Box(491,430,298*retchHold/1.1f,4,Orange);
            }
            if(n.Blackout>0)
            {
                Box(-1280,-720,3840,2160,Alpha(Ink,Mathf.Min(1,Mathf.Min(n.Blackout,4.1f-n.Blackout)*2)));
                Center(390,330,500,60,"DESMAYO",25,Peach);
            }
            else if(flash && n.Alcohol>=75)
            {
                float blink=Mathf.Clamp01(1-Mathf.Abs(Mathf.Repeat(effectClock,9)-4)*3);
                float h=blink*(n.Alcohol>=85?360:90);
                if(h>0){Box(-640,0,2560,h,Ink);Box(-640,720-h,2560,h,Ink);}
            }
        }

        // Iconos de píxeles sin dependencia de fuentes emoji del navegador.
        static readonly string[] symptomIcons={
            "011110010010011110111111111110011110011110",
            "011110100001110011100001101101110011011110",
            "010010111111011110111111001100011110001100",
            "001100011110001100111111001100010010100001",
            "111111000010000100001000010000100000111111"
        };

        void SymptomIcon(int id,float x,float y,float pixel,Color color)
        {
            string glyph=symptomIcons[id];
            for(int i=0;i<glyph.Length;i++)
                if(glyph[i]=='1')Box(x+(i%6)*pixel,y+(i/6)*pixel,pixel,pixel,color);
        }
        void AlcoholBadges(int slot,int rows)
        {
            void Badge(int id,float severity)
            {
                float x=1214-48*(slot/rows),y=172+46*(slot%rows);
                slot++;
                Color tint=severity>=80?Red:severity>=45?Orange:Mint;
                Box(x,y,42,42,Alpha(Ink,.94f));SymptomIcon(id,x+12,y+7,3,tint);
                Box(x+5,y+33,32,4,Slate);Box(x+5,y+33,Mathf.Clamp(severity*.32f,3,32),4,tint);
            }
            if(n.Alcohol>=10 || n.Pending>0)Badge(0,n.Alcohol+n.Pending);
            if(n.Nausea>=30)Badge(1,n.Nausea);
            if(n.Hangover>=10)Badge(2,n.Hangover);
            if(n.Balance<60)Badge(3,100-n.Balance);
            if(n.Alcohol>=85)Badge(4,n.Alcohol);
        }

        void EffectPhone()
        {
            if(Button(88,136,313,37,"Estado físico",!streetTab))streetTab=false;
            if(Button(410,136,320,37,"Infracciones",streetTab)){streetTab=true;streetPage=0;}
            if(streetTab){StreetPhone();return;}
            Text(759,136,422,35,"EFECTOS ACTIVOS",21,Mint);
            void Meter(int row,int id,string title,float value,string note)
            {
                float y=185+row*90;
                float bad=id==3?100-value:value;
                Color tint=bad>=80?Red:bad>=45?Orange:Mint;
                Box(88,y,642,80,Slate);SymptomIcon(id,107,y+21,5,tint);
                Text(157,y+6,339,26,title,19,Peach);
                Text(501,y+6,209,26,Mathf.RoundToInt(value)+" / 100",18,White,true,TextAnchor.MiddleRight);
                Box(157,y+38,552,5,Ink);Box(157,y+38,552*value/100,5,tint);
                Text(157,y+47,553,27,note,15,Mist,false);
            }
            Meter(0,0,"Alcohol   /   "+n.AlcoholState,n.Alcohol,"Pendiente de absorber   +"+n.Pending.ToString("0.0"));
            Meter(1,1,"Náuseas",n.Nausea,n.CanVomit?(MobileTouchMode?"Mantén VOMITAR en la calle.":"Cierra el móvil y mantén X para vomitar."):"A partir de 90 puedes vomitar sin aviso.");
            Meter(2,2,"Resaca",n.Hangover,n.HangoverState+"   /   Agua, comida y descanso ayudan.");
            Meter(3,3,"Equilibrio",n.Balance,"Camina despacio y evita los giros bruscos.");
            Box(758,185,434,350,Slate);
            int lines=0;
            void LineItem(string label,Color c)=>Text(780,203+35*lines++,394,32,label,16,c);
            if(n.Pending>0)LineItem("El alcohol sigue subiendo",Orange);
            if(n.Alcohol>=10 && n.Alcohol<55)LineItem("Menos miedo durante la persecución",Mint);
            if(n.Alcohol>=40)LineItem("Menor coordinación",Orange);
            if(n.Alcohol>=55)LineItem("Riesgo de caída",Orange);
            if(n.Alcohol>=85)LineItem("Riesgo de desmayo",Red);
            if(n.Hangover>=10)LineItem("Más sed",Orange);
            if(n.Hangover>=30)LineItem("Recuperas energía más despacio",Orange);
            if(n.Hangover>=70)LineItem("Cansancio y pasos más lentos",Orange);
            if(n.Alcohol>=85 || n.Hangover>=90)LineItem("No puedes correr",Red);
            if(lines==0)LineItem("Sin penalizaciones",Mint);
            Text(88,555,1104,39,"Comer ralentiza la absorción. El café y las energéticas no reducen el alcohol.",17,White,false);
            Text(88,600,1104,40,"En Ajustes, desactiva Balanceo para evitar el movimiento de cámara y la visión doble, o Destellos para reducir los efectos visuales.",16,Mist,false);
        }
    }
}
