using static Bublinky.G;
using static Bublinky.PetArt;

namespace Bublinky
{
    /// <summary>Softly lit nature for the backdrops: sun, clouds, hills, trees, flowers and the picnic. The light comes from the upper left.</summary>
    public static partial class Scenes
    {
        // ---------- light and shade ----------
        public static string mix(string a, string b, double k)
        {
            var m = UnityEngine.Color.Lerp(Css.Parse(a), Css.Parse(b), (float)k);
            return $"rgb({(int)(m.r * 255)},{(int)(m.g * 255)},{(int)(m.b * 255)})";
        }
        /// <summary>A plump ball: light at the upper left, dark at the lower right.</summary>
        public static void ball(double x, double y, double rx, double ry, string light, string mid, string dark, double rot = 0)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.scale(1, ry / rx);
            var g = ctx.createRadialGradient(-rx * 0.35, -rx * 0.45, rx * 0.05, 0, 0, rx * 1.12); g.addColorStop(0, light); g.addColorStop(0.5, mid); g.addColorStop(1, dark);
            ctx.beginPath(); ctx.arc(0, 0, rx, 0, TAU); ctx.fillStyle = g; ctx.fill(); ctx.restore();
        }
        /// <summary>A soft spot of light or shadow fading to nothing; rgb = "255,240,150".</summary>
        public static void glow(double x, double y, double rx, double ry, string rgb, double a, double rot = 0)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.scale(1, ry / rx);
            var g = ctx.createRadialGradient(0, 0, 0, 0, 0, rx); g.addColorStop(0, $"rgba({rgb},{a.ToString(System.Globalization.CultureInfo.InvariantCulture)})"); g.addColorStop(0.45, $"rgba({rgb},{(a * 0.55).ToString(System.Globalization.CultureInfo.InvariantCulture)})"); g.addColorStop(1, $"rgba({rgb},0)");
            ctx.beginPath(); ctx.arc(0, 0, rx, 0, TAU); ctx.fillStyle = g; ctx.fill(); ctx.restore();
        }
        public static void hfill(double x, double y, double w, double h, double r, params string[] c) { var g = ctx.createLinearGradient(x, 0, x + w, 0); for (int i = 0; i < c.Length; i++) g.addColorStop(i / (c.Length - 1.0), c[i]); rrect(ctx, x, y, w, h, r); ctx.fillStyle = g; ctx.fill(); }
        static string leafLight(string c) => mix(c, "#efff8a", 0.5);
        static string leafDark(string c) => mix(c, "#0a5a48", 0.5);

        // ---------- sky ----------
        public static void cloud(double x, double y, double s, string c = "#ffffff")
        {
            var puffs = new[] { (-1.1, 0.14, 0.46), (1.14, 0.18, 0.42), (-0.5, -0.16, 0.68), (0.5, -0.06, 0.62), (0.02, -0.34, 0.66) };
            if (c.StartsWith("rgba")) { ctx.fillStyle = c; foreach (var (u, v, r) in puffs) { ctx.beginPath(); ctx.arc(x + u * s, y + v * s, r * s, 0, TAU); ctx.fill(); } rrect(ctx, x - 1.5 * s, y, 3.0 * s, s * 0.6, s * 0.3); ctx.fill(); return; }
            var g = ctx.createLinearGradient(0, y - s, 0, y + s * 0.62); g.addColorStop(0, c); g.addColorStop(0.5, c); g.addColorStop(1, mix(c, "#9ccbf5", 0.62)); ctx.fillStyle = g;
            rrect(ctx, x - 1.54 * s, y - s * 0.02, 3.1 * s, s * 0.62, s * 0.31); ctx.fill();
            foreach (var (u, v, r) in puffs) { ctx.beginPath(); ctx.arc(x + u * s, y + v * s, r * s, 0, TAU); ctx.fill(); }
        }
        public static void sunFace(double x, double y, double r, double joy = 0)
        {
            double p = 1 + 0.03 * Math.sin(t * 2); r *= 1.18; glow(x, y, r * 2.7 * p, r * 2.7 * p, "255,244,170", 0.85);
            ctx.save(); ctx.translate(x, y); ctx.rotate(t * 0.15);
            for (int i = 0; i < 12; i++) { ctx.rotate(TAU / 12); double l = r * (i % 2 == 0 ? 1.5 : 1.36) * (1 + joy * 0.12) * p, w = r * 0.17; ctx.beginPath(); ctx.moveTo(r * 0.9, -w); ctx.quadraticCurveTo(l * 1.06, -w * 0.5, l, 0); ctx.quadraticCurveTo(l * 1.06, w * 0.5, r * 0.9, w); ctx.closePath(); ctx.fillStyle = i % 2 == 0 ? "#ffb21c" : "#ffc93a"; ctx.fill(); }
            ctx.restore();
            ball(x, y, r, r, "#fff6a8", "#ffd833", "#ff9f1a"); flat(x - r * 0.42, y - r * 0.58, r * 0.24, r * 0.12, "rgba(255,255,255,.7)", -0.6);
            foreach (var sd in new[] { -1, 1 }) { double ex = x + sd * r * 0.34, ey = y - r * 0.08; if ((t % 4.3) < 0.13) flat(ex, ey, r * 0.15, r * 0.035, INK); else { flat(ex, ey, r * 0.15, r * 0.2, INK); flat(ex + r * 0.05, ey - r * 0.08, r * 0.065, r * 0.07, "#ffffff"); } flat(x + sd * r * 0.62, y + r * 0.24, r * 0.17, r * 0.11, "rgba(255,95,70,.45)"); }
            ctx.beginPath(); ctx.moveTo(x - r * 0.2, y + r * 0.22); ctx.quadraticCurveTo(x, y + r * 0.3, x + r * 0.2, y + r * 0.22); ctx.quadraticCurveTo(x, y + r * 0.72, x - r * 0.2, y + r * 0.22); ctx.closePath(); ctx.fillStyle = "#b5324c"; ctx.fill();
        }

        // ---------- land ----------
        public static void hill(double y0, double amp, double waves, double ph, string c, string c2 = null)
        {
            // a big rounded wave: a sunny edge along the top, getting deeper further down
            double k = Math.min(W, H);
            void wave(double dy) { ctx.beginPath(); ctx.moveTo(0, H); for (double x = 0; x <= W + 12; x += 12) ctx.lineTo(x, y0 + dy + Math.sin(x / W * TAU * waves + ph) * amp); ctx.lineTo(W + 12, H); ctx.closePath(); }
            var col = Css.Parse(c); bool green = col.g > col.r + 0.05f && col.g > col.b + 0.05f; // grass, not snow, sand or water
            wave(-k * 0.005); ctx.fillStyle = green ? "rgba(20,90,60,.06)" : "rgba(40,80,140,.05)"; ctx.fill();
            wave(0); var g = ctx.createLinearGradient(0, y0 - amp, 0, c2 == null ? y0 + amp + k * 0.2 : H); g.addColorStop(0, green ? mix(c, "#fbffb0", 0.42) : mix(c, "#ffffff", 0.4)); g.addColorStop(c2 == null ? 0.3 : 0.14, c); g.addColorStop(1, c2 ?? (green ? mix(c, "#1f9a52", 0.35) : c)); ctx.fillStyle = g; ctx.fill();
        }
        public static void tree(double x, double y, double z, string c = "#3fc44f")
        {
            string l = leafLight(c), d = leafDark(c), m = mix(c, d, 0.25);
            glow(x + z * 0.12, y + z * 0.02, z * 0.7, z * 0.13, "15,70,30", 0.4);
            // trunk with a flared foot and two branches
            ctx.beginPath(); ctx.moveTo(x - z * 0.2, y + z * 0.04); ctx.quadraticCurveTo(x - z * 0.08, y - z * 0.06, x - z * 0.085, y - z * 0.9); ctx.lineTo(x + z * 0.085, y - z * 0.9); ctx.quadraticCurveTo(x + z * 0.08, y - z * 0.06, x + z * 0.2, y + z * 0.04); ctx.quadraticCurveTo(x, y - z * 0.02, x - z * 0.2, y + z * 0.04); ctx.closePath();
            var g = ctx.createLinearGradient(x - z * 0.14, 0, x + z * 0.14, 0); g.addColorStop(0, "#d79a62"); g.addColorStop(0.45, "#a9693c"); g.addColorStop(1, "#6f4026"); ctx.fillStyle = g; ctx.fill();
            line("#8a5330", z * 0.06, x, y - z * 0.5, x + z * 0.2, y - z * 0.78); line("#b4764a", z * 0.05, x - z * 0.03, y - z * 0.42, x - z * 0.2, y - z * 0.72);
            // crown: dark puffs behind, sunny ones in front
            foreach (var (u, v, r) in new[] { (-0.36, -0.86, 0.32), (0.38, -0.84, 0.32), (0.02, -0.8, 0.36) }) ball(x + u * z, y + v * z, r * z, r * z * 0.94, m, mix(c, d, 0.55), d);
            foreach (var (u, v, r) in new[] { (0.36, -1.16, 0.34), (-0.38, -1.18, 0.34), (0.14, -1.44, 0.33), (-0.14, -1.42, 0.34), (0.03, -1.1, 0.42) }) ball(x + u * z, y + v * z, r * z, r * z * 0.95, l, c, mix(c, d, 0.7));
            foreach (var (u, v, a) in new[] { (-0.24, -1.6, -0.5), (-0.52, -1.3, -0.7), (-0.12, -1.28, -0.4), (0.26, -1.34, -0.3), (0.3, -1.04, -0.2), (-0.3, -1.02, -0.6) }) flat(x + u * z, y + v * z, z * 0.06, z * 0.03, mix(l, "#ffffff", 0.25), a);
        }
        public static void bush(double x, double y, double r, string c = "#35b548")
        {
            string l = leafLight(c), d = leafDark(c); glow(x, y + r * 0.75, r * 1.7, r * 0.3, "15,70,30", 0.4);
            foreach (var (u, v, k) in new[] { (-1.0, 0.24, 0.55), (1.0, 0.24, 0.55), (-0.5, -0.12, 0.7), (0.52, -0.08, 0.7), (0.0, 0.05, 0.86) }) ball(x + u * r, y + v * r, k * r, k * r * 0.96, l, c, mix(c, d, 0.8));
            foreach (var (u, v, a) in new[] { (-0.62, -0.5, -0.6), (0.36, -0.42, -0.4), (-0.2, -0.36, -0.5) }) flat(x + u * r, y + v * r, r * 0.12, r * 0.06, mix(l, "#ffffff", 0.3), a);
            foreach (var (u, v, col) in new[] { (0.75, 0.05, "#ff6f91"), (-0.8, 0.22, "#ffd12e"), (0.12, 0.12, "#ffffff"), (-0.3, 0.42, "#ff9ac8") }) flower(x + u * r, y + v * r, r * 0.09, col);
        }
        public static void flower(double x, double y, double r, string c)
        {
            string d = mix(c, "#a03c8c", c == "#ffc21a" || c == "#ffd12e" ? 0.12 : 0.2);
            for (int i = 0; i < 5; i++) { double a = i * TAU / 5 - TAU / 4; flat(x + Math.cos(a) * r, y + Math.sin(a) * r + r * 0.14, r * 0.82, r * 0.82, d); }
            for (int i = 0; i < 5; i++) { double a = i * TAU / 5 - TAU / 4; flat(x + Math.cos(a) * r, y + Math.sin(a) * r, r * 0.78, r * 0.78, c); }
            bool y0 = c == "#ffc21a" || c == "#ffd12e"; flat(x, y + r * 0.08, r * 0.62, r * 0.62, y0 ? "#e58a1a" : "#f0a51e"); flat(x - r * 0.05, y - r * 0.06, r * 0.5, r * 0.5, y0 ? "#fff3c4" : "#ffdb4a");
        }
        static void blade(double x, double y, double h, double lean, double w, string c) { ctx.beginPath(); ctx.moveTo(x - w, y); ctx.quadraticCurveTo(x - w * 0.6 + lean * 0.2, y - h * 0.6, x + lean, y - h); ctx.quadraticCurveTo(x + w * 0.9 + lean * 0.3, y - h * 0.5, x + w, y); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); }
        /// <summary>A little clump of grass of height s.</summary>
        public static void tuft(double x, double y, double s)
        {
            glow(x, y, s * 0.7, s * 0.16, "15,80,30", 0.35);
            blade(x - s * 0.24, y, s * 0.6, -s * 0.3, s * 0.09, "#37a43c"); blade(x + s * 0.24, y, s * 0.64, s * 0.3, s * 0.09, "#319a3a"); blade(x - s * 0.1, y, s * 0.88, -s * 0.1, s * 0.09, "#5fc93f"); blade(x + s * 0.09, y, s * 0.98, s * 0.12, s * 0.09, "#86de4c");
        }
        /// <summary>A flower standing in the grass: stem, two leaves and a big head.</summary>
        public static void bloom(double x, double y, double s, string c)
        {
            glow(x, y, s * 0.5, s * 0.1, "15,80,30", 0.4); line("#3c9a3a", s * 0.075, x, y, x + s * 0.03, y - s * 0.7);
            ball(x - s * 0.17, y - s * 0.2, s * 0.19, s * 0.075, "#b8f07a", "#58bd42", "#2f8f3c", 0.55); ball(x + s * 0.18, y - s * 0.28, s * 0.19, s * 0.075, "#b8f07a", "#58bd42", "#2f8f3c", -0.55); flower(x + s * 0.03, y - s * 0.8, s * 0.2, c);
        }

        // ---------- the picnic ----------
        /// <summary>Two butterflies fluttering over the meadow.</summary>
        public static void butterflies(double hz)
        {
            double k = Math.min(W, H);
            for (int i = 0; i < 2; i++)
            {
                double x = (t * (16 + i * 7) + i * W * 0.55) % (W + 80) - 40, y = hz + k * (0.0 + i * 0.09) + Math.sin(t * 2 + i) * k * 0.03, f = 0.3 + 0.7 * Math.abs(Math.sin(t * 9 + i)), r = k * 0.02; string c = i == 0 ? "#ff7ebc" : "#8b7bff", l = mix(c, "#ffffff", 0.55);
                foreach (var sd in new[] { -1, 1 }) { flat(x + sd * r * 0.72 * f, y + r * 0.45, r * 0.6 * f, r * 0.62, mix(c, "#5a2a90", 0.18), -sd * 0.5); flat(x + sd * r * f, y - r * 0.42, r * f, r * 0.92, c, sd * 0.45); flat(x + sd * r * 1.05 * f, y - r * 0.5, r * 0.45 * f, r * 0.42, l, sd * 0.45); }
                flat(x, y, r * 0.2, r * 0.85, "#5a4570");
            }
        }
        /// <summary>A white plate with a blue rim lying at (x, y).</summary>
        public static void plate(double x, double y, double rx, double ry)
        {
            if (rx < 2) return; glow(x + rx * 0.05, y + ry * 0.35, rx * 1.22, ry * 1.3, "90,15,45", 0.42); flat(x, y + ry * 0.13, rx, ry, "#b9cbe2"); ball(x, y, rx, ry, "#ffffff", "#ffffff", "#dce8f6");
            ctx.beginPath(); ctx.ellipse(x, y, rx * 0.9, ry * 0.88, 0, 0, TAU); ctx.lineWidth = Math.max(1.5, rx * 0.035); ctx.strokeStyle = "#6fc0ff"; ctx.stroke();
            var g = ctx.createLinearGradient(0, y - ry * 0.65, 0, y + ry * 0.65); g.addColorStop(0, "#c3d6ec"); g.addColorStop(0.55, "#eef5fd"); g.addColorStop(1, "#ffffff"); ctx.beginPath(); ctx.ellipse(x, y, rx * 0.68, ry * 0.64, 0, 0, TAU); ctx.fillStyle = g; ctx.fill();
            glow(x, y + ry * 0.05, rx * 0.5, ry * 0.42, "70,60,110", 0.35);
        }
        static void cottage(double x, double y, double w)
        {
            glow(x, y, w * 0.9, w * 0.14, "15,70,30", 0.4); hfill(x + w * 0.2, y - w * 1.02, w * 0.14, w * 0.4, w * 0.02, "#f0a07c", "#b85f4c");
            hfill(x - w * 0.42, y - w * 0.52, w * 0.84, w * 0.54, w * 0.05, "#fffaf0", "#ffe9cc", "#eec79c");
            ctx.beginPath(); ctx.moveTo(x - w * 0.6, y - w * 0.44); ctx.quadraticCurveTo(x - w * 0.3, y - w * 0.98, x, y - w * 1.0); ctx.quadraticCurveTo(x + w * 0.3, y - w * 0.98, x + w * 0.6, y - w * 0.44); ctx.quadraticCurveTo(x, y - w * 0.56, x - w * 0.6, y - w * 0.44); ctx.closePath();
            var g = ctx.createLinearGradient(x - w * 0.5, y - w, x + w * 0.5, y - w * 0.4); g.addColorStop(0, "#ff9d86"); g.addColorStop(0.5, "#f2605a"); g.addColorStop(1, "#b93a50"); ctx.fillStyle = g; ctx.fill();
            hfill(x - w * 0.1, y - w * 0.34, w * 0.22, w * 0.36, w * 0.1, "#b5764a", "#8a5232"); foreach (var u in new[] { -0.27, 0.28 }) { box(x + u * w - w * 0.09, y - w * 0.33, w * 0.18, w * 0.17, w * 0.04, "#ffffff"); box(x + u * w - w * 0.066, y - w * 0.306, w * 0.132, w * 0.122, w * 0.03, "#7fd0f7"); }
        }
        static void basket(double x, double y, double s)
        {
            glow(x + s * 0.08, y, s * 0.78, s * 0.17, "90,15,45", 0.45);
            // handle, cloth, woven body, rim
            foreach (var (w, c) in new[] { (0.1, "#94592c"), (0.055, "#d79a56") }) { ctx.beginPath(); ctx.ellipse(x, y - s * 0.5, s * 0.4, s * 0.48, 0, Math.PI, TAU); ctx.lineWidth = s * w; ctx.lineCap = "round"; ctx.strokeStyle = c; ctx.stroke(); }
            foreach (var (u, v, r) in new[] { (-0.26, -0.56, 0.19), (0.26, -0.56, 0.19), (0.0, -0.62, 0.24) }) ball(x + u * s, y + v * s, r * s, r * s * 0.8, "#ffffff", "#fff4f4", "#f0b9c6");
            foreach (var (u, v) in new[] { (-0.3, -0.62), (-0.15, -0.7), (0.0, -0.64), (0.14, -0.74), (0.3, -0.62), (-0.04, -0.78) }) flat(x + u * s, y + v * s, s * 0.035, s * 0.03, "#ff6f8d");
            void body() { ctx.beginPath(); ctx.moveTo(x - s * 0.5, y - s * 0.52); ctx.lineTo(x + s * 0.5, y - s * 0.52); ctx.quadraticCurveTo(x + s * 0.48, y - s * 0.02, x + s * 0.34, y); ctx.quadraticCurveTo(x, y + s * 0.07, x - s * 0.34, y); ctx.quadraticCurveTo(x - s * 0.48, y - s * 0.02, x - s * 0.5, y - s * 0.52); ctx.closePath(); }
            body(); var g = ctx.createLinearGradient(x - s * 0.5, 0, x + s * 0.5, 0); g.addColorStop(0, "#d99a55"); g.addColorStop(0.35, "#c98443"); g.addColorStop(1, "#85491f"); ctx.fillStyle = g; ctx.fill();
            ctx.save(); body(); ctx.clip(); for (int r = 0; r < 5; r++) for (int i = 0; i < 9; i++) { double u = -0.5 + (i + (r % 2) * 0.5) * 0.125, shd = Math.max(0, u + 0.1) * 0.75; ball(x + u * s, y - s * 0.44 + r * s * 0.105, s * 0.06, s * 0.044, mix("#ffd99a", "#7a4420", shd), mix("#e0a45c", "#7a4420", shd), mix("#a8662f", "#5a2f14", shd)); } ctx.restore();
            hfill(x - s * 0.55, y - s * 0.58, s * 1.1, s * 0.12, s * 0.06, "#f5c684", "#d08d4a", "#8f5226");
        }
        static void beachBall(double x, double y, double r)
        {
            glow(x + r * 0.2, y + r * 0.95, r * 1.2, r * 0.28, "90,15,45", 0.45); flat(x, y, r, r, "#ffffff"); ctx.save(); ctx.beginPath(); ctx.arc(x, y, r, 0, TAU); ctx.clip();
            var cs = new[] { "#ff5a6e", "#ffffff", "#36b6ff", "#ffffff", "#ffcf2e", "#ffffff" }; for (int i = 0; i < 6; i++) { double a = i * TAU / 6 + 0.35, b = a + TAU / 6, px = x - r * 0.22, py = y - r * 0.3; ctx.beginPath(); ctx.moveTo(px, py); ctx.quadraticCurveTo(px + Math.cos(a - 0.25) * r * 0.8, py + Math.sin(a - 0.25) * r * 0.8, px + Math.cos(a) * r * 1.7, py + Math.sin(a) * r * 1.7); ctx.lineTo(px + Math.cos(b) * r * 1.7, py + Math.sin(b) * r * 1.7); ctx.quadraticCurveTo(px + Math.cos(b - 0.25) * r * 0.8, py + Math.sin(b - 0.25) * r * 0.8, px, py); ctx.closePath(); ctx.fillStyle = cs[i]; ctx.fill(); }
            var g = ctx.createRadialGradient(x - r * 0.35, y - r * 0.45, r * 0.1, x, y, r * 1.08); g.addColorStop(0, "rgba(255,255,255,.55)"); g.addColorStop(0.4, "rgba(255,255,255,0)"); g.addColorStop(0.6, "rgba(60,30,110,0)"); g.addColorStop(1, "rgba(60,30,110,.4)"); ctx.fillStyle = g; ctx.fillRect(x - r, y - r, r * 2, r * 2); ctx.restore();
            flat(x - r * 0.22, y - r * 0.3, r * 0.13, r * 0.11, "#ffffff"); flat(x - r * 0.45, y - r * 0.58, r * 0.2, r * 0.1, "rgba(255,255,255,.85)", -0.6);
        }
        /// <summary>A sunny picnic meadow with a chequered blanket whose middle is at (cx, cy).</summary>
        public static void picnic(double cx, double cy, double rx, double ry)
        {
            double k = Math.min(W, H), hz = H * 0.42, sx = W * (W > H ? 0.34 : 0.55);
            var sky = ctx.createLinearGradient(0, 0, 0, hz + k * 0.06); sky.addColorStop(0, "#2f9df5"); sky.addColorStop(0.55, "#86d3ff"); sky.addColorStop(1, "#eafaf0"); ctx.fillStyle = sky; ctx.fillRect(0, 0, W, hz + k * 0.12);
            glow(sx, TOP + 26, k * 0.75, k * 0.6, "255,250,205", 0.6); cloud(W * 0.16, H * 0.27, k * 0.034); cloud(W * 0.44, H * 0.12, k * 0.058); cloud(W * 0.75, H * 0.19, k * 0.05); cloud(W * 0.97, H * 0.09, k * 0.042);
            // hazy hills far away, then greener and greener ones
            hill(hz - k * 0.085, k * 0.045, 1.4, 3.9, "#a5e2d0", "#8fd8b4"); hill(hz - k * 0.035, k * 0.035, 1.1, 0.7, "#a4e487", "#7fd06a");
            for (int i = 0; i < 9; i++) { double x = W * (0.04 + i * 0.117), z = k * (0.032 + (i * 5 % 3) * 0.008); if (Math.abs(x - W * 0.79) > k * 0.1) tree(x, hz - k * 0.012 + Math.sin(x / W * TAU * 1.1 + 0.7) * k * 0.033, z, i % 2 == 0 ? "#56c26a" : "#74cf5c"); }
            hill(hz + k * 0.02, k * 0.028, 1.5, 2.5, "#aee85a", "#76cf45"); cottage(W * 0.79, hz + k * 0.035, k * 0.13);
            tree(W * 0.2, hz + k * 0.075, k * 0.1, "#6fce4b"); tree(W * 0.05, hz + k * 0.125, k * 0.2, "#4cc04f"); tree(W * 0.95, hz + k * 0.12, k * 0.23, "#3fb95a");
            hill(hz + k * 0.1, k * 0.012, 1, 1, "#93e04c", "#37a53c"); bush(W * 0.145, hz + k * 0.125, k * 0.045, "#4dbd4a"); bush(W * 0.86, hz + k * 0.12, k * 0.05);
            // sunny and shady patches in the grass
            for (int i = 0; i < 14; i++) { double x = (i * 0.237 + 0.05) % 1 * W, y = hz + k * 0.2 + (i * 0.381 % 1) * (H - hz - k * 0.2); glow(x, y, k * (0.16 + i % 3 * 0.05), k * 0.035, i % 2 == 0 ? "225,255,130" : "20,110,50", i % 2 == 0 ? 0.35 : 0.2); }
            bool onCloth(double x, double y, double m) { double v = (y - cy + ry) / (2 * ry); return v > -0.06 - m && v < 1.06 + m && Math.abs(x - cx) < half(v) + k * (0.03 + m * 0.2); }
            double half(double v) => rx * (0.76 + 0.32 * v);
            double depth(double y) => 0.55 + 0.75 * (y - hz) / Math.max(1, H - hz);
            for (int i = 0; i < 70; i++) { double y = hz + k * 0.14 + Math.pow(i / 70.0, 1.15) * (H - hz - k * 0.13), x = (i * 0.6180339 + 0.11) % 1 * W; if (!onCloth(x, y, 0)) tuft(x, y, k * 0.034 * depth(y)); }
            for (int i = 0; i < 64; i++) { double y = hz + k * 0.17 + i / 64.0 * (H - hz - k * 0.16), x = (i * 0.7548777 + 0.31 + 0.13 * Math.sin(i * 12.9)) % 1 * W; if (!onCloth(x, y, 0.02) && !onCloth(x, y - k * 0.08, 0)) bloom(x, y, k * 0.062 * depth(y), new[] { "#ffffff", "#ff8fc4", "#ffc21a", "#b48bff", "#ff7f7f" }[i % 5]); }
            // the blanket lies in perspective: narrower at the back, a red hem with white stitches
            void cloth(double inset, double dy) { double top = cy - ry + inset * 0.7 + dy, bot = cy + ry - inset * 0.8 + dy, a = half(0) - inset, b = half(1) - inset, c = k * 0.045; ctx.beginPath(); ctx.moveTo(cx - a + c, top); ctx.lineTo(cx + a - c, top); ctx.quadraticCurveTo(cx + a, top, cx + a + c * 0.25, top + c * 0.6); ctx.lineTo(cx + b - c * 0.2, bot - c * 0.8); ctx.quadraticCurveTo(cx + b, bot, cx + b - c, bot); for (int i = 1; i < 24; i++) { double q = i / 24.0; ctx.lineTo(cx + (b - c) * (1 - 2 * q), bot + Math.sin(q * Math.PI * 7) * k * 0.004); } ctx.lineTo(cx - b + c, bot); ctx.quadraticCurveTo(cx - b, bot, cx - b + c * 0.2, bot - c * 0.8); ctx.lineTo(cx - a - c * 0.25, top + c * 0.6); ctx.quadraticCurveTo(cx - a, top, cx - a + c, top); ctx.closePath(); }
            double hem = k * 0.026; for (int i = 4; i >= 1; i--) { cloth(-k * 0.004 * i, k * 0.006 * i); ctx.fillStyle = "rgba(10,70,25,.1)"; ctx.fill(); }
            cloth(0, k * 0.007); ctx.fillStyle = "#b8294f"; ctx.fill(); cloth(0, 0); var hg = ctx.createLinearGradient(cx - rx, 0, cx + rx, 0); hg.addColorStop(0, "#ff7d92"); hg.addColorStop(1, "#ea3f66"); ctx.fillStyle = hg; ctx.fill();
            cloth(hem * 0.5, 0); ctx.setLineDash(new[] { k * 0.014, k * 0.011 }); ctx.lineWidth = Math.max(1.5, k * 0.0038); ctx.strokeStyle = "rgba(255,255,255,.9)"; ctx.stroke(); ctx.setLineDash(new double[0]);
            ctx.save(); cloth(hem, 0); ctx.clip(); ctx.fillStyle = "#fffaf5"; ctx.fillRect(cx - rx * 1.2, cy - ry, rx * 2.4, ry * 2);
            void quad(double u0, double u1, double v0, double v1, Paint p) { double y0 = cy - ry + 2 * ry * v0, y1 = cy - ry + 2 * ry * v1; ctx.beginPath(); ctx.moveTo(cx + u0 * half(v0), y0); ctx.lineTo(cx + u1 * half(v0), y0); ctx.lineTo(cx + u1 * half(v1), y1); ctx.lineTo(cx + u0 * half(v1), y1); ctx.closePath(); ctx.fillStyle = p; ctx.fill(); }
            int cols = 15; for (int i = 0; i < cols; i += 2) quad(-1 + 2.0 * i / cols, -1 + 2.0 * (i + 1) / cols, 0, 1, "rgba(255,72,108,.42)");
            double cell = 2 * rx / cols, n = Math.max(7, Math.round(2 * ry / (cell * 0.62))); if (n % 2 == 0) n++; double row(double i) { double q = i / n; return q * (0.72 + 0.28 * q); } for (int i = 0; i < n; i += 2) quad(-1, 1, row(i), row(i + 1), "rgba(255,72,108,.42)");
            // creases where it was folded, light from the left
            foreach (var u in new[] { -0.36, 0.36 }) { for (int j = 1; j <= 7; j++) { quad(u - 0.012 * j, u, 0, 1, "rgba(255,255,255,.05)"); quad(u, u + 0.014 * j, 0, 1, "rgba(130,10,60,.022)"); } }
            glow(cx - rx * 0.45, cy - ry * 0.3, rx * 0.8, ry * 0.7, "255,255,235", 0.4); glow(cx + rx * 0.85, cy + ry * 0.8, rx * 0.8, ry * 0.8, "120,0,60", 0.2); ctx.restore();
            double side = W > H ? 0.33 : 0.62; basket(cx - rx * side, cy - ry * 0.66, k * 0.16); beachBall(cx + rx * side, cy - ry * 0.74, k * 0.05);
            bush(-k * 0.01, H + k * 0.02, k * 0.1, "#36ad45"); bush(W + k * 0.01, H + k * 0.02, k * 0.11, "#36ad45");
        }
    }
}
