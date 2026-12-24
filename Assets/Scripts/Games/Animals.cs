using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Zvířátka: four habitats, four animals at a time living in the scene.
    /// First tap: jump, sound, name and a speech bubble. Second tap: a short fact.</summary>
    public sealed class Animals : Game
    {
        sealed class Hab { public string id, icon, n; }
        static readonly Hab[] HABS = { new Hab { id = "farm", icon = "🐄", n = "Na statku" }, new Hab { id = "forest", icon = "🌲", n = "V lese" }, new Hab { id = "zoo", icon = "🦁", n = "V zoo" }, new Hab { id = "water", icon = "🐟", n = "U vody" } };
        sealed class C { public AnimalDef a; public double j, @in, bub, last, seed, s, x, y; }
        sealed class Tab { public Hab h; public int i; public double x, y, r; }
        int hab; List<C> list = new List<C>(); int taps; bool gallery;
        static double tabsTop() => H - 84 - SAFE_B;
        static double horizon() => Math.max(TOP + 60, H * (W > H ? 0.4 : 0.36));

        void layout()
        {
            double top = horizon(), bottom = tabsTop() - 8;
            if (W > H)
            {
                double s = Math.min(W / 5.2, (bottom - top) * 0.76);
                for (int i = 0; i < list.Count; i++) { var c = list[i]; c.s = s; c.x = W * (i + 0.5) / 4; c.y = top + (bottom - top) * (i % 2 == 1 ? 0.52 : 0.42); }
            }
            else
            {
                double s = Math.min(W * 0.34, (bottom - top) / 2 * 0.8);
                for (int i = 0; i < list.Count; i++) { var c = list[i]; c.s = s; c.x = W * (i % 2 == 1 ? 0.72 : 0.28); c.y = top + (bottom - top) * (i < 2 ? 0.28 : 0.74) + (i % 2 == 1 ? s * 0.08 : 0); }
            }
        }
        void newSet()
        {
            var prev = list.Select(c => c.a).ToList();
            var pool = shuffle(ANIMALS.Where(a => a.h == HABS[hab].id));
            var fresh = pool.Where(a => !prev.Contains(a)).ToList();
            var chosen = (fresh.Count >= 4 ? fresh : pool).Take(4);
            list = chosen.Select(a => new C { a = a, j = 0, @in = 0, bub = 0, last = -9, seed = rand(0, 6) }).ToList();
            layout();
        }
        List<Tab> tabs()
        {
            int n = HABS.Length; double cs = Math.min(60, (W - 60) / n), gap = 14, total = n * cs + (n - 1) * gap, x0 = (W - total) / 2;
            return HABS.Select((h, i) => new Tab { h = h, i = i, x = x0 + i * (cs + gap) + cs / 2, y = tabsTop() + 42, r = cs / 2 }).ToList();
        }

        public override void enter(bool demo) { taps = 0; hab = 0; gallery = false; list = new List<C>(); newSet(); }
        public override void resize() => layout();
        public override void update(double dt) { foreach (var c in list) { c.j = Math.max(0, c.j - dt * 1.4); c.@in = Math.min(1, c.@in + dt * 2.5); c.bub = Math.max(0, c.bub - dt * 0.6); } }
        /// <summary>Screenshots: "0" to "3" = a habitat, "all" = every drawn animal in one picture.</summary>
        public override void debug(string arg) { gallery = arg == "all"; if (!gallery) { hab = int.Parse(arg); list = new List<C>(); newSet(); } }
        void drawGallery()
        {
            ctx.fillStyle = "#cfe8c4"; ctx.fillRect(0, 0, W, H); var es = ART_BY_EMOJI.Keys.ToList(); double cw = W / 10, ch = H / 4;
            for (int i = 0; i < es.Count; i++) critter(es[i], cw * (i % 10 + 0.5), ch * (i / 10 + 0.5), Math.min(cw, ch) * 0.8);
        }
        public override void draw()
        {
            if (gallery) { drawGallery(); return; }
            string hid = HABS[hab].id; cachedLayer("scene", "hab|" + hid, () => habitat(hid, horizon())); habitatLife(hid, horizon());
            bool water = HABS[hab].id == "water";
            foreach (var c in list.OrderBy(c => c.y).ToList())
            {
                int i = list.IndexOf(c);
                double g = easeBack(Math.min(1, Math.max(0, c.@in * 1.3 - i * 0.08)));
                double hop = Math.abs(Math.sin(c.j * Math.PI * 3) * c.j * c.s * 0.25);
                double sq = 1 + Math.sin(c.j * Math.PI * 6) * c.j * 0.08;
                double idle = water ? Math.sin(t * 1.6 + c.seed) * c.s * (floats(c.a.e) ? 0.06 : 0.02) : Math.sin(t * 2.2 + c.seed) * c.s * 0.015;
                ctx.save(); ctx.translate(c.x, c.y);
                if (!water)
                {
                    ctx.fillStyle = "rgba(43,35,64,.16)";
                    ctx.beginPath(); ctx.ellipse(0, c.s * 0.58, c.s * 0.36 * (1 - hop / c.s * 0.8), c.s * 0.08, 0, 0, Math.PI * 2); ctx.fill();
                }
                ctx.scale(g, g); ctx.translate(0, -hop + idle);
                ctx.rotate(Math.sin(t * 1.7 + c.seed) * (water ? 0.06 : 0.02)); ctx.scale(sq, 2 - sq);
                critter(c.a.e, 0, 0, c.s * 1.18, Math.min(1, c.j * 2));
                ctx.restore();
            }
            foreach (var c in list) speechBubble(c.bub > 1.2 ? c.a.s : c.a.n, c.x, c.y - c.s * 0.62, Math.max(18, c.s * 0.16), c.bub * 2);
            double tt = tabsTop();
            ctx.fillStyle = "rgba(255,253,247,.92)"; var ts = tabs(); double tw = ts[ts.Count - 1].x - ts[0].x + ts[0].r * 2 + 40; rrect(ctx, (W - tw) / 2, tt + 6, tw, 72, 34); ctx.fill();
            foreach (var tb in tabs())
            {
                bool active = tb.i == hab;
                ctx.beginPath(); ctx.arc(tb.x, tb.y, tb.r * (active ? 1 : 0.86), 0, Math.PI * 2);
                ctx.fillStyle = active ? "#ffe7a3" : "#f1ecf9"; ctx.fill();
                if (active) { ctx.lineWidth = 4; ctx.strokeStyle = "#ff9a1f"; ctx.stroke(); }
                if (tb.i == 1) Scenes.tree(tb.x, tb.y + tb.r * 0.72, tb.r * 0.85); else Toon.face(new[] { "🐄", "", "🦁", "🐟" }[tb.i], tb.x, tb.y, tb.r * 1.5);
            }
        }
        public override void down(double x, double y, int id)
        {
            if (y > tabsTop())
            {
                var tb = tabs().FirstOrDefault(q => Math.abs(x - q.x) < q.r + 7);
                if (tb != null && tb.i != hab) { hab = tb.i; list = new List<C>(); newSet(); tone(660, 0.15, "triangle", 0.15, 990); say(tb.h.n, true); buzz(10); }
                return;
            }
            C best = null; double bd = 1e9;
            foreach (var c in list) { double d = Math.hypot(x - c.x, y - c.y); if (d < c.s * 0.6 && d < bd) { bd = d; best = c; } }
            if (best == null) { burst(x, y, HABS[hab].id == "water" ? "#d8f6ff" : "#ffffff", 6, 110); tone(rand(700, 1100), 0.08, "sine", 0.06, 1300); return; } // the scene answers too
            var cc = best; double n = now() / 1000;
            cc.j = 1; buzz(15); burst(x, y, "#ffffff", 8, 180);
            noteFloat(cc.x + cc.s * 0.35, cc.y - cc.s * 0.3, "#2b2340");
            if (n - cc.last < 4)
            {
                animalSound(cc.a); setTimeout(() => say(cc.a.n + ". " + cc.a.f, true), 400);
                cc.bub = 1.1; cc.last = -9;
            }
            else { animalSay(cc.a); cc.bub = 2.2; cc.last = n; }
            taps++;
            if (taps % 10 == 0) setTimeout(() => { if (current == this) { newSet(); tone(660, 0.15, "triangle", 0.15, 990); } }, 2200);
        }
    }

    /// <summary>Krmení: a hungry animal and two or three foods. Tap the right food and it flies into the animal's mouth.</summary>
    public sealed class Feed : Game
    {
        sealed class F { public string e, n, food, acc; }
        static readonly F[] FEED = {
            new F { e = "🐶", n = "Pejsek", food = "🦴", acc = "kost" }, new F { e = "🐱", n = "Kočička", food = "🥛", acc = "mlíčko" },
            new F { e = "🐰", n = "Králíček", food = "🥕", acc = "mrkvičku" }, new F { e = "🐵", n = "Opička", food = "🍌", acc = "banán" },
            new F { e = "🐭", n = "Myška", food = "🧀", acc = "sýr" }, new F { e = "🐻", n = "Medvěd", food = "🍯", acc = "med" },
            new F { e = "🐔", n = "Slepička", food = "🌽", acc = "kukuřici" }, new F { e = "🐄", n = "Kravička", food = "🌿", acc = "trávu" },
            new F { e = "🐿️", n = "Veverka", food = "🌰", acc = "oříšek" }, new F { e = "🐼", n = "Panda", food = "🎋", acc = "bambus" },
            new F { e = "🐧", n = "Tučňák", food = "🐟", acc = "rybičku" }, new F { e = "🐝", n = "Včelka", food = "🌸", acc = "kytičku" },
        };
        sealed class Food { public string e; public bool ok; public double x, y, s, shake, fly, @in, hx, hy; }
        F cur, prev; List<Food> foods = new List<Food>(); int fed; bool @lock; double chomp, shake, idle;
        double Ax, Ay, As;

        void layout()
        {
            As = Math.min(W * 0.62, H * 0.42); Ax = W / 2; Ay = TOP + As * 0.6;
            int n = foods.Count; if (n == 0) return;
            double fs = Math.min(W / (n * 1.5), H * 0.2), fy = H - SAFE_B - fs * 1.1 - 20;
            for (int i = 0; i < n; i++) { var f = foods[i]; f.s = fs; f.hx = W * (i + 0.5) / n; f.hy = fy; if (f.fly == 0) { f.x = f.hx; f.y = f.hy; } }
        }
        void round()
        {
            do { cur = pick(FEED); } while (cur == prev); prev = cur;
            int n = fed >= 5 ? 3 : 2;
            var others = shuffle(FEED.Where(f => f != cur)).Take(n - 1);
            foods = shuffle(new[] { cur }.Concat(others)).Select(f => new Food { e = f.food, ok = f == cur }).ToList();
            @lock = false; layout();
            setTimeout(() => { if (current == this) say(cur.n + " má hlad. Co papá?", true); }, 500);
        }
        public override void enter(bool demo) { fed = 0; prev = null; round(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            idle = @lock ? 0 : idle + dt; chomp = Math.max(0, chomp - dt * 1.2); shake = Math.max(0, shake - dt * 2);
            foreach (var f in foods)
            {
                f.shake = Math.max(0, f.shake - dt * 2); f.@in = Math.min(1, f.@in + dt * 2.5);
                if (f.fly > 0 && f.fly < 1)
                {
                    f.fly = Math.min(1, f.fly + dt * 1.6);
                    double k = f.fly, tx = Ax, ty = Ay - As * 0.06;
                    f.x = f.hx + (tx - f.hx) * k; f.y = f.hy + (ty - f.hy) * k - Math.sin(k * Math.PI) * H * 0.18;
                    if (f.fly >= 1)
                    {
                        chomp = 1;
                        for (int i = 0; i < 3; i++) tone(160, 0.08, "square", 0.08, 90, i * 0.18);
                        for (int i = 0; i < 6; i++) particles.Add(new Particle { emoji = "❤️", x = Ax + rand(-As * 0.4, As * 0.4), y = Ay, vx = rand(-40, 40), vy = -rand(80, 160), g = 0, life = 1.6, size = rand(22, 34) });
                        say("Mňam! " + cur.n + " papá " + cur.acc + ".", true);
                        fed++; if (fed % 4 == 0) setTimeout(reward, 600);
                        setTimeout(() => { if (current == this) round(); }, 2300);
                    }
                }
            }
        }
        public override void draw()
        {
            cachedLayer("scene", "picnic|" + Ay, () => picnic(W / 2, Ay + As * 0.52 + (H - Ay - As * 0.52) * 0.42, Math.min(W * 0.56, H * 0.95), (H - Ay - As * 0.52) * 0.46)); sunFace(W * (W > H ? 0.34 : 0.55), TOP + 26, Math.min(W, H) * 0.05);
            double munch = chomp > 0 ? 1 + Math.abs(Math.sin(chomp * Math.PI * 5)) * 0.07 : 1, sx = Math.sin(t * 30) * shake * As * 0.05; bool flying = foods.Any(f => f.fly > 0 && f.fly < 1);
            flat(Ax, Ay + As * 0.5, As * 0.36, As * 0.06, "rgba(43,35,64,.16)");
            ctx.save(); ctx.translate(Ax + sx, Ay + As * 0.5 - (chomp > 0 ? Math.abs(Math.sin(chomp * 9)) * As * 0.06 : 0)); ctx.scale(munch, 2 - munch); critter(cur.e, 0, -As * 0.5, As, flying ? 1 : chomp > 0 ? 0.6 : 0); ctx.restore();
            if (!@lock) { double qx = Ax + As * 0.5, qy = Ay - As * 0.34, qr = Math.max(20, As * 0.13) * (1 + Math.sin(t * 3) * 0.04); flat(qx - qr * 1.1, qy + qr * 1.15, qr * 0.2, qr * 0.2, "#fff"); flat(qx - qr * 0.8, qy + qr * 0.85, qr * 0.3, qr * 0.3, "#fff"); flat(qx, qy, qr * 1.15, qr, "#fff"); ctx.font = $"800 {Math.round(qr * 1.4)}px \"Baloo 2\""; ctx.fillStyle = "#ff8a2a"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText("?", qx, qy + 2); }
            foreach (var f in foods)
            {
                if (f.fly >= 1) continue;
                double g = easeBack(f.@in);
                if (f.fly == 0)
                {
                    flat(f.hx, f.hy + f.s * 0.43, f.s * 0.66 * g, f.s * 0.19 * g, "rgba(60,30,60,.16)"); soft(f.hx, f.hy + f.s * 0.38, f.s * 0.64 * g, f.s * 0.19 * g, "#ffffff", 2.5); flat(f.hx, f.hy + f.s * 0.37, f.s * 0.44 * g, f.s * 0.115 * g, "#dfeef9");
                }
                double shx = Math.sin(t * 35) * f.shake * f.s * 0.1;
                ctx.save(); ctx.translate(f.x + shx, f.y + (f.fly > 0 ? 0 : f.ok && idle > 6 ? -Math.abs(Math.sin(t * 4)) * f.s * 0.22 : Math.sin(t * 2.4 + f.hx) * 3)); ctx.scale(g * (1 - f.fly * 0.4), g * (1 - f.fly * 0.4));
                foodArt(f.e, 0, -f.s * 0.12, f.s * 1.12); ctx.restore();
            }
        }
        public override void down(double x, double y, int id)
        {
            if (hitR(x, y, Ax, Ay, As * 0.5)) { if (!@lock) { say(cur.n + " má hlad. Co papá?", true); animalSound(ANIMALS.FirstOrDefault(a => a.e == cur.e) ?? ANIMALS[0]); } return; }
            if (@lock) return; idle = 0;
            var f = foods.FirstOrDefault(q => q.fly == 0 && hitR(x, y, q.hx, q.hy, q.s * 0.75));
            if (f == null) return;
            buzz(15);
            if (f.ok) { @lock = true; f.fly = 0.001; tone(520, 0.3, "sine", 0.15, 900); }
            else { f.shake = 1; shake = 1; softNo(); say("Ne, to nepapá.", true); }
        }
    }
}
