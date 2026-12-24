using System.Collections.Generic;
using static Bublinky.G;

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
        /// <summary>A plump ellipse: a little lighter at the top, a little darker at the bottom. White gets a hint of blue at the bottom.</summary>
        static void O(double u, double v, double ru, double rv, string c, double rot = 0)
        {
            oval(u, v, ru, rv, rot); double r = Math.max(ru, rv) * S; var g = ctx.createLinearGradient(0, Y + v * S - r, 0, Y + v * S + r);
            if (c == "#ffffff") { g.addColorStop(0, c); g.addColorStop(0.45, "#fbfcff"); g.addColorStop(1, "#cbd6f0"); } else { g.addColorStop(0, shade(c, 0.16)); g.addColorStop(0.5, c); g.addColorStop(1, deep(c, 0.12)); }
            ctx.fillStyle = g; ctx.fill();
        }
        static void F(double u, double v, double ru, double rv, string c, double rot = 0) { oval(u, v, ru, rv, rot); ctx.fillStyle = c; ctx.fill(); }
        static void P(string c, params double[] p) { ctx.beginPath(); for (int i = 0; i < p.Length; i += 2) if (i == 0) ctx.moveTo(X + p[0] * S, Y + p[1] * S); else ctx.lineTo(X + p[i] * S, Y + p[i + 1] * S); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); ctx.lineJoin = "round"; ctx.lineWidth = S * 0.035; ctx.strokeStyle = c; ctx.stroke(); }
        /// <summary>A round-ended curve through one control point.</summary>
        static void C(string c, double w, double x0, double y0, double cx, double cy, double x1, double y1) { ctx.beginPath(); ctx.moveTo(X + x0 * S, Y + y0 * S); ctx.quadraticCurveTo(X + cx * S, Y + cy * S, X + x1 * S, Y + y1 * S); ctx.lineCap = "round"; ctx.lineWidth = w * S; ctx.strokeStyle = c; ctx.stroke(); }

        /// <summary>A deeper, still juicy shade of a colour (plain darkening turns it muddy).</summary>
        public static string deep(string c, double k) { var q = Css.Parse(c); UnityEngine.Color.RGBToHSV(q, out float h, out float s, out float v); q = UnityEngine.Color.HSVToRGB(h, UnityEngine.Mathf.Min(1, s * (1 + (float)k * 0.7f)), v * (1 - (float)k)); return $"rgb({(int)(q.r * 255)},{(int)(q.g * 255)},{(int)(q.b * 255)})"; }

        // ---------- the face ----------
        static void eyes(double du, double v, double r, double seed)
        {
            bool blink = (t + seed) % 4.1 < 0.13;
            foreach (var sd in new[] { -1, 1 })
            {
                double u = sd * du; if (blink) { C(EYE, r * 0.4, u - r, v, u, v + r * 0.7, u + r, v); continue; }
                F(u, v, r, r * 1.28, EYE); F(u, v + r * 0.62, r * 0.62, r * 0.42, "rgba(150,110,220,.55)"); F(u + r * 0.3, v - r * 0.48, r * 0.43, r * 0.47, "#ffffff"); F(u - r * 0.38, v + r * 0.42, r * 0.17, r * 0.18, "#ffffff");
            }
        }
        static void cheeks(double du, double v, double r = 0.05) { foreach (var sd in new[] { -1, 1 }) F(sd * du, v, r, r * 0.7, BLUSH); }
        /// <summary>A talking mouth: 0 nearly shut to 1 wide open; -1 = the usual smile.</summary>
        public static double talk = -1;
        static void grin(double u, double v, double w, bool open = true)
        {
            double d = talk < 0 ? 1 : 0.45 + talk * 0.95;
            if (!open) { C(EYE, 0.016, u - w, v, u, v + w * 1.1, u + w, v); return; }
            ctx.beginPath(); ctx.moveTo(X + (u - w) * S, Y + v * S); ctx.quadraticCurveTo(X + u * S, Y + (v + w * 0.3 * Math.min(1, d)) * S, X + (u + w) * S, Y + v * S); ctx.bezierCurveTo(X + (u + w * 0.95) * S, Y + (v + w * 1.5 * d) * S, X + (u - w * 0.95) * S, Y + (v + w * 1.5 * d) * S, X + (u - w) * S, Y + v * S); ctx.closePath(); ctx.fillStyle = "#8f1f45"; ctx.fill(); F(u, v + w * 0.86 * d, w * 0.5, w * 0.25 * d, "#ff6f91");
        }

        // ---------- the talking parrot of the phone ----------
        /// <summary>A bright parrot in a box of size s, its feet at y + s * 0.4. flap = 0 to 1 lifts the wings; hat = the funny voice it wears (see Phone).</summary>
        public static void parrot(double x, double y, double s, double flap, int hat, bool headOnly = false)
        {
            const string RED = "#ff4d4d"; ctx.save(); at(x, y, s);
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
            ctx.save(); at(x, y, s);
            if (LOOKS.TryGetValue(e, out var k)) { body(k, wave); at(x, y, s); head(k, e.Length + x * 0.01); if (phone != null) { at(x, y, s); calling(k); } }
            else if (BIRDS.Contains(e)) bird(e, wave); else other(e, wave);
            ctx.restore();
        }
        /// <summary>Only the head (animals without a separate head are drawn whole), about size wide, centred at (x, y).</summary>
        public static void face(string e, double x, double y, double size)
        {
            if (!LOOKS.TryGetValue(e, out var k)) { animal(e, x, y, size); return; }
            double s = size * 1.22; ctx.save(); at(x, y + 0.15 * s, s); head(k, e.Length + x * 0.01); ctx.restore();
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
                case "up": C(dark, 0.07, 0.13, 0.36, 0.34 + wag, 0.36, 0.31 + wag, 0.17); break;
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
            foreach (var sd in new[] { -1, 1 }) { O(sd * 0.105, 0.44, 0.1, 0.062, k.foot); if (k.foot == k.c && k.c != "#ffffff") F(sd * 0.112, 0.447, 0.045, 0.026, k.light); }
            if (k.mark == "wool") for (int i = 0; i < 9; i++) { double a = i * TAU / 9; O(Math.cos(a) * 0.155, 0.27 + Math.sin(a) * 0.115, 0.085, 0.085, "#ffffff"); }
            else O(0, 0.27, 0.19, 0.19, k.c);
            if (k.mark == "wool") F(0, 0.27, 0.16, 0.13, "#f4f7ff");
            else if (k.mark == "zebra") { foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 3; i++) C("#4b4158", 0.028, sd * 0.175, 0.2 + i * 0.07, sd * 0.12, 0.22 + i * 0.07, sd * 0.08, 0.2 + i * 0.07); }
            else if (k.mark == "cow") { F(0.115, 0.32, 0.06, 0.07, "#4b4158"); F(0, 0.33, 0.085, 0.075, "#ffc2d0"); }
            else F(0, 0.305, 0.125, 0.135, k.light);
            if (k.mark == "tiger") foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 2; i++) C("#5b2f38", 0.024, sd * 0.18, 0.25 + i * 0.075, sd * 0.15, 0.265 + i * 0.075, sd * 0.13, 0.25 + i * 0.075);
            if (k.mark == "giraffe") foreach (var sd in new[] { -1, 1 }) { F(sd * 0.15, 0.24, 0.03, 0.035, "#d9882a"); F(sd * 0.155, 0.335, 0.024, 0.028, "#d9882a"); }
            if (k.mark == "panda") O(0, 0.16, 0.185, 0.08, "#3f3650");
            foreach (var sd in new[] { -1, 1 })
            {
                if (sd > 0 && phone != null) continue;
                ctx.save(); ctx.translate(X + sd * 0.15 * S, Y + 0.18 * S); ctx.rotate(sd * (-0.55 - wave * (1.75 + Math.sin(t * 12) * 0.25))); double px = X, py = Y; X = 0; Y = 0; O(0, 0.075, 0.052, 0.1, limb); X = px; Y = py; ctx.restore();
            }
            F(0, 0.135, 0.17, 0.045, "rgba(60,20,70,.13)"); // the shadow of the big head
        }

        static void spikes(double u, double v, double ru, double rv)
        {
            for (int ring = 0; ring < 2; ring++) { double q = 1 - ring * 0.16; string c = ring == 0 ? "#7a4a35" : "#93593c"; ctx.beginPath(); for (int i = 0; i < 36; i++) { double a = i * TAU / 36 + ring * 0.09, r = (i % 2 == 0 ? 1.18 : 0.93) * q; ctx.lineTo(X + (u + Math.cos(a) * ru * r) * S, Y + (v + Math.sin(a) * rv * r) * S); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); ctx.lineJoin = "round"; ctx.lineWidth = S * 0.02; ctx.strokeStyle = c; ctx.stroke(); }
        }

        static void ears(Look k)
        {
            double tw = Math.sin(t * 2.1 + X) * 0.006;
            foreach (var sd in new[] { -1, 1 }) switch (k.ears)
                {
                    case "round": O(sd * 0.245, -0.365, 0.1, 0.1, k.ear); F(sd * 0.24, -0.355, 0.055, 0.055, k.inner); break;
                    case "big": O(sd * 0.28, -0.33, 0.16, 0.155, k.ear); F(sd * 0.28, -0.325, 0.105, 0.1, k.inner); break;
                    case "tiny": O(sd * 0.21, -0.39, 0.06, 0.055, k.ear); F(sd * 0.21, -0.385, 0.03, 0.028, k.inner); break;
                    case "monkey": O(sd * 0.335, -0.14, 0.1, 0.11, k.ear); F(sd * 0.335, -0.14, 0.06, 0.07, k.inner); break;
                    case "elephant": O(sd * (0.35 + tw), -0.13, 0.16, 0.21, shade(k.c, -0.06)); F(sd * (0.36 + tw), -0.12, 0.1, 0.145, "#ffb8d2"); break;
                    case "long": O(sd * (0.135 + tw), -0.4, 0.078, 0.18, k.ear, sd * 0.16); F(sd * (0.137 + tw), -0.4, 0.04, 0.125, k.inner, sd * 0.16); break;
                    case "side": O(sd * 0.36, -0.19 + tw, 0.115, 0.06, k.ear, sd * 0.25); F(sd * 0.36, -0.185 + tw, 0.07, 0.03, k.inner, sd * 0.25); break;
                    case "fold": P(k.ear, sd * 0.13, -0.38, sd * 0.29, -0.45, sd * 0.31, -0.25); break;
                    case "point": P(k.ear, sd * 0.09, -0.37, sd * 0.255, -0.485, sd * 0.31, -0.22); P(k.inner, sd * 0.175, -0.36, sd * 0.24, -0.42, sd * 0.262, -0.3); break;
                    case "horse": O(sd * 0.2, -0.4, 0.056, 0.095, k.ear, sd * 0.3); F(sd * 0.2, -0.392, 0.028, 0.058, k.inner, sd * 0.3); break;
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
            if (m == "hedgehog") O(0, HY + 0.05, HX * 0.84, HR * 0.78, k.c); else O(0, HY, HX, HR, k.c);
            F(-0.17, HY - 0.195, 0.07, 0.027, k.c == "#ffffff" ? "#ffffff" : "rgba(255,255,255,.4)", -0.45); // shine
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
            if (m == "horse") F(0, HY - 0.09, 0.05, 0.15, "#ffffff");
            if (m == "wool") foreach (var (u, v, r) in new[] { (-0.27, -0.13, 0.09), (-0.17, -0.23, 0.105), (0.0, -0.265, 0.115), (0.17, -0.23, 0.105), (0.27, -0.13, 0.09) }) O(u, HY + v, r, r, "#ffffff");
            if (m == "squirrel") foreach (var sd in new[] { -1, 1 }) F(sd * 0.13, HY + 0.12, 0.13, 0.1, k.light);
            // frogs and crocodiles look out of the bumps on top of the head
            if (k.ears == "frog") { foreach (var sd in new[] { -1, 1 }) F(sd * 0.17, -0.38, 0.076, 0.078, "#ffffff"); eyes(0.166, -0.375, 0.046, seed); } else eyes(eu, ev, 0.056, seed);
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
                case "fox": case "squirrel": case "hedgehog": my = HY + 0.155; F(0, HY + 0.105, 0.048, 0.034, k.nose); F(-0.013, HY + 0.095, 0.014, 0.008, "rgba(255,255,255,.8)"); break;
                default: F(0, HY + 0.145, 0.135, 0.1, k.light); F(0, HY + 0.09, 0.05, 0.035, k.nose); F(-0.014, HY + 0.079, 0.015, 0.009, "rgba(255,255,255,.8)"); break;
            }
            grin(0, my, 0.058, open);
            if (k.ears == "flop") foreach (var sd in new[] { -1, 1 }) O(sd * 0.315, HY - 0.035, 0.088, 0.175, k.ear, sd * -0.2);
            if (k.ears == "long" || m == "squirrel") { rrect(ctx, X - 0.026 * S, Y + (my + 0.012) * S, 0.052 * S, 0.034 * S, 0.01 * S); ctx.fillStyle = "#ffffff"; ctx.fill(); }
            if (m == "cat" || k.ears == "big") foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 2; i++) C("rgba(90,50,60,.55)", 0.01, sd * 0.2, HY + 0.125 + i * 0.04, sd * 0.26, HY + 0.12 + i * 0.05, sd * 0.35, HY + 0.1 + i * 0.075);
        }

        static void beak(double v, double w, double h, string c = ORANGE)
        {
            ctx.beginPath(); ctx.moveTo(X - w * S, Y + v * S); ctx.quadraticCurveTo(X, Y + (v - h * 1.1) * S, X + w * S, Y + v * S); ctx.quadraticCurveTo(X, Y + (v + h * 1.7) * S, X - w * S, Y + v * S); ctx.closePath(); ctx.fillStyle = c; ctx.fill();
            C(shade(c, -0.25), 0.012, -w * 0.8, v + 0.004, 0, v + h * 0.4, w * 0.8, v + 0.004); foreach (var sd in new[] { -1, 1 }) F(sd * w * 0.25, v - h * 0.22, 0.007, 0.009, shade(c, -0.35));
        }

        static void bird(string e, double wave)
        {
            string c = e == "🐔" ? "#ffffff" : e == "🐧" ? "#3b5bb5" : e == "🦉" ? "#a8693a" : e == "🦆" ? "#ecd2ac" : "#ffd12e"; double fl = wave * (0.9 + Math.sin(t * 14) * 0.5), v = -0.06;
            foreach (var sd in new[] { -1, 1 }) O(sd * 0.1, 0.455, 0.085, 0.042, ORANGE);
            if (e == "🐔") { foreach (var (a, b, r) in new[] { (-0.075, -0.4, 0.06), (0.0, -0.44, 0.07), (0.075, -0.4, 0.06) }) O(a, b, r, r, "#ff4b4b"); O(0.31, 0.14, 0.1, 0.13, "#eef3ff", 0.6); }
            if (e == "🐥" || e == "🦆") foreach (var u in new[] { -0.03, 0.0, 0.035 }) C(e == "🦆" ? "#249a68" : shade(c, -0.08), 0.03, 0, -0.36, u, -0.42, u * 2.2, -0.46);
            if (e == "🦉") foreach (var sd in new[] { -1, 1 }) P(c, sd * 0.13, -0.36, sd * 0.29, -0.44, sd * 0.29, -0.22);
            O(0, 0.18, 0.27, 0.27, c); O(0, -0.1, 0.32, 0.29, e == "🦆" ? "#2fb57c" : c);
            if (e == "🐧") { foreach (var sd in new[] { -1, 1 }) F(sd * 0.115, -0.07, 0.155, 0.18, "#ffffff"); F(0, 0.03, 0.2, 0.12, "#ffffff"); F(0, 0.23, 0.185, 0.2, "#ffffff"); }
            else if (e == "🦉") { F(0, 0.24, 0.17, 0.17, "#ffe0b0"); for (int i = 0; i < 5; i++) C("#c98a50", 0.018, -0.1 + (i % 3) * 0.075 + (i / 3) * 0.035, 0.2 + (i / 3) * 0.07, -0.075 + (i % 3) * 0.075 + (i / 3) * 0.035, 0.235 + (i / 3) * 0.07, -0.05 + (i % 3) * 0.075 + (i / 3) * 0.035, 0.2 + (i / 3) * 0.07); foreach (var sd in new[] { -1, 1 }) { O(sd * 0.13, -0.07, 0.145, 0.15, "#ffe9c4"); } }
            else F(0, 0.24, 0.17, 0.17, e == "🐔" ? "#ffffff" : e == "🦆" ? "#fff3dc" : "#fff0a0");
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(X + sd * 0.25 * S, Y + 0.1 * S); ctx.rotate(sd * (-0.25 - fl * 1.2)); double px = X, py = Y; X = 0; Y = 0; O(0, 0.1, 0.07, 0.14, e == "🐔" ? "#dfe8fb" : shade(c, -0.1)); X = px; Y = py; ctx.restore(); }
            F(-0.16, -0.3, 0.06, 0.025, "rgba(255,255,255,.5)", -0.45);
            eyes(0.13, v, e == "🦉" ? 0.07 : 0.056, X * 0.01); cheeks(0.23, v + 0.09, 0.045);
            if (e == "🐔") { O(-0.028, 0.115, 0.03, 0.045, "#ff4b4b"); O(0.028, 0.115, 0.03, 0.045, "#ff4b4b"); }
            if (e == "🦆") beak(0.04, 0.12, 0.055); else beak(0.035, 0.06, 0.05);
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
