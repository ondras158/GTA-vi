using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Bublinky
{
    public sealed class VOpt { public double face = 1; public string col; public double rot; public bool light; public double seed; public bool air; }

    public static partial class G
    {
        // More drawn things: fruit, toys, plants. Called from foodArt for anything it does not draw itself.
        static bool moreArt(string e, double s, double lw, Action<string> @out)
        {
            Action<double, double> face = (y, r) => { foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(sd * r, y, r * 0.35, 0, Math.PI * 2); ctx.fillStyle = INK; ctx.fill(); } ctx.beginPath(); ctx.arc(0, y + r * 0.5, r * 0.6, 0.15 * Math.PI, 0.85 * Math.PI); ctx.lineWidth = lw * 0.8; ctx.strokeStyle = INK; ctx.stroke(); };
            Action<double, double, double, double> shine = (x, y, rx, ry) => { ctx.beginPath(); ctx.ellipse(x, y, rx, ry, -0.6, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.fill(); };
            switch (e)
            {
                case "🍎":
                    ctx.beginPath(); ctx.moveTo(0, -s * 0.24); ctx.bezierCurveTo(s * 0.5, -s * 0.44, s * 0.52, s * 0.3, s * 0.12, s * 0.38); ctx.quadraticCurveTo(0, s * 0.33, -s * 0.12, s * 0.38); ctx.bezierCurveTo(-s * 0.52, s * 0.3, -s * 0.5, -s * 0.44, 0, -s * 0.24); @out("#ff5a4e");
                    shine(-s * 0.18, -s * 0.08, s * 0.07, s * 0.04);
                    ctx.beginPath(); ctx.moveTo(0, -s * 0.22); ctx.lineTo(s * 0.03, -s * 0.38); ctx.lineWidth = lw * 1.3; ctx.strokeStyle = "#7a4a2c"; ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(s * 0.13, -s * 0.36, s * 0.1, s * 0.045, -0.5, 0, Math.PI * 2); @out("#58c46a");
                    break;
                case "🍐":
                    ctx.beginPath(); ctx.moveTo(0, -s * 0.36); ctx.bezierCurveTo(s * 0.16, -s * 0.36, s * 0.12, -s * 0.06, s * 0.3, s * 0.14); ctx.bezierCurveTo(s * 0.42, s * 0.42, -s * 0.42, s * 0.42, -s * 0.3, s * 0.14); ctx.bezierCurveTo(-s * 0.12, -s * 0.06, -s * 0.16, -s * 0.36, 0, -s * 0.36); @out("#c8dd4a");
                    shine(-s * 0.12, s * 0.06, s * 0.06, s * 0.04);
                    ctx.beginPath(); ctx.moveTo(0, -s * 0.34); ctx.lineTo(s * 0.04, -s * 0.46); ctx.lineWidth = lw * 1.3; ctx.strokeStyle = "#7a4a2c"; ctx.stroke();
                    break;
                case "🍓":
                    ctx.beginPath(); ctx.moveTo(-s * 0.3, -s * 0.14); ctx.quadraticCurveTo(0, -s * 0.3, s * 0.3, -s * 0.14); ctx.quadraticCurveTo(s * 0.28, s * 0.22, 0, s * 0.4); ctx.quadraticCurveTo(-s * 0.28, s * 0.22, -s * 0.3, -s * 0.14); @out("#ff4f5e");
                    ctx.fillStyle = "#ffe37a"; foreach (var (dx, dy) in new[] { (-0.14, -0.04), (0.02, -0.06), (0.16, -0.02), (-0.08, 0.1), (0.08, 0.1), (0.0, 0.24) }) { ctx.beginPath(); ctx.ellipse(dx * s, dy * s, s * 0.02, s * 0.03, 0, 0, Math.PI * 2); ctx.fill(); }
                    for (int k = 0; k < 5; k++) { ctx.save(); ctx.translate(0, -s * 0.2); ctx.rotate(-1.2 + k * 0.6); ctx.beginPath(); ctx.ellipse(0, -s * 0.07, s * 0.04, s * 0.1, 0, 0, Math.PI * 2); @out("#3cb46e"); ctx.restore(); }
                    break;
                case "🍞":
                    ctx.beginPath(); ctx.moveTo(-s * 0.38, s * 0.26); ctx.lineTo(-s * 0.38, -s * 0.02); ctx.bezierCurveTo(-s * 0.42, -s * 0.36, s * 0.42, -s * 0.36, s * 0.38, -s * 0.02); ctx.lineTo(s * 0.38, s * 0.26); ctx.closePath(); @out("#e0a15a");
                    ctx.strokeStyle = "#a8703f"; ctx.lineWidth = lw; foreach (var dx in new[] { -0.18, 0, 0.18 }) { ctx.beginPath(); ctx.moveTo(dx * s - s * 0.05, -s * 0.12); ctx.lineTo(dx * s + s * 0.06, -s * 0.02); ctx.stroke(); }
                    break;
                case "🥦":
                    rrect(ctx, -s * 0.07, 0, s * 0.14, s * 0.38, s * 0.05); @out("#b8e08a");
                    foreach (var (dx, dy, r) in new[] { (-0.2, -0.04, 0.15), (0.2, -0.04, 0.15), (0.0, -0.18, 0.18), (-0.1, 0.04, 0.12), (0.1, 0.04, 0.12) }) { ctx.beginPath(); ctx.arc(dx * s, dy * s, r * s, 0, Math.PI * 2); @out("#3cb46e"); }
                    break;
                case "🍪":
                    ctx.beginPath(); ctx.arc(0, 0, s * 0.36, 0, Math.PI * 2); @out("#d9a066");
                    ctx.fillStyle = "#5b3a22"; foreach (var (dx, dy) in new[] { (-0.14, -0.12), (0.12, -0.16), (0.18, 0.08), (-0.06, 0.14), (-0.2, 0.06), (0.02, -0.02) }) { ctx.beginPath(); ctx.arc(dx * s, dy * s, s * 0.04, 0, Math.PI * 2); ctx.fill(); }
                    break;
                case "⭐":
                    starPath(0, s * 0.03, s * 0.42); @out("#ffc21a"); face(0, s * 0.05);
                    break;
                case "⚽":
                    {
                        ctx.beginPath(); ctx.arc(0, 0, s * 0.36, 0, Math.PI * 2); @out("#ffffff");
                        Action<double, double, double> pent = (cx, cy, r) => { ctx.beginPath(); for (int k = 0; k < 5; k++) { double a = -Math.PI / 2 + k * Math.PI * 0.4; ctx.lineTo(cx + Math.cos(a) * r, cy + Math.sin(a) * r); } ctx.closePath(); ctx.fillStyle = INK; ctx.fill(); };
                        pent(0, 0, s * 0.11); for (int k = 0; k < 5; k++) { double a = -Math.PI / 2 + k * Math.PI * 0.4; pent(Math.cos(a) * s * 0.3, Math.sin(a) * s * 0.3, s * 0.07); }
                        ctx.beginPath(); ctx.arc(0, 0, s * 0.36, 0, Math.PI * 2); ctx.lineWidth = lw; ctx.strokeStyle = INK; ctx.stroke();
                        break;
                    }
                case "🪁":
                    {
                        ctx.rotate(-0.3);
                        var q = new[] { (0.0, -0.4), (0.26, -0.06), (0.0, 0.28), (-0.26, -0.06) }; var c = (0.0, -0.1);
                        foreach (var (col, a, b2) in new[] { ("#ff5a4e", 0, 1), ("#ffc21a", 1, 2), ("#3d8bff", 2, 3), ("#3cc46e", 3, 0) }) { ctx.beginPath(); ctx.moveTo(c.Item1 * s, c.Item2 * s); ctx.lineTo(q[a].Item1 * s, q[a].Item2 * s); ctx.lineTo(q[b2].Item1 * s, q[b2].Item2 * s); ctx.closePath(); ctx.fillStyle = col; ctx.fill(); }
                        ctx.beginPath(); for (int i = 0; i < q.Length; i++) { if (i > 0) ctx.lineTo(q[i].Item1 * s, q[i].Item2 * s); else ctx.moveTo(q[i].Item1 * s, q[i].Item2 * s); } ctx.closePath(); ctx.lineWidth = lw; ctx.strokeStyle = INK; ctx.stroke();
                        ctx.beginPath(); ctx.moveTo(0, s * 0.28); ctx.quadraticCurveTo(s * 0.1, s * 0.36, 0, s * 0.46); ctx.stroke();
                        foreach (var yy in new[] { 0.35, 0.44 }) { ctx.beginPath(); ctx.ellipse(s * 0.03, yy * s, s * 0.05, s * 0.025, 0.5, 0, Math.PI * 2); @out("#ff7eb6"); }
                        break;
                    }
                case "🎈":
                    ctx.beginPath(); ctx.moveTo(0, s * 0.2); ctx.quadraticCurveTo(-s * 0.06, s * 0.32, s * 0.02, s * 0.46); ctx.lineWidth = lw; ctx.strokeStyle = INK; ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(0, -s * 0.08, s * 0.26, s * 0.3, 0, 0, Math.PI * 2); @out("#ff5a4e");
                    ctx.beginPath(); ctx.moveTo(-s * 0.05, s * 0.24); ctx.lineTo(s * 0.05, s * 0.24); ctx.lineTo(0, s * 0.2); ctx.closePath(); @out("#ff5a4e");
                    shine(-s * 0.1, -s * 0.2, s * 0.06, s * 0.035);
                    break;
                case "🧩":
                    {
                        ctx.beginPath(); double h = s * 0.28;
                        ctx.moveTo(-h, -h); ctx.lineTo(-s * 0.08, -h); ctx.arc(0, -h, s * 0.08, Math.PI, 0); ctx.lineTo(h, -h); ctx.lineTo(h, -s * 0.08); ctx.arc(h, 0, s * 0.08, -Math.PI / 2, Math.PI / 2); ctx.lineTo(h, h); ctx.lineTo(-h, h); ctx.closePath(); @out("#3cc46e");
                        shine(-h * 0.5, -h * 0.5, s * 0.06, s * 0.035);
                        break;
                    }
                case "🪀":
                    ctx.beginPath(); ctx.moveTo(0, -s * 0.44); ctx.lineTo(0, -s * 0.06); ctx.lineWidth = lw; ctx.strokeStyle = INK; ctx.stroke();
                    ctx.beginPath(); ctx.arc(0, s * 0.1, s * 0.3, 0, Math.PI * 2); @out("#a066ff");
                    ctx.beginPath(); ctx.arc(0, s * 0.1, s * 0.12, 0, Math.PI * 2); @out("#ffc21a");
                    break;
                case "🎨":
                    ctx.beginPath(); ctx.ellipse(0, 0, s * 0.42, s * 0.32, -0.2, 0, Math.PI * 2); @out("#f2d3a0");
                    ctx.beginPath(); ctx.arc(s * 0.12, s * 0.12, s * 0.07, 0, Math.PI * 2); ctx.fillStyle = "#fffdf7"; ctx.fill(); ctx.stroke();
                    foreach (var (c, dx, dy) in new[] { ("#ff5a4e", -0.24, -0.06), ("#ffc21a", -0.1, -0.18), ("#3cc46e", 0.08, -0.18), ("#3d8bff", 0.24, -0.06), ("#a066ff", -0.18, 0.12) }) { ctx.beginPath(); ctx.arc(dx * s, dy * s, s * 0.065, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); }
                    break;
                case "🚲":
                    ctx.lineWidth = lw; ctx.strokeStyle = INK;
                    foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(sd * s * 0.24, s * 0.12, s * 0.17, 0, Math.PI * 2); ctx.lineWidth = lw * 1.6; ctx.stroke(); }
                    ctx.beginPath(); ctx.moveTo(-s * 0.24, s * 0.12); ctx.lineTo(-s * 0.04, -s * 0.12); ctx.lineTo(s * 0.16, -s * 0.12); ctx.lineTo(s * 0.24, s * 0.12); ctx.moveTo(-s * 0.04, -s * 0.12); ctx.lineTo(s * 0.02, s * 0.12); ctx.lineTo(s * 0.16, -s * 0.12); ctx.lineWidth = lw * 1.5; ctx.strokeStyle = "#3d8bff"; ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(-s * 0.1, -s * 0.18); ctx.lineTo(s * 0.02, -s * 0.18); ctx.moveTo(s * 0.16, -s * 0.12); ctx.lineTo(s * 0.12, -s * 0.24); ctx.lineTo(s * 0.22, -s * 0.24); ctx.lineWidth = lw * 1.4; ctx.strokeStyle = INK; ctx.stroke();
                    break;
                case "🌻":
                    ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(0, s * 0.46); ctx.lineWidth = lw * 1.8; ctx.strokeStyle = "#3cb46e"; ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(s * 0.1, s * 0.3, s * 0.1, s * 0.04, -0.5, 0, Math.PI * 2); @out("#58c46a");
                    for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6; ctx.beginPath(); ctx.ellipse(Math.cos(a) * s * 0.2, -s * 0.08 + Math.sin(a) * s * 0.2, s * 0.09, s * 0.045, a, 0, Math.PI * 2); @out("#ffc21a"); }
                    ctx.beginPath(); ctx.arc(0, -s * 0.08, s * 0.14, 0, Math.PI * 2); @out("#7a4a2c"); face(-s * 0.08, s * 0.05);
                    break;
                case "🍅":
                    ctx.beginPath(); ctx.ellipse(0, s * 0.04, s * 0.36, s * 0.3, 0, 0, Math.PI * 2); @out("#ff5a4e");
                    shine(-s * 0.16, -s * 0.06, s * 0.07, s * 0.04);
                    ctx.beginPath(); for (int k = 0; k < 10; k++) { double a = -Math.PI / 2 + k * Math.PI / 5, r = k % 2 == 1 ? s * 0.05 : s * 0.15; ctx.lineTo(Math.cos(a) * r, -s * 0.24 + Math.sin(a) * r * 0.6); } ctx.closePath(); @out("#3cb46e");
                    break;
                case "🌷":
                    ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(0, s * 0.46); ctx.lineWidth = lw * 1.8; ctx.strokeStyle = "#3cb46e"; ctx.stroke();
                    foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(sd * s * 0.1, s * 0.32, s * 0.05, s * 0.15, sd * 0.4, 0, Math.PI * 2); @out("#58c46a"); }
                    ctx.beginPath(); ctx.moveTo(-s * 0.2, -s * 0.3); ctx.lineTo(-s * 0.1, -s * 0.18); ctx.lineTo(0, -s * 0.32); ctx.lineTo(s * 0.1, -s * 0.18); ctx.lineTo(s * 0.2, -s * 0.3); ctx.quadraticCurveTo(s * 0.24, s * 0.06, 0, s * 0.06); ctx.quadraticCurveTo(-s * 0.24, s * 0.06, -s * 0.2, -s * 0.3); @out("#ff7eb6");
                    break;
                case "🍒":
                    foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(sd * s * 0.17, s * 0.1); ctx.quadraticCurveTo(sd * s * 0.12, -s * 0.2, s * 0.06, -s * 0.36); ctx.lineWidth = lw * 1.2; ctx.strokeStyle = "#4f8f3a"; ctx.stroke(); }
                    foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(sd * s * 0.18, s * 0.18, s * 0.17, 0, Math.PI * 2); @out("#e8304a"); shine(sd * s * 0.18 - s * 0.06, s * 0.12, s * 0.045, s * 0.03); }
                    ctx.beginPath(); ctx.ellipse(s * 0.18, -s * 0.33, s * 0.13, s * 0.06, 0.3, 0, Math.PI * 2); @out("#58c46a");
                    break;
                case "🫐":
                    foreach (var (dx, dy) in new[] { (-0.17, 0.12), (0.17, 0.12), (0.0, -0.14) }) { ctx.beginPath(); ctx.arc(dx * s, dy * s, s * 0.18, 0, Math.PI * 2); @out("#5a78e0"); starPath(dx * s, dy * s, s * 0.07); ctx.fillStyle = "#34489c"; ctx.fill(); shine(dx * s - s * 0.08, dy * s - s * 0.07, s * 0.04, s * 0.025); }
                    break;
                case "🍬":
                    foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(sd * s * 0.16, 0); ctx.lineTo(sd * s * 0.42, -s * 0.17); ctx.quadraticCurveTo(sd * s * 0.34, 0, sd * s * 0.42, s * 0.17); ctx.closePath(); @out("#ffb3d4"); }
                    ctx.beginPath(); ctx.arc(0, 0, s * 0.22, 0, Math.PI * 2); @out("#ff6fae"); ctx.save(); ctx.clip(); for (int k = -1; k <= 1; k++) { ctx.beginPath(); ctx.moveTo(k * s * 0.16 - s * 0.1, -s * 0.25); ctx.lineTo(k * s * 0.16 + s * 0.1, s * 0.25); ctx.lineWidth = s * 0.06; ctx.strokeStyle = "#ffffff"; ctx.stroke(); } ctx.restore();
                    break;
                default: return false;
            }
            return true;
        }

        public static readonly Dictionary<string, (string k, string c)> VEHICLE_BY_EMOJI = new Dictionary<string, (string, string)> {
            { "🚗", ("car", "#ff5a4e") }, { "🚌", ("bus", "#ffc21a") }, { "🚜", ("tractor", "#3cb46e") }, { "✈️", ("plane", "#3d8bff") }, { "🚒", ("fire", "#e53935") },
            { "🚑", ("ambulance", "#ffffff") }, { "🚓", ("police", "#ffffff") }, { "🚛", ("truck", "#ff8a2a") }, { "🏍️", ("moto", "#ff5a4e") }, { "🚁", ("heli", "#ff8a2a") } };
        public static readonly Dictionary<string, string> PIC_BY_EMOJI = new Dictionary<string, string> { { "🚀", "Raketa" }, { "❤️", "Srdíčko" }, { "☀️", "Sluníčko" }, { "🍄", "Hříbek" }, { "🌳", "Strom" } };

        /// <summary>Any thing by its emoji: a drawn animal, vehicle or object, the emoji only as a last resort.</summary>
        public static void itemArt(string e, double x, double y, double s)
        {
            if (ART_BY_EMOJI.ContainsKey(e)) { animalArt(e, x, y, s); return; }
            if (VEHICLE_BY_EMOJI.TryGetValue(e, out var v)) { drawVehicle(v.k, x, y + s * 0.3, s * 1.05, new VOpt { face = 1, col = v.c, air = v.k == "plane" || v.k == "heli" }); return; }
            if (PIC_BY_EMOJI.TryGetValue(e, out var pic) && drawlearn != null && drawlearn.art(pic, x, y, s)) return;
            foodArt(e, x, y, s);
        }

        /// <summary>A dark silhouette of a drawn animal, for Stíny (rendered once into a small layer).</summary>
        static readonly Dictionary<string, Img> artSilCache = new Dictionary<string, Img>();
        public static Img artSilhouette(string e, double size)
        {
            string key = e + "|" + Math.round(size) + "|" + DPR;
            if (artSilCache.TryGetValue(key, out var c)) return c;
            int S = (int)Math.ceil(size * 1.3 * DPR);
            var layer = new Layer(S, S);
            var main = ctx; ctx = layer.x;
            try { ctx.ResetState(); ctx.setTransform(DPR, 0, 0, DPR, 0, 0); Scenes.critter(e, S / DPR / 2, S / DPR / 2, size); }
            finally { ctx.ResetState(); ctx = main; }
            layer.Freeze();
            c = new Img { tex = layer.tex, premul = true, width = S, height = S, d = S / DPR, sil = true };
            if (artSilCache.Count > 60) artSilCache.Clear();
            artSilCache[key] = c;
            return c;
        }

        /// <summary>A small picture painted once and then reused as an image.</summary>
        static readonly Dictionary<string, Img> picCache = new Dictionary<string, Img>();
        public static Img artPic(string name, double w, double h, Action paint)
        {
            string key = name + "|" + Math.round(w) + "|" + Math.round(h) + "|" + DPR;
            if (picCache.TryGetValue(key, out var c)) return c;
            var layer = new Layer((int)Math.ceil(w * DPR), (int)Math.ceil(h * DPR)); var main = ctx; ctx = layer.x;
            try { ctx.ResetState(); ctx.setTransform(DPR, 0, 0, DPR, 0, 0); paint(); }
            finally { ctx.ResetState(); ctx = main; }
            layer.Freeze(); if (picCache.Count > 40) { foreach (var o in picCache.Values) (o as Layer)?.Release(); picCache.Clear(); }
            return picCache[key] = layer;
        }

        public static void foodArt(string e, double x, double y, double s)
        {
            var pic = Emoji.Food(Emoji.Key(e));
            if (pic != null) { ctx.drawImage(pic, x - s * 0.52, y - s * 0.52, s * 1.04, s * 1.04); return; }
            double lw = Math.max(2.5, s * 0.035);
            Action<string> @out = fill => { ctx.fillStyle = fill; ctx.fill(); ctx.lineWidth = lw * 0.7; ctx.strokeStyle = shade(fill, -0.16); ctx.lineJoin = "round"; ctx.stroke(); };
            ctx.save(); ctx.translate(x, y);
            switch (e)
            {
                case "🦴":
                    ctx.rotate(-0.4);
                    rrect(ctx, -s * 0.3, -s * 0.08, s * 0.6, s * 0.16, s * 0.06); @out("#fff6e5");
                    foreach (var (dx, dy) in new[] { (-0.33, -0.1), (-0.33, 0.1), (0.33, -0.1), (0.33, 0.1) }) { ctx.beginPath(); ctx.arc(dx * s, dy * s, s * 0.1, 0, Math.PI * 2); @out("#fff6e5"); }
                    rrect(ctx, -s * 0.3, -s * 0.06, s * 0.6, s * 0.12, s * 0.05); ctx.fillStyle = "#fff6e5"; ctx.fill();
                    break;
                case "🥛":
                    ctx.beginPath(); ctx.moveTo(-s * 0.22, -s * 0.34); ctx.lineTo(s * 0.22, -s * 0.34); ctx.lineTo(s * 0.17, s * 0.36); ctx.lineTo(-s * 0.17, s * 0.36); ctx.closePath(); @out("#e8f6ff");
                    ctx.beginPath(); ctx.moveTo(-s * 0.2, -s * 0.18); ctx.lineTo(s * 0.2, -s * 0.18); ctx.lineTo(s * 0.17, s * 0.34); ctx.lineTo(-s * 0.17, s * 0.34); ctx.closePath(); ctx.fillStyle = "#ffffff"; ctx.fill();
                    ctx.fillStyle = "rgba(255,255,255,.7)"; ctx.fillRect(-s * 0.15, -s * 0.3, s * 0.05, s * 0.55);
                    break;
                case "🥕":
                    ctx.rotate(0.5);
                    foreach (var (dx, r) in new[] { (-0.06, -0.3), (0.0, 0.0), (0.06, 0.3) }) { ctx.save(); ctx.translate(dx * s, -s * 0.32); ctx.rotate(r); ctx.beginPath(); ctx.ellipse(0, -s * 0.08, s * 0.05, s * 0.12, 0, 0, Math.PI * 2); @out("#3cb46e"); ctx.restore(); }
                    ctx.beginPath(); ctx.moveTo(-s * 0.13, -s * 0.28); ctx.quadraticCurveTo(0, -s * 0.34, s * 0.13, -s * 0.28); ctx.lineTo(0, s * 0.42); ctx.closePath(); @out("#ff8a2a");
                    ctx.strokeStyle = "rgba(43,35,64,.35)"; ctx.lineWidth = lw * 0.6; foreach (var yy in new[] { -0.12, 0.04, 0.2 }) { ctx.beginPath(); ctx.moveTo(-s * 0.06, yy * s); ctx.lineTo(s * 0.02, yy * s); ctx.stroke(); }
                    break;
                case "🍌":
                    ctx.beginPath(); ctx.arc(-s * 0.05, -s * 0.2, s * 0.42, 0.25 * Math.PI, 0.85 * Math.PI); ctx.lineWidth = s * 0.2 + lw * 2; ctx.strokeStyle = "#a8821a"; ctx.lineCap = "round"; ctx.stroke();
                    ctx.lineWidth = s * 0.2; ctx.strokeStyle = "#ffd23f"; ctx.stroke();
                    ctx.beginPath(); ctx.arc(-s * 0.05, -s * 0.2, s * 0.38, 0.32 * Math.PI, 0.7 * Math.PI); ctx.lineWidth = s * 0.05; ctx.strokeStyle = "rgba(255,255,255,.5)"; ctx.stroke();
                    break;
                case "🧀":
                    ctx.beginPath(); ctx.moveTo(-s * 0.38, s * 0.24); ctx.lineTo(s * 0.38, s * 0.24); ctx.lineTo(s * 0.38, -s * 0.06); ctx.lineTo(-s * 0.38, s * 0.04); ctx.closePath(); @out("#ffd23f");
                    ctx.beginPath(); ctx.moveTo(-s * 0.38, s * 0.04); ctx.lineTo(s * 0.38, -s * 0.06); ctx.lineTo(s * 0.1, -s * 0.26); ctx.closePath(); @out("#ffe37a");
                    ctx.fillStyle = "#f2b900"; foreach (var (dx, dy, r) in new[] { (-0.18, 0.13, 0.06), (0.12, 0.1, 0.05), (0.26, 0.17, 0.035) }) { ctx.beginPath(); ctx.arc(dx * s, dy * s, r * s, 0, Math.PI * 2); ctx.fill(); }
                    break;
                case "🍯":
                    ctx.beginPath(); ctx.ellipse(0, s * 0.06, s * 0.32, s * 0.3, 0, 0, Math.PI * 2); @out("#f2a33a");
                    rrect(ctx, -s * 0.22, -s * 0.34, s * 0.44, s * 0.12, s * 0.04); @out("#c8742f");
                    rrect(ctx, -s * 0.2, -s * 0.02, s * 0.4, s * 0.16, s * 0.04); @out("#fff6e5");
                    ctx.font = $"800 {Math.round(s * 0.12)}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText("MED", 0, s * 0.065);
                    ctx.beginPath(); ctx.moveTo(-s * 0.1, -s * 0.22); ctx.quadraticCurveTo(-s * 0.12, -s * 0.1, -s * 0.08, -s * 0.06); ctx.lineWidth = s * 0.05; ctx.strokeStyle = "#ffb020"; ctx.stroke();
                    break;
                case "🌽":
                    ctx.rotate(0.35);
                    ctx.beginPath(); ctx.ellipse(0, -s * 0.04, s * 0.15, s * 0.36, 0, 0, Math.PI * 2); @out("#ffd23f");
                    ctx.fillStyle = "#f2b900"; for (int r = -4; r <= 4; r++) foreach (var c in new[] { -1, 0, 1 }) { ctx.beginPath(); ctx.arc(c * s * 0.07, r * s * 0.07 - s * 0.04, s * 0.025, 0, Math.PI * 2); ctx.fill(); }
                    foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(0, s * 0.42); ctx.quadraticCurveTo(sd * s * 0.3, s * 0.1, sd * s * 0.12, -s * 0.2); ctx.quadraticCurveTo(sd * s * 0.08, s * 0.1, 0, s * 0.42); @out("#58b85c"); }
                    break;
                case "🌿":
                    foreach (var (r, h, c) in new[] { (-0.45, 0.42, "#3cb46e"), (0.0, 0.5, "#58c46a"), (0.45, 0.4, "#3cb46e"), (-0.2, 0.35, "#7fd27a"), (0.22, 0.36, "#7fd27a") }) { ctx.save(); ctx.translate(0, s * 0.35); ctx.rotate(r); ctx.beginPath(); ctx.moveTo(-s * 0.05, 0); ctx.quadraticCurveTo(-s * 0.04, -h * s * 0.6, 0, -h * s); ctx.quadraticCurveTo(s * 0.04, -h * s * 0.6, s * 0.05, 0); ctx.closePath(); @out(c); ctx.restore(); }
                    break;
                case "🌰":
                    ctx.beginPath(); ctx.ellipse(0, s * 0.08, s * 0.22, s * 0.26, 0, 0, Math.PI * 2); @out("#b5733a");
                    ctx.beginPath(); ctx.ellipse(0, -s * 0.13, s * 0.26, s * 0.13, 0, Math.PI, Math.PI * 2); ctx.closePath(); @out("#7a4a2c");
                    ctx.beginPath(); ctx.moveTo(0, -s * 0.26); ctx.lineTo(s * 0.04, -s * 0.36); ctx.lineWidth = lw * 1.4; ctx.strokeStyle = INK; ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(-s * 0.08, s * 0.04, s * 0.05, s * 0.09, 0, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,255,255,.3)"; ctx.fill();
                    break;
                case "🎋":
                    ctx.rotate(0.25);
                    rrect(ctx, -s * 0.07, -s * 0.42, s * 0.14, s * 0.84, s * 0.05); @out("#7fcf5a");
                    ctx.strokeStyle = INK; ctx.lineWidth = lw; foreach (var yy in new[] { -0.16, 0.12 }) { ctx.beginPath(); ctx.moveTo(-s * 0.08, yy * s); ctx.lineTo(s * 0.08, yy * s); ctx.stroke(); }
                    foreach (var (dy, sd) in new[] { (-0.18, 1), (0.1, -1) }) { ctx.save(); ctx.translate(sd * s * 0.06, dy * s); ctx.rotate(sd * -0.7); ctx.beginPath(); ctx.ellipse(sd * s * 0.14, 0, s * 0.16, s * 0.05, 0, 0, Math.PI * 2); @out("#3cb46e"); ctx.restore(); }
                    break;
                case "🌸":
                    for (int k = 0; k < 5; k++) { double a = k * Math.PI * 0.4 - Math.PI / 2; ctx.beginPath(); ctx.arc(Math.cos(a) * s * 0.18, Math.sin(a) * s * 0.18, s * 0.15, 0, Math.PI * 2); @out("#ff9ac8"); }
                    ctx.beginPath(); ctx.arc(0, 0, s * 0.11, 0, Math.PI * 2); @out("#ffd23f");
                    break;
                case "🐟": ctx.restore(); animalArt("🐟", x, y, s); return;
                default:
                    if (!moreArt(e, s, lw, @out)) { ctx.restore(); emoji(e, x, y, s * 0.8); return; }
                    break;
            }
            ctx.restore();
        }

        // ---------- Crayons: palette pieces and a textured crayon line ----------
        public static void drawCrayon(double x, double y, double w, double h, string color, bool raised, string[] stripes = null)
        {
            double yy = y - (raised ? h * 0.2 : 0), top = -h / 2 + h * 0.28, bh = h * 0.72;
            ctx.save(); ctx.translate(x, yy);
            ctx.fillStyle = "rgba(43,35,64,.15)"; rrect(ctx, -w / 2 + 2, top + 4, w, bh, w * 0.2); ctx.fill();
            Func<Paint> fillBody = () =>
            {
                if (stripes != null) { var g = ctx.createLinearGradient(0, -h / 2, 0, h / 2); for (int i = 0; i < stripes.Length; i++) { g.addColorStop((double)i / stripes.Length, stripes[i]); g.addColorStop((double)(i + 1) / stripes.Length - 0.001, stripes[i]); } return g; }
                return color;
            };
            ctx.beginPath(); ctx.moveTo(-w * 0.42, top + 1); ctx.lineTo(-w * 0.12, -h / 2 + 2); ctx.quadraticCurveTo(0, -h / 2 - 2, w * 0.12, -h / 2 + 2); ctx.lineTo(w * 0.42, top + 1); ctx.closePath();
            ctx.fillStyle = fillBody(); ctx.fill(); ctx.lineWidth = 1.5; ctx.strokeStyle = stripes == null ? shade(color, -0.2) : "rgba(43,35,64,.25)"; ctx.lineJoin = "round"; ctx.stroke();
            rrect(ctx, -w / 2, top, w, bh, w * 0.2); ctx.fillStyle = fillBody(); ctx.fill(); ctx.stroke();
            ctx.fillStyle = "rgba(255,255,255,.4)"; ctx.fillRect(-w / 2 + 1.5, top + bh * 0.28, w - 3, bh * 0.44);
            ctx.strokeStyle = "rgba(43,35,64,.4)"; ctx.lineWidth = 1.5;
            foreach (var k in new[] { 0.28, 0.72 }) { ctx.beginPath(); ctx.moveTo(-w / 2 + 1, top + bh * k); ctx.lineTo(w / 2 - 1, top + bh * k); ctx.stroke(); }
            ctx.fillStyle = "rgba(255,255,255,.45)"; rrect(ctx, -w * 0.32, top + 4, w * 0.16, bh * 0.2, w * 0.08); ctx.fill();
            ctx.restore();
        }

        public static void crayonLine(Ctx c, double x0, double y0, double x1, double y1, double wdt, string color)
        {
            c.lineCap = "round"; c.lineJoin = "round"; c.strokeStyle = color;
            c.globalAlpha = 0.88; c.lineWidth = wdt; c.beginPath(); c.moveTo(x0, y0); c.lineTo(x1, y1); c.stroke();
            double dx = x1 - x0, dy = y1 - y0, d = Math.hypot(dx, dy); if (d == 0) d = 1; double nx = -dy / d, ny = dx / d;
            c.globalAlpha = 0.35; c.lineWidth = wdt * 0.28;
            foreach (var k in new[] { -0.38, 0.38 }) { double j = (Math.random() - 0.5) * wdt * 0.12; c.beginPath(); c.moveTo(x0 + nx * (wdt * k + j), y0 + ny * (wdt * k + j)); c.lineTo(x1 + nx * (wdt * k + j), y1 + ny * (wdt * k + j)); c.stroke(); }
            c.globalAlpha = 0.5; c.fillStyle = "#ffffff";
            for (int k = 0; k < Math.max(1, d / 6); k++) { double q = Math.random(), off = (Math.random() - 0.5) * wdt * 0.8; c.fillRect(x0 + dx * q + nx * off, y0 + dy * q + ny * off, 1.6, 1.6); }
            c.globalAlpha = 1;
        }

        // ---------- Hand-drawn vehicles (Autíčka and Značky aut). Local units are the vehicle length L, ground at y = 0 ----------
        const double P2 = Math.PI * 2;
        public static void drawVehicle(string kind, double x, double y, double L, VOpt o = null)
        {
            o = o ?? new VOpt();
            if (realVehicle(kind, x, y, L, o.col ?? "#d32f2f", o.light, o.rot, o.face == 0 ? 1 : o.face, o.air)) return;
            if (kind == "bus") { realBus(x, y, L, o.col ?? "#f2b705", o.light, o.rot, o.face == 0 ? 1 : o.face); return; }
            if (kind == "car" || kind == "suv" || kind == "police")
            {
                // passenger cars are drawn realistically
                string rk = kind == "suv" ? "suv" : kind == "police" ? "sedan" : (o.seed % 2 < 1 ? "hatch" : "sedan");
                realCar(rk, x, y, L, kind == "police" ? "#f4f6f8" : (o.col ?? "#d7263d"), o.light, o.rot, o.face == 0 ? 1 : o.face, kind == "police");
                return;
            }
            double f = o.face == 0 ? 1 : o.face, lw = Math.max(2.5, L * 0.011), rot = o.rot; string col = o.col ?? "#ff5a4e";
            bool blink = ((t + o.seed) % 3.4) < 0.12, flash = o.light && Math.sin(t * 18) > 0;
            ctx.save(); ctx.translate(x, y); ctx.scale(f, 1); ctx.lineJoin = "round"; ctx.lineCap = "round";
            Func<double, double> U2 = v => v * L;
            Action<string, double> fillStroke = (fill, w) => { ctx.fillStyle = fill; ctx.fill(); ctx.lineWidth = w > 0 ? w : lw; ctx.strokeStyle = INK; ctx.stroke(); };
            Action<double, double, double, double, double, string, double> box = (x0, y0, w, h, r, fill, w2) => { rrect(ctx, U2(x0), U2(y0), U2(w), U2(h), U2(r)); fillStroke(fill, w2); };
            Action<(double, double)[], string, double> poly = (pts, fill, w2) => { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(U2(pts[i].Item1), U2(pts[i].Item2)); else ctx.moveTo(U2(pts[i].Item1), U2(pts[i].Item2)); } ctx.closePath(); fillStroke(fill, w2); };
            Action<double, double, double, double> shine = (x0, y0, w, h) => { ctx.fillStyle = "rgba(255,255,255,.28)"; rrect(ctx, U2(x0), U2(y0), U2(w), U2(h), U2(Math.min(w, h) / 2)); ctx.fill(); };
            const string glass = "#cfeeff";
            Action<double, double, double> eyes = (cx, cy, r) =>
            {
                foreach (var dx in new[] { -1, 1 })
                {
                    double ex = U2(cx + dx * r * 1.15), ey = U2(cy);
                    ctx.beginPath(); ctx.ellipse(ex, ey, U2(r), blink ? U2(r) * 0.15 : U2(r) * 1.15, 0, 0, P2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = lw * 0.6; ctx.strokeStyle = INK; ctx.stroke();
                    if (!blink) { ctx.beginPath(); ctx.arc(ex + U2(r) * 0.3, ey + U2(r) * 0.1, U2(r) * 0.55, 0, P2); ctx.fillStyle = INK; ctx.fill(); ctx.beginPath(); ctx.arc(ex + U2(r) * 0.45, ey - U2(r) * 0.15, U2(r) * 0.2, 0, P2); ctx.fillStyle = "#fff"; ctx.fill(); }
                }
            };
            Action<double, double> wheel = (cx, r) =>
            {
                double X = U2(cx), Y = -U2(r), R = U2(r);
                ctx.beginPath(); ctx.arc(X, Y, R, 0, P2); ctx.fillStyle = "#2b2340"; ctx.fill();
                ctx.beginPath(); ctx.arc(X, Y, R * 0.58, 0, P2); ctx.fillStyle = "#d5dae3"; ctx.fill();
                ctx.strokeStyle = "#8f97a8"; ctx.lineWidth = Math.max(1.5, R * 0.13);
                for (int k = 0; k < 5; k++) { double a = rot + k * P2 / 5; ctx.beginPath(); ctx.moveTo(X + Math.cos(a) * R * 0.16, Y + Math.sin(a) * R * 0.16); ctx.lineTo(X + Math.cos(a) * R * 0.5, Y + Math.sin(a) * R * 0.5); ctx.stroke(); }
                ctx.beginPath(); ctx.arc(X, Y, R * 0.15, 0, P2); ctx.fillStyle = "#6b7280"; ctx.fill();
            };
            Action<double, double, double, double> lamp = (cx, cy, rx, ry) =>
            {
                if (o.light) { ctx.beginPath(); ctx.ellipse(U2(cx + 0.04), U2(cy), U2(rx * 4), U2(ry * 2.4), 0, 0, P2); ctx.fillStyle = "rgba(255,240,150,.35)"; ctx.fill(); }
                ctx.beginPath(); ctx.ellipse(U2(cx), U2(cy), U2(rx), U2(ry), 0, 0, P2); fillStroke(o.light ? "#fff6b0" : "#ffe37a", lw * 0.6);
            };
            Action<double, double, double, string, string> beacon = (cx, cy, w, c1, c2) => { box(cx - w / 2, cy, w, 0.045, 0.02, flash ? c1 : (o.light ? c2 : "#ffb4b4"), lw * 0.7); if (flash) { ctx.beginPath(); ctx.arc(U2(cx), U2(cy), U2(0.09), 0, P2); ctx.fillStyle = c1 == "#3d8bff" ? "rgba(61,139,255,.3)" : "rgba(255,90,78,.3)"; ctx.fill(); } };
            Action<string, double, double, double, string> label = (s, cx, cy, size, color) => { ctx.save(); ctx.translate(U2(cx), U2(cy)); ctx.scale(f, 1); ctx.font = $"800 {Math.round(U2(size))}px \"Baloo 2\""; ctx.fillStyle = color; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(s, 0, 0); ctx.restore(); };
            if (!o.air) { ctx.fillStyle = "rgba(43,35,64,.18)"; ctx.beginPath(); ctx.ellipse(0, 0, U2(0.52), U2(0.035), 0, 0, P2); ctx.fill(); }

            if (kind == "car" || kind == "police" || kind == "suv")
            {
                bool suv = kind == "suv"; double top = suv ? -0.5 : -0.46, bodyTop = suv ? -0.33 : -0.3;
                poly(suv ? new[] { (-0.44, bodyTop + 0.01), (-0.42, top), (0.14, top), (0.3, bodyTop + 0.01) } : new[] { (-0.33, bodyTop + 0.01), (-0.24, top), (0.12, top), (0.29, bodyTop + 0.01) }, col, 0);
                box(-0.49, bodyTop, 0.98, suv ? 0.22 : 0.2, 0.07, col, 0);
                if (kind == "police") { ctx.save(); rrect(ctx, U2(-0.49), U2(bodyTop), U2(0.98), U2(0.2), U2(0.07)); ctx.clip(); ctx.fillStyle = "#1f4fa8"; ctx.fillRect(U2(-0.5), U2(-0.2), U2(1), U2(0.12)); ctx.restore(); rrect(ctx, U2(-0.49), U2(bodyTop), U2(0.98), U2(0.2), U2(0.07)); ctx.lineWidth = lw; ctx.strokeStyle = INK; ctx.stroke(); }
                shine(-0.42, bodyTop + 0.025, 0.6, 0.035);
                double wt = top + 0.03, wb = bodyTop - 0.012;
                if (suv) { poly(new[] { (-0.4, wb), (-0.39, wt), (-0.12, wt), (-0.12, wb) }, glass, lw * 0.8); poly(new[] { (-0.08, wb), (-0.08, wt), (0.12, wt), (0.25, wb) }, glass, lw * 0.8); }
                else { poly(new[] { (-0.27, wb), (-0.21, wt), (-0.06, wt), (-0.06, wb) }, glass, lw * 0.8); poly(new[] { (-0.02, wb), (-0.02, wt), (0.1, wt), (0.23, wb) }, glass, lw * 0.8); }
                eyes(suv ? 0.06 : 0.07, (wt + wb) / 2 + 0.005, 0.026);
                ctx.beginPath(); ctx.moveTo(U2(-0.04), U2(bodyTop + 0.01)); ctx.lineTo(U2(-0.04), U2(-0.12)); ctx.lineWidth = lw * 0.6; ctx.strokeStyle = "rgba(43,35,64,.5)"; ctx.stroke();
                box(-0.5, -0.13, 1.0, 0.045, 0.02, "#3a3350", lw * 0.6);
                lamp(0.47, bodyTop + 0.07, 0.022, 0.03);
                box(-0.495, bodyTop + 0.04, 0.025, 0.05, 0.01, "#ff5a4e", lw * 0.5);
                if (kind == "police") { box(-0.12, top - 0.05, 0.2, 0.05, 0.02, "#c9cfdb", lw * 0.7); box(-0.11, top - 0.045, 0.085, 0.04, 0.015, flash ? "#ff5a4e" : "#ffb4b4", lw * 0.5); box(-0.015, top - 0.045, 0.085, 0.04, 0.015, !flash && o.light ? "#3d8bff" : "#b4ccff", lw * 0.5); label("POLICIE", 0.18, -0.165, 0.06, "#ffffff"); }
                wheel(-0.3, 0.1); wheel(0.3, 0.1);
            }
            else if (kind == "bus")
            {
                box(-0.5, -0.5, 1.0, 0.42, 0.06, col, 0);
                ctx.fillStyle = "#ffffff"; ctx.fillRect(U2(-0.49), U2(-0.24), U2(0.98), U2(0.035));
                for (int i = 0; i < 4; i++) box(-0.45 + i * 0.165, -0.44, 0.13, 0.14, 0.03, glass, lw * 0.7);
                box(0.22, -0.43, 0.1, 0.33, 0.02, glass, lw * 0.7); ctx.beginPath(); ctx.moveTo(U2(0.27), U2(-0.43)); ctx.lineTo(U2(0.27), U2(-0.1)); ctx.lineWidth = lw * 0.6; ctx.strokeStyle = INK; ctx.stroke();
                box(0.35, -0.44, 0.13, 0.2, 0.03, glass, lw * 0.7); eyes(0.415, -0.35, 0.02);
                shine(-0.45, -0.485, 0.7, 0.03);
                box(-0.12, -0.54, 0.24, 0.045, 0.02, "#ffffff", lw * 0.6); label("ŠKOLA", 0, -0.517, 0.035, INK);
                lamp(0.485, -0.16, 0.018, 0.028);
                wheel(-0.31, 0.09); wheel(0.3, 0.09);
            }
            else if (kind == "fire" || kind == "truck")
            {
                string cab = kind == "fire" ? col : "#3d8bff", cargo = col;
                if (kind == "fire")
                {
                    box(-0.5, -0.36, 0.68, 0.28, 0.04, cargo, 0);
                    ctx.strokeStyle = "rgba(43,35,64,.35)"; ctx.lineWidth = lw * 0.6;
                    for (int i = 1; i < 4; i++) { ctx.beginPath(); ctx.moveTo(U2(-0.5 + i * 0.17), U2(-0.33)); ctx.lineTo(U2(-0.5 + i * 0.17), U2(-0.12)); ctx.stroke(); }
                    ctx.fillStyle = "#fff"; ctx.fillRect(U2(-0.49), U2(-0.2), U2(0.66), U2(0.03));
                    ctx.strokeStyle = "#d5dae3"; ctx.lineWidth = lw * 1.1;
                    foreach (var yy in new[] { -0.42, -0.38 }) { ctx.beginPath(); ctx.moveTo(U2(-0.47), U2(yy)); ctx.lineTo(U2(0.14), U2(yy)); ctx.stroke(); }
                    for (int i = 0; i <= 10; i++) { ctx.beginPath(); ctx.moveTo(U2(-0.47 + i * 0.061), U2(-0.42)); ctx.lineTo(U2(-0.47 + i * 0.061), U2(-0.38)); ctx.stroke(); }
                    box(-0.05, -0.38, 0.05, 0.03, 0.01, "#8f97a8", lw * 0.5);
                }
                else
                {
                    box(-0.5, -0.56, 0.66, 0.46, 0.03, cargo, 0);
                    ctx.fillStyle = "rgba(255,255,255,.75)"; ctx.fillRect(U2(-0.49), U2(-0.4), U2(0.64), U2(0.05));
                    shine(-0.46, -0.54, 0.5, 0.03);
                }
                box(0.16, -0.46, 0.34, 0.38, 0.06, cab, 0);
                box(0.29, -0.42, 0.17, 0.15, 0.03, glass, lw * 0.75); eyes(0.375, -0.345, 0.022);
                shine(0.19, -0.44, 0.08, 0.03);
                if (kind == "fire") beacon(0.33, -0.5, 0.16, "#3d8bff", "#3d8bff");
                box(0.15, -0.13, 0.36, 0.045, 0.02, "#3a3350", lw * 0.6);
                lamp(0.485, -0.2, 0.018, 0.028);
                wheel(-0.36, 0.085); wheel(-0.15, 0.085); wheel(0.33, 0.085);
            }
            else if (kind == "ambulance")
            {
                box(-0.5, -0.44, 0.82, 0.36, 0.05, col, 0);
                poly(new[] { (0.3, -0.44), (0.4, -0.44), (0.5, -0.24), (0.5, -0.09), (0.3, -0.09) }, col, 0);
                poly(new[] { (0.33, -0.41), (0.39, -0.41), (0.46, -0.26), (0.33, -0.26) }, glass, lw * 0.75); eyes(0.385, -0.335, 0.02);
                ctx.fillStyle = "#ff5a4e"; ctx.fillRect(U2(-0.49), U2(-0.22), U2(0.98), U2(0.04));
                ctx.fillRect(U2(-0.16), U2(-0.37), U2(0.12), U2(0.035)); ctx.fillRect(U2(-0.118), U2(-0.41), U2(0.035), U2(0.12));
                box(-0.14, -0.48, 0.14, 0.045, 0.02, flash ? "#3d8bff" : (o.light ? "#ff5a4e" : "#b4ccff"), lw * 0.7);
                lamp(0.485, -0.17, 0.016, 0.026);
                box(-0.5, -0.13, 1.0, 0.045, 0.02, "#3a3350", lw * 0.6);
                wheel(-0.3, 0.095); wheel(0.3, 0.095);
            }
            else if (kind == "tractor")
            {
                box(-0.05, -0.37, 0.5, 0.23, 0.05, col, 0);
                ctx.strokeStyle = "rgba(43,35,64,.45)"; ctx.lineWidth = lw * 0.6;
                for (int i = 0; i < 4; i++) { ctx.beginPath(); ctx.moveTo(U2(0.4 + i * 0.012), U2(-0.33)); ctx.lineTo(U2(0.4 + i * 0.012), U2(-0.18)); ctx.stroke(); }
                box(0.3, -0.58, 0.04, 0.22, 0.01, "#6b7280", lw * 0.7);
                box(-0.42, -0.7, 0.4, 0.52, 0.05, col, 0);
                box(-0.38, -0.66, 0.32, 0.27, 0.04, glass, lw * 0.75); eyes(-0.22, -0.53, 0.03);
                box(-0.47, -0.75, 0.5, 0.055, 0.02, "#3a3350", lw * 0.6);
                ctx.beginPath(); ctx.arc(U2(-0.22), U2(-0.21), U2(0.25), Math.PI * 1.05, Math.PI * 1.95); ctx.lineWidth = lw * 2.4; ctx.strokeStyle = INK; ctx.stroke(); ctx.lineWidth = lw * 1.4; ctx.strokeStyle = col; ctx.stroke();
                lamp(0.45, -0.3, 0.015, 0.025);
                wheel(-0.22, 0.21); wheel(0.32, 0.1);
            }
            else if (kind == "moto")
            {
                ctx.beginPath(); ctx.moveTo(U2(-0.1), U2(-0.14)); ctx.lineTo(U2(-0.4), U2(-0.17)); ctx.lineWidth = lw * 1.8; ctx.strokeStyle = "#b8bec9"; ctx.stroke();
                ctx.beginPath(); ctx.moveTo(U2(0.27), U2(-0.23)); ctx.lineTo(U2(0.32), U2(-0.12)); ctx.moveTo(U2(0.27), U2(-0.23)); ctx.lineTo(U2(0.2), U2(-0.4)); ctx.lineWidth = lw * 1.4; ctx.strokeStyle = INK; ctx.stroke();
                box(-0.12, -0.55, 0.15, 0.3, 0.06, "#3d8bff", 0);
                ctx.beginPath(); ctx.moveTo(U2(0.0), U2(-0.47)); ctx.lineTo(U2(0.2), U2(-0.4)); ctx.lineWidth = lw * 1.8; ctx.strokeStyle = "#3d8bff"; ctx.stroke();
                poly(new[] { (-0.24, -0.23), (0.08, -0.31), (0.27, -0.22), (0.12, -0.14), (-0.2, -0.14) }, col, 0);
                shine(-0.12, -0.28, 0.2, 0.025);
                ctx.beginPath(); ctx.arc(U2(-0.03), U2(-0.63), U2(0.1), 0, P2); fillStroke("#ffc21a", 0);
                ctx.beginPath(); ctx.ellipse(U2(0.02), U2(-0.62), U2(0.065), U2(0.05), 0, 0, P2); fillStroke(glass, lw * 0.6); eyes(0.03, -0.62, 0.016);
                lamp(0.29, -0.25, 0.018, 0.026);
                wheel(-0.3, 0.13); wheel(0.32, 0.13);
            }
            else if (kind == "plane")
            {
                poly(new[] { (-0.48, -0.24), (-0.42, -0.46), (-0.33, -0.46), (-0.3, -0.27) }, col, 0);
                ctx.beginPath(); ctx.ellipse(0, U2(-0.22), U2(0.48), U2(0.1), 0, 0, P2); fillStroke("#f4f7fb", 0);
                ctx.fillStyle = col; ctx.fillRect(U2(-0.44), U2(-0.2), U2(0.86), U2(0.025));
                for (int i = 0; i < 7; i++) { ctx.beginPath(); ctx.arc(U2(-0.28 + i * 0.075), U2(-0.24), U2(0.017), 0, P2); fillStroke(glass, lw * 0.5); }
                ctx.beginPath(); ctx.ellipse(U2(0.37), U2(-0.25), U2(0.07), U2(0.045), 0, 0, P2); fillStroke(glass, lw * 0.6); eyes(0.37, -0.25, 0.017);
                poly(new[] { (-0.08, -0.17), (0.12, -0.17), (-0.03, 0.04), (-0.18, 0.04) }, col, 0);
            }
            else if (kind == "heli")
            {
                box(-0.5, -0.34, 0.32, 0.055, 0.02, col, 0);
                poly(new[] { (-0.5, -0.34), (-0.46, -0.44), (-0.42, -0.44), (-0.43, -0.32) }, col, lw * 0.8);
                double tr = rot * 3; ctx.strokeStyle = "#6b7280"; ctx.lineWidth = lw;
                ctx.beginPath(); ctx.moveTo(U2(-0.48) + Math.cos(tr) * U2(0.07), U2(-0.39) + Math.sin(tr) * U2(0.07)); ctx.lineTo(U2(-0.48) - Math.cos(tr) * U2(0.07), U2(-0.39) - Math.sin(tr) * U2(0.07)); ctx.stroke();
                ctx.beginPath(); ctx.ellipse(U2(0.05), U2(-0.3), U2(0.26), U2(0.17), 0, 0, P2); fillStroke(col, 0);
                ctx.beginPath(); ctx.ellipse(U2(0.15), U2(-0.33), U2(0.11), U2(0.09), 0, 0, P2); fillStroke(glass, lw * 0.75); eyes(0.15, -0.33, 0.022);
                shine(-0.12, -0.42, 0.16, 0.03);
                ctx.strokeStyle = INK; ctx.lineWidth = lw * 1.2;
                ctx.beginPath(); ctx.moveTo(U2(-0.16), U2(-0.05)); ctx.lineTo(U2(0.3), U2(-0.05)); ctx.moveTo(U2(-0.06), U2(-0.05)); ctx.lineTo(U2(-0.02), U2(-0.14)); ctx.moveTo(U2(0.18), U2(-0.05)); ctx.lineTo(U2(0.14), U2(-0.14)); ctx.stroke();
                ctx.beginPath(); ctx.moveTo(U2(0.05), U2(-0.47)); ctx.lineTo(U2(0.05), U2(-0.53)); ctx.stroke();
                double bl = Math.cos(rot * 2.3) * 0.5;
                ctx.lineWidth = lw * 1.6; ctx.strokeStyle = "#3a3350"; ctx.beginPath(); ctx.moveTo(U2(0.05 - bl), U2(-0.54)); ctx.lineTo(U2(0.05 + bl), U2(-0.54)); ctx.stroke();
            }
            ctx.restore();
        }
    }
}
