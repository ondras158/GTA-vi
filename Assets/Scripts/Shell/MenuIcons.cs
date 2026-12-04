using System;
using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Drawn icons for the menu tiles, from the same drawings as the games (a 128 x 128 box).</summary>
    public static class MenuIcons
    {
        static readonly Dictionary<string, Action> ICON = new Dictionary<string, Action>
        {
            ["bubbles"] = () => { foreach (var (x, y, r) in new[] { (96.0, 34.0, 14.0), (106.0, 64.0, 8.0), (28.0, 30.0, 9.0) }) { ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.fillStyle = "rgba(190,230,255,.7)"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#7cc6f0"; ctx.stroke(); } ctx.save(); ctx.translate(58, 72); drawBuddy(KINDS[0], "circle", 34, 0.5); ctx.restore(); },
            ["animals"] = () => animalArt("🐄", 64, 66, 118),
            ["peek"] = () => { animalArt("🐶", 64, 46, 76); foreach (var (x, y, r, c) in new[] { (34.0, 92.0, 26.0, "#3f9a4a"), (94.0, 92.0, 26.0, "#3f9a4a"), (64.0, 98.0, 30.0, "#58b85c"), (40.0, 86.0, 22.0, "#58b85c"), (88.0, 86.0, 22.0, "#58b85c") }) { ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); } foreach (var (x, y, c) in new[] { (48.0, 84.0, "#ff7eb6"), (80.0, 92.0, "#ffc21a"), (64.0, 76.0, "#fff") }) { ctx.beginPath(); ctx.arc(x, y, 5, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); } },
            ["colors"] = () => { ctx.save(); ctx.translate(42, 80); drawBuddy(KINDS[0], "circle", 26, 0.2); ctx.restore(); ctx.save(); ctx.translate(88, 50); drawBuddy(KINDS[3], "star", 24, 1.4); ctx.restore(); },
            ["xylo"] = () => { var cs = new[] { "#ff5a4e", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff" }; for (int i = 0; i < cs.Length; i++) { ctx.save(); ctx.translate(26 + i * 19, 64); rrect(ctx, -8, -40 + i * 5, 16, 80 - i * 10, 7); ctx.fillStyle = cs[i]; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); ctx.restore(); } ctx.font = "800 30px Nunito"; ctx.fillStyle = INK; ctx.textAlign = "start"; ctx.textBaseline = "alphabetic"; ctx.fillText("♪", 98, 34); },
            ["paint"] = () => { foreach (var (c, r, x) in new[] { ("#ff5a4e", -0.35, 36.0), ("#ffc21a", 0.0, 64.0), ("#3d8bff", 0.35, 92.0) }) { ctx.save(); ctx.translate(x, 66); ctx.rotate(r); drawCrayon(0, 0, 22, 92, c, false); ctx.restore(); } },
            ["feed"] = () => { animalArt("🐰", 56, 56, 96); foodArt("🥕", 98, 92, 56); },
            ["cars"] = () => drawVehicle("car", 64, 98, 120, new VOpt { face = 1, col = "#ff5a4e", rot = 0.4 }),
            ["wash"] = () => { drawVehicle("car", 64, 102, 116, new VOpt { face = 1, col = "#3d8bff" }); foreach (var (x, y, r) in new[] { (30.0, 34.0, 12.0), (52.0, 22.0, 8.0), (96.0, 30.0, 14.0), (112.0, 52.0, 7.0) }) { ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 2.5; ctx.strokeStyle = "#7cc6f0"; ctx.stroke(); } },
            ["cake"] = () =>
            {
                ctx.beginPath(); ctx.ellipse(64, 104, 52, 10, 0, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#e0d6e6"; ctx.stroke();
                rrect(ctx, 22, 56, 84, 46, 12); ctx.fillStyle = "#ffb8cf"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke();
                ctx.beginPath(); ctx.moveTo(22, 70); ctx.arcTo(22, 56, 36, 56, 12); ctx.lineTo(94, 56); ctx.arcTo(106, 56, 106, 70, 12); for (int i = 6; i >= 0; i--) ctx.lineTo(22 + i * 14, 68 + (i % 2 == 1 ? 10 : 2)); ctx.closePath(); ctx.fillStyle = "#fffdf7"; ctx.fill(); ctx.stroke();
                rrect(ctx, 60, 30, 9, 26, 3); ctx.fillStyle = "#7cc6f0"; ctx.fill(); ctx.stroke();
                ctx.beginPath(); ctx.moveTo(64.5, 12); ctx.quadraticCurveTo(74, 24, 64.5, 30); ctx.quadraticCurveTo(55, 24, 64.5, 12); ctx.fillStyle = "#ffb020"; ctx.fill();
                foreach (var (x, c) in new[] { (38.0, "#ff5a4e"), (90.0, "#3cc46e") }) { ctx.beginPath(); ctx.arc(x, 62, 6, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); }
            },
            ["garden"] = () => { ctx.beginPath(); ctx.ellipse(64, 108, 54, 14, 0, 0, Math.PI * 2); ctx.fillStyle = "#8a5a35"; ctx.fill(); itemArt("🌻", 40, 64, 70); itemArt("🥕", 92, 70, 62); },
            ["sortColors"] = () => { ctx.save(); ctx.translate(64, 38); drawBuddy(KINDS[2], "triangle", 18, 0.3); ctx.restore(); rrect(ctx, 22, 62, 84, 54, 12); ctx.fillStyle = "#ffc21a"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); foreach (var x in new[] { 50.0, 78.0 }) { ctx.beginPath(); ctx.arc(x, 84, 6, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.beginPath(); ctx.arc(x, 85, 3.5, 0, Math.PI * 2); ctx.fillStyle = INK; ctx.fill(); } ctx.beginPath(); ctx.arc(64, 96, 8, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); },
            ["drawlearn"] = () => { ctx.save(); ctx.translate(64, 64); ctx.rotate(-0.06); ctx.fillStyle = "#fffdf7"; rrect(ctx, -46, -48, 92, 96, 8); ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#d6dbe4"; ctx.stroke(); ctx.restore(); if (drawlearn != null) drawlearn.art("Srdíčko", 58, 66, 70); ctx.save(); ctx.translate(98, 82); ctx.rotate(0.6); drawCrayon(0, 0, 16, 72, "#3d8bff", false); ctx.restore(); },
            ["bath"] = () => { animalArt("🐶", 64, 48, 74); ctx.beginPath(); ctx.moveTo(14, 70); ctx.lineTo(114, 70); ctx.quadraticCurveTo(114, 112, 92, 112); ctx.lineTo(36, 112); ctx.quadraticCurveTo(14, 112, 14, 70); ctx.closePath(); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); for (int i = 0; i < 6; i++) { ctx.beginPath(); ctx.arc(22 + i * 17, 70, 8, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 2; ctx.strokeStyle = "#b8d8f0"; ctx.stroke(); } },
            ["snowman"] = () => { foreach (var (y, r) in new[] { (92.0, 30.0), (50.0, 21.0) }) { ctx.beginPath(); ctx.arc(64, y, r, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); } foreach (var x in new[] { 57.0, 71.0 }) { ctx.beginPath(); ctx.arc(x, 46, 3, 0, Math.PI * 2); ctx.fillStyle = INK; ctx.fill(); } ctx.beginPath(); ctx.moveTo(64, 52); ctx.lineTo(82, 56); ctx.lineTo(64, 57); ctx.fillStyle = "#ff8a2a"; ctx.fill(); rrect(ctx, 46, 20, 36, 10, 3); ctx.fillStyle = "#3a3350"; ctx.fill(); rrect(ctx, 52, 2, 24, 22, 4); ctx.fill(); rrect(ctx, 42, 66, 44, 10, 4); ctx.fillStyle = "#ff5a4e"; ctx.fill(); },
            ["brandsSmall"] = () => { drawVehicle("suv", 64, 104, 118, new VOpt { face = 1, col = "#ff8a3d" }); ctx.beginPath(); ctx.arc(50, 76, 17, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 2.5; ctx.strokeStyle = INK; ctx.stroke(); starPath(50, 77, 11); ctx.fillStyle = "#ffc21a"; ctx.fill(); },
            ["brands"] = () => { drawVehicle("suv", 64, 104, 118, new VOpt { face = 1, col = "#3cc46e" }); ctx.beginPath(); ctx.arc(50, 76, 17, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 2.5; ctx.strokeStyle = INK; ctx.stroke(); starPath(50, 77, 11); ctx.fillStyle = "#ffc21a"; ctx.fill(); },
            ["dress"] = () => { ctx.beginPath(); ctx.moveTo(34, 40); ctx.lineTo(52, 30); ctx.quadraticCurveTo(64, 40, 76, 30); ctx.lineTo(94, 40); ctx.lineTo(108, 62); ctx.lineTo(94, 70); ctx.lineTo(90, 62); ctx.lineTo(90, 106); ctx.lineTo(38, 106); ctx.lineTo(38, 62); ctx.lineTo(34, 70); ctx.lineTo(20, 62); ctx.closePath(); ctx.fillStyle = "#ffc21a"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.lineJoin = "round"; ctx.stroke(); starPath(64, 72, 14); ctx.fillStyle = "#fff6c2"; ctx.fill(); },
            ["doctor"] = () => { animalArt("🐻", 60, 66, 108); ctx.beginPath(); ctx.arc(100, 32, 16, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 2.5; ctx.strokeStyle = INK; ctx.stroke(); ctx.fillStyle = "#ff5a4e"; ctx.fillRect(96, 22, 8, 20); ctx.fillRect(90, 28, 20, 8); },
            ["dots"] = () =>
            {
                var pts = new[] { (64.0, 18.0), (104.0, 52.0), (88.0, 104.0), (40.0, 104.0), (24.0, 52.0) };
                ctx.beginPath(); for (int i = 0; i < 4; i++) { if (i > 0) ctx.lineTo(pts[i].Item1, pts[i].Item2); else ctx.moveTo(pts[i].Item1, pts[i].Item2); } ctx.lineWidth = 5; ctx.strokeStyle = INK; ctx.lineCap = "round"; ctx.stroke();
                for (int i = 0; i < pts.Length; i++) { var (x, y) = pts[i]; ctx.beginPath(); ctx.arc(x, y, 9, 0, Math.PI * 2); ctx.fillStyle = i < 4 ? "#3d8bff" : "#ffc21a"; ctx.fill(); ctx.font = "800 15px Nunito"; ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText((i + 1).ToString(), x + (x < 64 ? -16 : x > 64 ? 16 : 0), y + (y < 40 ? -14 : 0)); }
            },
            ["sortCats"] = () => { itemArt("🍎", 46, 40, 46); itemArt("⚽", 84, 44, 42); rrect(ctx, 18, 62, 92, 52, 10); ctx.fillStyle = "#c98e5d"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); ctx.fillStyle = "rgba(255,255,255,.3)"; ctx.fillRect(22, 74, 84, 6); },
            ["memory"] = () => { ctx.save(); ctx.translate(44, 66); ctx.rotate(-0.15); rrect(ctx, -30, -40, 60, 80, 12); ctx.fillStyle = "#7c6bff"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); starPath(0, 0, 14); ctx.fillStyle = "#ffd64d"; ctx.fill(); ctx.restore(); ctx.save(); ctx.translate(86, 62); ctx.rotate(0.12); rrect(ctx, -30, -40, 60, 80, 12); ctx.fillStyle = "#fffdf7"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); animalArt("🐱", 0, 0, 52); ctx.restore(); },
            ["count"] = () => { var items = new[] { ("1", "#ff5a4e"), ("2", "#3d8bff"), ("3", "#3cc46e") }; for (int i = 0; i < 3; i++) { var (n, c) = items[i]; double x = 26 + i * 38, y = 64 + (i % 2 == 1 ? -12 : 8); rrect(ctx, x - 17, y - 20, 34, 40, 9); ctx.fillStyle = c; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); ctx.font = "800 28px \"Baloo 2\""; ctx.fillStyle = "#fff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(n, x, y + 2); } },
            ["shadows"] = () => { var si = artSilhouette("🦒", 70); ctx.drawImage(si, 70 - si.d / 2, 52 - si.d / 2, si.d, si.d); animalArt("🦒", 46, 78, 70); },
            ["puzzle"] = () => { ctx.save(); ctx.translate(58, 70); ctx.rotate(-0.12); itemArt("🧩", 0, 0, 92); ctx.restore(); ctx.save(); ctx.translate(98, 40); ctx.rotate(0.3); ctx.beginPath(); double h = 16; ctx.moveTo(-h, -h); ctx.lineTo(h, -h); ctx.lineTo(h, h); ctx.lineTo(-h, h); ctx.closePath(); ctx.fillStyle = "#3d8bff"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke(); ctx.restore(); },
        };

        public static bool Has(string game) => ICON.ContainsKey(game);
        public static void Draw(string game) { if (ICON.TryGetValue(game, out var f)) f(); }
    }
}
