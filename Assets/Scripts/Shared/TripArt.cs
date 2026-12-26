using System;
using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>What makes every ride of the school bus different: the time of the year and of the day, places to go to and things on the road.</summary>
    public static partial class BuildArt
    {
        public const int SPRING = 0, EVENING = 1, AUTUMN = 2, WINTER = 3;
        /// <summary>How the town looks now. Pictures of the town carry it in their key.</summary>
        public static int season; static bool dark => season == EVENING; static bool snowy => season == WINTER;
        /// <summary>Colour of the season: spring and evening share the first one.</summary>
        static string S3(string spring, string autumn, string winter) => season == AUTUMN ? autumn : season == WINTER ? winter : spring;
        static readonly Dictionary<int, List<(double x, double y, double w, double h)>> panes = new Dictionary<int, List<(double, double, double, double)>>(); static int painting = -1;
        static void pane(double x, double y, double w, double h) { if (painting < 0) return; if (!panes.TryGetValue(painting, out var l)) panes[painting] = l = new List<(double, double, double, double)>(); l.Add((x, y, w, h)); }
        /// <summary>The lit windows of a house, laid over its darkened picture.</summary>
        static void houseLights(int k)
        {
            if (!panes.TryGetValue(k, out var l)) return; foreach (var (x, y, w, h) in l) glow(x + w / 2, y + h / 2, w * 1.25, h * 1.2, "255,205,110", 0.55);
            foreach (var (x, y, w, h) in l) { vbox(x, y, w, h, 3, "#fff3b0", "#ffc75a"); if (w < 60) { box(x + w / 2 - 1.7, y, 3.4, h, 0, "#8d6a62"); box(x, y + h * 0.46, w, 3.4, 0, "#8d6a62"); } }
        }
        /// <summary>Snow along the top of a roof made of two slanted lines.</summary>
        static void snowLine(double w, params double[] q) { if (!snowy) return; line("#c4dcf0", w, q); for (int i = 1; i < q.Length; i += 2) q[i] -= 3; line("#ffffff", w, q); }

        // ---------- sky ----------
        public static void tripSky()
        {
            double m = Math.min(W, H);
            if (dark) { ctx.fillStyle = lin(0, 0, 0, H * 0.7, "#2c3f9e", "#6a62c8", "#e39ac0", "#ffc9a0"); ctx.fillRect(0, 0, W, H); for (int i = 0; i < 46; i++) { double h1 = Math.abs(Math.sin(i * 12.9898) * 43758.5453) % 1, h2 = Math.abs(Math.sin(i * 78.233 + 1) * 12543.123) % 1, x = h1 * W, y = h2 * H * 0.45, r = (1.1 + i % 4 * 0.6) * U; flat(x, y, r, r, "rgba(255,250,215,.9)"); } }
            else if (season == AUTUMN) { vfill(0, 0, W, H, "#62bdf2", "#fff0d2"); glow(W * 0.75, H * 0.12, m * 0.6, m * 0.45, "255,240,200", 0.6); }
            else if (snowy) { vfill(0, 0, W, H, "#86c6f2", "#f3faff"); glow(W * 0.8, H * 0.1, m * 0.5, m * 0.4, "255,255,255", 0.7); }
            else { vfill(0, 0, W, H, "#4fbcff", "#e2f7ff"); glow(W * 0.8, H * 0.1, m * 0.5, m * 0.4, "255,255,255", 0.6); }
        }
        public static void moon(double x, double y, double r)
        {
            glow(x, y, r * 2.6, r * 2.6, "255,248,200", 0.6); ball(x, y, r, r, "#fffdf0", "#fff2b8", "#f0cf74"); foreach (var (u, v, q) in new[] { (0.5, -0.42, 0.13), (-0.55, 0.45, 0.1), (0.2, 0.66, 0.09) }) flat(x + u * r, y + v * r, q * r, q * r, "rgba(214,170,80,.35)");
            foreach (var d in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(x + d * r * 0.33, y - r * 0.1, r * 0.14, 0.15, Math.PI - 0.15); ctx.lineWidth = r * 0.07; ctx.lineCap = "round"; ctx.strokeStyle = INK; ctx.stroke(); flat(x + d * r * 0.58, y + r * 0.18, r * 0.15, r * 0.1, "rgba(255,120,90,.4)"); } ctx.beginPath(); ctx.arc(x, y + r * 0.16, r * 0.2, 0.3, Math.PI - 0.3); ctx.lineWidth = r * 0.07; ctx.strokeStyle = INK; ctx.stroke();
        }
        /// <summary>Leaves or snowflakes falling over the picture; a = 0 to 1.</summary>
        public static void falling(double a, double cam)
        {
            if (a <= 0.01 || season != AUTUMN && !snowy) return; int n = (int)((snowy ? 70 : 16) * a); double q = Math.min(W, H) / 720 + 0.25;
            for (int i = 0; i < n; i++)
            {
                double v = 0.055 + i % 5 * 0.012, y = (i * 0.137 + t * v * (snowy ? 1.6 : 1)) % 1.08 * H - 14, x = wrapTo(i * 0.618 * W * 1.3 - cam * (0.5 + i % 3 * 0.15) + Math.sin(t * 1.1 + i) * 22 * q, W + 60) - 30;
                if (snowy) { double r = (2.4 + i % 4 * 1.1) * q; flat(x, y, r, r, "rgba(255,255,255,.92)"); } else { double r = Math.sin(t * 1.6 + i * 2) * 1.2; flat(x, y, 8 * q, 4.4 * q, new[] { "#f0832c", "#e8543a", "#f7bf2f" }[i % 3], r); }
            }
        }
        /// <summary>Evening: everything drawn so far gets dark, then windows and lamps shine.</summary>
        public static void nightfall(double far, double k, double cam, double clear, double gap, int seed, double gy, Func<double, bool> free)
        {
            if (!dark) return; ctx.fillStyle = "rgba(34,30,104,.4)"; ctx.fillRect(0, 0, W, H); eachHouse(k, cam, clear, gap, (i, x) => { int n = (int)wrapTo(i * 5 + 2 + seed, 7); if (n < 6 && panes.ContainsKey(n)) stand("townlights" + n, 240, 300, x, far + 6 * k, 1.06 * k, () => houseLights(n)); });
        }
        public static void lampGlow(double gy, double k, double off, Func<double, bool> free)
        {
            if (!dark) return; double step = 620 * k; for (double x = -wrapTo(off - 300 * k, step); x < W + step; x += step) if (free(x)) { double u = x + 31 * k, y = gy - 230 * k; shape(lin(0, y, 0, gy - 40 * k, "rgba(255,236,150,.5)", "rgba(255,236,150,0)"), u - 10 * k, y, u + 10 * k, y, u + 66 * k, gy - 44 * k, u - 66 * k, gy - 44 * k); glow(u, y, 42 * k, 34 * k, "255,240,170", 0.95); flat(u, y, 12 * k, 6 * k, "#fffbe0"); }
        }
        static void eachHouse(double k, double cam, double clear, double gap, Action<int, double> f)
        {
            double step = 268 * k, off = cam * 0.72; int a0 = (int)Math.floor((off - 300 * k) / step), a1 = (int)Math.ceil((off + W + 300 * k) / step); for (int i = a0; i <= a1; i++) { double x = i * step - off; if (double.IsNaN(clear) || Math.abs(x - clear) >= gap) f(i, x); }
        }

        // ---------- places to go to; foot at y = 0 ----------
        public static void goal(string kind, double x, double y, double s, double joy)
        {
            if (kind == "school") { schoolAt(x, y, s); return; }
            if (kind == "zoo") { stand("tripzoo", 540, 400, x, y, s, zoo); return; }
            if (kind == "beach") { stand("tripbeach", 640, 300, x, y, s, beach); return; }
            // the playground: only the big wheel turns, its cabins hang down
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); double cx = -70, cy = -196, r = 124; glow(cx, 0, 120, 9, "20,60,40", 0.4); foreach (var d in new[] { -1, 1 }) { line("#3f5fb0", 12, cx + d * 74, 0, cx, cy); line("#6f93ea", 5, cx + d * 74 - 2, 0, cx - 2, cy); }
            double a0 = t * (0.25 + joy * 0.5); ctx.save(); ctx.translate(cx, cy); ctx.rotate(a0); Build.put(Build.pic("tripwheel", 270, 270, s, wheel), 0, 0, 270, 270); ctx.restore();
            for (int i = 0; i < 8; i++) { double a = a0 + i * TAU / 8; ctx.save(); ctx.translate(cx + Math.cos(a) * r, cy + Math.sin(a) * r); ctx.rotate(Math.sin(t * 2 + i) * 0.08); int n = i; Build.put(Build.pic("tripcabin" + i, 56, 70, s, () => cabin(n)), 0, 20, 56, 70); ctx.restore(); } ball(cx, cy, 15, 15, "#fff3b0", "#ffc21a", "#e08a10"); ctx.restore();
            stand("tripslide", 300, 240, x + 172 * s, y, s, slide);
        }
        static void wheel()
        {
            for (int i = 0; i < 4; i++) { double a = i * TAU / 8; line("#ffffff", 5, -Math.cos(a) * 124, -Math.sin(a) * 124, Math.cos(a) * 124, Math.sin(a) * 124); } foreach (var (r, c, w) in new[] { (126.0, "#ff6b8c", 9.0), (126.0, "#ffb3c6", 3.0), (78.0, "#ffffff", 5.0) }) { ctx.beginPath(); ctx.arc(0, 0, r, 0, TAU); ctx.lineWidth = w; ctx.strokeStyle = c; ctx.stroke(); } for (int i = 0; i < 24; i++) { double a = (i + 0.5) * TAU / 24; flat(Math.cos(a) * 126, Math.sin(a) * 126, 3.6, 3.6, i % 2 == 0 ? "#fff3b0" : "#ffd23f"); }
        }
        static void cabin(int i)
        {
            string c = BUS_COLORS[i % 6]; line("#5b6785", 3, 0, -20, 0, -8); box(-20, 4, 40, 24, 10, dk(c, 0.2)); vbox(-20, 2, 40, 23, 10, lt(c, 0.3), c); foreach (var d in new[] { -18.0, 18.0 }) line("#ffffff", 3, d, 4, d, -8); if (i % 2 == 0) headPic(new[] { "🐶", "🐼", "🐰", "🐸" }[i / 2], 0, -2, 24, 2); box(-20, 8, 40, 8, 3, c); shape(dk(c, 0.1), -24, -8, 0, -20, 24, -8);
        }
        static void slide()
        {
            glow(0, 2, 130, 9, "20,60,40", 0.4); foreach (var u in new[] { -96.0, -44.0 }) { box(u, -168, 9, 168, 3, "#c98a56"); box(u, -168, 4, 168, 2, "#e8b07a"); } for (int i = 0; i < 5; i++) box(-92, -22 - i * 20, 52, 6, 3, "#a5663b"); box(-104, -122, 78, 10, 4, "#e8b07a"); box(-102, -148, 70, 6, 3, "#ffd23f"); shape("#d8503f", -114, -164, -68, -206, -20, -164); shape("#ff7a66", -110, -167, -68, -206, -40, -181, -52, -167);
            foreach (var (w, c, o) in new[] { (34.0, "#1f7fc4", 4.0), (34.0, "#3fa9f5", 0.0), (18.0, "#8fd4ff", -2.0) }) { ctx.beginPath(); ctx.moveTo(-36, -112 + o); ctx.bezierCurveTo(10, -96 + o, 26, -24 + o, 104, -16 + o); ctx.lineWidth = w; ctx.lineCap = "round"; ctx.strokeStyle = c; ctx.stroke(); }
            ctx.save(); ctx.translate(-68, -128); headPic("🐵", 0, -8, 36, 2); ctx.restore(); flat(120, 0, 34, 8, "#f3d79a"); ball(-124, -12, 13, 13, "#ff9a8a", "#f0423c", "#b8202c"); line("#ffffff", 3, -136, -12, -112, -12);
        }
        static void zoo()
        {
            glow(0, 2, 250, 11, "20,60,40", 0.4); foreach (var (x, k) in new[] { (-214.0, 2), (214.0, 0), (-150.0, 0), (160.0, 2) }) { ctx.save(); ctx.translate(x, 0); ctx.scale(1.05, 1.05); townTree(k); ctx.restore(); }
            // the animals look over the wall
            void who(string e, double x, double y, double s) { if (Toon.Has(e)) { double was = t; t = 1; Toon.animal(e, x, y - s * 0.49, s, 0.6); t = was; } }
            who("🐘", -172, -34, 178); who("🦒", 176, -34, 196); who("🐵", -98, -62, 92); who("🐼", 102, -62, 92);
            foreach (var d in new[] { -1, 1 }) { double x = d < 0 ? -250 : 74; box(x, -84, 176, 84, 5, "#b98a5a"); vbox(x, -84, 171, 84, 5, "#f3d6a4", "#deb478"); for (int i = 0; i < 16; i++) box(x + 6 + i * 43 % 150, -74 + i * 23 % 66, 22, 9, 4, i % 2 == 0 ? "rgba(170,110,60,.24)" : "rgba(255,245,220,.4)"); box(x - 4, -92, 184, 12, 5, "#8fbf5a"); }
            // the gate
            foreach (var x in new[] { -86.0, 58.0 }) { box(x, -186, 30, 186, 6, "#7a4a2a"); hfill(x, -186, 30, 186, 6, "#dba36c", "#b87a45", "#8f5730"); for (int i = 0; i < 6; i++) box(x + 5, -168 + i * 28, 14, 3, 1.5, "rgba(90,45,20,.3)"); flat(x + 15, -190, 21, 9, "#5fc05a"); }
            vbox(-54, -150, 110, 150, 4, "#bfe8ff", "#d6f3c0"); hillBit(-54, -40, 110, "#8fd468"); shape("#f1dfb8", -18, 0, 22, 0, 8, -42, -6, -42); foreach (var x in new[] { -52.0, 4.0 }) for (int i = 0; i < 4; i++) box(x + 3 + i * 12, -66, 5, 66, 2.5, "#ffffff"); foreach (var x in new[] { -52.0, 4.0 }) box(x, -52, 47, 6, 3, "#ffffff");
            box(-112, -262, 224, 74, 20, "#1f7f4e"); vbox(-112, -267, 224, 74, 20, "#6fdc86", "#33ab63"); ctx.font = "800 62px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "rgba(10,70,40,.4)"; ctx.fillText("ZOO", 0, -224); ctx.fillStyle = "#ffffff"; ctx.fillText("ZOO", 0, -228); who("🦁", 0, -258, 100); foreach (var (x, y) in new[] { (-92.0, -230.0), (92.0, -230.0) }) sticker(4, x, y, 16);
        }
        static void hillBit(double x, double y, double w, string c) { ctx.beginPath(); ctx.moveTo(x, 0); ctx.lineTo(x, y); ctx.quadraticCurveTo(x + w / 2, y - 26, x + w, y); ctx.lineTo(x + w, 0); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
        static void beach()
        {
            // the sea ends in round shores, so that it sits well between the gardens
            ctx.save(); rrect(ctx, -312, -152, 624, 168, 70); ctx.clip(); vfill(-320, -152, 640, 92, "#2f9fe8", "#7fe0ee"); for (int r = 0; r < 4; r++) for (int i = 0; i < 9; i++) { ctx.beginPath(); ctx.arc(-290 + i * 72 + r * 23 % 60, -138 + r * 19, 12, 0.3, Math.PI - 0.3); ctx.lineWidth = 3; ctx.lineCap = "round"; ctx.strokeStyle = "rgba(255,255,255,.55)"; ctx.stroke(); }
            ctx.beginPath(); ctx.moveTo(-320, 20); ctx.lineTo(-320, -60); for (int i = 0; i <= 32; i++) ctx.lineTo(-320 + i * 20, -62 + Math.sin(i * 0.9) * 6); ctx.lineTo(320, 20); ctx.closePath(); ctx.lineWidth = 9; ctx.strokeStyle = "rgba(255,255,255,.85)"; ctx.stroke(); ctx.fillStyle = lin(0, -66, 0, 10, "#ffe9b0", "#f7cf86"); ctx.fill(); for (int i = 0; i < 40; i++) flat(-300 + i * 97 % 600, -44 + i * 29 % 44, 2, 1.4, "rgba(190,130,60,.35)"); ctx.restore();
            // boat, palm, parasol, castle, ball
            shape("#ffffff", 118, -222, 118, -150, 66, -150); shape("#ff8a7a", 126, -208, 126, -150, 160, -150); line("#8a5633", 4, 122, -226, 122, -140); ctx.beginPath(); ctx.moveTo(62, -142); ctx.lineTo(178, -142); ctx.quadraticCurveTo(164, -116, 140, -116); ctx.lineTo(96, -116); ctx.quadraticCurveTo(72, -118, 62, -142); ctx.closePath(); ctx.fillStyle = "#e8604c"; ctx.fill();
            ctx.beginPath(); ctx.moveTo(-246, -8); ctx.quadraticCurveTo(-240, -110, -206, -186); ctx.lineTo(-194, -182); ctx.quadraticCurveTo(-222, -108, -222, -8); ctx.closePath(); ctx.fillStyle = lin(-246, 0, -200, 0, "#d79a5a", "#a4683a"); ctx.fill(); for (int i = 0; i < 7; i++) line("rgba(100,55,25,.35)", 2.5, -240 + i * 5.2, -30 - i * 21, -224 + i * 4.2, -27 - i * 21);
            foreach (var (a, l, c) in new[] { (-2.9, 84.0, "#2f9a55"), (-0.2, 84.0, "#2f9a55"), (-2.4, 80.0, "#43b562"), (-0.75, 80.0, "#43b562"), (-1.57, 66.0, "#6fd47a"), (2.75, 66.0, "#43b562"), (0.4, 66.0, "#43b562") }) { double ex = -200 + Math.cos(a) * l, ey = -186 + Math.sin(a) * l * 0.7 + 22; ctx.beginPath(); ctx.moveTo(-200, -190); ctx.quadraticCurveTo(-200 + Math.cos(a) * l * 0.6, -206 + Math.sin(a) * l * 0.9, ex, ey); ctx.quadraticCurveTo(-200 + Math.cos(a) * l * 0.45, -178 + Math.sin(a) * l * 0.6, -200, -178); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } foreach (var u in new[] { -206.0, -194.0 }) ball(u, -176, 8, 8, "#c98a56", "#8a5633", "#5a341c");
            glow(-70, -4, 74, 8, "120,80,30", 0.35); line("#ffffff", 6, -78, -4, -66, -160); for (int i = 0; i < 6; i++) { double a = Math.PI * (1 + i / 6.0), b = Math.PI * (1 + (i + 1) / 6.0); ctx.beginPath(); ctx.moveTo(-66, -166); ctx.lineTo(-66 + Math.cos(a) * 92, -98 + Math.sin(a) * 58); ctx.quadraticCurveTo(-66 + Math.cos((a + b) / 2) * 88, -88 + Math.sin((a + b) / 2) * 58, -66 + Math.cos(b) * 92, -98 + Math.sin(b) * 58); ctx.closePath(); ctx.fillStyle = i % 2 == 0 ? "#ff6b8c" : "#ffffff"; ctx.fill(); }
            box(28, -30, 92, 30, 4, "#f0c070"); foreach (var x in new[] { 22.0, 60.0, 98.0 }) { double h = x == 60 ? 66 : 46; vbox(x, -h, 28, h, 3, "#ffe3a0", "#ecbc68"); for (int i = 0; i < 3; i++) box(x + i * 10, -h - 7, 7, 9, 1.5, "#ffe3a0"); } line("#8a5633", 3, 74, -72, 74, -98); shape("#3d8bff", 75, -98, 97, -91, 75, -83); flat(74, -14, 9, 13, "#a8743a"); ball(196, -20, 22, 22, "#ffffff", "#ffffff", "#d0dcec"); foreach (var (a, c) in new[] { (0.2, "#ff5a4e"), (2.3, "#ffc21a"), (4.4, "#3d8bff") }) { ctx.beginPath(); ctx.moveTo(196, -20); ctx.arc(196, -20, 21, a, a + 1); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
        }

        // ---------- things on the road ----------
        public static void balloon(double x, double y, double s, string c)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.beginPath(); ctx.moveTo(0, 48); ctx.quadraticCurveTo(12, 72, -2, 92); ctx.quadraticCurveTo(-12, 108, 2, 126); ctx.lineWidth = 2.5; ctx.strokeStyle = "rgba(255,255,255,.9)"; ctx.stroke(); shape(dk(c, 0.15), -8, 54, 0, 42, 8, 54); ball(0, 0, 38, 46, lt(c, 0.5), c, dk(c, 0.22)); flat(-14, -20, 7, 12, "rgba(255,255,255,.7)", 0.5); ctx.restore();
        }
        /// <summary>A heap that blocks the road: leaves, snow or boxes; left = 4 down to 0.</summary>
        public static void heap(double x, double y, double s, double left)
        {
            if (left <= 0.02) return; ctx.save(); ctx.translate(x, y); ctx.scale(s, s); glow(0, 2, 96, 12, "30,30,60", 0.4);
            if (season == AUTUMN || snowy)
            {
                double q = 0.35 + left * 0.1625; ctx.scale(q, q);
                if (snowy) { foreach (var (u, v, r) in new[] { (-52.0, -20.0, 34.0), (52.0, -20.0, 34.0), (0.0, -34.0, 48.0), (-26.0, -56.0, 34.0), (28.0, -58.0, 32.0), (0.0, -82.0, 28.0) }) ball(u, v, r, r * 0.9, "#ffffff", "#f4faff", "#bcd8ee"); box(-84, -12, 168, 14, 7, "#d6e8f6"); }
                else for (int i = 0; i < 64; i++) { double v = i / 64.0, w = 92 * (1 - v * 0.85); flat(Math.sin(i * 2.4) * w, -6 - v * 92, 17, 10, new[] { "#e8543a", "#f7a52f", "#f0832c", "#ffce4a", "#c9552a" }[i % 5], i * 1.7); }
            }
            else { int n = (int)Math.ceil(left - 0.01); foreach (var (i, u, v, c) in new[] { (0, -42.0, 0.0, "#e0a468"), (1, 32.0, 0.0, "#d6935a"), (2, -8.0, -66.0, "#eab67c"), (3, 0.0, -130.0, "#e0a468") }) if (i < n) { double w = i == 3 ? 52 : 70; box(u - w / 2, v - w + 4, w, w - 4, 6, dk(c, 0.2)); vbox(u - w / 2, v - w + 2, w - 5, w - 6, 6, lt(c, 0.25), c); box(u - 7, v - w + 2, 14, w - 6, 0, "rgba(255,240,205,.75)"); sticker(i == 1 ? 1 : i == 2 ? 0 : 5, u + w * 0.24, v - w * 0.3, 9); } }
            ctx.restore();
        }
        public static void puddle(double x, double y, double s, double used) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); foreach (var (r, c) in new[] { (1.0, "#8a5f3c"), (0.86, "#a97b50") }) foreach (var (u, v, w, h) in new[] { (0.0, 0.0, 92.0, 17.0), (-58.0, 4.0, 46.0, 11.0), (56.0, -4.0, 50.0, 11.0) }) flat(u, v, w * r, h * r, c); flat(-24, -5, 30, 3.4, "rgba(255,255,255,.4)"); flat(40, 3, 18, 2.4, "rgba(255,255,255,.3)"); if (used > 0 && used < 1) for (int i = 0; i < 2; i++) { ctx.beginPath(); ctx.ellipse(0, 0, 40 + used * 60 + i * 18, 8 + used * 8 + i * 3, 0, 0, TAU); ctx.lineWidth = 3; ctx.strokeStyle = "rgba(255,240,215,.5)"; ctx.stroke(); } ctx.restore(); }
        /// <summary>The tunnel behind the bus, from a to b (pixels).</summary>
        public static void tunnelBack(double a, double b, double gy, double k)
        {
            double top = gy - 316 * k; if (b < -120 * k || a > W + 120 * k) return; string g = dark ? "#4f8566" : S3("#6cc552", "#d9a441", "#eaf5fd"), g2 = dark ? "#36615c" : S3("#3f9f48", "#b87a2e", "#bfdcf0");
            ctx.beginPath(); ctx.moveTo(a - 150 * k, gy - 46 * k); ctx.quadraticCurveTo(a - 60 * k, top - 76 * k, a + 90 * k, top - 82 * k); ctx.lineTo(b - 90 * k, top - 82 * k); ctx.quadraticCurveTo(b + 60 * k, top - 76 * k, b + 150 * k, gy - 46 * k); ctx.closePath(); ctx.fillStyle = lin(0, top - 82 * k, 0, gy, g, g2); ctx.fill();
            vfill(a, top, b - a, gy + 24 * k - top, "#3b4270", "#2b3058"); for (int r = 0; r < 7; r++) for (double x = a + r % 2 * 26 * k; x < b - 50 * k; x += 104 * k) if (x > -110 * k && x < W) box(x + 4 * k, top + (14 + r * 34) * k, 44 * k, 14 * k, 4 * k, "rgba(140,150,210,.16)");
            vfill(a, gy - 46 * k, b - a, 70 * k, "#353a5e", "#2c3050"); double st = 124 * k; for (double x = a + 30 * k; x < b - 60 * k; x += st) box(x, gy - 17 * k, 60 * k, 6 * k, 2 * k, "#d9cf9c");
            for (double x = a + 110 * k; x < b - 60 * k; x += 190 * k) { glow(x, top + 42 * k, 90 * k, 66 * k, "255,214,120", 0.7); box(x - 20 * k, top + 26 * k, 40 * k, 13 * k, 6 * k, "#fff0b8"); }
        }
        /// <summary>Its near side: the dark, the beam and the two stone gates.</summary>
        public static void tunnelFront(double a, double b, double gy, double k, double lit)
        {
            if (b < -120 * k || a > W + 120 * k) return; double top = gy - 316 * k, l = Math.max(0, a), r = Math.min(W, b); if (r > l) { ctx.fillStyle = $"rgba(16,18,58,{(0.52 - lit * 0.32).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)})"; ctx.fillRect(l, top, r - l, gy + 24 * k - top); }
            box(a - 26 * k, top - 24 * k, b - a + 52 * k, 34 * k, 10 * k, "#8d93ab"); box(a - 26 * k, top - 26 * k, b - a + 52 * k, 26 * k, 10 * k, "#c9cedd"); foreach (var x in new[] { a, b }) { box(x - 26 * k, top - 20 * k, 52 * k, gy + 30 * k - top + 20 * k, 8 * k, "#8d93ab"); for (int i = 0; i < 9; i++) box(x - 24 * k + i % 2 * 5 * k, top + (-16 + i * 40) * k, 43 * k, 35 * k, 8 * k, i % 3 == 0 ? "#dfe3ee" : i % 3 == 1 ? "#c9cedd" : "#b9bfd2"); }
        }
    }
}
