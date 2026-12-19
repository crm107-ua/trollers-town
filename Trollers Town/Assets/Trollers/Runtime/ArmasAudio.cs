using System;
using UnityEngine;

namespace TT
{
    // Five original synthetic reports. A short pressure transient, a tuned
    // low body, mechanical return and an outdoor tail have separate envelopes.
    public sealed partial class Soundtrack
    {
        readonly AudioSource[] weaponChannels=new AudioSource[16];
        readonly AudioClip[] reports=new AudioClip[5],surfaces=new AudioClip[7];
        readonly System.Random timbre=new System.Random(1791);
        int weaponVoice;
        static readonly float[] tone={139,78,194,88,116},span={.56f,.92f,.45f,1.24f,.72f},
            mechanical={.064f,.132f,.079f,.23f,.088f},level={.71f,.91f,.65f,.92f,.79f};

        AudioClip PrintSound(string key,float[] sound,float volume)
        {
            float peak=.001f;
            for(int j=0;j<sound.Length;j++)peak=Math.Max(peak,Math.Abs(sound[j]));
            float scale=volume/peak;
            for(int j=0;j<sound.Length;j++)sound[j]*=scale;
            var clip=AudioClip.Create(key,sound.Length,1,Rate,false);
            clip.SetData(sound,0);
            clips.Add(key,clip);
            return clip;
        }
        AudioClip Report(int id)
        {
            var a=new float[(int)(Rate*span[id])];
            double hz=tone[id],phase=0,lo=0,hi=0,snap=0,echo=0;
            double air=1,body=1,bend=1;
            double decay=Math.Exp(-7.3/(span[id]*Rate)),pressure=Math.Exp(-25.5/(span[id]*Rate));
            double slide=Math.Exp(-91.0/Rate),fast=Math.Exp(-134.0/Rate);
            double front=1;
            int moving=(int)(mechanical[id]*Rate);
            int wall=(int)(Rate*(.083+id*.0089)),side=wall+1279;
            for(int j=0;j<a.Length;j++){
                double noise=timbre.NextDouble()*2-1;
                hi+=(.53+id*.071)*(noise-hi);
                lo+=(.072+id*.016)*(noise-lo);
                snap+=.34*(noise-snap);
                phase+=hz*(.62+1.79*bend)/Rate;
                double sound=(Wave(phase)+.42*Wave(phase*1.516)+.19*Wave(phase*3.71))*body*.76;
                sound+=(hi-lo)*(.52*body+.98*front)+lo*air*2.9;
                if(id==1&&j==426){front=.97;body=.84;bend=.92;}
                if(id==3)sound+=.42*front*Wave(phase*9.38)+.62*air*lo;
                if(j==moving||j==moving+372)front=.36;
                if(j>=moving)sound+=front*(.31*Wave(phase*8.17)+2.69*snap);
                double reflection=(j>=wall?a[j-wall]*.24:0)+(j>=side?a[j-side]*.135:0);
                echo+=.46*(reflection-echo);
                sound+=echo;
                a[j]=(float)(sound/(1+.53*Math.Abs(sound))*Math.Min(1,j/7.0)*Math.Min(1,(a.Length-j-1)/682.0));
                body*=pressure;front*=fast;air*=decay;bend*=slide;
            }
            return PrintSound("Arsenal · "+id,a,level[id]);
        }
        AudioClip SurfaceSound(int type)
        {
            bool metal=type==3,wood=type==4;
            int count=(int)((metal?.48:wood?.27:.22)*Rate);
            var a=new float[count];
            double tap=1,sand=1,low=0,ring=1;
            double drift=Math.Exp(-10.0/count),dry=Math.Exp(-47.0/count);
            for(int j=0;j<count;j++){
                double t=(double)j/Rate,x=timbre.NextDouble()*2-1;
                low+=(type==5?.12:.36)*(x-low);
                double s=low*sand+(x-low)*tap*.88;
                if(metal)s+=(.51*Wave(2143*t)+.32*Wave(3764*t)+.23*Wave(1284*t))*ring;
                else if(wood)s+=.45*Wave(233*t)*sand;
                else if(type==2)s+=.32*Wave(438*t)*tap;
                else if(type==6)s=low*sand*2.7+.23*Wave(510*t+3250*t*t)*tap;
                if(j==821||j==1347||j==1786)tap=.22;
                a[j]=(float)(s*Math.Min(1,j*.14)*Math.Min(1,(count-j-1)*.008));
                tap*=dry;sand*=drift;ring*=.9994;
            }
            return PrintSound("Impacto · "+type,a,metal?.37f:.28f);
        }
        void ProjectSound(AudioClip clip,Vector3 position,bool near,float volume,float pitch)
        {
            if(fx.volume<=0)return;
            int i=weaponVoice++&15;
            var a=weaponChannels[i];
            if(!a){
                a=weaponChannels[i]=Bus(null);
                a.name="Eco en la calle";
                a.dopplerLevel=0;
                a.rolloffMode=AudioRolloffMode.Logarithmic;
                a.maxDistance=95;
            }
            a.Stop();a.transform.position=position;a.clip=clip;
            a.volume=fx.volume*volume;
            a.pitch=pitch+(float)(timbre.NextDouble()-.5)*.084f;
            a.spatialBlend=near?0:1;
            a.minDistance=volume<.8f?4:8;
            a.Play();
        }
        internal void ShotSound(int id,Vector3 position,bool local)
        {
            if(!reports[id])reports[id]=Report(id);
            ProjectSound(reports[id],position,local,local?1:.87f,1);
        }
        internal void ImpactSound(int type,Vector3 point,float weight)
        {
            if(!surfaces[type])surfaces[type]=SurfaceSound(type);
            ProjectSound(surfaces[type],point,false,Mathf.Min(.78f,weight*.64f),1.08f-weight*.081f);
        }
    }
}
