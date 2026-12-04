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

    /// <summary>Oblékání: what to wear in rain, snow or sunshine? Drag clothes onto the child.</summary>
    public sealed class Dress : Game
    {
        sealed class Cloth { public string e, slot, n; }
        sealed class Weather { public string say; public Cloth[] items; }
        static readonly Dictionary<string, Weather> WEATHER = new Dictionary<string, Weather> {
            ["rain"] = new Weather { say = "Venku prší! Co si oblečeme?", items = new[] { new Cloth { e = "☂️", slot = "handR", n = "deštník" }, new Cloth { e = "🧥", slot = "body", n = "kabát" }, new Cloth { e = "👢", slot = "feet", n = "holínky" } } },
            ["snow"] = new Weather { say = "Venku sněží a je zima, brrr! Co si oblečeme?", items = new[] { new Cloth { e = "🧣", slot = "neck", n = "šála" }, new Cloth { e = "🧤", slot = "hands", n = "rukavice" }, new Cloth { e = "🥾", slot = "feet", n = "zimní boty" } } },
            ["sun"] = new Weather { say = "Svítí sluníčko a je horko! Co si vezmeme?", items = new[] { new Cloth { e = "🕶️", slot = "eyes", n = "brýle" }, new Cloth { e = "👒", slot = "head", n = "klobouk" }, new Cloth { e = "🩳", slot = "legs", n = "kraťasy" } } },
        };
        sealed class It { public string e, slot, n; public bool ok, on, drag; public double back, shake, hx, hy, r, x, y; }
        sealed class Drop { public double x, y, v; }
        sealed class Drag { public It it; public int id; public double dx, dy; }
        string w = "rain", prev; List<It> items = new List<It>(); Drag drag; bool done; double joy, shake; List<Flake> flakes = new List<Flake>(); List<Drop> drops = new List<Drop>(); double Kx, Ktop, Ks;

        void geom() { double s = Math.min(W * 0.13, (H - TOP - 120 * U - SAFE_B) / 6.4, 64 * U); Kx = W / 2; Ktop = TOP + Math.max(6, (H - TOP - 110 * U - SAFE_B - s * 6) / 2); Ks = s; layoutTray(); }
        void layoutTray() { for (int i = 0; i < items.Count; i++) { var it = items[i]; var p = toolbarPos(items.Count, i); it.hx = p.x; it.hy = p.y; it.r = p.r; if (!it.on && !it.drag) { it.x = it.hx; it.y = it.hy; } } }
        void round()
        {
            w = pick(WEATHER.Keys.Where(k => k != prev).ToList()); prev = w;
            var right = WEATHER[w].items.Select(it => new It { e = it.e, slot = it.slot, n = it.n, ok = true });
            var wrong = shuffle(WEATHER.Keys.Where(k => k != w).SelectMany(k => WEATHER[k].items)).Take(2).Select(it => new It { e = it.e, slot = it.slot, n = it.n, ok = false });
            items = shuffle(right.Concat(wrong));
            done = false; joy = 0; drops.Clear(); flakes.Clear(); geom();
            setTimeout(() => { if (current == this) say(WEATHER[w].say, true); }, 500);
        }
        (double x, double y) anchor(string name)
        {
            double x = Kx, s = Ks, hy = Ktop + s, by = hy + s * 1.05;
            switch (name)
            {
                case "head": return (x, hy - s * 0.75);
                case "eyes": return (x, hy - s * 0.05);
                case "neck": return (x, by + s * 0.1);
                case "body": return (x, by + s * 1.1);
                case "handL": return (x - s * 1.55, by + s * 1.6);
                case "handR": return (x + s * 1.55, by + s * 1.6);
                case "legs": return (x, by + s * 2.45);
                case "footL": return (x - s * 0.45, by + s * 3.75);
                default: return (x + s * 0.45, by + s * 3.75);
            }
        }
        void drawKid()
        {
            double x = Kx, s = Ks, lw = Math.max(3, s * 0.07), hy = Ktop + s, by = hy + s * 1.05;
            bool cold = w == "snow" && !done; double jx = cold ? Math.sin(t * 50) * 2 : Math.sin(t * 30) * shake * 6, jy = -Math.abs(Math.sin(joy * Math.PI * 3)) * s * 0.5;
            ctx.save(); ctx.translate(jx, jy);
            { double fy = by + s * 3.8, br = 1 + Math.sin(t * 2.4) * 0.018; ctx.translate(x, fy); ctx.scale(1 / Math.sqrt(br), br); ctx.translate(-x, -fy); }
            foreach (var sd in new[] { -1, 1 }) { ctx.fillStyle = "#3d6fd1"; rrect(ctx, x + sd * s * 0.45 - s * 0.28, by + s * 2.1, s * 0.56, s * 1.5, s * 0.2); ctx.fill(); outline(lw); blob(x + sd * s * 0.5, by + s * 3.68, s * 0.36, s * 0.2, "#ff5a4e", lw); }
            double up = done ? -0.9 : 0;
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(x + sd * s * 0.95, by + s * 0.35); ctx.rotate(sd * (0.45 + (done ? Math.sin(t * 10) * 0.2 - up : 0)) * (done ? -1 : 1)); ctx.fillStyle = "#ffc21a"; rrect(ctx, -s * 0.22, 0, s * 0.44, s * 1.25, s * 0.2); ctx.fill(); outline(lw); blob(0, s * 1.35, s * 0.24, s * 0.24, "#ffd9b8", lw); ctx.restore(); }
            ctx.fillStyle = "#ffc21a"; rrect(ctx, x - s * 1.0, by, s * 2.0, s * 2.3, s * 0.45); ctx.fill(); outline(lw);
            starPath(x, by + s * 1.05, s * 0.4); ctx.fillStyle = "#fff6c2"; ctx.fill();
            blob(x, hy, s, s * 0.98, "#ffd9b8", lw);
            ctx.beginPath(); ctx.arc(x, hy - s * 0.1, s * 1.02, Math.PI * 1.05, Math.PI * 1.95); ctx.quadraticCurveTo(x + s * 0.3, hy - s * 0.45, x, hy - s * 0.55); ctx.quadraticCurveTo(x - s * 0.4, hy - s * 0.4, x - s * 0.98, hy - s * 0.35); ctx.closePath(); ctx.fillStyle = "#7a4a2c"; ctx.fill(); outline(lw);
            string mood = done ? "happy" : "normal";
            eyes(x, hy + s * 0.05, s * 0.36, s * 0.12, mood);
            string ch = cold ? "rgba(120,170,255,.5)" : "rgba(255,126,154,.5)";
            blob(x - s * 0.6, hy + s * 0.35, s * 0.16, s * 0.1, ch); blob(x + s * 0.6, hy + s * 0.35, s * 0.16, s * 0.1, ch);
            if (done) { ctx.beginPath(); ctx.arc(x, hy + s * 0.35, s * 0.3, 0.1 * Math.PI, 0.9 * Math.PI); ctx.closePath(); ctx.fillStyle = "#c2456b"; ctx.fill(); outline(lw * 0.8); }
            else if (cold) { ctx.beginPath(); for (int i = 0; i <= 6; i++) ctx.lineTo(x - s * 0.3 + i * s * 0.1, hy + s * 0.48 + (i % 2 == 1 ? -s * 0.06 : s * 0.06)); outline(lw * 0.7); }
            else { ctx.beginPath(); ctx.arc(x, hy + s * 0.62, s * 0.22, 1.2 * Math.PI, 1.8 * Math.PI); outline(lw * 0.8); }
            if (w == "sun" && !done) { ctx.beginPath(); ctx.moveTo(x + s * 0.85, hy - s * 0.4); ctx.quadraticCurveTo(x + s * 1.0, hy - s * 0.1, x + s * 0.85, hy); ctx.quadraticCurveTo(x + s * 0.7, hy - s * 0.1, x + s * 0.85, hy - s * 0.4); ctx.fillStyle = "#7cc6f0"; ctx.fill(); }
            var SZ = new Dictionary<string, double> { ["head"] = s * 1.9, ["eyes"] = s * 1.2, ["neck"] = s * 1.3, ["body"] = s * 2.3, ["hands"] = s * 0.8, ["handR"] = s * 1.9, ["feet"] = s * 0.95, ["legs"] = s * 1.5 };
            foreach (var it in items)
            {
                if (!it.on) continue;
                double sz = SZ[it.slot];
                if (it.slot == "hands") { var a = anchor("handL"); var b = anchor("handR"); emoji(it.e, a.x, a.y, sz); emoji(it.e, b.x, b.y, sz); }
                else if (it.slot == "feet") { var a = anchor("footL"); var b = anchor("footR"); emoji(it.e, a.x, a.y - s * 0.2, sz); emoji(it.e, b.x, b.y - s * 0.2, sz); }
                else if (it.slot == "handR") { var a = anchor("handR"); emoji(it.e, a.x + s * 0.3, a.y - s * 0.9, sz); }
                else { var a = anchor(it.slot); emoji(it.e, a.x, a.y, sz); }
            }
            if (cold) speechBubble("Brrr!", x + s * 1.6, hy - s * 0.4, 18, 1);
            ctx.restore();
        }
        public override void enter(bool demo) { prev = null; round(); }
        public override void resize() => geom();
        public override void update(double dt)
        {
            joy = Math.max(0, joy - dt * 0.6); shake = Math.max(0, shake - dt * 2);
            foreach (var it in items) { it.shake = Math.max(0, it.shake - dt * 2); if (it.back > 0) { it.back = Math.max(0, it.back - dt * 3); it.x += (it.hx - it.x) * Math.min(1, dt * 12); it.y += (it.hy - it.y) * Math.min(1, dt * 12); } }
            if (w == "snow") snowfall(flakes, dt, 60);
            else if (w == "rain") { while (drops.Count < 60) drops.Add(new Drop { x = rand(0, W), y = rand(-H, 0), v = rand(500, 700) }); foreach (var d in drops) { d.y += d.v * dt; if (d.y > H) { d.y = rand(-60, 0); d.x = rand(0, W); } } }
        }
        public override void draw()
        {
            var sky = w == "rain" ? new[] { "#8fa6bf", "#c9d6e3" } : w == "snow" ? new[] { "#a9d8f5", "#eaf6ff" } : new[] { "#7fd0ff", "#e3f6ff" };
            var g = ctx.createLinearGradient(0, 0, 0, H); g.addColorStop(0, sky[0]); g.addColorStop(1, sky[1]); ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
            double gy = Ktop + Ks * 5.7;
            ctx.fillStyle = w == "snow" ? "#ffffff" : w == "rain" ? "#6aa86a" : "#8fd77c"; ctx.fillRect(0, gy, W, H - gy);
            if (w == "sun") { ctx.save(); ctx.translate(W * 0.82, TOP + 40); ctx.rotate(t * 0.3); ctx.fillStyle = "rgba(255,200,40,.6)"; for (int i = 0; i < 12; i++) { ctx.rotate(Math.PI / 6); ctx.beginPath(); ctx.ellipse(60, 0, 14, 5, 0, 0, Math.PI * 2); ctx.fill(); } ctx.restore(); blob(W * 0.82, TOP + 40, 40, 40, "#ffd23f", 3); }
            if (w == "rain") { foreach (var cx in new[] { W * 0.2, W * 0.75 }) { blob(cx, TOP + 20, 60, 30, "#e9eef5", 3); blob(cx + 40, TOP + 10, 40, 30, "#e9eef5"); blob(cx - 40, TOP + 14, 36, 26, "#e9eef5"); } blob(W * 0.25, gy + 40, 70, 14, "rgba(94,160,220,.5)"); blob(W * 0.8, gy + 70, 60, 12, "rgba(94,160,220,.5)"); }
            drawKid();
            if (w == "rain") { ctx.strokeStyle = "rgba(70,120,190,.6)"; ctx.lineWidth = 2; foreach (var d in drops) { ctx.beginPath(); ctx.moveTo(d.x, d.y); ctx.lineTo(d.x - 3, d.y + 14); ctx.stroke(); } }
            if (w == "snow") { ctx.fillStyle = "#fff"; foreach (var f in flakes) { ctx.beginPath(); ctx.arc(f.x, f.y, f.r, 0, Math.PI * 2); ctx.fill(); } }
            var p0 = toolbarPos(items.Count, 0); var p1 = toolbarPos(items.Count, items.Count - 1);
            ctx.fillStyle = "rgba(255,253,247,.92)"; rrect(ctx, p0.x - p0.r - 16, p0.y - p0.r - 10, p1.x - p0.x + p0.r * 2 + 32, p0.r * 2 + 20, 30); ctx.fill();
            foreach (var it in items)
            {
                if (it.on) continue;
                double sx = Math.sin(t * 35) * it.shake * 6;
                if (!it.drag) { ctx.beginPath(); ctx.arc(it.hx, it.hy, it.r, 0, Math.PI * 2); ctx.fillStyle = "#eeeaf4"; ctx.fill(); }
                emoji(it.e, it.x + sx, it.y, it.r * (it.drag ? 1.6 : 1.2));
            }
        }
        public override void down(double x, double y, int id)
        {
            if (done) { joy = 1; return; }
            var it = items.FirstOrDefault(q => !q.on && Math.hypot(x - q.x, y - q.y) < q.r + 8);
            if (it != null) { drag = new Drag { it = it, id = id, dx = it.x - x, dy = it.y - y }; it.drag = true; tone(600, 0.06, "sine", 0.09, 800); }
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.it.x = x + drag.dx; drag.it.y = y + drag.dy; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var it = drag.it; bool tap = Math.hypot(it.x - it.hx, it.y - it.hy) < 12; drag = null; it.drag = false;
            bool onKid = Math.abs(it.x - Kx) < Ks * 2.2 && it.y < Ktop + Ks * 6;
            if (!tap && !onKid) { it.back = 1; return; }
            if (it.ok)
            {
                it.on = true; popSound(700); buzz(15); burst(Kx, Ktop + Ks * 2, "#ffffff", 10, 200);
                say(Txt.Cap(it.n) + "!", true);
                if (items.Where(q => q.ok).All(q => q.on))
                {
                    done = true; joy = 1; fanfare(); confetti(4); reward();
                    string ww = w;
                    setTimeout(() => say(ww == "rain" ? "Hurá, jdeme skákat do louží!" : ww == "snow" ? "Teď mi je teploučko. Jdeme bobovat!" : "Jupí, jdeme na sluníčko!", true), 300);
                    setTimeout(() => { if (current == this) round(); }, 5000);
                }
            }
            else { it.shake = 1; it.back = 1; shake = 1; softNo(); say(Txt.Cap(it.n) + "? To se teď nehodí.", true); }
        }
    }

    /// <summary>Doktor: a poorly teddy. Thermometer, medicine, a plaster on the knee, then a big hug.</summary>
    public sealed class Doctor : Game
    {
        sealed class Fur { public string c, l; }
        static readonly Fur[] FURS = { new Fur { c = "#b07a4f", l = "#e8c49c" }, new Fur { c = "#d9a066", l = "#f6dcb8" }, new Fur { c = "#c9b8d9", l = "#efe6f7" } };
        sealed class Tool { public string e, n, target; }
        static readonly Tool[] TOOLS = { new Tool { e = "🌡️", n = "teploměr", target = "mouth" }, new Tool { e = "🥄", n = "lék", target = "mouth" }, new Tool { e = "🩹", n = "náplast", target = "knee" }, new Tool { e = "❤️", n = "pusinka", target = "head" } };
        sealed class Drag { public int id; public double x, y, sx, sy; }
        sealed class Fly { public double k, sx, sy, tx, ty, x, y; }
        Fur fur = FURS[0]; int step; double Tx, Ty, Ts; Drag drag; Fly fly; double therm, joy, shake; bool plaster, fever = true;

        void geom() { double avail = H - TOP - 130 * U - SAFE_B, s = Math.min(W * 0.17, avail / 4.0, 95 * U); Tx = W / 2; Ty = TOP + 14 + s * 1.1 + Math.max(0, (avail - s * 4.0) / 2); Ts = s; }
        (double x, double y) target(string name) => name == "mouth" ? (Tx, Ty + Ts * 0.5) : name == "knee" ? (Tx - Ts * 0.75, Ty + Ts * 2.45) : (Tx, Ty - Ts * 0.2);
        void reset(bool newFur) { if (newFur) fur = pick(FURS.Where(f => f != fur).ToList()); step = 0; therm = 0; joy = 0; plaster = false; fever = true; drag = null; fly = null; geom(); setTimeout(() => { if (current == this) say("Medvídkovi není dobře. Změříme mu teplotu!", true); }, 500); }
        void apply()
        {
            buzz(20);
            if (step == 0) { therm = 2.2; tone(1200, 0.1, "sine", 0.1); tone(1200, 0.1, "sine", 0.1, 0.25); setTimeout(() => say("Má horečku! Dáme mu lék.", true), 600); }
            else if (step == 1) { fever = false; tone(500, 0.15, "sine", 0.12, 700); setTimeout(() => say("Mňam, sladký sirup. A teď náplast na bolavé koleno.", true), 200); }
            else if (step == 2) { plaster = true; popSound(660); setTimeout(() => say("Ještě pusinku na zahojení!", true), 200); }
            else
            {
                joy = 6; fanfare(); confetti(4); reward();
                for (int i = 0; i < 10; i++) particles.Add(new Particle { emoji = "❤️", x = Tx + rand(-Ts, Ts), y = Ty, vx = rand(-60, 60), vy = -rand(80, 180), g = 0, life = 2, size = rand(24, 40) });
                setTimeout(() => say("Děkuju, už je mi dobře!", true), 300);
                setTimeout(() => { if (current == this) reset(true); }, 6000);
            }
            step++;
        }
        void drawTeddy()
        {
            double x = Tx, y = Ty, s = Ts, lw = Math.max(3, s * 0.06); bool happy = joy > 0; double jy = -Math.abs(Math.sin(joy * Math.PI * 2)) * s * 0.3 * (joy > 0 ? 1 : 0);
            ctx.save(); ctx.translate(Math.sin(t * 30) * shake * 5, jy);
            { double fy = y + s * 2.8, br = 1 + Math.sin(t * 2.2) * 0.02; ctx.translate(x, fy); ctx.scale(1 / Math.sqrt(br), br); ctx.translate(-x, -fy); }
            foreach (var sd in new[] { -1, 1 }) { blob(x + sd * s * 0.75, y + s * 2.45, s * 0.45, s * 0.38, fur.c, lw); blob(x + sd * s * 0.78, y + s * 2.5, s * 0.22, s * 0.18, fur.l); }
            blob(x, y + s * 1.65, s * 1.1, s * 1.0, fur.c, lw);
            blob(x, y + s * 1.75, s * 0.65, s * 0.62, fur.l);
            foreach (var sd in new[] { -1, 1 }) blob(x + sd * s * 1.05, y + s * 1.45 + (happy ? -s * 0.4 : 0), s * 0.3, s * 0.55, fur.c, lw, sd * (happy ? -0.9 : 0.4));
            foreach (var sd in new[] { -1, 1 }) { blob(x + sd * s * 0.75, y - s * 0.7, s * 0.34, s * 0.34, fur.c, lw); blob(x + sd * s * 0.75, y - s * 0.7, s * 0.18, s * 0.18, fur.l); }
            blob(x, y, s, s * 0.92, fur.c, lw);
            blob(x, y + s * 0.38, s * 0.42, s * 0.32, fur.l, lw * 0.8);
            blob(x, y + s * 0.25, s * 0.15, s * 0.1, INK);
            eyes(x, y - s * 0.15, s * 0.34, s * 0.1, happy ? "happy" : fever ? "sad" : "normal");
            ctx.beginPath();
            if (happy || !fever) ctx.arc(x, y + s * 0.38, s * 0.16, 0.15 * Math.PI, 0.85 * Math.PI); else ctx.arc(x, y + s * 0.58, s * 0.14, 1.2 * Math.PI, 1.8 * Math.PI);
            outline(lw * 0.8);
            string cheek = fever ? "rgba(255,80,80,.55)" : "rgba(255,126,154,.4)";
            blob(x - s * 0.58, y + s * 0.2, s * 0.15, s * 0.1, cheek); blob(x + s * 0.58, y + s * 0.2, s * 0.15, s * 0.1, cheek);
            var k = target("knee");
            if (!plaster) { ctx.strokeStyle = "#e0453a"; ctx.lineWidth = 3; for (int i = 0; i < 3; i++) { ctx.beginPath(); ctx.moveTo(k.x - 10, k.y - 8 + i * 7); ctx.lineTo(k.x + 10, k.y - 12 + i * 7); ctx.stroke(); } }
            else emoji("🩹", k.x, k.y, s * 0.7);
            if (therm > 0) { ctx.save(); ctx.translate(x + s * 0.3, y + s * 0.45); ctx.rotate(-0.6); emoji("🌡️", 0, 0, s * 0.7); ctx.restore(); }
            ctx.restore();
            if (therm > 0) speechBubble("38,5 °C", x + s * 1.3, y - s * 0.4, 20, Math.min(1, therm * 2));
            if (fever && !happy) { ctx.fillStyle = "#7cc6f0"; ctx.beginPath(); ctx.moveTo(x + s * 0.8, y - s * 0.55); ctx.quadraticCurveTo(x + s * 0.95, y - s * 0.3, x + s * 0.8, y - s * 0.22); ctx.quadraticCurveTo(x + s * 0.65, y - s * 0.3, x + s * 0.8, y - s * 0.55); ctx.fill(); }
        }
        public override void enter(bool demo) { reset(true); }
        public override void resize() => geom();
        public override void update(double dt)
        {
            therm = Math.max(0, therm - dt); joy = Math.max(0, joy - dt * 0.5); shake = Math.max(0, shake - dt * 2);
            if (fly != null)
            {
                fly.k = Math.min(1, fly.k + dt * 2.2);
                fly.x = fly.sx + (fly.tx - fly.sx) * fly.k; fly.y = fly.sy + (fly.ty - fly.sy) * fly.k - Math.sin(fly.k * Math.PI) * 80;
                if (fly.k >= 1) { fly = null; apply(); }
            }
        }
        public override void draw()
        {
            var g = ctx.createLinearGradient(0, 0, 0, H); g.addColorStop(0, "#e6f7f1"); g.addColorStop(1, "#cfeee3"); ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
            blob(W * 0.15, TOP + 30, 28, 28, "#ffffff", 3); ctx.fillStyle = "#ff5a4e"; ctx.fillRect(W * 0.15 - 6, TOP + 14, 12, 32); ctx.fillRect(W * 0.15 - 16, TOP + 24, 32, 12);
            double by = Ty + Ts * 2.75;
            ctx.fillStyle = "#ffffff"; rrect(ctx, W * 0.08, by - 10, W * 0.84, 34, 14); ctx.fill(); outline(3);
            ctx.fillStyle = "#7cc6f0"; rrect(ctx, W * 0.08, by + 24, W * 0.84, 20, 8); ctx.fill(); outline(3);
            drawTeddy();
            if (step < 4)
            {
                drawToolbar(TOOLS.Select(tl => tl.e).ToArray(), step);
                if (drag == null && fly == null) { var tg = target(TOOLS[step].target); ctx.beginPath(); ctx.arc(tg.x, tg.y, Ts * (0.45 + 0.08 * Math.sin(t * 5)), 0, Math.PI * 2); ctx.strokeStyle = "rgba(255,194,26,.9)"; ctx.lineWidth = 4; ctx.setLineDash(new double[] { 8, 8 }); ctx.stroke(); ctx.setLineDash(new double[0]); }
            }
            if (drag != null) emoji(TOOLS[step].e, drag.x, drag.y, 70);
            if (fly != null) emoji(TOOLS[step].e, fly.x, fly.y, 70);
        }
        public override void down(double x, double y, int id)
        {
            if (step >= 4) { if (hitR(x, y, Tx, Ty, Ts * 1.5)) { joy = Math.max(joy, 1); tone(880, 0.1, "sine", 0.1, 1100); } return; }
            if (fly != null) return;
            var p = toolbarPos(TOOLS.Length, step);
            if (Math.hypot(x - p.x, y - p.y) < p.r + 8) { drag = new Drag { id = id, x = x, y = y, sx = x, sy = y }; tone(600, 0.06, "sine", 0.09, 800); return; }
            if (step == 3 && hitR(x, y, Tx, Ty, Ts * 1.5)) { apply(); return; }
            shake = 0.5;
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.x = x; drag.y = y; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var d = drag; drag = null;
            var tg = target(TOOLS[step].target);
            if (Math.hypot(d.x - d.sx, d.y - d.sy) < 12) { fly = new Fly { k = 0, sx = d.x, sy = d.y, tx = tg.x, ty = tg.y, x = d.x, y = d.y }; return; }
            if (Math.hypot(d.x - tg.x, d.y - tg.y) < Ts * 0.9) apply();
            else { tone(300, 0.1, "sine", 0.06, 260); say("Sem to nepatří. Zkus to tam, kde to svítí.", true); }
        }
    }
}
