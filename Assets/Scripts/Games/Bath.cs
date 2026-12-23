using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;

namespace Bublinky
{
    /// <summary>Koupání: a muddy animal in a bathtub, a different one each time. Soap, rinse, blow-dry until it is fluffy; it giggles
    /// while the child scrubs and follows the finger with its eyes. Soap bubbles, the duck, the boat and the water tap are toys.</summary>
    public sealed class Bath : Game
    {
        const double TAU = Math.PI * 2;
        /// <summary>One kind of animal. g = grammatical gender for the sentence about it; ears: flop, tri, round, long, big.</summary>
        sealed class Pet { public string e, n, g, c, ear, light, ears, bow; }
        static readonly Pet[] PETS = {
            new Pet { e = "🐶", n = "Pejsek", g = "m", c = "#f0c383", ear = "#b57b48", light = "#fff3e0", ears = "flop", bow = "#3d8bff" },
            new Pet { e = "🐱", n = "Kočička", g = "f", c = "#ffb05e", ear = "#f39640", light = "#fff1dd", ears = "tri", bow = "#ff5a8c" },
            new Pet { e = "🐷", n = "Prasátko", g = "n", c = "#ffb6ca", ear = "#ff9ab5", light = "#ffdce6", ears = "tri", bow = "#a066ff" },
            new Pet { e = "🐻", n = "Medvěd", g = "m", c = "#b98154", ear = "#b98154", light = "#efd3ae", ears = "round", bow = "#3cc46e" },
            new Pet { e = "🐼", n = "Panda", g = "f", c = "#fbfaf7", ear = "#3a3645", light = "#ffffff", ears = "round", bow = "#ff5a4e" },
            new Pet { e = "🐰", n = "Králíček", g = "m", c = "#efe9f2", ear = "#efe9f2", light = "#ffffff", ears = "long", bow = "#ff7eb6" },
            new Pet { e = "🐘", n = "Slon", g = "m", c = "#a9bbd2", ear = "#9aaec9", light = "#d5e0ee", ears = "big", bow = "#ffc21a" },
            new Pet { e = "🦁", n = "Lev", g = "m", c = "#ffc766", ear = "#f2ab45", light = "#fff0d2", ears = "round", bow = "#3d8bff" },
        };
        static readonly string[] TOOLS = { "🧼", "🚿", "🌬️" }; static readonly double[] NEED = { 0.7, 0.8, 0.7 };

        sealed class Ptr { public double x, y; public int id; public bool idle; } // idle: the touch began on a toy and has not moved yet
        Pet pet; int step; LayerRef dirt, foam, wet; Cover cov; Ptr ptr; Path2D path; double Dx, Dy, Ds, tubTop;
        double shake, happy, lastSnd, rubbing, idle, pop, bubT, tap, duckHop, duckSay, boat, lookX, lookY, fluff; bool leaving, splashed;
        readonly List<Wash.Bub> bubs = new List<Wash.Bub>();

        // ---------- set-up ----------
        void geom() { double avail = H - TOP - 115 * U - SAFE_B, s = Math.min(W * 0.23, avail / 4.25, 135 * U), y = TOP + 30 + s * 1.1 + Math.max(0, (avail - s * 4.25) / 2); Dx = W / 2; Dy = y; Ds = s; tubTop = y + s * 1.2; }
        void setup(bool newPet)
        {
            if (newPet || pet == null) { var old = pet; pet = pick(PETS.Where(q => q != old).ToList()); pop = 0; splashed = leaving = false; }
            geom();
            double x = Dx, y = Dy, s = Ds; var p = new Path2D();
            p.ellipse(x, y, s, s * 0.95, 0, 0, TAU); p.ellipse(x, y + s * 1.25, s * 1.25, s * 0.95, 0, 0, TAU);
            if (pet.e == "🦁") p.arc(x, y, s * 1.32, 0, TAU);
            foreach (var sd in new[] { -1, 1 })
                switch (pet.ears)
                {
                    case "flop": p.ellipse(x + sd * s * 0.95, y + s * 0.15, s * 0.3, s * 0.62, sd * -0.35, 0, TAU); break;
                    case "round": p.ellipse(x + sd * s * 0.74, y - s * 0.72, s * 0.34, s * 0.34, 0, 0, TAU); break;
                    case "big": p.ellipse(x + sd * s * 1.12, y - s * 0.02, s * 0.6, s * 0.74, sd * 0.15, 0, TAU); break;
                }
            path = p;
            dirt = makeLayer(dirt); foam = makeLayer(foam); wet = makeLayer(wet);
            var d = dirt.x; d.save(); d.clip(p);
            d.fillStyle = "rgba(140,104,66,.25)"; d.fillRect(x - s * 2, y - s * 2, s * 4, s * 4);
            const int n = 17;
            for (int i = 0; i < n; i++)
            {
                // spread evenly over the head and chest, but keep the eyes and the nose free so the face stays friendly
                double a = i * 2.4 + 0.5, r = Math.sqrt((i + 0.5) / n) * 1.12, u = Math.cos(a) * r, v = Math.sin(a) * r * 1.05 + 0.06;
                if (Math.hypot(Math.abs(u) - 0.36, v + 0.2) < 0.27 || Math.hypot(u, v - 0.3) < 0.26) continue;
                Wash.splat(d, x + u * s, y + v * s, s * rand(0.09, 0.17), pick(new[] { "#7a5230", "#8c603a", "#684628" }));
            }
            d.restore();
            step = 0; newCover(); shake = happy = fluff = 0;
        }
        void newCover() { idle = 0; cov = makeCover(Dx - Ds * 1.3, Dy - Ds, Ds * 2.6, tubTop - (Dy - Ds), (x, y) => y < tubTop && pctx.isPointInPath(path, x, y), 12); }
        void intro()
        {
            string verb = pet.g == "f" ? "válela" : pet.g == "n" ? "válelo" : "válel";
            say(pet.n + " se " + verb + " v blátě! " + (pet.g == "f" ? "Umyjeme ji mýdlem." : "Umyjeme ho mýdlem."), true);
        }
        void voice() { animalSound(ANIMALS.FirstOrDefault(a => a.e == pet.e) ?? ANIMALS.First(a => a.e == "🐻")); }

        // ---------- scrubbing ----------
        double brushR => Ds * 0.22;
        bool onPet(double x, double y) => y < tubTop && pctx.isPointInPath(path, x, y);
        void stroke(List<(double x, double y)> pts)
        {
            double R = brushR; int at = step;
            if (step == 0) { var f = foam.x; f.save(); f.clip(path); foreach (var p in pts) if (onPet(p.x, p.y)) Wash.lather(f, p.x, p.y, R); f.restore(); }
            else if (step == 1)
            {
                Wash.erase(foam.x, pts, R * 1.3); Wash.erase(dirt.x, pts, R * 1.3);
                var w = wet.x; w.save(); w.clip(path); w.fillStyle = "rgb(94,160,220)"; Wash.dabs(w, pts, R * 1.2); w.restore();
            }
            else Wash.erase(wet.x, pts, R * 1.4);
            foreach (var p in pts) if (step == at) rub(p.x, p.y);
        }
        void rub(double x, double y)
        {
            double R = brushR, n = now(); idle = 0;
            if (step == 0)
            {
                if (!onPet(x, y)) return;
                cov.mark(x, y, R * 1.4); rubbing = 0.4;
                if (n - lastSnd > 120) { lastSnd = n; if (Math.random() < 0.35) { tone(1100, 0.07, "sine", 0.08, 1400); tone(1200, 0.07, "sine", 0.08, 1500, 0.1); } else tone(rand(300, 480), 0.08, "sine", 0.07, rand(650, 900)); }
                if (Math.random() < 0.07 && bubs.Count < 10) bubs.Add(new Wash.Bub { x = x, y = y, r = rand(9, 22), vy = rand(28, 60), seed = rand(0, 9) });
            }
            else if (step == 1)
            {
                cov.mark(x, y, R * 1.4); rubbing = 0.4;
                for (int i = 0; i < 2; i++) particles.Add(new Particle { x = x + rand(-R * 0.6, R * 0.6), y = y + rand(-R * 0.3, R * 0.3), vx = rand(-90, 90), vy = rand(-50, 120), g = 600, life = 0.6, size = rand(4, 7), color = pick(new[] { "#5ec8f2", "#a8e4fb" }) });
                if (n - lastSnd > 110) { lastSnd = n; noise(0.18, 0.08, 2600); }
            }
            else
            {
                cov.mark(x, y, R * 1.5); rubbing = 0.4;
                if (Math.random() < 0.3) particles.Add(new Particle { x = x + rand(-R, R), y = y + rand(-R, R), vx = rand(-150, -60), vy = rand(-60, 20), g = -20, life = 0.7, size = rand(4, 8), color = pick(new[] { "#ffffff", pet.light }) });
                if (n - lastSnd > 140) { lastSnd = n; noise(0.2, 0.05, 1200); }
            }
            if (cov.ratio() >= NEED[step]) nextStep();
        }
        void droplets(int n) { for (int i = 0; i < n; i++) particles.Add(new Particle { x = Dx + rand(-Ds, Ds), y = Dy + rand(-Ds * 0.5, Ds), vx = rand(-280, 280), vy = rand(-280, -60), g = 500, life = 1, size = rand(4, 8), color = pick(new[] { "#5ec8f2", "#a8e4fb" }) }); }
        void nextStep()
        {
            buzz(25); chime();
            if (step == 0)
            {
                step = 1; newCover(); happy = 1;
                // a foam hat and a foam beard, for the child to wash off
                for (int i = 0; i < 11; i++) { double u = (i - 5) / 5.0; Wash.lather(foam.x, Dx + u * Ds * 0.5, Dy - Ds * (0.98 + 0.34 * (1 - u * u)), Ds * 0.24); Wash.lather(foam.x, Dx + u * Ds * 0.42, Dy + Ds * (0.8 + 0.2 * (1 - u * u)), Ds * 0.18); }
                say("Samá pěna! Teď ji spláchneme sprchou.", true);
            }
            else if (step == 1)
            {
                foam.x.clearRect(0, 0, W, H); dirt.x.clearRect(0, 0, W, H); step = 2; newCover();
                shake = 1; happy = 1; droplets(26); noise(0.5, 0.08, 1600); // shakes itself like a wet dog
                say("A teď vysušíme kožíšek fénem.", true);
            }
            else
            {
                wet.x.clearRect(0, 0, W, H); step = 3; ptr = null; shake = 0.5; happy = 9; fluff = 1;
                voice(); fanfare();
                setTimeout(() => { if (current == this) say("Děkuju za koupel!", true); }, 500);
                for (int i = 0; i < 7; i++) particles.Add(new Particle { emoji = "❤️", x = Dx + rand(-Ds, Ds), y = Dy, vx = rand(-40, 40), vy = -rand(80, 150), g = 0, life = 1.8, size = rand(24, 36) });
                confetti(3); reward();
                // the new sticker covers the screen for about four seconds; leave time to look at the clean animal after it
                setTimeout(() => { if (current == this && step == 3) { voice(); shake = 0.4; } }, 4500);
                setTimeout(() => { if (current == this && step == 3) { leaving = true; noise(0.5, 0.07, 900); } }, 6400);
            }
        }

        // ---------- toys ----------
        double TubW => Ds * 3.8;
        (double x, double y) duckAt() => (Dx - TubW * 0.4, tubTop - Ds * 0.06 + Math.sin(t * 2) * 2);
        (double x, double y) boatAt() => (Dx + TubW * 0.36 + Math.sin(boat * 7) * boat * Ds * 0.25, tubTop - Ds * 0.08 + Math.sin(t * 2 + 2) * 2);
        (double x, double y) tapAt() => (Dx + TubW * 0.5 + Ds * 0.02, tubTop - Ds * 0.62);
        bool toys(double x, double y)
        {
            var b = bubs.FirstOrDefault(q => Math.hypot(q.x - x, q.y - y) < q.r + 14);
            if (b != null) { bubs.Remove(b); popSound(520 + 5000 / b.r); burst(b.x, b.y, "#bfe6ff", 8, 130); return false; } // the same touch may go on washing
            var k = duckAt(); if (Math.hypot(x - k.x, y - (k.y - Ds * 0.2)) < Ds * 0.32) { duckHop = 1; duckSay = 1.4; tone(620, 0.09, "square", 0.05, 980); tone(980, 0.12, "square", 0.05, 640, 0.1); return true; }
            k = boatAt(); if (Math.hypot(x - k.x, y - (k.y - Ds * 0.2)) < Ds * 0.32) { boat = 1; tone(220, 0.35, "sawtooth", 0.05); tone(277, 0.35, "sawtooth", 0.04); return true; }
            k = tapAt(); if (Math.hypot(x - k.x, y - k.y) < Ds * 0.38) { tap = 1.6; noise(0.9, 0.08, 1800); noise(0.9, 0.06, 2200, 0.6); return true; }
            return false;
        }

        // ---------- loop ----------
        public override void enter(bool demo) { bubs.Clear(); ptr = null; tap = duckSay = boat = 0; setup(true); setTimeout(() => { if (current == this) intro(); }, 700); }
        public override void resize() { if (path != null) setup(false); }
        public override void update(double dt)
        {
            shake = Math.max(0, shake - dt); happy = Math.max(0, happy - dt); rubbing = Math.max(0, rubbing - dt); tap = Math.max(0, tap - dt); boat = Math.max(0, boat - dt * 0.7); duckHop = Math.max(0, duckHop - dt * 1.8); duckSay = Math.max(0, duckSay - dt);
            idle = ptr == null && step < 3 && pop >= 1 ? idle + dt : 0;
            pop = Math.max(0, Math.min(1, pop + (leaving ? -dt * 2.2 : dt * 1.5)));
            if (!splashed && !leaving && pop > 0.35) { splashed = true; noise(0.4, 0.09, 1500); for (int i = 0; i < 22; i++) particles.Add(new Particle { x = Dx + rand(-1.4, 1.4) * Ds, y = tubTop, vx = rand(-160, 160), vy = rand(-330, -120), g = 620, life = 1, size = rand(5, 10), color = pick(new[] { "#7fd4f7", "#c4ecfd", "#ffffff" }) }); }
            if (leaving && pop <= 0) { setup(true); intro(); }
            if (step == 2) fluff += (Math.min(1, cov.ratio() / NEED[2]) - fluff) * Math.min(1, dt * 5);
            double tx = 0, ty = 0; if (ptr != null) { tx = Math.max(-1, Math.min(1, (ptr.x - Dx) / (Ds * 1.6))); ty = Math.max(-1, Math.min(1, (ptr.y - Dy) / (Ds * 1.6))); }
            lookX += (tx - lookX) * Math.min(1, dt * 7); lookY += (ty - lookY) * Math.min(1, dt * 7);
            bubT -= dt; if (bubT <= 0 && bubs.Count < 5) { bubT = rand(1, 2.2); bubs.Add(new Wash.Bub { x = Dx + rand(-1.5, 1.5) * Ds, y = tubTop, r = rand(7, 17), vy = rand(25, 50), seed = rand(0, 9) }); }
            for (int i = bubs.Count - 1; i >= 0; i--) { var b = bubs[i]; b.y -= b.vy * dt; b.x += Math.sin(t * 2 + b.seed) * 16 * dt; if (b.y < -30) bubs.RemoveAt(i); }
            // the elephant showers itself for joy
            if (step == 3 && pet.e == "🐘" && !leaving && Math.random() < dt * 40) particles.Add(new Particle { x = Dx + Ds * 0.62, y = Dy - Ds * 0.42, vx = rand(-90, 60), vy = rand(-300, -190), g = 520, life = 1, size = rand(4, 8), color = "#7fd4f7" });
        }

        // ---------- drawing ----------
        /// <summary>A softly shaded ellipse with an outline in a darker shade of its own colour.</summary>
        static void soft(double x, double y, double rx, double ry, string c, double lw, double rot = 0)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.beginPath(); ctx.ellipse(0, 0, rx, ry, 0, 0, TAU);
            double m = Math.max(rx, ry); var g = ctx.createRadialGradient(-rx * 0.25, -ry * 0.35, m * 0.1, 0, 0, m * 1.05); g.addColorStop(0, shade(c, 0.28)); g.addColorStop(0.55, c); g.addColorStop(1, shade(c, -0.13));
            ctx.fillStyle = g; ctx.fill(); if (lw > 0) { ctx.lineWidth = lw; ctx.strokeStyle = shade(c, -0.42); ctx.stroke(); }
            ctx.restore();
        }
        static void flat(double x, double y, double rx, double ry, string c, double rot = 0) { ctx.beginPath(); ctx.ellipse(x, y, rx, ry, rot, 0, TAU); ctx.fillStyle = c; ctx.fill(); }

        void ear(int sd, double lw)
        {
            double x = Dx, y = Dy, s = Ds, wind = step == 2 && rubbing > 0 ? 1 : 0, fl = wind * Math.sin(t * 22 + sd) * 0.12 + shake * Math.sin(t * 40 + sd) * 0.35;
            ctx.save();
            switch (pet.ears)
            {
                case "flop": ctx.translate(x + sd * s * 0.86, y - s * 0.35); ctx.rotate(sd * (-0.32 - wind * 0.9) + fl); soft(0, s * 0.5, s * 0.3, s * 0.62, pet.ear, lw); break;
                case "round": ctx.translate(x + sd * s * 0.74, y - s * 0.72); ctx.rotate(fl); soft(0, 0, s * 0.34, s * 0.34, pet.ear, lw); flat(0, s * 0.03, s * 0.18, s * 0.18, pet.e == "🐼" ? "#5b5569" : pet.light); break;
                case "long":
                    ctx.translate(x + sd * s * 0.36, y - s * 0.8); ctx.rotate(sd * (sd > 0 ? 0.75 : 0.22) + fl); soft(0, -s * 0.32, s * 0.2, s * 0.5, pet.ear, lw); flat(0, -s * 0.3, s * 0.1, s * 0.34, "#ffb9cd"); break;
                case "big": ctx.translate(x + sd * s * 0.75, y - s * 0.05); ctx.rotate(sd * (0.12 + Math.sin(t * 2.4) * 0.07 + (happy > 0 ? Math.sin(t * 12) * 0.14 : 0)) + fl); soft(sd * s * 0.37, 0, s * 0.6, s * 0.74, pet.ear, lw); flat(sd * s * 0.4, s * 0.04, s * 0.4, s * 0.52, "#f2c3d3"); break;
                case "tri":
                    double w = pet.e == "🐷" ? 0.3 : 0.34;
                    ctx.translate(x + sd * s * 0.6, y - s * 0.68); ctx.rotate(sd * (pet.e == "🐷" ? 0.5 : 0.32) + fl); ctx.lineJoin = "round";
                    ctx.beginPath(); ctx.moveTo(-s * w, s * 0.22); ctx.quadraticCurveTo(-s * 0.1, -s * 0.36, 0, -s * 0.46); ctx.quadraticCurveTo(s * 0.1, -s * 0.36, s * w, s * 0.22); ctx.closePath(); ctx.fillStyle = pet.ear; ctx.fill(); ctx.lineWidth = lw; ctx.strokeStyle = shade(pet.ear, -0.42); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(-s * w * 0.5, s * 0.16); ctx.lineTo(0, -s * 0.26); ctx.lineTo(s * w * 0.5, s * 0.16); ctx.closePath(); ctx.fillStyle = "#ffc3d2"; ctx.fill(); break;
            }
            ctx.restore();
        }

        void drawPet()
        {
            double x = Dx, y = Dy, s = Ds, lw = Math.max(2.5, s * 0.045); bool glad = rubbing > 0 && step != 1 || happy > 0, squint = step == 1 && rubbing > 0;
            ctx.save(); ctx.translate(x, y + s); ctx.rotate(shake > 0 ? Math.sin(t * 40) * Math.min(1, shake) * 0.12 : rubbing > 0 ? Math.sin(t * 9) * 0.02 : 0); ctx.translate(-x, -y - s);
            // tail behind the back
            if (pet.e != "🐼" && pet.e != "🐻")
            {
                double wag = Math.sin(t * (glad ? 16 : 4)) * 0.4; ctx.save(); ctx.translate(x + s * 1.12, y + s * 1.2); ctx.rotate(0.75 + wag);
                if (pet.e == "🐰") soft(-s * 0.05, -s * 0.12, s * 0.22, s * 0.2, pet.light, lw); else { double k = pet.e == "🐷" || pet.e == "🐘" ? 0.075 : 0.14; soft(0, -s * 0.42, s * k, s * 0.46, pet.c, lw); if (pet.e == "🦁") soft(0, -s * 0.9, s * 0.17, s * 0.2, "#c9792b", lw); }
                ctx.restore();
            }
            soft(x, y + s * 1.25, s * 1.2, s * 0.95, pet.c, lw); flat(x, y + s * 1.4, s * 0.68, s * 0.62, pet.light);
            if (pet.e == "🦁") for (int i = 0; i < 15; i++) { double a = i * TAU / 15 + Math.sin(t * 1.5) * 0.02; soft(x + Math.cos(a) * s * 1.02, y + Math.sin(a) * s * 0.98, s * (0.31 + fluff * 0.05), s * (0.31 + fluff * 0.05), i % 2 == 0 ? "#d98632" : "#c9792b", lw * 0.8); }
            // dry fur stands up: little tufts grow around the head while the child blow-dries
            else if (fluff > 0.03) for (int i = 0; i < 20; i++) { double a = i * TAU / 20; soft(x + Math.cos(a) * s * (0.86 + 0.16 * fluff), y + Math.sin(a) * s * (0.81 + 0.16 * fluff), s * 0.17, s * 0.17, pet.c, lw * 0.8); }
            foreach (var sd in new[] { -1, 1 }) if (pet.ears != "flop") ear(sd, lw);
            soft(x, y, s, s * 0.95, pet.c, lw);
            flat(x - s * 0.42, y - s * 0.62, s * 0.2, s * 0.09, "rgba(255,255,255,.45)", -0.55);
            foreach (var sd in new[] { -1, 1 }) if (pet.ears == "flop") ear(sd, lw);
            // markings
            if (pet.e == "🐶") flat(x + s * 0.4, y - s * 0.22, s * 0.3, s * 0.3, "#d49a5c", 0.3);
            if (pet.e == "🐼") foreach (var sd in new[] { -1, 1 }) flat(x + sd * s * 0.38, y - s * 0.16, s * 0.24, s * 0.3, "#3a3645", sd * 0.5);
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
                    if (pet.e == "🐼") flat(ex, ey, s * 0.145, s * 0.165, "#ffffff");
                    flat(ex + lx, ey + ly, s * 0.115, s * 0.14, INK); flat(ex + lx + s * 0.035, ey + ly - s * 0.05, s * 0.045, s * 0.045, "#ffffff"); flat(ex + lx - s * 0.035, ey + ly + s * 0.055, s * 0.02, s * 0.02, "#ffffff");
                }
                flat(x + sd * s * 0.64, y + s * 0.17, s * 0.13, s * 0.085, "rgba(255,120,150,.42)");
            }
            // mouth
            double my = y + s * (pet.e == "🐷" ? 0.56 : pet.e == "🐘" ? 0.42 : 0.42), mx = pet.e == "🐘" ? x - s * 0.3 : x; ctx.strokeStyle = shade(pet.e == "🐼" ? "#8a8496" : pet.c, -0.62); ctx.lineWidth = s * 0.045; ctx.lineJoin = "round";
            if (glad)
            {
                ctx.beginPath(); ctx.moveTo(mx - s * 0.19, my); ctx.quadraticCurveTo(mx, my + s * 0.42, mx + s * 0.19, my); ctx.quadraticCurveTo(mx, my + s * 0.07, mx - s * 0.19, my); ctx.closePath(); ctx.fillStyle = "#8d2640"; ctx.fill(); ctx.stroke();
                flat(mx, my + s * 0.145, s * 0.085, s * 0.05, "#ff7e9a");
            }
            else if (pet.e == "🐷" || pet.e == "🐘") { ctx.beginPath(); ctx.arc(mx, my - s * 0.05, s * 0.13, 0.15 * Math.PI, 0.85 * Math.PI); ctx.stroke(); }
            else { ctx.beginPath(); ctx.moveTo(x - s * 0.18, my + s * 0.02); ctx.quadraticCurveTo(x - s * 0.08, my + s * 0.13, x, my); ctx.quadraticCurveTo(x + s * 0.08, my + s * 0.13, x + s * 0.18, my + s * 0.02); ctx.moveTo(x, my); ctx.lineTo(x, y + s * 0.3); ctx.stroke(); }
            if (pet.e == "🐱") { ctx.lineWidth = Math.max(1.5, s * 0.025); ctx.strokeStyle = "#8a4d1c"; foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 2; i++) { ctx.beginPath(); ctx.moveTo(x + sd * s * 0.42, y + s * (0.32 + i * 0.13)); ctx.lineTo(x + sd * s * 0.98, y + s * (0.24 + i * 0.2)); ctx.stroke(); } }
            if (pet.e == "🐘")
            {
                // the trunk hangs down, and goes up when the elephant is happy at the end
                double up = step == 3 ? 1 : 0, sw = Math.sin(t * 2) * s * 0.04;
                void trunk() { ctx.beginPath(); ctx.moveTo(x, y + s * 0.12); if (up > 0) ctx.bezierCurveTo(x + s * 0.05, y + s * 0.75, x + s * 0.75, y + s * 0.55, x + s * 0.62, y - s * 0.3); else ctx.bezierCurveTo(x, y + s * 0.6, x + s * 0.02 + sw, y + s * 0.98, x + s * 0.34 + sw, y + s * 0.9); }
                ctx.lineCap = "round"; trunk(); ctx.lineWidth = s * 0.3 + lw * 2; ctx.strokeStyle = shade(pet.c, -0.42); ctx.stroke(); trunk(); ctx.lineWidth = s * 0.3; ctx.strokeStyle = shade(pet.c, 0.08); ctx.stroke();
                flat(x, y + s * 0.1, s * 0.2, s * 0.17, shade(pet.c, 0.08));
                ctx.lineWidth = Math.max(1.5, s * 0.025); ctx.strokeStyle = shade(pet.c, -0.25); for (int i = 0; i < 3; i++) { ctx.beginPath(); ctx.moveTo(x - s * 0.09, y + s * (0.3 + i * 0.12)); ctx.quadraticCurveTo(x + s * 0.02, y + s * (0.34 + i * 0.12), x + s * 0.12, y + s * (0.29 + i * 0.12)); ctx.stroke(); }
            }
            if (step == 3)
            {
                // clean and dressed up: a bow by the ear
                double bx = x + s * 0.5, by = y - s * 0.86, b = s * 0.27 * (1 + Math.sin(t * 5) * 0.04); ctx.save(); ctx.translate(bx, by); ctx.rotate(0.35);
                foreach (var sd in new[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(0, 0); ctx.quadraticCurveTo(sd * b * 0.7, -b * 1.05, sd * b * 1.25, -b * 0.55); ctx.quadraticCurveTo(sd * b * 1.4, b * 0.2, sd * b * 1.15, b * 0.6); ctx.quadraticCurveTo(sd * b * 0.6, b * 0.7, 0, 0); ctx.closePath(); ctx.fillStyle = pet.bow; ctx.fill(); ctx.lineWidth = lw * 0.8; ctx.strokeStyle = shade(pet.bow, -0.4); ctx.stroke(); flat(sd * b * 0.75, -b * 0.3, b * 0.22, b * 0.1, "rgba(255,255,255,.5)", sd * -0.4); }
                soft(0, 0, b * 0.3, b * 0.33, pet.bow, lw * 0.8); ctx.restore();
            }
            ctx.restore();
        }

        void backdrop()
        {
            double floor = tubTop + Ds * 1.5; var g = ctx.createLinearGradient(0, 0, 0, floor); g.addColorStop(0, "#e2f7f3"); g.addColorStop(1, "#b9e6e6"); ctx.fillStyle = g; ctx.fillRect(0, 0, W, floor);
            double ts = Math.max(36, Ds * 0.5); int row = 0;
            for (double y = floor - ts; y > -ts; y -= ts, row++)
                for (double x = 0; x < W; x += ts)
                {
                    int h = (int)(x * 5 + row * 97) % 13; bool band = row == 3;
                    ctx.fillStyle = band ? ((int)(x / ts) % 2 == 0 ? "#ffb3cb" : "#ffffff") : h == 4 ? "rgba(255,255,255,.65)" : h == 9 ? "rgba(120,205,215,.35)" : "rgba(255,255,255,.36)";
                    rrect(ctx, x + 1.5, y + 1.5, ts - 3, ts - 3, 7); ctx.fill(); ctx.fillStyle = "rgba(255,255,255,.45)"; rrect(ctx, x + 6, y + 5, ts * 0.38, 3, 1.5); ctx.fill();
                }
            // round window with the sky
            double wr = Math.min(Ds * 0.62, W * 0.12), wx = Math.min(W - wr - 14, Dx + Ds * 2.7), wy = Math.max(TOP + wr + 6, Dy - Ds * 0.2);
            flat(wx, wy + 5, wr * 1.16, wr * 1.16, "rgba(43,35,64,.13)"); flat(wx, wy, wr * 1.16, wr * 1.16, "#ffffff");
            ctx.save(); ctx.beginPath(); ctx.arc(wx, wy, wr, 0, TAU); ctx.clip(); var sg = ctx.createLinearGradient(0, wy - wr, 0, wy + wr); sg.addColorStop(0, "#7cc9ff"); sg.addColorStop(1, "#d9f1ff"); ctx.fillStyle = sg; ctx.fillRect(wx - wr, wy - wr, wr * 2, wr * 2);
            flat(wx + wr * 0.4, wy - wr * 0.4, wr * 0.26, wr * 0.26, "#ffd84d"); foreach (var (u, r) in new[] { (-0.5, 0.24), (-0.2, 0.32), (0.12, 0.22) }) flat(wx + u * wr, wy + wr * 0.18, r * wr, r * wr, "#ffffff"); flat(wx, wy + wr * 1.15, wr * 1.1, wr * 0.55, "#8ed47d"); ctx.restore();
            ctx.strokeStyle = "#ffffff"; ctx.lineWidth = wr * 0.09; ctx.beginPath(); ctx.moveTo(wx - wr, wy); ctx.lineTo(wx + wr, wy); ctx.moveTo(wx, wy - wr); ctx.lineTo(wx, wy + wr); ctx.stroke();
            // shelf with bottles and a towel under it
            double sw = Math.min(Ds * 1.35, W * 0.24), sx = Math.max(10, Dx - Ds * 3.4), sy = Dy + Ds * 0.35, bh = sw * 0.42;
            if (W > H) for (int i = 0; i < 3; i++)
            {
                double x = sx + sw * (0.1 + i * 0.3), hh = bh * (i == 1 ? 1.15 : 0.9); string c = new[] { "#ff7eb6", "#7c6bff", "#ffc21a" }[i];
                ctx.fillStyle = shade(c, -0.3); rrect(ctx, x + sw * 0.05, sy - hh - bh * 0.22, sw * 0.1, bh * 0.25, 3); ctx.fill(); ctx.fillStyle = c; rrect(ctx, x, sy - hh, sw * 0.2, hh, sw * 0.05); ctx.fill(); ctx.fillStyle = "rgba(255,255,255,.8)"; rrect(ctx, x + sw * 0.03, sy - hh * 0.62, sw * 0.14, hh * 0.32, 4); ctx.fill(); ctx.fillStyle = "rgba(255,255,255,.4)"; ctx.fillRect(x + sw * 0.03, sy - hh * 0.95, sw * 0.03, hh * 0.85);
            }
            if (W > H)
            {
                ctx.fillStyle = "rgba(43,35,64,.13)"; rrect(ctx, sx, sy + 5, sw, sw * 0.08, 5); ctx.fill(); ctx.fillStyle = "#d9a066"; rrect(ctx, sx, sy, sw, sw * 0.08, 5); ctx.fill();
                double tx = sx + sw * 0.22, tw = sw * 0.56, th = sw * 0.62; ctx.fillStyle = "#6fc3e8"; rrect(ctx, tx, sy + sw * 0.13, tw, th, 7); ctx.fill(); ctx.fillStyle = "#ffffff"; ctx.fillRect(tx, sy + sw * 0.13 + th * 0.68, tw, th * 0.07); ctx.fillRect(tx, sy + sw * 0.13 + th * 0.8, tw, th * 0.07); ctx.fillStyle = "rgba(255,255,255,.25)"; ctx.fillRect(tx + tw * 0.12, sy + sw * 0.13, tw * 0.1, th);
            }
            // floor boards and a fluffy mat
            var f = ctx.createLinearGradient(0, floor, 0, H); f.addColorStop(0, "#f3cf9b"); f.addColorStop(1, "#e2b277"); ctx.fillStyle = f; ctx.fillRect(0, floor, W, H - floor); ctx.fillStyle = "#ffffff"; ctx.fillRect(0, floor - 7, W, 9); ctx.fillStyle = "rgba(43,35,64,.12)"; ctx.fillRect(0, floor + 2, W, 3);
            ctx.strokeStyle = "rgba(150,95,45,.25)"; ctx.lineWidth = 2; for (double y = floor + 26; y < H; y += 30) { ctx.beginPath(); ctx.moveTo(0, y); ctx.lineTo(W, y); ctx.stroke(); }
            flat(Dx, floor + Ds * 0.24, Ds * 2.05, Ds * 0.27, "#f28fb0"); flat(Dx, floor + Ds * 0.2, Ds * 2.0, Ds * 0.25, "#ffb9cf"); flat(Dx, floor + Ds * 0.2, Ds * 1.55, Ds * 0.17, "#ffd6e3");
        }
        void drawFaucet()
        {
            var (x, y) = tapAt(); double s = Ds; ctx.lineCap = "round"; ctx.lineJoin = "round";
            void pipe() { ctx.beginPath(); ctx.moveTo(x + s * 0.14, tubTop + s * 0.5); ctx.lineTo(x + s * 0.14, y); ctx.quadraticCurveTo(x + s * 0.12, y - s * 0.2, x - s * 0.1, y - s * 0.2); ctx.quadraticCurveTo(x - s * 0.3, y - s * 0.2, x - s * 0.3, y + s * 0.04); }
            if (tap > 0) { double w = s * 0.11 * Math.min(1, tap * 3) * (1 + 0.1 * Math.sin(t * 40)); ctx.fillStyle = "rgba(120,212,248,.9)"; ctx.fillRect(x - s * 0.3 - w / 2, y + s * 0.04, w, tubTop - y - s * 0.04); ctx.fillStyle = "rgba(255,255,255,.6)"; ctx.fillRect(x - s * 0.3 - w * 0.2, y + s * 0.04, w * 0.2, tubTop - y - s * 0.04); }
            pipe(); ctx.lineWidth = s * 0.19; ctx.strokeStyle = "#a8751a"; ctx.stroke(); pipe(); ctx.lineWidth = s * 0.13; ctx.strokeStyle = "#f5c242"; ctx.stroke(); pipe(); ctx.lineWidth = s * 0.035; ctx.strokeStyle = "rgba(255,255,255,.65)"; ctx.stroke();
            ctx.save(); ctx.translate(x + s * 0.14, y - s * 0.02); ctx.rotate(tap > 0 ? tap * 3 : 0); foreach (var r in new[] { 0.0, Math.PI / 2 }) { ctx.save(); ctx.rotate(r); ctx.fillStyle = "#d6453b"; rrect(ctx, -s * 0.17, -s * 0.045, s * 0.34, s * 0.09, s * 0.045); ctx.fill(); ctx.restore(); }
            flat(0, 0, s * 0.07, s * 0.07, "#ff8a80"); ctx.restore();
        }
        void drawTub()
        {
            double x = Dx, s = Ds, w = TubW, h = s * 1.45;
            foreach (var sd in new[] { -1, 1 }) { soft(x + sd * w * 0.33, tubTop + h + s * 0.05, s * 0.19, s * 0.17, "#f5c242", Math.max(2, s * 0.035)); }
            void shape() { ctx.beginPath(); ctx.moveTo(x - w / 2, tubTop); ctx.lineTo(x + w / 2, tubTop); ctx.bezierCurveTo(x + w * 0.49, tubTop + h * 0.75, x + w * 0.43, tubTop + h, x + w * 0.29, tubTop + h); ctx.lineTo(x - w * 0.29, tubTop + h); ctx.bezierCurveTo(x - w * 0.43, tubTop + h, x - w * 0.49, tubTop + h * 0.75, x - w / 2, tubTop); ctx.closePath(); }
            var g = ctx.createLinearGradient(0, tubTop, 0, tubTop + h); g.addColorStop(0, "#ffffff"); g.addColorStop(0.6, "#f3f9ff"); g.addColorStop(1, "#c9ddf0"); shape(); ctx.fillStyle = g; ctx.fill();
            ctx.save(); shape(); ctx.clip();
            // a wave with fish painted on the front
            ctx.fillStyle = "#8fd6f5"; ctx.beginPath(); ctx.moveTo(x - w, tubTop + h * 2); for (double u = -0.52; u <= 0.53; u += 0.02) ctx.lineTo(x + u * w, tubTop + h * 0.56 + Math.sin(u * 40) * s * 0.055); ctx.lineTo(x + w, tubTop + h * 2); ctx.closePath(); ctx.fill();
            for (int i = 0; i < 4; i++)
            {
                double fx = x + (i - 1.5) * w * 0.2, fy = tubTop + h * (0.76 + (i % 2) * 0.05), r = s * 0.13; string c = new[] { "#ff8a5c", "#ffd23f", "#ff7eb6", "#a88bff" }[i];
                ctx.fillStyle = c; ctx.beginPath(); ctx.ellipse(fx, fy, r, r * 0.68, 0, 0, TAU); ctx.fill(); ctx.beginPath(); ctx.moveTo(fx - r * 0.8, fy); ctx.lineTo(fx - r * 1.5, fy - r * 0.6); ctx.lineTo(fx - r * 1.5, fy + r * 0.6); ctx.closePath(); ctx.fill(); flat(fx + r * 0.45, fy - r * 0.12, r * 0.13, r * 0.13, INK);
            }
            ctx.fillStyle = "rgba(255,255,255,.6)"; rrect(ctx, x - w * 0.45, tubTop + h * 0.2, w * 0.035, h * 0.5, w * 0.017); ctx.fill();
            ctx.restore(); shape(); ctx.lineWidth = Math.max(2.5, s * 0.04); ctx.strokeStyle = "#93acc8"; ctx.stroke();
            ctx.fillStyle = "#93acc8"; rrect(ctx, x - w / 2 - s * 0.12, tubTop - s * 0.07, w + s * 0.24, s * 0.25, s * 0.125); ctx.fill(); ctx.fillStyle = "#ffffff"; rrect(ctx, x - w / 2 - s * 0.09, tubTop - s * 0.045, w + s * 0.18, s * 0.18, s * 0.09); ctx.fill();
        }
        void foamRow(bool front)
        {
            for (int i = 0; i < 17; i++)
            {
                double u = i / 16.0 - 0.5, r = Ds * (0.13 + 0.06 * ((i * 7) % 4) / 3.0), fx = Dx + u * TubW * 0.9, fy = tubTop - Ds * (front ? 0.03 : 0.12) + Math.sin(t * 1.8 + i * 1.3) * 2.5;
                if (front && Math.abs(Math.abs(u * TubW) - Ds * 0.72) < Ds * 0.3) continue; // room for the paws
                flat(fx, fy, r, r, i % 5 == 1 ? "#ffe6f2" : i % 5 == 3 ? "#e2f3ff" : "#ffffff"); ctx.lineWidth = 1.5; ctx.strokeStyle = "rgba(150,185,225,.55)"; ctx.stroke(); flat(fx - r * 0.3, fy - r * 0.35, r * 0.24, r * 0.15, "#ffffff", -0.6);
            }
        }
        void paws()
        {
            double s = Ds, lw = Math.max(2.5, s * 0.045), up = (1 - easeBack(Math.min(1, pop))) * s * 0.9; string c = pet.e == "🐼" ? "#3a3645" : pet.c; if (pop < 0.4) return;
            foreach (var sd in new[] { -1, 1 })
            {
                double px = Dx + sd * s * 0.72, py = tubTop - s * 0.02 - (happy > 0 ? Math.abs(Math.sin(t * 9 + sd)) * s * 0.1 : 0) + Math.max(0, up);
                soft(px, py, s * 0.25, s * 0.19, c, lw); ctx.strokeStyle = shade(c, -0.42); ctx.lineWidth = lw * 0.7; ctx.lineCap = "round"; for (int i = -1; i <= 1; i += 2) { ctx.beginPath(); ctx.moveTo(px + i * s * 0.08, py + s * 0.04); ctx.lineTo(px + i * s * 0.085, py + s * 0.15); ctx.stroke(); }
            }
        }
        void drawBoat()
        {
            var (x, y) = boatAt(); double s = Ds * 0.3; ctx.save(); ctx.translate(x, y); ctx.rotate(Math.sin(t * 2.2) * 0.07 + Math.sin(boat * 14) * boat * 0.2); ctx.lineJoin = "round";
            ctx.fillStyle = "#ffffff"; ctx.fillRect(-s * 0.4, -s * 1.0, s * 0.75, s * 0.5); ctx.fillStyle = "#ffc21a"; ctx.fillRect(-s * 0.05, -s * 1.4, s * 0.26, s * 0.42); ctx.fillStyle = "#ff5a4e"; ctx.fillRect(-s * 0.05, -s * 1.4, s * 0.26, s * 0.13);
            ctx.beginPath(); ctx.moveTo(-s * 0.95, -s * 0.52); ctx.lineTo(s * 0.98, -s * 0.52); ctx.quadraticCurveTo(s * 0.75, 0, s * 0.45, 0); ctx.lineTo(-s * 0.6, 0); ctx.quadraticCurveTo(-s * 0.85, -s * 0.1, -s * 0.95, -s * 0.52); ctx.closePath(); ctx.fillStyle = "#e5483e"; ctx.fill(); ctx.fillStyle = "#ffffff"; ctx.fillRect(-s * 0.88, -s * 0.42, s * 1.76, s * 0.1);
            foreach (var u in new[] { -0.2, 0.12 }) flat(u * s, -s * 0.76, s * 0.1, s * 0.1, "#5ab4e6"); ctx.restore();
        }
        /// <summary>A hair dryer blowing from the upper right towards (x, y); s = 0 size skips the wind.</summary>
        static void dryer(double x, double y, double s, bool wind)
        {
            double hx = wind ? x + s * 0.95 : x, hy = wind ? y - s * 0.55 : y;
            if (wind) for (int i = 0; i < 6; i++) { double p = (t * 2.2 + i * 0.29) % 1, a = (i - 2.5) / 2.5; ctx.strokeStyle = $"rgba(255,255,255,{0.9 * (1 - p)})"; ctx.lineWidth = 3.5; ctx.lineCap = "round"; double qx = hx - s * 0.5 - p * s * 0.75, qy = hy + s * 0.27 + p * s * 0.38 + a * s * (0.1 + p * 0.22); ctx.beginPath(); ctx.moveTo(qx, qy); ctx.quadraticCurveTo(qx - s * 0.12, qy - s * 0.03, qx - s * 0.22, qy + s * 0.1); ctx.stroke(); }
            ctx.save(); ctx.translate(hx, hy); ctx.rotate(-0.45 + (wind ? Math.sin(t * 30) * 0.02 : 0)); ctx.lineJoin = "round";
            ctx.fillStyle = "#c43f7a"; rrect(ctx, -s * 0.04, s * 0.08, s * 0.2, s * 0.5, s * 0.08); ctx.fill();
            ctx.fillStyle = "#6b5f86"; ctx.beginPath(); ctx.moveTo(-s * 0.2, -s * 0.15); ctx.lineTo(-s * 0.55, -s * 0.2); ctx.lineTo(-s * 0.55, s * 0.2); ctx.lineTo(-s * 0.2, s * 0.15); ctx.closePath(); ctx.fill();
            soft(s * 0.06, 0, s * 0.33, s * 0.25, "#ff6fa8", Math.max(1.5, s * 0.03)); flat(s * 0.18, 0, s * 0.11, s * 0.13, "#6b5f86"); flat(-s * 0.06, -s * 0.12, s * 0.1, s * 0.04, "rgba(255,255,255,.7)", -0.2); ctx.restore();
        }
        void tool(double x, double y)
        {
            double s = Math.max(56, Math.min(84, Ds * 0.75));
            if (step == 1) Wash.shower(x, y, s); else if (step == 2) dryer(x, y, s * 1.15, true); else toolCursor(TOOLS[0], x, y, s, Math.sin(t * 20) * 0.15);
        }

        public override void draw()
        {
            cachedLayer("bath", "bath|" + tubTop + "|" + Ds, backdrop);
            drawFaucet(); foamRow(false);
            double off = (1 - (leaving ? pop : easeBack(pop))) * Ds * 2.5;
            ctx.save(); ctx.beginPath(); ctx.rect(0, 0, W, tubTop + Ds * 0.4); ctx.clip(); ctx.translate(0, off);
            drawPet();
            double rx = Math.max(0, Dx - Ds * 1.9), ry = Math.max(0, Dy - Ds * 1.8), rw = Math.min(W - rx, Ds * 3.8), rh = Math.min(H - ry, Ds * 3.3);
            void part(LayerRef L) => ctx.drawImage(L.c, rx * DPR, ry * DPR, rw * DPR, rh * DPR, rx, ry, rw, rh);
            if (step < 2) part(dirt); if (step == 1 || step == 2) { ctx.globalAlpha = 0.25; part(wet); ctx.globalAlpha = 1; } if (step < 2) part(foam);
            // a couple of flies like the mud
            if (step == 0) for (int i = 0; i < 2; i++) { double a = t * (2.1 + i * 0.6) + i * 3, fx = Dx + Math.cos(a) * Ds * (1.35 + 0.15 * Math.sin(t * 3 + i)), fy = Dy - Ds * 0.35 + Math.sin(a * 1.7) * Ds * 0.5, r = Ds * 0.045; flat(fx - r, fy - r, r, r * 0.55, "rgba(255,255,255,.85)", 0.6 + Math.sin(t * 60) * 0.4); flat(fx + r, fy - r, r, r * 0.55, "rgba(255,255,255,.85)", -0.6 - Math.sin(t * 60) * 0.4); flat(fx, fy, r * 1.1, r * 0.8, "#4a4458"); }
            ctx.restore();
            drawTub(); paws(); foamRow(true);
            var dk = duckAt(); Wash.duck(dk.x, dk.y, Ds * 0.42, duckHop, false); if (duckSay > 0) speechBubble("Píp!", dk.x, dk.y - Ds * 0.45, Math.max(14, Ds * 0.15), duckSay * 2);
            drawBoat(); foreach (var b in bubs) Wash.bubble(b.x, b.y, b.r);
            if (step > 2) return;
            drawProgress(cov.ratio() / NEED[step]); drawToolbar(TOOLS, step);
            // the third tool is drawn as the hair dryer the child then holds
            var tp = toolbarPos(TOOLS.Length, 2); double tr = tp.r * (step == 2 ? 0.92 : 0.8); flat(tp.x, tp.y, tr, tr, step == 2 ? "#ffe7a3" : "#eeeaf4"); ctx.globalAlpha = step == 2 ? 1 : 0.45; dryer(tp.x + tr * 0.1, tp.y - tr * 0.1, tr * 1.25, false); ctx.globalAlpha = 1;
            if (pop < 1) return;
            if (ptr != null) { if (!ptr.idle) tool(ptr.x, ptr.y); }
            else if (idle > 2)
            {
                var m = cov.miss(Dx, Dy); if (m == null) return;
                ctx.globalAlpha = Math.min(0.85, idle - 2); tool(m.Value.x + Math.sin(t * 4) * Ds * 0.2, m.Value.y + Math.cos(t * 4) * Ds * 0.07); ctx.globalAlpha = 1;
            }
        }

        // ---------- input ----------
        public override void down(double x, double y, int id)
        {
            bool toy = toys(x, y); if (pop < 1) return;
            if (step > 2) { if (!toy && hitR(x, y, Dx, Dy, Ds * 1.4)) { shake = 0.6; happy = Math.max(happy, 2); voice(); } return; }
            ptr = new Ptr { x = x, y = y, id = id, idle = toy }; if (!toy) stroke(new List<(double, double)> { (x, y) });
        }
        public override void move(double x, double y, int id)
        {
            if (ptr == null || ptr.id != id || step > 2) return;
            if (ptr.idle && Math.hypot(x - ptr.x, y - ptr.y) < 12) return;
            ptr.idle = false; stroke(Wash.along(ptr.x, ptr.y, x, y, brushR * 0.45));
            if (ptr != null) { ptr.x = x; ptr.y = y; }
        }
        public override void up(int id) { if (ptr != null && ptr.id == id) ptr = null; }

        /// <summary>Screenshots: "step:pet", e.g. "1:6" = rinsing the elephant, half done.</summary>
        public override void debug(string arg)
        {
            var a = arg.Split(':'); pet = PETS[int.Parse(a[1])]; setup(false); pop = 1; splashed = true; int st = int.Parse(a[0]);
            void half(double to) { var l = new List<(double, double)>(); for (int r = 0; r < 11; r++) for (double u = -1.3; u < to; u += 0.07) l.Add((Dx + u * Ds, Dy + (-0.95 + r * 0.2) * Ds)); stroke(l); }
            while (step < st) half(1.3);
            rewardFx = null; if (st < 3) { half(0.0); ptr = new Ptr { x = Dx + 0.25 * Ds, y = Dy + 0.1 * Ds }; }
        }
    }
}
