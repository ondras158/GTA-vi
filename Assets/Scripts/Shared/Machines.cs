using System;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>The big machines of the building games and the old house they knock down.</summary>
    public static partial class BuildArt
    {
        const string STEEL = "#dfe6f4", STEEL2 = "#9aa7c4", IRON = "#5b6785", DARK = "#2f2a44";
        // ---------- machine parts ----------
        /// <summary>Crawler tracks standing at y: the links run along with spin.</summary>
        static void tracks(double x, double y, double w, double h, double spin, string rim = "#ffc83a")
        {
            double r = h / 2, run = w - h; box(x, y - h, w, h, r, DARK); double step = 15, off = ((spin * 9) % step + step) % step;
            for (double q = -step; q < run + step; q += step) { double u = q + off, v = q + step - off; if (u > -4 && u < run - 5) box(x + r + u, y - h - 3, 10, 8, 2.5, "#4d4468"); if (v > -4 && v < run - 5) box(x + r + v, y - 6, 10, 8, 2.5, "#4d4468"); }
            foreach (var d in new[] { 0, 1 }) for (int i = 0; i < 4; i++) { double a = (d == 0 ? Math.PI / 2 : -Math.PI / 2) + (i + off / step) * Math.PI / 4, cx = d == 0 ? x + r : x + w - r; ctx.save(); ctx.translate(cx + Math.cos(a) * (r - 1), y - r + Math.sin(a) * (r - 1)); ctx.rotate(a); box(-4, -5, 8, 10, 2.5, "#4d4468"); ctx.restore(); }
            box(x + 7, y - h + 7, w - 14, h - 14, r - 7, "#6a6190"); box(x + r, y - h * 0.66, run, h * 0.3, h * 0.12, dk(rim, 0.22)); box(x + r, y - h * 0.68, run, h * 0.24, h * 0.12, rim);
            for (int i = 1; i < 4; i++) { double cx = x + r + run * i / 4; flat(cx, y - h * 0.24, h * 0.15, h * 0.15, "#3a3350"); flat(cx, y - h * 0.25, h * 0.1, h * 0.1, STEEL2); }
            foreach (var cx in new[] { x + r, x + w - r }) { flat(cx, y - r, r - 9, r - 9, dk(rim, 0.25)); flat(cx, y - r - 1, r - 11, r - 11, rim); for (int i = 0; i < 6; i++) { double a = -spin * 0.55 + i * TAU / 6; flat(cx + Math.cos(a) * (r - 16), y - r + Math.sin(a) * (r - 16), 2.4, 2.4, dk(rim, 0.4)); } flat(cx, y - r, 5, 5, dk(rim, 0.3)); flat(cx - 1, y - r - 1.5, 3, 3, "#fff3c4"); }
        }
        /// <summary>A hydraulic cylinder between two joints: the shiny rod slides out of the barrel.</summary>
        static void piston(double x0, double y0, double x1, double y1, double w = 9, double barrel = 74)
        {
            double d = Math.max(1, Math.hypot(x1 - x0, y1 - y0)), k = Math.min(0.85, barrel / d), mx = x0 + (x1 - x0) * k, my = y0 + (y1 - y0) * k;
            line("#8794b4", w * 0.6, mx, my, x1, y1); line("#ffffff", w * 0.25, mx, my - w * 0.1, x1, y1 - w * 0.1); line("#4a5472", w, x0, y0, mx, my); line("#7e8bab", w * 0.35, x0, y0 - w * 0.2, mx, my - w * 0.2); flat(mx, my, w * 0.62, w * 0.62, "#3b4360"); pin(x0, y0, w * 0.6); pin(x1, y1, w * 0.6);
        }
        static void pin(double x, double y, double r) { flat(x, y + r * 0.15, r, r, "#4a5472"); flat(x, y, r * 0.8, r * 0.8, STEEL2); flat(x - r * 0.15, y - r * 0.15, r * 0.35, r * 0.35, "#ffffff"); }
        static void hazard(double x, double y, double w, double h, double r = 3)
        {
            ctx.save(); rrect(ctx, x, y, w, h, r); ctx.clip(); box(x, y, w, h, 0.1, "#ffd23f"); for (double q = x - h; q < x + w; q += h * 1.5) poly("#3a3350", 0, q, y + h, q + h * 0.75, y + h, q + h * 1.75, y, q + h, y); ctx.restore();
        }
        /// <summary>Little clouds from an exhaust pipe.</summary>
        static void smoke(double x, double y, double s)
        {
            for (int i = 0; i < 4; i++) { double k = (t * 0.6 + i / 4.0) % 1; ctx.save(); ctx.globalAlpha *= (1 - k) * 0.65; double r = s * (0.35 + k * 0.9); flat(x + k * s * 1.5 + Math.sin(t * 2 + i * 2) * s * 0.2, y - k * s * 3.4, r, r, i % 2 == 0 ? "#f4f7fd" : "#dbe3f0"); ctx.restore(); }
        }
        static void beacon(double x, double y)
        {
            double k = 0.5 + 0.5 * Math.sin(t * 7); ctx.save(); ctx.globalAlpha *= 0.1 + 0.22 * k; flat(x, y - 6, 18, 18, "#ffc450"); flat(x, y - 6, 12, 12, "#ffc450"); ctx.restore(); box(x - 8, y - 3, 16, 6, 2, "#5b6785"); ctx.beginPath(); ctx.arc(x, y - 3, 7.5, Math.PI, TAU); ctx.closePath(); ctx.fillStyle = k > 0.5 ? "#ffcf5a" : "#ff8a1f"; ctx.fill(); flat(x - 2.5, y - 6.5, 1.8, 2.6, "rgba(255,255,255,.8)");
        }
        /// <summary>A driver's cabin with an animal behind the glass.</summary>
        static void cabin(double x, double y, double w, double h, string e, string c)
        {
            box(x, y, w, h, 15, dk(c, 0.2)); vbox(x, y, w, h - 5, 15, lt(c, 0.35), c); double gx = x + 9, gy = y + 12, gw = w - 18, gh = h - 34; box(gx - 3, gy - 3, gw + 6, gh + 6, 12, dk(c, 0.28)); vbox(gx, gy, gw, gh, 9, "#8fd6ff", "#dff5ff");
            ctx.save(); rrect(ctx, gx, gy, gw, gh, 9); ctx.clip(); box(gx + gw * 0.3, gy + gh * 0.62, gw * 0.9, gh, 10, "#7a86a6"); builder(e, gx + gw * 0.5, gy + gh * 0.6 + Math.sin(t * 5) * 1.2, gw * 0.92, "#ff8a1f"); poly("rgba(255,255,255,.34)", 0, gx + gw * 0.62, gy, gx + gw * 0.84, gy, gx + gw * 0.42, gy + gh, gx + gw * 0.2, gy + gh); poly("rgba(255,255,255,.22)", 0, gx + gw * 0.92, gy, gx + gw, gy, gx + gw * 0.58, gy + gh, gx + gw * 0.5, gy + gh); ctx.restore();
            box(x + w * 0.62, y + h - 17, w * 0.24, 6, 3, dk(c, 0.3)); box(x - 9, y - 8, w + 20, 16, 8, dk(c, 0.2)); box(x - 9, y - 10, w + 20, 13, 6.5, lt(c, 0.4)); beacon(x + w * 0.68, y - 10);
        }
        static void lamp(double x, double y) { box(x - 3, y - 9, 13, 18, 5, "#5b6785"); box(x - 5, y - 7, 8, 14, 4, "#fff6c4"); }

        // ---------- bulldozer ----------
        /// <summary>A bulldozer looking left, about 260 wide; its blade is at x - 140, the ground at y.</summary>
        public static void dozer(double x, double y, double s, double spin, string e)
        {
            const string C = "#ff9a2a"; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); double bob = Math.sin(spin * 4) * 1.3;
            // ripper behind
            line("#4a5472", 12, 84, -44, 118, -48, 122, -14); poly(STEEL2, 0, 115, -18, 129, -18, 114, 4);
            ctx.save(); ctx.translate(0, bob); ctx.rotate(Math.sin(spin * 3) * 0.006);
            smoke(-22, -138, 11); box(-28, -138, 12, 44, 4, "#4a5472"); box(-31, -141, 18, 8, 3, "#7e8bab");
            // hood and rear
            box(-66, -98, 160, 62, 17, dk(C, 0.2)); vbox(-66, -98, 160, 55, 17, "#ffc36a", C); box(-66, -58, 160, 8, 2, dk(C, 0.12)); box(-60, -94, 60, 7, 3.5, "rgba(255,255,255,.5)"); hazard(58, -88, 28, 20, 4);
            box(-74, -92, 14, 46, 5, "#4a5472"); for (int i = 0; i < 4; i++) box(-72, -87 + i * 10, 10, 4, 2, "#8794b4"); for (int i = 0; i < 3; i++) box(-44 + i * 13, -82, 7, 24, 3.5, dk(C, 0.25)); lamp(-70, -101);
            cabin(-2, -190, 90, 106, e, C); ctx.restore();
            tracks(-64, 0, 168, 50, -spin * 2, C);
            // push arm, piston and the blade
            double lift = Math.sin(spin * 2.3) * 1.5; line(dk(C, 0.3), 17, 14, -25, -98, -22 + lift); line(C, 11, 14, -27, -98, -24 + lift); pin(14, -26, 8); piston(-54, -74, -106, -56 + lift, 10, 40);
            ctx.save(); ctx.translate(0, lift); ctx.beginPath(); ctx.moveTo(-118, -104); ctx.quadraticCurveTo(-90, -48, -140, 3); ctx.lineTo(-154, 3); ctx.quadraticCurveTo(-116, -48, -136, -104); ctx.closePath(); ctx.fillStyle = lin(-150, 0, -100, 0, "#ffffff", STEEL, "#8794b4"); ctx.fill();
            ctx.beginPath(); ctx.moveTo(-118, -104); ctx.quadraticCurveTo(-90, -48, -140, 3); ctx.lineTo(-132, 3); ctx.quadraticCurveTo(-80, -48, -108, -104); ctx.closePath(); ctx.fillStyle = "#6b7898"; ctx.fill(); box(-142, -112, 40, 13, 6, "#ffc36a"); poly("#4a5472", 0, -160, 5, -136, -8, -130, 5); foreach (var q in new[] { -78, -52, -26 }) flat(-104 - Math.abs(q + 52) * 0.35, q, 3.4, 3.4, "#dfe6f4"); ctx.restore(); ctx.restore();
        }

        // ---------- dump truck ----------
        static void wheel(double x, double y, double r, double spin, string rim = "#ffc83a")
        {
            flat(x, y, r, r, DARK); for (int i = 0; i < 12; i++) { double a = spin + i * TAU / 12; flat(x + Math.cos(a) * r * 0.95, y + Math.sin(a) * r * 0.95, r * 0.13, r * 0.13, DARK); } flat(x, y, r * 0.84, r * 0.84, "#4d4468"); flat(x, y, r * 0.58, r * 0.58, dk(rim, 0.2)); flat(x, y - r * 0.04, r * 0.52, r * 0.52, rim);
            for (int i = 0; i < 5; i++) { double a = spin + i * TAU / 5; flat(x + Math.cos(a) * r * 0.32, y + Math.sin(a) * r * 0.32, r * 0.08, r * 0.08, dk(rim, 0.35)); } flat(x, y, r * 0.14, r * 0.14, dk(rim, 0.25)); flat(x - r * 0.2, y - r * 0.28, r * 0.16, r * 0.08, "rgba(255,255,255,.7)", -0.5);
        }
        /// <summary>A dump truck looking left, about 250 wide. load = 0 to 1 sand in the back.</summary>
        public static void truck(double x, double y, double s, double spin, double load, string e, string c = "#3d8bff")
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.save(); ctx.translate(0, Math.sin(spin * 4) * 1.2); box(-118, -50, 240, 16, 6, "#4a5472"); box(-22, -40, 32, 18, 6, STEEL2); box(-22, -40, 32, 6, 3, STEEL);
            if (load > 0) { ctx.save(); ctx.beginPath(); ctx.rect(-40, -200, 170, 160); ctx.clip(); Scenes.ball(44, -92, 74, 14 + load * 46, "#ffe6a8", "#ffc96a", "#e0a045"); Scenes.ball(16, -92, 42, 10 + load * 30, "#ffe6a8", "#ffd07a", "#e6ab52"); ctx.restore(); }
            shape(lin(0, -104, 0, -44, "#ffe07a", "#ffae1f"), -38, -104, 128, -104, 112, -44, -28, -44); poly("rgba(190,110,0,.22)", 0, -30, -56, 115, -56, 112, -44, -28, -44); for (int i = 0; i < 4; i++) { box(-16 + i * 34, -98, 11, 52, 4, "#e8940c"); box(-16 + i * 34, -98, 4, 50, 2, "#ffcf5a"); } box(-46, -112, 182, 15, 7, "#e8940c"); box(-46, -114, 182, 13, 6.5, "#ffe58a"); hazard(100, -62, 14, 14, 3);
            box(-126, -134, 82, 98, 18, dk(c, 0.2)); vbox(-126, -134, 82, 90, 18, lt(c, 0.45), c); box(-117, -125, 58, 50, 11, dk(c, 0.3)); vbox(-115, -123, 54, 46, 9, "#8fd6ff", "#dff5ff"); ctx.save(); rrect(ctx, -115, -123, 54, 46, 9); ctx.clip(); Toon.face(e, -87, -96, 48); poly("rgba(255,255,255,.32)", 0, -84, -124, -70, -124, -92, -76, -106, -76); ctx.restore();
            box(-126, -68, 82, 6, 2, "#ffffff"); box(-60, -72, 12, 5, 2.5, dk(c, 0.35)); lamp(-121, -55); box(-134, -44, 34, 13, 6, STEEL2); box(-134, -46, 34, 9, 4.5, STEEL); box(-52, -152, 9, 40, 4, "#7e8bab"); smoke(-47, -154, 8); ctx.restore();
            foreach (var wx in new[] { -80.0, 34.0, 88.0 }) { ctx.beginPath(); ctx.arc(wx, -24, 29, Math.PI, TAU); ctx.closePath(); ctx.fillStyle = "#3a3350"; ctx.fill(); wheel(wx, -23, 24, -spin * 2, "#ffffff"); } ctx.restore();
        }

        // ---------- excavator ----------
        /// <summary>An excavator looking left: the bucket is at (bx, by) in its own units, the ground at y.</summary>
        public static void digger(double x, double y, double s, double bx, double by, bool full, string e, double curl = 0)
        {
            const string C = "#ffbe2e"; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); tracks(-80, 0, 172, 50, 0, C); ctx.translate(0, Math.sin(t * 24) * 0.5); box(-30, -66, 64, 20, 7, "#4a5472"); box(-22, -66, 48, 7, 3, "#7e8bab");
            // two-part arm: solve the elbow from the bucket's position
            double sx = -40, sy = -92, dx = bx - sx, dy = by - 26 - sy, L1 = 150, L2 = 130, d = Math.min(L1 + L2 - 4, Math.max(40, Math.hypot(dx, dy))), a0 = Math.atan2(dy, dx), a1 = Math.acos(Math.max(-1, Math.min(1, (L1 * L1 + d * d - L2 * L2) / (2 * L1 * d))));
            double A = a0 + a1, ex = sx + Math.cos(A) * L1, ey = sy + Math.sin(A) * L1, hx = sx + Math.cos(a0) * d, hy = sy + Math.sin(a0) * d, B = Math.atan2(hy - ey, hx - ex);
            // the pistons lie on the outer side of the bent boom
            (double x, double y) on(double u, double v) => (sx + Math.cos(A) * u - Math.sin(A) * v, sy + Math.sin(A) * u + Math.cos(A) * v); (double x, double y) st(double u, double v) => (ex + Math.cos(B) * u - Math.sin(B) * v, ey + Math.sin(B) * u + Math.cos(B) * v);
            var m = on(84, 6); piston(-62, -70, m.x, m.y, 12, 58);
            ctx.save(); ctx.translate(ex, ey); ctx.rotate(B); void stick(double g, Paint p) { ctx.beginPath(); ctx.moveTo(-30, -7 + g); ctx.quadraticCurveTo(-4, -20 + g, 34, -13 + g); ctx.lineTo(L2, -7 + g); ctx.lineTo(L2, 7 - g); ctx.lineTo(20, 15 - g); ctx.quadraticCurveTo(-10, 17 - g, -30, 4 - g); ctx.closePath(); ctx.fillStyle = p; ctx.fill(); } stick(0, dk(C, 0.24)); stick(3, lin(0, -14, 0, 14, "#ffe58a", C)); box(34, -5, 60, 4, 2, "rgba(255,255,255,.55)"); ctx.restore();
            ctx.save(); ctx.translate(sx, sy); ctx.rotate(A); void boom(double g, Paint p) { ctx.beginPath(); ctx.moveTo(-10, -13 + g); ctx.quadraticCurveTo(76, -44 + g * 1.3, L1 + 8, -12 + g); ctx.quadraticCurveTo(L1 + 18, g * 0.3, L1 + 8, 12 - g); ctx.quadraticCurveTo(76, -4 - g * 1.3, -10, 15 - g); ctx.quadraticCurveTo(-20, 0, -10, -13 + g); ctx.closePath(); ctx.fillStyle = p; ctx.fill(); } boom(0, dk(C, 0.24)); boom(3.5, lin(0, -32, 0, 12, "#ffe88f", C)); ctx.beginPath(); ctx.moveTo(18, -17); ctx.quadraticCurveTo(76, -34, 128, -15); ctx.lineWidth = 4; ctx.lineCap = "round"; ctx.strokeStyle = "rgba(255,255,255,.6)"; ctx.stroke(); hazard(102, -15, 26, 13, 3); ctx.restore();
            var p0 = on(62, -28); var p1 = st(-24, -3); piston(p0.x, p0.y, p1.x, p1.y, 11, 52); pin(ex, ey, 11);
            // bucket
            var q0 = st(38, -14); double cc = Math.cos(curl), cs = Math.sin(curl); double lx = hx + 22 * cc - 2 * cs, ly = hy + 22 * cs + 2 * cc; piston(q0.x, q0.y, lx, ly, 8, 44);
            ctx.save(); ctx.translate(hx, hy); ctx.rotate(curl); if (full) { Scenes.ball(-6, 8, 34, 20, "#ffe6a8", "#ffc96a", "#e0a045"); flat(-14, -4, 9, 5, "#ffe6a8"); }
            ctx.beginPath(); ctx.moveTo(-42, 4); ctx.lineTo(33, 0); ctx.quadraticCurveTo(42, 38, 8, 50); ctx.quadraticCurveTo(-28, 52, -42, 4); ctx.closePath(); ctx.fillStyle = "#4a5472"; ctx.fill(); ctx.beginPath(); ctx.moveTo(-37, 7); ctx.lineTo(29, 4); ctx.quadraticCurveTo(36, 34, 7, 45); ctx.quadraticCurveTo(-24, 46, -37, 7); ctx.closePath(); ctx.fillStyle = lin(0, 4, 0, 46, "#aab6d2", "#6b7898"); ctx.fill();
            box(-43, 0, 78, 9, 4, "#4a5472"); box(-42, 0, 75, 5, 2.5, STEEL2); for (int i = 0; i < 2; i++) line("rgba(255,255,255,.35)", 4, -12 + i * 17, 16, -4 + i * 15, 36); for (int i = 0; i < 4; i++) poly(STEEL, 0, -46 + i * 9, 8, -37 + i * 9, 6, -47 + i * 8, -8); pin(0, 0, 9); pin(22, 2, 6); ctx.restore();
            // the house of the machine
            box(-72, -140, 172, 80, 22, dk(C, 0.2)); vbox(-72, -140, 172, 72, 22, "#ffe07a", C); box(-72, -84, 172, 9, 2, "#3a3350"); smoke(56, -166, 11); box(50, -166, 12, 34, 4, "#4a5472"); box(47, -169, 18, 8, 3, "#7e8bab"); box(66, -138, 38, 76, 17, "#4a5472"); vbox(66, -138, 38, 69, 17, "#aab6d2", "#6b7898"); hazard(73, -84, 26, 15, 3); for (int i = 0; i < 3; i++) box(34 + i * 10, -126, 5, 30, 2.5, dk(C, 0.25)); box(28, -134, 34, 4, 2, "rgba(255,255,255,.6)");
            cabin(-70, -188, 90, 112, e, C); ctx.restore();
        }

        // ---------- demolition crane ----------
        /// <summary>The crane with a lattice boom; (tx, ty) is the tip where the chain hangs.</summary>
        public static void wrecker(double x, double y, double s, double tx, double ty, string e, double spin)
        {
            const string C = "#ff6b5c"; double px = x - 34 * s, py = y - 86 * s; ctx.save(); ctx.translate(px, py); ctx.scale(s, s); double L = Math.hypot(tx - px, ty - py) / s; ctx.rotate(Math.atan2(ty - py, tx - px));
            double wd(double u) => 17 - 9 * u / L; double st = 26; for (double u = 6; u < L - 8; u += st) { double v = Math.min(L - 4, u + st); line(dk("#ffc83a", 0.12), 4, u, -wd(u), v, wd(v)); line("#ffd65c", 4, u, wd(u), v, -wd(v)); }
            line("#e8940c", 8, 0, 17, L, 8); line("#ffc83a", 5, 0, 16, L, 7); line("#e8940c", 8, 0, -17, L, -8); line("#ffe07a", 5, 0, -18, L, -9); flat(L, 0, 15, 15, "#4a5472"); flat(L, 0, 10, 10, STEEL2); flat(L, 0, 4, 4, "#4a5472"); ctx.restore();
            // the rope that holds the boom
            line("#5b6785", 3 * s, x + 68 * s, y - 164 * s, tx, ty);
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); tracks(-84, 0, 178, 50, spin, "#ffc83a"); ctx.translate(0, Math.sin(t * 22) * 0.4); box(-28, -64, 62, 18, 6, "#4a5472"); box(-70, -136, 170, 76, 20, dk(C, 0.2)); vbox(-70, -136, 170, 68, 20, "#ff9a8c", C); box(-70, -82, 170, 9, 2, "#ffffff"); smoke(38, -160, 11); box(32, -160, 12, 32, 4, "#4a5472"); box(29, -163, 18, 8, 3, "#7e8bab"); line("#4a5472", 7, 50, -132, 68, -130 - 34, 84, -132); pin(68, -164, 7);
            box(64, -134, 40, 74, 16, "#4a5472"); vbox(64, -134, 40, 67, 16, "#aab6d2", "#6b7898"); hazard(71, -80, 27, 15, 3); flat(46, -106, 15, 15, "#4a5472"); flat(46, -106, 10, 10, STEEL2); for (int i = 0; i < 3; i++) { double a = spin + i * TAU / 3; line("#4a5472", 3, 46, -106, 46 + Math.cos(a) * 9, -106 + Math.sin(a) * 9); }
            cabin(-68, -182, 88, 108, e, C); ctx.restore();
        }
        public static void chain(double x0, double y0, double x1, double y1, double s)
        {
            double d = Math.hypot(x1 - x0, y1 - y0), a = Math.atan2(y1 - y0, x1 - x0); int n = (int)Math.max(2, Math.round(d / (15 * s))); double st = d / n; ctx.save(); ctx.translate(x0, y0); ctx.rotate(a);
            for (int i = 0; i < n; i++) { double u = (i + 0.5) * st; if (i % 2 == 0) { ctx.beginPath(); ctx.ellipse(u, 0, st * 0.66, 5.6 * s, 0, 0, TAU); ctx.lineWidth = 3.6 * s; ctx.strokeStyle = "#5b6785"; ctx.stroke(); } else { line("#9aa7c4", 5 * s, u - st * 0.5, 0, u + st * 0.5, 0); line("#e4eaf6", 1.6 * s, u - st * 0.4, -s, u + st * 0.4, -s); } } ctx.restore();
        }
        /// <summary>The iron ball with a warning belt; rot tilts it with its chain.</summary>
        public static void wreckBall(double x, double y, double r, double rot)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); box(-r * 0.24, -r * 1.24, r * 0.48, r * 0.42, r * 0.1, "#4a5472"); ctx.beginPath(); ctx.arc(0, -r * 1.3, r * 0.17, 0, TAU); ctx.lineWidth = r * 0.12; ctx.strokeStyle = "#7e8bab"; ctx.stroke(); flat(0, 0, r, r, "#363f5c");
            var g = ctx.createRadialGradient(-r * 0.3, -r * 0.35, r * 0.05, -r * 0.1, -r * 0.1, r * 1.1); g.addColorStop(0, "#c3cde4"); g.addColorStop(0.35, "#7a87a8"); g.addColorStop(1, "#3a4362"); ctx.beginPath(); ctx.arc(0, 0, r * 0.985, 0, TAU); ctx.fillStyle = g; ctx.fill();
            ctx.save(); ctx.beginPath(); ctx.arc(0, 0, r * 0.985, 0, TAU); ctx.clip(); void belt(double o, double w, string c) { ctx.beginPath(); ctx.moveTo(-r * 1.1, -r * 0.08 + o); ctx.quadraticCurveTo(0, r * 0.36 + o, r * 1.1, -r * 0.08 + o); ctx.lineWidth = w; ctx.strokeStyle = c; ctx.stroke(); } belt(0, r * 0.42, "#2f3650"); belt(0, r * 0.32, "#ffc83a"); for (int i = -3; i <= 3; i++) { double u = i * r * 0.32, v = r * (0.14 - 0.2 * (u / r) * (u / r)); poly("#3a3350", 0, u - r * 0.13, v + r * 0.17, u + r * 0.01, v + r * 0.17, u + r * 0.15, v - r * 0.17, u + r * 0.01, v - r * 0.17); }
            ctx.beginPath(); ctx.arc(-r * 0.22, -r * 0.3, r * 1.12, 0, TAU); ctx.lineWidth = r * 0.42; ctx.strokeStyle = "rgba(30,34,60,.28)"; ctx.stroke(); ctx.restore(); flat(-r * 0.4, -r * 0.48, r * 0.25, r * 0.14, "rgba(255,255,255,.8)", -0.7); flat(-r * 0.62, -r * 0.16, r * 0.07, r * 0.05, "rgba(255,255,255,.6)", -0.7); ctx.restore();
        }

        // ---------- demolition ----------
        /// <summary>A comic flash where something hit; k = 0 to 1.</summary>
        public static void bang(double x, double y, double r, double k)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(0.3); ctx.globalAlpha *= Math.min(1, (1 - k) * 2.5); double z = r * (0.45 + 0.75 * Math.sqrt(k)); foreach (var (m, c) in new[] { (1.0, "#ff8a1f"), (0.8, "#ffd23f"), (0.52, "#ffffff") }) { ctx.beginPath(); for (int i = 0; i < 20; i++) { double q = z * m * (i % 2 == 0 ? 1 + (i * 7 % 5) * 0.07 : 0.6), a = i * TAU / 20; if (i == 0) ctx.moveTo(Math.cos(a) * q, Math.sin(a) * q); else ctx.lineTo(Math.cos(a) * q, Math.sin(a) * q); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } ctx.restore();
        }
        /// <summary>Small pieces that fly off the house, up to 46 x 26 around (0, 0).</summary>
        public static void bit(int k)
        {
            if (k == 0) { chunk(-17, -10, 34, 20, 5, "#c9724e", 4); box(-12, -7, 10, 3, 1.5, "rgba(255,255,255,.4)"); }
            else if (k == 1) { ctx.beginPath(); ctx.moveTo(-15, -11); ctx.lineTo(15, -11); ctx.lineTo(15, 2); ctx.arc(0, 0, 15, 0.1, Math.PI - 0.1); ctx.lineTo(-15, -11); ctx.closePath(); ctx.fillStyle = lin(0, -11, 0, 13, "#e07a6a", "#b34a3e"); ctx.fill(); }
            else if (k == 2) { chunk(-23, -6, 46, 13, 4, "#c98a4e", 4); line("rgba(120,70,30,.45)", 1.5, -16, -2, 8, -2); bolt(17, -1, 2.4); }
            else if (k == 3) { poly("#a9e4ff", 0, -11, 9, -3, -12, 12, 4); poly("rgba(255,255,255,.75)", 0, -6, 5, -2, -7, 1, 4); }
            else { flat(0, 1, 13, 11, "#a08f7c"); flat(-1, -1, 12, 9, "#cdbda6"); flat(-5, -4, 4, 2.5, "#e9dcc8"); }
        }
        /// <summary>The house nobody lives in any more, 400 x 380 around (0, 0).</summary>
        public static void oldHouse()
        {
            // crooked chimney
            ctx.save(); ctx.translate(108, -140); ctx.rotate(0.07); box(-22, -34, 46, 92, 5, "#a35a40"); vbox(-22, -34, 42, 92, 5, "#d58a66", "#bb6c4b"); for (int r = 0; r < 5; r++) for (int i = 0; i < 2; i++) box(-18 + i * 20 + r % 2 * 6, -24 + r * 14, 14, 8, 2.5, "#a85c40"); box(-28, -46, 56, 16, 5, "#8a4a35"); box(-28, -47, 56, 11, 5, "#e09a78"); ctx.restore();
            // plaster wall with a shadow under the eaves and stones at the bottom
            box(-166, -62, 332, 250, 6, "#b98f66"); vbox(-166, -62, 332, 246, 6, "#f4e3c6", "#e3c69c"); hfill(-166, -62, 332, 246, 6, "rgba(255,255,255,.28)", "rgba(255,255,255,0)", "rgba(120,70,40,.2)"); vfill(-166, -56, 332, 40, "rgba(110,60,40,.38)", "rgba(110,60,40,0)");
            foreach (var (x, y, w, h) in new[] { (-162.0, 74.0, 74.0, 52.0), (94.0, -34.0, 66.0, 40.0), (92.0, 112.0, 72.0, 44.0), (-52.0, -36.0, 52.0, 26.0) })
            {   // plaster came off: bricks
                ctx.save(); ctx.beginPath(); ctx.moveTo(x + 8, y); ctx.lineTo(x + w * 0.45, y + 5); ctx.lineTo(x + w - 10, y - 2); ctx.lineTo(x + w, y + h * 0.4); ctx.lineTo(x + w - 8, y + h); ctx.lineTo(x + w * 0.5, y + h - 7); ctx.lineTo(x + 10, y + h); ctx.lineTo(x, y + h * 0.55); ctx.closePath(); ctx.fillStyle = "#a8623f"; ctx.fill(); ctx.clip(); for (int r = 0; r < 6; r++) for (int i = -1; i < 5; i++) box(x + i * 22 + r % 2 * 11, y + 2 + r * 11, 19, 8.5, 2, (r + i) % 3 == 0 ? "#dd9468" : "#cf7f55"); ctx.restore();
            }
            for (int i = 0; i < 9; i++) { double x = -170 + i * 38; box(x, 158, 37, 30, 9, "#8d8494"); vbox(x, 158, 36, 25, 9, i % 2 == 0 ? "#d2cad6" : "#c2b9c8", "#aaa0b2"); }
            foreach (var x in new[] { -86.0, 86.0 })
            {   // broken windows under planks, one shutter hanging loose
                if (x < 0) { ctx.save(); ctx.translate(x - 52, -20); ctx.rotate(0.13); chunk(-12, 0, 26, 88, 5, "#6f9a8d", 4); for (int i = 0; i < 6; i++) box(-7, 9 + i * 12, 16, 5, 2, "#55796e"); ctx.restore(); }
                box(x - 48, -18, 96, 90, 9, "#8a6a4e"); vbox(x - 48, -18, 96, 84, 9, "#c9a57e", "#a98259"); vbox(x - 38, -8, 76, 66, 5, "#2f3a5c", "#4e5f8a"); poly("#8fd6f5", 0, x - 38, 58, x - 38, 6, x - 20, 26, x - 12, 14, x - 2, 58); poly("#bfeaff", 0, x + 38, -8, x + 4, -8, x + 13, 10, x + 24, 4, x + 38, 30); poly("rgba(255,255,255,.6)", 0, x - 34, 54, x - 34, 26, x - 22, 40); box(x - 3, -8, 6, 66, 2, "#a98259"); box(x - 56, 64, 112, 12, 5, "#8a6a4e"); box(x - 56, 62, 112, 10, 5, "#dcbb92");
                ctx.save(); ctx.translate(x, 24); ctx.rotate(x > 0 ? 0.33 : -0.27); chunk(-66, -11, 132, 23, 6, "#d0935a", 5); line("rgba(120,70,30,.4)", 2, -44, -3, 6, -4); line("rgba(120,70,30,.4)", 2, 10, 3, 48, 2); bolt(-55, -1); bolt(55, -1); ctx.restore();
            }
            // spider web in the corner
            for (int i = 0; i < 4; i++) { double a = 0.12 + i * 0.45; line("rgba(255,255,255,.75)", 1.6, -158, -50, -158 + Math.cos(a) * 42, -50 + Math.sin(a) * 42); } foreach (var r in new[] { 16.0, 27.0, 38.0 }) { ctx.beginPath(); for (int i = 0; i < 4; i++) { double a = 0.12 + i * 0.45, X = -158 + Math.cos(a) * r, Y = -50 + Math.sin(a) * r; if (i == 0) ctx.moveTo(X, Y); else ctx.quadraticCurveTo(-158 + Math.cos(a - 0.22) * r * 0.85, -50 + Math.sin(a - 0.22) * r * 0.85, X, Y); } ctx.lineWidth = 1.6; ctx.strokeStyle = "rgba(255,255,255,.75)"; ctx.stroke(); }
            // the door off its hinge
            box(-48, 62, 96, 126, 8, "#6b4a3a"); ctx.save(); ctx.translate(3, 126); ctx.rotate(0.07); door(78, 124, "#7f9a5b"); for (int i = -1; i < 2; i++) line("rgba(50,70,30,.3)", 2.5, i * 19, -28, i * 19, 56); ctx.restore(); ctx.save(); ctx.translate(0, 124); ctx.rotate(-0.24); chunk(-58, -11, 116, 22, 6, "#d0935a", 5); bolt(-47, -1); bolt(47, -1); ctx.restore(); box(-56, 178, 112, 12, 5, "#9c92a4");
            foreach (var p in new[] { new[] { -18.0, -58, -8, -40, -16, -26, 0, -8 }, new[] { 142.0, 30, 132, 50, 146, 66, 136, 92 }, new[] { -128.0, 134, -118, 118, -124, 104 }, new[] { 60.0, 92, 70, 108, 62, 122, 74, 142 } }) { line("#a07a50", 3.4, p); }
            // roof with holes to the rafters and moss
            ctx.save(); ctx.translate(0, -118); roof(396, 136, 160, "#cf5f50"); foreach (var (x, y, w) in new[] { (34.0, -36.0, 52.0), (-122.0, 14.0, 44.0) }) { poly("#4a2c30", 0, x, y + 6, x + w * 0.4, y - 5, x + w, y + 3, x + w * 0.88, y + 32, x + w * 0.5, y + 28, x + w * 0.16, y + 36); line("#a5673f", 6, x + w * 0.3, y + 1, x + w * 0.24, y + 30); line("#a5673f", 6, x + w * 0.7, y + 2, x + w * 0.68, y + 27); }
            foreach (var (x, y, w) in new[] { (-60.0, 48.0, 34.0), (118.0, 46.0, 26.0), (-20.0, -62.0, 22.0) }) { flat(x, y, w, 8, "#5f9e4a"); flat(x - w * 0.3, y - 3, w * 0.5, 6, "#83c25c"); } ctx.restore();
            ctx.save(); ctx.translate(182, -52); ctx.rotate(0.5); box(-3, 0, 9, 62, 4, "#7e8bab"); box(-3, 0, 4, 60, 2, "#b9c4dc"); ctx.restore();
            foreach (var (x, k) in new[] { (-160.0, 1.0), (-66.0, 0.7), (72.0, 0.8), (152.0, 1.1) }) for (int i = -2; i < 3; i++) { ctx.beginPath(); ctx.moveTo(x + i * 6 * k - 4, 190); ctx.quadraticCurveTo(x + i * 7 * k, 172, x + i * 11 * k, 190 - (34 - Math.abs(i) * 7) * k); ctx.quadraticCurveTo(x + i * 8 * k + 4, 174, x + i * 6 * k + 5, 190); ctx.closePath(); ctx.fillStyle = i % 2 == 0 ? "#5fae45" : "#7fcb58"; ctx.fill(); }
        }
    }
}
