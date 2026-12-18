using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Značky aut (3–5): "Kde je Škoda?" find the car with the same badge. Real logos from logos.json, drawn emblems as the fallback.</summary>
    public sealed class Brands : Game
    {
        readonly bool small;
        public Brands(bool small) { this.small = small; }

        // ---------- logos (baked from logos.json into Resources/Logos) ----------
        static Dictionary<string, Img> logos;
        static Img Logo(string name)
        {
            if (logos == null)
            {
                logos = new Dictionary<string, Img>();
                var idx = Resources.Load<TextAsset>("Logos/index");
                if (idx != null)
                    foreach (var line in idx.text.Split('\n'))
                    {
                        var parts = line.Split('\t'); if (parts.Length < 2) continue;
                        var tex = Resources.Load<Texture2D>("Logos/" + parts[1].Trim());
                        if (tex != null) logos[parts[0]] = new Img(tex);
                    }
            }
            return logos.TryGetValue(name, out var im) ? im : null;
        }

        const string SIL = "#8f97a8";
        static void tintEmoji(string ch, double size, string col, double x, double y)
        {
            var si = silhouette(ch, size); si.silColor = col;
            ctx.drawImage(si, x - si.d / 2, y - si.d / 2, si.d, si.d);
        }
        static void ring(double r, string col, double lw) { ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.strokeStyle = col; ctx.lineWidth = lw; ctx.stroke(); }
        static void disc(double r, string col) { ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.fillStyle = col; ctx.fill(); }
        static void txt(string s, double x, double y, double size, string col, string style = "800") { ctx.font = $"{style} {Math.round(size)}px \"Baloo 2\""; ctx.fillStyle = col; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(s, x, y); }
        static void poly(double[][] pts, double r, string col) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(pts[i][0] * r, pts[i][1] * r); else ctx.moveTo(pts[i][0] * r, pts[i][1] * r); } ctx.closePath(); ctx.fillStyle = col; ctx.fill(); }
        static void line(double[][] pts, double r, string col, double lw) { ctx.beginPath(); for (int i = 0; i < pts.Length; i++) { if (i > 0) ctx.lineTo(pts[i][0] * r, pts[i][1] * r); else ctx.moveTo(pts[i][0] * r, pts[i][1] * r); } ctx.strokeStyle = col; ctx.lineWidth = lw * r; ctx.lineCap = "round"; ctx.lineJoin = "round"; ctx.stroke(); }
        static double[][] Q(params double[] xy) { var r = new double[xy.Length / 2][]; for (int i = 0; i < r.Length; i++) r[i] = new[] { xy[i * 2], xy[i * 2 + 1] }; return r; }

        static readonly Dictionary<string, Action<double>> EMBLEMS = new Dictionary<string, Action<double>>
        {
            ["BMW"] = r =>
            {
                disc(r * 0.95, "#1d1d1f"); disc(r * 0.6, "#ffffff");
                ctx.fillStyle = "#2f8fd6";
                foreach (var a in new[] { Math.PI, 0 }) { ctx.beginPath(); ctx.moveTo(0, 0); ctx.arc(0, 0, r * 0.6, a + Math.PI, a + Math.PI * 1.5); ctx.closePath(); ctx.fill(); }
                ring(r * 0.6, "#c9cfdb", r * 0.05);
                var ls = new[] { "B", "M", "W" }; for (int i = 0; i < 3; i++) { double a = -Math.PI / 2 + (i - 1) * 0.6; txt(ls[i], Math.cos(a) * r * 0.78, Math.sin(a) * r * 0.78, r * 0.26, "#fff"); }
            },
            ["Audi"] = r => { for (int i = 0; i < 4; i++) { ctx.beginPath(); ctx.arc((i - 1.5) * r * 0.4, 0, r * 0.27, 0, Math.PI * 2); ctx.strokeStyle = "#6b7280"; ctx.lineWidth = r * 0.08; ctx.stroke(); } },
            ["Mercedes"] = r =>
            {
                ring(r * 0.85, SIL, r * 0.1);
                ctx.fillStyle = "#6b7280";
                for (int k = 0; k < 3; k++) { double a = -Math.PI / 2 + k * Math.PI * 2 / 3; ctx.beginPath(); ctx.moveTo(Math.cos(a) * r * 0.8, Math.sin(a) * r * 0.8); ctx.lineTo(Math.cos(a + 2.2) * r * 0.12, Math.sin(a + 2.2) * r * 0.12); ctx.lineTo(Math.cos(a - 2.2) * r * 0.12, Math.sin(a - 2.2) * r * 0.12); ctx.closePath(); ctx.fill(); }
            },
            ["Toyota"] = r =>
            {
                ctx.strokeStyle = "#d9262c"; ctx.lineWidth = r * 0.1;
                ctx.beginPath(); ctx.ellipse(0, 0, r * 0.9, r * 0.6, 0, 0, Math.PI * 2); ctx.stroke();
                ctx.beginPath(); ctx.ellipse(0, r * 0.08, r * 0.24, r * 0.48, 0, 0, Math.PI * 2); ctx.stroke();
                ctx.beginPath(); ctx.ellipse(0, -r * 0.28, r * 0.58, r * 0.2, 0, 0, Math.PI * 2); ctx.stroke();
            },
            ["Volkswagen"] = r =>
            {
                disc(r * 0.95, "#1f4fa8"); ring(r * 0.78, "#fff", r * 0.08);
                line(Q(-0.36, -0.62, 0, 0.02, 0.36, -0.62), r, "#fff", 0.1);
                line(Q(-0.66, -0.2, -0.32, 0.58, 0, 0.12, 0.32, 0.58, 0.66, -0.2), r, "#fff", 0.1);
            },
            ["Renault"] = r =>
            {
                poly(Q(0, -0.95, 0.62, 0, 0, 0.95, -0.62, 0), r, "#ffcc1a");
                line(Q(0, -0.85, 0.52, 0, 0, 0.85, -0.52, 0, 0, -0.85), r, "#3a3350", 0.12);
                line(Q(0, -0.45, 0.27, 0, 0, 0.45, -0.27, 0, 0, -0.45), r, "#3a3350", 0.1);
            },
            ["Opel"] = r =>
            {
                disc(r * 0.95, "#2b2340"); ring(r * 0.78, "#ffc21a", r * 0.1);
                poly(Q(-0.92, -0.07, 0.22, -0.07, 0.06, -0.3, 0.92, 0.07, -0.22, 0.07, -0.06, 0.3), r, "#ffc21a");
            },
            ["Citroën"] = r => { line(Q(-0.62, 0.0, 0, -0.38, 0.62, 0.0), r, "#b8233a", 0.2); line(Q(-0.62, 0.45, 0, 0.07, 0.62, 0.45), r, "#b8233a", 0.2); },
            ["Volvo"] = r =>
            {
                ctx.save(); ctx.translate(-r * 0.06, r * 0.06); ring(r * 0.62, "#3f6c94", r * 0.12); ctx.restore();
                line(Q(0.34, -0.38, 0.66, -0.7), r, "#3f6c94", 0.12); poly(Q(0.82, -0.86, 0.42, -0.78, 0.74, -0.46), r, "#3f6c94");
                ctx.fillStyle = "#3f6c94"; rrect(ctx, -r * 0.82, -r * 0.16, r * 1.6, r * 0.34, r * 0.06); ctx.fill(); txt("VOLVO", -r * 0.02, r * 0.02, r * 0.26, "#fff");
            },
            ["Mitsubishi"] = r => { for (int k = 0; k < 3; k++) { ctx.save(); ctx.rotate(k * Math.PI * 2 / 3); poly(Q(0, 0, 0.26, -0.45, 0, -0.9, -0.26, -0.45), r, "#e03a3a"); ctx.restore(); } },
            ["Honda"] = r =>
            {
                ctx.strokeStyle = SIL; ctx.lineWidth = r * 0.1; rrect(ctx, -r * 0.8, -r * 0.7, r * 1.6, r * 1.4, r * 0.4); ctx.stroke();
                poly(Q(-0.48, -0.5, -0.3, -0.5, -0.24, -0.08, 0.24, -0.08, 0.3, -0.5, 0.48, -0.5, 0.36, 0.5, 0.2, 0.5, 0.22, 0.1, -0.22, 0.1, -0.2, 0.5, -0.36, 0.5), r, "#6b7280");
            },
            ["Tesla"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.8, -r * 0.5); ctx.quadraticCurveTo(0, -r * 0.82, r * 0.8, -r * 0.5); ctx.quadraticCurveTo(0, -r * 0.62, -r * 0.8, -r * 0.5); ctx.fillStyle = "#e03a3a"; ctx.fill();
                poly(Q(-0.42, -0.42, 0.42, -0.42, 0.14, -0.3, 0.04, 0.85, -0.04, 0.85, -0.14, -0.3), r, "#e03a3a");
            },
            ["Hyundai"] = r =>
            {
                ctx.strokeStyle = "#1f4fa8"; ctx.lineWidth = r * 0.1; ctx.beginPath(); ctx.ellipse(0, 0, r * 0.9, r * 0.6, 0, 0, Math.PI * 2); ctx.stroke();
                line(Q(-0.28, -0.4, -0.44, 0.4), r, "#1f4fa8", 0.13); line(Q(0.44, -0.4, 0.28, 0.4), r, "#1f4fa8", 0.13); line(Q(-0.36, 0.05, 0.36, -0.05), r, "#1f4fa8", 0.11);
            },
            ["Ford"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.6, 0, 0, Math.PI * 2); ctx.fillStyle = "#1f4fa8"; ctx.fill(); ctx.lineWidth = r * 0.06; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); txt("Ford", 0, r * 0.04, r * 0.58, "#fff", "italic 800"); },
            ["Škoda"] = r =>
            {
                disc(r * 0.95, "#2b2340"); disc(r * 0.78, "#2e9b48");
                ctx.beginPath(); ctx.arc(-r * 0.05, r * 0.05, r * 0.5, Math.PI * 1.02, Math.PI * 1.62); ctx.lineTo(-r * 0.02, -r * 0.02); ctx.closePath(); ctx.fillStyle = "#fff"; ctx.fill();
                poly(Q(-0.1, -0.12, 0.52, -0.02, -0.1, 0.12), r, "#fff"); disc(r * 0.06, "#2b2340");
            },
            ["Tatra"] = r => { disc(r * 0.95, "#d93a32"); ring(r * 0.78, "#fff", r * 0.08); poly(Q(-0.48, -0.5, 0.48, -0.5, 0.48, -0.28, 0.12, -0.28, 0.12, 0.55, -0.12, 0.55, -0.12, -0.28, -0.48, -0.28), r, "#fff"); },
            ["Mazda"] = r => { ring(r * 0.85, SIL, r * 0.09); ctx.beginPath(); ctx.moveTo(-r * 0.6, r * 0.3); ctx.quadraticCurveTo(-r * 0.5, -r * 0.35, -r * 0.25, -r * 0.3); ctx.quadraticCurveTo(-r * 0.05, -r * 0.2, 0, r * 0.25); ctx.quadraticCurveTo(r * 0.05, -r * 0.2, r * 0.25, -r * 0.3); ctx.quadraticCurveTo(r * 0.5, -r * 0.35, r * 0.6, r * 0.3); ctx.strokeStyle = "#6b7280"; ctx.lineWidth = r * 0.1; ctx.lineCap = "round"; ctx.stroke(); },
            ["Subaru"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.62, 0, 0, Math.PI * 2); ctx.fillStyle = "#1f4fa8"; ctx.fill(); starPath(-r * 0.38, -r * 0.1, r * 0.24); ctx.fillStyle = "#fff"; ctx.fill(); foreach (var (x, y) in new[] { (0.2, -0.3), (0.5, -0.18), (0.12, 0.12), (0.42, 0.2), (0.68, 0.02) }) { starPath(x * r, y * r, r * 0.11); ctx.fill(); } },
            ["Kia"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.55, 0, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#d9262c"; ctx.stroke(); txt("KIA", 0, r * 0.04, r * 0.6, "#d9262c"); },
            ["Nissan"] = r => { ring(r * 0.72, SIL, r * 0.12); ctx.fillStyle = "#3a3350"; rrect(ctx, -r * 0.95, -r * 0.2, r * 1.9, r * 0.4, r * 0.06); ctx.fill(); txt("NISSAN", 0, r * 0.02, r * 0.28, "#fff"); },
            ["Peugeot"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, r * 0.18); ctx.quadraticCurveTo(r * 0.58, r * 0.62, 0, r * 0.86); ctx.quadraticCurveTo(-r * 0.58, r * 0.62, -r * 0.62, r * 0.18); ctx.closePath();
                ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#2b2340"; ctx.lineJoin = "round"; ctx.stroke();
                ctx.save(); ctx.translate(0, r * 0.02); ctx.scale(1.3, 1.3);
                poly(Q(-0.4, -0.02, -0.24, -0.34, -0.02, -0.44, 0.06, -0.58, 0.16, -0.4, 0.36, -0.42, 0.26, -0.26, 0.42, -0.16, 0.28, -0.04, 0.42, 0.08, 0.26, 0.16, 0.34, 0.34, 0.1, 0.3, -0.06, 0.4, -0.12, 0.24, -0.28, 0.16, -0.42, 0.1), r, "#2b2340");
                ctx.beginPath(); ctx.arc(-r * 0.16, -r * 0.16, r * 0.05, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); ctx.restore();
            },
            ["Dacia"] = r =>
            {
                line(Q(-0.12, -0.36, -0.5, -0.36, -0.7, 0, -0.5, 0.36, -0.12, 0.36), r, "#3d4f45", 0.18);
                line(Q(0.12, -0.36, 0.5, -0.36, 0.7, 0, 0.5, 0.36, 0.12, 0.36), r, "#3d4f45", 0.18);
                txt("DACIA", 0, r * 0.72, r * 0.22, "#3d4f45");
            },
            ["Seat"] = r =>
            {
                poly(Q(-0.55, -0.55, 0.62, -0.55, 0.52, -0.25, -0.1, -0.25), r, "#3a3350");
                poly(Q(-0.55, -0.25, -0.12, -0.25, 0.55, 0.25, 0.12, 0.25), r, "#6b7280");
                poly(Q(0.55, 0.55, -0.62, 0.55, -0.52, 0.25, 0.1, 0.25), r, "#3a3350");
            },
            ["Cupra"] = r =>
            {
                poly(Q(-0.85, -0.42, -0.5, -0.42, -0.04, 0.62, -0.16, 0.62), r, "#b87333"); poly(Q(0.85, -0.42, 0.5, -0.42, 0.04, 0.62, 0.16, 0.62), r, "#b87333");
                poly(Q(-0.38, -0.42, -0.16, -0.42, -0.02, -0.02), r, "#b87333"); poly(Q(0.38, -0.42, 0.16, -0.42, 0.02, -0.02), r, "#b87333");
            },
            ["Suzuki"] = r => { poly(Q(0.55, -0.62, -0.15, -0.62, -0.55, -0.22, -0.2, 0.02, 0.2, -0.38, 0.55, -0.62), r, "#d9262c"); poly(Q(-0.55, 0.62, 0.15, 0.62, 0.55, 0.22, 0.2, -0.02, -0.2, 0.38, -0.55, 0.62), r, "#d9262c"); },
            ["Lexus"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.92, r * 0.62, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.09; ctx.strokeStyle = SIL; ctx.stroke(); line(Q(0.22, -0.44, -0.32, 0.34, 0.62, 0.34), r, "#6b7280", 0.11); },
            ["Jeep"] = r => { txt("Jeep", 0, r * 0.05, r * 0.72, "#4b5320", "800"); },
            ["Land Rover"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.55, 0, 0, Math.PI * 2); ctx.fillStyle = "#0f4d32"; ctx.fill(); ctx.lineWidth = r * 0.06; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); txt("LAND", 0, -r * 0.14, r * 0.28, "#fff"); txt("ROVER", 0, r * 0.18, r * 0.28, "#fff"); },
            ["Porsche"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.62, -r * 0.72); ctx.quadraticCurveTo(0, -r * 0.82, r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, r * 0.12); ctx.quadraticCurveTo(r * 0.55, r * 0.66, 0, r * 0.88); ctx.quadraticCurveTo(-r * 0.55, r * 0.66, -r * 0.62, r * 0.12); ctx.closePath();
                ctx.fillStyle = "#e8b400"; ctx.fill(); ctx.save(); ctx.clip();
                foreach (var (qx, qy) in new[] { (-1, -1), (1, 1) }) for (int k = 0; k < 3; k++) { ctx.fillStyle = k % 2 == 1 ? "#c8102e" : "#1d1d1f"; ctx.fillRect(qx < 0 ? -r * 0.7 : 0, (qy < 0 ? -r * 0.72 : 0) + k * r * 0.27, r * 0.7, r * 0.14); }
                ctx.restore(); ctx.lineWidth = r * 0.05; ctx.strokeStyle = "#8a6d00"; ctx.stroke();
                ctx.fillStyle = "#e8b400"; rrect(ctx, -r * 0.24, -r * 0.3, r * 0.48, r * 0.6, r * 0.1); ctx.fill(); ctx.stroke();
                tintEmoji("🐎", r * 0.42, "#1d1d1f", 0, 0);
            },
            ["Ferrari"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.55, -r * 0.75); ctx.lineTo(r * 0.55, -r * 0.75); ctx.lineTo(r * 0.55, r * 0.3); ctx.quadraticCurveTo(r * 0.5, r * 0.7, 0, r * 0.88); ctx.quadraticCurveTo(-r * 0.5, r * 0.7, -r * 0.55, r * 0.3); ctx.closePath();
                ctx.fillStyle = "#ffd300"; ctx.fill(); ctx.save(); ctx.clip();
                var fc = new[] { "#009246", "#ffffff", "#ce2b37" }; for (int k = 0; k < 3; k++) { ctx.fillStyle = fc[k]; ctx.fillRect(-r * 0.55 + k * r * 0.367, -r * 0.75, r * 0.37, r * 0.16); }
                ctx.restore(); ctx.lineWidth = r * 0.05; ctx.strokeStyle = "#1d1d1f"; ctx.stroke();
                tintEmoji("🐎", r * 0.85, "#1d1d1f", 0, r * 0.12);
            },
            ["Lamborghini"] = r =>
            {
                ctx.beginPath(); ctx.moveTo(-r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, -r * 0.72); ctx.lineTo(r * 0.62, r * 0.2); ctx.quadraticCurveTo(r * 0.55, r * 0.68, 0, r * 0.88); ctx.quadraticCurveTo(-r * 0.55, r * 0.68, -r * 0.62, r * 0.2); ctx.closePath();
                ctx.fillStyle = "#1d1d1f"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#d4a72c"; ctx.stroke();
                tintEmoji("🐂", r * 0.85, "#d4a72c", 0, r * 0.08);
            },
            ["Mini"] = r =>
            {
                foreach (var sd in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { ctx.fillStyle = "#3a3350"; ctx.fillRect(sd < 0 ? -r * (0.95 - k * 0.08) : r * 0.55, -r * 0.2 + k * r * 0.13, r * (0.4 - k * 0.08), r * 0.07); }
                disc(r * 0.5, "#1d1d1f"); ring(r * 0.42, "#fff", r * 0.05); txt("MINI", 0, r * 0.03, r * 0.3, "#fff");
            },
            ["Chevrolet"] = r =>
            {
                var o = Q(-0.9, -0.14, -0.32, -0.14, -0.26, -0.34, 0.32, -0.34, 0.26, -0.14, 0.9, -0.14, 0.84, 0.14, 0.32, 0.14, 0.26, 0.34, -0.32, 0.34, -0.26, 0.14, -0.9, 0.14);
                poly(o, r, "#d4a72c"); line(o.Concat(new[] { new[] { -0.9, -0.14 } }).ToArray(), r, "#9aa3b5", 0.05);
            },
            ["Lada"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.92, r * 0.62, 0, 0, Math.PI * 2); ctx.fillStyle = "#1f3a6b"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); poly(Q(-0.05, -0.45, 0.3, 0.18, -0.32, 0.18), r, "#c9cfdb"); line(Q(-0.45, 0.28, -0.3, 0.4, 0.32, 0.4, 0.45, 0.28), r, "#c9cfdb", 0.07); },
            ["Infiniti"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.92, r * 0.6, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.09; ctx.strokeStyle = "#6b7280"; ctx.stroke(); poly(Q(-0.62, 0.42, 0, -0.32, 0.62, 0.42, 0.34, 0.42, 0, 0.02, -0.34, 0.42), r, "#6b7280"); },
            ["Polestar"] = r => { poly(Q(0, -0.82, 0.48, 0.02, 0, -0.22, -0.48, 0.02), r, "#3a3350"); poly(Q(0, 0.82, 0.48, -0.02, 0, 0.22, -0.48, -0.02), r, "#3a3350"); },
            ["BYD"] = r => { ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.55, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#c9262c"; ctx.stroke(); txt("BYD", 0, r * 0.04, r * 0.55, "#c9262c"); },
            ["MG"] = r => { var o = Enumerable.Range(0, 8).Select(k => { double a = Math.PI / 8 + k * Math.PI / 4; return new[] { Math.cos(a) * 0.9, Math.sin(a) * 0.9 }; }).ToArray(); poly(o, r, "#c9cfdb"); poly(o.Select(q => new[] { q[0] * 0.84, q[1] * 0.84 }).ToArray(), r, "#a51c30"); txt("MG", 0, r * 0.05, r * 0.66, "#e9edf3"); },
            ["Bentley"] = r =>
            {
                foreach (var sd in new[] { -1, 1 }) for (int k = 0; k < 5; k++) { double y = -r * 0.24 + k * r * 0.12, len = r * (0.55 - k * 0.08); ctx.fillStyle = "#6b7280"; ctx.beginPath(); ctx.moveTo(sd * r * 0.3, y); ctx.lineTo(sd * (r * 0.3 + len), y - r * 0.05); ctx.lineTo(sd * (r * 0.3 + len * 0.92), y + r * 0.05); ctx.lineTo(sd * r * 0.3, y + r * 0.08); ctx.fill(); }
                disc(r * 0.34, "#1d1d1f"); ring(r * 0.34, SIL, r * 0.06); txt("B", 0, r * 0.04, r * 0.44, "#fff");
            },
            ["Rolls-Royce"] = r => { ctx.fillStyle = "#c9cfdb"; rrect(ctx, -r * 0.55, -r * 0.68, r * 1.1, r * 1.36, r * 0.08); ctx.fill(); ctx.fillStyle = "#1d1d1f"; rrect(ctx, -r * 0.46, -r * 0.58, r * 0.92, r * 1.16, r * 0.05); ctx.fill(); txt("R", -r * 0.12, -r * 0.16, r * 0.62, "#c9cfdb"); txt("R", r * 0.12, r * 0.22, r * 0.62, "#c9cfdb"); },
            ["Maserati"] = r =>
            {
                ctx.beginPath(); ctx.ellipse(0, 0, r * 0.62, r * 0.92, 0, 0, Math.PI * 2); ctx.lineWidth = r * 0.07; ctx.strokeStyle = "#1f3f8a"; ctx.stroke();
                line(Q(0, 0.7, 0, -0.55), r, "#1f3f8a", 0.1); line(Q(-0.32, -0.3, -0.3, 0.05, 0.3, 0.05, 0.32, -0.3), r, "#1f3f8a", 0.09);
                foreach (var x in new[] { -0.32, 0, 0.32 }) { double o = x != 0 ? 0.3 : 0; poly(Q(x, -0.72 + o, x + 0.1, -0.5 + o, x - 0.1, -0.5 + o), r, "#1f3f8a"); }
            },
            ["Bugatti"] = r =>
            {
                ctx.beginPath(); ctx.ellipse(0, 0, r * 0.95, r * 0.62, 0, 0, Math.PI * 2); ctx.fillStyle = "#c8102e"; ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#ffffff"; ctx.stroke();
                for (int k = 0; k < 30; k++) { double a = k / 30.0 * Math.PI * 2; ctx.beginPath(); ctx.arc(Math.cos(a) * r * 0.84, Math.sin(a) * r * 0.52, r * 0.025, 0, Math.PI * 2); ctx.fillStyle = "#fff"; ctx.fill(); }
                txt("EB", 0, r * 0.05, r * 0.55, "#fff", "italic 800");
            },
            ["Fiat"] = r => { ctx.fillStyle = "#b8233a"; rrect(ctx, -r * 0.85, -r * 0.6, r * 1.7, r * 1.2, r * 0.45); ctx.fill(); ctx.lineWidth = r * 0.08; ctx.strokeStyle = "#c9cfdb"; ctx.stroke(); txt("FIAT", 0, r * 0.04, r * 0.5, "#fff"); },
        };

        sealed class Brand { public string n, say; }
        static readonly Brand[] BRANDS = new[] {
            ("Škoda", "Škoda"), ("Tatra", "Tatra"), ("BMW", "bé em vé"), ("Audi", "Audi"), ("Mercedes", "Mercedes"), ("Volkswagen", "Folksvágn"),
            ("Toyota", "Tojota"), ("Renault", "Reno"), ("Opel", "Opel"), ("Citroën", "Citroen"), ("Volvo", "Volvo"), ("Mitsubishi", "Micubiši"),
            ("Honda", "Honda"), ("Tesla", "Tesla"), ("Hyundai", "Hjundaj"), ("Ford", "Ford"), ("Mazda", "Mazda"), ("Subaru", "Subaru"),
            ("Kia", "Kia"), ("Nissan", "Nisan"), ("Fiat", "Fiat"), ("Peugeot", "Pežo"), ("Dacia", "Dačija"),
            ("Seat", "Seat"), ("Cupra", "Kupra"), ("Suzuki", "Suzuki"), ("Lexus", "Lexus"), ("Jeep", "Džíp"), ("Land Rover", "Lend rouvr"),
            ("Porsche", "Porše"), ("Ferrari", "Ferrari"), ("Lamborghini", "Lamborgini"), ("Mini", "Mini"), ("Chevrolet", "Ševrolet"), ("Lada", "Lada"),
            ("Infiniti", "Infiniti"), ("Polestar", "Poulstár"), ("BYD", "bé ypsilon dé"), ("MG", "em dží"), ("Bentley", "Bentli"), ("Rolls-Royce", "Rols rojs"),
            ("Maserati", "Mazerati"), ("Bugatti", "Bugati"),
            ("Alfa Romeo", "Alfa Romeo"), ("Jaguar", "Jaguár"), ("Aston Martin", "Eston Martin"), ("Smart", "Smart"), ("DS", "dé es"), ("Alpine", "Alpín"),
            ("Abarth", "Abart"), ("Lancia", "Lančija"), ("Saab", "Sáb"), ("McLaren", "Meklaren"), ("Lotus", "Lotus"), ("Koenigsegg", "Kénigsek"),
            ("Pagani", "Pagani"), ("Chrysler", "Krajsler"), ("Dodge", "Dodž"), ("Cadillac", "Kadilak"), ("Lincoln", "Linkoln"), ("GMC", "dží em sí"),
            ("Buick", "Bjuik"), ("RAM", "Rem"), ("Hummer", "Hamr"), ("Rivian", "Rivien"), ("Genesis", "Dženesis"), ("SsangYong", "Sangjong"),
            ("Isuzu", "Isuzu"), ("Daihatsu", "Dajhacu"), ("Geely", "Džílí"), ("Chery", "Čeri"), ("Lynk & Co", "Link end ko"), ("NIO", "Nió"),
            ("XPeng", "Ikspeng"), ("Great Wall", "Grejt vól"), ("Mahindra", "Mahindra"), ("Tata", "Tata"), ("Rover", "Rouvr"),
        }.Select(b => new Brand { n = b.Item1, say = b.Item2 }).ToArray();
        static readonly string[] COMMON = { "Škoda", "Volkswagen", "BMW", "Audi", "Mercedes", "Toyota", "Ford", "Renault", "Tesla", "Hyundai", "Kia", "Ferrari" };
        static readonly string[] CARCOL = { "#d7263d", "#1f5fbf", "#c4c9d1", "#f2f2ef", "#23262d", "#f2b705", "#2f8f4e", "#e8662a", "#5b6b7f", "#7a1f3d" };
        sealed class CarB { public Brand b; public string col, kind; public double seed, x, y, w, shake, j, honk, drive, puff; }
        List<CarB> cars = new List<CarB>(); CarB target; int wins, stars; double pop; bool @lock; double hx, hy, hr, hj; Brand prev;

        // ---------- realistic side-view cars ----------
        static readonly string[] SPORT = { "Ferrari", "Lamborghini", "Porsche", "McLaren", "Bugatti", "Koenigsegg", "Pagani", "Lotus", "Aston Martin", "Alpine", "Maserati", "Abarth" };
        static readonly string[] OFFROAD = { "Jeep", "Land Rover", "Hummer", "Rivian", "RAM", "GMC", "Great Wall", "Mahindra", "SsangYong", "Isuzu", "Tata", "Rolls-Royce", "Lincoln", "Cadillac" };
        static readonly string[] SMALL = { "Mini", "Smart", "Fiat", "Suzuki", "Daihatsu", "Lancia", "Dacia", "Seat", "Cupra" };
        static string kindFor(Brand b)
        {
            if (SPORT.Contains(b.n)) return "sport";
            if (OFFROAD.Contains(b.n)) return "suv";
            if (SMALL.Contains(b.n)) return Math.random() < 0.7 ? "hatch" : "sedan";
            return pick(new[] { "sedan", "hatch", "suv" });
        }
        static void badge(Brand b, double x, double y, double w, bool label = false, bool chrome = false)
        {
            double r = w / 2;
            ctx.save(); ctx.translate(x, y);
            if (chrome)
            {
                // a chrome-rimmed emblem stuck on the door
                ctx.beginPath(); ctx.arc(0, r * 0.06, r * 1.08, 0, Math.PI * 2); ctx.fillStyle = "rgba(0,0,0,.25)"; ctx.fill();
                var cg = ctx.createLinearGradient(0, -r, 0, r); cg.addColorStop(0, "#ffffff"); cg.addColorStop(0.5, "#aeb5c0"); cg.addColorStop(1, "#eef1f5");
                ctx.beginPath(); ctx.arc(0, 0, r * 1.08, 0, Math.PI * 2); ctx.fillStyle = cg; ctx.fill();
                ctx.beginPath(); ctx.arc(0, 0, r * 0.94, 0, Math.PI * 2); ctx.fillStyle = "#ffffff"; ctx.fill();
            }
            else { ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.fillStyle = "#ffffff"; ctx.fill(); ctx.lineWidth = Math.max(1.5, r * 0.06); ctx.strokeStyle = INK; ctx.stroke(); }
            var im = Logo(b.n);
            if (im != null)
            {
                double k = Math.min(r * 1.56 / im.width, r * 1.56 / im.height);
                ctx.drawImage(im, -im.width * k / 2, -im.height * k / 2, im.width * k, im.height * k);
            }
            else if (EMBLEMS.TryGetValue(b.n, out var em)) em(r * 0.82);
            else { ctx.font = $"800 {Math.round(Math.min(r * 0.5, r * 2.6 / Math.max(3, b.n.Length)))}px \"Baloo 2\""; ctx.fillStyle = INK; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(b.n, 0, r * 0.04); }
            ctx.restore();
            if (label)
            {
                ctx.font = $"800 {Math.round(r * 0.34)}px \"Baloo 2\""; double tw = ctx.measureText(b.n).width;
                ctx.fillStyle = INK; rrect(ctx, x - tw / 2 - 10, y + r * 1.02, tw + 20, r * 0.48, r * 0.24); ctx.fill();
                ctx.fillStyle = "#fff"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(b.n, x, y + r * 1.27);
            }
        }
        static void drawCar(CarB c)
        {
            double L = c.w, shx = Math.sin(t * 35) * c.shake * 8;
            double x = c.x + shx + c.drive * c.drive * W, ground = c.y + L * 0.28 - Math.abs(Math.sin(c.j * Math.PI * 3)) * L * 0.07;
            realCar(c.kind, x, ground, L, c.col, c.honk > 0, c.drive * 30);
            var sh = carShape(c.kind);
            badge(c.b, x - L * 0.05, ground + (sh.hoodY + sh.bottomY) / 2 * L + L * 0.005, L * 0.19, false, true);
        }
        void layout()
        {
            hr = Math.min(W, H) * (W > H ? 0.1 : 0.09); hx = W > H ? W / 2 : W * 0.62; hy = TOP + (W > H ? hr * 0.45 : 40 * U + hr);
            double top = hy + hr * 1.6, bottom = H - 70 - SAFE_B; int n = cars.Count;
            for (int i = 0; i < n; i++)
            {
                var c = cars[i];
                if (W > H) { c.w = Math.min(W / n * 0.82, (bottom - top) * 1.3); c.x = W * (i + 0.5) / n; c.y = (top + bottom) / 2; }
                else { c.w = Math.min(W * 0.78, (bottom - top) / n * 1.4); c.x = W / 2; c.y = top + (bottom - top) * (i + 0.5) / n; }
            }
        }
        void ask() { say("Kde je " + target.b.say + "?", true, "Kde je " + target.b.n + "?"); hj = 1; }
        void round()
        {
            int n = small ? 2 : wins >= 8 ? 4 : wins >= 3 ? 3 : 2;
            var pool = small ? BRANDS.Where(b => COMMON.Contains(b.n)) : BRANDS;
            var bs = shuffle(pool.Where(b => b != prev)).Take(n).ToList(); var cols = shuffle(CARCOL);
            cars = bs.Select((b, i) => new CarB { b = b, col = cols[i], kind = kindFor(b), seed = rand(0, 3) }).ToList();
            target = pick(cars); prev = target.b; @lock = false; layout();
            setTimeout(() => { if (current == this) ask(); }, 500);
        }
        public override void enter(bool demo) { warmReal(); wins = 0; stars = 0; prev = null; round(); }
        public override void debug(string arg) { wins = int.Parse(arg); round(); }
        public override void resize() => layout();
        public override void update(double dt)
        {
            hj = Math.max(0, hj - dt * 2); pop = Math.max(0, pop - dt * 2);
            foreach (var c in cars)
            {
                c.shake = Math.max(0, c.shake - dt * 2.5); c.j = Math.max(0, c.j - dt * 1.6); c.honk = Math.max(0, c.honk - dt);
                if (c.drive > 0) { c.drive = Math.min(1.5, c.drive + dt * 0.9); c.puff -= dt; if (c.puff <= 0) { c.puff = 0.08; particles.Add(new Particle { x = c.x + c.drive * c.drive * W - c.w * 0.52, y = c.y + c.w * 0.18, vx = -rand(20, 60), vy = -rand(10, 40), g = -10, life = 0.8, size = rand(8, 14), color = "rgba(220,225,235,.75)" }); } }
            }
        }
        public override void draw()
        {
            cachedLayer("parking", "lot|" + cars.Count + "|" + hy + "|" + hr, () =>
            {
                ctx.fillStyle = "#7f8a9e"; ctx.fillRect(0, 0, W, H);
                ctx.fillStyle = "rgba(255,255,255,.06)"; for (int k = 0; k < 500; k++) ctx.fillRect((k * 137) % W, (k * 251) % H, 3, 3);
                ctx.fillStyle = "rgba(0,0,0,.06)"; for (int k = 0; k < 300; k++) ctx.fillRect((k * 89 + 40) % W, (k * 173 + 20) % H, 4, 4);
                double cy = TOP + 6;
                ctx.fillStyle = "#7ccf6b"; ctx.fillRect(0, 0, W, cy);
                for (double x = 10; x < W; x += 56) { foreach (var (dx, dy, r, c) in new[] { (0.0, -6.0, 16.0, "#3f9a4a"), (14.0, -2.0, 14.0, "#58b85c"), (-12.0, -1.0, 12.0, "#58b85c"), (3.0, -14.0, 10.0, "#7fd27a") }) { ctx.beginPath(); ctx.arc(x + dx, cy - 6 + dy, r, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); } ctx.beginPath(); ctx.arc(x + 6, cy - 14, 3.5, 0, Math.PI * 2); ctx.fillStyle = "#ff7eb6"; ctx.fill(); }
                ctx.fillStyle = "#d9dde6"; ctx.fillRect(0, cy, W, 10); ctx.fillStyle = "#b8bec9"; ctx.fillRect(0, cy + 10, W, 4);
            });
            ctx.strokeStyle = "rgba(255,255,255,.85)"; ctx.lineWidth = 5; ctx.setLineDash(new double[] { 22, 16 });
            for (int i = 0; i <= cars.Count; i++)
            {
                ctx.beginPath();
                if (W > H) { double x = W * i / cars.Count; ctx.moveTo(x, hy + hr * 1.5); ctx.lineTo(x, H); }
                else { double y = hy + hr * 1.6 + (H - 70 - SAFE_B - hy - hr * 1.6) * i / cars.Count; ctx.moveTo(0, y); ctx.lineTo(W, y); }
                ctx.stroke();
            }
            ctx.setLineDash(new double[0]);
            double sc = 1 + Math.sin(hj * Math.PI * 2) * hj * 0.12;
            ctx.save(); ctx.translate(hx, hy); ctx.scale(sc, sc);
            ctx.fillStyle = "#fffdf7"; ctx.beginPath(); ctx.arc(0, 0, hr * 1.15, 0, Math.PI * 2); ctx.fill();
            ctx.beginPath(); ctx.moveTo(-hr * 0.3, hr * 1.0); ctx.lineTo(0, hr * 1.5); ctx.lineTo(hr * 0.3, hr * 1.0); ctx.fill();
            if (target != null) badge(target.b, 0, -hr * 0.08, hr * 1.6, true);
            ctx.restore();
            foreach (var c in cars) drawCar(c);
            drawStarMeter(stars, pop);
        }
        public override void down(double x, double y, int id)
        {
            if (Math.hypot(x - hx, y - hy) < hr * 1.3) { if (target != null) ask(); return; }
            if (@lock) return;
            var c = cars.FirstOrDefault(q => Math.abs(x - q.x) < q.w * 0.52 && Math.abs(y - q.y) < q.w * 0.3);
            if (c == null) return;
            buzz(15);
            if (c == target)
            {
                @lock = true; wins++; stars++; pop = 1; c.honk = 1.2; c.j = 1;
                if (!playReal("horn")) VX.Play("honk");
                burst(c.x, c.y, "#ffc21a", 24, 300);
                say("Ano! " + c.b.say + "!", true, "Ano! " + c.b.n + "!");
                setTimeout(() => { c.drive = 0.01; if (!playReal("drive")) VX.Play("driveOff"); }, 900);
                if (stars >= 5) { setTimeout(() => { balloonParty(); reward(); say("Výborně! Znáš všechna auta!", true); }, 1300); setTimeout(() => { if (current == this) { stars = 0; round(); } }, 4600); }
                else setTimeout(() => { if (current == this) round(); }, 2700);
            }
            else
            {
                c.shake = 1; softNo(); say("To je " + c.b.say + ".", true, "To je " + c.b.n + ".");
                setTimeout(() => { if (current == this && !@lock) ask(); }, 1400);
            }
        }
    }
}
