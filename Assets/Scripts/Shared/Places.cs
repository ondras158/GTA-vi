using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;

namespace Bublinky
{
    /// <summary>The places the animals live in, the winter landscape and the hiding places of Kuk!, lit like the rest of the scenery.</summary>
    public static partial class Scenes
    {
        public static Grad lin(double x0, double y0, double x1, double y1, params string[] c) { var g = ctx.createLinearGradient(x0, y0, x1, y1); for (int i = 0; i < c.Length; i++) g.addColorStop(i / (c.Length - 1.0), c[i]); return g; }
        public static void shape(Paint p, params double[] q) { ctx.beginPath(); for (int i = 0; i < q.Length; i += 2) { if (i == 0) ctx.moveTo(q[0], q[1]); else ctx.lineTo(q[i], q[i + 1]); } ctx.closePath(); ctx.fillStyle = p; ctx.fill(); }
        public static void vbox(double x, double y, double w, double h, double r, params string[] c) { var g = lin(0, y, 0, y + h, c); rrect(ctx, x, y, w, h, r); ctx.fillStyle = g; ctx.fill(); }

        // ---------- pictures painted once ----------
        static readonly Dictionary<string, Layer> stamps = new Dictionary<string, Layer>();
        /// <summary>A drawing around (0, 0) reaching w to the sides, up above and down below; painted once and then only copied.</summary>
        public static void stamp(string key, double w, double up, double down, System.Action paint)
        {
            key += "|" + Math.round(w * 4) + "|" + DPR;
            if (!stamps.TryGetValue(key, out var l))
            {
                if (stamps.Count > 11) { foreach (var o in stamps.Values) o.Release(); stamps.Clear(); }
                l = new Layer((int)Math.ceil(w * 2 * DPR), (int)Math.ceil((up + down) * DPR)); var main = ctx; ctx = l.x;
                try { ctx.ResetState(); ctx.setTransform(DPR, 0, 0, DPR, w * DPR, up * DPR); paint(); } finally { ctx.ResetState(); ctx = main; }
                l.Freeze(); stamps[key] = l;
            }
            ctx.drawImage(l, -w, -up, w * 2, up + down);
        }

        // ---------- plants ----------
        public static void pine(double x, double y, double z, bool snow, string c = "#2fae7a")
        {
            string l = mix(c, snow ? "#d6fbe8" : "#dcff8a", 0.42), d = mix(c, "#0a4654", 0.5);
            glow(x + z * 0.08, y + z * 0.05, z * 0.62, z * 0.12, snow ? "70,110,170" : "15,70,40", 0.38); hfill(x - z * 0.1, y - z * 0.36, z * 0.2, z * 0.42, z * 0.05, "#cf9059", "#9a5f38", "#653a24");
            for (int i = 0; i < 3; i++)
            {
                double yy = y - z * (0.2 + i * 0.44), w = z * (0.62 - i * 0.14), h = z * 0.8, n = 4;
                ctx.beginPath(); ctx.moveTo(x - w * 0.06, yy - h * 0.97); ctx.quadraticCurveTo(x, yy - h * 1.03, x + w * 0.06, yy - h * 0.97); ctx.quadraticCurveTo(x + w * 0.4, yy - h * 0.42, x + w * 0.96, yy - h * 0.12); ctx.quadraticCurveTo(x + w * 1.07, yy - h * 0.02, x + w * 0.9, yy);
                for (int j = 0; j < n; j++) { double a = x + w * (0.9 - 1.8 * j / n), b = x + w * (0.9 - 1.8 * (j + 1) / n); ctx.quadraticCurveTo((a + b) / 2, yy + h * 0.16, b, yy); }
                ctx.quadraticCurveTo(x - w * 1.07, yy - h * 0.02, x - w * 0.96, yy - h * 0.12); ctx.quadraticCurveTo(x - w * 0.4, yy - h * 0.42, x - w * 0.06, yy - h * 0.97); ctx.closePath();
                ctx.fillStyle = lin(x - w * 0.8, yy - h * 0.5, x + w * 0.9, yy, l, mix(l, c, 0.75), mix(c, d, 0.35), d); ctx.fill();
                if (snow)
                {
                    double q = w * 0.5, sy = yy - h * 0.46; ctx.beginPath(); ctx.moveTo(x - w * 0.07, yy - h * 0.98); ctx.quadraticCurveTo(x, yy - h * 1.05, x + w * 0.07, yy - h * 0.98); ctx.quadraticCurveTo(x + q * 0.5, sy - h * 0.18, x + q, sy + h * 0.02);
                    ctx.quadraticCurveTo(x + q * 0.95, sy + h * 0.15, x + q * 0.6, sy + h * 0.04); ctx.quadraticCurveTo(x + q * 0.3, sy + h * 0.22, x, sy + h * 0.05); ctx.quadraticCurveTo(x - q * 0.35, sy + h * 0.24, x - q * 0.62, sy + h * 0.04); ctx.quadraticCurveTo(x - q * 0.95, sy + h * 0.16, x - q, sy + h * 0.02); ctx.quadraticCurveTo(x - q * 0.5, sy - h * 0.18, x - w * 0.07, yy - h * 0.98); ctx.closePath();
                    ctx.fillStyle = lin(x - q, 0, x + q, 0, "#ffffff", "#ffffff", "#bcd8f4"); ctx.fill();
                    foreach (var u in new[] { -0.74, 0.76 }) ball(x + u * w, yy - h * 0.13, w * 0.17, h * 0.055, "#ffffff", "#ffffff", "#c4dcf5", u * 0.7);
                }
                else foreach (var (u, v) in new[] { (-0.42, 0.24), (-0.14, 0.5), (0.1, 0.2) }) flat(x + u * w, yy - v * h, w * 0.11, h * 0.025, mix(l, "#ffffff", 0.25), -0.5);
            }
        }
        public static void mushroom(double x, double y, double s)
        {
            glow(x, y, s * 0.55, s * 0.12, "15,60,30", 0.45); hfill(x - s * 0.17, y - s * 0.5, s * 0.34, s * 0.52, s * 0.13, "#fffaf0", "#ffeccc", "#d6b48c"); flat(x, y - s * 0.44, s * 0.4, s * 0.09, "#d8a98a");
            ctx.beginPath(); ctx.moveTo(x - s * 0.5, y - s * 0.46); ctx.bezierCurveTo(x - s * 0.46, y - s * 1.14, x + s * 0.46, y - s * 1.14, x + s * 0.5, y - s * 0.46); ctx.quadraticCurveTo(x, y - s * 0.32, x - s * 0.5, y - s * 0.46); ctx.closePath();
            var g = ctx.createRadialGradient(x - s * 0.18, y - s * 0.86, s * 0.03, x, y - s * 0.6, s * 0.62); g.addColorStop(0, "#ff9f8c"); g.addColorStop(0.45, "#f8493f"); g.addColorStop(1, "#b21f3c"); ctx.fillStyle = g; ctx.fill();
            foreach (var (u, v, r) in new[] { (-0.24, -0.64, 0.09), (0.2, -0.7, 0.1), (-0.02, -0.88, 0.07), (0.02, -0.53, 0.055), (0.37, -0.54, 0.05) }) flat(x + u * s, y + v * s, r * s, r * s * 0.82, "#fff6ee");
        }
        static void stone(double x, double y, double rx, double ry, string c = "#b9b2ae") { glow(x + rx * 0.1, y + ry * 0.75, rx * 1.25, ry * 0.45, "60,40,20", 0.4); ball(x, y, rx, ry, mix(c, "#ffffff", 0.55), c, mix(c, "#4a3a55", 0.45)); }
        static void dryTuft(double x, double y, double s) { glow(x, y, s * 0.6, s * 0.14, "120,70,10", 0.3); blade(x - s * 0.24, y, s * 0.6, -s * 0.3, s * 0.08, "#c98f2f"); blade(x + s * 0.24, y, s * 0.64, s * 0.3, s * 0.08, "#c1862a"); blade(x - s * 0.1, y, s * 0.88, -s * 0.1, s * 0.08, "#e9b84a"); blade(x + s * 0.09, y, s * 0.98, s * 0.12, s * 0.08, "#fbd76c"); }
        static void acaciaTree(double x, double y, double q)
        {
            glow(x, y + q * 0.02, q * 0.5, q * 0.07, "120,70,10", 0.45);
            foreach (var (w, c, o) in new[] { (0.12, "#7a4a2c", 0.012), (0.075, "#a9693c", -0.012) }) { ctx.lineCap = "round"; ctx.lineWidth = q * w; ctx.strokeStyle = c; ctx.beginPath(); ctx.moveTo(x + o * q, y); ctx.quadraticCurveTo(x + (0.03 + o) * q, y - q * 0.35, x + (o - 0.1) * q, y - q * 0.76); ctx.stroke(); ctx.lineWidth = q * w * 0.7; ctx.beginPath(); ctx.moveTo(x + o * q, y - q * 0.36); ctx.quadraticCurveTo(x + (0.16 + o) * q, y - q * 0.5, x + (0.27 + o) * q, y - q * 0.8); ctx.stroke(); }
            foreach (var (u, v, rx, ry) in new[] { (-0.36, -0.78, 0.28, 0.1), (0.42, -0.84, 0.26, 0.09), (0.06, -0.82, 0.36, 0.12), (-0.2, -0.88, 0.3, 0.11), (0.24, -0.93, 0.28, 0.1), (0.0, -0.95, 0.24, 0.09) }) ball(x + u * q, y + v * q, rx * q, ry * q, "#dcf27a", "#7cc142", "#2f7f3d");
        }

        // ---------- the farm ----------
        static void barn(double x, double y, double w)
        {
            glow(x + w * 0.05, y, w * 0.85, w * 0.12, "15,70,30", 0.5);
            // a silo behind
            double sx = x + w * 0.66; if (sx + w * 0.15 < W) { hfill(sx - w * 0.15, y - w * 0.92, w * 0.3, w * 0.93, w * 0.02, "#f4f7ff", "#c9d3ea", "#8d99bd"); for (int i = 1; i < 6; i++) line("rgba(70,80,130,.22)", w * 0.012, sx - w * 0.15, y - w * 0.92 + i * w * 0.155, sx + w * 0.15, y - w * 0.92 + i * w * 0.155); ball(sx, y - w * 0.92, w * 0.165, w * 0.15, "#ffb09c", "#ee5a50", "#a52f45"); hfill(sx - w * 0.175, y - w * 0.93, w * 0.35, w * 0.05, w * 0.02, "#ffffff", "#e8ecf8", "#a9b3d3"); }
            // walls of boards
            void wall() { ctx.beginPath(); ctx.moveTo(x - w * 0.5, y); ctx.lineTo(x - w * 0.5, y - w * 0.66); ctx.lineTo(x - w * 0.37, y - w * 0.96); ctx.lineTo(x, y - w * 1.14); ctx.lineTo(x + w * 0.37, y - w * 0.96); ctx.lineTo(x + w * 0.5, y - w * 0.66); ctx.lineTo(x + w * 0.5, y); ctx.closePath(); }
            wall(); ctx.fillStyle = lin(x - w * 0.5, y - w, x + w * 0.5, y, "#ff8d78", "#ee4f47", "#bb2f42"); ctx.fill(); ctx.save(); wall(); ctx.clip(); for (int i = 1; i < 10; i++) { double u = x - w * 0.5 + i * w * 0.1; line("rgba(110,10,40,.22)", w * 0.012, u, y, u, y - w * 1.2); line("rgba(255,255,255,.14)", w * 0.008, u + w * 0.012, y, u + w * 0.012, y - w * 1.2); }
            ctx.beginPath(); ctx.moveTo(x - w * 0.62, y - w * 0.6); ctx.lineTo(x - w * 0.4, y - w * 0.98); ctx.lineTo(x, y - w * 1.16); ctx.lineTo(x + w * 0.4, y - w * 0.98); ctx.lineTo(x + w * 0.62, y - w * 0.6); ctx.lineWidth = w * 0.17; ctx.strokeStyle = "rgba(110,10,40,.18)"; ctx.stroke(); ctx.restore();
            // roof with a white edge
            foreach (var (lw, c, o) in new[] { (0.13, "#7f2440", 0.02), (0.11, "#c23a4c", 0.0), (0.045, "#ff8f80", -0.03) }) { ctx.beginPath(); ctx.moveTo(x - w * 0.59, y - w * (0.6 - o)); ctx.lineTo(x - w * 0.41, y - w * (1.0 - o)); ctx.lineTo(x, y - w * (1.19 - o)); ctx.lineTo(x + w * 0.41, y - w * (1.0 - o)); ctx.lineTo(x + w * 0.59, y - w * (0.6 - o)); ctx.lineWidth = w * lw; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.strokeStyle = c; ctx.stroke(); }
            // loft window and doors
            flat(x, y - w * 0.8, w * 0.115, w * 0.115, "#fff8ec"); ball(x, y - w * 0.8, w * 0.085, w * 0.085, "#8a5a48", "#6b3a3a", "#45203a"); line("#fff8ec", w * 0.022, x - w * 0.085, y - w * 0.8, x + w * 0.085, y - w * 0.8); line("#fff8ec", w * 0.022, x, y - w * 0.885, x, y - w * 0.715);
            box(x - w * 0.27, y - w * 0.52, w * 0.54, w * 0.53, w * 0.03, "#fff8ec"); foreach (var sd in new[] { -1, 1 }) { double cx = x + sd * w * 0.122; hfill(cx - w * 0.105, y - w * 0.485, w * 0.21, w * 0.485, w * 0.01, "#f4695c", "#cf3d46"); line("#fff3e2", w * 0.03, cx - w * 0.09, y - w * 0.47, cx + w * 0.09, y - w * 0.015); line("#fff3e2", w * 0.03, cx + w * 0.09, y - w * 0.47, cx - w * 0.09, y - w * 0.015); }
        }
        static void hayRoll(double x, double y, double r)
        {
            glow(x, y + r * 0.9, r * 1.35, r * 0.25, "15,70,30", 0.45); ball(x + r * 0.22, y, r * 0.98, r, "#ffe48a", "#e0a93c", "#a56e22"); ball(x - r * 0.1, y, r * 0.92, r * 0.96, "#fff0ac", "#f6cd5c", "#cf9433");
            ctx.beginPath(); for (int i = 0; i <= 60; i++) { double q = i / 60.0, a = q * TAU * 3; double px = x - r * 0.1 + Math.cos(a) * r * 0.78 * q, py = y + Math.sin(a) * r * 0.8 * q; if (i == 0) ctx.moveTo(px, py); else ctx.lineTo(px, py); } ctx.lineWidth = r * 0.07; ctx.lineCap = "round"; ctx.strokeStyle = "rgba(165,105,25,.55)"; ctx.stroke();
        }
        static void fence(double x0, double x1, double y, double h)
        {
            double gap = h * 0.98, w = h * 0.34; for (double x = x0; x < x1; x += gap) glow(x + w * 0.7, y, w * 1.1, h * 0.07, "15,70,30", 0.4);
            foreach (var v in new[] { 0.72, 0.36 }) { box(x0 - 5, y - h * v + h * 0.035, x1 - x0 + 10, h * 0.15, h * 0.05, "rgba(40,80,90,.22)"); vbox(x0 - 5, y - h * v, x1 - x0 + 10, h * 0.15, h * 0.05, "#ffffff", "#f2f5fb", "#c2cde2"); }
            for (double x = x0; x < x1; x += gap) { ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(x, y - h * 0.84); ctx.quadraticCurveTo(x, y - h * 1.04, x + w / 2, y - h * 1.06); ctx.quadraticCurveTo(x + w, y - h * 1.04, x + w, y - h * 0.84); ctx.lineTo(x + w, y); ctx.closePath(); ctx.fillStyle = lin(x, 0, x + w, 0, "#ffffff", "#ffffff", "#c6d1e6"); ctx.fill(); foreach (var v in new[] { 0.645, 0.285 }) flat(x + w * 0.5, y - h * v, h * 0.022, h * 0.022, "#aab6d0"); }
        }
        static void pond(double x, double y, double rx, double ry, string rim, string rimDark)
        {
            flat(x, y + ry * 0.12, rx * 1.12, ry * 1.2, rimDark); flat(x, y, rx * 1.1, ry * 1.16, rim); ctx.beginPath(); ctx.ellipse(x, y, rx, ry, 0, 0, TAU); ctx.fillStyle = lin(0, y - ry, 0, y + ry, "#3f9fdc", "#66c6f2", "#b8ecff"); ctx.fill();
            foreach (var (u, v, w) in new[] { (-0.35, -0.2, 0.3), (0.3, 0.25, 0.24), (-0.1, 0.5, 0.18) }) flat(x + u * rx, y + v * ry, w * rx, ry * 0.07, "rgba(255,255,255,.75)");
        }

        // ---------- the vegetable garden ----------
        static void shed(double x, double y, double w)
        {
            glow(x + w * 0.05, y, w * 0.75, w * 0.1, "15,70,30", 0.5); shape(lin(x - w * 0.5, 0, x + w * 0.5, 0, "#8fdcff", "#45b4f0", "#2580c8"), x - w * 0.47, y, x - w * 0.47, y - w * 0.74, x, y - w * 1.12, x + w * 0.47, y - w * 0.74, x + w * 0.47, y);
            for (int i = 1; i < 8; i++) { double u = -0.47 + i * 0.1175, top = 1.12 - Math.abs(u) * 0.81; line("rgba(15,70,140,.24)", w * 0.012, x + u * w, y, x + u * w, y - w * top); line("rgba(255,255,255,.2)", w * 0.009, x + u * w + w * 0.013, y, x + u * w + w * 0.013, y - w * top); }
            foreach (var (lw, c, o) in new[] { (0.13, "rgba(20,50,110,.28)", -0.06), (0.135, "#a52a45", 0.0), (0.115, "#ee5450", 0.012), (0.04, "#ffa08e", 0.045) }) { ctx.beginPath(); ctx.moveTo(x - w * 0.58, y - w * (0.7 + o)); ctx.lineTo(x, y - w * (1.17 + o)); ctx.lineTo(x + w * 0.58, y - w * (0.7 + o)); ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.lineWidth = w * lw; ctx.strokeStyle = c; ctx.stroke(); }
            flat(x, y - w * 0.83, w * 0.115, w * 0.115, "#fffaf0"); ball(x, y - w * 0.83, w * 0.085, w * 0.085, "#fffbd8", "#ffdf7a", "#f0ac3c"); line("#fffaf0", w * 0.02, x - w * 0.085, y - w * 0.83, x + w * 0.085, y - w * 0.83); line("#fffaf0", w * 0.02, x, y - w * 0.915, x, y - w * 0.745);
            box(x - w * 0.2, y - w * 0.58, w * 0.4, w * 0.58, w * 0.06, "#fffaf0"); hfill(x - w * 0.165, y - w * 0.545, w * 0.33, w * 0.545, w * 0.035, "#ffd59a", "#eaa862", "#b97238"); foreach (var u in new[] { -0.055, 0.055 }) line("rgba(120,60,20,.3)", w * 0.012, x + u * w, y - w * 0.53, x + u * w, y - w * 0.01); ball(x + w * 0.11, y - w * 0.27, w * 0.022, w * 0.022, "#fffbd0", "#ffd23f", "#c98a1c");
            foreach (var sd in new[] { -1, 1 }) { double px = x + sd * w * 0.34; hfill(px - w * 0.075, y - w * 0.12, w * 0.15, w * 0.14, w * 0.03, "#ffb48c", "#e97c4e", "#aa4a34"); ball(px, y - w * 0.15, w * 0.1, w * 0.07, "#c8f06a", "#5cbf48", "#2a8840"); foreach (var (u, v, c) in new[] { (-0.05, -0.17, "#ff8fc4"), (0.045, -0.18, "#ffd23f"), (0.0, -0.22, "#ffffff") }) flower(px + u * w, y + v * w, w * 0.02, c); }
        }
        /// <summary>The backdrop of Záhradka; st = the line where the bed begins.</summary>
        public static void vegetableGarden(double st)
        {
            double k = Math.min(W, H); bool land = W > H; ctx.fillStyle = lin(0, 0, 0, st + 4, "#2f9df5", "#86d3ff", "#eafaf0"); ctx.fillRect(0, 0, W, st + 4); glow(W * 0.82, TOP + k * 0.085, k * 0.6, k * 0.45, "255,250,205", 0.55); cloud(W * 0.36, H * 0.14, k * 0.06); cloud(W * 0.6, H * 0.23, k * 0.045);
            hill(st - k * 0.15, k * 0.035, 1.2, 0.4, "#a5e2d0", "#8fd8b4"); hill(st - k * 0.09, k * 0.022, 1.7, 2.4, "#a4e487", "#7fd06a"); for (int i = 0; i < 7; i++) tree(W * (0.05 + i * 0.155), st - k * 0.05 + (i % 2) * k * 0.012, k * (0.085 + (i * 5 % 3) * 0.014), i % 2 == 0 ? "#4cc04f" : "#74cf5c"); hill(st - k * 0.035, k * 0.008, 1.5, 1.2, "#a8e657", "#6fcb45");
            double hx = W * 0.12, w = k * 0.25; fence(land ? hx + w * 0.4 : k * 0.02, W, st - k * 0.004, k * 0.095); if (land) shed(hx, st + 2, w);
            for (int i = 0; i < 12; i++) { double x = W * ((land ? 0.27 : 0.04) + i * (land ? 0.062 : 0.085)), z = k * (0.04 + (i * 5 % 3) * 0.008); if (i % 3 == 2) tuft(x, st + 2, z * 0.8); else bloom(x, st + 2, z * 1.3, new[] { "#ff8fc4", "#ffffff", "#b48bff", "#ffc21a" }[i % 4]); }
            // the bed between two boards, grass in front
            ctx.fillStyle = lin(0, st, 0, H, "#8fdf4a", "#43b040"); ctx.fillRect(0, st, W, H - st); double bt = st + 12, bb = Math.min(H - 20, st + k * 0.26 + 60);
            glow(W / 2, bb + 4, W * 0.75, k * 0.03, "15,70,30", 0.5); ctx.fillStyle = lin(0, bt, 0, bb, "#7d4a2a", "#b0703f", "#9a5c33", "#75401f"); ctx.fillRect(0, bt, W, bb - bt);
            for (int i = 0; i < 12; i++) glow((i * 0.237 + 0.07) % 1 * W, bt + (0.2 + (i * 0.381 % 1) * 0.65) * (bb - bt), k * 0.16, k * 0.03, i % 2 == 0 ? "255,200,140" : "50,20,5", i % 2 == 0 ? 0.22 : 0.25);
            for (int i = 0; i < 60; i++) { double x = (i * 0.6180339 + 0.1) % 1 * W, y = bt + 16 + (i * 0.7548777 % 1) * Math.max(1, bb - bt - 32), r = k * (0.004 + (i % 4) * 0.0018); flat(x, y + r * 0.35, r * 1.4, r, "rgba(50,20,5,.3)"); flat(x, y, r * 1.3, r * 0.9, i % 5 == 0 ? "#c9a184" : "#a5663b"); }
            foreach (double y in new[] { bt, bb }) { double h = k * 0.026; ctx.fillStyle = lin(0, y + h * 0.3, 0, y + h, "rgba(50,20,5,.4)", "rgba(50,20,5,0)"); ctx.fillRect(0, y + h * 0.3, W, h * 0.7); vbox(-20, y - h / 2, W + 40, h, h * 0.3, "#f5c78c", "#d79a5c", "#a4683a"); for (double x = k * 0.3; x < W; x += k * 0.42) { line("rgba(90,45,15,.45)", 2, x, y - h * 0.42, x, y + h * 0.42); foreach (var sd in new[] { -1, 1 }) flat(x + sd * h * 0.35, y, h * 0.1, h * 0.1, "#8a5430"); } }
            for (int i = 0; i < 26; i++) { double x = (i * 0.6180339 + 0.06) % 1 * W, y = bb + k * 0.045 + (i * 0.7548777 + 0.3) % 1 * Math.max(1, H - bb - k * 0.05); if (i % 3 == 0) bloom(x, y, k * 0.045, new[] { "#ffffff", "#ffc21a", "#ff8fc4" }[i / 3 % 3]); else tuft(x, y, k * 0.03); }
        }

        // ---------- where the animals live ----------
        public static void habitat(string h, double hz)
        {
            double k = Math.min(W, H), gh = H - hz, px = W * 0.5;
            if (h == "water") { sea(k); return; }
            void sky(params string[] c) { ctx.fillStyle = lin(0, 0, 0, hz + 4, c); ctx.fillRect(0, 0, W, hz + 4); glow(W * (W > H ? 0.34 : 0.55), TOP + k * 0.05, k * 0.7, k * 0.5, h == "zoo" ? "255,245,190" : "255,250,205", 0.55); }
            if (h == "farm") sky("#2f9df5", "#86d3ff", "#eafaf0"); else if (h == "forest") sky("#3cbfe0", "#9fe8ea", "#e9fde0"); else sky("#ff8f55", "#ffc27a", "#fff0bd");
            cloud(W * 0.42, Math.max(40, hz * 0.3), k * 0.055, h == "zoo" ? "#fff6e6" : "#ffffff"); cloud(W * 0.68, Math.max(60, hz * 0.45), k * 0.045, h == "zoo" ? "#fff6e6" : "#ffffff");
            if (h == "farm")
            {
                hill(hz - k * 0.085, k * 0.04, 1.4, 3.2, "#a5e2d0", "#8fd8b4"); hill(hz - k * 0.05, k * 0.03, 1.2, 0.4, "#a4e487", "#7fd06a"); for (int i = 0; i < 6; i++) tree(W * (0.03 + i * 0.12), hz - k * 0.005 + (i % 2) * k * 0.012, k * (0.05 + (i * 5 % 3) * 0.012), i % 2 == 0 ? "#4cc04f" : "#74cf5c"); hill(hz - k * 0.005, k * 0.014, 1.7, 2.2, "#a8e657", "#6fcb45");
                double bx = W * 0.8, w = k * 0.26; hayRoll(bx - w * 1.12, hz - k * 0.008, w * 0.19); hayRoll(bx - w * 0.78, hz + k * 0.004, w * 0.22); barn(bx, hz + k * 0.02, w);
                hill(hz + k * 0.03, k * 0.004, 1, 0.5, "#97e24e", "#3ba83f"); fence(k * 0.02, W, hz + k * 0.055, k * 0.105); pond(px, hz + gh * 0.88, k * 0.2, k * 0.03, "#7cc94a", "#3c8f3c");
            }
            else if (h == "forest")
            {
                for (int i = 0; i < 12; i++) pine(W * (i + 0.3) / 11.5, hz + 4, k * (0.13 + (i * 7 % 4) * 0.018), false, "#9fe3c4"); for (int i = 0; i < 9; i++) glow(W * (i + 0.5) / 9, hz, W * 0.12, k * 0.09, "235,255,225", 0.4);
                for (int i = 0; i < 8; i++) pine(W * (i + 0.6) / 7.6, hz + k * 0.03, k * (0.16 + (i * 5 % 3) * 0.03), false, i % 2 == 0 ? "#22a56b" : "#4bc277");
                hill(hz + k * 0.025, k * 0.006, 1.2, 0.4, "#7edb55", "#2c9446"); for (int i = 0; i < 9; i++) glow((i * 0.237 + 0.08) % 1 * W, hz + gh * (0.25 + (i * 0.381 % 1) * 0.7), k * 0.2, k * 0.035, i % 2 == 0 ? "235,255,140" : "10,80,50", i % 2 == 0 ? 0.35 : 0.22);
                double lx = px, ly = hz + gh * 0.84; glow(lx, ly + k * 0.04, k * 0.23, k * 0.03, "10,60,30", 0.5); vbox(lx - k * 0.17, ly - k * 0.038, k * 0.33, k * 0.078, k * 0.038, "#c98d5c", "#95603a", "#5e3826"); foreach (var (u, v) in new[] { (-0.12, -0.012), (-0.03, 0.012), (0.05, -0.014) }) line("rgba(70,35,20,.45)", k * 0.004, lx + u * k, ly + v * k, lx + (u + 0.05) * k, ly + v * k);
                ball(lx + k * 0.15, ly, k * 0.032, k * 0.041, "#fff0cf", "#eac795", "#bd8a58"); ctx.lineWidth = k * 0.003; ctx.strokeStyle = "#a9743f"; foreach (var q in new[] { 0.65, 0.32 }) { ctx.beginPath(); ctx.ellipse(lx + k * 0.15, ly, k * 0.032 * q, k * 0.041 * q, 0, 0, TAU); ctx.stroke(); }
                mushroom(lx - k * 0.2, ly + k * 0.05, k * 0.075); mushroom(lx - k * 0.262, ly + k * 0.055, k * 0.05); bush(W * 0.02, hz + gh * 0.25, k * 0.07); bush(W * 0.98, hz + gh * 0.3, k * 0.08);
            }
            else
            {
                hill(hz - k * 0.09, k * 0.035, 1.3, 3.4, "#ffcf8a", "#ffc46e"); hill(hz - k * 0.05, k * 0.03, 1.1, 0.6, "#ffc760", "#f8b24c"); acaciaTree(W * 0.62, hz - k * 0.015, k * 0.12); acaciaTree(W * 0.3, hz - k * 0.03, k * 0.09);
                hill(hz + k * 0.01, k * 0.012, 1.5, 2.4, "#ffd46e", "#eda33a"); acaciaTree(W * 0.84, hz + k * 0.04, k * 0.26); acaciaTree(W * 0.05, hz + k * 0.04, k * 0.2);
                for (int i = 0; i < 9; i++) glow((i * 0.237 + 0.08) % 1 * W, hz + gh * (0.25 + (i * 0.381 % 1) * 0.7), k * 0.22, k * 0.035, i % 2 == 0 ? "255,250,190" : "190,100,20", i % 2 == 0 ? 0.45 : 0.18);
                double py = hz + gh * 0.86; pond(px, py, k * 0.21, k * 0.032, "#eebb5c", "#b8792c"); stone(W * 0.27, py + k * 0.03, k * 0.045, k * 0.032, "#bfa88e"); stone(W * 0.31, py + k * 0.045, k * 0.03, k * 0.021, "#d3c0a4");
            }
            for (int i = 0; i < 30; i++) { double x = (i * 137 + 31) % W, y = hz + k * 0.08 + (i * 67) % Math.max(1, gh - k * 0.1), s = 0.7 + 0.6 * (y - hz) / Math.max(1, gh); if (h == "zoo") { if (i % 2 == 0) dryTuft(x, y, k * 0.032 * s); } else if (i % 3 != 0) tuft(x, y, k * 0.032 * s); else bloom(x, y, k * 0.05 * s, new[] { "#ffffff", "#ff8fc4", "#ffc21a", "#b48bff" }[i / 3 % 4]); }
        }
        static void sea(double k)
        {
            vfill(0, 0, W, H, "#5fe3f5", "#1668cf"); glow(W * 0.4, 0, W * 0.6, H * 0.55, "235,255,255", 0.5);
            for (int i = 0; i < 6; i++) { double x = W * (0.02 + i * 0.2), w = W * (0.05 + (i % 3) * 0.02); ctx.beginPath(); ctx.moveTo(x, 0); ctx.lineTo(x + w, 0); ctx.lineTo(x + w - W * 0.05, H * 0.85); ctx.lineTo(x - W * 0.14, H * 0.85); ctx.closePath(); ctx.fillStyle = lin(0, 0, 0, H * 0.85, "rgba(255,255,255,.26)", "rgba(255,255,255,0)"); ctx.fill(); }
            hill(H * 0.6, H * 0.045, 1.4, 0.6, "#46aef2", "#2f8fe2"); hill(H * 0.73, H * 0.035, 1.1, 2.6, "#2f8fe4", "#1f74cc"); stone(W * 0.2, H * 0.84, k * 0.1, k * 0.07, "#6f8fd0"); stone(W * 0.77, H * 0.83, k * 0.13, k * 0.09, "#6a86cc"); stone(W * 0.7, H * 0.86, k * 0.07, k * 0.05, "#86a4dc");
            hill(H * 0.86, H * 0.015, 1.6, 1, "#ffe7a0", "#eeb04c"); for (int i = 0; i < 7; i++) glow((i * 0.281 + 0.1) % 1 * W, H * (0.9 + (i % 3) * 0.035), k * 0.17, k * 0.018, i % 2 == 0 ? "255,255,220" : "170,95,20", i % 2 == 0 ? 0.6 : 0.25);
            foreach (var (u, c, z) in new[] { (0.06, "#ff6f91", 1.0), (0.93, "#ff9a3d", 1.15), (0.52, "#b98bff", 0.7) })
            {
                double x = u * W, y = H * 0.888, z1 = z * k * 0.13; glow(x, y, z1 * 0.8, z1 * 0.13, "120,60,20", 0.45); string l = mix(c, "#ffffff", 0.5), d = mix(c, "#6a1f78", 0.4);
                foreach (var (a, r) in new[] { (-0.75, 0.75), (0.65, 0.8), (-0.3, 1.0), (0.2, 1.1) }) { double ex = x + Math.sin(a) * z1 * r, ey = y - Math.cos(a) * z1 * r; line(d, z1 * 0.23, x, y, ex, ey); line(c, z1 * 0.17, x - z1 * 0.015, y, ex - z1 * 0.015, ey); line(l, z1 * 0.05, x - z1 * 0.04, y - z1 * 0.1, ex - z1 * 0.045, ey); ball(ex, ey, z1 * 0.13, z1 * 0.12, l, c, d); }
            }
            for (int i = 0; i < 6; i++) { double x = (i * 211 + 90) % W, y = H * 0.935 + (i % 2) * k * 0.02, r = k * 0.022; glow(x, y + r * 0.4, r * 1.4, r * 0.4, "150,80,20", 0.4); if (i % 2 == 0) { string c = i % 4 == 0 ? "#ffb3c0" : "#d9b8ff"; ctx.beginPath(); ctx.moveTo(x, y + r * 0.45); ctx.arc(x, y, r, Math.PI * 0.95, Math.PI * 2.05); ctx.closePath(); ctx.fillStyle = lin(x - r, 0, x + r, 0, "#ffffff", c, mix(c, "#a03c8c", 0.3)); ctx.fill(); for (int j = -1; j <= 1; j++) line("rgba(150,60,120,.35)", r * 0.1, x, y + r * 0.25, x + j * r * 0.5, y - r * 0.72 + Math.abs(j) * r * 0.12); } else ball(x, y, r * 0.8, r * 0.5, "#ffffff", "#f3ead8", "#c9ab84"); }
            double qx = W * 0.3, qy = H * 0.93, q = k * 0.03; glow(qx, qy + q * 0.6, q * 1.3, q * 0.4, "150,80,20", 0.45); starPath(qx, qy, q); ctx.lineJoin = "round"; ctx.lineWidth = q * 0.4; ctx.fillStyle = ctx.strokeStyle = lin(qx - q, qy - q, qx + q, qy + q, "#ffc08a", "#ff8148", "#d84f3c"); ctx.fill(); ctx.stroke();
        }

        // ---------- winter ----------
        static void mountain(double x, double y, double w, double h)
        {
            shape(lin(x - w, y, x, y - h, "#dcebfa", "#aecbeb"), x - w, y, x, y - h, x + w * 0.16, y - h * 0.55, x - w * 0.04, y - h * 0.3, x + w * 0.1, y); shape(lin(x, y - h, x + w, y, "#8fb3de", "#bcd5ef"), x, y - h, x + w, y, x + w * 0.1, y, x - w * 0.04, y - h * 0.3, x + w * 0.16, y - h * 0.55);
            shape(lin(x - w * 0.3, 0, x + w * 0.1, 0, "#ffffff", "#ffffff"), x, y - h * 1.01, x - w * 0.32, y - h * 0.68, x - w * 0.2, y - h * 0.7, x - w * 0.12, y - h * 0.6, x - w * 0.02, y - h * 0.68, x + w * 0.09, y - h * 0.74); shape("#d3e5f8", x, y - h * 1.01, x + w * 0.09, y - h * 0.74, x + w * 0.14, y - h * 0.62, x + w * 0.22, y - h * 0.7, x + w * 0.32, y - h * 0.68);
        }
        /// <summary>A snowy evening-blue landscape with a cottage; gy = where the snow in front begins.</summary>
        public static void winter(double gy)
        {
            double k = Math.min(W, H); ctx.fillStyle = lin(0, 0, 0, gy + 20, "#3a86e4", "#8cc4f8", "#f1f3ff"); ctx.fillRect(0, 0, W, gy + 20); glow(W * 0.55, gy - k * 0.05, W * 0.55, k * 0.4, "255,225,225", 0.55);
            cloud(W * 0.35, H * 0.13, k * 0.06, "#f7fbff"); cloud(W * 0.7, H * 0.2, k * 0.05, "#f7fbff"); mountain(W * 0.47, gy, W * 0.2, k * 0.3); mountain(W * 0.2, gy, W * 0.2, k * 0.42); mountain(W * 0.74, gy, W * 0.23, k * 0.48);
            hill(gy - k * 0.09, k * 0.03, 1.3, 0.8, "#d3e5f7", "#b9d4f0"); for (int i = 0; i < 10; i++) pine(W * (i + 0.2) / 9.5, gy - k * 0.07 + (i % 3) * k * 0.01, k * (0.06 + (i * 3 % 4) * 0.01), true, "#6fb9b4");
            for (int i = 0; i < 7; i++) pine(W * (i + 0.4) / 6.8, gy - k * 0.03 + (i % 2) * k * 0.02, k * (0.12 + (i * 3 % 4) * 0.022), true, i % 2 == 0 ? "#2fae7a" : "#249a74");
            hill(gy, k * 0.014, 1.2, 0.3, "#f4f9ff", "#c5dcf4");
            // the log cottage; smoke comes out of its chimney
            double hx = W * (W > H ? 0.17 : 0.16), w = k * 0.21, y = gy + k * 0.045; glow(hx, y, w * 0.95, w * 0.14, "70,110,170", 0.5);
            hfill(hx + w * 0.2, y - w * 1.15, w * 0.15, w * 0.42, w * 0.015, "#e0907a", "#b35d52", "#7e3b46"); hfill(hx + w * 0.175, y - w * 1.19, w * 0.2, w * 0.075, w * 0.035, "#ffffff", "#ffffff", "#bcd3ee");
            shape(lin(hx - w * 0.4, 0, hx + w * 0.4, 0, "#c98a58", "#8a5233"), hx - w * 0.5, y - w * 0.56, hx, y - w * 1.08, hx + w * 0.5, y - w * 0.56);
            for (int i = 0; i < 5; i++) { vbox(hx - w * 0.53, y - w * 0.6 + i * w * 0.122, w * 1.06, w * 0.126, w * 0.05, "#e3a873", "#b87848", "#7d4a30"); foreach (var sd in new[] { -1, 1 }) ball(hx + sd * w * 0.5, y - w * 0.537 + i * w * 0.122, w * 0.045, w * 0.055, "#fbe0b4", "#e2b27c", "#a87446"); }
            box(hx + w * 0.045, y - w * 0.44, w * 0.25, w * 0.45, w * 0.06, "#fff3e0"); hfill(hx + w * 0.07, y - w * 0.41, w * 0.2, w * 0.42, w * 0.045, "#e2604f", "#b03a44"); ctx.lineWidth = w * 0.035; ctx.strokeStyle = "#3c9a5a"; ctx.beginPath(); ctx.arc(hx + w * 0.17, y - w * 0.27, w * 0.05, 0, TAU); ctx.stroke(); flat(hx + w * 0.17, y - w * 0.215, w * 0.02, w * 0.016, "#ffd23f");
            glow(hx - w * 0.23, y - w * 0.3, w * 0.34, w * 0.3, "255,225,120", 0.7); box(hx - w * 0.38, y - w * 0.42, w * 0.3, w * 0.25, w * 0.04, "#fff3e0"); vbox(hx - w * 0.355, y - w * 0.395, w * 0.25, w * 0.2, w * 0.025, "#fff6b8", "#ffc94a"); line("#fff3e0", w * 0.022, hx - w * 0.23, y - w * 0.4, hx - w * 0.23, y - w * 0.19); line("#fff3e0", w * 0.022, hx - w * 0.355, y - w * 0.295, hx - w * 0.105, y - w * 0.295); ball(hx - w * 0.23, y - w * 0.165, w * 0.17, w * 0.028, "#ffffff", "#ffffff", "#c4dcf5");
            void roof(double d) { ctx.beginPath(); ctx.moveTo(hx, y - w * 1.24 + d); ctx.quadraticCurveTo(hx + w * 0.08, y - w * 1.22 + d, hx + w * 0.7, y - w * 0.6 + d); ctx.quadraticCurveTo(hx + w * 0.74, y - w * 0.47 + d, hx + w * 0.58, y - w * 0.52 + d); ctx.quadraticCurveTo(hx + w * 0.5, y - w * 0.42 + d, hx + w * 0.42, y - w * 0.62 + d); ctx.quadraticCurveTo(hx + w * 0.26, y - w * 0.66 + d, hx, y - w * 0.97 + d); ctx.quadraticCurveTo(hx - w * 0.26, y - w * 0.66 + d, hx - w * 0.42, y - w * 0.62 + d); ctx.quadraticCurveTo(hx - w * 0.5, y - w * 0.42 + d, hx - w * 0.58, y - w * 0.52 + d); ctx.quadraticCurveTo(hx - w * 0.74, y - w * 0.47 + d, hx - w * 0.7, y - w * 0.6 + d); ctx.quadraticCurveTo(hx - w * 0.08, y - w * 1.22 + d, hx, y - w * 1.24 + d); ctx.closePath(); }
            roof(w * 0.05); ctx.fillStyle = "rgba(60,40,90,.28)"; ctx.fill(); roof(0); ctx.fillStyle = lin(hx - w * 0.6, y - w * 1.1, hx + w * 0.7, y - w * 0.5, "#ffffff", "#ffffff", "#b4cfee"); ctx.fill();
            // drifts, shadows and sparkles in the snow
            for (int i = 0; i < 10; i++) { double x = (i * 0.237 + 0.07) % 1 * W, yy = gy + k * 0.08 + (i * 0.381 % 1) * (H - gy - k * 0.08); glow(x, yy, k * 0.24, k * 0.035, i % 2 == 0 ? "255,255,255" : "90,140,210", i % 2 == 0 ? 0.8 : 0.22); }
            for (int i = 0; i < 26; i++) { double x = (i * 0.6180339 + 0.13) % 1 * W, yy = gy + k * 0.06 + (i * 0.7548777 % 1) * (H - gy - k * 0.08), r = k * (0.004 + (i % 3) * 0.0015); foreach (var a in new[] { 0.0, Math.PI / 2 }) flat(x, yy, r * 1.7, r * 0.32, "#ffffff", a); flat(x, yy, r * 0.5, r * 0.5, "#ffffff"); }
        }

        // ---------- hiding places of Kuk! ----------
        /// <summary>0 = a bush, 1 = a present, 2 = a tree stump, 3 = a haystack. The middle is (0, 0), the ground is at r.</summary>
        public static void hideout(int kind, double r) => stamp("hide" + kind, r * 1.75, r * 1.35, r * 1.35, () => paintHideout(kind, r));
        static void paintHideout(int kind, double r)
        {
            glow(r * 0.05, r * 1.0, r * 1.65, r * 0.26, "15,70,30", 0.55);
            if (kind == 0)
            {
                string c = "#49b84f", l = leafLight(c), d = leafDark(c);
                foreach (var (u, v, q) in new[] { (-0.95, 0.42, 0.55), (0.95, 0.42, 0.55), (-0.45, -0.32, 0.62), (0.45, -0.3, 0.62), (0.0, -0.55, 0.62), (-0.72, 0.1, 0.62), (0.72, 0.1, 0.62), (-0.36, 0.42, 0.6), (0.4, 0.44, 0.58), (0.02, 0.05, 0.68) }) ball(u * r, v * r, q * r, q * r * 0.96, l, c, mix(c, d, 0.75));
                foreach (var (u, v, a) in new[] { (-0.7, -0.6, -0.6), (-0.15, -0.95, -0.4), (0.3, -0.65, -0.4), (-1.05, -0.12, -0.7), (-0.25, -0.3, -0.5), (0.55, -0.25, -0.4), (-0.55, 0.12, -0.6), (0.2, 0.15, -0.4), (0.95, 0.12, -0.3) }) flat(u * r, v * r, r * 0.09, r * 0.045, mix(l, "#ffffff", 0.3), a);
                foreach (var (u, v, c2) in new[] { (-0.62, 0.02, "#ff8fc4"), (0.52, -0.42, "#ffc21a"), (0.2, 0.42, "#ffffff"), (-0.1, -0.72, "#ff8fc4"), (0.98, 0.42, "#b48bff"), (-0.95, 0.5, "#ffc21a"), (-0.3, 0.62, "#ff7f7f") }) flower(u * r, v * r, r * 0.07, c2);
            }
            else if (kind == 1)
            {
                hfill(-r * 1.05, -r * 0.4, r * 2.1, r * 1.42, r * 0.09, "#a9c0ff", "#7c96ff", "#4f5fd6"); ctx.save(); rrect(ctx, -r * 1.05, -r * 0.4, r * 2.1, r * 1.42, r * 0.09); ctx.clip();
                for (int i = 0; i < 7; i++) for (int j = 0; j < 5; j++) flat((-0.96 + i * 0.32) * r, (-0.1 + j * 0.27 + (i % 2) * 0.13) * r, r * 0.055, r * 0.055, "rgba(255,255,255,.55)"); ctx.fillStyle = lin(0, -r * 0.28, 0, r * 0.05, "rgba(30,20,110,.4)", "rgba(30,20,110,0)"); ctx.fillRect(-r * 1.05, -r * 0.28, r * 2.1, r * 0.33); ctx.restore();
                hfill(-r * 0.19, -r * 0.35, r * 0.38, r * 1.37, 0, "#ffa9c8", "#ff6fa0", "#d93f7c"); hfill(-r * 1.18, -r * 0.64, r * 2.36, r * 0.4, r * 0.1, "#cbd8ff", "#94abff", "#6374e4"); box(-r * 1.1, -r * 0.61, r * 2.2, r * 0.05, r * 0.025, "rgba(255,255,255,.5)"); hfill(-r * 0.21, -r * 0.64, r * 0.42, r * 0.4, 0, "#ffb9d2", "#ff7cab", "#e04a86");
                // the bow
                foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(0, -r * 0.42); ctx.quadraticCurveTo(sd * r * 0.2, -r * 0.1, sd * r * 0.42, r * 0.02); ctx.lineTo(sd * r * 0.4, -r * 0.13); ctx.lineTo(sd * r * 0.52, -r * 0.12); ctx.quadraticCurveTo(sd * r * 0.3, -r * 0.3, 0, -r * 0.42); ctx.closePath(); ctx.fillStyle = "#e04a86"; ctx.fill(); }
                foreach (var sd in new[] { -1, 1 }) { ball(sd * r * 0.31, -r * 0.5, r * 0.3, r * 0.17, "#ffd0e0", "#ff7cab", "#d13a78", sd * -0.3); flat(sd * r * 0.33, -r * 0.48, r * 0.14, r * 0.065, "#c93473", sd * -0.3); } ball(0, -r * 0.45, r * 0.125, r * 0.125, "#ffdbe8", "#ff86b0", "#d13a78");
            }
            else if (kind == 2)
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.94, -r * 0.45); ctx.bezierCurveTo(-r * 0.84, r * 0.3, -r * 0.95, r * 0.75, -r * 1.36, r * 1.0); ctx.quadraticCurveTo(-r * 0.95, r * 0.96, -r * 0.7, r * 1.06); ctx.quadraticCurveTo(-r * 0.35, r * 0.92, 0, r * 1.06); ctx.quadraticCurveTo(r * 0.4, r * 0.92, r * 0.72, r * 1.06); ctx.quadraticCurveTo(r * 0.98, r * 0.96, r * 1.36, r * 1.0); ctx.bezierCurveTo(r * 0.95, r * 0.75, r * 0.84, r * 0.3, r * 0.94, -r * 0.45); ctx.closePath(); ctx.fillStyle = lin(-r * 1.1, 0, r * 1.1, 0, "#dba06a", "#b57a4a", "#6b3f29"); ctx.fill();
                foreach (var u in new[] { -0.66, -0.4, -0.12, 0.18, 0.46, 0.7 }) { ctx.beginPath(); ctx.moveTo(u * r, -r * 0.12); ctx.quadraticCurveTo(u * r * 0.97, r * 0.4, u * r * 1.28, r * 0.88); ctx.lineCap = "round"; ctx.lineWidth = r * 0.045; ctx.strokeStyle = "rgba(80,38,20,.45)"; ctx.stroke(); ctx.beginPath(); ctx.moveTo((u + 0.035) * r, -r * 0.08); ctx.quadraticCurveTo((u + 0.03) * r * 0.97, r * 0.4, u * r * 1.28 + r * 0.04, r * 0.84); ctx.lineWidth = r * 0.018; ctx.strokeStyle = "rgba(255,220,170,.35)"; ctx.stroke(); }
                ball(r * 0.33, r * 0.32, r * 0.12, r * 0.16, "#7a4a30", "#5c3423", "#3f2019"); flat(0, -r * 0.4, r * 0.97, r * 0.25, "#7d4c30"); ball(0, -r * 0.46, r * 0.95, r * 0.24, "#fff0cf", "#f0cf9e", "#d1a06a");
                ctx.lineWidth = r * 0.02; ctx.strokeStyle = "rgba(165,105,55,.7)"; foreach (var q in new[] { 0.78, 0.55, 0.34, 0.14 }) { ctx.beginPath(); ctx.ellipse(-r * 0.02, -r * 0.46, r * 0.95 * q, r * 0.24 * q, 0, 0, TAU); ctx.stroke(); }
                foreach (var (u, v, q) in new[] { (-0.8, 0.84, 0.17), (-0.56, 0.95, 0.13), (0.75, 0.93, 0.13) }) ball(u * r, v * r, q * r, q * r * 0.6, "#dcf58a", "#7cc142", "#2f8f3c"); mushroom(-r * 1.02, r * 1.04, r * 0.5); mushroom(r * 1.02, r * 1.05, r * 0.38); foreach (var u in new[] { -1.35, 0.5, 1.38 }) tuft(u * r, r * 1.08, r * 0.3);
            }
            else
            {
                void heap() { ctx.beginPath(); ctx.moveTo(-r * 1.24, r); ctx.bezierCurveTo(-r * 1.3, -r * 0.2, -r * 0.7, -r * 0.8, 0, -r * 0.82); ctx.bezierCurveTo(r * 0.7, -r * 0.8, r * 1.3, -r * 0.2, r * 1.24, r); ctx.quadraticCurveTo(0, r * 1.1, -r * 1.24, r); ctx.closePath(); }
                for (int i = 0; i < 16; i++) { double a = Math.PI * (1.02 + i * 0.96 / 15), x = Math.cos(a) * r * 1.12, y = r * 0.35 + Math.sin(a) * r * 1.12; line(i % 2 == 0 ? "#e3ac3e" : "#ffe27c", r * 0.04, x, y, x + Math.cos(a) * r * 0.13 + r * 0.05 * (i % 3 - 1), y + Math.sin(a) * r * 0.1); }
                heap(); var g = ctx.createRadialGradient(-r * 0.4, -r * 0.35, r * 0.1, 0, r * 0.25, r * 1.4); g.addColorStop(0, "#fff3a8"); g.addColorStop(0.45, "#f8cf58"); g.addColorStop(1, "#c07f28"); ctx.fillStyle = g; ctx.fill(); ctx.save(); heap(); ctx.clip();
                for (int i = 0; i < 110; i++) { double u = (i * 0.6180339 % 1) * 2.5 - 1.25, v = -0.8 + (i * 0.7548777 % 1) * 1.85, a = u * 0.9 + (i % 5 - 2) * 0.22, q = 0.14 + (i % 3) * 0.04; ctx.beginPath(); ctx.moveTo(u * r, v * r); ctx.quadraticCurveTo((u + Math.sin(a) * q * 0.5 + 0.02) * r, (v + q * 0.5) * r, (u + Math.sin(a) * q) * r, (v + q) * r); ctx.lineWidth = r * 0.024; ctx.lineCap = "round"; ctx.strokeStyle = i % 3 == 0 ? "rgba(255,248,190,.9)" : i % 3 == 1 ? "rgba(190,120,30,.5)" : "rgba(226,164,50,.8)"; ctx.stroke(); } ctx.restore();
                // a pitchfork leaning on it
                line("#7d4c30", r * 0.085, r * 1.12, r * 1.0, r * 0.76, -r * 0.5); line("#c98a58", r * 0.05, r * 1.11, r * 0.98, r * 0.75, -r * 0.5); foreach (var (w, c) in new[] { (0.055, "#6d7690"), (0.028, "#dfe6f4") }) { foreach (var u in new[] { -0.15, 0.0, 0.15 }) line(c, r * w, r * (0.75 + u), -r * 0.6, r * (0.69 + u), -r * 0.95); line(c, r * w, r * 0.6, -r * 0.57, r * 0.9, -r * 0.63); }
                flower(-r * 0.75, r * 0.86, r * 0.07, "#ffffff"); flower(-r * 0.5, r * 0.94, r * 0.06, "#ff8fc4"); foreach (var u in new[] { -1.3, -0.1, 1.32 }) tuft(u * r, r * 1.08, r * 0.28);
            }
        }
    }
}
