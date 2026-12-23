using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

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
            double s = Math.min((W - 32) / k * 0.8, H * 0.26, 210); 
            for (int i = 0; i < k; i++) { var sl = slots[i]; sl.s = s; sl.x = W * (i + 0.5) / k; sl.y = TOP + s * 0.68 + (W > H ? 50 : 74); }
            if (hero != null)
            {
                hero.s = s * 1.12; hero.hx = W / 2; hero.hy = Math.min(H - SAFE_B - 74 - hero.s * 0.5, slots[0].y + s * 0.7 + (H - slots[0].y - s * 0.7) * 0.45);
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
            double fl = hero != null ? hero.hy + hero.s * 0.1 : H * 0.7; cachedLayer("scene", "shadows|" + fl, () => { playroom(fl, "#e4dcff"); if (hero != null) rug(W / 2, hero.hy + hero.s * 0.5, hero.s * 1.15, hero.s * 0.24); });
            foreach (var sl in slots)
            {
                double sx = Math.sin(t * 35) * sl.shake * 8;
                double q = sl.s * 0.56; line("#b98a5a", 3, sl.x + sx - q * 0.4, sl.y - q, sl.x + sx, sl.y - q * 1.22, sl.x + sx + q * 0.4, sl.y - q); flat(sl.x + sx, sl.y - q * 1.22, 5, 5, "#8f6038"); box(sl.x - q - 9 + sx, sl.y - q - 5, q * 2 + 18, q * 2 + 18, 18, "rgba(70,50,110,.16)"); box(sl.x - q - 9 + sx, sl.y - q - 9, q * 2 + 18, q * 2 + 18, 18, "#e8b777", 3); box(sl.x - q + sx, sl.y - q, q * 2, q * 2, 11, sl.done ? "#fff0b8" : "#fffaf0", 2);
                rrect(ctx, sl.x - q + sx, sl.y - q, q * 2, q * 2, 11);
                if (sl.glow > 0) { ctx.lineWidth = 5; ctx.strokeStyle = $"rgba(255,194,26,{sl.glow})"; ctx.stroke(); }
                if (!sl.done) { var si = artSilhouette(sl.a.e, sl.s * 0.92); ctx.drawImage(si, sl.x - si.d / 2 + sx, sl.y - si.d / 2, si.d, si.d); }
            }
            if (hero != null)
            {
                double g = easeBack(hero.@in), lift = drag != null ? 1.12 : 1;
                if (drag == null && hero.fly == null && !@lock)
                {
                    ctx.beginPath(); ctx.ellipse(hero.x, hero.y + hero.s * 0.5, hero.s * (0.4 + 0.03 * Math.sin(t * 4)), hero.s * 0.07, 0, 0, Math.PI * 2);
                    ctx.fillStyle = "rgba(70,40,60,.2)"; ctx.fill();
                }
                ctx.save(); ctx.translate(hero.x, hero.y + (drag != null || @lock ? 0 : -Math.abs(Math.sin(t * 2.5)) * 4)); ctx.scale(g * lift, g * lift);
                critter(hero.a.e, 0, 0, @lock ? hero.s * 0.92 / 1.12 : hero.s, @lock ? 1 : drag != null ? 0.5 : 0); ctx.restore();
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
        sealed class Piece { public int r, c; public double x, y, s, snap; public bool placed; }
        sealed class Drag { public Piece p; public int id; public double dx, dy; }
        AnimalDef a, prev; Layer img; int n = 2; List<Piece> pieces = new List<Piece>(); double bx, by, bs, tx, ty, tw, th; int wins; Drag drag; bool done; double glow;

        bool stale; // the picture is painted in the drawing phase, where the animals' cached art can be made too
        void makeImage()
        {
            const int P = 600; stale = false;
            if (img == null) img = new Layer(P, P);
            var x = img.x; x.ResetState(); x.clearRect(0, 0, P, P);
            var main = ctx; double w0 = W, h0 = H; ctx = x; W = H = P;
            try { habitat(a.h, P * 0.4); if (a.h != "water") cloud(P * 0.2, P * 0.13, P * 0.06); flat(P / 2.0, P * 0.86, P * 0.24, P * 0.035, "rgba(30,50,40,.2)"); critter(a.e, P / 2.0, P * 0.52, P * 0.72, 0.4); }
            finally { ctx = main; W = w0; H = h0; }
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
            double ps = bs / n; int cols = (int)Math.max(1, Math.floor(tw / (ps * 1.02))), rows = (int)Math.max(1, Math.ceil(pieces.Count / (double)cols));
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
            stale = true;
            pieces = new List<Piece>();
            for (int r = 0; r < n; r++) for (int c = 0; c < n; c++) pieces.Add(new Piece { r = r, c = c });
            done = false; drag = null; glow = 0;
            layout(); scatter();
            setTimeout(() => { if (current == this) say("Poskládej obrázek!", true); }, 400);
        }
        /// <summary>The outline of a jigsaw piece around its middle; neighbours get matching knobs, the border stays straight.</summary>
        void jig(int r, int c, double s)
        {
            double h = s / 2; int knob(int a, int b, int k) => (a * 7 + b * 5 + k * 3 + a * b) % 2 == 0 ? 1 : -1;
            void side(double x0, double y0, double x1, double y1, int sg)
            {
                if (sg == 0) { ctx.lineTo(x1, y1); return; } double ux = x1 - x0, uy = y1 - y0, nx = uy * sg, ny = -ux * sg; double X(double u, double v) => x0 + ux * u + nx * v; double Y(double u, double v) => y0 + uy * u + ny * v;
                ctx.lineTo(X(0.4, 0), Y(0.4, 0)); ctx.bezierCurveTo(X(0.47, 0.06), Y(0.47, 0.06), X(0.3, 0.22), Y(0.3, 0.22), X(0.5, 0.22), Y(0.5, 0.22)); ctx.bezierCurveTo(X(0.7, 0.22), Y(0.7, 0.22), X(0.53, 0.06), Y(0.53, 0.06), X(0.6, 0), Y(0.6, 0)); ctx.lineTo(x1, y1);
            }
            ctx.beginPath(); ctx.moveTo(-h, -h); side(-h, -h, h, -h, r == 0 ? 0 : -knob(r - 1, c, 1)); side(h, -h, h, h, c == n - 1 ? 0 : knob(r, c, 0)); side(h, h, -h, h, r == n - 1 ? 0 : knob(r, c, 1)); side(-h, h, -h, -h, c == 0 ? 0 : -knob(r, c - 1, 0)); ctx.closePath();
        }
        /// <summary>Screenshots: "2" or "3" = pieces per side, "d" = the finished picture.</summary>
        public override void debug(string arg) { if (arg == "3") wins = 2; newPuzzle(); if (arg == "d") { done = true; foreach (var p in pieces) p.placed = true; } else { pieces[0].placed = true; layout(); } }
        public override void enter(bool demo) { wins = 0; prev = null; newPuzzle(); }
        public override void resize() { layout(); scatter(); }
        public override void update(double dt) { glow = Math.max(0, glow - dt * 0.5); foreach (var p in pieces) p.snap = Math.max(0, p.snap - dt * 3); }
        public override void draw()
        {
            cachedLayer("scene", "puzzle", () => tabletop("#d9a870")); if (stale) makeImage();
            double P = img.width, src = P / n;
            ctx.fillStyle = "rgba(43,35,64,.12)"; rrect(ctx, bx - 8, by - 2, bs + 16, bs + 16, 22); ctx.fill();
            box(bx - 14, by - 14, bs + 28, bs + 28, 20, "#f3cf97", 3); ctx.fillStyle = "#fffaf0"; ctx.fillRect(bx - 2, by - 2, bs + 4, bs + 4);
            ctx.globalAlpha = done ? 1 : 0.24; ctx.drawImage(img, bx, by, bs, bs); ctx.globalAlpha = 1;
            if (!done)
            {
                ctx.strokeStyle = "rgba(90,60,40,.28)"; ctx.lineWidth = 2.5; ctx.setLineDash(new double[] { 7, 7 }); foreach (var p in pieces) if (!p.placed) { ctx.save(); ctx.translate(bx + (p.c + 0.5) * p.s, by + (p.r + 0.5) * p.s); jig(p.r, p.c, p.s); ctx.stroke(); ctx.restore(); } ctx.setLineDash(new double[0]);
            }
            if (glow > 0) { ctx.lineWidth = 8; ctx.strokeStyle = $"rgba(255,194,26,{glow})"; rrect(ctx, bx - 8, by - 8, bs + 16, bs + 16, 22); ctx.stroke(); }
            if (done) return;
            foreach (var p in pieces.Where(q => q.placed).Concat(pieces.Where(q => !q.placed)).ToList())
            {
                bool lifted = drag != null && drag.p == p; double sc = lifted ? 1.06 : 1 + p.snap * 0.06;
                ctx.save(); ctx.translate(p.x + p.s / 2, p.y + p.s / 2); ctx.scale(sc, sc);
                if (!p.placed) { ctx.save(); ctx.translate(3, lifted ? 11 : 5); jig(p.r, p.c, p.s); ctx.fillStyle = "rgba(70,35,10,.28)"; ctx.fill(); ctx.restore(); }
                // the picture reaches a little over the square, for the knobs
                double m = 0.27, c0 = Math.max(0, p.c - m), r0 = Math.max(0, p.r - m), c1 = Math.min(n, p.c + 1 + m), r1 = Math.min(n, p.r + 1 + m); ctx.save(); jig(p.r, p.c, p.s); ctx.clip(); ctx.drawImage(img, c0 * src, r0 * src, (c1 - c0) * src, (r1 - r0) * src, (c0 - p.c - 0.5) * p.s, (r0 - p.r - 0.5) * p.s, (c1 - c0) * p.s, (r1 - r0) * p.s); ctx.restore();
                jig(p.r, p.c, p.s); ctx.lineJoin = "round"; ctx.strokeStyle = p.placed ? "rgba(255,255,255,.45)" : "#ffffff"; ctx.lineWidth = p.placed ? 2 : 4; ctx.stroke();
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
