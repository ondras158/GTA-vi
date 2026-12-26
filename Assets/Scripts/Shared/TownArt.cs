using System;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>The town the school bus drives through: houses, trees, fences, lamps, the pavement. Every piece is painted once and only moved afterwards.</summary>
    public static partial class BuildArt
    {
        /// <summary>A picture w x h whose foot stands at (x, y), 14 units above its lower edge.</summary>
        static void stand(string key, double w, double h, double x, double y, double s, Action paint)
        {
            ctx.save(); ctx.translate(x, y - (h / 2 - 14) * s); ctx.scale(s, s); Build.put(Build.pic(key + "s" + season, w, h, s, () => { ctx.translate(0, h / 2 - 14); paint(); }), 0, 0, w, h); ctx.restore();
        }
        static double wrapTo(double x, double m) => (x % m + m) % m;

        // ---------- green things ----------
        /// <summary>One leafy crown from many circles: a deep edge below, one light over the whole crown, sunny puffs on top.</summary>
        static void crown(string c, params (double x, double y, double r)[] q)
        {
            string l = snowy ? "#ffffff" : mix(c, season == AUTUMN ? "#ffe98a" : "#f4ff9a", 0.5), d = snowy ? "#9cc3dd" : mix(c, season == AUTUMN ? "#8a2f1c" : "#0b5a55", 0.42); if (snowy) c = "#e4f1fa"; double top = 1e9, bot = -1e9; foreach (var (_, y, r) in q) { top = Math.min(top, y - r); bot = Math.max(bot, y + r); }
            foreach (var (x, y, r) in q) flat(x, y + 5, r, r, d);
            var g = lin(0, top, 0, bot, l, c, mix(c, d, 0.55)); foreach (var (x, y, r) in q) { ctx.beginPath(); ctx.arc(x, y, r, 0, TAU); ctx.fillStyle = g; ctx.fill(); }
            foreach (var (x, y, r) in q) { glow(x - r * 0.18, y - r * 0.26, r * 0.72, r * 0.62, "250,255,170", 0.42); ctx.beginPath(); ctx.arc(x, y, r * 0.8, 0.35, 1.5); ctx.lineWidth = 3; ctx.lineCap = "round"; ctx.strokeStyle = snowy ? "rgba(80,130,180,.22)" : season == AUTUMN ? "rgba(140,50,20,.22)" : "rgba(10,90,70,.2)"; ctx.stroke(); }
        }
        static void trunk(double w, double h)
        {
            glow(6, 0, w * 3.4, 9, "20,70,40", 0.42); ctx.beginPath(); ctx.moveTo(-w * 1.15, 3); ctx.quadraticCurveTo(-w * 0.45, -8, -w * 0.45, -h); ctx.lineTo(w * 0.45, -h); ctx.quadraticCurveTo(w * 0.45, -8, w * 1.15, 3); ctx.quadraticCurveTo(0, -3, -w * 1.15, 3); ctx.closePath(); ctx.fillStyle = lin(-w * 0.6, 0, w * 0.6, 0, "#c98a56", "#a5663b", "#7c4829"); ctx.fill();
            line("rgba(90,45,20,.35)", 2.5, -w * 0.12, -12, -w * 0.12, -h * 0.4); line("rgba(255,225,180,.4)", 2.5, -w * 0.3, -h * 0.35, -w * 0.3, -h * 0.7);
        }
        /// <summary>k = 0 round, 1 blossoming, 2 poplar, 3 fir, 4 with apples; about 190 units high.</summary>
        public static void townTree(int k)
        {
            switch (k)
            {
                case 2: trunk(13, 50); crown(S3("#3fae5a", "#f0b429", ""), (0, -52, 24), (-9, -80, 26), (10, -86, 26), (0, -116, 27), (-3, -146, 21), (1, -168, 13)); break;
                case 3:
                    trunk(13, 34); for (int i = 0; i < 4; i++)
                    {
                        double y = -28 - i * 37, w = 58 - i * 11; foreach (var (o, c) in new[] { (4.0, "#157a5c"), (0.0, "") }) { ctx.beginPath(); ctx.moveTo(0, y - 62 + o); ctx.quadraticCurveTo(w * 0.32, y - 22 + o, w, y - 4 + o); ctx.quadraticCurveTo(w * 0.98, y + 8 + o, w * 0.62, y + 5 + o); ctx.quadraticCurveTo(w * 0.33, y + 15 + o, 0, y + 9 + o); ctx.quadraticCurveTo(-w * 0.33, y + 15 + o, -w * 0.62, y + 5 + o); ctx.quadraticCurveTo(-w * 0.98, y + 8 + o, -w, y - 4 + o); ctx.quadraticCurveTo(-w * 0.32, y - 22 + o, 0, y - 62 + o); ctx.closePath(); ctx.fillStyle = c == "" ? lin(-w, 0, w, 0, "#6fdc8d", "#36b574", "#1f936a") : (Paint)c; ctx.fill(); }
                        if (snowy) { ctx.beginPath(); ctx.moveTo(0, y - 63); ctx.quadraticCurveTo(w * 0.26, y - 32, w * 0.56, y - 20); ctx.quadraticCurveTo(w * 0.4, y - 10, w * 0.24, y - 22); ctx.quadraticCurveTo(0, y - 6, -w * 0.24, y - 22); ctx.quadraticCurveTo(-w * 0.4, y - 10, -w * 0.56, y - 20); ctx.quadraticCurveTo(-w * 0.26, y - 32, 0, y - 63); ctx.closePath(); ctx.fillStyle = "#ffffff"; ctx.fill(); }
                    }
                    break;
                default:
                    string g = season == AUTUMN ? (k == 1 ? "#e8543a" : k == 4 ? "#a8b83a" : "#f0832c") : k == 4 ? "#54bf4a" : "#46b84f"; trunk(16, 74); line("#a5663b", 7, 0, -52, 22, -78); line("#a5663b", 6, 0, -46, -21, -70);
                    if (k == 1 && season < AUTUMN) crownPink(); else crown(g, (-46, -88, 27), (46, -86, 27), (0, -80, 29), (-37, -120, 31), (38, -118, 31), (0, -112, 36), (0, -148, 33));
                    if (k == 4 && !snowy) foreach (var (x, y) in new[] { (-44.0, -92.0), (-14.0, -112.0), (22.0, -92.0), (46.0, -108.0), (12.0, -146.0), (-32.0, -132.0) }) { ball(x, y, 7.5, 7.5, "#ff9a8a", "#f0423c", "#b8202c"); line("#7c4829", 2, x, y - 7, x + 2, y - 11); }
                    break;
            }
        }
        public static void treeAt(int c, double x, double y, double s) => stand("towntree" + c, 170, 215, x, y, s, () => townTree(c));
        static void crownPink()
        {
            var q = new[] { (-46.0, -88.0, 27.0), (46.0, -86.0, 27.0), (0.0, -80.0, 29.0), (-37.0, -120.0, 31.0), (38.0, -118.0, 31.0), (0.0, -112.0, 36.0), (0.0, -148.0, 33.0) }; foreach (var (x, y, r) in q) flat(x, y + 5, r, r, "#d8609a"); var g = lin(0, -182, 0, -52, "#ffe0ec", "#ffaacb", "#ee82b0"); foreach (var (x, y, r) in q) { ctx.beginPath(); ctx.arc(x, y, r, 0, TAU); ctx.fillStyle = g; ctx.fill(); glow(x - r * 0.18, y - r * 0.26, r * 0.7, r * 0.6, "255,255,255", 0.5); }
            int n = 0; foreach (var (x, y, w) in q) for (int i = 0; i < 3; i++) { double a = n * 2.4 + i * 2.1; flower(x + Math.cos(a) * w * 0.55, y + Math.sin(a) * w * 0.55, 3.6 + n % 3 * 0.7, n++ % 3 == 0 ? "#ffffff" : "#ffe3ee"); }
        }
        static void hedge()
        {
            crown(S3("#4bb84c", "#d98a34", ""), (-62, -12, 15), (62, -12, 15), (-40, -19, 19), (-14, -23, 21), (14, -20, 20), (40, -20, 19)); box(-74, -12, 148, 13, 6, S3("#3a9c50", "#a8602a", "#b9d6ea")); if (season < AUTUMN) foreach (var (x, y, c) in new[] { (-48.0, -22.0, "#ff7eb6"), (-20.0, -30.0, "#ffffff"), (6.0, -16.0, "#ffd12e"), (28.0, -28.0, "#ff7eb6"), (54.0, -14.0, "#ffffff"), (-34.0, -8.0, "#ffd12e") }) flower(x, y, 4, c);
        }
        /// <summary>A stretch of white picket fence, 480 units long; the next one fits on without a gap.</summary>
        static void fence()
        {
            foreach (var y in new[] { -31.0, -13.0 }) { box(-250, y, 500, 6, 0, S3("#c9d6ea", "#c9d6ea", "#a8693c")); box(-250, y, 500, 3.5, 0, S3("#eef4fc", "#eef4fc", "#c98a56")); }
            for (int i = 0; i < 24; i++) { double x = -230 + i * 20; foreach (var (o, c) in new[] { (1.6, snowy ? "#9a5c34" : "#bccbe2"), (0.0, snowy ? "#d79a62" : "#ffffff") }) { ctx.beginPath(); ctx.moveTo(x - 6 + o, 0); ctx.lineTo(x - 6 + o, -36); ctx.quadraticCurveTo(x + o, -46, x + 6 + o, -36); ctx.lineTo(x + 6 + o, 0); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } if (snowy) flat(x, -40, 6.5, 4, "#ffffff"); }
        }

        // ---------- houses ----------
        static void window(double x, double y, double w, double h, string shutter, bool flowers, int k)
        {
            if (shutter != null) foreach (var d in new[] { -1, 1 }) { double u = x + d * (w / 2 + 9) - 7; box(u, y - 1, 14, h + 2, 3, dk(shutter, 0.2)); box(u, y - 2, 14, h, 3, shutter); for (int i = 0; i < 5; i++) box(u + 3, y + 4 + i * (h - 8) / 5, 8, 2.4, 1.2, dk(shutter, 0.16)); }
            box(x - w / 2 - 4, y - 3, w + 8, h + 8, 5, "rgba(70,50,90,.2)"); box(x - w / 2 - 4, y - 5, w + 8, h + 8, 5, "#ffffff"); vbox(x - w / 2, y - 1, w, h, 3, dark ? "#ffc95e" : "#6fb9ec", dark ? "#fff0b0" : "#c9edff"); pane(x - w / 2, y - 1, w, h);
            // curtains, a reflection, the cross
            foreach (var d in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(x + d * w / 2, y - 1); ctx.lineTo(x + d * w * 0.08, y - 1); ctx.quadraticCurveTo(x + d * w * 0.2, y + h * 0.45, x + d * w / 2, y + h * 0.62); ctx.closePath(); ctx.fillStyle = "rgba(255,250,235,.8)"; ctx.fill(); }
            shape("rgba(255,255,255,.4)", x - w * 0.38, y + h - 3, x - w * 0.1, y + h - 3, x + w * 0.3, y + h * 0.4, x + w * 0.02, y + h * 0.4); box(x - 1.7, y - 1, 3.4, h, 0, "#ffffff"); box(x - w / 2, y + h * 0.46, w, 3.4, 0, "#ffffff"); box(x - w / 2 - 6, y + h + 2, w + 12, 5, 2.5, "#e9eef8");
            if (flowers) { box(x - w / 2 - 4, y + h + 5, w + 8, 10, 3, "#a5663b"); box(x - w / 2 - 4, y + h + 5, w + 8, 4, 2, "#c98a56"); int n = (int)(w / 8); for (int i = 0; i < n; i++) { double u = x - w / 2 + (i + 0.5) * w / n; flat(u, y + h + 4, 6, 5, i % 2 == 0 ? "#57b84a" : "#3fa04a"); } if (snowy) box(x - w / 2 - 5, y + h, w + 10, 8, 4, "#ffffff"); else for (int i = 0; i < n; i++) flower(x - w / 2 + (i + 0.5) * w / n, y + h - (i + k) % 2 * 3.5, 3.6, new[] { "#ff5a7a", "#ffd12e", "#ffffff", "#c78bff" }[(i + k) % 4]); }
        }
        static void door(double x, double w, double h, string c)
        {
            box(x - w / 2 - 14, -6, w + 28, 8, 3, "#b9bfd0"); box(x - w / 2 - 14, -7, w + 28, 5, 2.5, "#dfe4ee"); ctx.beginPath(); void arch(double e) { ctx.beginPath(); ctx.moveTo(x - w / 2 - e, -6); ctx.lineTo(x - w / 2 - e, -h + w / 2); ctx.bezierCurveTo(x - w / 2 - e, -h - w * 0.12 - e, x + w / 2 + e, -h - w * 0.12 - e, x + w / 2 + e, -h + w / 2); ctx.lineTo(x + w / 2 + e, -6); ctx.closePath(); }
            arch(5); ctx.fillStyle = "#ffffff"; ctx.fill(); arch(0); ctx.fillStyle = lin(0, -h, 0, 0, lt(c, 0.2), dk(c, 0.06)); ctx.fill(); foreach (var d in new[] { -1, 1 }) box(x + d * w * 0.22 - w * 0.14, -h * 0.4, w * 0.28, h * 0.27, 3, dk(c, 0.16)); flat(x, -h * 0.68, w * 0.24, w * 0.24, "#ffffff"); flat(x, -h * 0.68, w * 0.18, w * 0.18, "#a5dcf8"); flat(x + w * 0.33, -h * 0.44, 3, 3, "#ffd23f");
        }
        /// <summary>Tiles over a convex roof given by its corners.</summary>
        static void roof(string c, double y0, double y1, params double[] q)
        {
            ctx.save(); ctx.beginPath(); for (int i = 0; i < q.Length; i += 2) if (i == 0) ctx.moveTo(q[0], q[1]); else ctx.lineTo(q[i], q[i + 1]); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); ctx.clip();
            string a = lt(c, 0.16), b = dk(c, 0.1), e = dk(c, 0.24); int row = 0; for (double y = y1 - 4; y > y0 - 18; y -= 13, row++) for (double x = -140 + row % 2 * 9; x < 140; x += 18) { flat(x, y, 9.6, 12, e); flat(x, y - 2.4, 9.2, 11.6, (row * 5 + (int)(x + 140) / 18 * 3) % 4 == 0 ? b : (row + (int)(x + 140) / 18) % 3 == 0 ? a : c); }
            ctx.fillStyle = lin(0, y0, 0, y1, "rgba(255,255,255,.34)", "rgba(255,255,255,0)", "rgba(60,20,60,.12)"); ctx.fillRect(-140, y0 - 20, 280, y1 - y0 + 40);
            if (snowy) { double yb = y0 + (y1 - y0) * 0.52; foreach (var (o, w) in new[] { (4.0, "#c4dcf0"), (0.0, "#ffffff") }) { ctx.fillStyle = w; ctx.fillRect(-140, y0 - 20, 280, yb - y0 + 20 + o); for (int i = 0; i < 12; i++) flat(-132 + i * 24, yb + o, 13, 8 + i * 7 % 5 * 2.4, w); } }
            ctx.restore();
        }
        static void wall(double x, double y, double w, string c, bool siding)
        {
            box(x, y, w, -y, 3, dk(c, 0.16)); vbox(x, y, w - 5, -y, 3, lt(c, 0.45), c); if (siding) for (double v = y + 26; v < -14; v += 13) box(x + 2, v, w - 9, 1.8, 0, "rgba(120,70,90,.1)"); else for (int i = 0; i < 9; i++) box(x + 8 + i * 67 % (w - 34), y + 28 + i * 43 % Math.max(20, -y - 46), 14, 5, 2, "rgba(150,80,60,.13)");
            vbox(x, y, w, 16, 0, "rgba(70,30,80,.22)", "rgba(70,30,80,0)"); box(x - 3, -13, w + 6, 13, 3, "#b7a99c"); box(x - 3, -13, w + 6, 5, 2.5, "#d6cabd"); for (double u = x + 10; u < x + w; u += 24) box(u, -12, 2, 11, 1, "rgba(80,60,60,.18)");
        }
        static void chimney(double x, double y) { box(x - 11, y - 40, 22, 60, 2, "#a94a3c"); box(x - 11, y - 40, 15, 60, 2, "#d0664f"); for (int i = 0; i < 4; i++) box(x - 9 + i % 2 * 8, y - 28 + i * 9, 9, 2.4, 1, "rgba(255,225,205,.45)"); box(x - 14, y - 46, 28, 9, 3, "#8c3a30"); box(x - 14, y - 47, 28, 6, 3, "#e8896f"); }
        /// <summary>k = 0 to 5: cottage, family house, bakery, town house, bungalow with a dormer, toy shop. At most 236 units wide and 292 high.</summary>
        static void townHouse(int k)
        {
            glow(0, 2, 118, 9, "20,60,40", 0.4);
            switch (k)
            {
                case 0: { const string R = "#ee6352";
                    chimney(52, -176); wall(-82, -112, 164, "#ffd9ae", true); shape(lin(0, -196, 0, -108, "#fff0d6", "#ffd9ae"), -74, -106, 0, -186, 74, -106); foreach (var (o, c) in new[] { (5.0, dk(R, 0.25)), (0.0, R) }) line(c, 17, -92, -103 + o, 0, -199 + o, 92, -103 + o); line(lt(R, 0.35), 5, -92, -107, 0, -203, 92, -107); snowLine(11, -90, -110, 0, -206, 90, -110);
                    flat(0, -146, 17, 17, "#ffffff"); flat(0, -146, 13, 13, "#9ed8f8"); line("#ffffff", 3, 0, -159, 0, -133); line("#ffffff", 3, -13, -146, 13, -146); window(-38, -84, 38, 40, "#4fae7a", true, 0); door(38, 34, 76, "#4fae7a"); break; }
                case 1: { const string R = "#4d82de";
                    chimney(-46, -224); wall(-80, -186, 160, "#cfe8ff", false); roof(R, -248, -178, -96, -178, -56, -248, 56, -248, 96, -178); box(-97, -181, 194, 8, 4, "#ffffff"); box(-97, -175, 194, 3, 1.5, "#b8cbe8"); foreach (var x in new[] { -44.0, 44.0 }) window(x, -154, 34, 38, R, true, x < 0 ? 1 : 2);
                    foreach (var x in new[] { -50.0, 50.0 }) window(x, -76, 32, 36, null, false, 0); door(0, 36, 80, "#ff8a5c"); shape(dk(R, 0.2), -34, -88, 0, -108, 34, -88); shape(R, -34, -92, 0, -112, 34, -92); break; }
                case 2: { const string A = "#ff7a9c"; // the bakery
                    wall(-88, -200, 176, "#fff0b8", false); box(-96, -214, 192, 20, 5, "#c98a56"); box(-96, -216, 192, 13, 5, "#e5ae76"); if (snowy) { box(-96, -224, 192, 13, 6, "#ffffff"); for (int i = 0; i < 9; i++) flat(-84 + i * 21, -212, 11, 5 + i * 5 % 4, "#ffffff"); } foreach (var x in new[] { -50.0, 0.0, 50.0 }) window(x, -176, 28, 36, null, x != 0, x < 0 ? 0 : 3);
                    box(-80, -92, 104, 78, 5, "#8a5633"); vbox(-75, -87, 94, 66, 3, dark ? "#ffd98a" : "#7ec4ee", dark ? "#ffeeb8" : "#d6f2ff"); box(-75, -36, 94, 5, 2, "#b0744a"); foreach (var x in new[] { -58.0, -32.0 }) { ball(x, -46, 12, 9, "#ffd9a0", "#e39b4e", "#b36a2c"); line("#fff0d0", 2, x - 5, -48, x - 2, -52); } box(-12, -54, 22, 17, 3, "#fff3f8"); box(-12, -56, 22, 7, 3, "#ff8fb8"); flat(-1, -60, 4, 4, "#f0423c"); shape("rgba(255,255,255,.35)", -66, -22, -46, -22, -14, -86, -34, -86); door(54, 34, 78, "#c98a56");
                    for (int i = 0; i < 9; i++) { double x = -90 + i * 20; string c = i % 2 == 0 ? A : "#ffffff"; box(x, -114, 20, 26, 0, c); ctx.beginPath(); ctx.arc(x + 10, -89, 10, 0, Math.PI); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } vbox(-90, -114, 180, 12, 0, "rgba(255,255,255,.4)", "rgba(255,255,255,0)"); box(-92, -118, 184, 7, 3.5, "#d9527a");
                    // a big cupcake above the roof
                    flat(0, -236, 32, 32, "#ffffff"); flat(0, -236, 28, 28, "#ffe3ee"); shape("#c98a56", -13, -232, 13, -232, 9, -216, -9, -216); foreach (var (x, y, r) in new[] { (-9.0, -235.0, 7.0), (9.0, -235.0, 7.0), (0.0, -238.0, 9.0), (0.0, -245.0, 6.0) }) flat(x, y, r, r, A); flat(0, -252, 4, 4, "#f0423c"); break; }
                case 3: { const string R = "#9a6cf0";
                    wall(-64, -196, 128, "#ffcfe0", true); shape(lin(0, -270, 0, -190, "#ffe6ef", "#ffcfe0"), -58, -190, 0, -262, 58, -190); foreach (var (o, c) in new[] { (5.0, dk(R, 0.25)), (0.0, R) }) line(c, 16, -73, -188 + o, 0, -272 + o, 73, -188 + o); line(lt(R, 0.35), 5, -73, -192, 0, -276, 73, -192); snowLine(11, -71, -195, 0, -279, 71, -195);
                    window(0, -232, 24, 28, null, false, 0); foreach (var x in new[] { -29.0, 29.0 }) window(x, -166, 28, 38, null, true, x < 0 ? 2 : 0); window(-28, -84, 34, 42, null, true, 1); door(31, 32, 80, R); break; }
                case 4: { const string R = "#ff9040";
                    chimney(60, -146); wall(-94, -104, 188, "#d3f0c4", true); roof(R, -170, -96, -112, -96, -78, -170, 78, -170, 112, -96); box(-113, -99, 226, 8, 4, "#ffffff"); box(-113, -93, 226, 3, 1.5, "#c2d9b8"); box(-27, -154, 54, 52, 2, "#e4f8d8"); foreach (var (o, c) in new[] { (4.0, dk(R, 0.25)), (0.0, lt(R, 0.1)) }) line(c, 10, -35, -146 + o, 0, -180 + o, 35, -146 + o); snowLine(7, -33, -149, 0, -183, 33, -149); window(0, -142, 26, 26, null, true, 2);
                    window(-58, -76, 36, 38, "#ff9040", true, 3); window(58, -76, 36, 38, "#ff9040", true, 1); door(0, 34, 74, "#3d8bff"); break; }
                case 5: { const string A = "#35b8b0"; // the toy shop
                    wall(-84, -176, 168, "#ffc9a6", false); roof("#35a56e", -236, -168, -100, -168, -70, -236, 70, -236, 100, -168); box(-101, -171, 202, 8, 4, "#ffffff"); foreach (var x in new[] { -46.0, 46.0 }) window(x, -152, 32, 32, null, false, 1);
                    box(-20, -92, 96, 78, 5, "#2b7f88"); vbox(-15, -87, 86, 66, 3, dark ? "#ffd98a" : "#7ec4ee", dark ? "#ffeeb8" : "#d6f2ff"); box(-15, -32, 86, 5, 2, "#4aa3aa"); Toon.face("🐻", 6, -48, 34); ball(36, -43, 11, 11, "#ff9a8a", "#f0423c", "#b8202c"); flat(36, -43, 11, 3, "#ffffff"); foreach (var (x, y, c) in new[] { (52.0, -44.0, "#ffc21a"), (62.0, -44.0, "#3d8bff"), (57.0, -54.0, "#3cc46e") }) box(x - 5, y, 10, 10, 2, c); shape("rgba(255,255,255,.35)", -8, -22, 12, -22, 44, -86, 24, -86); door(-52, 34, 78, "#f0625a");
                    for (int i = 0; i < 9; i++) { double x = -86 + i * 19.2; string c = i % 2 == 0 ? A : "#fff6d8"; box(x, -114, 19.4, 26, 0, c); ctx.beginPath(); ctx.arc(x + 9.6, -89, 9.6, 0, Math.PI); ctx.closePath(); ctx.fillStyle = c; ctx.fill(); } vbox(-86, -114, 173, 12, 0, "rgba(255,255,255,.4)", "rgba(255,255,255,0)"); box(-88, -118, 177, 7, 3.5, "#23858a"); break; }
            }
        }
        static readonly double[] SMOKE_X = { 52, -46, 0, 0, 60, 0 }, SMOKE_Y = { -224, -272, 0, 0, -194, 0 };

        // ---------- the whole street ----------
        static void skyline()
        {
            for (int i = 0; i < 9; i++) { double w = 44 + i * 37 % 26, h = 60 + i * 53 % 78, x = -240 + i * 54; vbox(x, -h, w, h + 10, 6, "#b5dcf6", "#d2ecfb"); if (i % 3 == 1) shape("#b5dcf6", x + 4, -h + 1, x + w / 2, -h - 26, x + w - 4, -h + 1); for (int j = 0; j < (int)(h / 20); j++) for (int m = 0; m < 2; m++) box(x + w * (0.2 + m * 0.36), -h + 11 + j * 19, w * 0.2, 9, 2, "rgba(255,255,255,.6)"); }
        }
        static void farWood()
        {
            for (int i = 0; i < 9; i++) { double x = -200 + i * 50, r = 20 + i * 31 % 12; flat(x, -r * 0.9 + 3, r * 1.15, r * 1.1, S3("#7ccb8b", "#d98a4a", "#b7d3e6")); } for (int i = 0; i < 9; i++) { double x = -200 + i * 50, r = 20 + i * 31 % 12; ctx.beginPath(); ctx.arc(x, -r * 0.9, r * 1.1, 0, TAU); ctx.fillStyle = lin(0, -r * 2, 0, 0, S3("#b9ecA6", "#f7cf7a", "#ffffff"), S3("#8bd893", "#e59a55", "#cfe4f2")); ctx.fill(); }
        }
        /// <summary>Everything behind the road. far = where the gardens end, k = pixels per unit, cam = how far the bus went (pixels); no houses closer than gap to clear.</summary>
        public static void town(double far, double k, double cam, double clear = double.NaN, double gap = 0, int seed = 0)
        {
            for (double w = 480 * k * 1.15, x = -wrapTo(cam * 0.08, w) + w / 2 - w; x < W + w; x += w) stand("townline", 486, 200, x, far - 78 * k, 1.15 * k, skyline);
            for (int p = 0; p < 2; p++)
            {
                double amp = (22 - p * 6) * k, y0 = far - (74 - p * 36) * k, s = 0.14 + p * 0.14; if (p == 1) for (double w = 450 * k, x = -wrapTo(cam * 0.2, w) + w / 2 - w; x < W + w; x += w) stand("townwood", 480, 90, x, y0 + 4 * k, k, farWood);
                ctx.beginPath(); ctx.moveTo(0, H); for (double x = 0; x <= W + 24; x += 24) { double u = (x + cam * s) / (150 * k); ctx.lineTo(x, y0 - Math.sin(u * (1 - p * 0.25)) * amp - Math.sin(u * 0.47 + 1 + p) * amp * 0.7); } ctx.lineTo(W + 24, H); ctx.closePath(); ctx.fillStyle = p == 0 ? lin(0, y0 - amp * 2, 0, far, S3("#d2f3bd", "#f6e3a8", "#ffffff"), S3("#a5e2a4", "#e3bf7c", "#dcecf8")) : lin(0, y0 - amp * 2, 0, far, S3("#b8ec84", "#e6d06a", "#ffffff"), S3("#7fd05a", "#c9a648", "#d3e7f5")); ctx.fill();
            }
            vfill(0, far - 8 * k, W, 32 * k, S3("#93dd5e", "#cdbb52", "#ffffff"), S3("#5cbb45", "#a89a3c", "#dbeaf6"));
            for (double w = 480 * k, x = -wrapTo(cam * 0.72, w) + w / 2; x < W + w; x += w) stand("townfence", 484, 70, x, far - 2 * k, k, fence);
            eachHouse(k, cam, clear, gap, (i, x) =>
            {
                int n = (int)wrapTo(i * 5 + 2 + seed, 7);
                if (n == 6) { tree(0, -76, 1.12); tree(1, 4, 1.2); tree(3, 76, 1.05); }
                else
                {
                    stand("townhouse" + n, 240, 300, x, far + 6 * k, 1.06 * k, () => { painting = n; panes.Remove(n); townHouse(n); painting = -1; }); tree((int)wrapTo(i * 3 + seed, 5), 132, 0.86 + wrapTo(i, 3) * 0.08); stand("townhedge", 160, 64, x + 122 * k * (i % 2 == 0 ? 1 : -1), far + 11 * k, 0.7 * k, hedge);
                    if (SMOKE_Y[n] < 0) for (int j = 0; j < 3; j++) { double q = (t * 0.28 + j / 3.0 + i * 0.17) % 1; if (q < 0) q += 1; ctx.globalAlpha = (1 - q) * Math.min(1, q * 6) * 0.75; flat(x + (SMOKE_X[n] - q * 20 + Math.sin(q * 6 + i) * 4) * k, far + (SMOKE_Y[n] - q * 46) * k, (6 + q * 10) * k, (5 + q * 9) * k, "#ffffff"); } ctx.globalAlpha = 1;
                }
                void tree(int c, double u, double s) => treeAt(c, x + u * k, far + 9 * k, s * k);
            });
        }
        static void lampPost()
        {
            glow(0, 0, 20, 5, "40,40,70", 0.4); box(-8, -14, 16, 14, 4, "#3f4d78"); box(-3.5, -170, 7, 160, 3, "#53628f"); box(-3.5, -170, 2.5, 160, 1, "#8494c4"); ctx.beginPath(); ctx.moveTo(0, -166); ctx.quadraticCurveTo(2, -194, 30, -192); ctx.lineWidth = 6; ctx.lineCap = "round"; ctx.strokeStyle = "#53628f"; ctx.stroke(); shape("#3f4d78", 18, -180, 24, -194, 38, -194, 44, -180); flat(31, -179, 12, 6, "#fff3b8");
            // a basket of flowers
            line("#53628f", 3, 0, -128, -20, -128); shape("#a5663b", -32, -118, -10, -118, -14, -106, -28, -106); for (int i = 0; i < 5; i++) flower(-32 + i * 5.5, -120 - i % 2 * 4, 4, new[] { "#ff5a7a", "#ffffff", "#ffd12e" }[i % 3]);
        }
        /// <summary>The lawn along the lower edge of the picture: grass blades, flowers and a few stones on 320 units.</summary>
        static void lawn(bool blooms)
        {
            if (snowy) { for (int i = 0; i < 9; i++) flat(-150 + i * 37, 6, 30, 9 + i * 7 % 5, "#ffffff"); if (blooms) { foreach (var (x, y, q) in new[] { (60.0, -6.0, 13.0), (60.0, -24.0, 9.5) }) ball(x, y, q, q, "#ffffff", "#f4faff", "#c3dcf0"); flat(57, -26, 1.4, 1.4, INK); flat(63, -26, 1.4, 1.4, INK); shape("#ff8a1f", 60, -24, 69, -22, 60, -21); box(53, -37, 14, 7, 2, "#e8543a"); } return; }
            if (season == AUTUMN) for (int i = 0; i < 12; i++) flat(-150 + i * 27, -2 - i * 5 % 9, 7, 4, new[] { "#f0832c", "#e8543a", "#f7bf2f" }[i % 3], i * 1.3);
            for (int i = 0; i < 17; i++) tuft(-152 + i * 19, 4, 17 + i * 29 % 12); if (blooms) foreach (var (x, z, c) in new[] { (-138.0, 33.0, "#ff7eb6"), (-121.0, 24.0, "#ffffff"), (-40.0, 27.0, "#ffc21a"), (52.0, 34.0, "#b48cff"), (70.0, 26.0, "#ff8a6b"), (88.0, 21.0, "#ffffff") }) bloom(x, 5, z, c);
        }
        const double TILE = 504;
        /// <summary>One piece of the street, 504 units long and painted once; everything on it repeats, so the next piece fits on. y = 0 is where the wheels stand.</summary>
        static void streetTile()
        {
            const double X = -264, L = 528; const double y0 = -46, y1 = 24, p0 = 36, h = 35;
            // the far pavement with its kerb
            vfill(X, y0 - 22, L, 16, snowy ? "#ffffff" : "#fbf1dd", snowy ? "#e3edf6" : "#ecdcc0"); for (int i = -5; i <= 5; i++) line("rgba(160,130,95,.3)", 2, i * 56, y0 - 21, i * 56 - 6, y0 - 8); vfill(X, y0 - 7, L, 8, "#ffffff", "#c2c6d4"); for (int i = -5; i <= 5; i++) box(i * 56 + 20, y0 - 6, 1.8, 7, 0, "rgba(90,95,125,.28)");
            // asphalt: a shadow under the kerb, small stones, bright dashes
            vfill(X, y0, L, y1 - y0, "#707a9c", "#5d6688"); vfill(X, y0, L, 11, "rgba(35,35,70,.32)", "rgba(35,35,70,0)"); for (int i = 0; i < 16; i++) flat(-240 + i * 37 % 480, y0 + 13 + i * 23 % 50, 2 + i % 3, 1.4, i % 2 == 0 ? "rgba(255,255,255,.13)" : "rgba(30,30,60,.15)");
            for (int i = 0; i < 4; i++) { double x = -222 + i * 126; shape("rgba(40,40,80,.2)", x + 3, -8, x + 7, -15, x + 69, -15, x + 65, -8); shape("#fff6d6", x + 3, -10, x + 7, -17, x + 69, -17, x + 65, -10); }
            // the near pavement: stone slabs running away from us
            vfill(X, y1, L, 10, "#ffffff", "#e8e4e4"); vfill(X, y1 + 8, L, 5, "#bfb6ac", "#d8ccb8"); for (int i = -3; i <= 3; i++) box(i * 84 + 40, y1, 2, 11, 0, "rgba(90,85,100,.25)");
            vfill(X, p0, L, 74, snowy ? "#f7fbff" : "#fbeed6", snowy ? "#d9e6f2" : "#ecd6b0"); for (int r = 0; r < 2; r++) { double ya = p0 + r * h, yb = ya + h; for (int i = -4; i <= 5; i++) { double x = i * 84 + r * 16; if (wrapTo(wrapTo(i, 6) * 7 + r * 3, 5) < 2) shape("rgba(214,170,110,.16)", x, ya, x + 84, ya, x + 58, yb, x - 26, yb); line("rgba(165,125,75,.3)", 2.2, x, ya, x - 26, yb); } if (r == 1) line("rgba(165,125,75,.3)", 2.2, X, ya, X + L, ya); } vfill(X, p0, L, 5, "rgba(120,90,60,.2)", "rgba(120,90,60,0)");
        }
        /// <summary>Street, kerbs, pavement and the lawn in front. gy = where the wheels stand, off = how far the bus went (pixels).</summary>
        public static void street(double gy, double k, double off)
        {
            double y1 = gy + 24 * k, y2 = Math.min(H - 14 * k, gy + 104 * k), step = TILE * k, m = wrapTo(off, step); bool blooms = y2 - y1 > 50 * k;
            // drawn a hair wider than its step, so that no seam shows
            for (double x = -m + step / 2; x < W + step / 2 + 1; x += step) { ctx.save(); ctx.translate(x, gy + 21 * k); ctx.scale(k, k); Build.put(Build.pic("townstreet" + season, TILE, 178, k, () => { ctx.translate(0, -21); streetTile(); }), 0, 0, TILE, 178); ctx.restore(); }
            vfill(0, y2, W, H - y2 + 2, S3("#86d64f", "#a8cb4c", "#ffffff"), S3("#46b045", "#74a640", "#cfe3f2")); step = 320 * k; m = wrapTo(off, step); for (double x = -m; x < W + step; x += step) stand(blooms ? "townlawn" : "towngrass", 340, 64, x, y2 + 8 * k, k, () => lawn(blooms));
            if (H - y2 > 60 * k && !snowy) for (double x = -m; x < W + step; x += step) { double v = H - y2; ctx.save(); for (int i = 0; i < 5; i++) { double u = x + (30 + i * 71 % 300) * k; if (u < -10 * k || u > W + 10 * k) continue; string c = new[] { "#ffffff", "#ff9ac8", "#ffd12e" }[i % 3]; stand("townflower" + c, 20, 40, u, y2 + (0.34 + i * 37 % 60 / 100.0) * v, k, () => flower(0, 0, 6, c)); } ctx.restore(); }
        }
        /// <summary>Lamps on the far pavement; skip = places that must stay free (pixels).</summary>
        public static void lamps(double gy, double k, double off, Func<double, bool> free)
        {
            double step = 620 * k; for (double x = -wrapTo(off - 300 * k, step); x < W + step; x += step) if (free == null || free(x)) stand("townlamp", 100, 230, x, gy - 52 * k, k, lampPost);
        }
    }
}
