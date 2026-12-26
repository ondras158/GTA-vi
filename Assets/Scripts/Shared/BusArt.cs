using System;
using System.Collections.Generic;
using UnityEngine;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>What the school bus looks like right now. It is drawn from the side, driving to the right; x = -222 to 222, its wheels stand at y = 0.</summary>
    public sealed class BusLook
    {
        public string col = "#ffc21a", col2, driver = "🐻"; public double reveal, door, stop, spin, wiper, hop, tilt, flash;
        public bool lights, blinkers; public double[] air = { 1, 1 };
        /// <summary>Who sits behind the five windows, from the back; pop = 0 to 1 while they sit down.</summary>
        public string[] seats = new string[5]; public double[] pop = new double[5];
        public sealed class Sticker { public int k; public double x, y, s = 1; }
        public List<Sticker> stickers = new List<Sticker>();

        // the colour and the stickers from the workshop stay on the bus in all its games
        const string PREF = "bublinky-bus";
        public void save() { var p = new List<string> { col }; foreach (var s in stickers) p.Add($"{s.k},{(int)s.x},{(int)s.y}"); PlayerPrefs.SetString(PREF, string.Join(";", p)); PlayerPrefs.Save(); }
        public static BusLook load()
        {
            var b = new BusLook(); var p = PlayerPrefs.GetString(PREF, "").Split(';'); if (Array.IndexOf(BuildArt.BUS_COLORS, p[0]) >= 0) b.col = p[0];
            for (int i = 1; i < p.Length; i++) { var q = p[i].Split(','); if (q.Length == 3 && int.TryParse(q[0], out int k) && int.TryParse(q[1], out int x) && int.TryParse(q[2], out int y)) b.stickers.Add(new Sticker { k = k, x = x, y = y }); }
            return b;
        }
    }

    /// <summary>The yellow school bus and its town.</summary>
    public static partial class BuildArt
    {
        public static readonly string[] BUS_COLORS = { "#ffc21a", "#ff5a4e", "#3d8bff", "#3cc46e", "#ff7eb6", "#a066ff" };
        /// <summary>Places on the bus: the middles of its wheels, of the door, of the front window.</summary>
        public const double BW0 = -132, BW1 = 152, DOOR = 78, WR = 37;
        public static double seatX(int i) => -187 + i * 51;
        const double WY = -176;

        static void busBody(string c)
        {
            string d = dk(c, 0.2), l = lt(c, 0.34);
            // bumpers, bonnet and the long box
            box(-232, -56, 22, 15, 6, "#3a3350"); box(206, -56, 26, 16, 7, "#3a3350"); box(209, -55, 20, 5, 2.5, "#6a6190");
            box(104, -140, 116, 102, 26, d); vbox(104, -142, 114, 98, 26, l, c, dk(c, 0.08)); flat(172, -133, 26, 4, "rgba(255,255,255,.5)", 0.05);
            box(-222, -238, 378, 200, 32, d); vbox(-222, -240, 378, 196, 32, l, c, c, dk(c, 0.07)); box(-196, -234, 320, 6, 3, "rgba(255,255,255,.7)"); flat(-206, -222, 5, 9, "rgba(255,255,255,.55)", 0.6); vbox(-222, -80, 378, 28, 0, "rgba(150,70,0,0)", "rgba(150,70,0,.2)"); vbox(104, -80, 114, 28, 0, "rgba(150,70,0,0)", "rgba(150,70,0,.2)"); box(-120, -247, 60, 9, 4, d); box(-20, -246, 46, 8, 4, d); line("rgba(120,60,0,.25)", 2, 104, -136, 104, -52); for (int i = 0; i < 17; i++) flat(-206 + i * 18, -214, 1.5, 1.5, "rgba(130,70,0,.28)");
            // black rub rails and the name
            foreach (var y in new[] { -142.0, -86.0 }) { box(-222, y, y < -100 ? 378 : 270, 6, 0, "#3a3350"); } box(110, -86, 104, 6, 3, "#3a3350"); box(-222, -52, 436, 9, 4, dk(c, 0.3));
            ctx.font = "800 26px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#3a3350"; ctx.fillText("SCHOOL BUS", -116, -108);
            // the passenger windows look into a dim, cosy bus
            for (int i = 0; i < 5; i++) { double x = seatX(i); box(x - 24, WY - 29, 48, 60, 11, d); box(x - 23.5, WY - 28.5, 47, 59, 10, "#fff3cf"); vbox(x - 21, WY - 26, 42, 54, 8, "#5b93cc", "#b5e2fb"); box(x - 17, WY + 6, 34, 24, 9, "#3f6fae"); box(x - 14, WY + 9, 28, 8, 4, "#5b8bd0"); }
            box(112, -206, 40, 62, 11, d); box(112.5, -205.5, 40, 61, 11, "#fff3cf"); vbox(115, -203, 35, 56, 9, "#5b93cc", "#c4ecff");
            // grille, mirror, lamps
            box(208, -118, 10, 40, 4, "#3a3350"); for (int i = 0; i < 4; i++) box(210, -113 + i * 9, 7, 4, 2, "#aebbd2"); line("#3a3350", 4, 156, -150, 168, -164); box(163, -186, 11, 26, 5, "#3a3350");
            box(-226, -122, 9, 17, 4, "#ff453a"); box(-226, -102, 9, 12, 4, "#ffab2e"); foreach (var x in new[] { -200.0, 118.0 }) { box(x, -248, 24, 12, 5, "#3a3350"); }
            foreach (var w in new[] { BW0, BW1 }) { ctx.save(); ctx.beginPath(); ctx.rect(w - 60, -120, 120, 78); ctx.clip(); flat(w, -36, 48, 50, d); flat(w, -36, 44, 46, "#2f2a44"); ctx.restore(); }
        }
        static void busWheel()
        {
            flat(0, 0, WR, WR, "#2f2a44"); ctx.beginPath(); ctx.arc(0, 0, WR - 5, 0, TAU); ctx.lineWidth = 2.5; ctx.strokeStyle = "#4d4468"; ctx.stroke(); ball(0, 0, 22, 22, "#ffffff", "#d5deef", "#93a1c0"); flat(0, 0, 15, 15, "#8794b4");
            for (int i = 0; i < 5; i++) { double a = i * TAU / 5; ctx.save(); ctx.rotate(a); box(-3.5, -19, 7, 19, 3, "#eef3fc"); ctx.restore(); } flat(0, 0, 7, 7, "#ffc83a"); flat(-2, -2, 2.5, 2.5, "#fff3c0");
        }
        /// <summary>A face painted once with open eyes: cheap enough for a full bus.</summary>
        public static void headPic(string e, double x, double y, double s, double k)
        {
            var i = Build.pic("head" + e, 150, 150, k * s / 100, () => { double was = t; t = 1; Toon.face(e, 0, 0, 100); t = was; }); ctx.save(); ctx.translate(x, y); ctx.scale(s / 100, s / 100); Build.put(i, 0, 0, 150, 150); ctx.restore();
        }
        public static void sticker(int k, double x, double y, double r)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(r / 20, r / 20);
            switch (k)
            {
                case 0: foreach (var (c, w) in new[] { ("#ffffff", 10.0), ("#ff8a1f", 4.0) }) { starPath(0, 1, 16); ctx.lineJoin = "round"; ctx.lineWidth = w; ctx.strokeStyle = ctx.fillStyle = c; ctx.stroke(); ctx.fill(); } break;
                case 1: foreach (var (c, q) in new[] { ("#ffffff", 21.0), ("#ff4f78", 16.5) }) { ctx.beginPath(); ctx.moveTo(0, q * 0.95); ctx.bezierCurveTo(-q * 1.7, -q * 0.15, -q * 0.75, -q * 1.35, 0, -q * 0.45); ctx.bezierCurveTo(q * 0.75, -q * 1.35, q * 1.7, -q * 0.15, 0, q * 0.95); ctx.fillStyle = c; ctx.fill(); } break;
                case 2: for (int p = 0; p < 2; p++) for (int i = 0; i < 6; i++) { double a = i * TAU / 6; flat(Math.cos(a) * 11, Math.sin(a) * 11, p == 0 ? 10 : 7.4, p == 0 ? 10 : 7.4, p == 0 ? "#ffffff" : "#ff7eb6"); } flat(0, 0, 7, 7, "#ffd23f"); break;
                case 3: // a rainbow standing on two little clouds
                    ctx.beginPath(); ctx.arc(0, 7, 13, Math.PI, TAU); ctx.lineWidth = 20; ctx.strokeStyle = "#ffffff"; ctx.stroke();
                    foreach (var (c, e) in new[] { ("#ffffff", 3.6), ("#dcecff", 0.0) }) { if (e == 0) for (int i = 0; i < 6; i++) { ctx.beginPath(); ctx.arc(0, 7, 19 - i * 2.3, Math.PI, TAU); ctx.lineWidth = 2.6; ctx.strokeStyle = new[] { "#ff5a4e", "#ff9a3d", "#ffd23f", "#3cc46e", "#3d8bff", "#a066ff" }[i]; ctx.stroke(); } foreach (var d in new[] { -13, 13 }) { flat(d - 4, 9, 4.6 + e, 4.2 + e, c); flat(d + 4, 9, 4.6 + e, 4.2 + e, c); flat(d, 6.4, 5.4 + e, 5 + e, c); } } break;
                case 4: foreach (var (c, e) in new[] { ("#ffffff", 3.4), ("#7a4fc4", 0.0) }) { flat(0, 7, 10.5 + e, 9 + e, c); foreach (var (u, v) in new[] { (-13.0, -2.0), (-5.0, -11.0), (5.0, -11.0), (13.0, -2.0) }) flat(u, v, 4.7 + e, 6 + e, c, u * 0.02); } break;
                case 5: foreach (var (c, e) in new[] { ("#ffffff", 3.2), ("#ff9a1f", 0.0) }) for (int i = 0; i < 10; i++) { ctx.save(); ctx.rotate(i * TAU / 10); box(-2.6 - e, -20 - e, 5.2 + e * 2, 14 + e, 2.6 + e, c); ctx.restore(); } flat(0, 0, 12.5, 12.5, "#ffc21a"); flat(-3.5, -1.5, 1.4, 1.9, INK); flat(3.5, -1.5, 1.4, 1.9, INK); ctx.beginPath(); ctx.arc(0, 1.5, 4, 0.3, Math.PI - 0.3); ctx.lineWidth = 1.5; ctx.strokeStyle = INK; ctx.stroke(); break;
            }
            ctx.restore();
        }

        /// <summary>The whole bus with its wheels at (x, y); s = pixels per unit.</summary>
        public static void bus(BusLook b, double x, double y, double s)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(s, s); glow(0, 2, 250, 16, "30,30,60", 0.45); double drop = (2 - b.air[0] - b.air[1]) * 4;
            ctx.save(); ctx.translate(0, drop - b.hop); ctx.rotate(b.tilt + (b.air[0] - b.air[1]) * -0.018);
            void body(string c) => Build.put(Build.pic("bus" + c, 480, 262, s, () => { ctx.translate(0, 122); busBody(c); }), 0, -122, 480, 262);
            body(b.col); if (b.col2 != null && b.reveal > 0) { ctx.save(); ctx.beginPath(); ctx.rect(-250, -270, 500 * b.reveal, 300); ctx.clip(); body(b.col2); ctx.restore(); }
            // passengers and the driver
            for (int i = 0; i < 6; i++)
            {
                string e = i == 5 ? b.driver : b.seats[i]; if (e == null) continue; double wx = i == 5 ? 115 : seatX(i) - 21, w = i == 5 ? 35 : 42, up = i == 5 ? 1 : easeBack(Math.min(1, b.pop[i])), cx = i == 5 ? 131 : seatX(i), j = Math.sin(t * 5 + i * 1.7) * 1.2 + b.hop * 0.25;
                ctx.save(); rrect(ctx, wx, WY - 27, w, 56, 8); ctx.clip(); headPic(e, cx, WY + 7 + (1 - up) * 50 + j, i == 5 ? 39 : 49, s); if (i == 5) { hat(cx + 1, WY + 6 + j, 33, "#3d6fe0"); flat(124, -140, 4, 4, "#2f2a44"); } ctx.restore();
            }
            for (int i = 0; i < 5; i++) shape("rgba(255,255,255,.26)", seatX(i) - 19, WY + 4, seatX(i) - 19, WY - 12, seatX(i) - 3, WY - 24, seatX(i) + 7, WY - 24);
            // the door: two leaves fold away to the sides
            box(DOOR - 27, -209, 54, 170, 9, dk(b.reveal > 0.6 && b.col2 != null ? b.col2 : b.col, 0.22)); box(DOOR - 25, -207, 50, 167, 7, "#fff3cf"); box(DOOR - 23, -205, 46, 163, 6, "#38577f");
            if (b.door > 0.02) { vbox(DOOR - 23, -205, 46, 100, 6, "#5d8fc0", "#38577f"); for (int i = 0; i < 3; i++) box(DOOR - 21 + i * 3, -84 + i * 14, 42 - i * 3, 14, 3, new[] { "#4a4468", "#6a6190", "#8b83b0" }[i]); }
            foreach (var d in new[] { -1, 1 })
            {
                double w = 23 * (1 - b.door * 0.74), x0 = d < 0 ? DOOR - 23 : DOOR + 23 - w; box(x0, -205, w - 0.6, 163, 4, "#3a3350"); if (w > 9) { vbox(x0 + 2.5, -200, w - 5.6, 86, 4, "#d5f0ff", "#8ccaf0"); vbox(x0 + 2.5, -108, w - 5.6, 60, 4, "#bfe6fb", "#7fbfe6"); shape("rgba(255,255,255,.6)", x0 + 4, -160, x0 + 4, -176, x0 + w - 5, -192, x0 + w - 5, -176); }
            }
            foreach (var k in b.stickers) sticker(k.k, k.x, k.y, 17 * easeBack(Math.min(1, k.s)));
            // the wiper on the front window
            { double a = -0.7 + Math.sin(b.wiper) * 0.75; ctx.save(); ctx.translate(134, -145); ctx.rotate(a); box(-1.7, -44, 3.4, 44, 1.7, "#2f2a44"); box(-3, -48, 6, 30, 2, "#4d4468"); ctx.restore(); flat(134, -145, 4, 4, "#2f2a44"); }
            // lamps: headlight, flashing lights on the roof
            ball(213, -97, 9, 14, "#ffffff", b.lights ? "#fff3a8" : "#e6ecf8", b.lights ? "#ffc83a" : "#9aa7c4"); if (b.lights) { glow(222, -97, 44, 40, "255,240,150", 0.85); shape(lin(222, 0, 330, 0, "rgba(255,240,150,.55)", "rgba(255,240,150,0)"), 220, -106, 330, -140, 330, -40, 220, -88); }
            bool on = b.blinkers && t * 2.4 % 1 < 0.5; for (int i = 0; i < 2; i++) { bool lit = b.blinkers && (i == 0) == on; double lx = i == 0 ? -188 : 130; flat(lx, -249, 11, 8, lit ? "#ff6a5c" : "#c23a34"); flat(lx - 3, -252, 4, 2.4, "rgba(255,255,255,.7)"); if (lit) glow(lx, -250, 40, 32, "255,80,70", 0.75); }
            // the little STOP sign swings out at a bus stop
            { double k = b.stop; box(30, -128, 6, 14, 2, "#8794b4"); if (k < 0.1) box(33, -138, 5, 34, 2.5, "#f0423c"); else { ctx.save(); ctx.translate(33 - 20 * b.stop, -121); ctx.scale(k, 1); foreach (var (r, c) in new[] { (27.0, "#ffffff"), (23.5, "#f0423c") }) { ctx.beginPath(); for (int i = 0; i < 8; i++) { double a = (i + 0.5) * TAU / 8; ctx.lineTo(Math.cos(a) * r, Math.sin(a) * r); } ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } ctx.font = "800 17px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#ffffff"; ctx.fillText("STOP", 0, 1.5); ctx.restore(); } }
            ctx.restore();
            for (int i = 0; i < 2; i++)
            {
                double q = b.air[i], ry = WR * (0.74 + 0.26 * q); ctx.save(); ctx.translate(i == 0 ? BW0 : BW1, -ry); if (q < 0.98) { flat(0, ry - 4, WR * (1.22 - q * 0.2), 6, "#2f2a44"); } ctx.scale(1 + (1 - q) * 0.1, ry / WR); ctx.rotate(b.spin); Build.put(Build.pic("buswheel", 80, 80, s, busWheel), 0, 0, 80, 80); ctx.restore();
            }
            ctx.restore();
        }

        // ---------- the town ----------
        /// <summary>The school, its foot at y = 0; 520 units wide, 392 high with the flag.</summary>
        public static void school()
        {
            const string C = "#ffb08a", R = "#d8503f"; glow(0, 2, 250, 11, "20,60,40", 0.45);
            wall(-230, -196, 460, C, false); for (int i = 0; i < 22; i++) box(-214 + i * 97 % 405, -178 + i * 53 % 150, 18, 6, 2, "rgba(200,80,55,.2)");
            foreach (var d in new[] { -1, 1 }) { ctx.save(); ctx.translate(d * 152, 0); roof(R, -238, -188, -96, -188, -76, -238, 76, -238, 96, -188); box(-97, -192, 194, 9, 4, "#ffffff"); box(-97, -185, 194, 3, 1.5, "#d9b8ac"); ctx.restore(); }
            foreach (var x in new[] { -190.0, -118.0, 118.0, 190.0 }) { window(x, -168, 42, 48, null, false, 0); window(x, -86, 42, 48, null, true, (int)Math.abs(x) % 3); }
            // the middle with the clock and the bell
            box(-76, -262, 152, 262, 4, dk(C, 0.14)); vbox(-76, -262, 147, 262, 4, "#ffe4d0", lt(C, 0.18)); box(-24, -336, 48, 40, 4, "#ffffff"); box(-16, -328, 32, 32, 14, "#8fcdf2"); flat(0, -314, 10, 9, "#ffc83a"); box(-12, -309, 24, 5, 2.5, "#e59a1c"); flat(0, -303, 3.4, 3.4, "#a8690c");
            line("#8794b4", 3, 0, -352, 0, -374); { double f = 0; ctx.beginPath(); ctx.moveTo(1, -374 + f); ctx.quadraticCurveTo(14, -381, 26, -373); ctx.lineTo(26, -358); ctx.quadraticCurveTo(14, -366, 1, -359); ctx.closePath(); ctx.fillStyle = "#3d8bff"; ctx.fill(); flat(13, -369, 3.5, 3.5, "#ffd23f"); } roof(R, -358, -332, -34, -332, 0, -360, 34, -332);
            roof(R, -304, -252, -92, -252, 0, -306, 92, -252); foreach (var (o, c) in new[] { (4.0, dk(R, 0.25)), (0.0, "#ffffff") }) line(c, 7, -94, -252 + o, 0, -307 + o, 94, -252 + o);
            flat(0, -222, 29, 29, dk(C, 0.2)); flat(0, -224, 29, 29, "#ffffff"); flat(0, -224, 23, 23, "#eaf6ff"); for (int i = 0; i < 12; i++) flat(Math.cos(i * TAU / 12) * 18.5, -224 + Math.sin(i * TAU / 12) * 18.5, i % 3 == 0 ? 2.4 : 1.4, i % 3 == 0 ? 2.4 : 1.4, "#3a3350"); line("#3a3350", 4, 0, -224, 0, -238); line("#3a3350", 4, 0, -224, 10, -219); flat(0, -224, 3, 3, "#ff5a4e");
            box(-66, -186, 132, 38, 9, "rgba(70,30,80,.2)"); box(-66, -189, 132, 38, 9, "#ffffff"); vbox(-62, -185, 124, 30, 7, "#5ba2ff", "#2f74e0"); ctx.font = "800 25px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#ffffff"; ctx.fillText("ŠKOLA", 0, -168);
            // steps and the big double door
            for (int i = 0; i < 3; i++) box(-74 + i * 8, -7 - i * 7, 148 - i * 16, 9, 2, new[] { "#aeb6c8", "#c9d0de", "#e6eaf2" }[i]); box(-49, -136, 98, 116, 8, "#ffffff"); foreach (var x in new[] { -43.0, 2.0 }) { vbox(x, -130, 41, 110, 5, "#5bb8f5", "#2f7fd6"); vbox(x + 6, -123, 29, 48, 4, "#c4eaff", "#f2fbff"); shape("rgba(255,255,255,.7)", x + 10, -80, x + 18, -80, x + 32, -118, x + 24, -118); flat(x < 0 ? -7 : 7, -64, 3.6, 3.6, "#ffe08a"); }
            foreach (var d in new[] { -1, 1 }) { ctx.save(); ctx.translate(d * 150, 2); hedge(); ctx.restore(); }
        }
        public static void schoolAt(double x, double y, double s) => stand("busschool", 540, 420, x, y, s, school);
        static void busSign(double x, double y, double k = 1)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(k, k); glow(0, 0, 24, 6, "40,40,70", 0.4); box(-4, -150, 8, 150, 4, "#8794b4"); box(-31, -204, 62, 66, 14, "#ffffff"); box(-27, -200, 54, 58, 11, "#3d8bff");
            box(-19, -188, 38, 27, 7, "#ffc21a"); for (int i = 0; i < 3; i++) box(-15 + i * 11, -183, 8, 9, 2, "#e8f6ff"); foreach (var d in new[] { -10.0, 10.0 }) flat(d, -160, 5, 5, "#2f2a44"); ctx.restore();
        }
        /// <summary>A bus stop on the near pavement: a glass shelter with a bench and a picture of the bus, its foot at (x, y).</summary>
        public static void busStop(double x, double y, double s) => stand("busstop", 240, 236, x, y, s, () =>
        {
            glow(0, 2, 112, 9, "70,50,30", 0.4); vbox(-90, -168, 180, 160, 6, "rgba(200,236,255,.5)", "rgba(225,245,255,.62)"); shape("rgba(255,255,255,.45)", -62, -14, -34, -14, 14, -164, -14, -164); shape("rgba(255,255,255,.35)", -22, -14, -12, -14, 36, -164, 26, -164);
            box(34, -138, 44, 62, 5, "#ffffff"); vbox(38, -134, 36, 54, 3, "#8fd6ff", "#c9f0a8"); box(41, -108, 30, 15, 4, "#ffc21a"); for (int i = 0; i < 3; i++) box(44 + i * 9, -105, 6.5, 6, 1.5, "#e8f6ff"); flat(48, -93, 3.6, 3.6, "#2f2a44"); flat(64, -93, 3.6, 3.6, "#2f2a44");
            foreach (var u in new[] { -94.0, 84.0 }) { box(u, -172, 11, 172, 4, "#4f6fb8"); box(u + 1.5, -170, 3.4, 166, 1.7, "#9fbaf0"); box(u - 4, -6, 19, 7, 3, "#3f5892"); }
            foreach (var u in new[] { -62.0, 48.0 }) box(u, -34, 9, 33, 3, "#4f6fb8"); box(-76, -46, 146, 13, 5, "#b36f3c"); box(-76, -48, 146, 9, 4, "#e5a266"); box(-76, -72, 100, 9, 4, "#e5a266"); box(-76, -65, 100, 3, 1.5, "#b36f3c");
            box(-112, -190, 224, 28, 13, "#c43c36"); vbox(-112, -194, 224, 25, 12, "#ff8d7c", "#f2594c"); box(-98, -190, 196, 5, 2.5, "rgba(255,255,255,.5)"); for (int i = 0; i < 11; i++) { ctx.beginPath(); ctx.arc(-100 + i * 20, -169, 10, 0, Math.PI); ctx.closePath(); ctx.fillStyle = i % 2 == 0 ? "#ffffff" : "#f2594c"; ctx.fill(); }
        });
        public static void busStopSign(double x, double y, double k) => busSign(x, y, k);
        public static void trafficLight(double x, double y, double k, int on)
        {
            ctx.save(); ctx.translate(x, y); ctx.scale(k, k); glow(0, 0, 26, 6, "40,40,70", 0.4); box(-5, -150, 10, 150, 4, "#6b7899"); box(-28, -272, 56, 138, 18, "#2f2a44"); box(-25, -270, 50, 130, 16, "#4d4468");
            for (int i = 0; i < 3; i++) { string c = new[] { "#ff453a", "#ffb82e", "#3ed05a" }[i]; double y0 = -248 + i * 43; flat(0, y0, 18, 18, "#2f2a44"); flat(0, y0, 15.5, 15.5, i == on ? c : dk(c, 0.62)); if (i == on) glow(0, y0, 48, 48, i == 0 ? "255,70,60" : i == 1 ? "255,190,50" : "70,220,100", 0.7); flat(-5, y0 - 6, 5, 3, "rgba(255,255,255,.55)", -0.5); } ctx.restore();
        }
        /// <summary>Slanted drops over the whole picture; a = 0 to 1.</summary>
        public static void rain(double a)
        {
            if (a <= 0.01) return; if (snowy) { falling(a, 0); return; } ctx.globalAlpha = 1; ctx.fillStyle = $"rgba(60,90,150,{(a * 0.22).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)})"; ctx.fillRect(0, 0, W, H);
            int n = (int)(70 * a); double l = H * 0.045; ctx.beginPath(); for (int i = 0; i < n; i++) { double v = 1 + i % 5 * 0.14, y = (i * 0.137 + t * v * 1.5) % 1.1 * H - l, x = ((i * 0.618 + 0.02 * i) % 1.2) * W - y * 0.16; ctx.moveTo(x, y); ctx.lineTo(x - l * 0.16, y + l); } ctx.lineWidth = 2.6 * U; ctx.lineCap = "round"; ctx.strokeStyle = "rgba(235,248,255,.8)"; ctx.stroke();
        }
        public static void rainbow(double x, double y, double r, double a)
        {
            if (a <= 0.01) return; ctx.globalAlpha = a * 0.7; var c = new[] { "#ff6b5c", "#ffa04a", "#ffe04a", "#6fd86a", "#55b1f0", "#a56cf5" }; for (int i = 0; i < 6; i++) { ctx.beginPath(); ctx.arc(x, y, r * (1 - i * 0.055), Math.PI, TAU); ctx.lineWidth = r * 0.058; ctx.strokeStyle = c[i]; ctx.stroke(); } ctx.globalAlpha = 1;
        }
        public static void garage(double gy)
        {
            double k = Math.min(W, H) / 720; vfill(0, 0, W, gy, "#8fd3f0", "#cdeefb"); for (double x = 0; x < W; x += 92 * k) line("rgba(255,255,255,.35)", 3, x, 0, x, gy); for (double y = gy; y > 0; y -= 58 * k) line("rgba(255,255,255,.35)", 3, 0, y, W, y);
            vfill(0, gy - 74 * k, W, 74 * k, "#ffb84a", "#ff9a2e"); box(0, gy - 80 * k, W, 9 * k, 4, "#ffffff"); vfill(0, gy, W, H - gy, "#aab4cf", "#8b96b8"); for (int i = 0; i < 9; i++) shape("rgba(255,255,255,.1)", W * i / 8 - 30 * k, gy, W * i / 8 + 30 * k, gy, W * i / 8 - 10 * k, H, W * i / 8 - 110 * k, H);
            // lamps, a shelf with tyres and paint, flags
            foreach (var u in new[] { 0.22, 0.58 }) { double x = W * u; line("#5b6785", 4, x, 0, x, 36 * k); shape("#3d8bff", x - 40 * k, 64 * k, x - 18 * k, 34 * k, x + 18 * k, 34 * k, x + 40 * k, 64 * k); flat(x, 65 * k, 34 * k, 8 * k, "#fff6c2"); glow(x, 110 * k, 150 * k, 90 * k, "255,250,200", 0.5); }
        }
        public static void busYard(bool wide)
        {
            double k = Math.min(W, H) / 720, gy = Math.max(70, H * 0.15); place(gy, false); double rw = wide ? 150 * k : 118 * k, y = wide ? H * 0.8 : H * 0.44;
            for (int i = 0; i < (wide ? 1 : 2); i++) { double ry = wide ? H * 0.68 : H * (0.4 + i * 0.32); vfill(0, ry - 8 * k, W, rw + 16 * k, "#f6ecd9", "#e0cfae"); vfill(0, ry, W, rw, "#7c86a6", "#656e8e"); for (double x = 20 * k; x < W; x += 130 * k) box(x, ry + rw / 2 - 4 * k, 70 * k, 8 * k, 4 * k, "rgba(255,255,255,.85)"); }
        }
        public static void busIcon(string id)
        {
            season = SPRING; flat(0, 82, 104, 14, "rgba(30,60,40,.22)"); var b = new BusLook { driver = "🐻" }; b.seats = new[] { "🐰", "🐱", "🐷", "🐶", "🐸" }; b.pop = new double[] { 1, 1, 1, 1, 1 };
            void mini(double x, double y, double s) { foreach (var q in new[] { 0 }) bus(b, x, y, s); }
            switch (id)
            {
                case "school": ctx.save(); ctx.translate(8, 72); ctx.scale(0.4, 0.4); school(); ctx.restore(); treeAt(0, -78, 76, 0.44); mini(0, 84, 0.41); break;
                case "play": mini(0, 82, 0.46); foreach (var (x, y, c) in new[] { (-76.0, -58.0, "#ff5a8c"), (-22.0, -74.0, "#3d8bff"), (36.0, -60.0, "#a066ff"), (84.0, -72.0, "#3cc46e") }) { flat(x - 7, y + 9, 9, 7, c, -0.3); line(c, 4.5, x + 1, y + 8, x + 1, y - 17); line(c, 6, x + 1, y - 16, x + 13, y - 10); } break;
                case "garage": box(-100, -78, 200, 162, 14, "#e8604c"); box(-100, -82, 200, 40, 14, "#ff8a6b"); box(-86, -40, 172, 124, 6, "#4a5a86"); ctx.save(); ctx.translate(-2, -62); sticker(0, -34, 0, 16); sticker(3, 2, 0, 16); sticker(1, 38, 0, 16); ctx.restore(); mini(0, 86, 0.41); foreach (var (x, y, r) in new[] { (-70.0, 60.0, 15.0), (-54.0, 72.0, 11.0), (-84.0, 74.0, 12.0) }) bubble(x, y, r); break;
            }
        }
        public static void bubble(double x, double y, double r) { flat(x, y, r, r, "rgba(255,255,255,.75)"); flat(x + r * 0.1, y + r * 0.12, r * 0.8, r * 0.78, "rgba(190,230,255,.75)"); flat(x - r * 0.35, y - r * 0.35, r * 0.26, r * 0.18, "#ffffff", -0.6); }
        /// <summary>A splash of mud with little drops around it.</summary>
        public static void mud(double x, double y, double r, int seed)
        {
            foreach (var (q, c, o) in new[] { (1.0, "#7d5233", 0.0), (0.66, "#9a6a42", -0.08) })
            {
                int n = 9; ctx.beginPath(); for (int i = 0; i <= n; i++) { double a0 = i * TAU / n + seed, l = r * q * (0.78 + (i % n * 7 + seed * 5) % 9 * 0.055), m = a0 - TAU / n / 2, li = r * q * 0.55, px = x + Math.cos(a0) * l, py = y + o * r + Math.sin(a0) * l * 0.86; if (i == 0) ctx.moveTo(px, py); else ctx.quadraticCurveTo(x + Math.cos(m) * li, y + o * r + Math.sin(m) * li * 0.86, px, py); } ctx.closePath(); ctx.fillStyle = ctx.strokeStyle = c; ctx.lineJoin = "round"; ctx.lineWidth = r * 0.2 * q; ctx.fill(); ctx.stroke();
            }
            for (int i = 0; i < 4; i++) { double a = i * 1.7 + seed * 1.3; flat(x + Math.cos(a) * r * 1.28, y + Math.sin(a) * r * 1.1, r * (0.07 + i % 2 * 0.05), r * (0.07 + i % 2 * 0.05), "#7d5233"); }
        }
        public static void sponge(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); ctx.rotate(-0.12); box(-46, -24, 92, 58, 16, "#e59a1c"); vbox(-46, -28, 92, 54, 16, "#ffe27a", "#ffc83a"); foreach (var (u, v, r) in new[] { (-26.0, -8.0, 6.0), (-4.0, 6.0, 5.0), (16.0, -10.0, 7.0), (30.0, 10.0, 5.0), (-30.0, 12.0, 4.0) }) flat(u, v, r, r * 0.8, "#eba72a"); foreach (var (u, v, r) in new[] { (-40.0, -26.0, 13.0), (-20.0, -33.0, 16.0), (6.0, -31.0, 15.0), (30.0, -28.0, 14.0) }) bubble(u, v, r); ctx.restore(); }
        public static void pump(double x, double y, double s, double press) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); box(-44, 44, 88, 16, 7, "#4a5472"); box(-6, -52 + press * 42, 12, 60, 4, "#c9d3e6"); box(-38, -66 + press * 42, 76, 18, 9, "#c23a34"); box(-38, -69 + press * 42, 76, 16, 8, "#ff6b5c"); vbox(-20, -8, 40, 54, 9, "#7db8ff", "#3d8bff"); box(-14, -2, 7, 40, 3, "rgba(255,255,255,.5)"); flat(26, 20, 13, 13, "#ffffff"); line("#ff5a4e", 3.5, 26, 20, 26 + Math.cos(-2.2 + press * 2) * 9, 20 + Math.sin(-2.2 + press * 2) * 9); ctx.restore(); }
        public static void nozzle(double x, double y, double s) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); line("#8794b4", 11, -42, 0, -14, 0); line("#c9d3e6", 5, -42, -2, -14, -2); box(-18, -17, 56, 34, 11, "#259a52"); vbox(-18, -19, 56, 32, 11, "#74e08a", "#3cc46e"); box(18, 2, 20, 48, 9, "#259a52"); box(18, 0, 18, 46, 9, "#3cc46e"); ctx.beginPath(); ctx.moveTo(-6, 13); ctx.quadraticCurveTo(-4, 40, 20, 38); ctx.lineWidth = 6; ctx.strokeStyle = "#4a5472"; ctx.stroke(); ctx.restore(); }
        public static void pot(double x, double y, double s, string c) { ctx.save(); ctx.translate(x, y); ctx.scale(s, s); flat(0, 34, 34, 8, "rgba(43,35,64,.18)"); vbox(-31, -20, 62, 54, 11, "#c3cfe8", "#8f9fc4"); vbox(-31, -5, 62, 27, 0, lt(c, 0.2), c); flat(0, -20, 32, 12, "#a9b7d6"); flat(0, -20, 27, 9, dk(c, 0.1)); flat(-3, -21, 21, 6, lt(c, 0.25)); box(12, -20, 10, 28, 5, dk(c, 0.1)); ctx.restore(); }
    }
}
