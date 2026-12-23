using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Stíny: drag the animal onto its own shadow (or tap the right shadow). 2 shadows, then 3, then 4.</summary>
    public sealed class Shadows : Game
    {
        sealed class Slot { public AnimalDef a; public double s, x, y, shake, glow; public bool done; }
        sealed class FlyTo { public double k, sx, sy, tx, ty; public Slot slot; }
        sealed class Hero { public AnimalDef a; public double x, y, hx, hy, s, @in; public FlyTo fly; }
        sealed class Drag { public int id; public double dx, dy; }
        List<Slot> slots = new List<Slot>(); Hero hero; int wins, stars; double pop; bool @lock; Drag drag;

        void layout()
        {
            int k = slots.Count; if (k == 0) return;
            double s = Math.min((W - 32) / k * 0.82, H * 0.2, 150);
            for (int i = 0; i < k; i++) { var sl = slots[i]; sl.s = s; sl.x = W * (i + 0.5) / k; sl.y = TOP + s * 0.7; }
            if (hero != null)
            {
                hero.s = s * 1.1; hero.hx = W / 2; hero.hy = Math.min(H - SAFE_B - 90 - hero.s * 0.5, TOP + s * 1.4 + (H - TOP - s * 1.4) * 0.5);
                if (drag == null && hero.fly == null) { hero.x = hero.hx; hero.y = hero.hy; }
            }
        }
        void round()
        {
            int k = wins >= 6 ? 4 : wins >= 2 ? 3 : 2;
            var pool = shuffle(LAND).Take(k).ToList();
            slots = pool.Select(a => new Slot { a = a }).ToList();
            var target = pick(pool);
            hero = new Hero { a = target };
            @lock = false; drag = null; layout();
            setTimeout(() => { if (current == this) say(target.n + ". Kde je můj stín?", true); }, 500);
        }
        void success(Slot sl)
        {
            @lock = true; sl.done = true; sl.glow = 1; hero.x = sl.x; hero.y = sl.y; wins++; stars++; pop = 1;
            animalSay(hero.a); burst(sl.x, sl.y, "#ffc21a", 26, 300); fanfare();
            if (stars >= 5) { balloonParty(); reward(); setTimeout(() => say("Výborně!", true), 1200); setTimeout(() => { if (current == this) { stars = 0; round(); } }, 3600); }
            else setTimeout(() => { if (current == this) round(); }, 2300);
        }
        static void wrong(Slot sl) { sl.shake = 1; softNo(); say("To není můj stín.", true); }
        public override void enter(bool demo) { wins = 0; stars = 0; round(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            pop = Math.max(0, pop - dt * 2);
            foreach (var sl in slots) { sl.shake = Math.max(0, sl.shake - dt * 2.5); sl.glow = Math.max(0, sl.glow - dt * 0.6); }
            if (hero == null) return;
            hero.@in = Math.min(1, hero.@in + dt * 2);
            if (hero.fly != null)
            {
                var f = hero.fly; f.k = Math.min(1, f.k + dt * 2.5);
                hero.x = f.sx + (f.tx - f.sx) * f.k; hero.y = f.sy + (f.ty - f.sy) * f.k - Math.sin(f.k * Math.PI) * 60;
                if (f.k >= 1) { hero.fly = null; if (f.slot != null) success(f.slot); }
            }
        }
        public override void draw()
        {
            drawSky();
            foreach (var sl in slots)
            {
                double sx = Math.sin(t * 35) * sl.shake * 8;
                ctx.fillStyle = sl.done ? "rgba(255,244,201,.9)" : "rgba(255,253,247,.6)";
                rrect(ctx, sl.x - sl.s * 0.55 + sx, sl.y - sl.s * 0.55, sl.s * 1.1, sl.s * 1.1, sl.s * 0.2); ctx.fill();
                if (sl.glow > 0) { ctx.lineWidth = 5; ctx.strokeStyle = $"rgba(255,194,26,{sl.glow})"; ctx.stroke(); }
                if (!sl.done) { var si = artSilhouette(sl.a.e, sl.s * 0.92); ctx.drawImage(si, sl.x - si.d / 2 + sx, sl.y - si.d / 2, si.d, si.d); }
            }
            if (hero != null)
            {
                double g = easeBack(hero.@in), lift = drag != null ? 1.12 : 1;
                if (drag == null && hero.fly == null && !@lock)
                {
                    ctx.beginPath(); ctx.arc(hero.x, hero.y, hero.s * (0.62 + 0.04 * Math.sin(t * 4)), 0, Math.PI * 2);
                    ctx.fillStyle = "rgba(255,255,255,.45)"; ctx.fill();
                }
                ctx.save(); ctx.translate(hero.x, hero.y + (drag != null || @lock ? 0 : Math.sin(t * 2.5) * 4)); ctx.scale(g * lift, g * lift);
                animalArt(hero.a.e, 0, 0, hero.s * 0.95 * (@lock ? 0.9 : 1)); ctx.restore();
            }
            drawStarMeter(stars, pop);
        }
        public override void down(double x, double y, int id)
        {
            if (@lock || hero == null || hero.fly != null) return;
            if (hitR(x, y, hero.x, hero.y, hero.s * 0.6)) { drag = new Drag { id = id, dx = hero.x - x, dy = hero.y - y }; tone(600, 0.08, "sine", 0.1, 800); buzz(8); return; }
            var sl = slots.FirstOrDefault(q => Math.abs(x - q.x) < q.s * 0.55 && Math.abs(y - q.y) < q.s * 0.55);
            if (sl == null) return;
            if (sl.a == hero.a) hero.fly = new FlyTo { k = 0, sx = hero.x, sy = hero.y, tx = sl.x, ty = sl.y, slot = sl };
            else wrong(sl);
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { hero.x = x + drag.dx; hero.y = y + drag.dy; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            drag = null;
            var sl = slots.FirstOrDefault(q => Math.hypot(hero.x - q.x, hero.y - q.y) < q.s * 0.6);
            if (sl != null && sl.a == hero.a) { success(sl); return; }
            if (sl != null) wrong(sl);
            hero.fly = new FlyTo { k = 0, sx = hero.x, sy = hero.y, tx = hero.hx, ty = hero.hy };
        }
    }

    /// <summary>Skládačka: drag picture pieces onto the board. 2×2 at first, then 3×3.</summary>
    public sealed class Puzzle : Game
    {
        static readonly string[] BGS = { "#ffe3df", "#fff1c9", "#dcf5d6", "#dfeaff", "#f0e3ff", "#ffe1ef" };
        sealed class Piece { public int r, c; public double x, y, s, snap; public bool placed; }
        sealed class Drag { public Piece p; public int id; public double dx, dy; }
        AnimalDef a, prev; Layer img; int n = 2; List<Piece> pieces = new List<Piece>(); double bx, by, bs, tx, ty, tw, th; int wins; Drag drag; bool done; double glow;

        void makeImage()
        {
            const int P = 600;
            if (img == null) img = new Layer(P, P);
            var x = img.x; x.ResetState(); x.clearRect(0, 0, P, P);
            x.fillStyle = pick(BGS); x.fillRect(0, 0, P, P);
            x.fillStyle = "rgba(255,255,255,.55)"; x.beginPath(); x.arc(P * 0.78, P * 0.2, P * 0.12, 0, Math.PI * 2); x.fill();
            x.fillStyle = a.h == "water" ? "#7fd0f5" : a.h == "zoo" ? "#f2cf74" : "#9ee08a";
            x.beginPath(); x.ellipse(P / 2.0, P * 1.02, P * 0.8, P * 0.32, 0, 0, Math.PI * 2); x.fill();
            var main = ctx; ctx = x; try { animalArt(a.e, P / 2.0, P * 0.52, P * 0.72); } finally { ctx = main; }
        }
        void layout()
        {
            bool land = W > H;
            if (land)
            {
                double B = Math.min(H - TOP - 20 - SAFE_B, W * 0.44);
                bx = W * 0.27 - B / 2; by = TOP + (H - TOP - SAFE_B - B) / 2 - 6; bs = B;
                tx = W * 0.52; ty = TOP; tw = W * 0.48 - 16; th = H - TOP - 16 - SAFE_B;
            }
            else
            {
                double B = Math.min(W - 48, (H - TOP) * 0.47);
                bx = (W - B) / 2; by = TOP + 4; bs = B;
                tx = 16; ty = by + B + 22; tw = W - 32; th = H - (by + B + 22) - 16 - SAFE_B;
            }
            double ps = bs / n;
            foreach (var p in pieces) { p.s = ps; if (p.placed) { p.x = bx + p.c * ps; p.y = by + p.r * ps; } }
        }
        void scatter()
        {
            double ps = bs / n; int cols = (int)Math.max(1, Math.floor(tw / (ps * 1.05))), rows = (int)Math.max(1, Math.ceil(pieces.Count / (double)cols));
            double cw = tw / cols, ch = th / rows;
            var cells = shuffle(Enumerable.Range(0, System.Math.Max(cols * rows, pieces.Count))).ToList();
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i]; if (p.placed) continue;
                int ci = cells[i]; double cx = tx + (ci % cols) * cw + cw / 2, cy = ty + (ci / cols) * ch + ch / 2;
                p.x = Math.max(4, Math.min(W - ps - 4, cx - ps / 2 + rand(-8, 8)));
                p.y = Math.max(TOP, Math.min(H - ps - 4, cy - ps / 2 + rand(-8, 8)));
            }
        }
        void newPuzzle()
        {
            n = wins >= 2 ? 3 : 2;
            do { a = pick(ANIMALS); } while (a == prev); prev = a;
            makeImage();
            pieces = new List<Piece>();
            for (int r = 0; r < n; r++) for (int c = 0; c < n; c++) pieces.Add(new Piece { r = r, c = c });
            done = false; drag = null; glow = 0;
            layout(); scatter();
            setTimeout(() => { if (current == this) say("Poskládej obrázek!", true); }, 400);
        }
        public override void enter(bool demo) { wins = 0; prev = null; newPuzzle(); }
        public override void resize() { layout(); scatter(); }
        public override void update(double dt) { glow = Math.max(0, glow - dt * 0.5); foreach (var p in pieces) p.snap = Math.max(0, p.snap - dt * 3); }
        public override void draw()
        {
            ctx.fillStyle = "#fff6e5"; ctx.fillRect(0, 0, W, H);
            ctx.fillStyle = "#f2e2c4"; for (double x = 0; x < W; x += 36) ctx.fillRect(x, 0, 2, H);
            double P = img.width, src = P / n;
            ctx.fillStyle = "rgba(43,35,64,.12)"; rrect(ctx, bx - 8, by - 2, bs + 16, bs + 16, 22); ctx.fill();
            ctx.fillStyle = "#ffffff"; rrect(ctx, bx - 8, by - 8, bs + 16, bs + 16, 22); ctx.fill();
            ctx.globalAlpha = done ? 1 : 0.18; ctx.drawImage(img, bx, by, bs, bs); ctx.globalAlpha = 1;
            if (!done)
            {
                ctx.strokeStyle = "rgba(43,35,64,.15)"; ctx.lineWidth = 2;
                for (int i = 1; i < n; i++) { ctx.beginPath(); ctx.moveTo(bx + i * bs / n, by); ctx.lineTo(bx + i * bs / n, by + bs); ctx.moveTo(bx, by + i * bs / n); ctx.lineTo(bx + bs, by + i * bs / n); ctx.stroke(); }
            }
            if (glow > 0) { ctx.lineWidth = 8; ctx.strokeStyle = $"rgba(255,194,26,{glow})"; rrect(ctx, bx - 8, by - 8, bs + 16, bs + 16, 22); ctx.stroke(); }
            if (done) return;
            foreach (var p in pieces.Where(q => q.placed).Concat(pieces.Where(q => !q.placed)).ToList())
            {
                bool lifted = drag != null && drag.p == p; double sc = lifted ? 1.06 : 1 + p.snap * 0.06;
                ctx.save(); ctx.translate(p.x + p.s / 2, p.y + p.s / 2); ctx.scale(sc, sc);
                if (!p.placed) { ctx.fillStyle = "rgba(43,35,64,.2)"; ctx.fillRect(-p.s / 2 + 3, -p.s / 2 + (lifted ? 10 : 5), p.s, p.s); }
                ctx.drawImage(img, p.c * src, p.r * src, src, src, -p.s / 2, -p.s / 2, p.s, p.s);
                if (!p.placed) { ctx.strokeStyle = "#ffffff"; ctx.lineWidth = 4; ctx.strokeRect(-p.s / 2, -p.s / 2, p.s, p.s); }
                ctx.restore();
            }
        }
        public override void down(double x, double y, int id)
        {
            if (done) { animalSay(a); return; }
            for (int i = pieces.Count - 1; i >= 0; i--)
            {
                var p = pieces[i];
                if (p.placed || x < p.x || x > p.x + p.s || y < p.y || y > p.y + p.s) continue;
                pieces.RemoveAt(i); pieces.Add(p);
                drag = new Drag { p = p, id = id, dx = p.x - x, dy = p.y - y };
                tone(600, 0.06, "sine", 0.08, 750); buzz(8);
                return;
            }
        }
        public override void move(double x, double y, int id)
        {
            if (drag == null || drag.id != id) return;
            drag.p.x = Math.max(-drag.p.s * 0.3, Math.min(W - drag.p.s * 0.7, x + drag.dx));
            drag.p.y = Math.max(0, Math.min(H - drag.p.s * 0.5, y + drag.dy));
        }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var p = drag.p; drag = null;
            double ttx = bx + p.c * p.s, tty = by + p.r * p.s;
            if (Math.hypot(p.x - ttx, p.y - tty) < p.s * 0.4)
            {
                p.placed = true; p.x = ttx; p.y = tty; p.snap = 1;
                tone(880, 0.1, "triangle", 0.16); tone(1320, 0.14, "sine", 0.08, 0, 0.05);
                burst(ttx + p.s / 2, tty + p.s / 2, "#ffffff", 10, 180); buzz(15);
                if (pieces.All(q => q.placed))
                {
                    done = true; glow = 1; wins++;
                    setTimeout(() => { fanfare(); confetti(5); reward(); animalSay(a, "Hurá! "); }, 300);
                    setTimeout(() => { if (current == this) newPuzzle(); }, 3600);
                }
            }
            else tone(330, 0.1, "sine", 0.06, 300);
        }
    }
}
