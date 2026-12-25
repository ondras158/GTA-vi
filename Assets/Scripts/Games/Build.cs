using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>A place with a choice of little games. The home button leads from a game back to the choice.
    /// Stavba is the building site with eight games; the school bus (Bus.cs) has its own street.</summary>
    public class Build : Game
    {
        const double TAU = Math.PI * 2;
        public struct Rc { public double x, y, w, h; public Rc(double x, double y, double w, double h) { this.x = x; this.y = y; this.w = w; this.h = h; } public double cx => x + w / 2; public double cy => y + h / 2; public bool has(double px, double py) => px >= x && px <= x + w && py >= y && py <= y + h; }

        /// <summary>One of the building games.</summary>
        public abstract class Site
        {
            public Build b; public int round;
            /// <summary>Seconds since the game was finished; below 0 = still playing.</summary>
            public double won = -1;
            protected double idle;
            public abstract void start();
            public virtual void layout() { }
            public virtual void update(double dt) { }
            public abstract void draw();
            public virtual void down(double x, double y, int id) { }
            public virtual void move(double x, double y, int id) { }
            public virtual void up(int id) { }
            public virtual void debug(string a) { }
            /// <summary>How long the finished work is shown before going back to the site.</summary>
            public virtual double show => 5.5;
            protected void win() { if (won < 0) { won = 0; b.finished(); } }
        }

        protected sealed class Entry { public string id, name; public Func<Site> make; }
        protected static Entry E(string id, string name, Func<Site> make) => new Entry { id = id, name = name, make = make };
        // what one such place consists of
        protected virtual Entry[] SITES => BUILDING;
        protected virtual string PREF => "bublinky-build";
        protected virtual string ask => "Co budeme stavět?";
        protected virtual void paintYard() => BuildArt.yard(wide);
        protected virtual void paintIcon(string id) => BuildArt.icon(id);
        bool here => inGame && current == this;
        static readonly Entry[] BUILDING = {
            E("crane", "Jeřáb", () => new CraneSite()), E("wreck", "Bourání", () => new WreckSite()), E("blocks", "Kostky", () => new BlockSite()), E("rocket", "Raketa", () => new RocketSite()),
            E("trace", "Obkresli", () => new TraceSite()), E("fix", "Dílna", () => new FixSite()), E("road", "Silnice", () => new RoadSite()), E("dig", "Bagr", () => new DigSite()) };

        Site site; int cur = -1, stars, last = -1; readonly int[] rounds = new int[8]; int N => SITES.Length; double pop, pressK; int pressed = -1; bool demo;

        // ---------- common places on the screen ----------
        /// <summary>The space for building and the shelf with the parts, on the right or (on a phone held upright) at the bottom.</summary>
        public static Rc area, tray; public static bool wide;
        static void places()
        {
            wide = W > H * 1.05; bool low = H < 520;
            if (wide) { double tw = Math.max(92, Math.min(200, W * 0.17)), ty = TOP + 4; tray = new Rc(W - tw - 12, ty, tw, H - ty - 12 - SAFE_B); double ay = low ? 10 : TOP; area = new Rc(low ? 70 : 20, ay, W - tw - 32 - (low ? 70 : 20), H - ay - SAFE_B); }
            else { double th = Math.max(96, Math.min(190, H * 0.17)); tray = new Rc(10, H - th - 12 - SAFE_B, W - 20, th); area = new Rc(8, TOP + 4, W - 16, H - TOP - th - 26 - SAFE_B); }
        }

        // ---------- pictures painted once per game ----------
        static readonly Dictionary<string, Layer> pics = new Dictionary<string, Layer>();
        public const double PAD = 6;
        /// <summary>A picture w x h (own units, drawn around the middle) painted once at k pixels per unit.</summary>
        public static Layer pic(string key, double w, double h, double k, Action paint)
        {
            key += "|" + Math.round(k * 20);
            if (pics.TryGetValue(key, out var l)) return l;
            double q = Math.min(k * DPR, 1800 / Math.max(w, h));
            l = new Layer((int)Math.ceil((w + PAD * 2) * q), (int)Math.ceil((h + PAD * 2) * q)); var main = ctx; ctx = l.x;
            try { ctx.ResetState(); ctx.setTransform(q, 0, 0, q, (w / 2 + PAD) * q, (h / 2 + PAD) * q); paint(); } finally { ctx.ResetState(); ctx = main; }
            l.Freeze(); return pics[key] = l;
        }
        public static void put(Img i, double x, double y, double w, double h, string tint = null, double grow = 0)
        {
            double a = w / 2 + PAD, c = h / 2 + PAD, gx = grow * a / (w / 2), gy = grow * c / (h / 2);
            if (tint == null) ctx.drawImage(i, x - a, y - c, a * 2, c * 2); else ctx.drawTinted(i, x - a - gx, y - c - gy, (a + gx) * 2, (c + gy) * 2, tint);
        }
        static void dropPics() { foreach (var l in pics.Values) l.Release(); pics.Clear(); }

        // ---------- coming and going ----------
        public override void enter(bool demo)
        {
            this.demo = demo; places(); site = null; cur = -1; last = -1; stars = PlayerPrefs.GetInt(PREF, 0); dropPics();
            if (!demo) setTimeout(() => { if (here && site == null) say(ask, true); }, 1700);
        }
        public override void leave() { site = null; cur = -1; dropPics(); }
        public override bool back()
        {
            if (site == null) return false;
            toYard(); tone(783.99, 0.2, "triangle", 0.15); tone(523.25, 0.3, "triangle", 0.15, 0, 0.12); return true;
        }
        void toYard() { last = cur; site = null; Bus.quiet = false; cur = -1; dropPics(); particles.Clear(); iris = 0.001; guide.until = 0; }
        void open(int i)
        {
            dropPics(); particles.Clear(); iris = 0.001; guide.until = 0; cur = i; site = SITES[i].make(); site.b = this; site.round = rounds[i]++; places(); site.start(); site.layout();
            tone(523.25, 0.2, "triangle", 0.18); tone(783.99, 0.3, "triangle", 0.18, 0, 0.12);
        }
        internal void finished()
        {
            fanfare(); confetti(4); stars |= 1 << cur; PlayerPrefs.SetInt(PREF, stars); PlayerPrefs.Save(); buzz(40);
            var s = site; if (!demo) setTimeout(() => { if (here && site == s) reward(); }, s.show * 1000 - 2600);
        }
        public override void resize() { places(); if (site != null) { dropPics(); site.layout(); } }
        public override void debug(string arg) { var p = arg.Split(new[] { '-' }, 2); int i = Array.FindIndex(SITES, e => e.id == p[0]); if (i < 0) return; if (p.Length > 1 && p[1].Length > 0 && char.IsDigit(p[1][0])) { rounds[i] = p[1][0] - '0'; p[1] = p[1].Substring(1); } open(i); iris = 0; guide.until = 0; if (p.Length > 1) site.debug(p[1]); }

        // ---------- the yard ----------
        Rc cell(int i)
        {
            int cols = N > 4 ? (wide ? 4 : 2) : wide ? N : 1, rows = (N + cols - 1) / cols; double top = TOP + 6, h = (H - top - 12 - SAFE_B) / rows, m = wide ? Math.max(12, W * 0.02) : 8, w = (W - m * 2) / cols;
            return new Rc(m + w * (i % cols), top + h * (i / cols), w, h);
        }
        void yard()
        {
            cachedLayer("scene", "yard" + id, paintYard);
            for (int i = 0; i < N; i++)
            {
                var c = cell(i); double fs = Math.min(N > 4 ? 26 : 34, Math.max(15, Math.min(c.w * 0.12, c.h * 0.13))), s = Math.min((c.w - 10) / 220, (c.h - fs * 1.6) / 190), bob = i == pressed ? -pressK * 0.08 : 0;
                ctx.save(); ctx.translate(c.cx, c.y + (c.h - fs * 1.5) / 2 + 95 * s); ctx.scale(s * (1 + bob), s * (1 + bob));
                int n = i; put(pic("icon" + i, 220, 190, s, () => paintIcon(SITES[n].id)), 0, -95, 220, 190);
                bool has = (stars >> i & 1) == 1; double k = i == last ? 1 + Math.sin(Math.min(1, pop) * Math.PI) * 0.6 : 1;
                if (has) { starPath(84, -160 + Math.sin(t * 2 + i) * 3, 19 * k); ctx.lineJoin = "round"; ctx.lineWidth = 13; ctx.strokeStyle = "#ffffff"; ctx.stroke(); ctx.lineWidth = 5; ctx.fillStyle = ctx.strokeStyle = "#ffc21a"; ctx.stroke(); ctx.fill(); }
                ctx.restore();
                ctx.font = $"800 {Math.round(fs)}px \"Baloo 2\""; double tw = ctx.measureText(SITES[i].name).width + fs * 1.2, ly = c.y + c.h - fs * 0.95;
                rrect(ctx, c.cx - tw / 2, ly - fs * 0.72 + 3, tw, fs * 1.44, fs * 0.72); ctx.fillStyle = "rgba(120,70,10,.25)"; ctx.fill(); rrect(ctx, c.cx - tw / 2, ly - fs * 0.72, tw, fs * 1.44, fs * 0.72); ctx.fillStyle = "#ffffff"; ctx.fill();
                ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(SITES[i].name, c.cx, ly + fs * 0.08);
            }
        }

        // ---------- playing ----------
        public override void down(double x, double y, int id)
        {
            if (site != null) { site.down(x, y, id); return; }
            for (int i = 0; i < N; i++) if (cell(i).has(x, y)) { pressed = i; pressK = 1; popSound(440 + i * 50); int n = i; setTimeout(() => { if (here && site == null) open(n); }, 160); return; }
        }
        public override void move(double x, double y, int id) { site?.move(x, y, id); }
        public override void up(int id) { site?.up(id); }
        public override void update(double dt)
        {
            pressK = Math.max(0, pressK - dt * 4); if (site == null) { pop += dt * 1.4; return; }
            var s = site; s.update(dt); if (s.won >= 0) { s.won += dt; if (s.won > s.show) { pop = 0; toYard(); } }
        }
        public override void draw() { if (site != null) site.draw(); else yard(); }
    }

    /// <summary>Parts on a shelf that belong to marked places of a building: drag them there, a wrong place sends them back.</summary>
    public sealed class Kit
    {
        public sealed class Part { public string key; public double x, y, w, h; public int match; public Action paint; public bool on; public double k; internal int slot = -1; internal double px, py, s; internal bool held; }
        public readonly List<Part> parts = new List<Part>();
        /// <summary>Where the drawing units lie on the screen: scale and the point (0, 0); res = scale the pictures are painted at.</summary>
        public double S = 1, ox, oy, res = 1; public int cap = 3; public Action<Part> placed; public bool open = true;
        /// <summary>The colour of the empty places.</summary>
        public string hole = "#6f9fd8";
        Part held; double gx, gy; int pid = -1; double idle; List<Part> queue = new List<Part>();

        public Part add(string key, double x, double y, double w, double h, Action paint, int match = -1) { var p = new Part { key = key, x = x, y = y, w = w, h = h, paint = paint, match = match < 0 ? parts.Count + 1000 : match }; parts.Add(p); return p; }
        public void deal() { queue = shuffle(parts.Where(p => !p.on && p.slot < 0)); fill(); idle = 0; }
        void fill() { for (int i = 0; i < cap && queue.Count > 0; i++) if (!parts.Any(p => !p.on && p.slot == i)) { var p = queue[0]; queue.RemoveAt(0); p.slot = i; p.s = 0; var h = home(p); p.px = h.x; p.py = h.y; } }
        public bool done => parts.All(p => p.on);
        (double x, double y, double s) home(Part p)
        {
            var r = Build.tray; double cw = Build.wide ? r.w : r.w / cap, ch = Build.wide ? r.h / cap : r.h, m = Math.min(cw, ch) * 0.1;
            return (Build.wide ? r.cx : r.x + cw * (p.slot + 0.5), Build.wide ? r.y + ch * (p.slot + 0.5) : r.cy, Math.min(S, Math.min((cw - m * 2) / p.w, (ch - m * 2) / p.h)));
        }
        Img img(Part p) => Build.pic(p.key, p.w, p.h, res, p.paint);
        public (double x, double y) at(double x, double y) => (ox + x * S, oy + y * S);

        public bool down(double x, double y, int id)
        {
            if (!open || held != null) return false; idle = 0; Part best = null; double bd = 1e9;
            foreach (var p in parts) if (!p.on && p.slot >= 0) { double d = Math.hypot(x - p.px, y - p.py), r = Math.max(46, Math.max(p.w, p.h) * p.s * 0.62); if (d < r && d < bd) { bd = d; best = p; } }
            if (best == null) return false;
            held = best; best.held = true; pid = id; gx = best.px - x; gy = best.py - y - (id >= 10 ? 26 : 0); popSound(520); return true;
        }
        public void move(double x, double y, int id)
        {
            if (held == null || id != pid) return; idle = 0; held.px = x + gx; held.py = y + gy;
            var q = near(held, 0.22); if (q != null && q.match == held.match) drop();
        }
        public void up(int id) { if (held != null && id == pid) drop(); }
        /// <summary>The empty place nearest to the part, when it is close enough.</summary>
        Part near(Part p, double tol)
        {
            Part best = null; double bd = 1e9;
            foreach (var q in parts) if (!q.on) { var c = at(q.x, q.y); double d = Math.hypot(p.px - c.x, p.py - c.y), lim = Math.max(tol > 0.4 ? 62 : 16, Math.max(q.w, q.h) * S * tol) ; if (q.match == p.match) d *= 0.7; if (d < lim && d < bd) { bd = d; best = q; } }
            return best;
        }
        void drop()
        {
            var p = held; held = null; pid = -1; p.held = false; var q = near(p, 0.6); if (q == null) return;
            if (q.match != p.match) { softNo(); return; }
            (p.x, p.y, q.x, q.y) = (q.x, q.y, p.x, p.y); set(p);
        }
        void set(Part p)
        {
            p.on = true; p.slot = -1; p.k = 0; var c = at(p.x, p.y); int n = parts.Count(z => z.on); mallet(392 * Math.pow(2, new[] { 0, 2, 4, 5, 7, 9, 11, 12 }[n % 8] / 12.0)); noise(0.08, 0.12, 700); burst(c.x, c.y, "#ffd12e", 12, 220); buzz(15);
            fill(); placed?.Invoke(p);
        }
        /// <summary>For tests: puts n parts where they belong.</summary>
        public void auto(int n) { foreach (var p in parts.Where(z => !z.on).Take(n).ToList()) { queue.Remove(p); set(p); p.k = 1; } }

        public void update(double dt)
        {
            idle += dt;
            foreach (var p in parts)
            {
                if (p.on) { p.k = Math.min(1, p.k + dt * 3.5); continue; }
                if (p.slot < 0) continue; double e = Math.min(1, dt * 12); if (p.held) { p.s += (S - p.s) * e; continue; }
                var h = home(p); p.px += (h.x - p.px) * e; p.py += (h.y - p.py) * e; p.s += (h.s - p.s) * e;
            }
        }
        /// <summary>The building: finished parts and the marked places of the missing ones, in the order they were added.</summary>
        public void drawBuilt(Func<Part, bool> only = null)
        {
            ctx.save(); ctx.translate(ox, oy); ctx.scale(S, S); double g = 4 / S * Math.min(1.4, U);
            foreach (var p in parts)
            {
                if (only != null && !only(p)) continue; var i = img(p);
                if (p.on) { double q = 1 + Math.sin(p.k * Math.PI) * 0.12; ctx.save(); ctx.translate(p.x, p.y); ctx.scale(q, q); Build.put(i, 0, 0, p.w, p.h); ctx.restore(); continue; }
                bool hot = held != null && held.match == p.match; Build.put(i, p.x, p.y, p.w, p.h, hot && Math.sin(t * 8) > 0 ? "#fff2a8" : "#ffffff", g); Build.put(i, p.x, p.y, p.w, p.h, hole, -g * 0.4); Build.put(i, p.x, p.y, p.w, p.h, hole, -g * 0.4);
            }
            ctx.restore();
        }
        public void drawTray()
        {
            if (!open || done) return; var r = Build.tray;
            rrect(ctx, r.x, r.y + 5, r.w, r.h, 24); ctx.fillStyle = "rgba(43,35,64,.18)"; ctx.fill(); rrect(ctx, r.x, r.y, r.w, r.h, 24); ctx.fillStyle = "rgba(255,253,247,.94)"; ctx.fill();
            foreach (var p in parts) if (!p.on && p.slot >= 0 && p != held) one(p);
            if (held != null) one(held);
            if (idle > 5 && held == null) { var p = parts.Where(z => !z.on && z.slot >= 0).OrderBy(z => z.slot).FirstOrDefault(); if (p != null) { double k = Math.min(1, idle % 2.6 / 1.5); k = k * k * (3 - 2 * k); var c = at(p.x, p.y); BuildArt.hand(p.px + (c.x - p.px) * k, p.py + (c.y - p.py) * k); } }
        }
        void one(Part p) { ctx.save(); ctx.translate(p.px, p.py + (p.held ? 0 : Math.sin(t * 2.4 + p.slot) * 2)); ctx.scale(p.s, p.s); var i = img(p); if (p.held) { ctx.globalAlpha = 0.22; Build.put(i, 5 / S, 10 / S, p.w, p.h, "#2b2340"); ctx.globalAlpha = 1; } Build.put(i, 0, 0, p.w, p.h); ctx.restore(); }
    }
}
