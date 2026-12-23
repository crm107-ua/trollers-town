using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace TT
{
    // Datos visuales en metros locales. Ver Tools/Cartografia/aceras.py.
    [Serializable] internal sealed class AcerasIbi
    {
        [Serializable] internal sealed class Banda
        {
            public float[] xz;
            internal Vector2 Punto(int i)=>new Vector2(xz[i],xz[i+1]);
            internal bool Contiene(Vector2 p)
            {
                float Lado(Vector2 a,Vector2 b)=>(b.x-a.x)*(p.y-a.y)-(b.y-a.y)*(p.x-a.x);
                for(int i=4;i<xz.Length;i+=4){
                    var a=Punto(i-4);var b=Punto(i-2);var c=Punto(i+2);var d=Punto(i);
                    float signo=Sign(Lado(a,b));
                    if(signo*Lado(b,c)>=0&&signo*Lado(c,d)>=0&&signo*Lado(d,a)>=0)return true;
                }
                return false;
            }
        }
        [Serializable] internal sealed class Zona
        {
            public string nombre;
            public Banda[] bandas;
            public float[] arboles,postes;
        }
        public Zona[] zonas;
        internal static Zona[] Leer()
        {
            var recurso=Resources.Load<TextAsset>("AcerasIbi");
            return recurso?JsonUtility.FromJson<AcerasIbi>(recurso.text).zonas:Array.Empty<Zona>();
        }
    }

    internal sealed partial class FacadeRelief
    {
        void AceraFoto(AcerasIbi.Banda banda)
        {
            var datos=banda.xz;
            Vector2 Punto(int i)=>banda.Punto(i);
            // Reutilizar la última sección para que no se abran las curvas.
            var fila=new Vector3[8];var anterior=new Vector3[8];
            void Corte(Vector2 borde,Vector2 fondo,bool primero)
            {
                var canto=Vector2.MoveTowards(borde,fondo,.16f);
                for(int k=0;k<fila.Length;k++){
                    var p=k==0?borde:Vector2.Lerp(canto,fondo,(k-1)/6f);
                    fila[k]=PuntoJV(p,k==0?.026f:.031f);
                    if(primero||k==0)continue;
                    BandaJV(anterior[k-1],fila[k-1],fila[k],anterior[k],
                        k==1?0xBCAF99:0xB9AA98,k==1?Marble:Loseta);
                }
                var tmp=fila;fila=anterior;anterior=tmp;
            }
            Corte(Punto(0),Punto(2),true);
            for(int i=4;i<datos.Length;i+=4){
                var a=Punto(i-4);var b=Punto(i-2);var c=Punto(i);var d=Punto(i+2);
                int n=CeilToInt(Max(Vector2.Distance(a,c),Vector2.Distance(b,d))/.52f);
                for(int j=1;j<=n;j++)Corte(Vector2.Lerp(a,c,(float)j/n),Vector2.Lerp(b,d,(float)j/n),false);
            }
        }

        void AlcorquesFoto(AcerasIbi.Zona zona)
        {
            var puntos=zona.arboles;
            for(int i=0;i<puntos.Length;i+=3){
                var p=new Vector2(puntos[i],puntos[i+1]);
                if(!Array.Exists(zona.bandas,b=>b.Contiene(p)))continue;
                Vector3 Aro(int j,float radio,float y){
                    float a=PI*j/8;
                    return PuntoJV(p+radio*new Vector2(Cos(a),Sin(a)),y);
                }
                for(int j=0;j<16;j++){
                    var a=Aro(j,.44f,.039f);var b=Aro(j+1,.44f,.039f);
                    BandaJV(Aro(j,.02f,.039f),a,b,Aro(j+1,.02f,.039f),0x554937,0);
                    BandaJV(a,b,Aro(j+1,.51f,.044f),Aro(j,.51f,.044f),0x80766B,Marble);
                }
            }
        }

        void AlumbradoFoto(float[] puntos)
        {
            r=Vector3.right;f=Vector3.back;
            for(int i=0;i<puntos.Length;i+=2){
                o=PuntoJV(new Vector2(puntos[i],puntos[i+1]),.02f);
                if(o.y< -90)continue;
                // Modelo estimado de columna vial. Ningún obstáculo de red.
                Pipe(Iron,o-U*.08f,o+U*.52f,.14f);
                Pipe(0x64665F,o+U*.48f,o+U*6.28f,.071f);
                Box(Iron,0,6.24f,.27f,.34f,.13f,.61f,Metal);
                Box(0xF5E9C9,0,6.19f,.24f,.28f,.051f,.49f,14);
            }
        }
    }
}
