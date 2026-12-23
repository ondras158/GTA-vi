using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    static class Txt { public static string Cap(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1); }

    /// <summary>Sněhulák: tap to roll three snowballs, then dress him; he comes alive and waves.</summary>
    public sealed class Snowman : Game
    {
        sealed class Item { public string e, slot, n; }
        static readonly Item[] ITEMS = { new Item { e = "🥕", slot = "nose", n = "mrkev" }, new Item { e = "🎩", slot = "hat", n = "klobouk" }, new Item { e = "🧣", slot = "scarf", n = "šála" }, new Item { e = "🧹", slot = "arm", n = "koště" } };
        sealed class TrayIt { public Item it; public double x, y, r; }
        sealed class Drag { public Item it; public int id; public double x, y, sx, sy; }
        int balls; double[] roll = new double[3]; HashSet<string> placed = new HashSet<string>(); double alive; List<Flake> flakes = new List<Flake>(); Drag drag; double hop, B = 60, bx, by;

        void geom() { B = Math.min(W * 0.2, (H - TOP - 130 * U - SAFE_B) / 3.9, 110 * U); bx = W / 2; by = H - SAFE_B - 120 * U - B; }
        (double x, double y, double r) ballPos(int i)
        {
            double r = new[] { B, B * 0.72, B * 0.52 }[i];
            double y = i == 0 ? by : i == 1 ? by - B * 0.65 - r * 0.9 : by - B * 0.65 - B * 0.72 * 1.65 - r * 0.85;
            return (bx, y, r);
        }
        (double x, double y, double s) slotPos(string slot)
        {
            var h = ballPos(2); var m = ballPos(1);
            switch (slot)
            {
                case "nose": return (h.x + h.r * 0.45, h.y + h.r * 0.1, h.r * 0.9);
                case "hat": return (h.x, h.y - h.r * 1.05, h.r * 1.5);
                case "scarf": return (m.x, m.y - m.r * 0.8, m.r * 1.3);
                default: return (m.x + m.r * 1.15, m.y - m.r * 0.2, m.r * 1.2);
            }
        }
        void reset() { balls = 0; roll = new double[3]; placed.Clear(); alive = 0; drag = null; geom(); setTimeout(() => { if (current == this) say("Postavíme sněhuláka! Ťukni a ulepíme kouli.", true); }, 500); }
        List<TrayIt> tray() { var arr = ITEMS.Where(it => !placed.Contains(it.slot)).ToList(); return arr.Select((it, i) => { var p = toolbarPos(arr.Count, i); return new TrayIt { it = it, x = p.x, y = p.y, r = p.r }; }).ToList(); }
        void place(Item it)
        {
            placed.Add(it.slot); popSound(700); buzz(15);
            var p = slotPos(it.slot); burst(p.x, p.y, "#ffffff", 12, 200); say(Txt.Cap(it.n) + "!", true);
            if (ITEMS.All(q => placed.Contains(q.slot)))
            {
                alive = 1; hop = 1;
                setTimeout(() => { var fs = new[] { 523.25, 659.25, 783.99, 659.25, 1046.5 }; for (int i = 0; i < fs.Length; i++) tone(fs[i], 0.25, "triangle", 0.16, 0, i * 0.15); say("Ahoj! Já jsem sněhulák. Děkuju, že jsi mě postavil!", true); confetti(3); reward(); }, 400);
                setTimeout(() => { if (current == this) reset(); }, 7000);
            }
        }
        public override void enter(bool demo) { flakes = new List<Flake>(); reset(); }
        public override void resize() => geom();
        public override void update(double dt) { snowfall(flakes, dt, 70); for (int i = 0; i < 3; i++) if (i < balls) roll[i] = Math.min(1, roll[i] + dt * 2); hop = Math.max(0, hop - dt * 1.2); }
        public override void draw()
        {
            var g = ctx.createLinearGradient(0, 0, 0, H); g.addColorStop(0, "#a9d8f5"); g.addColorStop(1, "#eaf6ff");
            ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
            for (int i = 0; i < 7; i++)
            {
                double x = (i + 0.5) * W / 7 + (i % 2 == 1 ? 20 : -10), th = Math.min(W, H) * (0.18 + (i % 3) * 0.05), y = by - B * 0.2;
                ctx.beginPath(); ctx.moveTo(x, y - th); ctx.lineTo(x + th * 0.36, y); ctx.lineTo(x - th * 0.36, y); ctx.closePath(); ctx.fillStyle = "#4f9a6a"; ctx.fill(); outline(3);
                ctx.beginPath(); ctx.moveTo(x, y - th); ctx.lineTo(x + th * 0.14, y - th * 0.6); ctx.lineTo(x - th * 0.14, y - th * 0.6); ctx.closePath(); ctx.fillStyle = "#fff"; ctx.fill();
            }
            ctx.fillStyle = "#ffffff"; ctx.beginPath(); ctx.moveTo(0, H); ctx.lineTo(0, by - B * 0.1);
            for (double x = 0; x <= W + 20; x += 20) ctx.lineTo(x, by - B * 0.1 + Math.sin(x / 90) * 14);
            ctx.lineTo(W, H); ctx.fill();
            ctx.fillStyle = "rgba(150,190,230,.25)"; ctx.beginPath(); ctx.ellipse(bx, by + B * 0.95, B * 1.3, B * 0.2, 0, 0, Math.PI * 2); ctx.fill();
            double lw = Math.max(3, B * 0.05), jy = -Math.abs(Math.sin(hop * Math.PI * 3)) * B * 0.3;
            ctx.save(); ctx.translate(0, jy);
            ctx.translate(bx, by + B); ctx.rotate(Math.sin(t * 1.6) * 0.025); ctx.translate(-bx, -by - B);
            for (int i = 0; i < balls; i++)
            {
                var p = ballPos(i); double k = easeBack(roll[i]), fromX = i % 2 == 1 ? W + p.r * 2 : -p.r * 2;
                double x = fromX + (p.x - fromX) * Math.min(1, roll[i] * 1.2);
                ctx.save(); ctx.translate(x, p.y); ctx.scale(k, k);
                blob(0, 0, p.r, p.r * 0.95, "#ffffff", lw);
                blob(-p.r * 0.3, -p.r * 0.35, p.r * 0.3, p.r * 0.18, "rgba(200,225,250,.6)");
                if (i == 1) for (int b = 0; b < 3; b++) blob(0, -p.r * 0.45 + b * p.r * 0.42, p.r * 0.09, p.r * 0.09, INK);
                if (i == 2 && roll[2] > 0.6)
                {
                    eyes(0, -p.r * 0.15, p.r * 0.33, p.r * 0.12, alive > 0 ? "happy" : "normal");
                    for (int m = 0; m < 5; m++) { double a = 0.2 * Math.PI + m * 0.15 * Math.PI; blob(Math.cos(a) * p.r * 0.45, p.r * 0.05 + Math.sin(a) * p.r * 0.45, p.r * 0.05, p.r * 0.05, INK); }
                    blob(-p.r * 0.55, p.r * 0.15, p.r * 0.13, p.r * 0.08, "rgba(255,126,154,.5)"); blob(p.r * 0.55, p.r * 0.15, p.r * 0.13, p.r * 0.08, "rgba(255,126,154,.5)");
                }
                ctx.restore();
            }
            foreach (var it in ITEMS)
            {
                if (!placed.Contains(it.slot)) continue;
                var p = slotPos(it.slot);
                ctx.save(); ctx.translate(p.x, p.y);
                if (it.slot == "arm") ctx.rotate(-0.6 + (alive > 0 ? Math.sin(t * 8) * 0.4 : 0));
                if (it.slot == "nose") ctx.rotate(0.9);
                emoji(it.e, 0, 0, p.s); ctx.restore();
            }
            ctx.restore();
            ctx.fillStyle = "#ffffff"; foreach (var f in flakes) { ctx.beginPath(); ctx.arc(f.x, f.y, f.r, 0, Math.PI * 2); ctx.fill(); }
            if (balls >= 3 && alive == 0) foreach (var it in tray()) { ctx.beginPath(); ctx.arc(it.x, it.y, it.r, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,253,247,.95)"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "rgba(43,35,64,.15)"; ctx.stroke(); emoji(it.it.e, it.x, it.y, it.r * 1.2); }
            if (drag != null) emoji(drag.it.e, drag.x, drag.y, 64);
        }
        public override void down(double x, double y, int id)
        {
            if (alive > 0) { var h = ballPos(1); if (Math.abs(x - h.x) < B * 1.3) { hop = 1; tone(880, 0.1, "sine", 0.12, 1320); tone(990, 0.1, "sine", 0.12, 1480, 0.12); } return; }
            if (balls < 3)
            {
                balls++; noise(0.3, 0.14, 700); tone(200, 0.25, "sine", 0.1, 120); buzz(15);
                if (balls == 3) setTimeout(() => say("Sněhulák potřebuje nos, klobouk, šálu a koště.", true), 700);
                else say(new[] { "Jedna koule!", "Druhá koule!" }[balls - 1], true);
                return;
            }
            var it = tray().FirstOrDefault(q => Math.hypot(x - q.x, y - q.y) < q.r + 6);
            if (it != null) { drag = new Drag { it = it.it, id = id, x = x, y = y, sx = x, sy = y }; tone(600, 0.06, "sine", 0.09, 800); }
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.x = x; drag.y = y; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var d = drag; drag = null;
            bool near = Math.abs(d.x - bx) < B * 1.6 && d.y < by + B;
            if (Math.hypot(d.x - d.sx, d.y - d.sy) < 12 || near) place(d.it);
            else tone(300, 0.1, "sine", 0.06, 260);
        }
    }
}
