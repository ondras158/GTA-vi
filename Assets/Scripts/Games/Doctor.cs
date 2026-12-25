using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;

namespace Bublinky
{
    /// <summary>Doktor: a poorly animal, a different one each time. Listen to its heart, take its temperature, give it syrup, put a
    /// plaster on the knee and a kiss on top. Each tool can be dragged to the glowing place or just tapped.</summary>
    public sealed class Doctor : Game
    {
        const double TAU = Math.PI * 2; const int STEPS = 5;
        static readonly string[] TARGET = { "chest", "mouth", "mouth", "knee", "head" };
        sealed class Drag { public int id; public double x, y, sx, sy; }
        sealed class Fly { public double k, sx, sy, tx, ty, x, y; }
        Pet pet; int step, visit; double Tx, Ty, Ts, listen, therm, gulp, joy, shake, tickle, idle, lookX, lookY, beepT, slide; bool plaster, fever = true; Drag drag; Fly fly;

        void geom() { double avail = H - TOP - 124 * U - SAFE_B, s = Math.min(W * 0.19, avail / 4.05, 112 * U); Tx = W / 2; Ty = TOP + 10 + s * 1.2 + Math.max(0, (avail - s * 4.05) / 2); Ts = s; }
        double bedY => Ty + Ts * 2.28;
        (double x, double y) target(int st)
        {
            switch (TARGET[st]) { case "chest": return (Tx, Ty + Ts * 1.42); case "mouth": var m = mouth(pet); return (Tx + m.x * Ts, Ty + (m.y + 0.06) * Ts); case "knee": return (Tx - Ts * 0.78, Ty + Ts * 2.08); default: return (Tx, Ty - Ts * 0.55); }
        }
        void reset(bool newPet)
        {
            if (newPet || pet == null) { var old = pet; pet = pick(PETS.Where(q => q != old).ToList()); slide = 1; }
            step = 0; visit++; listen = therm = gulp = joy = tickle = idle = 0; plaster = false; fever = true; drag = null; fly = null; geom(); int no = visit;
            setTimeout(() => { if (current == this && no == visit) say(pet.n + " je " + (pet.g == "f" ? "nemocná" : pet.g == "n" ? "nemocné" : "nemocný") + ". Poslechneme srdíčko!", true); }, 600);
        }
        void after(double ms, System.Action what) { int no = visit; setTimeout(() => { if (current == this && no == visit) what(); }, ms); }
        void voice() { animalSound(ANIMALS.FirstOrDefault(a => a.e == pet.e) ?? ANIMALS.First(a => a.e == "🐻")); }

        void apply()
        {
            buzz(20); idle = 0;
            if (step == 0) { listen = 2.6; for (int i = 0; i < 3; i++) { tone(74, 0.16, "sine", 0.4, 50, i * 0.75); tone(62, 0.2, "sine", 0.32, 44, i * 0.75 + 0.2); } after(1300, () => say("Buch, buch! Teď změříme teplotu.", true)); }
            else if (step == 1) { therm = 3; for (int i = 0; i < 6; i++) tone(500 + i * 90, 0.08, "sine", 0.06, 0, i * 0.22); tone(1200, 0.12, "sine", 0.1, 0, 1.5); tone(1200, 0.12, "sine", 0.1, 0, 1.7); after(1500, () => say("Má horečku! Pomůže lék.", true)); }
            else if (step == 2) { gulp = 1; fever = false; tone(300, 0.12, "sine", 0.14, 180); tone(280, 0.12, "sine", 0.14, 160, 0.2); chime(); for (int i = 0; i < 10; i++) particles.Add(new Particle { x = Tx + rand(-1, 1) * Ts, y = Ty + rand(-0.6, 0.6) * Ts, vx = 0, vy = rand(-70, -30), g = 0, life = 1, size = rand(6, 11), color = pick(new[] { "#fff3a8", "#ffc4dc", "#ffffff" }), star = true }); after(300, () => say("Mňam, sladký sirup. A teď náplast na bolavé koleno.", true)); }
            else if (step == 3) { plaster = true; joy = 0.8; popSound(660); after(200, () => say("Ještě pusinku na zahojení!", true)); }
            else
            {
                joy = 9; tone(700, 0.09, "sine", 0.12, 1500); fanfare(); confetti(4); reward(); voice();
                for (int i = 0; i < 11; i++) particles.Add(new Particle { emoji = "❤️", x = Tx + rand(-Ts, Ts), y = Ty, vx = rand(-60, 60), vy = -rand(80, 180), g = 0, life = 2, size = rand(24, 40) });
                after(300, () => say("Děkuju, už je mi dobře!", true)); after(4500, voice); after(7000, () => reset(true)); // the new sticker covers about four seconds of it
            }
            step++;
        }

        // ---------- tools, drawn to size s around (x, y) ----------
        static void tool(int k, double x, double y, double s, double tilt = 0)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(tilt); ctx.scale(s, s); ctx.lineCap = "round"; ctx.lineJoin = "round";
            switch (k)
            {
                case 0: // stethoscope
                    void tube() { ctx.beginPath(); ctx.moveTo(-0.3, -0.42); ctx.quadraticCurveTo(-0.34, 0.02, -0.06, 0.05); ctx.quadraticCurveTo(0.22, 0.02, 0.18, -0.42); ctx.moveTo(-0.06, 0.05); ctx.bezierCurveTo(-0.06, 0.5, 0.3, 0.5, 0.31, 0.24); ctx.stroke(); }
                    ctx.lineWidth = 0.12; ctx.strokeStyle = "#1f6fae"; tube(); ctx.lineWidth = 0.075; ctx.strokeStyle = "#4db1f0"; tube();
                    foreach (var u in new[] { -0.3, 0.18 }) flat(u, -0.44, 0.065, 0.055, "#4a4458");
                    soft(0.31, 0.17, 0.155, 0.155, "#cfd8e3", 0.03); flat(0.31, 0.17, 0.085, 0.085, "#ff7e9a"); break;
                case 1: // thermometer
                    ctx.rotate(0.6); ctx.fillStyle = "#8fb4d6"; rrect(ctx, -0.115, -0.5, 0.23, 0.78, 0.11); ctx.fill(); flat(0, 0.32, 0.19, 0.19, "#8fb4d6"); ctx.fillStyle = "#ffffff"; rrect(ctx, -0.08, -0.465, 0.16, 0.75, 0.08); ctx.fill(); flat(0, 0.32, 0.15, 0.15, "#ffffff"); flat(0, 0.32, 0.115, 0.115, "#ff4d4d"); ctx.fillStyle = "#ff4d4d"; rrect(ctx, -0.035, -0.1, 0.07, 0.4, 0.035); ctx.fill();
                    ctx.lineWidth = 0.025; ctx.strokeStyle = "#7b8da3"; for (int i = 0; i < 5; i++) { ctx.beginPath(); ctx.moveTo(0.02, -0.36 + i * 0.1); ctx.lineTo(0.075, -0.36 + i * 0.1); ctx.stroke(); } flat(-0.04, 0.28, 0.035, 0.025, "#fff"); break;
                case 2: // syrup bottle and spoon
                    ctx.fillStyle = "#7a3b1c"; rrect(ctx, -0.36, -0.2, 0.44, 0.62, 0.1); ctx.fill(); ctx.fillStyle = "#b85c2b"; rrect(ctx, -0.33, -0.17, 0.38, 0.56, 0.08); ctx.fill(); ctx.fillStyle = "#ffffff"; rrect(ctx, -0.29, -0.03, 0.3, 0.27, 0.04); ctx.fill(); flat(-0.14, 0.07, 0.055, 0.055, "#ff5a6e"); flat(-0.09, 0.13, 0.055, 0.055, "#ff5a6e"); flat(-0.12, 0.02, 0.05, 0.022, "#3cc46e", -0.5); ctx.fillStyle = "#e9edf3"; rrect(ctx, -0.24, -0.4, 0.2, 0.2, 0.04); ctx.fill(); ctx.fillStyle = "#b9c4d2"; ctx.fillRect(-0.24, -0.25, 0.2, 0.05);
                    ctx.save(); ctx.translate(0.28, 0.02); ctx.rotate(0.35); ctx.lineWidth = 0.07; ctx.strokeStyle = "#a9b5c4"; ctx.beginPath(); ctx.moveTo(0, 0.4); ctx.lineTo(0, -0.12); ctx.stroke(); soft(0, -0.26, 0.13, 0.18, "#d5dde7", 0.025); flat(0, -0.25, 0.09, 0.13, "#ff5a6e"); flat(-0.03, -0.3, 0.025, 0.035, "#ffc0c8"); ctx.restore(); break;
                case 3: // plaster
                    ctx.rotate(-0.5); ctx.fillStyle = "#c98b55"; rrect(ctx, -0.48, -0.17, 0.96, 0.34, 0.17); ctx.fill(); ctx.fillStyle = "#f7c795"; rrect(ctx, -0.455, -0.145, 0.91, 0.29, 0.145); ctx.fill(); ctx.fillStyle = "#fff0dc"; rrect(ctx, -0.16, -0.145, 0.32, 0.29, 0.03); ctx.fill(); foreach (var u in new[] { -0.36, -0.26, 0.26, 0.36 }) foreach (var v in new[] { -0.05, 0.05 }) flat(u, v, 0.018, 0.018, "#c98b55"); starPath(0, 0, 0.1); ctx.fillStyle = "#ff7eb6"; ctx.fill(); break;
                default: // a kiss
                    ctx.beginPath(); ctx.moveTo(0, 0.42); ctx.bezierCurveTo(-0.7, -0.02, -0.46, -0.48, -0.2, -0.42); ctx.quadraticCurveTo(-0.05, -0.38, 0, -0.2); ctx.quadraticCurveTo(0.05, -0.38, 0.2, -0.42); ctx.bezierCurveTo(0.46, -0.48, 0.7, -0.02, 0, 0.42); ctx.closePath(); ctx.fillStyle = "#ff4d6d"; ctx.fill(); ctx.lineWidth = 0.04; ctx.strokeStyle = "#b3203f"; ctx.stroke(); flat(-0.24, -0.22, 0.09, 0.055, "rgba(255,255,255,.75)", -0.6); break;
            }
            ctx.restore();
        }

        // ---------- the patient ----------
        void drawPatient()
        {
            double x = Tx + slide * slide * W, y = Ty, s = Ts, lw = Math.max(2.5, s * 0.045); bool glad = joy > 0 || tickle > 0, well = step >= STEPS; string c = pet.c, limb = pet.e == "🐼" ? "#3a3645" : c;
            ctx.save(); ctx.translate(Math.sin(t * 30) * shake * 4, well ? -Math.abs(Math.sin(t * 5)) * s * 0.16 : -Math.abs(Math.sin(joy * Math.PI * 2)) * Math.min(1, joy) * s * 0.12);
            double br = 1 + Math.sin(t * (fever ? 3.4 : 2.2)) * 0.013; ctx.translate(x, bedY); ctx.scale(1 / br, br); ctx.translate(-x, -bedY);
            tail(pet, x, y + s * 0.55, s, glad);
            Toon.plump(x, y + s * 1.5, s * 0.98, s * 0.9, c); Toon.plump(x, y + s * 1.62, s * 0.62, s * 0.62, pet.light); Toon.glow(x, y + s * 0.92, s * 0.8, s * 0.3, "60,20,70", 0.28); flat(x, y + s * 1.98, s * 0.035, s * 0.05, shade(pet.light, -0.25));
            // legs stretched towards us, with round soles
            foreach (var sd in new[] { -1, 1 })
            {
                double fx = x + sd * s * 0.8, fy = y + s * 2.1; Toon.plump(fx - sd * s * 0.12, fy - s * 0.1, s * 0.42, s * 0.33, limb); Toon.plump(fx + sd * s * 0.08, fy + s * 0.02, s * 0.33, s * 0.37, limb); flat(fx + sd * s * 0.09, fy + s * 0.1, s * 0.16, s * 0.15, pet.e == "🐼" ? "#6a6478" : pet.light); for (int i = -1; i <= 1; i++) flat(fx + sd * s * 0.09 + i * s * 0.13, fy - s * 0.13 + Math.abs(i) * s * 0.04, s * 0.055, s * 0.06, pet.e == "🐼" ? "#6a6478" : pet.light);
            }
            // arms: on the tummy when poorly, up in the air when well
            double up = well ? 1 : 0, wv = Math.sin(t * 10) * 0.15 * up;
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(x + sd * s * 0.82, y + s * 1.18); ctx.rotate(sd * (up > 0 ? -2.25 + wv : fever ? 0.75 : 0.1)); Toon.plump(0, s * 0.36, s * 0.23, s * 0.46, limb); if (well && sd > 0) { ctx.translate(0, s * 0.78); ctx.rotate(Math.PI + 0.2); ctx.strokeStyle = "#ffffff"; ctx.lineCap = "round"; ctx.lineWidth = s * 0.055; ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(0, -s * 0.5); ctx.stroke(); soft(0, -s * 0.66, s * 0.22, s * 0.22, "#ff5a8c", lw * 0.7); ctx.strokeStyle = "#ffd6e3"; ctx.lineWidth = s * 0.05; ctx.beginPath(); ctx.arc(0, -s * 0.66, s * 0.11, 0.3, 4.9); ctx.stroke(); } ctx.restore(); }
            // the sore knee, later with the plaster
            double kx = x - s * 0.78, ky = y + s * 2.08;
            if (!plaster) { flat(kx, ky, s * 0.17, s * 0.13, "rgba(255,70,80,.45)"); ctx.strokeStyle = "#d8323c"; ctx.lineWidth = s * 0.035; ctx.lineCap = "round"; for (int i = -1; i <= 1; i++) { ctx.beginPath(); ctx.moveTo(kx - s * 0.09, ky + i * s * 0.055 + s * 0.02); ctx.lineTo(kx + s * 0.09, ky + i * s * 0.055 - s * 0.02); ctx.stroke(); } }
            else tool(3, kx, ky, s * 0.52, 0.35);
            head(pet, x, y, s, new PetFace { mood = glad || listen > 0 || gulp > 0 ? "glad" : fever ? "sad" : "normal", lookX = lookX, lookY = lookY, shake = well ? 0 : shake * 0.4, bow = well, trunkUp = well });
            if (fever)
            {
                // an ice bag on the head, and drops of sweat
                ctx.save(); ctx.translate(x - s * 0.05, y - s * 0.93); ctx.rotate(-0.08 + Math.sin(t * 2) * 0.02); soft(0, 0, s * 0.46, s * 0.27, "#8fc9f5", lw * 0.9); for (int i = 0; i < 3; i++) { ctx.fillStyle = "rgba(255,255,255,.6)"; ctx.save(); ctx.translate((i - 1) * s * 0.22, s * 0.05 * (i % 2)); ctx.rotate(i * 0.7); ctx.fillRect(-s * 0.06, -s * 0.06, s * 0.12, s * 0.12); ctx.restore(); } soft(0, -s * 0.27, s * 0.13, s * 0.08, "#ff5a6e", lw * 0.7); ctx.restore();
                for (int i = 0; i < 2; i++) { double p = (t * 0.5 + i * 0.5) % 1, dx = x + (i == 0 ? -0.84 : 0.84) * s, dy = y + (-0.4 + p * 0.7) * s; ctx.globalAlpha = 1 - p; ctx.beginPath(); ctx.moveTo(dx, dy - s * 0.12); ctx.quadraticCurveTo(dx + s * 0.1, dy + s * 0.03, dx, dy + s * 0.07); ctx.quadraticCurveTo(dx - s * 0.1, dy + s * 0.03, dx, dy - s * 0.12); ctx.fillStyle = "#6fc4f2"; ctx.fill(); ctx.globalAlpha = 1; }
            }
            if (listen > 0)
            {
                double b = Math.max(0, Math.sin((2.6 - listen) * TAU / 0.75)); tool(4, x, y + s * 1.4, s * (0.5 + b * 0.16)); ctx.strokeStyle = $"rgba(255,90,120,{0.6 * (1 - b)})"; ctx.lineWidth = 4; ctx.beginPath(); ctx.arc(x, y + s * 1.4, s * (0.4 + b * 0.35), 0, TAU); ctx.stroke(); tool(0, x + s * 0.3, y + s * 1.3, s * 0.8, 0.9);
            }
            if (therm > 0)
            {
                // the thermometer in the mouth: the red column climbs
                var m = target(1); double k = Math.min(1, (3 - therm) / 1.4), L = s * 0.95; ctx.save(); ctx.translate(m.x + slide * slide * W, m.y); ctx.rotate(-0.55); ctx.fillStyle = "#8fb4d6"; rrect(ctx, 0, -s * 0.095, L, s * 0.19, s * 0.095); ctx.fill(); ctx.fillStyle = "#ffffff"; rrect(ctx, s * 0.02, -s * 0.07, L - s * 0.04, s * 0.14, s * 0.07); ctx.fill(); ctx.fillStyle = "#ff4d4d"; rrect(ctx, s * 0.05, -s * 0.03, s * 0.1 + (L - s * 0.25) * k, s * 0.06, s * 0.03); ctx.fill(); ctx.restore();
            }
            ctx.restore();
            if (therm > 0 && therm < 1.7) speechBubble("38,5 °C", x + s * 1.35, y - s * 0.35, Math.max(18, s * 0.24), Math.min(1, therm * 2));
        }

        // ---------- the surgery ----------
        void backdrop()
        {
            double fl = bedY + Ts * 1.1, s = Ts; var g = ctx.createLinearGradient(0, 0, 0, fl); g.addColorStop(0, "#e9faf4"); g.addColorStop(1, "#c4ecdf"); ctx.fillStyle = g; ctx.fillRect(0, 0, W, fl);
            ctx.fillStyle = "rgba(255,255,255,.45)"; for (double x = 0; x < W; x += 56) ctx.fillRect(x, 0, 28, fl); double wy = bedY - s * 0.55; ctx.fillStyle = "#8ed3bd"; ctx.fillRect(0, wy, W, fl - wy); ctx.fillStyle = "#ffffff"; ctx.fillRect(0, wy - 6, W, 10); ctx.fillStyle = "rgba(255,255,255,.2)"; for (double x = 10; x < W; x += 84) { rrect(ctx, x, wy + 16, 64, fl - wy - 32, 8); ctx.fill(); }
            var f = ctx.createLinearGradient(0, fl, 0, H); f.addColorStop(0, "#e6d3bb"); f.addColorStop(1, "#d3b995"); ctx.fillStyle = f; ctx.fillRect(0, fl, W, H - fl); ctx.fillStyle = "#ffffff"; ctx.fillRect(0, fl - 8, W, 10); ctx.fillStyle = "rgba(43,35,64,.1)"; ctx.fillRect(0, fl + 2, W, 4);
            // cabinet with the red cross on the left, an animal eye chart below it when there is room
            double cw = Math.min(s * 1.15, W * 0.17), cx = Math.max(12, Tx - s * 3.35), cy = Math.max(TOP + 78, Ty - s * 0.75); ctx.fillStyle = "rgba(43,35,64,.12)"; rrect(ctx, cx + 3, cy + 6, cw, cw * 0.95, 10); ctx.fill(); ctx.fillStyle = "#ffffff"; rrect(ctx, cx, cy, cw, cw * 0.95, 10); ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#a9c9c0"; ctx.stroke(); ctx.fillStyle = "#ff5a5a"; rrect(ctx, cx + cw * 0.41, cy + cw * 0.2, cw * 0.18, cw * 0.55, 4); ctx.fill(); rrect(ctx, cx + cw * 0.225, cy + cw * 0.385, cw * 0.55, cw * 0.18, 4); ctx.fill();
            if (W > H)
            {
                double px = cx + cw * 1.2, py = cy - cw * 0.1, pw = cw * 0.72, ph = cw * 1.05; ctx.fillStyle = "#ffffff"; rrect(ctx, px, py, pw, ph, 6); ctx.fill(); ctx.strokeStyle = "#e0b26a"; ctx.lineWidth = 4; ctx.stroke(); int n = 0; foreach (var (row, k, z) in new[] { (0.2, 1, 0.13), (0.45, 2, 0.095), (0.66, 3, 0.07), (0.84, 4, 0.05) }) for (int i = 0; i < k; i++) { double sx = px + pw * (0.5 + (i - (k - 1) / 2.0) * 0.24); starPath(sx, py + ph * row, pw * z); ctx.fillStyle = new[] { "#ff5a4e", "#3d8bff", "#3cc46e", "#ffc21a", "#a066ff" }[n++ % 5]; ctx.fill(); }
                // jars on a shelf
                double sx0 = Tx + s * 2.1, sy = Ty - s * 0.55, sw = s * 1.5; ctx.fillStyle = "rgba(43,35,64,.12)"; rrect(ctx, sx0, sy + 5, sw, 11, 5); ctx.fill(); ctx.fillStyle = "#d9a066"; rrect(ctx, sx0, sy, sw, 11, 5); ctx.fill();
                for (int i = 0; i < 3; i++) { double jx = sx0 + sw * (0.18 + i * 0.32), jw = sw * 0.23, jh = sw * 0.3; ctx.fillStyle = "rgba(255,255,255,.75)"; rrect(ctx, jx - jw / 2, sy - jh, jw, jh, 6); ctx.fill(); ctx.strokeStyle = "#a9c9c0"; ctx.lineWidth = 2; ctx.stroke(); for (int j = 0; j < 6; j++) flat(jx + ((j % 3) - 1) * jw * 0.26, sy - jh * (0.16 + (j / 3) * 0.24), jw * 0.13, jw * 0.13, new[] { "#ff7eb6", "#ffd23f", "#7cc6f0" }[(i + j) % 3]); ctx.fillStyle = new[] { "#ff5a6e", "#3d8bff", "#3cc46e" }[i]; rrect(ctx, jx - jw * 0.56, sy - jh - jw * 0.18, jw * 1.12, jw * 0.24, 4); ctx.fill(); }
            }
        }
        double bedW => Math.min(W * 0.94, Ts * 4.6);
        void drawBed()
        {
            double w = bedW, x = Tx - w / 2, y = bedY, s = Ts; ctx.fillStyle = "rgba(43,35,64,.14)"; ctx.beginPath(); ctx.ellipse(Tx, y + s * 1.18, w * 0.52, s * 0.12, 0, 0, TAU); ctx.fill();
            foreach (var u in new[] { 0.1, 0.9 }) { ctx.fillStyle = "#9fb0c2"; ctx.fillRect(x + w * u - s * 0.05, y + s * 0.3, s * 0.1, s * 0.72); flat(x + w * u, y + s * 1.07, s * 0.12, s * 0.12, "#4a4458"); flat(x + w * u, y + s * 1.07, s * 0.05, s * 0.05, "#c9d3de"); }
            ctx.fillStyle = "#7ea9d8"; rrect(ctx, x, y + s * 0.26, w, s * 0.26, s * 0.1); ctx.fill(); ctx.fillStyle = "#ffffff"; rrect(ctx, x - s * 0.03, y, w + s * 0.06, s * 0.34, s * 0.14); ctx.fill(); ctx.lineWidth = 2.5; ctx.strokeStyle = "#a9bfd6"; ctx.stroke();
            ctx.fillStyle = "#ffd6e3"; ctx.beginPath(); ctx.moveTo(x + w * 0.2, y + s * 0.02); ctx.lineTo(x + w * 0.8, y + s * 0.02); ctx.lineTo(x + w * 0.8, y + s * 0.62); for (int i = 0; i < 8; i++) { double u0 = x + w * (0.8 - i * 0.075), u1 = u0 - w * 0.075; ctx.quadraticCurveTo((u0 + u1) / 2, y + s * 0.76, u1, y + s * 0.62); } ctx.closePath(); ctx.fill(); for (int i = 0; i < 6; i++) tool(4, x + w * (0.26 + i * 0.096), y + s * (0.3 + (i % 2) * 0.13), s * 0.13);
        }
        (double x, double y, double w) monitor() { double w = Math.min(Ts * 1.1, W * 0.2); return (Math.min(W - w - 10, Tx + Ts * 2.2), bedY - Ts * 1.32, w); }
        void drawMonitor()
        {
            // heart monitor: quick and jagged while the animal is ill, calm with a smile when it is well
            var (x, y, w) = monitor(); double h = w * 0.74; ctx.fillStyle = "#9fb0c2"; ctx.fillRect(x + w * 0.46, y + h, w * 0.08, bedY + Ts * 1.05 - y - h); ctx.fillStyle = "#7d8fa3"; rrect(ctx, x + w * 0.18, bedY + Ts * 1.02, w * 0.64, Ts * 0.09, 5); ctx.fill();
            ctx.fillStyle = "#eef3f8"; rrect(ctx, x, y, w, h, w * 0.1); ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#9fb0c2"; ctx.stroke(); double ix = x + w * 0.08, iy = y + h * 0.11, iw = w * 0.84, ih = h * 0.64; ctx.fillStyle = "#1f3b46"; rrect(ctx, ix, iy, iw, ih, w * 0.05); ctx.fill();
            ctx.strokeStyle = fever ? "#ff8a7a" : "#6ff0a8"; ctx.lineWidth = Math.max(2, w * 0.03); ctx.lineJoin = "round"; ctx.beginPath(); double per = fever ? 0.36 : 0.62;
            for (int i = 0; i <= 40; i++) { double u = i / 40.0, q = ((u + t * (fever ? 0.55 : 0.3)) % per) / per, v = q < 0.08 ? q / 0.08 * 0.3 : q < 0.16 ? 0.3 - (q - 0.08) / 0.08 * 1.1 : q < 0.24 ? -0.8 + (q - 0.16) / 0.08 * 0.8 : 0; double px = ix + u * iw, py = iy + ih * (0.58 + v * 0.45); if (i == 0) ctx.moveTo(px, py); else ctx.lineTo(px, py); } ctx.stroke();
            for (int i = 0; i < 3; i++) flat(x + w * (0.2 + i * 0.16), y + h * 0.88, w * 0.045, w * 0.045, i == 0 && beepT > 0 ? "#ffffff" : new[] { "#ff5a4e", "#ffc21a", "#3cc46e" }[i]); tool(4, x + w * 0.82, y + h * 0.88, w * 0.13);
        }

        // ---------- loop ----------
        public override void enter(bool demo) { reset(true); }
        public override void resize() => geom();
        public override void update(double dt)
        {
            listen = Math.max(0, listen - dt); therm = Math.max(0, therm - dt); gulp = Math.max(0, gulp - dt); joy = Math.max(0, joy - dt); shake = Math.max(0, shake - dt * 2); tickle = Math.max(0, tickle - dt); beepT = Math.max(0, beepT - dt); slide = Math.max(0, slide - dt * 1.4);
            idle = drag == null && fly == null && step < STEPS && !busy ? idle + dt : 0;
            double tx = 0, ty = 0; if (drag != null) { tx = Math.max(-1, Math.min(1, (drag.x - Tx) / (Ts * 1.6))); ty = Math.max(-1, Math.min(1, (drag.y - Ty) / (Ts * 1.6))); } lookX += (tx - lookX) * Math.min(1, dt * 7); lookY += (ty - lookY) * Math.min(1, dt * 7);
            if (fly == null) return;
            fly.k = Math.min(1, fly.k + dt * 2.2); fly.x = fly.sx + (fly.tx - fly.sx) * fly.k; fly.y = fly.sy + (fly.ty - fly.sy) * fly.k - Math.sin(fly.k * Math.PI) * 80;
            if (fly.k >= 1) { fly = null; apply(); }
        }
        /// <summary>The heart is being listened to or the temperature taken; the next tool waits for it.</summary>
        bool busy => listen > 0.6 || therm > 0.8;
        public override void draw()
        {
            cachedLayer("doctor", "doctor|" + Ts + "|" + Ty, backdrop); drawMonitor(); drawBed(); drawPatient();
            if (step >= STEPS) return;
            double r0 = 0; var a = toolbarPos(STEPS, 0); var b = toolbarPos(STEPS, STEPS - 1); r0 = a.r; ctx.fillStyle = "rgba(255,253,247,.94)"; rrect(ctx, a.x - r0 - 16, a.y - r0 - 10, b.x - a.x + r0 * 2 + 32, r0 * 2 + 20, 30); ctx.fill();
            for (int i = 0; i < STEPS; i++)
            {
                var p = toolbarPos(STEPS, i); bool act = i == step && !busy, past = i < step; double r = p.r * (act ? 1 + 0.05 * Math.sin(t * 5) : 0.86); flat(p.x, p.y, r, r, act ? "#ffe7a3" : past ? "#d6f3cf" : "#eef1f8"); if (act) { ctx.beginPath(); ctx.arc(p.x, p.y, r, 0, TAU); ctx.lineWidth = 4; ctx.strokeStyle = "#ff9a1f"; ctx.stroke(); }
                if (!(i == step && (drag != null || fly != null))) { ctx.globalAlpha = act || past ? 1 : 0.4; double hop = act && idle > 3 ? Math.abs(Math.sin(t * 4)) * r * 0.25 : 0; tool(i, p.x, p.y - hop, r * 1.45); ctx.globalAlpha = 1; }
                if (past) { double qx = p.x + r * 0.7, qy = p.y - r * 0.7; flat(qx, qy, 10, 10, "#3cc46e"); ctx.strokeStyle = "#fff"; ctx.lineWidth = 3; ctx.lineCap = "round"; ctx.beginPath(); ctx.moveTo(qx - 5, qy); ctx.lineTo(qx - 1, qy + 4); ctx.lineTo(qx + 5, qy - 4); ctx.stroke(); }
            }
            if (fly == null && !busy && slide <= 0) { var g = target(step); double q = Ts * (0.42 + 0.06 * Math.sin(t * 5)); ctx.beginPath(); ctx.arc(g.x, g.y, q, 0, TAU); ctx.fillStyle = "rgba(255,220,90,.22)"; ctx.fill(); ctx.lineWidth = 5; ctx.lineCap = "round"; ctx.strokeStyle = "#ffc21a"; ctx.setLineDash(new double[] { 10, 11 }); ctx.stroke(); ctx.setLineDash(new double[0]); }
            double sz = Math.max(70, Ts * 0.85); if (drag != null) tool(step, drag.x, drag.y, sz); if (fly != null) tool(step, fly.x, fly.y, sz);
        }

        // ---------- input ----------
        public override void down(double x, double y, int id)
        {
            var m = monitor(); if (x > m.x && x < m.x + m.w && y > m.y && y < m.y + m.w * 0.8) { beepT = 0.3; tone(980, 0.12, "sine", 0.1); return; }
            if (step < STEPS && fly == null && !busy)
            {
                var p = toolbarPos(STEPS, step); if (Math.hypot(x - p.x, y - p.y) < p.r + 8) { drag = new Drag { id = id, x = x, y = y, sx = x, sy = y }; tone(600, 0.06, "sine", 0.09, 800); return; }
                if (step == STEPS - 1 && hitR(x, y, Tx, Ty, Ts * 1.3)) { apply(); return; } // a kiss needs no tool
            }
            if (hitR(x, y, Tx, Ty + Ts * 0.7, Ts * 1.7)) { shake = 0.5; tickle = fever ? 0 : 0.8; tone(fever ? 420 : 880, 0.1, "sine", 0.08, fever ? 360 : 1200); if (step >= STEPS) voice(); }
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.x = x; drag.y = y; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var d = drag; drag = null; var g = target(step);
            if (Math.hypot(d.x - d.sx, d.y - d.sy) < 12) { fly = new Fly { sx = d.x, sy = d.y, tx = g.x, ty = g.y, x = d.x, y = d.y }; return; }
            if (Math.hypot(d.x - g.x, d.y - g.y) < Ts * 0.95) apply();
            else { tone(300, 0.1, "sine", 0.06, 260); say("Sem to nepatří. Zkus to tam, kde to svítí.", true); }
        }

        /// <summary>Screenshots: "step:pet", with 10 + step for the moment a tool is being used, e.g. "11:6" = the elephant's temperature.</summary>
        public override void debug(string arg)
        {
            var a = arg.Split(':'); pet = PETS[int.Parse(a[1])]; reset(false); slide = 0; int st = int.Parse(a[0]); bool use = st >= 10; st %= 10; step = st; fever = st < 3; plaster = st > 3;
            if (use) { if (st == 0) { listen = 30; step = 1; } else if (st == 1) { therm = 1.6; step = 2; after(300, () => therm = 1.6); after(900, () => therm = 1.6); after(1400, () => therm = 1.6); } } if (st == STEPS) joy = 99;
        }
    }
}
