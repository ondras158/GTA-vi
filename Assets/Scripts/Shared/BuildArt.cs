using System;
using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Everything drawn for the building games: the yard, machines, houses and their parts. Soft colour areas, no outlines.</summary>
    public static class BuildArt
    {
        const double TAU = Math.PI * 2;
        static string dk(string c, double k = 0.18) => Toon.deep(c, k);
        static string lt(string c, double k = 0.3) => shade(c, k);
        /// <summary>A chunky box: darker foot, light top.</summary>
        public static void chunk(double x, double y, double w, double h, double r, string c, double foot = 5) { box(x, y, w, h, r, dk(c)); vbox(x, y, w, h - foot, r, lt(c, 0.22), c); }

        // ---------- small helpers ----------
        /// <summary>A white glove that shows what to do; its fingertip is at (x, y).</summary>
        public static void hand(double x, double y, double s = 1)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s * U, s * U); ctx.rotate(-0.5);
            foreach (var (o, c) in new[] { (3.0, "rgba(43,35,64,.25)"), (0.0, "#ffffff") })
            {
                ctx.save(); ctx.translate(o * 0.6, o); rrect(ctx, -8, -4, 16, 44, 8); ctx.fillStyle = c; ctx.fill(); rrect(ctx, -10, 24, 42, 32, 14); ctx.fill();
                for (int i = 0; i < 3; i++) { rrect(ctx, 6 + i * 9, 18 + i * 2, 11, 24, 5.5); ctx.fill(); }
                ctx.save(); ctx.translate(-9, 40); ctx.rotate(-0.7); rrect(ctx, -6, -16, 13, 26, 6.5); ctx.fill(); ctx.restore(); ctx.restore();
            }
            foreach (var i in new[] { 0, 1, 2 }) line("rgba(120,130,170,.45)", 1.8, 7.5 + i * 9, 26, 7.5 + i * 9, 36); box(-6, 54, 36, 12, 5, "#ff8a1f"); ctx.restore();
        }
        /// <summary>A builder's hard hat over a head of the given size.</summary>
        public static void hat(double x, double y, double s, string c = "#ffc21a")
        {
            ctx.save(); ctx.translate(x, y - s * 0.3); ctx.scale(s / 100, s / 100);
            ctx.beginPath(); ctx.moveTo(-40, 4); ctx.bezierCurveTo(-42, -46, 42, -46, 40, 4); ctx.closePath(); var g = ctx.createLinearGradient(0, -36, 0, 4); g.addColorStop(0, lt(c, 0.4)); g.addColorStop(1, c); ctx.fillStyle = g; ctx.fill();
            box(-9, -38, 18, 38, 8, lt(c, 0.25)); box(-50, -2, 100, 11, 5.5, dk(c, 0.12)); box(-50, -4, 100, 10, 5, c); flat(-24, -20, 5, 9, "rgba(255,255,255,.55)", 0.5); ctx.restore();
        }
        public static void builder(string e, double x, double y, double s, string c = "#ffc21a") { Toon.face(e, x, y, s); hat(x, y - s * 0.02, s * 0.9, c); }
        static void bolt(double x, double y, double r = 3.5) { flat(x, y + 1, r, r, "rgba(43,35,64,.25)"); flat(x, y, r, r, "rgba(255,255,255,.75)"); }

        // ---------- places ----------
        static void city(double gy, double k)
        {
            var cs = new[] { "#b9e2fb", "#a9d8f7", "#c3e9fd" };
            for (int i = 0; i < 13; i++) { double w = Math.max(W / 14, k * 0.12) * (1 + i * 37 % 5 * 0.09), h = k * (0.16 + i * 53 % 7 * 0.045), x = W * i / 12.0 - w / 2 - W * 0.01; box(x, gy - h, w, h + 30, 8, cs[i % 3]); for (int j = 0; j < 6; j++) box(x + w * (0.2 + j % 2 * 0.36), gy - h + k * (0.03 + j / 2 * 0.045), w * 0.22, k * 0.024, 3, "rgba(255,255,255,.5)"); }
        }
        /// <summary>Sky with a faint town and a sandy or grassy ground from gy down.</summary>
        public static void place(double gy, bool sand)
        {
            double k = Math.min(W, H); vfill(0, 0, W, H, "#5cc3ff", "#dff6ff"); glow(W * 0.8, H * 0.08, k * 0.5, k * 0.4, "255,255,255", 0.6); city(gy, k);
            cloud(W * 0.24, H * 0.2, k * 0.06); cloud(W * 0.68, H * 0.15, k * 0.075); cloud(W * 0.92, H * 0.32, k * 0.05);
            foreach (var (u, r) in new[] { (0.02, 0.07), (0.16, 0.05), (0.86, 0.055), (0.98, 0.075) }) bush(u * W, gy - k * r * 0.25, k * r);
            if (sand) { hill(gy, k * 0.006, 1.2, 0.4, "#ffd98a", "#f0b45c"); for (int i = 0; i < 16; i++) flat((i * 173 + 40) % W, gy + (H - gy) * (0.25 + i * 29 % 60 / 80.0), k * 0.018, k * 0.005, "rgba(190,120,40,.3)"); }
            else { hill(gy, k * 0.006, 1.2, 0.4, "#9be04f", "#4dbb3c"); for (int i = 0; i < 12; i++) flower((i * 167 + 50) % W, gy + (H - gy) * (0.35 + i * 29 % 50 / 80.0), k * 0.01, new[] { "#ffffff", "#ff7eb6", "#ffc21a" }[i % 3]); }
        }
        public static void cone(double x, double y, double s)
        {
            glow(x, y, s * 0.6, s * 0.14, "120,70,10", 0.4); box(x - s * 0.42, y - s * 0.12, s * 0.84, s * 0.14, s * 0.06, "#e0601a"); shape(lin(x - s * 0.3, 0, x + s * 0.3, 0, "#ffa04a", "#ff7a1f", "#e0601a"), x - s * 0.29, y - s * 0.1, x - s * 0.07, y - s, x + s * 0.07, y - s, x + s * 0.29, y - s * 0.1);
            shape("#ffffff", x - s * 0.215, y - s * 0.36, x - s * 0.148, y - s * 0.66, x + s * 0.148, y - s * 0.66, x + s * 0.215, y - s * 0.36); flat(x, y - s, s * 0.07, s * 0.05, "#ffb570");
        }
        static void bricks(double x, double y, double s) { foreach (var (u, v) in new[] { (0, 0), (1, 0), (2, 0), (0, 1), (1, 1), (0, 2) }) chunk(x + (u + v * 0.5) * s, y - (v + 1) * s * 0.5, s * 0.94, s * 0.47, s * 0.08, u % 2 == 0 ? "#f07a55" : "#e8663f", s * 0.06); }
        static void barrier(double x, double y, double s)
        {
            foreach (var u in new[] { 0.15, 0.85 }) box(x + s * u - s * 0.04, y - s * 0.55, s * 0.08, s * 0.55, s * 0.03, "#c9d3e6"); box(x, y - s * 0.58, s, s * 0.24, s * 0.06, "#ffffff"); ctx.save(); rrect(ctx, x, y - s * 0.58, s, s * 0.24, s * 0.06); ctx.clip(); for (int i = 0; i < 5; i++) shape("#ff6b4a", x + s * (i * 0.25 - 0.1), y - s * 0.34, x + s * (i * 0.25 + 0.03), y - s * 0.34, x + s * (i * 0.25 + 0.13), y - s * 0.58, x + s * (i * 0.25), y - s * 0.58); ctx.restore();
            foreach (var u in new[] { 0.15, 0.85 }) { flat(x + s * u, y - s * 0.66, s * 0.08, s * 0.08, "#ff9a1f"); flat(x + s * u - s * 0.02, y - s * 0.68, s * 0.03, s * 0.03, "#ffe9b0"); }
        }
        /// <summary>The site with the eight games: sand, tracks and building things between them.</summary>
        public static void yard(bool wide)
        {
            double k = Math.min(W, H), gy = Math.max(70, H * 0.15); place(gy, true);
            // two tyre tracks winding through the sand
            foreach (var d in new[] { -1, 1 }) { ctx.beginPath(); for (double u = 0; u <= 1.001; u += 0.05) ctx.lineTo(W * (u * 1.1 - 0.05), gy + (H - gy) * (wide ? 0.5 : 0.52) + Math.sin(u * 5) * k * 0.03 + d * k * 0.022); ctx.lineWidth = k * 0.018; ctx.lineCap = "round"; ctx.strokeStyle = "rgba(190,120,40,.28)"; ctx.setLineDash(new[] { k * 0.02, k * 0.028 }); ctx.stroke(); } ctx.setLineDash(new double[0]);
            foreach (var (u, v) in wide ? new[] { (0.26, 0.5), (0.74, 0.52) } : new[] { (0.5, 0.28), (0.5, 0.76) }) cone(W * u, gy + (H - gy) * v, k * 0.07);
            bricks(wide ? W * 0.475 : W * 0.44, gy + (H - gy) * (wide ? 0.55 : 0.53), k * 0.045); barrier(W * 0.02, H - k * 0.01, k * 0.12); barrier(W * 0.98 - k * 0.12, H - k * 0.01, k * 0.12);
        }

        // ---------- windows, doors, walls ----------
        public static void pane(string s, double r)
        {
            if (s == "arch") { ctx.beginPath(); ctx.moveTo(-r, r); ctx.lineTo(-r, -r * 0.1); ctx.arc(0, -r * 0.1, r, Math.PI, TAU); ctx.lineTo(r, r); ctx.closePath(); }
            else if (s == "hex") { ctx.beginPath(); for (int i = 0; i < 6; i++) ctx.lineTo(Math.cos(i * TAU / 6) * r * 1.12, Math.sin(i * TAU / 6) * r * 1.12); ctx.closePath(); }
            else shapePath(s, r);
        }
        /// <summary>A window of the given shape in a chunky coloured frame; fits a box of 2.6 r.</summary>
        public static void window(string s, double r, string c)
        {
            ctx.lineJoin = "round";
            void ring(double q, double w, Paint col) { pane(s, q); ctx.lineWidth = w; ctx.fillStyle = ctx.strokeStyle = col; ctx.stroke(); ctx.fill(); }
            ctx.save(); ctx.translate(0, r * 0.05); ring(r * 0.95, r * 0.3, dk(c, 0.22)); ctx.restore(); ring(r * 0.95, r * 0.26, c); ring(r * 0.74, r * 0.1, dk(c, 0.1));
            pane(s, r * 0.72); var g = ctx.createLinearGradient(0, -r, 0, r); g.addColorStop(0, "#8fdcff"); g.addColorStop(1, "#dff7ff"); ctx.fillStyle = g; ctx.fill();
            ctx.save(); pane(s, r * 0.72); ctx.clip(); poly("rgba(255,255,255,.65)", 0, -r * 0.55, r * 0.6, -r * 0.05, -r, r * 0.22, -r, -r * 0.28, r * 0.6); poly("rgba(255,255,255,.45)", 0, -r * 0.12, r * 0.7, r * 0.38, -r, r * 0.47, -r, -r * 0.03, r * 0.7); ctx.restore();
        }
        public static void door(double w, double h, string c)
        {
            void leaf(double m, Paint p) { double a = w / 2 - m, top = -h / 2 + m; ctx.beginPath(); ctx.moveTo(-a, h / 2); ctx.lineTo(-a, top + a); ctx.arc(0, top + a, a, Math.PI, TAU); ctx.lineTo(a, h / 2); ctx.closePath(); ctx.fillStyle = p; ctx.fill(); }
            leaf(0, dk(c, 0.25)); leaf(w * 0.07, lin(0, -h / 2, 0, h / 2, lt(c, 0.25), c)); flat(0, -h * 0.16, w * 0.23, w * 0.23, dk(c, 0.2)); flat(0, -h * 0.16, w * 0.17, w * 0.17, "#bfeeff"); flat(-w * 0.05, -h * 0.2, w * 0.05, w * 0.03, "#ffffff", -0.6);
            foreach (var d in new[] { -1, 1 }) box(d * w * 0.17 - w * 0.1, h * 0.08, w * 0.2, h * 0.32, w * 0.04, dk(c, 0.1)); flat(w * 0.31, h * 0.08, w * 0.05, w * 0.05, "#ffe07a");
        }
        /// <summary>A wall with a few bricks showing, a ledge below; the middle is at (0, 0).</summary>
        public static void wall(double w, double h, string c, bool ledge = true)
        {
            vbox(-w / 2, -h / 2, w, h, 9, lt(c, 0.25), c); hfill(-w / 2, -h / 2, w, h, 9, "rgba(255,255,255,.25)", "rgba(255,255,255,0)", "rgba(90,40,60,.12)");
            string b = dk(c, 0.07); int n = (int)(w * h / 5200); for (int i = 0; i < n; i++) { double x = -w / 2 + 14 + (i * 97 + 23) % Math.max(1, w - 58), y = -h / 2 + 12 + (i * 61 + 11) % Math.max(1, h - 44); box(x, y, 26, 10, 4, b); if (i % 2 == 0) box(x + 14, y + 13, 20, 10, 4, b); }
            if (ledge) { box(-w / 2 - 5, h / 2 - 11, w + 10, 13, 6, dk(c, 0.22)); box(-w / 2 - 5, h / 2 - 13, w + 10, 11, 5.5, lt(c, 0.4)); }
        }
        /// <summary>A tiled roof, w wide at the eaves, its middle at (0, 0).</summary>
        public static void roof(double w, double h, double top, string c)
        {
            ctx.beginPath(); ctx.moveTo(-w / 2 + 10, h / 2 - 8); ctx.quadraticCurveTo(-w / 2, h / 2 - 8, -w / 2 + 6, h / 2 - 22); ctx.lineTo(-top / 2 - 4, -h / 2 + 8); ctx.quadraticCurveTo(-top / 2, -h / 2, -top / 2 + 12, -h / 2); ctx.lineTo(top / 2 - 12, -h / 2); ctx.quadraticCurveTo(top / 2, -h / 2, top / 2 + 4, -h / 2 + 8); ctx.lineTo(w / 2 - 6, h / 2 - 22); ctx.quadraticCurveTo(w / 2, h / 2 - 8, w / 2 - 10, h / 2 - 8); ctx.closePath();
            ctx.fillStyle = lin(0, -h / 2, 0, h / 2, lt(c, 0.25), c); ctx.fill(); ctx.save(); ctx.clip(); string d = dk(c, 0.12);
            int rows = (int)Math.max(2, Math.round(h / 26)); double rh = h / rows, tw = 34; for (int r = 0; r < rows; r++) for (double x = -w / 2 - (r % 2) * tw / 2; x < w / 2 + tw; x += tw) { ctx.beginPath(); ctx.arc(x, -h / 2 + r * rh + rh * 0.35, tw / 2 - 2, 0.15, Math.PI - 0.15); ctx.lineWidth = 4; ctx.lineCap = "round"; ctx.strokeStyle = d; ctx.stroke(); }
            ctx.restore(); box(-w / 2, h / 2 - 15, w, 15, 7, dk(c, 0.25)); box(-w / 2, h / 2 - 17, w, 13, 6.5, lt(c, 0.12));
        }
        static void awning(double x, double y, double w, double h, string c)
        {
            int n = (int)Math.max(3, Math.round(w / 26)); if (n % 2 == 0) n++; double s = w / n; for (int i = 0; i < n; i++) { string q = i % 2 == 0 ? c : "#ffffff"; box(x + i * s, y, s + 0.5, h, 0.1, q); flat(x + (i + 0.5) * s, y + h, s / 2, s * 0.42, q); }
            box(x - 4, y - 5, w + 8, 10, 5, dk(c, 0.15));
        }

        // ---------- crane ----------
        /// <summary>The crane's cabin with an animal, its mast going down to the ground and the arm to x1.</summary>
        public static void crane(double x, double y, double s, double x1, double gy, string e)
        {
            // lattice mast
            double mw = s * 0.42; foreach (var d in new[] { -1, 1 }) hfill(x + d * mw / 2 - s * 0.06, y, s * 0.12, gy - y, 2, "#ffd65c", "#ffb81f", "#e8940c"); double st = mw * 1.05;
            for (double yy = y + s * 0.5; yy < gy; yy += st) { line("#f5a714", s * 0.05, x - mw / 2, yy, x + mw / 2, yy + st); line("#ffc83a", s * 0.05, x + mw / 2, yy, x - mw / 2, yy + st); box(x - mw / 2 - s * 0.09, yy - s * 0.035, mw + s * 0.18, s * 0.07, s * 0.03, "#ff9a1f"); }
            // arm with a counterweight
            box(x - s * 1.05, y - s * 0.52, x1 - x + s * 1.05, s * 0.15, s * 0.06, "#e8940c"); box(x - s * 1.05, y - s * 0.55, x1 - x + s * 1.05, s * 0.14, s * 0.06, "#ffc83a"); for (double xx = x + s * 0.7; xx < x1 - s * 0.2; xx += s * 0.3) box(xx, y - s * 0.51, s * 0.17, s * 0.06, s * 0.03, "#f5a714");
            foreach (var i in new[] { 0, 1 }) chunk(x - s * (0.98 - i * 0.24), y - s * 0.6, s * 0.21, s * 0.5, s * 0.06, "#b9c4dc", s * 0.04);
            // cabin
            box(x - s * 0.5, y - s * 0.62, s, s * 1.12, s * 0.16, "#e8940c"); vbox(x - s * 0.5, y - s * 0.65, s, s * 1.1, s * 0.16, "#ffdf70", "#ffb81f"); box(x - s * 0.37, y - s * 0.5, s * 0.8, s * 0.74, s * 0.1, "#e59a14"); vbox(x - s * 0.35, y - s * 0.48, s * 0.76, s * 0.7, s * 0.09, "#a8e4ff", "#e4f8ff");
            ctx.save(); rrect(ctx, x - s * 0.35, y - s * 0.48, s * 0.76, s * 0.7, s * 0.09); ctx.clip(); builder(e, x + s * 0.03, y - s * 0.03 + Math.sin(t * 3) * s * 0.01, s * 0.56, "#ff8a1f"); poly("rgba(255,255,255,.3)", 0, x + s * 0.2, y - s * 0.5, x + s * 0.32, y - s * 0.5, x + s * 0.12, y + s * 0.24, x, y + s * 0.24); ctx.restore();
            box(x - s * 0.42, y + s * 0.3, s * 0.3, s * 0.05, s * 0.02, "#fff0c0");
        }
        public static void hook(double x, double y0, double y, double s)
        {
            box(x - s * 0.22, y0 - s * 0.06, s * 0.44, s * 0.16, s * 0.06, "#ff8a1f"); line("#7f8ba8", s * 0.04, x, y0, x, y - s * 0.1); flat(x, y - s * 0.1, s * 0.09, s * 0.09, "#ff9a1f"); ctx.beginPath(); ctx.arc(x, y + s * 0.02, s * 0.08, -Math.PI / 2, Math.PI * 0.85); ctx.lineWidth = s * 0.055; ctx.lineCap = "round"; ctx.strokeStyle = "#8f9bb8"; ctx.stroke();
        }

        // ---------- the old house and what grows in its place ----------
        public static void oldHouse()
        {   // 400 x 380 around (0, 0)
            box(-165, -60, 330, 250, 8, "#c9a27c"); vbox(-165, -60, 330, 244, 8, "#f2e2c8", "#dcc19c"); roof2("#c4584a"); foreach (var (x, y, w, h) in new[] { (-140, 60, 70, 34), (60, -40, 80, 30), (-60, 120, 60, 30), (110, 120, 50, 40), (-150, -30, 46, 26) }) { box(x, y, w, h, 12, "#c98f66"); box(x + 6, y + 6, 22, 9, 3, "#b1734c"); box(x + 32, y + 6, w - 40, 9, 3, "#b1734c"); box(x + 14, y + 18, 24, 9, 3, "#b1734c"); }
            foreach (var x in new[] { -85.0, 85.0 }) { box(x - 48, -14, 96, 82, 12, "#7a8fb0"); box(x - 40, -6, 80, 66, 8, "#4e5f80"); poly("#8fd0ee", 0, x - 40, 60, x - 40, 10, x - 14, 34, x - 4, 60); poly("#8fd0ee", 0, x + 40, -6, x + 10, -6, x + 22, 16, x + 40, 24); ctx.save(); ctx.translate(x, 26); ctx.rotate(x > 0 ? 0.35 : -0.3); chunk(-62, -11, 124, 22, 7, "#c98a4e", 4); bolt(-50, -1); bolt(50, -1); ctx.restore(); }
            ctx.save(); ctx.translate(0, 126); ctx.rotate(0.09); door(76, 124, "#8a9a5b"); ctx.restore(); ctx.save(); ctx.translate(0, 126); ctx.rotate(-0.25); chunk(-52, -10, 104, 20, 7, "#c98a4e", 4); bolt(-42, 0); bolt(42, 0); ctx.restore();
            foreach (var (x, y) in new[] { (-20.0, -46.0), (130.0, 80.0), (-120.0, 100.0) }) { line("#a8835c", 3, x, y, x + 9, y + 14, x + 2, y + 24, x + 14, y + 38); } flat(-155, 176, 40, 14, "#6fae4a"); flat(158, 178, 34, 12, "#6fae4a");
        }
        static void roof2(string c) { ctx.save(); ctx.translate(0, -118); roof(390, 134, 150, c); poly("#7a3b36", 0, 40, -40, 78, -30, 66, 6, 30, -4); poly("#7a3b36", 0, -110, 14, -80, 6, -84, 34); ctx.restore(); box(86, -186, 40, 60, 6, "#b1734c"); box(80, -190, 52, 16, 6, "#c98f66"); }

        public sealed class Theme { public string wall, wall2, roof, trim, door, top, who; }
        public static readonly Theme[] THEMES = {
            new Theme { wall = "#ffd0e0", wall2 = "#fff0d2", roof = "#ff6fa8", trim = "#8b6cf5", door = "#2fc4d6", top = "ice", who = "🐰" },
            new Theme { wall = "#ffe08a", wall2 = "#bfe9ff", roof = "#3d8bff", trim = "#ff5a4e", door = "#3cc46e", top = "ball", who = "🐶" },
            new Theme { wall = "#ff9a86", wall2 = "#ffe6cf", roof = "#e8433b", trim = "#ffc21a", door = "#e8433b", top = "bell", who = "🐻" } };
        /// <summary>The seven parts of a new shop, for a kit whose (0, 0) is the middle of the ground line.</summary>
        public static void shop(Kit k, Theme h)
        {
            k.add("bl", -100, -70, 196, 136, () => { wall(196, 136, h.wall, false); door(84, 118, h.door); });
            k.add("br", 100, -70, 196, 136, () => { wall(196, 136, h.wall, false); box(-80, -36, 160, 84, 12, dk(h.trim)); box(-80, -39, 160, 82, 12, h.trim); vbox(-70, -30, 140, 64, 7, "#8fdcff", "#e4f8ff"); poly("rgba(255,255,255,.6)", 0, -40, 34, 0, -30, 22, -30, -18, 34); awning(-88, -54, 176, 24, h.roof); });
            k.add("ml", -133, -188, 128, 100, () => { wall(128, 100, h.wall2); ctx.translate(0, -7); window("square", 32, h.trim); }, 1);
            k.add("mm", 0, -188, 136, 100, () => { wall(136, 100, h.wall2); ctx.translate(0, -7); window("circle", 34, h.trim); });
            k.add("mr", 133, -188, 128, 100, () => { wall(128, 100, h.wall2); ctx.translate(0, -7); window("square", 32, h.trim); }, 1);
            k.add("roof", 0, -283, 430, 92, () => roof(430, 92, 300, h.roof));
            k.add("top", 0, -372, 120, 96, () => topper(h.top));
        }
        static void topper(string s)
        {
            if (s == "ice") { box(-34, 14, 68, 34, 10, "#e9a860"); for (int i = 0; i < 4; i++) line("#cf8a42", 3, -26 + i * 18, 16, -32 + i * 18, 46); ball(-22, 0, 26, 24, "#ffd9e8", "#ff9fc6", "#f07aa8"); ball(24, 0, 26, 24, "#fff9e8", "#fff0c4", "#ecd394"); ball(0, -18, 26, 24, "#d6fff0", "#8fe8c8", "#56c7a0"); flat(0, -42, 7, 7, "#ff4b4b"); }
            else if (s == "ball") { box(-30, 32, 60, 16, 7, "#ffc21a"); ball(0, -6, 40, 40, "#ff9a8f", "#ff5a4e", "#cf342e"); ctx.save(); ctx.beginPath(); ctx.arc(0, -6, 40, 0, TAU); ctx.clip(); flat(0, -6, 60, 12, "#ffffff", -0.4); ctx.restore(); starPath(0, -6, 15); ctx.fillStyle = "#ffc21a"; ctx.fill(); flat(-16, -26, 9, 5, "rgba(255,255,255,.7)", -0.6); }
            else { box(-38, 34, 76, 14, 6, "#c9d3e6"); box(-32, -30, 9, 68, 4, "#dfe6f4"); box(23, -30, 9, 68, 4, "#dfe6f4"); box(-38, -40, 76, 14, 7, "#c9d3e6"); ctx.beginPath(); ctx.moveTo(-24, 24); ctx.bezierCurveTo(-14, 14, -20, -24, 0, -26); ctx.bezierCurveTo(20, -24, 14, 14, 24, 24); ctx.closePath(); ctx.fillStyle = lin(-24, 0, 24, 0, "#ffe68a", "#ffc21a", "#e09a00"); ctx.fill(); flat(0, 27, 6, 6, "#c97e00"); }
        }

        // ---------- machines ----------
        static void wheel(double x, double y, double r, double spin, string rim = "#ffc83a") { flat(x, y, r, r, "#3a3350"); flat(x, y, r * 0.86, r * 0.86, "#4d4468"); flat(x, y, r * 0.55, r * 0.55, dk(rim, 0.15)); flat(x, y - r * 0.03, r * 0.5, r * 0.5, rim); for (int i = 0; i < 5; i++) { double a = spin + i * TAU / 5; flat(x + Math.cos(a) * r * 0.32, y + Math.sin(a) * r * 0.32, r * 0.08, r * 0.08, dk(rim, 0.35)); } }
        static void treads(double x, double y, double w, double h, double spin)
        {
            box(x, y - h, w, h, h / 2, "#3a3350"); box(x + 5, y - h + 5, w - 10, h - 10, h / 2 - 5, "#574e75"); double r = (h - 14) / 2; for (int i = 0; i < 4; i++) { double cx = x + h / 2 + i * (w - h) / 3; flat(cx, y - h / 2, r, r, "#ffc83a"); double a = spin + i; flat(cx + Math.cos(a) * r * 0.5, y - h / 2 + Math.sin(a) * r * 0.5, r * 0.2, r * 0.2, "#c98a0c"); }
        }
        /// <summary>A bulldozer looking left, about 230 wide; its blade is at x - 130, the ground at y.</summary>
        public static void dozer(double x, double y, double s, double spin, string e)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.translate(0, Math.sin(spin * 5) * 1.2);
            line("#e07a10", 13, -20, -36, -104, -34); vbox(-34, -88, 124, 52, 14, "#ffb84a", "#ff8f1f"); box(-34, -46, 124, 12, 5, "#d96e0c"); for (int i = 0; i < 3; i++) box(-24 + i * 11, -78, 6, 24, 3, "#d96e0c");
            box(4, -166, 84, 84, 14, "#e07a10"); vbox(12, -156, 68, 68, 9, "#a8e4ff", "#e4f8ff"); ctx.save(); rrect(ctx, 12, -156, 68, 68, 9); ctx.clip(); builder(e, 46, -112, 60); ctx.restore(); box(-4, -176, 100, 15, 7, "#ffb84a"); box(-22, -108, 10, 24, 4, "#6b7898");
            treads(-46, 0, 140, 44, -spin * 2); ctx.beginPath(); ctx.moveTo(-104, -78); ctx.quadraticCurveTo(-132, -40, -142, 0); ctx.lineTo(-114, 0); ctx.quadraticCurveTo(-104, -40, -92, -78); ctx.closePath(); ctx.fillStyle = lin(-142, 0, -92, 0, "#dfe8fa", "#9fb0d0"); ctx.fill(); ctx.restore();
        }
        /// <summary>A dump truck looking left, about 250 wide. load = 0 to 1 sand in the back, tip = 0 to 1 raised back.</summary>
        public static void truck(double x, double y, double s, double spin, double load, string e, string c = "#3d8bff")
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.translate(0, Math.sin(spin * 4) * 1.2); box(-116, -48, 236, 18, 6, "#4d4468");
            if (load > 0) { ctx.save(); ctx.beginPath(); ctx.rect(-40, -200, 170, 160); ctx.clip(); flat(42, -92, 74, 14 + load * 44, "#e9aa4c"); flat(36, -96, 58, 8 + load * 38, "#ffcf7a"); ctx.restore(); }
            shape(lin(0, -100, 0, -44, "#ffd65c", "#ffae1f"), -36, -100, 124, -100, 110, -42, -26, -42); for (int i = 0; i < 4; i++) box(-14 + i * 33, -96, 8, 50, 3, "#e8940c"); box(-42, -106, 172, 13, 6, "#ffdf80");
            vbox(-122, -128, 76, 88, 16, lt(c, 0.3), c); box(-122, -56, 76, 14, 5, dk(c)); vbox(-114, -118, 54, 46, 9, "#a8e4ff", "#e4f8ff"); ctx.save(); rrect(ctx, -114, -118, 54, 46, 9); ctx.clip(); Toon.face(e, -86, -92, 48); ctx.restore(); flat(-118, -62, 7, 8, "#fff3b0"); box(-130, -46, 30, 12, 5, "#dfe6f4");
            foreach (var wx in new[] { -80.0, 34.0, 88.0 }) wheel(wx, -22, 23, -spin * 2, "#ffffff"); ctx.restore();
        }
        /// <summary>An excavator looking left: the bucket is at (bx, by) in its own units, the ground at y.</summary>
        public static void digger(double x, double y, double s, double bx, double by, bool full, string e, double curl = 0)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); treads(-70, 0, 150, 46, 0);
            box(-22, -64, 44, 22, 6, "#6b7898"); double sx = -34, sy = -96, dx = bx - sx, dy = by - 26 - sy, L1 = 150, L2 = 130, d = Math.min(L1 + L2 - 4, Math.max(40, Math.hypot(dx, dy))), a0 = Math.atan2(dy, dx), a1 = Math.acos(Math.max(-1, Math.min(1, (L1 * L1 + d * d - L2 * L2) / (2 * L1 * d))));
            double ex = sx + Math.cos(a0 + a1) * L1, ey = sy + Math.sin(a0 + a1) * L1, hx = sx + Math.cos(a0) * d, hy = sy + Math.sin(a0) * d;
            line("#e8940c", 27, sx, sy, ex, ey); line("#ffc83a", 21, sx, sy - 1, ex, ey - 1); line("#e8940c", 21, ex, ey, hx, hy); line("#ffd65c", 15, ex, ey - 1, hx, hy - 1); foreach (var (q, w) in new[] { (sx, sy), (ex, ey), (hx, hy) }) { flat(q, w, 9, 9, "#6b7898"); flat(q, w, 4, 4, "#dfe6f4"); }
            ctx.save(); ctx.translate(hx, hy); ctx.rotate(curl); if (full) { flat(-4, 8, 27, 15, "#ffcf7a"); flat(-8, 3, 15, 10, "#ffe0a0"); }
            ctx.beginPath(); ctx.moveTo(-32, 6); ctx.lineTo(28, 6); ctx.quadraticCurveTo(30, 40, 0, 42); ctx.quadraticCurveTo(-26, 40, -32, 6); ctx.closePath(); ctx.fillStyle = lin(0, 6, 0, 42, "#8a98ba", "#5b6785"); ctx.fill(); for (int i = 0; i < 3; i++) poly("#e4eaf6", 0, -34 + i * 9, 6, -26 + i * 9, 6, -31 + i * 9, -4); ctx.restore();
            vbox(-60, -134, 138, 76, 20, "#ffd65c", "#ffb01f"); box(-60, -70, 138, 13, 6, "#e8940c"); box(-56, -158, 78, 86, 14, "#e8940c"); vbox(-48, -150, 62, 68, 9, "#a8e4ff", "#e4f8ff"); ctx.save(); rrect(ctx, -48, -150, 62, 68, 9); ctx.clip(); builder(e, -17, -106, 58, "#ff8a1f"); ctx.restore(); box(-64, -168, 94, 14, 7, "#ffd65c"); for (int i = 0; i < 3; i++) box(38 + i * 11, -122, 6, 30, 3, "#e8940c"); ctx.restore();
        }

        // ---------- dog house ----------
        public static readonly string[] PAINTS = { "#ff5a4e", "#3d8bff", "#3cc46e", "#a066ff" };
        /// <summary>The dog house, 300 x 290 around (0, 0): bare wood (paint = null) or painted.</summary>
        public static void kennel(string paint)
        {
            string w = paint ?? "#e9b277", r = paint == null ? "#d09455" : paint == "#ff5a4e" ? "#ffc21a" : "#ff6b5c";
            box(-112, -40, 224, 180, 8, dk(w)); vbox(-112, -40, 224, 174, 8, lt(w, 0.2), w); poly(w, 0, -112, -34, 0, -122, 112, -34); for (int i = 1; i < 5; i++) box(-112, -40 + i * 35, 224, 4, 2, dk(w, 0.12));
            if (paint == null) foreach (var (x, y) in new[] { (-88, -18), (70, 20), (-80, 90), (82, 100) }) { flat(x, y, 9, 5, "#cf9458"); flat(x, y, 4, 2, "#b1773e"); }
            ctx.beginPath(); ctx.moveTo(-52, 140); ctx.lineTo(-52, 44); ctx.arc(0, 44, 52, Math.PI, TAU); ctx.lineTo(52, 140); ctx.closePath(); ctx.fillStyle = "#5b3a2c"; ctx.fill(); flat(0, 132, 52, 10, "#6f4a38");
            foreach (var d in new[] { -1, 1 }) { ctx.save(); ctx.translate(0, -130); ctx.rotate(d * 0.68); ctx.scale(d, 1); box(-10, -6, 178, 32, 11, dk(r)); vbox(-10, -8, 178, 29, 11, lt(r, 0.25), r); ctx.restore(); }
            flat(0, -52, 24, 24, paint == null ? "#d09455" : "#ffffff"); if (paint != null) { bone(0, -52, 34, r); }
        }
        public static void bone(double x, double y, double w, string c = "#ffffff") { box(x - w * 0.36, y - w * 0.09, w * 0.72, w * 0.18, w * 0.06, c); foreach (var a in new[] { -1, 1 }) foreach (var b in new[] { -1, 1 }) flat(x + a * w * 0.36, y + b * w * 0.1, w * 0.13, w * 0.13, c); }
        public static void nail(double x, double y, double outside) { box(x - 3, y - outside, 6, outside, 2, "#8f9bb8"); box(x - 1.5, y - outside, 2, outside, 1, "#dfe6f4"); flat(x, y - outside + 2, 13, 6, "#7a86a6"); flat(x, y - outside, 13, 6, "#cbd5ea"); }
        /// <summary>A claw hammer; its face hits at (x, y), swing = 0 raised to 1 down. The handle points right, or left when flipped.</summary>
        public static void hammer(double x, double y, double s, double swing, bool flip = false)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(flip ? -s : s, s); ctx.translate(100, -30); ctx.rotate((1 - swing) * 0.85); ctx.translate(0, 30);
            // wooden handle with a rubber grip
            box(-104, -46, 150, 20, 8, "#b9692f"); vbox(-104, -46, 150, 16, 8, "#f6c184", "#e09a52"); box(-8, -50, 62, 28, 13, "#c93a30"); vbox(-8, -50, 62, 24, 12, "#ff8375", "#ff5a4e"); for (int i = 0; i < 3; i++) box(6 + i * 14, -45, 5, 14, 2.5, "rgba(150,30,25,.35)");
            // the claw: two curved prongs for pulling nails out
            void claw(double d, string a, string b) { ctx.beginPath(); ctx.moveTo(-117 + d, -48); ctx.bezierCurveTo(-118 + d, -78, -100 + d, -98, -62 + d, -100); ctx.bezierCurveTo(-80 + d, -88, -86 + d, -72, -84 + d, -48); ctx.closePath(); ctx.fillStyle = lin(-118, 0, -66, 0, a, b); ctx.fill(); }
            claw(9, "#6b7898", "#7e8bab"); claw(0, "#e9eefa", "#a9b5d0");
            // the head: cheek, neck and the round striking face
            box(-120, -56, 42, 36, 9, "#6b7898"); vbox(-120, -56, 42, 32, 9, "#eef3fd", "#aab6d2"); box(-111, -26, 24, 16, 3, "#8794b4"); box(-109, -26, 9, 16, 3, "#c3cde2"); box(-120, -14, 42, 14, 5, "#6b7898"); vbox(-120, -14, 42, 11, 5, "#e9eefa", "#aab6d2"); box(-115, -51, 8, 22, 4, "rgba(255,255,255,.75)");
            ctx.restore();
        }
        public static void saw(double x, double y, double s)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.beginPath(); ctx.moveTo(-150, -26); ctx.lineTo(44, -52); ctx.lineTo(44, 6); for (int i = 0; i < 19; i++) { ctx.lineTo(39 - i * 10, 12 - i * 0.6); ctx.lineTo(34 - i * 10, 4 - i * 0.6); } ctx.closePath(); ctx.fillStyle = lin(0, -50, 0, 12, "#f2f6ff", "#a9b7d4"); ctx.fill();
            box(34, -66, 72, 84, 20, "#d13f34"); vbox(34, -68, 72, 80, 20, "#ff8a7a", "#ff5a4e"); box(54, -46, 32, 42, 13, "#fff3dc"); bolt(43, -56, 4); bolt(43, 4, 4); ctx.restore();
        }

        // ---------- rocket (all parts around their own middle) ----------
        public static void rocketKit(Kit k, int v)
        {
            string a = new[] { "#ffffff", "#ffe08a", "#d9ccff" }[v % 3], b = new[] { "#ff5a4e", "#3d8bff", "#ff6fa8" }[v % 3], c = new[] { "#3d8bff", "#ff8a1f", "#2fc9a5" }[v % 3];
            k.add("fl", -92, -112, 92, 150, () => { ctx.beginPath(); ctx.moveTo(44, -72); ctx.quadraticCurveTo(-46, -20, -42, 72); ctx.quadraticCurveTo(0, 34, 44, 36); ctx.closePath(); ctx.fillStyle = lin(-44, 0, 44, 0, lt(b, 0.25), b); ctx.fill(); flat(-22, 22, 6, 22, "rgba(255,255,255,.45)", 0.35); });
            k.add("fr", 92, -112, 92, 150, () => { ctx.beginPath(); ctx.moveTo(-44, -72); ctx.quadraticCurveTo(46, -20, 42, 72); ctx.quadraticCurveTo(0, 34, -44, 36); ctx.closePath(); ctx.fillStyle = lin(-44, 0, 44, 0, b, dk(b)); ctx.fill(); });
            k.add("eng", 0, -52, 104, 52, () => { shape(lin(-50, 0, 50, 0, "#a3b0cc", "#dfe6f4", "#6b7898"), -30, -24, 30, -24, 50, 24, -50, 24); box(-40, -26, 80, 13, 6, "#8f9bb8"); box(-50, 14, 100, 11, 5, "#5b6785"); });
            k.add("low", 0, -140, 132, 124, () => { ctx.beginPath(); ctx.moveTo(-66, -62); ctx.lineTo(66, -62); ctx.quadraticCurveTo(64, 20, 42, 62); ctx.lineTo(-42, 62); ctx.quadraticCurveTo(-64, 20, -66, -62); ctx.closePath(); ctx.fillStyle = lin(-66, 0, 66, 0, lt(a, 0.5), a, dk(a, 0.16)); ctx.fill(); box(-65, -30, 130, 16, 3, c); starPath(0, 22, 22); ctx.fillStyle = "#ffc21a"; ctx.fill(); });
            k.add("mid", 0, -262, 132, 118, () => { hfill(-66, -59, 132, 118, 6, lt(a, 0.5), a, dk(a, 0.16)); foreach (var d in new[] { -1, 1 }) for (int i = 0; i < 3; i++) bolt(d * 57, -36 + i * 36, 4); });
            k.add("nose", 0, -374, 136, 104, () => { ctx.beginPath(); ctx.moveTo(-66, 44); ctx.quadraticCurveTo(-54, -26, 0, -50); ctx.quadraticCurveTo(54, -26, 66, 44); ctx.closePath(); ctx.fillStyle = lin(-66, 0, 66, 0, lt(b, 0.3), b, dk(b, 0.15)); ctx.fill(); flat(-28, 4, 7, 22, "rgba(255,255,255,.5)", 0.45); box(-68, 38, 136, 14, 6, c); });
            k.add("win", 0, -262, 90, 90, () => { flat(0, 2, 44, 43, dk(c)); flat(0, 0, 43, 42, c); flat(0, 0, 32, 31, "#2b4a8a"); flat(0, 1, 31, 30, "#8fdcff"); flat(-11, -12, 10, 6, "#ffffff", -0.6); });
        }
        public static void flame(double x, double y, double s, double k)
        {
            double f = 1 + Math.sin(t * 40) * 0.12; glow(x, y + s * 0.6, s * 1.1, s * 1.3, "255,190,60", 0.7 * k); foreach (var (w, h, c) in new[] { (0.44, 1.5, "#ff7a1f"), (0.3, 1.1, "#ffc21a"), (0.17, 0.7, "#fff6c0") }) { ctx.beginPath(); ctx.moveTo(x - s * w, y); ctx.quadraticCurveTo(x - s * w * 1.2, y + s * h * 0.5 * k, x, y + s * h * k * f); ctx.quadraticCurveTo(x + s * w * 1.2, y + s * h * 0.5 * k, x + s * w, y); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
        }

        // ---------- toy bricks ----------
        public static void brick(IList<(int c, int r)> cells, int cols, int rows, double z, string c)
        {
            double x0 = -cols * z / 2, y0 = -rows * z / 2; bool Has(int a, int b) => cells.Contains((a, b));
            foreach (var pass in new[] { 0, 1 }) foreach (var (a, b) in cells)
                {
                    double x = x0 + a * z, y = y0 + b * z, m = 1.5, l = Has(a - 1, b) ? 0 : m, r = Has(a + 1, b) ? 0 : m, u = Has(a, b - 1) ? 0 : m, d = Has(a, b + 1) ? 0 : m;
                    if (pass == 0) { box(x + l, y + u, z - l - r, z - u - d, l + r + u + d > 0 ? z * 0.12 : 0.1, dk(c, 0.2)); if (l == 0) box(x - z * 0.2, y + u, z * 0.5, z - u - d, 0.1, dk(c, 0.2)); if (u == 0) box(x + l, y - z * 0.2, z - l - r, z * 0.5, 0.1, dk(c, 0.2)); }
                    else { double f = d > 0 ? z * 0.09 : 0; box(x + l, y + u, z - l - r, z - u - d - f, z * 0.12, c); if (l == 0) box(x - z * 0.2, y + u, z * 0.5, z - u - d - f, 0.1, c); if (u == 0) box(x + l, y - z * 0.2, z - l - r, z * 0.5, 0.1, c); }
                }
            foreach (var (a, b) in cells) { double x = x0 + (a + 0.5) * z, y = y0 + (b + 0.5) * z; flat(x, y + z * 0.03, z * 0.27, z * 0.27, dk(c, 0.17)); flat(x, y - z * 0.02, z * 0.26, z * 0.26, lt(c, 0.2)); flat(x - z * 0.09, y - z * 0.12, z * 0.07, z * 0.04, "rgba(255,255,255,.7)", -0.6); }
        }

        // ---------- road ----------
        /// <summary>A road tile z x z. dirs = the sides it joins, two of "NESW".</summary>
        public static void roadTile(string dirs, double z)
        {
            box(-z / 2, -z / 2, z, z, z * 0.06, "#8fd94a"); ctx.save(); rrect(ctx, -z / 2, -z / 2, z, z, z * 0.06); ctx.clip();
            void way() { ctx.beginPath(); (double x, double y) P(char d) => d == 'N' ? (0, -z / 2 - 2) : d == 'S' ? (0, z / 2 + 2) : d == 'E' ? (z / 2 + 2, 0) : (-z / 2 - 2, 0); var a = P(dirs[0]); var b = P(dirs[1]); ctx.moveTo(a.x, a.y); if (a.x + b.x == 0 && a.y + b.y == 0) ctx.lineTo(b.x, b.y); else ctx.bezierCurveTo(a.x * 0.45, a.y * 0.45, b.x * 0.45, b.y * 0.45, b.x, b.y); ctx.lineCap = "butt"; }
            way(); ctx.lineWidth = z * 0.7; ctx.strokeStyle = "#fff0cf"; ctx.stroke(); way(); ctx.lineWidth = z * 0.58; ctx.strokeStyle = "#75809e"; ctx.stroke(); way(); ctx.lineWidth = z * 0.05; ctx.strokeStyle = "#ffffff"; ctx.setLineDash(new[] { z * 0.14, z * 0.11 }); ctx.stroke(); ctx.setLineDash(new double[0]); ctx.restore();
        }
        /// <summary>A little car seen from above, looking right, l long.</summary>
        public static void topCar(double x, double y, double l, double rot, string c, string e)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.scale(l / 100, l / 100); foreach (var a in new[] { -30, 30 }) foreach (var b in new[] { -29, 29 }) box(a - 11, b - 7, 22, 14, 5, "#3a3350"); box(-50, -26, 100, 56, 22, "rgba(43,35,64,.25)"); box(-50, -29, 100, 58, 22, dk(c)); box(-49, -29, 98, 54, 21, c); flat(45, -16, 4, 7, "#fff3b0"); flat(45, 16, 4, 7, "#fff3b0"); box(-34, -22, 58, 42, 15, "#bfeeff"); box(8, -20, 13, 38, 6, "#e8faff"); ctx.rotate(-rot); Toon.face(e, -4 * Math.cos(rot), -4 * Math.sin(rot) - 6, 56); ctx.restore();
        }
        /// <summary>A small house, z wide, standing at (x, y).</summary>
        public static void cottage(double x, double y, double z, string w, string r, string d)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(z / 200, z / 200); glow(0, 0, 120, 16, "40,60,20", 0.4); ctx.save(); ctx.translate(0, -52); wall(156, 104, w, false); ctx.restore(); ctx.save(); ctx.translate(-34, -40); door(50, 80, d); ctx.restore(); ctx.save(); ctx.translate(36, -54); window("square", 21, d); ctx.restore(); ctx.save(); ctx.translate(0, -134); roof(200, 78, 84, r); ctx.restore(); ctx.restore();
        }

        // ---------- buildings to trace ----------
        /// <summary>Outlines in a box of 300 x 300 around (0, 0), standing at y = 130.</summary>
        public static readonly (string id, double[] p)[] PLANS = {
            ("house", new double[] { 0, -130, 130, -20, 100, -20, 100, 130, -100, 130, -100, -20, -130, -20 }),
            ("tent", new double[] { 0, -130, 120, -10, 100, 130, -100, 130, -120, -10 }),
            ("castle", new double[] { -80, -130, -40, -60, -40, -20, 40, -20, 40, -60, 80, -130, 120, -60, 120, 130, -120, 130, -120, -60 }),
            ("light", new double[] { 0, -130, 50, -70, 36, -70, 70, 130, -70, 130, -36, -70, -50, -70 }) };
        static Paint across(double a, double b, string c) => lin(a, 0, b, 0, lt(c, 0.35), c, dk(c, 0.1));
        public static void plan(string id)
        {
            switch (id)
            {
                case "house": shape(across(-100, 100, "#ffd76b"), -100, -30, 100, -30, 100, 130, -100, 130); shape(lin(0, -130, 0, -20, "#ff9a8f", "#ff5a4e"), 0, -130, 130, -20, -130, -20); box(-130, -30, 260, 14, 7, "#d63e34"); ctx.save(); ctx.translate(-46, 76); door(66, 108, "#3d8bff"); ctx.restore(); ctx.save(); ctx.translate(48, 48); window("square", 30, "#ffffff"); ctx.restore(); ctx.save(); ctx.translate(0, -66); window("circle", 18, "#ffffff"); ctx.restore(); break;
                case "tent": shape(across(-110, 110, "#ff7eb6"), -120, -10, 120, -10, 100, 130, -100, 130); for (int i = 0; i < 3; i++) { double a = -72 + i * 72; shape("#fff3f8", a - 16, -10, a + 16, -10, a * 0.84 + 13, 130, a * 0.84 - 13, 130); } shape(lin(0, -130, 0, -10, "#ff9ac8", "#ff4f94"), 0, -130, 120, -10, -120, -10); shape("#fff3f8", 0, -130, 26, -10, -26, -10); awningT(); shape("#7a2f6a", 0, 34, 38, 130, -38, 130); shape("#ffc21a", 0, 26, 8, 44, -46, 130, -58, 130); shape("#ffc21a", 0, 26, -8, 44, 46, 130, 58, 130); starPath(0, 20, 15); ctx.fillStyle = "#ffe07a"; ctx.fill(); break;
                case "castle": shape(across(-120, 120, "#c9b8ff"), -120, -60, -40, -60, -40, -20, 40, -20, 40, -60, 120, -60, 120, 130, -120, 130); foreach (var d in new[] { -80, 80 }) { shape(lin(0, -130, 0, -60, "#8fc4ff", "#3d8bff"), d, -130, d + 40, -60, d - 40, -60); box(d - 42, -66, 84, 12, 6, "#2f6fd6"); ctx.save(); ctx.translate(d, -12); window("arch", 17, "#ffc21a"); ctx.restore(); } for (int i = 0; i < 3; i++) box(-36 + i * 26, -34, 18, 20, 4, "#b8a4f5"); box(-120, 40, 240, 9, 4, "#ae98ee"); ctx.save(); ctx.translate(0, 82); door(70, 96, "#b1693a"); ctx.restore(); break;
                default: shape(across(-60, 60, "#ffffff"), -36, -70, 36, -70, 70, 130, -70, 130); foreach (var i in new[] { 0, 1 }) { double a = -20 + i * 80, w0 = 36 + (a + 70) * 0.17, w1 = 36 + (a + 110) * 0.17; shape(across(-60, 60, "#ff5a4e"), -w0, a, w0, a, w1, a + 40, -w1, a + 40); } box(-30, -78, 60, 34, 6, "#ffe07a"); flat(0, -61, 14, 14, "#fffbe0"); shape(lin(0, -130, 0, -70, "#ff9a8f", "#ff5a4e"), 0, -130, 50, -70, -50, -70); box(-46, -48, 92, 11, 5, "#5b6785"); ctx.save(); ctx.translate(0, 106); door(34, 50, "#3d8bff"); ctx.restore(); break;
            }
        }
        static void awningT() { for (int i = 0; i < 9; i++) flat(-106 + i * 26.5, -8, 13.5, 12, i % 2 == 0 ? "#ffc21a" : "#ffffff"); box(-122, -18, 244, 11, 5, "#ff4f94"); }

        // ---------- treasures from the sand ----------
        public static void treasure(int i, double x, double y, double s)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s / 50, s / 50);
            switch (i % 6)
            {
                case 0: ctx.rotate(-0.4); bone(1, 2, 52, "#d8cdb6"); bone(0, 0, 52, "#fff9ea"); break;
                case 1: poly("#2fb8e0", 0, -22, -6, 0, 24, 22, -6, 13, -20, -13, -20); poly("#a8f0ff", 0, -22, -6, -13, -20, -5, -6); poly("#d9faff", 0, -5, -6, 0, -20, 8, -6); poly("#6fd9f5", 0, -5, -6, 8, -6, 0, 24); break;
                case 2: starPath(0, 0, 24); ctx.lineJoin = "round"; ctx.lineWidth = 6; ctx.fillStyle = ctx.strokeStyle = "#ffc21a"; ctx.stroke(); ctx.fill(); flat(-6, -8, 5, 3, "#fff3c0", -0.6); break;
                case 3: ball(0, 0, 18, 23, "#f2ffd9", "#a6e07a", "#6fb54a"); foreach (var (u, v) in new[] { (-6, -6), (6, 2), (-4, 10) }) flat(u, v, 4, 4, "#5fae3c"); break;
                case 4: flat(0, 1, 22, 22, "#c97e00"); flat(0, -1, 21, 21, "#ffc21a"); flat(0, -1, 15, 15, "#ffdb6b"); starPath(0, -1, 9); ctx.fillStyle = "#e09a00"; ctx.fill(); break;
                default: flat(-10, -10, 13, 13, "#ff8a1f"); flat(-10, -10, 6, 6, "#fff3dc"); ctx.save(); ctx.rotate(Math.PI / 4); box(-2, -4, 34, 8, 3, "#ff8a1f"); box(20, 0, 7, 13, 2, "#ff8a1f"); ctx.restore(); break;
            }
            ctx.restore();
        }

        // ---------- the eight pictures in the yard (220 x 190 around (0, 0)) ----------
        public static void icon(string id)
        {
            flat(0, 84, 104, 13, "rgba(170,100,20,.28)"); flat(0, 78, 98, 13, "#e6a95a"); flat(0, 75, 96, 12, "#ffe3a8");
            switch (id)
            {
                case "crane": ctx.save(); ctx.translate(38, 34); wall(108, 80, "#bfe9ff"); ctx.translate(-26, -8); window("heart", 17, "#ff6fa8"); ctx.translate(52, 0); window("star", 16, "#ffc21a"); ctx.restore(); crane(-62, -36, 62, 92, 76, "🐻"); hook(40, -64, -34, 60); ctx.save(); ctx.translate(40, -14); ctx.rotate(0.12); window("square", 17, "#3cc46e"); ctx.restore(); break;
                case "wreck": ctx.save(); ctx.translate(-26, 5); ctx.scale(0.38, 0.38); oldHouse(); ctx.restore(); line("#7f8ba8", 6, 82, -92, 62, -26); ball(58, -8, 26, 26, "#a3b0cc", "#5b6785", "#363f5c"); flat(48, -20, 6, 4, "rgba(255,255,255,.7)", -0.6); break;
                case "blocks": foreach (var (x, y, w, h, c, r) in new[] { (-46.0, 52.0, 2, 1, "#ff5a4e", 0.0), (22.0, 52.0, 2, 1, "#3d8bff", 0.0), (-12.0, 18.0, 2, 1, "#ffc21a", 0.0), (-62.0, 18.0, 1, 1, "#a066ff", 0.0), (40.0, -34.0, 1, 2, "#3cc46e", 0.35) }) { ctx.save(); ctx.translate(x, y); ctx.rotate(r); var l = new List<(int, int)>(); for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) l.Add((i, j)); brick(l, w, h, 34, c); ctx.restore(); } ctx.save(); ctx.translate(-26, -28); buddyFace(30); ctx.restore(); break;
                case "rocket": { ctx.save(); ctx.translate(0, 84); ctx.scale(0.4, 0.4); var k = new Kit(); rocketKit(k, 0); foreach (var p in k.parts) { ctx.save(); ctx.translate(p.x, p.y); p.paint(); ctx.restore(); } ctx.restore(); foreach (var d in new[] { -1, 1 }) { flat(d * 52, 74, 24, 13, "#ffffff"); flat(d * 74, 78, 16, 9, "#eef4ff"); } break; }
                case "trace": ctx.save(); ctx.rotate(-0.05); box(-84, -84, 156, 156, 16, "#2f6fd6"); box(-84, -88, 156, 154, 16, "#4f9ff2"); ctx.translate(-6, -10); ctx.scale(0.46, 0.46); planPath(PLANS[2].p); ctx.lineJoin = "round"; ctx.lineWidth = 13; ctx.strokeStyle = "#ffffff"; ctx.setLineDash(new[] { 22.0, 20.0 }); ctx.stroke(); ctx.setLineDash(new double[0]); ctx.restore(); ctx.save(); ctx.translate(74, 10); ctx.rotate(0.55); drawCrayon(0, 0, 25, 96, "#ffb21f", false); ctx.restore(); break;
                case "fix": ctx.save(); ctx.translate(-36, 6); ctx.scale(0.5, 0.5); kennel("#3d8bff"); ctx.restore(); hammer(38, 26, 0.52, 0.5); break;
                case "road": box(-88, -66, 176, 136, 14, "#6fc23a"); foreach (var (x, y, d) in new[] { (-58.0, 34.0, "EW"), (0.0, 34.0, "NW"), (0.0, -24.0, "ES"), (58.0, -24.0, "EW") }) { ctx.save(); ctx.translate(x, y); roadTile(d, 58); ctx.restore(); } tree(-60, 2, 34); topCar(-50, 34, 50, 0, "#ff5a4e", "🐱"); cottage(58, 72, 62, "#ffe08a", "#ff5a4e", "#3d8bff"); break;
                case "dig": flat(-62, 74, 44, 32, "#e9aa4c"); flat(-66, 70, 34, 26, "#ffcf7a"); digger(42, 78, 0.68, -128, -46, true, "🐸", 0.2); break;
            }
        }
        static void buddyFace(double r) { drawBuddy(KINDS[4], "heart", r, 1.5); }
        public static void planPath(double[] p) { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) if (i == 0) ctx.moveTo(p[0], p[1]); else ctx.lineTo(p[i], p[i + 1]); ctx.closePath(); }
    }
}
