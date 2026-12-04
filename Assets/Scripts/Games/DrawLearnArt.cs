using System;
using System.Collections.Generic;
using System.Linq;

namespace Bublinky
{
    /// <summary>One stroke of a picture: a polyline in picture units (0..1), maybe filled.</summary>
    public sealed class St
    {
        public double[][] pts; public string fill, color, say; public double z = 1; public bool wide;
        public double[][] rs; public int len;
    }
    public sealed class Ov { public double x, y, rx, ry, rot; public string c; }
    public sealed class Dt { public double x, y, r; public string c; }
    public sealed class Hinge { public bool flap; public double x, y, amp, ph; }

    /// <summary>A picture for Kreslení and the drawn animals: strokes plus decorations.</summary>
    public sealed class Pic
    {
        public string n, acc, snd, word, e; public bool letter;
        public St[] strokes;
        public double[][] eyes, smiles, rings, lines, rects; public string[] rectColors;
        public Dt[] dots; public Ov[] ovals;
        public Hinge[] hinge; public Dictionary<string, int> own;
    }

    /// <summary>The picture data of Kreslení, ported from the web version.</summary>
    public static class ArtData
    {
        const double TAU = Math.PI * 2;
        const string INK = G.INK, PINK = "rgba(255,126,154,.55)", W8 = "#ffffff";
        static double[] P(double x, double y) => new[] { x, y };
        static double[][] Pts(params double[] xy) { var r = new double[xy.Length / 2][]; for (int i = 0; i < r.Length; i++) r[i] = new[] { xy[i * 2], xy[i * 2 + 1] }; return r; }
        public static double[][] circ(double cx, double cy, double r, int n = 44, double a0 = -Math.PI / 2) => Enumerable.Range(0, n + 1).Select(i => { double a = a0 + (double)i / n * TAU; return P(cx + Math.cos(a) * r, cy + Math.sin(a) * r); }).ToArray();
        public static double[][] ell(double cx, double cy, double rx, double ry, int n = 44, double a0 = Math.PI) => Enumerable.Range(0, n + 1).Select(i => { double a = a0 + (double)i / n * TAU; return P(cx + Math.cos(a) * rx, cy + Math.sin(a) * ry); }).ToArray();
        public static double[][] rell(double cx, double cy, double rx, double ry, double rot, int n = 40) => Enumerable.Range(0, n + 1).Select(i => { double a = -Math.PI / 2 + (double)i / n * TAU, x = Math.cos(a) * rx, y = Math.sin(a) * ry; return P(cx + x * Math.cos(rot) - y * Math.sin(rot), cy + x * Math.sin(rot) + y * Math.cos(rot)); }).ToArray();
        public static double[][] arc(double cx, double cy, double rx, double ry, double a0, double a1, int n = 18) => Enumerable.Range(0, n + 1).Select(i => { double a = a0 + (a1 - a0) * i / n; return P(cx + Math.cos(a) * rx, cy + Math.sin(a) * ry); }).ToArray();
        public static double[][] polar(double cx, double cy, Func<double, double> rf, int n = 90) => Enumerable.Range(0, n + 1).Select(i => { double a = -Math.PI / 2 + (double)i / n * TAU, r = rf(a); return P(cx + Math.cos(a) * r, cy + Math.sin(a) * r); }).ToArray();
        public static double[][] quad(double[] p0, double[] c, double[] p1, int n = 14) => Enumerable.Range(0, n + 1).Select(i => { double k = (double)i / n, u = 1 - k; return P(u * u * p0[0] + 2 * u * k * c[0] + k * k * p1[0], u * u * p0[1] + 2 * u * k * c[1] + k * k * p1[1]); }).ToArray();
        public static double[][] chain(params double[][][] parts) { var acc = new List<double[]>(); foreach (var p in parts) acc.AddRange(acc.Count > 0 ? p.Skip(1) : p); return acc.ToArray(); }
        static double[][] mirror(double[][] pts) => pts.Select(p => P(1 - p[0], p[1])).ToArray();
        static double[][] Tail(double[][] a) => a.Skip(1).ToArray();
        static double[][] Cat(params double[][][] parts) => parts.SelectMany(p => p).ToArray();
        static Dt dot(double x, double y, double r, string c) => new Dt { x = x, y = y, r = r, c = c };
        static Ov ov(double x, double y, double rx, double ry, string c, double rot) => new Ov { x = x, y = y, rx = rx, ry = ry, c = c, rot = rot };
        static double[] V3(double a, double b, double c) => new[] { a, b, c };
        static double[] V4(double a, double b, double c, double d) => new[] { a, b, c, d };
        static St S(double[][] pts, string fill = null, string say = null, double z = 1, string color = null, bool wide = false) => new St { pts = pts, fill = fill, say = say, z = z, color = color, wide = wide };

        public static double[][] resample(double[][] pts, double step)
        {
            var @out = new List<double[]> { pts[0] };
            for (int i = 1; i < pts.Length; i++)
            {
                double ax = @out[@out.Count - 1][0], ay = @out[@out.Count - 1][1], bx = pts[i][0], by = pts[i][1];
                double d = Math.hypot(bx - ax, by - ay);
                while (d >= step) { double k = step / d; ax += (bx - ax) * k; ay += (by - ay) * k; @out.Add(P(ax, ay)); d = Math.hypot(bx - ax, by - ay); }
            }
            var last = pts[pts.Length - 1]; var lo = @out[@out.Count - 1];
            if (Math.hypot(last[0] - lo[0], last[1] - lo[1]) > step * 0.3) @out.Add(last);
            return @out.ToArray();
        }

        public static readonly Pic[] PICS, ANIMAL_PICS, EXTRA_ART, LETTERS, ALL_ART;

        static ArtData()
        {
            var heart = Enumerable.Range(0, 61).Select(i => { double a = i / 60.0 * TAU; return P(0.5 + 16 * Math.pow(Math.sin(a), 3) / 42, 0.47 - (13 * Math.cos(a) - 5 * Math.cos(2 * a) - 2 * Math.cos(3 * a) - Math.cos(4 * a)) / 42); }).ToArray();
            var starL = Enumerable.Range(0, 10).Select(i => { double a = -Math.PI / 2 + i * Math.PI / 5, r = i % 2 == 1 ? 0.17 : 0.38; return P(0.5 + Math.cos(a) * r, 0.54 + Math.sin(a) * r); }).ToList(); starL.Add(starL[0]);
            var star = starL.ToArray();

            var sunRays = Enumerable.Range(0, 6).Select(k => { double a = -Math.PI / 2 + k * TAU / 6; return S(Pts(0.5 + Math.cos(a) * 0.27, 0.5 + Math.sin(a) * 0.27, 0.5 + Math.cos(a) * 0.41, 0.5 + Math.sin(a) * 0.41), color: "#ff9f1c", say: k == 0 ? "Teď paprsky." : null); });
            PICS = new[] {
                new Pic { n = "Sluníčko", acc = "sluníčko", strokes = new[] { S(circ(0.5, 0.5, 0.2), "#ffd23f", "Nejdřív nakreslíme kolečko.") }.Concat(sunRays).Concat(new[] { S(arc(0.5, 0.5, 0.1, 0.09, 0.15 * Math.PI, 0.85 * Math.PI), say: "A úsměv!") }).ToArray(),
                    eyes = new[] { V3(0.43, 0.44, 0.025), V3(0.57, 0.44, 0.025) }, dots = new[] { dot(0.38, 0.54, 0.03, PINK), dot(0.62, 0.54, 0.03, PINK) } },
                new Pic { n = "Domeček", acc = "domeček", strokes = new[] {
                    S(Pts(0.22, 0.46, 0.22, 0.88, 0.78, 0.88, 0.78, 0.46, 0.22, 0.46), "#ffb4a2", "Nejdřív čtverec."),
                    S(Pts(0.14, 0.48, 0.5, 0.15, 0.86, 0.48, 0.14, 0.48), "#d94a3f", "Pak střechu."),
                    S(Pts(0.42, 0.88, 0.42, 0.66, 0.58, 0.66, 0.58, 0.88), "#8a5a35", "A dveře.") },
                    dots = new[] { dot(0.55, 0.78, 0.015, "#ffd23f") }, rects = new[] { V4(0.62, 0.54, 0.11, 0.1), V4(0.27, 0.54, 0.11, 0.1) }, rectColors = new[] { "#bfe6ff", "#bfe6ff" } },
                new Pic { n = "Kytička", acc = "kytičku", strokes = new[] {
                    S(polar(0.5, 0.35, a => 0.18 * (0.7 + 0.3 * Math.cos(5 * (a + Math.PI / 2)))), "#ff7eb6", "Nakreslíme kvítek."),
                    S(circ(0.5, 0.35, 0.06, 30), "#ffd23f", "Prostředek."),
                    S(Pts(0.5, 0.52, 0.5, 0.93), color: "#3cb46e", say: "Stonek."),
                    S(chain(quad(P(0.5, 0.78), P(0.62, 0.6), P(0.78, 0.64)), quad(P(0.78, 0.64), P(0.68, 0.8), P(0.5, 0.78))), "#58c46a", "A lísteček.") } },
                new Pic { n = "Srdíčko", acc = "srdíčko", strokes = new[] { S(heart, "#ff5a4e", "Nakreslíme srdíčko.") }, ovals = new[] { ov(0.36, 0.33, 0.05, 0.03, "rgba(255,255,255,.6)", -0.6) } },
                new Pic { n = "Hvězdička", acc = "hvězdičku", strokes = new[] { S(star, "#ffc21a", "Nakreslíme hvězdičku. Nahoru, dolů, nahoru, dolů.") }, eyes = new[] { V3(0.45, 0.52, 0.022), V3(0.55, 0.52, 0.022) }, smiles = new[] { V3(0.5, 0.57, 0.04) } },
                new Pic { n = "Strom", acc = "strom", strokes = new[] {
                    S(polar(0.5, 0.36, a => 0.25 * (1 + 0.1 * Math.cos(7 * a))), "#58b85c", "Korunu stromu."),
                    S(Pts(0.44, 0.6, 0.44, 0.92, 0.56, 0.92, 0.56, 0.6), "#8a5a35", "A kmen.") },
                    dots = new[] { dot(0.4, 0.3, 0.032, "#ff5a4e"), dot(0.58, 0.26, 0.032, "#ff5a4e"), dot(0.6, 0.44, 0.032, "#ff5a4e"), dot(0.38, 0.45, 0.032, "#ff5a4e") } },
                new Pic { n = "Autíčko", acc = "autíčko", strokes = new[] {
                    S(Pts(0.1, 0.68, 0.1, 0.52, 0.27, 0.49, 0.36, 0.33, 0.64, 0.33, 0.74, 0.49, 0.9, 0.52, 0.9, 0.68, 0.1, 0.68), "#3d8bff", "Nejdřív auto."),
                    S(circ(0.3, 0.7, 0.085, 30), "#3a3350", "Kolo."),
                    S(circ(0.7, 0.7, 0.085, 30), "#3a3350", "A druhé kolo.") },
                    dots = new[] { dot(0.3, 0.7, 0.035, "#c9cfdb"), dot(0.7, 0.7, 0.035, "#c9cfdb"), dot(0.87, 0.57, 0.02, "#ffe37a") }, rects = new[] { V4(0.4, 0.38, 0.1, 0.1), V4(0.53, 0.38, 0.1, 0.1) }, rectColors = new[] { "#d7f1ff", "#d7f1ff" } },
                new Pic { n = "Balónek", acc = "balónek", strokes = new[] {
                    S(ell(0.5, 0.38, 0.2, 0.25, 44, -Math.PI / 2), "#a066ff", "Velký balónek."),
                    S(Enumerable.Range(0, 25).Select(i => P(0.5 + Math.sin(i / 24.0 * Math.PI * 3) * 0.04, 0.63 + i / 24.0 * 0.32)).ToArray(), say: "A provázek.") },
                    ovals = new[] { ov(0.42, 0.28, 0.05, 0.03, "rgba(255,255,255,.55)", -0.6) } },
                new Pic { n = "Sněhulák", acc = "sněhuláka", strokes = new[] { S(circ(0.5, 0.71, 0.2), "#ffffff", "Velká koule."), S(circ(0.5, 0.35, 0.15), "#ffffff", "Malá koule.") },
                    eyes = new[] { V3(0.45, 0.31, 0.02), V3(0.55, 0.31, 0.02) }, dots = new[] { dot(0.5, 0.64, 0.02, INK), dot(0.5, 0.74, 0.02, INK), dot(0.5, 0.38, 0.025, "#ff8a2a") }, smiles = new[] { V3(0.5, 0.39, 0.05) } },
                new Pic { n = "Duha", acc = "duhu", strokes = new[] {
                    S(arc(0.5, 0.75, 0.4, 0.4, Math.PI, TAU, 30), color: "#ff5a4e", wide: true, say: "Červený oblouk."),
                    S(arc(0.5, 0.75, 0.31, 0.31, Math.PI, TAU, 26), color: "#ffc21a", wide: true, say: "Žlutý oblouk."),
                    S(arc(0.5, 0.75, 0.22, 0.22, Math.PI, TAU, 22), color: "#3d8bff", wide: true, say: "Modrý oblouk.") } },
                new Pic { n = "Raketa", acc = "raketu", strokes = new[] {
                    S(Pts(0.5, 0.1, 0.62, 0.3, 0.62, 0.72, 0.38, 0.72, 0.38, 0.3, 0.5, 0.1), "#e8eef7", "Nejdřív raketu."),
                    S(Pts(0.38, 0.52, 0.25, 0.76, 0.38, 0.72), "#ff5a4e", "Křidélko.", 0),
                    S(Pts(0.62, 0.52, 0.75, 0.76, 0.62, 0.72), "#ff5a4e", "Druhé křidélko.", 0),
                    S(Pts(0.43, 0.72, 0.5, 0.93, 0.57, 0.72), "#ffb020", "A oheň!", 0) },
                    dots = new[] { dot(0.5, 0.42, 0.065, INK), dot(0.5, 0.42, 0.05, "#7cc6f0") } },
                new Pic { n = "Hříbek", acc = "hříbek", strokes = new[] {
                    S(chain(arc(0.5, 0.52, 0.34, 0.3, Math.PI, TAU, 30), Pts(0.84, 0.52, 0.16, 0.52)), "#ff5a4e", "Klobouček."),
                    S(Pts(0.4, 0.52, 0.38, 0.86, 0.62, 0.86, 0.6, 0.52), "#fff1dc", "Nožička.", 0) },
                    dots = new[] { dot(0.38, 0.38, 0.04, "#fff"), dot(0.58, 0.32, 0.05, "#fff"), dot(0.7, 0.44, 0.03, "#fff"), dot(0.28, 0.47, 0.025, "#fff") }, eyes = new[] { V3(0.45, 0.66, 0.02), V3(0.55, 0.66, 0.02) }, smiles = new[] { V3(0.5, 0.71, 0.04) } },
            };

            var wing = chain(quad(P(0.47, 0.42), P(0.08, 0.02), P(0.13, 0.46)), quad(P(0.13, 0.46), P(0.3, 0.52), P(0.47, 0.5)), quad(P(0.47, 0.5), P(0.1, 0.62), P(0.22, 0.82)), quad(P(0.22, 0.82), P(0.4, 0.84), P(0.47, 0.56)), Pts(0.47, 0.56, 0.47, 0.42));
            var head = chain(quad(P(0.2, 0.38), P(0.3, 0.72), P(0.5, 0.8)), quad(P(0.5, 0.8), P(0.7, 0.72), P(0.8, 0.38)), quad(P(0.8, 0.38), P(0.5, 0.26), P(0.2, 0.38)));
            ANIMAL_PICS = new[] {
                new Pic { n = "Motýlek", acc = "motýlka", snd = "🦋", strokes = new[] {
                    S(wing, "#ff7eb6", "Levé křídlo."), S(mirror(wing), "#ff7eb6", "Pravé křídlo."),
                    S(ell(0.5, 0.52, 0.05, 0.25, 40, -Math.PI / 2), "#6b4f9e", "Tělíčko.", 2),
                    S(Pts(0.48, 0.29, 0.4, 0.13), say: "Tykadla."), S(Pts(0.52, 0.29, 0.6, 0.13)) },
                    dots = new[] { dot(0.27, 0.3, 0.05, "#ffd23f"), dot(0.73, 0.3, 0.05, "#ffd23f"), dot(0.31, 0.68, 0.035, "#7cc6f0"), dot(0.69, 0.68, 0.035, "#7cc6f0"), dot(0.4, 0.13, 0.02, INK), dot(0.6, 0.13, 0.02, INK) },
                    eyes = new[] { V3(0.485, 0.33, 0.012), V3(0.515, 0.33, 0.012) } },
                new Pic { n = "Pejsek", acc = "pejska", snd = "🐶", strokes = new[] {
                    S(circ(0.5, 0.52, 0.25), "#e0b07a", "Hlavička."),
                    S(rell(0.26, 0.5, 0.09, 0.2, 0.25), "#8a5a35", "Ouško.", 2),
                    S(rell(0.74, 0.5, 0.09, 0.2, -0.25), "#8a5a35", "Druhé ouško.", 2),
                    S(ell(0.5, 0.64, 0.13, 0.09), "#fff1dc", "Čumáček.", 2) },
                    eyes = new[] { V3(0.41, 0.45, 0.03), V3(0.59, 0.45, 0.03) }, ovals = new[] { ov(0.5, 0.59, 0.04, 0.028, INK, 0), ov(0.5, 0.72, 0.025, 0.03, "#ff7e9a", 0) }, smiles = new[] { V3(0.5, 0.65, 0.05) } },
                new Pic { n = "Kočička", acc = "kočičku", snd = "🐱", strokes = new[] {
                    S(circ(0.5, 0.56, 0.25), "#ffb15c", "Hlavička."),
                    S(Pts(0.3, 0.42, 0.32, 0.17, 0.47, 0.32), "#ffb15c", "Ouško.", 0),
                    S(Pts(0.53, 0.32, 0.68, 0.17, 0.7, 0.42), "#ffb15c", "Druhé ouško.", 0),
                    S(Pts(0.12, 0.6, 0.36, 0.63), say: "Fousky."), S(Pts(0.64, 0.63, 0.88, 0.6)) },
                    eyes = new[] { V3(0.41, 0.52, 0.03), V3(0.59, 0.52, 0.03) }, dots = new[] { dot(0.5, 0.61, 0.025, "#ff7e9a"), dot(0.36, 0.6, 0.03, PINK), dot(0.64, 0.6, 0.03, PINK) }, smiles = new[] { V3(0.47, 0.63, 0.03), V3(0.53, 0.63, 0.03) } },
                new Pic { n = "Zajíček", acc = "zajíčka", snd = "🐰", strokes = new[] {
                    S(circ(0.5, 0.63, 0.22), "#f4f1ea", "Hlavička."),
                    S(rell(0.4, 0.27, 0.07, 0.19, -0.15), "#f4f1ea", "Dlouhé ouško.", 0),
                    S(rell(0.6, 0.27, 0.07, 0.19, 0.15), "#f4f1ea", "Druhé ouško.", 0) },
                    ovals = new[] { ov(0.4, 0.28, 0.035, 0.13, "#ffc2d1", -0.15), ov(0.6, 0.28, 0.035, 0.13, "#ffc2d1", 0.15), ov(0.5, 0.67, 0.03, 0.022, "#ff7e9a", 0) },
                    eyes = new[] { V3(0.42, 0.58, 0.028), V3(0.58, 0.58, 0.028) }, dots = new[] { dot(0.37, 0.68, 0.03, PINK), dot(0.63, 0.68, 0.03, PINK) }, smiles = new[] { V3(0.47, 0.69, 0.03), V3(0.53, 0.69, 0.03) } },
                new Pic { n = "Prasátko", acc = "prasátko", snd = "🐷", strokes = new[] {
                    S(circ(0.5, 0.55, 0.26), "#ffb6c9", "Hlavička."),
                    S(Pts(0.3, 0.38, 0.26, 0.17, 0.44, 0.3), "#ff9ab5", "Ouško.", 0),
                    S(Pts(0.56, 0.3, 0.74, 0.17, 0.7, 0.38), "#ff9ab5", "Druhé ouško.", 0),
                    S(ell(0.5, 0.63, 0.11, 0.08), "#ff9ab5", "Rypáček.", 2) },
                    ovals = new[] { ov(0.465, 0.63, 0.016, 0.024, "#c2456b", 0), ov(0.535, 0.63, 0.016, 0.024, "#c2456b", 0) }, eyes = new[] { V3(0.41, 0.47, 0.028), V3(0.59, 0.47, 0.028) } },
                new Pic { n = "Medvídek", acc = "medvídka", snd = "🐻", strokes = new[] {
                    S(circ(0.5, 0.56, 0.25), "#b07a4f", "Hlavička."),
                    S(circ(0.3, 0.34, 0.09, 30), "#b07a4f", "Ouško.", 0),
                    S(circ(0.7, 0.34, 0.09, 30), "#b07a4f", "Druhé ouško.", 0),
                    S(ell(0.5, 0.65, 0.12, 0.09), "#e8c49c", "Čumáček.", 2) },
                    dots = new[] { dot(0.3, 0.34, 0.045, "#e8c49c"), dot(0.7, 0.34, 0.045, "#e8c49c") }, ovals = new[] { ov(0.5, 0.61, 0.04, 0.028, INK, 0) }, eyes = new[] { V3(0.41, 0.49, 0.028), V3(0.59, 0.49, 0.028) }, smiles = new[] { V3(0.5, 0.65, 0.045) } },
                new Pic { n = "Ptáček", acc = "ptáčka", snd = "bird", strokes = new[] {
                    S(circ(0.48, 0.55, 0.24), "#7cc6f0", "Kulaté tělíčko."),
                    S(Pts(0.7, 0.45, 0.87, 0.5, 0.7, 0.56), "#ffb020", "Zobáček.", 2),
                    S(chain(quad(P(0.3, 0.56), P(0.42, 0.78), P(0.6, 0.62)), quad(P(0.6, 0.62), P(0.46, 0.5), P(0.3, 0.56))), "#4aa6dc", "Křidélko.", 2),
                    S(Pts(0.42, 0.78, 0.4, 0.92), color: "#ffb020", say: "Nožičky."), S(Pts(0.54, 0.78, 0.56, 0.92), color: "#ffb020") },
                    eyes = new[] { V3(0.6, 0.47, 0.03) }, dots = new[] { dot(0.62, 0.56, 0.028, PINK) } },
                new Pic { n = "Rybička", acc = "rybičku", snd = "🐟", strokes = new[] {
                    S(ell(0.44, 0.5, 0.28, 0.19), "#2bb5c9", "Tělíčko."),
                    S(Pts(0.71, 0.5, 0.9, 0.32, 0.9, 0.68, 0.71, 0.5), "#ff8a2a", "Ocásek.") },
                    dots = new[] { dot(0.3, 0.46, 0.045, "#ffffff") }, eyes = new[] { V3(0.31, 0.46, 0.025) }, smiles = new[] { V3(0.24, 0.53, 0.035) }, rings = new[] { V3(0.14, 0.26, 0.03), V3(0.2, 0.16, 0.02) } },
                new Pic { n = "Želva", acc = "želvu", snd = "🐢", strokes = new[] {
                    S(chain(arc(0.48, 0.64, 0.3, 0.3, Math.PI, TAU, 30), Pts(0.78, 0.64, 0.18, 0.64)), "#3cb46e", "Krunýř."),
                    S(circ(0.84, 0.56, 0.08, 30), "#9ed47a", "Hlavička.", 0),
                    S(circ(0.3, 0.68, 0.06, 26), "#9ed47a", "Nožičky.", 0), S(circ(0.66, 0.68, 0.06, 26), "#9ed47a", z: 0) },
                    ovals = new[] { ov(0.48, 0.5, 0.07, 0.06, "#2a8f55", 0), ov(0.33, 0.56, 0.05, 0.04, "#2a8f55", 0), ov(0.63, 0.56, 0.05, 0.04, "#2a8f55", 0) }, eyes = new[] { V3(0.87, 0.54, 0.018) }, smiles = new[] { V3(0.85, 0.58, 0.025) } },
                new Pic { n = "Žabka", acc = "žabku", snd = "🐸", strokes = new[] {
                    S(ell(0.5, 0.6, 0.31, 0.21), "#58c46a", "Široká hlava."),
                    S(circ(0.36, 0.41, 0.09, 30), "#58c46a", "Očička.", 0), S(circ(0.64, 0.41, 0.09, 30), "#58c46a", z: 0) },
                    dots = new[] { dot(0.36, 0.41, 0.06, "#fff"), dot(0.64, 0.41, 0.06, "#fff"), dot(0.3, 0.64, 0.035, PINK), dot(0.7, 0.64, 0.035, PINK) }, eyes = new[] { V3(0.37, 0.42, 0.03), V3(0.65, 0.42, 0.03) }, smiles = new[] { V3(0.5, 0.58, 0.14) } },
                new Pic { n = "Myška", acc = "myšku", snd = "🐭", strokes = new[] {
                    S(circ(0.5, 0.6, 0.21), "#c9cfdb", "Hlavička."),
                    S(circ(0.32, 0.37, 0.11, 30), "#c9cfdb", "Kulaté ouško.", 0), S(circ(0.68, 0.37, 0.11, 30), "#c9cfdb", "Druhé ouško.", 0) },
                    dots = new[] { dot(0.32, 0.37, 0.06, "#ffc2d1"), dot(0.68, 0.37, 0.06, "#ffc2d1"), dot(0.5, 0.67, 0.025, "#ff7e9a") }, eyes = new[] { V3(0.43, 0.56, 0.026), V3(0.57, 0.56, 0.026) },
                    lines = new[] { V4(0.34, 0.66, 0.18, 0.63), V4(0.34, 0.7, 0.19, 0.73), V4(0.66, 0.66, 0.82, 0.63), V4(0.66, 0.7, 0.81, 0.73) } },
                new Pic { n = "Kuřátko", acc = "kuřátko", snd = "chick", strokes = new[] {
                    S(circ(0.5, 0.58, 0.26), "#ffd23f", "Kulaté kuřátko."),
                    S(Pts(0.44, 0.55, 0.5, 0.64, 0.56, 0.55, 0.44, 0.55), "#ff8a2a", "Zobáček.", 2),
                    S(Pts(0.42, 0.83, 0.4, 0.94), color: "#ff8a2a", say: "Nožičky."), S(Pts(0.58, 0.83, 0.6, 0.94), color: "#ff8a2a") },
                    eyes = new[] { V3(0.42, 0.48, 0.028), V3(0.58, 0.48, 0.028) }, dots = new[] { dot(0.34, 0.58, 0.03, PINK), dot(0.66, 0.58, 0.03, PINK) }, ovals = new[] { ov(0.27, 0.66, 0.05, 0.09, "#f2b900", 0.5), ov(0.73, 0.66, 0.05, 0.09, "#f2b900", -0.5) }, lines = new[] { V4(0.5, 0.32, 0.47, 0.25), V4(0.5, 0.32, 0.54, 0.24) } },
                new Pic { n = "Slon", acc = "slona", snd = "🐘", strokes = new[] {
                    S(circ(0.5, 0.44, 0.2), "#a7b3c4", "Hlavička."),
                    S(rell(0.24, 0.45, 0.15, 0.2, 0.1), "#a7b3c4", "Velké ucho.", 0),
                    S(rell(0.76, 0.45, 0.15, 0.2, -0.1), "#a7b3c4", "Druhé ucho.", 0),
                    S(chain(Pts(0.44, 0.56, 0.43, 0.8), quad(P(0.43, 0.8), P(0.45, 0.92), P(0.56, 0.9)), quad(P(0.56, 0.9), P(0.63, 0.86), P(0.58, 0.82)), Pts(0.58, 0.82, 0.56, 0.8, 0.56, 0.56)), "#a7b3c4", "Dlouhý chobot.", 2) },
                    ovals = new[] { ov(0.24, 0.46, 0.09, 0.13, "#ffc2d1", 0.1), ov(0.76, 0.46, 0.09, 0.13, "#ffc2d1", -0.1) },
                    eyes = new[] { V3(0.42, 0.4, 0.026), V3(0.58, 0.4, 0.026) }, dots = new[] { dot(0.37, 0.5, 0.03, PINK), dot(0.63, 0.5, 0.03, PINK) }, lines = new[] { V4(0.47, 0.66, 0.53, 0.66), V4(0.47, 0.73, 0.53, 0.73) } },
                new Pic { n = "Lev", acc = "lva", snd = "🦁", strokes = new[] {
                    S(polar(0.5, 0.52, a => 0.32 * (1 + 0.08 * Math.cos(10 * a))), "#e08a2c", "Velká hříva."),
                    S(circ(0.5, 0.53, 0.2), "#ffc35c", "Hlavička.", 2),
                    S(circ(0.34, 0.33, 0.065, 26), "#ffc35c", "Ouška.", 1.5), S(circ(0.66, 0.33, 0.065, 26), "#ffc35c", z: 1.5) },
                    ovals = new[] { ov(0.5, 0.63, 0.1, 0.07, "#fff1dc", 0), ov(0.5, 0.58, 0.04, 0.028, "#7a4a2c", 0) }, eyes = new[] { V3(0.42, 0.48, 0.026), V3(0.58, 0.48, 0.026) }, dots = new[] { dot(0.34, 0.33, 0.03, "#e08a2c"), dot(0.66, 0.33, 0.03, "#e08a2c") }, smiles = new[] { V3(0.46, 0.63, 0.035), V3(0.54, 0.63, 0.035) } },
                new Pic { n = "Žirafa", acc = "žirafu", snd = "🦒", strokes = new[] {
                    S(ell(0.5, 0.36, 0.14, 0.17, 40, -Math.PI / 2), "#ffd166", "Hlavička.", 2),
                    S(Pts(0.44, 0.5, 0.42, 0.95, 0.58, 0.95, 0.56, 0.5), "#ffd166", "Dlouhý krk."),
                    S(Pts(0.45, 0.21, 0.43, 0.1), say: "Růžky."), S(Pts(0.55, 0.21, 0.57, 0.1)),
                    S(rell(0.32, 0.28, 0.06, 0.03, -0.4, 24), "#ffd166", "Ouška.", 0), S(rell(0.68, 0.28, 0.06, 0.03, 0.4, 24), "#ffd166", z: 0) },
                    dots = new[] { dot(0.43, 0.1, 0.025, "#8a5a35"), dot(0.57, 0.1, 0.025, "#8a5a35"), dot(0.46, 0.64, 0.03, "#c98e3d"), dot(0.53, 0.75, 0.025, "#c98e3d"), dot(0.47, 0.86, 0.028, "#c98e3d"), dot(0.42, 0.26, 0.02, "#c98e3d"), dot(0.59, 0.3, 0.018, "#c98e3d") },
                    ovals = new[] { ov(0.5, 0.45, 0.09, 0.06, "#ffe8b0", 0) }, eyes = new[] { V3(0.44, 0.34, 0.024), V3(0.56, 0.34, 0.024) }, smiles = new[] { V3(0.5, 0.46, 0.035) } },
                new Pic { n = "Kravička", acc = "kravičku", snd = "🐄", strokes = new[] {
                    S(ell(0.5, 0.5, 0.21, 0.24, 44, -Math.PI / 2), "#ffffff", "Hlavička."),
                    S(rell(0.23, 0.42, 0.1, 0.05, -0.3, 26), "#ffffff", "Ouško.", 0),
                    S(rell(0.77, 0.42, 0.1, 0.05, 0.3, 26), "#ffffff", "Druhé ouško.", 0),
                    S(ell(0.5, 0.68, 0.16, 0.1), "#ffb6c9", "Čumák.", 2),
                    S(Pts(0.38, 0.3, 0.33, 0.15), color: "#f2d3a0", say: "Růžky."), S(Pts(0.62, 0.3, 0.67, 0.15), color: "#f2d3a0") },
                    ovals = new[] { ov(0.38, 0.36, 0.06, 0.07, INK, 0.3), ov(0.62, 0.52, 0.05, 0.05, INK, 0), ov(0.45, 0.69, 0.018, 0.026, "#c2456b", 0), ov(0.55, 0.69, 0.018, 0.026, "#c2456b", 0) },
                    eyes = new[] { V3(0.42, 0.48, 0.026), V3(0.58, 0.48, 0.026) } },
                new Pic { n = "Beruška", acc = "berušku", strokes = new[] {
                    S(circ(0.5, 0.57, 0.27), "#ff5a4e", "Kulatá beruška."),
                    S(circ(0.5, 0.29, 0.13, 30, Math.PI / 2), "#3a3350", "Hlavička.", 0),
                    S(Pts(0.5, 0.31, 0.5, 0.84), say: "Čára uprostřed."),
                    S(Pts(0.45, 0.18, 0.38, 0.07), say: "Tykadla."), S(Pts(0.55, 0.18, 0.62, 0.07)) },
                    ovals = new[] { ov(0.38, 0.47, 0.05, 0.05, INK, 0), ov(0.62, 0.47, 0.05, 0.05, INK, 0), ov(0.34, 0.65, 0.045, 0.045, INK, 0), ov(0.66, 0.65, 0.045, 0.045, INK, 0), ov(0.43, 0.76, 0.03, 0.03, INK, 0), ov(0.57, 0.76, 0.03, 0.03, INK, 0) },
                    dots = new[] { dot(0.45, 0.25, 0.035, "#fff"), dot(0.55, 0.25, 0.035, "#fff"), dot(0.38, 0.07, 0.02, INK), dot(0.62, 0.07, 0.02, INK) }, eyes = new[] { V3(0.455, 0.255, 0.018), V3(0.555, 0.255, 0.018) } },
                new Pic { n = "Sova", acc = "sovu", snd = "🦉", strokes = new[] {
                    S(ell(0.5, 0.56, 0.27, 0.33, 44, -Math.PI / 2), "#a0734f", "Tělíčko."),
                    S(Pts(0.28, 0.33, 0.26, 0.13, 0.42, 0.27), "#a0734f", "Ouška.", 0),
                    S(Pts(0.58, 0.27, 0.74, 0.13, 0.72, 0.33), "#a0734f", z: 0),
                    S(circ(0.39, 0.44, 0.1, 30), "#ffffff", "Velké oko.", 2),
                    S(circ(0.61, 0.44, 0.1, 30), "#ffffff", "Druhé oko.", 2),
                    S(Pts(0.46, 0.53, 0.5, 0.61, 0.54, 0.53, 0.46, 0.53), "#ffb020", "Zobáček.", 3) },
                    ovals = new[] { ov(0.5, 0.73, 0.15, 0.13, "#e8c49c", 0) }, eyes = new[] { V3(0.39, 0.44, 0.05), V3(0.61, 0.44, 0.05) },
                    smiles = new[] { V3(0.45, 0.69, 0.03), V3(0.55, 0.69, 0.03), V3(0.5, 0.76, 0.03), V3(0.44, 0.81, 0.025), V3(0.56, 0.81, 0.025) } },
                new Pic { n = "Koník", acc = "koníka", snd = "🐴", strokes = new[] {
                    S(ell(0.5, 0.46, 0.17, 0.26, 44, -Math.PI / 2), "#b07a4f", "Dlouhá hlavička."),
                    S(Pts(0.37, 0.27, 0.35, 0.1, 0.46, 0.22), "#b07a4f", "Ouška.", 0),
                    S(Pts(0.54, 0.22, 0.65, 0.1, 0.63, 0.27), "#b07a4f", z: 0),
                    S(ell(0.5, 0.23, 0.09, 0.06, 30, -Math.PI / 2), "#5b3a22", "Hříva.", 1.5),
                    S(ell(0.5, 0.68, 0.14, 0.1), "#e8c49c", "Čumák.", 2) },
                    ovals = new[] { ov(0.45, 0.68, 0.018, 0.026, "#7a4a2c", 0), ov(0.55, 0.68, 0.018, 0.026, "#7a4a2c", 0), ov(0.5, 0.36, 0.03, 0.05, "#ffffff", 0) },
                    eyes = new[] { V3(0.42, 0.44, 0.026), V3(0.58, 0.44, 0.026) }, dots = new[] { dot(0.38, 0.54, 0.028, PINK), dot(0.62, 0.54, 0.028, PINK) }, smiles = new[] { V3(0.5, 0.72, 0.04) } },
                new Pic { n = "Opička", acc = "opičku", snd = "🐵", strokes = new[] {
                    S(circ(0.5, 0.5, 0.24), "#8a5a35", "Hlavička."),
                    S(circ(0.23, 0.5, 0.09, 30), "#8a5a35", "Ouška.", 0), S(circ(0.77, 0.5, 0.09, 30), "#8a5a35", z: 0),
                    S(ell(0.5, 0.57, 0.17, 0.15), "#f2c99a", "Obličej.", 2) },
                    dots = new[] { dot(0.23, 0.5, 0.045, "#f2c99a"), dot(0.77, 0.5, 0.045, "#f2c99a"), dot(0.37, 0.6, 0.025, PINK), dot(0.63, 0.6, 0.025, PINK) },
                    ovals = new[] { ov(0.47, 0.58, 0.012, 0.018, INK, 0), ov(0.53, 0.58, 0.012, 0.018, INK, 0) }, eyes = new[] { V3(0.43, 0.49, 0.026), V3(0.57, 0.49, 0.026) },
                    smiles = new[] { V3(0.5, 0.63, 0.07) }, lines = new[] { V4(0.5, 0.26, 0.47, 0.19), V4(0.5, 0.26, 0.53, 0.18) } },
                new Pic { n = "Tygr", acc = "tygra", snd = "🐯", strokes = new[] {
                    S(circ(0.5, 0.55, 0.26), "#ff9f1c", "Hlavička."),
                    S(circ(0.3, 0.33, 0.08, 28), "#ff9f1c", "Ouška.", 0), S(circ(0.7, 0.33, 0.08, 28), "#ff9f1c", z: 0),
                    S(ell(0.5, 0.67, 0.13, 0.09), "#fff6e5", "Čumáček.", 2) },
                    dots = new[] { dot(0.3, 0.33, 0.035, "#fff6e5"), dot(0.7, 0.33, 0.035, "#fff6e5") }, ovals = new[] { ov(0.5, 0.62, 0.035, 0.025, "#c2456b", 0) },
                    lines = new[] { V4(0.5, 0.31, 0.5, 0.4), V4(0.43, 0.33, 0.45, 0.4), V4(0.57, 0.33, 0.55, 0.4), V4(0.25, 0.5, 0.34, 0.53), V4(0.25, 0.58, 0.34, 0.59), V4(0.75, 0.5, 0.66, 0.53), V4(0.75, 0.58, 0.66, 0.59) },
                    eyes = new[] { V3(0.42, 0.49, 0.026), V3(0.58, 0.49, 0.026) }, smiles = new[] { V3(0.46, 0.67, 0.035), V3(0.54, 0.67, 0.035) } },
                new Pic { n = "Panda", acc = "pandu", strokes = new[] {
                    S(circ(0.5, 0.55, 0.26), "#ffffff", "Hlavička."),
                    S(circ(0.29, 0.32, 0.09, 30), "#3a3350", "Černá ouška.", 0), S(circ(0.71, 0.32, 0.09, 30), "#3a3350", z: 0),
                    S(rell(0.4, 0.52, 0.065, 0.09, 0.5, 30), "#3a3350", "Skvrnka kolem oka.", 2),
                    S(rell(0.6, 0.52, 0.065, 0.09, -0.5, 30), "#3a3350", "Druhá skvrnka.", 2) },
                    dots = new[] { dot(0.41, 0.51, 0.03, "#fff"), dot(0.59, 0.51, 0.03, "#fff"), dot(0.33, 0.64, 0.03, PINK), dot(0.67, 0.64, 0.03, PINK) },
                    eyes = new[] { V3(0.41, 0.51, 0.018), V3(0.59, 0.51, 0.018) }, ovals = new[] { ov(0.5, 0.63, 0.04, 0.028, INK, 0) }, smiles = new[] { V3(0.46, 0.67, 0.035), V3(0.54, 0.67, 0.035) } },
                new Pic { n = "Liška", acc = "lišku", snd = "🦊", strokes = new[] {
                    S(head, "#ff8a2a", "Hlavička."),
                    S(Pts(0.24, 0.4, 0.22, 0.1, 0.42, 0.31), "#ff8a2a", "Ouška.", 0), S(Pts(0.58, 0.31, 0.78, 0.1, 0.76, 0.4), "#ff8a2a", z: 0) },
                    ovals = new[] { ov(0.29, 0.28, 0.035, 0.08, "#7a3d12", 0.25), ov(0.71, 0.28, 0.035, 0.08, "#7a3d12", -0.25), ov(0.37, 0.6, 0.1, 0.06, "#fff6e5", 0.6), ov(0.63, 0.6, 0.1, 0.06, "#fff6e5", -0.6), ov(0.5, 0.76, 0.035, 0.025, INK, 0) },
                    eyes = new[] { V3(0.4, 0.49, 0.026), V3(0.6, 0.49, 0.026) } },
                new Pic { n = "Ježek", acc = "ježka", snd = "🦔", strokes = new[] {
                    S(chain(Enumerable.Range(0, 17).Select(i => { double a = Math.PI + i / 16.0 * Math.PI, r = i % 2 == 1 ? 0.25 : 0.33; return P(0.55 + Math.cos(a) * r * 1.05, 0.7 + Math.sin(a) * r); }).ToArray(), Pts(0.2, 0.7, 0.9, 0.7)), "#8a5a35", "Bodlinky."),
                    S(ell(0.24, 0.64, 0.14, 0.1), "#f2c99a", "Čumáček.", 2),
                    S(ell(0.36, 0.76, 0.05, 0.04, 24), "#f2c99a", "Nožičky.", 0), S(ell(0.68, 0.76, 0.05, 0.04, 24), "#f2c99a", z: 0) },
                    dots = new[] { dot(0.1, 0.64, 0.028, INK), dot(0.27, 0.69, 0.025, PINK) }, eyes = new[] { V3(0.22, 0.6, 0.022) }, smiles = new[] { V3(0.17, 0.67, 0.03) } },
                new Pic { n = "Dinosaurus", acc = "dinosaura", snd = "dino", strokes = new[] {
                    S(ell(0.46, 0.6, 0.25, 0.17), "#58c46a", "Velké tělíčko."),
                    S(Pts(0.6, 0.5, 0.68, 0.26, 0.8, 0.19, 0.92, 0.24, 0.9, 0.33, 0.77, 0.34, 0.71, 0.56, 0.6, 0.5), "#58c46a", "Dlouhý krk a hlava.", 2),
                    S(Pts(0.24, 0.54, 0.04, 0.76, 0.27, 0.68), "#58c46a", "Ocásek.", 0),
                    S(Pts(0.33, 0.72, 0.33, 0.9, 0.42, 0.9, 0.42, 0.75), "#4aae5a", "Nožičky.", 0), S(Pts(0.53, 0.75, 0.53, 0.9, 0.62, 0.9, 0.62, 0.72), "#4aae5a", z: 0) },
                    dots = new[] { dot(0.3, 0.46, 0.03, "#ffb020"), dot(0.4, 0.43, 0.035, "#ffb020"), dot(0.5, 0.43, 0.035, "#ffb020"), dot(0.59, 0.46, 0.03, "#ffb020"), dot(0.84, 0.3, 0.02, PINK) },
                    ovals = new[] { ov(0.45, 0.66, 0.13, 0.07, "#9ed47a", 0) }, eyes = new[] { V3(0.82, 0.25, 0.024) }, smiles = new[] { V3(0.87, 0.28, 0.035) } },
            };

            EXTRA_ART = new[] {
                new Pic { n = "Ovečka", strokes = new[] {
                    S(polar(0.5, 0.47, a => 0.31 * (1 + 0.09 * Math.cos(9 * a))), "#ffffff"),
                    S(rell(0.29, 0.52, 0.1, 0.045, 0.45, 26), "#3a3350", z: 1.5), S(rell(0.71, 0.52, 0.1, 0.045, -0.45, 26), "#3a3350", z: 1.5),
                    S(ell(0.5, 0.56, 0.15, 0.19), "#3a3350", z: 2) },
                    dots = new[] { dot(0.45, 0.52, 0.038, W8), dot(0.55, 0.52, 0.038, W8) }, eyes = new[] { V3(0.452, 0.525, 0.022), V3(0.552, 0.525, 0.022) }, ovals = new[] { ov(0.47, 0.66, 0.015, 0.012, "#ff9ab5", 0), ov(0.53, 0.66, 0.015, 0.012, "#ff9ab5", 0) } },
                new Pic { n = "Kozička", strokes = new[] {
                    S(ell(0.5, 0.52, 0.2, 0.26, 44, -Math.PI / 2), "#f4f1ea"),
                    S(rell(0.26, 0.42, 0.12, 0.05, 0.35, 26), "#f4f1ea", z: 0), S(rell(0.74, 0.42, 0.12, 0.05, -0.35, 26), "#f4f1ea", z: 0),
                    S(Pts(0.44, 0.74, 0.5, 0.94, 0.56, 0.74), "#e3dccd", z: 2),
                    S(quad(P(0.42, 0.3), P(0.3, 0.1), P(0.24, 0.2)), color: "#c9a26b"), S(quad(P(0.58, 0.3), P(0.7, 0.1), P(0.76, 0.2)), color: "#c9a26b") },
                    ovals = new[] { ov(0.5, 0.68, 0.1, 0.07, "#ffd6dd", 0), ov(0.465, 0.68, 0.014, 0.02, "#c2456b", 0), ov(0.535, 0.68, 0.014, 0.02, "#c2456b", 0) }, eyes = new[] { V3(0.42, 0.48, 0.026), V3(0.58, 0.48, 0.026) } },
                new Pic { n = "Slepička", strokes = new[] {
                    S(Pts(0.24, 0.56, 0.1, 0.34, 0.28, 0.46), "#ffffff", z: 0),
                    S(ell(0.48, 0.62, 0.3, 0.23), "#ffffff"),
                    S(circ(0.66, 0.37, 0.14), "#ffffff", z: 2),
                    S(Pts(0.78, 0.34, 0.91, 0.38, 0.78, 0.42), "#ffb020", z: 3),
                    S(Pts(0.42, 0.84, 0.4, 0.95), color: "#ffb020"), S(Pts(0.54, 0.84, 0.56, 0.95), color: "#ffb020") },
                    dots = new[] { dot(0.6, 0.22, 0.05, "#ff5a4e"), dot(0.67, 0.2, 0.055, "#ff5a4e"), dot(0.74, 0.23, 0.045, "#ff5a4e"), dot(0.77, 0.48, 0.035, "#ff5a4e"), dot(0.62, 0.42, 0.028, PINK) },
                    ovals = new[] { ov(0.44, 0.62, 0.15, 0.1, "#ece7dc", 0.2) }, eyes = new[] { V3(0.69, 0.34, 0.024) } },
                new Pic { n = "Kachnička", strokes = new[] {
                    S(Pts(0.2, 0.56, 0.08, 0.44, 0.24, 0.5), "#ffd23f", z: 0),
                    S(ell(0.46, 0.63, 0.3, 0.2), "#ffd23f"),
                    S(circ(0.65, 0.37, 0.15), "#ffd23f", z: 2),
                    S(ell(0.84, 0.41, 0.1, 0.045, 30), "#ff8a2a", z: 3) },
                    ovals = new[] { ov(0.42, 0.62, 0.15, 0.09, "#f2b900", 0.25) }, eyes = new[] { V3(0.68, 0.34, 0.026) }, dots = new[] { dot(0.62, 0.44, 0.03, PINK) } },
                new Pic { n = "Veverka", strokes = new[] {
                    S(rell(0.3, 0.42, 0.17, 0.32, -0.25), "#c8742f", z: 0),
                    S(ell(0.56, 0.66, 0.18, 0.22), "#e08a3a"),
                    S(circ(0.6, 0.37, 0.15), "#e08a3a", z: 2),
                    S(Pts(0.5, 0.27, 0.49, 0.12, 0.58, 0.23), "#e08a3a", z: 1.5), S(Pts(0.62, 0.23, 0.7, 0.12, 0.71, 0.27), "#e08a3a", z: 1.5) },
                    ovals = new[] { ov(0.57, 0.7, 0.1, 0.14, "#ffe0b8", 0), ov(0.64, 0.42, 0.03, 0.022, INK, 0), ov(0.32, 0.38, 0.06, 0.18, "#e0995a", -0.25) }, eyes = new[] { V3(0.55, 0.34, 0.025), V3(0.67, 0.34, 0.025) }, dots = new[] { dot(0.52, 0.42, 0.025, PINK) } },
                new Pic { n = "Vlk", strokes = new[] {
                    S(chain(quad(P(0.2, 0.38), P(0.3, 0.72), P(0.5, 0.82)), quad(P(0.5, 0.82), P(0.7, 0.72), P(0.8, 0.38)), quad(P(0.8, 0.38), P(0.5, 0.26), P(0.2, 0.38))), "#9aa3b5"),
                    S(Pts(0.24, 0.4, 0.24, 0.1, 0.42, 0.3), "#9aa3b5", z: 0), S(Pts(0.58, 0.3, 0.76, 0.1, 0.76, 0.4), "#9aa3b5", z: 0) },
                    ovals = new[] { ov(0.3, 0.28, 0.035, 0.08, "#6b7280", 0.15), ov(0.7, 0.28, 0.035, 0.08, "#6b7280", -0.15), ov(0.38, 0.62, 0.1, 0.06, "#eef0f4", 0.6), ov(0.62, 0.62, 0.1, 0.06, "#eef0f4", -0.6), ov(0.5, 0.77, 0.04, 0.028, INK, 0) },
                    eyes = new[] { V3(0.4, 0.5, 0.026), V3(0.6, 0.5, 0.026) } },
                new Pic { n = "Včelka", strokes = new[] {
                    S(ell(0.42, 0.33, 0.11, 0.15, 30), "rgba(207,238,255,.95)", z: 0), S(ell(0.6, 0.31, 0.11, 0.15, 30), "rgba(207,238,255,.95)", z: 0),
                    S(ell(0.54, 0.6, 0.27, 0.19), "#ffd23f"),
                    S(circ(0.26, 0.57, 0.12, 30), "#3a3350", z: 2),
                    S(Pts(0.8, 0.56, 0.92, 0.6, 0.8, 0.64), "#3a3350", z: 0) },
                    ovals = new[] { ov(0.5, 0.6, 0.035, 0.18, "#3a3350", 0), ov(0.64, 0.6, 0.035, 0.17, "#3a3350", 0) }, dots = new[] { dot(0.23, 0.54, 0.035, W8), dot(0.3, 0.54, 0.035, W8) },
                    eyes = new[] { V3(0.232, 0.545, 0.02), V3(0.302, 0.545, 0.02) }, lines = new[] { V4(0.22, 0.46, 0.16, 0.34), V4(0.29, 0.46, 0.32, 0.33) } },
                new Pic { n = "Zebra", strokes = new[] {
                    S(ell(0.5, 0.47, 0.17, 0.27, 44, -Math.PI / 2), "#ffffff"),
                    S(Pts(0.37, 0.28, 0.32, 0.1, 0.45, 0.22), "#ffffff", z: 0), S(Pts(0.55, 0.22, 0.68, 0.1, 0.63, 0.28), "#ffffff", z: 0),
                    S(ell(0.5, 0.69, 0.12, 0.09), "#3a3350", z: 2) },
                    ovals = new[] { ov(0.5, 0.25, 0.1, 0.022, INK, 0), ov(0.5, 0.33, 0.14, 0.022, INK, 0), ov(0.37, 0.48, 0.05, 0.018, INK, 0.3), ov(0.63, 0.48, 0.05, 0.018, INK, -0.3), ov(0.38, 0.57, 0.05, 0.018, INK, 0.3), ov(0.62, 0.57, 0.05, 0.018, INK, -0.3), ov(0.5, 0.15, 0.04, 0.06, INK, 0) },
                    dots = new[] { dot(0.46, 0.69, 0.016, W8), dot(0.54, 0.69, 0.016, W8) }, eyes = new[] { V3(0.43, 0.44, 0.026), V3(0.57, 0.44, 0.026) } },
                new Pic { n = "Hroch", strokes = new[] {
                    S(circ(0.33, 0.32, 0.055, 24), "#a7a3c4", z: 0), S(circ(0.67, 0.32, 0.055, 24), "#a7a3c4", z: 0),
                    S(ell(0.5, 0.52, 0.29, 0.24), "#a7a3c4"),
                    S(ell(0.5, 0.68, 0.25, 0.15), "#c3bfdc", z: 2) },
                    ovals = new[] { ov(0.42, 0.64, 0.025, 0.02, "#6f6a93", 0), ov(0.58, 0.64, 0.025, 0.02, "#6f6a93", 0) }, dots = new[] { dot(0.4, 0.8, 0.025, W8), dot(0.6, 0.8, 0.025, W8) },
                    eyes = new[] { V3(0.41, 0.42, 0.026), V3(0.59, 0.42, 0.026) }, smiles = new[] { V3(0.5, 0.74, 0.08) } },
                new Pic { n = "Krokodýl", strokes = new[] {
                    S(Pts(0.1, 0.62, 0.02, 0.55, 0.14, 0.56), "#58b85c", z: 0),
                    S(ell(0.42, 0.62, 0.32, 0.12), "#58b85c"),
                    S(Pts(0.6, 0.52, 0.95, 0.57, 0.95, 0.66, 0.6, 0.7), "#58b85c", z: 2),
                    S(circ(0.66, 0.48, 0.055, 24), "#58b85c", z: 2.5),
                    S(ell(0.28, 0.76, 0.05, 0.035, 24), "#4aae5a", z: 0), S(ell(0.54, 0.76, 0.05, 0.035, 24), "#4aae5a", z: 0) },
                    dots = new[] { dot(0.25, 0.5, 0.025, "#3d9150"), dot(0.35, 0.49, 0.025, "#3d9150"), dot(0.45, 0.49, 0.025, "#3d9150"), dot(0.92, 0.57, 0.012, INK) },
                    ovals = new[] { ov(0.4, 0.66, 0.2, 0.04, "#9ed47a", 0) }, eyes = new[] { V3(0.665, 0.475, 0.022) }, lines = new[] { V4(0.62, 0.62, 0.93, 0.62) } },
                new Pic { n = "Chobotnice", strokes = new[] {
                    S(Enumerable.Range(0, 13).Select(i => P(0.3 + Math.sin(i / 12.0 * Math.PI * 2) * 0.03, 0.55 + i / 12.0 * 0.33)).ToArray(), color: "#ff7eb6", wide: true),
                    S(Enumerable.Range(0, 13).Select(i => P(0.43 + Math.sin(i / 12.0 * Math.PI * 2 + 1) * 0.03, 0.58 + i / 12.0 * 0.33)).ToArray(), color: "#ff7eb6", wide: true),
                    S(Enumerable.Range(0, 13).Select(i => P(0.57 + Math.sin(i / 12.0 * Math.PI * 2 + 2) * 0.03, 0.58 + i / 12.0 * 0.33)).ToArray(), color: "#ff7eb6", wide: true),
                    S(Enumerable.Range(0, 13).Select(i => P(0.7 + Math.sin(i / 12.0 * Math.PI * 2 + 3) * 0.03, 0.55 + i / 12.0 * 0.33)).ToArray(), color: "#ff7eb6", wide: true),
                    S(ell(0.5, 0.42, 0.26, 0.26, 44, -Math.PI / 2), "#ff7eb6", z: 2) },
                    eyes = new[] { V3(0.42, 0.42, 0.03), V3(0.58, 0.42, 0.03) }, dots = new[] { dot(0.36, 0.5, 0.03, "rgba(255,255,255,.4)"), dot(0.64, 0.5, 0.03, "rgba(255,255,255,.4)"), dot(0.42, 0.28, 0.03, "rgba(255,255,255,.45)") }, smiles = new[] { V3(0.5, 0.52, 0.05) } },
                new Pic { n = "Velryba", strokes = new[] {
                    S(Pts(0.76, 0.52, 0.95, 0.34, 0.9, 0.55, 0.95, 0.74), "#3d8bff", z: 0),
                    S(ell(0.44, 0.57, 0.37, 0.24), "#3d8bff"),
                    S(Pts(0.36, 0.3, 0.34, 0.16), color: "#7cc6f0"), S(Pts(0.36, 0.3, 0.28, 0.2), color: "#7cc6f0"), S(Pts(0.36, 0.3, 0.44, 0.2), color: "#7cc6f0") },
                    ovals = new[] { ov(0.44, 0.7, 0.28, 0.1, "#bde0fe", 0) }, eyes = new[] { V3(0.26, 0.52, 0.03) }, dots = new[] { dot(0.22, 0.6, 0.03, PINK) }, smiles = new[] { V3(0.2, 0.63, 0.07) } },
                new Pic { n = "Krab", strokes = new[] {
                    S(circ(0.17, 0.36, 0.09, 26), "#ff5a4e", z: 2), S(circ(0.83, 0.36, 0.09, 26), "#ff5a4e", z: 2),
                    S(ell(0.5, 0.6, 0.28, 0.18), "#ff5a4e") },
                    lines = new[] { V4(0.26, 0.54, 0.2, 0.44), V4(0.74, 0.54, 0.8, 0.44), V4(0.25, 0.66, 0.12, 0.72), V4(0.27, 0.72, 0.16, 0.82), V4(0.75, 0.66, 0.88, 0.72), V4(0.73, 0.72, 0.84, 0.82), V4(0.43, 0.44, 0.41, 0.32), V4(0.57, 0.44, 0.59, 0.32) },
                    dots = new[] { dot(0.41, 0.3, 0.045, W8), dot(0.59, 0.3, 0.045, W8), dot(0.17, 0.33, 0.03, "#ff8a80"), dot(0.83, 0.33, 0.03, "#ff8a80") }, eyes = new[] { V3(0.41, 0.305, 0.024), V3(0.59, 0.305, 0.024) }, smiles = new[] { V3(0.5, 0.64, 0.06) } },
                new Pic { n = "Tučňák", strokes = new[] {
                    S(rell(0.25, 0.58, 0.06, 0.16, 0.3, 26), "#3a3350", z: 0), S(rell(0.75, 0.58, 0.06, 0.16, -0.3, 26), "#3a3350", z: 0),
                    S(ell(0.5, 0.54, 0.26, 0.37, 44, -Math.PI / 2), "#3a3350"),
                    S(ell(0.5, 0.62, 0.18, 0.27, 40, -Math.PI / 2), "#ffffff", z: 2),
                    S(Pts(0.45, 0.42, 0.5, 0.5, 0.55, 0.42), "#ffb020", z: 3),
                    S(ell(0.42, 0.92, 0.07, 0.03, 24), "#ffb020", z: 0), S(ell(0.58, 0.92, 0.07, 0.03, 24), "#ffb020", z: 0) },
                    dots = new[] { dot(0.43, 0.34, 0.045, W8), dot(0.57, 0.34, 0.045, W8), dot(0.37, 0.46, 0.03, PINK), dot(0.63, 0.46, 0.03, PINK) }, eyes = new[] { V3(0.435, 0.345, 0.024), V3(0.575, 0.345, 0.024) } },
                new Pic { n = "Delfín", strokes = new[] {
                    S(Pts(0.42, 0.38, 0.5, 0.2, 0.58, 0.38), "#7cc6f0", z: 0),
                    S(Pts(0.12, 0.5, 0.02, 0.38, 0.06, 0.55, 0.02, 0.7), "#7cc6f0", z: 0),
                    S(ell(0.84, 0.57, 0.1, 0.045, 30), "#7cc6f0", z: 0),
                    S(ell(0.48, 0.54, 0.38, 0.17), "#7cc6f0") },
                    ovals = new[] { ov(0.5, 0.62, 0.26, 0.07, "#e8f6ff", 0) }, eyes = new[] { V3(0.72, 0.5, 0.026) }, dots = new[] { dot(0.74, 0.58, 0.025, PINK) }, smiles = new[] { V3(0.86, 0.56, 0.05) } },
            };

            Func<double, double, double, double, double[][]> bowl = (x0, cy, r, x1) => Cat(Pts(x0, cy - r, x1, cy - r), Tail(arc(x1, cy, r, r, -Math.PI / 2, Math.PI / 2, 14)), Pts(x0, cy + r));
            var LT = new (string ch, string word, string e, double[][][] strokes)[] {
                ("A", "auto", "🚗", new[] { Pts(0.2, 0.88, 0.5, 0.12, 0.8, 0.88), Pts(0.33, 0.6, 0.67, 0.6) }),
                ("B", "balónek", "🎈", new[] { Pts(0.28, 0.12, 0.28, 0.88), bowl(0.28, 0.31, 0.19, 0.52), bowl(0.28, 0.69, 0.19, 0.55) }),
                ("C", "citron", "🍋", new[] { arc(0.52, 0.5, 0.32, 0.38, -0.25 * Math.PI, -1.75 * Math.PI, 30) }),
                ("D", "dort", "🎂", new[] { Pts(0.28, 0.12, 0.28, 0.88), Cat(Pts(0.28, 0.12, 0.42, 0.12), Tail(arc(0.42, 0.5, 0.32, 0.38, -Math.PI / 2, Math.PI / 2, 22)), Pts(0.28, 0.88)) }),
                ("E", "ementál", "🧀", new[] { Pts(0.72, 0.12, 0.3, 0.12, 0.3, 0.88, 0.72, 0.88), Pts(0.3, 0.5, 0.64, 0.5) }),
                ("F", "fotbal", "⚽", new[] { Pts(0.72, 0.12, 0.3, 0.12, 0.3, 0.88), Pts(0.3, 0.5, 0.64, 0.5) }),
                ("G", "gorila", "🦍", new[] { Cat(arc(0.52, 0.5, 0.32, 0.38, -0.25 * Math.PI, -1.9 * Math.PI, 30), Pts(0.83, 0.5, 0.6, 0.5)) }),
                ("H", "hruška", "🍐", new[] { Pts(0.28, 0.12, 0.28, 0.88), Pts(0.72, 0.12, 0.72, 0.88), Pts(0.28, 0.5, 0.72, 0.5) }),
                ("I", "ibišek", "🌺", new[] { Pts(0.5, 0.12, 0.5, 0.88) }),
                ("J", "jablko", "🍎", new[] { Cat(Pts(0.64, 0.12, 0.64, 0.66), Tail(arc(0.45, 0.66, 0.19, 0.22, 0, Math.PI, 14))) }),
                ("K", "kočka", "🐱", new[] { Pts(0.3, 0.12, 0.3, 0.88), Pts(0.72, 0.12, 0.3, 0.55, 0.74, 0.88) }),
                ("L", "lev", "🦁", new[] { Pts(0.3, 0.12, 0.3, 0.88, 0.72, 0.88) }),
                ("M", "myška", "🐭", new[] { Pts(0.2, 0.88, 0.2, 0.12, 0.5, 0.6, 0.8, 0.12, 0.8, 0.88) }),
                ("N", "nos", "👃", new[] { Pts(0.26, 0.88, 0.26, 0.12, 0.74, 0.88, 0.74, 0.12) }),
                ("O", "opička", "🐵", new[] { arc(0.5, 0.5, 0.3, 0.38, -Math.PI / 2, -Math.PI / 2 - TAU, 40) }),
                ("P", "pejsek", "🐶", new[] { Pts(0.3, 0.88, 0.3, 0.12), bowl(0.3, 0.31, 0.19, 0.52) }),
                ("R", "ryba", "🐟", new[] { Pts(0.3, 0.88, 0.3, 0.12), bowl(0.3, 0.31, 0.19, 0.52), Pts(0.48, 0.5, 0.74, 0.88) }),
                ("S", "slon", "🐘", new[] { Cat(arc(0.5, 0.31, 0.22, 0.19, -0.2 * Math.PI, -1.5 * Math.PI, 18), Tail(arc(0.5, 0.69, 0.24, 0.19, -0.5 * Math.PI, 0.8 * Math.PI, 18))) }),
                ("T", "traktor", "🚜", new[] { Pts(0.2, 0.12, 0.8, 0.12), Pts(0.5, 0.12, 0.5, 0.88) }),
                ("U", "ucho", "👂", new[] { Cat(Pts(0.28, 0.12, 0.28, 0.6), Tail(arc(0.5, 0.6, 0.22, 0.28, Math.PI, 0, 16)), Pts(0.72, 0.12)) }),
                ("V", "vlak", "🚂", new[] { Pts(0.2, 0.12, 0.5, 0.88, 0.8, 0.12) }),
                ("Z", "zebra", "🦓", new[] { Pts(0.25, 0.12, 0.75, 0.12, 0.25, 0.88, 0.75, 0.88) }),
            };
            LETTERS = LT.Select(l => new Pic { n = l.ch, letter = true, word = l.word, e = l.e, strokes = l.strokes.Select((pts, i) => new St { pts = pts, wide = true, color = "#3d8bff", say = i == 0 ? null : "Další čára." }).ToArray() }).ToArray();
            foreach (var p in PICS.Concat(ANIMAL_PICS).Concat(LETTERS)) foreach (var s in p.strokes) { s.rs = resample(s.pts, 0.012); s.len = s.rs.Length; }
            ALL_ART = ANIMAL_PICS.Concat(EXTRA_ART).Concat(PICS).ToArray();
        }
    }
}
