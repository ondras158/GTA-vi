using System;
using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>An offscreen drawing layer as the play-scenario games use it: canvas + its context.</summary>
    public sealed class LayerRef { public Layer c; public Ctx x; }

    /// <summary>Coverage grid: how much of an area a finger has rubbed.</summary>
    public sealed class Cover
    {
        sealed class Cell { public double x, y; public bool hit; }
        readonly List<Cell> cells = new List<Cell>(); int hits;
        public Cover(double x0, double y0, double w, double h, Func<double, double, bool> inside, int n)
        {
            int cols = n > 0 ? n : 12, rows = (int)Math.max(3, Math.round(cols * h / w));
            for (int r = 0; r < rows; r++) for (int c = 0; c < cols; c++)
                {
                    double x = x0 + (c + 0.5) * w / cols, y = y0 + (r + 0.5) * h / rows;
                    if (inside(x, y)) cells.Add(new Cell { x = x, y = y });
                }
        }
        public void mark(double px, double py, double rad) { foreach (var c in cells) if (!c.hit && Math.hypot(px - c.x, py - c.y) < rad) { c.hit = true; hits++; } }
        /// <summary>The nearest spot to (x, y) that has not been rubbed yet.</summary>
        public (double x, double y)? miss(double x, double y)
        {
            Cell m = null; foreach (var c in cells) if (!c.hit && (m == null || Math.hypot(c.x - x, c.y - y) < Math.hypot(m.x - x, m.y - y))) m = c;
            return m == null ? ((double, double)?)null : (m.x, m.y);
        }
        public double ratio() => cells.Count > 0 ? (double)hits / cells.Count : 1;
    }

    public static partial class G
    {
        /// <summary>Identity-transform context for hit tests.</summary>
        public static readonly Ctx pctx = new Ctx(null);

        public static void rrectPath(Path2D p, double x, double y, double w, double h, double r)
        {
            r = Math.min(r, w / 2, h / 2);
            p.moveTo(x + r, y); p.arcTo(x + w, y, x + w, y + h, r); p.arcTo(x + w, y + h, x, y + h, r);
            p.arcTo(x, y + h, x, y, r); p.arcTo(x, y, x + w, y, r); p.closePath();
        }

        public static LayerRef makeLayer(LayerRef old)
        {
            int pw = (int)Math.round(W * DPR), ph = (int)Math.round(H * DPR);
            if (old != null && old.c.width == pw && old.c.height == ph)
            {
                old.x.ResetState(); old.x.setTransform(1, 0, 0, 1, 0, 0); old.x.clearRect(0, 0, pw, ph); old.x.setTransform(DPR, 0, 0, DPR, 0, 0);
                return old;
            }
            if (old != null) old.c.Release();
            var c = new Layer(pw, ph);
            c.x.setTransform(DPR, 0, 0, DPR, 0, 0);
            return new LayerRef { c = c, x = c.x };
        }

        public static Cover makeCover(double x0, double y0, double w, double h, Func<double, double, bool> inside, int n) => new Cover(x0, y0, w, h, inside, n);

        static readonly Dictionary<string, float[][]> noises = new Dictionary<string, float[][]>(); static int noiseTake;
        /// <summary>A short burst of band-passed noise (water, scrubbing).</summary>
        public static void noise(double d, double vol, double freq, double delay = 0)
        {
            if (!soundOn || Synth.I == null) return;
            const int SR = 22050;
            // rubbing asks for this many times a second: keep a few takes of each sound instead of rendering (and, in the browser, storing) a new one every time
            freq = Math.round(freq / 200) * 200; if (freq < 200) freq = 200;
            string key = d + "|" + vol + "|" + freq + "|" + (noiseTake++ % 3);
            if (noises.TryGetValue(key, out var old)) { Synth.I.Play(old, SR, 1, null, delay); return; }
            int n = (int)((d + 0.05) * SR);
            var buf = new float[n];
            double w = 2 * System.Math.PI * freq / SR, cs = System.Math.Cos(w), al = System.Math.Sin(w) / (2 * 0.8), a0 = 1 + al;
            double b0 = al / a0, b2 = -al / a0, a1 = -2 * cs / a0, a2 = (1 - al) / a0, x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            var rng = new System.Random();
            for (int i = 0; i < n; i++)
            {
                double tt = (double)i / SR;
                double g = tt < 0.02 ? 0.0001 * System.Math.Pow(vol / 0.0001, tt / 0.02) : vol * System.Math.Pow(0.0001 / vol, System.Math.Min(1, (tt - 0.02) / System.Math.Max(0.001, d - 0.02)));
                double x = rng.NextDouble() * 2 - 1;
                double y = b0 * x + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y;
                buf[i] = (float)(y * g);
            }
            Synth.I.Play(noises[key] = new[] { buf }, SR, 1, null, delay);
        }

        /// <summary>Bottom bar showing the steps of a task as tool icons.</summary>
        public static void drawToolbar(string[] icons, int cur)
        {
            int n = icons.Length; double cs = 60 * U, gap = 16 * U, total = n * cs + (n - 1) * gap, x0 = (W - total) / 2, y = H - SAFE_B - 48 * U;
            ctx.fillStyle = "rgba(255,253,247,.92)"; rrect(ctx, x0 - 16, y - cs / 2 - 10, total + 32, cs + 20, 30); ctx.fill();
            for (int i = 0; i < n; i++)
            {
                string ic = icons[i];
                double x = x0 + i * (cs + gap) + cs / 2; bool active = i == cur, doneStep = i < cur;
                double r = cs / 2 * (active ? 1 + 0.06 * Math.sin(t * 5) : 0.85);
                ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2);
                ctx.fillStyle = active ? "#ffe7a3" : doneStep ? "#d6f3cf" : "#eeeaf4"; ctx.fill();
                if (active) { ctx.lineWidth = 3; ctx.strokeStyle = "#2b2340"; ctx.stroke(); }
                ctx.globalAlpha = active || doneStep ? 1 : 0.45; emoji(ic, x, y + 1, r * 1.1); ctx.globalAlpha = 1;
                if (doneStep)
                {
                    ctx.beginPath(); ctx.arc(x + r * 0.7, y - r * 0.7, 10, 0, Math.PI * 2); ctx.fillStyle = "#3cc46e"; ctx.fill();
                    ctx.strokeStyle = "#fff"; ctx.lineWidth = 3; ctx.beginPath(); ctx.moveTo(x + r * 0.7 - 5, y - r * 0.7); ctx.lineTo(x + r * 0.7 - 1, y - r * 0.7 + 4); ctx.lineTo(x + r * 0.7 + 5, y - r * 0.7 - 4); ctx.stroke();
                }
            }
        }
        public static void drawProgress(double r)
        {
            double w = Math.min(W - 190, 240), x = W / 2 - w / 2, y = TOP - 40;
            if (W < 560) { x = 84; w = W - 84 - 132; } // between the corner buttons
            ctx.fillStyle = "rgba(255,253,247,.85)"; rrect(ctx, x - 4, y - 4, w + 8, 20, 10); ctx.fill();
            ctx.fillStyle = "#3cc46e"; rrect(ctx, x, y, Math.max(12, w * Math.min(1, r)), 12, 6); ctx.fill();
        }
        public static void toolCursor(string ic, double x, double y, double size, double tilt = 0)
        {
            ctx.save(); ctx.translate(x - size * 0.25, y - size * 0.35); ctx.rotate(tilt);
            emoji(ic, 0, 0, size); ctx.restore();
        }
    }
}
