using System;
using System.Collections.Generic;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>The pictures on the menu tiles: one big character or thing per game, no outlines (a 128 x 128 box, feet near y = 120).</summary>
    public static class MenuIcons
    {
        static void bub(double x, double y, double r) { flat(x, y, r, r, "rgba(255,255,255,.45)"); flat(x, y, r * 0.8, r * 0.8, "rgba(255,255,255,.3)"); flat(x - r * 0.35, y - r * 0.4, r * 0.25, r * 0.16, "#ffffff", -0.6); }
        static void buddy(int k, string shape, double x, double y, double r, double rot = 0) { ctx.save(); ctx.translate(x, y); ctx.rotate(rot); drawBuddy(KINDS[k], shape, r, 1.5); ctx.restore(); }
        static void card(double x, double y, double w, double h, double rot, string c, Action inside) { ctx.save(); ctx.translate(x, y); ctx.rotate(rot); box(-w / 2, -h / 2 + 3, w, h, 11, "rgba(43,35,64,.2)"); box(-w / 2, -h / 2, w, h, 11, "#ffffff"); box(-w / 2 + 4, -h / 2 + 4, w - 8, h - 8, 8, c); inside(); ctx.restore(); }
        static void star(double x, double y, double r, string c) { starPath(x, y, r); ctx.lineJoin = "round"; ctx.lineWidth = r * 0.3; ctx.fillStyle = ctx.strokeStyle = c; ctx.fill(); ctx.stroke(); }
        static void sign(double x, double y) { flat(x, y + 2, 19, 19, "rgba(43,35,64,.2)"); flat(x, y, 19, 19, "#ffffff"); star(x, y + 1, 10, "#ffc21a"); }

        static readonly Dictionary<string, Action> ICON = new Dictionary<string, Action>
        {
            ["drawlearn"] = () => { card(58, 66, 88, 96, -0.07, "#fffdf0", () => { ctx.save(); ctx.translate(0, 2); drawBuddy(KINDS[4], "heart", 27, 1.5); ctx.restore(); }); ctx.save(); ctx.translate(101, 78); ctx.rotate(0.5); drawCrayon(0, 0, 20, 78, "#3d8bff", false); ctx.restore(); },
            ["paint"] = () => { foreach (var (c, r, x) in new[] { ("#ff4b4b", -0.32, 32.0), ("#3cc46e", 0.32, 96.0), ("#ffc21a", 0.0, 64.0) }) { ctx.save(); ctx.translate(x, 68); ctx.rotate(r); drawCrayon(0, 0, 28, 104, c, false); ctx.restore(); } },
            ["build"] = () => { BuildArt.crane(40, 46, 50, 122, 122, "🐻"); BuildArt.hook(98, 24, 48, 46); foreach (var (x, y, c) in new[] { (72.0, 86.0, "#3d8bff"), (98.0, 86.0, "#ff5a4e"), (85.0, 52.0, "#3cc46e") }) BuildArt.chunk(x - 13, y, 25, 34, 5, c, 5); },
            ["bus"] = () => { BuildArt.bus(new BusLook { seats = new[] { "🐰", "🐱", "🐷", "🐶", "🐸" }, pop = new double[] { 1, 1, 1, 1, 1 } }, 64, 106, 0.285); },
            ["phone"] = () => { ctx.save(); ctx.translate(64, 66); ctx.rotate(-0.09); box(-34, -56, 68, 118, 16, "#5b3fc9"); box(-34, -60, 68, 118, 16, "#8b6cf5"); box(-27, -52, 54, 56, 10, "#ffe3a8"); Toon.face("🐻", 0, -23, 46); for (int i = 0; i < 6; i++) flat(-17 + i % 3 * 17, 16 + i / 3 * 16, 6.6, 6.6, new[] { "#ff5f55", "#ffd12e", "#43c95e", "#3d8bff", "#ff7eb6", "#ff9a3d" }[i]); box(-20, 41, 40, 12, 6, "#35c759"); ctx.restore(); foreach (var (r, q) in new[] { (14.0, 1.0), (25.0, 1.0) }) foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(64 + sd * 34, 26, r, sd > 0 ? -0.75 : Math.PI - 0.55, sd > 0 ? 0.55 : Math.PI + 0.75); ctx.lineWidth = 5; ctx.lineCap = "round"; ctx.strokeStyle = "#ffffff"; ctx.stroke(); } },
            ["cars"] = () => drawVehicle("car", 64, 104, 126, new VOpt { face = 1, col = "#ff4b4b", rot = 0.4 }),
            ["ride"] = () => { flat(64, 104, 58, 14, "#ffdb8a"); flat(64, 107, 58, 12, "#f3bd5b"); ToonCar.draw("race", "#ff4b4b", "🐻", 62, 106, 104, 0.3, false, -0.09); star(108, 30, 12, "#ffd12e"); star(20, 26, 8, "#ffffff"); },
            ["brandsSmall"] = () => { drawVehicle("car", 64, 108, 126, new VOpt { face = 1, col = "#ff8a1f" }); sign(98, 34); },
            ["animals"] = () => Toon.animal("🐄", 64, 66, 122, 0.55),
            ["feed"] = () => { Toon.animal("🐵", 54, 64, 116); foodArt("🍌", 101, 90, 50); },
            ["memory"] = () => { card(38, 68, 60, 82, -0.16, "#7a5cf5", () => star(0, 1, 15, "#ffd12e")); card(86, 62, 66, 88, 0.12, "#d9f4ff", () => Toon.face("🐱", 0, 0, 54)); },
            ["peek"] = () => { Toon.animal("🐻", 64, 54, 108, 1); bush(64, 94, 36); },
            ["bath"] = () => { Toon.animal("🐶", 64, 54, 100, 0.8); box(10, 72, 108, 44, 20, "#ffffff"); box(10, 92, 108, 24, 12, "#dbe8fb"); box(5, 68, 118, 13, 6, "#ffffff"); foreach (var (x, y, r) in new[] { (22.0, 66.0, 11.0), (38.0, 62.0, 9.0), (92.0, 62.0, 10.0), (107.0, 66.0, 12.0) }) { flat(x, y, r, r, "#eaf7ff"); flat(x - 1, y - 1, r * 0.8, r * 0.8, "#ffffff"); } bub(24, 28, 9); bub(106, 24, 12); },
            ["wash"] = () => { drawVehicle("car", 64, 108, 124, new VOpt { face = 1, col = "#2f7df5" }); foreach (var (x, y, r) in new[] { (44.0, 50.0, 13.0), (60.0, 43.0, 15.0), (78.0, 49.0, 12.0) }) { flat(x, y, r, r, "#ffffff"); } bub(26, 28, 11); bub(104, 24, 14); bub(74, 16, 8); },
            ["snowman"] = () =>
            {
                foreach (var sd in new[] { -1, 1 }) line("#8a5a35", 5, 64 + sd * 28, 84, 64 + sd * 50, 66, 64 + sd * 56, 58);
                soft(64, 92, 35, 30, "#ffffff", 0); soft(64, 48, 28, 26, "#ffffff", 0); foreach (var sd in new[] { -1, 1 }) { flat(64 + sd * 11, 45, 4.6, 6, "#2a1a3a"); flat(65.5 + sd * 11, 43, 1.9, 2.1, "#ffffff"); flat(64 + sd * 19, 55, 4.4, 3, "rgba(255,95,130,.45)"); }
                poly("#ff8a1f", 0, 60, 51, 60, 57, 82, 56); box(42, 68, 44, 11, 5, "#ff4b4b"); box(74, 72, 12, 25, 5, "#e63a40"); flat(64, 90, 3, 3, "#4b4158"); flat(64, 102, 3, 3, "#4b4158"); box(38, 23, 52, 8, 4, "#7a3fd9"); box(46, 1, 36, 26, 6, "#8b5cf6"); box(46, 17, 36, 7, 2, "#ffc21a");
            },
            ["cake"] = () =>
            {
                flat(64, 112, 58, 10, "#ffffff"); box(18, 62, 92, 48, 14, "#ff7eb6"); box(18, 88, 92, 7, 2, "#fff0dc"); box(16, 54, 96, 20, 10, "#fff6fb"); foreach (var (x, h) in new[] { (26.0, 17.0), (45.0, 25.0), (64.0, 15.0), (83.0, 24.0), (102.0, 17.0) }) box(x - 8, 60, 16, h, 8, "#fff6fb");
                foreach (var (x, c) in new[] { (36.0, "#3d8bff"), (64.0, "#8b5cf6"), (92.0, "#3cc46e") }) { box(x - 4.5, 30, 9, 26, 4, c); flat(x, 21, 6, 9, "#ff9a1f"); flat(x, 23, 3, 5, "#ffe45c"); }
                foreach (var sd in new[] { -1, 1 }) { flat(64 + sd * 12, 82, 4.6, 6, "#2a1a3a"); flat(65.5 + sd * 12, 80, 1.9, 2.1, "#ffffff"); } ctx.beginPath(); ctx.arc(64, 87, 7, 0, Math.PI); ctx.closePath(); ctx.fillStyle = "#8f1f45"; ctx.fill();
            },
            ["garden"] = () => { flat(64, 114, 58, 13, "#8a5230"); flat(64, 111, 52, 9, "#a5673f"); itemArt("🌻", 42, 62, 88); itemArt("🥕", 95, 76, 62); },
            ["dress"] = () => { foreach (var sd in new[] { -1, 1 }) poly("#ffb30f", 12, 64 + sd * 30, 34, 64 + sd * 50, 58, 64 + sd * 38, 66, 64 + sd * 26, 52); box(34, 28, 60, 84, 13, "#ffcf2e"); flat(64, 27, 14, 10, "#ffb30f"); star(64, 72, 17, "#ff4f8b"); },
            ["doctor"] = () => { Toon.animal("🐼", 58, 66, 116, 0.3); flat(101, 36, 21, 21, "#ffffff"); box(96, 24, 10, 24, 3, "#ff4b4b"); box(89, 31, 24, 10, 3, "#ff4b4b"); },
            ["bubbles"] = () => { bub(102, 28, 15); bub(110, 66, 8); bub(22, 26, 11); buddy(0, "circle", 58, 74, 38); },
            ["colors"] = () => { buddy(3, "star", 86, 42, 27, 0.12); buddy(0, "circle", 40, 82, 28); buddy(2, "square", 95, 97, 18, 0.1); },
            ["xylo"] = () => { box(8, 54, 112, 9, 4, "#a0623a"); box(8, 82, 112, 9, 4, "#a0623a"); var cs = new[] { "#ff4b4b", "#ff9a1f", "#ffd12e", "#3cc46e", "#3d8bff" }; for (int i = 0; i < 5; i++) { double h = 92 - i * 9, x = 13 + i * 21; box(x, 72 - h / 2 + 3, 18, h, 8, shade(cs[i], -0.2)); box(x, 72 - h / 2, 18, h - 2, 8, cs[i]); flat(x + 9, 72 - h / 2 + 9, 2.6, 2.6, "#ffffff"); flat(x + 9, 72 + h / 2 - 11, 2.6, 2.6, "#ffffff"); } line("#8a5230", 6, 82, 64, 112, 18); flat(80, 67, 10, 10, "#ff5fa2"); flat(77, 63, 3.5, 2.5, "rgba(255,255,255,.7)"); },
            ["sortColors"] = () => { buddy(3, "circle", 38, 44, 19); buddy(4, "heart", 89, 42, 20, 0.12); buddy(1, "star", 64, 30, 18); box(14, 62, 100, 54, 16, "#e08a1a"); box(14, 62, 100, 46, 16, "#ffb52e"); box(8, 56, 112, 15, 7, "#ffcf5c"); foreach (var sd in new[] { -1, 1 }) { flat(64 + sd * 15, 85, 5.5, 7.2, "#2a1a3a"); flat(66 + sd * 15, 82.5, 2.3, 2.5, "#ffffff"); flat(64 + sd * 28, 94, 5.5, 3.6, "rgba(255,95,90,.5)"); } ctx.beginPath(); ctx.arc(64, 92, 9, 0, Math.PI); ctx.closePath(); ctx.fillStyle = "#8f1f45"; ctx.fill(); },
            ["sortCats"] = () => { itemArt("🍎", 40, 38, 54); itemArt("⚽", 88, 40, 50); box(12, 62, 104, 54, 12, "#a5673f"); box(12, 62, 104, 46, 12, "#d18a52"); box(6, 56, 116, 15, 7, "#e6a86c"); flat(64, 88, 15, 15, "#fff0dc"); star(64, 89, 8, "#ff8a1f"); },
            ["count"] = () => { foreach (var (n, c, x, y, r) in new[] { ("3", "#3cc46e", 64.0, 36.0, 0.05), ("1", "#ff4b4b", 36.0, 90.0, -0.06), ("2", "#3d8bff", 92.0, 90.0, 0.06) }) { ctx.save(); ctx.translate(x, y); ctx.rotate(r); box(-26, -23, 52, 52, 14, shade(c, -0.2)); box(-26, -26, 52, 50, 14, c); flat(-14, -18, 7, 3, "rgba(255,255,255,.6)", -0.2); ctx.font = "800 38px \"Baloo 2\""; ctx.fillStyle = "#ffffff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(n, 0, 1); ctx.restore(); } },
            ["shadows"] = () => { var si = artSilhouette("🐰", 104); ctx.globalAlpha = 0.75; ctx.drawImage(si, 86 - si.d / 2, 68 - si.d / 2, si.d, si.d); ctx.globalAlpha = 1; Toon.animal("🐰", 44, 72, 104, 0.4); },
            ["puzzle"] = () => { foreach (var (x, y, c, r) in new[] { (40.0, 82.0, "#ff9a1f", -0.08), (80.0, 50.0, "#3d8bff", 0.14) }) { ctx.save(); ctx.translate(x, y); ctx.rotate(r); foreach (var (dy, col) in new[] { (4.0, shade(c, -0.22)), (0.0, c) }) { box(-29, -29 + dy, 58, 58, 9, col); flat(33, dy, 11, 11, col); flat(0, -33 + dy, 11, 11, col); } flat(-16, -21, 8, 3, "rgba(255,255,255,.6)", -0.1); foreach (var sd in new[] { -1, 1 }) { flat(sd * 11, 0, 5, 6.6, "#2a1a3a"); flat(sd * 11 + 1.6, -2.3, 2.1, 2.3, "#ffffff"); } ctx.beginPath(); ctx.arc(0, 8, 7, 0, Math.PI); ctx.closePath(); ctx.fillStyle = "#8f1f45"; ctx.fill(); ctx.restore(); } },
            ["dots"] = () => { var p = new[] { (64.0, 16.0), (108.0, 50.0), (92.0, 106.0), (36.0, 106.0), (20.0, 50.0) }; line("#ffffff", 9, 64, 16, 108, 50, 92, 106, 36, 106); string[] c = { "#ff4b4b", "#ff9a1f", "#3cc46e", "#3d8bff", "#ffffff" }; for (int i = 0; i < 5; i++) { flat(p[i].Item1, p[i].Item2 + 2, 15, 15, "rgba(43,35,64,.2)"); flat(p[i].Item1, p[i].Item2, 15, 15, c[i]); ctx.font = "800 20px \"Baloo 2\""; ctx.fillStyle = i == 4 ? "#8b5cf6" : "#ffffff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText((i + 1).ToString(), p[i].Item1, p[i].Item2 + 1); } star(64, 66, 17, "#ffd12e"); },
        };

        public static bool Has(string game) => ICON.ContainsKey(game);
        public static void Draw(string game) { if (ICON.TryGetValue(game, out var f)) f(); }
    }
}
