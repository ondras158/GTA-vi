using System;
using static Bublinky.G;

namespace Bublinky
{
    public static partial class G
    {
        // drawing frame of the vehicle being drawn: (x, ground) and length L; u, v are in units of L, front faces +u
        static double vx, vg, vL;
        static double PU(double u) => vx + u * vL;
        static double PV(double v) => vg + v * vL;

        static void vShadow(double halfW) { ctx.fillStyle = "rgba(20,24,34,.35)"; ctx.beginPath(); ctx.ellipse(vx, vg + vL * 0.005, vL * halfW, vL * 0.03, 0, 0, Math.PI * 2); ctx.fill(); }
        static void vPaint(double u0, double v0, double u1, double v1, double r, string col)
        {
            var g = ctx.createLinearGradient(0, PV(v0), 0, PV(v1));
            g.addColorStop(0, shade(col, 0.3)); g.addColorStop(0.35, col); g.addColorStop(0.85, shade(col, -0.12)); g.addColorStop(1, shade(col, -0.35));
            ctx.fillStyle = g; rrect(ctx, PU(u0), PV(v0), (u1 - u0) * vL, (v1 - v0) * vL, r * vL); ctx.fill();
            ctx.lineWidth = Math.max(1, vL * 0.003); ctx.strokeStyle = shade(col, -0.55); ctx.stroke();
        }
        static void vPoly(string col, params double[] uv)
        {
            ctx.beginPath(); ctx.moveTo(PU(uv[0]), PV(uv[1])); for (int i = 2; i < uv.Length; i += 2) ctx.lineTo(PU(uv[i]), PV(uv[i + 1])); ctx.closePath();
            double top = 1e9, bot = -1e9; for (int i = 1; i < uv.Length; i += 2) { top = Math.min(top, uv[i]); bot = Math.max(bot, uv[i]); }
            var g = ctx.createLinearGradient(0, PV(top), 0, PV(bot)); g.addColorStop(0, shade(col, 0.3)); g.addColorStop(0.4, col); g.addColorStop(1, shade(col, -0.3));
            ctx.fillStyle = g; ctx.fill(); ctx.lineWidth = Math.max(1, vL * 0.003); ctx.strokeStyle = shade(col, -0.55); ctx.stroke();
        }
        static void vGlass(double u0, double v0, double u1, double v1, double r)
        {
            var gg = ctx.createLinearGradient(0, PV(v0), 0, PV(v1)); gg.addColorStop(0, "#6b86a5"); gg.addColorStop(1, "#1f2a3a");
            ctx.fillStyle = gg; rrect(ctx, PU(u0), PV(v0), (u1 - u0) * vL, (v1 - v0) * vL, r * vL); ctx.fill();
            ctx.save(); rrect(ctx, PU(u0), PV(v0), (u1 - u0) * vL, (v1 - v0) * vL, r * vL); ctx.clip();
            ctx.fillStyle = "rgba(255,255,255,.22)"; double w = u1 - u0;
            ctx.beginPath(); ctx.moveTo(PU(u0 + w * 0.1), PV(v1)); ctx.lineTo(PU(u0 + w * 0.35), PV(v1)); ctx.lineTo(PU(u0 + w * 0.75), PV(v0)); ctx.lineTo(PU(u0 + w * 0.5), PV(v0)); ctx.closePath(); ctx.fill();
            ctx.restore();
            ctx.lineWidth = Math.max(1, vL * 0.004); ctx.strokeStyle = "#1a1d24"; rrect(ctx, PU(u0), PV(v0), (u1 - u0) * vL, (v1 - v0) * vL, r * vL); ctx.stroke();
        }
        static void vWell(double u, double r) { ctx.fillStyle = "#15171d"; ctx.beginPath(); ctx.arc(PU(u), PV(-r), r * 1.2 * vL, Math.PI, 0); ctx.lineTo(PU(u + r * 1.2), PV(-r * 0.4)); ctx.lineTo(PU(u - r * 1.2), PV(-r * 0.4)); ctx.fill(); }
        /// <summary>Tyre with a steel or alloy rim; lugs = tractor tread.</summary>
        static void vWheel(double u, double r, double spin, bool lugs = false, string rim = null, double cy = double.NaN)
        {
            double cx = PU(u), y = double.IsNaN(cy) ? PV(-r) : PV(cy), R = r * vL;
            ctx.fillStyle = "#1b1c21"; ctx.beginPath(); ctx.arc(cx, y, R, 0, Math.PI * 2); ctx.fill();
            if (lugs)
            {
                ctx.fillStyle = "#1b1c21";
                for (int k = 0; k < 16; k++) { double a = spin + k * Math.PI / 8; ctx.save(); ctx.translate(cx + Math.cos(a) * R, y + Math.sin(a) * R); ctx.rotate(a); ctx.fillRect(-R * 0.06, -R * 0.1, R * 0.12, R * 0.2); ctx.restore(); }
            }
            ctx.strokeStyle = "#2d2f36"; ctx.lineWidth = R * 0.07; ctx.beginPath(); ctx.arc(cx, y, R * 0.82, 0, Math.PI * 2); ctx.stroke();
            var rg = ctx.createRadialGradient(cx - R * 0.2, y - R * 0.25, R * 0.05, cx, y, R * 0.62);
            rg.addColorStop(0, rim == null ? "#f4f6fa" : shade(rim, 0.4)); rg.addColorStop(1, rim == null ? "#9aa2ae" : shade(rim, -0.2));
            ctx.fillStyle = rg; ctx.beginPath(); ctx.arc(cx, y, R * 0.6, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = "rgba(0,0,0,.35)";
            for (int k = 0; k < 6; k++) { double a = spin + k * Math.PI / 3; ctx.beginPath(); ctx.arc(cx + Math.cos(a) * R * 0.36, y + Math.sin(a) * R * 0.36, R * 0.07, 0, Math.PI * 2); ctx.fill(); }
            ctx.fillStyle = "#c4cad4"; ctx.beginPath(); ctx.arc(cx, y, R * 0.18, 0, Math.PI * 2); ctx.fill();
        }
        static void vLights(double hu, double hv, bool light, double rearV)
        {
            if (light) { var lg = ctx.createRadialGradient(PU(hu + 0.03), PV(hv), 0, PU(hu + 0.03), PV(hv), vL * 0.22); lg.addColorStop(0, "rgba(255,246,190,.85)"); lg.addColorStop(1, "rgba(255,246,190,0)"); ctx.fillStyle = lg; ctx.beginPath(); ctx.arc(PU(hu + 0.03), PV(hv), vL * 0.22, -0.6, 0.6); ctx.lineTo(PU(hu + 0.03), PV(hv)); ctx.fill(); }
            ctx.fillStyle = light ? "#fffbe0" : "#e9eef5"; rrect(ctx, PU(hu - 0.012), PV(hv - 0.018), vL * 0.022, vL * 0.036, vL * 0.008); ctx.fill();
            if (!double.IsNaN(rearV)) { ctx.fillStyle = "#c8102e"; rrect(ctx, PU(-0.503), PV(rearV), vL * 0.01, vL * 0.045, vL * 0.004); ctx.fill(); }
        }
        /// <summary>Blue emergency light bar; the two halves alternate while the siren is on.</summary>
        static void vBeacon(double u, double v, double w, bool on)
        {
            double flash = Math.sin(t * 16);
            ctx.fillStyle = "#2b2f38"; rrect(ctx, PU(u - w / 2), PV(v), vL * w, vL * 0.012, vL * 0.004); ctx.fill();
            ctx.fillStyle = on && flash > 0 ? "#4da3ff" : "#1f4f9f"; rrect(ctx, PU(u - w / 2 + 0.005), PV(v - 0.028), vL * (w / 2 - 0.008), vL * 0.03, vL * 0.01); ctx.fill();
            ctx.fillStyle = on && flash <= 0 ? "#4da3ff" : "#1f4f9f"; rrect(ctx, PU(u + 0.003), PV(v - 0.028), vL * (w / 2 - 0.008), vL * 0.03, vL * 0.01); ctx.fill();
            if (on) { ctx.fillStyle = "rgba(77,163,255,.35)"; ctx.beginPath(); ctx.arc(PU(u + (flash > 0 ? -w / 4 : w / 4)), PV(v - 0.013), vL * 0.07, 0, Math.PI * 2); ctx.fill(); }
        }

        /// <summary>Realistic fire engine, truck, ambulance, tractor, motorbike, plane or helicopter. False for other kinds.</summary>
        public static bool realVehicle(string kind, double x, double ground, double L, string col, bool light, double spin, double face, bool air)
        {
            if (!(kind == "fire" || kind == "truck" || kind == "ambulance" || kind == "tractor" || kind == "moto" || kind == "plane" || kind == "heli")) return false;
            ctx.save(); ctx.translate(x, ground); if (face < 0) ctx.scale(-1, 1);
            vx = 0; vg = 0; vL = L;
            double s = face < 0 ? -spin : spin;
            switch (kind)
            {
                case "fire": fireEngine(col, light, s); break;
                case "truck": truck(col, light, s); break;
                case "ambulance": ambulance(light, s); break;
                case "tractor": tractor(col, light, s); break;
                case "moto": moto(col, light, s); break;
                case "plane": plane(col); break;
                case "heli": heli(col, s); break;
            }
            ctx.restore();
            // lettering is drawn unmirrored so it always reads correctly
            string txt = kind == "fire" ? "HASIČI" : kind == "ambulance" ? "ZÁCHRANKA" : null;
            if (txt != null)
            {
                double u = kind == "fire" ? -0.17 : -0.12, v = kind == "fire" ? -0.215 : -0.175;
                ctx.font = $"800 {Math.round(L * (kind == "fire" ? 0.045 : 0.04))}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle";
                ctx.fillStyle = kind == "fire" ? "#ffffff" : "#c8102e"; ctx.fillText(txt, x + u * L * (face < 0 ? -1 : 1), ground + v * L);
            }
            return true;
        }

        static void cab(string col, bool light, double top, bool beacon)
        {
            // truck cab: tall box with a slightly raked windscreen
            vPoly(col, 0.17, -0.07, 0.17, top, 0.44, top, 0.5, top + 0.08, 0.505, -0.07);
            vGlass(0.36, top + 0.025, 0.47, top + 0.15, 0.012);
            vGlass(0.22, top + 0.025, 0.33, top + 0.15, 0.012);
            ctx.strokeStyle = "rgba(0,0,0,.35)"; ctx.lineWidth = Math.max(1, vL * 0.003); ctx.beginPath(); ctx.moveTo(PU(0.345), PV(top + 0.02)); ctx.lineTo(PU(0.345), PV(-0.1)); ctx.stroke();
            ctx.fillStyle = "rgba(0,0,0,.3)"; rrect(ctx, PU(0.3), PV(top + 0.19), vL * 0.035, vL * 0.01, vL * 0.005); ctx.fill();
            ctx.fillStyle = "#c9cfd8"; rrect(ctx, PU(0.42), PV(-0.13), vL * 0.09, vL * 0.04, vL * 0.01); ctx.fill();  // chrome bumper
            ctx.fillStyle = "#2b2f38"; rrect(ctx, PU(0.49), PV(top + 0.2), vL * 0.016, vL * 0.08, vL * 0.004); ctx.fill(); // grille edge
            ctx.strokeStyle = "#2b2f38"; ctx.lineWidth = Math.max(1.5, vL * 0.005); ctx.beginPath(); ctx.moveTo(PU(0.47), PV(top + 0.03)); ctx.quadraticCurveTo(PU(0.53), PV(top + 0.02), PU(0.53), PV(top + 0.08)); ctx.stroke();
            ctx.fillStyle = "#2b2f38"; rrect(ctx, PU(0.52), PV(top + 0.07), vL * 0.014, vL * 0.05, vL * 0.005); ctx.fill();
            if (beacon) vBeacon(0.32, top - 0.004, 0.16, light);
            vLights(0.495, -0.17, light, double.NaN);
        }
        static void fireEngine(string col, bool light, double spin)
        {
            vShadow(0.52);
            foreach (var u in new[] { -0.36, -0.16, 0.33 }) vWell(u, 0.085);
            vPaint(-0.5, -0.42, 0.18, -0.07, 0.015, col);
            // roller-shutter lockers
            for (int i = 0; i < 3; i++)
            {
                double u0 = -0.48 + i * 0.215;
                ctx.fillStyle = "#c9cfd8"; rrect(ctx, PU(u0), PV(-0.39), vL * 0.2, vL * 0.15, vL * 0.008); ctx.fill();
                ctx.strokeStyle = "rgba(0,0,0,.18)"; ctx.lineWidth = Math.max(1, vL * 0.002);
                for (double v = -0.38; v < -0.245; v += 0.014) { ctx.beginPath(); ctx.moveTo(PU(u0 + 0.004), PV(v)); ctx.lineTo(PU(u0 + 0.196), PV(v)); ctx.stroke(); }
            }
            ctx.fillStyle = "#ffffff"; ctx.fillRect(PU(-0.5), PV(-0.24), vL * 0.68, vL * 0.05);
            ctx.fillStyle = "#f2d230"; ctx.fillRect(PU(-0.5), PV(-0.19), vL * 0.68, vL * 0.012);
            // ladder on the roof
            ctx.strokeStyle = "#d5dae3"; ctx.lineWidth = Math.max(1.5, vL * 0.007);
            foreach (var v in new[] { -0.475, -0.445 }) { ctx.beginPath(); ctx.moveTo(PU(-0.48), PV(v)); ctx.lineTo(PU(0.2), PV(v)); ctx.stroke(); }
            for (double u = -0.47; u <= 0.19; u += 0.045) { ctx.beginPath(); ctx.moveTo(PU(u), PV(-0.475)); ctx.lineTo(PU(u), PV(-0.445)); ctx.stroke(); }
            ctx.fillStyle = "#8a909c"; ctx.fillRect(PU(0.1), PV(-0.445), vL * 0.03, vL * 0.025);
            cab(col, light, -0.47, true);
            ctx.fillStyle = "#ffffff"; ctx.fillRect(PU(0.17), PV(-0.24), vL * 0.335, vL * 0.05);
            vLights(0.495, -0.17, light, -0.4);
            foreach (var u in new[] { -0.36, -0.16, 0.33 }) vWheel(u, 0.085, spin, false, "#d32f2f");
        }
        static void truck(string col, bool light, double spin)
        {
            vShadow(0.52);
            foreach (var u in new[] { -0.36, -0.16, 0.33 }) vWell(u, 0.085);
            // box body: light grey panels with a coloured band
            vPaint(-0.5, -0.56, 0.15, -0.09, 0.01, "#e9ecf1");
            ctx.strokeStyle = "rgba(0,0,0,.12)"; ctx.lineWidth = Math.max(1, vL * 0.002);
            for (double u = -0.44; u < 0.15; u += 0.065) { ctx.beginPath(); ctx.moveTo(PU(u), PV(-0.55)); ctx.lineTo(PU(u), PV(-0.1)); ctx.stroke(); }
            ctx.fillStyle = col; ctx.fillRect(PU(-0.5), PV(-0.3), vL * 0.65, vL * 0.05);
            ctx.fillStyle = "#2b2f38"; ctx.fillRect(PU(-0.5), PV(-0.1), vL * 0.67, vL * 0.025);
            cab(col, light, -0.46, false);
            vLights(0.495, -0.17, light, -0.2);
            foreach (var u in new[] { -0.36, -0.16, 0.33 }) vWheel(u, 0.085, spin);
        }
        static void ambulance(bool light, double spin)
        {
            vShadow(0.52);
            foreach (var u in new[] { -0.3, 0.3 }) vWell(u, 0.09);
            // van body: tall box with a sloped bonnet
            vPoly("#f4f6f8", -0.5, -0.075, -0.5, -0.45, 0.3, -0.45, 0.42, -0.27, 0.5, -0.23, 0.505, -0.075);
            ctx.save(); ctx.beginPath(); ctx.moveTo(PU(-0.5), PV(-0.075)); ctx.lineTo(PU(-0.5), PV(-0.45)); ctx.lineTo(PU(0.3), PV(-0.45)); ctx.lineTo(PU(0.42), PV(-0.27)); ctx.lineTo(PU(0.5), PV(-0.23)); ctx.lineTo(PU(0.505), PV(-0.075)); ctx.closePath(); ctx.clip();
            // yellow-green chequered stripe like Czech ambulances
            for (int i = 0; i < 26; i++)
            {
                double u = -0.5 + i * 0.04;
                ctx.fillStyle = i % 2 == 0 ? "#c6e83a" : "#ffd21a"; ctx.fillRect(PU(u), PV(-0.2), vL * 0.04, vL * 0.035);
                ctx.fillStyle = i % 2 == 1 ? "#c6e83a" : "#ffd21a"; ctx.fillRect(PU(u), PV(-0.165), vL * 0.04, vL * 0.035);
            }
            ctx.restore();
            vGlass(0.31, -0.42, 0.39, -0.29, 0.012);
            vGlass(-0.46, -0.42, -0.3, -0.3, 0.012); vGlass(-0.05, -0.42, 0.12, -0.3, 0.012);
            ctx.strokeStyle = "rgba(0,0,0,.3)"; ctx.lineWidth = Math.max(1, vL * 0.003);
            foreach (var u in new[] { 0.17, 0.29 }) { ctx.beginPath(); ctx.moveTo(PU(u), PV(-0.44)); ctx.lineTo(PU(u), PV(-0.09)); ctx.stroke(); }
            // star of life
            double cx = PU(0.23), cy = PV(-0.36), r = vL * 0.035; ctx.fillStyle = "#1f5fbf";
            for (int k = 0; k < 3; k++) { ctx.save(); ctx.translate(cx, cy); ctx.rotate(k * Math.PI / 3); ctx.fillRect(-r * 0.3, -r, r * 0.6, r * 2); ctx.restore(); }
            vBeacon(-0.1, -0.452, 0.2, light);
            ctx.fillStyle = "#2b2f38"; rrect(ctx, PU(0.44), PV(-0.1), vL * 0.07, vL * 0.03, vL * 0.01); ctx.fill(); rrect(ctx, PU(-0.51), PV(-0.1), vL * 0.05, vL * 0.03, vL * 0.01); ctx.fill();
            vLights(0.49, -0.2, light, -0.42);
            foreach (var u in new[] { -0.3, 0.3 }) vWheel(u, 0.09, spin);
        }
        static void tractor(string col, bool light, double spin)
        {
            vShadow(0.5);
            // bonnet with a radiator grille
            vPaint(-0.08, -0.37, 0.47, -0.15, 0.04, col);
            ctx.strokeStyle = "rgba(0,0,0,.3)"; ctx.lineWidth = Math.max(1, vL * 0.003);
            for (int i = 0; i < 5; i++) { double u = 0.05 + i * 0.07; ctx.beginPath(); ctx.moveTo(PU(u), PV(-0.33)); ctx.lineTo(PU(u + 0.04), PV(-0.33)); ctx.stroke(); }
            ctx.fillStyle = "#2b2f38"; rrect(ctx, PU(0.44), PV(-0.34), vL * 0.03, vL * 0.16, vL * 0.008); ctx.fill();
            // exhaust stack
            var eg = ctx.createLinearGradient(PU(0.28), 0, PU(0.32), 0); eg.addColorStop(0, "#8a909c"); eg.addColorStop(0.5, "#e5e8ee"); eg.addColorStop(1, "#6b7280");
            ctx.fillStyle = eg; rrect(ctx, PU(0.28), PV(-0.6), vL * 0.035, vL * 0.24, vL * 0.008); ctx.fill();
            ctx.fillStyle = "#2b2f38"; ctx.fillRect(PU(0.278), PV(-0.61), vL * 0.04, vL * 0.02);
            // cab: roof, pillars and big glass
            vGlass(-0.4, -0.66, -0.04, -0.36, 0.015);
            ctx.fillStyle = shade(col, -0.25); foreach (var u in new[] { -0.42, -0.06 }) { rrect(ctx, PU(u), PV(-0.68), vL * 0.025, vL * 0.5, vL * 0.006); ctx.fill(); }
            vPaint(-0.46, -0.74, 0.0, -0.68, 0.015, col);
            vPaint(-0.44, -0.38, -0.02, -0.18, 0.02, col);
            // seat and steering wheel inside
            ctx.fillStyle = "rgba(20,24,34,.6)"; rrect(ctx, PU(-0.32), PV(-0.5), vL * 0.07, vL * 0.13, vL * 0.02); ctx.fill();
            ctx.strokeStyle = "rgba(20,24,34,.7)"; ctx.lineWidth = Math.max(1.5, vL * 0.008); ctx.beginPath(); ctx.moveTo(PU(-0.13), PV(-0.45)); ctx.lineTo(PU(-0.2), PV(-0.5)); ctx.stroke();
            // big rear wheel with its mudguard, small front wheel
            vWheel(0.32, 0.1, spin * 2, true, "#f2b705");
            vWheel(-0.22, 0.21, spin, true, "#f2b705");
            ctx.beginPath(); ctx.arc(PU(-0.22), PV(-0.21), vL * 0.25, Math.PI * 1.05, Math.PI * 1.95);
            ctx.lineWidth = vL * 0.035; ctx.strokeStyle = shade(col, -0.2); ctx.stroke(); ctx.lineWidth = vL * 0.012; ctx.strokeStyle = shade(col, 0.25); ctx.stroke();
            vLights(0.465, -0.29, light, double.NaN);
        }
        static void moto(string col, bool light, double spin)
        {
            vShadow(0.42);
            // wheels with disc brakes and thin spokes
            foreach (var u in new[] { -0.3, 0.32 })
            {
                double cx = PU(u), cy = PV(-0.13), R = vL * 0.13;
                ctx.fillStyle = "#1b1c21"; ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fill();
                ctx.fillStyle = "#3a3e47"; ctx.beginPath(); ctx.arc(cx, cy, R * 0.78, 0, Math.PI * 2); ctx.fill();
                ctx.strokeStyle = "#c4cad4"; ctx.lineWidth = Math.max(1, R * 0.05);
                for (int k = 0; k < 5; k++) { double a = spin + k * Math.PI * 2 / 5; ctx.beginPath(); ctx.moveTo(cx + Math.cos(a) * R * 0.15, cy + Math.sin(a) * R * 0.15); ctx.lineTo(cx + Math.cos(a + 0.4) * R * 0.76, cy + Math.sin(a + 0.4) * R * 0.76); ctx.stroke(); }
                ctx.strokeStyle = "#9aa2ae"; ctx.lineWidth = R * 0.08; ctx.beginPath(); ctx.arc(cx, cy, R * 0.32, 0, Math.PI * 2); ctx.stroke();
                ctx.fillStyle = "#c4cad4"; ctx.beginPath(); ctx.arc(cx, cy, R * 0.12, 0, Math.PI * 2); ctx.fill();
            }
            // frame, fork and swingarm
            ctx.lineCap = "round"; ctx.strokeStyle = "#2b2f38"; ctx.lineWidth = vL * 0.022;
            ctx.beginPath(); ctx.moveTo(PU(-0.3), PV(-0.13)); ctx.lineTo(PU(-0.04), PV(-0.2)); ctx.stroke();
            ctx.strokeStyle = "#c4cad4"; ctx.lineWidth = vL * 0.018; ctx.beginPath(); ctx.moveTo(PU(0.32), PV(-0.13)); ctx.lineTo(PU(0.23), PV(-0.4)); ctx.stroke();
            // engine block and chrome exhaust
            ctx.fillStyle = "#4b505b"; rrect(ctx, PU(-0.08), PV(-0.25), vL * 0.17, vL * 0.11, vL * 0.02); ctx.fill();
            var eg = ctx.createLinearGradient(0, PV(-0.15), 0, PV(-0.1)); eg.addColorStop(0, "#f4f6fa"); eg.addColorStop(1, "#8a909c");
            ctx.fillStyle = eg; ctx.beginPath(); ctx.moveTo(PU(0.0), PV(-0.15)); ctx.lineTo(PU(-0.42), PV(-0.19)); ctx.lineTo(PU(-0.43), PV(-0.155)); ctx.lineTo(PU(0.0), PV(-0.11)); ctx.closePath(); ctx.fill();
            // tank, seat, tail and front mudguard
            vPoly(col, -0.04, -0.27, 0.06, -0.34, 0.2, -0.33, 0.24, -0.27, 0.1, -0.24);
            ctx.fillStyle = "#1b1c21"; ctx.beginPath(); ctx.moveTo(PU(-0.27), PV(-0.29)); ctx.quadraticCurveTo(PU(-0.12), PV(-0.33), PU(-0.03), PV(-0.29)); ctx.lineTo(PU(-0.04), PV(-0.26)); ctx.lineTo(PU(-0.26), PV(-0.26)); ctx.closePath(); ctx.fill();
            vPoly(col, -0.4, -0.3, -0.26, -0.29, -0.24, -0.25, -0.38, -0.26);
            ctx.beginPath(); ctx.arc(PU(0.32), PV(-0.13), vL * 0.155, Math.PI * 1.15, Math.PI * 1.6); ctx.lineWidth = vL * 0.02; ctx.strokeStyle = col; ctx.stroke();
            // rider: leg, body, arm and helmet with a dark visor
            ctx.strokeStyle = "#2b3a55"; ctx.lineWidth = vL * 0.05;
            ctx.beginPath(); ctx.moveTo(PU(-0.12), PV(-0.31)); ctx.lineTo(PU(0.03), PV(-0.25)); ctx.lineTo(PU(0.0), PV(-0.15)); ctx.stroke();
            ctx.strokeStyle = "#1f2a3a"; ctx.lineWidth = vL * 0.075;
            ctx.beginPath(); ctx.moveTo(PU(-0.13), PV(-0.33)); ctx.lineTo(PU(-0.02), PV(-0.55)); ctx.stroke();
            ctx.strokeStyle = "#2b3a55"; ctx.lineWidth = vL * 0.035;
            ctx.beginPath(); ctx.moveTo(PU(-0.02), PV(-0.52)); ctx.lineTo(PU(0.12), PV(-0.44)); ctx.lineTo(PU(0.2), PV(-0.4)); ctx.stroke();
            ctx.strokeStyle = "#2b2f38"; ctx.lineWidth = vL * 0.012; ctx.beginPath(); ctx.moveTo(PU(0.17), PV(-0.43)); ctx.lineTo(PU(0.24), PV(-0.4)); ctx.stroke();
            double hx = PU(0.0), hy = PV(-0.63), hr = vL * 0.075;
            var hg = ctx.createRadialGradient(hx - hr * 0.3, hy - hr * 0.4, hr * 0.1, hx, hy, hr); hg.addColorStop(0, "#fff3b0"); hg.addColorStop(1, "#e0a800");
            ctx.fillStyle = hg; ctx.beginPath(); ctx.arc(hx, hy, hr, 0, Math.PI * 2); ctx.fill();
            ctx.fillStyle = "#1f2a3a"; ctx.beginPath(); ctx.moveTo(hx + hr * 0.1, hy - hr * 0.3); ctx.quadraticCurveTo(hx + hr * 1.05, hy - hr * 0.35, hx + hr * 0.95, hy + hr * 0.35); ctx.lineTo(hx + hr * 0.15, hy + hr * 0.3); ctx.closePath(); ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.35)"; ctx.beginPath(); ctx.ellipse(hx + hr * 0.55, hy - hr * 0.12, hr * 0.25, hr * 0.08, -0.2, 0, Math.PI * 2); ctx.fill();
            vLights(0.25, -0.36, light, double.NaN);
        }
        static void plane(string col)
        {
            // tail fin and far wing behind the body
            vPoly(col, -0.47, -0.25, -0.43, -0.5, -0.36, -0.5, -0.28, -0.27);
            vPoly(shade(col, -0.2), 0.02, -0.22, -0.12, -0.3, -0.06, -0.3, 0.1, -0.22);
            // fuselage
            ctx.beginPath(); ctx.moveTo(PU(-0.48), PV(-0.27)); ctx.quadraticCurveTo(PU(-0.3), PV(-0.31), PU(0.3), PV(-0.31)); ctx.quadraticCurveTo(PU(0.5), PV(-0.3), PU(0.5), PV(-0.23)); ctx.quadraticCurveTo(PU(0.48), PV(-0.15), PU(0.3), PV(-0.15)); ctx.lineTo(PU(-0.3), PV(-0.17)); ctx.quadraticCurveTo(PU(-0.45), PV(-0.2), PU(-0.48), PV(-0.27)); ctx.closePath();
            var fg = ctx.createLinearGradient(0, PV(-0.31), 0, PV(-0.15)); fg.addColorStop(0, "#ffffff"); fg.addColorStop(0.6, "#e9edf3"); fg.addColorStop(1, "#aab3c0");
            ctx.fillStyle = fg; ctx.fill(); ctx.lineWidth = Math.max(1, vL * 0.003); ctx.strokeStyle = "#7d8694"; ctx.stroke();
            ctx.fillStyle = col; ctx.fillRect(PU(-0.4), PV(-0.205), vL * 0.82, vL * 0.014);
            // passenger windows, cockpit and door
            ctx.fillStyle = "#26324a"; for (int i = 0; i < 14; i++) { ctx.beginPath(); ctx.ellipse(PU(-0.3 + i * 0.042), PV(-0.255), vL * 0.009, vL * 0.012, 0, 0, Math.PI * 2); ctx.fill(); }
            ctx.beginPath(); ctx.moveTo(PU(0.4), PV(-0.27)); ctx.quadraticCurveTo(PU(0.45), PV(-0.285), PU(0.475), PV(-0.26)); ctx.lineTo(PU(0.4), PV(-0.255)); ctx.closePath(); ctx.fill();
            ctx.strokeStyle = "rgba(0,0,0,.25)"; ctx.beginPath(); rrect(ctx, PU(0.33), PV(-0.285), vL * 0.03, vL * 0.08, vL * 0.008); ctx.stroke();
            // near wing with an engine
            vPoly("#c9cfd8", 0.08, -0.2, -0.14, -0.06, -0.06, -0.06, 0.18, -0.2);
            ctx.fillStyle = "#8a93a1"; rrect(ctx, PU(-0.03), PV(-0.135), vL * 0.13, vL * 0.05, vL * 0.025); ctx.fill();
            ctx.fillStyle = "#2b2f38"; ctx.beginPath(); ctx.ellipse(PU(0.1), PV(-0.11), vL * 0.008, vL * 0.024, 0, 0, Math.PI * 2); ctx.fill();
        }
        static void heli(string col, double spin)
        {
            // tail boom, fin and spinning tail rotor
            vPoly(col, -0.5, -0.36, -0.12, -0.33, -0.12, -0.27, -0.5, -0.33);
            vPoly(col, -0.5, -0.33, -0.47, -0.45, -0.43, -0.45, -0.44, -0.33);
            double tr = spin * 3, tx = PU(-0.465), ty = PV(-0.4); ctx.strokeStyle = "rgba(60,64,74,.8)"; ctx.lineWidth = Math.max(1.5, vL * 0.008);
            ctx.beginPath(); ctx.moveTo(tx + Math.cos(tr) * vL * 0.07, ty + Math.sin(tr) * vL * 0.07); ctx.lineTo(tx - Math.cos(tr) * vL * 0.07, ty - Math.sin(tr) * vL * 0.07); ctx.stroke();
            ctx.fillStyle = "rgba(150,156,168,.25)"; ctx.beginPath(); ctx.arc(tx, ty, vL * 0.07, 0, Math.PI * 2); ctx.fill();
            // skids
            ctx.strokeStyle = "#4b505b"; ctx.lineWidth = Math.max(1.5, vL * 0.012); ctx.lineCap = "round";
            ctx.beginPath(); ctx.moveTo(PU(-0.18), PV(-0.04)); ctx.lineTo(PU(0.3), PV(-0.04)); ctx.quadraticCurveTo(PU(0.35), PV(-0.04), PU(0.36), PV(-0.08));
            ctx.moveTo(PU(-0.06), PV(-0.04)); ctx.lineTo(PU(-0.03), PV(-0.15)); ctx.moveTo(PU(0.18), PV(-0.04)); ctx.lineTo(PU(0.15), PV(-0.15)); ctx.stroke();
            // cabin body
            ctx.beginPath(); ctx.moveTo(PU(-0.16), PV(-0.36)); ctx.quadraticCurveTo(PU(0.0), PV(-0.48), PU(0.18), PV(-0.46)); ctx.quadraticCurveTo(PU(0.34), PV(-0.43), PU(0.34), PV(-0.27));
            ctx.quadraticCurveTo(PU(0.32), PV(-0.14), PU(0.15), PV(-0.14)); ctx.lineTo(PU(-0.08), PV(-0.15)); ctx.quadraticCurveTo(PU(-0.18), PV(-0.2), PU(-0.16), PV(-0.36)); ctx.closePath();
            var bg = ctx.createLinearGradient(0, PV(-0.47), 0, PV(-0.14)); bg.addColorStop(0, shade(col, 0.35)); bg.addColorStop(0.45, col); bg.addColorStop(1, shade(col, -0.35));
            ctx.fillStyle = bg; ctx.fill(); ctx.lineWidth = Math.max(1, vL * 0.003); ctx.strokeStyle = shade(col, -0.55); ctx.stroke();
            // big bubble canopy
            ctx.beginPath(); ctx.moveTo(PU(0.1), PV(-0.43)); ctx.quadraticCurveTo(PU(0.31), PV(-0.42), PU(0.32), PV(-0.27)); ctx.lineTo(PU(0.1), PV(-0.27)); ctx.closePath();
            var gg = ctx.createLinearGradient(0, PV(-0.43), 0, PV(-0.27)); gg.addColorStop(0, "#6b86a5"); gg.addColorStop(1, "#1f2a3a"); ctx.fillStyle = gg; ctx.fill();
            ctx.strokeStyle = "#1a1d24"; ctx.lineWidth = Math.max(1, vL * 0.004); ctx.stroke();
            ctx.fillStyle = "rgba(255,255,255,.25)"; ctx.beginPath(); ctx.ellipse(PU(0.2), PV(-0.38), vL * 0.05, vL * 0.015, -0.3, 0, Math.PI * 2); ctx.fill();
            vGlass(-0.05, -0.4, 0.07, -0.27, 0.015);
            // rotor mast and main rotor (blurred disc plus one visible blade)
            ctx.fillStyle = "#4b505b"; rrect(ctx, PU(0.03), PV(-0.53), vL * 0.04, vL * 0.07, vL * 0.008); ctx.fill();
            ctx.fillStyle = "rgba(150,156,168,.22)"; ctx.beginPath(); ctx.ellipse(PU(0.05), PV(-0.535), vL * 0.5, vL * 0.025, 0, 0, Math.PI * 2); ctx.fill();
            double bl = Math.cos(spin * 2.3) * 0.5; ctx.lineWidth = Math.max(2, vL * 0.012); ctx.strokeStyle = "#2b2f38";
            ctx.beginPath(); ctx.moveTo(PU(0.05 - bl), PV(-0.535)); ctx.lineTo(PU(0.05 + bl), PV(-0.535)); ctx.stroke();
        }
    }
}
