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
        int si, next; double fill, wob, alive, spin; bool done;
        sealed class Ptr { public double x, y; public int id; }
        Ptr ptr;
        double Bx, By, Bs = 1; // decoration box
        double boxX, boxY, boxS;

        double X(double u) => Bx + u * Bs; double Y(double v) => By + v * Bs; double R(double r) => r * Bs;
        double lw() => Math.max(3, Bs * 0.011);
        void inkFill(string fill) { if (fill != null) { ctx.fillStyle = fill; ctx.fill(); } ctx.lineWidth = lw(); ctx.strokeStyle = INK; ctx.lineJoin = "round"; ctx.lineCap = "round"; ctx.stroke(); }
        void P(double[][] pts, string fill) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(X(pts[i][0]), Y(pts[i][1])); else ctx.moveTo(X(pts[i][0]), Y(pts[i][1])); } ctx.closePath(); inkFill(fill); }
        void C(double u, double v, double r, string fill, bool noInk = false) { ctx.beginPath(); ctx.arc(X(u), Y(v), R(r), 0, Math.PI * 2); if (noInk) { ctx.fillStyle = fill; ctx.fill(); } else inkFill(fill); }
        void E(double u, double v, double rx, double ry, string fill, double rot = 0) { ctx.beginPath(); ctx.ellipse(X(u), Y(v), R(rx), R(ry), rot, 0, Math.PI * 2); inkFill(fill); }
        void L(double[][] pts, double w = 0, string col = null) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(X(pts[i][0]), Y(pts[i][1])); else ctx.moveTo(X(pts[i][0]), Y(pts[i][1])); } ctx.lineWidth = w > 0 ? R(w) : lw(); ctx.strokeStyle = col ?? INK; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.stroke(); }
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

        public override void enter(bool demo) { start(); }
        public override void resize() => layout();
        public override void update(double dt) { if (done) { fill = Math.min(1, fill + dt * 1.2); if (fill >= 1) alive += dt; } wob = Math.max(0, wob - dt * 2); }
        public override void draw()
        {
            ctx.fillStyle = "#fffdf7"; ctx.fillRect(0, 0, W, H);
            ctx.strokeStyle = "#e4eefa"; ctx.lineWidth = 1;
            for (double y = 0; y < H; y += 32) { ctx.beginPath(); ctx.moveTo(0, y); ctx.lineTo(W, y); ctx.stroke(); }
            ctx.strokeStyle = "rgba(255,120,120,.35)"; ctx.lineWidth = 2; ctx.beginPath(); ctx.moveTo(30, 0); ctx.lineTo(30, H); ctx.stroke();
            var S = SHAPES[si]; int n = S.p.Length; double dr = Math.max(13, boxS * 0.03);
            ctx.fillStyle = "rgba(43,35,64,.06)"; rrect(ctx, boxX - 14, boxY - 10, boxS + 28, boxS + 28, 26); ctx.fill();
            ctx.fillStyle = "#ffffff"; rrect(ctx, boxX - 14, boxY - 14, boxS + 28, boxS + 28, 26); ctx.fill();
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
                var g = ctx.createLinearGradient(0, boxY, 0, boxY + boxS); g.addColorStop(0, "#ffffff"); g.addColorStop(0.25, S.c); g.addColorStop(1, S.c);
                ctx.fillStyle = g; ctx.fill(); ctx.lineWidth = lw() * 1.4; ctx.strokeStyle = INK; ctx.lineJoin = "round"; ctx.stroke();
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
                    ctx.lineWidth = 3.5; ctx.strokeStyle = INK; ctx.stroke();
                    if (!did && !isNext) { ctx.beginPath(); ctx.arc(p.x, p.y, r * 0.35, 0, Math.PI * 2); ctx.fillStyle = INK; ctx.fill(); }
                    double dx = p.x - c.x, dy = p.y - c.y, d = Math.hypot(dx, dy); if (d == 0) d = 1; double lx = p.x + dx / d * dr * 2.3, ly = p.y + dy / d * dr * 2.3;
                    ctx.font = $"800 {Math.round(dr * 1.45)}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                    ctx.lineWidth = 5; ctx.strokeStyle = "#fff"; ctx.strokeText((i + 1).ToString(), lx, ly);
                    ctx.fillStyle = isNext ? "#e08a00" : INK; ctx.fillText((i + 1).ToString(), lx, ly);
                }
            }
            double ny = navY();
            foreach (var (bd, bxx) in navBtns())
            {
                ctx.beginPath(); ctx.arc(bxx, ny, 26, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = 3; ctx.strokeStyle = INK; ctx.stroke();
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

    /// <summary>Koupání: a muddy puppy in a bathtub. Soap, rinse, blow-dry; the puppy giggles while you scrub.</summary>
    public sealed class Bath : Game
    {
        sealed class Fur { public string c, d, e; }
        static readonly Fur[] FURS = { new Fur { c = "#f2c98a", d = "#d9a25e", e = "#b9824f" }, new Fur { c = "#f4f1ea", d = "#d9d4c8", e = "#a7a097" }, new Fur { c = "#c98e5d", d = "#a8703f", e = "#7a4f2c" } };
        static readonly string[] TOOLS = { "🧼", "🚿", "🌬️" }; static readonly double[] NEED = { 0.7, 0.8, 0.7 };
        sealed class Ptr { public double x, y; public int id; }
        Fur fur = FURS[0]; int step; LayerRef dirt, foam, wet; Cover cov; Ptr ptr; Path2D path; double Dx, Dy, Ds, tubTop, shake, happy, lastSnd, rubbing;

        void geom() { double avail = H - TOP - 115 * U - SAFE_B, s = Math.min(W * 0.23, avail / 5.2, 110 * U), y = TOP + 30 + s * 1.1 + Math.max(0, (avail - s * 5.2) / 2); Dx = W / 2; Dy = y; Ds = s; tubTop = y + s * 1.2; }
        void setup(bool newFur)
        {
            if (newFur) fur = pick(FURS.Where(f => f != fur).ToList());
            geom();
            var p = new Path2D(); p.arc(Dx, Dy, Ds, 0, Math.PI * 2); p.ellipse(Dx, Dy + Ds * 1.25, Ds * 1.25, Ds * 0.95, 0, 0, Math.PI * 2);
            p.ellipse(Dx - Ds * 0.95, Dy + Ds * 0.15, Ds * 0.3, Ds * 0.62, 0.35, 0, Math.PI * 2); p.ellipse(Dx + Ds * 0.95, Dy + Ds * 0.15, Ds * 0.3, Ds * 0.62, -0.35, 0, Math.PI * 2);
            path = p;
            dirt = makeLayer(dirt); foam = makeLayer(foam); wet = makeLayer(wet);
            dirt.x.save(); dirt.x.clip(p);
            for (int i = 0; i < 11; i++)
            {
                double bx = Dx + rand(-Ds * 1.1, Ds * 1.1), by = Dy + rand(-Ds * 0.8, Ds * 1.0);
                dirt.x.fillStyle = "rgba(120,80,45,.88)";
                for (int j = 0; j < 3; j++) { dirt.x.beginPath(); dirt.x.arc(bx + rand(-12, 12), by + rand(-8, 8), rand(Ds * 0.08, Ds * 0.18), 0, Math.PI * 2); dirt.x.fill(); }
            }
            dirt.x.restore();
            step = 0; newCover(); shake = 0; happy = 0;
        }
        void newCover() { cov = makeCover(Dx - Ds * 1.3, Dy - Ds, Ds * 2.6, tubTop - (Dy - Ds), (x, y) => y < tubTop && pctx.isPointInPath(path, x, y), 12); }
        void drawDog()
        {
            double x = Dx, y = Dy, s = Ds, lw = Math.max(3, s * 0.055), wobv = shake > 0 ? Math.sin(t * 40) * shake * 0.12 : 0;
            ctx.save(); ctx.translate(x, y + s); ctx.rotate(wobv); ctx.translate(-x, -y - s);
            double wag = Math.sin(t * (happy > 0 || rubbing > 0 ? 18 : 5)) * 0.5;
            ctx.save(); ctx.translate(x + s * 1.15, y + s * 1.3); ctx.rotate(-0.9 + wag);
            blob(0, -s * 0.45, s * 0.16, s * 0.48, fur.c, lw); ctx.restore();
            blob(x, y + s * 1.25, s * 1.25, s * 0.95, fur.c, lw);
            blob(x, y + s * 1.35, s * 0.7, s * 0.6, "#fff4e4");
            foreach (var sd in new[] { -1, 1 }) blob(x + sd * s * 0.95, y + s * 0.15, s * 0.3, s * 0.62, fur.e, lw, sd * -0.35);
            blob(x, y, s, s * 0.95, fur.c, lw);
            blob(x + s * 0.42, y - s * 0.25, s * 0.32, s * 0.28, fur.d);
            blob(x, y + s * 0.38, s * 0.48, s * 0.34, "#fff4e4", lw * 0.8);
            blob(x, y + s * 0.18, s * 0.17, s * 0.12, INK);
            blob(x - s * 0.05, y + s * 0.14, s * 0.05, s * 0.03, "#fff");
            string mood = rubbing > 0 || happy > 0 ? "happy" : "normal";
            eyes(x, y - s * 0.22, s * 0.36, s * 0.11, mood);
            ctx.beginPath(); ctx.moveTo(x - s * 0.2, y + s * 0.42); ctx.quadraticCurveTo(x, y + s * 0.56, x, y + s * 0.38); ctx.quadraticCurveTo(x, y + s * 0.56, x + s * 0.2, y + s * 0.42); outline(lw * 0.8);
            if (mood == "happy") blob(x + s * 0.05, y + s * 0.6, s * 0.1, s * 0.14, "#ff7e9a", lw * 0.6);
            foreach (var sd in new[] { -1, 1 }) blob(x + sd * s * 0.6, y + s * 0.25, s * 0.12, s * 0.07, "rgba(255,126,154,.45)");
            ctx.restore();
        }
        void drawTub()
        {
            double x = Dx, s = Ds, w = s * 3.8, h = s * 1.45, lw = Math.max(3, s * 0.055);
            foreach (var sd in new[] { -1, 1 }) blob(x + sd * w * 0.36, tubTop + h + s * 0.12, s * 0.16, s * 0.14, "#ffd23f", lw);
            ctx.beginPath(); ctx.moveTo(x - w / 2, tubTop); ctx.lineTo(x + w / 2, tubTop); ctx.quadraticCurveTo(x + w / 2, tubTop + h, x + w * 0.3, tubTop + h); ctx.lineTo(x - w * 0.3, tubTop + h); ctx.quadraticCurveTo(x - w / 2, tubTop + h, x - w / 2, tubTop); ctx.closePath();
            ctx.fillStyle = "#ffffff"; ctx.fill(); outline(lw);
            ctx.fillStyle = "#7cc6f0"; ctx.fillRect(x - w * 0.44, tubTop + h * 0.35, w * 0.88, h * 0.12);
            blob(x, tubTop, w / 2 + lw, s * 0.16, "#e8f6ff", lw);
            for (int i = 0; i < 9; i++) { double bx = x - w * 0.45 + i * w * 0.11, by = tubTop - 4 + Math.sin(t * 2 + i) * 3; blob(bx, by, s * 0.14, s * 0.12, "rgba(255,255,255,.95)", 2); }
        }
        void rub(double x, double y)
        {
            double R = Ds * 0.22, n = now(); bool inside = y < tubTop && pctx.isPointInPath(path, x, y);
            if (step == 0)
            {
                if (!inside) return;
                foam.x.save(); foam.x.clip(path);
                for (int i = 0; i < 2; i++) { foam.x.beginPath(); foam.x.arc(x + rand(-R * 0.5, R * 0.5), y + rand(-R * 0.5, R * 0.5), rand(R * 0.35, R * 0.7), 0, Math.PI * 2); foam.x.fillStyle = "rgba(255,255,255,.97)"; foam.x.fill(); foam.x.strokeStyle = "rgba(160,190,225,.9)"; foam.x.lineWidth = 2; foam.x.stroke(); }
                foam.x.restore(); cov.mark(x, y, R * 1.4); rubbing = 0.4;
                if (n - lastSnd > 120) { lastSnd = n; if (Math.random() < 0.35) { tone(1100, 0.07, "sine", 0.08, 1400); tone(1200, 0.07, "sine", 0.08, 1500, 0.1); } else tone(rand(300, 480), 0.08, "sine", 0.07, rand(650, 900)); }
                if (Math.random() < 0.25) particles.Add(new Particle { x = x, y = y, vx = rand(-40, 40), vy = -rand(40, 90), g = -30, life = 1.2, size = rand(6, 12), color = "rgba(255,255,255,.9)" });
            }
            else if (step == 1)
            {
                foreach (var L in new[] { foam.x, dirt.x }) { L.save(); L.globalCompositeOperation = "destination-out"; L.beginPath(); L.arc(x, y, R * 1.3, 0, Math.PI * 2); L.fill(); L.restore(); }
                if (inside) { wet.x.save(); wet.x.clip(path); wet.x.fillStyle = "rgb(94,160,220)"; wet.x.beginPath(); wet.x.arc(x, y, R * 1.2, 0, Math.PI * 2); wet.x.fill(); wet.x.restore(); }
                cov.mark(x, y, R * 1.4); rubbing = 0.4;
                for (int i = 0; i < 2; i++) particles.Add(new Particle { x = x + rand(-R * 0.6, R * 0.6), y = y + rand(-R * 0.3, R * 0.3), vx = rand(-30, 30), vy = rand(60, 160), g = 600, life = 0.7, size = rand(4, 7), color = "#5ec8f2" });
                if (n - lastSnd > 110) { lastSnd = n; noise(0.18, 0.08, 2600); }
            }
            else
            {
                wet.x.save(); wet.x.globalCompositeOperation = "destination-out"; wet.x.beginPath(); wet.x.arc(x, y, R * 1.4, 0, Math.PI * 2); wet.x.fill(); wet.x.restore();
                cov.mark(x, y, R * 1.5); rubbing = 0.4;
                if (Math.random() < 0.4) particles.Add(new Particle { x = x + rand(-R, R), y = y + rand(-R, R), vx = rand(60, 140), vy = rand(-40, 40), g = 0, life = 0.6, size = rand(4, 8), color = "#ffffff" });
                if (n - lastSnd > 140) { lastSnd = n; noise(0.2, 0.05, 1200); }
            }
            if (cov.ratio() >= NEED[step]) nextStep();
        }
        void nextStep()
        {
            buzz(25); chime();
            if (step == 0) { step = 1; newCover(); say("Pejsek je celý od pěny! Teď ho osprchujeme.", true); }
            else if (step == 1) { foam.x.clearRect(0, 0, W, H); dirt.x.clearRect(0, 0, W, H); step = 2; newCover(); say("A teď ho vysušíme fénem.", true); }
            else
            {
                wet.x.clearRect(0, 0, W, H); step = 3; ptr = null; shake = 1.2; happy = 6;
                for (int i = 0; i < 30; i++) particles.Add(new Particle { x = Dx + rand(-Ds, Ds), y = Dy + rand(0, Ds), vx = rand(-260, 260), vy = rand(-260, -60), g = 500, life = 1, size = rand(4, 7), color = "#5ec8f2" });
                animalSound(ANIMALS.First(a => a.e == "🐶"));
                setTimeout(() => say("Haf haf! Děkuju, jsem čistý a voňavý!", true), 500);
                for (int i = 0; i < 6; i++) particles.Add(new Particle { emoji = "❤️", x = Dx + rand(-Ds, Ds), y = Dy, vx = rand(-40, 40), vy = -rand(80, 150), g = 0, life = 1.8, size = rand(24, 36) });
                confetti(3); reward();
                setTimeout(() => { if (current == this) { setup(true); say("Další pejsek se válel v blátě!", true); } }, 5200);
            }
        }
        public override void enter(bool demo) { setup(true); setTimeout(() => { if (current == this) say("Pejsek se válel v blátě! Umyjeme ho mýdlem.", true); }, 500); }
        public override void resize() { if (path != null) setup(false); }
        public override void update(double dt) { shake = Math.max(0, shake - dt); happy = Math.max(0, happy - dt); rubbing = Math.max(0, rubbing - dt); }
        public override void draw()
        {
            var g = ctx.createLinearGradient(0, 0, 0, H); g.addColorStop(0, "#d9f1ff"); g.addColorStop(1, "#bfe2f7");
            ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
            ctx.fillStyle = "rgba(255,255,255,.5)";
            for (double y = 0; y < H; y += 44) for (double x = ((int)(y / 44)) % 2 == 1 ? 22 : 0; x < W; x += 44) { rrect(ctx, x + 3, y + 3, 38, 38, 8); ctx.fill(); }
            ctx.fillStyle = "#f7d9a8"; ctx.fillRect(0, tubTop + Ds * 1.5, W, H);
            emoji("🦆", W * 0.12, tubTop + Ds * 1.75, 48);
            drawDog();
            double rx = Math.max(0, Dx - Ds * 1.6), ry = Math.max(0, Dy - Ds * 1.3), rw = Math.min(W - rx, Ds * 3.2), rh = Math.min(H - ry, Ds * 2.8);
            Action<LayerRef> part = L => ctx.drawImage(L.c, rx * DPR, ry * DPR, rw * DPR, rh * DPR, rx, ry, rw, rh);
            part(dirt); ctx.globalAlpha = 0.25; part(wet); ctx.globalAlpha = 1; part(foam);
            drawTub();
            if (step < 3) { drawProgress(cov.ratio() / NEED[step]); drawToolbar(TOOLS, step); }
            if (ptr != null && step < 3) toolCursor(TOOLS[step], ptr.x, ptr.y, 70, step == 1 ? -0.4 : step == 2 ? 0.3 : Math.sin(t * 20) * 0.15);
        }
        public override void down(double x, double y, int id)
        {
            if (step > 2) { if (hitR(x, y, Dx, Dy, Ds * 1.4)) { shake = 0.6; happy = 2; animalSound(ANIMALS.First(a => a.e == "🐶")); } return; }
            ptr = new Ptr { x = x, y = y, id = id }; rub(x, y);
        }
        public override void move(double x, double y, int id)
        {
            if (ptr == null || ptr.id != id || step > 2) return;
            double d = Math.hypot(x - ptr.x, y - ptr.y); int n = (int)Math.max(1, Math.ceil(d / 10));
            double sx = ptr.x, sy = ptr.y;
            for (int i = 1; i <= n && step <= 2; i++) rub(sx + (x - sx) * i / n, sy + (y - sy) * i / n);
            if (ptr != null) { ptr.x = x; ptr.y = y; }
        }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }
    }
}
