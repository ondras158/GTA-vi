using System.Collections.Generic;
using System.Linq;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Bublinky: tap empty space to make a friend, tap a friend to pop it. Some bubbles hide an animal,
    /// a rare golden star brings a rainbow, and so does every 15th pop.</summary>
    public sealed class Bubbles : Game
    {
        sealed class Fr { public string type; public Kind k; public AnimalDef a; public double x, y, r, vy, sway, phase, grow, rot, seed; }
        readonly List<Fr> fr = new List<Fr>(); double spawn; bool demo; int pops; double rainbow;
        static readonly Kind GOLD = new Kind { color = "#ffd23f", dark = "#e0a800", name = "hvězdička", note = 1046.5 };
        static int maxN() => W * H < 500000 ? 6 : 9;

        void add(double x, double y, bool grow)
        {
            double roll = Math.random();
            string type = demo ? "buddy" : roll < 0.07 ? "gold" : roll < 0.22 ? "animal" : "buddy";
            fr.Add(new Fr { type = type, k = pick(KINDS), a = pick(ANIMALS), x = x, y = y, r = baseR() * rand(0.85, 1.15) * (type == "gold" ? 1.1 : 1),
                vy = -rand(28, 52), sway = rand(10, 26), phase = rand(0, 6.28), grow = grow ? 0 : 1, rot = rand(-0.15, 0.15), seed = rand(1, 5) });
        }
        void celebrate()
        {
            rainbow = 5; fanfare();
            for (int i = 0; i < 5; i++) burst(rand(0, W), rand(H * 0.2, H * 0.6), pick(KINDS).color, 14, 300);
        }
        void drawRainbow()
        {
            if (rainbow <= 0) return;
            double R = Math.max(W, H) * 0.55, bw = R * 0.06;
            ctx.globalAlpha = Math.min(1, rainbow) * 0.75;
            var cols = new[] { "#ff5a4e", "#ff8a2a", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff" };
            for (int i = 0; i < cols.Length; i++)
            {
                ctx.beginPath(); ctx.arc(W / 2, H * 0.95, R - i * bw, Math.PI, 0);
                ctx.strokeStyle = cols[i]; ctx.lineWidth = bw + 1; ctx.stroke();
            }
            ctx.globalAlpha = 1;
        }

        public override void enter(bool isDemo)
        {
            demo = isDemo; fr.Clear(); spawn = 0; pops = 0; rainbow = 0;
            for (int i = 0; i < 4; i++) add(W * (0.15 + i * 0.23), H * rand(0.5, 0.85), !demo);
        }
        public override void update(double dt)
        {
            rainbow = Math.max(0, rainbow - dt);
            spawn -= dt;
            if (spawn <= 0 && fr.Count < maxN()) { add(rand(baseR(), W - baseR()), H + baseR() * 1.4, false); spawn = rand(1, 2.2); }
            for (int i = fr.Count - 1; i >= 0; i--)
            {
                var f = fr[i];
                if (f.grow < 1) f.grow = Math.min(1, f.grow + dt * 2.6); else f.y += f.vy * dt;
                f.x = Math.max(f.r, Math.min(W - f.r, f.x + Math.cos(t * 0.9 + f.phase) * f.sway * dt));
                if (f.type == "gold" && Math.random() < dt * 8) particles.Add(new Particle { x = f.x + rand(-f.r, f.r), y = f.y + rand(-f.r, f.r), vx = 0, vy = -20, g = 0, life = 0.6, size = rand(4, 7), color = "#fff6c2", star = true });
                if (f.y < -f.r * 1.6) fr.RemoveAt(i);
            }
        }
        public override void draw()
        {
            drawSky(); drawRainbow(); for (int i = 0; i < 10; i++) { double p = (t * 0.05 + i * 0.1) % 1, r = 8 + i % 4 * 5, x = W * ((i * 0.37 + 0.05) % 1) + Math.sin(t + i) * 14, y = H * (1.05 - p * 1.1); ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,255,255,.2)"; ctx.fill(); ctx.lineWidth = 2; ctx.strokeStyle = "rgba(255,255,255,.75)"; ctx.stroke(); flat(x - r * 0.35, y - r * 0.4, r * 0.22, r * 0.12, "rgba(255,255,255,.9)", -0.7); }
            foreach (var f in fr)
            {
                double g = f.grow < 1 ? easeBack(f.grow) : 1, wob = Math.sin(t * 3 + f.phase) * 0.04;
                ctx.save(); ctx.translate(f.x, f.y);
                if (f.type == "animal")
                {
                    ctx.scale(g, g);
                    critter(f.a.e, 0, 0, f.r * 1.35);
                    var bg = ctx.createRadialGradient(0, 0, f.r * 0.55, 0, 0, f.r * 1.12); bg.addColorStop(0, "rgba(255,255,255,0)"); bg.addColorStop(0.75, "rgba(170,225,255,.28)"); bg.addColorStop(0.9, "rgba(255,190,235,.45)"); bg.addColorStop(1, "rgba(255,255,255,.75)");
                    ctx.beginPath(); ctx.arc(0, 0, f.r * 1.12, 0, Math.PI * 2); ctx.fillStyle = bg; ctx.fill(); ctx.lineWidth = 2.5; ctx.strokeStyle = "rgba(255,255,255,.9)"; ctx.stroke();
                    flat(-f.r * 0.55, -f.r * 0.62, f.r * 0.26, f.r * 0.11, "rgba(255,255,255,.9)", -0.75); flat(f.r * 0.62, f.r * 0.58, f.r * 0.12, f.r * 0.05, "rgba(255,255,255,.7)", -0.75);
                }
                else
                {
                    ctx.rotate(f.rot + Math.sin(t * 1.3 + f.phase) * 0.08 + (f.type == "gold" ? Math.sin(t * 4) * 0.12 : 0));
                    ctx.scale(g * (1 + wob), g * (1 - wob));
                    drawBuddy(f.type == "gold" ? GOLD : f.k, f.type == "gold" ? "star" : f.k.shape, f.r, f.seed);
                }
                ctx.restore();
            }
        }
        public override void down(double x, double y, int id)
        {
            for (int i = fr.Count - 1; i >= 0; i--)
            {
                var f = fr[i];
                if (Math.hypot(x - f.x, y - f.y) >= f.r * 1.25) continue;
                fr.RemoveAt(i); pops++; buzz(18);
                if (f.type == "gold")
                {
                    burst(f.x, f.y, GOLD.color, 40, 420); celebrate(); say("Hvězdička! Duha!", true);
                }
                else if (f.type == "animal")
                {
                    burst(f.x, f.y, "#ffffff", 22, Math.max(240, f.r * 5)); popSound(700);
                    particles.Add(new Particle { art = f.a.e, x = f.x, y = f.y, vx = rand(-20, 20), vy = -90, g = 0, life = 2.2, size = f.r * 1.2 });
                    animalSay(f.a);
                }
                else
                {
                    burst(f.x, f.y, f.k.color, 26, Math.max(260, f.r * 6));
                    ripples.Add(new Ripple { x = f.x, y = f.y, r = f.r, life = 1, color = f.k.color });
                    popSound(f.k.note); say(f.k.name);
                }
                if (pops % 15 == 0 && f.type != "gold") setTimeout(() => { if (current == this) celebrate(); }, 400);
                return;
            }
            if (fr.Count >= 12) fr.RemoveAt(0);
            add(x, y, true); burst(x, y, "#ffffff", 10, 160); boingSound();
        }
    }
}
