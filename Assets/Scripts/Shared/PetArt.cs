using static Bublinky.G;

namespace Bublinky
{
    /// <summary>One kind of cartoon animal. g = grammatical gender for the sentence about it; ears: flop, tri, round, long, big; bow = colour of its bow.</summary>
    public sealed class Pet { public string e, n, g, c, ear, light, ears, bow; }
    /// <summary>What an animal's face does right now. mood: normal, glad, squint, sad.</summary>
    public sealed class PetFace { public string mood = "normal"; public double lookX, lookY, shake, wind, fluff; public bool bow, trunkUp; }

    /// <summary>The softly shaded animals of the bath and the doctor.</summary>
    public static class PetArt
    {
        const double TAU = Math.PI * 2;
        public static readonly Pet[] PETS = {
            new Pet { e = "🐶", n = "Pejsek", g = "m", c = "#ffc070", ear = "#a75f30", light = "#fff3e0", ears = "flop", bow = "#3d8bff" },
            new Pet { e = "🐱", n = "Kočička", g = "f", c = "#ff9c33", ear = "#f58a1f", light = "#fff1dd", ears = "tri", bow = "#ff5a8c" },
            new Pet { e = "🐷", n = "Prasátko", g = "n", c = "#ff9dbb", ear = "#ff7ea6", light = "#ffdce6", ears = "tri", bow = "#a066ff" },
            new Pet { e = "🐻", n = "Medvěd", g = "m", c = "#b06a35", ear = "#b06a35", light = "#efd3ae", ears = "round", bow = "#3cc46e" },
            new Pet { e = "🐼", n = "Panda", g = "f", c = "#fbfaf7", ear = "#3a3645", light = "#ffffff", ears = "round", bow = "#ff5a4e" },
            new Pet { e = "🐰", n = "Králíček", g = "m", c = "#ffffff", ear = "#ffffff", light = "#ffffff", ears = "long", bow = "#ff7eb6" },
            new Pet { e = "🐘", n = "Slon", g = "m", c = "#8fb4e8", ear = "#82a6dc", light = "#d5e0ee", ears = "big", bow = "#ffc21a" },
            new Pet { e = "🦁", n = "Lev", g = "m", c = "#ffbe3d", ear = "#ffbe3d", light = "#fff0d2", ears = "round", bow = "#3d8bff" },
        };

        /// <summary>Middle of the mouth, in head radii from the middle of the head.</summary>
        public static (double x, double y) mouth(Pet p) => (p.e == "🐘" ? -0.3 : 0, p.e == "🐷" ? 0.56 : 0.42);

        /// <summary>A softly shaded ellipse with an outline in a darker shade of its own colour.</summary>
        public static void soft(double x, double y, double rx, double ry, string c, double lw, double rot = 0)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.beginPath(); ctx.ellipse(0, 0, rx, ry, 0, 0, TAU);
            double m = Math.max(rx, ry); var g = ctx.createRadialGradient(-rx * 0.25, -ry * 0.35, m * 0.1, 0, 0, m * 1.05); g.addColorStop(0, shade(c, 0.16)); g.addColorStop(0.6, c); g.addColorStop(1, shade(c, -0.1));
            ctx.fillStyle = g; ctx.fill(); if (lw > 0) { ctx.lineWidth = lw; ctx.strokeStyle = shade(c, -0.42); if (!Ctx.lineArt) { ctx.lineWidth = lw * 0.7; ctx.strokeStyle = shade(c, -0.14); } ctx.stroke(); }
            ctx.restore();
        }
        public static void flat(double x, double y, double rx, double ry, string c, double rot = 0) { ctx.beginPath(); ctx.ellipse(x, y, rx, ry, rot, 0, TAU); ctx.fillStyle = c; ctx.fill(); }

        static void ear(Pet pet, double x, double y, double s, int sd, double lw, PetFace f)
        {
            double wind = f.wind, fl = wind * Math.sin(t * 22 + sd) * 0.12 + f.shake * Math.sin(t * 40 + sd) * 0.35;
            ctx.save();
            switch (pet.ears)
            {
                case "flop": ctx.translate(x + sd * s * 0.6, y - s * 0.78); ctx.rotate(sd * (-0.42 - wind * 0.9) + fl); Toon.leaf(0, -s * 0.05, s * 0.24, s * 1.22, Math.PI, pet.ear, 0.95); break;
                case "round": ctx.translate(x + sd * s * 0.72, y - s * 0.7); ctx.rotate(fl); Toon.plump(0, 0, s * 0.34, s * 0.34, pet.ear); Toon.plump(0, s * 0.04, s * 0.2, s * 0.2, pet.e == "🐼" ? "#5b5569" : pet.e == "🐻" ? "#e8a86c" : "#ff9a5c"); break;
                case "long":
                    ctx.translate(x + sd * s * 0.36, y - s * 0.72); ctx.rotate(sd * (sd > 0 ? 0.6 : 0.18) + fl); Toon.leaf(0, 0, s * 0.2, s * 0.95, 0, pet.ear, 0.85); Toon.leaf(0, -s * 0.06, s * 0.11, s * 0.76, 0, "#ffa9c2", 0.85); break;
                case "big": ctx.translate(x + sd * s * 0.75, y - s * 0.05); ctx.rotate(sd * (0.12 + Math.sin(t * 2.4) * 0.07 + (f.mood == "glad" ? Math.sin(t * 12) * 0.14 : 0)) + fl); Toon.plump(sd * s * 0.37, 0, s * 0.6, s * 0.74, pet.ear); Toon.plump(sd * s * 0.42, s * 0.04, s * 0.4, s * 0.53, "#ffb8d2"); break;
                case "tri":
                    ctx.translate(x + sd * s * 0.6, y - s * 0.55); ctx.rotate(sd * 0.36 + fl);
                    if (pet.e == "🐷") { Toon.leaf(0, 0, s * 0.3, s * 0.6, 0, pet.ear, 0.4); Toon.leaf(0, -s * 0.05, s * 0.18, s * 0.42, 0, "#ff9dbb", 0.4); Toon.leaf(sd * s * 0.06, -s * 0.56, s * 0.17, s * 0.34, sd * 2.2, shade(pet.ear, 0.14), 0.4); }
                    else { Toon.leaf(0, 0, s * 0.33, s * 0.72, 0, pet.ear, 0.16); Toon.leaf(0, -s * 0.04, s * 0.2, s * 0.52, 0, "#ffa9c2", 0.16); }
                    break;
            }
            ctx.restore();
        }

        public static void tail(Pet pet, double x, double y, double s, bool glad)
        {
            double lw = Math.max(0.6, s * 0.012);
            // tail behind the back
            if (pet.e != "🐼" && pet.e != "🐻")
            {
                double wag = Math.sin(t * (glad ? 16 : 4)) * 0.4; ctx.save(); ctx.translate(x + s * 1.12, y + s * 1.2); ctx.rotate(0.75 + wag);
                if (pet.e == "🐰") Toon.plump(-s * 0.05, -s * 0.12, s * 0.22, s * 0.2, pet.light);
                else if (pet.e == "🐷") { ctx.lineCap = "round"; ctx.lineWidth = s * 0.1; ctx.strokeStyle = "#ff7ea6"; ctx.beginPath(); ctx.moveTo(-s * 0.1, s * 0.05); ctx.bezierCurveTo(s * 0.1, -s * 0.5, s * 0.45, -s * 0.2, s * 0.14, -s * 0.18); ctx.bezierCurveTo(-s * 0.12, -s * 0.2, s * 0.0, -s * 0.62, s * 0.24, -s * 0.52); ctx.stroke(); }
                else { double k = pet.e == "🐘" ? 0.075 : 0.14; Toon.plump(0, -s * 0.42, s * k, s * 0.48, pet.c); if (pet.e == "🦁") Toon.plump(0, -s * 0.9, s * 0.17, s * 0.2, "#e8691f"); else if (pet.e == "🐘") Toon.plump(0, -s * 0.88, s * 0.11, s * 0.13, "#6f93cc"); else Toon.plump(0, -s * 0.76, s * 0.115, s * 0.15, pet.light); }
                ctx.restore();
            }
        }

        /// <summary>The head with ears (and a mane), centred at (x, y); s = its radius.</summary>
        public static void head(Pet pet, double x, double y, double s, PetFace f)
        {
            double lw = Math.max(0.6, s * 0.012), fluff = f.fluff, lookX = f.lookX, lookY = f.lookY; bool glad = f.mood == "glad", squint = f.mood == "squint", sad = f.mood == "sad";
            if (pet.e == "🦁") for (int i = 0; i < 15; i++) { double a = i * TAU / 15 + Math.sin(t * 1.5) * 0.02; Toon.plump(x + Math.cos(a) * s * 1.02, y + Math.sin(a) * s * 0.98, s * (0.31 + fluff * 0.05), s * (0.31 + fluff * 0.05), i % 2 == 0 ? "#e8691f" : "#f58232"); }
            // dry fur stands up: little tufts grow around the head while the child blow-dries
            else if (fluff > 0.03) for (int i = 0; i < 20; i++) { double a = i * TAU / 20; soft(x + Math.cos(a) * s * (0.86 + 0.16 * fluff), y + Math.sin(a) * s * (0.81 + 0.16 * fluff), s * 0.17, s * 0.17, pet.c, lw * 0.8); }
            foreach (var sd in new[] { -1, 1 }) if (pet.ears != "flop") ear(pet, x, y, s, sd, lw, f);
            // a tuft on the top, fur on the cheeks
            if (pet.e == "🐶" || pet.e == "🐻" || pet.e == "🐱") foreach (var (u, l, r) in new[] { (-0.1, 0.24, -0.55), (0.1, 0.24, 0.6), (0.0, 0.33, 0.05) }) Toon.leaf(x + u * s, y - s * 0.85, s * 0.1, s * l, r, pet.c, 0.2);
            if (pet.e == "🐱") foreach (var sd in new[] { -1, 1 }) { Toon.leaf(x + sd * s * 0.86, y + s * 0.4, s * 0.15, s * 0.3, sd * 1.75, pet.c, 0.12); Toon.leaf(x + sd * s * 0.76, y + s * 0.6, s * 0.14, s * 0.3, sd * 2.1, pet.c, 0.12); }
            Toon.skull(x, y, s, s * 0.95, pet.c);
            Toon.glow(x - s * 0.38, y - s * 0.58, s * 0.45, s * 0.22, "255,255,255", pet.ears == "long" || pet.e == "🐼" ? 0.9 : 0.36, -0.35);
            if (pet.e == "🦁") foreach (var (u, r) in new[] { (-0.1, 0.5), (0.1, -0.5), (0.0, 0.0) }) Toon.leaf(x + u * s, y - s * 0.93, s * 0.13, s * 0.36, Math.PI + r, "#f58232", 0.2);
            foreach (var sd in new[] { -1, 1 }) if (pet.ears == "flop") ear(pet, x, y, s, sd, lw, f);
            // markings
            if (pet.e == "🐶") flat(x + s * 0.4, y - s * 0.22, s * 0.3, s * 0.3, "#d49a5c", 0.3);
            if (pet.e == "🐼") foreach (var sd in new[] { -1, 1 }) flat(x + sd * s * 0.4, y - s * 0.15, s * 0.27, s * 0.33, "#3a3645", sd * 0.5);
            if (pet.e == "🐱") { ctx.strokeStyle = "#dd7a26"; ctx.lineWidth = s * 0.075; ctx.lineCap = "round"; for (int i = -1; i <= 1; i++) { ctx.beginPath(); ctx.moveTo(x + i * s * 0.17, y - s * 0.84 + Math.abs(i) * s * 0.03); ctx.lineTo(x + i * s * 0.14, y - s * 0.6); ctx.stroke(); } }
            // muzzle and nose
            if (pet.e == "🐷") { Toon.plump(x, y + s * 0.26, s * 0.34, s * 0.25, "#ff7ea6"); foreach (var sd in new[] { -1, 1 }) flat(x + sd * s * 0.12, y + s * 0.26, s * 0.055, s * 0.09, "#c43a6c"); }
            else if (pet.e != "🐘")
            {
                string ms = pet.light == "#ffffff" ? "#d3dcf1" : Toon.deep(pet.light, 0.12);
                for (int k = 0; k < 2; k++) { string q = k == 0 ? ms : pet.light; double d = k == 0 ? s * 0.025 : 0; flat(x, y + s * 0.54 + d, s * 0.22, s * 0.18, q); foreach (var sd in new[] { -1, 1 }) flat(x + sd * s * 0.19, y + s * 0.38 + d, s * 0.265, s * 0.23, q); flat(x, y + s * 0.27, s * 0.22, s * 0.16, q); }
                Toon.nose(x, y + s * 0.2, s * 0.14, pet.e == "🐱" || pet.e == "🐰" ? "#ff6f91" : "#4a2b3a");
            }
            // eyes: follow the finger, squeeze shut under the shower, smile when tickled
            bool blink = (t % 3.7) < 0.12; double lx = lookX * s * 0.05, ly = lookY * s * 0.05;
            foreach (var sd in new[] { -1, 1 })
            {
                double ex = x + sd * s * 0.36, ey = y - s * 0.18; ctx.lineCap = "round"; ctx.lineWidth = s * 0.06; ctx.strokeStyle = pet.e == "🐼" ? "#ffffff" : INK;
                if (squint) { ctx.beginPath(); ctx.moveTo(ex + sd * s * 0.1, ey - s * 0.08); ctx.lineTo(ex - sd * s * 0.07, ey); ctx.lineTo(ex + sd * s * 0.1, ey + s * 0.08); ctx.stroke(); }
                else if (glad) { ctx.beginPath(); ctx.arc(ex, ey + s * 0.05, s * 0.11, Math.PI * 1.1, Math.PI * 1.9); ctx.stroke(); }
                else if (blink) { ctx.beginPath(); ctx.moveTo(ex - s * 0.09, ey); ctx.lineTo(ex + s * 0.09, ey); ctx.stroke(); }
                else
                {
                    if (pet.e == "🐼") flat(ex, ey, s * 0.19, s * 0.235, "#ffffff");
                    Toon.eye(pet.e, ex + lx, ey + ly, s * 0.17);
                    if (!sad && pet.e != "🐼") { ctx.beginPath(); ctx.moveTo(ex - s * 0.11, ey - s * 0.3); ctx.quadraticCurveTo(ex + sd * s * 0.02, ey - s * 0.4, ex + s * 0.11, ey - s * 0.3); ctx.lineWidth = s * 0.05; ctx.strokeStyle = pet.c == "#ffffff" ? "#a9a3bd" : Toon.deep(pet.c, 0.38); ctx.stroke(); }
                }
                if (sad && !blink)
                {
                    // heavy lids and worried brows
                    string lid = pet.e == "🐼" ? "#3a3645" : shade(pet.c, -0.1); ctx.save(); ctx.beginPath(); ctx.ellipse(ex + lx, ey + ly, s * 0.178, s * 0.22, 0, 0, TAU); ctx.clip(); ctx.fillStyle = lid; ctx.translate(ex, ey - s * 0.03); ctx.rotate(sd * 0.3); ctx.fillRect(-s * 0.3, -s * 0.3, s * 0.6, s * 0.27); ctx.restore();
                    ctx.beginPath(); ctx.moveTo(ex - sd * s * 0.13, ey - s * 0.31); ctx.lineTo(ex + sd * s * 0.12, ey - s * 0.22); ctx.lineWidth = s * 0.05; ctx.strokeStyle = shade(pet.e == "🐼" ? "#8a8496" : pet.c, -0.6); ctx.stroke();
                }
                Toon.glow(x + sd * s * 0.7, y + s * 0.22, s * (sad ? 0.25 : 0.2), s * (sad ? 0.19 : 0.155), "255,84,122", sad ? 0.75 : 0.6);
            }
            // mouth
            double my = y + s * mouth(pet).y, mx = x + s * mouth(pet).x; ctx.strokeStyle = shade(pet.e == "🐼" ? "#8a8496" : pet.c, -0.62); ctx.lineWidth = s * 0.045; ctx.lineJoin = "round";
            if (glad)
            {
                ctx.beginPath(); ctx.moveTo(mx - s * 0.19, my); ctx.quadraticCurveTo(mx, my + s * 0.42, mx + s * 0.19, my); ctx.quadraticCurveTo(mx, my + s * 0.07, mx - s * 0.19, my); ctx.closePath(); ctx.fillStyle = "#8d2640"; ctx.fill(); ctx.stroke();
                flat(mx, my + s * 0.145, s * 0.085, s * 0.05, "#ff7e9a");
            }
            else if (sad) { ctx.beginPath(); ctx.arc(mx, my + s * 0.17, s * 0.13, 1.2 * Math.PI, 1.8 * Math.PI); ctx.stroke(); }
            else if (pet.e == "🐷" || pet.e == "🐘") { ctx.beginPath(); ctx.arc(mx, my - s * 0.05, s * 0.13, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); }
            else { ctx.beginPath(); ctx.moveTo(x - s * 0.18, my + s * 0.02); ctx.quadraticCurveTo(x - s * 0.08, my + s * 0.13, x, my); ctx.quadraticCurveTo(x + s * 0.08, my + s * 0.13, x + s * 0.18, my + s * 0.02); ctx.moveTo(x, my); ctx.lineTo(x, y + s * 0.3); ctx.stroke(); }
            if (pet.e == "🐱") { ctx.lineWidth = Math.max(1.5, s * 0.025); ctx.strokeStyle = "#8a4d1c"; foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 2; i++) { ctx.beginPath(); ctx.moveTo(x + sd * s * 0.42, y + s * (0.32 + i * 0.13)); ctx.lineTo(x + sd * s * 0.98, y + s * (0.24 + i * 0.2)); ctx.stroke(); } }
            if (pet.e == "🐘")
            {
                // the trunk hangs down, and goes up when the elephant is happy at the end
                double up = f.trunkUp ? 1 : 0, sw = Math.sin(t * 2) * s * 0.04;
                void trunk() { ctx.beginPath(); ctx.moveTo(x, y + s * 0.12); if (up > 0) ctx.bezierCurveTo(x + s * 0.05, y + s * 0.75, x + s * 0.75, y + s * 0.55, x + s * 0.62, y - s * 0.3); else ctx.bezierCurveTo(x, y + s * 0.6, x + s * 0.02 + sw, y + s * 0.98, x + s * 0.34 + sw, y + s * 0.9); }
                ctx.lineCap = "round"; trunk(); ctx.lineWidth = s * 0.3 + lw * 2; ctx.strokeStyle = Toon.deep(pet.c, 0.2); ctx.stroke(); trunk(); ctx.lineWidth = s * 0.3; ctx.strokeStyle = shade(pet.c, 0.08); ctx.stroke();
                flat(x, y + s * 0.1, s * 0.2, s * 0.17, shade(pet.c, 0.08));
                ctx.lineWidth = Math.max(1.5, s * 0.025); ctx.strokeStyle = shade(pet.c, -0.25); for (int i = 0; i < 3; i++) { ctx.beginPath(); ctx.moveTo(x - s * 0.09, y + s * (0.3 + i * 0.12)); ctx.quadraticCurveTo(x + s * 0.02, y + s * (0.34 + i * 0.12), x + s * 0.12, y + s * (0.29 + i * 0.12)); ctx.stroke(); }
            }
            if (f.bow)
            {
                // clean and dressed up: a bow by the ear
                double bx = x + s * 0.5, by = y - s * 0.86, b = s * 0.27 * (1 + Math.sin(t * 5) * 0.04); ctx.save(); ctx.translate(bx, by); ctx.rotate(0.35);
                foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(sd * b * 0.7, -b * 1.05, sd * b * 1.25, -b * 0.55); ctx.quadraticCurveTo(sd * b * 1.4, b * 0.2, sd * b * 1.15, b * 0.6); ctx.quadraticCurveTo(sd * b * 0.6, b * 0.7, 0, 0); ctx.closePath(); ctx.fillStyle = pet.bow; ctx.fill(); ctx.lineWidth = lw * 0.8; ctx.strokeStyle = Toon.deep(pet.bow, 0.18); ctx.stroke(); flat(sd * b * 0.75, -b * 0.3, b * 0.22, b * 0.1, "rgba(255,255,255,.5)", sd * -0.4); }
                soft(0, 0, b * 0.3, b * 0.33, pet.bow, lw * 0.8); ctx.restore();
            }
        }
    }
}
