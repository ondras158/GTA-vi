using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;

namespace Bublinky
{
    /// <summary>Whole animals and the scenery behind the games. Everything has soft outlines in a darker shade of its own colour.
    /// The backdrops do not move, so games paint them once: cachedLayer("scene", key, …).</summary>
    public static class Scenes
    {
        const double TAU = Math.PI * 2;

        // ---------- small brushes ----------
        public static void vfill(double x, double y, double w, double h, string a, string b) { var g = ctx.createLinearGradient(0, y, 0, y + h); g.addColorStop(0, a); g.addColorStop(1, b); ctx.fillStyle = g; ctx.fillRect(x, y, w, h); }
        public static void box(double x, double y, double w, double h, double r, string c, double lw = 0) { rrect(ctx, x, y, w, h, r); ctx.fillStyle = c; ctx.fill(); if (lw > 0) edge(c, lw); }
        public static void edge(string c, double lw, double k = -0.4) { ctx.lineWidth = lw; ctx.lineJoin = "round"; ctx.lineCap = "round"; if (Ctx.lineArt) ctx.strokeStyle = shade(c, k); else { ctx.lineWidth = lw * 0.8; ctx.strokeStyle = shade(c, k * 0.4); } ctx.stroke(); }
        public static void poly(string c, double lw, params double[] p) { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) { if (i == 0) ctx.moveTo(p[0], p[1]); else ctx.lineTo(p[i], p[i + 1]); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); if (lw > 0) edge(c, lw); }
        public static void line(string c, double w, params double[] p) { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) { if (i == 0) ctx.moveTo(p[0], p[1]); else ctx.lineTo(p[i], p[i + 1]); } ctx.lineWidth = w; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.strokeStyle = c; ctx.stroke(); }
        public static void hill(double y0, double amp, double waves, double ph, string c, string c2 = null)
        {
            // a big soft wave with a lighter rim along its top
            void wave(double dy) { ctx.beginPath(); ctx.moveTo(0, H); for (double x = 0; x <= W + 20; x += 20) ctx.lineTo(x, y0 + dy + Math.sin(x / W * TAU * waves + ph) * amp); ctx.lineTo(W + 20, H); ctx.closePath(); }
            wave(0); ctx.fillStyle = shade(c, 0.28); ctx.fill(); wave(Math.min(W, H) * 0.012);
            if (c2 == null) ctx.fillStyle = c; else { var g = ctx.createLinearGradient(0, y0 - amp, 0, H); g.addColorStop(0, c); g.addColorStop(1, c2); ctx.fillStyle = g; }
            ctx.fill();
        }
        public static void cloud(double x, double y, double s, string c = "#ffffff")
        {
            foreach (var (dy, col) in new[] { (s * 0.13, "rgba(120,190,245,.35)"), (0.0, c) }) { ctx.fillStyle = col; foreach (var (u, v, r) in new[] { (-1.05, 0.1, 0.5), (-0.4, -0.22, 0.74), (0.45, -0.1, 0.62), (1.1, 0.16, 0.44) }) { ctx.beginPath(); ctx.arc(x + u * s, y + v * s + dy, r * s, 0, TAU); ctx.fill(); } rrect(ctx, x - 1.5 * s, y + dy, 3.0 * s, s * 0.6, s * 0.3); ctx.fill(); }
        }
        public static void flower(double x, double y, double r, string c) { for (int i = 0; i < 5; i++) { double a = i * TAU / 5; flat(x + Math.cos(a) * r, y + Math.sin(a) * r, r * 0.8, r * 0.8, c); } flat(x, y, r * 0.6, r * 0.6, c == "#ffc21a" ? "#ffffff" : "#ffd23f"); }
        public static void pine(double x, double y, double z, bool snow, string c = "#2fae7a")
        {
            rrect(ctx, x - z * 0.09, y - z * 0.35, z * 0.18, z * 0.42, z * 0.05); ctx.fillStyle = "#a0623a"; ctx.fill();
            for (int i = 0; i < 3; i++)
            {
                double yy = y - z * (0.22 + i * 0.44), w = z * (0.62 - i * 0.14), r = z * 0.1; string col = shade(c, i * 0.09);
                ctx.lineJoin = "round"; ctx.lineWidth = r * 2; ctx.beginPath(); ctx.moveTo(x - w + r, yy - r); ctx.lineTo(x + w - r, yy - r); ctx.lineTo(x, yy - z * 0.72); ctx.closePath(); ctx.fillStyle = ctx.strokeStyle = col; ctx.fill(); ctx.stroke();
                if (snow) { double q = w * 0.42; ctx.lineWidth = r * 1.5; ctx.beginPath(); ctx.moveTo(x - q, yy - z * 0.46); ctx.lineTo(x + q, yy - z * 0.46); ctx.lineTo(x, yy - z * 0.74); ctx.closePath(); ctx.fillStyle = ctx.strokeStyle = "#ffffff"; ctx.fill(); ctx.stroke(); }
            }
        }
        public static void tree(double x, double y, double z, string c = "#3fc44f")
        {
            // a lollipop tree: a plump trunk and one round crown with a light and a shaded side
            rrect(ctx, x - z * 0.1, y - z * 0.95, z * 0.2, z * 1.0, z * 0.08); ctx.fillStyle = "#b06f3e"; ctx.fill(); rrect(ctx, x + z * 0.02, y - z * 0.95, z * 0.08, z * 1.0, z * 0.04); ctx.fillStyle = "#96592f"; ctx.fill();
            flat(x, y - z * 1.12, z * 0.62, z * 0.62, shade(c, -0.16)); flat(x - z * 0.05, y - z * 1.17, z * 0.55, z * 0.55, c); flat(x - z * 0.2, y - z * 1.34, z * 0.24, z * 0.2, shade(c, 0.25), -0.5);
            flat(x + z * 0.2, y - z * 1.02, z * 0.06, z * 0.06, shade(c, 0.22)); flat(x + z * 0.05, y - z * 0.86, z * 0.05, z * 0.05, shade(c, 0.22));
        }
        public static void bush(double x, double y, double r, string c = "#35b548")
        {
            foreach (var (u, v, k) in new[] { (-0.85, 0.15, 0.68), (0.85, 0.15, 0.68), (0.0, -0.2, 0.95) }) { flat(x + u * r, y + v * r, k * r, k * r, shade(c, -0.12)); flat(x + u * r - k * r * 0.07, y + v * r - k * r * 0.1, k * r * 0.88, k * r * 0.88, c); }
            flat(x - r * 0.3, y - r * 0.6, r * 0.26, r * 0.17, shade(c, 0.28), -0.5); flat(x + r * 0.75, y - r * 0.05, r * 0.08, r * 0.08, "#ff6f91"); flat(x - r * 0.75, y + r * 0.12, r * 0.08, r * 0.08, "#ffd12e"); flat(x + r * 0.15, y - r * 0.05, r * 0.08, r * 0.08, "#ffffff");
        }
        public static void mushroom(double x, double y, double s) { box(x - s * 0.16, y - s * 0.5, s * 0.32, s * 0.5, s * 0.1, "#fff3dc", 2); ctx.beginPath(); ctx.moveTo(x - s * 0.5, y - s * 0.42); ctx.bezierCurveTo(x - s * 0.45, y - s * 1.1, x + s * 0.45, y - s * 1.1, x + s * 0.5, y - s * 0.42); ctx.closePath(); ctx.fillStyle = "#ff5a4e"; ctx.fill(); edge("#ff5a4e", 2); flat(x - s * 0.2, y - s * 0.62, s * 0.09, s * 0.08, "#fff"); flat(x + s * 0.18, y - s * 0.68, s * 0.1, s * 0.08, "#fff"); flat(x, y - s * 0.85, s * 0.07, s * 0.05, "#fff"); }
        public static void sunFace(double x, double y, double r, double joy = 0)
        {
            double p = 1 + 0.03 * Math.sin(t * 2); r *= 1.18; flat(x, y, r * 1.62 * p, r * 1.62 * p, "rgba(255,240,150,.35)"); flat(x, y, r * 1.35 * p, r * 1.35 * p, "rgba(255,226,90,.55)");
            ctx.save(); ctx.translate(x, y); ctx.rotate(t * 0.15); for (int i = 0; i < 10; i++) { ctx.rotate(TAU / 10); flat(r * (1.12 + joy * 0.15), 0, r * 0.17, r * 0.13, "#ffb81f"); } ctx.restore(); flat(x, y, r, r, "#ffd12e"); flat(x - r * 0.12, y - r * 0.12, r * 0.82, r * 0.82, "#ffdd4d");
            foreach (var sd in new[] { -1, 1 }) { double ex = x + sd * r * 0.34, ey = y - r * 0.08; if ((t % 4.3) < 0.13) flat(ex, ey, r * 0.15, r * 0.035, INK); else { flat(ex, ey, r * 0.15, r * 0.2, INK); flat(ex + r * 0.05, ey - r * 0.08, r * 0.065, r * 0.07, "#ffffff"); } flat(x + sd * r * 0.62, y + r * 0.24, r * 0.15, r * 0.1, "rgba(255,95,90,.45)"); }
            ctx.beginPath(); ctx.moveTo(x - r * 0.2, y + r * 0.22); ctx.quadraticCurveTo(x, y + r * 0.3, x + r * 0.2, y + r * 0.22); ctx.quadraticCurveTo(x, y + r * 0.72, x - r * 0.2, y + r * 0.22); ctx.closePath(); ctx.fillStyle = "#b5324c"; ctx.fill();
        }
        /// <summary>The cream-coloured tray behind a row of n toolbar items.</summary>
        public static void tray(int n) { var a = toolbarPos(n, 0); var b = toolbarPos(n, n - 1); rrect(ctx, a.x - a.r - 16, a.y - a.r - 10, b.x - a.x + a.r * 2 + 32, a.r * 2 + 20, 30); ctx.fillStyle = "rgba(255,253,247,.94)"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "rgba(90,120,165,.25)"; ctx.stroke(); }

        // ---------- animals with bodies ----------
        sealed class Body { public string c, light, foot, tail; public string mark; }
        /// <summary>Animals whose picture is only a head; the rest already have bodies.</summary>
        static readonly Dictionary<string, Body> BODIES = new Dictionary<string, Body> {
            ["🐄"] = new Body { c = "#fbf8f4", light = "#ffe3e8", foot = "#6b5a55", tail = "tuft", mark = "spots" }, ["🐷"] = new Body { c = "#ffb3c7", light = "#ffd3de", foot = "#e88aa4", tail = "curl" },
            ["🐑"] = new Body { c = "#ffffff", light = "#ffffff", foot = "#3a3550", mark = "wool" }, ["🐐"] = new Body { c = "#f0ebe4", light = "#ffffff", foot = "#8a7a6c", tail = "stub" },
            ["🐴"] = new Body { c = "#a9714a", light = "#c99368", foot = "#4a3328", tail = "horse" }, ["🐶"] = new Body { c = "#e0b07c", light = "#fff0dc", foot = "#e0b07c", tail = "up" },
            ["🐱"] = new Body { c = "#ffa653", light = "#ffe6c8", foot = "#ffa653", tail = "up" }, ["🐰"] = new Body { c = "#ece6e4", light = "#ffffff", foot = "#ece6e4", tail = "puff" },
            ["🐻"] = new Body { c = "#9c6b47", light = "#d9b083", foot = "#9c6b47", tail = "stub" }, ["🦊"] = new Body { c = "#ff8a2a", light = "#fff3e4", foot = "#5a3a30", tail = "bush" },
            ["🐺"] = new Body { c = "#8f96a8", light = "#dfe3ec", foot = "#6d7486", tail = "bush" }, ["🐭"] = new Body { c = "#b9bfca", light = "#e6e9ef", foot = "#ffb3c0", tail = "thin" },
            ["🐘"] = new Body { c = "#a3b0c4", light = "#c3cedd", foot = "#8d9bb2", tail = "tuft" }, ["🦁"] = new Body { c = "#ffb84a", light = "#ffe2ab", foot = "#ffb84a", tail = "lion" },
            ["🐵"] = new Body { c = "#8a5a3a", light = "#eac49a", foot = "#eac49a", tail = "monkey" }, ["🦒"] = new Body { c = "#ffcb5c", light = "#ffe6a8", foot = "#8a5a30", tail = "tuft", mark = "patches" },
            ["🦓"] = new Body { c = "#ffffff", light = "#ffffff", foot = "#3a3550", tail = "tuft", mark = "stripes" }, ["🐯"] = new Body { c = "#ff9d2e", light = "#fff0d8", foot = "#ff9d2e", tail = "up", mark = "tiger" },
            ["🦛"] = new Body { c = "#a39cc2", light = "#c9c4e0", foot = "#8d86ad", tail = "stub" }, ["🐸"] = new Body { c = "#58c46a", light = "#c8f0b4", foot = "#46ab58" },
            ["🐼"] = new Body { c = "#ffffff", light = "#ffffff", foot = "#3a3645", mark = "panda" },
        };
        static readonly HashSet<string> FLOATS = new HashSet<string> { "🐟", "🐙", "🐳", "🐬", "🐝", "🦋" };
        public static bool floats(string e) => FLOATS.Contains(e);
        /// <summary>A whole sitting animal in a box of size s around (x, y), feet at y + s / 2. wave = 0 to 1 lifts its paws.</summary>
        public static void critter(string e, double x, double y, double s, double wave = 0)
        {
            if (!Ctx.lineArt && Toon.Has(e)) { Toon.animal(e, x, y, s, wave); return; }
            if (!BODIES.TryGetValue(e, out var b)) { animalArt(e, x, y + (floats(e) ? 0 : s * 0.06), s * 0.98); return; }
            double lw = Math.max(1.8, s * 0.014), by = y + s * 0.24, wag = Math.sin(t * 5 + x) * 0.12; string limb = b.mark == "panda" ? "#3a3645" : b.c;
            ctx.save(); ctx.lineCap = "round"; ctx.lineJoin = "round";
            void tube(double w, string c) { ctx.lineWidth = w + lw * 2; ctx.strokeStyle = shade(c, -0.42); ctx.stroke(); ctx.lineWidth = w; ctx.strokeStyle = c; if (Ctx.lineArt) ctx.globalCompositeOperation = "destination-out"; ctx.stroke(); ctx.globalCompositeOperation = "source-over"; }
            ctx.save(); ctx.translate(x + s * 0.17, by + s * 0.1); ctx.rotate(wag);
            switch (b.tail)
            {
                case "up": ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(s * 0.22, s * 0.02, s * 0.2, -s * 0.18); tube(s * 0.055, b.c); break;
                case "monkey": ctx.beginPath(); ctx.moveTo(0, 0); ctx.bezierCurveTo(s * 0.32, s * 0.08, s * 0.3, -s * 0.28, s * 0.17, -s * 0.2); tube(s * 0.04, b.c); break;
                case "thin": ctx.beginPath(); ctx.moveTo(0, s * 0.04); ctx.bezierCurveTo(s * 0.2, s * 0.12, s * 0.2, -s * 0.1, s * 0.32, -s * 0.06); tube(s * 0.02, "#ffb3c0"); break;
                case "tuft": case "lion": ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(s * 0.2, -s * 0.02, s * 0.22, -s * 0.12); tube(s * 0.025, b.c); soft(s * 0.22, -s * 0.15, s * 0.045, s * 0.06, b.tail == "lion" ? "#c8742f" : "#4a4055", lw); break;
                case "bush": soft(s * 0.16, -s * 0.06, s * 0.1, s * 0.19, b.c, lw, 0.6); soft(s * 0.235, -s * 0.17, s * 0.05, s * 0.07, "#ffffff", 0, 0.6); break;
                case "horse": soft(s * 0.12, s * 0.06, s * 0.06, s * 0.17, "#4a3328", lw, -0.5); break;
                case "puff": soft(s * 0.08, s * 0.06, s * 0.07, s * 0.07, "#ffffff", lw); break;
                case "stub": soft(s * 0.07, s * 0.02, s * 0.05, s * 0.045, b.c, lw); break;
                case "curl": ctx.beginPath(); ctx.moveTo(s * 0.02, 0); ctx.bezierCurveTo(s * 0.18, s * 0.02, s * 0.16, -s * 0.12, s * 0.09, -s * 0.07); ctx.bezierCurveTo(s * 0.06, -s * 0.02, s * 0.14, s * 0.02, s * 0.18, -s * 0.05); tube(s * 0.018, b.c); break;
            }
            ctx.restore();
            if (e == "🐸") foreach (var sd in new[] { -1, 1 }) soft(x + sd * s * 0.23, by + s * 0.1, s * 0.12, s * 0.14, b.c, lw, sd * 0.5);
            foreach (var sd in new[] { -1, 1 }) soft(x + sd * s * 0.13, y + s * 0.43, s * 0.105, s * 0.065, b.foot, lw);
            if (b.mark == "wool") { for (int i = 0; i < 10; i++) { double a = i * TAU / 10; soft(x + Math.cos(a) * s * 0.2, by + Math.sin(a) * s * 0.15, s * 0.09, s * 0.09, "#ffffff", lw); } flat(x, by, s * 0.2, s * 0.16, "#ffffff"); }
            else
            {
                soft(x, by, s * 0.225, s * 0.21, b.c, lw);
                ctx.save(); ctx.beginPath(); ctx.ellipse(x, by, s * 0.218, s * 0.203, 0, 0, TAU); ctx.clip();
                if (b.mark == "spots") { flat(x - s * 0.17, by - s * 0.02, s * 0.08, s * 0.1, "#3a3550", 0.4); flat(x + s * 0.19, by + s * 0.1, s * 0.08, s * 0.07, "#3a3550"); }
                if (b.mark == "patches") foreach (var (u, v, r) in new[] { (-0.18, -0.02, 0.05), (0.18, -0.04, 0.05), (-0.17, 0.12, 0.04), (0.18, 0.11, 0.045) }) flat(x + u * s, by + v * s, r * s, r * s * 0.9, "#d08a3a");
                if (b.mark == "stripes" || b.mark == "tiger") for (int i = 0; i < 4; i++) foreach (var sd in new[] { -1, 1 }) line(b.mark == "tiger" ? "#5a3420" : "#3a3550", s * 0.022, x + sd * s * 0.23, by - s * 0.13 + i * s * 0.085, x + sd * s * 0.1, by - s * 0.105 + i * s * 0.085);
                if (b.mark == "panda") ctx.fillStyle = "#3a3645"; if (b.mark == "panda") ctx.fillRect(x - s * 0.3, by - s * 0.22, s * 0.6, s * 0.13);
                ctx.restore();
                if (b.mark != "stripes" && b.mark != "panda") flat(x, by + s * 0.045, s * 0.125, s * 0.14, b.light);
            }
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(x + sd * s * 0.165, by - s * 0.08); ctx.rotate(sd * (-0.3 - wave * (2.0 + Math.sin(t * 12) * 0.25))); soft(0, s * 0.1, s * 0.052, s * 0.115, limb == "#ffffff" && b.mark == "wool" ? "#3a3550" : limb, lw); ctx.restore(); }
            ctx.restore();
            if (e == "🦒") animalArt(e, x, y - s * 0.27, s * 0.82); else animalArt(e, x, y - s * 0.16, s * 0.86);
        }

        // ---------- where the animals live ----------
        public static void habitat(string h, double hz)
        {
            double k = Math.min(W, H), gh = H - hz;
            if (h == "water")
            {
                // under the sea
                vfill(0, 0, W, H, "#46d8f2", "#1a78dc"); for (int i = 0; i < 5; i++) { double x = W * (0.05 + i * 0.22); ctx.beginPath(); ctx.moveTo(x, 0); ctx.lineTo(x + W * 0.07, 0); ctx.lineTo(x + W * 0.02, H); ctx.lineTo(x - W * 0.12, H); ctx.closePath(); ctx.fillStyle = "rgba(255,255,255,.09)"; ctx.fill(); }
                hill(H * 0.62, H * 0.04, 1.4, 0.6, "#2f9cf0"); hill(H * 0.74, H * 0.03, 1.1, 2.6, "#2388e2"); hill(H * 0.86, H * 0.015, 1.6, 1, "#ffe08a", "#f5bf55");
                foreach (var (u, c, z) in new[] { (0.06, "#ff7e9a", 1.0), (0.93, "#ff9f43", 1.15), (0.52, "#c58bff", 0.7) }) { double x = u * W, y = H * 0.885, z1 = z * k * 0.13; foreach (var (a, l) in new[] { (-0.75, 0.75), (-0.3, 1.0), (0.2, 1.1), (0.65, 0.8) }) { line(shade(c, -0.3), z1 * 0.24, x, y, x + Math.sin(a) * z1 * l, y - Math.cos(a) * z1 * l); line(c, z1 * 0.18, x, y, x + Math.sin(a) * z1 * l, y - Math.cos(a) * z1 * l); } }
                for (int i = 0; i < 6; i++) { double x = (i * 211 + 90) % W, y = H * 0.93 + (i % 2) * k * 0.02; flat(x, y, k * 0.02, k * 0.013, i % 2 == 0 ? "#ffd0c0" : "#ffffff"); } starPath(W * 0.3, H * 0.93, k * 0.03); ctx.fillStyle = "#ff8a5c"; ctx.fill();
                return;
            }
            if (h == "farm") vfill(0, 0, W, hz + 4, "#3fb8ff", "#c4eeff"); else if (h == "forest") vfill(0, 0, W, hz + 4, "#45cfe0", "#d6fbe4"); else vfill(0, 0, W, hz + 4, "#ff9d5c", "#ffe9a8");
            cloud(W * 0.42, Math.max(40, hz * 0.3), k * 0.055); cloud(W * 0.68, Math.max(60, hz * 0.45), k * 0.045);
            if (h == "farm")
            {
                hill(hz - k * 0.06, k * 0.035, 1.2, 0.4, "#b4ec5c"); hill(hz - k * 0.01, k * 0.02, 1.7, 2.2, "#8fdf4a"); for (int i = 0; i < 5; i++) tree(W * (0.03 + i * 0.13), hz + 2, k * 0.05, "#3fc44f");
                double bx = W * 0.8, w = k * 0.26, y = hz + k * 0.02; box(bx - w / 2, y - w * 0.72, w, w * 0.72, 3, "#ff4f45", 2.5); for (int i = 1; i < 7; i++) line("rgba(120,30,25,.25)", 2, bx - w / 2 + i * w / 7, y - w * 0.7, bx - w / 2 + i * w / 7, y - 3);
                poly("#b5303a", 2.5, bx - w * 0.6, y - w * 0.68, bx - w * 0.4, y - w * 1.0, bx, y - w * 1.2, bx + w * 0.4, y - w * 1.0, bx + w * 0.6, y - w * 0.68); flat(bx, y - w * 0.9, w * 0.09, w * 0.09, "#fff3d6");
                box(bx - w * 0.2, y - w * 0.44, w * 0.4, w * 0.44, 2, "#fff6e8", 2); line("#e0574a", 4, bx - w * 0.2, y - w * 0.44, bx + w * 0.2, y); line("#e0574a", 4, bx + w * 0.2, y - w * 0.44, bx - w * 0.2, y);
                double hx = bx - w * 0.95; foreach (var (u, v) in new[] { (-0.2, 0.0), (0.2, 0.0), (0.0, -0.3) }) { soft(hx + u * w, y - w * 0.12 + v * w * 0.75, w * 0.17, w * 0.14, "#f2cc5a", 2); line("#cf9f34", 2, hx + u * w - w * 0.08, y - w * 0.12 + v * w * 0.75, hx + u * w + w * 0.07, y - w * 0.14 + v * w * 0.75); }
                vfill(0, hz + k * 0.015, W, H, "#84dc3f", "#46b52f"); foreach (var (dy, col) in new[] { (k * 0.008, "rgba(40,110,30,.25)"), (0.0, "#ffffff") }) { box(-5, hz - k * 0.022 + dy, W + 10, k * 0.017, 4, col); box(-5, hz + k * 0.016 + dy, W + 10, k * 0.017, 4, col); for (double x = k * 0.02; x < W; x += k * 0.105) box(x, hz - k * 0.052 + dy, k * 0.034, k * 0.105, k * 0.017, col); }
                double py = hz + gh * 0.88; flat(W * 0.5, py, k * 0.22, k * 0.035, "#8fd0ee"); flat(W * 0.47, py - 2, k * 0.1, k * 0.008, "rgba(255,255,255,.6)");
            }
            else if (h == "forest")
            {
                for (int i = 0; i < 12; i++) pine(W * (i + 0.3) / 11.5, hz + 4, k * (0.13 + (i * 7 % 4) * 0.018), false, "#8fe0b4"); for (int i = 0; i < 8; i++) pine(W * (i + 0.6) / 7.6, hz + k * 0.03, k * (0.16 + (i * 5 % 3) * 0.03), false, i % 2 == 0 ? "#22a56b" : "#35b97a");
                vfill(0, hz + k * 0.02, W, H, "#63d158", "#2f9f4c"); hill(hz + gh * 0.75, k * 0.012, 1.3, 1, "#52c24d", "#2a9446");
                double lx = W * 0.5, ly = hz + gh * 0.84; box(lx - k * 0.16, ly - k * 0.035, k * 0.32, k * 0.075, k * 0.035, "#9a6b45", 2.5); soft(lx + k * 0.15, ly, k * 0.032, k * 0.04, "#e6c194", 2.5); flat(lx + k * 0.15, ly, k * 0.014, k * 0.018, "#c79a66"); mushroom(lx - k * 0.2, ly + k * 0.05, k * 0.07); mushroom(lx - k * 0.255, ly + k * 0.055, k * 0.045); bush(W * 0.02, hz + gh * 0.25, k * 0.07); bush(W * 0.98, hz + gh * 0.3, k * 0.08);
            }
            else
            {
                hill(hz - k * 0.05, k * 0.03, 1.1, 0.6, "#ffc760"); hill(hz, k * 0.015, 1.5, 2.4, "#ffb646"); foreach (var (u, z) in new[] { (0.84, 1.0), (0.05, 0.75) }) { double x = u * W, y = hz + k * 0.03, q = z * k * 0.24; line("#8a5a35", q * 0.09, x, y, x - q * 0.06, y - q * 0.7); line("#8a5a35", q * 0.06, x - q * 0.03, y - q * 0.4, x + q * 0.25, y - q * 0.75); soft(x - q * 0.1, y - q * 0.8, q * 0.5, q * 0.15, "#5cc23f", 0); soft(x + q * 0.28, y - q * 0.86, q * 0.36, q * 0.12, "#7ad44a", 0); }
                vfill(0, hz + k * 0.02, W, H, "#ffd766", "#f0a93a"); double px = W * 0.5, py = hz + gh * 0.86; flat(px, py, k * 0.24, k * 0.04, "#d99f45"); flat(px, py, k * 0.21, k * 0.032, "#6fc3e6"); flat(px - k * 0.05, py - 3, k * 0.08, k * 0.007, "rgba(255,255,255,.6)"); soft(W * 0.27, py + k * 0.03, k * 0.045, k * 0.03, "#b9a68f", 2); soft(W * 0.31, py + k * 0.04, k * 0.03, k * 0.02, "#cdbca6", 2);
            }
            for (int i = 0; i < 26; i++) { double x = (i * 137 + 31) % W, y = hz + k * 0.07 + (i * 67) % Math.max(1, gh - k * 0.1); if (h == "zoo" ? i % 2 == 0 : i % 3 != 0) { string c = h == "zoo" ? "#b98a3a" : "#3f8f48"; line(c, 2.5, x - 5, y, x - 7, y - 8); line(c, 2.5, x, y, x, y - 11); line(c, 2.5, x + 5, y, x + 7, y - 8); } else if (h != "zoo") flower(x, y, k * 0.006, new[] { "#ffffff", "#ff9ac8", "#ffc21a" }[i / 3 % 3]); }
        }
        /// <summary>The few things in a habitat that move.</summary>
        public static void habitatLife(string h, double hz)
        {
            double k = Math.min(W, H); if (h != "water") sunFace(W * (W > H ? 0.34 : 0.55), TOP + k * 0.05, k * 0.05);
            if (h == "water")
            {
                for (int i = 0; i < 8; i++) { double x = W * (0.12 + i * 0.11), y = H * 0.9, l = k * (0.12 + (i * 5 % 3) * 0.05); if (i == 3) continue; ctx.beginPath(); ctx.moveTo(x, y); for (int j = 1; j <= 5; j++) ctx.lineTo(x + Math.sin(t * 1.4 + i + j * 0.9) * j * k * 0.006, y - l * j / 5); ctx.lineWidth = k * 0.016; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.strokeStyle = i % 2 == 0 ? "#3fb58a" : "#5fcf8f"; ctx.stroke(); }
                ctx.lineWidth = 2.5; for (int i = 0; i < 9; i++) { double p = (t * 0.09 + i * 0.137) % 1, x = W * ((i * 0.37 + 0.08) % 1) + Math.sin(t * 2 + i) * 8, y = H * (0.95 - p), r = 5 + i % 4 * 3; ctx.beginPath(); ctx.arc(x, y, r, 0, TAU); ctx.fillStyle = "rgba(255,255,255,.18)"; ctx.fill(); ctx.strokeStyle = "rgba(255,255,255,.7)"; ctx.stroke(); }
            }
            else for (int i = 0; i < 2; i++) { double x = (t * (16 + i * 7) + i * W * 0.5) % (W + 80) - 40, y = hz + k * (0.02 + i * 0.05) + Math.sin(t * 2 + i) * k * 0.03, f = 0.3 + 0.7 * Math.abs(Math.sin(t * 10 + i)), r = k * 0.013; string c = i == 0 ? "#ff8ac0" : "#ffd23f"; flat(x - r * f, y - r * 0.4, r * f, r, c, -0.4); flat(x + r * f, y - r * 0.4, r * f, r, c, 0.4); flat(x, y, r * 0.22, r * 0.9, "#5a4570"); }
        }

        // ---------- rooms and tables ----------
        /// <summary>A children's room: striped wallpaper, window, shelf with toys, wooden floor with a rug.</summary>
        public static void playroom(double fl, string wall = "#ffd98a")
        {
            double k = Math.min(W, H); vfill(0, 0, W, fl, shade(wall, 0.35), wall); ctx.fillStyle = "rgba(255,255,255,.3)"; for (double x = 0; x < W; x += 64) ctx.fillRect(x, 0, 32, fl);
            double wx = W * 0.5, wy = Math.max(TOP * 0.2, fl * 0.07), ww = Math.min(W * 0.3, k * 0.4), wh = ww * 0.68; if (W > H) { box(wx - ww / 2 - 9, wy - 9, ww + 18, wh + 18, 14, "#ffffff", 2.5); ctx.save(); rrect(ctx, wx - ww / 2, wy, ww, wh, 8); ctx.clip(); vfill(wx - ww / 2, wy, ww, wh, "#86d0ff", "#dcf4ff"); cloud(wx - ww * 0.15, wy + wh * 0.35, ww * 0.09); flat(wx, wy + wh * 1.15, ww * 0.7, wh * 0.4, "#8fd77c"); ctx.restore(); line("#ffffff", 7, wx, wy, wx, wy + wh); line("#ffffff", 7, wx - ww / 2, wy + wh * 0.5, wx + ww / 2, wy + wh * 0.5); }
            for (int i = 0; i < 9; i++) { double x = (i + 0.5) * W / 9, y = fl * 0.74 + (i % 2) * k * 0.05; flat(x, y, k * 0.02, k * 0.02, "rgba(255,255,255,.5)"); }
            vfill(0, fl, W, H - fl, "#f2b56b", "#d98f47"); for (int i = 1; i < 5; i++) line("rgba(110,65,30,.2)", 2, 0, fl + (H - fl) * i / 5, W, fl + (H - fl) * i / 5); for (int i = 0; i < 14; i++) { double x = (i * 173 + 50) % W, y = fl + (H - fl) * (i % 5) / 5; line("rgba(110,65,30,.2)", 2, x, y, x, y + (H - fl) / 5); }
            box(-4, fl - 12, W + 8, 15, 3, "#ffffff", 1.5);
        }
        public static void rug(double x, double y, double rx, double ry) { flat(x, y + 3, rx, ry, "rgba(80,40,10,.2)"); flat(x, y, rx, ry, "#ff8fa6"); flat(x, y, rx * 0.84, ry * 0.82, "#fff0dc"); flat(x, y, rx * 0.68, ry * 0.66, "#8fd0ee"); flat(x, y, rx * 0.4, ry * 0.38, "#fff0dc"); }
        /// <summary>A wooden table top seen from above.</summary>
        public static void tabletop(string c = "#f5bd74")
        {
            ctx.fillStyle = c; ctx.fillRect(0, 0, W, H); double n = 7, ph = H / n; for (int i = 0; i < n; i++) { vfill(0, i * ph, W, ph, shade(c, i % 2 == 0 ? 0.1 : 0.03), c); line(shade(c, -0.2), 2, 0, i * ph, W, i * ph); double x = (i * 311 + 120) % W; ctx.lineWidth = 2; ctx.strokeStyle = shade(c, -0.12); for (int j = 1; j <= 3; j++) { ctx.beginPath(); ctx.ellipse(x, (i + 0.5) * ph, 16 * j, 5 * j, 0, 0, TAU); ctx.stroke(); } line(shade(c, -0.13), 2, x + 90, (i + 0.35) * ph, x + 260, (i + 0.38) * ph); }
        }
        /// <summary>A sunny picnic meadow with a chequered blanket whose middle is at (cx, cy).</summary>
        public static void picnic(double cx, double cy, double rx, double ry)
        {
            double k = Math.min(W, H), hz = H * 0.42; vfill(0, 0, W, hz + k * 0.1, "#3fb8ff", "#c9f0ff"); cloud(W * 0.4, H * 0.12, k * 0.06); cloud(W * 0.72, H * 0.2, k * 0.05); hill(hz, k * 0.03, 1.2, 0.5, "#b4ec5c"); hill(hz + k * 0.05, k * 0.025, 1.6, 2.4, "#8fdf4a"); tree(W * 0.07, hz + k * 0.11, k * 0.2); tree(W * 0.93, hz + k * 0.1, k * 0.23, "#35b95c"); hill(hz + k * 0.1, k * 0.012, 1, 1, "#7ad83f", "#44b32f");
            ctx.save(); ctx.beginPath(); ctx.ellipse(cx, cy + 5, rx, ry, 0, 0, TAU); ctx.fillStyle = "rgba(30,90,30,.2)"; ctx.fill(); ctx.beginPath(); ctx.ellipse(cx, cy, rx, ry, 0, 0, TAU); ctx.fillStyle = "#ffffff"; ctx.fill(); ctx.clip(); double q = rx / 7; ctx.fillStyle = "rgba(255,60,90,.55)"; for (int i = -7; i < 7; i += 2) ctx.fillRect(cx + i * q, cy - ry, q, ry * 2); double qy = ry / 3.5; for (int i = 0; i < 7; i += 2) ctx.fillRect(cx - rx, cy - ry + i * qy, rx * 2, qy); ctx.restore(); ctx.beginPath(); ctx.ellipse(cx, cy, rx, ry, 0, 0, TAU); ctx.lineWidth = 4; ctx.strokeStyle = "#e8707c"; ctx.stroke();
            for (int i = 0; i < 16; i++) { double x = (i * 151 + 40) % W, y = hz + k * 0.15 + (i * 71) % Math.max(1, H - hz - k * 0.17); if (Math.pow((x - cx) / rx, 2) + Math.pow((y - cy) / ry, 2) > 1.15) flower(x, y, k * 0.007, new[] { "#ffffff", "#ff9ac8", "#ffc21a", "#c58bff" }[i % 4]); }
        }
        /// <summary>A snowy evening-blue landscape with a cottage; gy = where the snow in front begins.</summary>
        public static void winter(double gy)
        {
            double k = Math.min(W, H); vfill(0, 0, W, gy + 20, "#4f9ff2", "#cfeaff"); cloud(W * 0.35, H * 0.13, k * 0.06); cloud(W * 0.7, H * 0.2, k * 0.05); poly("#c5dcf0", 0, W * 0.02, gy, W * 0.2, gy - k * 0.42, W * 0.4, gy); poly("#d3e6f5", 0, W * 0.5, gy, W * 0.72, gy - k * 0.48, W * 0.96, gy); poly("#ffffff", 0, W * 0.2, gy - k * 0.42, W * 0.243, gy - k * 0.33, W * 0.21, gy - k * 0.35, W * 0.18, gy - k * 0.32, W * 0.157, gy - k * 0.32); poly("#ffffff", 0, W * 0.72, gy - k * 0.48, W * 0.77, gy - k * 0.38, W * 0.73, gy - k * 0.4, W * 0.69, gy - k * 0.37, W * 0.67, gy - k * 0.37);
            hill(gy - k * 0.09, k * 0.03, 1.3, 0.8, "#dcecf8"); for (int i = 0; i < 7; i++) pine(W * (i + 0.4) / 6.8, gy - k * 0.03 + (i % 2) * k * 0.02, k * (0.12 + (i * 3 % 4) * 0.022), true, i % 2 == 0 ? "#2fae7a" : "#249a74");
            double hx = W * (W > H ? 0.17 : 0.16), w = k * 0.21, y = gy + k * 0.045; box(hx - w / 2, y - w * 0.6, w, w * 0.62, 3, "#c98a58", 2.5); for (int i = 1; i < 4; i++) line("rgba(90,45,20,.3)", 2, hx - w / 2, y - w * 0.6 + i * w * 0.155, hx + w / 2, y - w * 0.6 + i * w * 0.155); box(hx + w * 0.2, y - w * 1.15, w * 0.15, w * 0.35, 2, "#b0604c", 2); poly("#a8513f", 2.5, hx - w * 0.62, y - w * 0.56, hx, y - w * 1.12, hx + w * 0.62, y - w * 0.56);
            ctx.beginPath(); ctx.moveTo(hx - w * 0.66, y - w * 0.54); ctx.lineTo(hx, y - w * 1.18); ctx.lineTo(hx + w * 0.66, y - w * 0.54); ctx.quadraticCurveTo(hx + w * 0.5, y - w * 0.52, hx + w * 0.42, y - w * 0.66); ctx.quadraticCurveTo(hx + w * 0.2, y - w * 0.72, hx, y - w * 0.95); ctx.quadraticCurveTo(hx - w * 0.2, y - w * 0.72, hx - w * 0.42, y - w * 0.66); ctx.quadraticCurveTo(hx - w * 0.5, y - w * 0.52, hx - w * 0.66, y - w * 0.54); ctx.closePath(); ctx.fillStyle = "#ffffff"; ctx.fill();
            box(hx - w * 0.36, y - w * 0.4, w * 0.25, w * 0.2, 3, "#ffe07a", 3); box(hx + w * 0.06, y - w * 0.42, w * 0.22, w * 0.43, 3, "#7a4a30", 2);
            hill(gy, k * 0.014, 1.2, 0.3, "#ffffff", "#dcebf8");
        }
    }
}
