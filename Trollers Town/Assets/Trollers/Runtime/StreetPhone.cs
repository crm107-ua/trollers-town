using UnityEngine;

namespace TT
{
    public sealed partial class Friday
    {
        bool streetTab;
        int streetPage;
        void StreetOverlay()
        {
            if(Event.current.type!=EventType.Repaint || Street==null)return;
            gente?.Reactions();
            if(Power>0)
            {
                Box(530,409,220,35,Ink);
                Center(530,409,220,30,"Fuerza de lanzamiento",16,Peach);
                Box(530,439,220*Power,5,Mint);
            }
            if(Street.Suspicion<20)return;
            var color=Street.Suspicion>=60?Red:Orange;
            Box(24,123,212,37,Ink);
            for(int i=-3;i<=3;i++)
            {
                float width=26-4*Mathf.Abs(i);
                Box(48-width/2,140+i*2,width,2,color);
            }
            Box(44,137,8,8,Ink);
            Text(74,126,160,29,Street.State,15,color);
        }

        void StreetPhone()
        {
            var list=Street.History;
            int pages=Mathf.Max(1,(list.Count+5)/6);
            Text(759,136,422,35,"SOSPECHA    /    "+Mathf.RoundToInt(Street.Suspicion)+" %",20,Mint);
            Box(88,189,1104,64,Slate);
            Text(107,195,322,29,Street.State,19,Peach);
            Box(107,231,280,5,Ink);Box(107,231,Street.Suspicion*2.8f,5,Orange);
            Text(440,202,742,38,"Envases   "+Street.Generated+"       Recogidos   "+Street.Picked+
                "       Depositados   "+Street.Disposed+"       Con testigos   "+Street.Seen,17,White);
            if(list.Count==0)Center(88,346,1104,60,"Sin infracciones esta noche",21,Mist);
            for(int i=0;i<6;i++)
            {
                int index=list.Count-1-streetPage*6-i;
                if(index<0)break;
                var e=list[index];
                float y=267+i*48;
                Box(88,y,1104,43,Slate);
                Text(107,y,85,43,$"{e.minute/60:00}:{e.minute%60:00}",17,Mint);
                Text(201,y,323,43,e.Title,17,Peach);
                Text(530,y,145,43,e.Severity==Seriousness.Minor?"Leve":e.Severity==Seriousness.Moderate?"Moderada":"Grave",16,Mist);
                Text(686,y,302,43,e.witnesses>0?"Te han visto   ·   "+e.witnesses:e.heard>0?"Solo ruido":"Sin testigos",16,e.witnesses>0?Orange:White);
                if(e.Collected)Text(995,y,174,43,"Recogido",16,Mint);
            }
            Text(88,572,705,42,"Solo la policía puede multarte si te pilla.",17,Mist,false);
            if(pages==1)return;
            if(streetPage>0 && Button(801,570,120,44,"Anterior"))streetPage--;
            Center(921,570,130,44,(streetPage+1)+" / "+pages,17,White);
            if(streetPage+1<pages && Button(1051,570,141,44,"Siguiente"))streetPage++;
        }
    }
}
