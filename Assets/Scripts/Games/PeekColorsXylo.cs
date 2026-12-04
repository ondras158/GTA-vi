using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Kuk!: animals hide behind bushes; tap a bush and one peeks out. Sometimes a balloon flies out,
    /// and butterflies flutter around to be caught.</summary>
    public sealed class Peek : Game
    {
        sealed class Bush { public AnimalDef a; public bool up, wasUp; public double p, timer, shake, hop, seed, r, x, y; }
        sealed class Fly { public double x, y, ph, sp; public bool away; }
        List<Bush> bushes = new List<Bush>(); List<Fly> flies = new List<Fly>(); double flyTimer;

        void layout()
        {
            int n = bushes.Count; bool landscape = W > H; if (n == 0) return;
            double r = Math.min(W / (n * 2.4), H * (landscape ? 0.2 : 0.15));
            for (int i = 0; i < n; i++) { var b = bushes[i]; b.r = r; b.x = W * (i + 0.5) / n; b.y = H * (landscape ? 0.66 : 0.6); }
        }
        static AnimalDef freshAnimal(List<AnimalDef> except) => pick(LAND.Where(a => !except.Contains(a)).ToList());
        void addFly()
        {
            int dir = Math.random() < 0.5 ? -1 : 1;
            flies.Add(new Fly { x = dir > 0 ? -40 : W + 40, y = rand(TOP + 40, H * 0.42), ph = rand(0, 6), sp = rand(45, 75) * dir });
        }
        public override void enter(bool demo)
        {
            int n = W > H ? 4 : 2;
            bushes = new List<Bush>(); flies = new List<Fly>(); flyTimer = 1;
            for (int i = 0; i < n; i++) bushes.Add(new Bush { a = freshAnimal(bushes.Select(b => b.a).ToList()), seed = rand(0, 6) });
            layout();
            addFly(); flies[0].x = W * 0.3;
        }
        public override void resize() => layout();
        public override void update(double dt)
        {
            flyTimer -= dt;
            if (flyTimer <= 0 && flies.Count < 2) { addFly(); flyTimer = rand(3, 6); }
            for (int i = flies.Count - 1; i >= 0; i--)
            {
                var f = flies[i];
                if (f.away) { f.y -= 380 * dt; f.x += f.sp * 2 * dt; }
                else { f.x += f.sp * dt; f.y += Math.sin(t * 3 + f.ph) * 40 * dt; }
                if (f.y < -80 || f.x < -80 || f.x > W + 80) flies.RemoveAt(i);
            }
            foreach (var b in bushes)
            {
                b.shake = Math.max(0, b.shake - dt * 2.5); b.hop = Math.max(0, b.hop - dt * 1.6);
                if (b.up) { b.timer -= dt; if (b.timer <= 0) b.up = false; }
                b.p += ((b.up ? 1 : 0) - b.p) * Math.min(1, dt * (b.up ? 9 : 6));
                if (!b.up && b.p < 0.02 && b.wasUp) { b.wasUp = false; b.a = freshAnimal(bushes.Select(x => x.a).ToList()); }
            }
        }
        static readonly (double, double, double)[] blobs = { (-0.75, 0.25, 0.62), (0.75, 0.25, 0.62), (-0.4, -0.2, 0.7), (0.4, -0.2, 0.7), (0.0, -0.45, 0.72), (0.0, 0.3, 0.8) };
        public override void draw()
        {
            drawSky();
            foreach (var b in bushes)
            {
                double r = b.r;
                if (b.p > 0.01)
                {
                    double hop = Math.sin(b.hop * Math.PI * 3) * b.hop * r * 0.25;
                    ctx.save();
                    ctx.beginPath(); ctx.rect(b.x - r * 2, 0, r * 4, b.y + r * 0.1); ctx.clip();
                    animalArt(b.a.e, b.x, b.y + r * 0.15 - b.p * r * 1.25 - Math.abs(hop), r * 1.55);
                    ctx.restore();
                }
                double sway = Math.sin(t * 1.5 + b.seed) * 0.02;
                double sh = Math.sin(t * 40) * b.shake * r * 0.08;
                ctx.save(); ctx.translate(b.x + sh, b.y); ctx.rotate(sway);
                ctx.fillStyle = "#3f9a4a";
                foreach (var (bx, by, br) in blobs) { ctx.beginPath(); ctx.arc(bx * r, by * r + r * 0.07, br * r, 0, Math.PI * 2); ctx.fill(); }
                ctx.fillStyle = "#58b85c";
                foreach (var (bx, by, br) in blobs) { ctx.beginPath(); ctx.arc(bx * r, by * r, br * r, 0, Math.PI * 2); ctx.fill(); }
                ctx.fillStyle = "#7fd27a";
                ctx.beginPath(); ctx.arc(-0.35 * r, -0.45 * r, 0.22 * r, 0, Math.PI * 2); ctx.fill();
                var fl = new[] { "#ff7eb6", "#ffc21a", "#ffffff" };
                var fp = new[] { (-0.6, 0.1), (0.5, -0.35), (0.2, 0.45), (-0.1, -0.7) };
                for (int i = 0; i < fp.Length; i++)
                {
                    var (fx, fy) = fp[i];
                    ctx.fillStyle = fl[i % 3]; ctx.beginPath(); ctx.arc(fx * r, fy * r, r * 0.09, 0, Math.PI * 2); ctx.fill();
                    ctx.fillStyle = "#ffd64d"; ctx.beginPath(); ctx.arc(fx * r, fy * r, r * 0.035, 0, Math.PI * 2); ctx.fill();
                }
                ctx.restore();
            }
            double fs = Math.max(44, baseR() * 0.85);
            foreach (var f in flies)
            {
                ctx.save(); ctx.translate(f.x, f.y); ctx.scale((f.sp > 0 ? -1 : 1) * (0.55 + 0.45 * Math.abs(Math.sin(t * 11 + f.ph))), 1);
                animalArt("🦋", 0, 0, fs * 1.15); ctx.restore();
            }
        }
        public override void down(double x, double y, int id)
        {
            double fs = Math.max(44, baseR() * 0.85);
            var f = flies.FirstOrDefault(q => !q.away && Math.hypot(x - q.x, y - q.y) < fs * 0.9);
            if (f != null)
            {
                f.away = true; buzz(12);
                var ns = new[] { 988.0, 1319, 1568 }; for (int i = 0; i < 3; i++) tone(ns[i], 0.2, "sine", 0.12, 0, i * 0.08);
                burst(f.x, f.y, "#ff9ad5", 14, 200); say("Motýlek!", true);
                return;
            }
            var b = bushes.FirstOrDefault(q => Math.hypot(x - q.x, y - (q.y - (q.up ? q.r * 0.6 : 0))) < q.r * 1.5);
            if (b == null) return;
            b.shake = 1; buzz(15);
            if (!b.up)
            {
                if (Math.random() < 0.15)
                {
                    particles.Add(new Particle { emoji = pick(new[] { "🎈", "🎈", "🎁" }), x = b.x, y = b.y - b.r * 0.4, vx = rand(-25, 25), vy = -150, g = 0, life = 3, size = b.r * 1.1 });
                    fanfare(); say("Balónek!", true);
                    burst(b.x, b.y - b.r, "#ffffff", 16, 260);
                    return;
                }
                b.up = true; b.wasUp = true; b.timer = 2.6;
                tone(660, 0.12, "triangle", 0.2, 880); tone(880, 0.18, "triangle", 0.2, 1175, 0.13);
                var bb = b; setTimeout(() => animalSay(bb.a, "Kuk! "), 280);
                burst(b.x, b.y - b.r, "#ffffff", 12, 220);
            }
            else { b.hop = 1; b.timer = 2.2; animalSay(b.a); }
        }
    }

    /// <summary>Barvičky: "Kde je červená?", later also "Kde je hvězdička?". A wrong tap just names what it is.
    /// Every right answer fills a star; five stars bring a balloon party.</summary>
    public sealed class Colors : Game
    {
        static readonly Dictionary<string, string> SHAPE_NAMES = new Dictionary<string, string> { { "circle", "kolečko" }, { "star", "hvězdička" }, { "triangle", "trojúhelník" }, { "square", "čtvereček" }, { "heart", "srdíčko" } };
        static readonly Kind[] UNIQUE = KINDS.Where((k, i) => System.Array.FindIndex(KINDS, o => o.name == k.name) == i).ToArray();
        sealed class It { public Kind k; public string shape; public double x, y, r, shake, win, @in, seed; }
        List<It> items = new List<It>(); It target; int wins, stars; string mode = "color"; bool @lock; double starPop;
        double hx, hy, hr, hj;

        void layout()
        {
            hr = Math.min(W, H) * 0.085; hx = W / 2; hy = TOP + hr * 0.4;
            double top = hy + hr * 1.6, bottom = H - 70; int n = items.Count; if (n == 0) return;
            if (W > H)
            {
                double r = Math.min(W / (n * 2.8), (bottom - top) * 0.36);
                for (int i = 0; i < n; i++) { var it = items[i]; it.r = r; it.x = W * (i + 0.5) / n; it.y = (top + bottom) / 2; }
            }
            else
            {
                double r = Math.min(W * 0.27, (bottom - top) / (n * 2.6));
                for (int i = 0; i < n; i++) { var it = items[i]; it.r = r; it.y = top + (bottom - top) * (i + 0.5) / n; it.x = W / 2 + (n == 3 ? (i - 1) * W * 0.12 * (i % 2 == 1 ? -1 : 1) : 0); }
            }
        }
        string question() => mode == "color" ? "Kde je " + target.k.name + "?" : "Kde je " + SHAPE_NAMES[target.shape] + "?";
        string label(It it) => mode == "color" ? it.k.name : SHAPE_NAMES[it.shape];
        void ask() { say(question(), true); hj = 1; }
        void round(double delay = 350)
        {
            int n = wins >= 4 ? 3 : 2;
            mode = wins >= 6 && Math.random() < 0.5 ? "shape" : "color";
            var ks = shuffle(UNIQUE).Take(n).ToList();
            var shapes = mode == "shape" ? shuffle(SHAPES).Take(n).ToList() : ks.Select(_ => pick(SHAPES)).ToList();
            items = ks.Select((k, i) => new It { k = k, shape = shapes[i], seed = rand(0, 4) }).ToList();
            target = pick(items); @lock = false; layout();
            setTimeout(() => { if (current == this) ask(); }, delay);
        }
        static void party()
        {
            for (int i = 0; i < 14; i++) particles.Add(new Particle { emoji = "🎈", x = rand(30, W - 30), y = H + rand(20, 200), vx = rand(-20, 20), vy = -rand(170, 260), g = 0, life = 3.2, size = rand(44, 70) });
            var fs = new[] { 523.25, 659.25, 783.99, 1046.5, 783.99, 1046.5 }; for (int i = 0; i < fs.Length; i++) tone(fs[i], 0.3, "triangle", 0.18, 0, 0.5 + i * 0.13);
        }
        public override void enter(bool demo) { wins = 0; stars = 0; round(1000); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            hj = Math.max(0, hj - dt * 2); starPop = Math.max(0, starPop - dt * 2);
            foreach (var it in items) { it.shake = Math.max(0, it.shake - dt * 2); it.win = Math.max(0, it.win - dt * 0.8); it.@in = Math.min(1, it.@in + dt * 2.4); }
        }
        public override void draw()
        {
            drawSky();
            double s = 1 + Math.sin(hj * Math.PI * 2) * hj * 0.12;
            ctx.save(); ctx.translate(hx, hy); ctx.scale(s, s);
            ctx.fillStyle = "#fffdf7";
            ctx.beginPath(); ctx.arc(0, 0, hr * 1.15, 0, Math.PI * 2); ctx.fill();
            ctx.beginPath(); ctx.moveTo(-hr * 0.3, hr * 1.0); ctx.lineTo(0, hr * 1.55); ctx.lineTo(hr * 0.3, hr * 1.0); ctx.fill();
            if (target != null)
            {
                if (mode == "color")
                {
                    ctx.beginPath(); ctx.arc(0, 0, hr * 0.78, 0, Math.PI * 2); ctx.fillStyle = target.k.color; ctx.fill();
                    ctx.beginPath(); ctx.ellipse(-hr * 0.28, -hr * 0.3, hr * 0.16, hr * 0.09, -0.6, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.fill();
                }
                else { shapePath(target.shape, hr * 0.6); ctx.fillStyle = ctx.strokeStyle = "#9aa3b5"; ctx.lineJoin = "round"; ctx.lineWidth = hr * 0.12; ctx.stroke(); ctx.fill(); }
            }
            ctx.restore();
            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                double g = easeBack(Math.min(1, Math.max(0, it.@in * 1.3 - i * 0.12)));
                double sx = Math.sin(t * 35) * it.shake * it.r * 0.12;
                double ws = 1 + Math.sin(it.win * Math.PI * 4) * it.win * 0.18;
                double bob = Math.sin(t * 2 + it.seed) * 4;
                ctx.save(); ctx.translate(it.x + sx, it.y - it.win * it.r * 0.3 + bob); ctx.scale(g * ws, g * ws);
                drawBuddy(it.k, it.shape, it.r, it.seed); ctx.restore();
            }
            double sr = 17, gap = 46, y0 = H - 36;
            for (int i = 0; i < 5; i++)
            {
                double x = W / 2 + (i - 2) * gap; bool filled = i < stars;
                double sc = filled && i == stars - 1 ? 1 + Math.sin(starPop * Math.PI) * 0.5 : 1;
                starPath(x, y0, sr * sc);
                ctx.fillStyle = filled ? "#ffc21a" : "rgba(255,255,255,.7)"; ctx.fill();
                ctx.lineWidth = 3; ctx.strokeStyle = filled ? "#e09a00" : "rgba(43,35,64,.15)"; ctx.stroke();
            }
        }
        public override void down(double x, double y, int id)
        {
            if (Math.hypot(x - hx, y - hy) < hr * 1.3) { if (target != null) ask(); return; }
            if (@lock) return;
            var it = items.FirstOrDefault(q => Math.hypot(x - q.x, y - q.y) < q.r * 1.3);
            if (it == null) return;
            if (it == target)
            {
                @lock = true; wins++; stars++; starPop = 1; it.win = 1; buzz(30);
                burst(it.x, it.y, it.k.color, 34, Math.max(300, it.r * 6)); burst(it.x, it.y, "#ffc21a", 14, 320);
                fanfare();
                if (stars >= 5) { say("Výborně! Hurá!", true); party(); reward(); setTimeout(() => { if (current == this) { stars = 0; round(); } }, 3400); }
                else { say("Ano! " + label(it) + "!", true); setTimeout(() => { if (current == this) round(); }, 1900); }
            }
            else
            {
                it.shake = 1; softNo();
                say("To je " + label(it) + ".", true);
                setTimeout(() => { if (current == this && !@lock) ask(); }, 1300);
            }
        }
    }
}
