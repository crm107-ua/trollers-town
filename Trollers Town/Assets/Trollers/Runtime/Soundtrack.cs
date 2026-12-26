using System;
using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    // All sounds are rendered locally. Music wraps note tails and echoes into
    // the first bar, avoiding the silence a sampled loop would otherwise leave.
    public sealed partial class Soundtrack : IDisposable
    {
        const int Rate = 22050;
        const double Tau = Math.PI * 2;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        readonly Transform mixer;
        readonly AudioSource fx, notices, menu, party, street, dark, strings, alarm;
        readonly System.Random rng = new System.Random(2712);
        readonly float[] sine = new float[4096];
        float[] samples;
        int foot;
        float lastBreath = -2f;
        double Rand() => rng.NextDouble();
        float Wave(double cycle) => sine[(int)(cycle * 4096) & 4095];
        static double Hz(int note) => 440 * Math.Pow(2, (note - 69) / 12.0);

        public Soundtrack(Transform parent)
        {
            mixer = new GameObject("Radio · One More Friday").transform;
            mixer.SetParent(parent, false);
            for (int i = 0; i < sine.Length; i++) sine[i] = (float)Math.Sin(Tau * i / sine.Length);
            Effects();
            Ambience();
            samples = null;
            fx = Bus(null);
            notices = Bus(null);
            notices.name = "Menú y avisos";
            menu = Bus(null);
            strings = Bus(null);
            alarm = Bus(null);
            party = Bus(null);
            printing = new Partitura(Receive).Render().GetEnumerator();
            party.spatialBlend = .85f;
            party.dopplerLevel = 0;
            party.rolloffMode = AudioRolloffMode.Linear;
            party.minDistance = 5;
            party.maxDistance = 48;
            street = Bus("Costeretes");
            dark = Bus("Madrugada");
        }

        AudioSource Bus(string name)
        {
            var a = new GameObject(name ?? "Efectos").AddComponent<AudioSource>();
            a.transform.SetParent(mixer, false);
            a.playOnAwake = false;
            a.volume = 0;
            if (name != null) { a.clip = clips[name]; a.loop = true; }
            return a;
        }

        public void Play(string id)
        {
            if ((id is "tin" or "clink" or "shatter" or "rustle" or "splashCup") && !clips.ContainsKey(id))
            {
                Begin(.24);Air(0,.1,.6,.003,.27);Note(0,.2,710,.22,350);Save("tin",.3f);
                Begin(.35);Note(0,.31,1320,.21,1315);Save("clink",.3f);
                Begin(.6);Air(0,.32,.88,.002,.25);
                for(int i=0;i<8;i++)Note(.04*i,.22,1370+i*273,.11,1150+i*240);
                Save("shatter",.48f);
                Begin(.22);Air(0,.14,.72,.01,.12);Save("rustle",.25f);
                Begin(.44);Air(0,.34,.33,.06,.22);Note(.09,.16,280,.11,580);Save("splashCup",.28f);
            }
            if ((id is "retch" or "ring" or "groan") && !clips.ContainsKey(id)) SymptomSounds();
            if (id == "step") id = "step" + ((foot++) & 3);
            if (id == "breath")
            {
                if (Time.unscaledTime - lastBreath < .84f) return;
                lastBreath = Time.unscaledTime;
            }
            var channel = id switch {
                "click" or "switch" or "coin" or "radio" or "reward" or
                "heart" or "bell" or "horde" or "laststand" => notices,
                _ => fx
            };
            if (channel.volume > 0 && clips.TryGetValue(id, out var clip)) channel.PlayOneShot(clip);
        }

        static void Fade(AudioSource a, float target, float speed)
        {
            a.volume = Mathf.MoveTowards(a.volume, Mathf.Clamp01(target), Time.unscaledDeltaTime * speed);
            if (target > 0 && !a.isPlaying) a.Play();
            if (a.volume <= 0 && target <= 0 && a.isPlaying) a.Stop();
        }

        // A shot or an infected voice may already be sounding when the
        // player opens settings. Apply changes to active spatial voices too.
        static void ScaleVoices(AudioSource[] channels, float scale)
        {
            if (channels == null) return;
            foreach (var a in channels) {
                if (!a) continue;
                if (scale <= 0) a.Stop();
                else if (a.isPlaying) a.volume *= scale;
            }
        }

        // Apply preferences before processing incoming multiplayer events.
        public void SetEffects(float effectsVol, float noticesVol)
        {
            float previous = fx.volume;
            if (previous != effectsVol) {
                if (previous > 0) {
                    ScaleVoices(weaponChannels, effectsVol / previous);
                    ScaleVoices(calls, effectsVol / previous);
                }
                if (effectsVol <= 0) fx.Stop();
                fx.volume = effectsVol;
            }
            if (notices.volume != noticesVol) {
                if (noticesVol <= 0) notices.Stop();
                notices.volume = noticesVol;
            }
        }

        public void Tick(bool title, bool speaker, bool live, float minutes,
            float ambientVol, float musicVol, Vector3 camera, Vector3 source)
        {
            // Silence overrides slow musical crossfades immediately. Leave
            // the three synchronized stems running at zero for re-entry.
            if (musicVol <= 0) menu.volume = strings.volume = alarm.volume = party.volume = 0;
            if (ambientVol <= 0) {
                street.volume = dark.volume = 0;
                if (alley) alley.volume = 0;
            }
            party.transform.position = source;
            float range = 1 - Mathf.InverseLerp(30, 47, Vector3.Distance(camera, source));
            float lights = cooperative ? 0 : 1 - Mathf.InverseLerp(140, 240, minutes);
            HordeBed(live,ambientVol);
            float audible = speaker && live && party.clip ? range : 0;
            Ensemble(title, live, musicVol, audible);
            if (party.clip) Fade(party, .83f * musicVol * audible, 1.24f);
            Fade(street, live ? ambientVol * lights : 0, .6f);
            Fade(dark, live ? ambientVol * (1 - lights) * (1 - Mathf.InverseLerp(505, 540, minutes)) : 0, .6f);
        }

        public void Dispose()
        {
            printing?.Dispose(); printing=null;
            if (mixer) UnityEngine.Object.Destroy(mixer.gameObject);
            foreach (var clip in clips.Values) if (clip) UnityEngine.Object.Destroy(clip);
            clips.Clear();
        }

        void Begin(double length) => samples = new float[(int)Math.Round(length * Rate)];
        void Save(string key, float level, bool stereo = false)
        {
            float peak = .001f;
            for (int i=0; i<samples.Length; i++) peak = Math.Max(peak, Math.Abs(samples[i]));
            float gain = level / peak;
            int len = samples.Length;
            float[] data = stereo ? new float[len * 2] : samples;
            for (int i=0; i<len; i++)
            {
                float mono = gain * samples[i];
                if (!stereo) { samples[i] = mono; continue; }
                float side = gain * .124f * (samples[(i+len-413)%len] - samples[(i+len-896)%len]);
                data[2*i] = mono + side;
                data[2*i+1] = mono - side;
            }
            var clip = AudioClip.Create(key, len, stereo ? 2 : 1, Rate, false);
            clip.SetData(data, 0);
            clips.Add(key, clip);
        }

        // Exponentially damped oscillators with a short independent attack,
        // pitch glide and optional formants for strings or guttural calls.
        void Note(double at, double length, double hz, double amp, double endHz = 0,
            double attack = .003, int voice = 0)
        {
            int start = (int)(at * Rate);
            int count = (int)(length * Rate);
            double gain = amp, decay = Math.Exp(-5.4 / count), phase = 0;
            double freq = hz / Rate, delta = ((endHz == 0 ? hz : endHz) / Rate - freq) / count;
            double slope = 1.0 / (attack * Rate);
            for (int i=0; i<count; i++)
            {
                double v = Wave(phase);
                if (voice == 1) v += .34 * Wave(phase * 2.003) + .21 * Wave(phase * 3.001) + .077 * Wave(phase * 5.005);
                if (voice == 2) v += .6 * Wave(phase * 3.02) + .88 * Wave(phase * 5.01)
                    + .45 * Wave(phase * 7) + .39 * Wave(phase * 9.02);
                if (voice == 3) v = Math.Tanh(1.7 * v + .45 * Wave(phase * 2));
                samples[(i + start) % samples.Length] += (float)(gain * v * Math.Min(1, i*slope));
                phase += freq * (voice == 2 ? 1 + .14 * Wave(i * 19.0 / Rate) : 1);
                freq += delta;
                gain *= decay;
            }
        }

        void Air(double at, double length, double amp, double lo, double hi, double attack = .003)
        {
            double fast=0, slow=0, gain=amp;
            int start=(int)(at*Rate), count=(int)(length*Rate);
            double decay=Math.Exp(-4.4/count), slope=1.0/(Rate*attack);
            for (int i=0;i<count;i++)
            {
                double x = 2*Rand()-1;
                fast += hi*(x-fast); slow += lo*(x-slow);
                samples[(start+i)%samples.Length] += (float)((fast-slow)*gain*Math.Min(1, i*slope));
                gain *= decay;
            }
        }

        void Effects()
        {
            for (int i=0;i<4;i++)
            {
                Begin(.255);
                Air(0,.134,.72,.01,.29); Air(.047,.151,.32,.11,.44);
                Note(0,.16,110+10*i,.32,48); Note(.039,.11,204-9*i,.1,80);
                Save("step"+i,.24f);
            }
            Begin(.61);Air(0,.084,.78,.024,.91);Air(.034,.32,.5,.005,.14);
            Note(0,.32,210,.94,36);Note(.015,.16,1734,.22,144);Save("pulse",.69f);
            Begin(.86); Air(0,.134,.85,.018,.96);Note(0,.43,145,.96,31);Air(.034,.449,.62,.005,.14);
            Air(.122,.36,.15,.062,.28);Note(.024,.20,890,.23,65);Save("boom",.76f);
            Begin(.29); Air(0,.079,.91,.14,.95);Note(0,.11,310,.69,87);Air(.04,.152,.39,.03,.18);Save("snap",.58f);
            Begin(.94); Air(0,.77,1,.05,.22,.21); Air(.42,.51,.5,.1,.38,.12); Save("breath",.27f);
            Begin(.38);
            for(int i=0;i<23;i++) Air(.013*i,.026,.55,.13,.78);
            Note(.01,.31,431,.15,1550); Save("zip",.42f);
            Begin(.27); Note(0,.22,132,.95,39); Air(0,.18,.7,.045,.36); Save("hit",.65f);
            Begin(.08); Note(0,.066,960,.8,410); Air(0,.04,.65,.25,.96); Save("click",.28f);
            Begin(.16); Air(0,.05,.94,.06,.65); Air(.042,.083,.9,.09,.81); Note(.04,.09,380,.45,177); Save("switch",.39f);
            Begin(.72); Note(0,.44,1412,.52); Note(.031,.37,2093,.32); Note(.143,.51,1644,.31); Save("glass",.32f);
            Begin(.58); Note(0,.2,880,.57); Note(.091,.432,1318,.67); Save("coin",.39f);
            Begin(.88); Air(0,.28,1,.11,.99);
            for(int i=0;i<31;i++) Note(.51*Rand()*Rand(),.1+.23*Rand(),1540+2600*Rand(),.22);
            Save("break",.64f);
            Begin(1.17);
            for(int i=0;i<2;i++)
            {
                double at=i*.26;
                Note(at,.069,780,.93,240); Air(at,.047,1,.11,.96);
                Note(at+.052,.29,382,.22,175);
            }
            Note(0,1.14,106,.29,45,.11); Save("double",.77f);
            Begin(1.2);
            Air(0,.31,.44,.03,.87); Air(.85,.28,.32,.09,.48);
            Note(.07,.53,715,.42,715,.017,3); Note(.41,.6,953,.42,953,.017,3); Save("radio",.53f);
            Begin(1.44);
            for(int i=0;i<2;i++)
            {
                double at = i*.57;
                Note(at,.68,158-i*33,1,71,.072,2); Air(at,.53,1.7,.04,.34,.07);
                Note(at+.08,.73,82,.64,51,.046);
            }
            Save("quack",.82f);
            Begin(1.74);
            int j=0;
            foreach(int m in new[]{62,69,72,76,81}) Note((j++)*.121,1.22,Hz(m),.47,0,.009,1);
            Save("reward",.57f);
            Begin(1.17); Air(0,1,.57,.07,.53,.26);
            for(int i=0;i<21;i++){double f=321+Rand()*820;Note(.044*i,.14,f,.21,1.8*f,.013);}
            Save("water",.41f);
            Begin(.35);
            Air(0,.082,.65,.25,.95);Air(.037,.12,.43,.09,.75);
            Air(.15,.16,.32,.025,.27);Save("bite",.34f);
        }

        // Solo se generan al primer síntoma de El viernes, después del ambiente común.
        void SymptomSounds()
        {
            Begin(1.2);Note(0,.45,109,.34,59);Air(.18,.75,.9,.03,.43,.09);Save("retch",.42f);
            Begin(.91);Note(0,.85,1650,.065,1540);Save("ring",.18f);
            Begin(1.12);Air(0,.36,.4,.01,.17);Air(.46,.52,.65,.02,.28);Note(.5,.4,120,.18,81);Save("groan",.34f);
            samples=null;
        }

        // Keep three phase-locked parts running at 80 bpm. Distance and the
        // game state only affect their faders. The park has its own spatial
        // arrangement and the same leitmotif in a different tempo.
        IEnumerator<int> printing;
        readonly System.Diagnostics.Stopwatch work=new System.Diagnostics.Stopwatch();
        bool playing,cooperative,network,ended,resting;
        float pressure,interlude,relief,returnBeat,stillness;
        public void Score(bool online,bool coop,float danger,float pauseSeconds,bool defeat)
        {
            network=online;cooperative=coop;
            pressure=Mathf.Clamp01(danger);
            ended=defeat;
            bool rest=coop&&pauseSeconds>0&&!ended;
            if(resting&&!rest&&coop&&!ended)returnBeat=1;
            if(rest||!coop||ended)returnBeat=0;
            resting=rest;
            interlude=rest?Mathf.Clamp01(1-pauseSeconds/4):0;
        }

        void Receive(int layer,string id,float[] pcm,int channels)
        {
            var a=layer==0?menu:layer==1?strings:layer==2?alarm:party;
            var clip=AudioClip.Create(id,pcm.Length/channels,channels,Partitura.Rate,false);
            clip.SetData(pcm,0);
            clips.Add(id,clip);
            a.name=id;a.clip=clip;a.loop=true;
        }
        void PrepareMusic()
        {
            if(printing==null)return;
            work.Restart();
            for(int j=0;j<20;j++){
                if(!printing.MoveNext()){
                    printing.Dispose();printing=null;
                    break;
                }
                if(work.ElapsedTicks>System.Diagnostics.Stopwatch.Frequency/420)break;
            }
            work.Stop();
        }
        static void Blend(AudioSource a,float target,float dt,float up,float down)
        {
            float k=target>a.volume?up:down;
            a.volume=Mathf.Lerp(a.volume,Mathf.Clamp01(target),1-Mathf.Exp(-k*dt));
        }
        void Ensemble(bool title,bool live,float volume,float nearby)
        {
            PrepareMusic();
            if(!playing){
                if(!alarm.clip)return;
                // Both 48s parts divide the 96s string cycle exactly.
                menu.Play();strings.Play();alarm.Play();
                playing=true;
            }
            float dt=Mathf.Clamp(Time.unscaledDeltaTime,0,.074f);
            float gain=volume*(title?1:live||network?.97f:.32f)*(1-.94f*nearby);
            relief=Mathf.Lerp(relief,resting?1:0,1-Mathf.Exp(-2*dt));
            returnBeat=Mathf.Max(0,returnBeat-dt*.24f);
            stillness=Mathf.MoveTowards(stillness,ended?1:0,dt*.57f);
            float force=title?0:Mathf.Clamp01(pressure*.91f+
                (cooperative?.17f:network?.088f:0));
            if(resting)force=.28f*interlude;
            force=Mathf.Max(force,.69f*returnBeat);
            if(ended)force=0;
            float keys=title?.79f:Mathf.Lerp(network?.43f:.48f,.79f,relief)*(1-.84f*force);
            float bed=title?.32f:Mathf.Lerp(.29f,.42f,force)+.046f*relief;
            if(ended){keys=.065f+.24f*stillness;bed=.42f-.24f*stillness;}
            Blend(menu,gain*keys,dt,1.58f,2.4f);
            Blend(strings,gain*bed,dt,1.25f,1.64f);
            Blend(alarm,gain*force*.83f,dt,3.8f,ended?5.4f:1.55f);
        }

        void Ambience()
        {
            Begin(17);
            for(int i=0;i<40;i++) Air(Rand()*17,5,.53,.002,.07,.42);
            for(int i=0;i<3;i++)
            {
                double at=5.6*i+.51;
                Note(at,4,102,.127,75,.91,1);
                Air(at,4,.4,.028,.29,.86);
                for(int j=0;j<3;j++) Note(at+2.7+j*.19,.19,1690+Rand()*400,.018,2380,.029);
            }
            Save("Costeretes",.13f,true);
            Begin(21);
            for(int i=0;i<33;i++) Air(Rand()*21,7,.53,.001,.038,.72);
            Note(0,19,55,.26,54,2.1);Note(9,17,56,.19,55,2.8);
            for(int j=0;j<4;j++) Note(5+j*.29,3.8,218+Rand()*11,.042,180,.09);
            Save("Madrugada",.14f,true);
        }
    }
}
