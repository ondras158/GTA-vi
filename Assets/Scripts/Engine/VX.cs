using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bublinky
{
    /// <summary>Vehicle sounds rendered sample by sample: cylinder firings through exhaust resonances, horns, sirens passing by with the Doppler effect, jet and rotor fly-bys.</summary>
    public static class VX
    {
        const int SR = 22050;
        static readonly Dictionary<string, float[][]> cache = new Dictionary<string, float[][]>();
        [ThreadStatic] static Random rng;
        static double rnd() { if (rng == null) rng = new Random(Environment.TickCount ^ System.Threading.Thread.CurrentThread.ManagedThreadId); return rng.NextDouble() * 2 - 1; }
        static double rand01() { rnd(); return rng.NextDouble(); }

        sealed class Biq
        {
            readonly string type; double b0, b1, b2, a1, a2, x1, x2, y1, y2;
            public Biq(string type, double f, double q) { this.type = type; set(f, q); }
            public void set(double fc, double Q)
            {
                fc = Math.Max(20, Math.Min(fc, SR * 0.45)); double w = 2 * Math.PI * fc / SR, cs = Math.Cos(w), al = Math.Sin(w) / (2 * Q);
                double n0, n1, n2;
                if (type == "lp") { n0 = (1 - cs) / 2; n1 = 1 - cs; n2 = n0; }
                else if (type == "hp") { n0 = (1 + cs) / 2; n1 = -(1 + cs); n2 = n0; }
                else { n0 = al; n1 = 0; n2 = -al; }
                double a0 = 1 + al; b0 = n0 / a0; b1 = n1 / a0; b2 = n2 / a0; a1 = -2 * cs / a0; a2 = (1 - al) / a0;
            }
            public double f(double x) { double y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; return y; }
        }

        static double env(double t, double at, double hold, double rel) => t < 0 ? 0 : t < at ? t / at : t < at + hold ? 1 : t < at + hold + rel ? 1 - (t - at - hold) / rel : 0;
        static Func<double, double> lerp(double[,] pts)
        {
            int n = pts.GetLength(0);
            return t =>
            {
                if (t <= pts[0, 0]) return pts[0, 1];
                for (int i = 1; i < n; i++) if (t <= pts[i, 0]) { double x0 = pts[i - 1, 0], y0 = pts[i - 1, 1], x1 = pts[i, 0], y1 = pts[i, 1], k = (t - x0) / (x1 - x0); return y0 + (y1 - y0) * (k * k * (3 - 2 * k)); }
                return pts[n - 1, 1];
            };
        }
        struct P { public double fac, amp, pan; }
        static Func<double, P> pass(double tc, double v, double h) => t => { double x = v * (t - tc), d = Math.Sqrt(x * x + h * h); return new P { fac = 343 / (343 + v * x / d), amp = h / d, pan = x / d }; };

        sealed class EO { public double q1 = 4, body = 900, lp = 2500, exF = 2, exF2 = 5.5, decay = 0.8, rasp = 1, knock = 0, hiss = 1, drive = 3; public bool two; }

        static void engine(float[] L, double s, double dur, Func<double, double> rpm, int cyl, EO o, Func<double, double> g)
        {
            var ex1 = new Biq("bp", 120, o.q1); var ex2 = new Biq("bp", 400, 2.5); var body = new Biq("bp", o.body, 1.5); var lp = new Biq("lp", o.lp, 0.7); var hp = new Biq("hp", 2200, 0.7);
            var amps = new double[cyl]; for (int i = 0; i < cyl; i++) amps[i] = 0.7 + rand01() * 0.6;
            double ph = rand01(), burst = 0, kn = 0, fr = 10; int k = 0;
            int s0 = (int)(s * SR), sN = Math.Min(L.Length, s0 + (int)(dur * SR));
            for (int i = s0; i < sN; i++)
            {
                double t = (double)(i - s0) / SR;
                if (((i - s0) & 31) == 0) { fr = rpm(t) / 60 * (o.two ? 1 : cyl / 2.0); ex1.set(Math.Min(520, fr * o.exF), o.q1); ex2.set(Math.Min(1800, fr * o.exF2), 2.5); }
                ph += fr / SR * (1 + rnd() * 0.03);
                if (ph >= 1) { ph -= 1; k = (k + 1) % cyl; burst = amps[k] * (0.85 + rand01() * 0.3); kn = o.knock; }
                double x = burst * (1 + rnd() * 0.7); burst *= o.decay;
                double y = ex1.f(x) + ex2.f(x) * 0.55 * o.rasp + body.f(x) * 0.3;
                if (kn > 0.001) { y += hp.f(rnd() * kn); kn *= 0.86; }
                y += rnd() * 0.015 * o.hiss;
                L[i] += (float)(Math.Tanh(lp.f(y) * o.drive) * g(t));
            }
        }

        static void horn(float[] L, double s, double dur, double[] freqs, double g, bool air = false)
        {
            var r1 = new Biq("bp", air ? 950 : 2300, 2.5); var r2 = new Biq("bp", air ? 1900 : 1100, 2); var lp = new Biq("lp", air ? 3200 : 5000, 0.7);
            var ph = new double[freqs.Length]; for (int j = 0; j < ph.Length; j++) ph[j] = rand01();
            int s0 = (int)(s * SR), sN = Math.Min(L.Length, s0 + (int)(dur * SR));
            for (int i = s0; i < sN; i++)
            {
                double t = (double)(i - s0) / SR, e = env(t, air ? 0.06 : 0.012, dur - (air ? 0.16 : 0.05), air ? 0.1 : 0.04);
                double pitch = air ? 1 - 0.12 * Math.Exp(-t / 0.08) : 1 - 0.05 * Math.Exp(-t / 0.02);
                double x = 0;
                for (int j = 0; j < freqs.Length; j++) { ph[j] = (ph[j] + freqs[j] * pitch * (1 + 0.004 * Math.Sin(t * 31 + j * 2)) / SR) % 1; x += air ? (ph[j] * 2 - 1) : (ph[j] < 0.28 ? 1 : -0.39); }
                x /= freqs.Length;
                L[i] += (float)(Math.Tanh(lp.f(r1.f(x) * 1.3 + r2.f(x) * 0.8 + x * 0.3) * 1.8) * e * g);
            }
        }

        static void hiss(float[] L, double s, double dur, double g, double f)
        {
            var h = new Biq("hp", f, 0.7); var b = new Biq("bp", f * 1.6, 1);
            int s0 = (int)(s * SR), sN = Math.Min(L.Length, s0 + (int)(dur * SR));
            for (int i = s0; i < sN; i++) { double t = (double)(i - s0) / SR, e = Math.Min(1, t / 0.01) * Math.Exp(-t / (dur * 0.35)); double x = rnd(); L[i] += (float)((h.f(x) * 0.6 + b.f(x) * 0.6) * e * g); }
        }

        static void siren(float[] L, float[] R, Func<double, double> f, Func<double, P> Pf, Func<double, double> g)
        {
            var r1 = new Biq("bp", 1300, 2); var r2 = new Biq("bp", 2700, 2.5); var lp = new Biq("lp", 4200, 0.7); double ph = 0;
            for (int i = 0; i < L.Length; i++)
            {
                double t = (double)i / SR; var p = Pf(t); ph = (ph + f(t) * p.fac / SR) % 1;
                double sq = ph < 0.5 ? 1 : -1, x = sq * 0.6 + (ph * 2 - 1) * 0.4;
                double y = Math.Tanh(lp.f(r1.f(x) * 1.2 + r2.f(x) * 0.7 + x * 0.35) * 2) * g(t) * p.amp;
                double a = (p.pan + 1) * Math.PI / 4; L[i] += (float)(y * Math.Cos(a)); R[i] += (float)(y * Math.Sin(a));
            }
        }

        static void place(float[] M, float[] L, float[] R, Func<double, P> Pf)
        {
            for (int i = 0; i < M.Length; i++) { var p = Pf((double)i / SR); double a = (p.pan + 1) * Math.PI / 4, y = M[i] * p.amp; L[i] += (float)(y * Math.Cos(a)); R[i] += (float)(y * Math.Sin(a)); }
        }

        static void norm(params float[][] ch)
        {
            double m = 0, q = 0; long n = 0;
            foreach (var c in ch) for (int i = 0; i < c.Length; i++) { double v = c[i]; m = Math.Max(m, Math.Abs(v)); q += v * v; n++; }
            if (m == 0) return;
            double g = Math.Min(2.6 / m, 0.2 / Math.Sqrt(q / n));
            foreach (var c in ch) for (int i = 0; i < c.Length; i++) c[i] = (float)(Math.Tanh(c[i] * g * 1.1) * 0.9);
        }

        /// <summary>A little street echo: an early slap off the houses and a short tail (stands in for the convolver).</summary>
        static float[][] verb(float[][] chs)
        {
            int n = chs[0].Length;
            var outCh = new float[2][];
            for (int c = 0; c < 2; c++)
            {
                var src = chs[Math.Min(c, chs.Length - 1)];
                var o = new float[n];
                int slap = (int)(SR * (0.04 + c * 0.013));
                int[] combs = { (int)(SR * 0.0297), (int)(SR * 0.0371), (int)(SR * 0.0411), (int)(SR * 0.0437) };
                var bufs = new float[combs.Length][]; var idx = new int[combs.Length];
                for (int k = 0; k < combs.Length; k++) bufs[k] = new float[combs[k] + c * 7];
                for (int i = 0; i < n; i++)
                {
                    double x = src[i], wet = 0;
                    for (int k = 0; k < combs.Length; k++) { var b = bufs[k]; float y = b[idx[k]]; b[idx[k]] = (float)(x + y * 0.62); idx[k] = (idx[k] + 1) % b.Length; wet += y; }
                    double early = i >= slap ? src[i - slap] * 0.6 : 0;
                    o[i] = (float)(x + (wet * 0.08 + early) * 0.2);
                }
                outCh[c] = o;
            }
            return outCh;
        }

        static float[] N(double d) => new float[(int)(d * SR)];

        static readonly Dictionary<string, Func<float[][]>> RENDER = new Dictionary<string, Func<float[][]>>
        {
            ["horn"] = () => { var M = N(2.2); engine(M, 0.05, 2.1, lerp(new double[,] { { 0, 850 }, { 0.35, 900 }, { 0.6, 3200 }, { 0.95, 2400 }, { 1.3, 1300 }, { 2.1, 950 } }), 4, new EO { lp = 1700, exF = 2, drive = 2.5 }, t => 0.5 * env(t, 0.05, 1.8, 0.25)); horn(M, 0.25, 0.16, new[] { 415.0, 520 }, 0.9); horn(M, 0.52, 0.42, new[] { 415.0, 520 }, 0.9); norm(M); return new[] { M }; },
            ["bus"] = () => { var M = N(2.6); engine(M, 0, 2.6, lerp(new double[,] { { 0, 650 }, { 0.5, 720 }, { 1.0, 1150 }, { 1.6, 800 }, { 2.6, 700 } }), 6, new EO { lp = 1100, exF = 2, knock = 0.35, drive = 3, decay = 0.85 }, t => 0.6 * env(t, 0.05, 2.3, 0.25)); horn(M, 0.15, 0.75, new[] { 233.0, 294, 349 }, 0.95, true); hiss(M, 1.6, 0.9, 0.35, 2600); norm(M); return new[] { M }; },
            ["truck"] = () => { var M = N(2.6); engine(M, 0, 2.6, lerp(new double[,] { { 0, 600 }, { 0.6, 700 }, { 1.2, 1350 }, { 1.9, 950 }, { 2.6, 800 } }), 6, new EO { lp = 950, exF = 1.8, knock = 0.5, drive = 3.5, decay = 0.86 }, t => 0.7 * env(t, 0.05, 2.3, 0.25)); horn(M, 0.12, 0.42, new[] { 175.0, 220, 262 }, 0.95, true); horn(M, 0.7, 0.75, new[] { 175.0, 220, 262 }, 0.95, true); norm(M); return new[] { M }; },
            ["siren"] = () => { var L = N(3.4); var R = N(3.4); var Pf = pass(1.7, 14, 7); siren(L, R, t => 560 + 620 * (0.5 - 0.5 * Math.Cos(2 * Math.PI * Math.Min(1, (t % 1.7) / 1.25))), Pf, t => env(t, 0.25, 2.8, 0.35)); var M = N(3.4); engine(M, 0, 3.4, lerp(new double[,] { { 0, 1400 }, { 3.4, 1600 } }), 6, new EO { lp = 900, knock = 0.3 }, _ => 0.25); place(M, L, R, Pf); norm(L, R); return new[] { L, R }; },
            ["amb"] = () => { var L = N(3.2); var R = N(3.2); siren(L, R, t => (Math.Floor(t / 0.42) % 2 == 1 ? 435 : 580), pass(1.6, 15, 7), t => env(t, 0.15, 2.75, 0.3)); norm(L, R); return new[] { L, R }; },
            ["police"] = () => { var L = N(3.0); var R = N(3.0); siren(L, R, t => { double k = (t % 0.28) / 0.28; return 680 + 820 * (k < 0.75 ? k / 0.75 : 1 - (k - 0.75) / 0.25); }, pass(1.5, 16, 7), t => env(t, 0.15, 2.55, 0.3)); norm(L, R); return new[] { L, R }; },
            ["tractor"] = () => { var M = N(2.6); engine(M, 0, 2.6, lerp(new double[,] { { 0, 720 }, { 0.5, 780 }, { 1.1, 1150 }, { 1.8, 950 }, { 2.6, 820 } }), 3, new EO { lp = 1300, exF = 1.6, exF2 = 4, knock = 0.9, drive = 3.5, decay = 0.84, q1 = 5 }, t => env(t, 0.05, 2.3, 0.25)); norm(M); return new[] { M }; },
            ["moto"] = () => { var M = N(2.4); engine(M, 0, 2.4, lerp(new double[,] { { 0, 1600 }, { 0.25, 1700 }, { 0.55, 6800 }, { 0.8, 3200 }, { 1.15, 7600 }, { 1.6, 4800 }, { 2.4, 1800 } }), 1, new EO { two = true, lp = 4200, exF = 3, exF2 = 7, q1 = 6, rasp = 1.6, drive = 4, hiss = 2, decay = 0.75 }, t => env(t, 0.04, 2.1, 0.25)); norm(M); return new[] { M }; },
            ["plane"] = () =>
            {
                double d = 3.6; var M = N(d); var L = N(d); var R = N(d); var Pf = pass(1.8, 70, 60);
                var lp = new Biq("lp", 800, 0.7); var lo = new Biq("lp", 160, 0.7); var buf = new double[512]; int w = 0; double ph1 = 0, ph2 = 0;
                for (int i = 0; i < M.Length; i++)
                {
                    double t = (double)i / SR; var p = Pf(t); double near = p.amp;
                    if ((i & 31) == 0) lp.set(500 + 3800 * near * near, 0.7);
                    double x = rnd(); w = (w + 1) & 511; buf[w] = x;
                    int D = (int)(6 + 120 * (1 - near)); double comb = x + 0.85 * buf[(w - D + 512) & 511];
                    ph1 = (ph1 + 2500 * p.fac / SR) % 1; ph2 = (ph2 + 5100 * p.fac / SR) % 1;
                    M[i] = (float)((lp.f(comb) * 0.9 + lo.f(x) * 2.2 + (Math.Sin(ph1 * 6.283) * 0.08 + Math.Sin(ph2 * 6.283) * 0.03) * near) * env(t, 0.3, d - 0.9, 0.6));
                }
                place(M, L, R, t => { var p = Pf(t); return new P { amp = Math.Pow(p.amp, 1.3), pan = p.pan }; });
                norm(L, R); return new[] { L, R };
            },
            ["heli"] = () =>
            {
                double d = 3.4; var M = N(d); var L = N(d); var R = N(d); var Pf = pass(1.7, 22, 18);
                var bp = new Biq("bp", 420, 1.1); var th = new Biq("lp", 90, 1.2); var tail = new Biq("bp", 320, 2); double ph = 0, slap = 0, tp = 0, wp = 0;
                for (int i = 0; i < M.Length; i++)
                {
                    double t = (double)i / SR; var p = Pf(t);
                    ph += 17 * p.fac / SR; if (ph >= 1) { ph -= 1; slap = 1; }
                    double x = rnd() * slap; slap *= 0.993;
                    tp = (tp + 98 * p.fac / SR) % 1; wp = (wp + 4100 * p.fac / SR) % 1;
                    M[i] = (float)((bp.f(x) * 2.2 + th.f(slap * 2.5) * 3 + tail.f(tp * 2 - 1) * 0.35 + Math.Sin(wp * 6.283) * 0.015) * env(t, 0.35, d - 0.9, 0.55));
                }
                place(M, L, R, Pf);
                norm(L, R); return new[] { L, R };
            },
            ["driveOff"] = () => { double d = 2.6; var M = N(d); var L = N(d); var R = N(d); engine(M, 0, d, lerp(new double[,] { { 0, 900 }, { 0.25, 1000 }, { 0.8, 3600 }, { 0.95, 2300 }, { 1.6, 3900 }, { 2.6, 3000 } }), 4, new EO { lp = 1900, exF = 2, drive = 2.5 }, t => env(t, 0.05, d - 0.45, 0.4)); place(M, L, R, pass(0.1, 9, 4)); norm(L, R); return new[] { L, R }; },
            ["honk"] = () => { var M = N(0.8); horn(M, 0, 0.16, new[] { 415.0, 520 }, 0.9); horn(M, 0.26, 0.42, new[] { 415.0, 520 }, 0.9); norm(M); return new[] { M }; },
        };

        static float[][] Get(string name)
        {
            lock (cache) { if (cache.TryGetValue(name, out var c)) return c; }
            if (!RENDER.TryGetValue(name, out var fn)) return null;
            var chs = verb(fn());
            lock (cache) cache[name] = chs;
            return chs;
        }

        public static bool Has(string name) => RENDER.ContainsKey(name);

        public static void Play(string name, double vol = 0.95)
        {
            if (Synth.I == null || !Synth.soundOn) return;
            var chs = Get(name);
            if (chs != null) Synth.I.Play(chs, SR, vol, "vx");
        }

        static bool warmed;
        /// <summary>Render everything once in the background, so the first tap is instant.</summary>
        public static void Warm()
        {
            if (warmed) return; warmed = true;
            if (UnityEngine.Application.platform == UnityEngine.RuntimePlatform.WebGLPlayer) return; // no background threads in the browser: render on first use
            var names = new List<string>(RENDER.Keys);
            Task.Run(() => { foreach (var n in names) { try { Get(n); } catch (Exception) { } } });
        }
    }
}
