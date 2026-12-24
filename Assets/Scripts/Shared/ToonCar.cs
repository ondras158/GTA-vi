using System;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Open cartoon cars with an animal driver for Veselá jízda. A car is 100 units long, stands on y = 0 and faces right.</summary>
    public static class ToonCar
    {
        public static readonly string[] KINDS = { "race", "police", "fire", "ambulance", "monster", "ice" };
        public static readonly string[] NAMES = { "Závodní auto", "Policie", "Hasiči", "Sanitka", "Velká kola", "Zmrzlinové auto" };
        public static readonly string[] COLORS = { "#ff4b4b", "#2f8cf5", "#3cc46e", "#ffb81f", "#a05cf0", "#ff6fa8" };
        public static readonly string[] SOUNDS = { "horn", "police", "siren", "amb", "horn", "horn" };
        /// <summary>The colour a car starts with.</summary>
        public static readonly int[] FIRST = { 0, 1, 0, 5, 2, 4 };

        static void wheel(double x, double r, double spin, string rim)
        {
            flat(x, -r, r, r, "#3a3350"); flat(x, -r, r * 0.86, r * 0.86, "#4d4468"); flat(x, -r, r * 0.6, r * 0.6, rim);
            for (int i = 0; i < 5; i++) { double a = spin + i * Math.PI * 0.4; flat(x + Math.cos(a) * r * 0.38, -r + Math.sin(a) * r * 0.38, r * 0.1, r * 0.1, "rgba(43,35,64,.45)"); }
            flat(x, -r, r * 0.18, r * 0.18, "#ffffff");
        }
        static void lamp(double x, double y) { flat(x, y, 4.2, 5, "#fff3b0"); flat(x - 1, y - 1.5, 1.6, 1.8, "#ffffff"); }
        static void beacon(double x, double y, string a, string b, bool on)
        {
            string c = on && Math.sin(t * 14) > 0 ? a : b; if (on) flat(x, y - 3, 11, 9, "rgba(255,255,255,.4)");
            box(x - 6, y - 8, 12, 9, 4.5, c); box(x - 8, y - 1, 16, 4, 2, "#4d4468"); flat(x - 2, y - 5, 1.6, 1.8, "rgba(255,255,255,.8)");
        }
        static void head(string e, double x, double y, double s) { if (e != null) Toon.face(e, x, y, s); }
        static void glass(double x, double y) { poly("rgba(190,238,255,.9)", 0, x, y, x + 5, y, x + 1, y - 15, x - 5, y - 15); line("#ffffff", 1.6, x + 2.5, y, x - 2, y - 15); }

        public static void draw(string kind, string col, string driver, double x, double ground, double L, double spin, bool lights = false, double rot = 0)
        {
            string dk = Toon.deep(col, 0.2), lt = shade(col, 0.35);
            ctx.save(); ctx.translate(x, ground); ctx.rotate(rot); ctx.scale(L / 100, L / 100);
            double hop = Math.sin(t * 9) * 0.6; string rim = "#ffe07a"; double wr = 11, wa = -28, wb = 29;
            switch (kind)
            {
                case "race":
                    poly(dk, 0, -50, -46, -36, -46, -34, -26, -42, -26); box(-52, -50, 20, 7, 3.5, col); // rear wing
                    head(driver, -5, -46 + hop, 40); glass(15, -27);
                    box(-47, -31, 62, 22, 10, col); ctx.beginPath(); ctx.moveTo(8, -30); ctx.quadraticCurveTo(46, -32, 51, -14); ctx.quadraticCurveTo(51, -8, 44, -8); ctx.lineTo(8, -8); ctx.closePath(); ctx.fillStyle = col; ctx.fill();
                    box(-46, -14, 95, 6, 3, dk); line("#ffffff", 3.5, 20, -28.5, 44, -23); flat(-4, -20, 9, 9, "#ffffff"); starPath(-4, -19.5, 6); ctx.fillStyle = "#ffb81f"; ctx.fill(); lamp(47, -19); break;
                case "police":
                    head(driver, -6, -45 + hop, 40); glass(18, -29);
                    box(-49, -33, 99, 25, 11, "#ffffff"); box(-49, -24, 99, 9, 1, col); box(-46, -13, 94, 6, 3, "#cfd8ea");
                    starPath(-8, -20, 8); ctx.fillStyle = "#ffc62e"; ctx.fill(); flat(-8, -19.5, 2.6, 2.6, "#ffffff"); beacon(-39, -34, "#ff5a5a", "#2f8cf5", lights); lamp(46, -27); break;
                case "fire":
                    head(driver, 25, -48 + hop, 38); box(-50, -46, 58, 38, 7, col); box(-50, -14, 100, 7, 3, dk); box(6, -31, 45, 23, 9, col); glass(43, -29);
                    box(-45, -40, 47, 5, 2.5, lt); box(-49, -29, 56, 5, 1, "#ffffff"); // ladder on the roof
                    box(-54, -57, 66, 3, 1.5, "#ffd95a"); box(-54, -50, 66, 3, 1.5, "#ffd95a"); for (int i = 0; i < 6; i++) box(-50 + i * 11, -56, 3, 8, 1, "#ffd95a");
                    flat(-34, -18, 6.5, 6.5, "#ffffff"); flat(-34, -18, 4, 4, dk); flat(-34, -18, 1.6, 1.6, "#ffffff"); beacon(-14, -57, "#ff9d3a", "#2f8cf5", lights); lamp(47, -21); break;
                case "ambulance":
                    head(driver, 25, -48 + hop, 38); box(-50, -54, 58, 46, 9, "#ffffff"); box(6, -31, 45, 23, 9, "#ffffff"); box(-50, -20, 101, 7, 1, col); box(-49, -13, 98, 6, 3, "#cfd8ea"); glass(43, -29);
                    ctx.save(); ctx.translate(-22, -37); shapePath("heart", 11); ctx.fillStyle = col; ctx.fill(); ctx.restore(); beacon(-22, -55, "#ff5a5a", "#2f8cf5", lights); lamp(47, -24); break;
                case "monster":
                    wr = 18; wa = -29; wb = 30; rim = "#ffb81f"; head(driver, -5, -64 + hop, 40); glass(18, -46);
                    box(-22, -30, 46, 9, 4, "#6d6488"); box(-49, -50, 98, 21, 9, col); box(-46, -34, 92, 5, 2.5, dk);
                    foreach (var (fx, fc) in new[] { (0.0, "#ffc62e"), (4.0, "#fff0a0") }) { ctx.beginPath(); ctx.moveTo(46 - fx, -46 + fx * 0.5); ctx.quadraticCurveTo(20, -48 + fx, -12 + fx * 2, -41); ctx.quadraticCurveTo(4, -41, 8, -38); ctx.quadraticCurveTo(16, -40, 46 - fx, -36 - fx * 0.5); ctx.closePath(); ctx.fillStyle = fc; ctx.fill(); }
                    box(-50, -57, 14, 9, 3, "#6d6488"); flat(-43, -57, 4, 4, "#ffe07a"); lamp(46, -42); break;
                default: // ice cream van
                    head(driver, 25, -48 + hop, 38); box(-50, -50, 58, 42, 9, "#fff6e4"); box(6, -31, 45, 23, 9, "#fff6e4"); box(-50, -20, 101, 12, 5, col); glass(43, -29);
                    box(-43, -40, 40, 15, 3, "#8fdcff"); for (int i = 0; i < 5; i++) { box(-46 + i * 9.2, -46, 9.2, 9, 0.5, i % 2 == 0 ? col : "#ffffff"); flat(-41.4 + i * 9.2, -37, 4.6, 3.4, i % 2 == 0 ? col : "#ffffff"); }
                    foodless(-22, -50); lamp(47, -25); break;
            }
            foreach (var wx in new[] { wa, wb }) { if (kind != "monster") { ctx.beginPath(); ctx.arc(wx, -wr, wr * 1.22, Math.PI, 0); ctx.closePath(); ctx.fillStyle = kind == "ambulance" || kind == "police" ? "#cfd8ea" : dk; ctx.fill(); } wheel(wx, wr, spin, rim); }
            ctx.restore();
        }
        /// <summary>The big cone on the ice cream van.</summary>
        static void foodless(double x, double y) { poly("#e9a860", 0, x - 8, y - 13, x + 8, y - 13, x, y + 2); flat(x, y - 17, 9, 8, "#ff9fc6"); flat(x - 1, y - 25, 7, 6.5, "#fff3dc"); flat(x + 1, y - 31.5, 3, 3, "#ff4b4b"); }
    }
}
