using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Toddler-style animals: a huge head with big shiny eyes on a tiny body, clean colour areas and no outlines.
    /// Sizes are fractions of the picture: the animal fills a box of size s, its feet stand at y + s / 2.</summary>
    public static class Toon
    {
        const double TAU = Math.PI * 2;
        const string EYE = "#2a1a3a", BLUSH = "rgba(255,95,130,.45)", ORANGE = "#ff9a1f";
        sealed class Look { public string c, light, ear, inner, foot, ears, tail, nose, mark; }
        static Look K(string c, string light, string ears, string tail, string nose = "#4a2b3a", string mark = null, string ear = null, string inner = "#ffb0c4", string foot = null) => new Look { c = c, light = light, ears = ears, tail = tail, nose = nose, mark = mark, ear = ear ?? c, inner = inner, foot = foot ?? c };

        static readonly Dictionary<string, Look> LOOKS = new Dictionary<string, Look> {
            ["🐄"] = K("#ffffff", "#ffc2d0", "side", "tuft", "#d9668a", "cow", "#4b4158", foot: "#4b4158"), ["🐷"] = K("#ff9dbb", "#ffc4d6", "fold", "curl", "#e2648e", "pig", "#ff7ea6"),
            ["🐑"] = K("#ffe0c8", "#fff1e4", "side", null, "#d9668a", "wool", "#ffd0b0", foot: "#6a5670"), ["🐐"] = K("#f7ead6", "#ffffff", "side", "stub", "#b9786a", "goat", "#e2c9a6", foot: "#a07c5c"),
            ["🐴"] = K("#c67a3f", "#ffd9ae", "horse", "horse", "#8a4a28", "horse", foot: "#6b3b22"), ["🐶"] = K("#ffc070", "#fff2dc", "flop", "up", "#4a2b3a", "dog", "#a75f30"),
            ["🐱"] = K("#ff9c33", "#fff0d8", "point", "up", "#ff6f91", "cat"), ["🐰"] = K("#ffffff", "#ffffff", "long", "puff", "#ff7ea0"),
            ["🐻"] = K("#b06a35", "#ffd9a8", "round", "stub", inner: "#e8a86c"), ["🦊"] = K("#ff7a1f", "#fff3e2", "point", "bush", "#4a2b3a", "fox", inner: "#5b2f38", foot: "#5b2f38"),
            ["🐺"] = K("#8b9bc0", "#eef2fb", "point", "bush", "#3b3350", "fox", inner: "#5f6c92"), ["🐭"] = K("#aebbd2", "#e8eef8", "big", "thin", "#ff7ea0"),
            ["🐘"] = K("#8fb4e8", "#c2d8f7", "elephant", "tuft", mark: "trunk"), ["🦁"] = K("#ffbe3d", "#fff0c9", "round", "lion", "#8a3f22", "mane", inner: "#ff9a5c"),
            ["🐵"] = K("#a05a2f", "#ffd6a6", "monkey", "monkey", "#8a4a28", "monkey", inner: "#ffc08a"), ["🦒"] = K("#ffc83a", "#ffe9a8", "side", "tuft", "#a8662a", "giraffe", "#ffb52e", foot: "#a8662a"),
            ["🦓"] = K("#ffffff", "#5a4f6b", "horse", "tuft", "#ffffff", "zebra", foot: "#4b4158"), ["🐯"] = K("#ff9420", "#fff2dc", "round", "up", "#d1476b", "tiger"),
            ["🦛"] = K("#a98fe0", "#cbb8f2", "tiny", "stub", "#7a5fb8", "hippo"), ["🐸"] = K("#5fd13f", "#d8f79a", "frog", null, null, "frog"),
            ["🐼"] = K("#ffffff", "#ffffff", "round", "stub", "#3f3650", "panda", "#3f3650", "#5f5574", "#3f3650"), ["🐿️"] = K("#d9702b", "#ffe3bd", "point", "squirrel", "#6b2f22", "squirrel"),
            ["🦔"] = K("#ffd9a8", "#fff0d8", "tiny", null, "#4a2b3a", "hedgehog", "#d9a468"), ["🐊"] = K("#38b957", "#c9f28a", "frog", "croc", null, "croc"),
            ["🐢"] = K("#7fd84a", "#e6f9a8", null, null, null, "turtle"), ["🦕"] = K("#2fc9a5", "#c4f7d2", null, "croc", null, "dino"),
        };
        static readonly HashSet<string> BIRDS = new HashSet<string> { "🐔", "🦆", "🐥", "🐧", "🦉" };
        static readonly HashSet<string> OTHERS = new HashSet<string> { "🐝", "🐞", "🐟", "🐙", "🐳", "🦀", "🐬", "🦋" };
        public static bool Has(string e) => LOOKS.ContainsKey(e) || BIRDS.Contains(e) || OTHERS.Contains(e);

        // ---------- brushes; u and v are fractions of the size, measured from the middle ----------
        static double X, Y, S;
        static void at(double x, double y, double s) { X = x; Y = y; S = s; }
        static void oval(double u, double v, double ru, double rv, double rot) { ctx.beginPath(); ctx.ellipse(X + u * S, Y + v * S, ru * S, rv * S, rot, 0, TAU); }
        /// <summary>A plump ellipse lit from the top left: light, its own colour, then a deeper juicy shade at the lower edge.</summary>
        static void O(double u, double v, double ru, double rv, string c, double rot = 0)
        {
            ctx.save(); ctx.translate(X + u * S, Y + v * S); ctx.rotate(rot); ctx.scale(Math.max(1e-4, ru * S), Math.max(1e-4, rv * S)); ctx.beginPath(); ctx.arc(0, 0, 1, 0, TAU);
            Grad g;
            if (rot == 0) { if (!plain.TryGetValue(c, out g)) plain[c] = g = Vol(-0.28, -0.4, 1.5, c); } else { double a = Math.cos(rot), b = Math.sin(rot); g = Vol(-0.28 * a - 0.4 * b, 0.28 * b - 0.4 * a, 1.5, c); }
            ctx.fillStyle = g; ctx.fill(); ctx.restore();
        }
        // gradients and shades that never change are made once: the animals are redrawn on every frame
        static readonly Dictionary<string, Grad> plain = new Dictionary<string, Grad>(), eyeLight = new Dictionary<string, Grad>();
        static readonly Dictionary<(string, double), Grad> glows = new Dictionary<(string, double), Grad>();
        static readonly Dictionary<(string, double), string> shades = new Dictionary<(string, double), string>(), deeps = new Dictionary<(string, double), string>();
        static string shade(string c, double k) { if (!shades.TryGetValue((c, k), out var q)) { if (shades.Count > 3000) shades.Clear(); shades[(c, k)] = q = G.shade(c, k); } return q; }
        /// <summary>The light on a round thing: a radial gradient around the lit spot.</summary>
        static Grad Vol(double x, double y, double r, string c)
        {
            var g = ctx.createRadialGradient(x, y, 0, x, y, r);
            if (c == "#ffffff") { g.addColorStop(0, c); g.addColorStop(0.5, "#fdfdff"); g.addColorStop(0.8, "#e3e9f8"); g.addColorStop(1, "#c2cdea"); }
            else { g.addColorStop(0, shade(c, 0.3)); g.addColorStop(0.42, c); g.addColorStop(0.75, deep(c, 0.09)); g.addColorStop(1, deep(c, 0.24)); }
            return g;
        }
        /// <summary>A soft spot that melts away towards its edge.</summary>
        static void Glow(double u, double v, double ru, double rv, string rgb, double alpha, double rot = 0)
        {
            ctx.save(); ctx.translate(X + u * S, Y + v * S); ctx.rotate(rot); ctx.scale(ru * S, rv * S); if (!glows.TryGetValue((rgb, alpha), out var g))
            {
                glows[(rgb, alpha)] = g = ctx.createRadialGradient(0, 0, 0, 0, 0, 1); string A(double q) => "rgba(" + rgb + "," + q.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + ")";
                g.addColorStop(0, A(alpha)); g.addColorStop(0.45, A(alpha * 0.8)); g.addColorStop(1, A(0));
            }
            ctx.beginPath(); ctx.arc(0, 0, 1, 0, TAU); ctx.fillStyle = g; ctx.fill(); ctx.restore();
        }
        /// <summary>A leaf standing on (u, v): ears, tufts of hair, feathers. tip = 0 pointed to 1 round.</summary>
        static void Leaf(double u, double v, double w, double len, double rot, string c, double tip = 0.3, bool flat = false)
        {
            ctx.save(); ctx.translate(X + u * S, Y + v * S); ctx.rotate(rot); double a = w * S, l = len * S; ctx.beginPath(); ctx.moveTo(-a, 0); ctx.bezierCurveTo(-a * 1.2, -l * 0.55, -a * tip, -l, 0, -l); ctx.bezierCurveTo(a * tip, -l, a * 1.2, -l * 0.55, a, 0); ctx.quadraticCurveTo(0, a * 0.6, -a, 0); ctx.closePath();
            if (flat) ctx.fillStyle = c; else { var g = ctx.createLinearGradient(0, -l, 0, 0); if (c == "#ffffff") { g.addColorStop(0, c); g.addColorStop(1, "#dbe3f5"); } else { g.addColorStop(0, shade(c, 0.18)); g.addColorStop(0.5, c); g.addColorStop(1, deep(c, 0.16)); } ctx.fillStyle = g; }
            ctx.fill(); ctx.restore();
        }
        /// <summary>A head with chubby cheeks: widest below its middle.</summary>
        static void Skull(double v, double w, double h, string c)
        {
            double x = X, y = Y + v * S, a = w * S, b = h * S; ctx.beginPath(); ctx.moveTo(x, y - b);
            ctx.bezierCurveTo(x + a * 0.6, y - b, x + a * 0.95, y - b * 0.55, x + a, y + b * 0.14); ctx.bezierCurveTo(x + a * 1.04, y + b * 0.76, x + a * 0.55, y + b * 1.01, x, y + b * 1.01);
            ctx.bezierCurveTo(x - a * 0.55, y + b * 1.01, x - a * 1.04, y + b * 0.76, x - a, y + b * 0.14); ctx.bezierCurveTo(x - a * 0.95, y - b * 0.55, x - a * 0.6, y - b, x, y - b); ctx.closePath(); ctx.fillStyle = Vol(x - a * 0.22, y - b * 0.42, a * 1.45, c); ctx.fill();
        }
        /// <summary>A pear-shaped tummy: w = half its width at the bottom.</summary>
        static void Pear(double top, double bottom, double w, string c, double neck = 0.62)
        {
            double x = X, y0 = Y + top * S, y1 = Y + bottom * S, a = w * S, h = y1 - y0; ctx.beginPath(); ctx.moveTo(x, y0); ctx.bezierCurveTo(x + a * neck, y0, x + a * (neck + 0.1), y0 + h * 0.2, x + a * 0.95, y0 + h * 0.52); ctx.bezierCurveTo(x + a * 1.12, y0 + h * 0.86, x + a * 0.6, y1, x, y1);
            ctx.bezierCurveTo(x - a * 0.6, y1, x - a * 1.12, y0 + h * 0.86, x - a * 0.95, y0 + h * 0.52); ctx.bezierCurveTo(x - a * (neck + 0.1), y0 + h * 0.2, x - a * neck, y0, x, y0); ctx.closePath(); ctx.fillStyle = Vol(x - a * 0.3, y0 + h * 0.3, h * 0.95, c); ctx.fill();
        }
        static void F(double u, double v, double ru, double rv, string c, double rot = 0) { oval(u, v, ru, rv, rot); ctx.fillStyle = c; ctx.fill(); }
        static void P(string c, params double[] p) { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) if (i == 0) ctx.moveTo(X + p[0] * S, Y + p[1] * S); else ctx.lineTo(X + p[i] * S, Y + p[i + 1] * S); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); ctx.lineJoin = "round"; ctx.lineWidth = S * 0.035; ctx.strokeStyle = c; ctx.stroke(); }
        /// <summary>A round-ended curve through one control point.</summary>
        static void C(string c, double w, double x0, double y0, double cx, double cy, double x1, double y1) { ctx.beginPath(); ctx.moveTo(X + x0 * S, Y + y0 * S); ctx.quadraticCurveTo(X + cx * S, Y + cy * S, X + x1 * S, Y + y1 * S); ctx.lineCap = "round"; ctx.lineWidth = w * S; ctx.strokeStyle = c; ctx.stroke(); }

        /// <summary>A deeper, still juicy shade of a colour (plain darkening turns it muddy).</summary>
        public static string deep(string c, double k) { if (deeps.TryGetValue((c, k), out var known)) return known; if (deeps.Count > 3000) deeps.Clear(); return deeps[(c, k)] = makeDeep(c, k); }
        static string makeDeep(string c, double k) { var q = Css.Parse(c); UnityEngine.Color.RGBToHSV(q, out float h, out float s, out float v); q = UnityEngine.Color.HSVToRGB(h, UnityEngine.Mathf.Min(1, s * (1 + (float)k * 0.7f)), v * (1 - (float)k)); return $"rgb({(int)(q.r * 255)},{(int)(q.g * 255)},{(int)(q.b * 255)})"; }

        // ---------- the face ----------
        /// <summary>The colour of the eyes of the animal that is being drawn.</summary>
        static string iris = "#8a5cd6";
        static readonly Dictionary<string, string> IRIS = new Dictionary<string, string> {
            ["🐄"] = "#a8693c", ["🐷"] = "#4d8fe0", ["🐑"] = "#c08a3a", ["🐐"] = "#d29a2e", ["🐴"] = "#a5632e", ["🐶"] = "#a8622c", ["🐱"] = "#4fb84a", ["🐰"] = "#d1568c", ["🐻"] = "#b06a2a", ["🦊"] = "#3fae7a", ["🐺"] = "#39a5e0", ["🐭"] = "#7a6fe0",
            ["🐘"] = "#4a7fd6", ["🦁"] = "#b8702a", ["🐵"] = "#a8622c", ["🦒"] = "#9a6a2a", ["🦓"] = "#6f62c9", ["🐯"] = "#4fae3e", ["🦛"] = "#7a4fc4", ["🐸"] = "#e0952a", ["🐼"] = "#8a6a4a", ["🐿️"] = "#8a5a2a", ["🦔"] = "#8a5a34", ["🐊"] = "#e0a52a", ["🐢"] = "#3f9a5a", ["🦕"] = "#e07a3a",
            ["🐔"] = "#c9762a", ["🦆"] = "#3f7fd0", ["🐥"] = "#9a6a2a", ["🐧"] = "#3f8fe0", ["🦉"] = "#f0a52a" };
        static void eyes(double du, double v, double r, double seed)
        {
            bool blink = (t + seed) % 4.1 < 0.13; r *= 1.1;
            foreach (var sd in new[] { -1, 1 })
            {
                double u = sd * du; if (blink) { C(EYE, r * 0.36, u - r, v, u, v + r * 0.75, u + r, v); continue; }
                eyeball(u, v, r);
            }
        }
        /// <summary>One glossy eye; its coloured part glows from below, like glass.</summary>
        static void eyeball(double u, double v, double r)
        {
            F(u, v, r, r * 1.24, EYE); ctx.save(); ctx.translate(X + u * S, Y + (v + r * 0.1) * S); ctx.scale(r * 0.84 * S, r * 1.05 * S); if (!eyeLight.TryGetValue(iris, out var g)) { eyeLight[iris] = g = ctx.createLinearGradient(0, -1, 0, 1); g.addColorStop(0, "#35204a"); g.addColorStop(0.42, deep(iris, 0.42)); g.addColorStop(0.75, iris); g.addColorStop(1, shade(iris, 0.42)); } ctx.beginPath(); ctx.arc(0, 0, 1, 0, TAU); ctx.fillStyle = g; ctx.fill(); ctx.restore();
            F(u, v + r * 0.02, r * 0.5, r * 0.64, "#1d1029"); F(u - r * 0.3, v - r * 0.5, r * 0.36, r * 0.4, "#ffffff"); F(u + r * 0.36, v + r * 0.5, r * 0.17, r * 0.19, "rgba(255,255,255,.92)"); F(u + r * 0.3, v - r * 0.62, r * 0.12, r * 0.13, "rgba(255,255,255,.75)");
        }

        // ---------- the same brushes in plain pixels, for the animals of the bath and the doctor ----------
        public static void plump(double x, double y, double rx, double ry, string c, double rot = 0) { at(x, y, 1); O(0, 0, rx, ry, c, rot); }
        public static void skull(double x, double y, double rx, double ry, string c) { at(x, y, 1); Skull(0, rx, ry, c); }
        public static void leaf(double x, double y, double w, double len, double rot, string c, double tip) { at(x, y, 1); Leaf(0, 0, w, len, rot, c, tip); }
        public static void glow(double x, double y, double rx, double ry, string rgb, double alpha, double rot = 0) { at(x, y, 1); Glow(0, 0, rx, ry, rgb, alpha, rot); }
        public static void eye(string e, double x, double y, double r) { iris = IRIS.TryGetValue(e, out var ic) ? ic : "#8a5cd6"; at(x, y, 1); eyeball(0, 0, r); }
        public static void nose(double x, double y, double w, string c) { at(x, y, 1); nose(0, w, c); }

        /// <summary>Little eyebrows give the face a friendly look.</summary>
        static void brows(double du, double v, string c) { foreach (var sd in new[] { -1, 1 }) C(c, 0.017, sd * (du - 0.034), v + 0.004, sd * (du + 0.008), v - 0.022, sd * (du + 0.044), v + 0.01); }
        static void cheeks(double du, double v, double r = 0.05) { foreach (var sd in new[] { -1, 1 }) Glow(sd * du, v, r * 1.35, r * 1.05, "255,84,122", 0.6); }
        /// <summary>A soft nose, wider at the top, with a shine.</summary>
        static void nose(double v, double w, string c)
        {
            double x = X, y = Y + v * S, a = w * S; ctx.beginPath(); ctx.moveTo(x, y - a * 0.62); ctx.bezierCurveTo(x + a * 0.75, y - a * 0.75, x + a * 1.2, y - a * 0.25, x + a * 0.8, y + a * 0.18); ctx.quadraticCurveTo(x + a * 0.35, y + a * 0.68, x, y + a * 0.68); ctx.quadraticCurveTo(x - a * 0.35, y + a * 0.68, x - a * 0.8, y + a * 0.18); ctx.bezierCurveTo(x - a * 1.2, y - a * 0.25, x - a * 0.75, y - a * 0.75, x, y - a * 0.62); ctx.closePath();
            ctx.fillStyle = Vol(x - a * 0.2, y - a * 0.4, a * 1.5, c); ctx.fill(); F(-w * 0.32, v - w * 0.32, w * 0.32, w * 0.16, "rgba(255,255,255,.8)", -0.25);
        }
        /// <summary>The muzzle: two soft lobes with a chin, the nose above, a line down to the smile.</summary>
        static void snout(double v, double w, string light, string noseColor, double noseW, double mouthW = 0.042)
        {
            string sh = light == "#ffffff" ? "#d3dcf1" : deep(light, 0.13); double h = w * 0.62; F(0, v + h * 0.62, w * 0.52, h * 0.72, sh); foreach (var sd in new[] { -1, 1 }) F(sd * w * 0.44, v + 0.007, w * 0.6, h, sh);
            F(0, v + h * 0.54, w * 0.5, h * 0.72, light); foreach (var sd in new[] { -1, 1 }) F(sd * w * 0.44, v, w * 0.59, h * 0.98, light); F(0, v - h * 0.3, w * 0.5, h * 0.6, light);
            double nv = v - h * 0.52, m = v + h * 0.28; C(EYE, 0.012, 0, nv + 0.02, 0, m - 0.01, 0, m); grin(0, m + 0.004, mouthW); foreach (var sd in new[] { -1, 1 }) C(EYE, 0.013, 0, m, sd * w * 0.26, m + h * 0.36, sd * w * 0.56, m - h * 0.12); nose(nv, noseW, noseColor);
        }
        /// <summary>A talking mouth: 0 nearly shut to 1 wide open; -1 = the usual smile.</summary>
        public static double talk = -1;
        static void grin(double u, double v, double w, bool open = true)
        {
            double d = talk < 0 ? 1 : 0.45 + talk * 0.95;
            if (!open) { C(EYE, 0.016, u - w, v, u, v + w * 1.1, u + w, v); return; }
            ctx.beginPath(); ctx.moveTo(X + (u - w) * S, Y + v * S); ctx.quadraticCurveTo(X + u * S, Y + (v + w * 0.3 * Math.min(1, d)) * S, X + (u + w) * S, Y + v * S); ctx.bezierCurveTo(X + (u + w * 0.95) * S, Y + (v + w * 1.5 * d) * S, X + (u - w * 0.95) * S, Y + (v + w * 1.5 * d) * S, X + (u - w) * S, Y + v * S); ctx.closePath(); ctx.fillStyle = "#7d1a3c"; ctx.fill(); F(u, v + w * 0.86 * d, w * 0.52, w * 0.27 * d, "#ff6f91"); F(u - w * 0.12, v + w * 0.78 * d, w * 0.2, w * 0.08 * d, "#ffa3b8");
        }

        // ---------- the talking parrot of the phone ----------
        /// <summary>A bright parrot in a box of size s, its feet at y + s * 0.4. flap = 0 to 1 lifts the wings; hat = the funny voice it wears (see Phone).</summary>
        public static void parrot(double x, double y, double s, double flap, int hat, bool headOnly = false)
        {
            const string RED = "#ff4d4d"; ctx.save(); at(x, y, s); iris = "#3f9ae0";
            if (!headOnly)
            {
                double sw = Math.sin(t * 3) * 0.02; C("#2f7bff", 0.07, 0.05, 0.3, 0.07, 0.42, 0.09 + sw, 0.55); C("#ffc52e", 0.07, -0.05, 0.3, -0.07, 0.42, -0.09 + sw, 0.55); C(RED, 0.08, 0, 0.3, 0, 0.45, sw, 0.6);
                foreach (var sd in new[] { -1, 1 })
                {
                    ctx.save(); ctx.translate(x + sd * 0.17 * s, y + 0.06 * s); ctx.rotate(-sd * (0.12 + flap * 1.9)); at(0, 0, s);
                    O(sd * 0.05, 0.2, 0.062, 0.15, "#2f7bff", -sd * 0.12); O(sd * 0.045, 0.14, 0.072, 0.14, "#36c26a", -sd * 0.12); O(sd * 0.03, 0.07, 0.078, 0.11, "#ffc52e", -sd * 0.12); ctx.restore(); at(x, y, s);
                }
                O(0, 0.16, 0.195, 0.24, RED); F(0, 0.2, 0.12, 0.165, "#ffd98a"); foreach (var sd in new[] { -1, 1 }) for (int i = -1; i <= 1; i++) F(sd * 0.085 + i * 0.03, 0.395, 0.02, 0.032, "#6b5a78");
            }
            if (hat != 1 && hat != 4) for (int i = -1; i <= 1; i++) C(i == 0 ? "#ffc52e" : i < 0 ? "#36c26a" : "#2f7bff", 0.055, i * 0.04, -0.34, i * 0.08, -0.43, i * 0.13 + Math.sin(t * 4 + i) * 0.01, -0.47 + Math.abs(i) * 0.04);
            if (hat == 1) foreach (var sd in new[] { -1, 1 }) { O(sd * 0.21, -0.36, 0.115, 0.115, "#aebbd2"); F(sd * 0.21, -0.355, 0.07, 0.07, "#ffb0c4"); }
            if (hat == 2) foreach (var sd in new[] { -1, 1 }) { O(sd * 0.2, -0.35, 0.085, 0.085, "#b06a35"); F(sd * 0.2, -0.345, 0.048, 0.048, "#e8a86c"); }
            O(0, -0.17, 0.265, 0.23, hat == 3 ? "#b9c6da" : RED); foreach (var sd in new[] { -1, 1 }) F(sd * 0.12, -0.165, 0.105, 0.115, "#fffaf0");
            eyes(0.115, -0.18, 0.05, 1.3); foreach (var sd in new[] { -1, 1 }) F(sd * 0.185, -0.085, 0.045, 0.03, BLUSH);
            // the beak: the lower half drops when it talks
            double o = talk < 0 ? 0.25 : talk; F(0, -0.05 + o * 0.035, 0.05, 0.035 + o * 0.05, "#8f1f45"); F(0, -0.035 + o * 0.06, 0.03, 0.02 + o * 0.015, "#ff6f91"); O(0, -0.018 + o * 0.095, 0.045, 0.022, "#f08a00");
            ctx.beginPath(); ctx.moveTo(X - 0.075 * S, Y - 0.095 * S); ctx.quadraticCurveTo(X, Y - 0.2 * S, X + 0.075 * S, Y - 0.095 * S); ctx.quadraticCurveTo(X + 0.06 * S, Y - 0.03 * S, X, Y + 0.012 * S); ctx.quadraticCurveTo(X - 0.06 * S, Y - 0.03 * S, X - 0.075 * S, Y - 0.095 * S); ctx.closePath(); ctx.fillStyle = "#ffb21f"; ctx.fill(); F(-0.025, -0.115, 0.02, 0.012, "rgba(255,255,255,.7)", -0.5);
            if (hat == 3) { C("#6b7890", 0.022, 0, -0.39, 0, -0.45, 0, -0.5); F(0, -0.52, 0.035, 0.035, t % 0.6 < 0.3 ? "#ff453a" : "#ffd12e"); foreach (var sd in new[] { -1, 1 }) O(sd * 0.27, -0.17, 0.035, 0.06, "#6b7890"); }
            if (hat == 4) { ctx.beginPath(); ctx.arc(X, Y - 0.27 * S, 0.24 * S, Math.PI, TAU); ctx.closePath(); ctx.fillStyle = "#ffc52e"; ctx.fill(); O(0, -0.27, 0.28, 0.028, "#f08a00"); F(0, -0.38, 0.06, 0.06, "#8a93a8"); F(0, -0.38, 0.042, 0.042, "#fffbe0"); }
            if (hat == 5) { foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(X + sd * 0.118 * S, Y - 0.18 * S, 0.11 * S, 0.11 * S, 0, 0, TAU); ctx.fillStyle = "rgba(120,215,255,.32)"; ctx.fill(); ctx.lineWidth = 0.024 * S; ctx.strokeStyle = "#1f8fd6"; ctx.stroke(); } C("#ff9a3d", 0.035, 0.28, 0.0, 0.36, -0.1, 0.31, -0.42); }
            if (hat == 7) { C("#2a1a3a", 0.03, -0.24, -0.2, 0, -0.22, 0.24, -0.2); foreach (var sd in new[] { -1, 1 }) { starPath(X + sd * 0.12 * S, Y - 0.175 * S, 0.125 * S); ctx.fillStyle = "#2a1a3a"; ctx.fill(); F(sd * 0.12 - 0.03, -0.2, 0.025, 0.014, "rgba(255,255,255,.75)", -0.6); } }
            ctx.restore();
        }

        // ---------- animals ----------
        const double HY = -0.13, HX = 0.335, HR = 0.285;
        /// <summary>The whole animal in a box of size s around (x, y). wave = 0 to 1 lifts its paws.</summary>
        public static void animal(string e, double x, double y, double s, double wave = 0)
        {
            ctx.save(); at(x, y, s); iris = IRIS.TryGetValue(e, out var ic) ? ic : "#8a5cd6";
            if (LOOKS.TryGetValue(e, out var k)) { body(k, wave); at(x, y, s); head(k, e.Length + x * 0.01); if (phone != null) { at(x, y, s); calling(k); } }
            else if (BIRDS.Contains(e)) bird(e, wave); else other(e, wave);
            ctx.restore();
        }
        /// <summary>Only the head (animals without a separate head are drawn whole), about size wide, centred at (x, y).</summary>
        public static void face(string e, double x, double y, double size)
        {
            if (!LOOKS.TryGetValue(e, out var k)) { animal(e, x, y, size); return; }
            double s = size * 1.22; ctx.save(); at(x, y + 0.15 * s, s); iris = IRIS.TryGetValue(e, out var ic) ? ic : "#8a5cd6"; head(k, e.Length + x * 0.01); ctx.restore();
        }

        /// <summary>The colour of the toy phone the next animals hold at their ear; null = no phone.</summary>
        public static string phone;
        static void calling(Look k)
        {
            string limb = k.mark == "panda" ? "#3f3650" : k.mark == "wool" ? "#ffe0c8" : k.c, edge = k.c == "#ffffff" ? "#cbd6f0" : deep(k.c, 0.16); double px = X, py = Y;
            ctx.save(); ctx.translate(X + 0.3 * S, Y - 0.02 * S); ctx.rotate(0.2); X = 0; Y = 0;
            void slab(double u, double v, double w, double h, double r, string c) { rrect(ctx, u * S, v * S, w * S, h * S, r * S); ctx.fillStyle = c; ctx.fill(); }
            C("#5b6785", 0.022, 0.045, -0.15, 0.045, -0.18, 0.045, -0.21); F(0.045, -0.225, 0.024, 0.024, "#ffd12e");
            slab(-0.092, -0.172, 0.184, 0.344, 0.055, "#ffffff"); slab(-0.076, -0.156, 0.152, 0.312, 0.042, deep(phone, 0.18)); slab(-0.076, -0.156, 0.152, 0.296, 0.042, phone); slab(-0.06, -0.143, 0.022, 0.15, 0.011, "rgba(255,255,255,.4)");
            starPath(0.012 * S, -0.06 * S, 0.046 * S); ctx.fillStyle = "#ffffff"; ctx.fill();
            X = px; Y = py; ctx.restore();
            // the arm comes from the shoulder and the paw closes around the phone
            C(edge, 0.115, 0.165, 0.215, 0.37, 0.27, 0.335, 0.105); C(limb, 0.098, 0.16, 0.21, 0.365, 0.262, 0.335, 0.1);
            O(0.325, 0.07, 0.074, 0.062, limb); for (int i = 0; i < 3; i++) { F(0.262 + i * 0.004, 0.035 + i * 0.035, 0.036, 0.021, edge, 0.15); F(0.264 + i * 0.004, 0.032 + i * 0.035, 0.033, 0.018, shade(limb, 0.08), 0.15); }
        }

        static void body(Look k, double wave)
        {
            double wag = Math.sin(t * 5 + X) * 0.03; string limb = k.mark == "panda" ? "#3f3650" : k.mark == "wool" ? "#ffe0c8" : k.c, dark = shade(k.c, -0.14);
            switch (k.tail)
            {
                case "up": C(dark, 0.078, 0.12, 0.38, 0.35 + wag, 0.38, 0.315 + wag, 0.18); C(k.c, 0.058, 0.12, 0.375, 0.345 + wag, 0.372, 0.312 + wag, 0.18); if (k.mark == "tiger") { F(0.315 + wag, 0.185, 0.036, 0.036, "#5b2f38"); C("#5b2f38", 0.024, 0.285 + wag, 0.29, 0.31 + wag, 0.3, 0.345 + wag, 0.29); } else F(0.313 + wag, 0.18, 0.034, 0.036, k.light); break;
                case "monkey": C(dark, 0.05, 0.12, 0.38, 0.42, 0.42, 0.35 + wag, 0.2); C(dark, 0.05, 0.35 + wag, 0.2, 0.3 + wag, 0.1, 0.25 + wag, 0.18); break;
                case "thin": C("#ff9db5", 0.028, 0.12, 0.4, 0.3, 0.46, 0.35 + wag, 0.26); break;
                case "tuft": case "lion": C(dark, 0.034, 0.12, 0.36, 0.3, 0.38, 0.32 + wag, 0.22); O(0.32 + wag, 0.19, 0.05, 0.062, k.tail == "lion" ? "#d9641f" : k.mark == "trunk" ? "#6f93cc" : "#4b4158"); break;
                case "bush": O(0.28 + wag, 0.24, 0.1, 0.19, k.c, 0.5); O(0.345 + wag, 0.13, 0.055, 0.075, "#ffffff", 0.5); break;
                case "squirrel": O(0.27 + wag, 0.2, 0.13, 0.25, "#b9551c", 0.18); O(0.3 + wag, 0.03, 0.115, 0.11, "#d9702b"); O(0.29 + wag, 0.05, 0.05, 0.05, "#ffb877"); break;
                case "horse": O(0.24 + wag, 0.32, 0.06, 0.16, "#6b3b22", -0.4); break;
                case "puff": O(0.2, 0.36, 0.075, 0.075, "#ffffff"); break;
                case "stub": O(0.19, 0.36, 0.055, 0.05, k.mark == "panda" ? "#ffffff" : k.c); break;
                case "curl": C("#ff7ea6", 0.028, 0.16, 0.36, 0.3, 0.38, 0.28, 0.28); C("#ff7ea6", 0.028, 0.28, 0.28, 0.23, 0.24, 0.24, 0.32); break;
                case "croc": ctx.beginPath(); ctx.moveTo(X + 0.08 * S, Y + 0.28 * S); ctx.quadraticCurveTo(X + 0.3 * S, Y + 0.32 * S, X + (0.42 + wag) * S, Y + 0.2 * S); ctx.quadraticCurveTo(X + 0.4 * S, Y + 0.5 * S, X + 0.06 * S, Y + 0.46 * S); ctx.closePath(); ctx.fillStyle = dark; ctx.fill(); break;
            }
            if (k.mark == "turtle") { O(0, 0.27, 0.285, 0.225, "#e8873a"); O(0, 0.27, 0.24, 0.185, "#c9652a"); }
            if (k.mark == "hedgehog") spikes(0, 0.25, 0.25, 0.21);
            if (k.mark == "dino") for (int i = 0; i < 3; i++) O(0.17 + i * 0.075, 0.2 + i * 0.05, 0.05, 0.06, "#ff8a3d");
            foreach (var sd in new[] { -1, 1 })
            {   // feet with little pads
                O(sd * 0.108, 0.435, 0.102, 0.068, k.foot); if (k.foot == k.c || k.mark == "panda") { string pad = k.c == "#ffffff" ? "#ffc4d4" : k.light; F(sd * 0.112, 0.45, 0.04, 0.026, pad); for (int i = -1; i <= 1; i++) F(sd * 0.112 + i * 0.034, 0.416 + Math.abs(i) * 0.007, 0.014, 0.013, pad); }
            }
            if (k.mark == "wool") { for (int i = 0; i < 9; i++) { double a = i * TAU / 9; O(Math.cos(a) * 0.15, 0.27 + Math.sin(a) * 0.115, 0.085, 0.085, "#ffffff"); } O(0, 0.27, 0.16, 0.13, "#ffffff"); foreach (var (u, v) in new[] { (-0.08, 0.25), (0.05, 0.3), (0.1, 0.22), (-0.04, 0.35) }) C("#d9e1f3", 0.014, u - 0.03, v, u, v + 0.035, u + 0.03, v); }
            else Pear(0.09, 0.46, 0.2, k.c);
            if (k.mark == "zebra") { foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 3; i++) C("#4b4158", 0.028, sd * (0.15 + i * 0.018), 0.2 + i * 0.07, sd * 0.12, 0.22 + i * 0.07, sd * 0.08, 0.2 + i * 0.07); }
            else if (k.mark == "cow") { O(0.112, 0.33, 0.062, 0.07, "#5a4f6b"); O(0, 0.36, 0.085, 0.068, "#ffc2d0"); }
            else if (k.mark != "wool") { string b = k.c == "#ffffff" ? "#ffffff" : k.light; O(0, 0.318, 0.13, 0.128, b); if (Tufted(k)) { Leaf(-0.05, 0.19, 0.036, 0.085, Math.PI + 0.2, b, 0.2, true); Leaf(0.05, 0.19, 0.036, 0.085, Math.PI - 0.2, b, 0.2, true); Leaf(0, 0.18, 0.045, 0.12, Math.PI, b, 0.2, true); } }
            if (k.mark == "tiger") foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 2; i++) C("#5b2f38", 0.024, sd * (0.165 + i * 0.02), 0.25 + i * 0.075, sd * 0.15, 0.265 + i * 0.075, sd * 0.13, 0.25 + i * 0.075);
            if (k.mark == "giraffe") foreach (var sd in new[] { -1, 1 }) { F(sd * 0.145, 0.24, 0.026, 0.032, "#d9882a"); F(sd * 0.165, 0.335, 0.022, 0.028, "#d9882a"); }
            if (k.mark == "panda") O(0, 0.16, 0.165, 0.08, "#3f3650");
            Glow(0, 0.13, 0.16, 0.085, "60,20,70", 0.3); // the shadow of the big head
            // a collar for the pets, a bell for the cow
            string band = k.mark == "dog" ? "#ff4f5e" : k.mark == "cat" ? "#2fb8c9" : k.mark == "cow" ? "#ff8a3d" : null;
            if (band != null) { C(deep(band, 0.25), 0.036, -0.122, 0.158, 0, 0.222, 0.122, 0.158); C(band, 0.028, -0.122, 0.154, 0, 0.216, 0.122, 0.154); if (k.mark == "dog") { O(0, 0.218, 0.03, 0.03, "#ffd23f"); F(0, 0.218, 0.011, 0.011, "#c98a0c"); } else { double b = k.mark == "cow" ? 0.043 : 0.03; O(0, 0.222, b, b, "#ffd23f"); C("#c98a0c", 0.009, -b * 0.8, 0.23, 0, 0.24, b * 0.8, 0.23); F(0, 0.222 + b * 0.55, b * 0.22, b * 0.22, "#7a4f0a"); } }
            foreach (var sd in new[] { -1, 1 })
            {
                if (sd > 0 && phone != null) continue;
                ctx.save(); ctx.translate(X + sd * 0.135 * S, Y + 0.175 * S); ctx.rotate(sd * (-0.5 - wave * (1.75 + Math.sin(t * 12) * 0.25))); double px = X, py = Y; X = 0; Y = 0;
                string paw = k.foot != k.c && k.mark != "panda" ? k.foot : limb; F(-sd * 0.004, 0.088, 0.056, 0.113, "rgba(70,25,60,.16)"); O(0, 0.075, 0.05, 0.1, limb); O(0, 0.15, 0.052, 0.046, paw); string line = paw == "#ffffff" ? "#c2cdea" : deep(paw, 0.3); foreach (var i in new[] { -1, 1 }) C(line, 0.008, i * 0.016, 0.172, i * 0.017, 0.18, i * 0.016, 0.188);
                X = px; Y = py; ctx.restore();
            }
        }
        static bool Tufted(Look k) => k.mark == "dog" || k.mark == "cat" || k.mark == "fox" || k.mark == "tiger" || k.mark == "squirrel" || k.mark == "mane" || k.mark == null && (k.ears == "round" || k.ears == "big");

        static void spikes(double u, double v, double ru, double rv)
        {
            for (int ring = 0; ring < 2; ring++) { double q = 1 - ring * 0.16; string c = ring == 0 ? "#7a4a35" : "#93593c"; ctx.beginPath(); for (int i = 0; i < 36; i++) { double a = i * TAU / 36 + ring * 0.09, r = (i % 2 == 0 ? 1.18 : 0.93) * q; ctx.lineTo(X + (u + Math.cos(a) * ru * r) * S, Y + (v + Math.sin(a) * rv * r) * S); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); ctx.lineJoin = "round"; ctx.lineWidth = S * 0.02; ctx.strokeStyle = c; ctx.stroke(); }
        }

        static void ears(Look k)
        {
            double tw = Math.sin(t * 2.1 + X) * 0.006;
            foreach (var sd in new[] { -1, 1 }) switch (k.ears)
                {
                    case "round": O(sd * 0.24, -0.345, 0.102, 0.1, k.ear); O(sd * 0.236, -0.335, 0.062, 0.06, k.inner); break;
                    case "big": O(sd * 0.28, -0.33, 0.16, 0.155, k.ear); O(sd * 0.28, -0.322, 0.11, 0.105, k.inner); break;
                    case "tiny": O(sd * 0.21, -0.375, 0.062, 0.058, k.ear); F(sd * 0.212, -0.368, 0.034, 0.031, k.inner); break;
                    case "monkey": O(sd * 0.335, -0.13, 0.102, 0.112, k.ear); O(sd * 0.338, -0.128, 0.064, 0.074, k.inner); break;
                    case "elephant": O(sd * (0.35 + tw), -0.12, 0.165, 0.215, shade(k.c, -0.06), sd * -0.12); O(sd * (0.365 + tw), -0.11, 0.105, 0.15, "#ffb8d2", sd * -0.12); break;
                    case "long": Leaf(sd * 0.115, -0.33, 0.066, 0.29, sd * 0.13 + tw * 4, k.ear, 0.85); Leaf(sd * 0.119, -0.345, 0.036, 0.225, sd * 0.13 + tw * 4, k.inner, 0.85); break;
                    case "side": Leaf(sd * 0.27, -0.21, 0.062, 0.2, sd * (1.72 + tw * 5), k.ear, 0.55); Leaf(sd * 0.3, -0.206, 0.034, 0.14, sd * (1.72 + tw * 5), k.inner, 0.55); break;
                    case "fold": Leaf(sd * 0.2, -0.3, 0.092, 0.18, sd * 0.42, k.ear, 0.4); Leaf(sd * 0.205, -0.315, 0.055, 0.12, sd * 0.42, "#ff9dbb", 0.4); Leaf(sd * 0.265, -0.455, 0.05, 0.1, sd * 2.55, shade(k.ear, 0.12), 0.4); break;
                    case "point": double pl = k.mark == "fox" ? 0.255 : 0.225; Leaf(sd * 0.198, -0.285, 0.105, pl, sd * 0.33, k.ear, 0.16); Leaf(sd * 0.202, -0.295, 0.064, pl * 0.72, sd * 0.33, k.inner, 0.16); if (k.mark == "squirrel") Leaf(sd * 0.268, -0.47, 0.022, 0.07, sd * 0.4, k.ear, 0.1); break;
                    case "horse": Leaf(sd * 0.19, -0.33, 0.06, 0.175, sd * 0.24, k.ear, 0.3); Leaf(sd * 0.192, -0.338, 0.033, 0.12, sd * 0.24, k.inner, 0.3); break;
                    case "frog": O(sd * 0.17, -0.375, 0.105, 0.1, k.c); break;
                }
        }

        static void head(Look k, double seed)
        {
            string m = k.mark;
            if (m == "mane") { for (int i = 0; i < 14; i++) { double a = i * TAU / 14; O(Math.cos(a) * 0.335, HY + Math.sin(a) * 0.29, 0.105, 0.105, i % 2 == 0 ? "#e8691f" : "#f58232"); } }
            if (m == "hedgehog") spikes(0, HY - 0.035, HX, HR);
            if (m == "horse") foreach (var (u, v, r) in new[] { (-0.2, -0.36, 0.09), (0.02, -0.42, 0.1), (0.2, -0.36, 0.09) }) O(u, v, r, r, "#6b3b22");
            if (m == "zebra") foreach (var (u, v, r) in new[] { (-0.1, -0.41, 0.07), (0.0, -0.44, 0.075), (0.1, -0.41, 0.07) }) O(u, v, r, r, "#4b4158");
            if (m == "dino") foreach (var (u, v, r) in new[] { (-0.17, -0.38, 0.06), (0.0, -0.43, 0.075), (0.17, -0.38, 0.06) }) O(u, v, r, r, "#ff8a3d");
            if (m == "giraffe") foreach (var sd in new[] { -1, 1 }) { C("#ffb52e", 0.035, sd * 0.1, -0.38, sd * 0.11, -0.42, sd * 0.115, -0.46); O(sd * 0.115, -0.48, 0.042, 0.04, "#a8662a"); }
            if (m == "cow" || m == "goat") foreach (var sd in new[] { -1, 1 }) C(m == "cow" ? "#ffd27a" : "#c79a6a", 0.05, sd * 0.15, -0.38, sd * 0.17, -0.44, sd * (m == "cow" ? 0.12 : 0.21), -0.49);
            ears(k);
            // fur on the cheeks and a tuft on the top
            if (m == "cat" || m == "fox" || m == "tiger") foreach (var sd in new[] { -1, 1 }) { string f = m == "fox" ? k.light : k.c; Leaf(sd * 0.29, HY + 0.13, 0.05, 0.1, sd * 1.75, f, 0.12); Leaf(sd * 0.26, HY + 0.19, 0.045, 0.1, sd * 2.1, f, 0.12); }
            if (Tufted(k) && m != "mane") { Leaf(-0.035, HY - 0.255, 0.03, 0.075, -0.55, k.c, 0.2); Leaf(0.035, HY - 0.255, 0.03, 0.075, 0.6, k.c, 0.2); Leaf(0, HY - 0.255, 0.034, 0.1, 0.05, k.c, 0.2); }
            if (m == "hedgehog") Skull(HY + 0.05, HX * 0.86, HR * 0.8, k.c); else Skull(HY, HX, HR, k.c);
            Glow(-0.13, HY - 0.17, 0.15, 0.07, "255,255,255", k.c == "#ffffff" ? 0.9 : 0.34, -0.35); // shine
            double ev = HY + 0.005, eu = 0.142; bool open = true; double my = HY + 0.145;
            // markings under the eyes
            if (m == "cow") { F(0.17, HY - 0.05, 0.13, 0.145, "#4b4158", 0.3); F(0.152, HY - 0.005, 0.083, 0.1, "#ffffff"); }
            if (m == "dog") F(0.155, HY - 0.03, 0.115, 0.135, "#d9853f", 0.2);
            if (m == "panda") foreach (var sd in new[] { -1, 1 }) { F(sd * 0.155, HY + 0.01, 0.092, 0.112, "#3f3650", sd * 0.45); F(sd * eu, ev, 0.066, 0.082, "#ffffff"); }
            if (m == "fox") foreach (var sd in new[] { -1, 1 }) F(sd * 0.15, HY + 0.12, 0.165, 0.125, k.light, sd * -0.35);
            if (m == "monkey") { foreach (var sd in new[] { -1, 1 }) F(sd * 0.115, HY + 0.01, 0.13, 0.145, k.light); F(0, HY + 0.13, 0.225, 0.13, k.light); }
            if (m == "tiger") { foreach (var (a, b, c, d) in new[] { (0.0, -0.27, 0.0, -0.17), (-0.075, -0.25, -0.06, -0.175), (0.075, -0.25, 0.06, -0.175) }) C("#5b2f38", 0.03, a, HY + b, a, HY + b, c, HY + d); foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 2; i++) C("#5b2f38", 0.028, sd * 0.315, HY + 0.02 + i * 0.075, sd * 0.28, HY + 0.03 + i * 0.075, sd * 0.25, HY + 0.02 + i * 0.075); }
            if (m == "cat") foreach (var u in new[] { -0.07, 0.0, 0.07 }) C("#e2701a", 0.03, u, HY - (u == 0 ? 0.265 : 0.25), u, HY - 0.2, u * 0.85, HY - 0.175);
            if (m == "zebra") { foreach (var sd in new[] { -1, 1 }) { C("#4b4158", 0.03, sd * 0.09, HY - 0.255, sd * 0.09, HY - 0.2, sd * 0.05, HY - 0.16); for (int i = 0; i < 3; i++) C("#4b4158", 0.03, sd * 0.315, HY - 0.07 + i * 0.08, sd * 0.28, HY - 0.05 + i * 0.08, sd * 0.24, HY - 0.06 + i * 0.08); } }
            if (m == "giraffe") foreach (var (u, v, r) in new[] { (-0.24, -0.13, 0.04), (0.25, -0.12, 0.042), (0.0, -0.21, 0.04), (0.29, 0.03, 0.028), (-0.29, 0.04, 0.028) }) F(u, HY + v, r, r * 0.9, "#d9882a");
            if (m == "horse") { Leaf(0, HY + 0.07, 0.04, 0.28, 0, "#ffffff", 0.5, true); foreach (var (u, r) in new[] { (-0.05, 0.42), (0.055, -0.38), (0.0, 0.04) }) Leaf(u * 0.6, HY - 0.29, 0.048, 0.15, Math.PI + r, "#7d4729", 0.2); }
            if (m == "mane") foreach (var (u, r) in new[] { (-0.06, 0.5), (0.06, -0.5), (0.0, 0.0) }) Leaf(u * 0.6, HY - 0.285, 0.045, 0.12, Math.PI + r, "#f58232", 0.2);
            if (m == "wool") foreach (var (u, v, r) in new[] { (-0.27, -0.13, 0.09), (-0.17, -0.23, 0.105), (0.0, -0.265, 0.115), (0.17, -0.23, 0.105), (0.27, -0.13, 0.09) }) O(u, HY + v, r, r, "#ffffff");
            if (m == "squirrel") foreach (var sd in new[] { -1, 1 }) F(sd * 0.13, HY + 0.12, 0.13, 0.1, k.light);
            // frogs and crocodiles look out of the bumps on top of the head
            if (k.ears == "frog") { foreach (var sd in new[] { -1, 1 }) F(sd * 0.17, -0.38, 0.076, 0.078, "#ffffff"); eyes(0.166, -0.375, 0.046, seed); } else { eyes(eu, ev, 0.056, seed); if (m != "panda" && m != "hedgehog") brows(eu, ev - 0.104, k.c == "#ffffff" ? "#a9a3bd" : deep(k.c, 0.38)); }
            cheeks(0.248, HY + 0.1);
            switch (m)
            {
                case "pig": O(0, HY + 0.115, 0.105, 0.073, "#ff7ea6"); foreach (var sd in new[] { -1, 1 }) F(sd * 0.038, HY + 0.115, 0.017, 0.026, "#c43a6c"); grin(0, HY + 0.2, 0.05); return;
                case "cow": case "hippo": case "horse": case "giraffe": case "zebra": case "goat":
                    O(0, HY + 0.165, m == "hippo" ? 0.215 : 0.175, m == "hippo" ? 0.125 : 0.108, k.light); foreach (var sd in new[] { -1, 1 }) F(sd * (m == "hippo" ? 0.1 : 0.065), HY + 0.12, 0.018, 0.022, k.nose);
                    grin(0, HY + 0.175, 0.062); if (m == "hippo") foreach (var sd in new[] { -1, 1 }) F(sd * 0.032, HY + 0.196, 0.016, 0.018, "#ffffff"); if (m == "goat") O(0, HY + 0.31, 0.045, 0.06, "#ffffff"); return;
                case "trunk": grin(0.1, HY + 0.17, 0.05); C(shade(k.c, -0.16), 0.115, 0, HY + 0.08, -0.03, HY + 0.31, -0.15, HY + 0.3 + Math.sin(t * 2) * 0.01); C(shade(k.c, 0.1), 0.095, 0, HY + 0.07, -0.03, HY + 0.3, -0.15, HY + 0.29 + Math.sin(t * 2) * 0.01); for (int i = 0; i < 3; i++) C("rgba(50,80,150,.28)", 0.012, -0.045 - i * 0.01, HY + 0.12 + i * 0.045, -0.005 - i * 0.01, HY + 0.13 + i * 0.045, 0.034 - i * 0.012, HY + 0.12 + i * 0.045); return;
                case "frog": foreach (var sd in new[] { -1, 1 }) F(sd * 0.03, HY - 0.0, 0.009, 0.012, "#2f8a2a"); grin(0, HY + 0.06, 0.15); return;
                case "croc": O(0, HY + 0.12, 0.27, 0.15, "#5fd06f"); foreach (var sd in new[] { -1, 1 }) F(sd * 0.075, HY + 0.03, 0.02, 0.024, "#1f7a3a"); C("#1f7a3a", 0.018, -0.18, HY + 0.14, 0, HY + 0.25, 0.18, HY + 0.14); foreach (var u in new[] { -0.11, -0.04, 0.04, 0.11 }) P("#ffffff", u - 0.012, HY + 0.2 - Math.abs(u) * 0.35, u + 0.012, HY + 0.2 - Math.abs(u) * 0.35, u, HY + 0.215 - Math.abs(u) * 0.35); return;
                case "turtle": case "dino": foreach (var sd in new[] { -1, 1 }) F(sd * 0.026, HY + 0.085, 0.009, 0.011, shade(k.c, -0.45)); grin(0, HY + 0.125, 0.075); return;
                case "monkey": F(0, HY + 0.085, 0.035, 0.022, k.nose); grin(0, HY + 0.135, 0.08); return;
                case "fox": case "squirrel": case "hedgehog": my = HY + 0.155; snout(HY + 0.15, 0.1, k.light, k.nose, 0.043, 0.038); break;
                default: snout(HY + 0.145, 0.125, k.light, k.nose, 0.045); break;
            }
            if (k.ears == "flop") foreach (var sd in new[] { -1, 1 })
                {   // floppy ears hang from the top of the head
                    double q = Math.sin(t * 2.1 + X) * 0.006; void lobe(double g, Paint f) { ctx.beginPath(); void B(double a, double b, double c, double d, double u, double v) => ctx.bezierCurveTo(X + sd * a * S, Y + b * S, X + sd * c * S, Y + d * S, X + sd * u * S, Y + v * S); ctx.moveTo(X + sd * 0.17 * S, Y - 0.375 * S); B(0.27, -0.43, 0.38, -0.36, 0.405 + g + q, -0.19); B(0.44 + g + q, -0.02, 0.42 + g + q, 0.07 + g, 0.345 + q, 0.065 + g); B(0.265 - g + q, 0.055, 0.27 - g, -0.1, 0.255 - g, -0.19); B(0.245, -0.27, 0.19, -0.3, 0.17, -0.375); ctx.closePath(); ctx.fillStyle = f; ctx.fill(); }
                    lobe(0.008, "rgba(90,40,30,.18)"); lobe(0, lin(X, Y - 0.38 * S, X, Y + 0.07 * S, shade(k.ear, 0.2), k.ear, deep(k.ear, 0.2)));
                }
            if (k.ears == "long" || m == "squirrel") { double tv = HY + (m == "squirrel" ? 0.173 : 0.172); rrect(ctx, X - 0.024 * S, Y + tv * S, 0.048 * S, 0.036 * S, 0.01 * S); ctx.fillStyle = "#ffffff"; ctx.fill(); C("#cfd6ea", 0.005, 0, tv + 0.004, 0, tv + 0.015, 0, tv + 0.03); }
            if (m == "cat" || k.ears == "big") foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 2; i++) C("rgba(90,50,60,.55)", 0.01, sd * 0.2, HY + 0.125 + i * 0.04, sd * 0.26, HY + 0.12 + i * 0.05, sd * 0.35, HY + 0.1 + i * 0.075);
        }

        static void beak(double v, double w, double h, string c = "#ffab2e")
        {
            F(0, v + h * 0.62, w * 0.62, h * 0.62, "#8f1f45"); F(0, v + h * 0.82, w * 0.4, h * 0.36, "#ff6f91"); C(deep(c, 0.16), h * 0.3, -w * 0.5, v + h * 0.75, 0, v + h * 1.65, w * 0.5, v + h * 0.75);
            double x = X, y = Y + v * S, a = w * S, b = h * S; ctx.beginPath(); ctx.moveTo(x - a, y + b * 0.1); ctx.bezierCurveTo(x - a * 0.7, y - b * 0.5, x - a * 0.35, y - b * 1.15, x, y - b * 1.15); ctx.bezierCurveTo(x + a * 0.35, y - b * 1.15, x + a * 0.7, y - b * 0.5, x + a, y + b * 0.1); ctx.quadraticCurveTo(x + a * 0.5, y + b * 0.75, x, y + b * 0.8); ctx.quadraticCurveTo(x - a * 0.5, y + b * 0.75, x - a, y + b * 0.1); ctx.closePath(); ctx.fillStyle = Vol(x - a * 0.2, y - b * 0.7, a * 1.5, c); ctx.fill();
            foreach (var sd in new[] { -1, 1 }) F(sd * w * 0.24, v - h * 0.35, 0.007, 0.009, deep(c, 0.45)); F(-w * 0.2, v - h * 0.8, w * 0.2, h * 0.13, "rgba(255,255,255,.7)", -0.35);
        }

        /// <summary>The broad flat bill of a duck, turned up into a smile.</summary>
        static void bill(double v)
        {
            const string c = "#ffab2e"; F(0, v + 0.042, 0.09, 0.04, "#8f1f45"); F(0, v + 0.056, 0.055, 0.022, "#ff6f91"); C(deep(c, 0.14), 0.018, -0.08, v + 0.045, 0, v + 0.115, 0.08, v + 0.045);
            double x = X, y = Y + v * S, a = S; ctx.beginPath(); ctx.moveTo(x, y - 0.062 * a); ctx.bezierCurveTo(x + 0.06 * a, y - 0.062 * a, x + 0.06 * a, y - 0.012 * a, x + 0.125 * a, y - 0.012 * a); ctx.bezierCurveTo(x + 0.165 * a, y - 0.008 * a, x + 0.15 * a, y + 0.036 * a, x + 0.115 * a, y + 0.038 * a); ctx.bezierCurveTo(x + 0.07 * a, y + 0.058 * a, x - 0.07 * a, y + 0.058 * a, x - 0.115 * a, y + 0.038 * a);
            ctx.bezierCurveTo(x - 0.15 * a, y + 0.036 * a, x - 0.165 * a, y - 0.008 * a, x - 0.125 * a, y - 0.012 * a); ctx.bezierCurveTo(x - 0.06 * a, y - 0.012 * a, x - 0.06 * a, y - 0.062 * a, x, y - 0.062 * a); ctx.closePath(); ctx.fillStyle = Vol(x - 0.03 * a, y - 0.03 * a, 0.17 * a, c); ctx.fill();
            foreach (var sd in new[] { -1, 1 }) F(sd * 0.024, v - 0.022, 0.007, 0.01, deep(c, 0.45)); F(-0.045, v + 0.0, 0.03, 0.007, "rgba(255,255,255,.65)", -0.25);
        }

        static void bird(string e, double wave)
        {
            string c = e == "🐔" ? "#ffffff" : e == "🐧" ? "#3b5bb5" : e == "🦉" ? "#a8693a" : e == "🦆" ? "#cfa77c" : "#ffd12e", w2 = e == "🐔" ? "#e6ecfa" : e == "🦆" ? "#b98a5e" : deep(c, 0.12); double fl = wave * (0.9 + Math.sin(t * 14) * 0.5), v = -0.06; bool hen = e == "🐔", duck = e == "🦆", owl = e == "🦉", pen = e == "🐧";
            foreach (var sd in new[] { -1, 1 }) { for (int i = -1; i <= 1; i++) O(sd * 0.1 + i * 0.043, 0.458 - Math.abs(i) * 0.006, 0.032, 0.034, ORANGE, i * -0.35); }
            if (!pen) for (int i = 0; i < 3; i++) Leaf(0.17, 0.33 - i * 0.03, 0.05, hen ? 0.24 : 0.17, 1.25 - i * 0.34, i % 2 == 0 ? w2 : c, 0.5);
            if (hen) foreach (var (a, b, r) in new[] { (-0.08, 0.13, -0.45), (0.08, 0.13, 0.45), (0.0, 0.17, 0.0) }) Leaf(a * 0.7, -0.32, 0.045, b, r, "#ff4b4b", 0.95);
            if (owl) foreach (var sd in new[] { -1, 1 }) { Leaf(sd * 0.19, -0.27, 0.085, 0.21, sd * 0.42, c, 0.15); Leaf(sd * 0.195, -0.28, 0.045, 0.14, sd * 0.42, "#ffc9a0", 0.15); }
            Pear(0.02, 0.46, 0.245, c, 0.75);
            if (pen) O(0, 0.27, 0.18, 0.175, "#ffffff"); else O(0, 0.3, 0.165, 0.145, hen ? "#ffffff" : owl ? "#ffe0b0" : duck ? "#fff1da" : "#ffeb94");
            if (owl) for (int i = 0; i < 5; i++) { double fx = -0.075 + (i % 3) * 0.075 + (i / 3) * 0.037, fy = 0.25 + (i / 3) * 0.065; C("#c98a50", 0.016, fx - 0.024, fy, fx, fy + 0.034, fx + 0.024, fy); }
            else if (!pen && !hen) foreach (var u in new[] { -0.045, 0.045, 0.0 }) Leaf(u, 0.185, 0.035, 0.08, Math.PI - u * 4, duck ? "#fff1da" : "#ffeb94", 0.3, true);
            Glow(0, 0.17, 0.2, 0.09, "60,20,70", 0.26);
            foreach (var sd in new[] { -1, 1 })
            {
                ctx.save(); ctx.translate(X + sd * 0.215 * S, Y + 0.13 * S); ctx.rotate(sd * (-0.3 - fl * 1.2)); double px = X, py = Y; X = 0; Y = 0;
                if (pen) Leaf(0, -0.02, 0.055, 0.24, Math.PI, deep(c, 0.08), 0.8); else { Leaf(-sd * 0.028, 0.03, 0.042, 0.19, Math.PI + sd * 0.12, deep(w2, 0.08), 0.6); Leaf(sd * 0.03, 0.02, 0.042, 0.18, Math.PI - sd * 0.2, deep(w2, 0.04), 0.6); Leaf(0, 0.0, 0.055, 0.2, Math.PI, w2, 0.7); O(0, 0.03, 0.068, 0.075, c); }
                X = px; Y = py; ctx.restore();
            }
            if (duck) { O(0, 0.17, 0.165, 0.05, "#ffffff"); }
            string hc = duck ? "#1fa56c" : c; if (hen) { } else if (!owl) foreach (var u in new[] { -0.5, 0.5, 0.0 }) Leaf(u * 0.05, -0.35, 0.026, u == 0 ? 0.12 : 0.085, u, hc, 0.25);
            Skull(-0.1, 0.315, 0.285, hc);
            if (pen) { foreach (var sd in new[] { -1, 1 }) F(sd * 0.115, -0.07, 0.155, 0.175, "#ffffff"); F(0, 0.03, 0.225, 0.13, "#ffffff"); }
            if (owl) foreach (var sd in new[] { -1, 1 }) { O(sd * 0.13, -0.07, 0.15, 0.155, "#ffe9c4"); F(sd * 0.13, -0.07, 0.108, 0.115, "#ffffff"); }
            if (duck) foreach (var sd in new[] { -1, 1 }) Glow(sd * 0.13, v, 0.12, 0.13, "150,240,190", 0.45);
            Glow(-0.13, -0.28, 0.14, 0.065, "255,255,255", hen ? 0.9 : 0.4, -0.35);
            eyes(0.13, v, owl ? 0.068 : 0.056, X * 0.01); if (!owl) brows(0.13, v - 0.104, hen ? "#a9a3bd" : pen ? "#c2cdea" : deep(hc, 0.38)); cheeks(0.235, v + 0.105, 0.045);
            if (hen) foreach (var sd in new[] { -1, 1 }) O(sd * 0.026, 0.115, 0.03, 0.046, "#ff4b4b", sd * -0.15);
            if (duck) bill(0.06); else beak(0.04, owl ? 0.045 : 0.062, 0.048);
        }

        static void other(string e, double wave)
        {
            double sw = Math.sin(t * 3 + X * 0.01), flap = 0.8 + 0.2 * Math.abs(Math.sin(t * 9));
            switch (e)
            {
                case "🐝": case "🐞":
                    bool bee = e == "🐝"; if (bee) foreach (var sd in new[] { -1, 1 }) { F(sd * 0.27 * flap, -0.2, 0.15 * flap, 0.2, "rgba(215,242,255,.92)", sd * 0.6); F(sd * 0.26 * flap, -0.17, 0.08 * flap, 0.12, "rgba(255,255,255,.8)", sd * 0.6); }
                    foreach (var sd in new[] { -1, 1 }) { C("#3f3650", 0.022, sd * 0.09, -0.27, sd * 0.1, -0.38, sd * 0.17, -0.41); O(sd * 0.18, -0.42, 0.037, 0.037, bee ? "#ffb52e" : "#ff4b4b"); O(sd * 0.11, 0.42, 0.065, 0.045, "#3f3650"); }
                    if (bee) { O(0, 0.17, 0.27, 0.25, "#ffc61f"); ctx.save(); oval(0, 0.17, 0.27, 0.25, 0); ctx.clip(); for (int i = 0; i < 2; i++) C("#4a3548", 0.07, -0.32, 0.2 + i * 0.13, 0, 0.27 + i * 0.13, 0.32, 0.2 + i * 0.13); ctx.restore(); O(0, -0.08, 0.31, 0.25, "#ffd93b"); }
                    else { O(0, 0.14, 0.345, 0.29, "#ff3f45"); C("#3f3650", 0.022, 0, 0, 0, 0.2, 0, 0.42); foreach (var sd in new[] { -1, 1 }) { F(sd * 0.18, 0.15, 0.062, 0.062, "#3f3650"); F(sd * 0.12, 0.31, 0.05, 0.05, "#3f3650"); } O(0, -0.12, 0.265, 0.21, "#54496b"); foreach (var sd in new[] { -1, 1 }) F(sd * 0.12, -0.12, 0.078, 0.094, "#ffffff"); }
                    eyes(0.12, -0.11, 0.055, 1.3); cheeks(0.215, -0.02, 0.042); if (bee) grin(0, 0.0, 0.06); else { F(0, -0.005, 0.045, 0.025, "#ff6f91"); } break;
                case "🐟":
                    O(-0.36, -0.1 + sw * 0.01, 0.1, 0.14, "#ff7a1f", 0.5 + sw * 0.1); O(-0.36, 0.12 + sw * 0.01, 0.1, 0.14, "#ff7a1f", -0.5 + sw * 0.1); O(0.02, -0.28, 0.17, 0.1, "#ff7a1f"); O(0.05, 0.02, 0.36, 0.3, "#ff9a2b");
                    ctx.save(); oval(0.05, 0.02, 0.36, 0.3, 0); ctx.clip(); C("#ffffff", 0.075, -0.17, -0.3, -0.11, 0, -0.17, 0.35); ctx.restore(); O(-0.06, 0.16, 0.09, 0.055, "#ff7a1f", 0.5 + sw * 0.2); F(0.0, -0.17, 0.08, 0.026, "rgba(255,255,255,.45)", -0.3); X += 0.13 * S; eyes(0.105, -0.03, 0.055, 0.4); cheeks(0.18, 0.07, 0.04); grin(0, 0.085, 0.06); X -= 0.13 * S; break;
                case "🐙":
                    for (int i = 0; i < 6; i++) { double u = -0.27 + i * 0.108; C(i % 2 == 0 ? "#c04be0" : "#d56bf0", 0.1, u * 0.7, 0.15, u * 1.05, 0.3, u * 1.25 + sw * 0.025 * (i % 2 == 0 ? 1 : -1), 0.41); }
                    O(0, -0.08, 0.34, 0.32, "#d56bf0"); F(-0.16, -0.28, 0.07, 0.03, "rgba(255,255,255,.5)", -0.5); foreach (var (a, b, r) in new[] { (0.17, -0.27, 0.035), (0.25, -0.19, 0.024) }) F(a, b, r, r, "#eeb0ff"); eyes(0.135, -0.05, 0.06, 2.2); cheeks(0.24, 0.05); grin(0, 0.06, 0.07); break;
                case "🐳":
                    double sp = Math.sin(t * 4) * 0.012; foreach (var sd in new[] { -1, 1 }) C("#c4f0ff", 0.035, 0, -0.27, sd * 0.02, -0.44 + sp, sd * 0.12, -0.4 + sp); foreach (var sd in new[] { -1, 1 }) O(0.4 + sd * 0.055, -0.19 + sw * 0.01, 0.055, 0.1, "#2f8fe8", sd * 0.7); C("#2f8fe8", 0.12, 0.24, 0.18, 0.41, 0.12, 0.4, -0.11 + sw * 0.01);
                    O(-0.04, 0.05, 0.37, 0.31, "#3da2f5"); ctx.save(); oval(-0.04, 0.05, 0.37, 0.31, 0); ctx.clip(); F(-0.04, 0.37, 0.36, 0.2, "#e4f6ff"); ctx.restore(); F(-0.2, -0.15, 0.08, 0.03, "rgba(255,255,255,.45)", -0.5); X -= 0.06 * S; eyes(0.165, 0.0, 0.056, 3.1); cheeks(0.265, 0.09); grin(0, 0.085, 0.075); X += 0.06 * S; break;
                case "🐬":
                    foreach (var sd in new[] { -1, 1 }) O(-0.37, 0.24 + sd * 0.06 + sw * 0.012, 0.055, 0.1, "#3f86d9", sd * 0.9 + 0.5); C("#4b97e8", 0.13, -0.33, 0.24 + sw * 0.012, -0.22, 0.28, -0.08, 0.15); P("#3f86d9", -0.15, -0.18, -0.2, -0.36, 0.02, -0.24); O(0.3, 0.09, 0.15, 0.075, "#5aa7f2", 0.12); O(0.02, 0.0, 0.29, 0.255, "#5aa7f2"); ctx.save(); oval(0.02, 0.0, 0.29, 0.255, 0); ctx.clip(); F(0.05, 0.27, 0.27, 0.17, "#e8f6ff"); ctx.restore();
                    O(-0.1, 0.24, 0.055, 0.1, "#3f86d9", 0.7 + sw * 0.15); X += 0.08 * S; eyes(0.115, -0.045, 0.054, 1.9); cheeks(0.18, 0.05, 0.04); C(EYE, 0.016, -0.02, 0.1, 0.12, 0.17, 0.3, 0.1); X -= 0.08 * S; break;
                case "🦀":
                    foreach (var sd in new[] { -1, 1 }) { for (int i = 0; i < 3; i++) C("#d93a35", 0.045, sd * 0.22, 0.2, sd * (0.36 + i * 0.02), 0.16 + i * 0.07, sd * (0.4 - i * 0.05), 0.3 + i * 0.06); double lift = wave * 0.1 + sw * 0.012; C("#d93a35", 0.055, sd * 0.25, 0.08, sd * 0.4, 0.05, sd * 0.38, -0.1 - lift); O(sd * 0.38, -0.18 - lift, 0.105, 0.115, "#ff5147"); P("#d93a35", sd * 0.38, -0.3 - lift, sd * 0.4, -0.3 - lift, sd * 0.385, -0.2 - lift); C("#ff5147", 0.05, sd * 0.13, 0, sd * 0.13, -0.1, sd * 0.13, -0.16); }
                    O(0, 0.14, 0.32, 0.225, "#ff5147"); foreach (var sd in new[] { -1, 1 }) O(sd * 0.13, -0.17, 0.092, 0.097, "#ffffff"); eyes(0.126, -0.165, 0.052, 0.9); cheeks(0.21, 0.13); grin(0, 0.11, 0.085); break;
                case "🦋":
                    double w = flap; foreach (var sd in new[] { -1, 1 }) { O(sd * 0.25 * w, -0.12, 0.2 * w, 0.24, "#8b5cf6", sd * 0.45); F(sd * 0.27 * w, -0.14, 0.12 * w, 0.15, "#c4a5ff", sd * 0.45); O(sd * 0.21 * w, 0.2, 0.155 * w, 0.18, "#ff6fb0", sd * -0.4); F(sd * 0.22 * w, 0.21, 0.08 * w, 0.1, "#ffc21a", sd * -0.4); C("#5b4470", 0.02, sd * 0.05, -0.3, sd * 0.06, -0.41, sd * 0.13, -0.44); F(sd * 0.135, -0.445, 0.028, 0.028, "#ffc21a"); }
                    O(0, 0.18, 0.085, 0.22, "#7a5a9a"); O(0, -0.12, 0.185, 0.175, "#ffd9b0"); eyes(0.078, -0.12, 0.042, 2.7); cheeks(0.13, -0.05, 0.03); grin(0, -0.045, 0.04); break;
            }
        }
    }
}
