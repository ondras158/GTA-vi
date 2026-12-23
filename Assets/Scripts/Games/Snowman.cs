using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Sněhulák: tap to roll three snowballs, then dress him (drag or tap); he comes alive and waves. Animals from the
    /// wood watch and cheer. Tapping the snow throws a snowball.</summary>
    public sealed class Snowman : Game
    {
        const double TAU = Math.PI * 2;
        sealed class Item { public string slot, n; }
        static readonly Item[] ITEMS = { new Item { slot = "nose", n = "mrkev" }, new Item { slot = "hat", n = "klobouk" }, new Item { slot = "scarf", n = "šála" }, new Item { slot = "arm", n = "koště" } };
        static readonly string[] COLORS = { "#e5504c", "#3d8bff", "#3cb978", "#a066ff", "#ff8a2a" }, FRIENDS = { "🐰", "🦊", "🐧", "🐻", "🐼", "🦔" };
        sealed class Drag { public Item it; public int id; public double x, y, sx, sy; }
        sealed class Ball { public double x, y, vx, vy; }
        int balls, round; readonly double[] roll = new double[3]; readonly Dictionary<string, double> placed = new Dictionary<string, double>(); bool alive; readonly List<Flake> flakes = new List<Flake>(); readonly List<Ball> thrown = new List<Ball>();
        Drag drag; double hop, B = 60, bx, by, lookX, lookY, idle; string colHat, colScarf; List<string> friends = new List<string>(); readonly double[] cheer = new double[2];

        void geom() { B = Math.min(W * 0.2, (H - TOP - 130 * U - SAFE_B) / 3.95, 112 * U); bx = W / 2; by = H - SAFE_B - 122 * U - B; }
        (double x, double y, double r) ballPos(int i) { double r = B * new[] { 1, 0.72, 0.54 }[i]; return (bx, i == 0 ? by : i == 1 ? by - B * 1.24 : by - B * 2.24, r); }
        (double x, double y, double s) slotPos(string slot)
        {
            var h = ballPos(2); var m = ballPos(1);
            switch (slot) { case "nose": return (h.x + h.r * 0.36, h.y + h.r * 0.12, h.r * 0.95); case "hat": return (h.x, h.y - h.r * 1.06, h.r * 1.9); case "scarf": return (m.x, m.y - m.r * 0.42, m.r * 1.6); default: return (m.x + m.r * 1.5, m.y - m.r * 0.45, m.r * 2.5); }
        }
        void reset()
        {
            balls = 0; round++; for (int i = 0; i < 3; i++) roll[i] = 0; placed.Clear(); alive = false; drag = null; idle = hop = 0; thrown.Clear(); colHat = pick(COLORS); colScarf = pick(COLORS.Where(c => c != colHat).ToList()); friends = shuffle(FRIENDS).Take(2).ToList(); geom();
            int no = round; setTimeout(() => { if (current == this && no == round) say("Postavíme sněhuláka! Ťukni a ulepíme kouli.", true); }, 500);
        }
        List<Item> left() => ITEMS.Where(q => !placed.ContainsKey(q.slot)).ToList();
        void after(double ms, System.Action what) { int no = round; setTimeout(() => { if (current == this && no == round) what(); }, ms); }
        void place(Item it)
        {
            placed[it.slot] = 0; idle = 0; popSound(700); buzz(15); cheer[placed.Count % 2] = 1; var p = slotPos(it.slot); burst(p.x, p.y, "#ffffff", 14, 210); say(Txt.Cap(it.n) + "!", true);
            if (left().Count > 0) return;
            alive = true; hop = 1; cheer[0] = cheer[1] = 5;
            after(400, () => { var fs = new[] { 523.25, 659.25, 783.99, 659.25, 1046.5 }; for (int i = 0; i < fs.Length; i++) tone(fs[i], 0.25, "triangle", 0.16, 0, i * 0.15); say("Ahoj! Já jsem sněhulák. Děkuju, že jsi mě postavil!", true); confetti(3); reward(); });
            after(4900, () => { hop = 1; cheer[0] = cheer[1] = 3; chime(); }); after(8600, reset); // the new sticker covers about four seconds of it
        }
        public override void enter(bool demo) { flakes.Clear(); reset(); }
        public override void resize() => geom();
        public override void update(double dt)
        {
            snowfall(flakes, dt, 70); for (int i = 0; i < balls; i++) roll[i] = Math.min(1, roll[i] + dt * 1.3); hop = Math.max(0, hop - dt * 1.2); for (int i = 0; i < 2; i++) cheer[i] = Math.max(0, cheer[i] - dt);
            foreach (var k in placed.Keys.ToList()) placed[k] = Math.min(1, placed[k] + dt * 3); idle = drag == null && !alive ? idle + dt : 0;
            double tx = drag != null ? Math.max(-1, Math.min(1, (drag.x - bx) / (B * 2))) : Math.sin(t * 0.7) * 0.5, ty = drag != null ? Math.max(-1, Math.min(1, (drag.y - ballPos(2).y) / (B * 2))) : 0; lookX += (tx - lookX) * Math.min(1, dt * 6); lookY += (ty - lookY) * Math.min(1, dt * 6);
            for (int i = thrown.Count - 1; i >= 0; i--) { var b = thrown[i]; b.vy += 900 * dt; b.x += b.vx * dt; b.y += b.vy * dt; if (b.vy > 0 && b.y > by + B * 0.7 || b.x < -30 || b.x > W + 30) { burst(b.x, b.y, "#ffffff", 9, 130); noise(0.12, 0.06, 900); thrown.RemoveAt(i); } }
        }

        // ---------- drawing ----------
        /// <summary>A piece for the snowman in a box of size s.</summary>
        void piece(string slot, double x, double y, double s, double rot = 0)
        {
            const double L = 0.03; ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.scale(s, s);
            switch (slot)
            {
                case "nose":
                    ctx.beginPath(); ctx.moveTo(-0.36, -0.15); ctx.quadraticCurveTo(-0.46, 0, -0.36, 0.15); ctx.quadraticCurveTo(0.1, 0.14, 0.48, 0.07); ctx.quadraticCurveTo(0.12, -0.1, -0.36, -0.15); ctx.closePath(); ctx.fillStyle = "#ff8a2a"; ctx.fill(); edge("#ff8a2a", L * 1.3); line("#d9660c", L, -0.2, -0.1, -0.16, 0); line("#d9660c", L, 0.0, 0.11, 0.03, 0.03); flat(-0.12, -0.05, 0.12, 0.02, "rgba(255,255,255,.45)", 0.12); break;
                case "hat":
                    ctx.beginPath(); ctx.moveTo(-0.27, 0.22); ctx.lineTo(-0.3, -0.36); ctx.quadraticCurveTo(0, -0.46, 0.3, -0.36); ctx.lineTo(0.27, 0.22); ctx.closePath(); ctx.fillStyle = "#4a4560"; ctx.fill(); edge("#4a4560", L); ctx.fillStyle = "rgba(255,255,255,.16)"; ctx.fillRect(-0.22, -0.34, 0.07, 0.54);
                    ctx.beginPath(); ctx.moveTo(-0.28, 0.04); ctx.quadraticCurveTo(0, 0.12, 0.28, 0.04); ctx.lineTo(0.272, 0.2); ctx.quadraticCurveTo(0, 0.29, -0.272, 0.2); ctx.closePath(); ctx.fillStyle = colHat; ctx.fill(); ctx.beginPath(); ctx.ellipse(0, 0.25, 0.47, 0.09, 0, 0, TAU); ctx.fillStyle = "#4a4560"; ctx.fill(); edge("#4a4560", L); flat(-0.1, 0.225, 0.22, 0.025, "rgba(255,255,255,.16)"); flower(0.17, 0.12, 0.05, "#ffffff"); break;
                case "scarf":
                    ctx.save(); ctx.translate(0.2, 0); ctx.rotate(-0.15 + Math.sin(t * 2.2) * 0.06); ctx.beginPath(); ctx.rect(-0.1, -0.1, 0.2, 0.5); ctx.fillStyle = colScarf; ctx.fill(); edge(colScarf, L); ctx.fillStyle = "rgba(255,255,255,.75)"; for (int i = 0; i < 3; i++) ctx.fillRect(-0.1, 0.02 + i * 0.13, 0.2, 0.05); for (int i = -1; i <= 1; i++) line(shade(colScarf, -0.2), L, i * 0.06, 0.41, i * 0.06, 0.47); ctx.restore();
                    ctx.beginPath(); ctx.moveTo(-0.43, -0.27); ctx.quadraticCurveTo(0, -0.1, 0.43, -0.27); ctx.quadraticCurveTo(0.5, -0.15, 0.42, -0.04); ctx.quadraticCurveTo(0, 0.14, -0.42, -0.04); ctx.quadraticCurveTo(-0.5, -0.15, -0.43, -0.27); ctx.closePath(); ctx.fillStyle = colScarf; ctx.fill(); edge(colScarf, L); ctx.save(); ctx.clip(); for (int i = 0; i < 6; i++) line("rgba(255,255,255,.75)", 0.05, -0.38 + i * 0.16, -0.35, -0.42 + i * 0.16, 0.2); ctx.restore(); break;
                default:
                    line("#7d5230", 0.075, 0, 0.5, 0, -0.14); line("#b98350", 0.045, 0, 0.5, 0, -0.14); ctx.beginPath(); ctx.moveTo(-0.07, -0.12); ctx.quadraticCurveTo(-0.13, -0.3, -0.19, -0.5); ctx.quadraticCurveTo(0, -0.55, 0.19, -0.5); ctx.quadraticCurveTo(0.13, -0.3, 0.07, -0.12); ctx.closePath(); ctx.fillStyle = "#f0c453"; ctx.fill(); edge("#f0c453", L); for (int i = -2; i <= 2; i++) line("#c8963a", L * 0.8, i * 0.02, -0.2, i * 0.065, -0.47); line("#e5504c", 0.05, -0.085, -0.17, 0.085, -0.17); break;
            }
            ctx.restore();
        }
        void twig(double x, double y, double len, double rot, int sd)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(sd, 1); ctx.rotate(rot); foreach (var (c, w) in new[] { ("#5f3d24", 0.13), ("#8f6038", 0.085) }) { line(c, len * w, 0, 0, len * 0.55, -len * 0.06, len, 0); line(c, len * w * 0.75, len * 0.68, -len * 0.045, len * 0.86, -len * 0.26); line(c, len * w * 0.75, len * 0.74, -len * 0.04, len * 0.95, len * 0.18); } ctx.restore();
        }
        void snowball(int i)
        {
            var p = ballPos(i); double k = roll[i], e = 1 - Math.pow(1 - k, 3), fromX = i % 2 == 1 ? W + p.r * 2 : -p.r * 2, x = fromX + (p.x - fromX) * e, y = p.y - (i > 0 ? Math.sin(k * Math.PI) * B * 0.3 : 0), r = p.r * (0.55 + 0.45 * e);
            ctx.save(); ctx.translate(x, y); var g = ctx.createRadialGradient(-r * 0.3, -r * 0.4, r * 0.1, 0, 0, r * 1.05); g.addColorStop(0, "#ffffff"); g.addColorStop(0.6, "#f7fbff"); g.addColorStop(1, "#c9e0f6"); ctx.beginPath(); ctx.ellipse(0, 0, r, r * 0.96, 0, 0, TAU); ctx.fillStyle = g; ctx.fill(); ctx.lineWidth = Math.max(2.5, B * 0.03); ctx.strokeStyle = "#8fb6dc"; ctx.stroke(); flat(-r * 0.34, -r * 0.42, r * 0.28, r * 0.15, "rgba(255,255,255,.95)", -0.5);
            if (k < 1) { ctx.rotate((x - p.x) / Math.max(1, r)); for (int j = 0; j < 4; j++) flat(Math.cos(j * 1.6) * r * 0.55, Math.sin(j * 1.6) * r * 0.55, r * 0.12, r * 0.07, "rgba(160,195,230,.55)"); }
            ctx.restore();
        }
        void drawSnowman()
        {
            double jy = -Math.abs(Math.sin(hop * Math.PI * 3)) * B * 0.3, wave = alive ? Math.sin(t * 8) * 0.35 : 0; var h = ballPos(2); var m = ballPos(1); bool whole = balls >= 3 && roll[2] >= 1;
            flat(bx, by + B * 0.95, B * 1.35, B * 0.2, "rgba(120,165,210,.3)"); if (balls == 0) { double q = 1 + Math.sin(t * 4) * 0.04; ctx.setLineDash(new double[] { 11, 12 }); ctx.lineWidth = 5; ctx.lineCap = "round"; ctx.strokeStyle = "rgba(90,150,215,.75)"; ctx.beginPath(); ctx.ellipse(bx, by, B * q, B * 0.96 * q, 0, 0, TAU); ctx.stroke(); ctx.setLineDash(new double[0]); return; }
            ctx.save(); ctx.translate(bx, by + B + jy); ctx.rotate(Math.sin(t * 1.6) * 0.02 + wave * 0.08); ctx.translate(-bx, -by - B);
            if (whole) { twig(m.x - m.r * 0.8, m.y - m.r * 0.2, m.r * 1.05, alive ? -0.9 + wave : -0.25, -1); if (placed.TryGetValue("arm", out var ka)) { var p = slotPos("arm"); piece("arm", p.x, p.y, p.s * easeBack(ka), 0.12 + wave * 0.5); } twig(m.x + m.r * 0.8, m.y - m.r * 0.1, m.r * 0.95, -0.35 + wave * 0.3, 1); }
            for (int i = 0; i < balls; i++) snowball(i);
            if (balls > 1 && roll[1] >= 1) for (int b = 0; b < 3; b++) { flat(m.x, m.y + m.r * (0.08 + b * 0.28), m.r * 0.085, m.r * 0.085, "#4a4560"); flat(m.x - m.r * 0.02, m.y + m.r * (0.055 + b * 0.28), m.r * 0.025, m.r * 0.02, "#fff"); }
            if (whole)
            {
                bool blink = t % 3.7 < 0.12; double r = h.r; foreach (var sd in new[] { -1, 1 })
                {
                    double ex = h.x + sd * r * 0.33, ey = h.y - r * 0.16; if (alive) { ctx.beginPath(); ctx.arc(ex, ey + r * 0.05, r * 0.12, 1.1 * Math.PI, 1.9 * Math.PI); ctx.lineWidth = r * 0.075; ctx.lineCap = "round"; ctx.strokeStyle = "#3a3550"; ctx.stroke(); } else if (blink) line("#3a3550", r * 0.06, ex - r * 0.1, ey, ex + r * 0.1, ey); else { flat(ex + lookX * r * 0.05, ey + lookY * r * 0.05, r * 0.105, r * 0.135, "#3a3550"); flat(ex + lookX * r * 0.05 + r * 0.03, ey + lookY * r * 0.05 - r * 0.05, r * 0.04, r * 0.045, "#fff"); }
                    flat(h.x + sd * r * 0.6, h.y + r * 0.18, r * 0.16, r * 0.1, "rgba(255,126,154,.5)");
                }
                if (alive) { ctx.beginPath(); ctx.moveTo(h.x - r * 0.28, h.y + r * 0.36); ctx.quadraticCurveTo(h.x, h.y + r * 0.92, h.x + r * 0.28, h.y + r * 0.36); ctx.quadraticCurveTo(h.x, h.y + r * 0.46, h.x - r * 0.28, h.y + r * 0.36); ctx.closePath(); ctx.fillStyle = "#97283f"; ctx.fill(); flat(h.x, h.y + r * 0.6, r * 0.11, r * 0.05, "#ff7e9a"); }
                else for (int q = 0; q < 5; q++) { double a = Math.PI * (0.22 + q * 0.14); flat(h.x + Math.cos(a) * r * 0.42, h.y + r * 0.12 + Math.sin(a) * r * 0.42, r * 0.045, r * 0.045, "#3a3550"); }
            }
            foreach (var slot in new[] { "scarf", "nose", "hat" }) if (placed.TryGetValue(slot, out var k)) { var p = slotPos(slot); piece(slot, p.x, p.y, p.s * easeBack(k)); }
            ctx.restore();
        }
        public override void draw()
        {
            double gy = by - B * 0.05; cachedLayer("scene", "winter|" + gy, () => winter(gy)); double kk = Math.min(W, H), sx = W * (W > H ? 0.17 : 0.16) + kk * 0.058, sy = gy - kk * 0.19; for (int i = 0; i < 4; i++) { double p = (t * 0.22 + i * 0.25) % 1; flat(sx + Math.sin(p * 5) * 8 + p * 20, sy - p * kk * 0.13, kk * (0.01 + p * 0.017), kk * (0.01 + p * 0.017), $"rgba(255,255,255,{0.8 * (1 - p)})"); }
            double fs = Math.min(B * 1.35, W * 0.2), fx = Math.min(B * 2.7, W / 2 - fs * 0.5); for (int i = 0; i < friends.Count; i++) { double x = bx + (i == 0 ? -1 : 1) * fx, hy = Math.abs(Math.sin(cheer[i] * Math.PI * 2)) * Math.min(1, cheer[i]) * fs * 0.2; flat(x, by + B * 0.78, fs * 0.32, fs * 0.06, "rgba(120,165,210,.35)"); critter(friends[i], x, by + B * 0.78 - fs * 0.46 - hy, fs, Math.min(1, cheer[i])); }
            drawSnowman(); foreach (var b in thrown) soft(b.x, b.y, B * 0.13, B * 0.13, "#ffffff", 2);
            ctx.fillStyle = "#ffffff"; foreach (var f in flakes) { ctx.beginPath(); ctx.arc(f.x, f.y, f.r, 0, TAU); ctx.fill(); }
            if (balls >= 3 && !alive)
            {
                tray(ITEMS.Length); bool hint = true; for (int i = 0; i < ITEMS.Length; i++)
                {
                    var it = ITEMS[i]; var p = toolbarPos(ITEMS.Length, i); bool on = placed.ContainsKey(it.slot), h = !on && hint && idle > 4; if (h) hint = false; flat(p.x, p.y, p.r, p.r, on ? "#d6f3cf" : h ? "#ffe7a3" : "#e6eff9");
                    if (on) { line("#3cc46e", 6, p.x - p.r * 0.35, p.y, p.x - p.r * 0.08, p.y + p.r * 0.28, p.x + p.r * 0.4, p.y - p.r * 0.28); continue; }
                    if (drag == null || drag.it != it) piece(it.slot, p.x, p.y - (h ? Math.abs(Math.sin(t * 4)) * p.r * 0.25 : 0), p.r * 1.55, it.slot == "arm" ? 0.5 : 0);
                }
            }
            if (drag != null) { var p = slotPos(drag.it.slot); piece(drag.it.slot, drag.x, drag.y, Math.max(76, p.s)); }
        }

        // ---------- input ----------
        public override void down(double x, double y, int id)
        {
            idle = 0;
            if (balls < 3)
            {
                if (balls > 0 && roll[balls - 1] < 0.6) return; balls++; noise(0.5, 0.14, 700); tone(200, 0.35, "sine", 0.1, 120); buzz(15); cheer[balls % 2] = 1;
                if (balls == 3) after(900, () => say("Sněhulák potřebuje nos, klobouk, šálu a koště.", true)); else say(new[] { "Jedna koule!", "Druhá koule!" }[balls - 1], true); return;
            }
            if (!alive) for (int i = 0; i < ITEMS.Length; i++) { var p = toolbarPos(ITEMS.Length, i); if (placed.ContainsKey(ITEMS[i].slot) || Math.hypot(x - p.x, y - p.y) > p.r + 8) continue; drag = new Drag { it = ITEMS[i], id = id, x = x, y = y, sx = x, sy = y }; tone(600, 0.06, "sine", 0.09, 800); return; }
            if (Math.abs(x - bx) < B * 1.2 && y > by - B * 3.2 && y < by + B) { hop = Math.max(hop, 0.7); tone(880, 0.1, "sine", 0.12, 1320); tone(990, 0.1, "sine", 0.12, 1480, 0.12); return; }
            double fs = Math.min(B * 1.35, W * 0.2), fx = Math.min(B * 2.7, W / 2 - fs * 0.5); for (int i = 0; i < 2; i++) if (hitR(x, y, bx + (i == 0 ? -1 : 1) * fx, by + B * 0.3, fs * 0.6)) { cheer[i] = 1.5; var a = ANIMALS.FirstOrDefault(q => q.e == friends[i]); if (a != null) animalSound(a); else chime(); return; }
            thrown.Add(new Ball { x = x, y = Math.max(y, by * 0.6), vx = rand(-140, 140), vy = -rand(380, 520) }); tone(420, 0.12, "sine", 0.08, 760);
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.x = x; drag.y = y; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return; var d = drag; drag = null;
            if (Math.hypot(d.x - d.sx, d.y - d.sy) < 12 || Math.abs(d.x - bx) < B * 2 && d.y < by + B) place(d.it); else tone(300, 0.1, "sine", 0.06, 260);
        }
        /// <summary>Screenshots: "balls:pieces", e.g. "3:4" = finished.</summary>
        public override void debug(string arg) { var a = arg.Split(':'); reset(); balls = int.Parse(a[0]); for (int i = 0; i < balls; i++) roll[i] = 1; foreach (var it in ITEMS.Take(int.Parse(a[1]))) placed[it.slot] = 1; alive = placed.Count == 4; if (alive) cheer[0] = cheer[1] = 9; }
    }
}
