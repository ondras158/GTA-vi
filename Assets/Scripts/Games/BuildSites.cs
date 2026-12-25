using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    static class Ease
    {
        public static double S(double k) { k = Math.max(0, Math.min(1, k)); return k * k * (3 - 2 * k); }
        public static double L(double a, double b, double k) => a + (b - a) * k;
        public static void Thud() { noise(0.22, 0.3, 300); tone(90, 0.22, "sine", 0.3, 50); buzz(25); }
    }

    /// <summary>Jeřáb: the crane brings three floors and a roof; the windows go in by shape, then by colour.</summary>
    public sealed class CraneSite : Site
    {
        const double FW = 360, FH = 150; readonly Kit[] kits = new Kit[3]; int floor; double fly, S, S2, oy, cs, camS, camY; string who; string[] walls, guests;
        static readonly string[] CREW = { "🐻", "🐱", "🐼", "🦊" };
        double focus => area.y + area.h * 0.62;
        public override void start()
        {
            who = CREW[round % 4]; walls = shuffle(new[] { "#ffd0e0", "#bfe9ff", "#ffe39a", "#c9f2c0", "#dccfff" }).ToArray(); guests = shuffle(new[] { "🐰", "🐶", "🐸", "🐵", "🐭", "🦁", "🐯", "🐨" }.Where(e => Toon.Has(e))).ToArray();
            string[][] shapes = { new[] { "door", "square", "circle" }, new[] { "star", "heart", round % 2 == 0 ? "hex" : "triangle" }, new[] { "arch", "arch", "arch" } }; var cols = shuffle(new[] { "#ff5a4e", "#3d8bff", "#ffb81f", "#3cc46e", "#a066ff" });
            for (int f = 0; f < 3; f++)
            {
                var k = kits[f] = new Kit { hole = f == 2 ? "#5a6f98" : "#5b8fd0" }; var order = shuffle(new[] { 0, 1, 2 });
                for (int i = 0; i < 3; i++)
                {
                    string sh = shapes[f][order[i]], c = f == 2 ? cols[i] : cols[f]; double x = -115 + i * 115, y = -FH * f - FH / 2 - 4;
                    if (sh == "door") k.add("door", x, y + 14, 84, 122, () => BuildArt.door(84, 122, c)); else k.add("w" + f + i, x, y, 108, 108, () => BuildArt.window(sh, 41, c));
                }
                k.placed = _ => { if (kits[floor].done) { chime(); fly = -0.7; floor++; } };
            }
            // the floor sorted by colour: every empty place shows its colour
            fly = 0; say("Dej okna na místo.", true);
        }
        public override void layout()
        {
            S = Math.min(area.w * 0.8 / FW, area.h * 0.5 / FH); if (!wide) S = Math.min(area.w * 0.94 / FW, S * 1.2); S2 = Math.min(area.w * 0.8 / 420, (area.h - 26) / (FH * 3 + 130)); cs = Math.min(area.w * 0.2, area.h * 0.21); camS = floor > 3 ? S2 : S; camY = target(); foreach (var k in kits) k.res = S; apply(); for (int i = 0; i < 3; i++) kits[i].deal();
        }
        double target() => floor > 3 || (floor == 3 && fly >= 0.6) ? area.y + area.h - 14 : focus + (Math.min(floor, 3) * FH + FH / 2) * camS;
        void apply() { foreach (var k in kits) { k.S = camS; k.ox = ox; k.oy = camY; } }
        double ox => area.cx + (wide ? cs * 0.5 : cs * 0.12);
        public override void update(double dt)
        {
            bool fin = floor > 3 || floor == 3 && fly >= 0.6; double e = Math.min(1, dt * 4); camS += ((fin ? S2 : S) - camS) * e; camY += (target() - camY) * e; apply();
            if (floor <= 3 && fly < 1) { double b = fly; fly = Math.min(1, fly + dt / 1.9); if (b < 1 && fly >= 1) { Ease.Thud(); burst(ox, camY - floor * FH * camS, "#ffffff", 16, 200); if (floor == 3) { floor = 4; win(); } } }
            for (int i = 0; i < 3; i++) { kits[i].open = i == floor && fly >= 1; kits[i].update(dt); }
        }
        public override void draw()
        {
            // the town and the lawn sink away as the building grows
            double g0 = H * 0.72, off = camY - 12 * camS - g0; vfill(0, 0, W, H, "#5cc3ff", off < 0 ? "#4dbb3c" : "#5cc3ff"); if (off < 0) { ctx.fillStyle = "#4dbb3c"; ctx.fillRect(0, H * 0.6, W, H); }
            ctx.save(); ctx.translate(0, off); cachedLayer("scene", "crane", () => BuildArt.place(g0, false)); ctx.restore(); if (off > 0) { ctx.globalAlpha = Math.min(1, off / 60); vfill(0, off - 2, W, H * 0.4, "#5cc3ff", "rgba(92,195,255,0)"); ctx.globalAlpha = 1; } if (off > H * 0.25) for (int i = 0; i < 3; i++) cloud(((i * 0.4 + t * 0.008) % 1.3 - 0.15) * W, off - H * (0.1 + i * 0.22), Math.min(W, H) * 0.07);
            double gy = Math.max(H, camY), mx = area.x + cs * (wide ? 1.15 : 0.78), top = area.y + cs * 0.72, hy = top - cs * 0.42; BuildArt.crane(mx, top, cs, wide ? area.x + area.w - 6 : area.x + area.w, gy, who);
            // lawn moves with the building
            if (camY < H + 60) { flat(ox, camY + 6 * camS, FW * 0.62 * camS, 16 * camS, "rgba(30,90,40,.25)"); }
            int n = Math.min(3, floor);
            for (int f = 0; f <= n; f++)
            {
                bool air = f == floor && fly < 1; double k = air ? Math.max(0, fly) : 1, y = camY - f * FH * camS, dy = 0, rot = 0; if (air) { if (fly < 0) { continue; } double q = Ease.S(k); dy = -(1 - q) * (y - hy + FH * camS); rot = Math.sin(k * 11) * 0.07 * (1 - q); }
                ctx.save(); ctx.translate(ox, y + dy); ctx.rotate(rot); ctx.translate(-ox, -y);
                if (air) { double h = f == 3 ? 90 : FH, tY = y - h * camS, hk = Math.max(hy - dy + cs * 0.2, tY - cs * 0.75); BuildArt.hook(ox, hy - dy - 4, hk, cs); foreach (var d in new[] { -1, 1 }) line("#8f9bb8", cs * 0.035, ox, hk + cs * 0.08, ox + d * FW * 0.33 * camS, tY + 4); }
                if (f == 3) { var i = pic("roof", 420, 104, S, () => BuildArt.roof(420, 104, 250, "#ff6b5c")); ctx.save(); ctx.translate(ox, y - 50 * camS); ctx.scale(camS, camS); put(i, 0, 0, 420, 104); ctx.restore(); }
                else { int q = f; var i = pic("wall" + f, FW + 12, FH, S, () => BuildArt.wall(FW, FH, walls[q])); ctx.save(); ctx.translate(ox, y - FH / 2 * camS); ctx.scale(camS, camS); put(i, 0, 0, FW + 12, FH); ctx.restore(); kits[f].drawBuilt(); if (f == 2) hints(kits[f]); }
                ctx.restore();
            }
            if (won >= 0) for (int i = 0, g = 0; i < 9; i++) { var p = kits[i / 3].parts[i % 3]; if (p.key == "door") { double q = Ease.S((won - 0.4) * 1.5); if (q > 0) Toon.animal(who, Math.max(82 * camS, ox - 250 * camS * q), camY - 62 * camS - Math.abs(Math.sin(won * 6)) * 12, 150 * camS * Math.min(1, q * 1.4), 1); continue; } double up = Ease.S((won - 0.3 - g * 0.22) * 2.5); if (up > 0) { ctx.save(); ctx.translate(ox + p.x * camS, camY + p.y * camS); ctx.beginPath(); ctx.arc(0, 0, 31 * camS, 0, Math.PI * 2); ctx.clip(); Toon.face(guests[g % guests.Length], 0, (1 - up) * 60 * camS + Math.sin(t * 4 + g) * 2, 54 * camS); ctx.restore(); } g++; }
            if (floor < 3) kits[floor].drawTray();
        }
        /// <summary>A coloured rim shows which colour belongs where.</summary>
        void hints(Kit k) { foreach (var p in k.parts) if (!p.on) { ctx.save(); ctx.translate(k.ox + p.x * k.S, k.oy + p.y * k.S); ctx.scale(k.S, k.S); put(pic(p.key, p.w, p.h, k.res, p.paint), 0, 0, p.w, p.h); BuildArt.pane("arch", 31); ctx.fillStyle = "rgba(43,50,90,.45)"; ctx.fill(); ctx.restore(); } }
        public override void down(double x, double y, int id) { if (floor < 3) kits[floor].down(x, y, id); }
        public override void move(double x, double y, int id) { if (floor < 3) kits[floor].move(x, y, id); }
        public override void up(int id) { if (floor < 3) kits[floor].up(id); }
        public override void debug(string a) { int n = a == "end" ? 3 : a.Length > 0 ? a[a.Length - 1] - '0' : 0; if (a.StartsWith("fly")) { floor = n; fly = 0.45; return; } for (int i = 0; i < n; i++) { fly = 1; kits[i].auto(3); } fly = 1; if (n == 3) { floor = 3; fly = 0.95; } camY = target(); }
    }

    /// <summary>Bourání: a wrecking ball knocks the old house down, a bulldozer clears it away and a new shop is put together.</summary>
    public sealed class WreckSite : Site
    {
        sealed class Chunk { public int c, r, n; public double x, y, w, h, vx, vy, rot, vr, floor, crack, jolt, wait; public bool free, still; public double[] p; }
        sealed class Bit { public int k, n; public double x, y, vx, vy, rot, vr, s; public bool still; }
        sealed class Puff { public double x, y, vx, vy, r, life, max; }
        const double BACK = 0.3, HIT = 0.5, STAY = 0.57, END = 2.1; const int C = 4, R = 4;
        List<Chunk> chunks; readonly List<Bit> bits = new List<Bit>(); readonly List<Puff> puffs = new List<Puff>(); readonly List<(double x, double y, double t)> flashes = new List<(double, double, double)>(), trail = new List<(double, double, double)>();
        Kit kit; BuildArt.Theme th; double S, ox, oy; int phase; double T, ball = -1, bx, by, fx, fy, dozer, quiet, away, shake, dust; bool hit; string who, boss;
        public override void start()
        {
            th = BuildArt.THEMES[round % 3]; who = new[] { "🐱", "🐵", "🐼" }[round % 3]; boss = new[] { "🐻", "🦊", "🐶" }[round % 3]; phase = 0; chunks = new List<Chunk>();
            // the house is cut into jagged pieces: corners and the middles of the edges are moved a little, neighbours share them
            var v = new (double x, double y)[C + 1, R + 1]; var mh = new (double x, double y)[C + 1, R + 1]; var mv = new (double x, double y)[C + 1, R + 1]; double j(bool inside, double a) => inside ? rand(-a, a) : 0;
            for (int i = 0; i <= C; i++) for (int k = 0; k <= R; k++) v[i, k] = (-206 + i * 103 + j(i > 0 && i < C, 18), -196 + k * 97 + j(k > 0 && k < R, 16));
            for (int i = 0; i <= C; i++) for (int k = 0; k <= R; k++)
                {
                    if (i < C) mh[i, k] = ((v[i, k].x + v[i + 1, k].x) / 2 + rand(-12, 12), (v[i, k].y + v[i + 1, k].y) / 2 + j(k > 0 && k < R, 15));
                    if (k < R) mv[i, k] = ((v[i, k].x + v[i, k + 1].x) / 2 + j(i > 0 && i < C, 15), (v[i, k].y + v[i, k + 1].y) / 2 + rand(-12, 12));
                }
            for (int i = 0; i < C; i++) for (int k = 0; k < R; k++)
                {
                    var q = new[] { v[i, k], mh[i, k], v[i + 1, k], mv[i + 1, k], v[i + 1, k + 1], mh[i, k + 1], v[i, k + 1], mv[i, k] }; double x0 = q.Min(z => z.x), x1 = q.Max(z => z.x), y0 = q.Min(z => z.y), y1 = q.Max(z => z.y), cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
                    chunks.Add(new Chunk { c = i, r = k, n = chunks.Count, x = cx, y = cy, w = x1 - x0, h = y1 - y0, p = q.SelectMany(z => new[] { z.x - cx, z.y - cy }).ToArray() });
                }
            kit = new Kit { cap = 3 }; BuildArt.shop(kit, th); kit.placed = _ => { if (kit.done) { phase = 3; win(); } }; say("Zbourej starý dům!", true);
        }
        public override void layout() { S = Math.min(area.w * 0.92 / 440, (area.h - 34) / 425); ox = area.cx; oy = area.y + area.h - 26; kit.S = kit.res = S; kit.ox = ox; kit.oy = oy; kit.open = phase == 2; kit.deal(); }
        IEnumerable<Chunk> left => chunks.Where(c => !c.free);

        // ---------- the ball ----------
        double restX => wide ? Math.min(ox + 262 * S, W - 60 * S) : W - 52 * S; double tipY => wide ? area.y + 8 * S : Math.max(area.y + 8, oy - 610 * S); double restY => tipY + (wide ? 168 : 150) * S;
        (double x, double y) ballAt()
        {
            double tx = ox + bx * S, ty = oy + (by - 190) * S, kx = restX + 74 * S, ky = restY - 34 * S;
            if (ball < 0) return (restX + Math.sin(T * 1.7) * 7 * S, restY + Math.cos(T * 3.4) * 1.5 * S);
            if (ball < BACK) { double q = Ease.S(ball / BACK); return (Ease.L(fx, kx, q), Ease.L(fy, ky, q)); }
            if (ball < HIT) { double q = Math.pow((ball - BACK) / (HIT - BACK), 1.7); return (Ease.L(kx, tx, q), Ease.L(ky, ty, q) + Math.sin(q * Math.PI) * 46 * S); }
            if (ball < STAY) return (tx, ty);
            double w = ball - STAY; return (restX + (tx - restX) * Math.exp(-2.6 * w) * Math.cos(4.6 * w), restY + (ty - restY) * Math.exp(-4.2 * w));
        }
        void swing(double x, double y)
        {
            double u = (x - ox) / S, w = (y - oy) / S + 190; var c = left.OrderBy(z => Math.hypot(z.x - u, z.y - w)).First(); (fx, fy) = ballAt(); bx = c.x; by = c.y; ball = 0; hit = false; trail.Clear(); noise(0.3, 0.05, 350); tone(180, 0.28, "sine", 0.08, 260);
        }
        public override void down(double x, double y, int id)
        {
            idle = 0; if (phase == 2) { kit.down(x, y, id); return; }
            if (phase == 1) { playReal("horn", 0.5); return; }
            if (phase == 0 && (ball < 0 || ball > 0.85) && left.Any()) swing(x, y);
        }
        public override void move(double x, double y, int id) { if (phase == 2) kit.move(x, y, id); }
        public override void up(int id) { if (phase == 2) kit.up(id); }

        // ---------- breaking ----------
        void puff(double x, double y, int n, double spread, double r) { for (int i = 0; i < n && puffs.Count < 70; i++) { double m = rand(0.7, 1.35); puffs.Add(new Puff { x = x + rand(-spread, spread), y = y + rand(-spread, spread) * 0.6, vx = rand(-90, 90), vy = rand(-70, -8), r = r * rand(0.6, 1.15), life = m, max = m }); } }
        void scatter(double x, double y, int n, double force) { for (int i = 0; i < n && bits.Count < 46; i++) bits.Add(new Bit { n = bits.Count, k = y < -60 ? (i % 3 == 0 ? 2 : 1) : new[] { 0, 0, 2, 3, 4 }[(int)rand(0, 4.99)], x = x + rand(-26, 26), y = y + rand(-22, 22), vx = rand(-1, 0.75) * force, vy = rand(-1.1, -0.25) * force, vr = rand(-9, 9), rot = rand(0, 6), s = rand(0.75, 1.2) }); }
        void smash()
        {
            Ease.Thud(); noise(0.5, 0.35, 700); noise(0.25, 0.22, 2600, 0.04); tone(130, 0.35, "marimba", 0.2, 70); shake = 1; flashes.Add((bx, by, 0)); puff(bx, by, 9, 46, 34); scatter(bx, by, 9, 430);
            var near = left.OrderBy(z => Math.hypot(z.x - bx, z.y - by)).ToList(); for (int i = 0; i < near.Count; i++) { var c = near[i]; double d = Math.hypot(c.x - bx, c.y - by); c.jolt = Math.max(0, 1 - d / 330); if (i < 3) { free(c, true); c.wait = i * 0.05; } else if (d < 190) c.crack = Math.min(1, c.crack + 0.55); }
        }
        void free(Chunk c, bool hard)
        {
            c.free = true; c.vx = hard ? rand(-230, -40) + (c.x - bx) * 1.4 : rand(-30, 30); c.vy = hard ? rand(-250, -70) : 0; c.vr = rand(-2.6, 2.6); c.floor = 190 - rand(16, 42) - Math.max(0, 1 - Math.abs(c.x) / 200) * rand(0, 58);
            if (!hard) { c.wait = rand(0.08, 0.26); c.vr = c.x > 0 ? 1.3 : -1.3; puff(c.x, c.y + c.h / 2, 2, 24, 20); }
        }
        public override void update(double dt)
        {
            T += dt; idle += dt; shake = Math.max(0, shake - dt * 2.6);
            if (ball >= 0) { ball += dt; if (ball > BACK && ball < STAY + 0.12) { var p = ballAt(); trail.Add((p.x, p.y, 0)); } if (ball >= HIT && !hit) { hit = true; smash(); } if (ball > END) ball = -1; }
            for (int i = trail.Count - 1; i >= 0; i--) { var q = trail[i]; q.t += dt * 5; if (q.t > 1) trail.RemoveAt(i); else trail[i] = q; }
            for (int i = flashes.Count - 1; i >= 0; i--) { var q = flashes[i]; q.t += dt * 3.4; if (q.t > 1) flashes.RemoveAt(i); else flashes[i] = q; }
            for (int i = puffs.Count - 1; i >= 0; i--) { var p = puffs[i]; p.life -= dt; p.x += p.vx * dt; p.y += p.vy * dt; p.vx *= 1 - Math.min(1, dt * 1.8); if (p.life <= 0) puffs.RemoveAt(i); }
            foreach (var b in bits) if (!b.still) { b.vy += 1300 * dt; b.x += b.vx * dt; b.y += b.vy * dt; b.rot += b.vr * dt; if (b.y > 182 && b.vy > 0) { b.y = 182; if (b.vy > 170) { b.vy *= -0.38; b.vx *= 0.6; b.vr *= 0.5; } else b.still = true; } }
            foreach (var c in chunks)
            {
                c.jolt = Math.max(0, c.jolt - dt * 2.2); if (!c.free || c.still) continue; if (c.wait > 0) { c.wait -= dt; c.rot += c.vr * 0.05 * dt * 8; continue; }
                c.vy += 1500 * dt; c.x += c.vx * dt; c.y += c.vy * dt; c.rot += c.vr * dt; c.x = Math.max(-240, Math.min(225, c.x));
                if (c.y > c.floor && c.vy > 0) { c.y = c.floor; if (c.vy > 260) { shake = Math.max(shake, 0.35); c.vy *= -0.22; c.vx *= 0.4; c.vr *= 0.35; noise(0.14, 0.14, 400 + c.r * 200); puff(c.x, 182, 4, 40, 27); scatter(c.x, 160, 2, 210); } else c.still = true; }
            }
            // what has lost its support cracks and comes down as well
            foreach (var c in chunks) if (!c.free && c.r < R - 1 && chunks.First(z => z.c == c.c && z.r == c.r + 1) is var u && u.free && u.y > c.y + 104) free(c, false);
            if (phase == 0 && !left.Any()) { quiet += dt; if (quiet > 0.9) away += dt * (0.5 + away) * 1.6; if (quiet > 1.9) { phase = 1; dozer = W + 170 * S; playReal("tractor", 0.55); } }
            if (phase == 1)
            {
                away += dt * 2; dozer -= dt * (W + 420 * S) / 4.6; double blade = (dozer - 168 * S - ox) / S; bool push = false;
                foreach (var c in chunks) { double tx = blade - 24 - c.n % 4 * 21; if (c.x > tx) { push = true; c.x = tx; c.rot -= dt * 1.8; c.y += (150 - c.n % 5 * 24 - c.y) * Math.min(1, dt * 5); } }
                foreach (var b in bits) { double tx = blade - 6 - b.n % 6 * 19; if (b.x > tx) { push = true; b.x = tx; b.rot -= dt * 6; b.y += (180 - b.n % 7 * 13 - b.y) * Math.min(1, dt * 6); } }
                dust += dt; if (push && dust > 0.11) { dust = 0; puff(blade - 30, 176, 1, 34, 23); shake = Math.max(shake, 0.12); }
                if (dozer < -270 * S) { phase = 2; kit.open = true; bits.Clear(); say("Postav nový!", true); burst(ox, oy - 120 * S, "#ffffff", 20, 260); chime(); }
            }
            kit.update(dt);
        }

        // ---------- picture ----------
        void piece(Chunk c)
        {
            var q = c; Action<bool> cutout = clip => { ctx.beginPath(); for (int j = 0; j < q.p.Length; j += 2) if (j == 0) ctx.moveTo(q.p[0], q.p[1]); else ctx.lineTo(q.p[j], q.p[j + 1]); ctx.closePath(); if (clip) ctx.clip(); };
            var i = pic("ch" + c.n, c.w, c.h, S, () => { ctx.save(); cutout(true); ctx.translate(-q.x, -q.y); BuildArt.oldHouse(); ctx.restore(); });
            double jx = c.jolt * Math.sin(T * 55 + c.n) * 5 - c.jolt * 6; ctx.save(); ctx.translate(ox + (c.x + jx) * S, oy + (c.y - 190) * S); ctx.rotate(c.rot + c.jolt * Math.sin(T * 40 + c.n * 2) * 0.025); ctx.scale(S, S);
            put(i, 5, 5, c.w, c.h, c.r == 0 ? "#7a3c34" : "#96674a"); put(i, 0, 0, c.w, c.h);
            if (c.crack > 0 || c.free) { double k = c.free ? 1 : c.crack, a = c.n * 2.4; for (int m = 0; m < 2; m++) { double b = a + m * 2.5, r = 40 * k; line("rgba(80,45,35,.7)", 3, Math.cos(b) * 5, Math.sin(b) * 5, Math.cos(b + 0.5) * r * 0.45, Math.sin(b + 0.5) * r * 0.45, Math.cos(b + 0.1) * r * 0.7, Math.sin(b + 0.1) * r * 0.7, Math.cos(b + 0.35) * r, Math.sin(b + 0.35) * r); } }
            ctx.restore();
        }
        public override void draw()
        {
            cachedLayer("scene", "wreck", () => BuildArt.place(oy - 12, false)); double gone = away * away * W * 0.35; var B = ballAt(); B.x += gone; ctx.save(); if (shake > 0) ctx.translate(Math.sin(t * 70) * shake * 6, Math.cos(t * 60) * shake * 5);
            double near = Math.max(0, Math.min(1, (restX + gone - B.x) / (restX - ox + 200 * S))), tipX = Ease.L(restX + gone, B.x, 0.42 * near), tY = tipY + near * 14 * S;
            if (phase == 0 || phase == 1 && gone < W) { double mx = (wide ? Math.min(W - 84 * S, ox + 392 * S) : W - 4 * S) + gone; flat(mx, oy + 4 * S, 112 * S, 11 * S, "rgba(30,90,40,.28)"); BuildArt.wrecker(mx, oy + 5 * S, S * 0.98, tipX, tY, boss, -gone / 16); }
            flat(ox, oy + 2, 235 * S, 15 * S, "rgba(30,90,40,.25)");
            if (phase == 0 && !chunks.Any(c => c.free || c.crack > 0 || c.jolt > 0)) { ctx.save(); ctx.translate(ox, oy - 190 * S); ctx.scale(S, S); put(pic("old", 412, 392, S, () => BuildArt.oldHouse()), 0, 0, 412, 392); ctx.restore(); }
            else if (phase < 2) { foreach (var c in chunks) if (!c.free) piece(c); foreach (var c in chunks) if (c.free) piece(c); }
            foreach (var b in bits) { ctx.save(); ctx.translate(ox + b.x * S, oy + (b.y - 190) * S); ctx.rotate(b.rot); ctx.scale(S * b.s, S * b.s); int k = b.k; put(pic("bit" + k, 50, 30, S, () => BuildArt.bit(k)), 0, 0, 50, 30); ctx.restore(); }
            if (phase >= 2) kit.drawBuilt();
            if (phase == 1) { flat(dozer, oy + 9 * S, 130 * S, 11 * S, "rgba(30,90,40,.28)"); BuildArt.dozer(dozer, oy + 8 * S, S * 1.15, T * 4, who); }
            // dust: all the shaded sides first, so the puffs join into one cloud
            for (int l = 0; l < 3; l++) foreach (var p in puffs) { double k = p.life / p.max, r = p.r * (k > 0.45 ? 1.5 - 0.5 * k : 1.275 * Math.sqrt(k / 0.45)) * S, X = ox + p.x * S, Y = oy + (p.y - 190) * S; ctx.globalAlpha = 0.94; if (l == 0) flat(X, Y, r, r, "#dfcba9"); else if (l == 1) flat(X - r * 0.08, Y - r * 0.12, r * 0.86, r * 0.84, "#f1e3c8"); else flat(X - r * 0.2, Y - r * 0.28, r * 0.52, r * 0.46, "#fdf6e6"); }
            ctx.globalAlpha = 1;
            if (won >= 0) { double k = Ease.S(won * 1.6); Toon.animal(th.who, ox - 6 * S, oy - 34 * S - Math.abs(Math.sin(won * 6)) * 16 * S, 150 * S * k, 1); }
            if (phase == 0 || phase == 1 && gone < W)
            {
                double r = 46 * S, a = Math.atan2(B.y - tY, B.x - tipX) - Math.PI / 2; foreach (var q in trail) { ctx.globalAlpha = (1 - q.t) * 0.22; flat(q.x, q.y, r * (1 - q.t * 0.3), r * (1 - q.t * 0.3), "#ffffff"); } ctx.globalAlpha = 1;
                double sx = B.x + Math.sin(a) * r * 1.4, sy = B.y - Math.cos(a) * r * 1.4; BuildArt.chain(tipX, tY, sx, sy, S); BuildArt.wreckBall(B.x, B.y, r, a);
            }
            foreach (var f in flashes) BuildArt.bang(ox + f.x * S, oy + (f.y - 190) * S, 88 * S, f.t);
            ctx.restore();
            if (phase == 0 && ball < 0 && idle > 0.6) { var c = left.OrderBy(z => Math.hypot(z.x, z.y)).FirstOrDefault(); if (c != null) { double cx = ox + c.x * S, cy = oy + (c.y - 190) * S, p = 1 + Math.sin(t * 5) * 0.12; flat(cx, cy, 25 * U * p, 25 * U * p, "rgba(255,255,255,.85)"); flat(cx, cy, 18 * U * p, 18 * U * p, "#ff4b4b"); flat(cx, cy, 8 * U * p, 8 * U * p, "#ffffff"); if (idle > 3.5) BuildArt.hand(cx + 4, cy + 4 + Math.abs(Math.sin(t * 4)) * 14); } }
            if (phase == 2) kit.drawTray();
        }
        public override void debug(string a)
        {
            if (a == "swing") { bx = 60; by = -60; fx = restX; fy = restY; ball = 0.12; return; }
            if (a == "mid") { swing(ox + 90 * S, oy - 250 * S); ball = HIT - 0.01; return; }
            foreach (var c in chunks) { c.free = c.still = true; c.y = 150 + c.r * 8; c.rot = c.c + c.r; } for (int i = 0; i < 5; i++) scatter(-160 + i * 80, 100, 6, 200);
            if (a == "doz") { phase = 1; away = 3; dozer = ox + 330 * S; return; } bits.Clear(); phase = 2; kit.open = true; kit.auto(a == "end" ? 7 : 3);
        }
    }

    /// <summary>Kostky: a picture put together from chunky toy bricks.</summary>
    public sealed class BlockSite : Site
    {
        static readonly string[][] MAPS = {
            new[] { "..AA..", ".AABB.", "CCDDBB", "CCDDEE", "FFGGEE", "FFGGEE" },
            new[] { "...A...", "...AB..", "...ABB.", "CCCADDD", ".CEEED." },
            new[] { "A.BB.C", "AABBCC", "ADDDDC", "EEFFGG", "EEFFGG" } };
        static readonly string[] COLS = { "#ff5a4e", "#ffc21a", "#3d8bff", "#3cc46e", "#a066ff", "#ff8a2a", "#ff7eb6" };
        const double Z = 60; Kit kit; string[] map; double S; int kind;
        public override void start()
        {
            kind = round % 3; map = MAPS[kind]; kit = new Kit(); int R = map.Length, C = map[0].Length; var cols = shuffle(COLS);
            foreach (char ch in string.Concat(map).Where(c => c != '.').Distinct().OrderBy(c => c))
            {
                var cells = new List<(int c, int r)>(); for (int r = 0; r < R; r++) for (int c = 0; c < C; c++) if (map[r][c] == ch) cells.Add((c, r));
                int c0 = cells.Min(z => z.c), c1 = cells.Max(z => z.c), r0 = cells.Min(z => z.r), r1 = cells.Max(z => z.r); var rel = cells.Select(z => (z.c - c0, z.r - r0)).ToList(); int w = c1 - c0 + 1, h = r1 - r0 + 1; string col = cols[ch - 'A'];
                int same = rel.Aggregate(w * 100 + h * 10, (s, z) => s * 31 + z.Item1 * 7 + z.Item2); kit.add("b" + ch, ((c0 + c1 + 1) / 2.0 - C / 2.0) * Z, ((r0 + r1 + 1) / 2.0 - R) * Z, w * Z, h * Z, () => BuildArt.brick(rel, w, h, Z, col), Math.abs(same % 1000000) + 5000);
            }
            kit.placed = _ => { if (kit.done) win(); }; say("Slož stavbu z kostek.", true);
        }
        public override void layout() { int R = map.Length, C = map[0].Length; S = Math.min(area.w * 0.86 / (C * Z), (area.h - 50) / (R * Z)); kit.S = kit.res = S; kit.ox = area.cx; kit.oy = area.y + area.h - 30; kit.deal(); }
        public override void update(double dt) { kit.update(dt); }
        public override void draw()
        {
            cachedLayer("scene", "blocks" + kind, () => { BuildArt.place(kit.oy - 14, kind != 1); if (kind == 1) { vfill(0, kit.oy - 40 * S, W, H, "#4fc3ff", "#1f7fe0"); } });
            double hop = won >= 0 ? Math.abs(Math.sin(won * 5)) * 14 : 0, tilt = won >= 0 && kind == 1 ? Math.sin(won * 3) * 0.05 : 0; if (kind != 1) flat(kit.ox, kit.oy + 3, map[0].Length * Z * S * 0.56, 13 * S, "rgba(150,90,20,.3)");
            ctx.save(); ctx.translate(kit.ox, kit.oy - (kind == 1 ? hop * 0.4 : hop)); ctx.rotate(tilt); ctx.translate(-kit.ox, -kit.oy); kit.drawBuilt();
            if (won >= 0)
            {
                double k = Math.min(1, won * 2); ctx.save(); ctx.translate(kit.ox, kit.oy); ctx.scale(S, S); ctx.globalAlpha = k; double fy = kind == 0 ? -170 : kind == 1 ? -92 : -150;
                foreach (var d in new[] { -1, 1 }) { flat(d * 40, fy, 24, 28, "#ffffff"); flat(d * 40 + 4, fy + 3, 14, 18, INK); flat(d * 40 + 9, fy - 4, 5, 6, "#ffffff"); flat(d * 82, fy + 26, 15, 10, "rgba(255,95,130,.6)"); } ctx.beginPath(); ctx.arc(0, fy + 22, 22, 0, Math.PI); ctx.closePath(); ctx.fillStyle = "#8f1f45"; ctx.fill(); flat(0, fy + 37, 11, 6, "#ff6f91"); ctx.globalAlpha = 1; ctx.restore();
            }
            ctx.restore();
            if (kind == 1) { for (int j = 0; j < 2; j++) { double y0 = kit.oy + (j * 24 - 24) * S; ctx.beginPath(); ctx.moveTo(0, H); for (double x = 0; x <= W + 16; x += 16) ctx.lineTo(x, y0 + Math.sin(x / 46 + t * (1.4 + j)) * 6 * S); ctx.lineTo(W + 16, H); ctx.closePath(); ctx.fillStyle = j == 0 ? "rgba(90,200,255,.55)" : "rgba(40,140,235,.65)"; ctx.fill(); } }
            kit.drawTray();
        }
        public override void down(double x, double y, int id) { kit.down(x, y, id); }
        public override void move(double x, double y, int id) { kit.move(x, y, id); }
        public override void up(int id) { kit.up(id); }
        public override void debug(string a) { kit.auto(a == "end" ? 99 : 3); }
    }

    /// <summary>Raketa: put it together, count down and fly among the stars.</summary>
    public sealed class RocketSite : Site
    {
        Kit kit; double S, T, rise; int phase, said; string who; readonly List<(double x, double y, double r, double v)> stars = new List<(double, double, double, double)>();
        public override double show => 4;
        public override void start() { who = new[] { "🐭", "🐰", "🐵", "🐱" }[round % 4]; kit = new Kit(); BuildArt.rocketKit(kit, round); kit.placed = _ => { if (kit.done) { phase = 1; T = -0.6; said = 4; } }; for (int i = 0; i < 46; i++) stars.Add((rand(0, 1), rand(0, 1), rand(2, 7), rand(0.3, 1.2))); say("Postav raketu!", true); }
        public override void layout() { S = Math.min(area.w * 0.8 / 280, (area.h - 46) / 432); kit.S = kit.res = S; kit.ox = area.cx; kit.oy = area.y + area.h - 34; kit.deal(); }
        public override void update(double dt)
        {
            kit.update(dt); T += dt;
            if (phase == 1) { int n = 3 - (int)Math.floor(T); if (T >= 0 && n < said && n > 0) { said = n; tone(523.25, 0.35, "marimba", 0.3); tone(1046.5, 0.3, "bell", 0.1); } if (T >= 3) { phase = 2; T = 0; noise(1.6, 0.35, 300); noise(2.4, 0.2, 700, 0.6); tone(110, 2.2, "sine", 0.2, 420); buzz(80); } }
            if (phase >= 2) { rise = Math.min(1, rise + dt / 2.6); if (phase == 2 && T > 5) { phase = 3; win(); } }
        }
        public override void draw()
        {
            double q = Ease.S(rise), gy = kit.oy + rise * rise * H * 1.3; cachedLayer("scene", "rocket", () => BuildArt.place(kit.oy - 14, true));
            if (phase >= 2)
            {
                ctx.save(); vfill(0, 0, W, H, "#3a2f8f", "#1f1a5c"); ctx.globalAlpha = 1 - q; ctx.translate(0, gy - kit.oy); cachedLayer("scene", "rocket", () => BuildArt.place(kit.oy - 14, true)); ctx.restore();
                foreach (var s in stars) { double y = (s.y * H + T * s.v * 260) % (H + 20) - 10; ctx.globalAlpha = q; starPath(s.x * W, y, s.r * (1 + Math.sin(t * 5 + s.x * 9) * 0.25)); ctx.fillStyle = s.r > 5 ? "#ffe07a" : "#ffffff"; ctx.fill(); }
                double py = (T * 60) % (H * 1.6) - H * 0.3, pr = Math.min(W, H) * 0.1; ctx.globalAlpha = q; Scenes.ball(W * 0.16, py, pr, pr, "#ffd2a0", "#ff9a5c", "#d1605a"); flat(W * 0.16, py, pr * 1.6, pr * 0.22, "rgba(255,240,190,.8)", -0.3); double my = (T * 45 + H * 0.5) % (H * 1.6) - H * 0.3; Scenes.ball(W * 0.86, my, pr * 0.8, pr * 0.8, "#fffbe0", "#ffe68a", "#e0b040"); ctx.globalAlpha = 1;
            }
            ctx.save(); double sh = phase == 2 && rise < 0.6 ? Math.sin(t * 60) * 3 : Math.sin(t * 2) * 6 * q; ctx.translate(sh, -Math.sin(rise * Math.PI) * area.h * 0.05 - q * area.h * 0.06); if (phase >= 2) ctx.rotate(0);
            if (phase < 2) { flat(kit.ox, kit.oy + 2, 150 * S, 16 * S, "#8f9bb8"); flat(kit.ox, kit.oy - 3, 146 * S, 14 * S, "#cbd5ea"); }
            if (phase >= 2) BuildArt.flame(kit.ox, kit.oy - 30 * S, 92 * S, Math.min(1, T * 2)); kit.drawBuilt();
            if (phase >= 1) { double k = Ease.S((phase == 1 ? T + 0.6 : 2) * 2); ctx.save(); ctx.translate(kit.ox, kit.oy - 262 * S); ctx.beginPath(); ctx.arc(0, 0, 31 * S, 0, Math.PI * 2); ctx.clip(); Toon.face(who, 0, (1 - k) * 60 * S + 3, 56 * S); ctx.restore(); }
            ctx.restore();
            if (phase == 1 && T >= 0) { double f = T % 1, z = Math.min(W, H) * 0.34 * (1.25 - f * 0.35); ctx.globalAlpha = Math.min(1, (1 - f) * 2.2); ctx.font = $"800 {Math.round(z)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.lineJoin = "round"; ctx.lineWidth = z * 0.14; ctx.strokeStyle = "#ffffff"; string s = "" + (3 - (int)T); ctx.strokeText(s, kit.ox, area.cy); ctx.fillStyle = new[] { "#ff5a4e", "#ffb21f", "#3cc46e" }[(int)T % 3]; ctx.fillText(s, kit.ox, area.cy); ctx.globalAlpha = 1; }
            kit.drawTray();
        }
        public override void down(double x, double y, int id) { if (phase >= 2) { burst(x, y, "#ffe07a", 14, 260); sparkleSound(); return; } kit.down(x, y, id); }
        public override void move(double x, double y, int id) { kit.move(x, y, id); }
        public override void up(int id) { kit.up(id); }
        public override void debug(string a) { kit.auto(a == "part" ? 3 : 99); if (a == "fly") { phase = 2; rise = 1; T = 3; } if (a == "count") T = 0.4; }
    }

    /// <summary>Obkresli: follow the dashed line on the blueprint and the building comes to life.</summary>
    public sealed class TraceSite : Site
    {
        int[] order; int n, at; double S, ox, oy, reveal = -1, S2; List<(double x, double y)> pts; bool held; double lx, ly; int pid = -1;
        public override void start() { int[][] sets = { new[] { 1, 0, 2 }, new[] { 0, 3, 2 }, new[] { 3, 1, 0 } }; order = sets[round % 3]; n = 0; load(); say("Jeď prstem po čáře.", true); }
        void load()
        {
            var p = BuildArt.PLANS[order[n]].p; pts = new List<(double, double)>(); int m = p.Length / 2; for (int i = 0; i < m; i++) { double x0 = p[i * 2], y0 = p[i * 2 + 1], x1 = p[(i + 1) % m * 2], y1 = p[(i + 1) % m * 2 + 1]; int k = (int)Math.max(1, Math.round(Math.hypot(x1 - x0, y1 - y0) / 6)); for (int j = 0; j < k; j++) pts.Add((x0 + (x1 - x0) * j / k, y0 + (y1 - y0) * j / k)); }
            pts.Add(pts[0]); at = 0;
        }
        public override void layout() { double top = wide && H < 520 ? 14 : TOP + 6, h = H - top - 22 - SAFE_B; S = Math.min((W - 40) / 330, h / 340); ox = W / 2; oy = top + h / 2; S2 = Math.min(W * 0.96 / 800, (H - TOP) * 0.62 / 270); }
        double tol => Math.max(38, 30 * S);
        void follow(double x, double y)
        {
            int best = at; for (int j = at + 1; j <= Math.min(pts.Count - 1, at + 13); j++) if (Math.hypot(ox + pts[j].x * S - x, oy + pts[j].y * S - y) < tol) best = j; if (best == at) return;
            for (int j = at + 1; j <= best; j++) if (j % 9 == 0) tone(440 * Math.pow(2, new[] { 0, 2, 4, 7, 9, 12, 14, 16 }[j / 9 % 8] / 12.0), 0.25, "pluck", 0.14); at = best; idle = 0;
            if (at == pts.Count - 1) { reveal = 0; held = false; chime(); burst(ox, oy, "#ffd12e", 30, 380); popSound(700); }
        }
        public override void down(double x, double y, int id) { if (reveal >= 0) { burst(x, y, "#ffffff", 6, 160); return; } held = true; pid = id; lx = x; ly = y; follow(x, y); }
        public override void move(double x, double y, int id) { if (!held || id != pid) return; int k = (int)Math.ceil(Math.hypot(x - lx, y - ly) / 12); double a = lx, b = ly; lx = x; ly = y; for (int i = 1; i <= k && held; i++) follow(a + (x - a) * i / k, b + (y - b) * i / k); }
        public override void up(int id) { if (id == pid) held = false; }
        public override void update(double dt) { idle += dt; if (reveal >= 0 && won < 0) { reveal += dt; if (reveal > 2) { if (n == 2) { win(); return; } n++; reveal = -1; load(); idle = 0; } } }
        Img art(int i) => pic("plan" + order[i], 270, 270, Math.max(S, S2), () => BuildArt.plan(BuildArt.PLANS[order[i]].id));
        void house(int i, double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); put(art(i), 0, 0, 270, 270); ctx.restore(); }
        public override void draw()
        {
            double gy = H * 0.8; cachedLayer("scene", "trace", () => BuildArt.place(H * 0.72, false));
            if (won >= 0) { for (int i = 0; i < 3; i++) { double x = W / 2 + (i - 1) * 262 * S2, k = Math.max(0, Math.min(1, won * 2 - i * 0.4)), s = S2 * (k <= 0 ? 0 : easeBack(k)); if (s > 0) { flat(x, gy + 2, 120 * s, 12 * s, "rgba(30,90,40,.3)"); house(i, x, gy - 130 * s, s); } } foreach (var (e, u, d) in new[] { ("🐰", 0.32, 0.0), ("🐻", 0.68, 1.0) }) Toon.animal(e, W * u, gy + 20 - Math.abs(Math.sin(t * 5 + d)) * 14, 130 * S2, 1); return; }
            double w = 320 * S, h = 320 * S; box(ox - w / 2, oy - h / 2 + 7, w, h, 26, "#1f57b5"); box(ox - w / 2, oy - h / 2, w, h, 26, "#3f8ff0"); box(ox - w / 2 + 9, oy - h / 2 + 9, w - 18, h - 18, 19, "#5aa5fa"); for (int i = 1; i < 8; i++) { line("rgba(255,255,255,.16)", 2, ox - w / 2 + w * i / 8, oy - h / 2 + 14, ox - w / 2 + w * i / 8, oy + h / 2 - 14); line("rgba(255,255,255,.16)", 2, ox - w / 2 + 14, oy - h / 2 + h * i / 8, ox + w / 2 - 14, oy - h / 2 + h * i / 8); }
            if (reveal >= 0) { double k = Math.min(1, reveal * 2.2); house(n, ox, oy, S * (0.8 + 0.2 * easeBack(k)) * (1 + Math.sin(reveal * 9) * 0.012)); return; }
            var p = BuildArt.PLANS[order[n]].p; ctx.save(); ctx.translate(ox, oy); ctx.scale(S, S); ctx.lineJoin = "round"; ctx.lineCap = "round"; BuildArt.planPath(p); ctx.fillStyle = "rgba(255,255,255,.14)"; ctx.fill(); ctx.lineWidth = 27; ctx.strokeStyle = "rgba(255,255,255,.45)"; ctx.stroke();
            BuildArt.planPath(p); ctx.lineWidth = 5; ctx.strokeStyle = "#ffffff"; ctx.setLineDash(new[] { 13.0, 13.0 }); ctx.stroke(); ctx.setLineDash(new double[0]);
            if (at > 0) { ctx.beginPath(); for (int i = 0; i <= at; i++) if (i == 0) ctx.moveTo(pts[0].x, pts[0].y); else ctx.lineTo(pts[i].x, pts[i].y); ctx.lineWidth = 22; ctx.strokeStyle = "#ffc21a"; ctx.stroke(); ctx.lineWidth = 8; ctx.strokeStyle = "#ffe58a"; ctx.stroke(); }
            var c = pts[at]; var f = pts[Math.min(at + 5, pts.Count - 1)]; double a = Math.atan2(f.y - c.y, f.x - c.x), z = 1 + Math.sin(t * 5) * 0.08; ctx.translate(c.x, c.y); flat(0, 3, 24 * z, 24 * z, "rgba(20,40,100,.3)"); flat(0, 0, 24 * z, 24 * z, "#ffffff"); flat(0, 0, 19 * z, 19 * z, "#ff6b4a"); ctx.rotate(a); poly("#ffffff", 5, 11, 0, -2, -10, -2, -4, -10, -4, -10, 4, -2, 4, -2, 10); ctx.restore();
            if (idle > 3 && !held) { int j = Math.min(pts.Count - 1, at + (int)(idle % 1.8 / 1.8 * 24)); BuildArt.hand(ox + pts[j].x * S, oy + pts[j].y * S); }
        }
        public override void debug(string a) { if (a == "end") { n = 2; load(); reveal = 1.9; } else if (a == "show") { n = a.Length % 3; load(); reveal = 0.8; } else if (a.Length == 1) { n = a[0] - '0'; load(); at = pts.Count / 3; } }
    }

    /// <summary>Dílna: saw a plank, hammer in the nails and paint a dog house.</summary>
    public sealed class FixSite : Site
    {
        int phase, colour; double S, ox, oy, cut, sy, ly, fall = -1, hit = -1, T; readonly int[] nails = { 3, 3, 3, 3 }; int nail; bool held; int pid = -1; double px, py; LayerRef bare; Cover cov; double lastSnd;
        static readonly (double x, double y)[] NAILS = { (-90, 0), (90, 0), (-84, 112), (84, 112) };
        public override void start() { colour = round % 4; say("Řež pilkou!", true); }
        public override void layout() { S = Math.min(area.w * 0.86 / 330, (area.h - 70) / 330); ox = area.cx; oy = area.y + area.h - 40 - 142 * S; if (!wide) oy = Math.min(oy, area.cy + 40 * S); if (phase == 2) prime(); }
        void prime()
        {
            bare = makeLayer(bare); var main = ctx; ctx = bare.x; try { ctx.save(); ctx.translate(ox, oy); ctx.scale(S, S); BuildArt.kennel(null); ctx.restore(); } finally { ctx = main; }
            cov = makeCover(ox - 135 * S, oy - 145 * S, 270 * S, 285 * S, (x, y) => { double u = (x - ox) / S, v = (y - oy) / S; return Math.abs(u) < 108 && v > -35 && v < 138 && !(Math.abs(u) < 46 && v > 10) || v <= -35 && v > -128 && Math.abs(u) < (v + 135) * 1.2; }, 13);
        }
        Rc pot(int i) { var r = Build.tray; return wide ? new Rc(r.x, r.y + r.h * i / 4, r.w, r.h / 4) : new Rc(r.x + r.w * i / 4, r.y, r.w / 4, r.h); }
        public override void down(double x, double y, int id)
        {
            idle = 0; if (phase == 2) for (int i = 0; i < 4; i++) if (pot(i).has(x, y)) { colour = i; popSound(480 + i * 70); return; }
            held = true; pid = id; px = x; py = ly = y;
            if (phase == 1 && hit < 0) { int b = -1; double bd = 1e9; for (int i = 0; i < 4; i++) if (nails[i] > 0) { double d = Math.hypot(x - ox - NAILS[i].x * S, y - oy - NAILS[i].y * S); if (d < bd) { bd = d; b = i; } } if (b >= 0 && bd < 130 * S) { nail = b; hit = 0; } }
            if (phase == 2) rub(x, y, x, y);
        }
        public override void move(double x, double y, int id)
        {
            if (!held || id != pid) return; idle = 0; double ox0 = px, oy0 = py; px = x; py = y;
            if (phase == 0 && fall < 0)
            {
                double d = Math.abs(y - oy0) + Math.abs(x - ox0) * 0.5; cut = Math.min(1, cut + d / (1500 * S)); sy = Math.max(-46, Math.min(46, sy + (y - oy0) / S)); if (now() - lastSnd > 130 && d > 2) { lastSnd = now(); noise(0.12, 0.16, y > oy0 ? 1400 : 1900); buzz(5); } if (Math.random() < 0.5) particles.Add(new Particle { x = ox + 46 * S, y = oy + (-30 + cut * 70) * S, vx = rand(-60, 60), vy = rand(20, 90), g = 500, life = 0.8, size = rand(4, 8), color = "#f2c78c" });
                if (cut >= 1) { fall = 0; held = false; Ease.Thud(); chime(); burst(ox + 46 * S, oy, "#f2c78c", 20, 260); }
            }
            if (phase == 2) rub(ox0, oy0, x, y);
        }
        public override void up(int id) { if (id == pid) held = false; }
        void rub(double x0, double y0, double x1, double y1)
        {
            double R = 34 * S; if (bare == null) return; var l = Wash.along(x0, y0, x1, y1, R * 0.5); Wash.erase(bare.x, l, R); foreach (var p in l) cov.mark(p.x, p.y, R * 1.35); if (now() - lastSnd > 160) { lastSnd = now(); noise(0.16, 0.08, 900); }
            if (cov.ratio() > 0.93) { phase = 3; held = false; win(); }
        }
        public override void update(double dt)
        {
            T += dt; idle += dt; if (!held) sy *= 1 - Math.min(1, dt * 5);
            if (fall >= 0) { fall += dt; if (fall > 1.5 && phase == 0) { phase = 1; idle = 0; say("Zatluč hřebíky!", true); } }
            if (hit >= 0) { double b = hit; hit += dt / 0.3; if (b < 0.5 && hit >= 0.5) { nails[nail]--; tone(1150 - nails[nail] * 160, 0.12, "marimba", 0.3); noise(0.07, 0.35, 2200); buzz(20); double x = ox + NAILS[nail].x * S, y = oy + (NAILS[nail].y - nails[nail] * 11) * S; burst(x, y, "#ffe07a", 8, 200); } if (hit > 1) { hit = -1; if (phase == 1 && nails.All(z => z == 0)) { phase = 2; idle = 0; chime(); prime(); say("Natři boudu!", true); } } }
        }
        public override void draw()
        {
            double gy = oy + 142 * S; cachedLayer("scene", "fix", () => BuildArt.place(gy - 16, false));
            if (phase == 0) { bench(gy); plank(); }
            else
            {
                flat(ox, gy, 150 * S, 14 * S, "rgba(30,90,40,.3)"); var i = pic(phase == 1 ? "raw" : "kennel" + colour, 330, 300, S, () => BuildArt.kennel(phase == 1 ? null : BuildArt.PAINTS[colour])); ctx.save(); ctx.translate(ox, oy); ctx.scale(S, S); put(i, 0, 0, 330, 300); ctx.restore();
                if (phase == 2 && bare != null) ctx.drawImage(bare.c, 0, 0, W, H);
                if (phase == 1) { for (int j = 0; j < 4; j++) { ctx.save(); ctx.translate(ox + NAILS[j].x * S, oy + NAILS[j].y * S); ctx.scale(S, S); BuildArt.nail(0, 0, 4 + nails[j] * 11); ctx.restore(); } int n = hit >= 0 ? nail : Array.FindIndex(nails, z => z > 0); if (n >= 0) { double q = hit < 0 ? 0.12 + Math.sin(t * 4) * 0.06 : hit < 0.5 ? Math.pow(hit * 2, 2) : 2 - hit * 2; BuildArt.hammer(ox + NAILS[n].x * S, oy + (NAILS[n].y - 4 - nails[n] * 11) * S, S * 0.9, q, NAILS[n].x > 0); if (idle > 3) BuildArt.hand(ox + (NAILS[n].x + 14) * S, oy + (NAILS[n].y - 20) * S + Math.abs(Math.sin(t * 4)) * 12); } }
            }
            if (phase == 2)
            {
                var r = Build.tray; rrect(ctx, r.x, r.y + 5, r.w, r.h, 24); ctx.fillStyle = "rgba(43,35,64,.18)"; ctx.fill(); rrect(ctx, r.x, r.y, r.w, r.h, 24); ctx.fillStyle = "rgba(255,253,247,.94)"; ctx.fill();
                for (int j = 0; j < 4; j++) { var q = pot(j); double z = Math.min(q.w, q.h) * (j == colour ? 0.43 : 0.34); string c = BuildArt.PAINTS[j]; box(q.cx - z, q.cy - z * 0.55, z * 2, z * 1.5, z * 0.3, "#a3b0cc"); vbox(q.cx - z, q.cy - z * 0.6, z * 2, z * 1.45, z * 0.3, "#eef3fd", "#c3cee4"); flat(q.cx, q.cy - z * 0.55, z, z * 0.36, "#dfe6f4"); flat(q.cx, q.cy - z * 0.55, z * 0.86, z * 0.27, c); rrect(ctx, q.cx - z * 0.62, q.cy - z * 0.5, z * 0.34, z * 0.72, z * 0.17); ctx.fillStyle = c; ctx.fill(); if (j == colour) { starPath(q.cx + z * 0.25, q.cy + z * 0.3, z * 0.26); ctx.fillStyle = "#ffc21a"; ctx.fill(); } }
                double bx = held ? px : ox + Math.sin(t * 2) * 60 * S, by = held ? py : oy + 20 * S; if (held || idle > 0.8) brush(bx, by, S * 0.9, BuildArt.PAINTS[colour]);
                if (idle > 4) { var m = cov.miss(ox, oy); if (m != null) BuildArt.hand(m.Value.x + Math.sin(t * 5) * 20, m.Value.y); }
            }
            if (won >= 0) { double k = Ease.S(won * 1.3); Toon.animal("🐶", ox + Ease.L(0, wide ? 175 : 95, k) * S, gy - 60 * S - Math.abs(Math.sin(won * 6)) * 20 * S, 150 * S * (0.5 + 0.5 * k), 1); BuildArt.bone(ox - 150 * S * k, gy - 16 * S, 50 * S, "#fffdf0"); }
        }
        void bench(double gy) { foreach (var d in new[] { -1, 1 }) box(ox + d * 110 * S - 12 * S, oy + 34 * S, 24 * S, gy - oy - 34 * S, 5 * S, "#a5673f"); BuildArt.chunk(ox - 175 * S, oy + 32 * S, 350 * S, 28 * S, 10 * S, "#c98a4e", 6 * S); }
        void plank()
        {
            void wood(double x, double w) { box(x, -34, w, 68, 8, "#d09455"); vbox(x, -34, w, 62, 8, "#ffdca8", "#f0b877"); for (int i = 0; i < 3; i++) line("rgba(176,112,52,.4)", 2.5, x + 10, -18 + i * 17, x + w - 12, -16 + i * 17); }
            ctx.save(); ctx.translate(ox, oy); ctx.scale(S, S); wood(-168, 212); double f = Math.max(0, fall); ctx.save(); ctx.translate(48 + f * 50, f * f * 260); ctx.rotate(f * 0.9); wood(0, 122); ctx.restore();
            if (fall < 0) { line("#ffffff", 5, 46, -44, 46, 44); ctx.setLineDash(new[] { 9.0, 9.0 }); line("#ff5a4e", 4, 46, -44, 46, 44); ctx.setLineDash(new double[0]); if (cut > 0) line("#6f4326", 6, 46, -36, 46, -36 + cut * 72); ctx.save(); ctx.translate(46, -36 + cut * 60 + sy * 0.9 + 20); ctx.rotate(Math.PI / 2 * 0.86); BuildArt.saw(40, 0, 0.95); ctx.restore(); }
            ctx.restore(); if (idle > 3 && fall < 0) BuildArt.hand(ox + 60 * S, oy + 90 * S + Math.sin(t * 5) * 34 * S);
        }
        static void brush(double x, double y, double s, string c) { ctx.save(); ctx.translate(x, y); ctx.rotate(0.6); ctx.scale(s, s); box(-7, 40, 14, 74, 7, "#d98f4a"); box(-8, 46, 6, 60, 3, "#f2b877"); box(-24, 18, 48, 28, 6, "#a3b0cc"); box(-24, 18, 48, 14, 6, "#dfe6f4"); box(-24, -18, 48, 40, 9, "#fff0d2"); box(-24, -22, 48, 26, 10, c); ctx.restore(); }
        public override void debug(string a) { if (a == "saw") { cut = 0.5; return; } phase = 1; fall = 9; if (a == "nail") { nails[0] = 0; nails[1] = 2; return; } phase = 2; prime(); if (a == "end") { cov = makeCover(0, 0, 10, 10, (x, y) => false, 3); rub(ox, oy, ox, oy); } else rub(ox - 80 * S, oy + 60 * S, ox + 60 * S, oy - 60 * S); }
    }

    /// <summary>Silnice: put the missing pieces into the road and the car drives home.</summary>
    public sealed class RoadSite : Site
    {
        static readonly (int c, int r)[][] PATHS = {
            new[] { (0, 2), (1, 2), (1, 1), (2, 1), (2, 0), (3, 0), (3, 1), (4, 1) }, new[] { (0, 0), (0, 1), (1, 1), (1, 2), (2, 2), (3, 2), (3, 1), (4, 1) }, new[] { (0, 1), (1, 1), (1, 0), (2, 0), (2, 1), (2, 2), (3, 2), (4, 2) }, new[] { (0, 1), (0, 2), (1, 2), (2, 2), (2, 1), (2, 0), (3, 0), (4, 0) } };
        const double Z = 100; Kit kit; (int c, int r)[] way; string[] dirs; int level; double go = -1, S; bool tall; string who; int cols, rows, pth;
        public override void start() { who = new[] { "🐱", "🐰", "🐻" }[round % 3]; level = 0; pth = round * 2 % 4; tall = !wide; build(); say("Oprav cestu!", true); }
        void build()
        {
            way = PATHS[(pth + level) % 4].Select(z => tall ? (z.r, z.c) : (z.c, z.r)).ToArray(); cols = tall ? 3 : 5; rows = tall ? 5 : 3; int n = way.Length - 1; dirs = new string[n];
            for (int i = 0; i < n; i++) { var p = i == 0 ? (c: way[0].c - (tall ? 0 : 1), r: way[0].r - (tall ? 1 : 0)) : way[i - 1]; dirs[i] = "" + side(way[i], p) + side(way[i], way[i + 1]); }
            kit = new Kit { hole = "#8a7a5c" }; var gaps = shuffle(Enumerable.Range(1, n - 1)).Take(3 + level).ToList();
            foreach (int i in gaps) { string d = string.Concat(dirs[i].OrderBy(q => q)); kit.add("t" + d, X(way[i].c), Y(way[i].r), Z, Z, () => BuildArt.roadTile(d, Z), d[0] * 100 + d[1]); }
            kit.placed = _ => { if (kit.done) { go = -0.5; playReal("horn", 0.6); } }; go = -1;
        }
        static char side((int c, int r) a, (int c, int r) b) => b.c > a.c ? 'E' : b.c < a.c ? 'W' : b.r > a.r ? 'S' : 'N';
        double X(int c) => (c + 0.5 - cols / 2.0) * Z; double Y(int r) => (r + 0.5 - rows / 2.0) * Z;
        public override void layout()
        {
            if (tall == wide) { tall = !wide; build(); }
            S = Math.min((area.w - 12) / (cols * Z), (area.h - 14) / (rows * Z)); kit.S = kit.res = S; kit.ox = area.cx; kit.oy = area.cy; kit.deal();
        }
        (double x, double y, double a) on(double u)
        {
            int n = way.Length - 1, i = (int)Math.max(0, Math.min(n - 1, Math.floor(u))); double k = u - i, cx = X(way[i].c), cy = Y(way[i].r); (double x, double y) P(char d) => d == 'N' ? (0, -Z / 2) : d == 'S' ? (0, Z / 2) : d == 'E' ? (Z / 2, 0) : (-Z / 2, 0); var a = P(dirs[i][0]); var b = P(dirs[i][1]);
            if (k > 1) return (cx + b.x * (1 + (k - 1) * 1.2), cy + b.y * (1 + (k - 1) * 1.2), Math.atan2(b.y, b.x)); double q = 1 - k, w0 = q * q * q, w1 = 3 * q * q * k * 0.45, w2 = 3 * q * k * k * 0.45, w3 = k * k * k; double dx = 3 * q * q * (a.x * 0.45 - a.x) + 6 * q * k * (b.x - a.x) * 0.45 + 3 * k * k * (b.x - b.x * 0.45), dy = 3 * q * q * (a.y * 0.45 - a.y) + 6 * q * k * (b.y - a.y) * 0.45 + 3 * k * k * (b.y - b.y * 0.45);
            return (cx + a.x * (w0 + w1) + b.x * (w2 + w3), cy + a.y * (w0 + w1) + b.y * (w2 + w3), Math.atan2(dy, dx));
        }
        public override void update(double dt)
        {
            kit.update(dt); if (!kit.done || won >= 0) return; double b = go; go += dt * (go < 0 ? 1 : 1.9); if (b < 0 && go >= 0) playReal("drive", 0.5); int n = way.Length - 1;
            if (go <= n + 0.35) return; go = n + 0.35; if (level == 1) { win(); return; } if (moving) return;
            moving = true; chime(); confetti(1); setTimeout(() => { if (inGame && Is("build") && moving) { moving = false; level = 1; build(); layout(); popSound(600); } }, 1100);
        }
        bool moving;
        public override void draw()
        {
            cachedLayer("scene", "road", () => { vfill(0, 0, W, H, "#a8e858", "#6fc23a"); for (int i = 0; i < 26; i++) { double x = (i * 211 + 30) % W, y = (i * 137 + 90) % H; if (i % 3 == 0) flower(x, y, 7, new[] { "#ffffff", "#ff7eb6", "#ffc21a" }[i / 3 % 3]); else tuft(x, y, 16); } });
            ctx.save(); ctx.translate(kit.ox, kit.oy); ctx.scale(S, S); box(-cols * Z / 2 - 5, -rows * Z / 2 - 1, cols * Z + 10, rows * Z + 10, 14, "rgba(40,90,20,.3)"); box(-cols * Z / 2 - 5, -rows * Z / 2 - 5, cols * Z + 10, rows * Z + 10, 14, "#bff075"); int n = way.Length - 1;
            for (int i = 0; i < n; i++) if (!kit.parts.Any(p => Math.abs(p.x - X(way[i].c)) < 1 && Math.abs(p.y - Y(way[i].r)) < 1)) { string d = string.Concat(dirs[i].OrderBy(q => q)); put(pic("t" + d, Z, Z, S, () => BuildArt.roadTile(d, Z)), X(way[i].c), Y(way[i].r), Z, Z); }
            int m = 0; for (int c = 0; c < cols; c++) for (int r = 0; r < rows; r++) if (!way.Contains((c, r))) { int w = (c + r * 2 + level) % 3; m++; put(pic("dec" + w, Z, Z, S, () => { if (w == 0) tree(0, 36, 44); else if (w == 1) { flat(0, 8, 40, 26, "#3a9fe0"); flat(0, 5, 38, 24, "#6fd0ff"); flat(-10, 0, 12, 4, "rgba(255,255,255,.7)"); Toon.animal("🐥", 8, -6, 38); } else { bush(-14, 14, 22); flower(26, 24, 9, "#ff7eb6"); flower(14, -20, 8, "#ffffff"); } }), X(c), Y(r), Z, Z); }
            ctx.restore(); kit.drawBuilt(); ctx.save(); ctx.translate(kit.ox, kit.oy); ctx.scale(S, S); var h = way[n]; int lv = level; put(pic("home", Z, Z, S, () => BuildArt.cottage(0, 44, 88, "#ffe08a", "#ff5a4e", "#3d8bff")), X(h.c), Y(h.r), Z, Z);
            var q0 = on(Math.max(0.35, go)); double sc = go > n ? Math.max(0.55, 1 - (go - n) * 1.2) : 1; BuildArt.topCar(q0.x, q0.y + Math.sin(t * 20) * (go > 0 && go < n ? 0.7 : 0.2), 62 * sc, q0.a, "#ff5a4e", who); ctx.restore();
            if (won >= 0) { double k = Ease.S(won * 2); Toon.animal(who, kit.ox + X(h.c) * S - (tall ? 0 : 20 * S), kit.oy + (Y(h.r) + 10) * S - Math.abs(Math.sin(won * 6)) * 16 * S, 90 * S * k, 1); }
            kit.drawTray();
        }
        public override void down(double x, double y, int id) { if (!kit.down(x, y, id) && go >= 0) playReal("horn", 0.6); }
        public override void move(double x, double y, int id) { kit.move(x, y, id); }
        public override void up(int id) { kit.up(id); }
        public override void debug(string a) { if (a == "two" || a == "end") { level = 1; build(); layout(); } kit.auto(a == "one" ? 1 : 99); if (a == "drive") go = 2.5; if (a == "end") go = 6; }
    }

    /// <summary>Bagr: scoop the sand into the truck, find treasures and make a pond.</summary>
    public sealed class DigSite : Site
    {
        const int N = 6; int n; double S, ox, oy, arm = -1, truckX, T, pond; bool more, dumped; string who; readonly List<(int k, double x, double y, double t)> found = new List<(int, double, double, double)>(); List<int> loot;
        public override void start() { who = new[] { "🐸", "🐯", "🐶" }[round % 3]; loot = shuffle(Enumerable.Range(0, 6)); say("Naber písek!", true); }
        public override void layout() { S = Math.min((W - 10) / 690, (H - TOP - 20) / 440); ox = W / 2; oy = Math.min(H - 40 * S - SAFE_B, H * 0.86); if (!wide) oy = H * 0.68; }
        public override void down(double x, double y, int id) { idle = 0; if (won >= 0 || n >= N && arm < 0) { burst(x, y, "#7fd4ff", 10, 220); popSound(rand(500, 800)); return; } if (arm < 0) begin(); else more = n + 1 < N; }
        void begin() { arm = 0; dumped = false; playReal("tractor", 0.28); }
        static readonly (double t, double x, double y, double c)[] K = { (0, -150, -150, 0.1), (0.24, -150, -34, -0.5), (0.4, -128, -58, 0.35), (0.66, -262, -186, 0.3), (0.8, -268, -176, -1.5), (1, -150, -150, 0.1) };
        (double x, double y, double c) bucket() { if (arm < 0) return (-150 + Math.sin(t * 1.5) * 4, -150 + Math.cos(t * 1.3) * 3, 0.1); for (int i = 1; i < K.Length; i++) if (arm <= K[i].t) { double q = Ease.S((arm - K[i - 1].t) / (K[i].t - K[i - 1].t)); return (Ease.L(K[i - 1].x, K[i].x, q), Ease.L(K[i - 1].y, K[i].y, q), Ease.L(K[i - 1].c, K[i].c, q)); } return (-150, -150, 0.1); }
        public override void update(double dt)
        {
            T += dt; idle += dt; if (arm >= 0)
            {
                double b = arm; arm += dt / 1.9; if (b < 0.26 && arm >= 0.26) { noise(0.3, 0.3, 900); burst(ox + 5 * S, oy - 60 * S, "#ffcf7a", 16, 260); buzz(15); int m = n; if (m % 2 == 1) { found.Add((loot[m / 2], 5, -90, 0)); setTimeout(() => sparkleSound(0.08), 250); } }
                if (b < 0.72 && arm >= 0.72) { dumped = true; n++; noise(0.4, 0.28, 600); mallet(330 + n * 55); burst(ox - 170 * S, oy - 150 * S, "#ffcf7a", 12, 160); }
                if (arm > 0.4 && arm < 0.7 || arm > 0.72 && arm < 0.86) { bool pour = arm > 0.72; var k = bucket(); double bs = S * 1.35; for (int i = 0; i < (pour ? 3 : 1); i++) if (pour || Math.random() < 0.35) particles.Add(new Particle { x = ox + 205 * S + (k.x - 12 + rand(-20, 20)) * bs, y = oy + (k.y + (pour ? 10 : 0)) * bs, vx = rand(-20, 20), vy = pour ? 120 : 20, g = 900, life = 0.55, size = rand(5, 10) * S, color = i % 2 == 0 ? "#ffcf7a" : "#e9aa4c" }); }
                if (arm >= 1) { arm = -1; if (n >= N) { playReal("horn", 0.7); T = 0; } else if (more) { more = false; begin(); } }
            }
            if (n >= N && arm < 0) { truckX -= dt * Math.min(420, T * 260); pond = Math.min(1, pond + dt / 2.4); if (pond >= 1 && won < 0) win(); }
            for (int i = 0; i < found.Count; i++) { var f = found[i]; f.t += dt; found[i] = f; }
        }
        public override void draw()
        {
            cachedLayer("scene", "dig", () => BuildArt.place(oy - 30 * S, true)); double left = 1 - (n + (arm > 0.3 && !dumped ? 1 : 0)) / (double)N; var bk = bucket(); double mx = ox + 8 * S;
            // the pit under the sand and later the pond
            double pr = (1 - left) * 104 * S; if (pr > 2) { flat(mx, oy + 8 * S, pr, pr * 0.27, "#c98f45"); flat(mx, oy + 11 * S, pr * 0.9, pr * 0.21, "#a8702f"); if (pond > 0) { flat(mx, oy + 10 * S, pr * 0.93 * Ease.S(pond), pr * 0.23 * Ease.S(pond), "#35a8f0"); flat(mx, oy + 7 * S, pr * 0.86 * Ease.S(pond), pr * 0.18 * Ease.S(pond), "#7fd8ff"); flat(mx - pr * 0.3, oy + 4 * S, pr * 0.2 * pond, 2.5 * S, "rgba(255,255,255,.8)"); } }
            flat(ox + 205 * S, oy + 6 * S, 130 * S, 11 * S, "rgba(150,90,20,.3)"); if (truckX > -W) { flat(ox - 212 * S + truckX, oy + 6 * S, 138 * S, 11 * S, "rgba(150,90,20,.3)"); BuildArt.truck(ox - 212 * S + truckX, oy + 6 * S, S * 1.05, -truckX / 60, n / (double)N, "🐰"); }
            if (left > 0) { double h = 112 * Math.pow(left, 0.7) * S, w = (60 + 46 * left) * S; ctx.save(); ctx.beginPath(); ctx.rect(0, 0, W, oy + 9 * S); ctx.clip(); Scenes.ball(mx, oy + 9 * S, w, h, "#ffe6a8", "#ffc96a", "#e0a045"); Scenes.ball(mx - w * 0.45, oy + 9 * S, w * 0.55, h * 0.6, "#ffe6a8", "#ffd07a", "#e6ab52"); Scenes.ball(mx + w * 0.5, oy + 9 * S, w * 0.5, h * 0.5, "#ffe2a0", "#ffc96a", "#e0a045"); for (int i = 0; i < 6; i++) flat(mx + (i * 37 % 100 - 50) / 100.0 * w * 1.1, oy - h * (0.12 + i * 23 % 40 / 100.0), 4 * S, 2.6 * S, "rgba(180,110,30,.4)"); ctx.restore(); }
            BuildArt.digger(ox + 205 * S, oy + 6 * S, S * 1.35, bk.x, bk.y, arm > 0.3 && !dumped, who, bk.c);
            for (int i = 0; i < found.Count; i++) { var f = found[i]; double k = Ease.S(f.t * 1.1), tx = ox + (i - 1) * 98 * S, ty = Math.max(TOP + 30, oy - 385 * S), x = Ease.L(ox + f.x * S, tx, k), y = Ease.L(oy + f.y * S, ty, k) - Math.sin(k * Math.PI) * 50 * S, z = (30 + 34 * k) * S * (1 + Math.sin(Math.min(1, f.t) * Math.PI) * 0.5); if (k >= 1) { flat(x, y, z * 0.68, z * 0.68, "rgba(255,255,255,.75)"); } BuildArt.treasure(f.k, x, y + Math.sin(t * 2 + i) * 2, z); }
            if (won >= 0) foreach (var (e, d, o) in new[] { ("🦆", -44, 0.2), ("🐸", 40, 0.8) }) { double k = Math.max(0, Math.min(1, (won - o) * 1.4)); if (k > 0) { double x = mx + Ease.L(d * 5, d, k) * S, y = oy - 30 * S - Math.sin(k * Math.PI) * 130 * S + (k >= 1 ? Math.sin(t * 4 + d) * 4 * S : 0); Toon.animal(e, x, y, 84 * S, 1); } }
            if (n == 0 && arm < 0 && idle > 2.2) BuildArt.hand(mx + 6 * S, oy - 50 * S + Math.abs(Math.sin(t * 4)) * 14);
        }
        public override void debug(string a) { if (a == "end") { n = N; T = 3; pond = 0.95; truckX = -W * 2; for (int i = 0; i < 3; i++) found.Add((loot[i], 0, 0, 5)); } else { n = 3; found.Add((loot[0], 0, 0, 5)); arm = a == "dump" ? 0.62 : 0.3; } }
    }
}
