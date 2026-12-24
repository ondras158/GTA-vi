using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Kreslení: pick a picture, an animal or a letter, watch the pencil draw it, trace it yourself, then color it in.
    /// Also the picture library every other game uses for drawn animals.</summary>
    public sealed class DrawLearn : Game
    {
        const double TAU = Math.PI * 2;
        static readonly (string c, string n)[] PALETTE = { ("#ff5a4e", "červená"), ("#ff8a2a", "oranžová"), ("#ffc21a", "žlutá"), ("#3cc46e", "zelená"), ("#3d8bff", "modrá"), ("#a066ff", "fialová"), ("#ff7eb6", "růžová"), ("#8a5a35", "hnědá"), (null, "kouzlo") };
        struct Box { public double x, y, s; public Box(double x, double y, double s) { this.x = x; this.y = y; this.s = s; } }
        sealed class Card { public Pic p; public double x, y, s; }
        sealed class Tab { public string id, n; public double x, y, w, h; }
        sealed class Ptr { public double x, y; public int id; }

        string cat = "animal", phase = "pick"; Pic pic; int cur; double idx, demoK, fillK; LayerRef ink; Ptr ptr; Box box; List<Card> cards = new List<Card>(); List<Tab> tabs = new List<Tab>();
        double waitT, lastNote, hintT; List<string> drawn = new List<string>();
        string[] colors = new string[0]; double[] flash = new double[0]; int sel; bool finished; (double x, double y, double w, double h)? nextBtn; double wordK, celeb, lastColorT;
        Dictionary<string, string[]> saved = new Dictionary<string, string[]>();
        string[] prevCol = new string[0]; double[][] floodAt = new double[0][]; double sparkT, scratchT; bool freezeFlash;
        static readonly string[] TRACE_COLS = { "#3d8bff", "#ff5a4e", "#3cc46e", "#a066ff", "#ff8a2a", "#ff7eb6" };
        static readonly double[] PENTA = { 392, 440, 523.25, 587.33, 659.25, 784, 880, 1046.5 };

        public DrawLearn()
        {
            var d = PlayerPrefs.GetString("bublinky-drawn", "");
            drawn = d.Length > 0 ? d.Split('|').ToList() : new List<string>();
            var sv = PlayerPrefs.GetString("bublinky-colors", "");
            foreach (var line in sv.Split('\n'))
            {
                int k = line.IndexOf('=');
                if (k > 0) saved[line.Substring(0, k)] = line.Substring(k + 1).Split(',').Select(c => c.Length > 0 ? c : null).ToArray();
            }
        }

        // ---------- picture library ----------
        readonly Dictionary<string, Img> artCache = new Dictionary<string, Img>();
        static readonly int[] ART_SIZES = { 48, 64, 96, 128, 192, 256, 384 };
        public override bool art(string name, double x, double y, double size) => drawArt(name, x, y, size);

        /// <summary>A finished, colored picture centered at (x, y), size = its width; cached per size so it costs one copy per frame.</summary>
        bool drawArt(string name, double x, double y, double size)
        {
            var p = ArtData.ALL_ART.FirstOrDefault(a => a.n == name); if (p == null) return false;
            int q = ART_SIZES.FirstOrDefault(b => b >= size); if (q == 0) q = ART_SIZES[ART_SIZES.Length - 1];
            string key = name + "|" + q + "|" + DPR + (Ctx.lineArt ? "|lines" : "");
            if (!artCache.TryGetValue(key, out var c))
            {
                double pad = q * 0.06; int S = (int)Math.ceil((q + pad * 2) * DPR);
                var layer = new Layer(S, S);
                var main = ctx; ctx = layer.x;
                try { ctx.ResetState(); ctx.setTransform(DPR, 0, 0, DPR, 0, 0); render(p, new Box(pad, pad, q), 1, -1, null, false); }
                finally { ctx.ResetState(); ctx = main; }
                layer.Freeze();
                c = new Img { tex = layer.tex, premul = true, width = S, height = S, d = q + pad * 2 };
                artCache[key] = c;
            }
            double dd = c.d * (size / q);
            ctx.drawImage(c, x - dd / 2, y - dd / 2, dd, dd);
            return true;
        }

        (double x, double y, double w, double h) contBtn() { double w = 210 * U, h = 54 * U; return W > H ? (W - w / 2 - 16, H - SAFE_B - h / 2 - 20, w, h) : (W / 2 + 18 * U, Math.min(H - SAFE_B - h / 2 - 16, box.y + box.s + 26 + h / 2), w, h); }
        void saveColors()
        {
            saved[pic.n] = (string[])colors.Clone();
            PlayerPrefs.SetString("bublinky-colors", string.Join("\n", saved.Select(kv => kv.Key + "=" + string.Join(",", kv.Value.Select(c => c ?? "")))));
            PlayerPrefs.Save();
        }
        static void arrow(double x, double y, double ang, double size)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(ang);
            ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(-size * 0.6, -size * 0.5); ctx.lineTo(-size * 0.6, -size * 0.2); ctx.lineTo(-size * 1.2, -size * 0.2);
            ctx.lineTo(-size * 1.2, size * 0.2); ctx.lineTo(-size * 0.6, size * 0.2); ctx.lineTo(-size * 0.6, size * 0.5); ctx.closePath();
            ctx.lineJoin = "round"; ctx.lineWidth = 5; ctx.strokeStyle = "#fff"; ctx.stroke(); ctx.fillStyle = "#ff4f8b"; ctx.fill();
            ctx.restore();
        }
        static (double x, double y) P(Box b, double u, double v) => (b.x + u * b.s, b.y + v * b.s);
        Pic[] list() => cat == "pic" ? ArtData.PICS : cat == "animal" ? ArtData.ANIMAL_PICS : ArtData.LETTERS;
        static int[] colorable(Pic p) => p.strokes.Select((s, i) => s.fill != null || s.wide ? i : -1).Where(i => i >= 0).ToArray();

        void layout()
        {
            bool land = W > H;
            double s = land ? Math.min(W - 200, H - TOP - 24 - SAFE_B) : Math.min(W - 40, H - TOP - 120 - SAFE_B);
            box = new Box(land ? (W - 130 - s) / 2 : (W - s) / 2, land ? TOP + (H - TOP - SAFE_B - s) / 2 - 4 : TOP + 40 + (H - TOP - 140 - SAFE_B - s) / 2, s);
            var tb = new[] { ("animal", "Zvířátka"), ("pic", "Obrázky"), ("letter", "Písmenka") };
            tabs = tb.Select((q, i) => new Tab { id = q.Item1, n = q.Item2, x = W / 2 + (i - 1) * 114 * U, y = TOP + 70 * U, w = 108 * U, h = 40 * U }).ToList();
            var items = list();
            int cols = cat != "letter" && items.Length <= 12 ? (land ? 6 : 3) : (land ? System.Math.Min(11, (items.Length + 1) / 2) : 4), rows = (items.Length + cols - 1) / cols; double gap = 12;
            double top = TOP + 102 * U, cw = (W - 32 - gap * (cols - 1)) / cols, ch = (H - top - 16 - SAFE_B - gap * (rows - 1)) / rows, cs = Math.min(cw, ch);
            double ox = (W - (cols * cs + (cols - 1) * gap)) / 2, oy = top + Math.max(0, (H - top - 16 - SAFE_B - (rows * cs + (rows - 1) * gap)) / 2);
            cards = items.Select((p, i) => new Card { p = p, x = ox + (i % cols) * (cs + gap), y = oy + (i / cols) * (cs + gap), s = cs }).ToList();
            var old = ink; ink = makeLayer(null); if (old != null) { ink.x.drawImage(old.c, 0, 0, W, H); old.c.Release(); }
        }
        sealed class Chip { public int i; public double x, y, r; }
        static List<Chip> chips()
        {
            int n = PALETTE.Length; bool land = W > H;
            if (land) { double cs = Math.min(44, (H - TOP - 20 - SAFE_B) / 5 - 6); return PALETTE.Select((c, i) => new Chip { i = i, x = W - 34 - (i % 2) * (cs + 8), y = TOP + 10 + (i / 2) * (cs + 6) + cs / 2, r = cs / 2 }).ToList(); }
            double cs2 = Math.min(44 * U, (W - 24) / n - 5), total = n * cs2 + (n - 1) * 5, x0 = (W - total) / 2;
            return PALETTE.Select((c, i) => new Chip { i = i, x = x0 + i * (cs2 + 5) + cs2 / 2, y = H - SAFE_B - 40 * U, r = cs2 / 2 }).ToList();
        }
        static void pathOf(double[][] pts, Box b) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { var (x, y) = P(b, pts[i][0], pts[i][1]); if (i > 0) ctx.lineTo(x, y); else ctx.moveTo(x, y); } }

        // Moving parts for a finished animal: everything sticking out of the main body swings around the point where it joins the body; butterfly wings flap
        static Hinge[] hinges(Pic p)
        {
            if (p.hinge != null) return p.hinge;
            Func<double[][], double[]> cen = pts => { double x = 0, y = 0; foreach (var q in pts) { x += q[0]; y += q[1]; } return new[] { x / pts.Length, y / pts.Length }; };
            Func<double[][], double> area = pts => { double a = 0; for (int k = 0; k < pts.Length - 1; k++) a += pts[k][0] * pts[k + 1][1] - pts[k + 1][0] * pts[k][1]; return Math.abs(a / 2); };
            bool fly = p.n == "Motýlek";
            int main = -1; double best = 0;
            for (int i = 0; i < p.strokes.Length; i++) { var st = p.strokes[i]; if (st.fill != null) { double A = area(st.pts); if (A > best) { best = A; main = i; } } }
            if (fly) main = 2;
            var mp = main >= 0 ? p.strokes[main].pts : null; var mc = mp != null ? cen(mp) : new[] { 0.5, 0.5 };
            Func<double, double, bool> inside = (x, y) => { bool c = false; for (int a = 0, z = mp.Length - 1; a < mp.Length; z = a++) { double xi = mp[a][0], yi = mp[a][1], xj = mp[z][0], yj = mp[z][1]; if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) c = !c; } return c; };
            p.hinge = p.strokes.Select((st, i) =>
            {
                if (fly && i < 2) return new Hinge { flap = true };
                if (i == main || mp == null) return null;
                var c = cen(st.pts);
                if (inside(c[0], c[1])) return null;
                var h = st.pts[0]; double d = 1e9;
                foreach (var q in st.pts) { double dd = (q[0] - mc[0]) * (q[0] - mc[0]) + (q[1] - mc[1]) * (q[1] - mc[1]); if (dd < d) { d = dd; h = q; } }
                return new Hinge { x = h[0], y = h[1], amp = st.fill != null ? 0.2 : 0.32, ph = i * 1.7 };
            }).ToArray();
            return p.hinge;
        }
        static int ownerOf(Pic p, double u, double v)
        {
            if (p.own == null) p.own = new Dictionary<string, int>();
            string key = u + "," + v;
            if (p.own.TryGetValue(key, out var o)) return o;
            var hs = hinges(p); int own = -1;
            for (int i = 0; i < p.strokes.Length; i++)
            {
                var st = p.strokes[i];
                if (own >= 0 || hs[i] == null || st.fill == null) continue;
                bool c = false; var q = st.pts;
                for (int a = 0, z = q.Length - 1; a < q.Length; z = a++) { double xi = q[a][0], yi = q[a][1], xj = q[z][0], yj = q[z][1]; if ((yi > v) != (yj > v) && u < (xj - xi) * (v - yi) / (yj - yi) + xi) c = !c; }
                if (c) own = i;
            }
            if (own < 0) for (int i = 0; i < p.strokes.Length; i++) { var st = p.strokes[i]; if (own < 0 && hs[i] != null && st.fill == null && st.pts.Any(q => Math.hypot(q[0] - u, q[1] - v) < 0.035)) own = i; }
            p.own[key] = own;
            return own;
        }
        void drawAlive(Box b, string[] user)
        {
            double hop = Math.abs(Math.sin(t * 3.2)) * b.s * 0.06, sway = Math.sin(t * 1.4) * b.s * 0.05, sq = Math.cos(t * 6.4) * 0.035;
            double fx = b.x + b.s / 2, fy = b.y + b.s * 0.92;
            ctx.fillStyle = "rgba(43,35,64,.12)"; ctx.beginPath(); ctx.ellipse(fx + sway, fy, b.s * (0.28 - hop / b.s), b.s * 0.03, 0, 0, Math.PI * 2); ctx.fill();
            ctx.save(); ctx.translate(fx + sway, fy - hop); ctx.rotate(Math.sin(t * 2.2) * 0.05); ctx.scale(1 + sq, 1 - sq); ctx.translate(-fx, -fy);
            render(pic, b, 1, -1, user, true);
            ctx.restore();
        }
        static void partMove(Pic p, int i, Box b)
        {
            var h = hinges(p)[i]; if (h == null) return;
            if (h.flap) { double cx = b.x + 0.5 * b.s; ctx.translate(cx, 0); ctx.scale(0.4 + 0.6 * Math.abs(Math.cos(t * 7)), 1); ctx.translate(-cx, 0); return; }
            double x = b.x + h.x * b.s, y = b.y + h.y * b.s;
            ctx.translate(x, y); ctx.rotate(Math.sin(t * 6 + h.ph) * h.amp); ctx.translate(-x, -y);
        }

        static readonly Dictionary<string, string> mixCache = new Dictionary<string, string>();
        /// <summary>Blend two CSS colors (k = 0 gives a, 1 gives b) into an rgb() string.</summary>
        static string mix(string a, string b, double k)
        {
            k = Math.round(Math.max(0, Math.min(1, k)) * 40) / 40;
            string key = a + "|" + b + "|" + k;
            if (mixCache.TryGetValue(key, out var r)) return r;
            var ca = Css.Parse(a); var cb = Css.Parse(b);
            if (b == INK && ca.r * 0.3 + ca.g * 0.59 + ca.b * 0.11 > 0.8f) cb = Css.Parse("#6e4c44");
            var c = Color.Lerp(ca, cb, (float)k);
            return mixCache[key] = $"rgb({(int)(c.r * 255)},{(int)(c.g * 255)},{(int)(c.b * 255)})";
        }
        static (double x0, double y0, double w, double h) bounds(double[][] pts)
        {
            double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
            foreach (var q in pts) { x0 = Math.min(x0, q[0]); y0 = Math.min(y0, q[1]); x1 = Math.max(x1, q[0]); y1 = Math.max(y1, q[1]); }
            return (x0, y0, x1 - x0, y1 - y0);
        }

        static readonly Dictionary<double[][], double[][]> softCache = new Dictionary<double[][], double[][]>();
        /// <summary>The same outline with its sharp corners gently rounded.</summary>
        static double[][] softened(double[][] pts)
        {
            if (softCache.TryGetValue(pts, out var r)) return r;
            var q = pts.ToList(); var f = q[0]; var l = q[q.Count - 1]; if (q.Count > 3 && Math.hypot(f[0] - l[0], f[1] - l[1]) < 1e-6) q.RemoveAt(q.Count - 1);
            var o = new List<double[]>(); int n = q.Count;
            for (int i = 0; i < n; i++)
            {
                var a = q[(i + n - 1) % n]; var b = q[i]; var c = q[(i + 1) % n]; double la = Math.hypot(a[0] - b[0], a[1] - b[1]), lc = Math.hypot(c[0] - b[0], c[1] - b[1]);
                if (la < 1e-6 || lc < 1e-6) continue;
                double cos = ((b[0] - a[0]) * (c[0] - b[0]) + (b[1] - a[1]) * (c[1] - b[1])) / (la * lc); if (cos > 0.8) { o.Add(b); continue; }
                double m = Math.min(0.03, Math.min(la, lc) * 0.45), x0 = b[0] + (a[0] - b[0]) * m / la, y0 = b[1] + (a[1] - b[1]) * m / la, x1 = b[0] + (c[0] - b[0]) * m / lc, y1 = b[1] + (c[1] - b[1]) * m / lc;
                for (int j = 0; j <= 6; j++) { double u = j / 6.0, v = 1 - u; o.Add(new[] { v * v * x0 + 2 * u * v * b[0] + u * u * x1, v * v * y0 + 2 * u * v * b[1] + u * u * y1 }); }
            }
            return softCache[pts] = o.ToArray();
        }
        static readonly Dictionary<string, (string light, string low, string line)> tones = new Dictionary<string, (string, string, string)>();
        static (string light, string low, string line) tone3(string c)
        {
            if (tones.TryGetValue(c, out var r)) return r; if (tones.Count > 300) tones.Clear();
            var q = Css.Parse(c); double lum = q.r * 0.3 + q.g * 0.59 + q.b * 0.11, sat = Mathf.Max(q.r, Mathf.Max(q.g, q.b)) - Mathf.Min(q.r, Mathf.Min(q.g, q.b));
            r = lum > 0.85 && sat < 0.12 ? ("#ffffff", mix(c, "#9fb2e2", 0.55), "#98a5cc") : lum < 0.3 ? (mix(c, "#a99bd8", 0.5), Toon.deep(c, 0.2), Toon.deep(c, 0.3)) : (mix(c, "#ffffff", 0.45), juicy(c, 0.9, 1.3), juicy(c, 0.7, 1.3));
            return tones[c] = r;
        }
        /// <summary>A deeper shade that gains colour instead of turning grey.</summary>
        static string juicy(string c, double v, double s)
        {
            Color.RGBToHSV(Css.Parse(c), out float h, out float sa, out float va); if (sa > 0.25f && h > 0.03f && h < 0.17f) h -= (float)(1 - v) * 0.12f;
            var q = Color.HSVToRGB(Mathf.Max(0, h), Mathf.Min(1, sa * (float)s), va * (float)v); return $"rgb({(int)(q.r * 255)},{(int)(q.g * 255)},{(int)(q.b * 255)})";
        }
        /// <summary>A round, softly lit fill: light from the upper left, deeper toward the lower right.</summary>
        static Grad lit(string c, double x, double y, double w, double h)
        {
            var tn = tone3(c); double R = Math.max(w, h); var g = ctx.createRadialGradient(x + w * 0.32, y + h * 0.22, R * 0.02, x + w * 0.42, y + h * 0.36, R * 0.8);
            g.addColorStop(0, tn.light); g.addColorStop(0.42, c); g.addColorStop(1, tn.low); return g;
        }
        /// <summary>Rosy cheeks for the faces that have none in their data.</summary>
        static double[][] cheeksOf(Pic p)
        {
            if (p.letter || p.snd == null && !ArtData.EXTRA_ART.Contains(p) || p.eyes == null || p.eyes.Length != 2 || p.dots != null && p.dots.Any(d => d.c.StartsWith("rgba"))) return null;
            var a = p.eyes[0]; var b = p.eyes[1]; double dx = Math.abs(a[0] - b[0]); if (dx < 0.145 || dx > 0.2 || Math.abs(a[1] - b[1]) > 0.01) return null;
            double l = Math.min(a[0], b[0]), r = Math.max(a[0], b[0]); return new[] { new[] { l - 0.05, a[1] + 0.095 }, new[] { r + 0.05, a[1] + 0.095 } };
        }

        /// <summary>Draw a picture. k: 0 = ink only, 1 = in color. user: the child's own colors (coloring mode).
        /// In color every part is lit like a little sculpture: rounded corners, a soft gradient, a gloss and a fine outline in its own shade.</summary>
        void render(Pic p, Box b, double k, int upto, string[] user, bool alive)
        {
            int n = upto < 0 ? p.strokes.Length : upto;
            ctx.lineCap = "round"; ctx.lineJoin = "round";
            if (k <= 0)
            {
                double ilw = Math.max(3, b.s * 0.022);
                for (int i = 0; i < n && i < p.strokes.Length; i++) { pathOf(p.strokes[i].pts, b); ctx.strokeStyle = INK; ctx.lineWidth = ilw; ctx.stroke(); }
                return;
            }
            double lw = Math.max(2.5, b.s * 0.017);
            Func<int, string> fillOf = i => user != null ? (i < user.Length && user[i] != null ? user[i] : "#ffffff") : p.strokes[i].fill;
            foreach (int i in Enumerable.Range(0, System.Math.Min(n, p.strokes.Length)).Where(i => p.strokes[i].fill != null).OrderBy(i => p.strokes[i].z).ToList())
            {
                var s = p.strokes[i]; string fc = fillOf(i);
                if (alive) { ctx.save(); partMove(p, i, b); }
                var pts = softened(s.pts); double d = b.s * 0.03; var bb = bounds(s.pts); var (gx, gy) = P(b, bb.x0, bb.y0); double gw = bb.w * b.s, gh = bb.h * b.s;
                ctx.globalAlpha = k;
                pathOf(pts, new Box(b.x + d * 0.2, b.y + d * 0.6, b.s)); ctx.closePath(); ctx.fillStyle = "rgba(60,35,95,.14)"; ctx.fill();
                pathOf(pts, b); ctx.closePath(); ctx.fillStyle = lit(fc, gx, gy, gw, gh); ctx.fill();
                ctx.save(); ctx.clip();
                if (bb.w > 0.1 && bb.h > 0.1)
                {
                    var (hx, hy) = P(b, bb.x0 + bb.w * 0.29, bb.y0 + bb.h * 0.2);
                    ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.beginPath(); ctx.ellipse(hx, hy, gw * 0.1, gh * 0.045, -0.6, 0, TAU); ctx.fill();
                }
                if (user != null && i < flash.Length && flash[i] > 0)
                {
                    if (i < floodAt.Length && floodAt[i] != null)
                    {
                        // the new paint spreads out from where the child tapped
                        double k2 = 1 - flash[i], ek = 1 - Math.pow(1 - k2, 3), rr = ek * b.s * 1.1;
                        var (fx, fy) = P(b, floodAt[i][0], floodAt[i][1]);
                        ctx.beginPath(); ctx.rect(b.x - b.s, b.y - b.s, b.s * 3, b.s * 3); ctx.moveTo(fx + Math.max(1, rr), fy); ctx.arc(fx, fy, Math.max(1, rr), 0, TAU);
                        ctx.fillStyle = lit(prevCol[i] ?? "#ffffff", gx, gy, gw, gh); ctx.fill("evenodd");
                        ctx.beginPath(); ctx.arc(fx, fy, Math.max(1, rr), 0, TAU); ctx.lineWidth = b.s * 0.03 * flash[i]; ctx.strokeStyle = "rgba(255,255,255,.8)"; ctx.stroke();
                    }
                    else { ctx.fillStyle = $"rgba(255,255,255,{flash[i] * 0.6})"; ctx.fillRect(b.x - b.s, b.y - b.s, b.s * 3, b.s * 3); }
                }
                ctx.restore();
                ctx.globalAlpha = 1;
                pathOf(pts, b); ctx.closePath(); ctx.strokeStyle = mix(tone3(fc).line, INK, 1 - k); ctx.lineWidth = lw * (1 - 0.5 * k); ctx.stroke();
                if (alive) ctx.restore();
            }
            if (p.rects != null) for (int r = 0; r < p.rects.Length; r++)
                {
                    var q = p.rects[r]; var (x, y) = P(b, q[0], q[1]); double rw = q[2] * b.s, rh = q[3] * b.s, rr = Math.min(rw, rh) * 0.18;
                    ctx.globalAlpha = k; ctx.fillStyle = lit(p.rectColors[r], x, y, rw, rh); rrect(ctx, x, y, rw, rh, rr); ctx.fill();
                    ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.beginPath(); ctx.moveTo(x + rw * 0.15, y + rh * 0.85); ctx.lineTo(x + rw * 0.55, y + rh * 0.15); ctx.lineTo(x + rw * 0.75, y + rh * 0.15); ctx.lineTo(x + rw * 0.35, y + rh * 0.85); ctx.closePath(); ctx.fill();
                    ctx.globalAlpha = 1; ctx.lineWidth = lw * 0.85; ctx.strokeStyle = mix("#ffffff", INK, 1 - k); rrect(ctx, x, y, rw, rh, rr); ctx.stroke();
                }
            for (int i = 0; i < n && i < p.strokes.Length; i++)
            {
                var s = p.strokes[i]; if (s.fill != null) continue;
                if (alive) { ctx.save(); partMove(p, i, b); }
                if (s.wide)
                {
                    double wdt = b.s * (p.letter ? 0.1 : 0.07);
                    string col = user != null ? (i < user.Length && user[i] != null ? user[i] : "#ffffff") : s.color ?? "#ffffff";
                    pathOf(s.pts, b); ctx.strokeStyle = mix(tone3(col).line, INK, 1 - k); ctx.lineWidth = wdt + lw * 1.1; ctx.stroke();
                    ctx.globalAlpha = k; ctx.strokeStyle = tone3(col).low; ctx.lineWidth = wdt; ctx.stroke();
                    pathOf(s.pts, new Box(b.x, b.y - wdt * 0.12, b.s)); ctx.strokeStyle = col; ctx.lineWidth = wdt * 0.72; ctx.stroke();
                    pathOf(s.pts, new Box(b.x - wdt * 0.08, b.y - wdt * 0.24, b.s)); ctx.strokeStyle = "rgba(255,255,255,.45)"; ctx.lineWidth = wdt * 0.18; ctx.stroke();
                    if (user != null && i < flash.Length && flash[i] > 0) { pathOf(s.pts, b); ctx.strokeStyle = $"rgba(255,255,255,{flash[i] * 0.6})"; ctx.lineWidth = wdt; ctx.stroke(); }
                    ctx.globalAlpha = 1;
                }
                else
                {
                    pathOf(s.pts, b); ctx.strokeStyle = s.color != null ? mix(tone3(s.color).line, INK, 1 - k) : INK; ctx.lineWidth = lw * (s.color != null ? 1.1 : 1.1 - 0.4 * k); ctx.stroke();
                    if (s.color != null) { ctx.globalAlpha = k; ctx.strokeStyle = s.color; ctx.lineWidth = lw * 0.5; ctx.stroke(); ctx.globalAlpha = 1; }
                }
                if (alive) ctx.restore();
            }
            ctx.globalAlpha = k;
            Action<double, double, Action> onPart = (u, v, fn) => { int own = alive ? ownerOf(p, u, v) : -1; if (own >= 0) { ctx.save(); partMove(p, own, b); } fn(); if (own >= 0) ctx.restore(); };
            if (p.dots != null) foreach (var d in p.dots) onPart(d.x, d.y, () =>
                {
                    var (x, y) = P(b, d.x, d.y); double r = d.r * b.s;
                    ctx.beginPath(); ctx.arc(x, y, r, 0, TAU); bool sheer = d.c.StartsWith("rgba") || d.c == "#c98e3d"; ctx.fillStyle = sheer || r < 3 ? (Paint)d.c : lit(d.c, x - r, y - r, r * 2, r * 2); ctx.fill();
                    if (r > 5 && !sheer) { ctx.beginPath(); ctx.arc(x - r * 0.3, y - r * 0.35, r * 0.28, 0, TAU); ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.fill(); }
                });
            if (p.ovals != null) foreach (var o in p.ovals) onPart(o.x, o.y, () => { var (x, y) = P(b, o.x, o.y); double ox = o.rx * b.s, oy = o.ry * b.s; ctx.beginPath(); ctx.ellipse(x, y, ox, oy, o.rot, 0, TAU); ctx.fillStyle = o.c.StartsWith("rgba") || ox < 3 ? (Paint)o.c : lit(o.c, x - ox, y - oy, ox * 2, oy * 2); ctx.fill();
                    if (o.c == INK && Math.abs(o.x - 0.5) < 0.01 && ox > 4) { ctx.beginPath(); ctx.ellipse(x - ox * 0.3, y - oy * 0.4, ox * 0.32, oy * 0.22, -0.3, 0, TAU); ctx.fillStyle = "rgba(255,255,255,.75)"; ctx.fill(); } });
            var ck = cheeksOf(p); if (ck != null) foreach (var c in ck) { var (x, y) = P(b, c[0], c[1]); ctx.beginPath(); ctx.ellipse(x, y, b.s * 0.036, b.s * 0.026, 0, 0, TAU); ctx.fillStyle = "rgba(255,110,150,.42)"; ctx.fill(); }
            ctx.strokeStyle = INK; ctx.lineCap = "round";
            if (p.lines != null) foreach (var l in p.lines) { var (x0, y0) = P(b, l[0], l[1]); var (x1, y1) = P(b, l[2], l[3]); ctx.lineWidth = lw * 0.7; ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1); ctx.stroke(); }
            if (p.smiles != null) foreach (var m in p.smiles) { var (x, y) = P(b, m[0], m[1]); ctx.lineWidth = lw * 0.9; ctx.beginPath(); ctx.arc(x, y - m[2] * b.s * 0.3, m[2] * b.s, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); }
            bool blink = ((t + p.n.Length * 0.37) % 3.6) < 0.13;
            if (p.eyes != null) foreach (var e in p.eyes)
                {
                    var (x, y) = P(b, e[0], e[1]); double r = e[2] * b.s * 1.25; if (p.eyes.Length == 2) r = Math.min(r, Math.hypot(p.eyes[0][0] - p.eyes[1][0], p.eyes[0][1] - p.eyes[1][1]) * b.s * 0.42);
                    if (blink && user != null) { ctx.lineWidth = lw * 0.9; ctx.beginPath(); ctx.arc(x, y - r * 0.4, r, 0.2 * Math.PI, 0.8 * Math.PI); ctx.stroke(); continue; }
                    ctx.beginPath(); ctx.ellipse(x, y, r, r * 1.24, 0, 0, TAU); ctx.fillStyle = "#33264f"; ctx.fill();
                    ctx.beginPath(); ctx.ellipse(x, y + r * 0.6, r * 0.62, r * 0.42, 0, 0, TAU); ctx.fillStyle = "rgba(150,110,220,.6)"; ctx.fill();
                    ctx.fillStyle = "#fff";
                    ctx.beginPath(); ctx.arc(x + r * 0.3, y - r * 0.45, r * 0.42, 0, TAU); ctx.fill();
                    ctx.beginPath(); ctx.arc(x - r * 0.38, y + r * 0.4, r * 0.17, 0, TAU); ctx.fill();
                }
            if (p.rings != null) foreach (var r in p.rings) { var (x, y) = P(b, r[0], r[1]); ctx.beginPath(); ctx.arc(x, y, r[2] * b.s, 0, TAU); ctx.fillStyle = "rgba(190,230,255,.35)"; ctx.fill(); ctx.strokeStyle = "#7cc6f0"; ctx.lineWidth = Math.max(2, lw * 0.5); ctx.stroke(); }
            ctx.globalAlpha = 1;
        }
        static void partial(St s, Box b, int upto)
        {
            if (upto < 2) return;
            ctx.beginPath(); for (int i = 0; i < upto && i < s.len; i++) { var (x, y) = P(b, s.rs[i][0], s.rs[i][1]); if (i > 0) ctx.lineTo(x, y); else ctx.moveTo(x, y); }
            ctx.strokeStyle = INK; ctx.lineWidth = Math.max(3, b.s * 0.018); ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.stroke();
        }
        void choose(Pic p)
        {
            pic = p; phase = "demo"; cur = 0; demoK = 0; fillK = 0; idx = 0; waitT = 0.6; colors = new string[p.strokes.Length]; flash = new double[p.strokes.Length]; prevCol = new string[p.strokes.Length]; floodAt = new double[p.strokes.Length][]; finished = false; nextBtn = null; wordK = 0;
            layout(); ink.x.clearRect(0, 0, W, H);
            say(p.letter ? "Písmenko " + p.n + ". Dívej se, jak se píše!" : "Nakreslíme " + p.acc + ". Dívej se!", true);
        }
        void toPick() { phase = "pick"; pic = null; ptr = null; layout(); say(cat == "letter" ? "Vyber si písmenko!" : cat == "animal" ? "Vyber si zvířátko!" : "Vyber si, co budeme kreslit!", true); }
        void finishStroke()
        {
            chime(); sparkleSound(0.03); buzz(20);
            var s = pic.strokes[cur];
            for (int i = 0; i < s.len; i += 6) { var (x, y) = P(box, s.rs[i][0], s.rs[i][1]); particles.Add(new Particle { x = x, y = y, vx = rand(-40, 40), vy = rand(-80, -20), g = 120, life = 0.7, size = rand(5, 9), color = pick(new[] { "#ffc21a", "#ff7eb6", "#7cc6f0" }), star = true }); }
            cur++; idx = 0;
            if (cur < pic.strokes.Length) { say(pic.strokes[cur].say ?? "Výborně! Ještě jednu čáru.", true); return; }
            ptr = null;
            if (pic.letter)
            {
                phase = "word"; wordK = 0; fanfare();
                say(pic.n + " jako " + pic.word + "!", true);
                setTimeout(() => { if (current == this && phase == "word") startColor(); }, 2600);
            }
            else { tone(660, 0.2, "triangle", 0.15, 990); startColor(); }
        }
        void startColor() { phase = "color"; sel = 0; say("Teď si to vybarvi! Vyber barvu a ťukni do obrázku.", true); }
        bool colorAt(double x, double y)
        {
            int hit = -1;
            foreach (int i in colorable(pic))
            {
                var s = pic.strokes[i];
                if (!s.wide) continue;
                foreach (var q in s.rs) { var (px, py) = P(box, q[0], q[1]); if (Math.hypot(x - px, y - py) < box.s * 0.07) { hit = i; break; } }
                if (hit >= 0) break;
            }
            if (hit < 0)
            {
                var regions = colorable(pic).Where(i => pic.strokes[i].fill != null).OrderByDescending(i => pic.strokes[i].z).ThenByDescending(i => i);
                foreach (int i in regions)
                {
                    var path = new Path2D(); var pts = pic.strokes[i].pts;
                    for (int j = 0; j < pts.Length; j++) { var (px, py) = P(box, pts[j][0], pts[j][1]); if (j > 0) path.lineTo(px, py); else path.moveTo(px, py); }
                    path.closePath();
                    if (pctx.isPointInPath(path, x, y)) { hit = i; break; }
                }
            }
            if (hit < 0) return false;
            var (col, name) = PALETTE[sel];
            prevCol[hit] = colors[hit] ?? "#ffffff"; floodAt[hit] = new[] { (x - box.x) / box.s, (y - box.y) / box.s };
            colors[hit] = col ?? pic.strokes[hit].fill ?? pic.strokes[hit].color; flash[hit] = 1; lastColorT = t; saveColors();
            noise(0.18, 0.06, 700); popSound(PENTA[sel % PENTA.Length]); sparkleSound(0.025); buzz(12); burst(x, y, colors[hit], 18, 260);
            if (name != "kouzlo") say(Txt.Cap(name) + "!");
            if (!finished && colorable(pic).All(i => colors[i] != null))
            {
                finished = true;
                if (!drawn.Contains(pic.n)) { drawn.Add(pic.n); PlayerPrefs.SetString("bublinky-drawn", string.Join("|", drawn)); PlayerPrefs.Save(); }
                var pp = pic;
                setTimeout(() =>
                {
                    fanfare(); confetti(6); reward(); celeb = 1;
                    var a = pp.snd != null ? ANIMALS.FirstOrDefault(q => q.e == pp.snd) : null;
                    if (a != null) { setTimeout(() => animalSound(a), 600); setTimeout(() => say(pp.n + ". " + a.s + " Děkuju, jsem krásně barevný!", true), 1100); }
                    else if (pp.snd == "dino") { setTimeout(() => { tone(140, 0.9, "sawtooth", 0.09, 70); noise(0.8, 0.08, 400); }, 600); setTimeout(() => say("Dinosaurus. Rrraaa! Děkuju, jsem krásně barevný!", true), 1300); }
                    else if (pp.snd != null) { var fs = new[] { 1800.0, 2200, 1900, 2400 }; for (int i = 0; i < 4; i++) tone(fs[i], 0.08, "sine", 0.1, fs[i] * 1.2, 0.6 + i * 0.12); setTimeout(() => say(pp.n + ". Píp píp! Děkuju!", true), 1100); }
                    else say(pp.letter ? "Krásné písmenko " + pp.n + "!" : "To je krásně vybarvené!", true);
                }, 300);
            }
            return true;
        }
        /// <summary>In Slovak D is for "darček" and K for "koník" (torta and mačka start with other letters).</summary>
        static string letterPic(Pic p) => !Lang.sk ? p.e : p.n == "D" ? "🎁" : p.n == "K" ? "🐴" : p.e;
        static void drawPencil(double x, double y)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(-0.75);
            double L = 70, Wd = 16;
            ctx.fillStyle = INK; ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(7, -4); ctx.lineTo(7, 4); ctx.fill();
            ctx.fillStyle = "#f2d3a0"; ctx.beginPath(); ctx.moveTo(6, -3.5); ctx.lineTo(20, -Wd / 2); ctx.lineTo(20, Wd / 2); ctx.lineTo(6, 3.5); ctx.closePath(); ctx.fill();
            ctx.fillStyle = "#ffc21a"; ctx.fillRect(20, -Wd / 2, L - 20, Wd);
            ctx.fillStyle = "#f2a900"; ctx.fillRect(20, Wd / 6, L - 20, Wd / 3);
            ctx.fillStyle = "#c9cfdb"; ctx.fillRect(L, -Wd / 2, 9, Wd);
            ctx.fillStyle = "#ff7e9a"; rrect(ctx, L + 9, -Wd / 2, 12, Wd, 4); ctx.fill();
            ctx.lineWidth = 2; ctx.strokeStyle = INK; ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(20, -Wd / 2); ctx.lineTo(L + 21, -Wd / 2); ctx.lineTo(L + 21, Wd / 2); ctx.lineTo(20, Wd / 2); ctx.closePath(); ctx.stroke();
            ctx.restore();
        }

        public override void debug(string arg)
        {
            var a = arg.Split(':');
            if (a[0] == "pick") { cat = a.Length > 1 ? a[1] : "animal"; toPick(); return; }
            var all = ArtData.ANIMAL_PICS.Concat(ArtData.PICS).ToArray();
            var p = all[int.Parse(a.Length > 1 ? a[1] : "0") % all.Length];
            choose(p); cur = p.strokes.Length; fillK = 1; phase = "show";
            if (a[0] == "color" || a[0] == "done") { phase = "color"; finished = a[0] == "done"; foreach (int i in colorable(p)) colors[i] = PALETTE[(i * 3) % 8].c; if (a.Length > 2) { int f0 = colorable(p)[0]; colors[f0] = PALETTE[0].c; prevCol[f0] = "#ffffff"; floodAt[f0] = new[] { 0.5, 0.5 }; flash[f0] = double.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture); freezeFlash = true; } }
        }
        public override void enter(bool demo) { phase = "pick"; pic = null; layout(); setTimeout(() => { if (current == this) say("Vyber si, co budeme kreslit!", true); }, 400); }
        public override void resize() { if (ink != null) layout(); }
        public override void update(double dt)
        {
            hintT += dt; wordK = Math.min(1, wordK + dt * 1.5); celeb = Math.max(0, celeb - dt * 0.5);
            if (!freezeFlash) for (int i = 0; i < flash.Length; i++) flash[i] = Math.max(0, flash[i] - dt * 1.7);
            if (phase == "demo")
            {
                if (waitT > 0) { waitT -= dt; return; }
                if (cur < pic.strokes.Length)
                {
                    var s = pic.strokes[cur];
                    if (idx == 0 && s.say != null && demoK == 0) say(s.say, true);
                    demoK = 1; idx = Math.min(s.len, idx + dt * 75);
                    double n = now(); if (n - lastNote > 110) { lastNote = n; noise(0.07, 0.022, rand(2200, 3400)); }
                    if (idx >= s.len) { cur++; idx = 0; demoK = 0; waitT = 0.35; }
                }
                else
                {
                    fillK = Math.min(1, fillK + dt * 1.2);
                    if (fillK >= 1) { say(pic.letter ? "Takhle se píše " + pic.n + ". Až budeš chtít, ťukni na Pokračovat." : "Hotovo! Až budeš chtít kreslit, ťukni na Pokračovat.", true); phase = "show"; }
                }
            }
        }
        public override void draw()
        {
            if (phase == "pick") { cachedLayer("drawPick", "pick|" + cat + "|" + string.Join(",", drawn) + "|" + saved.Count + "|" + saved.Sum(kv => kv.Value.Count(c => c != null)), () => { desk(); drawScene(); }); return; }
            cachedLayer("drawDesk", "desk|" + box.x + "|" + box.y + "|" + box.s, () => { desk(); paper(); });
            if (celeb > 0) { double k = 1 + Math.sin(celeb * Math.PI * 4) * celeb * 0.05; ctx.save(); ctx.translate(box.x + box.s / 2, box.y + box.s / 2); ctx.scale(k, k); ctx.translate(-box.x - box.s / 2, -box.y - box.s / 2); }
            drawScene();
            if (celeb > 0) ctx.restore();
        }
        /// <summary>Slowly turning light rays behind a finished picture.</summary>
        static void sunburst(Box b)
        {
            double cx = b.x + b.s / 2, cy = b.y + b.s / 2, R = b.s * 0.62, a0 = t * 0.25;
            ctx.save(); ctx.beginPath(); ctx.rect(b.x - 10, b.y - 10, b.s + 20, b.s + 20); ctx.clip();
            var g = ctx.createRadialGradient(cx, cy, 0, cx, cy, R); g.addColorStop(0, "rgba(255,220,110,.55)"); g.addColorStop(1, "rgba(255,220,110,0)");
            ctx.fillStyle = g;
            for (int i = 0; i < 12; i++) { double a = a0 + i * TAU / 12; ctx.beginPath(); ctx.moveTo(cx, cy); ctx.arc(cx, cy, R, a, a + TAU / 24); ctx.closePath(); ctx.fill(); }
            ctx.restore();
        }
        /// <summary>A rounded wooden tray the crayons lie in.</summary>
        static void tray()
        {
            var cs = chips(); double x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
            foreach (var c in cs) { x0 = Math.min(x0, c.x - c.r); y0 = Math.min(y0, c.y - c.r * 2.2); x1 = Math.max(x1, c.x + c.r); y1 = Math.max(y1, c.y + c.r * 1.4); }
            double pd = 10; x0 -= pd; y0 -= pd; x1 += pd; y1 += pd;
            ctx.fillStyle = "rgba(43,35,64,.12)"; rrect(ctx, x0, y0 + 6, x1 - x0, y1 - y0, 22); ctx.fill();
            ctx.fillStyle = "#c98a4b"; rrect(ctx, x0, y0 + 3, x1 - x0, y1 - y0, 22); ctx.fill();
            var g = ctx.createLinearGradient(0, y0, 0, y1); g.addColorStop(0, "#f7d39b"); g.addColorStop(1, "#eab676");
            ctx.fillStyle = g; rrect(ctx, x0, y0, x1 - x0, y1 - y0, 22); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.4)"; rrect(ctx, x0 + 12, y0 + 4, x1 - x0 - 24, 5, 2.5); ctx.fill();
        }
        static void desk()
        {
            double k = Math.min(W, H); Scenes.vfill(0, 0, W, H, "#45bcff", "#d3f3ff");
            Scenes.cloud(W * 0.08, H * 0.3, k * 0.07); Scenes.cloud(W * 0.92, H * 0.24, k * 0.08); Scenes.cloud(W * 0.8, H * 0.52, k * 0.05);
            Scenes.hill(H * 0.8, k * 0.03, 1.3, 0, "#b4ec5c"); foreach (var u in new[] { 0.04, 0.93 }) Scenes.tree(u * W, H * 0.86, k * 0.13); Scenes.hill(H * 0.88, k * 0.025, 1.3, 2, "#84dc3f", "#46b52f");
            // confetti dots
            var cols = new[] { "#ffc21a", "#ff7eb6", "#7cc6f0", "#a066ff", "#3cc46e" };
            for (int i = 0; i < 22; i++) { double x = (i * 157 + 30) % W, y = (i * 97 + 40) % (H * 0.75); ctx.globalAlpha = 0.35; ctx.beginPath(); ctx.arc(x, y, 3 + (i % 3) * 2, 0, TAU); ctx.fillStyle = cols[i % 5]; ctx.fill(); }
            ctx.globalAlpha = 1;
        }
        void paper()
        {
            double m = 16, fw = 12, px = box.x - m, py = box.y - m, pw = box.s + m * 2;
            ctx.save(); ctx.translate(px + pw / 2, py + pw / 2);
            double o = pw / 2 + fw, R = 30;
            ctx.fillStyle = "rgba(43,35,64,.14)"; rrect(ctx, -o + 2, -o + 10, o * 2, o * 2, R); ctx.fill();
            // chunky frame: darker base, lighter face
            ctx.fillStyle = "#f5a93a"; rrect(ctx, -o, -o + 4, o * 2, o * 2, R); ctx.fill();
            var fg = ctx.createLinearGradient(0, -o, 0, o); fg.addColorStop(0, "#ffd36b"); fg.addColorStop(1, "#ffbf47");
            ctx.fillStyle = fg; rrect(ctx, -o, -o, o * 2, o * 2, R); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.45)"; rrect(ctx, -o + 10, -o + 4, o * 2 - 20, 5, 2.5); ctx.fill();
            // canvas with a slight inner shadow and a dot grid
            ctx.fillStyle = "#e9d9c4"; rrect(ctx, -pw / 2, -pw / 2, pw, pw, R - fw); ctx.fill();
            ctx.fillStyle = "#fffdf8"; rrect(ctx, -pw / 2, -pw / 2 + 4, pw, pw - 4, R - fw); ctx.fill();
            ctx.fillStyle = "rgba(160,170,200,.22)";
            for (double y = -pw / 2 + 26; y < pw / 2 - 10; y += 26) for (double x = -pw / 2 + 26; x < pw / 2 - 10; x += 26) { ctx.beginPath(); ctx.arc(x, y, 1.6, 0, TAU); ctx.fill(); }
            ctx.restore();
        }
        void drawScene()
        {
            if (phase == "pick")
            {
                foreach (var tb in tabs)
                {
                    bool on = tb.id == cat;
                    string tc = tb.id == "animal" ? "#ff7eb6" : tb.id == "pic" ? "#3d8bff" : "#3cc46e";
                    ctx.fillStyle = on ? mix(tc, INK, 0.3) : "rgba(43,35,64,.12)"; rrect(ctx, tb.x - tb.w / 2, tb.y - tb.h / 2 + 4, tb.w, tb.h, tb.h / 2); ctx.fill();
                    ctx.fillStyle = on ? tc : "#ffffff"; rrect(ctx, tb.x - tb.w / 2, tb.y - tb.h / 2, tb.w, tb.h, tb.h / 2); ctx.fill();
                    ctx.fillStyle = "rgba(255,255,255,.35)"; rrect(ctx, tb.x - tb.w / 2 + tb.h * 0.4, tb.y - tb.h / 2 + 4, tb.w - tb.h * 0.8, tb.h * 0.18, tb.h * 0.09); ctx.fill();
                    ctx.font = $"800 {Math.round(17 * U)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = on ? "#fff" : INK; ctx.fillText(tb.n, tb.x, tb.y + 1);
                }
                var bgs = new[] { "#fff4c9", "#ffe3ec", "#dff4ff", "#e3f7dc", "#f0e6ff", "#ffe9d6" };
                for (int ci = 0; ci < cards.Count; ci++)
                {
                    var c = cards[ci];
                    string cb = bgs[ci % 6];
                    ctx.fillStyle = "rgba(43,35,64,.1)"; rrect(ctx, c.x, c.y + 8, c.s, c.s, 22); ctx.fill();
                    ctx.fillStyle = mix(cb, INK, 0.18); rrect(ctx, c.x, c.y + 5, c.s, c.s, 22); ctx.fill();
                    var cg = ctx.createLinearGradient(0, c.y, 0, c.y + c.s); cg.addColorStop(0, mix(cb, "#ffffff", 0.5)); cg.addColorStop(1, cb);
                    ctx.fillStyle = cg; rrect(ctx, c.x, c.y, c.s, c.s, 22); ctx.fill();
                    ctx.lineWidth = 3; ctx.strokeStyle = "#ffffff"; rrect(ctx, c.x + 1.5, c.y + 1.5, c.s - 3, c.s - 3, 20.5); ctx.stroke();
                    if (c.p.letter)
                    {
                        ctx.font = $"800 {Math.round(c.s * 0.58)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                        ctx.fillStyle = PALETTE[ci % 8].c; ctx.fillText(c.p.n, c.x + c.s * 0.42, c.y + c.s * 0.52);
                        emoji(letterPic(c.p), c.x + c.s * 0.76, c.y + c.s * 0.74, c.s * 0.3);
                    }
                    else
                    {
                        saved.TryGetValue(c.p.n, out var user);
                        render(c.p, new Box(c.x + c.s * 0.14, c.y + c.s * 0.04, c.s * 0.72), 1, -1, user, false);
                        ctx.font = $"800 {Math.round(Math.max(13, c.s * 0.12))}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                        ctx.fillText(c.p.n, c.x + c.s / 2, c.y + c.s * 0.88);
                    }
                    if (drawn.Contains(c.p.n)) { starPath(c.x + c.s - 14, c.y + 14, 10); ctx.fillStyle = "#ffc21a"; ctx.fill(); ctx.lineWidth = 2; ctx.strokeStyle = "#e09a00"; ctx.stroke(); }
                }
                return;
            }
            var b = box;
            if (phase == "demo" || phase == "show")
            {
                if (fillK >= 1 && ArtData.ANIMAL_PICS.Contains(pic)) drawAlive(b, null);
                else if (fillK > 0) render(pic, b, fillK, -1, null, false);
                else
                {
                    render(pic, b, 0, cur, null, false);
                    if (cur < pic.strokes.Length)
                    {
                        var s = pic.strokes[cur]; partial(s, b, (int)Math.floor(idx));
                        int i = System.Math.Min(s.len - 1, (int)Math.floor(idx)); var (x, y) = P(b, s.rs[i][0], s.rs[i][1]);
                        drawPencil(x, y);
                    }
                }
                if (phase == "show")
                {
                    var cb = contBtn(); double pulse = 1 + 0.05 * Math.sin(t * 5);
                    ctx.save(); ctx.translate(cb.x, cb.y); ctx.scale(pulse, pulse);
                    ctx.fillStyle = "#2b9a5a"; rrect(ctx, -cb.w / 2, -cb.h / 2 + 5, cb.w, cb.h, cb.h / 2); ctx.fill();
                    ctx.fillStyle = "#3cc46e"; rrect(ctx, -cb.w / 2, -cb.h / 2, cb.w, cb.h, cb.h / 2); ctx.fill();
                    ctx.font = $"800 {Math.round(cb.h * 0.42)}px \"Baloo 2\""; ctx.fillStyle = "#fff"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                    ctx.fillText("Pokračovat ▶", 0, 2);
                    ctx.restore();
                    double bob = Math.abs(Math.sin(t * 4)) * 12;
                    if (W > H) arrow(cb.x, cb.y - cb.h / 2 - 8 - bob, Math.PI / 2, 22 * U);
                    else arrow(cb.x - cb.w / 2 - 10 - bob, cb.y, 0, 22 * U);
                }
                return;
            }
            if (phase == "word" || phase == "color")
            {
                if (finished) sunburst(b);
                if (phase == "color") tray();
                bool blinkNow = ((t + pic.n.Length * 0.37) % 3.6) < 0.13;
                if (finished && ArtData.ANIMAL_PICS.Contains(pic)) drawAlive(b, colors);
                else if (flash.Any(f => f > 0)) render(pic, b, 1, -1, colors, false);
                else cachedLayer("drawPic", "pic|" + pic.n + "|" + string.Join(",", colors.Select(c => c ?? "")) + "|" + blinkNow + "|" + b.x + "|" + b.y + "|" + b.s, () => render(pic, b, 1, -1, colors, false));
                if (pic.letter)
                {
                    double k = easeBack(Math.min(1, wordK)), ex = W > H ? b.x + b.s + 10 : b.x + b.s * 0.86, ey = W > H ? b.y + b.s * 0.75 : b.y + b.s * 0.92;
                    ctx.save(); ctx.translate(ex, ey); ctx.scale(k, k); emoji(letterPic(pic), 0, 0, b.s * 0.3); ctx.restore();
                }
                if (phase == "color")
                {
                    foreach (var c in chips())
                    {
                        bool on = c.i == sel; double r = c.r * (on ? 1.08 : 0.9);
                        if (PALETTE[c.i].c != null) { drawCrayon(c.x, c.y - 4, c.r * 0.95, c.r * 2.1, PALETTE[c.i].c, on); continue; }
                        ctx.beginPath(); ctx.arc(c.x, c.y + 3, r, 0, TAU); ctx.fillStyle = "rgba(43,35,64,.15)"; ctx.fill();
                        ctx.beginPath(); ctx.arc(c.x, c.y, r, 0, TAU); ctx.fillStyle = "#fff3c4"; ctx.fill();
                        emoji("🪄", c.x, c.y, r * 1.3);
                        if (on) { ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.beginPath(); ctx.arc(c.x, c.y, r + 4, 0, TAU); ctx.stroke(); }
                    }
                    if (!finished && t - lastColorT > 2.5)
                    {
                        int i = colorable(pic).Where(j => colors[j] == null).DefaultIfEmpty(-1).First();
                        if (i >= 0)
                        {
                            var pts = pic.strokes[i].pts; double ux = 0, uy = 0; foreach (var q in pts) { ux += q[0]; uy += q[1]; }
                            var (ax, ay) = P(b, ux / pts.Length, uy / pts.Length); double bob = Math.abs(Math.sin(t * 4)) * 14;
                            arrow(ax, ay - 8 - bob, Math.PI / 2, 26 * U);
                        }
                    }
                    if (finished)
                    {
                        nextBtn = W > H ? contBtn() : (W / 2, TOP + 22, 150, 44);
                        var nb = nextBtn.Value;
                        double bob = Math.abs(Math.sin(t * 4)) * 12;
                        if (W > H) arrow(nb.x, nb.y - nb.h / 2 - 8 - bob, Math.PI / 2, 22 * U); else arrow(nb.x - nb.w / 2 - 11 - bob, nb.y, 0, 24);
                        double pulse = 1 + 0.05 * Math.sin(t * 5);
                        ctx.save(); ctx.translate(nb.x, nb.y); ctx.scale(pulse, pulse);
                        ctx.fillStyle = "#2b9a5a"; rrect(ctx, -nb.w / 2, -nb.h / 2 + 5, nb.w, nb.h, nb.h / 2); ctx.fill();
                        ctx.fillStyle = "#3cc46e"; rrect(ctx, -nb.w / 2, -nb.h / 2, nb.w, nb.h, nb.h / 2); ctx.fill();
                        ctx.fillStyle = "rgba(255,255,255,.3)"; rrect(ctx, -nb.w / 2 + nb.h * 0.4, -nb.h / 2 + 5, nb.w - nb.h * 0.8, nb.h * 0.16, nb.h * 0.08); ctx.fill();
                        ctx.font = $"800 {Math.round(nb.h * 0.42)}px \"Baloo 2\""; ctx.fillStyle = "#fff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText("Další ▶", 0, 2);
                        ctx.restore();
                    }
                }
                return;
            }
            // trace
            ctx.drawImage(ink.c, 0, 0, W, H);
            cachedLayer("drawGuides", "tr|" + pic.n + "|" + cur + "|" + b.x + "|" + b.y + "|" + b.s, () =>
            {
                ctx.globalAlpha = 0.25; cachedLayer("drawModel", "model|" + pic.n + "|" + b.x + "|" + b.y + "|" + b.s, () => render(pic, b, 1, -1, null, false)); ctx.globalAlpha = 1;
                ctx.setLineDash(new double[] { 2, 14 }); ctx.lineCap = "round";
                for (int i = 0; i < pic.strokes.Length; i++)
                {
                    if (i < cur) continue;
                    var s = pic.strokes[i];
                    pathOf(s.pts, b); ctx.strokeStyle = i == cur ? "#9aa3b5" : "#d6dbe4"; ctx.lineWidth = i == cur ? Math.max(6, b.s * 0.022) : Math.max(4, b.s * 0.014); ctx.stroke();
                }
                ctx.setLineDash(new double[0]);
                render(pic, b, 0, cur, null, false);
            });
            var st = pic.strokes[cur]; int ii = (int)idx; partial(st, b, ii + 1);
            double span = Math.max(2, Math.min(30, st.len - 1 - ii));
            double run = Math.min(st.len - 2, ii + 3 + ((hintT * 14) % span));
            var a0 = st.rs[System.Math.Max(0, (int)Math.floor(run) - 2)]; var a1 = st.rs[System.Math.Min(st.len - 1, (int)Math.floor(run) + 2)];
            var (gx, gy) = P(b, st.rs[(int)Math.floor(run)][0], st.rs[(int)Math.floor(run)][1]);
            arrow(gx, gy, Math.atan2(a1[1] - a0[1], a1[0] - a0[0]), 20 * U);
            var (sx, sy) = P(b, st.rs[System.Math.Min(ii, st.len - 1)][0], st.rs[System.Math.Min(ii, st.len - 1)][1]);
            ctx.beginPath(); ctx.arc(sx, sy, 16 + 4 * Math.sin(t * 6), 0, TAU); ctx.fillStyle = "rgba(60,196,110,.3)"; ctx.fill();
            ctx.beginPath(); ctx.arc(sx, sy, 10, 0, TAU); ctx.fillStyle = "#3cc46e"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#fff"; ctx.stroke();
        }
        public override void down(double x, double y, int id)
        {
            if (phase == "pick")
            {
                var tb = tabs.FirstOrDefault(q => Math.abs(x - q.x) < q.w / 2 && Math.abs(y - q.y) < q.h / 2 + 4);
                if (tb != null) { if (tb.id != cat) { cat = tb.id; layout(); tone(660, 0.12, "triangle", 0.12, 880); say(tb.n, true); } return; }
                var c = cards.FirstOrDefault(q => x > q.x && x < q.x + q.s && y > q.y && y < q.y + q.s); if (c != null) { buzz(10); popSound(660); choose(c.p); }
                return;
            }
            if (phase == "color")
            {
                if (finished && nextBtn.HasValue && Math.abs(x - nextBtn.Value.x) < nextBtn.Value.w / 2 && Math.abs(y - nextBtn.Value.y) < nextBtn.Value.h / 2 + 4) { toPick(); return; }
                var c = chips().FirstOrDefault(q => Math.hypot(x - q.x, y - q.y) < q.r + 5);
                if (c != null) { sel = c.i; tone(392 + c.i * 50, 0.12, "triangle", 0.13); buzz(8); if (PALETTE[c.i].n == "kouzlo") say("Kouzelná hůlka vrátí původní barvy.", true); return; }
                if (!colorAt(x, y)) tone(300, 0.08, "sine", 0.05, 260);
                return;
            }
            if (phase == "show")
            {
                var cb = contBtn();
                if (Math.abs(x - cb.x) < cb.w / 2 + 8 && Math.abs(y - cb.y) < cb.h / 2 + 8)
                {
                    buzz(15); chime();
                    phase = "trace"; cur = 0; idx = 0; fillK = 0; ink.x.clearRect(0, 0, W, H);
                    say("Teď ty! Začni u zelené tečky a jeď podle šipky.", true);
                }
                return;
            }
            if (phase != "trace") return;
            ptr = new Ptr { x = x, y = y, id = id };
            Trace(x, y, id, true);
        }
        public override void move(double x, double y, int id) => Trace(x, y, id, false);
        void Trace(double x, double y, int id, bool first)
        {
            if (phase != "trace" || ptr == null || ptr.id != id) return;
            double wdt = Math.max(10, box.s * 0.035);
            crayonLine(ink.x, first ? x - 0.1 : ptr.x, first ? y : ptr.y, x, y, wdt, TRACE_COLS[cur % TRACE_COLS.Length]);
            if (t - sparkT > 0.06 && Math.hypot(x - ptr.x, y - ptr.y) > 2) { sparkT = t; particles.Add(new Particle { x = x + rand(-8, 8), y = y + rand(-8, 8), vx = rand(-30, 30), vy = rand(-60, -10), g = 60, life = 0.5, size = rand(4, 7), color = pick(new[] { "#ffc21a", "#ffffff", "#ff7eb6" }), star = true }); }
            if (t - scratchT > 0.09 && Math.hypot(x - ptr.x, y - ptr.y) > 3) { scratchT = t; noise(0.06, 0.018, rand(2500, 3600)); }
            ptr.x = x; ptr.y = y;
            var s = pic.strokes[cur]; double tol = Math.max(30, box.s * 0.07);
            int best = -1, i0 = (int)idx;
            for (int j = i0; j < System.Math.Min(s.len, i0 + 10); j++) { var (px, py) = P(box, s.rs[j][0], s.rs[j][1]); if (Math.hypot(x - px, y - py) < tol) best = j; }
            if (best >= i0)
            {
                idx = best + 1;
                double n = now(); if (n - lastNote > 110) { lastNote = n; tone(PENTA[System.Math.Min(PENTA.Length - 1, (int)(idx / s.len * PENTA.Length))], 0.5, "marimba", 0.11, 0, 0, (x / W - 0.5) * 1.2); }
                if (idx >= s.len - 1) finishStroke();
            }
            else if (first && hintT > 6) { hintT = 0; say("Začni u zelené tečky.", true); }
        }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }
    }
}
