using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    public sealed class Flake { public double x, y, r, v, ph; }

    public static partial class G
    {
        // ================= Character games: hand-drawn cartoon characters with outlines =================
        public static void outline(double w) { ctx.lineWidth = w; ctx.strokeStyle = INK; ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.stroke(); }
        public static void blob(double x, double y, double rx, double ry, string fill, double lw = 0, double rot = 0) { ctx.beginPath(); ctx.ellipse(x, y, rx, ry, rot, 0, Math.PI * 2); ctx.fillStyle = fill; ctx.fill(); if (lw > 0) outline(lw); }
        public static void eyes(double x, double y, double gap, double r, string mood, double look = 0)
        {
            foreach (var s in new[] { -1, 1 })
            {
                double ex = x + s * gap;
                if (mood == "happy") { ctx.beginPath(); ctx.arc(ex, y + r * 0.3, r * 0.9, 1.15 * Math.PI, 1.85 * Math.PI); outline(r * 0.5); }
                else if (mood == "sad")
                {
                    blob(ex, y, r * 0.75, r, INK); blob(ex + r * 0.25, y - r * 0.35, r * 0.28, r * 0.28, "#fff");
                    ctx.beginPath(); ctx.moveTo(ex - s * r * 1.1, y - r * 1.9); ctx.lineTo(ex + s * r * 0.6, y - r * 1.5); outline(r * 0.35);
                }
                else
                {
                    bool blink = (t % 3.7) < 0.12;
                    if (blink) { ctx.beginPath(); ctx.moveTo(ex - r, y); ctx.lineTo(ex + r, y); outline(r * 0.45); }
                    else { blob(ex + look, y, r * 0.75, r, INK); blob(ex + look + r * 0.25, y - r * 0.35, r * 0.28, r * 0.28, "#fff"); }
                }
            }
        }
        public static (double x, double y, double r) toolbarPos(int n, int i) { double cs = 60 * U, gap = 16 * U, total = n * cs + (n - 1) * gap, x0 = (W - total) / 2; return (x0 + i * (cs + gap) + cs / 2, H - SAFE_B - 48 * U, cs / 2); }
        public static void snowfall(List<Flake> arr, double dt, int n)
        {
            while (arr.Count < n) arr.Add(new Flake { x = rand(0, W), y = rand(-H, 0), r = rand(2, 5), v = rand(30, 70), ph = rand(0, 6) });
            foreach (var f in arr) { f.y += f.v * dt; f.x += Math.sin(t + f.ph) * 15 * dt; if (f.y > H + 10) { f.y = -10; f.x = rand(0, W); } }
        }
    }

    /// <summary>Spoj tečky (3–5): connect numbered dots in order; the finished outline turns into a smiling picture.</summary>
    public sealed class Dots : Game
    {
        sealed class Shape { public string n, c; public double[][] p; public Func<double, double[]> m; public Action deco; }
        readonly Shape[] SHAPES;
        static readonly string[] NUM = { "nula", "jedna", "dvě", "tři", "čtyři", "pět", "šest", "sedm", "osm", "devět", "deset", "jedenáct", "dvanáct", "třináct", "čtrnáct", "patnáct" };
        const string SOFT = "#6a5578"; int si, next; double fill, wob, alive, spin; bool done;
        sealed class Ptr { public double x, y; public int id; }
        Ptr ptr;
        double Bx, By, Bs = 1; // decoration box
        double boxX, boxY, boxS;

        double X(double u) => Bx + u * Bs; double Y(double v) => By + v * Bs; double R(double r) => r * Bs;
        double lw() => Math.max(3, Bs * 0.011);
        void inkFill(string fill) { if (fill != null) { ctx.fillStyle = fill; ctx.fill(); } ctx.lineWidth = lw(); ctx.strokeStyle = fill == null || fill.StartsWith("rgba") ? SOFT : shade(fill, -0.42); ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.stroke(); }
        void P(double[][] pts, string fill) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(X(pts[i][0]), Y(pts[i][1])); else ctx.moveTo(X(pts[i][0]), Y(pts[i][1])); } ctx.closePath(); inkFill(fill); }
        void C(double u, double v, double r, string fill, bool noInk = false) { ctx.beginPath(); ctx.arc(X(u), Y(v), R(r), 0, Math.PI * 2); if (noInk) { ctx.fillStyle = fill; ctx.fill(); } else inkFill(fill); }
        void E(double u, double v, double rx, double ry, string fill, double rot = 0) { ctx.beginPath(); ctx.ellipse(X(u), Y(v), R(rx), R(ry), rot, 0, Math.PI * 2); inkFill(fill); }
        void L(double[][] pts, double w = 0, string col = null) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(X(pts[i][0]), Y(pts[i][1])); else ctx.moveTo(X(pts[i][0]), Y(pts[i][1])); } ctx.lineWidth = w > 0 ? R(w) : lw(); ctx.strokeStyle = col ?? SOFT; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.stroke(); }
        void face(double u, double v, double k, bool blush = true)
        {
            double r = R(k);
            double bl = (alive % 3.2) > 3.05 ? 0.12 : 1;
            ctx.fillStyle = INK; foreach (var s in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(X(u) + s * r, Y(v) - r * 0.2, r * 0.26, r * 0.34 * bl, 0, 0, Math.PI * 2); ctx.fill(); }
            if (bl == 1) { ctx.fillStyle = "#fff"; foreach (var s in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(X(u) + s * r + r * 0.08, Y(v) - r * 0.32, r * 0.1, 0, Math.PI * 2); ctx.fill(); } }
            if (blush) { ctx.fillStyle = "rgba(255,120,150,.45)"; foreach (var s in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(X(u) + s * r * 1.6, Y(v) + r * 0.35, r * 0.32, r * 0.2, 0, 0, Math.PI * 2); ctx.fill(); } }
            ctx.strokeStyle = INK; ctx.lineWidth = Math.max(3, r * 0.16); ctx.lineCap = "round"; ctx.beginPath(); ctx.arc(X(u), Y(v) + r * 0.15, r * 0.55, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke();
        }
        static double[] V(double a, double b) => new[] { a, b };
        static double[][] Pts(params double[] xy) { var r = new double[xy.Length / 2][]; for (int i = 0; i < r.Length; i++) r[i] = new[] { xy[i * 2], xy[i * 2 + 1] }; return r; }

        public Dots()
        {
            var heart = Enumerable.Range(0, 12).Select(i => { double a = Math.PI + i / 12.0 * Math.PI * 2; double x = 16 * Math.pow(Math.sin(a), 3), y = 13 * Math.cos(a) - 5 * Math.cos(2 * a) - 2 * Math.cos(3 * a) - Math.cos(4 * a); return V(0.5 + x / 38, 0.48 - y / 38); }).ToArray();
            var star = Enumerable.Range(0, 10).Select(i => { double a = -Math.PI / 2 + i * Math.PI / 5, r = i % 2 == 1 ? 0.2 : 0.45; return V(0.5 + Math.cos(a) * r, 0.53 + Math.sin(a) * r); }).ToArray();
            var sun = Enumerable.Range(0, 12).Select(i => { double a = -Math.PI / 2 + i * Math.PI / 6, r = i % 2 == 1 ? 0.27 : 0.43; return V(0.5 + Math.cos(a) * r, 0.5 + Math.sin(a) * r); }).ToArray();
            SHAPES = new[] {
                new Shape { n = "Drak", c = "#3d8bff", p = Pts(0.5, 0.08, 0.8, 0.4, 0.5, 0.86, 0.2, 0.4), m = tt => new[] { Math.sin(tt * 1.3) * 0.05, Math.sin(tt * 2.1) * 0.03, Math.sin(tt * 1.7) * 0.14, 1, 1, 0.5, 0.4 }, deco = () => {
                    P(Pts(0.5, 0.08, 0.8, 0.4, 0.5, 0.4), "#7fb6ff"); P(Pts(0.5, 0.4, 0.2, 0.4, 0.5, 0.86), "#7fb6ff");
                    L(Pts(0.5, 0.08, 0.5, 0.86)); L(Pts(0.2, 0.4, 0.8, 0.4));
                    ctx.beginPath(); ctx.moveTo(X(0.5), Y(0.86)); ctx.bezierCurveTo(X(0.42), Y(0.92), X(0.62), Y(0.95), X(0.56), Y(0.99)); ctx.lineWidth = lw(); ctx.strokeStyle = INK; ctx.stroke();
                    foreach (var (u, v, c) in new[] { (0.47, 0.91, "#ff5a4e"), (0.58, 0.955, "#ffc21a") }) { P(Pts(u - 0.04, v - 0.025, u, v, u - 0.04, v + 0.025), c); P(Pts(u + 0.04, v - 0.025, u, v, u + 0.04, v + 0.025), c); }
                    face(0.5, 0.42, 0.045);
                } },
                new Shape { n = "Domeček", c = "#ffcf8a", p = Pts(0.2, 0.9, 0.2, 0.47, 0.5, 0.15, 0.8, 0.47, 0.8, 0.9), m = tt => { double b = Math.abs(Math.sin(tt * 3)); return new[] { 0, -b * 0.02, 0, 1 + b * 0.02, 1 - b * 0.02 + b * 0.02, 0.5, 0.9 }; }, deco = () => {
                    P(Pts(0.66, 0.3, 0.66, 0.14, 0.74, 0.14, 0.74, 0.38), "#c8742f");
                    P(Pts(0.12, 0.5, 0.5, 0.12, 0.88, 0.5), "#e5533d");
                    P(Pts(0.42, 0.9, 0.42, 0.66, 0.58, 0.66, 0.58, 0.9), "#8a5a35"); C(0.55, 0.79, 0.012, INK, true);
                    P(Pts(0.26, 0.56, 0.38, 0.56, 0.38, 0.68, 0.26, 0.68), "#bfe6ff"); L(Pts(0.32, 0.56, 0.32, 0.68)); L(Pts(0.26, 0.62, 0.38, 0.62));
                    P(Pts(0.62, 0.56, 0.74, 0.56, 0.74, 0.68, 0.62, 0.68), "#bfe6ff"); L(Pts(0.68, 0.56, 0.68, 0.68)); L(Pts(0.62, 0.62, 0.74, 0.62));
                    C(0.5, 0.37, 0.05, "#bfe6ff");
                    for (int i = 0; i < 4; i++) { double ph = (alive * 0.5 + i / 4.0) % 1; C(0.7 + ph * 0.12, 0.12 - ph * 0.12, 0.016 + ph * 0.03, $"rgba(220,225,235,{(0.95 - ph * 0.85):0.00})", true); }
                } },
                new Shape { n = "Zmrzlina", c = "#ff9ac8", p = Pts(0.5, 0.92, 0.3, 0.47, 0.24, 0.36, 0.33, 0.19, 0.5, 0.12, 0.67, 0.19, 0.76, 0.36, 0.7, 0.47), m = tt => new[] { 0, 0, Math.sin(tt * 2.4) * 0.08, 1, 1, 0.5, 0.92 }, deco = () => {
                    P(Pts(0.5, 0.92, 0.3, 0.47, 0.7, 0.47), "#f2b867");
                    ctx.save(); ctx.beginPath(); ctx.moveTo(X(0.5), Y(0.92)); ctx.lineTo(X(0.3), Y(0.47)); ctx.lineTo(X(0.7), Y(0.47)); ctx.closePath(); ctx.clip();
                    for (int k = -4; k <= 4; k++) { L(Pts(0.5 + k * 0.07, 0.47, 0.5 + k * 0.07 + 0.3, 0.95), 0.006, "#c8873a"); L(Pts(0.5 + k * 0.07, 0.47, 0.5 + k * 0.07 - 0.3, 0.95), 0.006, "#c8873a"); }
                    ctx.restore();
                    ctx.beginPath(); ctx.moveTo(X(0.27), Y(0.44)); for (int i = 0; i <= 6; i++) ctx.quadraticCurveTo(X(0.27 + i * 0.077 - 0.038), Y(0.53), X(0.27 + i * 0.077), Y(0.45)); inkFill("#ffd1e6");
                    foreach (var (u, v, c) in new[] { (0.38, 0.3, "#ff5a4e"), (0.55, 0.24, "#3cc46e"), (0.62, 0.36, "#3d8bff"), (0.44, 0.38, "#ffc21a") }) { ctx.save(); ctx.translate(X(u), Y(v)); ctx.rotate(u * 9); ctx.fillStyle = c; ctx.fillRect(-R(0.018), -R(0.006), R(0.036), R(0.012)); ctx.restore(); }
                    C(0.5, 0.08, 0.04, "#e53935"); L(Pts(0.5, 0.05, 0.54, 0.0));
                    face(0.5, 0.31, 0.04);
                } },
                new Shape { n = "Auto", c = "#ff5a4e", p = Pts(0.08, 0.7, 0.08, 0.53, 0.22, 0.48, 0.34, 0.3, 0.64, 0.3, 0.78, 0.48, 0.92, 0.53, 0.92, 0.7), m = tt => new[] { Math.sin(tt * 1.2) * 0.08, -Math.abs(Math.sin(tt * 9)) * 0.012, Math.sin(tt * 9) * 0.01, 1, 1, 0.5, 0.7 }, deco = () => {
                    P(Pts(0.38, 0.35, 0.48, 0.35, 0.48, 0.48, 0.29, 0.48), "#bfe6ff"); P(Pts(0.53, 0.35, 0.62, 0.35, 0.71, 0.48, 0.53, 0.48), "#bfe6ff");
                    L(Pts(0.5, 0.48, 0.5, 0.68)); L(Pts(0.4, 0.55, 0.45, 0.55)); L(Pts(0.56, 0.55, 0.61, 0.55));
                    P(Pts(0.86, 0.55, 0.92, 0.56, 0.92, 0.62, 0.86, 0.62), "#ffe37a"); P(Pts(0.08, 0.56, 0.12, 0.56, 0.12, 0.62, 0.08, 0.62), "#ff8a80");
                    foreach (var u in new[] { 0.26, 0.74 }) { C(u, 0.72, 0.09, "#3a3550"); C(u, 0.72, 0.04, "#cfd6e4"); }
                } },
                new Shape { n = "Loďka", c = "#ffffff", p = Pts(0.5, 0.1, 0.8, 0.5, 0.94, 0.62, 0.78, 0.82, 0.22, 0.82, 0.08, 0.6, 0.5, 0.6), m = tt => new[] { Math.sin(tt * 0.9) * 0.04, Math.sin(tt * 1.8) * 0.015, Math.sin(tt * 1.8) * 0.09, 1, 1, 0.5, 0.82 }, deco = () => {
                    P(Pts(0.5, 0.1, 0.8, 0.5, 0.5, 0.5), "#fff6e5"); L(Pts(0.62, 0.3, 0.62, 0.52), 0.004, "#ffb4a2"); L(Pts(0.72, 0.42, 0.72, 0.53), 0.004, "#ffb4a2");
                    P(Pts(0.94, 0.62, 0.78, 0.82, 0.22, 0.82, 0.08, 0.6), "#e5533d"); L(Pts(0.14, 0.68, 0.86, 0.68), 0.012, "#fff");
                    foreach (var u in new[] { 0.32, 0.5, 0.68 }) C(u, 0.745, 0.03, "#bfe6ff");
                    L(Pts(0.5, 0.1, 0.5, 0.6)); P(Pts(0.5, 0.06, 0.62, 0.09, 0.5, 0.12), "#ffc21a");
                    ctx.beginPath(); ctx.moveTo(X(0.0), Y(0.88)); for (int i = 0; i < 8; i++) ctx.quadraticCurveTo(X(i * 0.125 + 0.0625), Y(0.82), X(i * 0.125 + 0.125), Y(0.88)); ctx.lineTo(X(1), Y(0.98)); ctx.lineTo(X(0), Y(0.98)); ctx.closePath(); inkFill("rgba(61,139,255,.55)");
                } },
                new Shape { n = "Kočička", c = "#ffb46b", p = Pts(0.2, 0.1, 0.37, 0.32, 0.63, 0.32, 0.8, 0.1, 0.84, 0.5, 0.74, 0.76, 0.5, 0.86, 0.26, 0.76, 0.16, 0.5), m = tt => new[] { 0, 0, Math.sin(tt * 1.6) * 0.12, 1, 1, 0.5, 0.86 }, deco = () => {
                    P(Pts(0.24, 0.2, 0.33, 0.33, 0.22, 0.36), "#ffc7d9"); P(Pts(0.76, 0.2, 0.67, 0.33, 0.78, 0.36), "#ffc7d9");
                    foreach (var (u, v) in new[] { (0.5, 0.36), (0.42, 0.38), (0.58, 0.38) }) L(Pts(u, v, u, v + 0.06), 0.016, "#e08a3a");
                    face(0.5, 0.56, 0.07);
                    P(Pts(0.47, 0.63, 0.53, 0.63, 0.5, 0.66), "#ff7aa2");
                    foreach (var s in new[] { -1, 1 }) foreach (var d in new[] { -0.03, 0.02 }) L(Pts(0.5 + s * 0.12, 0.66 + d * 0.3, 0.5 + s * 0.28, 0.64 + d), 0.006);
                } },
                new Shape { n = "Raketa", c = "#e9eef8", p = Pts(0.5, 0.06, 0.64, 0.26, 0.64, 0.62, 0.78, 0.8, 0.6, 0.76, 0.4, 0.76, 0.22, 0.8, 0.36, 0.62, 0.36, 0.26), m = tt => new[] { Math.sin(tt * 40) * 0.004, -0.04 - Math.sin(tt * 1.5) * 0.04, Math.sin(tt * 1.1) * 0.05, 1, 1, 0.5, 0.5 }, deco = () => {
                    P(Pts(0.5, 0.06, 0.64, 0.26, 0.36, 0.26), "#e5533d");
                    P(Pts(0.64, 0.62, 0.78, 0.8, 0.6, 0.76), "#e5533d"); P(Pts(0.36, 0.62, 0.22, 0.8, 0.4, 0.76), "#e5533d");
                    C(0.5, 0.4, 0.075, "#3d8bff"); C(0.5, 0.4, 0.05, "#bfe6ff"); C(0.48, 0.38, 0.015, "#fff", true);
                    P(Pts(0.45, 0.62, 0.55, 0.62, 0.55, 0.76, 0.45, 0.76), "#9aa3b5");
                    double f = 1 + 0.15 * Math.sin(t * 20);
                    P(Pts(0.42, 0.78, 0.58, 0.78, 0.5, 0.78 + 0.16 * f), "#ff8a2a"); P(Pts(0.46, 0.78, 0.54, 0.78, 0.5, 0.78 + 0.09 * f), "#ffd23f");
                    foreach (var (u, v) in new[] { (0.14, 0.2), (0.86, 0.3), (0.2, 0.5), (0.84, 0.12) }) C(u, v, 0.012, "#ffc21a", true);
                } },
                new Shape { n = "Hříbek", c = "#e53935", p = Pts(0.12, 0.5, 0.2, 0.3, 0.36, 0.16, 0.64, 0.16, 0.8, 0.3, 0.88, 0.5, 0.62, 0.5, 0.64, 0.86, 0.36, 0.86, 0.38, 0.5), m = tt => { double b = Math.sin(tt * 3.2); return new[] { 0, 0, 0, 1 + b * 0.04, 1 - b * 0.04, 0.5, 0.92 }; }, deco = () => {
                    P(Pts(0.38, 0.5, 0.62, 0.5, 0.64, 0.86, 0.36, 0.86), "#fff3dc");
                    foreach (var (u, v, r) in new[] { (0.3, 0.33, 0.045), (0.5, 0.24, 0.05), (0.7, 0.35, 0.04), (0.45, 0.42, 0.03), (0.2, 0.45, 0.025), (0.8, 0.46, 0.025) }) C(u, v, r, "#fff");
                    face(0.5, 0.66, 0.04);
                    foreach (var u in new[] { 0.24, 0.3, 0.74, 0.8 }) L(Pts(u, 0.92, u + 0.015, 0.85), 0.01, "#3cb46e");
                    L(Pts(0.1, 0.92, 0.9, 0.92), 0.01, "#58b85c");
                } },
                new Shape { n = "Rybička", c = "#2bb5c9", p = Pts(0.08, 0.5, 0.3, 0.26, 0.55, 0.22, 0.72, 0.36, 0.92, 0.2, 0.88, 0.5, 0.92, 0.8, 0.72, 0.64, 0.55, 0.78, 0.3, 0.74), m = tt => new[] { Math.sin(tt * 1.1) * 0.08, Math.sin(tt * 2.2) * 0.03, Math.sin(tt * 2.2) * 0.07, Math.cos(tt * 1.1) >= 0 ? -1 : 1, 1, 0.5, 0.5 }, deco = () => {
                    P(Pts(0.72, 0.36, 0.92, 0.2, 0.88, 0.5, 0.92, 0.8, 0.72, 0.64), "#7fdcea");
                    P(Pts(0.4, 0.25, 0.5, 0.12, 0.6, 0.25), "#7fdcea");
                    foreach (var (u, v) in new[] { (0.42, 0.42), (0.52, 0.42), (0.47, 0.54), (0.57, 0.54), (0.42, 0.62), (0.52, 0.62) }) { ctx.beginPath(); ctx.arc(X(u), Y(v), R(0.04), -0.5 * Math.PI, 0.5 * Math.PI); ctx.lineWidth = lw() * 0.7; ctx.strokeStyle = "rgba(43,35,64,.45)"; ctx.stroke(); }
                    C(0.24, 0.44, 0.04, "#fff"); C(0.235, 0.45, 0.022, INK, true);
                    ctx.beginPath(); ctx.arc(X(0.16), Y(0.56), R(0.04), 0.1 * Math.PI, 0.7 * Math.PI); ctx.lineWidth = lw(); ctx.strokeStyle = INK; ctx.stroke();
                    foreach (var (u, v0, r) in new[] { (0.08, 0.3, 0.025), (0.12, 0.18, 0.018), (0.06, 0.08, 0.014) }) { double v = 0.36 - ((0.36 - v0 + alive * 0.12) % 0.34); C(u + Math.sin(alive * 3 + r * 300) * 0.01, v, r, "rgba(191,230,255,.8)"); }
                } },
                new Shape { n = "Hvězdička", c = "#ffc21a", p = star, m = tt => new[] { 0, Math.sin(tt * 2) * 0.03, Math.sin(tt * 1.4) * 0.25, 1 + Math.sin(tt * 4) * 0.04, 1 + Math.sin(tt * 4) * 0.04, 0.5, 0.53 }, deco = () => { face(0.5, 0.55, 0.06); C(0.4, 0.4, 0.02, "rgba(255,255,255,.7)", true); } },
                new Shape { n = "Deštník", c = "#a066ff", p = Pts(0.1, 0.5, 0.2, 0.3, 0.36, 0.18, 0.5, 0.15, 0.64, 0.18, 0.8, 0.3, 0.9, 0.5, 0.7, 0.45, 0.5, 0.5, 0.3, 0.45), m = tt => new[] { 0, 0, Math.sin(tt * 1.5) * 0.1, 1, 1, 0.5, 0.82 }, deco = () => {
                    P(Pts(0.5, 0.15, 0.36, 0.18, 0.2, 0.3, 0.1, 0.5, 0.3, 0.45), "#ff9ac8"); P(Pts(0.5, 0.15, 0.64, 0.18, 0.8, 0.3, 0.9, 0.5, 0.7, 0.45), "#ff9ac8");
                    L(Pts(0.5, 0.15, 0.5, 0.08), 0.02);
                    ctx.beginPath(); ctx.moveTo(X(0.5), Y(0.5)); ctx.lineTo(X(0.5), Y(0.82)); ctx.arc(X(0.44), Y(0.82), R(0.06), 0, Math.PI); ctx.lineWidth = R(0.025); ctx.strokeStyle = INK; ctx.lineCap = "round"; ctx.stroke();
                    foreach (var (u, v0) in new[] { (0.14, 0.64), (0.26, 0.76), (0.74, 0.7), (0.86, 0.6), (0.8, 0.86), (0.2, 0.9) }) { double v = 0.56 + ((v0 - 0.56 + alive * 0.35) % 0.38); ctx.beginPath(); ctx.moveTo(X(u), Y(v - 0.04)); ctx.quadraticCurveTo(X(u + 0.025), Y(v + 0.01), X(u), Y(v + 0.02)); ctx.quadraticCurveTo(X(u - 0.025), Y(v + 0.01), X(u), Y(v - 0.04)); inkFill("#7fc4ff"); }
                } },
                new Shape { n = "Stromeček", c = "#3cb46e", p = Pts(0.5, 0.06, 0.68, 0.3, 0.6, 0.3, 0.78, 0.54, 0.68, 0.54, 0.86, 0.78, 0.14, 0.78, 0.32, 0.54, 0.22, 0.54, 0.4, 0.3, 0.32, 0.3), m = tt => new[] { 0, 0, Math.sin(tt * 1.3) * 0.04, 1, 1, 0.5, 0.92 }, deco = () => {
                    P(Pts(0.44, 0.78, 0.56, 0.78, 0.56, 0.92, 0.44, 0.92), "#8a5a35");
                    ctx.beginPath(); ctx.moveTo(X(0.36), Y(0.36)); ctx.quadraticCurveTo(X(0.5), Y(0.46), X(0.64), Y(0.38)); ctx.moveTo(X(0.28), Y(0.62)); ctx.quadraticCurveTo(X(0.5), Y(0.72), X(0.74), Y(0.62)); ctx.lineWidth = R(0.012); ctx.strokeStyle = "#ffd23f"; ctx.stroke();
                    foreach (var (u, v, c) in new[] { (0.42, 0.38, "#ff5a4e"), (0.58, 0.4, "#3d8bff"), (0.34, 0.64, "#ffc21a"), (0.5, 0.68, "#ff5a4e"), (0.66, 0.64, "#a066ff"), (0.5, 0.22, "#ffc21a") }) C(u, v, 0.028, c);
                    ctx.save(); ctx.translate(X(0.5), Y(0.06)); ctx.rotate(Math.sin(t * 2) * 0.1); ctx.beginPath(); for (int i = 0; i < 10; i++) { double a = -Math.PI / 2 + i * Math.PI / 5, r = R(i % 2 == 1 ? 0.03 : 0.07); ctx.lineTo(Math.cos(a) * r, Math.sin(a) * r); } ctx.closePath(); inkFill("#ffd23f"); ctx.restore();
                } },
                new Shape { n = "Srdíčko", c = "#ff5a4e", p = heart, m = tt => { double ph = (tt * 1.3) % 1, b = ph < 0.12 ? Math.sin(ph / 0.12 * Math.PI) : ph > 0.2 && ph < 0.32 ? Math.sin((ph - 0.2) / 0.12 * Math.PI) * 0.6 : 0; return new[] { 0, 0, 0, 1 + b * 0.09, 1 + b * 0.09, 0.5, 0.5 }; }, deco = () => { face(0.5, 0.45, 0.06); E(0.34, 0.3, 0.05, 0.03, "rgba(255,255,255,.6)", -0.6); } },
                new Shape { n = "Jablko", c = "#ff5a4e", p = Pts(0.5, 0.3, 0.66, 0.22, 0.84, 0.32, 0.88, 0.56, 0.76, 0.8, 0.6, 0.88, 0.5, 0.84, 0.4, 0.88, 0.24, 0.8, 0.12, 0.56, 0.16, 0.32, 0.34, 0.22), m = tt => new[] { 0, 0, Math.sin(tt * 2) * 0.12, 1, 1, 0.53, 0.12 }, deco = () => {
                    L(Pts(0.5, 0.3, 0.53, 0.12), 0.025, "#8a5a35");
                    ctx.beginPath(); ctx.moveTo(X(0.53), Y(0.18)); ctx.quadraticCurveTo(X(0.66), Y(0.06), X(0.76), Y(0.14)); ctx.quadraticCurveTo(X(0.66), Y(0.24), X(0.53), Y(0.18)); inkFill("#3cc46e");
                    E(0.3, 0.42, 0.05, 0.09, "rgba(255,255,255,.55)", 0.3);
                    face(0.52, 0.58, 0.055);
                } },
                new Shape { n = "Sluníčko", c = "#ffc21a", p = sun, m = tt => new[] { 0, Math.sin(tt * 1.5) * 0.02, tt * 0.5, 1, 1, 0.5, 0.5 }, deco = () => { C(0.5, 0.5, 0.22, "#ffd23f"); ctx.save(); ctx.translate(X(0.5), Y(0.5)); ctx.rotate(-alive * 0.5 * spin); ctx.translate(-X(0.5), -Y(0.5)); face(0.5, 0.5, 0.07); ctx.restore(); } },
                new Shape { n = "Motýlek", c = "#a066ff", p = Pts(0.5, 0.3, 0.66, 0.12, 0.88, 0.16, 0.86, 0.42, 0.66, 0.52, 0.84, 0.7, 0.7, 0.88, 0.5, 0.66, 0.3, 0.88, 0.16, 0.7, 0.34, 0.52, 0.14, 0.42, 0.12, 0.16, 0.34, 0.12), m = tt => new[] { Math.sin(tt * 0.9) * 0.06, Math.sin(tt * 1.7) * 0.05, Math.sin(tt * 0.9) * 0.06, 0.45 + 0.55 * Math.abs(Math.cos(tt * 7)), 1, 0.5, 0.5 }, deco = () => {
                    foreach (var s in new[] { -1, 1 }) { C(0.5 + s * 0.2, 0.28, 0.07, "#ffc21a"); C(0.5 + s * 0.17, 0.7, 0.05, "#ff9ac8"); C(0.5 + s * 0.27, 0.36, 0.03, "#fff"); }
                    E(0.5, 0.52, 0.045, 0.24, "#5a4a7a");
                    foreach (var s in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(X(0.5 + s * 0.015), Y(0.3)); ctx.quadraticCurveTo(X(0.5 + s * 0.06), Y(0.16), X(0.5 + s * 0.12), Y(0.14)); ctx.lineWidth = lw(); ctx.strokeStyle = INK; ctx.stroke(); C(0.5 + s * 0.12, 0.14, 0.018, INK, true); }
                    face(0.5, 0.36, 0.022, false);
                } },
            };
            si = Mathf.Clamp(PlayerPrefs.GetInt("bublinky-dots", 0), 0, SHAPES.Length - 1);
        }

        static double navY() => H - 40 - SAFE_B;
        void layout() { double s = Math.min(W - 48, H - TOP - 110 - SAFE_B, 720); boxX = (W - s) / 2; boxY = TOP + 20 + (H - TOP - 110 - SAFE_B - s) / 2; boxS = s; }
        (double x, double y) pt(int i) { var p = SHAPES[si].p[i]; return (boxX + p[0] * boxS, boxY + p[1] * boxS); }
        (double x, double y) centroid() { var P = SHAPES[si].p; double x = 0, y = 0; foreach (var p in P) { x += p[0]; y += p[1]; } return (boxX + x / P.Length * boxS, boxY + y / P.Length * boxS); }
        void start() { next = 0; fill = 0; alive = 0; done = false; ptr = null; layout(); PlayerPrefs.SetInt("bublinky-dots", si); setTimeout(() => { if (current == this && next == 0) say("Spoj tečky podle čísel. Začni jedničkou!", true); }, 400); }
        void go(int d) { si = (si + d + SHAPES.Length) % SHAPES.Length; start(); tone(660, 0.12, "triangle", 0.12, 880); }
        void connect(int i)
        {
            next = i + 1; say(NUM[i + 1], true); tone(392 * Math.pow(2, i / 14.0 * 1.5), 0.2, "triangle", 0.15); buzz(8);
            var p = pt(i); burst(p.x, p.y, SHAPES[si].c == "#ffffff" ? "#3d8bff" : SHAPES[si].c, 6, 120);
            if (next >= SHAPES[si].p.Length)
            {
                done = true; ptr = null;
                setTimeout(() => { fanfare(); confetti(4); say(SHAPES[si].n + "!", true); reward(); }, 400);
                setTimeout(() => { if (current == this && done) go(1); }, 5000);
            }
        }
        static (int d, double x)[] navBtns() => new[] { (-1, 44.0), (1, W - 44) };

        /// <summary>A desk with a sheet of drawing paper, crayons and a rubber.</summary>
        void desk()
        {
            Scenes.tabletop("#f0cfa0"); double m = 20, x = boxX - m, y = boxY - m, s = boxS + m * 2; Scenes.box(x + 4, y + 9, s, s, 16, "rgba(90,50,10,.22)"); Scenes.box(x, y, s, s, 16, "#fffefa", 2); ctx.fillStyle = "#e3eaf4"; for (double u = x + 30; u < x + s - 10; u += 34) for (double v = y + 30; v < y + s - 10; v += 34) { ctx.beginPath(); ctx.arc(u, v, 1.6, 0, Math.PI * 2); ctx.fill(); }
            foreach (var (u, v, r, c) in new[] { (x + 8, y + 10, -0.75, "rgba(255,190,90,.75)"), (x + s - 8, y + 10, 0.75, "rgba(140,205,255,.8)") }) { ctx.save(); ctx.translate(u, v); ctx.rotate(r); ctx.fillStyle = c; ctx.fillRect(-38, -11, 76, 22); ctx.restore(); }
            if (W - s < 260) return; var cs = new[] { "#ff6a5e", "#ffc21a", "#46cc78", "#4b97ff", "#a066ff" }; double k = Math.min(W, H);
            for (int i = 0; i < 5; i++) { ctx.save(); ctx.translate(x + s + (W - x - s) * (0.3 + (i % 3) * 0.2), H * (0.3 + i * 0.1)); ctx.rotate(0.5 + i * 0.35); double L = k * 0.2, w = k * 0.034; Scenes.box(-L / 2 + 3, -w / 2 + 6, L, w, 6, "rgba(90,50,10,.2)"); Scenes.poly("#f7dcb4", 2, L / 2 - 4, -w / 2, L / 2 + w * 1.1, 0, L / 2 - 4, w / 2); Scenes.poly(cs[i], 0, L / 2 + w * 0.62, -w * 0.19, L / 2 + w * 1.1, 0, L / 2 + w * 0.62, w * 0.19); Scenes.box(-L / 2, -w / 2, L, w, 5, cs[i], 2); ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.fillRect(-L / 2 + 4, -w * 0.3, L - 10, w * 0.2); Scenes.box(-L / 2, -w / 2, w * 0.55, w, 5, "#ff9ac0", 2); ctx.restore(); }
            Scenes.box(x * 0.3, H * 0.62, k * 0.13, k * 0.08, 10, "#ff9ac0", 2.5); Scenes.box(x * 0.3 + k * 0.05, H * 0.62, k * 0.08, k * 0.08, 6, "#6fa8f0", 2.5);
        }
        /// <summary>Screenshots: "shape:dots joined", 99 = finished.</summary>
        public override void debug(string arg) { var a = arg.Split(':'); si = int.Parse(a[0]) % SHAPES.Length; start(); next = System.Math.Min(int.Parse(a[1]), SHAPES[si].p.Length); if (next >= SHAPES[si].p.Length) { done = true; fill = 1; } }
        public override void enter(bool demo) { start(); }
        public override void resize() => layout();
        public override void update(double dt) { if (done) { fill = Math.min(1, fill + dt * 1.2); if (fill >= 1) alive += dt; } wob = Math.max(0, wob - dt * 2); }
        public override void draw()
        {
            cachedLayer("scene", "dots|" + boxS, desk);
            var S = SHAPES[si]; int n = S.p.Length; double dr = Math.max(13, boxS * 0.03);
            if (done) { ctx.save(); rrect(ctx, boxX - 6, boxY - 6, boxS + 12, boxS + 12, 14); ctx.clip(); ctx.globalAlpha = fill; Scenes.vfill(boxX - 6, boxY - 6, boxS + 12, boxS + 12, "#bfe6ff", "#fff6dd"); Scenes.cloud(boxX + boxS * 0.17, boxY + boxS * 0.14, boxS * 0.06); Scenes.cloud(boxX + boxS * 0.86, boxY + boxS * 0.22, boxS * 0.05); PetArt.flat(boxX + boxS / 2, boxY + boxS * 1.05, boxS * 0.75, boxS * 0.2, "#a6de8f"); ctx.globalAlpha = 1; ctx.restore(); }
            if (done)
            {
                double e = 1 - Math.pow(1 - fill, 3), k = 0.92 + 0.08 * e + (fill >= 1 ? Math.sin(t * 3) * 0.012 : 0), c0x = boxX + boxS / 2, c0y = boxY + boxS / 2;
                ctx.save(); ctx.translate(c0x, c0y); ctx.scale(k, k); ctx.translate(-c0x, -c0y);
                Bx = boxX; By = boxY; Bs = boxS; spin = 0;
                if (S.m != null && alive > 0)
                {
                    double A = Math.min(1, alive); var mm = S.m(alive); double dx = mm[0], dy = mm[1], rot = mm[2], sx = mm[3], sy = mm[4], px = X(mm[5]), py = Y(mm[6]);
                    Func<double, double> ease = v => 1 + (v - 1) * A;
                    ctx.translate(px + R(dx) * A, py + R(dy) * A); ctx.rotate(rot * A); ctx.scale(sx < 0 ? -ease(-sx) : ease(sx), ease(sy)); ctx.translate(-px, -py);
                    if (S.n == "Sluníčko") spin = A;
                }
                ctx.globalAlpha = e;
                ctx.beginPath(); for (int i = 0; i < n; i++) { var p = pt(i); if (i > 0) ctx.lineTo(p.x, p.y); else ctx.moveTo(p.x, p.y); } ctx.closePath();
                var g = ctx.createLinearGradient(0, boxY, 0, boxY + boxS); g.addColorStop(0, shade(S.c, 0.4)); g.addColorStop(0.45, S.c); g.addColorStop(1, shade(S.c, -0.1));
                ctx.fillStyle = g; ctx.fill(); ctx.lineWidth = lw() * 1.4; ctx.strokeStyle = shade(S.c, -0.42); ctx.lineJoin = "round"; ctx.stroke();
                if (fill > 0.35) { ctx.globalAlpha = Math.min(1, (fill - 0.35) / 0.4); S.deco(); }
                ctx.globalAlpha = 1; ctx.restore();
            }
            else
            {
                ctx.strokeStyle = INK; ctx.lineWidth = 7; ctx.lineCap = "round"; ctx.lineJoin = "round";
                ctx.beginPath();
                for (int i = 0; i < System.Math.Min(next, n); i++) { var p = pt(i); if (i > 0) ctx.lineTo(p.x, p.y); else ctx.moveTo(p.x, p.y); }
                ctx.stroke();
                ctx.strokeStyle = S.c == "#ffffff" ? "#7fb6ff" : S.c; ctx.lineWidth = 3; ctx.stroke();
                if (ptr != null && next > 0) { var p = pt(next - 1); ctx.strokeStyle = INK; ctx.setLineDash(new double[] { 8, 10 }); ctx.lineWidth = 5; ctx.beginPath(); ctx.moveTo(p.x, p.y); ctx.lineTo(ptr.x, ptr.y); ctx.stroke(); ctx.setLineDash(new double[0]); }
                var c = centroid();
                for (int i = 0; i < n; i++)
                {
                    var p = pt(i); bool isNext = i == next, did = i < next;
                    double r = dr * (isNext ? 1.25 + 0.15 * Math.sin(t * 6) : 1);
                    if (isNext) { ctx.beginPath(); ctx.arc(p.x, p.y, r * 1.9, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,194,26,.35)"; ctx.fill(); }
                    ctx.beginPath(); ctx.arc(p.x + (isNext ? Math.sin(t * 30) * wob * 4 : 0), p.y, r, 0, Math.PI * 2);
                    ctx.fillStyle = did ? (S.c == "#ffffff" ? "#7fb6ff" : S.c) : isNext ? "#ffc21a" : "#ffffff"; ctx.fill();
                    ctx.lineWidth = 4.5; ctx.strokeStyle = "#8b5cf6"; ctx.stroke();
                    if (!did && !isNext) { ctx.beginPath(); ctx.arc(p.x, p.y, r * 0.35, 0, Math.PI * 2); ctx.fillStyle = "#8b5cf6"; ctx.fill(); }
                    double dx = p.x - c.x, dy = p.y - c.y, d = Math.hypot(dx, dy); if (d == 0) d = 1; double lx = p.x + dx / d * dr * 2.3, ly = p.y + dy / d * dr * 2.3;
                    ctx.font = $"800 {Math.round(dr * 1.45)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                    ctx.lineWidth = 5; ctx.strokeStyle = "#fff"; ctx.strokeText((i + 1).ToString(), lx, ly);
                    ctx.fillStyle = isNext ? "#e08a00" : INK; ctx.fillText((i + 1).ToString(), lx, ly);
                }
            }
            double ny = navY();
            foreach (var (bd, bxx) in navBtns())
            {
                ctx.beginPath(); ctx.arc(bxx, ny, 26, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = "#8b5cf6"; ctx.stroke();
                ctx.beginPath(); ctx.moveTo(bxx - bd * 6, ny - 10); ctx.lineTo(bxx + bd * 6, ny); ctx.lineTo(bxx - bd * 6, ny + 10); ctx.lineWidth = 5; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.stroke();
            }
            if (done && fill > 0.3) { ctx.font = "800 26px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = INK; ctx.fillText(S.n, W / 2, ny); }
            else { int m = SHAPES.Length; double gap = Math.min(14, (W - 150) / m); for (int i = 0; i < m; i++) { ctx.beginPath(); ctx.arc(W / 2 + (i - (m - 1) / 2.0) * gap, ny, i == si ? 5 : 3.2, 0, Math.PI * 2); ctx.fillStyle = i == si ? INK : "rgba(43,35,64,.25)"; ctx.fill(); } }
        }
        public override void down(double x, double y, int id)
        {
            if (Math.abs(y - navY()) < 34) { foreach (var (bd, bxx) in navBtns()) if (Math.abs(x - bxx) < 34) { go(bd); return; } }
            if (done) return;
            double dr = Math.max(13, boxS * 0.03); var np = pt(next);
            var order = new List<int> { next }; order.AddRange(Enumerable.Range(0, SHAPES[si].p.Length).Where(i => i != next));
            if (Math.hypot(x - np.x, y - np.y) >= dr * 2.4) order.RemoveAt(0);
            foreach (int i in order)
            {
                var p = pt(i);
                if (Math.hypot(x - p.x, y - p.y) < dr * 2.4)
                {
                    if (i == next) connect(i);
                    else if (i >= next) { wob = 1; tone(300, 0.12, "sine", 0.06, 260); say("Teď " + NUM[next + 1] + ".", true); }
                    ptr = new Ptr { x = x, y = y, id = id };
                    return;
                }
            }
            ptr = next > 0 ? new Ptr { x = x, y = y, id = id } : null;
        }
        public override void move(double x, double y, int id)
        {
            if (ptr == null || ptr.id != id || done) return;
            ptr.x = x; ptr.y = y;
            double dr = Math.max(13, boxS * 0.03); var p = pt(next);
            if (Math.hypot(x - p.x, y - p.y) < dr * 2) connect(next);
        }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }
    }
}
