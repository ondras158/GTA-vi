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
                case "flop": ctx.translate(x + sd * s * 0.86, y - s * 0.35); ctx.rotate(sd * (-0.32 - wind * 0.9) + fl); soft(0, s * 0.5, s * 0.3, s * 0.62, pet.ear, lw); break;
                case "round": ctx.translate(x + sd * s * 0.74, y - s * 0.72); ctx.rotate(fl); soft(0, 0, s * 0.34, s * 0.34, pet.ear, lw); flat(0, s * 0.03, s * 0.18, s * 0.18, pet.e == "🐼" ? "#5b5569" : pet.light); break;
                case "long":
                    ctx.translate(x + sd * s * 0.36, y - s * 0.8); ctx.rotate(sd * (sd > 0 ? 0.75 : 0.22) + fl); soft(0, -s * 0.32, s * 0.2, s * 0.5, pet.ear, lw); flat(0, -s * 0.3, s * 0.1, s * 0.34, "#ffb9cd"); break;
                case "big": ctx.translate(x + sd * s * 0.75, y - s * 0.05); ctx.rotate(sd * (0.12 + Math.sin(t * 2.4) * 0.07 + (f.mood == "glad" ? Math.sin(t * 12) * 0.14 : 0)) + fl); soft(sd * s * 0.37, 0, s * 0.6, s * 0.74, pet.ear, lw); flat(sd * s * 0.4, s * 0.04, s * 0.4, s * 0.52, "#f2c3d3"); break;
                case "tri":
                    double w = pet.e == "🐷" ? 0.3 : 0.34;
                    ctx.translate(x + sd * s * 0.6, y - s * 0.68); ctx.rotate(sd * (pet.e == "🐷" ? 0.5 : 0.32) + fl); ctx.lineJoin = "round";
                    ctx.beginPath(); ctx.moveTo(-s * w, s * 0.22); ctx.quadraticCurveTo(-s * 0.1, -s * 0.36, 0, -s * 0.46); ctx.quadraticCurveTo(s * 0.1, -s * 0.36, s * w, s * 0.22); ctx.closePath(); ctx.fillStyle = pet.ear; ctx.fill(); ctx.lineWidth = lw; ctx.strokeStyle = shade(pet.ear, -0.42); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(-s * w * 0.5, s * 0.16); ctx.lineTo(0, -s * 0.26); ctx.lineTo(s * w * 0.5, s * 0.16); ctx.closePath(); ctx.fillStyle = "#ffc3d2"; ctx.fill(); break;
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
                if (pet.e == "🐰") soft(-s * 0.05, -s * 0.12, s * 0.22, s * 0.2, pet.light, lw); else { double k = pet.e == "🐷" || pet.e == "🐘" ? 0.075 : 0.14; soft(0, -s * 0.42, s * k, s * 0.46, pet.c, lw); if (pet.e == "🦁") soft(0, -s * 0.9, s * 0.17, s * 0.2, "#c9792b", lw); }
                ctx.restore();
            }
        }

        /// <summary>The head with ears (and a mane), centred at (x, y); s = its radius.</summary>
        public static void head(Pet pet, double x, double y, double s, PetFace f)
        {
            double lw = Math.max(0.6, s * 0.012), fluff = f.fluff, lookX = f.lookX, lookY = f.lookY; bool glad = f.mood == "glad", squint = f.mood == "squint", sad = f.mood == "sad";
            if (pet.e == "🦁") for (int i = 0; i < 15; i++) { double a = i * TAU / 15 + Math.sin(t * 1.5) * 0.02; soft(x + Math.cos(a) * s * 1.02, y + Math.sin(a) * s * 0.98, s * (0.31 + fluff * 0.05), s * (0.31 + fluff * 0.05), i % 2 == 0 ? "#d98632" : "#c9792b", lw * 0.8); }
            // dry fur stands up: little tufts grow around the head while the child blow-dries
            else if (fluff > 0.03) for (int i = 0; i < 20; i++) { double a = i * TAU / 20; soft(x + Math.cos(a) * s * (0.86 + 0.16 * fluff), y + Math.sin(a) * s * (0.81 + 0.16 * fluff), s * 0.17, s * 0.17, pet.c, lw * 0.8); }
            foreach (var sd in new[] { -1, 1 }) if (pet.ears != "flop") ear(pet, x, y, s, sd, lw, f);
            soft(x, y, s, s * 0.95, pet.c, lw);
            flat(x - s * 0.42, y - s * 0.62, s * 0.2, s * 0.09, "rgba(255,255,255,.45)", -0.55);
            foreach (var sd in new[] { -1, 1 }) if (pet.ears == "flop") ear(pet, x, y, s, sd, lw, f);
            // markings
            if (pet.e == "🐶") flat(x + s * 0.4, y - s * 0.22, s * 0.3, s * 0.3, "#d49a5c", 0.3);
            if (pet.e == "🐼") foreach (var sd in new[] { -1, 1 }) flat(x + sd * s * 0.4, y - s * 0.15, s * 0.27, s * 0.33, "#3a3645", sd * 0.5);
            if (pet.e == "🐱") { ctx.strokeStyle = "#dd7a26"; ctx.lineWidth = s * 0.075; ctx.lineCap = "round"; for (int i = -1; i <= 1; i++) { ctx.beginPath(); ctx.moveTo(x + i * s * 0.17, y - s * 0.84 + Math.abs(i) * s * 0.03); ctx.lineTo(x + i * s * 0.14, y - s * 0.6); ctx.stroke(); } }
            // muzzle and nose
            if (pet.e == "🐷") { soft(x, y + s * 0.24, s * 0.34, s * 0.24, "#ff94b0", lw * 0.8); foreach (var sd in new[] { -1, 1 }) flat(x + sd * s * 0.12, y + s * 0.24, s * 0.055, s * 0.085, "#c4496d"); }
            else if (pet.e != "🐘")
            {
                flat(x, y + s * 0.38, s * 0.45, s * 0.32, pet.light); flat(x, y + s * 0.2, s * 0.15, s * 0.105, pet.e == "🐱" || pet.e == "🐰" ? "#ff7e9a" : "#33293f"); flat(x - s * 0.04, y + s * 0.165, s * 0.05, s * 0.028, "rgba(255,255,255,.8)");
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
                    flat(ex + lx, ey + ly, s * 0.16, s * 0.205, "#2a1a3a"); flat(ex + lx, ey + ly + s * 0.1, s * 0.1, s * 0.07, "rgba(150,110,220,.55)"); flat(ex + lx + s * 0.05, ey + ly - s * 0.075, s * 0.07, s * 0.077, "#ffffff"); flat(ex + lx - s * 0.06, ey + ly + s * 0.07, s * 0.028, s * 0.03, "#ffffff");
                }
                if (sad && !blink)
                {
                    // heavy lids and worried brows
                    string lid = pet.e == "🐼" ? "#3a3645" : shade(pet.c, -0.1); ctx.save(); ctx.beginPath(); ctx.ellipse(ex + lx, ey + ly, s * 0.155, s * 0.175, 0, 0, TAU); ctx.clip(); ctx.fillStyle = lid; ctx.translate(ex, ey - s * 0.03); ctx.rotate(sd * 0.3); ctx.fillRect(-s * 0.3, -s * 0.3, s * 0.6, s * 0.27); ctx.restore();
                    ctx.beginPath(); ctx.moveTo(ex - sd * s * 0.13, ey - s * 0.31); ctx.lineTo(ex + sd * s * 0.12, ey - s * 0.22); ctx.lineWidth = s * 0.05; ctx.strokeStyle = shade(pet.e == "🐼" ? "#8a8496" : pet.c, -0.6); ctx.stroke();
                }
                flat(x + sd * s * 0.64, y + s * 0.17, s * (sad ? 0.17 : 0.13), s * (sad ? 0.115 : 0.085), sad ? "rgba(255,70,80,.5)" : "rgba(255,120,150,.42)");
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
                ctx.lineCap = "round"; trunk(); ctx.lineWidth = s * 0.3 + lw * 2; ctx.strokeStyle = shade(pet.c, -0.42); ctx.stroke(); trunk(); ctx.lineWidth = s * 0.3; ctx.strokeStyle = shade(pet.c, 0.08); ctx.stroke();
                flat(x, y + s * 0.1, s * 0.2, s * 0.17, shade(pet.c, 0.08));
                ctx.lineWidth = Math.max(1.5, s * 0.025); ctx.strokeStyle = shade(pet.c, -0.25); for (int i = 0; i < 3; i++) { ctx.beginPath(); ctx.moveTo(x - s * 0.09, y + s * (0.3 + i * 0.12)); ctx.quadraticCurveTo(x + s * 0.02, y + s * (0.34 + i * 0.12), x + s * 0.12, y + s * (0.29 + i * 0.12)); ctx.stroke(); }
            }
            if (f.bow)
            {
                // clean and dressed up: a bow by the ear
                double bx = x + s * 0.5, by = y - s * 0.86, b = s * 0.27 * (1 + Math.sin(t * 5) * 0.04); ctx.save(); ctx.translate(bx, by); ctx.rotate(0.35);
                foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(sd * b * 0.7, -b * 1.05, sd * b * 1.25, -b * 0.55); ctx.quadraticCurveTo(sd * b * 1.4, b * 0.2, sd * b * 1.15, b * 0.6); ctx.quadraticCurveTo(sd * b * 0.6, b * 0.7, 0, 0); ctx.closePath(); ctx.fillStyle = pet.bow; ctx.fill(); ctx.lineWidth = lw * 0.8; ctx.strokeStyle = shade(pet.bow, -0.4); ctx.stroke(); flat(sd * b * 0.75, -b * 0.3, b * 0.22, b * 0.1, "rgba(255,255,255,.5)", sd * -0.4); }
                soft(0, 0, b * 0.3, b * 0.33, pet.bow, lw * 0.8); ctx.restore();
            }
        }
    }
}
