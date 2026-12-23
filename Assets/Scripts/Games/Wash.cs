using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Myčka: a muddy car with an animal at the wheel rolls into a car wash. Sponge on foam, rinse it off, polish until
    /// it sparkles, then it honks and drives away. Nothing can go wrong; the brushes, soap bubbles and rubber duck are toys to tap.</summary>
    public sealed class Wash : Game
    {
        const double TAU = Math.PI * 2;
        static readonly string[] COLORS = { "#d7263d", "#1f5fbf", "#f2b705", "#2f8f4e", "#e8662a", "#8a4fd0", "#f178a8", "#23a6b8" };
        static readonly string[] KINDS_ = { "hatch", "sedan", "suv", "sport" };
        static readonly string[] DRIVERS = { "🐶", "🐱", "🐻", "🐰", "🐵", "🐼", "🐷", "🦊", "🐸" };
        static readonly string[] TOOLS = { "🧽", "🚿", "✨" };
        static readonly string[] FOAM = { "#ffffff", "#ffffff", "#ffe3f1", "#e0f2ff", "#eee6ff" };
        static readonly double[] NEED = { 0.72, 0.82, 0.68 };

        sealed class Car { public double cx, cy, w, h, floor; public Path2D path; }
        sealed class Ptr { public double x, y; public int id; }
        internal sealed class Bub { public double x, y, r, vy, seed; }
        sealed class Glint { public double x, y, s, seed; }

        Car car; string color, kind, driver; bool police; int step; LayerRef dirt, foam; Cover cov; Ptr ptr;
        string phase = "enter"; double k, shine, lastSnd, wheel, idle, hop, thanks, duckHop, duckSay, bubT;
        readonly double[] spin = new double[2], spinV = new double[2];
        readonly List<Bub> bubs = new List<Bub>(); readonly List<Glint> glints = new List<Glint>();

        // ---------- set-up ----------
        void setup(bool newCar)
        {
            if (newCar || color == null)
            {
                string oc = color, ok = kind, od = driver;
                color = pick(COLORS.Where(c => c != oc).ToList()); kind = pick(KINDS_.Where(c => c != ok).ToList()); driver = pick(DRIVERS.Where(c => c != od).ToList());
                police = Math.random() < 0.12; if (police) { kind = "sedan"; color = "#f4f6f8"; }
            }
            double w = Math.min(W * 0.86, (H - TOP - 160 - SAFE_B) * 1.7, 560), h = w * 0.5, cy = TOP + 40 + (H - TOP - 150 - SAFE_B) * 0.5;
            car = new Car { cx = W / 2, cy = cy, w = w, h = h, floor = cy + h * 0.5 };
            car.path = carBodyPath(kind, car.cx, car.floor, w);
            dirt = makeLayer(dirt); foam = makeLayer(foam); glints.Clear();
            paintDirt(); step = 0; newCover();
        }
        void newCover() { idle = 0; cov = makeCover(car.cx - car.w / 2, car.cy - car.h * 0.5, car.w, car.h * 0.92, (x, y) => pctx.isPointInPath(car.path, x, y), 14); }

        /// <summary>Dust all over, mud splats with drips, paw prints and a few stuck leaves.</summary>
        void paintDirt()
        {
            double w = car.w, h = car.h; var x = dirt.x;
            x.save(); x.clip(car.path);
            x.fillStyle = "rgba(150,116,78,.3)"; x.fillRect(car.cx - w, car.floor - w, w * 2, w);
            for (int i = 0; i < 15; i++)
            {
                double u = -0.46 + 0.92 * ((i * 0.618 + 0.1) % 1) + rand(-0.03, 0.03);
                splat(x, car.cx + u * w, car.floor - rand(0.09, 0.42) * w, h * rand(0.06, 0.13), pick(new[] { "#7a5230", "#8c603a", "#684628" }));
            }
            // paw prints of whoever climbed on the bonnet
            x.fillStyle = "rgba(84,56,32,.9)";
            for (int i = 0; i < 3; i++)
            {
                double px = car.cx + w * (0.27 + i * 0.065), py = car.floor - w * (-carShape(kind).hoodY - 0.045 - (i % 2) * 0.035), r = w * 0.011;
                x.beginPath(); x.ellipse(px, py, r * 1.2, r, 0, 0, TAU); x.fill();
                for (int j = -1; j <= 1; j++) { x.beginPath(); x.arc(px + j * r * 1.1, py - r * (j == 0 ? 1.9 : 1.5), r * 0.55, 0, TAU); x.fill(); }
            }
            for (int i = 0; i < 4; i++)
            {
                double lx = car.cx + rand(-0.4, 0.35) * w, ly = car.floor - rand(0.14, 0.36) * w, s = h * 0.075;
                x.save(); x.translate(lx, ly); x.rotate(rand(0, TAU));
                x.beginPath(); x.moveTo(-s, 0); x.quadraticCurveTo(0, -s * 0.9, s, 0); x.quadraticCurveTo(0, s * 0.9, -s, 0); x.closePath();
                x.fillStyle = pick(new[] { "#e08a2c", "#c9562b", "#7fae3a", "#e3b23c" }); x.fill();
                x.strokeStyle = "rgba(70,40,15,.55)"; x.lineWidth = Math.max(1, s * 0.09); x.beginPath(); x.moveTo(-s * 1.3, 0); x.lineTo(s * 0.8, 0); x.stroke();
                x.restore();
            }
            x.restore();
        }
        internal static void splat(Ctx x, double cx, double cy, double r, string col)
        {
            // drips first, so the blob sits on top of them
            x.strokeStyle = col; x.lineCap = "round";
            for (int i = 0; i < 2; i++) { double dx = rand(-0.6, 0.6) * r; x.lineWidth = r * rand(0.16, 0.3); x.beginPath(); x.moveTo(cx + dx, cy); x.lineTo(cx + dx, cy + r * rand(1.2, 1.9)); x.stroke(); }
            int n = 11; var px = new double[n]; var py = new double[n];
            for (int i = 0; i < n; i++) { double a = i * TAU / n, q = r * (i % 2 == 0 ? rand(1.0, 1.35) : rand(0.7, 0.9)); px[i] = cx + Math.cos(a) * q * 1.12; py[i] = cy + Math.sin(a) * q; }
            void blob(double s, double oy)
            {
                double X(int i) => cx + (px[i % n] - cx) * s; double Y(int i) => cy + oy + (py[i % n] - cy) * s;
                x.beginPath(); x.moveTo((X(0) + X(n - 1)) / 2, (Y(0) + Y(n - 1)) / 2);
                for (int i = 0; i < n; i++) x.quadraticCurveTo(X(i), Y(i), (X(i) + X(i + 1)) / 2, (Y(i) + Y(i + 1)) / 2);
                x.closePath(); x.fill();
            }
            x.fillStyle = shade(col, -0.3); blob(1, r * 0.1);
            x.fillStyle = col; blob(0.96, 0);
            x.fillStyle = shade(col, 0.16); blob(0.5, -r * 0.18);
            x.fillStyle = col;
            for (int i = 0; i < 4; i++) { double a = rand(0, TAU), q = r * rand(1.45, 1.9); x.beginPath(); x.arc(cx + Math.cos(a) * q, cy + Math.sin(a) * q, r * rand(0.08, 0.17), 0, TAU); x.fill(); }
        }

        // ---------- washing ----------
        /// <summary>Two soap bubbles of foam around (x, y).</summary>
        internal static void lather(Ctx f, double x, double y, double R)
        {
            for (int i = 0; i < 2; i++)
            {
                double bx = x + rand(-R * 0.6, R * 0.6), by = y + rand(-R * 0.6, R * 0.6), r = rand(R * 0.32, R * 0.72);
                f.beginPath(); f.arc(bx, by, r, 0, TAU); f.fillStyle = pick(FOAM); f.fill(); f.strokeStyle = "rgba(150,185,225,.75)"; f.lineWidth = 1.5; f.stroke();
                f.beginPath(); f.arc(bx, by, r * 0.68, Math.PI * 1.05, Math.PI * 1.5); f.strokeStyle = "rgba(255,255,255,.95)"; f.lineWidth = Math.max(1.5, r * 0.16); f.lineCap = "round"; f.stroke();
            }
        }
        /// <summary>Points along a finger move, at most gap apart (the start is left out: it was rubbed before).</summary>
        internal static List<(double x, double y)> along(double x0, double y0, double x1, double y1, double gap)
        {
            int n = (int)Math.max(1, Math.ceil(Math.hypot(x1 - x0, y1 - y0) / Math.max(8, gap))); var l = new List<(double, double)>(n);
            for (int i = 1; i <= n; i++) l.Add((x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n));
            return l;
        }
        internal static void dabs(Ctx x, List<(double x, double y)> pts, double r) { x.beginPath(); foreach (var p in pts) { x.moveTo(p.x + r, p.y); x.arc(p.x, p.y, r, 0, TAU); } x.fill(); }
        /// <summary>Wipe a whole finger move off a layer at once: switching between the big layers for every dab is slow on phones.</summary>
        internal static void erase(Ctx x, List<(double x, double y)> pts, double r) { x.save(); x.globalCompositeOperation = "destination-out"; dabs(x, pts, r); x.restore(); }

        double brushR => car.w * 0.085;
        void stroke(List<(double x, double y)> pts)
        {
            double R = brushR; int at = step;
            if (step == 0) { var f = foam.x; f.save(); f.clip(car.path); foreach (var p in pts) if (pctx.isPointInPath(car.path, p.x, p.y)) lather(f, p.x, p.y, R); f.restore(); }
            else if (step == 1) { erase(foam.x, pts, R * 1.25); erase(dirt.x, pts, R * 1.25); }
            foreach (var p in pts) if (step == at) rub(p.x, p.y);
        }
        void rub(double x, double y)
        {
            double R = brushR, n = now(); idle = 0;
            if (step == 0)
            {
                if (!pctx.isPointInPath(car.path, x, y)) return;
                cov.mark(x, y, R * 1.3);
                if (n - lastSnd > 90) { lastSnd = n; tone(rand(300, 480), 0.08, "sine", 0.08, rand(650, 900)); }
                if (Math.random() < 0.07 && bubs.Count < 9) bubs.Add(new Bub { x = x, y = y, r = rand(9, 22), vy = rand(28, 60), seed = rand(0, 9) });
            }
            else if (step == 1)
            {
                cov.mark(x, y, R * 1.3);
                for (int i = 0; i < 2; i++) particles.Add(new Particle { x = x + rand(-R * 0.6, R * 0.6), y = y + rand(-R * 0.3, R * 0.3), vx = rand(-90, 90), vy = rand(-60, 120), g = 600, life = 0.6, size = rand(4, 8), color = pick(new[] { "#5ec8f2", "#a8e4fb" }) });
                if (n - lastSnd > 110) { lastSnd = n; noise(0.18, 0.09, 2600); }
            }
            else
            {
                cov.mark(x, y, R * 1.5);
                bool on = pctx.isPointInPath(car.path, x, y);
                if (on && glints.Count < 16 && Math.random() < 0.12 && !glints.Any(q => Math.hypot(q.x - x, q.y - y) < R * 1.3)) glints.Add(new Glint { x = x, y = y, s = rand(0.6, 1.1), seed = rand(0, 6) });
                if (Math.random() < 0.5) particles.Add(new Particle { x = x + rand(-R, R), y = y + rand(-R, R), vx = 0, vy = -30, g = 0, life = 0.8, size = rand(6, 11), color = pick(new[] { "#ffffff", "#fff3a8", "#ffd6ec" }), star = true });
                if (n - lastSnd > 130) { lastSnd = n; tone(pick(new[] { 1046.5, 1174.7, 1318.5, 1568, 1760 }), 0.25, "bell", 0.05, 0, 0, (x / W - 0.5) * 1.2); }
            }
            if (cov.ratio() >= NEED[step]) nextStep();
        }
        void nextStep()
        {
            buzz(25); chime(); spinV[0] = spinV[1] = 9;
            if (step == 0) { step = 1; newCover(); say("Výborně! Teď to opláchneme sprchou.", true); }
            else if (step == 1) { foam.x.clearRect(0, 0, W, H); dirt.x.clearRect(0, 0, W, H); step = 2; newCover(); say("A teď vyleštit!", true); }
            else
            {
                step = 3; shine = 1; ptr = null; hop = 1;
                setTimeout(() => { if (current == this && !playReal("horn")) VX.Play("honk"); }, 350);
                fanfare(); say("Hurá! Auto je čisté a blýská se!", true); confetti(5); reward();
                // the new sticker covers the screen for about four seconds; the goodbye comes after it
                setTimeout(() => { if (current == this && step == 3) { hop = 1; thanks = 2.6; if (!playReal("horn")) VX.Play("honk"); } }, 4300);
                setTimeout(() => { if (current == this && step == 3) { phase = "leave"; k = 0; if (!playReal("drive")) VX.Play("driveOff"); } }, 5900);
            }
        }

        // ---------- toys ----------
        double brushX(int i) => car.cx + (i == 0 ? -1 : 1) * Math.min(W / 2 - brushW() * 0.6, car.w * 0.6);
        double brushW() => car.w * 0.12;
        double beamY() => Math.max(TOP + 4, car.floor - car.w * 0.72);
        double toolTop() => H - SAFE_B - 90 * U;
        double duckS() => Math.max(20, Math.min(car.w * 0.15, (toolTop() - car.floor) * 0.75));
        (double x, double y) duckAt() => (car.cx - car.w * 0.36, car.floor + duckS() * 0.85);
        void toys(double x, double y)
        {
            var b = bubs.FirstOrDefault(q => Math.hypot(q.x - x, q.y - y) < q.r + 14);
            if (b != null) { bubs.Remove(b); popSound(520 + 500 / b.r * 10); burst(b.x, b.y, "#bfe6ff", 8, 130); return; }
            var (qx, qy) = duckAt(); double ds = duckS();
            if (Math.hypot(x - qx, y - (qy - ds * 0.3)) < ds * 0.75) { duckHop = 1; duckSay = 1.4; tone(620, 0.09, "square", 0.05, 980); tone(980, 0.12, "square", 0.05, 640, 0.1); return; }
            for (int i = 0; i < 2; i++)
                if (Math.abs(x - brushX(i)) < brushW() * 0.8 && y > beamY() && y < car.floor)
                {
                    spinV[i] = 16; noise(0.35, 0.07, 1200); tone(240, 0.3, "sine", 0.08, 420);
                    for (int j = 0; j < 4 && bubs.Count < 12; j++) bubs.Add(new Bub { x = brushX(i) + rand(-14, 14), y = y + rand(-20, 20), r = rand(8, 20), vy = rand(30, 70), seed = rand(0, 9) });
                }
        }

        // ---------- loop ----------
        public override void enter(bool demo) { color = null; bubs.Clear(); thanks = hop = duckSay = 0; ptr = null; setup(true); phase = "enter"; k = 0; setTimeout(() => { if (current == this) say("Auto je celé od bláta. Umyjeme ho houbičkou!", true); }, 600); }
        public override void resize() { if (car == null) return; int s = step; setup(false); if (s >= 2) { dirt.x.clearRect(0, 0, W, H); step = System.Math.Min(s, 2); newCover(); } }
        public override void update(double dt)
        {
            shine = Math.max(0, shine - dt * 0.5); hop = Math.max(0, hop - dt * 0.7); thanks = Math.max(0, thanks - dt); duckHop = Math.max(0, duckHop - dt * 1.8); duckSay = Math.max(0, duckSay - dt);
            idle = ptr == null && phase == "play" ? idle + dt : 0;
            for (int i = 0; i < 2; i++) { double idleV = phase == "play" ? (step == 0 ? 1.2 : 0.4) : 8; spinV[i] += (idleV - spinV[i]) * Math.min(1, dt * 1.6); spin[i] += spinV[i] * dt * (i == 0 ? 1 : -1); }
            bubT -= dt; if (bubT <= 0 && step == 0 && phase == "play" && bubs.Count < 5) { bubT = rand(0.8, 1.8); bubs.Add(new Bub { x = car.cx + rand(-0.5, 0.5) * car.w, y = car.floor + 8, r = rand(7, 17), vy = rand(25, 50), seed = rand(0, 9) }); }
            for (int i = bubs.Count - 1; i >= 0; i--) { var b = bubs[i]; b.y -= b.vy * dt; b.x += Math.sin(t * 2 + b.seed) * 16 * dt; if (b.y < -30) bubs.RemoveAt(i); }
            if (phase == "enter") { k = Math.min(1, k + dt / 1.3); wheel += dt * 10 * (1 - k); if (k >= 1) phase = "play"; }
            else if (phase == "leave") { k = Math.min(1, k + dt / 1.4); wheel += dt * 14; if (k >= 1) { setup(true); phase = "enter"; k = 0; } }
        }
        double dx() => phase == "enter" ? -Math.pow(1 - k, 3) * W : phase == "leave" ? k * k * W * 1.2 : 0;

        // ---------- drawing ----------
        void backdrop()
        {
            double fl = car.floor, w = car.w;
            var g = ctx.createLinearGradient(0, 0, 0, fl); g.addColorStop(0, "#c9ecfb"); g.addColorStop(1, "#8fd0ee");
            ctx.fillStyle = g; ctx.fillRect(0, 0, W, fl);
            // glazed tiles, a few of them brighter, and a dark band along the floor
            double ts = Math.max(34, w * 0.1); int row = 0;
            for (double y = fl - ts; y > -ts; y -= ts, row++)
                for (double x = -(row % 2) * ts * 0.5; x < W; x += ts)
                {
                    int h = (int)(x * 7 + row * 131) % 11;
                    ctx.fillStyle = row == 0 ? "#4f9fd0" : row == 1 ? (h % 2 == 0 ? "#ffffff" : "#ffd86b") : h == 3 ? "rgba(255,255,255,.55)" : h == 7 ? "rgba(255,255,255,.12)" : "rgba(255,255,255,.3)";
                    rrect(ctx, x + 1.5, y + 1.5, ts - 3, ts - 3, 6); ctx.fill();
                    ctx.fillStyle = "rgba(255,255,255,.4)"; rrect(ctx, x + 6, y + 5, ts * 0.4, 3, 1.5); ctx.fill();
                }
            // wet floor with a safety line and a drain
            var f = ctx.createLinearGradient(0, fl, 0, H); f.addColorStop(0, "#7d90ab"); f.addColorStop(1, "#a9bad0");
            ctx.fillStyle = f; ctx.fillRect(0, fl, W, H - fl);
            ctx.fillStyle = "rgba(43,35,64,.18)"; ctx.fillRect(0, fl, W, 4);
            ctx.fillStyle = "rgba(120,215,250,.45)"; ctx.beginPath(); ctx.ellipse(car.cx, fl + w * 0.06, w * 0.6, w * 0.045, 0, 0, TAU); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.beginPath(); ctx.ellipse(car.cx - w * 0.2, fl + w * 0.05, w * 0.16, w * 0.01, 0, 0, TAU); ctx.fill();
            // gantry: two posts, a striped beam and the sign
            double by = beamY(), bh = Math.max(16, w * 0.065), pw = brushW() * 0.5;
            for (int i = 0; i < 2; i++)
            {
                double x = brushX(i); var pg = ctx.createLinearGradient(x - pw / 2, 0, x + pw / 2, 0); pg.addColorStop(0, "#e8edf4"); pg.addColorStop(0.5, "#ffffff"); pg.addColorStop(1, "#a9b5c6");
                ctx.fillStyle = pg; ctx.fillRect(x - pw / 2, by, pw, fl - by + 3);
                ctx.fillStyle = "#5b6b82"; rrect(ctx, x - pw * 0.95, fl - 8, pw * 1.9, 13, 5); ctx.fill();
            }
            double x0 = brushX(0) - pw, x1 = brushX(1) + pw;
            ctx.fillStyle = "rgba(43,35,64,.16)"; rrect(ctx, x0, by + 6, x1 - x0, bh, bh * 0.4); ctx.fill();
            ctx.save(); rrect(ctx, x0, by, x1 - x0, bh, bh * 0.4); ctx.clip();
            ctx.fillStyle = "#ffffff"; ctx.fillRect(x0, by, x1 - x0, bh); ctx.fillStyle = "#ff5a4e";
            for (double x = x0 - bh; x < x1; x += bh * 1.6) { ctx.beginPath(); ctx.moveTo(x, by + bh); ctx.lineTo(x + bh * 0.8, by + bh); ctx.lineTo(x + bh * 1.6, by); ctx.lineTo(x + bh * 0.8, by); ctx.closePath(); ctx.fill(); }
            ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.fillRect(x0, by + 2, x1 - x0, bh * 0.22);
            ctx.restore();
            for (int i = 0; i < 7; i++) { double nx = x0 + (x1 - x0) * (i + 1) / 8; ctx.fillStyle = "#5b6b82"; rrect(ctx, nx - 4, by + bh, 8, 7, 2); ctx.fill(); }
            ctx.font = $"800 {bh * 0.95}px \"Baloo 2\""; double tw = ctx.measureText("MYČKA").width + bh * 1.6, sh = bh * 1.55, sy = by + bh / 2 - sh / 2;
            ctx.fillStyle = "#1f5fbf"; rrect(ctx, car.cx - tw / 2, sy + 4, tw, sh, sh * 0.35); ctx.fill();
            ctx.fillStyle = "#3d8bff"; rrect(ctx, car.cx - tw / 2, sy, tw, sh, sh * 0.35); ctx.fill();
            ctx.fillStyle = "#ffffff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText("MYČKA", car.cx, sy + sh / 2);
        }
        void brush(int i)
        {
            double x = brushX(i), bw = brushW(), y0 = beamY() + car.w * 0.13, y1 = car.floor - 12; int rows = 11; double rh = (y1 - y0) / rows;
            string a = i == 0 ? "#3d8bff" : "#ff7eb6", b = i == 0 ? "#8fd3ff" : "#ffd1e6";
            ctx.fillStyle = shade(a, -0.35); rrect(ctx, x - bw * 0.38, y0, bw * 0.76, y1 - y0, bw * 0.2); ctx.fill();
            for (int r = 0; r < rows; r++)
                for (int j = 0; j < 6; j++)
                {
                    double an = spin[i] + r * 0.45 + j * TAU / 6, c = Math.cos(an); if (c < -0.1) continue;
                    ctx.fillStyle = shade(j % 2 == 0 ? a : b, -0.25 * (1 - Math.max(0, c)));
                    ctx.beginPath(); ctx.ellipse(x + Math.sin(an) * bw * 0.42, y0 + (r + 0.5) * rh, bw * (0.09 + 0.12 * Math.max(0, c)), rh * 0.62, 0, 0, TAU); ctx.fill();
                }
        }
        internal static void duck(double x, double y, double s, double duckHop, bool shadow)
        {
            double j = Math.abs(Math.sin(duckHop * Math.PI * 2)) * duckHop * s * 0.7;
            if (shadow) { ctx.fillStyle = "rgba(43,35,64,.2)"; ctx.beginPath(); ctx.ellipse(x, y, s * 0.5, s * 0.1, 0, 0, TAU); ctx.fill(); }
            ctx.save(); ctx.translate(x, y - j); ctx.rotate(Math.sin(duckHop * 20) * duckHop * 0.2 + Math.sin(t * 1.5) * 0.03);
            ctx.fillStyle = "#e0a800"; ctx.beginPath(); ctx.ellipse(0, -s * 0.24, s * 0.5, s * 0.28, 0, 0, TAU); ctx.fill();
            ctx.fillStyle = "#ffd23f"; ctx.beginPath(); ctx.ellipse(0, -s * 0.28, s * 0.49, s * 0.26, 0, 0, TAU); ctx.fill();
            ctx.beginPath(); ctx.moveTo(-s * 0.4, -s * 0.36); ctx.quadraticCurveTo(-s * 0.6, -s * 0.5, -s * 0.58, -s * 0.62); ctx.quadraticCurveTo(-s * 0.4, -s * 0.56, -s * 0.2, -s * 0.44); ctx.fill();
            ctx.beginPath(); ctx.arc(s * 0.24, -s * 0.62, s * 0.25, 0, TAU); ctx.fill();
            ctx.fillStyle = "#ffbf1a"; ctx.beginPath(); ctx.ellipse(-s * 0.08, -s * 0.3, s * 0.22, s * 0.13, 0.15, 0, TAU); ctx.fill();
            ctx.fillStyle = "#ff8a2a"; ctx.beginPath(); ctx.ellipse(s * 0.5, -s * 0.58, s * 0.13, s * 0.065, 0.1, 0, TAU); ctx.fill();
            ctx.fillStyle = INK; ctx.beginPath(); ctx.arc(s * 0.31, -s * 0.68, s * 0.045, 0, TAU); ctx.fill();
            ctx.fillStyle = "#fff"; ctx.beginPath(); ctx.arc(s * 0.325, -s * 0.695, s * 0.017, 0, TAU); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.beginPath(); ctx.ellipse(s * 0.15, -s * 0.76, s * 0.07, s * 0.035, -0.5, 0, TAU); ctx.fill();
            ctx.restore();
        }
        /// <summary>The animal in the driver's seat, seen through the front side window.</summary>
        void drawDriver()
        {
            var s = carShape(kind); double L = car.w; double X(double u) => car.cx + u * L; double Y(double v) => car.floor + v * L;
            double belt = s.hoodY - 0.016, top = s.roofY + 0.022, px = (s.roofX0 + s.roofX1) / 2 + 0.046, hw = Math.min(0.24, (belt - top) * 1.75);
            ctx.save(); ctx.beginPath(); ctx.moveTo(X(px), Y(top)); ctx.lineTo(X(s.roofX1), Y(top)); ctx.lineTo(X(s.wsBaseX - 0.035), Y(belt)); ctx.lineTo(X(px - 0.006), Y(belt)); ctx.closePath(); ctx.clip();
            animalArt(driver, X(px + hw * 0.4), Y(belt - hw * 0.27) + Math.sin(t * 3) * L * 0.003, hw * L);
            ctx.fillStyle = "rgba(255,255,255,.16)"; ctx.beginPath(); ctx.moveTo(X(px + 0.05), Y(belt)); ctx.lineTo(X(px + 0.09), Y(belt)); ctx.lineTo(X(px + 0.17), Y(top)); ctx.lineTo(X(px + 0.13), Y(top)); ctx.closePath(); ctx.fill();
            ctx.restore();
        }
        internal static void bubble(double x, double y, double r)
        {
            ctx.beginPath(); ctx.arc(x, y, r, 0, TAU); ctx.fillStyle = "rgba(215,240,255,.38)"; ctx.fill(); ctx.lineWidth = Math.max(1.5, r * 0.09); ctx.strokeStyle = "rgba(255,255,255,.9)"; ctx.stroke();
            ctx.beginPath(); ctx.arc(x, y, r * 0.76, 0.2, 1.4); ctx.strokeStyle = "rgba(255,150,205,.65)"; ctx.stroke();
            ctx.beginPath(); ctx.ellipse(x - r * 0.35, y - r * 0.4, r * 0.24, r * 0.13, -0.7, 0, TAU); ctx.fillStyle = "#ffffff"; ctx.fill();
        }
        /// <summary>A shower head up to the left of the finger, spraying at it.</summary>
        internal static void shower(double x, double y, double s)
        {
            double hx = x - s * 0.75, hy = y - s * 0.95; ctx.lineCap = "round";
            for (int i = 0; i < 11; i++)
            {
                double a = (i - 5) / 5.0, p = (t * 3.4 + i * 0.37) % 1, ex = x + a * s * 0.62, ey = y + s * 0.25 - Math.abs(a) * s * 0.12, sx = hx + s * 0.18 + a * s * 0.16, sy = hy + s * 0.2;
                double q = Math.min(1, p + 0.3); ctx.strokeStyle = i % 2 == 0 ? "rgba(94,200,242,.9)" : "rgba(210,243,255,.95)"; ctx.lineWidth = 3.2;
                ctx.beginPath(); ctx.moveTo(sx + (ex - sx) * p, sy + (ey - sy) * p); ctx.lineTo(sx + (ex - sx) * q, sy + (ey - sy) * q); ctx.stroke();
            }
            ctx.save(); ctx.translate(hx, hy); ctx.scale(-1, 1); emoji(TOOLS[1], 0, 0, s); ctx.restore();
        }
        /// <summary>The tool in the child's hand.</summary>
        void tool(double x, double y)
        {
            double s = Math.max(56, Math.min(84, car.w * 0.17));
            if (step == 1) shower(x, y, s);
            else toolCursor(TOOLS[step], x, y, s, Math.sin(t * 20) * 0.15);
        }

        public override void draw()
        {
            cachedLayer("wash", "wash|" + car.floor + "|" + car.w, backdrop);
            double ox = dx(), r = phase == "play" && step < 3 ? Math.min(1, cov.ratio() / NEED[step]) : 1, L = car.w;
            if (step == 1 && phase == "play")
            {
                // a rainbow grows over the car while it is rinsed
                var rb = new[] { "255,90,78", "255,194,26", "60,196,110", "61,139,255", "160,102,255" }; ctx.lineWidth = L * 0.022;
                for (int i = 0; i < 5; i++) { ctx.strokeStyle = $"rgba({rb[i]},{0.55 * r})"; ctx.beginPath(); ctx.arc(car.cx, car.floor, L * (0.6 - i * 0.022), Math.PI, 0); ctx.stroke(); }
            }
            brush(0); brush(1);
            double hy = Math.abs(Math.sin(hop * Math.PI * 3)) * hop * L * 0.06;
            ctx.save(); ctx.translate(ox, -hy);
            realCar(kind, car.cx, car.floor, L, color, step == 3, wheel, 1, police);
            drawDriver();
            if (step >= 2)
            {
                // the polish shows: a soft gleam that gets stronger, and glints where the child rubbed
                ctx.save(); ctx.clip(car.path); double a = step == 3 ? 1 : r;
                var pg = ctx.createLinearGradient(car.cx - L * 0.4, car.floor - L * 0.4, car.cx + L * 0.4, car.floor); pg.addColorStop(0, $"rgba(255,255,255,{0.34 * a})"); pg.addColorStop(0.45, "rgba(255,255,255,0)"); pg.addColorStop(0.6, $"rgba(255,255,255,{0.24 * a})"); pg.addColorStop(0.75, "rgba(255,255,255,0)");
                ctx.fillStyle = pg; ctx.fillRect(car.cx - L / 2, car.floor - L * 0.55, L, L * 0.55); ctx.restore();
                foreach (var q in glints)
                {
                    double z = Math.max(0, Math.sin(t * 3 + q.seed)) * q.s * L * 0.035; if (z < 1) continue;
                    ctx.fillStyle = "#ffffff"; ctx.beginPath(); ctx.moveTo(q.x, q.y - z); ctx.quadraticCurveTo(q.x, q.y, q.x + z, q.y); ctx.quadraticCurveTo(q.x, q.y, q.x, q.y + z); ctx.quadraticCurveTo(q.x, q.y, q.x - z, q.y); ctx.quadraticCurveTo(q.x, q.y, q.x, q.y - z); ctx.fill();
                }
            }
            ctx.restore();
            double rx = Math.max(0, car.cx - L * 0.62), ry = Math.max(0, car.cy - car.h * 0.7), rw = Math.min(W - rx, L * 1.24), rh = Math.min(H - ry, car.h * 1.4);
            if (step < 2) foreach (var q in new[] { dirt, foam }) ctx.drawImage(q.c, rx * DPR, ry * DPR, rw * DPR, rh * DPR, rx + ox, ry, rw, rh);
            if (shine > 0)
            {
                ctx.save(); ctx.translate(ox, -hy); ctx.clip(car.path);
                double sx = car.cx - L * 0.7 + (1 - shine) * L * 1.6; var lg = ctx.createLinearGradient(sx - 60, 0, sx + 60, 0);
                lg.addColorStop(0, "rgba(255,255,255,0)"); lg.addColorStop(0.5, "rgba(255,255,255,.75)"); lg.addColorStop(1, "rgba(255,255,255,0)");
                ctx.fillStyle = lg; ctx.fillRect(sx - 60, car.cy - car.h, 120, car.h * 2); ctx.restore();
            }
            if (step == 1 && phase == "play")
            {
                // light rain from the nozzles in the beam
                ctx.strokeStyle = "rgba(190,236,255,.6)"; ctx.lineWidth = 2.5; ctx.lineCap = "round"; double y0 = beamY() + L * 0.09, len = car.floor - y0;
                for (int i = 0; i < 26; i++) { double x = car.cx + ((i * 0.618) % 1 - 0.5) * L * 1.1, y = y0 + (t * 1.5 + i * 0.29) % 1 * len; ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(x, Math.min(car.floor, y + 13)); ctx.stroke(); }
            }
            foreach (var b in bubs) bubble(b.x, b.y, b.r);
            var (qx, qy) = duckAt(); double ds = duckS(); duck(qx, qy, ds, duckHop, true); if (duckSay > 0) speechBubble("Píp!", qx, qy - ds * 1.1, Math.max(14, ds * 0.3), duckSay * 2);
            if (thanks > 0) speechBubble("Děkuju!", car.cx + ox + L * 0.12, car.floor + carShape(kind).roofY * L - 4, Math.max(18, L * 0.055), thanks * 2);
            if (phase == "play" && step < 3) drawProgress(r);
            drawToolbar(TOOLS, step);
            if (phase != "play" || step > 2) return;
            if (ptr != null) tool(ptr.x, ptr.y);
            else if (idle > 2)
            {
                // nobody is washing: show how, on a spot that still needs it
                var m = cov.miss(car.cx, car.cy); if (m == null) return;
                ctx.globalAlpha = Math.min(0.85, idle - 2); tool(m.Value.x + Math.sin(t * 4) * L * 0.06, m.Value.y + Math.cos(t * 4) * L * 0.02); ctx.globalAlpha = 1;
            }
        }

        /// <summary>Screenshots: "step:kind:driver", e.g. "1:suv:3" = rinsing an SUV, half done.</summary>
        public override void debug(string arg)
        {
            var a = arg.Split(':'); kind = a[1]; driver = DRIVERS[int.Parse(a[2])]; police = false; setup(false); phase = "play"; k = 1;
            void half(double to) { var l = new List<(double, double)>(); for (int row = 0; row < 7; row++) for (double u = -0.5; u < to; u += 0.02) l.Add((car.cx + u * car.w, car.floor - (0.05 + row * 0.075) * car.w)); stroke(l); }
            int st = int.Parse(a[0]);
            while (step < st) half(0.5);
            rewardFx = null;
            if (st == 3) thanks = 9;
            if (st < 3) { half(-0.06); ptr = new Ptr { x = car.cx + 0.08 * car.w, y = car.floor - 0.2 * car.w }; }
        }

        // ---------- input ----------
        public override void down(double x, double y, int id) { toys(x, y); if (phase != "play" || step > 2) return; ptr = new Ptr { x = x, y = y, id = id }; stroke(new List<(double, double)> { (x, y) }); }
        public override void move(double x, double y, int id)
        {
            if (ptr == null || ptr.id != id || phase != "play" || step > 2) return;
            stroke(Wash.along(ptr.x, ptr.y, x, y, brushR * 0.45));
            if (ptr != null) { ptr.x = x; ptr.y = y; }
        }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }
    }
}
