using System;
using System.Collections.Generic;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Body proportions of a realistic car, in units of its length; ground at y = 0, front facing +x.</summary>
    public sealed class CarShape { public double rearTopY, deckX, deckY, roofY, roofX0, roofX1, wsBaseX, hoodY, bottomY, wr, wxR, wxF; }

    public static partial class G
    {
        public static readonly Dictionary<string, CarShape> CAR_SHAPES = new Dictionary<string, CarShape>
        {
            ["sedan"] = new CarShape { rearTopY = -0.215, deckX = -0.36, deckY = -0.265, roofY = -0.415, roofX0 = -0.17, roofX1 = 0.06, wsBaseX = 0.23, hoodY = -0.265, bottomY = -0.075, wr = 0.1, wxR = -0.33, wxF = 0.31 },
            ["hatch"] = new CarShape { rearTopY = -0.33, deckX = -0.47, deckY = -0.37, roofY = -0.43, roofX0 = -0.36, roofX1 = 0.05, wsBaseX = 0.23, hoodY = -0.28, bottomY = -0.075, wr = 0.1, wxR = -0.31, wxF = 0.31 },
            ["suv"] = new CarShape { rearTopY = -0.41, deckX = -0.48, deckY = -0.465, roofY = -0.515, roofX0 = -0.41, roofX1 = 0.08, wsBaseX = 0.26, hoodY = -0.335, bottomY = -0.105, wr = 0.122, wxR = -0.31, wxF = 0.31 },
            ["sport"] = new CarShape { rearTopY = -0.195, deckX = -0.37, deckY = -0.235, roofY = -0.345, roofX0 = -0.15, roofX1 = 0.0, wsBaseX = 0.2, hoodY = -0.205, bottomY = -0.06, wr = 0.1, wxR = -0.32, wxF = 0.32 },
        };
        public static CarShape carShape(string kind) => CAR_SHAPES.TryGetValue(kind, out var s) ? s : CAR_SHAPES["sedan"];

        /// <summary>Lighten (k &gt; 0) or darken (k &lt; 0) a CSS color.</summary>
        public static string shade(string col, double k)
        {
            var c = Css.Parse(col); var m = k >= 0 ? UnityEngine.Color.Lerp(c, UnityEngine.Color.white, (float)k) : UnityEngine.Color.Lerp(c, new UnityEngine.Color(0.05f, 0.05f, 0.08f), (float)-k);
            return $"rgb({(int)(m.r * 255)},{(int)(m.g * 255)},{(int)(m.b * 255)})";
        }

        /// <summary>The car's outline (body with the roof, wheel arches cut out) as a reusable path.</summary>
        public static Path2D carBodyPath(string kind, double x, double ground, double L)
        {
            var s = carShape(kind); var p = new Path2D(); double wr = s.wr, arch = wr * 1.2;
            Func<double, double> X = u => x + u * L; Func<double, double> Y = v => ground + v * L;
            void Q(double cu, double cv, double u, double v) => p.quadraticCurveTo(X(cu), Y(cv), X(u), Y(v));
            p.moveTo(X(-0.49), Y(s.bottomY));
            Q(-0.515, (s.bottomY + s.rearTopY) / 2, -0.5, s.rearTopY);
            Q(-0.5, s.deckY, s.deckX, s.deckY);
            Q(s.roofX0 - 0.05, s.roofY + 0.012, s.roofX0, s.roofY);
            Q((s.roofX0 + s.roofX1) / 2, s.roofY - 0.016, s.roofX1, s.roofY);
            Q(s.roofX1 + 0.08, s.roofY + 0.02, s.wsBaseX, s.hoodY - 0.006);
            Q(0.4, s.hoodY - 0.004, 0.475, s.hoodY + 0.035);
            Q(0.515, s.hoodY + 0.06, 0.505, (s.hoodY + s.bottomY) / 2 + 0.03);
            Q(0.505, s.bottomY, 0.465, s.bottomY);
            p.lineTo(X(s.wxF + arch), Y(s.bottomY));
            p.arc(X(s.wxF), Y(-wr), arch * L, 0, Math.PI, true);
            p.lineTo(X(s.wxR + arch), Y(s.bottomY));
            p.arc(X(s.wxR), Y(-wr), arch * L, 0, Math.PI, true);
            p.lineTo(X(-0.49), Y(s.bottomY));
            p.closePath();
            return p;
        }

        /// <summary>A fairly realistic car seen from the side. (x, ground) = middle of the car on the road, L = length.
        /// face = -1 drives to the left; spin turns the wheels; police adds the stripe and light bar.</summary>
        public static void realCar(string kind, double x, double ground, double L, string col, bool light, double spin, double face = 1, bool police = false, bool label = true)
        {
            if (face < 0)
            {
                ctx.save(); ctx.translate(x, ground); ctx.scale(-1, 1);
                realCar(kind, 0, 0, L, col, light, -spin, 1, police, false);
                ctx.restore();
                if (police) policeLabel(kind, x, ground, L);
                return;
            }
            var s = carShape(kind);
            Func<double, double> X = u => x + u * L; Func<double, double> Y = v => ground + v * L;
            void M(double u, double v) => ctx.moveTo(X(u), Y(v));
            void Ln(double u, double v) => ctx.lineTo(X(u), Y(v));
            void Q(double cu, double cv, double u, double v) => ctx.quadraticCurveTo(X(cu), Y(cv), X(u), Y(v));
            double beltY = s.hoodY - 0.012, wr = s.wr, arch = wr * 1.2;
            var body = carBodyPath(kind, x, ground, L);

            // ground shadow and dark wheel wells
            ctx.fillStyle = "rgba(20,24,34,.35)"; ctx.beginPath(); ctx.ellipse(x, ground + L * 0.005, L * 0.52, L * 0.035, 0, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = "#15171d";
            foreach (var wx in new[] { s.wxR, s.wxF }) { ctx.beginPath(); ctx.arc(X(wx), Y(-wr), arch * L * 0.98, Math.PI, 0); ctx.lineTo(X(wx + arch * 0.98), Y(-wr * 0.5)); ctx.lineTo(X(wx - arch * 0.98), Y(-wr * 0.5)); ctx.fill(); }
            // paint: vertical gradient with a bright shoulder and darker sills
            var g = ctx.createLinearGradient(0, Y(s.roofY), 0, Y(s.bottomY));
            g.addColorStop(0, shade(col, 0.35)); g.addColorStop(0.42, shade(col, 0.12)); g.addColorStop(0.5, col); g.addColorStop(0.8, shade(col, -0.12)); g.addColorStop(1, shade(col, -0.4));
            ctx.fillStyle = g; ctx.fill(body);
            ctx.save(); ctx.clip(body);
            ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.fillRect(X(-0.5), Y(beltY + 0.035), L, L * 0.008);
            ctx.fillStyle = "rgba(255,255,255,.12)"; ctx.fillRect(X(-0.5), Y(beltY + 0.045), L, L * 0.04);
            ctx.fillStyle = "rgba(0,0,0,.18)"; ctx.fillRect(X(-0.5), Y(s.bottomY - 0.028), L, L * 0.03);
            if (police) { ctx.fillStyle = "#1f5fbf"; ctx.fillRect(X(-0.5), Y(beltY + 0.06), L, L * 0.045); ctx.fillStyle = "#f2d230"; ctx.fillRect(X(-0.5), Y(beltY + 0.105), L, L * 0.014); }
            ctx.restore();
            ctx.lineWidth = Math.max(1, L * 0.004); ctx.strokeStyle = shade(col, -0.55); ctx.stroke(body);

            // glass
            double rearWinX = s.deckX + (kind == "sedan" || kind == "sport" ? 0.035 : 0.025), pillarX = (s.roofX0 + s.roofX1) / 2 + 0.03;
            void glassPath()
            {
                ctx.beginPath();
                M(rearWinX, beltY - 0.004);
                Q(s.roofX0 - 0.03, s.roofY + 0.028, s.roofX0 + 0.015, s.roofY + 0.02);
                Q((s.roofX0 + s.roofX1) / 2, s.roofY + 0.008, s.roofX1, s.roofY + 0.02);
                Q(s.roofX1 + 0.07, s.roofY + 0.035, s.wsBaseX - 0.025, beltY - 0.004);
                ctx.closePath();
            }
            var gg = ctx.createLinearGradient(0, Y(s.roofY), 0, Y(beltY)); gg.addColorStop(0, "#5f7a99"); gg.addColorStop(1, "#1f2a3a");
            glassPath(); ctx.fillStyle = gg; ctx.fill();
            ctx.save(); glassPath(); ctx.clip();
            ctx.fillStyle = "rgba(255,255,255,.22)";
            foreach (var (u0, w0) in new[] { (-0.2, 0.09), (0.02, 0.04), (0.12, 0.06) })
            { ctx.beginPath(); M(u0, beltY); Ln(u0 + w0, beltY); Ln(u0 + w0 + 0.12, s.roofY); Ln(u0 + 0.12, s.roofY); ctx.closePath(); ctx.fill(); }
            ctx.restore();
            ctx.fillStyle = shade(col, -0.65);
            ctx.beginPath(); M(pillarX - 0.012, s.roofY + 0.01); Ln(pillarX + 0.012, s.roofY + 0.01); Ln(pillarX + 0.006, beltY); Ln(pillarX - 0.018, beltY); ctx.closePath(); ctx.fill();
            if (kind == "suv" || kind == "hatch") { double cx2 = s.roofX0 + 0.05; ctx.beginPath(); M(cx2 - 0.008, s.roofY + 0.015); Ln(cx2 + 0.014, s.roofY + 0.015); Ln(cx2 + 0.02, beltY); Ln(cx2 - 0.004, beltY); ctx.closePath(); ctx.fill(); }
            glassPath(); ctx.lineWidth = Math.max(1, L * 0.005); ctx.strokeStyle = "#1a1d24"; ctx.stroke();

            // door seams, handles and mirror
            ctx.strokeStyle = shade(col, -0.45); ctx.lineWidth = Math.max(1, L * 0.0028);
            foreach (var du in kind == "sport" ? new[] { s.wsBaseX - 0.04, -0.14 } : new[] { s.wsBaseX - 0.035, pillarX - 0.004, s.roofX0 + 0.02 })
            { ctx.beginPath(); M(du, beltY + 0.004); Q(du - 0.006, (beltY + s.bottomY) / 2, du + 0.004, s.bottomY - 0.02); ctx.stroke(); }
            ctx.fillStyle = shade(col, -0.3);
            foreach (var hu in kind == "sport" ? new[] { -0.08 } : new[] { pillarX - 0.07, s.roofX0 + 0.05 })
            { rrect(ctx, X(hu), Y(beltY + 0.03), L * 0.045, L * 0.012, L * 0.006); ctx.fill(); }
            ctx.fillStyle = shade(col, -0.2); ctx.beginPath(); M(s.wsBaseX - 0.03, beltY - 0.005); Q(s.wsBaseX - 0.005, beltY - 0.05, s.wsBaseX + 0.025, beltY - 0.04); Ln(s.wsBaseX + 0.02, beltY - 0.005); ctx.closePath(); ctx.fill();

            // police light bar on the roof
            if (police)
            {
                double bu = (s.roofX0 + s.roofX1) / 2, flash = Math.sin(t * 16);
                ctx.fillStyle = "#2b2f38"; rrect(ctx, X(bu - 0.07), Y(s.roofY - 0.012), L * 0.14, L * 0.014, L * 0.004); ctx.fill();
                ctx.fillStyle = light && flash > 0 ? "#4da3ff" : "#1f4f9f"; rrect(ctx, X(bu - 0.065), Y(s.roofY - 0.04), L * 0.06, L * 0.03, L * 0.01); ctx.fill();
                ctx.fillStyle = light && flash <= 0 ? "#4da3ff" : "#1f4f9f"; rrect(ctx, X(bu + 0.005), Y(s.roofY - 0.04), L * 0.06, L * 0.03, L * 0.01); ctx.fill();
                if (light) { ctx.fillStyle = "rgba(77,163,255,.35)"; ctx.beginPath(); ctx.arc(X(bu + (flash > 0 ? -0.035 : 0.035)), Y(s.roofY - 0.025), L * 0.07, 0, Math.PI * 2); ctx.fill(); }
            }

            // lights, grille and bumpers
            double hlY = s.hoodY + 0.055;
            if (light && !police) { var lg = ctx.createRadialGradient(X(0.52), Y(hlY), 0, X(0.52), Y(hlY), L * 0.25); lg.addColorStop(0, "rgba(255,246,190,.85)"); lg.addColorStop(1, "rgba(255,246,190,0)"); ctx.fillStyle = lg; ctx.beginPath(); ctx.arc(X(0.52), Y(hlY), L * 0.25, -0.6, 0.6); ctx.lineTo(X(0.52), Y(hlY)); ctx.fill(); }
            ctx.fillStyle = light ? "#fffbe0" : "#e9eef5"; ctx.beginPath(); ctx.ellipse(X(0.488), Y(hlY), L * 0.022, L * 0.014, 0.35, 0, Math.PI * 2); ctx.fill();
            ctx.strokeStyle = "#8e96a3"; ctx.lineWidth = Math.max(1, L * 0.003); ctx.stroke();
            ctx.fillStyle = "#c8102e"; ctx.beginPath(); ctx.ellipse(X(-0.497), Y(s.rearTopY + 0.035), L * 0.009, L * 0.022, 0, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = "#23262e"; rrect(ctx, X(0.465), Y(s.bottomY - 0.05), L * 0.04, L * 0.028, L * 0.008); ctx.fill();
            ctx.fillStyle = "#2b2f38"; rrect(ctx, X(-0.505), Y(s.bottomY - 0.022), L * 0.06, L * 0.02, L * 0.008); ctx.fill(); rrect(ctx, X(0.45), Y(s.bottomY - 0.022), L * 0.06, L * 0.02, L * 0.008); ctx.fill();

            // alloy wheels
            foreach (var wx in new[] { s.wxR, s.wxF })
            {
                double cx = X(wx), cy = Y(-wr), R = wr * L;
                ctx.fillStyle = "#1b1c21"; ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fill();
                ctx.strokeStyle = "#2d2f36"; ctx.lineWidth = R * 0.08; ctx.beginPath(); ctx.arc(cx, cy, R * 0.84, 0, Math.PI * 2); ctx.stroke();
                var rg = ctx.createRadialGradient(cx - R * 0.2, cy - R * 0.25, R * 0.05, cx, cy, R * 0.66); rg.addColorStop(0, "#f4f6fa"); rg.addColorStop(1, "#9aa2ae");
                ctx.fillStyle = rg; ctx.beginPath(); ctx.arc(cx, cy, R * 0.64, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "#3a3e47";
                for (int k = 0; k < 5; k++)
                {
                    double a0 = spin + k * Math.PI * 2 / 5 + 0.36, a1 = a0 + 0.55;
                    ctx.beginPath(); ctx.moveTo(cx + Math.cos(a0) * R * 0.2, cy + Math.sin(a0) * R * 0.2); ctx.arc(cx, cy, R * 0.56, a0, a1); ctx.lineTo(cx + Math.cos(a1) * R * 0.2, cy + Math.sin(a1) * R * 0.2); ctx.closePath(); ctx.fill();
                }
                ctx.fillStyle = "#c4cad4"; ctx.beginPath(); ctx.arc(cx, cy, R * 0.16, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "#6b7280"; ctx.beginPath(); ctx.arc(cx, cy, R * 0.07, 0, Math.PI * 2); ctx.fill();
            }
            if (police && label) policeLabel(kind, x, ground, L);
        }
        /// <summary>A realistic bus seen from the side, facing right; same conventions as realCar.</summary>
        public static void realBus(double x, double ground, double L, string col, bool light, double spin, double face = 1, bool label = true)
        {
            if (face < 0)
            {
                ctx.save(); ctx.translate(x, ground); ctx.scale(-1, 1);
                realBus(0, 0, L, col, light, -spin, 1, false);
                ctx.restore();
                busSign(x - 0.39 * L, ground, L);
                return;
            }
            Func<double, double> X = u => x + u * L; Func<double, double> Y = v => ground + v * L;
            double top = -0.47, bot = -0.065, wr = 0.085, arch = wr * 1.22, wxR = -0.3, wxF = 0.3;
            var body = new Path2D();
            body.moveTo(X(-0.47), Y(bot));
            body.quadraticCurveTo(X(-0.5), Y(bot), X(-0.5), Y(bot - 0.04));
            body.lineTo(X(-0.5), Y(top + 0.04));
            body.quadraticCurveTo(X(-0.5), Y(top), X(-0.46), Y(top));
            body.lineTo(X(0.44), Y(top));
            body.quadraticCurveTo(X(0.495), Y(top), X(0.5), Y(top + 0.06));
            body.lineTo(X(0.505), Y(bot - 0.04));
            body.quadraticCurveTo(X(0.505), Y(bot), X(0.47), Y(bot));
            body.lineTo(X(wxF + arch), Y(bot));
            body.arc(X(wxF), Y(-wr), arch * L, 0, Math.PI, true);
            body.lineTo(X(wxR + arch), Y(bot));
            body.arc(X(wxR), Y(-wr), arch * L, 0, Math.PI, true);
            body.lineTo(X(-0.47), Y(bot));
            body.closePath();

            ctx.fillStyle = "rgba(20,24,34,.35)"; ctx.beginPath(); ctx.ellipse(x, ground + L * 0.005, L * 0.52, L * 0.03, 0, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = "#15171d";
            foreach (var wx in new[] { wxR, wxF }) { ctx.beginPath(); ctx.arc(X(wx), Y(-wr), arch * L * 0.98, Math.PI, 0); ctx.lineTo(X(wx + arch * 0.98), Y(-wr * 0.5)); ctx.lineTo(X(wx - arch * 0.98), Y(-wr * 0.5)); ctx.fill(); }
            var g = ctx.createLinearGradient(0, Y(top), 0, Y(bot));
            g.addColorStop(0, shade(col, 0.3)); g.addColorStop(0.3, col); g.addColorStop(0.85, shade(col, -0.1)); g.addColorStop(1, shade(col, -0.35));
            ctx.fillStyle = g; ctx.fill(body);
            ctx.save(); ctx.clip(body);
            ctx.fillStyle = "#2b2f38"; ctx.fillRect(X(-0.5), Y(bot - 0.035), L * 1.02, L * 0.035);            // dark skirt
            ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.fillRect(X(-0.5), Y(top + 0.012), L, L * 0.008);  // roof edge highlight
            ctx.fillStyle = shade(col, -0.2); ctx.fillRect(X(-0.5), Y(-0.185), L, L * 0.012);              // waist line
            ctx.restore();
            ctx.lineWidth = Math.max(1, L * 0.003); ctx.strokeStyle = shade(col, -0.55); ctx.stroke(body);
            // roof air conditioning unit
            ctx.fillStyle = shade(col, -0.15); rrect(ctx, X(-0.3), Y(top - 0.028), L * 0.3, L * 0.03, L * 0.01); ctx.fill();

            void glass(double u0, double v0, double u1, double v1, double r)
            {
                var gg = ctx.createLinearGradient(0, Y(v0), 0, Y(v1)); gg.addColorStop(0, "#5f7a99"); gg.addColorStop(1, "#1f2a3a");
                ctx.fillStyle = gg; rrect(ctx, X(u0), Y(v0), (u1 - u0) * L, (v1 - v0) * L, r * L); ctx.fill();
                ctx.save(); rrect(ctx, X(u0), Y(v0), (u1 - u0) * L, (v1 - v0) * L, r * L); ctx.clip();
                ctx.fillStyle = "rgba(255,255,255,.2)";
                ctx.beginPath(); ctx.moveTo(X(u0 + 0.01), Y(v1)); ctx.lineTo(X(u0 + 0.04), Y(v1)); ctx.lineTo(X(u0 + 0.09), Y(v0)); ctx.lineTo(X(u0 + 0.06), Y(v0)); ctx.closePath(); ctx.fill();
                ctx.restore();
                ctx.lineWidth = Math.max(1, L * 0.004); ctx.strokeStyle = "#1a1d24"; rrect(ctx, X(u0), Y(v0), (u1 - u0) * L, (v1 - v0) * L, r * L); ctx.stroke();
            }
            // side windows (with a gap for the middle door) and passengers' heads
            var panes = new[] { (-0.47, -0.365), (-0.35, -0.245), (-0.23, -0.125), (0.025, 0.155), (0.17, 0.295) };
            foreach (var (u0, u1) in panes) glass(u0, -0.42, u1, -0.22, 0.012);
            ctx.fillStyle = "rgba(20,24,34,.55)";
            foreach (var (u0, u1) in panes) { ctx.beginPath(); ctx.arc(X((u0 + u1) / 2), Y(-0.22), L * 0.025, Math.PI, 0); ctx.fill(); }
            // doors: middle and front, glass with a centre seam
            foreach (var du in new[] { -0.1, 0.31 })
            {
                glass(du, -0.42, du + 0.11, bot - 0.012, 0.01);
                ctx.strokeStyle = "#1a1d24"; ctx.lineWidth = Math.max(1, L * 0.004); ctx.beginPath(); ctx.moveTo(X(du + 0.055), Y(-0.42)); ctx.lineTo(X(du + 0.055), Y(bot - 0.012)); ctx.stroke();
            }
            // big windscreen
            glass(0.43, -0.44, 0.497, -0.2, 0.015);
            // destination display above the windscreen
            ctx.fillStyle = "#111318"; rrect(ctx, X(0.3), Y(top + 0.012), L * 0.18, L * 0.035, L * 0.006); ctx.fill();
            // lights and bumpers
            if (light) { var lg = ctx.createRadialGradient(X(0.52), Y(-0.12), 0, X(0.52), Y(-0.12), L * 0.22); lg.addColorStop(0, "rgba(255,246,190,.85)"); lg.addColorStop(1, "rgba(255,246,190,0)"); ctx.fillStyle = lg; ctx.beginPath(); ctx.arc(X(0.52), Y(-0.12), L * 0.22, -0.6, 0.6); ctx.lineTo(X(0.52), Y(-0.12)); ctx.fill(); }
            ctx.fillStyle = light ? "#fffbe0" : "#e9eef5"; rrect(ctx, X(0.485), Y(-0.14), L * 0.02, L * 0.03, L * 0.006); ctx.fill();
            ctx.fillStyle = "#c8102e"; rrect(ctx, X(-0.503), Y(-0.17), L * 0.01, L * 0.05, L * 0.004); ctx.fill();
            ctx.fillStyle = "#f2a900"; rrect(ctx, X(-0.503), Y(-0.115), L * 0.01, L * 0.02, L * 0.004); ctx.fill();
            // mirror on an arm at the front
            ctx.strokeStyle = "#2b2f38"; ctx.lineWidth = Math.max(1.5, L * 0.006); ctx.beginPath(); ctx.moveTo(X(0.495), Y(-0.4)); ctx.quadraticCurveTo(X(0.53), Y(-0.42), X(0.53), Y(-0.37)); ctx.stroke();
            ctx.fillStyle = "#2b2f38"; rrect(ctx, X(0.52), Y(-0.38), L * 0.016, L * 0.05, L * 0.006); ctx.fill();
            // wheels
            foreach (var wx in new[] { wxR, wxF })
            {
                double cx = X(wx), cy = Y(-wr), R = wr * L;
                ctx.fillStyle = "#1b1c21"; ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fill();
                var rg = ctx.createRadialGradient(cx - R * 0.2, cy - R * 0.25, R * 0.05, cx, cy, R * 0.62); rg.addColorStop(0, "#f4f6fa"); rg.addColorStop(1, "#9aa2ae");
                ctx.fillStyle = rg; ctx.beginPath(); ctx.arc(cx, cy, R * 0.6, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "#6b7280";
                for (int k = 0; k < 8; k++) { double a = spin + k * Math.PI / 4; ctx.beginPath(); ctx.arc(cx + Math.cos(a) * R * 0.38, cy + Math.sin(a) * R * 0.38, R * 0.05, 0, Math.PI * 2); ctx.fill(); }
                ctx.fillStyle = "#c4cad4"; ctx.beginPath(); ctx.arc(cx, cy, R * 0.2, 0, Math.PI * 2); ctx.fill();
            }
            if (label) busSign(x + 0.39 * L, ground, L);
        }
        static void busSign(double x, double ground, double L)
        {
            // the orange LED text is drawn unmirrored so it always reads correctly
            ctx.font = $"800 {Math.round(L * 0.026)}px \"Baloo 2\""; ctx.fillStyle = "#ff9f1a"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillText("ŠKOLA", x, ground + (-0.47 + 0.03) * L);
        }

        static void policeLabel(string kind, double x, double ground, double L)
        {
            var s = carShape(kind);
            ctx.font = $"800 {Math.round(L * 0.034)}px \"Baloo 2\""; ctx.fillStyle = "#ffffff"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillText("POLICIE", x, ground + (s.hoodY + 0.071) * L);
        }
    }
}
