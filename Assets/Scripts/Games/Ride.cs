using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Veselá jízda: choose a land and a car, hold a finger to drive over hills, jumps and loops, pick up stars and
    /// three things, then put the things on their shadows. Nothing can be lost or missed.</summary>
    public sealed class Ride : Game
    {
        sealed class Land { public string name, sky0, sky1, far, mid, road, rim, grass, grass2; public string[] back, front, finds, friends; }
        static readonly Land[] LANDS = {
            new Land { name = "Louka", sky0 = "#3fbcff", sky1 = "#d6f6ff", far = "#a8e6d2", mid = "#b7e65a", road = "#ffdb8a", rim = "#f3bd5b", grass = "#84d63a", grass2 = "#5fbd2f", back = new[] { "tree", "pine", "bush", "tree2" }, front = new[] { "flower", "mushroom", "bush", "tulip" }, finds = new[] { "🦋", "🌻", "🐰", "🐞", "🍎" }, friends = new[] { "🦔", "🦊", "🐑" } },
            new Land { name = "Sladká země", sky0 = "#ff9fd0", sky1 = "#fff0d8", far = "#ffd0e6", mid = "#ffc2dc", road = "#fff3dc", rim = "#e8a86a", grass = "#ff9cc4", grass2 = "#f277aa", back = new[] { "lolly", "cone", "cane", "lolly2" }, front = new[] { "gum", "gum2" }, finds = new[] { "🍬", "🍪", "🍓", "🍒", "🍯" }, friends = new[] { "🐻", "🐭", "🐷" } },
            new Land { name = "Zima", sky0 = "#5aa9f5", sky1 = "#eaf7ff", far = "#c3def8", mid = "#dcedfc", road = "#c4dcf5", rim = "#8fb6e2", grass = "#ffffff", grass2 = "#d3e6f8", back = new[] { "snowpine", "snowpine2", "snowman", "igloo" }, front = new[] { "snowball", "snowbush" }, finds = new[] { "🐧", "🥕", "⭐", "🎈", "🐻" }, friends = new[] { "🐧", "🐺", "🦉" } },
            new Land { name = "Moře", sky0 = "#36c5ff", sky1 = "#dffaff", far = "#4fc3f0", mid = "#6fdcf0", road = "#ffe9ae", rim = "#efc66e", grass = "#ffd57a", grass2 = "#f2b750", back = new[] { "palm", "umbrella", "castle", "palm2" }, front = new[] { "shell", "starfish", "stone" }, finds = new[] { "🐟", "🐢", "🦀", "🐙", "🐬" }, friends = new[] { "🦀", "🐸", "🦆" } },
            new Land { name = "Safari", sky0 = "#ff9a4a", sky1 = "#ffeaa8", far = "#f7b56a", mid = "#f2c45c", road = "#f7d58f", rim = "#d99a48", grass = "#d9b23c", grass2 = "#b98d2a", back = new[] { "acacia", "cactus", "rock", "acacia" }, front = new[] { "drygrass", "stone" }, finds = new[] { "🦁", "🐘", "🍌", "🦒", "🐵" }, friends = new[] { "🦓", "🦒", "🐯" } },
        };
        static readonly string[] DRIVERS = { "🐻", "🐱", "🐼", "🐶", "🐰", "🦊" };
        static readonly Dictionary<string, string> FIND_NAMES = new Dictionary<string, string> { { "🌻", "Slunečnice" }, { "🍎", "Jablíčko" }, { "🍬", "Bonbon" }, { "🍪", "Sušenka" }, { "🍓", "Jahoda" }, { "🍒", "Třešně" }, { "🍯", "Med" }, { "🥕", "Mrkev" }, { "⭐", "Hvězdička" }, { "🎈", "Balónek" }, { "🍌", "Banán" } };
        static string nameOf(string e) => FIND_NAMES.TryGetValue(e, out var n) || ART_BY_EMOJI.TryGetValue(e, out n) ? n : "";

        enum Phase { Lands, Garage, Drive, Shadows }
        sealed class Star { public double x, y; public bool got; }
        sealed class Find { public string e; public double x, y, fly = -1, fx, fy; }
        sealed class Prop { public string s; public double x, k; public bool front; }
        sealed class Pal { public string e; public double x, joy; public bool met; }
        sealed class Spot { public double x, joy, h; public bool spring, used; }
        sealed class Item { public string e; public double x, y, hx, hy, sx, sy, snap; public bool done; }

        Phase ph; double phT; int land, car, driver; readonly int[] cols = (int[])ToonCar.FIRST.Clone(); readonly bool[] visited = new bool[5];
        // the drive; distances and heights are in car lengths (L pixels), heights go up
        readonly List<(double x, double h)> pts = new List<(double, double)>(); List<Star> stars = new List<Star>(); List<Find> finds = new List<Find>(); List<Prop> props = new List<Prop>(); List<Pal> pals = new List<Pal>(); List<Spot> spots = new List<Spot>(); readonly List<double> loops = new List<double>(), ramps = new List<double>();
        const double R = 0.98, ROAD = 0.4, LANE = 0.2; double cx, cy, vx, vy, tilt, spin, camH, end, loopA = -1, loopX, push, idle, nextLoop, honk, garSlide; bool air, over; int got, lastCam;
        readonly HashSet<int> held = new HashSet<int>(); double L => Math.min(H * 0.31, W * 0.33);
        List<Item> items = new List<Item>(); Item drag; int dragId; double dragX, dragY; bool solved; int gen;

        void go(Phase p) { ph = p; phT = 0; gen++; held.Clear(); drag = null; }
        void later(Action a, double ms) { int g = gen; setTimeout(() => { if (current == this && inGame && g == gen) a(); }, ms); }

        public override void enter(bool demo) { warmReal(); go(Phase.Lands); setTimeout(() => { if (current == this && ph == Phase.Lands) say("Kam pojedeme?"); }, 1100); }
        public override void resize() { clearSprites(); if (ph == Phase.Shadows) placeItems(); }
        /// <summary>Screenshots: "g2" = garage with car 2, "d1:12" = land 1 at 12 car lengths, "s1" = shadows of land 1.</summary>
        public override void debug(string arg)
        {
            if (arg[0] == 'w') { visited[1] = true; return; } if (arg[0] == 'g') { car = arg[1] - '0'; go(Phase.Garage); return; }
            land = arg[1] - '0'; car = land; driver = land; startDrive();
            if (arg[0] == 's') { foreach (var f in finds) f.fly = 1; startShadows(); return; }
            double to = double.Parse(arg.Split(':')[1], System.Globalization.CultureInfo.InvariantCulture); held.Add(99);
            for (int i = 0; i < 9000 && (cx < to || to == 0 && !over); i++) step(1 / 60.0); held.Clear();
        }

        // ---------- the track ----------
        double height(double x)
        {
            for (int i = 1; i < pts.Count; i++) if (x < pts[i].x) { var a = pts[i - 1]; var b = pts[i]; double k = (x - a.x) / Math.max(0.0001, b.x - a.x); return a.h + (b.h - a.h) * (1 - Math.cos(k * Math.PI)) / 2; }
            return pts[pts.Count - 1].h;
        }
        void startDrive()
        {
            pts.Clear(); stars.Clear(); finds.Clear(); props.Clear(); pals.Clear(); spots.Clear(); loops.Clear(); ramps.Clear();
            double x = 3; pts.Add((-9, 0)); pts.Add((x, 0)); var W3 = LANDS[land]; var fs = shuffle(W3.finds).Take(3).ToList(); var ps = shuffle(W3.friends); int prev = -1; double h = 0;
            void to(double dx, double nh) { x += dx; h = nh; pts.Add((x, nh)); }
            void row(double x0, double x1, double up) { for (double q = x0; q <= x1; q += 0.75) stars.Add(new Star { x = q, y = height(q) + up }); }
            for (int k = 0; k < 3; k++)
            {
                double x0 = x; to(2.2, 0.5 + Math.random() * 0.35); to(1.6, h); double top = x; to(2.4, 0); row(x0 + 0.9, top, 0.32); // a hill
                to(1.2, 0); int what = k == 0 ? (land % 2 == 0 ? 0 : 1) : pickOther(prev); prev = what;
                if (what == 0) { to(1.6, 0); loops.Add(x); for (int i = 1; i < 6; i++) { double a = i * Math.PI / 3; stars.Add(new Star { x = x + Math.sin(a) * (R - 0.32), y = LANE * -1 + R - Math.cos(a) * (R - 0.32) }); } to(2.6, 0); }
                else if (what == 1) { to(1.1, 0.52); ramps.Add(x); pts.Add((x + 0.02, 0)); h = 0; for (int i = 0; i < 4; i++) stars.Add(new Star { x = x + 0.2 + i * 0.45, y = 1.0 + 0.22 * Math.sin((i + 0.6) * 0.95) }); x += 0.02; to(3.2, 0); }
                else { to(0.8, 0); spots.Add(new Spot { x = x, h = 0, spring = true }); for (int i = 0; i < 4; i++) stars.Add(new Star { x = x + 0.4 + i * 0.5, y = 0.85 + 0.5 * Math.sin((i + 0.7) * 0.8) }); to(3.2, 0); }
                pals.Add(new Pal { e = ps[k], x = x + 0.5 }); to(1.2, 0); spots.Add(new Spot { x = x, h = 0 }); to(1.4, 0.18); to(1.3, 0); finds.Add(new Find { e = fs[k], x = x + 0.4, y = 0.62 }); to(1.6, 0);
            }
            to(3.4, 0); end = x; pts.Add((x + 40, 0)); bool near(double q) => loops.Any(l => Math.abs(q - l) < 1.5) || Math.abs(q - end) < 1 || pals.Any(p => Math.abs(p.x - q) < 0.8);
            int n = 0; for (double q = -4; q < end + 9; q += rand(1.0, 1.7), n++) if (!near(q)) props.Add(new Prop { s = W3.back[(n * 3 + (int)(q * 2)) % W3.back.Length < 0 ? 0 : (n * 3 + Math.max(0, (int)(q * 2))) % W3.back.Length], x = q, k = rand(0.85, 1.1) });
            for (double q = -4; q < end + 9; q += rand(0.9, 1.7), n++) props.Add(new Prop { s = W3.front[n % W3.front.Length], x = q, k = rand(0.3, 1), front = true });
            for (int i = 0; i < 3; i++) pals.Add(new Pal { e = ps[i % ps.Count], x = end + 2.9 + i * 0.62, met = true });
            cx = 0; cy = 0; vx = 0; vy = 0; tilt = 0; spin = 0; camH = 0; loopA = -1; air = false; over = false; got = 0; nextLoop = 0; idle = 0; push = 0; solved = false; go(Phase.Drive);
            say("Drž prst a jeď!"); if (soundOn) playReal("drive", 0.35);
        }
        static int pickOther(int prev) { int q; do q = (int)(Math.random() * 3); while (q == prev); return q; }

        void step(double dt)
        {
            push = Math.max(0, push - dt); honk = Math.max(0, honk - dt); idle = held.Count > 0 ? 0 : idle + dt;
            bool gas = held.Count > 0 || push > 0, busy = air || loopA >= 0 || ramps.Any(r => cx > r - 1.3 && cx < r + 0.1); double want = over ? (cx < end + 1.7 ? Math.max(0.25, (end + 1.75 - cx) * 1.5) : 0) : gas ? 2.15 : 0;
            if (busy && !over) want = Math.max(want, 1.95);
            vx += (want - vx) * Math.min(1, dt * (want > vx ? 2.6 : over ? 5 : 1.5)); if (vx < 0.01) vx = 0; spin += vx * dt / 0.12;
            if (loopA >= 0)
            {
                loopA += Math.max(1.9, vx) * dt / (R - LANE) * 0.92; double rr = R;
                if (loopA >= Math.PI * 2) { cx = loopX + 0.001; cy = 0; vy = 0; tilt = 0; loopA = -1; tone(1047, 0.5, "bell", 0.12); }
                else { cx = loopX + Math.sin(loopA) * rr; cy = R - Math.cos(loopA) * rr; tilt = -loopA; }
            }
            else
            {
                double was = cx, h0 = height(cx); cx += vx * dt; double h1 = height(cx);
                double hit = loops.FirstOrDefault(l => was < l && cx >= l); if (hit > 0) { loopA = 0; loopX = hit; vx = Math.max(vx, 1.95); air = false; cy = 0; for (int i = 0; i < 9; i++) tone(330 * Math.pow(2, i / 7.0), 0.22, "sine", 0.1, 0, i * 0.13); say("Juchú!"); }
                else
                {
                    vy -= 5.6 * dt; double yb = cy + vy * dt; double slope = Math.max(-1.2, Math.min(1.2, dt > 0 ? (h1 - h0) / dt : 0));
                    if (yb > h1 + 0.012 && vx > 0.4) { if (!air && yb > h1 + 0.05) { air = true; boingSound(); } cy = yb; }
                    else { if (air) { air = false; tone(150, 0.16, "sine", 0.2, 90); puff(6); } cy = h1; vy = slope; }
                    double a = air ? Math.max(-0.45, Math.min(0.45, -vy * 0.2)) : -Math.atan2(height(cx + 0.28) - height(cx - 0.28), 0.56); if (!air && ramps.Any(r => Math.abs(cx - r) < 0.35)) a = -0.35; tilt += (a - tilt) * Math.min(1, dt * 9);
                }
                foreach (var s in spots) if (!s.used && cx > s.x && was <= s.x + 0.2 && !air) { s.used = true; s.joy = 1; if (s.spring) { vy = 2.75; cy += 0.06; air = true; vx = Math.max(vx, 1.9); boingSound(); say("Hop!"); } else { tone(900, 0.18, "sine", 0.1, 300); tone(500, 0.25, "soft", 0.12, 200, 0.05); for (int i = 0; i < 16; i++) particles.Add(new Particle { x = sx(cx) + rand(-L * 0.4, L * 0.4), y = sy(cy), vx = rand(-190, 190), vy = -rand(160, 420), g = 900, life = 1, size = rand(7, 14), color = pick(new[] { "#7fd4ff", "#bfeaff", "#4fb8f5" }) }); } }
            }
            foreach (var s in spots) s.joy = Math.max(0, s.joy - dt * 1.4);
            double mx = cx + Math.sin(tilt) * 0.3, my = cy + Math.cos(tilt) * 0.3;
            foreach (var s in stars) if (!s.got && Math.hypot(s.x - mx, s.y - my) < 0.52) { s.got = true; got++; mallet(523.25 * Math.pow(2, new[] { 0, 2, 4, 7, 9 }[got % 5] / 12.0)); burst(sx(s.x), sy(s.y), "#ffd23f", 7, 170); }
            foreach (var f in finds) { if (f.fly < 0 && cx > f.x - 0.35) { f.fly = 0; f.fx = sx(f.x); f.fy = sy(f.y); chime(); say(nameOf(f.e) + "!", true); burst(f.fx, f.fy, "#ffffff", 16, 260); } else if (f.fly >= 0 && f.fly < 1) f.fly = Math.min(1, f.fly + dt * 0.75); }
            foreach (var p in pals) { p.joy = Math.max(0, p.joy - dt * 0.6); if (!p.met && cx > p.x - 1) { p.met = true; p.joy = 1; toot(); } }
            if (!over && cx > end) { over = true; held.Clear(); fanfare(); confetti(6); say("Hurá, jsme v cíli!", true); foreach (var p in pals) if (p.x > end) p.joy = 3; later(() => confetti(5), 900); later(startShadows, 3600); }
            camH += (height(cx) - camH) * Math.min(1, dt * 2.5); if (air && cy > camH) camH += (cy * 0.35 - camH * 0.35) * Math.min(1, dt * 2);
        }
        void puff(int n) { for (int i = 0; i < n; i++) particles.Add(new Particle { x = sx(cx) + rand(-L * 0.35, L * 0.35), y = sy(cy), vx = rand(-90, 60), vy = -rand(10, 70), g = -10, life = 0.8, size = rand(9, 17), color = "rgba(255,255,255,.7)" }); }
        void toot() { if (honk > 0) return; honk = 2.2; if (!playReal(ToonCar.SOUNDS[car], 0.5)) { tone(440, 0.18, "triangle", 0.15); tone(440, 0.28, "triangle", 0.15, 0, 0.24); } }

        // world -> screen
        double carX => W * (W > H ? 0.33 : 0.36);
        double camX => loopA >= 0 ? loopX + loopA / (Math.PI * 2) * 0.001 : cx;
        double groundY => H * (W > H ? 0.7 : 0.62);
        double sx(double x) => carX + (x - camSm) * L;
        double sy(double y) => groundY - (y - camH) * L + LANE * L;
        double camSm;

        public override void update(double dt)
        {
            phT += dt; garSlide *= Math.max(0, 1 - dt * 7);
            if (ph == Phase.Drive) { int n = dt > 0.02 ? 2 : 1; for (int i = 0; i < n && ph == Phase.Drive; i++) step(dt / n); camSm = camX; if (idle > 7 && !over) { idle = 0; say("Drž prst a jeď!"); } }
            foreach (var i in items) i.snap = Math.max(0, i.snap - dt * 2.5);
            if (ph == Phase.Shadows) foreach (var i in items) if (!i.done && i != drag) { i.x += (i.hx - i.x) * Math.min(1, dt * 9); i.y += (i.hy - i.y) * Math.min(1, dt * 9); }
        }

        // ---------- pictures kept in small layers (1 unit = L pixels, origin at the bottom centre) ----------
        readonly Dictionary<string, (Img img, double w, double h)> sprites = new Dictionary<string, (Img, double, double)>(); double spriteL;
        void clearSprites() { foreach (var s in sprites.Values) (s.img as Layer)?.Release(); sprites.Clear(); }
        void sprite(string n, double x, double y, double k = 1)
        {
            if (Math.abs(spriteL - L * DPR) > 0.5) { clearSprites(); spriteL = L * DPR; }
            if (!sprites.TryGetValue(n, out var s))
            {
                double w = 1.7, h = 2.1; double px = Math.min(L * DPR, 330); var l = new Layer((int)(w * px), (int)(h * px)); var main = ctx; ctx = l.x;
                try { ctx.ResetState(); ctx.setTransform(px / 100, 0, 0, px / 100, w * px / 2, (h - 0.12) * px); paintProp(n); } finally { ctx.ResetState(); ctx = main; }
                l.Freeze(); s = (l, w, h); sprites[n] = s;
            }
            double q = L * k; ctx.drawImage(s.img, x - s.w * q / 2, y - (s.h - 0.12) * q, s.w * q, s.h * q);
        }
        static void swirl(double x, double y, double r, string a, string b) { flat(x, y, r, r, a); ctx.beginPath(); for (int i = 0; i <= 44; i++) { double q = i / 44.0, an = q * Math.PI * 5; double px = x + Math.cos(an) * r * 0.86 * q, py = y + Math.sin(an) * r * 0.86 * q; if (i == 0) ctx.moveTo(px, py); else ctx.lineTo(px, py); } ctx.lineWidth = r * 0.17; ctx.lineCap = "round"; ctx.strokeStyle = b; ctx.stroke(); flat(x - r * 0.45, y - r * 0.5, r * 0.2, r * 0.12, "rgba(255,255,255,.7)", -0.7); }
        static void lolly(string a, double h, double r) { box(-3.5, -h, 7, h, 3, "#ffffff"); swirl(0, -h, r, a, "#ffffff"); }
        static void palm(double k) { ctx.beginPath(); ctx.moveTo(-9, 0); ctx.quadraticCurveTo(4, -60 * k, 14, -122 * k); ctx.lineTo(23, -120 * k); ctx.quadraticCurveTo(14, -55 * k, 8, 0); ctx.closePath(); ctx.fillStyle = "#b87a44"; ctx.fill(); foreach (var (a, c) in new[] { (-2.9, "#2fa65a"), (-0.2, "#2fa65a"), (-2.35, "#3fc46a"), (-0.8, "#3fc46a"), (2.85, "#37b562"), (0.3, "#37b562") }) { ctx.save(); ctx.translate(18, -122 * k); ctx.rotate(a); ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(28, -20, 56, 5); ctx.quadraticCurveTo(26, 5, 0, 7); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); ctx.restore(); } flat(14, -115 * k, 6, 6, "#8a5230"); flat(24, -113 * k, 6, 6, "#9c6038"); }
        static void acacia() { line("#8a5a35", 9, 0, 0, 2, -58, -24, -94); line("#8a5a35", 7, 2, -52, 28, -96); foreach (var (x, y, rx, ry, c) in new[] { (-28.0, -100.0, 40.0, 14.0, "#7fae35"), (30.0, -104.0, 40.0, 14.0, "#8dbd3e"), (2.0, -114.0, 46.0, 15.0, "#a2cf4b") }) flat(x, y, rx, ry, c); }
        static void cactus() { box(-9, -72, 18, 74, 9, "#4fae52"); line("#4fae52", 12, -9, -28, -26, -30, -26, -48); line("#4fae52", 12, 9, -36, 26, -38, 26, -58); for (int i = 0; i < 4; i++) line("#a6e08a", 1.8, -2, -60 + i * 15, 2, -57 + i * 15); flat(0, -74, 7, 5, "#ff6fa8"); }
        static void paintProp(string n)
        {
            switch (n)
            {
                case "tree": tree(0, 0, 62); break; case "tree2": tree(0, 0, 46, "#5bcf4a"); break; case "pine": pine(0, 0, 92, false); break; case "snowpine": pine(0, 0, 92, true, "#4aa7a0"); break; case "snowpine2": pine(0, 0, 62, true, "#5bb8b0"); break;
                case "bush": bush(0, -10, 24); break; case "snowbush": bush(0, -10, 20, "#5bb8b0"); flat(0, -30, 13, 7, "#ffffff"); flat(-17, -17, 9, 5, "#ffffff"); flat(17, -17, 9, 5, "#ffffff"); break; case "flower": line("#4fae3a", 4, 0, 0, 0, -22); flower(0, -26, 9, "#ffffff"); line("#4fae3a", 4, 18, 0, 18, -13); flower(18, -17, 7, "#ffc21a"); break;
                case "tulip": foreach (var (x, h, c) in new[] { (-10.0, 24.0, "#ff6fa8"), (10.0, 32.0, "#ff5a5a") }) { line("#4fae3a", 4, x, 0, x, -h); flat(x + 6, -h * 0.4, 7, 3, "#4fae3a", -0.7); poly(c, 3, x - 8, -h - 14, x - 3, -h - 8, x, -h - 15, x + 3, -h - 8, x + 8, -h - 14, x + 6, -h + 2, x - 6, -h + 2); } break;
                case "mushroom": Scenes.mushroom(0, 0, 34); break; case "lolly": lolly("#ff5f9e", 96, 34); break; case "lolly2": lolly("#8b6cf5", 70, 27); break;
                case "cone": poly("#e9a860", 0, -26, -52, 26, -52, 0, 2); line("#d08c44", 2.5, -14, -50, 8, -14); line("#d08c44", 2.5, 14, -50, -8, -14); flat(0, -62, 33, 22, "#ff9fc6"); flat(0, -84, 25, 20, "#fff3dc"); flat(0, -103, 17, 15, "#a6e8d8"); flat(2, -120, 6, 6, "#ff4b4b"); break;
                case "cane": ctx.lineCap = "round"; foreach (var (c, d) in new[] { ("#ffffff", false), ("#ff5a5a", true) }) { ctx.beginPath(); ctx.moveTo(8, 0); ctx.lineTo(8, -62); ctx.arc(-7, -62, 15, 0, Math.PI, true); ctx.lineWidth = 12; ctx.strokeStyle = c; if (d) { ctx.lineCap = "butt"; ctx.setLineDash(new double[] { 9, 9 }); } ctx.stroke(); } ctx.setLineDash(new double[0]); break;
                case "gum": case "gum2": string gc = n == "gum" ? "#ffd23f" : "#6fd8c0"; box(-13, -24, 26, 24, 11, gc); flat(-7, -4, 3, 3, "#ffffff"); flat(3, -8, 3, 3, "#ffffff"); flat(-2, -16, 3, 3, "#ffffff"); break;
                case "snowman": flat(0, -24, 27, 25, "#ffffff"); flat(0, -59, 19, 18, "#ffffff"); flat(-7, -62, 2.6, 3.2, INK); flat(7, -62, 2.6, 3.2, INK); poly("#ff8a1f", 0, -1, -59, -1, -54, 14, -55); box(-15, -47, 30, 8, 4, "#ff4b4b"); box(-14, -98, 28, 21, 4, "#7a5cf5"); box(-20, -80, 40, 6, 3, "#5a3fd0"); break;
                case "igloo": ctx.beginPath(); ctx.arc(0, 0, 56, Math.PI, 0); ctx.closePath(); ctx.fillStyle = "#eef7ff"; ctx.fill(); foreach (var y in new[] { -16.0, -34 }) line("#bcd8f2", 2.5, -Math.sqrt(56 * 56 - y * y) + 2, y, Math.sqrt(56 * 56 - y * y) - 2, y); foreach (var (x, y) in new[] { (-32.0, 0.0), (32.0, 0.0), (-16.0, -16.0), (16.0, -16.0), (0.0, -34.0) }) line("#bcd8f2", 2.5, x, y, x, y - 15); ctx.beginPath(); ctx.arc(0, 0, 21, Math.PI, 0); ctx.closePath(); ctx.fillStyle = "#4f7fb8"; ctx.fill(); break;
                case "snowball": flat(0, -10, 14, 12, "#ffffff"); flat(17, -6, 8, 7, "#ffffff"); flat(4, -4, 9, 5, "rgba(130,175,225,.35)"); break;
                case "palm": palm(1); break; case "palm2": palm(0.72); break; case "umbrella": line("#ffffff", 5, 0, 0, 0, -92); for (int i = 0; i < 6; i++) { ctx.beginPath(); ctx.moveTo(0, -100); ctx.arc(0, -52, 48, Math.PI + i * Math.PI / 6, Math.PI + (i + 1) * Math.PI / 6); ctx.closePath(); ctx.fillStyle = i % 2 == 0 ? "#ff5a5a" : "#ffffff"; ctx.fill(); } flat(0, -101, 4, 4, "#ffc62e"); break;
                case "castle": foreach (var (x, h, w) in new[] { (-28.0, 44.0, 24.0), (28.0, 44.0, 24.0), (0.0, 62.0, 34.0) }) { box(x - w / 2, -h, w, h, 3, x == 0 ? "#f0c06a" : "#e5b05a"); for (int i = 0; i < 3; i++) box(x - w / 2 + i * w * 0.36, -h - 7, w * 0.27, 9, 1, x == 0 ? "#f0c06a" : "#e5b05a"); } ctx.beginPath(); ctx.arc(0, -14, 9, Math.PI, 0); ctx.lineTo(9, 0); ctx.lineTo(-9, 0); ctx.closePath(); ctx.fillStyle = "#b07a34"; ctx.fill(); line("#8a5a35", 3, 0, -68, 0, -94); poly("#ff5a8a", 0, 0, -94, 20, -87, 0, -80); break;
                case "shell": ctx.beginPath(); ctx.moveTo(0, 0); ctx.arc(0, -4, 17, Math.PI, 0); ctx.closePath(); ctx.fillStyle = "#ff9fb8"; ctx.fill(); for (int i = -2; i <= 2; i++) line("#ffd3de", 2.4, 0, -2, i * 6.5, -16 + Math.abs(i) * 3); break;
                case "starfish": ctx.save(); ctx.translate(0, -13); ctx.rotate(0.2); starPath(0, 0, 16); ctx.lineJoin = "round"; ctx.lineWidth = 6; ctx.fillStyle = ctx.strokeStyle = "#ff8a4a"; ctx.fill(); ctx.stroke(); flat(-4, -1, 1.8, 2.2, INK); flat(4, -1, 1.8, 2.2, INK); ctx.restore(); break;
                case "stone": flat(0, -8, 19, 11, "#b0a79c"); flat(-4, -12, 11, 5, "#cfc7bc"); break; case "rock": flat(-10, -20, 36, 26, "#b98d62"); flat(22, -13, 24, 18, "#a67a52"); flat(-18, -32, 16, 8, "#d3aa7e"); break;
                case "acacia": acacia(); break; case "cactus": cactus(); break; case "drygrass": foreach (var (a, h) in new[] { (-14.0, 20.0), (-6.0, 30.0), (3.0, 34.0), (12.0, 24.0) }) line("#e8c84a", 4, a * 0.4, 0, a, -h); break;
                case "star": starPath(0, -26, 24); ctx.lineJoin = "round"; ctx.lineWidth = 8; ctx.fillStyle = ctx.strokeStyle = "#ff9d1f"; ctx.fill(); ctx.stroke(); starPath(0, -26, 21); ctx.lineWidth = 6; ctx.fillStyle = ctx.strokeStyle = "#ffcf2e"; ctx.fill(); ctx.stroke(); flat(-6, -33, 5, 3, "rgba(255,255,255,.85)", -0.5); break;
                case "spring": line("#8d86a5", 5, -18, -4, 18, -10, -18, -16, 18, -22); box(-30, -34, 60, 12, 6, "#ff5a8a"); box(-24, -32, 48, 4, 2, "#ffb0ca"); box(-28, -4, 56, 7, 3, "#5a5275"); break;
            }
        }

        // ---------- the land behind the road ----------
        void backdrop(double shift, bool still = false)
        {
            var l = LANDS[land]; double k = Math.min(W, H);
            cachedLayer("scene", "ride" + land, () => { vfill(0, 0, W, H, l.sky0, l.sky1); if (land != 1 && land != 4) flat(W * 0.84, H * 0.17, k * 0.085, k * 0.085, "rgba(255,240,150,.45)"); flat(W * 0.84, H * 0.17, k * 0.065, k * 0.065, land == 1 ? "#ffffff" : "#ffdd4d"); });
            for (int i = 0; i < 4; i++) { double x = ((i * 0.33 * W - shift * 0.08 - t * 3) % (W * 1.4) + W * 1.4) % (W * 1.4) - W * 0.2; cloud(x, H * (0.14 + (i * 7 % 4) * 0.055), k * (0.042 + (i % 3) * 0.012), land == 1 ? "#fff0f8" : "#ffffff"); }
            void wave(double y0, double amp, double per, double sh, string c) { double low = Math.min(H, groundY + L * 1.1); ctx.beginPath(); ctx.moveTo(0, low); for (double x = 0; x <= W + 24; x += 24) ctx.lineTo(x, y0 + Math.sin((x + sh) / per) * amp + Math.sin((x + sh) / per * 0.43 + 1) * amp * 0.7); ctx.lineTo(W + 24, low); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
            double lift = still ? 0 : camH * L * 0.25;
            if (land == 3) { ctx.fillStyle = l.far; ctx.fillRect(0, groundY - L * 1.05 + lift, W, L * 2.1); for (int i = 0; i < 9; i++) { double x = ((i * 197 - shift * 0.15 + t * 6) % (W + 80) + W + 80) % (W + 80) - 40; box(x, groundY - L * (0.95 - (i % 4) * 0.17) + lift, L * 0.22, 4, 2, "rgba(255,255,255,.6)"); } wave(groundY - L * 0.32 + lift, L * 0.05, L * 0.9, shift * 0.5, "#ffe39a"); }
            else { wave(groundY - L * 1.05 + lift, L * 0.16, L * 1.1, shift * 0.2, l.far); wave(groundY - L * 0.52 + lift, L * 0.17, L * 1.5, shift * 0.45, l.mid); }
        }
        void drawGo(double x, double y, double r, bool pressed)
        {
            double p = pressed ? 0.93 : 1 + Math.max(0, Math.sin(t * 5)) * (idle > 1.5 || ph == Phase.Garage ? 0.06 : 0); r *= p; flat(x, y + r * 0.1, r * 1.1, r * 1.1, "rgba(30,60,30,.22)"); flat(x, y, r * 1.1, r * 1.1, "#ffffff"); flat(x, y, r * 0.95, r * 0.95, "#28a51f"); flat(x, y - r * 0.05, r * 0.9, r * 0.88, "#45cf34"); flat(x - r * 0.3, y - r * 0.55, r * 0.32, r * 0.14, "rgba(255,255,255,.5)", -0.45);
            line("#ffffff", r * 0.24, x - r * 0.16, y - r * 0.36, x + r * 0.24, y, x - r * 0.16, y + r * 0.36);
        }
        (double x, double y, double r) goPos() { double r = Math.max(40, Math.min(W, H) * 0.11); return (W - r * 1.5, H - r * 1.45 - SAFE_B, r); }
        static void thing(string e, double x, double y, double s) { if (Toon.Has(e)) Toon.animal(e, x, y, s); else itemArt(e, x, y, s * 0.92); }
        string Col => ToonCar.COLORS[cols[car]];

        public override void draw()
        {
            if (ph == Phase.Lands) drawLands(); else if (ph == Phase.Garage) drawGarage(); else if (ph == Phase.Drive) drawDrive(); else drawShadows();
        }

        // ---------- 1. where to go ----------
        (double x, double y, double r) landPos(int i)
        {
            if (W > H) { double r = Math.min(W * 0.088, H * 0.2); return (W * (0.12 + i * 0.19), H * (i % 2 == 0 ? 0.49 : 0.63), r); }
            double q = Math.min(W * 0.2, H * 0.105); return (i == 4 ? W / 2 : W * (i % 2 == 0 ? 0.28 : 0.72), TOP + q * 1.95 + (i / 2) * (H - TOP - q * 1.8) / 3 + (i % 2) * q * 0.3, q);
        }
        void drawLands()
        {
            int keep = land; land = 0; cachedLayer("scene", "rideLands", () => vfill(0, 0, W, H, "#36b3ff", "#c8f1ff")); land = keep; for (int i = 0; i < 5; i++) cloud(((i * 0.27 + t * 0.006) % 1.3 - 0.15) * W, H * (0.2 + (i * 3 % 5) * 0.17), Math.min(W, H) * 0.06, "rgba(255,255,255,.75)");
            for (int i = 0; i < LANDS.Length; i++)
            {
                var (x, y0, r) = landPos(i); double y = y0 + Math.sin(t * 1.4 + i) * r * 0.05; var l = LANDS[i]; int j = i;
                cloud(x, y + r * 0.95, r * 0.66); flat(x, y + r * 0.06, r * 1.08, r * 1.08, "rgba(20,70,130,.25)"); flat(x, y, r * 1.08, r * 1.08, "#ffffff"); double L0 = L;
                ctx.save(); ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.clip(); var g = ctx.createLinearGradient(0, y - r, 0, y + r); g.addColorStop(0, l.sky0); g.addColorStop(0.7, l.sky1); ctx.fillStyle = g; ctx.fillRect(x - r, y - r, r * 2, r * 2);
                flat(x - r * 0.4, y + r * 0.95, r * 0.95, r * 0.75, l.far); flat(x + r * 0.35, y + r * 1.2, r * 1.2, r * 0.85, l.grass); ctx.restore();
                sprite(l.back[0], x - r * 0.52, y + r * 0.62, r / L0 * 0.75); thing(l.finds[0], x + r * 0.28, y + r * 0.22, r * 1.15);
                double fs = Math.max(16, r * 0.27); ctx.font = $"800 {fs}px \"Baloo 2\""; double tw = ctx.measureText(l.name).width + fs * 1.3; box(x - tw / 2, y + r * 0.86, tw, fs * 1.65, fs * 0.8, Toon.deep(new[] { "#5fbd2f", "#ff6fa8", "#4f9ff2", "#19b5cf", "#f08a2a" }[i], 0.05)); ctx.fillStyle = "#ffffff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(l.name, x, y + r * 0.86 + fs * 0.86);
                if (visited[i]) sprite("star", x + r * 0.78, y - r * 0.42, r / L0 * 0.85);
            }
        }

        // ---------- 2. the garage ----------
        double garL => Math.min(W * (W > H ? 0.36 : 0.56), H * 0.44); double garY => H * (W > H ? 0.64 : 0.56);
        (double x, double y, double r) dot(int i) { double r = Math.max(15, garL * 0.062); return (W / 2 + (i - 2.5) * r * 2.5, garY + garL * 0.2, r); }
        (double x, double y, double r) arrow(int d) { double r = Math.max(28, Math.min(W, H) * 0.07); return (W / 2 + d * Math.min(W / 2 - r - 10, garL * 0.92), garY - garL * 0.22, r); }
        void drawGarage()
        {
            double g = garL; cachedLayer("scene", "rideGarage", () =>
            {
                vfill(0, 0, W, H, "#8f7bea", "#b7a5fb"); double fl = garY + g * 0.12; for (double x = 0; x < W; x += g * 0.34) for (int r = 0; r < 9; r++) if ((r + (int)(x / g * 3)) % 3 == 0) box(x, r * g * 0.16 + 14, g * 0.22, g * 0.08, 6, "rgba(255,255,255,.09)");
                box(W / 2 - g * 0.78, garY - g * 1.02, g * 1.56, g * 1.2, 18, "#6d5bc4"); for (int i = 0; i < 9; i++) box(W / 2 - g * 0.7, garY - g * 0.94 + i * g * 0.115, g * 1.4, g * 0.075, 5, "#7f6cd6");
                vfill(0, fl, W, H - fl, "#ffc56b", "#f0a040"); ctx.fillStyle = "#ffd994"; ctx.fillRect(0, fl, W, 8);
                foreach (var (sd, n) in new[] { (-1, 0), (-1, 1) }) { double tx = W / 2 + sd * g * 1.22 + n * g * 0.17, ty = fl + g * 0.02 - n * g * 0.06; flat(tx, ty, g * 0.15, g * 0.15, "#4d4468"); flat(tx, ty, g * 0.08, g * 0.08, "#c9c2dc"); }
                box(W / 2 + g * 1.02, fl - g * 0.24, g * 0.32, g * 0.28, 8, "#ff5a5a"); box(W / 2 + g * 1.1, fl - g * 0.31, g * 0.16, g * 0.09, 8, "#d63c46"); box(W / 2 + g * 1.13, fl - g * 0.13, g * 0.1, g * 0.05, 3, "#ffd95a");
                poly("rgba(255,255,220,.22)", 0, W / 2 - g * 0.14, garY - g * 0.86, W / 2 + g * 0.14, garY - g * 0.86, W / 2 + g * 0.62, garY, W / 2 - g * 0.62, garY); poly("#5a4aa8", 0, W / 2 - g * 0.09, garY - g * 1.0, W / 2 + g * 0.09, garY - g * 1.0, W / 2 + g * 0.2, garY - g * 0.86, W / 2 - g * 0.2, garY - g * 0.86); flat(W / 2, garY - g * 0.86, g * 0.1, g * 0.03, "#fff6b8");
                box(W / 2 - g * 0.68, garY + g * 0.03, g * 1.36, g * 0.3, g * 0.1, "#7a6fa3"); flat(W / 2, garY + g * 0.03, g * 0.68, g * 0.12, "#ffb347"); flat(W / 2, garY + g * 0.02, g * 0.63, g * 0.1, "#dfe6f5");
            });
            double off = garSlide * W; ToonCar.draw(ToonCar.KINDS[car], Col, DRIVERS[driver], W / 2 + off, garY + g * 0.05 - Math.abs(Math.sin(Math.min(1, phT * 2) * Math.PI)) * g * 0.05, g, -off / g * 8, honk > 0.4);
            for (int i = 0; i < ToonCar.COLORS.Length; i++) { var d = dot(i); bool on = cols[car] == i; flat(d.x, d.y, d.r * (on ? 1.2 : 1.05), d.r * (on ? 1.2 : 1.05), on ? "#ffffff" : "rgba(43,35,64,.3)"); flat(d.x, d.y, d.r * 0.92, d.r * 0.92, ToonCar.COLORS[i]); flat(d.x - d.r * 0.3, d.y - d.r * 0.4, d.r * 0.26, d.r * 0.15, "rgba(255,255,255,.6)", -0.6); }
            foreach (var d in new[] { -1, 1 }) { var a = arrow(d); flat(a.x, a.y + 4, a.r, a.r, "rgba(43,35,64,.25)"); flat(a.x, a.y, a.r, a.r, "#ffffff"); flat(a.x, a.y, a.r * 0.86, a.r * 0.86, "#ff9a1f"); line("#ffffff", a.r * 0.22, a.x - d * a.r * 0.16, a.y - a.r * 0.36, a.x + d * a.r * 0.22, a.y, a.x - d * a.r * 0.16, a.y + a.r * 0.36); }
            var b = goPos(); drawGo(b.x, b.y, b.r, false);
        }

        // ---------- 3. the drive ----------
        void drawDrive()
        {
            var l = LANDS[land]; double u = L; backdrop(camSm * u); double x0 = camSm - carX / u - 0.1, x1 = x0 + W / u + 0.3; bool seen(double x, double m) => x > x0 - m && x < x1 + m;
            double top(double x) => sy(height(x)) - LANE * u;
            foreach (var p in props) if (!p.front && seen(p.x, 1.2)) sprite(p.s, sx(p.x), top(p.x) + 6, p.k);
            foreach (var lx in loops) if (seen(lx, 1.6))
                {
                    double X = sx(lx), Y = sy(R), r = (R + 0.02) * u; void ring(double rad, double w, string c) { ctx.beginPath(); ctx.arc(X, Y, rad, 0, Math.PI * 2); ctx.lineWidth = w; ctx.strokeStyle = c; ctx.stroke(); }
                    ring(r + u * 0.17, u * 0.2, l.grass2); ring(r + u * 0.14, u * 0.15, l.grass); ring(r, u * 0.2, l.rim); ring(r, u * 0.15, l.road); for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6 + 0.26; flat(X + Math.cos(a) * (r + u * 0.17), Y + Math.sin(a) * (r + u * 0.17), u * 0.045, u * 0.045, i % 2 == 0 ? "#ffffff" : "#ffd23f"); }
                }
            // the road: rim, surface and the grass in front of it, all following the hills
            var xs = new List<double>(); double st = 16 / u; for (double x = Math.floor(x0 / st) * st; x < x1; x += st) { xs.Add(x); foreach (var r in ramps) if (r >= x && r < x + st) { xs.Add(r); xs.Add(r + 0.021); } }
            // each band reaches only a little under the next one, so the screen is not painted over and over
            void strip(double dy, double dy2, string c) { ctx.beginPath(); foreach (var x in xs) ctx.lineTo(sx(x), top(x) + dy * u); if (dy2 > 9) { ctx.lineTo(sx(xs[xs.Count - 1]), H + 10); ctx.lineTo(sx(xs[0]), H + 10); } else for (int i = xs.Count - 1; i >= 0; i--) ctx.lineTo(sx(xs[i]), top(xs[i]) + dy2 * u); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
            strip(-0.02, 0.05, l.rim); strip(0.02, ROAD + 0.01, l.road);
            foreach (var x in Enumerable.Range((int)Math.floor(x0), (int)(x1 - x0) + 2)) { flat(sx(x + 0.2), top(x + 0.2) + u * 0.12, u * 0.035, u * 0.014, l.rim); flat(sx(x + 0.65), top(x + 0.65) + u * 0.29, u * 0.045, u * 0.016, l.rim); }
            strip(ROAD - 0.02, ROAD + 0.05, l.rim); strip(ROAD + 0.02, ROAD + 0.1, l.grass2); strip(ROAD + 0.07, 10, l.grass);
            if (seen(end, 1)) { double fx = sx(end), fy = top(end); box(fx - u * 0.05, fy - u * 1.55, u * 0.09, u * 1.6, 5, "#ff5a5a"); for (int r = 0; r < 4; r++) for (int c = 0; c < 8; c++) box(fx + u * (0.03 + c * 0.13), fy - u * (1.52 - r * 0.1) + Math.sin(t * 4 + c * 0.6) * u * 0.02, u * 0.131, u * 0.101, 0.5, (r + c) % 2 == 0 ? "#3a3350" : "#ffffff"); }
            foreach (var p in pals) if (seen(p.x, 0.6)) { double hop = p.joy > 0 ? Math.abs(Math.sin(t * 8 + p.x)) * u * 0.12 : 0; Toon.animal(p.e, sx(p.x), top(p.x) - u * 0.2 - hop, u * 0.52, Math.min(1, p.joy)); }
            foreach (var s in spots) if (seen(s.x, 0.6)) { if (s.spring) sprite("spring", sx(s.x), sy(0) + u * 0.05 + (s.joy > 0 ? Math.sin(s.joy * 18) * u * 0.05 : 0), 0.9); else { flat(sx(s.x), sy(0) + u * 0.02, u * 0.36, u * 0.075, "#5bbcf2"); flat(sx(s.x) - u * 0.05, sy(0), u * 0.24, u * 0.04, "#9fdcff"); } }
            foreach (var s in stars) if (!s.got && seen(s.x, 0.3)) sprite("star", sx(s.x), sy(s.y) + u * 0.1 + Math.sin(t * 4 + s.x) * u * 0.02, 0.48);
            foreach (var f in finds) if (f.fly < 0 && seen(f.x, 0.6)) glow(f.e, sx(f.x), sy(f.y) + Math.sin(t * 3) * u * 0.04, u * 0.6);
            if (loopA < 0) { double sh = Math.max(0.3, 1 - (cy - height(cx)) * 0.6); flat(sx(cx), sy(height(cx)), u * 0.5 * sh, u * 0.045 * sh, "rgba(80,50,20,.22)"); }
            ToonCar.draw(ToonCar.KINDS[car], Col, DRIVERS[driver], sx(cx), sy(cy), u, spin, honk > 0.4, tilt);
            foreach (var p in props) if (p.front && seen(p.x, 1)) { double y = top(p.x) + u * (ROAD + 0.28 + p.k * 0.55); if (y < H + u) sprite(p.s, sx(p.x), y, 0.75 + p.k * 0.3); }

            // how far it is, and what has been found
            double bw = Math.min(420, W > 700 ? W * 0.42 : W - 222), bh = Math.max(16, u * 0.09), bx = W > 700 ? W / 2 - bw / 2 : 84, by = 38; box(bx - 4, by - bh / 2 - 4, bw + 8, bh + 8, bh, "#ffffff"); box(bx, by - bh / 2, bw, bh, bh / 2, "#ffd3e6"); double pr = Math.max(0.02, Math.min(1, cx / end)); box(bx, by - bh / 2, bw * pr, bh, bh / 2, "#ff6fa8");
            foreach (var f in finds) if (f.fly < 0) { flat(bx + bw * f.x / end, by, bh * 0.62, bh * 0.62, "#ffffff"); starPath(bx + bw * f.x / end, by, bh * 0.45); ctx.fillStyle = "#ffb81f"; ctx.fill(); }
            Toon.face(DRIVERS[driver], bx + bw * pr, by, bh * 2.5); double q = trayS; var t0 = tray(0); box(t0.x - q * 0.62, t0.y - q * 0.6, q * 3.44, q * 1.2, q * 0.35, "rgba(226,238,255,.9)");
            for (int i = 0; i < 3; i++) { var p = tray(i); if (finds[i].fly >= 1) thing(finds[i].e, p.x, p.y, q * 0.95); else { ctx.globalAlpha = 0.35; shadowOf(finds[i].e, p.x, p.y, q * 0.95); ctx.globalAlpha = 1; } }
            foreach (var (f, i) in finds.Select((f, i) => (f, i))) if (f.fly >= 0 && f.fly < 1) { double k = Math.max(0, f.fly * 1.5 - 0.5), e = k * k * (3 - 2 * k); var p = tray(i); glow(f.e, f.fx + (p.x - f.fx) * e, f.fy - u * 0.3 * Math.min(1, f.fly * 4) + (p.y - f.fy + u * 0.3) * e, u * 0.6 * (1 + 0.5 * Math.sin(Math.min(1, f.fly * 2.2) * Math.PI)) * (1 - e) + q * 0.95 * e); }
            var b = goPos(); if (!over) drawGo(b.x, b.y, b.r, held.Count > 0);
        }
        double trayS => Math.max(40, Math.min(W, H) * 0.095);
        (double x, double y) tray(int i) => (18 + trayS * (0.62 + i * 1.1), H - SAFE_B - trayS * 0.78);
        static void glow(string e, double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.rotate(t * 0.6); for (int i = 0; i < 8; i++) { ctx.rotate(Math.PI / 4); poly("rgba(255,255,255,.55)", 0, -s * 0.07, 0, s * 0.07, 0, s * 0.02, -s * 0.8, -s * 0.02, -s * 0.8); } ctx.restore(); flat(x, y, s * 0.56, s * 0.56, "rgba(255,255,255,.6)"); thing(e, x, y, s); }

        // ---------- 4. things to their shadows ----------
        static readonly Dictionary<string, Img> shades = new Dictionary<string, Img>();
        static void shadowOf(string e, double x, double y, double s)
        {
            string key = e + Math.round(s) + "|" + DPR;
            if (!shades.TryGetValue(key, out var im))
            {
                int px = (int)Math.ceil(s * 1.3 * DPR); var l = new Layer(px, px); var main = ctx; ctx = l.x; try { ctx.ResetState(); ctx.setTransform(DPR, 0, 0, DPR, 0, 0); thing(e, px / DPR / 2, px / DPR / 2, s); } finally { ctx.ResetState(); ctx = main; }
                l.Freeze(); im = new Img { tex = l.tex, premul = true, width = px, height = px, d = px / DPR, sil = true }; if (shades.Count > 40) shades.Clear(); shades[key] = im;
            }
            ctx.drawImage(im, x - im.d / 2, y - im.d / 2, im.d, im.d);
        }
        double itemS => Math.min(W * (W > H ? 0.19 : 0.27), H * 0.27);
        void startShadows()
        {
            items = finds.Select(f => new Item { e = f.e }).ToList(); solved = false; camH = 0; go(Phase.Shadows); placeItems(); foreach (var i in items) { i.x = i.hx; i.y = -itemS; }
            say("Kde je čí stín?");
        }
        int[] order = { 1, 2, 0 };
        void placeItems()
        {
            if (items.All(i => !i.done && i.hx == 0)) order = pick(new[] { new[] { 1, 2, 0 }, new[] { 2, 0, 1 }, new[] { 0, 2, 1 }, new[] { 2, 1, 0 }, new[] { 1, 0, 2 } });
            double gap = Math.min(W * 0.31, itemS * 1.5); for (int i = 0; i < items.Count; i++) { var it = items[i]; it.hx = W / 2 + (i - 1) * gap; it.hy = TOP + itemS * (W > H ? 0.72 : 1.0); it.sx = W / 2 + (order[i] - 1) * gap; it.sy = groundY - itemS * 0.12; if (it.done) { it.x = it.sx; it.y = it.sy; } }
        }
        void drawShadows()
        {
            var l = LANDS[land]; double u = L, y = groundY, s = itemS; backdrop(400, true); sprite(l.back[0], W * 0.07, y + 6, 1.15); sprite(l.back[1], W * 0.94, y + 6, 1.05);
            ctx.fillStyle = l.rim; ctx.fillRect(0, y - 4, W, H); ctx.fillStyle = l.road; ctx.fillRect(0, y + 4, W, u * ROAD - 8); ctx.fillStyle = l.grass2; ctx.fillRect(0, y + u * ROAD, W, H); ctx.fillStyle = l.grass; ctx.fillRect(0, y + u * ROAD + 8, W, H); for (int i = 0; i < 4; i++) sprite(l.front[i % l.front.Length], W * (0.1 + i * 0.27), y + u * (ROAD + 0.42 + (i % 2) * 0.16), 0.9);
            foreach (var i in items) if (!i.done) { bool near = drag == i && Math.hypot(i.x - i.sx, i.y - i.sy) < s * 0.6; flat(i.sx, i.sy, s * 0.56, s * 0.56, near ? "rgba(255,246,170,.95)" : "rgba(255,255,255,.72)"); ctx.globalAlpha = 0.72; shadowOf(i.e, i.sx, i.sy, s * 0.9); ctx.globalAlpha = 1; }
            foreach (var i in items.OrderBy(q => q == drag)) { double hop = solved ? Math.abs(Math.sin(t * 6 + i.sx)) * s * 0.12 : drag == null && !i.done && phT > 1.5 ? Math.sin(t * 3 + i.hx) * 4 : 0; if (i.done) flat(i.sx, i.sy, s * 0.56, s * 0.56, "rgba(255,246,170,.8)"); thing(i.e, i.x, i.y - hop, s * (i == drag ? 1.02 : 0.9) * (1 + i.snap * 0.15)); }
        }

        // ---------- fingers ----------
        public override void down(double x, double y, int id)
        {
            if (ph == Phase.Lands)
            {
                for (int i = 0; i < LANDS.Length; i++) { var p = landPos(i); if (!hitR(x, y, p.x, p.y + p.r * 0.2, p.r * 1.3)) continue; land = i; popSound(520 + i * 60); buzz(12); say(LANDS[i].name + "!", true); burst(p.x, p.y, "#ffffff", 14, 260); go(Phase.Garage); later(() => say("Vyber si auto!"), 1500); return; }
            }
            else if (ph == Phase.Garage)
            {
                var b = goPos(); if (hitR(x, y, b.x, b.y, b.r * 1.25)) { popSound(700); buzz(15); startDrive(); return; }
                foreach (var d in new[] { -1, 1 }) { var a = arrow(d); if (hitR(x, y, a.x, a.y, a.r * 1.35)) { car = (car + d + 6) % 6; garSlide = d * 0.55; phT = 0; popSound(440 + car * 50); say(ToonCar.NAMES[car], true); return; } }
                for (int i = 0; i < ToonCar.COLORS.Length; i++) { var d = dot(i); if (hitR(x, y, d.x, d.y, d.r * 1.3)) { cols[car] = i; mallet(523 + i * 70); burst(W / 2, garY - garL * 0.25, ToonCar.COLORS[i], 22, 300); return; } }
                if (Math.abs(x - W / 2) < garL * 0.55 && y > garY - garL * 0.75 && y < garY + garL * 0.08) { driver = (driver + 1) % DRIVERS.Length; phT = 0; toot(); burst(W / 2, garY - garL * 0.45, "#ffffff", 10, 200); say(nameOf(DRIVERS[driver]) + "!", true); }
            }
            else if (ph == Phase.Drive)
            {
                if (over) return; foreach (var p in pals) if (hitR(x, y, sx(p.x), sy(height(p.x)) - L * 0.4, L * 0.32)) { p.joy = 1.4; var a = ANIMALS.FirstOrDefault(q => q.e == p.e); if (a != null) animalSay(a); }
                held.Add(id); push = 0.7; if (vx < 0.3) { tone(140, 0.4, "triangle", 0.14, 260); puff(3); } buzz(8);
            }
            else if (!solved)
            {
                drag = items.Where(i => !i.done && hitR(x, y, i.x, i.y, itemS * 0.62)).OrderBy(i => Math.hypot(x - i.x, y - i.y)).FirstOrDefault(); if (drag == null) return; dragId = id; dragX = drag.x - x; dragY = drag.y - y; tone(600, 0.06, "sine", 0.08, 750); buzz(8);
            }
            else if (items.Any(i => hitR(x, y, i.x, i.y, itemS * 0.6))) boingSound();
        }
        public override void move(double x, double y, int id) { if (drag != null && id == dragId) { drag.x = Math.max(0, Math.min(W, x + dragX)); drag.y = Math.max(0, Math.min(H, y + dragY)); } }
        public override void up(int id)
        {
            held.Remove(id); if (drag == null || id != dragId) return; var d = drag; drag = null; double s = itemS;
            if (Math.hypot(d.x - d.sx, d.y - d.sy) < s * 0.62)
            {
                d.done = true; d.x = d.sx; d.y = d.sy; d.snap = 1; tone(880, 0.1, "triangle", 0.16); tone(1320, 0.14, "sine", 0.08, 0, 0.05); burst(d.sx, d.sy, "#ffd23f", 14, 240); say(nameOf(d.e) + "!", true); buzz(15);
                if (items.All(i => i.done)) { solved = true; visited[land] = true; later(() => { fanfare(); confetti(5); reward(); }, 700); later(() => { go(Phase.Lands); say("Kam pojedeme?"); }, 5600); }
            }
            else if (items.Any(i => i != d && !i.done && Math.hypot(d.x - i.sx, d.y - i.sy) < s * 0.55)) softNo();
        }
    }
}
