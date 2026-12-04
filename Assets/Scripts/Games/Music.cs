using System;
using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Hudba: a music room with a xylophone, piano, bells, guitar and drums.
    /// The melodic instruments can follow a song (the next note glows) or play it by themselves ("Poslechni").</summary>
    public sealed class Xylo : Game
    {
        const double TAU = Math.PI * 2;
        static readonly double[] NOTES = { 261.63, 293.66, 329.63, 349.23, 392.0, 440.0, 493.88, 523.25 };
        static readonly string[] COLS = { "#ff5a4e", "#ff8a2a", "#ffc21a", "#3cc46e", "#2bb5c9", "#3d8bff", "#7c6bff", "#ff7eb6" };
        static readonly string[] NAMES = { "C", "D", "E", "F", "G", "A", "H", "C" };

        sealed class Song { public string name; public int[] notes; public double[] len; }
        // note indices: 0 = C ... 7 = high C; len = relative note lengths (1 = default beat)
        static readonly Song[] SONGS = {
            new Song { name = "Twinkle, Twinkle, Little Star", notes = new[] { 0, 0, 4, 4, 5, 5, 4, 3, 3, 2, 2, 1, 1, 0, 4, 4, 3, 3, 2, 2, 1, 4, 4, 3, 3, 2, 2, 1, 0, 0, 4, 4, 5, 5, 4, 3, 3, 2, 2, 1, 1, 0 },
                len = L(42, new Dictionary<int, double> { [6] = 2, [13] = 2, [20] = 2, [27] = 2, [34] = 2, [41] = 2 }) },
            new Song { name = "Óda na radost", notes = new[] { 2, 2, 3, 4, 4, 3, 2, 1, 0, 0, 1, 2, 2, 1, 1, 2, 2, 3, 4, 4, 3, 2, 1, 0, 0, 1, 2, 1, 0, 0 },
                len = L(30, new Dictionary<int, double> { [12] = 1.5, [13] = 0.5, [14] = 2, [27] = 1.5, [28] = 0.5, [29] = 2 }) },
            new Song { name = "Rolničky", notes = new[] { 2, 2, 2, 2, 2, 2, 2, 4, 0, 1, 2, 3, 3, 3, 3, 3, 2, 2, 2, 2, 1, 1, 2, 1, 4, 2, 2, 2, 2, 2, 2, 2, 4, 0, 1, 2, 3, 3, 3, 3, 3, 2, 2, 2, 4, 4, 3, 1, 0 },
                len = L(49, new Dictionary<int, double> { [2] = 2, [5] = 2, [10] = 3, [23] = 2, [24] = 2, [27] = 2, [30] = 2, [35] = 3, [48] = 3 }) },
            new Song { name = "Mary Had a Little Lamb", notes = new[] { 2, 1, 0, 1, 2, 2, 2, 1, 1, 1, 2, 4, 4, 2, 1, 0, 1, 2, 2, 2, 2, 1, 1, 2, 1, 0 },
                len = L(26, new Dictionary<int, double> { [6] = 2, [9] = 2, [12] = 2, [25] = 3 }) },
            new Song { name = "Row, Row, Row Your Boat", notes = new[] { 0, 0, 0, 1, 2, 2, 1, 2, 3, 4, 7, 7, 7, 4, 4, 4, 2, 2, 2, 0, 0, 0, 4, 3, 2, 1, 0 },
                len = new[] { 1.5, 1.5, 1, 0.5, 1.5, 1, 0.5, 1, 0.5, 3, 0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 0.5, 1, 0.5, 1, 0.5, 3 } },
            new Song { name = "London Bridge Is Falling Down", notes = new[] { 4, 5, 4, 3, 2, 3, 4, 1, 2, 3, 2, 3, 4, 4, 5, 4, 3, 2, 3, 4, 1, 4, 2, 0 },
                len = new[] { 1.5, 0.5, 1, 1, 1, 1, 2, 1, 1, 2, 1, 1, 2, 1.5, 0.5, 1, 1, 1, 1, 2, 2, 2, 1, 3 } },
            new Song { name = "The Wheels on the Bus", notes = new[] { 0, 3, 3, 3, 3, 5, 7, 5, 3, 4, 2, 0, 7, 5, 3, 0, 3, 3, 3, 3, 5, 7, 5, 3, 4, 0, 0, 3 },
                len = new[] { 0.5, 1, 0.5, 0.5, 1, 1, 1, 1, 2, 1, 1, 2, 1, 1, 2, 0.5, 1, 0.5, 0.5, 1, 1, 1, 1, 2, 2, 1.5, 0.5, 3 } },
            new Song { name = "Stupnice", notes = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 7, 6, 5, 4, 3, 2, 1, 0 }, len = L(16, new Dictionary<int, double> { [7] = 2, [15] = 2 }) },
        };
        static double[] L(int n, Dictionary<int, double> special) { var a = Enumerable.Repeat(1.0, n).ToArray(); foreach (var kv in special) a[kv.Key] = kv.Value; return a; }

        sealed class Inst { public string id, n; }
        static readonly Inst[] INSTS = { new Inst { id = "xylo", n = "Xylofon" }, new Inst { id = "piano", n = "Klavír" }, new Inst { id = "bells", n = "Zvonky" }, new Inst { id = "guitar", n = "Kytara" }, new Inst { id = "drums", n = "Bubny" } };

        sealed class Drum { public string n, c; }
        static readonly Drum[] DRUMS = { new Drum { n = "Velký buben", c = "#ff5a4e" }, new Drum { n = "Malý buben", c = "#3d8bff" }, new Drum { n = "Tom", c = "#3cc46e" }, new Drum { n = "Činel", c = "#ffc21a" }, new Drum { n = "Triangl", c = "#a066ff" }, new Drum { n = "Tamburína", c = "#ff7eb6" } };

        sealed class Key { public int i; public double hit, x, y, w, h; public string c; public bool v; }
        List<Key> keys = new List<Key>(); int inst, song, pos; double pause; readonly Dictionary<int, int> lastKey = new Dictionary<int, int>();
        sealed class Btn { public double x, y, w, h; public int i; }
        List<Btn> tabs = new List<Btn>(); Btn prevB, nextB, listenB;
        int listenAt = -1; double listenT, songY, busX = -200, busHop, busGround; double[] hits = new double[8];

        bool Melodic => INSTS[inst].id != "drums";
        bool IsBusSong => Melodic && SONGS[song].name.Contains("Bus");

        void layout()
        {
            bool land = W > H;
            double ts = Math.min(66 * U, (W - 40) / INSTS.Length - 10);
            double ty = H - SAFE_B - ts / 2 - 12, gapT = 12, tw = INSTS.Length * ts + (INSTS.Length - 1) * gapT;
            tabs = INSTS.Select((q, i) => new Btn { i = i, x = W / 2 - tw / 2 + i * (ts + gapT) + ts / 2, y = ty, w = ts, h = ts }).ToList();
            bool narrow = W < 760; songY = narrow ? ty - ts / 2 - 44 : TOP - 34;
            double road = IsBusSong ? 78 : 0; busGround = (narrow ? songY - 30 : ty - ts / 2 - 14);
            double top = TOP + 34, bottom = ty - ts / 2 - 18 - (narrow ? 64 : 0) - road, left = 16, right = W - 16;
            double aw = right - left, ah = bottom - top;
            var id = INSTS[inst].id; int n = id == "drums" ? DRUMS.Length : 8;
            keys = new List<Key>();
            for (int i = 0; i < n; i++) keys.Add(new Key { i = i, c = id == "drums" ? DRUMS[i].c : COLS[i] });
            if (id == "xylo")
            {
                double gap = 10;
                if (!land) { double h = (ah - gap * 7) / 8; for (int i = 0; i < 8; i++) { var k = keys[i]; double w = aw * (1 - i * 0.05); k.x = (W - w) / 2; k.y = top + i * (h + gap); k.w = w; k.h = h; } }
                else { double w = (aw - gap * 7) / 8; for (int i = 0; i < 8; i++) { var k = keys[i]; double h = ah * (1 - i * 0.055); k.x = left + i * (w + gap); k.y = top + (ah - h) / 2; k.w = w; k.h = h; k.v = true; } }
            }
            else if (id == "piano" || id == "guitar")
            {
                double pad = id == "piano" ? 44 : 14, kw = Math.min(aw / 8, id == "piano" ? 110 : 90), x0 = W / 2 - kw * 4, kh = Math.min(ah - pad - 16, kw * (id == "piano" ? 4.2 : 6));
                for (int i = 0; i < 8; i++) { var k = keys[i]; k.x = x0 + i * kw; k.y = top + pad + (ah - pad - 16 - kh) / 2; k.w = kw; k.h = kh; k.v = true; }
            }
            else if (id == "bells")
            {
                int cols = land ? 8 : 4, rows = 8 / cols; double cw = aw / cols, ch = Math.min(ah / rows, cw * 1.5);
                double oy = top + (ah - ch * rows) / 2;
                for (int i = 0; i < 8; i++) { var k = keys[i]; k.x = left + (i % cols) * cw; k.y = oy + (i / cols) * ch; k.w = cw; k.h = ch; }
            }
            else
            {
                int cols = land ? 3 : 2, rows = (n + cols - 1) / cols; double cs = Math.min(aw / cols, ah / rows);
                double ox = W / 2 - cs * cols / 2, oy = top + (ah - cs * rows) / 2;
                for (int i = 0; i < n; i++) { var k = keys[i]; k.x = ox + (i % cols) * cs; k.y = oy + (i / cols) * cs; k.w = cs; k.h = cs; }
            }
            double sy = songY + 4, bw = 40;
            prevB = new Btn { x = W / 2 - 150, y = sy, w = bw, h = bw }; nextB = new Btn { x = W / 2 + 150, y = sy, w = bw, h = bw };
            listenB = new Btn { x = W / 2 + 210, y = sy, w = 48, h = 40 };
            if (narrow) { prevB.x = 36; nextB.x = W - 90; listenB.x = W - 36; }
        }
        static bool inBtn(Btn b, double x, double y) => b != null && Math.abs(x - b.x) < b.w / 2 + 6 && Math.abs(y - b.y) < b.h / 2 + 6;
        int keyAt(double x, double y) => keys.FindIndex(k => x >= k.x && x <= k.x + k.w && y >= k.y && y <= k.y + k.h);

        // ---------- sound ----------
        void sound(int i, double pan)
        {
            double f = NOTES[System.Math.Min(7, i)];
            switch (INSTS[inst].id)
            {
                case "xylo": mallet(f); break;
                case "piano": tone(f, 1.8, "piano", 0.3, 0, 0, pan); break;
                case "bells": tone(f * 2, 2.2, "bell", 0.2, 0, 0, pan); tone(f * 4, 0.8, "bell", 0.03, 0, 0.01, -pan); break;
                case "guitar": tone(f, 1.6, "pluck", 0.28, 0, 0, pan); tone(f * 2, 1.0, "pluck", 0.06, 0, 0.004, pan); break;
                case "drums": drum(i); break;
            }
        }
        static void drum(int i)
        {
            switch (i)
            {
                case 0: tone(150, 0.45, "sine", 0.6, 42); noise(0.04, 0.2, 2500); break;                       // bass drum
                case 1: noise(0.25, 0.35, 1900); tone(200, 0.14, "triangle", 0.22, 150); break;                // snare
                case 2: tone(240, 0.4, "sine", 0.4, 160); noise(0.05, 0.08, 1200); break;                      // tom
                case 3: noise(1.4, 0.16, 7500); noise(0.9, 0.1, 5200); noise(0.05, 0.2, 3000); break;         // cymbal
                case 4: tone(2650, 1.6, "bell", 0.09, 0, 0, 0.3); tone(3710, 1.2, "bell", 0.04, 0, 0, -0.3); break; // triangle
                case 5: for (int k = 0; k < 3; k++) noise(0.12, 0.12, 6500, k * 0.035); tone(180, 0.08, "triangle", 0.1, 140); break; // tambourine
            }
        }

        void play(int i)
        {
            var k = keys[i]; k.hit = 1; sound(i, (k.x + k.w / 2) / W * 1.2 - 0.6); busHop = 1;
            if (!Melodic) { burst(k.x + k.w / 2, k.y + k.h / 2, k.c, 10, 200); return; }
            noteFloat(k.x + k.w * rand(0.3, 0.7), k.y + k.h * 0.3, k.c);
            if (listenAt >= 0) return;
            var sg = SONGS[song];
            if (pause <= 0 && i == sg.notes[pos])
            {
                pos++;
                if (pos >= sg.notes.Length)
                {
                    pause = 2.6;
                    setTimeout(() => { fanfare(); reward(); say("Hurá! " + sg.name + "!", true); for (int q = 0; q < 4; q++) burst(rand(0, W), rand(H * 0.2, H * 0.7), pick(COLS), 16, 320); }, 450);
                    setTimeout(() => { song = (song + 1) % SONGS.Length; pos = 0; layout(); say("Teď zahrajeme " + SONGS[song].name + ".", true); }, 2600);
                }
            }
        }
        void changeSong(int d)
        {
            song = (song + d + SONGS.Length) % SONGS.Length; pos = 0; listenAt = -1; pause = 0; layout();
            tone(660, 0.15, "marimba", 0.15, 0, 0); say(SONGS[song].name, true);
        }

        public override void enter(bool demo) { inst = 0; song = 0; pos = 0; pause = 0; listenAt = -1; lastKey.Clear(); layout(); setTimeout(() => { if (current == this) say("Ťukej na hvězdičku a zahraj písničku!", true); }, 500); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            pause = Math.max(0, pause - dt); busHop = Math.max(0, busHop - dt * 4);
            if (IsBusSong) { busX += dt * 70; if (busX > W + 160) busX = -160; }
            foreach (var k in keys) k.hit = Math.max(0, k.hit - dt * (INSTS[inst].id == "bells" || INSTS[inst].id == "guitar" ? 1.4 : 3));
            if (listenAt >= 0 && Melodic)
            {
                listenT -= dt;
                if (listenT <= 0)
                {
                    var sg = SONGS[song];
                    if (listenAt >= sg.notes.Length) { listenAt = -1; say("Teď ty! Ťukej na hvězdičku.", true); return; }
                    int i = sg.notes[listenAt]; play(i);
                    listenT = 0.34 * sg.len[listenAt]; listenAt++;
                }
            }
        }

        // ---------- drawing ----------
        public override void draw()
        {
            var g = ctx.createLinearGradient(0, 0, 0, H); g.addColorStop(0, "#fff3dc"); g.addColorStop(1, "#ffe1ec");
            ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
            ctx.fillStyle = "rgba(255,255,255,.5)";
            for (int i = 0; i < 18; i++) { double x = (i * 173 + 40) % W, y = (i * 113 + 60) % H; ctx.font = $"800 {18 + (i % 3) * 8}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(i % 2 == 0 ? "♪" : "♫", x, y); }
            var id = INSTS[inst].id;
            if (Melodic) songBar();
            else { ctx.font = "800 22px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = INK; ctx.fillText("Bubny", W / 2, songY); }
            int next = !Melodic || pause > 0 || listenAt >= 0 ? -1 : SONGS[song].notes[System.Math.Min(pos, SONGS[song].notes.Length - 1)];
            if (id == "xylo") drawXylo(next);
            else if (id == "piano") drawPiano(next);
            else if (id == "bells") drawBells(next);
            else if (id == "guitar") drawGuitar(next);
            else drawDrums();
            if (IsBusSong) schoolBus(busX, busGround, 0.78);
            foreach (var tb in tabs)
            {
                bool on = tb.i == inst; double y = tb.y - (on ? 4 : 0), r = tb.w * 0.3;
                ctx.fillStyle = "rgba(43,35,64,.14)"; rrect(ctx, tb.x - tb.w / 2, y - tb.h / 2 + 6, tb.w, tb.h, r); ctx.fill();
                ctx.fillStyle = on ? "#ffd36b" : "#ffffff"; rrect(ctx, tb.x - tb.w / 2, y - tb.h / 2, tb.w, tb.h, r); ctx.fill();
                if (on) { ctx.lineWidth = 3; ctx.strokeStyle = "#f5a93a"; rrect(ctx, tb.x - tb.w / 2, y - tb.h / 2, tb.w, tb.h, r); ctx.stroke(); }
                icon(INSTS[tb.i].id, tb.x, y, tb.w * 0.72);
            }
        }

        void songBar()
        {
            var sg = SONGS[song];
            ctx.font = "800 22px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = INK;
            bool narrow = W < 760; double maxW = narrow ? W - 190 : 245, fs = 22;
            while (fs > 12) { ctx.font = $"800 {fs}px \"Baloo 2\""; if (ctx.measureText("♪ " + sg.name).width <= maxW) break; fs--; }
            ctx.fillText("♪ " + sg.name, narrow ? (W - 54) / 2 : W / 2, songY);
            double pw = Math.min(W - 180, 200), px = (narrow ? (W - 54) / 2 : W / 2) - pw / 2;
            ctx.fillStyle = "rgba(43,35,64,.1)"; rrect(ctx, px, songY + 20, pw, 8, 4); ctx.fill();
            ctx.fillStyle = "#3cc46e"; rrect(ctx, px, songY + 20, Math.max(8, pw * pos / sg.notes.Length), 8, 4); ctx.fill();
            foreach (var (b, left) in new[] { (prevB, true), (nextB, false) })
            {
                ctx.fillStyle = "rgba(43,35,64,.12)"; ctx.beginPath(); ctx.arc(b.x, b.y + 3, b.w / 2, 0, TAU); ctx.fill();
                ctx.fillStyle = "#ffffff"; ctx.beginPath(); ctx.arc(b.x, b.y, b.w / 2, 0, TAU); ctx.fill();
                ctx.fillStyle = INK; ctx.beginPath(); double d = left ? -1 : 1;
                ctx.moveTo(b.x + d * 7, b.y); ctx.lineTo(b.x - d * 5, b.y - 9); ctx.lineTo(b.x - d * 5, b.y + 9); ctx.closePath(); ctx.fill();
            }
            var lb = listenB; bool on = listenAt >= 0;
            ctx.fillStyle = on ? "#2b9a5a" : "#d9467a"; rrect(ctx, lb.x - lb.w / 2, lb.y - lb.h / 2 + 4, lb.w, lb.h, lb.h / 2); ctx.fill();
            ctx.fillStyle = on ? "#3cc46e" : "#ff7eb6"; rrect(ctx, lb.x - lb.w / 2, lb.y - lb.h / 2, lb.w, lb.h, lb.h / 2); ctx.fill();
            ctx.fillStyle = "#fff";
            if (on) { ctx.fillRect(lb.x - 7, lb.y - 8, 5, 16); ctx.fillRect(lb.x + 2, lb.y - 8, 5, 16); }
            else { ctx.beginPath(); ctx.moveTo(lb.x - 5, lb.y - 9); ctx.lineTo(lb.x + 9, lb.y); ctx.lineTo(lb.x - 5, lb.y + 9); ctx.closePath(); ctx.fill(); }
        }

        static void glow(double x, double y, double w, double h, double r)
        {
            ctx.globalAlpha = 0.45 + 0.35 * Math.sin(t * 6);
            ctx.fillStyle = "#ffffff"; rrect(ctx, x - 7, y - 7, w + 14, h + 14, r + 7); ctx.fill();
            ctx.globalAlpha = 1;
        }
        static void star(double x, double y, double s, string col = "#ffffff")
        {
            starPath(x, y, s * (1 + 0.12 * Math.sin(t * 6))); ctx.fillStyle = col; ctx.fill();
        }

        void drawXylo(int next)
        {
            for (int i = 0; i < keys.Count; i++)
            {
                var b = keys[i];
                double off = Math.sin(b.hit * Math.PI * 4) * b.hit * 5;
                double x = b.x + (b.v ? 0 : off), y = b.y + (b.v ? off : 0), r = Math.min(b.w, b.h) * 0.35;
                if (i == next) glow(x, y, b.w, b.h, r);
                ctx.fillStyle = "rgba(43,35,64,.16)"; rrect(ctx, x, y + 6, b.w, b.h, r); ctx.fill();
                ctx.fillStyle = b.c; rrect(ctx, x, y, b.w, b.h, r); ctx.fill();
                if (b.hit > 0) { ctx.fillStyle = $"rgba(255,255,255,{b.hit * 0.45})"; rrect(ctx, x, y, b.w, b.h, r); ctx.fill(); }
                ctx.fillStyle = "rgba(255,255,255,.35)";
                if (b.v) rrect(ctx, x + b.w * 0.18, y + 10, b.w * 0.2, b.h - 20, b.w * 0.1); else rrect(ctx, x + 14, y + b.h * 0.18, b.w - 28, b.h * 0.2, b.h * 0.1);
                ctx.fill();
                ctx.fillStyle = "#d9dde6"; double nr = Math.max(4, Math.min(b.w, b.h) * 0.09);
                foreach (var k in new[] { 0.1, 0.9 }) { ctx.beginPath(); ctx.arc(b.v ? x + b.w / 2 : x + b.w * k, b.v ? y + b.h * k : y + b.h / 2, nr, 0, TAU); ctx.fill(); }
                if (i == next) star(x + b.w / 2, y + b.h / 2, Math.min(b.w, b.h) * 0.32);
            }
        }

        void drawPiano(int next)
        {
            if (keys.Count == 0) return;
            double x0 = keys[0].x, y0 = keys[0].y, kw = keys[0].w, kh = keys[0].h, tw = kw * 8;
            // cabinet
            ctx.fillStyle = "rgba(43,35,64,.15)"; rrect(ctx, x0 - 18, y0 - 46, tw + 36, kh + 70, 26); ctx.fill();
            ctx.fillStyle = "#e0566b"; rrect(ctx, x0 - 18, y0 - 52, tw + 36, kh + 70, 26); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.3)"; rrect(ctx, x0, y0 - 42, tw, 10, 5); ctx.fill();
            for (int i = 0; i < 8; i++)
            {
                var k = keys[i]; double press = k.hit * 5;
                ctx.fillStyle = "#cfd3de"; rrect(ctx, k.x + 2, k.y + 6, k.w - 4, k.h, 12); ctx.fill();
                ctx.fillStyle = k.hit > 0 ? mixWhite(k.c, 1 - k.hit * 0.6) : "#ffffff"; rrect(ctx, k.x + 2, k.y + press, k.w - 4, k.h - press, 12); ctx.fill();
                ctx.fillStyle = k.c; rrect(ctx, k.x + k.w * 0.2, k.y + k.h - k.w * 0.75, k.w * 0.6, k.w * 0.5, k.w * 0.25); ctx.fill();
                ctx.font = $"800 {Math.round(k.w * 0.3)}px \"Baloo 2\""; ctx.fillStyle = "#fff"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                ctx.fillText(NAMES[i], k.x + k.w / 2, k.y + k.h - k.w * 0.5);
                if (i == next) star(k.x + k.w / 2, k.y + k.h * 0.62, k.w * 0.28, "#ffc21a");
            }
            foreach (int i in new[] { 0, 1, 3, 4, 5 })
            {
                double bx = x0 + (i + 1) * kw - kw * 0.3;
                ctx.fillStyle = "#2b2340"; rrect(ctx, bx, y0, kw * 0.6, kh * 0.55, 8); ctx.fill();
                ctx.fillStyle = "rgba(255,255,255,.18)"; rrect(ctx, bx + kw * 0.12, y0 + 6, kw * 0.12, kh * 0.4, 4); ctx.fill();
            }
        }
        static string mixWhite(string c, double k) { var a = Css.Parse(c); var m = UnityEngine.Color.Lerp(a, UnityEngine.Color.white, (float)k); return $"rgb({(int)(m.r * 255)},{(int)(m.g * 255)},{(int)(m.b * 255)})"; }

        static void bellPath(double cx, double top, double w, double h)
        {
            double by = top + h * 0.82;
            ctx.beginPath();
            ctx.moveTo(cx - w * 0.5, by);
            ctx.bezierCurveTo(cx - w * 0.38, by - h * 0.15, cx - w * 0.36, top, cx, top);
            ctx.bezierCurveTo(cx + w * 0.36, top, cx + w * 0.38, by - h * 0.15, cx + w * 0.5, by);
            ctx.quadraticCurveTo(cx, by + h * 0.12, cx - w * 0.5, by);
            ctx.closePath();
        }
        void drawBells(int next)
        {
            var rows = keys.GroupBy(k => k.y);
            foreach (var row in rows)
            {
                var f = row.First(); var l = row.Last();
                double ry = f.y + f.h * 0.1;
                ctx.fillStyle = "#b07a45"; rrect(ctx, f.x + 6, ry - 7, l.x + l.w - f.x - 12, 14, 7); ctx.fill();
                ctx.fillStyle = "rgba(255,255,255,.3)"; rrect(ctx, f.x + 12, ry - 5, l.x + l.w - f.x - 24, 4, 2); ctx.fill();
            }
            for (int i = 0; i < keys.Count; i++)
            {
                var k = keys[i]; double cx = k.x + k.w / 2, top = k.y + k.h * 0.1, bw = Math.min(k.w * 0.8, k.h * 0.6), bh = bw * 1.05;
                double ang = Math.sin(k.hit * 14) * k.hit * 0.35;
                ctx.save(); ctx.translate(cx, top); ctx.rotate(ang); ctx.translate(-cx, -top);
                ctx.strokeStyle = "#8a5a35"; ctx.lineWidth = 3; ctx.beginPath(); ctx.moveTo(cx, top); ctx.lineTo(cx, top + bh * 0.25); ctx.stroke();
                double bt = top + bh * 0.22;
                if (i == next) { ctx.globalAlpha = 0.45 + 0.35 * Math.sin(t * 6); ctx.fillStyle = "#fff"; ctx.beginPath(); ctx.arc(cx, bt + bh * 0.45, bw * 0.75, 0, TAU); ctx.fill(); ctx.globalAlpha = 1; }
                ctx.beginPath(); ctx.arc(cx, bt + bh * 0.82, bw * 0.12, 0, TAU); ctx.fillStyle = "#8a5a35"; ctx.fill();
                bellPath(cx, bt, bw, bh); ctx.fillStyle = k.c; ctx.fill();
                ctx.save(); ctx.clip();
                bellPath(cx + bw * 0.22, bt + bh * 0.1, bw, bh); ctx.fillStyle = "rgba(43,35,64,.08)"; ctx.fill();
                ctx.beginPath(); ctx.ellipse(cx - bw * 0.18, bt + bh * 0.35, bw * 0.07, bh * 0.2, 0.2, 0, TAU); ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.fill();
                ctx.restore();
                bellPath(cx, bt, bw, bh); ctx.lineWidth = 3; ctx.strokeStyle = "rgba(43,35,64,.35)"; ctx.stroke();
                ctx.beginPath(); ctx.arc(cx, bt - 2, bw * 0.08, 0, TAU); ctx.fillStyle = "#ffc21a"; ctx.fill();
                if (i == next) star(cx, bt + bh * 0.5, bw * 0.2);
                ctx.restore();
                if (k.hit > 0.5) { ctx.strokeStyle = $"rgba(255,255,255,{(k.hit - 0.5) * 1.6})"; ctx.lineWidth = 3; for (int s = -1; s <= 1; s += 2) { ctx.beginPath(); ctx.arc(cx, bt + bh * 0.5, bw * (0.7 + (1 - k.hit) * 0.6), s < 0 ? Math.PI * 0.8 : -Math.PI * 0.2, s < 0 ? Math.PI * 1.2 : Math.PI * 0.2); ctx.stroke(); } }
            }
        }

        void drawGuitar(int next)
        {
            if (keys.Count == 0) return;
            double x0 = keys[0].x, y0 = keys[0].y, kw = keys[0].w, kh = keys[0].h, tw = kw * 8;
            ctx.fillStyle = "rgba(43,35,64,.15)"; rrect(ctx, x0 - 14, y0 - 16, tw + 28, kh + 40, 30); ctx.fill();
            var g = ctx.createLinearGradient(x0, 0, x0 + tw, 0); g.addColorStop(0, "#e89a52"); g.addColorStop(0.5, "#f5b56c"); g.addColorStop(1, "#e89a52");
            ctx.fillStyle = g; rrect(ctx, x0 - 14, y0 - 22, tw + 28, kh + 40, 30); ctx.fill();
            ctx.fillStyle = "#8a5a35"; ctx.beginPath(); ctx.ellipse(x0 + tw / 2, y0 + kh * 0.55, tw * 0.22, Math.min(tw * 0.22, kh * 0.2), 0, 0, TAU); ctx.fill();
            ctx.fillStyle = "#6e4429"; rrect(ctx, x0 - 4, y0 - 12, tw + 8, 14, 6); ctx.fill(); rrect(ctx, x0 - 4, y0 + kh - 6, tw + 8, 14, 6); ctx.fill();
            for (int i = 0; i < 8; i++)
            {
                var k = keys[i]; double cx = k.x + k.w / 2, sw = 7 - i * 0.6;
                if (i == next) { ctx.globalAlpha = 0.35 + 0.3 * Math.sin(t * 6); ctx.fillStyle = "#fff"; rrect(ctx, k.x + 4, k.y, k.w - 8, k.h, 12); ctx.fill(); ctx.globalAlpha = 1; }
                ctx.strokeStyle = k.c; ctx.lineWidth = sw; ctx.lineCap = "round"; ctx.beginPath(); ctx.moveTo(cx, k.y);
                double amp = k.hit * k.w * 0.22;
                for (int s = 1; s <= 24; s++) { double v = s / 24.0; ctx.lineTo(cx + Math.sin(v * Math.PI) * Math.sin(t * 60 + i) * amp, k.y + v * k.h); }
                ctx.stroke();
                ctx.strokeStyle = "rgba(255,255,255,.45)"; ctx.lineWidth = sw * 0.3; ctx.beginPath(); ctx.moveTo(cx - sw * 0.2, k.y + 4); ctx.lineTo(cx - sw * 0.2, k.y + k.h - 4); ctx.stroke();
                ctx.beginPath(); ctx.arc(cx, k.y - 5, 9, 0, TAU); ctx.fillStyle = k.c; ctx.fill(); ctx.lineWidth = 2; ctx.strokeStyle = "rgba(43,35,64,.3)"; ctx.stroke();
                if (i == next) star(cx, k.y + k.h * 0.3, k.w * 0.25, "#ffc21a");
            }
        }

        void drawDrums()
        {
            for (int i = 0; i < keys.Count; i++)
            {
                var k = keys[i]; double cx = k.x + k.w / 2, cy = k.y + k.h / 2, R = k.w * 0.4 * (1 - k.hit * 0.06);
                ctx.fillStyle = "rgba(43,35,64,.15)"; ctx.beginPath(); ctx.ellipse(cx, cy + R * 0.18, R, R * 0.92, 0, 0, TAU); ctx.fill();
                if (i == 3)
                {
                    // cymbal: golden disc with rings
                    var g = ctx.createRadialGradient(cx - R * 0.3, cy - R * 0.3, R * 0.1, cx, cy, R); g.addColorStop(0, "#fff1a8"); g.addColorStop(1, "#e7a920");
                    ctx.fillStyle = g; ctx.beginPath(); ctx.arc(cx, cy, R, 0, TAU); ctx.fill();
                    ctx.strokeStyle = "rgba(160,100,0,.35)"; ctx.lineWidth = 2; for (double rr = 0.3; rr < 1; rr += 0.2) { ctx.beginPath(); ctx.arc(cx, cy, R * rr, 0, TAU); ctx.stroke(); }
                    ctx.fillStyle = "#b87d10"; ctx.beginPath(); ctx.arc(cx, cy, R * 0.12, 0, TAU); ctx.fill();
                }
                else if (i == 4)
                {
                    // triangle on a soft disc
                    ctx.fillStyle = "#efe6ff"; ctx.beginPath(); ctx.arc(cx, cy, R, 0, TAU); ctx.fill();
                    ctx.strokeStyle = "#b9c0d0"; ctx.lineWidth = R * 0.12; ctx.lineJoin = "round";
                    ctx.save(); ctx.translate(cx, cy); ctx.rotate(Math.sin(k.hit * 20) * k.hit * 0.1);
                    ctx.beginPath(); ctx.moveTo(-R * 0.55, R * 0.5); ctx.lineTo(0, -R * 0.6); ctx.lineTo(R * 0.55, R * 0.5); ctx.lineTo(-R * 0.3, R * 0.5); ctx.stroke();
                    ctx.strokeStyle = "#ffffff"; ctx.lineWidth = R * 0.04; ctx.beginPath(); ctx.moveTo(-R * 0.5, R * 0.42); ctx.lineTo(-R * 0.03, -R * 0.5); ctx.stroke();
                    ctx.restore();
                    ctx.strokeStyle = k.c; ctx.lineWidth = 4; ctx.beginPath(); ctx.arc(cx, cy, R, 0, TAU); ctx.stroke();
                }
                else
                {
                    // drum seen from above: colored shell, cream skin, tension lugs; tambourine gets jingles
                    ctx.fillStyle = k.c; ctx.beginPath(); ctx.arc(cx, cy, R, 0, TAU); ctx.fill();
                    var g = ctx.createRadialGradient(cx - R * 0.25, cy - R * 0.3, R * 0.1, cx, cy, R * 0.82); g.addColorStop(0, "#fffdf5"); g.addColorStop(1, "#f1e4c8");
                    ctx.fillStyle = g; ctx.beginPath(); ctx.arc(cx, cy, R * 0.8, 0, TAU); ctx.fill();
                    int lugs = i == 5 ? 8 : 6;
                    for (int q = 0; q < lugs; q++)
                    {
                        double a = q * TAU / lugs + 0.3, lx = cx + Math.cos(a) * R * 0.9, ly = cy + Math.sin(a) * R * 0.9;
                        ctx.beginPath(); ctx.arc(lx, ly, R * (i == 5 ? 0.09 : 0.06), 0, TAU); ctx.fillStyle = i == 5 ? "#ffd84d" : "#e8ecf4"; ctx.fill();
                    }
                    ctx.fillStyle = "rgba(255,255,255,.6)"; ctx.beginPath(); ctx.ellipse(cx - R * 0.3, cy - R * 0.35, R * 0.18, R * 0.08, -0.6, 0, TAU); ctx.fill();
                }
                if (k.hit > 0) { ctx.strokeStyle = $"rgba(255,255,255,{k.hit * 0.8})"; ctx.lineWidth = 5; ctx.beginPath(); ctx.arc(cx, cy, R * (1 + (1 - k.hit) * 0.4), 0, TAU); ctx.stroke(); }
                ctx.font = $"800 {Math.round(Math.max(13, k.w * 0.075))}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                ctx.fillText(DRUMS[i].n, cx, k.y + k.h - Math.max(10, k.w * 0.04));
            }
        }

        /// <summary>A yellow school bus driving along the bottom (shown for "The Wheels on the Bus"); it hops on every note.</summary>
        void schoolBus(double x, double ground, double sc)
        {
            ctx.fillStyle = "rgba(43,35,64,.12)"; ctx.fillRect(0, ground, W, 4);
            ctx.fillStyle = "rgba(255,255,255,.7)"; for (double dx = 0; dx < W; dx += 60) ctx.fillRect(dx, ground + 8, 30, 3);
            double hop = Math.sin(busHop * Math.PI) * 10 + Math.abs(Math.sin(t * 9)) * 1.5;
            ctx.save(); ctx.translate(x, ground - hop); ctx.scale(sc, sc);
            ctx.fillStyle = "rgba(43,35,64,.15)"; ctx.beginPath(); ctx.ellipse(0, hop / sc + 2, 80, 6, 0, 0, TAU); ctx.fill();
            // body: long yellow box with a short rounded hood at the front (right)
            ctx.fillStyle = "#e3a500"; rrect(ctx, -82, -68, 150, 56, 12); ctx.fill(); rrect(ctx, 50, -46, 34, 34, 10); ctx.fill();
            ctx.fillStyle = "#ffc21a"; rrect(ctx, -82, -72, 150, 56, 12); ctx.fill(); rrect(ctx, 50, -50, 34, 34, 10); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.45)"; rrect(ctx, -74, -69, 130, 5, 2.5); ctx.fill();
            // windows and door
            ctx.fillStyle = "#bfe6ff";
            for (int i = 0; i < 4; i++) { rrect(ctx, -74 + i * 27, -64, 21, 18, 4); ctx.fill(); }
            rrect(ctx, 36, -64, 22, 30, 4); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.7)"; for (int i = 0; i < 4; i++) { ctx.fillRect(-71 + i * 27, -61, 4, 12); }
            ctx.strokeStyle = "#e3a500"; ctx.lineWidth = 2; ctx.beginPath(); ctx.moveTo(47, -64); ctx.lineTo(47, -34); ctx.stroke();
            // little passengers in the windows
            var faces = new[] { "#ffd5b0", "#c98a5b", "#ffe0c4", "#8a5a35" };
            for (int i = 0; i < 4; i++) { double bob = Math.sin(t * 6 + i) * 1.5; ctx.fillStyle = faces[i]; ctx.beginPath(); ctx.arc(-63.5 + i * 27, -50 + bob, 6, Math.PI, 0); ctx.fill(); }
            // black stripes and bumpers
            ctx.fillStyle = "#2b2340"; ctx.fillRect(-82, -40, 132, 3); ctx.fillRect(-82, -32, 132, 3);
            rrect(ctx, -86, -20, 10, 8, 3); ctx.fill(); rrect(ctx, 78, -20, 10, 8, 3); ctx.fill();
            ctx.font = "800 8px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText("SCHOOL BUS", -20, -22);
            // lights
            ctx.fillStyle = "#fff6c2"; ctx.beginPath(); ctx.arc(80, -38, 5, 0, TAU); ctx.fill();
            ctx.fillStyle = "#ff5a4e"; ctx.beginPath(); ctx.arc(-78, -60, 3.5, 0, TAU); ctx.fill();
            // stop sign arm
            ctx.fillStyle = "#ff5a4e"; ctx.beginPath(); ctx.arc(-88, -48, 6, 0, TAU); ctx.fill();
            // wheels go round and round
            foreach (double wx in new[] { -52.0, 50.0 })
            {
                ctx.fillStyle = "#2b2340"; ctx.beginPath(); ctx.arc(wx, -12, 14, 0, TAU); ctx.fill();
                ctx.fillStyle = "#c9cfdb"; ctx.beginPath(); ctx.arc(wx, -12, 6.5, 0, TAU); ctx.fill();
                ctx.strokeStyle = "#8a90a0"; ctx.lineWidth = 2; double a = busX / 14;
                for (int s2 = 0; s2 < 3; s2++) { double aa = a + s2 * TAU / 3; ctx.beginPath(); ctx.moveTo(wx, -12); ctx.lineTo(wx + Math.cos(aa) * 6, -12 + Math.sin(aa) * 6); ctx.stroke(); }
            }
            ctx.restore();
        }

        /// <summary>Small instrument pictures for the bottom buttons.</summary>
        static void icon(string id, double x, double y, double s)
        {
            ctx.save(); ctx.translate(x, y); double u = s / 40;
            ctx.scale(u, u); ctx.lineJoin = "round"; ctx.lineCap = "round";
            switch (id)
            {
                case "xylo":
                    for (int i = 0; i < 4; i++) { ctx.fillStyle = COLS[i * 2]; rrect(ctx, -17 + i * 9, -14 + i * 2, 7, 28 - i * 4, 3); ctx.fill(); }
                    ctx.strokeStyle = "#8a5a35"; ctx.lineWidth = 3; ctx.beginPath(); ctx.moveTo(8, -18); ctx.lineTo(18, -8); ctx.stroke();
                    ctx.fillStyle = "#ff5a4e"; ctx.beginPath(); ctx.arc(7, -19, 4, 0, TAU); ctx.fill();
                    break;
                case "piano":
                    ctx.fillStyle = "#e0566b"; rrect(ctx, -19, -14, 38, 28, 6); ctx.fill();
                    ctx.fillStyle = "#fff"; for (int i = 0; i < 5; i++) { rrect(ctx, -15 + i * 6.2, -6, 5.4, 17, 2); ctx.fill(); }
                    ctx.fillStyle = INK; foreach (int i in new[] { 0, 1, 3 }) { ctx.fillRect(-11 + i * 6.2, -6, 3.4, 9); }
                    break;
                case "bells":
                    bellPath(0, -14, 26, 28); ctx.fillStyle = "#ffc21a"; ctx.fill();
                    ctx.beginPath(); ctx.ellipse(-5, -4, 2.5, 6, 0.2, 0, TAU); ctx.fillStyle = "rgba(255,255,255,.6)"; ctx.fill();
                    ctx.beginPath(); ctx.arc(0, 12, 3.5, 0, TAU); ctx.fillStyle = "#8a5a35"; ctx.fill();
                    break;
                case "guitar":
                    ctx.save(); ctx.rotate(-0.6);
                    ctx.fillStyle = "#8a5a35"; rrect(ctx, -3, -24, 6, 22, 2); ctx.fill();
                    ctx.fillStyle = "#f5a93a"; ctx.beginPath(); ctx.arc(0, 4, 9, 0, TAU); ctx.arc(0, 14, 11, 0, TAU); ctx.fill();
                    ctx.fillStyle = "#6e4429"; ctx.beginPath(); ctx.arc(0, 7, 3.5, 0, TAU); ctx.fill();
                    ctx.restore();
                    break;
                case "drums":
                    ctx.fillStyle = "#ff5a4e"; rrect(ctx, -16, -4, 32, 18, 5); ctx.fill();
                    ctx.fillStyle = "#fff6e0"; ctx.beginPath(); ctx.ellipse(0, -4, 16, 6, 0, 0, TAU); ctx.fill();
                    ctx.strokeStyle = "#fff"; ctx.lineWidth = 2; for (int i = -1; i <= 1; i++) { ctx.beginPath(); ctx.moveTo(i * 9, 1); ctx.lineTo(i * 9 + 4, 13); ctx.stroke(); }
                    ctx.strokeStyle = "#8a5a35"; ctx.lineWidth = 3; ctx.beginPath(); ctx.moveTo(-14, -22); ctx.lineTo(-3, -8); ctx.moveTo(14, -22); ctx.lineTo(3, -8); ctx.stroke();
                    break;
            }
            ctx.restore();
        }

        // ---------- input ----------
        public override void down(double x, double y, int id)
        {
            var tb = tabs.FirstOrDefault(q => Math.abs(x - q.x) < q.w / 2 + 4 && Math.abs(y - q.y) < q.h / 2 + 4);
            if (tb != null)
            {
                if (tb.i != inst) { inst = tb.i; listenAt = -1; layout(); buzz(10); say(INSTS[inst].n + "!", true); play(INSTS[inst].id == "drums" ? 0 : 4); }
                return;
            }
            if (Melodic)
            {
                if (inBtn(prevB, x, y)) { changeSong(-1); return; }
                if (inBtn(nextB, x, y)) { changeSong(1); return; }
                if (inBtn(listenB, x, y))
                {
                    if (listenAt >= 0) listenAt = -1;
                    else { listenAt = 0; listenT = 0.3; pos = 0; say("Poslouchej: " + SONGS[song].name, true); }
                    return;
                }
            }
            int i = keyAt(x, y); lastKey[id] = i;
            if (i >= 0) { play(i); buzz(10); }
        }
        public override void move(double x, double y, int id)
        {
            if (!lastKey.ContainsKey(id)) return;
            int i = keyAt(x, y);
            if (i >= 0 && i != lastKey[id]) play(i);
            lastKey[id] = i;
        }
        public override void up(int id) { lastKey.Remove(id); }
        public override void debug(string arg)
        {
            var a = arg.Split(':'); inst = System.Math.Max(0, Array.FindIndex(INSTS, q => q.id == a[0])); layout();
            if (a.Length > 1) { song = int.Parse(a[1]) % SONGS.Length; pos = 3; layout(); } busX = W * 0.22;
            foreach (var k in keys.Where((k, j) => j % 3 == 1)) k.hit = 0.8;
        }
    }
}
