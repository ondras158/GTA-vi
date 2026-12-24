using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Real-time synthesizer standing in for Web Audio: scheduled oscillator tones, animal voices and sample playback.</summary>
    public sealed class Synth : MonoBehaviour
    {
        public static Synth I;
        public static bool soundOn = true;

        int sr = 48000;
        long samples; // audio clock
        public double CurrentTime => web ? Time.realtimeSinceStartupAsDouble : System.Threading.Interlocked.Read(ref samples) / (double)sr;
        /// <summary>In the browser there is no real-time audio callback, so every sound is rendered into a clip and played by an AudioSource.</summary>
        static readonly bool web = Application.platform == RuntimePlatform.WebGLPlayer;

        abstract class Voice
        {
            public double start; public bool done;
            public abstract double Next(double t, double dt, out double pan); // t: seconds since start
        }

        static double Osc(string type, double ph, double inc)
        {
            switch (type)
            {
                case "sine": return Math.Sin(ph * Math.PI * 2);
                case "triangle": return ph < 0.5 ? ph * 4 - 1 : 3 - ph * 4;
                case "square":
                    {
                        double v = ph < 0.5 ? 1 : -1;
                        v += Blep(ph, inc); v -= Blep((ph + 0.5) % 1, inc);
                        return v;
                    }
                case "sawtooth":
                    {
                        double v = 2 * ph - 1;
                        v -= Blep(ph, inc);
                        return v;
                    }
            }
            return 0;
        }
        static double Blep(double t, double dt)
        {
            if (t < dt) { t /= dt; return t + t - t * t - 1; }
            if (t > 1 - dt) { t = (t - 1) / dt; return t * t + t + t + 1; }
            return 0;
        }
        static double ExpRamp(double v0, double v1, double k) => v0 * Math.Pow(v1 / v0, Math.Max(0, Math.Min(1, k)));

        sealed class ToneVoice : Voice
        {
            public double f, slide, dur, vol, pan; public string type; double ph, ph2;
            float[] ks; int ki; double klp; // Karplus-Strong string for "pluck"
            public override double Next(double t, double dt, out double p)
            {
                p = pan;
                if (t > dur + 0.05) { done = true; return 0; }
                double fr = slide > 0 ? ExpRamp(f, slide, t / dur) : f;
                double inc = fr * dt; ph += inc; ph -= Math.Floor(ph);
                switch (type)
                {
                    case "bell":
                        {
                            // FM bell: bright strike that mellows out
                            ph2 += fr * 3.5 * dt; ph2 -= Math.Floor(ph2);
                            double idx = 2.2 * Math.Exp(-t * 7);
                            double g = (t < 0.003 ? t / 0.003 : 1) * vol * Math.Exp(-t * 4.6 / dur);
                            return Math.Sin(ph * Math.PI * 2 + idx * Math.Sin(ph2 * Math.PI * 2)) * g;
                        }
                    case "marimba":
                        {
                            ph2 += fr * 3.9 * dt; ph2 -= Math.Floor(ph2);
                            double g = (t < 0.004 ? t / 0.004 : 1) * vol * Math.Exp(-t * 5.5 / dur);
                            return (Math.Sin(ph * Math.PI * 2) + 0.4 * Math.Sin(ph2 * Math.PI * 2) * Math.Exp(-t * 30)) * g;
                        }
                    case "pluck":
                        {
                            if (ks == null)
                            {
                                int n = Math.Max(2, (int)Math.Round(1 / (f * dt)));
                                ks = new float[n]; var rng = new System.Random((int)(f * 1000) ^ (int)(start * 977));
                                double lp = 0; for (int i = 0; i < n; i++) { lp += ((rng.NextDouble() * 2 - 1) - lp) * 0.55; ks[i] = (float)lp; }
                            }
                            int j = (ki + 1) % ks.Length; double y = (ks[ki] + ks[j]) * 0.4985;
                            klp += (y - klp) * 0.8; ks[ki] = (float)klp; ki = j;
                            double g = vol * 2.2 * (t > dur - 0.05 ? Math.Max(0, (dur - t) / 0.05) : 1);
                            return y * g;
                        }
                    case "piano":
                        {
                            // additive piano: harmonics that die away faster the higher they are
                            double g = (t < 0.004 ? t / 0.004 : 1) * vol * Math.Exp(-t * 3.0 / dur);
                            double v = 0;
                            for (int h = 1; h <= 6; h++) v += Math.Sin(ph * h * Math.PI * 2) / h * Math.Exp(-t * h * 1.8);
                            return v * g * 0.7;
                        }
                    case "soft":
                        {
                            double a = Math.Min(1, t / 0.06), g = vol * a * (t > dur * 0.4 ? ExpRamp(1, 0.0001, (t - dur * 0.4) / (dur * 0.6)) : 1);
                            return (Math.Sin(ph * Math.PI * 2) + 0.12 * Math.Sin(ph * Math.PI * 4)) * g;
                        }
                }
                double gg = t < 0.015 ? ExpRamp(0.0001, vol, t / 0.015) : ExpRamp(vol, 0.0001, (t - 0.015) / Math.Max(1e-4, dur - 0.015));
                return Osc(type, ph, inc) * gg;
            }
        }

        /// <summary>Small stereo room reverb (Freeverb-style combs + allpasses) that makes the synth sound less dry.</summary>
        sealed class Room
        {
            readonly float[][] comb; readonly int[] ci; readonly float[] cl; readonly float[][] ap; readonly int[] ai;
            public Room(int sr, int spread)
            {
                int[] cs = { 1116, 1188, 1277, 1356 }, aps = { 556, 441 };
                double k = sr / 44100.0;
                comb = new float[4][]; ci = new int[4]; cl = new float[4];
                for (int i = 0; i < 4; i++) comb[i] = new float[(int)((cs[i] + spread) * k)];
                ap = new float[2][]; ai = new int[2];
                for (int i = 0; i < 2; i++) ap[i] = new float[(int)((aps[i] + spread) * k)];
            }
            public double Process(double x)
            {
                double o = 0;
                for (int i = 0; i < 4; i++)
                {
                    var b = comb[i]; float y = b[ci[i]];
                    cl[i] = y * 0.6f + cl[i] * 0.4f; // damping
                    b[ci[i]] = (float)(x + cl[i] * 0.8); ci[i] = (ci[i] + 1) % b.Length; o += y;
                }
                for (int i = 0; i < 2; i++) { var b = ap[i]; float bo = b[ai[i]]; double y = -o + bo; b[ai[i]] = (float)(o + bo * 0.5); ai[i] = (ai[i] + 1) % b.Length; o = y; }
                return o * 0.25;
            }
        }
        Room roomL, roomR;

        sealed class AnimalVoice : Voice
        {
            public double f1, f2, d, vol, vib; public string type; double ph1, ph2, lph;
            double b0, b1, b2, a1, a2, x1, x2, y1, y2; bool init;
            public override double Next(double t, double dt, out double pan)
            {
                pan = 0;
                if (!init)
                {
                    init = true;
                    double fc = Math.Max(900, f1 * 4), w = 2 * Math.PI * fc * dt, cs = Math.Cos(w), al = Math.Sin(w) / (2 * 0.7071);
                    double a0 = 1 + al; b0 = (1 - cs) / 2 / a0; b1 = (1 - cs) / a0; b2 = b0; a1 = -2 * cs / a0; a2 = (1 - al) / a0;
                }
                if (t > d + 0.05) { done = true; return 0; }
                double fr = ExpRamp(f1, f2, t / d);
                double v = 0;
                if (vib > 0) { lph += 7 * dt; v = Math.Sin(lph * Math.PI * 2) * vib; }
                double inc1 = (fr + v) * dt, inc2 = (fr * 2 + v) * dt;
                ph1 += inc1; ph1 -= Math.Floor(ph1); ph2 += inc2; ph2 -= Math.Floor(ph2);
                double x = Osc(type, ph1, inc1) + Math.Sin(ph2 * Math.PI * 2) * 0.3;
                double g;
                if (t < 0.04) g = ExpRamp(0.0001, vol, t / 0.04);
                else if (t < d * 0.7) g = vol;
                else g = ExpRamp(vol, 0.0001, (t - d * 0.7) / Math.Max(1e-4, d * 0.3));
                x *= g;
                double y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y;
                return y;
            }
        }

        sealed class Sample : Voice
        {
            public float[][] ch; public int srcRate; public double pos, gain = 1, fade = -1; public string group;
            public double R; // right channel value for this sample
            public override double Next(double t, double dt, out double pan)
            {
                pan = 0;
                int len = ch[0].Length;
                int i = (int)pos; double fr = pos - i;
                if (i + 1 >= len) { done = true; R = 0; return 0; }
                double l = ch[0][i] + (ch[0][i + 1] - ch[0][i]) * fr;
                double r = ch.Length > 1 ? ch[1][i] + (ch[1][i + 1] - ch[1][i]) * fr : l;
                pos += srcRate * dt;
                if (fade >= 0) { gain *= Math.Exp(-dt / 0.06); if (gain < 0.0005) done = true; }
                R = r * gain;
                return l * gain;
            }
        }

        readonly List<Voice> voices = new List<Voice>();
        readonly List<Voice> pending = new List<Voice>();
        readonly object gate = new object();

        void Awake()
        {
            I = this;
            sr = AudioSettings.outputSampleRate;
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = true; src.loop = true; src.spatialBlend = 0;
            src.clip = AudioClip.Create("silence", 256, 1, sr, false);
            src.Play();
            roomL = new Room(sr, 0); roomR = new Room(sr, 23);
        }

        void Add(Voice v) { if (web) { WebPlay(v); return; } lock (gate) pending.Add(v); }

        public void Tone(double freq, double dur, string type, double vol, double slideTo, double delay, double pan = 0)
        {
            if (!soundOn) return;
            Add(new ToneVoice { start = CurrentTime + 0.02 + delay, f = freq, dur = dur, type = type, vol = vol, slide = slideTo, pan = Math.Max(-1, Math.Min(1, pan)) });
        }

        public void Animal(string type, double f1, double f2, double d, double vol, double vib, double delay)
        {
            if (!soundOn) return;
            Add(new AnimalVoice { start = CurrentTime + 0.02 + delay, type = type, f1 = f1, f2 = f2, d = d, vol = vol, vib = vib });
        }

        /// <summary>Play rendered audio; a new sound in the same group fades the previous one out.</summary>
        public void Play(float[][] channels, int rate, double vol, string group, double delay = 0)
        {
            if (!soundOn || channels == null) return;
            if (web) { WebSample(channels, rate, vol, group, delay); return; }
            lock (gate)
            {
                if (group != null)
                {
                    foreach (var v in voices) if (v is Sample s && s.group == group && s.fade < 0) s.fade = 0;
                    foreach (var v in pending) if (v is Sample s && s.group == group && s.fade < 0) s.fade = 0;
                }
                pending.Add(new Sample { start = CurrentTime + 0.02 + delay, ch = channels, srcRate = rate, gain = vol, group = group });
            }
        }

        /// <summary>Play an imported AudioClip (the recorded vehicle sounds); a new sound in the same group fades the previous one out.</summary>
        public void PlayClip(AudioClip clip, double vol, string group, double pitch = 1)
        {
            if (!soundOn || clip == null) return;
            if (group != null && groupSrc.TryGetValue(group, out var prev) && prev.isPlaying)
            {
                if (web) { if (!fading.Contains(prev)) fading.Add(prev); }
                else prev.Stop();
            }
            var src = Source(); fading.Remove(src);
            src.clip = clip; src.volume = (float)Math.Min(1, vol); src.panStereo = 0; src.loop = false; src.pitch = (float)pitch; src.PlayDelayed(0.02f);
            if (group != null) groupSrc[group] = src;
        }

        public void StopGroup(string group) { if (groupSrc.TryGetValue(group, out var s) && s.isPlaying) s.Stop(); }
        public void StopAll() { lock (gate) { voices.Clear(); pending.Clear(); } foreach (var a in pool) a.Stop(); }

        // ---------- browser playback: pre-rendered clips on a pool of AudioSources ----------
        const int WEB_RATE = 22050;
        readonly List<AudioSource> pool = new List<AudioSource>(); GameObject webHost;
        readonly Dictionary<string, LinkedListNode<(string key, AudioClip clip)>> webCache = new Dictionary<string, LinkedListNode<(string, AudioClip)>>();
        readonly LinkedList<(string key, AudioClip clip)> webLru = new LinkedList<(string, AudioClip)>();
        readonly Dictionary<float[][], AudioClip> sampleClips = new Dictionary<float[][], AudioClip>();
        readonly Dictionary<string, AudioSource> groupSrc = new Dictionary<string, AudioSource>();
        readonly List<AudioSource> fading = new List<AudioSource>();

        AudioSource Source()
        {
            foreach (var a in pool) if (!a.isPlaying) { a.pitch = 1; return a; }
            if (webHost == null) { webHost = new GameObject("WebAudio"); webHost.transform.SetParent(transform, false); }
            if (pool.Count < 28) { var a = webHost.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; pool.Add(a); return a; }
            var old = pool[0]; pool.RemoveAt(0); pool.Add(old); old.Stop(); return old;
        }
        static string R(double v, double q) => Math.Round(v / q).ToString();
        void WebPlay(Voice v)
        {
            if (!soundOn) return;
            double delay = Math.Max(0, v.start - CurrentTime);
            string key; double len; double pan = 0;
            if (v is ToneVoice tv) { key = "t" + tv.type + R(tv.f, 0.5) + "|" + R(tv.slide, 0.5) + "|" + R(tv.dur, 0.01) + "|" + R(tv.vol, 0.002); len = tv.dur + 0.05; pan = tv.pan; tv.pan = 0; }
            else if (v is AnimalVoice av) { key = "a" + av.type + R(av.f1, 0.5) + "|" + R(av.f2, 0.5) + "|" + R(av.d, 0.01) + "|" + R(av.vol, 0.002) + "|" + R(av.vib, 0.5); len = av.d + 0.05; }
            else return;
            AudioClip clip;
            if (webCache.TryGetValue(key, out var node)) { webLru.Remove(node); webLru.AddFirst(node); clip = node.Value.clip; }
            else
            {
                // render the voice plus a short room tail, mono (pan is applied by the AudioSource)
                double tail = 0.5; int n = (int)((len + tail) * WEB_RATE); var buf = new float[n];
                var room = new Room(WEB_RATE, 0); double dt = 1.0 / WEB_RATE; v.start = 0;
                for (int i = 0; i < n; i++)
                {
                    double t = i * dt, x = v.done ? 0 : v.Next(t, dt, out _);
                    buf[i] = (float)Soft(x + room.Process(x * 0.3));
                }
                clip = AudioClip.Create(key, n, 1, WEB_RATE, false); clip.SetData(buf, 0);
                webCache[key] = webLru.AddFirst((key, clip));
                while (webLru.Count > 140)
                {
                    var last = webLru.Last; webLru.RemoveLast(); webCache.Remove(last.Value.key);
                    bool busy = false; foreach (var a in pool) if (a.clip == last.Value.clip && a.isPlaying) busy = true;
                    if (!busy) Destroy(last.Value.clip);
                }
            }
            var src = Source(); src.clip = clip; src.volume = 1; src.panStereo = (float)Math.Max(-1, Math.Min(1, pan * 0.7)); src.PlayDelayed((float)delay);
        }
        void WebSample(float[][] ch, int rate, double vol, string group, double delay)
        {
            if (!sampleClips.TryGetValue(ch, out var clip))
            {
                int nc = ch.Length, n = ch[0].Length; var data = new float[n * nc];
                for (int i = 0; i < n; i++) for (int c = 0; c < nc; c++) data[i * nc + c] = ch[c][i];
                clip = AudioClip.Create("sample", n, nc, rate, false); clip.SetData(data, 0);
                sampleClips[ch] = clip;
            }
            if (group != null && groupSrc.TryGetValue(group, out var prev) && prev.isPlaying && !fading.Contains(prev)) fading.Add(prev);
            var src = Source(); fading.Remove(src); src.clip = clip; src.volume = (float)Math.Min(1, vol); src.panStereo = 0; src.PlayDelayed((float)Math.Max(0, delay + 0.02));
            if (group != null) groupSrc[group] = src;
        }
        void Update()
        {
            if (!web) return;
            for (int i = fading.Count - 1; i >= 0; i--)
            {
                var a = fading[i]; a.volume -= Time.unscaledDeltaTime / 0.08f;
                if (a.volume <= 0.01f) { a.Stop(); fading.RemoveAt(i); }
            }
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            lock (gate) { if (pending.Count > 0) { voices.AddRange(pending); pending.Clear(); } }
            double dt = 1.0 / sr;
            long s0 = samples;
            int frames = data.Length / channels;
            for (int i = 0; i < frames; i++)
            {
                double now = (s0 + i) * dt, L = 0, Rr = 0, send = 0;
                for (int k = 0; k < voices.Count; k++)
                {
                    var v = voices[k];
                    if (v.done || now < v.start) continue;
                    double x = v.Next(now - v.start, dt, out double pan);
                    if (v is Sample sm) { L += x; Rr += sm.R; send += (x + sm.R) * 0.04; }
                    else
                    {
                        L += x * (1 - Math.Max(0, pan) * 0.7); Rr += x * (1 + Math.Min(0, pan) * 0.7);
                        send += x * (v is ToneVoice ? 0.3 : 0.15);
                    }
                }
                if (roomL != null) { L += roomL.Process(send); Rr += roomR.Process(send); }
                L = Soft(L); Rr = Soft(Rr);
                if (channels == 1) data[i] = (float)((L + Rr) * 0.5);
                else { data[i * channels] = (float)L; data[i * channels + 1] = (float)Rr; for (int c = 2; c < channels; c++) data[i * channels + c] = 0; }
            }
            voices.RemoveAll(v => v.done);
            System.Threading.Interlocked.Add(ref samples, frames);
        }

        static double Soft(double x) => x > 0.8 ? 0.8 + Math.Tanh((x - 0.8) * 5) * 0.2 : x < -0.8 ? -0.8 + Math.Tanh((x + 0.8) * 5) * 0.2 : x;
    }
}
