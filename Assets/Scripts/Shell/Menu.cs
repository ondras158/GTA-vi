using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>The start menu (title, sticker album button, big picture tiles, note) and the sticker album, drawn on the canvas.</summary>
    public static class Menu
    {
        sealed class Tile { public string game, icon, label, bg, c; public double x, y, w, h; public int index; }
        static readonly Tile[] tiles = {
            T("drawlearn", "🖌️", "Kreslení", "#ff6fa8", "#ffffff"), T("paint", "🖍️", "Malování", "#ffb21f", "#ffffff"),
            T("build", "🏗️", "Stavba", "#ffc62e", "#ffffff"), T("phone", "📞", "Telefon", "#2fc9a5", "#ffffff"),
            T("cars", "🚗", "Autíčka", "#35b3ff", "#ffffff"), T("ride", "🏁", "Veselá jízda", "#8b6cf5", "#ffffff"),
            T("brandsSmall", "🚘", "Lehké značky", "#ff6b5c", "#ffffff"), T("animals", "🐮", "Zvířátka", "#5ccf3f", "#ffffff"),
            T("feed", "🥕", "Krmení", "#ffc62e", "#ffffff"), T("memory", "🃏", "Pexeso", "#ff6fa8", "#ffffff"),
            T("peek", "🌳", "Kuk!", "#35b3ff", "#ffffff"), T("bath", "🛁", "Koupání", "#2fc4d6", "#ffffff"),
            T("wash", "🧽", "Myčka", "#8b6cf5", "#ffffff"), T("snowman", "⛄", "Sněhulák", "#4f9ff2", "#ffffff"),
            T("cake", "🎂", "Dort", "#ffb21f", "#ffffff"), T("garden", "🌱", "Zahrádka", "#5cc8ff", "#ffffff"),
            T("dress", "👕", "Oblékání", "#8b6cf5", "#ffffff"), T("doctor", "🩺", "Doktor", "#2fc9a5", "#ffffff"),
            T("bubbles", "🫧", "Bublinky", "#ffc62e", "#ffffff"), T("colors", "🔴", "Barvičky", "#5ccf3f", "#ffffff"),
            T("xylo", "🎵", "Hudba", "#35b3ff", "#ffffff"), T("sortColors", "🧺", "Uklízení", "#ff6fa8", "#ffffff"),
            T("sortCats", "📦", "Třídění", "#2fc9a5", "#ffffff"), T("count", "🔢", "Počítání", "#ff9a3d", "#ffffff"),
            T("shadows", "👤", "Stíny", "#ffd23f", "#ffffff"), T("puzzle", "🧩", "Skládačka", "#5ccf3f", "#ffffff"),
            T("dots", "✏️", "Spoj tečky", "#a56cf5", "#ffffff"),
        };
        static Tile T(string g, string i, string l, string bg, string c) => new Tile { game = g, icon = i, label = l, bg = bg, c = c };

        static double scroll, scrollV, contentH, panelX, panelW;
        static bool large;
        static double mascotW, titleFs, albumFs, tileFs, iconS, noteFs, gap;
        static double langW, langH, helloY, albumY, albumW, albumH, tilesY, noteY, noteH;
        public static bool albumOpen;

        static (string w, bool b)[] NOTE => Words("Pro děti do 5 let. Nedá se prohrát. Za dokončené hry dítě sbírá nálepky. Domečkem vlevo nahoře se vrátíte do menu. Zvuk, hudba a nový papír fungují jen", false)
            .Concat(Words("po podržení.", true)).Concat(Words("Hudba: Kevin MacLeod, incompetech.com, CC BY 4.0", false)).ToArray();
        static IEnumerable<(string, bool)> Words(string s, bool b) => Lang.T(s).Split(' ').Select(w => (w, b));

        public static void OnShow() { Layout(); }

        public static void Layout()
        {
            if (W <= 0) return;
            large = W >= 760 && H >= 700;
            gap = large ? 22 : 18;
            panelW = Math.min(W - 32 - App.safeLeft - App.safeRight, large ? 1060 : 680);
            panelX = (W - panelW) / 2;
            mascotW = large ? 116 : Math.max(62, Math.min(W * 0.17, 90));
            titleFs = large ? 73.6 : Math.max(41.6, Math.min(W * 0.1, 57.6));
            albumFs = large ? 20.8 : 16.8;
            tileFs = large ? 22 : W >= 600 ? 17 : 19;
            
            noteFs = large ? 16.8 : 15.2;
            int cols = large ? 5 : W >= 600 ? 4 : 2;
            double tg = large ? 22 : 16, tw = (panelW - (cols - 1) * tg) / cols;
            iconS = tw * 0.74;
            double th = tw * 0.09 + iconS + tileFs * 1.75 + 10;
            double y = 20 + App.safeTop;
            // the language button sits in the top right corner; on narrow phones the title moves below it
            langH = large ? 42 : 36; langW = langH * 1.55;
            langRect = new R { x = W - App.safeRight - 14 - langW, y = App.safeTop + 12, w = langW, h = langH };
            ctx.font = $"800 {titleFs}px \"Baloo 2\"";
            double helloW = mascotW + 8 + ctx.measureText("Bublinky").width + titleFs * 0.24;
            if (W / 2 + helloW / 2 + 8 > langRect.x) y = Math.max(y, langRect.y + langH + 8);
            helloY = y; y += Math.max(mascotW, titleFs) + gap;
            albumH = albumFs * 1.4 + (large ? 24 : 20); albumY = y; y += albumH + 4 + gap;
            tilesY = y;
            for (int i = 0; i < tiles.Length; i++)
            {
                var tl = tiles[i]; tl.index = i;
                int r = i / cols, c = i % cols, last = tiles.Length % cols;
                tl.w = tw; tl.h = th; tl.x = panelX + (c + (last > 0 && i >= tiles.Length - last ? (cols - last) / 2.0 : 0)) * (tw + tg); tl.y = y + r * (th + tg);
            }
            int rows = (tiles.Length + cols - 1) / cols;
            y += rows * th + (rows - 1) * tg + 8 + gap;
            noteY = y;
            ctx.font = $"400 {noteFs}px Nunito";
            noteH = NoteLines(Math.min(panelW, noteFs * 25.5) - 28).Count * noteFs * 1.45 + 20;
            y += noteH + 20 + SAFE_B;
            contentH = y;
            if (contentH < H) { double off = (H - contentH) / 2; helloY += off; albumY += off; tilesY += off; noteY += off; foreach (var tl in tiles) tl.y += off; contentH = H; }
            scroll = Math.max(0, Math.min(scroll, contentH - H));
        }

        static List<List<(string w, bool b)>> NoteLines(double maxW)
        {
            var lines = new List<List<(string, bool)>>(); var line = new List<(string, bool)>(); double lw = 0;
            foreach (var wd in NOTE)
            {
                ctx.font = $"{(wd.b ? 800 : 400)} {noteFs}px Nunito";
                double w = ctx.measureText(wd.w + " ").width;
                if (lw + w > maxW && line.Count > 0) { lines.Add(line); line = new List<(string, bool)>(); lw = 0; }
                line.Add(wd); lw += w;
            }
            if (line.Count > 0) lines.Add(line);
            return lines;
        }

        // ---------- input ----------
        static int ptr = -1; static double downX, downY, lastY, lastMoveT; static bool dragging; static Tile pressed; static bool pressedLang, pressedAlbum, pressedClose; static int pressedSticker = -1;
        static readonly double[] stickerPop = new double[64];

        public static void Down(double x, double y, int id)
        {
            if (ptr != -1) return;
            ptr = id; downX = x; downY = y; lastY = y; dragging = false; scrollV = 0; lastMoveT = now();
            pressed = null; pressedAlbum = pressedClose = pressedLang = false; pressedSticker = -1;
            if (gateOpen) { gateKey = -1; for (int i = 0; i < gateRects.Length; i++) if (InRect(x, y, gateRects[i])) gateKey = i; return; }
            if (albumOpen)
            {
                if (InRect(x, y, closeRect)) pressedClose = true;
                else pressedSticker = StickerAt(x, y);
                return;
            }
            double cy = y + scroll;
            if (x >= albumRect.x && x <= albumRect.x + albumRect.w && cy >= albumRect.y && cy <= albumRect.y + albumRect.h) { pressedAlbum = true; return; }
            if (InRect(x, cy, langRect)) { pressedLang = true; langDownAt = now(); return; }
            pressed = tiles.FirstOrDefault(tl => x >= tl.x && x <= tl.x + tl.w && cy >= tl.y && cy <= tl.y + tl.h + 8);
        }

        public static void Move(double x, double y, int id)
        {
            if (id != ptr || gateOpen) return;
            if (!dragging && Math.hypot(x - downX, y - downY) > 10) { dragging = true; pressed = null; pressedAlbum = pressedClose = pressedLang = false; pressedSticker = -1; }
            if (dragging)
            {
                double dy = y - lastY, n = now();
                if (albumOpen) albumScroll = Math.max(0, Math.min(albumScroll - dy, albumMax));
                else scroll = Math.max(0, Math.min(scroll - dy, contentH - H));
                scrollV = -dy / Math.max(0.008, (n - lastMoveT) / 1000); lastMoveT = n;
            }
            lastY = y;
        }

        public static void Up(int id)
        {
            if (id != ptr) return;
            ptr = -1;
            if (gateOpen) { int k = gateKey; gateKey = -1; if (k >= 0) GateTap(k); return; }
            if (dragging) { if (now() - lastMoveT > 80) scrollV = 0; return; }
            scrollV = 0;
            if (albumOpen)
            {
                if (pressedClose) albumOpen = false;
                else if (pressedSticker >= 0)
                {
                    stickerPop[pressedSticker] = 0.5;
                    if (loadStickers().Contains(STICKERS[pressedSticker])) chime(); else tone(300, 0.1, "sine", 0.06);
                }
                else if (!InRect(downX, downY, albumPanel)) albumOpen = false;
                pressedSticker = -1; pressedClose = false;
                return;
            }
            if (pressedLang) { pressedLang = false; App.Toast("Podržte: jazyk"); return; }
            if (pressedAlbum) { pressedAlbum = false; albumOpen = true; albumScroll = 0; chime(); return; }
            if (pressed != null) { var g = pressed.game; pressed = null; startGame(g); }
        }

        public static void Wheel(double d)
        {
            if (gateOpen) return;
            if (albumOpen) albumScroll = Math.max(0, Math.min(albumScroll + d, albumMax));
            else scroll = Math.max(0, Math.min(scroll + d, contentH - H));
        }

        struct R { public double x, y, w, h; }
        static R langRect, albumRect, closeRect, albumPanel;
        static double albumScroll, albumMax;
        static bool InRect(double x, double y, R r) => x >= r.x && x <= r.x + r.w && y >= r.y && y <= r.y + r.h;

        // ---------- drawing ----------
        public static void Draw(double dt)
        {
            if (ptr == -1 && Math.abs(scrollV) > 1)
            {
                if (albumOpen) albumScroll = Math.max(0, Math.min(albumScroll + scrollV * dt, albumMax));
                else scroll = Math.max(0, Math.min(scroll + scrollV * dt, contentH - H));
                scrollV *= Math.pow(0.05, dt);
            }
            Backdrop();
            ctx.save(); ctx.translate(0, -scroll);
            DrawLang();
            DrawHello();
            DrawAlbumButton();
            if (iconAt != iconS * DPR) { foreach (var l in iconLayers.Values) l.Release(); iconLayers.Clear(); iconAt = iconS * DPR; }
            foreach (var tl in tiles) DrawTile(tl);
            DrawNote();
            ctx.restore();
            if (albumOpen) DrawAlbum(dt);
            if (gateOpen) DrawGate(dt);
        }

        static void DrawHello()
        {
            ctx.font = $"800 {titleFs}px \"Baloo 2\"";
            string title = "Bublinky";
            var cols = new[] { "#ff5a4e", "#ff9a1f", "#3cc46e", "#2f7df5", "#a05cf0", "#ff5fa2", "#ff8a1f", "#3cc46e" };
            double tw = ctx.measureText(title).width + titleFs * 0.05 * 8;
            double total = mascotW + 8 + tw, x0 = W / 2 - total / 2, rowH = Math.max(mascotW, titleFs);
            // mascot (the original SVG, 100 x 100)
            double bob = -5 * (0.5 - 0.5 * Math.cos(t / 2.6 * Math.PI * 2));
            ctx.save(); ctx.translate(x0, helloY + (rowH - mascotW) / 2 + bob); ctx.scale(mascotW / 100, mascotW / 100);
            DrawMascot();
            ctx.restore();
            double x = x0 + mascotW + 8, by = helloY + rowH / 2 + titleFs * 0.33;
            ctx.textAlign = "left"; ctx.textBaseline = "alphabetic";
            var letters = new List<(string ch, double x, double y, string c)>();
            for (int i = 0; i < title.Length; i++)
            {
                string ch = title[i].ToString();
                double w = ctx.measureText(ch).width;
                letters.Add((ch, x, by + (i % 2 == 0 ? -1 : 1) * titleFs * 0.02, cols[i])); x += w + titleFs * 0.05;
            }
            // the fat outline takes hundreds of strokes, so the title is painted once
            cachedLayer("menutitle", titleFs + "|" + helloY, () =>
            {
                ctx.font = $"800 {titleFs}px \"Baloo 2\""; ctx.textAlign = "left"; ctx.textBaseline = "alphabetic"; ctx.lineJoin = "round"; ctx.lineWidth = titleFs * 0.26;
                ctx.strokeStyle = "#1c7fd6"; foreach (var l in letters) ctx.strokeText(l.ch, l.x, l.y + titleFs * 0.07); ctx.strokeStyle = "#ffffff"; foreach (var l in letters) ctx.strokeText(l.ch, l.x, l.y);
                ctx.lineWidth = titleFs * 0.05; foreach (var l in letters) { ctx.fillStyle = ctx.strokeStyle = l.c; ctx.strokeText(l.ch, l.x, l.y); ctx.fillText(l.ch, l.x, l.y); }
            });
        }

        // ---------- language switch, guarded for parents: hold the button, then solve a sum ----------
        const double HOLD = 800;
        static double langDownAt, gateShake;
        public static bool gateOpen;
        static int gateA, gateB, gateKey = -1; static string gateIn = "";
        static readonly R[] gateRects = new R[13]; // 0-9 digits, 10 delete, 11 OK, 12 cancel

        static void DrawLang()
        {
            double k = pressedLang ? Math.min(1, (now() - langDownAt) / HOLD) : 0;
            var q = langRect; double r = q.h / 2, push = pressedLang ? 2 : 0;
            rrect(ctx, q.x, q.y + 3, q.w, q.h, r); ctx.fillStyle = "#7fb1e8"; ctx.fill();
            rrect(ctx, q.x, q.y + push, q.w, q.h, r); ctx.fillStyle = "#dff0ff"; ctx.fill();
            if (k > 0) { ctx.save(); rrect(ctx, q.x, q.y + push, q.w, q.h, r); ctx.clip(); ctx.fillStyle = "#8fd99f"; ctx.fillRect(q.x, q.y + push, q.w * k, q.h); ctx.restore(); }
            ctx.font = $"800 {q.h * 0.47}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillText(Lang.Code, q.x + q.w / 2, q.y + push + q.h / 2);
            if (k >= 1) { pressedLang = false; gateKey = -1; NewSum(); gateOpen = true; buzz(20); chime(); }
        }

        static void NewSum() { gateA = UnityEngine.Random.Range(4, 10); gateB = UnityEngine.Random.Range(3, 10); gateIn = ""; }

        static void GateTap(int k)
        {
            if (k == 12) { gateOpen = false; return; }
            if (k == 10) { if (gateIn.Length > 0) gateIn = gateIn.Substring(0, gateIn.Length - 1); return; }
            if (k < 10) { if (gateIn.Length < 3) gateIn += k; tone(520 + k * 30, 0.1, "marimba", 0.12); return; }
            if (gateIn.Length == 0) return;
            if (gateIn == (gateA * gateB).ToString())
            {
                gateOpen = false; Lang.Toggle(); Layout(); chime(); App.Toast(Lang.sk ? "Slovenčina" : "Čeština");
            }
            else { gateShake = 1; softNo(); NewSum(); }
        }

        static void DrawGate(double dt)
        {
            gateShake = Math.max(0, gateShake - dt * 2.5);
            ctx.fillStyle = "rgba(43,35,64,.55)"; ctx.fillRect(0, 0, W, H);
            // everything is laid out in units of u, so the dialog fits small phones held either way
            double availH = H - App.safeTop - SAFE_B - 20, u = Math.min(1.15, Math.min((W - 24) / 330, availH / 470));
            double pw = 330 * u, ph = 470 * u, px = W / 2 - pw / 2 + Math.sin(gateShake * 25) * gateShake * 9, py = App.safeTop + 10 + (availH - ph) / 2, cx = px + pw / 2;
            rrect(ctx, px, py + 6, pw, ph, 26 * u); ctx.fillStyle = "rgba(0,0,0,.2)"; ctx.fill();
            rrect(ctx, px, py, pw, ph, 26 * u); ctx.fillStyle = "#fffdf7"; ctx.fill();
            ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.font = $"800 {14 * u}px Nunito"; ctx.fillStyle = "#8a7fa3"; ctx.fillText("Pro rodiče", cx, py + 24 * u);
            ctx.font = $"800 {19 * u}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.fillText(Lang.sk ? "Změnit jazyk na češtinu?" : "Změnit jazyk na slovenštinu?", cx, py + 50 * u, pw - 24 * u);
            ctx.font = $"400 {14 * u}px Nunito"; ctx.fillStyle = "#5a5170"; ctx.fillText(gateShake > 0 ? "Špatně, zkuste jiný příklad." : "Pro potvrzení vypočítejte příklad:", cx, py + 76 * u, pw - 24 * u);
            ctx.font = $"800 {34 * u}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.textAlign = "right"; ctx.fillText(gateA + " × " + gateB + " =", cx + 28 * u, py + 118 * u);
            rrect(ctx, cx + 40 * u, py + 94 * u, 84 * u, 48 * u, 12 * u); ctx.fillStyle = "#eef4ff"; ctx.fill(); ctx.lineWidth = 2.5 * u; ctx.strokeStyle = "#7fb1e8"; ctx.stroke();
            ctx.textAlign = "center"; ctx.fillStyle = INK; ctx.fillText(gateIn.Length > 0 ? gateIn : "?", cx + 82 * u, py + 118 * u);
            double kw = 88 * u, kh = 50 * u, g = 9 * u, gx = cx - (kw * 3 + g * 2) / 2, gy = py + 162 * u;
            int[] order = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 0, 11 };
            for (int i = 0; i < 12; i++) Key(order[i], gx + (i % 3) * (kw + g), gy + (i / 3) * (kh + g), kw, kh, u);
            Key(12, gx, gy + 4 * (kh + g) + 2 * u, kw * 3 + g * 2, 42 * u, u);
        }

        static void Key(int k, double x, double y, double w, double h, double u)
        {
            gateRects[k] = new R { x = x, y = y, w = w, h = h };
            string bg = k == 11 ? "#3cc46e" : k == 12 ? "#efeaf6" : k == 10 ? "#ffd9d5" : "#dff0ff", lip = k == 11 ? "#2b9a5a" : k == 12 ? "#d5cce3" : k == 10 ? "#eeb0a9" : "#a9cdf0";
            double push = gateKey == k ? 3 * u : 0;
            rrect(ctx, x, y + 4 * u, w, h, 14 * u); ctx.fillStyle = lip; ctx.fill();
            rrect(ctx, x, y + push, w, h, 14 * u); ctx.fillStyle = bg; ctx.fill();
            double cx = x + w / 2, cy = y + push + h / 2;
            if (k == 10)
            {
                // a drawn "delete" arrow: the browser font has no such glyph
                ctx.strokeStyle = INK; ctx.lineWidth = 3.5 * u; ctx.lineCap = "round"; ctx.lineJoin = "round";
                ctx.beginPath(); ctx.moveTo(cx + 13 * u, cy); ctx.lineTo(cx - 12 * u, cy); ctx.moveTo(cx - 3 * u, cy - 9 * u); ctx.lineTo(cx - 12 * u, cy); ctx.lineTo(cx - 3 * u, cy + 9 * u); ctx.stroke();
                return;
            }
            ctx.font = $"800 {(k < 10 ? 25 : 19) * u}px \"Baloo 2\""; ctx.fillStyle = k == 11 ? "#fff" : INK; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillText(k == 11 ? "OK" : k == 12 ? "Zrušit" : k.ToString(), cx, cy);
        }

        static void Ell(double cx, double cy, double rx, double ry, double rotDeg, string fill, bool stroke)
        {
            ctx.beginPath(); ctx.ellipse(cx, cy, rx, ry, rotDeg * Math.PI / 180, 0, Math.PI * 2);
            ctx.fillStyle = fill; ctx.fill();
            
        }

        static void DrawMascot()
        {
            Ell(50, 93, 26, 5, 0, "rgba(43,35,64,.15)", false);
            Ell(38, 90, 10, 5, 0, "#d63e34", true); Ell(62, 90, 10, 5, 0, "#d63e34", true);
            Ell(14, 62, 8, 12, -30, "#ff5a4e", true);
            double wave = -28 * (0.5 - 0.5 * Math.cos(t / 1.3 * Math.PI * 2));
            ctx.save(); ctx.translate(76, 58); ctx.rotate(wave * Math.PI / 180); ctx.translate(-76, -58);
            Ell(86, 50, 9, 14, 30, "#ff5a4e", true);
            ctx.restore();
            ctx.beginPath(); ctx.arc(50, 56, 36, 0, Math.PI * 2); ctx.fillStyle = "#d63e34"; ctx.fill();
            ctx.beginPath(); ctx.arc(50, 53, 36, 0, Math.PI * 2); ctx.fillStyle = "#ff5a4e"; ctx.fill();
            ctx.save(); ctx.translate(50, 53); drawBuddy("#ff5a4e", "#d63e34", "circle", 33, 0.5); ctx.restore();
        }

        /// <summary>Calm backdrop of the menu: sky, sun, slow clouds and round hills.</summary>
        static void Backdrop()
        {
            cachedLayer("menuback", "m", () =>
            {
                double k = Math.min(W, H); Scenes.vfill(0, 0, W, H, "#2fa8ff", "#a8e6ff");
                for (int i = 0; i < 9; i++) { double a = -Math.PI + (i + 0.5) * Math.PI / 9; ctx.beginPath(); ctx.moveTo(W / 2, H); ctx.arc(W / 2, H, Math.hypot(W, H), a - 0.085, a + 0.085); ctx.closePath(); ctx.fillStyle = "rgba(255,255,255,.1)"; ctx.fill(); }
                Scenes.ball(W * 0.9, H * 0.98, k * 0.42, k * 0.4, "#d2f58a", "#8fdc55", "#4fb95a"); Scenes.ball(W * 0.08, H * 0.98, k * 0.38, k * 0.3, "#e4fa9a", "#aee65c", "#66c455");
                foreach (var (u, z) in new[] { (0.05, 0.16), (0.95, 0.18) }) Scenes.tree(u * W, H * 0.86, z * k, u > 0.5 ? "#35b95c" : "#3fc44f");
                Scenes.hill(H * 0.87, H * 0.025, 1.2, 0.6, "#84dc3f", "#46b52f"); Scenes.bush(W * 0.02, H * 0.96, k * 0.08); Scenes.bush(W * 0.98, H * 0.96, k * 0.09);
            });
            double q = Math.min(W, H); for (int i = 0; i < 4; i++) Scenes.cloud(((i * 0.29 + t * 0.006 * (1 + i % 2)) % 1.3 - 0.15) * W, H * (0.1 + i * 0.17 % 0.45), q * (0.06 + i % 3 * 0.012));
        }

        static void DrawAlbumButton()
        {
            int have = loadStickers().Count;
            string a = "Moje nálepky ", b = have + "/" + STICKERS.Length;
            ctx.font = $"800 {albumFs}px \"Baloo 2\"";
            double wa = ctx.measureText(a).width, wb = ctx.measureText(b).width, ws = albumFs * 1.3;
            double padX = large ? 26 : 18;
            albumW = ws + wa + wb + padX * 2;
            double x = W / 2 - albumW / 2, push = pressedAlbum ? 3 : 0;
            albumRect = new R { x = x, y = albumY, w = albumW, h = albumH };
            rrect(ctx, x, albumY + 4, albumW, albumH, albumH / 2); ctx.fillStyle = "#e9bd45"; ctx.fill();
            rrect(ctx, x, albumY + push, albumW, albumH, albumH / 2); ctx.fillStyle = "#ffe7a3"; ctx.fill();
            double cy = albumY + push + albumH / 2;
            ctx.fillStyle = INK; ctx.textAlign = "left"; ctx.textBaseline = "middle";
            ctx.font = $"{albumFs}px emoji"; ctx.fillText("⭐", x + padX, cy);
            ctx.font = $"800 {albumFs}px \"Baloo 2\""; ctx.fillText(a, x + padX + ws, cy); ctx.fillText(b, x + padX + ws + wa, cy);
        }

        // ---------- tile icons (drawn once into small layers) ----------
        static readonly Dictionary<string, Layer> iconLayers = new Dictionary<string, Layer>();
        static double iconAt;
        static readonly HashSet<string> iconFailed = new HashSet<string>();

        static Layer IconLayer(string game)
        {
            if (iconLayers.TryGetValue(game, out var l)) return l;
            if (iconFailed.Contains(game) || !MenuIcons.Has(game)) return null;
            const int S = 128; int px = (int)Math.min(448, Math.round(iconS * DPR * 1.15));
            l = new Layer(px, px);
            var main = ctx; ctx = l.x;
            try { ctx.ResetState(); ctx.setTransform(px / (double)S, 0, 0, px / (double)S, 0, 0); MenuIcons.Draw(game); }
            catch (Exception e) { Debug.LogException(e); iconFailed.Add(game); }
            finally { ctx.ResetState(); ctx = main; }
            l.Freeze();
            iconLayers[game] = l;
            return l;
        }

        static double Wig(double tt)
        {
            double p = (tt % 3.2 + 3.2) % 3.2 / 3.2;
            return p;
        }

        static void DrawTile(Tile tl)
        {
            if (tl.y - scroll > H + 20 || tl.y + tl.h + 10 - scroll < -20) return;
            bool down = pressed == tl;
            double push = down ? 5 : 0, rad = tl.w * 0.17, bw = Math.max(4, tl.w * 0.032), bandH = tileFs * 1.75;
            bool ready = games.ContainsKey(tl.game); string lab = Toon.deep(tl.bg, 0.17);
            Scenes.box(tl.x, tl.y + 9, tl.w, tl.h, rad, "rgba(20,70,130,.35)"); Scenes.box(tl.x, tl.y + push, tl.w, tl.h, rad, "#ffffff");
            double ix0 = tl.x + bw, iy0 = tl.y + push + bw, iw = tl.w - bw * 2, ih = tl.h - bw * 2, cx = tl.x + tl.w / 2, iy = iy0 + tl.w * 0.05 + iconS / 2;
            Scenes.box(ix0, iy0, iw, ih, rad - bw, lab);
            // the picture area: a sunny spot behind the character
            rrect(ctx, ix0, iy0, iw, ih - bandH + bw, rad - bw); ctx.fillStyle = tl.bg; ctx.fill();
            PetArt.flat(cx, iy, iw * 0.42, iw * 0.42, shade(tl.bg, 0.22)); PetArt.flat(cx, iy, iw * 0.33, iw * 0.33, shade(tl.bg, 0.36));
            // wiggle: 3.2 s loop, delays like the CSS nth-child rules
            int n = tl.index + 1; double delay = n % 3 == 0 ? 2.2 : n % 2 == 0 ? 1.1 : 0;
            double p = ((t + delay) % 3.2) / 3.2, rot = 0, sc = 1;
            if (p > 0.7)
            {
                double[] ks = { 0.7, 0.76, 0.84, 0.92, 1.0 }, rs = { 0, -9, 8, -4, 0 }, ss = { 1, 1.08, 1.08, 1, 1 };
                for (int i = 1; i < ks.Length; i++) if (p <= ks[i]) { double f = (p - ks[i - 1]) / (ks[i] - ks[i - 1]); f = f * f * (3 - 2 * f); rot = rs[i - 1] + (rs[i] - rs[i - 1]) * f; sc = ss[i - 1] + (ss[i] - ss[i - 1]) * f; break; }
            }
            ctx.save(); ctx.translate(cx, iy); ctx.rotate(rot * Math.PI / 180); ctx.scale(sc, sc);
            if (!ready) ctx.globalAlpha = 0.45;
            var layer = IconLayer(tl.game);
            if (layer != null) ctx.drawImage(layer, -iconS / 2, -iconS / 2, iconS, iconS);
            else emoji(tl.icon, 0, 0, iconS * 0.82);
            ctx.globalAlpha = 1;
            ctx.restore();
            string label = Lang.T(tl.label); double lf = tileFs; ctx.font = $"800 {lf}px \"Baloo 2\"";
            double lw = ctx.measureText(label).width; if (lw > iw - 14) { lf *= (iw - 14) / lw; ctx.font = $"800 {lf}px \"Baloo 2\""; }
            ctx.fillStyle = "#ffffff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(label, cx, iy0 + ih - bandH / 2 + bw * 0.4);
        }

        static void DrawNote()
        {
            double maxW = Math.min(panelW, noteFs * 25.5);
            var lines = NoteLines(maxW - 28);
            double x = W / 2 - maxW / 2;
            rrect(ctx, x, noteY, maxW, noteH, 18); ctx.fillStyle = "rgba(255,253,247,.85)"; ctx.fill();
            ctx.textAlign = "left"; ctx.textBaseline = "middle";
            for (int i = 0; i < lines.Count; i++)
            {
                double lw = 0;
                foreach (var wd in lines[i]) { ctx.font = $"{(wd.b ? 800 : 400)} {noteFs}px Nunito"; lw += ctx.measureText(wd.w + " ").width; }
                double lx = W / 2 - lw / 2, ly = noteY + 10 + noteFs * 1.45 * (i + 0.5);
                foreach (var wd in lines[i])
                {
                    ctx.font = $"{(wd.b ? 800 : 400)} {noteFs}px Nunito"; ctx.fillStyle = wd.b ? INK : "#5a5170";
                    ctx.fillText(wd.w, lx, ly); lx += ctx.measureText(wd.w + " ").width;
                }
            }
        }

        // ---------- album ----------
        static int StickerAt(double x, double y)
        {
            for (int i = 0; i < STICKERS.Length; i++)
            {
                var c = stickerCells[i];
                if (Math.hypot(x - c.x, y - c.y) < c.r) return i;
            }
            return -1;
        }
        struct Cell { public double x, y, r; }
        static readonly Cell[] stickerCells = new Cell[40];

        static void DrawAlbum(double dt)
        {
            ctx.fillStyle = "rgba(43,35,64,.45)"; ctx.fillRect(0, 0, W, H);
            double pw = Math.min(W - 32, 560), pad = 18;
            double cols = Math.max(1, Math.floor((pw - pad * 2 + 10) / 72)), cell = (pw - pad * 2 - (cols - 1) * 10) / cols;
            int rows = (int)Math.ceil(STICKERS.Length / cols);
            double headH = 44, noteHh = 15.2 * 1.45 + 6, gridH = rows * cell + (rows - 1) * 10 + 14;
            double fullH = pad + headH + noteHh + gridH + pad;
            double maxH = H - 32 - App.safeTop - SAFE_B, ph = Math.min(fullH, maxH);
            albumMax = Math.max(0, fullH - ph); albumScroll = Math.min(albumScroll, albumMax);
            double px = W / 2 - pw / 2, py = App.safeTop + 16 + (maxH - ph) / 2;
            albumPanel = new R { x = px, y = py, w = pw, h = ph };
            rrect(ctx, px, py, pw, ph, 28); ctx.fillStyle = "#fffdf7"; ctx.fill();
            ctx.save(); rrect(ctx, px, py, pw, ph, 28); ctx.clip();
            ctx.translate(0, -albumScroll);
            var have = loadStickers();
            double y = py + pad;
            ctx.textBaseline = "middle"; ctx.textAlign = "left";
            ctx.font = "800 25.6px \"Baloo 2\""; ctx.fillStyle = INK; ctx.fillText("Moje nálepky", px + pad, y + headH / 2);
            double hw = ctx.measureText("Moje nálepky").width;
            ctx.font = "800 16px Nunito"; double cw = ctx.measureText("Zavřít").width + 32;
            closeRect = new R { x = px + pw - pad - cw, y = y + headH / 2 - 19 - albumScroll, w = cw, h = 38 };
            rrect(ctx, px + pw - pad - cw, y + headH / 2 - 19, cw, 38, 19); ctx.fillStyle = INK; ctx.fill();
            ctx.fillStyle = "#fff"; ctx.textAlign = "center"; ctx.fillText("Zavřít", px + pw - pad - cw / 2, y + headH / 2);
            ctx.font = "800 17.6px \"Baloo 2\""; ctx.fillStyle = "#5a5170"; ctx.textAlign = "left"; ctx.fillText(have.Count + " z " + STICKERS.Length, px + pad + hw + 10, y + headH / 2 + 2);
            y += headH;
            ctx.font = "400 15.2px Nunito"; ctx.fillStyle = "#5a5170"; ctx.fillText("Za každou dokončenou hru přibude nová nálepka.", px + pad, y + noteHh / 2);
            y += noteHh + 14;
            for (int i = 0; i < STICKERS.Length; i++)
            {
                stickerPop[i] = Math.max(0, stickerPop[i] - dt);
                int r = i / (int)cols, c = i % (int)cols;
                double cx = px + pad + c * (cell + 10) + cell / 2, cy = y + r * (cell + 10) + cell / 2;
                stickerCells[i] = new Cell { x = cx, y = cy - albumScroll, r = cell / 2 };
                bool got = have.Contains(STICKERS[i]);
                double k = stickerPop[i] > 0 ? (0.5 - stickerPop[i]) / 0.5 : 0, sc = 1, rot = 0;
                if (k > 0) { double f = k < 0.4 ? k / 0.4 : 1 - (k - 0.4) / 0.6; sc = 1 + 0.25 * f; rot = -8 * f * Math.PI / 180; }
                ctx.save(); ctx.translate(cx, cy); ctx.rotate(rot); ctx.scale(sc, sc);
                ctx.beginPath(); ctx.arc(0, 0, cell / 2 - 1.5, 0, Math.PI * 2);
                ctx.fillStyle = got ? "#fff3c4" : "#eeeaf4"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = got ? "#ffd23f" : "#e0dbe9"; ctx.stroke();
                if (got) { ctx.font = $"{33.6 * cell / 62}px emoji"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#000"; ctx.fillText(STICKERS[i], -33.6 * cell / 62 * 0.59 + 33.6 * cell / 62 * 0.59, 0); }
                else { ctx.font = "800 22.4px \"Baloo 2\""; ctx.fillStyle = "#b7b0c6"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText("?", 0, 0); }
                ctx.restore();
            }
            ctx.restore();
        }
    }
}
