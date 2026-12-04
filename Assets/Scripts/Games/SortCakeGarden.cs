using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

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
        void drawItem(It it, double x, double y, double sc)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(sc, sc);
            if (mode == "color") drawBuddy(it.k, it.shape, it.s * 0.42, it.seed);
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
            drawSky();
            ctx.fillStyle = "#d9b48a"; ctx.fillRect(0, boxes.Count > 0 ? boxes[0].y + boxes[0].h * 0.55 : H, W, H);
            foreach (var b in boxes)
            {
                double sx = Math.sin(t * 35) * b.shake * 8, jy = -Math.abs(Math.sin(b.j * Math.PI * 2)) * 14;
                ctx.save(); ctx.translate(b.x + sx, b.y + jy);
                ctx.fillStyle = "rgba(0,0,0,.18)"; rrect(ctx, 6, -b.h * 0.12 - b.open * b.h * 0.08, b.w - 12, b.h * 0.3, 12); ctx.fill();
                ctx.restore();
            }
            foreach (var it in items.Where(q => q.state == "in")) { double sc = Math.max(0, 1 - it.ak); if (sc > 0.02) drawItem(it, it.x, it.y, sc * 0.8); }
            foreach (var b in boxes)
            {
                double sx = Math.sin(t * 35) * b.shake * 8, jy = -Math.abs(Math.sin(b.j * Math.PI * 2)) * 14;
                ctx.save(); ctx.translate(b.x + sx, b.y + jy);
                ctx.fillStyle = "rgba(43,35,64,.15)"; rrect(ctx, 0, 6, b.w, b.h, 18); ctx.fill();
                ctx.fillStyle = b.c; rrect(ctx, 0, 0, b.w, b.h, 18); ctx.fill();
                ctx.fillStyle = "rgba(255,255,255,.22)"; rrect(ctx, 8, 8, b.w - 16, b.h * 0.16, 8); ctx.fill();
                double ey = b.h * 0.42;
                foreach (var ex in new[] { 0.36, 0.64 }) { ctx.fillStyle = "#fff"; ctx.beginPath(); ctx.arc(b.w * ex, ey, b.h * 0.09, 0, Math.PI * 2); ctx.fill(); ctx.fillStyle = "#2b2340"; ctx.beginPath(); ctx.arc(b.w * ex, ey + 2, b.h * 0.05, 0, Math.PI * 2); ctx.fill(); }
                ctx.fillStyle = "#2b2340";
                if (b.open > 0.15) { ctx.beginPath(); ctx.ellipse(b.w / 2, b.h * 0.68, b.w * 0.12, b.h * 0.1 * b.open + 2, 0, 0, Math.PI * 2); ctx.fill(); }
                else { ctx.strokeStyle = "#2b2340"; ctx.lineWidth = 4; ctx.lineCap = "round"; ctx.beginPath(); ctx.arc(b.w / 2, b.h * 0.6, b.h * 0.1, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); }
                if (b.label != null) { ctx.beginPath(); ctx.arc(b.w - 4, 4, b.h * 0.24, 0, Math.PI * 2); ctx.fillStyle = "#fffdf7"; ctx.fill(); emoji(b.label, b.w - 4, 5, b.h * 0.3); }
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
        int step; Base @base, icing; List<Deco> decos = new List<Deco>(); List<Candle> candles = new List<Candle>(); double drop, drip, celebrate; Drag drag;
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
        void reset() { step = 0; @base = icing = null; decos = new List<Deco>(); candles = new List<Candle>(); drop = 0; drip = 0; celebrate = 0; layout(); setTimeout(() => { if (current == this) say("Upečeme dort! Jaký bude?", true); }, 500); }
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
            var g = ctx.createLinearGradient(0, 0, 0, H); g.addColorStop(0, "#ffe9f2"); g.addColorStop(1, "#fff6e5");
            ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
            var fl = new[] { "#ff5a4e", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff" };
            ctx.strokeStyle = "#c8a6b6"; ctx.lineWidth = 2; ctx.beginPath(); ctx.moveTo(0, TOP - 6); ctx.quadraticCurveTo(W / 2, TOP + 26, W, TOP - 6); ctx.stroke();
            for (int i = 0; i < 9; i++) { double x = (i + 0.5) * W / 9, y = TOP - 6 + Math.sin((i + 0.5) / 9 * Math.PI) * 16; ctx.fillStyle = fl[i % 5]; ctx.beginPath(); ctx.moveTo(x - 14, y); ctx.lineTo(x + 14, y); ctx.lineTo(x, y + 26); ctx.fill(); }
            double bottom = Ctop + Ch;
            ctx.fillStyle = "#f2c9a0"; ctx.fillRect(0, bottom + Ch * 0.12, W, H);
            ctx.fillStyle = "#ffffff"; ctx.beginPath(); ctx.ellipse(Cx, bottom + 4, Cw * 0.66, Ch * 0.16, 0, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "#e8dfe8"; ctx.lineWidth = 3; ctx.stroke();
            if (@base != null)
            {
                double dy = -(1 - easeBack(drop)) * H * 0.4;
                ctx.save(); ctx.translate(0, dy);
                double x0 = Cx - Cw / 2;
                ctx.fillStyle = @base.d; rrect(ctx, x0, Ctop + 6, Cw, Ch, 22); ctx.fill();
                ctx.fillStyle = @base.c; rrect(ctx, x0, Ctop, Cw, Ch - 6, 22); ctx.fill();
                ctx.fillStyle = "rgba(255,255,255,.7)"; ctx.fillRect(x0, Ctop + Ch * 0.48, Cw, Ch * 0.09);
                if (icing != null)
                {
                    ctx.fillStyle = icing.c;
                    ctx.beginPath(); ctx.moveTo(x0, Ctop + 22);
                    ctx.arcTo(x0, Ctop, x0 + 22, Ctop, 22); ctx.lineTo(x0 + Cw - 22, Ctop); ctx.arcTo(x0 + Cw, Ctop, x0 + Cw, Ctop + 22, 22);
                    int n = 7;
                    for (int i = n; i >= 0; i--)
                    {
                        double x = x0 + Cw * i / n, len = (Ch * (0.18 + 0.16 * ((i * 37) % 5) / 5)) * drip;
                        ctx.lineTo(x, Ctop + Ch * 0.14 + (i % 2 == 1 ? len : len * 0.4));
                    }
                    ctx.closePath(); ctx.fill();
                    ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.beginPath(); ctx.ellipse(Cx - Cw * 0.25, Ctop + Ch * 0.06, Cw * 0.12, Ch * 0.03, 0, 0, Math.PI * 2); ctx.fill();
                }
                foreach (var c in candles)
                {
                    double cx = Cx + c.rx * Cw, ch = Ch * 0.5, cw = Math.max(12, Cw * 0.04);
                    ctx.fillStyle = "#fffdf7"; rrect(ctx, cx - cw / 2, Ctop - ch, cw, ch, 4); ctx.fill();
                    ctx.fillStyle = "#ff7eb6"; for (int s = 0; s < 4; s++) ctx.fillRect(cx - cw / 2, Ctop - ch + s * ch / 4 + 4, cw, ch / 10);
                    if (c.lit)
                    {
                        double fh = cw * 2.2 * (1 + 0.1 * Math.sin(t * 20 + c.rx * 10)), fx = cx + Math.sin(t * 9 + c.rx * 5) * 2, fy = Ctop - ch - 4;
                        ctx.fillStyle = "rgba(255,214,77,.35)"; ctx.beginPath(); ctx.arc(fx, fy - fh * 0.4, fh * 0.8, 0, Math.PI * 2); ctx.fill();
                        ctx.fillStyle = "#ffb020"; ctx.beginPath(); ctx.moveTo(fx, fy - fh); ctx.quadraticCurveTo(fx + cw * 0.9, fy - fh * 0.3, fx, fy); ctx.quadraticCurveTo(fx - cw * 0.9, fy - fh * 0.3, fx, fy - fh); ctx.fill();
                        ctx.fillStyle = "#fff3a8"; ctx.beginPath(); ctx.ellipse(fx, fy - fh * 0.3, cw * 0.25, fh * 0.25, 0, 0, Math.PI * 2); ctx.fill();
                    }
                    else if (c.smoke > 0)
                    {
                        ctx.fillStyle = $"rgba(160,160,170,{c.smoke * 0.5})";
                        for (int s = 0; s < 3; s++) { ctx.beginPath(); ctx.arc(cx + Math.sin(t * 3 + s) * 8, Ctop - ch - 10 - s * 16 - (1 - c.smoke) * 30, 8 + s * 3, 0, Math.PI * 2); ctx.fill(); }
                    }
                }
                foreach (var d in decos)
                {
                    double s = Math.max(30, Cw * 0.12) * (1 + Math.sin(d.j * Math.PI) * 0.3);
                    emoji(d.e, Cx + d.rx * Cw, Ctop + d.ry * Ch, s);
                }
                ctx.restore();
            }
            else
            {
                ctx.setLineDash(new double[] { 10, 10 }); ctx.strokeStyle = "rgba(43,35,64,.25)"; ctx.lineWidth = 3;
                rrect(ctx, Cx - Cw / 2, Ctop, Cw, Ch, 22); ctx.stroke(); ctx.setLineDash(new double[0]);
            }
            if (celebrate > 0) { ctx.font = $"800 {Math.round(Math.min(W, 500) * 0.09)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#e2568f"; ctx.fillText("Hodně štěstí!", W / 2, TOP + 40); }
            foreach (var c in chips())
            {
                ctx.beginPath(); ctx.arc(c.x, c.y + 4, c.r, 0, Math.PI * 2); ctx.fillStyle = "rgba(43,35,64,.15)"; ctx.fill();
                ctx.beginPath(); ctx.arc(c.x, c.y, c.r, 0, Math.PI * 2); ctx.fillStyle = c.fill ?? "#ffffff"; ctx.fill();
                ctx.lineWidth = 3; ctx.strokeStyle = "rgba(43,35,64,.15)"; ctx.stroke();
                if (c.e != null) emoji(c.e, c.x, c.y + 1, c.r * 1.2);
            }
            if (drag != null) emoji(drag.e, drag.x, drag.y, Math.max(34, Cw * 0.14));
            for (int i = 0; i < 4; i++) { ctx.beginPath(); ctx.arc(W / 2 + (i - 1.5) * 22, TOP + 6, 6, 0, Math.PI * 2); ctx.fillStyle = i <= step ? "#e2568f" : "rgba(43,35,64,.15)"; ctx.fill(); }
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
                    if (Math.hypot(x - cx, y - cy) < 60)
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
        static readonly string[] TOOLS = { "🌰", "💧", "🧺" };
        sealed class Plot { public Plant plant; public bool seed, harvested; public double water, grown, fly, j, seedDrop, x, y, w; }
        sealed class Ptr { public double x, y; public int id; }
        List<Plot> plots = new List<Plot>(); int step; Ptr ptr; double sunJoy, lastSnd; int basket;
        static double soilTop() => H * (W > H ? 0.56 : 0.6);

        void layout()
        {
            int n = plots.Count; double top = soilTop();
            for (int i = 0; i < n; i++) { var p = plots[i]; p.x = W * (i + 0.5) / n; p.y = top + 46; p.w = Math.min(W / n * 0.8, 150 * U); }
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
            sunJoy = Math.max(0, sunJoy - dt * 0.4);
            foreach (var p in plots)
            {
                p.j = Math.max(0, p.j - dt * 2); p.seedDrop = Math.max(0, p.seedDrop - dt * 2);
                if (step == 2 && p.grown < 1) p.grown = Math.min(1, p.grown + dt * 1.2);
                if (p.fly > 0 && p.fly < 1) p.fly = Math.min(1, p.fly + dt * 1.8);
            }
            if (step == 1 && ptr != null)
            {
                double tx = ptr.x - 46, ty = ptr.y + 6;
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
            drawSky(true);
            double st = soilTop();
            double sr = Math.min(W, H) * 0.09 * (1 + sunJoy * 0.4), sx = W * 0.8, sy = TOP + sr + 10;
            ctx.save(); ctx.translate(sx, sy); ctx.rotate(t * 0.3); ctx.fillStyle = "rgba(255,200,40,.55)";
            for (int i = 0; i < 12; i++) { ctx.rotate(Math.PI / 6); ctx.beginPath(); ctx.ellipse(sr * 1.5, 0, sr * 0.3, sr * 0.1, 0, 0, Math.PI * 2); ctx.fill(); }
            ctx.restore();
            ctx.beginPath(); ctx.arc(sx, sy, sr, 0, Math.PI * 2); ctx.fillStyle = "#ffd23f"; ctx.fill();
            ctx.fillStyle = "#2b2340"; ctx.beginPath(); ctx.arc(sx - sr * 0.3, sy - sr * 0.1, sr * 0.08, 0, Math.PI * 2); ctx.arc(sx + sr * 0.3, sy - sr * 0.1, sr * 0.08, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "#2b2340"; ctx.lineWidth = 3; ctx.beginPath(); ctx.arc(sx, sy + sr * 0.1, sr * 0.3, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke();
            ctx.fillStyle = "#fff6e5";
            for (double x = 6; x < W; x += 30) { ctx.beginPath(); ctx.moveTo(x, st - 46); ctx.lineTo(x + 8, st - 54); ctx.lineTo(x + 16, st - 46); ctx.lineTo(x + 16, st); ctx.lineTo(x, st); ctx.fill(); }
            ctx.fillRect(0, st - 36, W, 6); ctx.fillRect(0, st - 16, W, 6);
            ctx.fillStyle = "#8a5a35"; ctx.fillRect(0, st, W, H - st);
            ctx.fillStyle = "rgba(0,0,0,.12)";
            for (int i = 0; i < 40; i++) { ctx.beginPath(); ctx.arc((i * 83) % W, st + 10 + ((i * 47) % Math.max(1, H - st - 10)), 3, 0, Math.PI * 2); ctx.fill(); }
            foreach (var p in plots)
            {
                double wet = p.water;
                ctx.fillStyle = $"rgb({Math.round(110 - wet * 40)},{Math.round(70 - wet * 25)},{Math.round(40 - wet * 15)})";
                ctx.beginPath(); ctx.ellipse(p.x, p.y + 14, p.w * 0.45, 16, 0, 0, Math.PI * 2); ctx.fill();
                if (!p.seed) { ctx.fillStyle = "#4a2f1c"; ctx.beginPath(); ctx.ellipse(p.x, p.y + 14, p.w * 0.25, 8, 0, 0, Math.PI * 2); ctx.fill(); continue; }
                if (p.seedDrop > 0) for (int s = 0; s < 3; s++) { ctx.fillStyle = "#c58b4e"; ctx.beginPath(); ctx.arc(p.x + (s - 1) * 10, p.y + 10 - p.seedDrop * 60, 5, 0, Math.PI * 2); ctx.fill(); }
                if (p.harvested && p.fly >= 1) continue;
                if (step < 2)
                {
                    double g = 0.15 + p.water * 0.85, hgt = 50 * g, sway = Math.sin(t * 2 + p.x) * 0.08;
                    ctx.save(); ctx.translate(p.x, p.y + 10); ctx.rotate(sway);
                    ctx.strokeStyle = "#3cb46e"; ctx.lineWidth = 6; ctx.lineCap = "round"; ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(0, -hgt); ctx.stroke();
                    ctx.fillStyle = "#58c46a";
                    ctx.beginPath(); ctx.ellipse(-12 * g, -hgt, 14 * g + 3, 7 * g + 2, -0.5, 0, Math.PI * 2); ctx.fill();
                    ctx.beginPath(); ctx.ellipse(12 * g, -hgt - 4, 14 * g + 3, 7 * g + 2, 0.5, 0, Math.PI * 2); ctx.fill();
                    ctx.restore();
                }
                else
                {
                    double g = easeBack(p.grown), size = p.w * 0.85;
                    double x = p.x, y = p.y - size * 0.25;
                    if (p.harvested) { double k = p.fly, bx = W - 60, by = H - SAFE_B - 60; x = p.x + (bx - p.x) * k; y = y + (by - y) * k - Math.sin(k * Math.PI) * 120; }
                    double hop = Math.abs(Math.sin(p.j * Math.PI * 2)) * 14;
                    double sc = g * (p.harvested ? 1 - p.fly * 0.5 : 1);
                    ctx.save(); ctx.translate(x, y - hop + Math.sin(t * 2 + p.x) * 2); ctx.scale(sc, sc);
                    itemArt(p.plant.e, 0, 0, size); ctx.restore();
                }
            }
            if (step == 2) { emoji("🧺", W - 60, H - SAFE_B - 60, 76); if (basket > 0) { ctx.font = "800 22px \"Baloo 2\""; ctx.fillStyle = "#2b2340"; ctx.textAlign = "center"; ctx.textBaseline = "alphabetic"; ctx.fillText(basket.ToString(), W - 60, H - SAFE_B - 112); } }
            else drawToolbar(TOOLS, step);
            if (step == 1 && ptr != null)
            {
                ctx.save(); ctx.translate(ptr.x, ptr.y); ctx.rotate(-0.45);
                ctx.fillStyle = "#3cc46e"; rrect(ctx, -26, -22, 52, 40, 10); ctx.fill();
                ctx.strokeStyle = "#3cc46e"; ctx.lineWidth = 8; ctx.lineCap = "round";
                ctx.beginPath(); ctx.moveTo(-20, 0); ctx.lineTo(-48, -18); ctx.stroke();
                ctx.beginPath(); ctx.arc(8, -24, 16, Math.PI, 0); ctx.stroke();
                ctx.fillStyle = "#259a52"; ctx.beginPath(); ctx.arc(-50, -19, 8, 0, Math.PI * 2); ctx.fill();
                ctx.restore();
            }
        }
        public override void down(double x, double y, int id)
        {
            if (step == 0)
            {
                var p = plots.FirstOrDefault(q => !q.seed && Math.abs(x - q.x) < q.w * 0.55 && Math.abs(y - q.y) < 70);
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
                    setTimeout(() => { if (current == this) reset(); }, 3800);
                }
            }
        }
        public override void move(double x, double y, int id) { if (ptr != null && ptr.id == id) { ptr.x = x; ptr.y = y; } }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }
    }
}
