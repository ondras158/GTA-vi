using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Uklízení / Třídění: drag things into the right box. By color for the little ones, by kind for 3–5.</summary>
    public sealed class Sort : Game
    {
        readonly string mode;
        public Sort(string mode) { this.mode = mode; }
        static readonly Kind[] COLOR_BOXES = KINDS.Where(k => new[] { "červená", "modrá", "žlutá", "zelená" }.Contains(k.name)).GroupBy(k => k.name).Select(g => g.First()).ToArray();
        sealed class Cat { public string icon, n, c; public (string e, string n)[] items; }
        static readonly Cat[] CATS = {
            new Cat { icon = "🍽️", n = "jídlo", c = "#ff8a2a", items = new[] { ("🍎", "Jablko"), ("🍌", "Banán"), ("🥕", "Mrkev"), ("🍓", "Jahoda"), ("🧀", "Sýr"), ("🍞", "Chleba"), ("🥦", "Brokolice"), ("🍐", "Hruška") } },
            new Cat { icon = "🐾", n = "zvířátka", c = "#3cc46e", items = new[] { ("🐶", "Pejsek"), ("🐱", "Kočička"), ("🐰", "Králíček"), ("🐸", "Žabka"), ("🐻", "Medvěd"), ("🐵", "Opička") } },
            new Cat { icon = "🚦", n = "doprava", c = "#3d8bff", items = new[] { ("🚗", "Auto"), ("🚌", "Autobus"), ("🚜", "Traktor"), ("🚀", "Raketa"), ("🚲", "Kolo"), ("✈️", "Letadlo") } },
            new Cat { icon = "🧸", n = "hračky", c = "#a066ff", items = new[] { ("⚽", "Míč"), ("🪁", "Drak"), ("🎈", "Balónek"), ("🧩", "Skládačka"), ("🪀", "Jojo"), ("🎨", "Barvy") } },
        };
        static readonly int[][] LEVELS = { new[] { 2, 4 }, new[] { 3, 6 }, new[] { 4, 8 } };
        sealed class Box { public object key; public string c, label, n; public double j, shake, open, x, y, w, h; }
        sealed class It { public Box box; public Kind k; public string shape, n, e, state; public int slot; public double ak, @in, j, seed, s, hx, hy, x, y; }
        sealed class Drag { public It it; public int id; public double dx, dy; }
        int level; List<Box> boxes = new List<Box>(); List<It> items = new List<It>(); Drag drag; bool @lock;

        void layout()
        {
            int n = boxes.Count; if (n == 0) return;
            double bw = Math.min((W - 32) / n - 12, 170), bh = bw * 0.78, by = H - SAFE_B - 18 - bh;
            for (int i = 0; i < n; i++) { var b = boxes[i]; b.w = bw; b.h = bh; b.x = W * (i + 0.5) / n - bw / 2; b.y = by; }
            double top = TOP + 4, bottom = by - 24; int cols = W > H ? 4 : (items.Count > 4 ? 3 : 2), rows = (items.Count + cols - 1) / cols;
            double cw = (W - 32) / cols, ch = (bottom - top) / rows, s = Math.min(cw, ch) * 0.7;
            foreach (var it in items) { it.s = s; it.hx = 16 + (it.slot % cols + 0.5) * cw; it.hy = top + (it.slot / cols + 0.5) * ch; if (it.state == "idle") { it.x = it.hx; it.y = it.hy; } }
        }
        void round()
        {
            int nb = LEVELS[level][0], ni = LEVELS[level][1];
            if (mode == "color")
            {
                boxes = shuffle(COLOR_BOXES).Take(nb).Select(k => new Box { key = k, c = k.color, n = k.name }).ToList();
                items = Enumerable.Range(0, ni).Select(i => { var b = boxes[i % nb]; var k = (Kind)b.key; return new It { box = b, k = k, shape = pick(SHAPES), n = k.name }; }).ToList();
            }
            else
            {
                var cats = shuffle(CATS).Take(nb).ToList();
                boxes = cats.Select(c => new Box { key = c, c = c.c, label = c.icon, n = c.n }).ToList();
                items = Enumerable.Range(0, ni).Select(i => { var b = boxes[i % nb]; var (e, n) = pick(((Cat)b.key).items); return new It { box = b, e = e, n = n }; }).ToList();
            }
            var slots = shuffle(Enumerable.Range(0, items.Count)).ToList();
            for (int i = 0; i < items.Count; i++) { var it = items[i]; it.slot = slots[i]; it.state = "idle"; it.ak = 0; it.@in = 0; it.j = 0; it.seed = rand(0, 6); }
            drag = null; @lock = false; layout();
            setTimeout(() => { if (current == this) say(mode == "color" ? "Ukliď hračky do krabic podle barvy." : "Roztřiď věci do správných krabic.", true); }, 500);
        }
        Box boxAt(double x, double y) => boxes.FirstOrDefault(b => x > b.x - 14 && x < b.x + b.w + 14 && y > b.y - b.h * 0.6 && y < b.y + b.h + 10);
        static void vfillBox(double w, double h, string c) { var g = ctx.createLinearGradient(0, 0, 0, h); g.addColorStop(0, shade(c, 0.1)); g.addColorStop(1, shade(c, -0.1)); rrect(ctx, 0, 0, w, h, 16); ctx.fillStyle = g; ctx.fill(); edge(c, 3); }
        void drawItem(It it, double x, double y, double sc)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(sc, sc);
            if (mode == "color") drawBuddy(it.k, it.shape, it.s * 0.42, it.seed);
            else if (ART_BY_EMOJI.ContainsKey(it.e)) critter(it.e, 0, 0, it.s * 0.95);
            else itemArt(it.e, 0, 0, it.s * 0.9);
            ctx.restore();
        }
        public override void enter(bool demo) { level = 0; round(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            foreach (var b in boxes) { b.j = Math.max(0, b.j - dt * 1.6); b.shake = Math.max(0, b.shake - dt * 2.5); b.open += ((drag != null && boxAt(drag.it.x, drag.it.y) == b ? 1 : 0) - b.open) * Math.min(1, dt * 10); }
            foreach (var it in items)
            {
                it.@in = Math.min(1, it.@in + dt * 2); it.j = Math.max(0, it.j - dt * 2);
                if (it.state == "back") { it.ak = Math.min(1, it.ak + dt * 3); it.x += (it.hx - it.x) * Math.min(1, dt * 10); it.y += (it.hy - it.y) * Math.min(1, dt * 10); if (it.ak >= 1) { it.state = "idle"; it.x = it.hx; it.y = it.hy; } }
                if (it.state == "in") { it.ak = Math.min(1, it.ak + dt * 3); var b = it.box; it.x += (b.x + b.w / 2 - it.x) * Math.min(1, dt * 12); it.y += (b.y + b.h * 0.2 - it.y) * Math.min(1, dt * 12); }
            }
        }
        public override void draw()
        {
            double fl = boxes.Count > 0 ? boxes[0].y - boxes[0].h * 0.12 : H * 0.7; cachedLayer("scene", "sort|" + mode + fl, () => { playroom(fl, mode == "color" ? "#ffe3ec" : "#dff3e4"); rug(W / 2, H - SAFE_B - 14, W * 0.4, (H - fl) * 0.36); });
            foreach (var b in boxes)
            {
                double sx = Math.sin(t * 35) * b.shake * 8, jy = -Math.abs(Math.sin(b.j * Math.PI * 2)) * 14;
                ctx.save(); ctx.translate(b.x + sx, b.y + jy);
                flat(b.w / 2, b.h + 4, b.w * 0.56, b.h * 0.08, "rgba(70,30,10,.22)"); double lid = b.open * b.h * 0.2; ctx.save(); ctx.translate(0, -b.h * 0.14 - lid); ctx.rotate(-b.open * 0.12); box(2, -b.h * 0.1, b.w - 4, b.h * 0.24, 10, shade(b.c, 0.12), 3); ctx.restore(); box(5, -b.h * 0.13, b.w - 10, b.h * 0.34, 12, shade(b.c, -0.5));
                ctx.restore();
            }
            foreach (var it in items.Where(q => q.state == "in")) { double sc = Math.max(0, 1 - it.ak); if (sc > 0.02) drawItem(it, it.x, it.y, sc * 0.8); }
            foreach (var b in boxes)
            {
                double sx = Math.sin(t * 35) * b.shake * 8, jy = -Math.abs(Math.sin(b.j * Math.PI * 2)) * 14;
                ctx.save(); ctx.translate(b.x + sx, b.y + jy);
                vfillBox(b.w, b.h, b.c); ctx.fillStyle = "rgba(255,255,255,.3)"; rrect(ctx, 9, 8, b.w - 18, b.h * 0.1, 6); ctx.fill(); foreach (var u in new[] { 0.09, 0.91 }) flat(b.w * u, b.h * 0.86, 4, 4, "rgba(255,255,255,.55)"); foreach (var u in new[] { 0.2, 0.8 }) flat(b.w * u, b.h * 0.58, b.h * 0.08, b.h * 0.05, "rgba(255,255,255,.35)");
                double ey = b.h * 0.42;
                foreach (var ex in new[] { 0.36, 0.64 }) { ctx.fillStyle = "#fff"; ctx.beginPath(); ctx.arc(b.w * ex, ey, b.h * 0.09, 0, Math.PI * 2); ctx.fill(); ctx.fillStyle = "#2b2340"; ctx.beginPath(); ctx.arc(b.w * ex, ey + 2, b.h * 0.05, 0, Math.PI * 2); ctx.fill(); }
                ctx.fillStyle = "#2b2340";
                if (b.open > 0.15) { ctx.beginPath(); ctx.ellipse(b.w / 2, b.h * 0.68, b.w * 0.12, b.h * 0.1 * b.open + 2, 0, 0, Math.PI * 2); ctx.fill(); }
                else { ctx.strokeStyle = "#2b2340"; ctx.lineWidth = 4; ctx.lineCap = "round"; ctx.beginPath(); ctx.arc(b.w / 2, b.h * 0.6, b.h * 0.1, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); }
                if (b.label != null) { ctx.beginPath(); ctx.arc(b.w - b.h * 0.14, 4, b.h * 0.24, 0, Math.PI * 2); ctx.fillStyle = "#fffdf7"; ctx.fill(); edge(b.c, 3, 0); emoji(b.label, b.w - b.h * 0.14, 5, b.h * 0.3); }
                ctx.restore();
            }
            var rest = items.Where(q => q.state != "in").ToList();
            for (int i = 0; i < rest.Count; i++)
            {
                var it = rest[i];
                if (drag != null && drag.it == it) continue;
                double g = easeBack(Math.min(1, Math.max(0, it.@in * 1.4 - i * 0.06)));
                double hop = Math.abs(Math.sin(it.j * Math.PI * 2)) * 16;
                drawItem(it, it.x, it.y - hop + (it.state == "idle" ? Math.sin(t * 2 + it.seed) * 3 : 0), g);
            }
            if (drag != null) drawItem(drag.it, drag.it.x, drag.it.y, 1.12);
        }
        public override void down(double x, double y, int id)
        {
            if (@lock || drag != null) return;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                var it = items[i];
                if (it.state != "idle" || Math.hypot(x - it.x, y - it.y) > it.s * 0.6) continue;
                drag = new Drag { it = it, id = id, dx = it.x - x, dy = it.y - y }; it.state = "drag";
                tone(600, 0.06, "sine", 0.09, 800); buzz(8);
                return;
            }
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.it.x = x + drag.dx; drag.it.y = y + drag.dy; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var it = drag.it; double moved = Math.hypot(it.x - it.hx, it.y - it.hy); drag = null;
            if (moved < 12) { it.state = "idle"; it.j = 1; say(it.n, true); return; }
            var b = boxAt(it.x, it.y);
            if (b != null && b == it.box)
            {
                it.state = "in"; it.ak = 0; b.j = 1; buzz(15);
                popSound(523 + boxes.IndexOf(b) * 120); say(mode == "color" ? it.n : it.n + "!", true);
                burst(b.x + b.w / 2, b.y, "#ffffff", 10, 200);
                if (items.All(q => q.state == "in"))
                {
                    @lock = true;
                    setTimeout(() => { foreach (var bb in boxes) bb.j = 1; fanfare(); confetti(4); say("Hurá! Všechno je uklizené.", true); reward(); }, 500);
                    setTimeout(() => { if (current == this) { level = System.Math.Min(level + 1, LEVELS.Length - 1); round(); } }, 3600);
                }
            }
            else
            {
                if (b != null) { b.shake = 1; softNo(); say(mode == "color" ? "Tahle krabice je " + b.n + "." : it.n + " sem nepatří.", true); }
                it.state = "back"; it.ak = 0;
            }
        }
    }

    /// <summary>Dort: pick the sponge, pick the icing, decorate, then blow out the candles for a birthday song.</summary>
    public sealed class Cake : Game
    {
        sealed class Base { public string c, d, n; }
        static readonly Base[] BASES = { new Base { c = "#9a6440", d = "#784a2c", n = "Čokoládový" }, new Base { c = "#ffe6a7", d = "#e8c66f", n = "Vanilkový" }, new Base { c = "#ffb8cf", d = "#e58aa9", n = "Jahodový" } };
        static readonly Base[] ICINGS = { new Base { c = "#fffdf7", n = "Bílá" }, new Base { c = "#ff7eb6", n = "Růžová" }, new Base { c = "#7cc6f0", n = "Modrá" }, new Base { c = "#7a4a2c", n = "Čokoládová" } };
        static readonly string[] DECOS = { "🍓", "🍒", "🫐", "🍬", "⭐", "🌸" };
        static readonly (double f, double b)[] SONG = { (392, .75), (392, .25), (440, 1), (392, 1), (523.25, 1), (493.88, 2), (392, .75), (392, .25), (440, 1), (392, 1), (587.33, 1), (523.25, 2),
            (392, .75), (392, .25), (783.99, 1), (659.25, 1), (523.25, 1), (493.88, 1), (440, 2), (698.46, .75), (698.46, .25), (659.25, 1), (523.25, 1), (587.33, 1), (523.25, 2) };
        sealed class Deco { public string e; public double rx, ry, j; }
        sealed class Candle { public double rx, smoke; public bool lit; }
        sealed class Drag { public string e; public int id; public double x, y, sx, sy; }
        sealed class Chip { public string fill, e; public object v; public double x, y, r; }
        int step; string[] guests = { "🐰", "🐻" }; Base @base, icing; List<Deco> decos = new List<Deco>(); List<Candle> candles = new List<Candle>(); double drop, drip, celebrate; Drag drag;
        double Cx, Ctop, Cw, Ch;

        void layout()
        {
            double w = Math.min(W * 0.72, 380 * U, (H - TOP - 230 * U - SAFE_B) * 1.5), h = w * 0.5;
            Cx = W / 2; Cw = w; Ch = h; Ctop = TOP + 30 + (H - TOP - 200 - SAFE_B - h) * 0.6;
        }
        List<Chip> chips()
        {
            List<Chip> list = step == 0 ? BASES.Select(b => new Chip { fill = b.c, v = b }).ToList() : step == 1 ? ICINGS.Select(b => new Chip { fill = b.c, v = b }).ToList() : step == 2 ? DECOS.Select(e => new Chip { e = e, v = e }).ToList() : new List<Chip>();
            int n = list.Count; if (n == 0) return list;
            double cs = Math.min(66 * U, (W - 40) / n - 10), gap = 10, total = n * cs + (n - 1) * gap, x0 = (W - total) / 2, y = H - SAFE_B - 52 * U;
            for (int i = 0; i < n; i++) { list[i].x = x0 + i * (cs + gap) + cs / 2; list[i].y = y; list[i].r = cs / 2; }
            return list;
        }
        void reset() { step = 0; @base = icing = null; decos = new List<Deco>(); candles = new List<Candle>(); drop = 0; drip = 0; celebrate = 0; guests = shuffle(new[] { "🐰", "🐻", "🐱", "🐶", "🐼", "🦊", "🐵" }).Take(2).ToArray(); layout(); setTimeout(() => { if (current == this) say("Upečeme dort! Jaký bude?", true); }, 500); }
        bool onCake(double x, double y) => Math.abs(x - Cx) < Cw * 0.48 && y > Ctop - Ch * 0.1 && y < Ctop + Ch * 0.75;
        void addDeco(string e, double x, double y)
        {
            decos.Add(new Deco { e = e, rx = (x - Cx) / Cw, ry = (y - Ctop) / Ch, j = 1 });
            boingSound(); burst(x, y, "#ffffff", 6, 140);
            if (decos.Count >= 6 && step == 2)
            {
                step = 3; chime();
                candles = new[] { -0.25, 0, 0.25 }.Select(rx => new Candle { rx = rx, lit = true }).ToList();
                setTimeout(() => say("Sfoukni svíčky! Ťukni na plamínky.", true), 500);
            }
        }
        static double playSong()
        {
            double at = 0.3;
            foreach (var (f, b) in SONG) { tone(f, b * 0.5, "triangle", 0.16, 0, at); tone(f * 2, b * 0.3, "sine", 0.04, 0, at); at += b * 0.42; }
            return at;
        }
        /// <summary>A piped rosette of cream.</summary>
        static void cream(double x, double y, double r, string c = "#fffaf2") { for (int i = 0; i < 3; i++) soft(x, y - i * r * 0.5, r * (1 - i * 0.27), r * (0.62 - i * 0.13), c, Math.max(1.5, r * 0.09)); flat(x - r * 0.3, y - r * 0.1, r * 0.2, r * 0.1, "rgba(255,255,255,.7)"); }
        static void partyHat(double x, double y, double s, string c) { poly(c, 2.5, x - s * 0.42, y + s * 0.2, x, y - s * 0.85, x + s * 0.42, y + s * 0.2); foreach (var (u, v) in new[] { (-0.15, 0.02), (0.15, -0.08), (0.0, -0.38) }) flat(x + u * s, y + v * s, s * 0.07, s * 0.07, "#fff"); for (int i = 0; i < 6; i++) { double a = i * Math.PI / 3; flat(x + Math.cos(a) * s * 0.1, y - s * 0.88 + Math.sin(a) * s * 0.1, s * 0.09, s * 0.09, i % 2 == 0 ? "#ffd23f" : "#ffffff"); } }
        void kitchen(double tb)
        {
            vfill(0, 0, W, tb + 10, "#fff1f5", "#ffd9e4"); double q = Math.min(W, H) * 0.1; for (double y = TOP + q * 1.4; y < tb; y += q) for (double x = 0; x < W; x += q) box(x + 2, y + 2, q - 4, q - 4, 6, ((int)(x / q) + (int)(y / q)) % 3 == 0 ? "#ffe9c9" : "#ffffff");
            double k = Math.min(W, H); if (W > H) foreach (var sd in new[] { -1, 1 }) { double sx = W / 2 + sd * W * 0.38, sy = TOP + q * 1.5, sw = W * 0.19; box(sx - sw / 2, sy, sw, 11, 5, "#d9a066", 2); for (int i = 0; i < 3; i++) { double x = sx + (i - 1) * sw * 0.3; if (sd < 0) { box(x - q * 0.24, sy - q * 0.55, q * 0.48, q * 0.55, 6, new[] { "#ffb3c9", "#b9e6fb", "#c9efc0" }[i], 2.5); box(x - q * 0.27, sy - q * 0.68, q * 0.54, q * 0.16, 5, "#ffffff", 2.5); starPath(x, sy - q * 0.26, q * 0.11); ctx.fillStyle = "#fff"; ctx.fill(); } else { ctx.beginPath(); ctx.arc(x, sy - q * 0.3, q * 0.29, 0, Math.PI); ctx.closePath(); ctx.fillStyle = new[] { "#ff9f6b", "#8fd0ee", "#ffd66b" }[i]; ctx.fill(); edge(new[] { "#ff9f6b", "#8fd0ee", "#ffd66b" }[i], 2.5); flat(x, sy - q * 0.3, q * 0.29, q * 0.07, "#ffffff"); } } }
            line("#d99ab0", 3, 0, TOP - 6, W * 0.25, TOP + 9, W * 0.5, TOP + 14, W * 0.75, TOP + 9, W, TOP - 6); var fc = new[] { "#ff6a5e", "#ffc21a", "#46cc78", "#4b97ff", "#a066ff" }; for (int i = 0; i < 11; i++) { double x = (i + 0.5) * W / 11, y = TOP - 6 + Math.sin((i + 0.5) / 11 * Math.PI) * 20; poly(fc[i % 5], 2, x - 15, y, x + 15, y, x, y + 29); }
        }
        static void table(double tb) { vfill(0, tb, W, H - tb, "#ffffff", "#ffeaf0"); double q = Math.min(W, H) * 0.075; ctx.fillStyle = "rgba(255,130,165,.22)"; for (double x = 0; x < W; x += q * 2) ctx.fillRect(x, tb, q, H - tb); for (double y = tb; y < H; y += q * 2) ctx.fillRect(0, y, W, q); ctx.fillStyle = "rgba(150,60,90,.15)"; ctx.fillRect(0, tb, W, 5); }
        /// <summary>Screenshots: the step, 0 to 4.</summary>
        public override void debug(string arg) { reset(); int s = int.Parse(arg); if (s > 0) { @base = BASES[s % 3]; drop = 1; } if (s > 1) { icing = ICINGS[s % 4]; drip = 1; } step = s; if (s > 1) for (int i = 0; i < (s == 2 ? 3 : 6); i++) decos.Add(new Deco { e = DECOS[i], rx = -0.33 + i * 0.13, ry = 0.13 + (i % 2) * 0.14 }); if (s > 2) candles = new[] { -0.25, 0, 0.25 }.Select(rx => new Candle { rx = rx, lit = s == 3 }).ToList(); if (s == 4) celebrate = 1; }
        public override void enter(bool demo) { reset(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            if (@base != null) drop = Math.min(1, drop + dt * 2.2);
            if (icing != null) drip = Math.min(1, drip + dt * 1.4);
            celebrate = Math.max(0, celebrate - dt * 0.15);
            foreach (var d in decos) d.j = Math.max(0, d.j - dt * 2.5);
            foreach (var c in candles) c.smoke = Math.max(0, c.smoke - dt * 0.8);
        }
        public override void draw()
        {
            double bottom = Ctop + Ch, ey = Ch * 0.2, x0 = Cx - Cw / 2, ty = Ctop + ey, tb = bottom + Ch * 0.05;
            cachedLayer("scene", "cake|" + tb, () => kitchen(tb)); double gs = Math.min(Ch * 1.25, W * 0.27), gx = Math.min(Cw * 0.92, W / 2 - gs * 0.42);
            for (int i = 0; i < 2; i++) { double x = Cx + (i == 0 ? -1 : 1) * gx, y = (gx < Cw * 0.7 ? Ctop - Ch * 0.72 : tb - gs * 0.36) - Math.abs(Math.sin(t * (step == 4 ? 7 : 2) + i)) * gs * (step == 4 ? 0.12 : 0.015); if (gx < Cw * 0.7) { box(x - gs * 0.42, Ctop - Ch * 0.72 + gs * 0.49, gs * 0.84, 12, 5, "#d9a066", 2); foreach (var sd in new[] { -1, 1 }) box(x + sd * gs * 0.28 - 4, Ctop - Ch * 0.72 + gs * 0.49 + 12, 8, 14, 3, "#c08850", 1.5); } critter(guests[i], x, y, gs, step == 4 ? 1 : 0); if (step >= 3) partyHat(x, y - gs * (guests[i] == "🐰" ? 0.42 : 0.4), gs * 0.3, i == 0 ? "#3d8bff" : "#ff5a8c"); }
            cachedLayer("scene2", "caketable|" + tb, () => table(tb)); 
            // the cake stand
            poly("#dfeaf5", 2.5, Cx - Cw * 0.1, bottom + Ch * 0.05, Cx + Cw * 0.1, bottom + Ch * 0.05, Cx + Cw * 0.17, bottom + Ch * 0.27, Cx - Cw * 0.17, bottom + Ch * 0.27); soft(Cx, bottom + Ch * 0.27, Cw * 0.24, Ch * 0.055, "#eef5fb", 2.5); soft(Cx, bottom - ey * 0.55 + Ch * 0.05, Cw * 0.64, ey * 1.35, "#f4f9fd", 3); flat(Cx, bottom - ey * 0.6 + Ch * 0.03, Cw * 0.58, ey * 1.12, "#dbe8f3");
            void side(double y0, double h, string c) { ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x0, y0 + h); ctx.ellipse(Cx, y0 + h, Cw / 2, ey, 0, Math.PI, 0, true); ctx.lineTo(x0 + Cw, y0); ctx.ellipse(Cx, y0, Cw / 2, ey, 0, 0, Math.PI); ctx.closePath(); var g = ctx.createLinearGradient(x0, 0, x0 + Cw, 0); g.addColorStop(0, shade(c, -0.12)); g.addColorStop(0.3, shade(c, 0.12)); g.addColorStop(1, shade(c, -0.16)); ctx.fillStyle = g; ctx.fill(); }
            if (@base != null)
            {
                double sh = Ch - ey * 2; ctx.save(); ctx.translate(0, -(1 - easeBack(drop)) * H * 0.4);
                side(ty, sh, @base.c); ctx.save(); ctx.beginPath(); ctx.rect(x0 + 3, ty, Cw - 6, Ch); ctx.clip(); for (int i = 0; i < 34; i++) { double u = (i * 0.618) % 1 * 2 - 1, yy = ty + ey * Math.sqrt(1 - u * u * 0.98) + (0.08 + (i * 0.37) % 1 * 0.84) * sh; flat(Cx + u * Cw * 0.48, yy, Cw * 0.009, Cw * 0.006, shade(@base.c, -0.18)); }
                foreach (var v in new[] { 0.36, 0.7 }) { ctx.beginPath(); for (int i = 0; i <= 20; i++) { double u = -1 + i / 10.0, yy = ty + ey * Math.sqrt(Math.max(0, 1 - u * u)) + sh * v; if (i == 0) ctx.moveTo(Cx + u * Cw / 2, yy); else ctx.lineTo(Cx + u * Cw / 2, yy); } ctx.lineWidth = sh * 0.14; ctx.strokeStyle = "#fff6ea"; ctx.stroke(); ctx.lineWidth = sh * 0.05; ctx.strokeStyle = "#ff8fae"; ctx.stroke(); } ctx.restore();
                soft(Cx, ty, Cw / 2, ey, shade(@base.c, 0.12), 0);
                ctx.beginPath(); ctx.moveTo(x0, ty); ctx.lineTo(x0, ty + sh); ctx.ellipse(Cx, ty + sh, Cw / 2, ey, 0, Math.PI, 0, true); ctx.lineTo(x0 + Cw, ty); edge(@base.c, 3);
                if (icing != null)
                {
                    // icing runs down the side in drips
                    ctx.beginPath(); ctx.moveTo(x0, ty); int n = 11; double rimY(double u) => ty + ey * Math.sqrt(Math.max(0, 1 - u * u)); for (int i = 0; i < n; i++) { double u0 = -1 + 2.0 * i / n, u1 = -1 + 2.0 * (i + 1) / n, um = (u0 + u1) / 2, len = sh * (0.22 + 0.34 * ((i * 37) % 5) / 5) * drip; ctx.lineTo(Cx + u0 * Cw / 2, rimY(u0) + sh * 0.07 * drip); ctx.bezierCurveTo(Cx + (u0 + 0.012) * Cw / 2, rimY(um) + len * 1.45, Cx + (u1 - 0.012) * Cw / 2, rimY(um) + len * 1.45, Cx + u1 * Cw / 2, rimY(u1) + sh * 0.07 * drip); }
                    ctx.lineTo(x0 + Cw, ty); ctx.ellipse(Cx, ty, Cw / 2, ey, 0, 0, Math.PI, true); ctx.closePath(); ctx.fillStyle = icing.c; ctx.fill(); edge(icing.c, 2.5, -0.22); soft(Cx, ty, Cw / 2 * Math.min(1, 0.3 + drip), ey * Math.min(1, 0.3 + drip), shade(icing.c, 0.08), 0); flat(Cx - Cw * 0.2, ty - ey * 0.4, Cw * 0.16, ey * 0.14, "rgba(255,255,255,.5)");
                    if (drip > 0.6) { double q = easeBack(Math.min(1, (drip - 0.6) / 0.4)); for (int i = 0; i < 18; i++) { double a = Math.PI + (i + 0.5) * Math.PI * 2 / 18; if (Math.sin(a) > 0) continue; cream(Cx + Math.cos(a) * Cw * 0.45, ty + Math.sin(a) * ey * 0.86, Cw * 0.036 * q); } for (int i = 0; i < 22; i++) { ctx.save(); double a = i * 2.4, rr = 0.2 + (i * 0.37) % 1 * 0.62; ctx.translate(Cx + Math.cos(a) * rr * Cw * 0.45, ty + Math.sin(a) * rr * ey * 0.9); ctx.rotate(i); box(-Cw * 0.012, -Cw * 0.004, Cw * 0.024, Cw * 0.008, 3, KINDS[i % KINDS.Length].color); ctx.restore(); } }
                }
                if (icing != null && drip > 0.6) for (int i = 0; i < 9; i++) { double a = (i + 0.5) * Math.PI / 9; cream(Cx + Math.cos(a) * Cw * 0.46, ty + Math.sin(a) * ey * 0.9, Cw * 0.042 * easeBack(Math.min(1, (drip - 0.6) / 0.4))); }
                foreach (var c in candles)
                {
                    double cx = Cx + c.rx * Cw, cb = ty - ey * 0.1 + (c.rx == 0 ? ey * 0.25 : 0), ct = Ctop - Ch * 0.5, cw = Math.max(13, Cw * 0.045); string col = c.rx < 0 ? "#ff7eb6" : c.rx > 0 ? "#6fc4f2" : "#ffc21a"; box(cx - cw / 2, ct, cw, cb - ct, cw * 0.3, "#fffdf7", 2.5); ctx.save(); rrect(ctx, cx - cw / 2, ct, cw, cb - ct, cw * 0.3); ctx.clip(); for (int s = 0; s < 8; s++) line(col, cw * 0.32, cx - cw, ct + s * cw * 0.85 + cw * 0.5, cx + cw, ct + s * cw * 0.85 - cw * 0.3); ctx.restore(); line("#5a4a55", 2.5, cx, ct, cx, ct - 6);
                    if (c.lit)
                    {
                        double fh = cw * 2.3 * (1 + 0.1 * Math.sin(t * 20 + c.rx * 10)), fx = cx + Math.sin(t * 9 + c.rx * 5) * 2, fy = ct - 3; var gl = ctx.createRadialGradient(fx, fy - fh * 0.4, 0, fx, fy - fh * 0.4, fh * 1.3); gl.addColorStop(0, "rgba(255,214,77,.6)"); gl.addColorStop(1, "rgba(255,214,77,0)"); ctx.fillStyle = gl; ctx.beginPath(); ctx.arc(fx, fy - fh * 0.4, fh * 1.3, 0, Math.PI * 2); ctx.fill();
                        ctx.fillStyle = "#ff9a2a"; ctx.beginPath(); ctx.moveTo(fx, fy - fh); ctx.quadraticCurveTo(fx + cw * 0.95, fy - fh * 0.3, fx, fy); ctx.quadraticCurveTo(fx - cw * 0.95, fy - fh * 0.3, fx, fy - fh); ctx.fill(); flat(fx, fy - fh * 0.3, cw * 0.27, fh * 0.26, "#fff3a8"); foreach (var sd in new[] { -1, 1 }) flat(fx + sd * cw * 0.12, fy - fh * 0.32, cw * 0.045, cw * 0.07, "#8a4a10");
                    }
                    else if (c.smoke > 0) for (int s = 0; s < 3; s++) flat(cx + Math.sin(t * 3 + s) * 8, ct - 10 - s * 16 - (1 - c.smoke) * 30, 8 + s * 3, 8 + s * 3, $"rgba(190,190,205,{c.smoke * 0.5})");
                }
                foreach (var d in decos) { double s = Math.max(34, Cw * 0.135) * (1 + Math.sin(d.j * Math.PI) * 0.3), x = Cx + d.rx * Cw, y = Ctop + d.ry * Ch; flat(x, y + s * 0.32, s * 0.3, s * 0.08, "rgba(60,20,30,.16)"); foodArt(d.e, x, y, s); }
                ctx.restore();
            }
            else { ctx.setLineDash(new double[] { 10, 10 }); ctx.lineCap = "round"; ctx.strokeStyle = "rgba(160,90,110,.55)"; ctx.lineWidth = 4; ctx.beginPath(); ctx.ellipse(Cx, ty, Cw / 2, ey, 0, 0, Math.PI * 2); ctx.stroke(); ctx.beginPath(); ctx.moveTo(x0, ty); ctx.lineTo(x0, bottom - ey); ctx.ellipse(Cx, bottom - ey, Cw / 2, ey, 0, Math.PI, 0, true); ctx.lineTo(x0 + Cw, ty); ctx.stroke(); ctx.setLineDash(new double[0]); }
            if (celebrate > 0) { ctx.font = $"800 {Math.round(Math.min(W, 500) * 0.09)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#e2568f"; ctx.lineJoin = "round"; ctx.lineWidth = 10; ctx.strokeStyle = "#ffffff"; double hy = Math.min(H - SAFE_B - 50, Ctop + Ch * 1.75); ctx.strokeText("Hodně štěstí!", W / 2, hy); ctx.fillText("Hodně štěstí!", W / 2, hy); }
            foreach (var c in chips())
            {
                flat(c.x, c.y + 5, c.r, c.r, "rgba(80,40,30,.2)"); soft(c.x, c.y, c.r, c.r, "#ffffff", 3); if (c.e != null) { foodArt(c.e, c.x, c.y, c.r * 1.5); continue; }
                if (step == 0) { box(c.x - c.r * 0.62, c.y - c.r * 0.3, c.r * 1.24, c.r * 0.75, c.r * 0.16, c.fill, 2.5); flat(c.x, c.y - c.r * 0.28, c.r * 0.62, c.r * 0.2, shade(c.fill, 0.15)); line("#fff6ea", c.r * 0.12, c.x - c.r * 0.55, c.y + c.r * 0.12, c.x + c.r * 0.55, c.y + c.r * 0.12); }
                else
                {
                    // a bowl of icing with a little drip over the rim
                    double r = c.r; soft(c.x, c.y - r * 0.12, r * 0.62, r * 0.3, c.fill, 2.5); ctx.beginPath(); ctx.moveTo(c.x - r * 0.7, c.y - r * 0.06); ctx.bezierCurveTo(c.x - r * 0.6, c.y + r * 0.72, c.x + r * 0.6, c.y + r * 0.72, c.x + r * 0.7, c.y - r * 0.06); ctx.closePath(); ctx.fillStyle = "#cfe4f5"; ctx.fill(); edge("#cfe4f5", 2.5);
                    ctx.beginPath(); ctx.moveTo(c.x - r * 0.68, c.y - r * 0.07); ctx.quadraticCurveTo(c.x - r * 0.52, c.y + r * 0.42, c.x - r * 0.34, c.y + r * 0.06); ctx.quadraticCurveTo(c.x - r * 0.12, c.y + r * 0.62, c.x + r * 0.08, c.y + r * 0.06); ctx.quadraticCurveTo(c.x + r * 0.34, c.y + r * 0.4, c.x + r * 0.68, c.y - r * 0.07); ctx.closePath(); ctx.fillStyle = c.fill; ctx.fill(); flat(c.x - r * 0.2, c.y - r * 0.22, r * 0.2, r * 0.07, "rgba(255,255,255,.6)");
                }
            }
            if (drag != null) foodArt(drag.e, drag.x, drag.y, Math.max(60, Cw * 0.18));
            for (int i = 0; i < 4; i++) { ctx.beginPath(); ctx.arc(W / 2 + (i - 1.5) * 24, TOP - 26, 7, 0, Math.PI * 2); ctx.fillStyle = i <= step ? "#e2568f" : "rgba(43,35,64,.15)"; ctx.fill(); }
        }
        public override void down(double x, double y, int id)
        {
            var c = chips().FirstOrDefault(q => Math.hypot(x - q.x, y - q.y) < q.r + 6);
            if (c != null)
            {
                buzz(10);
                if (step == 0) { @base = (Base)c.v; drop = 0; step = 1; tone(300, 0.3, "sine", 0.15, 160); say(@base.n + " dort! A jakou polevu?", true); }
                else if (step == 1) { icing = (Base)c.v; drip = 0; step = 2; noise(0.5, 0.06, 900); setTimeout(() => say("Mňam. Teď dort ozdobíme!", true), 300); }
                else if (step == 2) drag = new Drag { e = (string)c.v, id = id, x = x, y = y, sx = x, sy = y };
                return;
            }
            if (step == 3)
            {
                foreach (var cd in candles)
                {
                    if (!cd.lit) continue;
                    double cx = Cx + cd.rx * Cw, cy = Ctop - Ch * 0.5 - 20; 
                    if (Math.abs(x - cx) < Math.max(50, Cw * 0.12) && y > cy - 70 && y < Ctop + Ch * 0.3)
                    {
                        cd.lit = false; cd.smoke = 1; noise(0.4, 0.12, 700); buzz(12);
                        if (candles.All(q => !q.lit))
                        {
                            step = 4; celebrate = 1; confetti(6); reward();
                            double len = playSong();
                            setTimeout(() => say("Hodně štěstí!", true), len * 1000 + 300);
                            setTimeout(() => { if (current == this) reset(); }, len * 1000 + 2600);
                        }
                        return;
                    }
                }
            }
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.x = x; drag.y = y; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var d = drag; drag = null;
            if (Math.hypot(d.x - d.sx, d.y - d.sy) < 12) { addDeco(d.e, Cx + rand(-0.38, 0.38) * Cw, Ctop + rand(0.05, 0.4) * Ch); return; }
            if (onCake(d.x, d.y)) addDeco(d.e, d.x, d.y); else tone(300, 0.12, "sine", 0.06, 250);
        }
    }

    /// <summary>Zahrádka: plant seeds, water them, the sun helps them grow, then harvest everything into the basket.</summary>
    public sealed class Garden : Game
    {
        sealed class Plant { public string e, n; }
        static readonly Plant[] PLANTS = { new Plant { e = "🥕", n = "Mrkev" }, new Plant { e = "🌻", n = "Slunečnice" }, new Plant { e = "🍓", n = "Jahoda" }, new Plant { e = "🍅", n = "Rajče" }, new Plant { e = "🌽", n = "Kukuřice" }, new Plant { e = "🌷", n = "Tulipán" }, new Plant { e = "🥦", n = "Brokolice" } };
        sealed class Plot { public Plant plant; public bool seed, harvested; public double water, grown, fly, j, seedDrop, x, y, w; }
        sealed class Ptr { public double x, y; public int id; }
        List<Plot> plots = new List<Plot>(); int step; Ptr ptr; double idle, bee, sunJoy, lastSnd; int basket;
        static double soilTop() => H * (W > H ? 0.56 : 0.6);

        void layout()
        {
            int n = plots.Count; double top = soilTop();
            for (int i = 0; i < n; i++) { var p = plots[i]; p.x = W * (i + 0.5) / n; p.y = top + 62; p.w = Math.min(W / n * 0.8, 150 * U); }
        }
        void reset()
        {
            int n = W > H ? 5 : 3;
            var ps = shuffle(PLANTS);
            plots = Enumerable.Range(0, n).Select(i => new Plot { plant = ps[i % ps.Count] }).ToList();
            step = 0; basket = 0; sunJoy = 0; layout();
            setTimeout(() => { if (current == this) say("Zasadíme semínka! Ťukni na každý dolík.", true); }, 500);
        }
        public override void enter(bool demo) { reset(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            sunJoy = Math.max(0, sunJoy - dt * 0.4); bee = Math.max(0, bee - dt * 0.7); idle = ptr == null ? idle + dt : 0;
            foreach (var p in plots)
            {
                p.j = Math.max(0, p.j - dt * 2); p.seedDrop = Math.max(0, p.seedDrop - dt * 2);
                if (step == 2 && p.grown < 1) p.grown = Math.min(1, p.grown + dt * 1.2);
                if (p.fly > 0 && p.fly < 1) p.fly = Math.min(1, p.fly + dt * 1.8);
            }
            if (step == 1 && ptr != null)
            {
                double tx = ptr.x - 66, ty = ptr.y + 2;
                for (int i = 0; i < 2; i++) particles.Add(new Particle { x = tx + rand(-6, 6), y = ty, vx = rand(-40, 10), vy = rand(80, 140), g = 700, life = 0.6, size = rand(4, 7), color = "#5ec8f2" });
                double n = now(); if (n - lastSnd > 160) { lastSnd = n; noise(0.2, 0.05, 3500); }
                foreach (var p in plots)
                {
                    if (p.water < 1 && Math.abs(tx - p.x) < p.w * 0.55 && ty < p.y + 20)
                    {
                        p.water = Math.min(1, p.water + dt * 0.8);
                        if (p.water >= 1) { p.j = 1; chime(); }
                    }
                }
                if (plots.All(p => p.water >= 1))
                {
                    step = 2; sunJoy = 1; ptr = null;
                    var fs = new[] { 523.25, 659.25, 783.99, 1046.5 }; for (int i = 0; i < 4; i++) tone(fs[i], 0.4, "triangle", 0.15, 0, i * 0.12);
                    say("Sluníčko svítí a všechno roste! Teď sklidíme úrodu.", true);
                }
            }
        }
        public override void draw()
        {
            double st = soilTop(), k = Math.min(W, H); cachedLayer("scene", "garden", () => garden(st)); sunFace(W * 0.82, TOP + k * 0.085, k * 0.075 * (1 + sunJoy * 0.35), sunJoy);
            for (int i = 0; i < 2; i++) { double x = (t * (20 + i * 9) + i * W * 0.6) % (W + 80) - 40, y = st - k * (0.16 - i * 0.05) + Math.sin(t * 2.3 + i * 2) * k * 0.05, f = 0.3 + 0.7 * Math.abs(Math.sin(t * 11 + i)), r = k * 0.017; string c = i == 0 ? "#ff8ac0" : "#ffb02e"; flat(x - r * f, y - r * 0.4, r * f, r, c, -0.4); flat(x + r * f, y - r * 0.4, r * f, r, c, 0.4); flat(x, y, r * 0.22, r * 0.9, "#5a4570"); }
            double bx = W * 0.09 + Math.sin(t * 0.9) * 6, bh = Math.abs(Math.sin(bee * Math.PI * 2)) * k * 0.12; animalArt("🐞", bx, H - SAFE_B - k * 0.1 - bh, k * 0.095);
            var next = plots.FirstOrDefault(p => step == 0 ? !p.seed : step == 1 ? p.water < 1 : !p.harvested);
            foreach (var p in plots)
            {
                double wet = p.water, px = p.x, py = p.y + 14, w = p.w * 0.46; string soil = $"rgb({Math.round(142 - wet * 46)},{Math.round(94 - wet * 32)},{Math.round(58 - wet * 20)})";
                flat(px, py + 9, w * 1.06, w * 0.3 + 6, "rgba(40,20,5,.25)"); soft(px, py, w, w * 0.3 + 5, soil, 2.5); for (int i = 0; i < 7; i++) flat(px + Math.cos(i * 2.2) * w * 0.7, py + Math.sin(i * 2.2) * w * 0.17, 4, 3, "rgba(60,30,10,.3)");
                if (!p.seed) { double q = p == next && idle > 2.5 ? 1 + Math.sin(t * 5) * 0.1 : 1; flat(px, py - 2, w * 0.5 * q, (w * 0.13 + 3) * q, "#5b3a22"); flat(px, py + 1, w * 0.4 * q, w * 0.08 * q, "#442a17"); if (p == next && idle > 2.5) { ctx.setLineDash(new double[] { 9, 9 }); ctx.beginPath(); ctx.ellipse(px, py - 2, w * 0.68, w * 0.2 + 5, 0, 0, Math.PI * 2); ctx.lineWidth = 4; ctx.strokeStyle = "#ffe07a"; ctx.stroke(); ctx.setLineDash(new double[0]); seedBag(px + w * 0.35, py - w * 0.75 - Math.abs(Math.sin(t * 4)) * 10, w * 0.8, -0.7); } continue; }
                if (p.seedDrop > 0) for (int s = 0; s < 3; s++) flat(px + (s - 1) * 12, py - 6 - p.seedDrop * 70, 5, 7, "#c58b4e");
                if (p.harvested && p.fly >= 1) continue;
                if (step < 2)
                {
                    double g = 0.22 + p.water * 0.78, hg = p.w * 0.5 * g; ctx.save(); ctx.translate(px, py - 4); ctx.rotate(Math.sin(t * 2 + px) * 0.07); line("#2f8f4a", 9 * g + 3, 0, 0, 2, -hg * 0.5, 0, -hg); line("#58c46a", 6 * g + 1.5, 0, 0, 2, -hg * 0.5, 0, -hg);
                    foreach (var (sd, v) in new[] { (-1, 1.0), (1, 1.0), (-1, 0.5), (1, 0.55) }) if (v > 0.9 || p.water > 0.45) soft(sd * hg * 0.26, -hg * v, hg * 0.27, hg * 0.12, "#6fd07a", 2, sd * -0.45); if (p.water >= 1) soft(0, -hg * 1.08, hg * 0.13, hg * 0.17, "#ffd66b", 2);
                    foreach (var sd in new[] { -1, 1 }) flat(sd * 5 * g, -hg * 0.78, 1.8 + g, 2.4 + g, INK); ctx.restore(); // the sprout watches
                    if (step == 1 && p == next && ptr == null && idle > 2.5) wateringCan(px + p.w * 0.55, py - p.w * 0.85 + Math.sin(t * 3) * 6, p.w * 0.8, 0.75);
                }
                else
                {
                    double g = easeBack(p.grown), size = p.w * 0.9, x = px, y = py - size * 0.42; if (p.harvested) { double q = p.fly; x = px + (basketX - px) * q; y += (basketY - y) * q - Math.sin(q * Math.PI) * 130; }
                    else { foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(px, py - 4); ctx.rotate(sd * (0.75 + Math.sin(t * 2 + px) * 0.05)); soft(0, -size * 0.2 * g, size * 0.075 * g, size * 0.22 * g, "#4fb562", 2); ctx.restore(); } }
                    double hop = p.harvested ? 0 : Math.abs(Math.sin(p.j * Math.PI * 2)) * 14 + (p == next && idle > 4 ? Math.abs(Math.sin(t * 4)) * 12 : 0), sc = g * (p.harvested ? 1 - p.fly * 0.5 : 1); ctx.save(); ctx.translate(x, y - hop + Math.sin(t * 2 + p.x) * 2); ctx.scale(sc, sc); itemArt(p.plant.e, 0, 0, size); ctx.restore();
                }
            }
            if (step == 2) drawBasket();
            else
            {
                tray(3); for (int i = 0; i < 3; i++) { var p = toolbarPos(3, i); bool act = i == step; double r = p.r * (act ? 1 + 0.05 * Math.sin(t * 5) : 0.86); flat(p.x, p.y, r, r, act ? "#ffe7a3" : i < step ? "#d6f3cf" : "#eef1f8"); ctx.globalAlpha = act || i < step ? 1 : 0.45; if (i == 0) seedBag(p.x, p.y, r * 1.35, 0); else if (i == 1) wateringCan(p.x + r * 0.08, p.y, r * 1.4, 0.1); else basket0(p.x, p.y + r * 0.1, r * 1.35, true); ctx.globalAlpha = 1; if (i < step) { double qx = p.x + r * 0.7, qy = p.y - r * 0.7; flat(qx, qy, 10, 10, "#3cc46e"); line("#ffffff", 3, qx - 5, qy, qx - 1, qy + 4, qx + 5, qy - 4); } }
            }
            if (step == 1 && ptr != null) wateringCan(ptr.x, ptr.y - 14, 108, 0.75);
        }
        double basketX => W - Math.max(74, Math.min(W, H) * 0.13); double basketY => H - SAFE_B - Math.max(66, Math.min(W, H) * 0.12);
        void drawBasket()
        {
            double s = Math.max(110, Math.min(W, H) * 0.21), x = basketX, y = basketY; basket0(x, y, s, true); var got = plots.Where(p => p.harvested && p.fly >= 1).ToList(); for (int i = 0; i < got.Count; i++) itemArt(got[i].plant.e, x + (i - (got.Count - 1) / 2.0) * s * 0.15, y - s * (0.16 + (i % 2) * 0.06), s * 0.42); basket0(x, y, s, false);
        }
        static void basket0(double x, double y, double s, bool back)
        {
            if (back) { ctx.beginPath(); ctx.ellipse(x, y - s * 0.08, s * 0.36, s * 0.42, 0, Math.PI, Math.PI * 2); ctx.lineWidth = s * 0.085; ctx.lineCap = "round"; ctx.strokeStyle = "#8a5a30"; ctx.stroke(); ctx.lineWidth = s * 0.05; ctx.strokeStyle = "#c98f58"; ctx.stroke(); flat(x, y - s * 0.08, s * 0.43, s * 0.11, "#7a4e2a"); if (s > 100) return; }
            ctx.beginPath(); ctx.moveTo(x - s * 0.43, y - s * 0.08); ctx.quadraticCurveTo(x, y + s * 0.06, x + s * 0.43, y - s * 0.08); ctx.lineTo(x + s * 0.33, y + s * 0.36); ctx.quadraticCurveTo(x, y + s * 0.44, x - s * 0.33, y + s * 0.36); ctx.closePath(); ctx.fillStyle = "#dba468"; ctx.fill(); edge("#dba468", Math.max(2, s * 0.022)); ctx.save(); ctx.clip(); for (int i = 0; i < 4; i++) for (int j = 0; j < 7; j++) if ((i + j) % 2 == 0) box(x + (j - 3.5) * s * 0.125, y - s * 0.03 + i * s * 0.115, s * 0.125, s * 0.075, s * 0.03, "#c0854a"); ctx.restore();
        }
        static void seedBag(double x, double y, double s, double rot)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); box(-s * 0.28, -s * 0.36, s * 0.56, s * 0.74, s * 0.07, "#fff3d6", Math.max(2, s * 0.03)); box(-s * 0.28, -s * 0.36, s * 0.56, s * 0.15, s * 0.05, "#58c46a", Math.max(1.5, s * 0.025)); flower(0, -s * 0.01, s * 0.075, "#ff8a5c"); line("#3cb46e", s * 0.04, 0, s * 0.1, 0, s * 0.26); soft(s * 0.08, s * 0.2, s * 0.08, s * 0.035, "#58c46a", 0, -0.5); ctx.restore();
        }
        /// <summary>A watering can; rot tips it to the left. The rose ends up near (x - 0.6 s, y).</summary>
        static void wateringCan(double x, double y, double s, double rot)
        {
            double lw = Math.max(2, s * 0.028); const string c = "#4b9df0"; ctx.save(); ctx.translate(x, y); ctx.rotate(-rot * 0.6); ctx.beginPath(); ctx.arc(s * 0.26, 0, s * 0.19, -1.35, 1.35); ctx.lineWidth = s * 0.09; ctx.lineCap = "round"; ctx.strokeStyle = shade(c, -0.4); ctx.stroke(); ctx.lineWidth = s * 0.05; ctx.strokeStyle = c; ctx.stroke();
            poly(c, lw, -s * 0.2, s * 0.14, -s * 0.5, -s * 0.2, -s * 0.44, -s * 0.25, -s * 0.18, -s * 0.03); soft(-s * 0.49, -s * 0.24, s * 0.055, s * 0.11, "#ffd23f", lw, 0.75); box(-s * 0.24, -s * 0.2, s * 0.5, s * 0.46, s * 0.09, c, lw); soft(s * 0.01, -s * 0.2, s * 0.24, s * 0.06, "#2f78c8", lw); ctx.fillStyle = "rgba(255,255,255,.35)"; rrect(ctx, -s * 0.18, -s * 0.08, s * 0.06, s * 0.26, s * 0.03); ctx.fill(); flower(s * 0.06, s * 0.06, s * 0.055, "#ffffff"); ctx.restore();
        }
        static void garden(double st)
        {
            double k = Math.min(W, H); vfill(0, 0, W, st + 4, "#3fb8ff", "#c9f0ff"); cloud(W * 0.36, H * 0.14, k * 0.06); cloud(W * 0.6, H * 0.23, k * 0.045); hill(st - k * 0.14, k * 0.03, 1.2, 0.4, "#b4ec5c"); hill(st - k * 0.08, k * 0.02, 1.7, 2.4, "#8fdf4a"); for (int i = 0; i < 6; i++) tree(W * (0.05 + i * 0.18), st - k * 0.04, k * (0.09 + (i % 3) * 0.015), i % 2 == 0 ? "#3fc44f" : "#35b95c");
            // garden shed with a round window
            double hx = W * 0.12, w = k * 0.24, y = st + 4; if (W > H) { box(hx - w / 2, y - w * 0.8, w, w * 0.8, 3, "#4fc0f5", 2.5); for (int i = 1; i < 6; i++) line("rgba(40,90,130,.22)", 2, hx - w / 2 + i * w / 6, y - w * 0.78, hx - w / 2 + i * w / 6, y); poly("#ff5f52", 2.5, hx - w * 0.62, y - w * 0.76, hx, y - w * 1.22, hx + w * 0.62, y - w * 0.76); box(hx - w * 0.17, y - w * 0.52, w * 0.34, w * 0.52, w * 0.08, "#fff6e4", 2.5); soft(hx, y - w * 0.93, w * 0.085, w * 0.085, "#fff0b0", 2.5); }
            for (double x = W > H ? hx + w * 0.62 : 6; x < W; x += 34) { ctx.beginPath(); ctx.moveTo(x, st + 4); ctx.lineTo(x, st - 46); ctx.quadraticCurveTo(x + 11, st - 62, x + 22, st - 46); ctx.lineTo(x + 22, st + 4); ctx.closePath(); ctx.fillStyle = "#fffaf0"; ctx.fill(); edge("#fffaf0", 1.6, -0.25); } double fx = W > H ? hx + w * 0.62 : 0; box(fx, st - 36, W, 8, 3, "#fffaf0", 1.6); box(fx, st - 14, W, 8, 3, "#fffaf0", 1.6);
            for (int i = 0; i < 9; i++) { double x = W * (0.24 + i * 0.09); line("#4fa85a", 3.5, x, st + 4, x, st - 14 - (i % 3) * 8); flower(x, st - 20 - (i % 3) * 8, k * 0.009, new[] { "#ff9ac8", "#ffffff", "#c58bff", "#ffc21a" }[i % 4]); }
            vfill(0, st, W, H - st, "#84dc3f", "#46b52f"); double bt = st + 12, bb = Math.min(H - 20, st + k * 0.26 + 60); box(-20, bt, W + 40, bb - bt, 10, "#c98f58", 3); vfill(-20, bt + 12, W + 40, bb - bt - 24, "#b87340", "#945229"); for (int i = 0; i < 46; i++) flat((i * 83) % W, bt + 20 + (i * 47) % Math.max(1, bb - bt - 40), 4, 3, i % 3 == 0 ? "rgba(255,220,180,.25)" : "rgba(50,20,5,.2)"); for (double x = 60; x < W; x += 220) line("rgba(100,55,20,.4)", 2, x, bb - 10, x, bb - 2);
            for (int i = 0; i < 20; i++) { double x = (i * 137 + 30) % W, yy = bb + 14 + (i * 59) % Math.max(1, H - bb - 16); if (i % 3 == 0) flower(x, yy, k * 0.008, i % 2 == 0 ? "#ffffff" : "#ffc21a"); else { line("#3f8f48", 2.5, x - 5, yy, x - 7, yy - 9); line("#3f8f48", 2.5, x, yy, x, yy - 12); line("#3f8f48", 2.5, x + 5, yy, x + 7, yy - 9); } }
        }
        /// <summary>Screenshots: "0" holes, "1" watering, "2" grown.</summary>
        public override void debug(string arg) { reset(); step = int.Parse(arg); foreach (var p in plots) { p.seed = step > 0 || p.x < W * 0.4; p.water = step == 2 ? 1 : step == 1 ? plots.IndexOf(p) * 0.3 : 0; p.grown = step == 2 ? 1 : 0; } if (step == 2) { plots[0].harvested = true; plots[0].fly = 1; basket = 1; } }
        public override void down(double x, double y, int id)
        {
            idle = 0; double lk = Math.min(W, H); if (hitR(x, y, W * 0.09, H - SAFE_B - lk * 0.1, lk * 0.06)) { bee = 1; tone(900, 0.1, "sine", 0.1, 1500); return; }
            if (hitR(x, y, W * 0.82, TOP + lk * 0.085, lk * 0.1)) { sunJoy = 1; chime(); if (step != 1) return; }
            if (step == 0)
            {
                var p = plots.FirstOrDefault(q => !q.seed && Math.abs(x - q.x) < q.w * 0.55 && Math.abs(y - q.y) < 90);
                if (p == null) return;
                p.seed = true; p.seedDrop = 1; p.j = 1; buzz(12); tone(700, 0.1, "triangle", 0.14, 500);
                if (plots.All(q => q.seed)) { step = 1; chime(); setTimeout(() => say("Teď zalij! Jezdi prstem nad záhonkem.", true), 400); }
            }
            else if (step == 1) ptr = new Ptr { x = x, y = y, id = id };
            else if (step == 2)
            {
                var p = plots.FirstOrDefault(q => !q.harvested && q.grown >= 1 && Math.abs(x - q.x) < q.w * 0.6 && y > q.y - q.w && y < q.y + 40);
                if (p == null) return;
                p.harvested = true; p.fly = 0.001; basket++; buzz(15); popSound(659);
                say(p.plant.n + "!", true);
                if (plots.All(q => q.harvested))
                {
                    setTimeout(() => { fanfare(); confetti(4); say("Hurá! Košík je plný.", true); reward(); }, 700);
                    setTimeout(() => { if (current == this) reset(); }, 6000);
                }
            }
        }
        public override void move(double x, double y, int id) { if (ptr != null && ptr.id == id) { ptr.x = x; ptr.y = y; } }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }
    }
}
