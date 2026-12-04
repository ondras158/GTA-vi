using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Recorded vehicle sounds (Resources/CarSounds, from Wikimedia Commons – see THIRD_PARTY_NOTICES.txt).
    /// Each recording is longer than needed, so the loudest stretch of the wanted length is cut out once, faded and normalized.</summary>
    public static partial class G
    {
        // name → (seconds to play, where to start: < 0 = the loudest stretch)
        static readonly Dictionary<string, (double len, double from)> REAL = new Dictionary<string, (double, double)>
        {
            ["horn"] = (1.8, -1), ["drive"] = (3.0, -1), ["siren"] = (3.4, -1), ["police"] = (3.0, -1), ["amb"] = (3.2, -1),
            ["moto"] = (2.6, -1), ["tractor"] = (2.6, -1), ["bus"] = (2.6, -1), ["plane"] = (3.6, -1), ["heli"] = (3.0, -1),
        };
        static readonly Dictionary<string, (float[][] ch, int rate)> realCache = new Dictionary<string, (float[][], int)>();

        /// <summary>Play a recorded vehicle sound; false when there is no recording (callers then fall back to the synthesized one).</summary>
        public static bool playReal(string name, double vol = 0.9)
        {
            if (Synth.I == null || !REAL.ContainsKey(name)) return false;
            if (!realCache.TryGetValue(name, out var snd))
            {
                snd = cut(name);
                realCache[name] = snd;
            }
            if (snd.ch == null) return false;
            if (Synth.soundOn) Synth.I.Play(snd.ch, snd.rate, vol, "veh_" + name);
            return true;
        }

        static (float[][] ch, int rate) cut(string name)
        {
            var clip = Resources.Load<AudioClip>("CarSounds/" + name);
            if (clip == null) return (null, 0);
            if (clip.loadState != AudioDataLoadState.Loaded) clip.LoadAudioData();
            int nc = clip.channels, rate = clip.frequency, total = clip.samples;
            var all = new float[total * nc];
            if (!clip.GetData(all, 0)) return (null, 0);
            var (len, from) = REAL[name];
            int n = Math.Min(total, (int)(len * rate)), start;
            if (from >= 0) start = Math.Min(total - n, (int)(from * rate));
            else
            {
                // energy per 50 ms block, then the window of n samples with the most energy
                int blk = rate / 20, nb = total / blk, wb = Math.Max(1, n / blk);
                var e = new double[nb];
                for (int b = 0; b < nb; b++) { double s = 0; for (int i = b * blk; i < (b + 1) * blk; i++) { float v = all[i * nc]; s += v * v; } e[b] = s; }
                double cur = 0, best = -1; int bestB = 0;
                for (int b = 0; b < nb; b++)
                {
                    cur += e[b]; if (b >= wb) cur -= e[b - wb];
                    if (b >= wb - 1 && cur > best) { best = cur; bestB = b - wb + 1; }
                }
                start = Math.Min(total - n, bestB * blk);
            }
            var ch = new float[Math.Min(nc, 2)][];
            float peak = 1e-4f;
            for (int c = 0; c < ch.Length; c++)
            {
                ch[c] = new float[n];
                for (int i = 0; i < n; i++) { float v = all[(start + i) * nc + c]; ch[c][i] = v; peak = System.Math.Max(peak, System.Math.Abs(v)); }
            }
            int fin = (int)(0.06 * rate), fout = (int)(0.45 * rate); float gain = 0.85f / peak;
            for (int c = 0; c < ch.Length; c++)
                for (int i = 0; i < n; i++)
                {
                    float g = gain;
                    if (i < fin) g *= (float)i / fin;
                    if (i > n - fout) g *= (float)(n - i) / fout;
                    ch[c][i] *= g;
                }
            Debug.Log($"Bublinky: car sound {name} = {clip.length:0.0}s recording, playing {start / (double)rate:0.0}–{(start + n) / (double)rate:0.0}s");
            return (ch, rate);
        }
        public static IEnumerable<string> realNames => REAL.Keys;
    }
}
