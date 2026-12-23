using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Kuk!: animals hide behind bushes; tap a bush and one peeks out. Sometimes a balloon flies out,
    /// and butterflies flutter around to be caught.</summary>
    public sealed class Peek : Game
    {
        sealed class Bush { public AnimalDef a; public bool up, wasUp; public double p, timer, shake, hop, seed, r, x, y; public int kind; }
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
            for (int i = 0; i < n; i++) bushes.Add(new Bush { a = freshAnimal(bushes.Select(b => b.a).ToList()), seed = rand(0, 6), kind = i });
            int first = (int)rand(0, 3.99); foreach (var b in bushes) b.kind = (b.kind + first) % 4;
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
        /// <summary>Other hiding places: 1 = a present box, 2 = a tree stump, 3 = a haystack. The animal comes up behind the front edge.</summary>
        static void hide(int kind, double r)
        {
            double lw = Math.max(2.5, r * 0.03); flat(0, r * 1.02, r * 1.3, r * 0.16, "rgba(30,80,30,.2)");
            if (kind == 1)
            {
                box(-r * 1.05, -r * 0.35, r * 2.1, r * 1.35, r * 0.08, "#7f9bff", lw); ctx.fillStyle = "rgba(255,255,255,.35)"; for (int i = 0; i < 5; i++) for (int j = 0; j < 3; j++) flat((-0.82 + i * 0.41) * r, (-0.02 + j * 0.36) * r, r * 0.06, r * 0.06, "rgba(255,255,255,.5)");
                box(-r * 0.17, -r * 0.35, r * 0.34, r * 1.35, 0, "#ff6fa0", lw * 0.7); box(-r * 1.17, -r * 0.62, r * 2.34, r * 0.36, r * 0.08, "#96adff", lw); box(-r * 0.19, -r * 0.62, r * 0.38, r * 0.36, 0, "#ff86b0", lw * 0.7); foreach (var sd in new[] { -1, 1 }) soft(sd * r * 0.24, -r * 0.3, r * 0.24, r * 0.13, "#ff6fa0", lw * 0.8, sd * -0.35); soft(0, -r * 0.3, r * 0.1, r * 0.1, "#ff86b0", lw * 0.8);
            }
            else if (kind == 2)
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.92, -r * 0.45); ctx.bezierCurveTo(-r * 0.82, r * 0.3, -r * 0.95, r * 0.7, -r * 1.3, r); ctx.lineTo(r * 1.3, r); ctx.bezierCurveTo(r * 0.95, r * 0.7, r * 0.82, r * 0.3, r * 0.92, -r * 0.45); ctx.closePath(); ctx.fillStyle = "#a8764b"; ctx.fill(); edge("#a8764b", lw); foreach (var u in new[] { -0.55, -0.2, 0.2, 0.58 }) line("#85582f", lw * 0.9, u * r, -r * 0.1, u * r * 1.05, r * 0.3, u * r * 1.2, r * 0.75);
                soft(0, -r * 0.45, r * 0.95, r * 0.24, "#e8c598", lw); ctx.lineWidth = lw * 0.7; ctx.strokeStyle = "#c79a66"; foreach (var k in new[] { 0.68, 0.38 }) { ctx.beginPath(); ctx.ellipse(0, -r * 0.45, r * 0.95 * k, r * 0.24 * k, 0, 0, Math.PI * 2); ctx.stroke(); } mushroom(-r * 0.98, r * 1.0, r * 0.45); mushroom(r * 1.02, r * 1.03, r * 0.34);
            }
            else
            {
                ctx.beginPath(); ctx.moveTo(-r * 1.2, r); ctx.bezierCurveTo(-r * 1.25, -r * 0.2, -r * 0.7, -r * 0.75, 0, -r * 0.78); ctx.bezierCurveTo(r * 0.7, -r * 0.75, r * 1.25, -r * 0.2, r * 1.2, r); ctx.closePath(); ctx.fillStyle = "#f5cf5e"; ctx.fill(); edge("#f5cf5e", lw);
                for (int i = 0; i < 26; i++) { double u = (i * 0.618 % 1) * 1.9 - 0.95, v = -0.45 + (i * 0.37 % 1) * 1.35; if (Math.abs(u) > 0.62 + v * 0.45) continue; line(i % 2 == 0 ? "#d9a93a" : "#fff0a8", lw * 0.8, u * r, v * r, (u + 0.1) * r, (v + (i % 3 - 1) * 0.12) * r); } line("#c98a58", lw * 1.6, r * 0.98, r * 0.95, r * 0.7, -r * 0.55); foreach (var u in new[] { -0.12, 0.0, 0.12 }) line("#8b95a5", lw, r * (0.7 + u), -r * 0.62, r * (0.66 + u), -r * 0.92); line("#8b95a5", lw, r * 0.57, -r * 0.6, r * 0.83, -r * 0.64);
            }
        }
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
                    ctx.beginPath(); ctx.rect(b.x - r * 2, 0, r * 4, b.y + r * (b.kind == 0 ? 0.1 : b.kind == 1 ? 0 : -0.25)); ctx.clip();
                    critter(b.a.e, b.x, b.y + r * 0.75 - b.p * r * 1.35 - Math.abs(hop), r * 1.85, b.hop > 0 ? 1 : b.p > 0.8 ? 0.45 : 0);
                    ctx.restore();
                }
                double sway = Math.sin(t * 1.5 + b.seed) * 0.02;
                double sh = Math.sin(t * 40) * b.shake * r * 0.08;
                ctx.save(); ctx.translate(b.x + sh, b.y); if (b.kind != 0) { hide(b.kind, r); ctx.restore(); continue; }
                ctx.rotate(sway);
                ctx.fillStyle = "#3f9a4a";
                foreach (var (bx, by, br) in blobs) { ctx.beginPath(); ctx.arc(bx * r, by * r + r * 0.07, br * r, 0, Math.PI * 2); ctx.fill(); }
                ctx.fillStyle = "#58b85c";
                foreach (var (bx, by, br) in blobs) soft(bx * r, by * r, br * r, br * r, "#58b85c", 0);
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
                double r = Math.min(W / (n * 3.1), (bottom - top) * 0.33);
                for (int i = 0; i < n; i++) { var it = items[i]; it.r = r; it.x = W * (i + 0.5) / n; it.y = (top + bottom) / 2 - r * 0.15; }
            }
            else
            {
                double r = Math.min(W * 0.27, (bottom - top) / (n * 2.95));
                for (int i = 0; i < n; i++) { var it = items[i]; it.r = r; it.y = top + (bottom - top) * (i + 0.5) / n - r * 0.2; it.x = W / 2 + (n == 3 ? (i - 1) * W * 0.12 * (i % 2 == 1 ? -1 : 1) : 0); }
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
                double st = it.y + it.r * 1.38; vfill(it.x - it.r * 1.12 * g, st, it.r * 2.24 * g, it.r * 0.2, "#fff2d8", "#e8c58e"); soft(it.x, st, it.r * 1.12 * g, it.r * 0.17 * g, "#fff6e4", 2); flat(it.x, st + it.r * 0.2, it.r * 1.12 * g, it.r * 0.1 * g, "#e8c58e");
                ctx.save(); ctx.translate(it.x + sx, it.y - it.win * it.r * 0.3 + bob); ctx.scale(g * ws, g * ws);
                buddyLimbs(it, bob); drawBuddy(it.k, it.shape, it.r, it.seed); ctx.restore();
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
        /// <summary>Arms that wave after a right answer, and legs down to the stage.</summary>
        static void buddyLimbs(It it, double bob)
        {
            double r = it.r, up = it.win > 0 ? 1 : 0, w = r * 0.13; string c = it.k.dark; ctx.lineCap = "round";
            foreach (var sd in new[] { -1, 1 }) { double a = up > 0 ? -0.95 + Math.sin(t * 14) * 0.3 : 0.5 + Math.sin(t * 2 + it.seed) * 0.08, x0 = sd * r * 0.8, y0 = r * 0.22, x1 = x0 + sd * r * 0.55 * Math.cos(a), y1 = y0 + r * 0.55 * Math.sin(a); line(c, w, x0, y0, x1, y1); flat(x1, y1, r * 0.13, r * 0.13, "#ffffff"); line(c, w, sd * r * 0.3, r * 0.6, sd * r * 0.32, r * 1.28 - bob); soft(sd * r * 0.4, r * 1.3 - bob, r * 0.21, r * 0.12, "#ffffff", Math.max(2, r * 0.03)); }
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
