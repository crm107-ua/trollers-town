using System;
using System.Collections.Generic;
using UnityEngine;

namespace TT
{
    // All sounds are rendered locally. Music wraps note tails and echoes into
    // the first bar, avoiding the silence a sampled loop would otherwise leave.
    public sealed class Soundtrack : IDisposable
    {
        const int Rate = 22050;
        const double Tau = Math.PI * 2;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        readonly Transform mixer;
        readonly AudioSource fx, menu, party, street, dark;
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
            Compose(false);
            Compose(true);
            Ambience();
            samples = null;
            fx = Bus(null);
            menu = Bus("La Palla");
            party = Bus("Derramador");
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
            if (id == "step") id = "step" + ((foot++) & 3);
            if (id == "breath")
            {
                if (Time.unscaledTime - lastBreath < .84f) return;
                lastBreath = Time.unscaledTime;
            }
            if (clips.TryGetValue(id, out var clip)) fx.PlayOneShot(clip);
        }

        static void Fade(AudioSource a, float target, float speed)
        {
            a.volume = Mathf.MoveTowards(a.volume, Mathf.Clamp01(target), Time.unscaledDeltaTime * speed);
            if (target > 0 && !a.isPlaying) a.Play();
            if (a.volume <= 0 && target <= 0 && a.isPlaying) a.Stop();
        }

        public void Tick(bool title, bool speaker, bool live, float minutes, float effectsVol,
            float musicVol, Vector3 camera, Vector3 source)
        {
            fx.volume = effectsVol;
            party.transform.position = source;
            float range = 1 - Mathf.InverseLerp(30, 47, Vector3.Distance(camera, source));
            float lights = 1 - Mathf.InverseLerp(140, 240, minutes);
            Fade(menu, title ? musicVol : 0, 1.1f);
            Fade(party, speaker && live ? musicVol * range : 0, 3f);
            Fade(street, live ? effectsVol * lights : 0, .6f);
            Fade(dark, live ? effectsVol * (1 - lights) * (1 - Mathf.InverseLerp(505, 540, minutes)) : 0, .6f);
        }

        public void Dispose()
        {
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
        }

        void Pluck(double at, int midi, double level, double length)
        {
            double f = Hz(midi) * (.998 + .004*Rand());
            Note(at,length,f,level,0,.005,1);
            Note(at+.004,length*.62,f*1.004,level*.29,0,.003);
            Air(at,.036,level*.29,.06,.53);
        }

        void Compose(bool dance)
        {
            // D minor / C6 / Bb maj7 / A7. The melody answers the lower
            // strings on the off-beat; alternate bars change the bass line.
            int[][] voicings = {
                new[]{38,50,57,62,65,69}, new[]{36,48,55,60,64,69},
                new[]{34,46,53,57,62,65}, new[]{33,45,52,55,61,64}
            };
            int[][] tunes = {
                new[]{81,79,77,76,74,72,74,76}, new[]{72,74,76,79,81,77,76,73},
                new[]{69,72,74,76,77,76,74,73}, new[]{81,77,76,74,72,76,73,69}
            };
            double beat=60.0/(dance ? 103 : 76);
            int bars=dance ? 16 : 8;
            Begin(4 * bars * beat);
            for(int bar=0;bar<bars;bar++)
            {
                var chord=voicings[bar%4];
                double start=bar*4*beat;
                for(int s=0;s<8;s++)
                {
                    double at=start+(s*.5+(s%2)*.041)*beat+.006*Rand();
                    int pick=dance ? new[]{1,4,3,5,2,4,5,3}[s] : new[]{1,2,3,4,2,5,4,3}[s];
                    Pluck(at,chord[pick],.31+.077*Rand(),dance?.88:1.55);
                    if(s==0 || s==5 || (dance && s==3)) Note(at,beat*2.15,Hz(chord[0]+(s==5?7:0)),.52,0,.012,1);
                    if(dance && (s==0 || s==3 || s==5))
                    {
                        Note(at,.132,154,.74,44);Note(at+.037,.34,62,.94,37);
                        Air(at,.022,.38,.07,.8);
                    }
                    if(s==2 || s==6)
                    {
                        Air(at,.176,dance?.58:.19,.024,.57);
                        Note(at,.121,219,dance?.32:.12,161);
                        Air(at+.014,.049,dance?.45:.09,.1,.89);
                    }
                    Air(at,.102,(s%2==0?.08:.19)*(dance?1:.43),.53,.99);
                    if(dance && s%2==1) Air(at+.22*beat,.058,.094,.49,.93);
                    if(s==1 || s==4 || (s==7 && bar%2==1))
                    {
                        int note=tunes[bar/4][2*(bar%4)+(s==1?0:1)];
                        double delay = bar%2==0 ? 0 : .111*beat;
                        Pluck(at+delay,note,.42,1.11);
                        Note(at+delay+.74*beat,.73,Hz(note),.083,0,.042);
                    }
                }
            }
            Save(dance?"Derramador":"La Palla",.77f,!dance);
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
