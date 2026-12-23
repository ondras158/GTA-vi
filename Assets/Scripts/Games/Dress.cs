using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;

namespace Bublinky
{
    /// <summary>Oblékání: what to wear in rain, snow or sunshine? Drag (or tap) clothes onto the child. A wrong piece is tried on for
    /// a moment and flies back. The clothes are drawn to fit the body, and the tray shows the same drawings.</summary>
    public sealed class Dress : Game
    {
        const double TAU = Math.PI * 2;
        /// <summary>A piece of clothing: slot on the body, and the middle and half size of its picture in body units (for the tray).</summary>
        sealed class Cloth { public string id, slot, n; public double cx, cy, half; }
        static readonly Cloth[] CLOTHES = {
            new Cloth { id = "umbrella", slot = "hand", n = "deštník", cx = 0.4, cy = -0.3, half = 1.95 }, new Cloth { id = "raincoat", slot = "body", n = "pláštěnka", cy = 1.75, half = 1.3 }, new Cloth { id = "gumboots", slot = "feet", n = "holínky", cy = 3.2, half = 0.86 },
            new Cloth { id = "coat", slot = "body", n = "bunda", cy = 1.8, half = 1.28 }, new Cloth { id = "cap", slot = "head", n = "čepice", cy = -0.95, half = 1.15 }, new Cloth { id = "scarf", slot = "neck", n = "šála", cx = 0.05, cy = 1.4, half = 0.8 }, new Cloth { id = "winterboots", slot = "feet", n = "zimní boty", cy = 3.2, half = 0.86 },
            new Cloth { id = "glasses", slot = "eyes", n = "brýle", half = 0.95 }, new Cloth { id = "hat", slot = "head", n = "klobouk", cy = -0.85, half = 1.5 }, new Cloth { id = "shorts", slot = "legs", n = "kraťasy", cy = 2.66, half = 0.78 },
        };
        static readonly Dictionary<string, (string say, string[] wear, string joy)> WEATHER = new Dictionary<string, (string, string[], string)> {
            ["rain"] = ("Venku prší! Co si oblečeme?", new[] { "raincoat", "gumboots", "umbrella" }, "Hurá, jdeme skákat do louží!"),
            ["snow"] = ("Venku sněží a je zima, brrr! Co si oblečeme?", new[] { "coat", "cap", "scarf", "winterboots" }, "Teď mi je teploučko. Jdeme bobovat!"),
            ["sun"] = ("Svítí sluníčko a je horko! Co si vezmeme?", new[] { "hat", "glasses", "shorts" }, "Jupí, jdeme na sluníčko!"),
        };
        sealed class Kid { public string skin, hair, shirt; public int style; }
        static readonly string[] SKINS = { "#ffdcbf", "#f6c79c", "#cf9466", "#8f5d3f" }, HAIRS = { "#7a4a2c", "#3a2a2e", "#e8b04a", "#c4602f" }, SHIRTS = { "#ff7eb6", "#3cc46e", "#a066ff", "#ff8a2a", "#2bb5c9" };

        sealed class It { public Cloth c; public bool ok, on, drag; public double trial, back, shake, hx, hy, r, x, y; }
        sealed class Drop { public double x, y, v; }
        sealed class Drag { public It it; public int id; public double dx, dy; }
        string w = "rain"; Kid kid; List<It> items = new List<It>(); Drag drag; bool done; double joy, idle, lookX, lookY, landed, Kx, Ky, Ks; int roundNo;
        readonly List<Flake> flakes = new List<Flake>(); readonly List<Drop> drops = new List<Drop>();

        // ---------- set-up ----------
        void geom()
        {
            double avail = H - TOP - 118 * U - SAFE_B, s = Math.min(W * 0.17, avail / 5.65, 104 * U);
            Kx = W / 2; Ks = s; Ky = TOP + s * 1.75 + Math.max(0, (avail - s * 5.65) / 2);
            for (int i = 0; i < items.Count; i++) { var it = items[i]; var p = toolbarPos(items.Count, i); it.hx = p.x; it.hy = p.y; it.r = p.r; if (!it.on && !it.drag) { it.x = it.hx; it.y = it.hy; } }
        }
        double groundY => Ky + Ks * 3.62;
        void round(string weather = null)
        {
            string old = w; w = weather ?? pick(WEATHER.Keys.Where(k => k != old).ToList()); roundNo++;
            kid = new Kid { skin = pick(SKINS), hair = pick(HAIRS), shirt = pick(SHIRTS), style = (int)Math.floor(rand(0, 3.99)) };
            var wear = WEATHER[w].wear; int wrongs = 5 - wear.Length;
            // one decoy per slot, so nothing in the tray looks like a second right answer
            var wrong = shuffle(CLOTHES.Where(c => !wear.Contains(c.id)).ToList()).GroupBy(c => c.slot).Select(g => g.First()).Take(wrongs);
            items = shuffle(CLOTHES.Where(c => wear.Contains(c.id)).Select(c => new It { c = c, ok = true }).Concat(wrong.Select(c => new It { c = c })).ToList());
            done = false; joy = idle = 0; drag = null; drops.Clear(); flakes.Clear(); geom();
            int no = roundNo; setTimeout(() => { if (current == this && no == roundNo) say(WEATHER[w].say, true); }, 500);
        }
        /// <summary>What the child wears in this slot right now; a piece being tried on wins.</summary>
        string worn(string slot) { var it = items.FirstOrDefault(q => q.c.slot == slot && q.trial > 0) ?? items.FirstOrDefault(q => q.c.slot == slot && q.on); return it?.c.id; }

        // ---------- drawing in body units: (0, 0) = middle of the head, 1 = head radius, feet at y = 3.6 ----------
        const double LW = 0.05;
        static void ink(string c, double k = -0.42) { ctx.lineWidth = LW; ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.strokeStyle = shade(c, k); ctx.stroke(); }
        static void fillInk(string c) { ctx.fillStyle = c; ctx.fill(); ink(c); }
        static void limb(double x0, double y0, double cx, double cy, double x1, double y1, double width, string c)
        {
            void p() { ctx.beginPath(); ctx.moveTo(x0, y0); ctx.quadraticCurveTo(cx, cy, x1, y1); ctx.stroke(); }
            ctx.lineCap = "round"; ctx.lineWidth = width + LW * 2; ctx.strokeStyle = shade(c, -0.42); p(); ctx.lineWidth = width; ctx.strokeStyle = c; p();
        }
        /// <summary>An arm or sleeve from the shoulder towards the hand; to = how far along it goes (1 = all the way).</summary>
        static void arm(int sd, (double x, double y) hand, double width, string c, double to)
        {
            double sx = sd * 0.54, sy = 1.3, cx = (sx + hand.x) / 2 + sd * 0.16, cy = (sy + hand.y) / 2 + 0.06, qx = sx + (cx - sx) * to, qy = sy + (cy - sy) * to, rx = cx + (hand.x - cx) * to, ry = cy + (hand.y - cy) * to;
            limb(sx, sy, qx, qy, qx + (rx - qx) * to, qy + (ry - qy) * to, width, c);
        }
        static void trunk(double top, double shoulder, double hip, double bottom)
        {
            ctx.beginPath(); ctx.moveTo(-0.24, top); ctx.quadraticCurveTo(-shoulder, top + 0.02, -shoulder, top + 0.34); ctx.quadraticCurveTo(-shoulder * 0.98, (top + bottom) / 2, -hip, bottom - 0.08); ctx.quadraticCurveTo(-hip, bottom, -hip + 0.1, bottom);
            ctx.lineTo(hip - 0.1, bottom); ctx.quadraticCurveTo(hip, bottom, hip, bottom - 0.08); ctx.quadraticCurveTo(shoulder * 0.98, (top + bottom) / 2, shoulder, top + 0.34); ctx.quadraticCurveTo(shoulder, top + 0.02, 0.24, top); ctx.closePath();
        }
        static readonly (double x, double y) REST_L = (-1.0, 2.12), REST_R = (1.0, 2.12);

        static void raincoat((double, double) hl, (double, double) hr, bool icon)
        {
            const string c = "#ffcf33"; if (icon) { ctx.beginPath(); ctx.ellipse(0, 1.0, 0.56, 0.34, 0, 0, TAU); fillInk(c); flat(0, 1.02, 0.38, 0.2, "#c78f12"); }
            arm(-1, hl, 0.46, c, 0.9); arm(1, hr, 0.46, c, 0.9); trunk(1.02, 0.72, 0.92, 2.78); fillInk(c);
            ctx.fillStyle = "rgba(255,255,255,.35)"; rrect(ctx, -0.6, 1.3, 0.12, 1.0, 0.06); ctx.fill(); ctx.fillStyle = "#e3a90f"; ctx.fillRect(-0.88, 2.58, 1.76, 0.08);
            ctx.beginPath(); ctx.moveTo(0, 1.06); ctx.lineTo(0, 2.76); ctx.lineWidth = 0.035; ctx.strokeStyle = "#c78f12"; ctx.stroke();
            for (int i = 0; i < 3; i++) { flat(0.13, 1.38 + i * 0.4, 0.075, 0.075, "#3d8bff"); flat(0.11, 1.36 + i * 0.4, 0.025, 0.02, "#fff"); }
            foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(sd * 0.3, 2.02); ctx.lineTo(sd * 0.64, 1.98); ctx.lineWidth = 0.05; ctx.strokeStyle = "#c78f12"; ctx.stroke(); }
        }
        static void coat((double x, double y) hl, (double x, double y) hr, bool icon)
        {
            const string c = "#e5504c"; arm(-1, hl, 0.54, c, 0.88); arm(1, hr, 0.54, c, 0.88);
            foreach (var h in new[] { hl, hr }) { flat(h.x + (h.x > 0 ? -0.2 : 0.2), h.y - 0.12, 0.075, 0.13, "#3f7fd6", h.x > 0 ? 0.7 : -0.7); ctx.beginPath(); ctx.arc(h.x, h.y + 0.02, 0.23, 0, TAU); fillInk("#4d91ec"); flat(h.x - 0.06, h.y - 0.05, 0.07, 0.05, "rgba(255,255,255,.55)"); }
            trunk(1.04, 0.76, 0.84, 2.62); fillInk(c);
            ctx.save(); trunk(1.04, 0.76, 0.84, 2.62); ctx.clip(); ctx.lineWidth = 0.04; ctx.strokeStyle = "#b8332f"; for (int i = 0; i < 3; i++) { ctx.beginPath(); ctx.moveTo(-1, 1.6 + i * 0.32); ctx.quadraticCurveTo(0, 1.7 + i * 0.32, 1, 1.6 + i * 0.32); ctx.stroke(); } ctx.fillStyle = "rgba(255,255,255,.22)"; ctx.fillRect(-0.62, 1, 0.13, 1.7); ctx.restore();
            ctx.beginPath(); ctx.moveTo(0, 1.2); ctx.lineTo(0, 2.6); ctx.lineWidth = 0.055; ctx.strokeStyle = "#ffd98a"; ctx.stroke();
            for (int i = 0; i < 9; i++) { double a = Math.PI * (0.02 + i * 0.12); soft(Math.cos(a) * 0.58, 1.03 + Math.sin(a) * 0.2, 0.155, 0.145, "#fff6ea", 0.025); }
        }
        static void boots(bool winter)
        {
            string c = winter ? "#a5673b" : "#ff5a6e";
            foreach (var sd in new[] { -1, 1 })
            {
                double x = sd * 0.36; ctx.beginPath(); ctx.moveTo(x - 0.27, 2.86); ctx.lineTo(x + 0.27, 2.86); ctx.lineTo(x + (sd > 0 ? 0.27 : 0.26), 3.24); ctx.quadraticCurveTo(x + (sd > 0 ? 0.56 : 0.27), 3.28, x + (sd > 0 ? 0.56 : 0.27), 3.52); ctx.lineTo(x - (sd < 0 ? 0.56 : 0.27), 3.52); ctx.quadraticCurveTo(x - (sd < 0 ? 0.56 : 0.27), 3.28, x - (sd < 0 ? 0.27 : 0.26), 3.24); ctx.closePath(); fillInk(c);
                ctx.fillStyle = winter ? "#5c3a22" : "#a82c42"; rrect(ctx, x + (sd > 0 ? -0.3 : -0.59), 3.5, 0.89, 0.13, 0.05); ctx.fill();
                if (winter) { for (int i = -2; i <= 2; i++) soft(x + i * 0.135, 2.87, 0.12, 0.125, "#fff6ea", 0.025); ctx.lineWidth = 0.045; ctx.strokeStyle = "#ffe2a6"; for (int i = 0; i < 2; i++) { ctx.beginPath(); ctx.moveTo(x - 0.13, 3.1 + i * 0.13); ctx.lineTo(x + 0.13, 3.1 + i * 0.13); ctx.stroke(); } }
                else { ctx.fillStyle = "#ffffff"; ctx.fillRect(x - 0.25, 2.92, 0.5, 0.075); ctx.fillStyle = "rgba(255,255,255,.55)"; rrect(ctx, x - 0.17, 3.06, 0.07, 0.3, 0.035); ctx.fill(); }
            }
        }
        static void cap()
        {
            const string c = "#3d8bff"; ctx.beginPath(); ctx.moveTo(-1.02, -0.34); ctx.bezierCurveTo(-1.05, -1.1, -0.55, -1.42, 0, -1.42); ctx.bezierCurveTo(0.55, -1.42, 1.05, -1.1, 1.02, -0.34); ctx.closePath(); fillInk(c);
            ctx.save(); ctx.clip(); ctx.fillStyle = "#ffffff"; for (int i = 0; i < 9; i++) { double x = -1.0 + i * 0.25; ctx.beginPath(); ctx.moveTo(x - 0.1, -0.86); ctx.lineTo(x, -1.0); ctx.lineTo(x + 0.1, -0.86); ctx.lineTo(x, -0.72); ctx.closePath(); ctx.fill(); } ctx.restore();
            ctx.beginPath(); ctx.moveTo(-1.08, -0.44); ctx.quadraticCurveTo(0, -0.86, 1.08, -0.44); ctx.lineTo(1.06, -0.14); ctx.quadraticCurveTo(0, -0.54, -1.06, -0.14); ctx.closePath(); fillInk("#ffd23f");
            ctx.lineWidth = 0.03; ctx.strokeStyle = "#d69a10"; for (int i = -4; i <= 4; i++) { double x = i * 0.22, y = -0.65 + x * x * 0.19; ctx.beginPath(); ctx.moveTo(x, y + 0.05); ctx.lineTo(x, y + 0.25); ctx.stroke(); }
            for (int i = 0; i < 7; i++) { double a = i * TAU / 7; soft(Math.cos(a) * 0.14, -1.52 + Math.sin(a) * 0.14, 0.15, 0.15, "#ffffff", 0.025); } flat(0, -1.52, 0.17, 0.17, "#ffffff");
        }
        static void hat()
        {
            const string c = "#f3cf7c"; ctx.beginPath(); ctx.ellipse(0, -0.52, 1.5, 0.34, 0, 0, TAU); fillInk(c); ctx.lineWidth = 0.025; ctx.strokeStyle = "rgba(170,115,30,.5)"; foreach (var k in new[] { 0.86, 0.72 }) { ctx.beginPath(); ctx.ellipse(0, -0.52, 1.5 * k, 0.34 * k, 0, 0, TAU); ctx.stroke(); }
            ctx.beginPath(); ctx.moveTo(-0.86, -0.6); ctx.bezierCurveTo(-0.84, -1.25, -0.5, -1.5, 0, -1.5); ctx.bezierCurveTo(0.5, -1.5, 0.84, -1.25, 0.86, -0.6); ctx.quadraticCurveTo(0, -0.38, -0.86, -0.6); ctx.closePath(); fillInk(c);
            ctx.save(); ctx.clip(); ctx.lineWidth = 0.025; ctx.strokeStyle = "rgba(170,115,30,.45)"; for (int i = 0; i < 6; i++) { ctx.beginPath(); ctx.moveTo(-1, -1.35 + i * 0.14); ctx.quadraticCurveTo(0, -1.18 + i * 0.14, 1, -1.35 + i * 0.14); ctx.stroke(); }
            ctx.beginPath(); ctx.moveTo(-1, -0.86); ctx.quadraticCurveTo(0, -0.64, 1, -0.86); ctx.lineTo(1, -0.58); ctx.quadraticCurveTo(0, -0.34, -1, -0.58); ctx.closePath(); ctx.fillStyle = "#ff5a8c"; ctx.fill(); ctx.restore();
            for (int i = 0; i < 5; i++) { double a = i * TAU / 5 - 0.3; flat(0.5 + Math.cos(a) * 0.14, -0.66 + Math.sin(a) * 0.14, 0.11, 0.11, "#ffffff"); } flat(0.5, -0.66, 0.085, 0.085, "#ffc21a");
        }
        static void scarf()
        {
            const string c = "#3cb978"; ctx.save(); ctx.translate(0.34, 1.12); ctx.rotate(-0.1); ctx.beginPath(); ctx.rect(-0.18, 0, 0.36, 0.86); fillInk(c); ctx.fillStyle = "#fff2c2"; for (int i = 0; i < 3; i++) ctx.fillRect(-0.18, 0.2 + i * 0.22, 0.36, 0.1);
            ctx.lineWidth = 0.05; ctx.strokeStyle = shade(c, -0.25); for (int i = -1; i <= 1; i++) { ctx.beginPath(); ctx.moveTo(i * 0.11, 0.88); ctx.lineTo(i * 0.11, 1.0); ctx.stroke(); } ctx.restore();
            ctx.beginPath(); ctx.moveTo(-0.7, 0.84); ctx.quadraticCurveTo(0, 1.16, 0.7, 0.84); ctx.quadraticCurveTo(0.82, 1.02, 0.7, 1.2); ctx.quadraticCurveTo(0, 1.52, -0.7, 1.2); ctx.quadraticCurveTo(-0.82, 1.02, -0.7, 0.84); ctx.closePath(); fillInk(c);
            ctx.save(); ctx.clip(); ctx.fillStyle = "#fff2c2"; for (int i = 0; i < 5; i++) { ctx.beginPath(); ctx.moveTo(-0.66 + i * 0.3, 0.7); ctx.lineTo(-0.54 + i * 0.3, 0.7); ctx.lineTo(-0.6 + i * 0.3, 1.6); ctx.lineTo(-0.72 + i * 0.3, 1.6); ctx.closePath(); ctx.fill(); } ctx.restore();
        }
        static void glasses()
        {
            ctx.lineWidth = 0.08; ctx.strokeStyle = "#e0356f"; ctx.lineCap = "round"; ctx.beginPath(); ctx.moveTo(-0.13, 0.03); ctx.quadraticCurveTo(0, -0.07, 0.13, 0.03); ctx.moveTo(-0.7, 0); ctx.lineTo(-0.93, -0.06); ctx.moveTo(0.7, 0); ctx.lineTo(0.93, -0.06); ctx.stroke();
            foreach (var sd in new[] { -1, 1 })
            {
                rrect(ctx, sd * 0.42 - 0.31, -0.18, 0.62, 0.48, 0.2); var g = ctx.createLinearGradient(0, -0.18, 0, 0.3); g.addColorStop(0, "#2a2440"); g.addColorStop(1, "#6a5aa8"); ctx.fillStyle = g; ctx.fill(); ctx.lineWidth = 0.08; ctx.strokeStyle = "#ff5a8c"; ctx.stroke();
                ctx.lineWidth = 0.06; ctx.strokeStyle = "rgba(255,255,255,.75)"; ctx.beginPath(); ctx.moveTo(sd * 0.42 - 0.14, 0.12); ctx.lineTo(sd * 0.42 + 0.02, -0.07); ctx.stroke();
            }
        }
        static void shorts()
        {
            const string c = "#23b5c9"; ctx.beginPath(); ctx.moveTo(-0.6, 2.26); ctx.lineTo(0.6, 2.26); ctx.lineTo(0.72, 2.98); ctx.lineTo(0.08, 3.0); ctx.lineTo(0, 2.66); ctx.lineTo(-0.08, 3.0); ctx.lineTo(-0.72, 2.98); ctx.closePath(); fillInk(c); ctx.fillStyle = "#ffffff"; ctx.fillRect(-0.58, 2.29, 1.16, 0.09);
            foreach (var (x, y, k) in new[] { (-0.42, 2.62, "#ffd23f"), (0.36, 2.56, "#ff7eb6"), (-0.28, 2.86, "#ffffff"), (0.48, 2.82, "#ffd23f") }) { for (int i = 0; i < 5; i++) { double a = i * TAU / 5; flat(x + Math.cos(a) * 0.055, y + Math.sin(a) * 0.055, 0.045, 0.045, k); } flat(x, y, 0.035, 0.035, "#ff8a2a"); }
            ctx.lineWidth = 0.035; ctx.strokeStyle = "#ffffff"; ctx.beginPath(); ctx.moveTo(-0.04, 2.36); ctx.lineTo(-0.1, 2.56); ctx.moveTo(0.04, 2.36); ctx.lineTo(0.1, 2.56); ctx.stroke();
        }
        static readonly string[] GORES = { "#ff5a4e", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff", "#ff7eb6" };
        static void umbrella((double x, double y) hand)
        {
            // the canopy hangs over the head, whatever the hand does
            const double cx = 0.4, rim = -1.18, rx = 1.6, h = 0.98; ctx.lineCap = "round";
            void pole() { ctx.beginPath(); ctx.moveTo(cx, rim - h * 0.95); ctx.lineTo(hand.x, hand.y); ctx.lineTo(hand.x + 0.02, hand.y + 0.22); ctx.quadraticCurveTo(hand.x + 0.04, hand.y + 0.46, hand.x - 0.18, hand.y + 0.42); ctx.stroke(); }
            ctx.lineJoin = "round"; ctx.lineWidth = 0.13; ctx.strokeStyle = "#6d4424"; pole(); ctx.lineWidth = 0.075; ctx.strokeStyle = "#b9794a"; pole();
            for (int i = 0; i < 6; i++)
            {
                double u0 = -1 + i / 3.0, u1 = -1 + (i + 1) / 3.0, x0 = cx + u0 * rx, x1 = cx + u1 * rx; ctx.beginPath(); ctx.moveTo(cx, rim - h);
                ctx.bezierCurveTo(cx + u0 * rx * 0.62, rim - h * 0.98, x0, rim - h * 0.5, x0, rim); ctx.quadraticCurveTo((x0 + x1) / 2, rim - 0.2, x1, rim); ctx.bezierCurveTo(x1, rim - h * 0.5, cx + u1 * rx * 0.62, rim - h * 0.98, cx, rim - h); ctx.closePath(); ctx.fillStyle = GORES[i]; ctx.fill(); ctx.lineWidth = 0.035; ctx.strokeStyle = shade(GORES[i], -0.35); ctx.stroke();
            }
            flat(cx - 0.62, rim - 0.62, 0.3, 0.07, "rgba(255,255,255,.45)", -0.62); flat(cx, rim - h - 0.05, 0.05, 0.1, "#6d4424");
        }
        static void shoes() { foreach (var sd in new[] { -1, 1 }) { double x = sd * 0.42; ctx.beginPath(); ctx.ellipse(x, 3.46, 0.33, 0.19, 0, 0, TAU); fillInk("#ff6b57"); ctx.fillStyle = "#ffffff"; rrect(ctx, x - 0.32, 3.52, 0.64, 0.11, 0.055); ctx.fill(); ctx.lineWidth = 0.04; ctx.strokeStyle = "#ffffff"; ctx.beginPath(); ctx.moveTo(x - 0.09, 3.36); ctx.lineTo(x + 0.09, 3.36); ctx.stroke(); } }

        void hairBack()
        {
            string c = kid.hair; if (kid.style == 1) foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * 1.0, -0.05); ctx.rotate(sd * -0.25 + Math.sin(t * 3 + sd) * 0.05 + (joy > 0 ? Math.sin(t * 14) * 0.12 : 0)); ctx.beginPath(); ctx.ellipse(sd * 0.12, 0.36, 0.25, 0.48, 0, 0, TAU); fillInk(c); flat(0, -0.06, 0.12, 0.12, kid.shirt); ctx.restore(); }
            if (kid.style == 2) { ctx.beginPath(); ctx.moveTo(-1.02, -0.2); ctx.bezierCurveTo(-1.25, 0.7, -1.05, 1.3, -0.8, 1.42); ctx.lineTo(0.8, 1.42); ctx.bezierCurveTo(1.05, 1.3, 1.25, 0.7, 1.02, -0.2); ctx.closePath(); fillInk(c); }
            if (kid.style == 3) for (int i = 0; i < 11; i++) { double a = Math.PI * (0.86 + i * 0.128); soft(Math.cos(a) * 0.93, Math.sin(a) * 0.88 - 0.05, 0.3, 0.3, c, 0.04); }
        }
        void hairFront(bool covered)
        {
            string c = kid.hair; ctx.beginPath();
            if (kid.style == 3) { if (covered) return; for (int i = 0; i < 6; i++) soft(-0.62 + i * 0.25, -0.72 + Math.abs(i - 2.5) * 0.05, 0.2, 0.18, c, 0); return; }
            ctx.moveTo(-1.0, -0.02); ctx.bezierCurveTo(-1.12, -0.75, -0.6, -1.08, 0, -1.08); ctx.bezierCurveTo(0.6, -1.08, 1.12, -0.75, 1.0, -0.02);
            if (kid.style == 0) { ctx.quadraticCurveTo(0.92, -0.42, 0.66, -0.52); ctx.quadraticCurveTo(0.3, -0.36, 0.12, -0.6); ctx.quadraticCurveTo(-0.2, -0.32, -0.42, -0.56); ctx.quadraticCurveTo(-0.86, -0.42, -1.0, -0.02); }
            else { ctx.quadraticCurveTo(0.9, -0.5, 0.3, -0.72); ctx.quadraticCurveTo(-0.1, -0.36, -0.66, -0.4); ctx.quadraticCurveTo(-0.92, -0.32, -1.0, -0.02); }
            ctx.closePath(); fillInk(c); if (!covered) flat(-0.38, -0.86, 0.26, 0.06, "rgba(255,255,255,.35)", -0.3);
        }
        void face(string mood, bool shades)
        {
            string line = shade(kid.skin, -0.62); bool blink = (t % 3.6) < 0.12; ctx.lineCap = "round";
            foreach (var sd in new[] { -1, 1 })
            {
                double ex = sd * 0.38, ey = 0.05, lx = lookX * 0.06, ly = lookY * 0.05; ctx.lineWidth = 0.07; ctx.strokeStyle = "#2b2340";
                if (!shades)
                {
                    if (mood == "happy") { ctx.beginPath(); ctx.arc(ex, ey + 0.06, 0.13, 1.1 * Math.PI, 1.9 * Math.PI); ctx.stroke(); }
                    else if (blink) { ctx.beginPath(); ctx.moveTo(ex - 0.1, ey); ctx.lineTo(ex + 0.1, ey); ctx.stroke(); }
                    else { flat(ex + lx, ey + ly, 0.115, 0.15, "#2b2340"); flat(ex + lx + 0.035, ey + ly - 0.055, 0.045, 0.05, "#fff"); flat(ex + lx - 0.035, ey + ly + 0.06, 0.02, 0.022, "#fff"); }
                    ctx.beginPath(); ctx.lineWidth = 0.055; ctx.strokeStyle = shade(kid.hair, -0.15); double tilt = mood == "cold" || mood == "sad" ? 0.07 : mood == "hot" ? 0.05 : mood == "silly" ? sd * 0.08 : 0.01; ctx.moveTo(ex - sd * 0.13, -0.22 - tilt); ctx.quadraticCurveTo(ex, -0.29, ex + sd * 0.13, -0.22 + tilt); ctx.stroke();
                }
                flat(sd * 0.62, 0.32, 0.16, 0.105, mood == "cold" ? "rgba(110,160,255,.55)" : mood == "hot" ? "rgba(255,80,60,.55)" : "rgba(255,120,140,.5)");
            }
            flat(0, 0.25, 0.075, 0.055, mood == "cold" ? "#ff8a94" : shade(kid.skin, -0.16)); ctx.strokeStyle = line; ctx.lineWidth = 0.055; ctx.lineJoin = "round";
            if (mood == "happy") { ctx.beginPath(); ctx.moveTo(-0.26, 0.42); ctx.quadraticCurveTo(0, 0.95, 0.26, 0.42); ctx.quadraticCurveTo(0, 0.52, -0.26, 0.42); ctx.closePath(); ctx.fillStyle = "#97283f"; ctx.fill(); ctx.stroke(); flat(0, 0.63, 0.11, 0.055, "#ff7e9a"); }
            else if (mood == "cold") { ctx.beginPath(); for (int i = 0; i <= 6; i++) { double x = -0.21 + i * 0.07, y = 0.52 + (i % 2 == 1 ? -0.045 : 0.045); if (i == 0) ctx.moveTo(x, y); else ctx.lineTo(x, y); } ctx.stroke(); }
            else if (mood == "silly") { ctx.beginPath(); ctx.moveTo(-0.16, 0.54); ctx.quadraticCurveTo(-0.05, 0.44, 0.02, 0.52); ctx.quadraticCurveTo(0.1, 0.6, 0.18, 0.5); ctx.stroke(); }
            else if (mood == "hot") { flat(0, 0.55, 0.11, 0.09, "#97283f"); flat(0, 0.61, 0.075, 0.045, "#ff7e9a"); }
            else if (mood == "sad") { ctx.beginPath(); ctx.arc(0, 0.66, 0.15, 1.2 * Math.PI, 1.8 * Math.PI); ctx.stroke(); }
            else { ctx.beginPath(); ctx.arc(0, 0.4, 0.17, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); }
        }

        void drawKid()
        {
            int left = items.Count(q => q.ok && !q.on), all = items.Count(q => q.ok); string body = worn("body"), head = worn("head"), feet = worn("feet"), neck = worn("neck"), eye = worn("eyes"), legs = worn("legs"), hand = worn("hand"); bool trying = items.Any(q => q.trial > 0);
            string mood = done || joy > 0 ? "happy" : trying ? "silly" : left == all ? (w == "snow" ? "cold" : w == "sun" ? "hot" : "sad") : "normal";
            double hopY = done ? -Math.abs(Math.sin(t * 5.5)) * 0.38 : -Math.abs(Math.sin(joy * Math.PI * 2)) * 0.2 * Math.min(1, joy * 2), shiver = mood == "cold" ? Math.sin(t * 48) * 0.02 : trying ? Math.sin(t * 22) * 0.04 : 0;
            ctx.fillStyle = "rgba(43,35,64,.17)"; ctx.beginPath(); ctx.ellipse(Kx, groundY, Ks * (0.95 + hopY * 0.6), Ks * 0.12, 0, 0, TAU); ctx.fill();
            ctx.save(); ctx.translate(Kx + shiver * Ks, Ky + hopY * Ks); ctx.scale(Ks, Ks);
            double br = 1 + Math.sin(t * 2.4) * 0.01; ctx.translate(0, 3.6); ctx.scale(1 / br, br); ctx.translate(0, -3.6);
            // hands: hanging, hugging itself in the cold, waving when dressed, or holding the umbrella
            double wv = Math.sin(t * 11) * 0.14; (double x, double y) hl = REST_L, hr = REST_R;
            if (mood == "cold") { hl = (-0.36, 1.92); hr = (0.36, 1.8); } else if (done) { hl = (-1.3 + wv, 0.86); hr = (1.3 - wv, 0.86); } else if (drag != null) { hl = (-1.22, 1.56); hr = (1.22, 1.56); }
            if (hand != null) hr = (1.16, 1.62);
            bool hood = body == "raincoat" && head == null;
            hairBack();
            if (hood) { ctx.beginPath(); ctx.ellipse(0, -0.06, 1.2, 1.16, 0, 0, TAU); fillInk("#ffcf33"); flat(0, 0.02, 1.07, 1.03, "#d99e14"); }
            // legs, trousers or shorts, shoes
            string sk = kid.skin, jeans = "#4a78c9";
            foreach (var sd in new[] { -1, 1 }) { limb(sd * 0.32, 2.5, sd * 0.36, 2.95, sd * 0.37, 3.3, 0.34, sk); if (legs == null) limb(sd * 0.31, 2.45, sd * 0.35, 2.85, sd * 0.36, 3.2, 0.46, jeans); else { ctx.fillStyle = "#ffffff"; ctx.fillRect(sd * 0.37 - 0.17, 3.16, 0.34, 0.16); } }
            if (feet == null) shoes();
            if (legs == null) { ctx.beginPath(); ctx.moveTo(-0.6, 2.26); ctx.lineTo(0.6, 2.26); ctx.lineTo(0.56, 2.62); ctx.quadraticCurveTo(0, 2.78, -0.56, 2.62); ctx.closePath(); ctx.fillStyle = jeans; ctx.fill(); }
            limb(0, 0.8, 0, 0.95, 0, 1.1, 0.36, shade(sk, -0.08));
            // arms with short sleeves, then the shirt
            arm(-1, hl, 0.3, sk, 1); arm(1, hr, 0.3, sk, 1);
            if (body == null) { arm(-1, hl, 0.45, kid.shirt, 0.45); arm(1, hr, 0.45, kid.shirt, 0.45); }
            trunk(1.04, 0.66, 0.66, 2.46); fillInk(kid.shirt); starPath(0, 1.74, 0.27); ctx.fillStyle = "#fff6c2"; ctx.fill(); flat(0, 1.06, 0.26, 0.1, shade(sk, -0.08));
            if (legs != null) shorts(); if (feet != null) boots(feet == "winterboots");
            if (body != "coat") foreach (var h in new[] { hl, hr }) { ctx.beginPath(); ctx.arc(h.x, h.y, 0.19, 0, TAU); fillInk(sk); }
            if (body == "raincoat") raincoat(hl, hr, false); else if (body == "coat") coat(hl, hr, false);
            if (neck != null) scarf();
            // head
            foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(sd * 0.97, 0.12, 0.16, 0.2, 0, 0, TAU); fillInk(sk); flat(sd * 0.98, 0.13, 0.08, 0.11, shade(sk, -0.16)); }
            soft(0, 0, 0.98, 0.93, sk, LW); hairFront(head != null || hood); face(mood, eye != null);
            if (eye != null) glasses(); if (head == "cap") cap(); else if (head == "hat") hat();
            if (hood) { ctx.beginPath(); ctx.ellipse(0, -0.06, 1.13, 1.09, 0, Math.PI * 0.86, Math.PI * 2.14); ctx.lineCap = "round"; ctx.lineWidth = 0.2; ctx.strokeStyle = "#c78f12"; ctx.stroke(); ctx.lineWidth = 0.14; ctx.strokeStyle = "#ffcf33"; ctx.stroke(); }
            if (hand != null) { umbrella(hr); ctx.beginPath(); ctx.arc(hr.x, hr.y, body == "coat" ? 0.23 : 0.19, 0, TAU); fillInk(body == "coat" ? "#4d91ec" : sk); }
            if (mood == "hot" || mood == "sad") for (int i = 0; i < 2; i++) { double p = (t * 0.6 + i * 0.5) % 1, dx = (i == 0 ? -1 : 1) * 0.86, dy = -0.35 + p * 0.8; ctx.globalAlpha = 1 - p; ctx.beginPath(); ctx.moveTo(dx, dy - 0.14); ctx.quadraticCurveTo(dx + 0.12, dy + 0.04, dx, dy + 0.09); ctx.quadraticCurveTo(dx - 0.12, dy + 0.04, dx, dy - 0.14); ctx.fillStyle = "#6fc4f2"; ctx.fill(); ctx.globalAlpha = 1; }
            ctx.restore();
            if (mood == "cold") speechBubble("Brrr!", Kx + Ks * 1.75, Ky - Ks * 0.35, Math.max(16, Ks * 0.26), 1);
        }
        /// <summary>A piece of clothing on its own, fitted into a circle of radius r.</summary>
        static void drawCloth(Cloth c, double x, double y, double r)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(r / c.half, r / c.half); ctx.translate(-c.cx, -c.cy);
            switch (c.id) { case "umbrella": umbrella((0.62, 1.2)); break; case "raincoat": raincoat(REST_L, REST_R, true); break; case "coat": coat(REST_L, REST_R, true); break; case "gumboots": boots(false); break; case "winterboots": boots(true); break; case "cap": cap(); break; case "hat": hat(); break; case "scarf": scarf(); break; case "glasses": glasses(); break; case "shorts": shorts(); break; }
            ctx.restore();
        }

        // ---------- scenery ----------
        static void cloud(double x, double y, double s, string c) { foreach (var (u, v, r) in new[] { (-0.9, 0.1, 0.5), (-0.3, -0.2, 0.7), (0.45, -0.1, 0.62), (1.0, 0.14, 0.42) }) flat(x + u * s, y + v * s, r * s, r * s, c); ctx.fillStyle = c; rrect(ctx, x - s * 1.35, y + s * 0.05, s * 2.75, s * 0.52, s * 0.26); ctx.fill(); }
        static void hill(double y0, double amp, double ph, string c) { ctx.beginPath(); ctx.moveTo(0, H); for (double x = 0; x <= W + 24; x += 24) ctx.lineTo(x, y0 + Math.sin(x / Math.max(500, W) * TAU * 1.2 + ph) * amp); ctx.lineTo(W + 24, H); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
        void backdrop()
        {
            double gy = groundY - Ks * 0.35, k = Ks; var sky = w == "rain" ? new[] { "#7f98b5", "#cddae6" } : w == "snow" ? new[] { "#8ec9f0", "#eaf7ff" } : new[] { "#4fbdf5", "#d8f3ff" };
            var g = ctx.createLinearGradient(0, 0, 0, gy); g.addColorStop(0, sky[0]); g.addColorStop(1, sky[1]); ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
            if (w == "rain")
            {
                hill(gy - k * 0.9, k * 0.25, 0.5, "#8db59a"); hill(gy - k * 0.35, k * 0.16, 2.4, "#76a884");
                double hx = Kx - Math.min(W * 0.36, k * 4.6), hs = k * 0.95, hy = gy - k * 0.15; ctx.fillStyle = "#f3d6b0"; ctx.fillRect(hx - hs, hy - hs * 1.3, hs * 2, hs * 1.4); ctx.beginPath(); ctx.moveTo(hx - hs * 1.25, hy - hs * 1.25); ctx.lineTo(hx, hy - hs * 2.3); ctx.lineTo(hx + hs * 1.25, hy - hs * 1.25); ctx.closePath(); ctx.fillStyle = "#c9574d"; ctx.fill(); ctx.fillStyle = "#8a5a3b"; rrect(ctx, hx - hs * 0.75, hy - hs * 0.85, hs * 0.55, hs * 0.95, 5); ctx.fill(); ctx.fillStyle = "#ffe48a"; rrect(ctx, hx + hs * 0.05, hy - hs * 0.9, hs * 0.65, hs * 0.55, 5); ctx.fill(); ctx.strokeStyle = "#ffffff"; ctx.lineWidth = 4; ctx.beginPath(); ctx.moveTo(hx + hs * 0.375, hy - hs * 0.9); ctx.lineTo(hx + hs * 0.375, hy - hs * 0.35); ctx.stroke();
                ctx.fillStyle = "#6a9f6d"; ctx.fillRect(0, gy, W, H - gy); ctx.fillStyle = "#c2b49a"; ctx.beginPath(); ctx.ellipse(Kx, groundY + k * 0.22, k * 4, k * 0.52, 0, 0, TAU); ctx.fill();
                foreach (var (u, v, r) in new[] { (0, 0.12, 1.3), (-2.4, 0.3, 0.7), (2.5, 0.22, 0.8) }) { flat(Kx + u * k, groundY + v * k, r * k, r * k * 0.17, "#5f9fcb"); flat(Kx + (u - 0.2 * r) * k, groundY + (v - 0.03) * k, r * k * 0.5, r * k * 0.05, "rgba(255,255,255,.5)"); }
            }
            else if (w == "snow")
            {
                hill(gy - k * 1.0, k * 0.3, 1.2, "#cfe6f5"); hill(gy - k * 0.4, k * 0.18, 3.2, "#e2f1fb");
                foreach (var (u, sc) in new[] { (-4.3, 1.0), (-3.2, 0.7), (3.4, 0.8), (4.5, 1.1) }) { double x = Kx + u * k, y = gy - k * 0.1, z = sc * k; ctx.fillStyle = "#7a5236"; ctx.fillRect(x - z * 0.1, y - z * 0.3, z * 0.2, z * 0.4); for (int i = 0; i < 3; i++) { double yy = y - z * (0.25 + i * 0.55), ww = z * (0.78 - i * 0.2); ctx.beginPath(); ctx.moveTo(x - ww, yy); ctx.lineTo(x, yy - z * 0.9); ctx.lineTo(x + ww, yy); ctx.closePath(); ctx.fillStyle = "#3f9a6b"; ctx.fill(); ctx.beginPath(); ctx.moveTo(x - ww * 0.45, yy - z * 0.5); ctx.lineTo(x, yy - z * 0.9); ctx.lineTo(x + ww * 0.45, yy - z * 0.5); ctx.quadraticCurveTo(x, yy - z * 0.36, x - ww * 0.45, yy - z * 0.5); ctx.fillStyle = "#ffffff"; ctx.fill(); } }
                ctx.fillStyle = "#ffffff"; ctx.fillRect(0, gy, W, H - gy); flat(Kx, groundY + k * 0.15, k * 3.4, k * 0.3, "#e9f4fc");
                double sx = Kx + Math.min(W * 0.33, k * 2.6), sy = groundY + k * 0.05; soft(sx, sy - k * 0.38, k * 0.46, k * 0.42, "#ffffff", 2.5); soft(sx, sy - k * 0.98, k * 0.33, k * 0.31, "#ffffff", 2.5); foreach (var sd in new[] { -1, 1 }) flat(sx + sd * k * 0.11, sy - k * 1.03, k * 0.035, k * 0.045, INK); ctx.beginPath(); ctx.moveTo(sx, sy - k * 0.98); ctx.lineTo(sx - k * 0.3, sy - k * 0.9); ctx.lineTo(sx, sy - k * 0.89); ctx.closePath(); ctx.fillStyle = "#ff8a2a"; ctx.fill(); ctx.fillStyle = "#4a4458"; ctx.fillRect(sx - k * 0.3, sy - k * 1.27, k * 0.6, k * 0.07); ctx.fillRect(sx - k * 0.2, sy - k * 1.6, k * 0.4, k * 0.35); for (int i = 0; i < 2; i++) flat(sx, sy - k * (0.3 + i * 0.2), k * 0.035, k * 0.035, INK);
            }
            else
            {
                double sea = gy - k * 0.9; ctx.fillStyle = "#2f9fd8"; ctx.fillRect(0, sea, W, H - sea); var sg = ctx.createLinearGradient(0, sea, 0, gy); sg.addColorStop(0, "rgba(255,255,255,.1)"); sg.addColorStop(1, "rgba(150,240,240,.7)"); ctx.fillStyle = sg; ctx.fillRect(0, sea, W, gy - sea + 10);
                double bx = Kx - Math.min(W * 0.34, k * 3.4); ctx.beginPath(); ctx.moveTo(bx - k * 0.5, sea + k * 0.02); ctx.lineTo(bx + k * 0.5, sea + k * 0.02); ctx.lineTo(bx + k * 0.34, sea + k * 0.2); ctx.lineTo(bx - k * 0.34, sea + k * 0.2); ctx.closePath(); ctx.fillStyle = "#ff5a4e"; ctx.fill(); ctx.beginPath(); ctx.moveTo(bx, sea - k * 0.85); ctx.lineTo(bx + k * 0.42, sea - k * 0.06); ctx.lineTo(bx, sea - k * 0.06); ctx.closePath(); ctx.fillStyle = "#ffffff"; ctx.fill();
                hill(gy - k * 0.02, k * 0.07, 1, "#ffffff"); hill(gy + k * 0.05, k * 0.07, 1, "#f8dfa3"); ctx.fillStyle = "rgba(200,150,70,.35)"; for (int i = 0; i < 60; i++) ctx.fillRect((i * 197) % W, gy + k * 0.2 + (i * 83) % Math.max(20, H - gy - k * 0.2), 3, 3);
                double px = Kx + Math.min(W * 0.4, k * 4.1), py = gy + k * 0.2; ctx.lineCap = "round"; ctx.strokeStyle = "#a5713f"; ctx.lineWidth = k * 0.24; ctx.beginPath(); ctx.moveTo(px, py); ctx.quadraticCurveTo(px - k * 0.1, py - k * 1.6, px - k * 0.5, py - k * 2.6); ctx.stroke(); for (int i = 0; i < 6; i++) { double a = -Math.PI * (0.02 + i * 0.19); ctx.save(); ctx.translate(px - k * 0.5, py - k * 2.6); ctx.rotate(a); ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(k * 0.7, -k * 0.38 * (i < 3 ? 1 : -1), k * 1.35, k * 0.1 * (i < 3 ? 1 : -1)); ctx.quadraticCurveTo(k * 0.7, k * 0.1 * (i < 3 ? -1 : 1), 0, 0); ctx.closePath(); ctx.fillStyle = i % 2 == 0 ? "#38a85a" : "#4fc070"; ctx.fill(); ctx.restore(); }
                double cx = Kx - Math.min(W * 0.33, k * 2.7), cy = groundY + k * 0.12; ctx.fillStyle = "#e8bf73"; ctx.fillRect(cx - k * 0.5, cy - k * 0.45, k, k * 0.45); foreach (var u in new[] { -0.5, 0.3 }) { ctx.fillRect(cx + (u - 0.05) * k, cy - k * 0.8, k * 0.3, k * 0.8); for (int i = 0; i < 2; i++) ctx.fillRect(cx + (u - 0.05 + i * 0.18) * k, cy - k * 0.92, k * 0.12, k * 0.14); } flat(cx, cy - k * 0.05, k * 0.14, k * 0.2, "#a97b38"); ctx.fillStyle = "#ff5a8c"; ctx.fillRect(cx - k * 0.42, cy - k * 1.2, k * 0.04, k * 0.35); ctx.beginPath(); ctx.moveTo(cx - k * 0.38, cy - k * 1.2); ctx.lineTo(cx - k * 0.08, cy - k * 1.1); ctx.lineTo(cx - k * 0.38, cy - k * 1.0); ctx.closePath(); ctx.fill();
            }
        }
        void sun(double x, double y, double r)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(t * 0.25); for (int i = 0; i < 12; i++) { ctx.rotate(TAU / 12); ctx.fillStyle = i % 2 == 0 ? "#ffd23f" : "#ffe27a"; ctx.beginPath(); ctx.moveTo(r * 1.1, -r * 0.17); ctx.lineTo(r * (1.5 + 0.08 * Math.sin(t * 4 + i)), 0); ctx.lineTo(r * 1.1, r * 0.17); ctx.closePath(); ctx.fill(); } ctx.restore();
            soft(x, y, r, r, "#ffd23f", 0); foreach (var sd in new[] { -1, 1 }) { flat(x + sd * r * 0.32, y - r * 0.08, r * 0.09, r * 0.12, INK); flat(x + sd * r * 0.55, y + r * 0.2, r * 0.13, r * 0.09, "rgba(255,120,90,.5)"); } ctx.beginPath(); ctx.arc(x, y + r * 0.1, r * 0.28, 0.15 * Math.PI, 0.85 * Math.PI); ctx.lineWidth = r * 0.07; ctx.lineCap = "round"; ctx.strokeStyle = INK; ctx.stroke();
        }

        // ---------- loop ----------
        public override void enter(bool demo) { round(); }
        public override void resize() => geom();
        public override void update(double dt)
        {
            joy = Math.max(0, joy - dt); idle = drag == null && !done ? idle + dt : 0;
            foreach (var it in items)
            {
                it.shake = Math.max(0, it.shake - dt * 2);
                if (it.trial > 0) { it.trial -= dt; if (it.trial <= 0) { it.trial = 0; it.back = 1; it.x = Kx; it.y = Ky + it.c.cy * Ks; } }
                if (it.back > 0) { it.back = Math.max(0, it.back - dt * 1.6); it.x += (it.hx - it.x) * Math.min(1, dt * 9); it.y += (it.hy - it.y) * Math.min(1, dt * 9); if (it.back == 0) { it.x = it.hx; it.y = it.hy; } }
            }
            double tx = 0, ty = 0; if (drag != null) { tx = Math.max(-1, Math.min(1, (drag.it.x - Kx) / (Ks * 2))); ty = Math.max(-1, Math.min(1, (drag.it.y - Ky) / (Ks * 2))); }
            lookX += (tx - lookX) * Math.min(1, dt * 7); lookY += (ty - lookY) * Math.min(1, dt * 7);
            if (w == "snow") snowfall(flakes, dt, 70);
            else if (w == "rain")
            {
                while (drops.Count < 70) drops.Add(new Drop { x = rand(0, W), y = rand(-H, 0), v = rand(520, 760) });
                foreach (var d in drops) { d.y += d.v * dt; if (d.y > H) { d.y = rand(-60, 0); d.x = rand(0, W); } }
            }
            // dressed for the weather: splashing in the puddle, or kicking up snow and sand
            if (done) { double p = Math.sin(t * 5.5); if (landed * p < 0) { int n = w == "rain" ? 14 : 7; for (int i = 0; i < n; i++) particles.Add(new Particle { x = Kx + rand(-0.8, 0.8) * Ks, y = groundY, vx = rand(-190, 190), vy = rand(-260, -80), g = 620, life = 0.8, size = rand(4, 9), color = w == "rain" ? pick(new[] { "#6fc4f2", "#b9e6fb" }) : w == "snow" ? "#ffffff" : "#f3cf7c" }); if (rewardFx == null) { if (w == "rain") noise(0.2, 0.06, 1400); else tone(300, 0.09, "sine", 0.05, 460); } } landed = p; }
        }
        public override void draw()
        {
            cachedLayer("dress", "dress|" + w + "|" + Ks + "|" + Ky, backdrop);
            double cs = Math.max(26, Math.min(60, Ks * 0.62)); if (w == "sun") { sun(Math.max(W * 0.8, W - 150), TOP + cs * 1.7, cs * 0.95); cloud(W * 0.2 + Math.sin(t * 0.2) * 20, TOP + cs * 1.6, cs * 0.7, "rgba(255,255,255,.9)"); }
            else foreach (var (u, v, k) in new[] { (0.14, 1.1, 1.0), (0.5, 0.35, 0.8), (0.84, 1.3, 1.1) }) cloud(W * u + Math.sin(t * 0.25 + u * 9) * 18, TOP + cs * v, cs * k, w == "rain" ? "#dfe6ee" : "#ffffff");
            if (w == "rain") { ctx.lineWidth = 2; for (int i = 0; i < 5; i++) { double p = (t * 0.9 + i * 0.37) % 1; ctx.strokeStyle = $"rgba(255,255,255,{0.7 * (1 - p)})"; ctx.beginPath(); ctx.ellipse(Kx + (new[] { -2.5, -0.8, 0.7, 2.3, 2.8 }[i]) * Ks, groundY + (new[] { 0.3, 0.1, 0.16, 0.2, 0.26 }[i]) * Ks, Ks * 0.35 * p, Ks * 0.07 * p, 0, 0, TAU); ctx.stroke(); } }
            drawKid();
            if (w == "rain")
            {
                bool brolly = worn("hand") == "umbrella"; double ux = Kx + 0.4 * Ks, uy = Ky - 1.18 * Ks; ctx.strokeStyle = "rgba(75,130,195,.6)"; ctx.lineWidth = 2.2; ctx.lineCap = "round"; ctx.beginPath();
                foreach (var d in drops) { if (brolly && Math.abs(d.x - ux) < 1.6 * Ks && d.y > uy - 0.5 * Ks && d.y < groundY) continue; ctx.moveTo(d.x, d.y); ctx.lineTo(d.x - 3, d.y + 14); } // it stays dry under the umbrella
                ctx.stroke();
            }
            if (w == "snow") { ctx.fillStyle = "#fff"; foreach (var f in flakes) { ctx.beginPath(); ctx.arc(f.x, f.y, f.r, 0, TAU); ctx.fill(); } }
            var p0 = toolbarPos(items.Count, 0); var p1 = toolbarPos(items.Count, items.Count - 1);
            ctx.fillStyle = "rgba(255,253,247,.94)"; rrect(ctx, p0.x - p0.r - 16, p0.y - p0.r - 10, p1.x - p0.x + p0.r * 2 + 32, p0.r * 2 + 20, 30); ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "rgba(90,120,165,.3)"; ctx.stroke();
            var hint = idle > 4 ? items.FirstOrDefault(q => q.ok && !q.on) : null;
            foreach (var it in items)
            {
                bool away = it.on || it.trial > 0; flat(it.hx, it.hy, it.r, it.r, it.on ? "#d6f3cf" : it == hint ? "#ffe7a3" : "#eef1f8");
                if (it.on) { ctx.strokeStyle = "#3cc46e"; ctx.lineWidth = 6; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.beginPath(); ctx.moveTo(it.hx - it.r * 0.35, it.hy); ctx.lineTo(it.hx - it.r * 0.08, it.hy + it.r * 0.28); ctx.lineTo(it.hx + it.r * 0.4, it.hy - it.r * 0.28); ctx.stroke(); }
            }
            foreach (var it in items) if (!it.on && it.trial <= 0) { double b = it == hint ? Math.abs(Math.sin(t * 4)) * it.r * 0.25 : 0; drawCloth(it.c, it.x, it.y - b, it.drag ? it.r * 1.35 : it.r * 0.8); }
        }

        // ---------- input ----------
        public override void down(double x, double y, int id)
        {
            idle = 0; if (done) { return; }
            var it = items.FirstOrDefault(q => !q.on && q.trial <= 0 && q.back <= 0 && Math.hypot(x - q.x, y - q.y) < q.r + 8);
            if (it != null) { drag = new Drag { it = it, id = id, dx = it.x - x, dy = it.y - y }; it.drag = true; tone(600, 0.06, "sine", 0.09, 800); }
            else if (Math.abs(x - Kx) < Ks * 1.2 && y > Ky - Ks && y < groundY) { joy = 0.7; tone(880, 0.09, "sine", 0.09, 1200); tone(1100, 0.09, "sine", 0.08, 1400, 0.1); } // a tickle
        }
        public override void move(double x, double y, int id) { if (drag != null && drag.id == id) { drag.it.x = x + drag.dx; drag.it.y = y + drag.dy; } }
        public override void up(int id)
        {
            if (drag == null || drag.id != id) return;
            var it = drag.it; bool tap = Math.hypot(it.x - it.hx, it.y - it.hy) < 12, onKid = Math.abs(it.x - Kx) < Ks * 2.2 && it.y < groundY + Ks * 0.3; drag = null; it.drag = false;
            if (!tap && !onKid) { it.back = 1; return; }
            wear(it);
        }
        void wear(It it)
        {
            if (!it.ok) { it.trial = 1.1; softNo(); say(Txt.Cap(it.c.n) + "? To se teď nehodí.", true); return; }
            it.on = true; joy = 0.7; popSound(700); buzz(15); burst(Kx, Ky + it.c.cy * Ks, "#ffffff", 12, 220); say(Txt.Cap(it.c.n) + "!", true);
            if (items.Any(q => q.ok && !q.on)) return;
            done = true; landed = 0; fanfare(); confetti(4); reward(); int no = roundNo; string joyText = WEATHER[w].joy;
            setTimeout(() => { if (current == this && no == roundNo) say(joyText, true); }, 300);
            setTimeout(() => { if (current == this && no == roundNo) round(); }, 7600); // the new sticker covers about four seconds of it
        }

        /// <summary>Screenshots: "weather:pieces:style", e.g. "snow:4:1" = fully dressed for snow, pigtails.</summary>
        public override void debug(string arg)
        {
            var a = arg.Split(':'); round(a[0]); kid.style = int.Parse(a[2]); kid.skin = SKINS[kid.style]; kid.hair = HAIRS[(kid.style + 1) % 4]; int n = int.Parse(a[1]);
            foreach (var it in items.Where(q => q.ok).Take(n)) it.on = true; done = n >= WEATHER[w].wear.Length;
        }
    }
}
