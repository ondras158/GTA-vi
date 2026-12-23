using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Autíčka: hand-drawn vehicles drive along a little street; tap one for its sound, lights and name.</summary>
    public sealed class Cars : Game
    {
        static readonly string[] CARCOLS = { "#ff5a4e", "#3d8bff", "#ffc21a", "#3cc46e", "#a066ff", "#ff8a2a" };
        sealed class K { public string k, n, s, snd, col; public double len; }
        static readonly K[] ROAD = {
            new K { k = "car", n = "Auto", s = "Tú tú!", snd = "horn", len = 1.7 }, new K { k = "bus", n = "Autobus", s = "Tú tú!", snd = "bus", len = 2.2, col = "#ffc21a" },
            new K { k = "fire", n = "Hasiči", s = "Hú hú hú!", snd = "siren", len = 2.2, col = "#e53935" }, new K { k = "ambulance", n = "Sanitka", s = "Tý tá tý tá!", snd = "amb", len = 1.9, col = "#ffffff" },
            new K { k = "police", n = "Policie", s = "Uí uí!", snd = "police", len = 1.75, col = "#ffffff" }, new K { k = "tractor", n = "Traktor", s = "Brm brm!", snd = "tractor", len = 1.4, col = "#3cb46e" },
            new K { k = "moto", n = "Motorka", s = "Vrrrm!", snd = "moto", len = 1.25 }, new K { k = "truck", n = "Náklaďák", s = "Tú tú!", snd = "truck", len = 2.2, col = "#ff8a2a" },
        };
        static readonly K[] AIR = { new K { k = "plane", n = "Letadlo", s = "Vžžum!", snd = "plane", len = 2.0, col = "#3d8bff" }, new K { k = "heli", n = "Vrtulník", s = "Tu tu tu!", snd = "heli", len = 1.6, col = "#ff8a2a" } };
        sealed class Car { public K k; public bool air; public int lane; public double L, x, v, boost, j, bub, light, rot, seed, smoke, ly; public string col; }
        List<Car> cars = new List<Car>(); double spawn, airSpawn = 3;
        static (double y, double h) road() { double y = H * 0.56, h = Math.min(H * 0.3, 240); return (y, h); }
        static double size() => Math.min(H * 0.15, W * 0.26, 140);

        void add(K kind, double? x = null)
        {
            bool air = AIR.Contains(kind); var r = road(); int lane = Math.random() < 0.5 ? 0 : 1; double L = size() * kind.len;
            cars.Add(new Car { k = kind, air = air, lane = lane, L = L, col = kind.col ?? pick(CARCOLS), x = x ?? W + L, v = rand(70, 120), seed = rand(0, 3),
                ly = air ? TOP + H * 0.2 + rand(0, H * 0.06) : r.y + r.h * (lane == 1 ? 0.9 : 0.48) });
        }
        static void sound(string snd) { if (!playReal(snd) && VX.Has(snd)) VX.Play(snd); }

        static void street()
        {
            var r = road(); double s = size(), side = r.y - s * 0.32;
            var HC = new[] { "#ffb4a2", "#ffd6a5", "#cdeac0", "#bde0fe", "#e9d5ff" }; var RC = new[] { "#d94a3f", "#8a5a35", "#3d8bff", "#3cb46e", "#a066ff" };
            double x = -20; int i = 0;
            while (x < W + 40)
            {
                if (i % 3 == 2)
                {
                    double th = s * 0.9; ctx.fillStyle = "#8a5a35"; rrect(ctx, x + 12, side - th * 0.55, 12, th * 0.55, 4); ctx.fill();
                    foreach (var (dx, dy, rr, c) in new[] { (18.0, -th * 0.75, th * 0.36, "#3f9a4a"), (6.0, -th * 0.6, th * 0.26, "#58b85c"), (30.0, -th * 0.62, th * 0.25, "#58b85c"), (18.0, -th * 0.86, th * 0.22, "#7fd27a") }) { ctx.beginPath(); ctx.arc(x + dx, side + dy, rr, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); }
                    x += 44;
                }
                else
                {
                    double w = s * (0.9 + (i % 2) * 0.35), h = s * (0.85 + ((i * 7) % 3) * 0.22); string c = HC[i % HC.Length];
                    ctx.fillStyle = "rgba(43,35,64,.12)"; ctx.fillRect(x + 5, side - h + 5, w, h);
                    ctx.fillStyle = c; ctx.fillRect(x, side - h, w, h); ctx.lineWidth = 2.5; ctx.strokeStyle = shade(c, -0.4); ctx.strokeRect(x, side - h, w, h);
                    ctx.beginPath(); ctx.moveTo(x - w * 0.08, side - h); ctx.lineTo(x + w / 2, side - h - w * 0.42); ctx.lineTo(x + w * 1.08, side - h); ctx.closePath(); ctx.fillStyle = RC[i % RC.Length]; ctx.fill(); ctx.strokeStyle = shade(RC[i % RC.Length], -0.4); ctx.stroke(); if (i % 2 == 0) { ctx.fillStyle = "#c9826a"; ctx.fillRect(x + w * 0.74, side - h - w * 0.36, w * 0.13, w * 0.26); }
                    double ww = w * 0.24, wh = h * 0.2;
                    foreach (var (wx, wy) in new[] { (0.14, 0.18), (0.62, 0.18) }) { ctx.strokeStyle = "#ffffff"; ctx.fillStyle = "#a9dcf7"; ctx.fillRect(x + w * wx, side - h + h * wy, ww, wh); ctx.strokeRect(x + w * wx, side - h + h * wy, ww, wh); ctx.beginPath(); ctx.moveTo(x + w * wx + ww / 2, side - h + h * wy); ctx.lineTo(x + w * wx + ww / 2, side - h + h * wy + wh); ctx.stroke(); }
                    ctx.fillStyle = "#8a5a35"; ctx.fillRect(x + w * 0.4, side - h * 0.42, w * 0.2, h * 0.42); ctx.strokeStyle = "#5e3a20"; ctx.strokeRect(x + w * 0.4, side - h * 0.42, w * 0.2, h * 0.42);
                    ctx.beginPath(); ctx.arc(x + w * 0.55, side - h * 0.2, 2.5, 0, Math.PI * 2); ctx.fillStyle = "#ffd23f"; ctx.fill();
                    x += w + 18;
                }
                i++;
            }
            double tx = Math.min(W * 0.1, 50), th2 = s * 1.2;
            ctx.fillStyle = "#6b7280"; ctx.fillRect(tx - 3, side - th2, 6, th2);
            ctx.fillStyle = "#2b2340"; rrect(ctx, tx - 11, side - th2 - 40, 22, 48, 6); ctx.fill();
            foreach (var (c, dy) in new[] { ("#5a1f1f", -32.0), ("#5a4a1f", -18.0), ("#3cc46e", -4.0) }) { ctx.beginPath(); ctx.arc(tx, side - th2 + dy, 5.5, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); }
            ctx.fillStyle = "#d9dde6"; ctx.fillRect(0, side, W, r.y - side);
            ctx.strokeStyle = "rgba(43,35,64,.12)"; ctx.lineWidth = 2; for (double px = 0; px < W; px += 34) { ctx.beginPath(); ctx.moveTo(px, side); ctx.lineTo(px, r.y); ctx.stroke(); }
            ctx.fillStyle = "#b8bec9"; ctx.fillRect(0, r.y - 7, W, 7);
            ctx.fillStyle = "#5b5f6e"; ctx.fillRect(0, r.y, W, r.h);
            ctx.fillStyle = "rgba(255,255,255,.05)"; for (int k = 0; k < 160; k++) { ctx.fillRect((k * 137) % W, r.y + ((k * 59) % r.h), 3, 3); }
            ctx.fillStyle = "#b8bec9"; ctx.fillRect(0, r.y + r.h, W, 7);
            ctx.fillStyle = "#7ccf6b"; ctx.fillRect(0, r.y + r.h + 7, W, H - r.y - r.h);
            var FC = new[] { "#ff7eb6", "#ffffff", "#ffc21a" };
            for (int k = 0; k < 12; k++) { double fx = (k * 113 + 30) % W, fy = r.y + r.h + 22 + (k % 3) * 18; ctx.fillStyle = FC[k % 3]; for (int p = 0; p < 5; p++) { double a = p * 1.256; ctx.beginPath(); ctx.arc(fx + Math.cos(a) * 5, fy + Math.sin(a) * 5, 4, 0, Math.PI * 2); ctx.fill(); } ctx.fillStyle = "#ffd23f"; ctx.beginPath(); ctx.arc(fx, fy, 3, 0, Math.PI * 2); ctx.fill(); }
        }

        public override void debug(string arg)
        {
            cars.Clear(); spawn = 99; airSpawn = 99;
            var ks = arg.Split('+');
            for (int i = 0; i < ks.Length; i++) add(ROAD.Concat(AIR).First(k => k.k == ks[i]), W * (i + 0.5) / ks.Length);
        }
        public override void enter(bool demo) { VX.Warm(); warmReal(); cars = new List<Car>(); spawn = 0.5; airSpawn = 2; add(pick(ROAD), W * 0.35); add(pick(ROAD), W * 0.8); }
        public override void update(double dt)
        {
            spawn -= dt; airSpawn -= dt;
            if (spawn <= 0 && cars.Count(c => !c.air) < 4) { add(pick(ROAD)); spawn = rand(1.8, 3.5); }
            if (airSpawn <= 0 && !cars.Any(c => c.air)) { add(pick(AIR)); airSpawn = rand(6, 10); }
            for (int i = cars.Count - 1; i >= 0; i--)
            {
                var c = cars[i];
                c.boost = Math.max(0, c.boost - dt); c.j = Math.max(0, c.j - dt * 2); c.bub = Math.max(0, c.bub - dt * 0.7); c.light = Math.max(0, c.light - dt);
                double sp = c.v * (1 + c.boost * 1.5);
                c.x -= sp * dt; c.rot -= sp * dt / (c.L * 0.1) * (c.k.k == "heli" ? -3 : 1);
                c.smoke -= dt;
                if (!c.air && c.smoke <= 0 && (c.k.k == "tractor" || c.boost > 0))
                {
                    c.smoke = c.k.k == "tractor" ? 0.35 : 0.12;
                    double ex = c.k.k == "tractor" ? c.x - 0.32 * c.L : c.x + 0.52 * c.L, ey = c.k.k == "tractor" ? c.ly - 0.6 * c.L : c.ly - 0.15 * c.L;
                    particles.Add(new Particle { x = ex, y = ey, vx = rand(10, 40), vy = -rand(20, 50), g = -10, life = 0.9, size = rand(8, 14), color = "rgba(200,205,215,.7)" });
                }
                if (c.x < -c.L) cars.RemoveAt(i);
            }
        }
        public override void draw()
        {
            drawSky();
            var r = road(); double s = size();
            cachedLayer("carsStreet", "street|" + r.y + "|" + r.h + "|" + s, street);
            ctx.fillStyle = "#fffdf7";
            for (double x = -((t * 60) % 80); x < W; x += 80) ctx.fillRect(x, r.y + r.h * 0.62 - 3, 44, 6);
            foreach (var c in cars.OrderBy(c => c.ly).ToList())
            {
                double hop = Math.abs(Math.sin(c.j * Math.PI * 2)) * s * 0.15;
                double rumble = c.air ? Math.sin(t * 2 + c.x * 0.01) * 6 : Math.sin(t * 18 + c.x) * 1.2;
                drawVehicle(c.k.k, c.x, c.ly - hop + rumble, c.L, new VOpt { face = -1, col = c.col, rot = c.rot, light = c.light > 0, seed = c.seed, air = c.air });
            }
            foreach (var c in cars) speechBubble(c.bub > 1 ? c.k.s : c.k.n, c.x, c.ly - c.L * 0.6, Math.max(18, s * 0.17), c.bub * 2);
        }
        public override void down(double x, double y, int id)
        {
            var c = cars.OrderByDescending(q => q.ly).FirstOrDefault(q => Math.abs(x - q.x) < q.L * 0.52 && y < q.ly + 10 && y > q.ly - q.L * 0.62);
            if (c != null)
            {
                c.j = 1; c.boost = 1.2; c.bub = 1.8; c.light = 2; buzz(15); sound(c.k.snd);
                setTimeout(() => say(c.k.n + "! " + c.k.s, true), 250);
                burst(c.x, c.ly - c.L * 0.3, "#ffffff", 10, 180);
                return;
            }
            var r = road();
            if (y > r.y - size() * 0.6 && y < r.y + r.h + 10 && cars.Count(q => !q.air) < 6) { add(pick(ROAD)); boingSound(); }
        }
    }
}
