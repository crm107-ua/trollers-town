using System;
using UnityEngine;
namespace TT
{
    public sealed partial class Soundtrack
    {
        AudioSource[] calls;
        AudioSource alley;
        int nextCall;
        void HordeBed(bool audible,float volume)
        {
            if(!alley)return;
            // Keep space for close calls and gunfire when the crowd closes in.
            float gain=ended?.12f:resting?.91f:.75f-.48f*pressure;
            Fade(alley,cooperative&&audible?volume*gain:0,.81f);
        }
        void Alley()
        {
            // A draught under a shutter, two metallic knocks with very
            // different distances, then a slow answering wail in the alley.
            Begin(19.7);
            for(int j=0;j<7;j++){
                double t=2.83*j+.8;
                Air(t,6.7,.64,.0027,.046,1.08);
                Note(t+.11,5.1,79.8+j%3*3,.115,69,.81);
            }
            for(int j=0;j<2;j++){
                double t=4.79+j*.533,a=j==0?.79:.37;
                Air(t,.33,a,.008,.14,.006);
                Note(t,1.57,182,a*.31,172,.013,1);
                Note(t+.013,3.8,377,a*.132,375,.018);
                Note(t+.008,2.1,838,a*.067,827,.006);
                Air(t+.117,.61,a*.29,.009,.16,.013);
            }
            Note(11.25,4.3,211,.109,139,.68,1);
            Note(11.39,4.9,217,.124,113,.69,1);
            Note(11.58,4.9,426,.034,206,.48);
            Air(12.13,3.75,.4,.037,.119,.47);
            Save("Persiana",.245f);
            alley=Bus("Persiana");
        }
        float lastCry=-2;
        // Parallel formants driven by a jittered double pulse and turbulent
        // breath. All buffers are generated once, not on the render path.
        struct Throat
        {
            double back,prev;
            public double Filter(double signal,double hz,double width)
            {
                double d=1-width/Rate;
                double response=signal*(1-d)+2*d*WaveCos(hz/Rate)*prev-d*d*back;
                back=prev;prev=response;return response;
            }
            static double WaveCos(double phase)=>Math.Cos(Tau*phase);
        }
        void Voice(int variant)
        {
            bool strike=variant>=4;
            Begin(variant==7?.96:strike?.65:1.55+Rand()*.63);
            var throat=new Throat();var mouth=new Throat();var hiss=new Throat();
            double phase=0,wind=0,jitter=0,weight=0,pitch=57+Rand()*27;
            for(int i=0;i<samples.Length;i++){
                double t=(double)i/Rate,s=(double)i/samples.Length;
                double jaw=Math.Sin(Math.PI*Math.Pow(s,strike?.52:1.06));
                double noise=Rand()*2-1;
                wind+=.38*(noise-wind);jitter+=.006*(noise-jitter);
                double inhale=Math.Max(0,1-s*7);
                double drop=variant==7?1.32-.91*s:variant==1||variant==5?1.31:variant==2?.82:1;
                double hz=pitch*drop*(.85+.42*jaw+.053*Wave(4*t)+.06*Wave(29*t)+jitter*1.5);
                phase+=hz*(strike?1.52:1)/Rate;
                double pulse=Math.Pow(Math.Max(0,Wave(phase)),5)+.46*Wave(phase*.501);
                double grain=1+.28*Wave(33*t)+.29*Wave(17*t)+.11*Wave(t*71);
                double rasp=.52+.48*Wave(phase*.25+variant);
                double source=pulse*grain*(1-inhale)*(.82+.34*rasp)+wind*(.19+.41*inhale+.18*(1-jaw)+.15*rasp);
                double vowel=throat.Filter(source,298+322*jaw+variant*9,250)
                    +mouth.Filter(source,1295-314*jaw+variant*58,355)*.76
                    +hiss.Filter(wind,2480+235*jaw,745)*(.10+inhale*.23);
                weight+=.012*(pulse-weight);
                double env=Math.Min(1,s*(strike?42:16))*Math.Pow(1-s,.76)*(.4+.70*jaw);
                samples[i]=(float)(Math.Tanh((vowel*5+(pulse-weight)*.21)*1.8)*env);
            }
            Air(.05,.46,.115,.008,.28);
            if(strike){Note(.03,.24,134,.21,39);Air(.074,.21,.33,.15,.87);}
            for(int i=3201;i<samples.Length;i++)samples[i]+=samples[i-3201]*.135f+samples[i-1387]*.077f;
            Save("infectado"+variant,.65f);
        }
        public void Invasion()
        {
            if(calls!=null)return;
            calls=new AudioSource[8];
            for(int j=0;j<calls.Length;j++){
                Voice(j);
                var a=calls[j]=Bus(null);
                a.name="Voz en la calle";
                a.spatialBlend=1;a.dopplerLevel=0;a.rolloffMode=AudioRolloffMode.Linear;
                a.minDistance=2;a.maxDistance=28;
            }
            Begin(2.5);
            Note(0,2.38,217,.64,214,.006,1);Note(.01,2.39,325,.42,324,.02,1);Note(.012,2,557,.3,554,.004,1);
            Note(.14,2.2,86,.74,38,.016,3);Air(0,.82,.22,.07,.63);Save("bell",.72f,true);
            Begin(2.8);
            for(int i=0;i<3;i++){
                Note(i*.177,2.1,136-i*27,.9,42,.014,3);
                Air(i*.177,1,.55,.013,.21);
            }
            Note(.5,2.26,238,.46,61,.19,2);Save("horde",.66f,true);
            Begin(3.65);
            for(int i=0;i<4;i++)Note(i*.32,2.2,245-i*44,.45,72-i*10,.073,1);
            Air(.12,3,.32,.001,.1);Save("laststand",.62f,true);
            Begin(.49);Note(.004,.25,92,.68,39,.019);Note(.181,.26,83,.51,36,.024);Save("heart",.54f);
            Alley();
            samples=null;
        }
        public void Growl(Vector3 pos,int variant,float volume)
        {
            if(calls==null||fx.volume==0)return;
            if(variant<4&&Time.unscaledTime-lastCry<.47f)return;
            lastCry=Time.unscaledTime;
            var a=calls[nextCall++%calls.Length];
            a.transform.position=pos+Vector3.up*1.42f;
            a.pitch=.89f+.20f*(float)Rand();
            a.volume=volume*fx.volume;
            a.clip=clips["infectado"+variant];
            a.Play();
        }
        public void SilenceHorde()
        {
            if(calls==null)return;
            if(alley){alley.Stop();alley.volume=0;}
            foreach(var voice in calls)if(voice)voice.Stop();
        }
    }
}
