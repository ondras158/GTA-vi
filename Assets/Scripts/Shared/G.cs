using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Bublinky
{
    public sealed class Kind { public string shape, color, dark, name; public double note; }
    public sealed class AnimalDef { public string e, n, s, h, f; public string sndType; public double f1, f2, d, rep, vol, vib; }
    public sealed class Particle
    {
        public double x, y, vx, vy, life, g, size; public string color; public bool star; public string glyph, emoji, art;
    }
    public sealed class Ripple { public double x, y, r, life; public string color; }

    /// <summary>Base for every mini-game (the JS objects with enter/update/draw/down/move/up).</summary>
    public abstract class Game
    {
        public string id;
        public virtual void enter(bool demo) { }
        public virtual void resize() { }
        public virtual void update(double dt) { }
        public virtual void draw() { }
        public virtual void down(double x, double y, int id) { }
        public virtual void move(double x, double y, int id) { }
        public virtual void up(int id) { }
        public virtual void clear() { }
        /// <summary>Picture library (Kreslení): draw a named picture, false when unknown.</summary>
        public virtual bool art(string name, double x, double y, double s) => false;
        public virtual bool hasMove => false;
        /// <summary>Test hook for automated screenshots: jump straight to a given state.</summary>
        public virtual void debug(string arg) { }
    }

    /// <summary>Globals and shared helpers of the web version (everything before the games).</summary>
    public static partial class G
    {
        public static Ctx ctx;
        public static double W, H, DPR = 1, t, U = 1, SAFE_B;
        public const double TOP = 76;
        public const bool reduced = false;
        public const string INK = "#2b2340";
        public const string EMOJI = "emoji";

        public static double rand(double a, double b) => a + Math.random() * (b - a);
        public static T pick<T>(IList<T> arr) => arr[(int)(Math.random() * arr.Count)];
        public static List<T> shuffle<T>(IEnumerable<T> arr) => arr.shuffle();
        public static double baseR() => Math.max(42, Math.min(W, H) * 0.11);
        public static double now() => Time.realtimeSinceStartupAsDouble * 1000; // performance.now()

        // ---------- timers (setTimeout) ----------
        sealed class Timer { public double at; public Action fn; public int id; }
        static readonly List<Timer> timers = new List<Timer>();
        static int timerId;
        public static int setTimeout(Action fn, double ms) { var tm = new Timer { at = now() + ms, fn = fn, id = ++timerId }; timers.Add(tm); return tm.id; }
        public static void clearTimeout(int id) { timers.RemoveAll(x => x.id == id); }
        public static void RunTimers()
        {
            double n = now();
            for (int i = 0; i < timers.Count; i++)
            {
                var tm = timers[i];
                if (tm.at <= n) { timers.RemoveAt(i); i--; try { tm.fn(); } catch (Exception e) { Debug.LogException(e); } }
            }
        }

        // ================= Sound =================
        public static bool soundOn { get => Synth.soundOn; set => Synth.soundOn = value; }
        public static void tone(double freq, double dur, string type, double vol, double slideTo = 0, double delay = 0, double pan = 0) { if (Synth.I) Synth.I.Tone(freq, dur, type, vol, slideTo, delay, pan); }
        /// <summary>A bubbly "plop": quick upward blip plus a wooden marimba note.</summary>
        public static void popSound(double f) { tone(f * 0.7, 0.09, "sine", 0.22, f * 1.8); tone(f, 0.6, "marimba", 0.24, 0, 0.03, rand(-0.3, 0.3)); tone(f * 2, 0.4, "bell", 0.05, 0, 0.05); }
        public static void boingSound() { tone(220, 0.3, "sine", 0.22, 520); tone(440, 0.25, "marimba", 0.08, 0, 0.02); }
        public static void mallet(double f) { tone(f, 1.4, "marimba", 0.34); tone(f * 2, 0.7, "bell", 0.04); }
        /// <summary>Success jingle: strummed ukulele chord with a bell melody on top.</summary>
        public static void fanfare()
        {
            var ch = new[] { 261.63, 329.63, 392, 523.25 };
            for (int i = 0; i < ch.Length; i++) tone(ch[i], 1.2, "pluck", 0.16, 0, i * 0.025, -0.4 + i * 0.27);
            var fs = new[] { 523.25, 659.25, 783.99, 1046.5 };
            for (int i = 0; i < fs.Length; i++) tone(fs[i], i == 3 ? 1.4 : 0.6, "bell", 0.14, 0, 0.12 + i * 0.12, i % 2 == 0 ? -0.3 : 0.3);
            for (int i = 0; i < 6; i++) tone(2093 * Math.pow(2, i / 12.0 * 2), 0.3, "bell", 0.03, 0, 0.62 + i * 0.05, rand(-0.8, 0.8));
            tone(130.81, 0.9, "soft", 0.12, 0, 0.12);
        }
        public static void softNo() { tone(330, 0.2, "soft", 0.12, 300); tone(290, 0.28, "soft", 0.1, 260, 0.15); }
        public static void chime() { var fs = new[] { 784.0, 988, 1175 }; for (int i = 0; i < fs.Length; i++) tone(fs[i], 0.7, "bell", 0.1, 0, i * 0.08, -0.4 + i * 0.4); }
        /// <summary>Little upward glitter run.</summary>
        public static void sparkleSound(double vol = 0.04) { for (int i = 0; i < 5; i++) tone(1568 * Math.pow(2, i * 3 / 12.0), 0.35, "bell", vol, 0, i * 0.045, rand(-0.7, 0.7)); }

        // spoken voice is off in the web version too: the guide's speech bubble shows the text
        static double lastSpeak;
        public static void say(string text, bool force = false, string shown = null)
        {
            double n = now();
            if (!force && n - lastSpeak < 650) return;
            guideSay(shown ?? text);
            lastSpeak = n;
        }

        public static void buzz(int ms) { Haptics.Vibrate(ms); }

        // ================= Shared content =================
        public static readonly Kind[] KINDS = {
            new Kind { shape = "circle",   color = "#ff5a4e", dark = "#d63e34", name = "červená",  note = 523.25 },
            new Kind { shape = "star",     color = "#ffc21a", dark = "#e09a00", name = "žlutá",    note = 587.33 },
            new Kind { shape = "triangle", color = "#3cc46e", dark = "#259a52", name = "zelená",   note = 659.25 },
            new Kind { shape = "square",   color = "#3d8bff", dark = "#2366d1", name = "modrá",    note = 783.99 },
            new Kind { shape = "heart",    color = "#ff7eb6", dark = "#e2568f", name = "růžová",   note = 880.00 },
            new Kind { shape = "circle",   color = "#a066ff", dark = "#7c45d9", name = "fialová",  note = 1046.5 },
            new Kind { shape = "square",   color = "#ff8a2a", dark = "#db6a0c", name = "oranžová", note = 392.00 },
        };
        public static readonly string[] SHAPES = { "circle", "star", "triangle", "square", "heart" };

        static AnimalDef A(string e, string n, string s, string h, string f, string type, double f1, double f2, double d, double rep, double vol, double vib = 0)
            => new AnimalDef { e = e, n = n, s = s, h = h, f = f, sndType = type, f1 = f1, f2 = f2, d = d, rep = rep, vol = vol, vib = vib };

        public static readonly AnimalDef[] ANIMALS = {
            A("🐄", "Kravička",  "Bú!",         "farm",   "Dává nám mléko.",            "sawtooth", 170, 120, 0.8, 1, 0.09, 4),
            A("🐷", "Prasátko",  "Chro chro!",  "farm",   "Rádo se válí v blátě.",      "sawtooth", 130, 90, 0.16, 2, 0.1),
            A("🐑", "Ovečka",    "Bé!",         "farm",   "Má teplou vlnu.",            "triangle", 460, 420, 0.6, 1, 0.16, 30),
            A("🐐", "Kozička",   "Mé!",         "farm",   "Má malou bradku.",           "triangle", 540, 480, 0.5, 1, 0.15, 38),
            A("🐔", "Slepička",  "Kokodák!",    "farm",   "Snáší vajíčka.",             "square", 720, 520, 0.08, 3, 0.05),
            A("🐴", "Koník",     "Íhahá!",      "farm",   "Umí rychle běhat.",          "triangle", 900, 420, 0.6, 1, 0.13, 22),
            A("🐶", "Pejsek",    "Haf haf!",    "farm",   "Hlídá domeček.",             "square", 430, 250, 0.12, 2, 0.06),
            A("🐱", "Kočička",   "Mňau!",       "farm",   "Chytá myšky.",               "triangle", 620, 980, 0.45, 1, 0.16),
            A("🦆", "Kachnička", "Kvák kvák!",  "farm",   "Ráda plave na rybníku.",     "sawtooth", 380, 290, 0.13, 2, 0.07),
            A("🐰", "Králíček",  "Hop hop!",    "farm",   "Má dlouhé uši.",             "sine", 600, 900, 0.1, 2, 0.15),
            A("🦉", "Sova",      "Hú hú!",      "forest", "V noci nespí, hlídá les.",   "sine", 430, 380, 0.35, 2, 0.2),
            A("🐻", "Medvěd",    "Mrrr!",       "forest", "Má rád sladký med.",         "sawtooth", 115, 95, 0.7, 1, 0.1, 6),
            A("🦔", "Ježek",     "Fu fu!",      "forest", "Má na zádech bodlinky.",     "sine", 320, 260, 0.12, 2, 0.12),
            A("🐿️", "Veverka",   "Čik čik!",    "forest", "Schovává si oříšky.",        "square", 1600, 1400, 0.05, 3, 0.05),
            A("🦊", "Liška",     "Ňaf!",        "forest", "Má huňatý ocásek.",          "triangle", 760, 520, 0.18, 1, 0.13),
            A("🐺", "Vlk",       "Aúúú!",       "forest", "Vyje na měsíc.",             "sine", 480, 700, 1.0, 1, 0.16, 6),
            A("🐝", "Včelka",    "Bzzz!",       "forest", "Dělá sladký med.",           "sawtooth", 210, 240, 0.7, 1, 0.05, 12),
            A("🐭", "Myška",     "Píp píp!",    "forest", "Má ráda sýr.",               "sine", 1500, 1650, 0.08, 2, 0.15),
            A("🐘", "Slon",      "Tú tú!",      "zoo",    "Má dlouhý chobot.",          "sawtooth", 300, 560, 0.6, 1, 0.07),
            A("🦁", "Lev",       "Vrrr!",       "zoo",    "Je král zvířat.",            "sawtooth", 95, 70, 0.8, 1, 0.11, 8),
            A("🐵", "Opička",    "U u a a!",    "zoo",    "Ráda jí banány.",            "square", 500, 820, 0.12, 3, 0.05),
            A("🦒", "Žirafa",    "Mňam mňam!",  "zoo",    "Má nejdelší krk.",           "sine", 400, 520, 0.15, 2, 0.1),
            A("🦓", "Zebra",     "Íhahá!",      "zoo",    "Má černobílé pruhy.",        "triangle", 850, 420, 0.55, 1, 0.12, 22),
            A("🐯", "Tygr",      "Vrrr!",       "zoo",    "Má oranžové pruhy.",         "sawtooth", 110, 80, 0.7, 1, 0.1, 8),
            A("🦛", "Hroch",     "Hrrr!",       "zoo",    "Rád se koupe ve vodě.",      "sawtooth", 80, 60, 0.6, 1, 0.12),
            A("🐊", "Krokodýl",  "Cvak cvak!",  "zoo",    "Má velkou tlamu.",           "square", 200, 120, 0.07, 2, 0.1),
            A("🐟", "Rybička",   "Blub blub!",  "water",  "Dýchá pod vodou.",           "sine", 300, 900, 0.1, 3, 0.15),
            A("🐸", "Žabka",     "Kvak!",       "water",  "Skáče do vody.",             "square", 250, 180, 0.12, 2, 0.08),
            A("🐙", "Chobotnice", "Blub!",      "water",  "Má osm chapadel.",           "sine", 200, 600, 0.15, 2, 0.15),
            A("🐳", "Velryba",   "Fššš!",       "water",  "Je největší zvíře na světě.", "sine", 150, 90, 1.0, 1, 0.16, 4),
            A("🐢", "Želva",     "Šup šup!",    "water",  "Nosí domeček na zádech.",    "sine", 350, 300, 0.1, 2, 0.1),
            A("🦀", "Krab",      "Cvak cvak!",  "water",  "Chodí bokem.",               "square", 900, 700, 0.05, 2, 0.06),
            A("🐧", "Tučňák",    "Kvá kvá!",    "water",  "Neumí létat, ale krásně plave.", "sawtooth", 500, 380, 0.15, 2, 0.07),
            A("🐬", "Delfín",    "Ki ki ki!",   "water",  "Rád skáče nad vlny.",        "sine", 1800, 2400, 0.08, 3, 0.1),
        };
        public static readonly AnimalDef[] LAND = ANIMALS.Where(a => a.h != "water").ToArray();

        public static void animalTone(string type, double f1, double f2, double d, double vol, double vib, double delay) { if (Synth.I) Synth.I.Animal(type, f1, f2, d, vol, vib, delay); }
        public static void animalSound(AnimalDef a) { for (int i = 0; i < a.rep; i++) animalTone(a.sndType, a.f1, a.f2, a.d, a.vol, a.vib, i * (a.d + 0.07)); }
        public static void animalSay(AnimalDef a, string prefix = "")
        {
            animalSound(a);
            double d = a.d * a.rep * 1000;
            setTimeout(() => say(prefix + a.n + ". " + a.s, true), Math.min(700, d + 120));
        }

        // ================= Drawing helpers =================
        public static void rrect(Ctx c, double x, double y, double w, double h, double r)
        {
            r = Math.min(r, w / 2, h / 2);
            if (r < 0) r = 0;
            c.beginPath(); c.moveTo(x + r, y);
            c.arcTo(x + w, y, x + w, y + h, r); c.arcTo(x + w, y + h, x, y + h, r);
            c.arcTo(x, y + h, x, y, r); c.arcTo(x, y, x + w, y, r); c.closePath();
        }

        public static void shapePath(string shape, double r)
        {
            if (shape == "square") { double s = r * 0.9; rrect(ctx, -s, -s, s * 2, s * 2, r * 0.35); return; }
            ctx.beginPath();
            if (shape == "circle") ctx.arc(0, 0, r, 0, Math.PI * 2);
            else if (shape == "triangle") { double k = r * 1.08; ctx.moveTo(0, -k); ctx.lineTo(k * 0.95, k * 0.7); ctx.lineTo(-k * 0.95, k * 0.7); ctx.closePath(); }
            else if (shape == "star")
            {
                for (int i = 0; i < 10; i++) { double a = -Math.PI / 2 + i * Math.PI / 5, rr = i % 2 == 1 ? r * 0.55 : r * 1.12; ctx.lineTo(Math.cos(a) * rr, Math.sin(a) * rr); }
                ctx.closePath();
            }
            else if (shape == "heart")
            {
                double s = r * 1.05;
                ctx.moveTo(0, s * 0.85);
                ctx.bezierCurveTo(-s * 1.35, s * 0.05, -s * 0.85, -s * 1.05, 0, -s * 0.42);
                ctx.bezierCurveTo(s * 0.85, -s * 1.05, s * 1.35, s * 0.05, 0, s * 0.85);
                ctx.closePath();
            }
        }

        /// <summary>A friendly shape with a face at the current origin.</summary>
        public static void drawBuddy(Kind k, string shape, double r, double seed) => drawBuddy(k.color, k.dark, shape, r, seed);
        public static void drawBuddy(string color, string dark, string shape, double r, double seed)
        {
            ctx.lineJoin = "round"; ctx.lineWidth = r * 0.22;
            ctx.save(); ctx.translate(0, r * 0.08);
            shapePath(shape, r); ctx.fillStyle = ctx.strokeStyle = dark; ctx.stroke(); ctx.fill();
            ctx.restore();
            shapePath(shape, r); ctx.fillStyle = ctx.strokeStyle = color; ctx.stroke(); ctx.fill();
            ctx.beginPath(); ctx.ellipse(-r * 0.38, -r * 0.42, r * 0.18, r * 0.1, -0.6, 0, Math.PI * 2);
            ctx.fillStyle = "rgba(255,255,255,.55)"; ctx.fill();
            double fy = shape == "triangle" ? r * 0.18 : shape == "heart" ? -r * 0.05 : 0;
            bool blink = ((t + seed) % 4) < 0.12;
            ctx.fillStyle = "#2b2340";
            foreach (var s in new[] { -1, 1 })
            {
                ctx.beginPath();
                if (blink) ctx.ellipse(s * r * 0.3, fy - r * 0.08, r * 0.11, r * 0.025, 0, 0, Math.PI * 2);
                else ctx.ellipse(s * r * 0.3, fy - r * 0.1, r * 0.1, r * 0.13, 0, 0, Math.PI * 2);
                ctx.fill();
            }
            if (!blink) { ctx.fillStyle = "#fff"; foreach (var s in new[] { -1, 1 }) { ctx.beginPath(); ctx.arc(s * r * 0.3 + r * 0.035, fy - r * 0.15, r * 0.035, 0, Math.PI * 2); ctx.fill(); } }
            ctx.fillStyle = "rgba(255,255,255,.35)";
            foreach (var s in new[] { -1, 1 }) { ctx.beginPath(); ctx.ellipse(s * r * 0.5, fy + r * 0.12, r * 0.11, r * 0.07, 0, 0, Math.PI * 2); ctx.fill(); }
            ctx.beginPath(); ctx.arc(0, fy + r * 0.08, r * 0.2, 0.15 * Math.PI, 0.85 * Math.PI);
            ctx.strokeStyle = "#2b2340"; ctx.lineWidth = Math.max(3, r * 0.07); ctx.lineCap = "round"; ctx.stroke();
        }

        /// <summary>Emoji drawn as a die-cut sticker (white outline and soft shadow).</summary>
        public static void emoji(string ch, double x, double y, double size)
        {
            if (size < 4) return;
            var img = Emoji.Sticker(Emoji.Key(ch));
            if (img == null)
            {
                ctx.font = $"{Math.round(size)}px {EMOJI}"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillStyle = "#000"; ctx.fillText(ch, x, y);
                return;
            }
            double d = Emoji.StickerSize * (size / Emoji.Q);
            ctx.drawImage(img, x - d / 2, y - d / 2, d, d);
        }
        public static double easeBack(double x) { const double c = 2.2; return 1 + (c + 1) * Math.pow(x - 1, 3) + c * Math.pow(x - 1, 2); }

        // ---------- Particles ----------
        public static readonly List<Particle> particles = new List<Particle>();
        public static readonly List<Ripple> ripples = new List<Ripple>();
        public static void burst(double x, double y, string color, double n, double speed)
        {
            n = Math.min(n, Math.max(0, 260 - particles.Count));
            for (int i = 0; i < n; i++)
            {
                double a = rand(0, Math.PI * 2), s = rand(speed * 0.4, speed);
                particles.Add(new Particle { x = x, y = y, vx = Math.cos(a) * s, vy = Math.sin(a) * s - speed * 0.3, life = 1, g = 520, size = rand(5, 12), color = Math.random() < 0.25 ? "#ffffff" : color, star = Math.random() < 0.35 });
            }
        }
        public static void noteFloat(double x, double y, string color)
        {
            particles.Add(new Particle { x = x, y = y, vx = rand(-30, 30), vy = rand(-140, -90), life = 1.4, g = 0, size = rand(26, 38), color = color, glyph = pick(new[] { "♪", "♫" }) });
        }
        public static void starPath(double x, double y, double r)
        {
            ctx.beginPath();
            for (int i = 0; i < 10; i++) { double a = -Math.PI / 2 + i * Math.PI / 5, rr = i % 2 == 1 ? r * 0.45 : r; ctx.lineTo(x + Math.cos(a) * rr, y + Math.sin(a) * rr); }
            ctx.closePath();
        }
        public static void stepFx(double dt)
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                var p = particles[i];
                p.vy += p.g * dt; p.x += p.vx * dt; p.y += p.vy * dt; p.vx *= 0.985; p.life -= dt * 1.1;
                if (p.life <= 0) particles.RemoveAt(i);
            }
            for (int i = ripples.Count - 1; i >= 0; i--) { var r = ripples[i]; r.life -= dt * 2; r.r += dt * 240; if (r.life <= 0) ripples.RemoveAt(i); }
        }
        public static void drawFx()
        {
            foreach (var r in ripples)
            {
                ctx.beginPath(); ctx.arc(r.x, r.y, r.r, 0, Math.PI * 2);
                ctx.strokeStyle = r.color; ctx.globalAlpha = Math.max(0, r.life) * 0.6; ctx.lineWidth = 8 * r.life; ctx.stroke();
            }
            foreach (var p in particles)
            {
                ctx.globalAlpha = Math.max(0, Math.min(1, p.life)); if (p.color != null) ctx.fillStyle = p.color;
                if (p.art != null) animalArt(p.art, p.x, p.y, p.size);
                else if (p.emoji != null) emoji(p.emoji, p.x, p.y, p.size);
                else if (p.glyph != null) { ctx.font = $"800 {p.size}px Nunito"; ctx.textAlign = "center"; ctx.textBaseline = "middle"; ctx.fillText(p.glyph, p.x, p.y); }
                else if (p.star) { starPath(p.x, p.y, p.size * 1.2); ctx.fill(); }
                else { ctx.beginPath(); ctx.arc(p.x, p.y, p.size * 0.6, 0, Math.PI * 2); ctx.fill(); }
            }
            ctx.globalAlpha = 1;
        }

        // ---------- cached layers ----------
        sealed class Cached { public Layer layer; public string key; }
        static readonly Dictionary<string, Cached> layerCache = new Dictionary<string, Cached>();
        public static void cachedLayer(string name, string key, Action paint)
        {
            key += Lang.Code; // layers may hold text
            int pw = (int)Math.round(W * DPR), ph = (int)Math.round(H * DPR);
            string full = key + "|" + W + "x" + H + "|" + DPR;
            layerCache.TryGetValue(name, out var c);
            if (c == null || c.key != full)
            {
                if (c == null || c.layer.width != pw || c.layer.height != ph)
                {
                    if (c != null) c.layer.Release();
                    c = new Cached { layer = new Layer(pw, ph) }; layerCache[name] = c;
                }
                var x = c.layer.x;
                x.ResetState();
                x.setTransform(1, 0, 0, 1, 0, 0); x.clearRect(0, 0, pw, ph); x.setTransform(DPR, 0, 0, DPR, 0, 0);
                var main = ctx; ctx = x;
                try { paint(); } finally { ctx = main; }
                c.key = full;
            }
            ctx.drawImage(c.layer, 0, 0, W, H);
        }

        // ---------- Background ----------
        sealed class Cloud { public double x, y, s, v; }
        static readonly Cloud[] clouds = Enumerable.Range(0, 4).Select(_ => new Cloud { x = rand(0, 1), y = rand(0.08, 0.38), s = rand(0.7, 1.2), v = rand(0.004, 0.01) }).ToArray();

        public static void drawSky(bool noSun = false)
        {
            cachedLayer("sky", "meadow", () =>
            {
                var g = ctx.createLinearGradient(0, 0, 0, H);
                g.addColorStop(0, "#8fd3ff"); g.addColorStop(0.75, "#dff4ff");
                ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
                var glow = ctx.createRadialGradient(W * 0.2, H * 0.2, 0, W * 0.2, H * 0.2, Math.max(W, H) * 0.6);
                glow.addColorStop(0, "rgba(255,244,200,.45)"); glow.addColorStop(1, "rgba(255,244,200,0)"); ctx.fillStyle = glow; ctx.fillRect(0, 0, W, H);
                Func<double, double> farY = x => H * 0.74 + Math.sin(x / W * Math.PI * 2.6 + 1.1) * H * 0.035;
                ctx.beginPath(); ctx.moveTo(0, H); for (double x = 0; x <= W + 20; x += 20) ctx.lineTo(x, farY(x)); ctx.lineTo(W, H); ctx.closePath(); ctx.fillStyle = "#c4ecb4"; ctx.fill();
                for (int i = 0; i < 9; i++) { double x = (i * 173 + 60) % W, y = farY(x), r = Math.min(W, H) * 0.018; ctx.fillStyle = "#8fbf7f"; ctx.fillRect(x - 1.5, y - r * 1.2, 3, r * 1.4); ctx.beginPath(); ctx.arc(x, y - r * 1.6, r, 0, Math.PI * 2); ctx.fillStyle = "#9fd18c"; ctx.fill(); }
                foreach (var hl in new[] { (c: "#9ee08a", h: 0.2, a: 0.06, f: 1.3, p: 0.4), (c: "#7ccf6b", h: 0.13, a: 0.045, f: 2.1, p: 2.0) })
                {
                    ctx.beginPath(); ctx.moveTo(0, H);
                    for (double x = 0; x <= W + 20; x += 20) ctx.lineTo(x, H * (1 - hl.h) + Math.sin(x / W * Math.PI * hl.f + hl.p) * H * hl.a);
                    ctx.lineTo(W, H); ctx.closePath(); ctx.fillStyle = hl.c; ctx.fill();
                }
                foreach (var (bx, sc) in new[] { (W * 0.06, 1.0), (W * 0.95, 1.2), (W * 0.62, 0.8) })
                {
                    double by = H * 0.83 + Math.sin(bx / W * Math.PI * 1.3 + 0.4) * H * 0.06, r = Math.min(W, H) * 0.05 * sc;
                    foreach (var (dx, dy, rr, c) in new[] { (-0.8, 0.1, 0.8, "#4f9f52"), (0.8, 0.1, 0.8, "#4f9f52"), (0.0, -0.3, 1.0, "#5fae52"), (-0.3, -0.5, 0.45, "#7fd27a") }) { ctx.beginPath(); ctx.arc(bx + dx * r, by + dy * r, rr * r, 0, Math.PI * 2); ctx.fillStyle = c; ctx.fill(); }
                }
                ctx.strokeStyle = "rgba(60,140,60,.35)"; ctx.lineWidth = 2; ctx.lineCap = "round";
                for (int i = 0; i < 70; i++) { double x = (i * 97 + 13) % W, y = H * 0.84 + ((i * 53) % Math.max(1, H * 0.15)); ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(x - 2, y - 7); ctx.moveTo(x + 4, y); ctx.lineTo(x + 5, y - 6); ctx.stroke(); }
                var FL = new[] { "#ff7eb6", "#ffffff", "#ffc21a", "#a066ff" };
                for (int i = 0; i < 14; i++)
                {
                    double x = (i * 131 + 40) % W, y = H * 0.87 + Math.sin(x / W * Math.PI * 2.1 + 2.0) * H * 0.045 + 14 + (i % 3) * 16;
                    if (i % 2 == 1) { ctx.fillStyle = FL[i % 4]; for (int k = 0; k < 5; k++) { double a = k * Math.PI * 0.4; ctx.beginPath(); ctx.arc(x + Math.cos(a) * 5, y + Math.sin(a) * 5, 4, 0, Math.PI * 2); ctx.fill(); } ctx.fillStyle = "#ffd23f"; ctx.beginPath(); ctx.arc(x, y, 3, 0, Math.PI * 2); ctx.fill(); }
                    else { ctx.strokeStyle = "#5fae52"; ctx.lineWidth = 3; ctx.lineCap = "round"; ctx.beginPath(); ctx.moveTo(x - 5, y + 4); ctx.lineTo(x - 7, y - 6); ctx.moveTo(x, y + 4); ctx.lineTo(x, y - 9); ctx.moveTo(x + 5, y + 4); ctx.lineTo(x + 7, y - 6); ctx.stroke(); }
                }
            });
            if (!noSun)
            {
                double sr = Math.min(W, H) * 0.08, sx = W * 0.2, sy = H * 0.16 + sr * 0.4;
                ctx.save(); ctx.translate(sx, sy); ctx.rotate(t * 0.15); ctx.fillStyle = "rgba(255, 214, 77, .5)";
                for (int i = 0; i < 10; i++) { ctx.rotate(Math.PI / 5); ctx.beginPath(); ctx.ellipse(sr * 1.45, 0, sr * 0.28, sr * 0.12, 0, 0, Math.PI * 2); ctx.fill(); }
                ctx.restore();
                ctx.beginPath(); ctx.arc(sx, sy, sr, 0, Math.PI * 2); ctx.fillStyle = "#ffd64d"; ctx.fill();
            }
            foreach (var c in clouds)
            {
                double cx = ((c.x + t * c.v) % 1.3 - 0.15) * W, cy = c.y * H, s = c.s * Math.min(W, H) * 0.07;
                ctx.fillStyle = "rgba(190,215,240,.75)"; ctx.beginPath(); ctx.ellipse(cx + s * 1.1, cy + s * 0.55, s * 1.9, s * 0.55, 0, 0, Math.PI * 2); ctx.fill();
            }
            ctx.fillStyle = "rgba(255,255,255,.95)";
            foreach (var c in clouds) { CloudShape(c, W, H * c.y, Math.min(W, H) * 0.07); ctx.fill(); }
            ctx.strokeStyle = "rgba(43,35,64,.45)"; ctx.lineWidth = 2.5; ctx.lineCap = "round";
            for (int i = 0; i < 2; i++) { double bx = ((t * (18 + i * 6) + i * 300) % (W + 100)) - 50, by = H * (0.22 + i * 0.07), f = Math.sin(t * 8 + i) * 4; ctx.beginPath(); ctx.moveTo(bx - 9, by - f); ctx.quadraticCurveTo(bx - 4, by - 5, bx, by); ctx.quadraticCurveTo(bx + 4, by - 5, bx + 9, by - f); ctx.stroke(); }
        }

        static void CloudShape(Cloud c, double w, double cy, double unit)
        {
            double cx = ((c.x + t * c.v) % 1.3 - 0.15) * w, s = c.s * unit;
            ctx.beginPath();
            ctx.arc(cx, cy, s, 0, Math.PI * 2); ctx.arc(cx + s * 1.1, cy - s * 0.35, s * 1.15, 0, Math.PI * 2);
            ctx.arc(cx + s * 2.2, cy, s * 0.9, 0, Math.PI * 2); ctx.rect(cx, cy, s * 2.2, s * 0.9);
        }

        // ---------- Helpers shared by several games ----------
        public static void speechBubble(string text, double cx, double bottom, double fs, double alpha)
        {
            if (alpha <= 0) return;
            ctx.font = $"800 {fs}px \"Baloo 2\"";
            double tw = ctx.measureText(text).width, bw = tw + fs * 1.1, bh = fs * 1.6;
            double bx = Math.max(8, Math.min(W - bw - 8, cx - bw / 2)), by = bottom - bh - 10;
            ctx.globalAlpha = Math.min(1, alpha);
            ctx.fillStyle = "rgba(43,35,64,.12)"; rrect(ctx, bx, by + 4, bw, bh, bh / 2); ctx.fill();
            ctx.fillStyle = "#fffdf7"; rrect(ctx, bx, by, bw, bh, bh / 2); ctx.fill();
            ctx.beginPath(); ctx.moveTo(cx - 8, by + bh - 1); ctx.lineTo(cx, by + bh + 10); ctx.lineTo(cx + 8, by + bh - 1); ctx.fill();
            ctx.fillStyle = "#2b2340"; ctx.textAlign = "center"; ctx.textBaseline = "middle";
            ctx.fillText(text, bx + bw / 2, by + bh / 2 + 2);
            ctx.globalAlpha = 1;
        }
        public static void drawStarMeter(int stars, double pop)
        {
            double sr = 17, gap = 46, y0 = H - 36 - SAFE_B;
            for (int i = 0; i < 5; i++)
            {
                double x = W / 2 + (i - 2) * gap; bool filled = i < stars;
                double sc = filled && i == stars - 1 ? 1 + Math.sin(pop * Math.PI) * 0.5 : 1;
                starPath(x, y0, sr * sc);
                ctx.fillStyle = filled ? "#ffc21a" : "rgba(255,255,255,.75)"; ctx.fill();
                ctx.lineWidth = 3; ctx.strokeStyle = filled ? "#e09a00" : "rgba(43,35,64,.15)"; ctx.stroke();
            }
        }
        public static void balloonParty()
        {
            for (int i = 0; i < 14; i++) particles.Add(new Particle { emoji = "🎈", x = rand(30, W - 30), y = H + rand(20, 200), vx = rand(-20, 20), vy = -rand(170, 260), g = 0, life = 3.2, size = rand(44, 70) });
            var fs = new[] { 523.25, 659.25, 783.99, 1046.5, 783.99, 1046.5 };
            for (int i = 0; i < fs.Length; i++) tone(fs[i], 0.3, "triangle", 0.18, 0, 0.5 + i * 0.13);
        }
        public static void confetti(int n) { for (int k = 0; k < n; k++) burst(rand(0, W), rand(H * 0.15, H * 0.65), pick(KINDS).color, 16, 320); }

        /// <summary>A dark silhouette of an emoji: draw it with drawSilhouette.</summary>
        public static Img silhouette(string ch, double size)
        {
            var raw = Emoji.Raw(Emoji.Key(ch));
            return new Img { tex = raw?.tex, width = Emoji.RawSize, height = Emoji.RawSize, d = size * 1.3, premul = false, sil = true };
        }
        public static bool hitR(double x, double y, double ox, double oy, double r) => Math.hypot(x - ox, y - oy) < r;

        // Habitat scenes for the animal games
        public static void drawHabitat(string h, double horizon)
        {
            var sky = h == "zoo" ? new[] { "#ffc98a", "#fff0d2" } : h == "forest" ? new[] { "#7cc6f0", "#d9f0fb" } : new[] { "#8fd3ff", "#dff4ff" };
            var g = ctx.createLinearGradient(0, 0, 0, horizon);
            g.addColorStop(0, sky[0]); g.addColorStop(1, sky[1]);
            ctx.fillStyle = g; ctx.fillRect(0, 0, W, horizon + 2);
            double sr = Math.min(W, H) * 0.07, sx = W * 0.2, sy = TOP + sr;
            ctx.beginPath(); ctx.arc(sx, sy, sr * 1.5, 0, Math.PI * 2); ctx.fillStyle = "rgba(255,214,77,.3)"; ctx.fill();
            ctx.beginPath(); ctx.arc(sx, sy, sr, 0, Math.PI * 2); ctx.fillStyle = h == "zoo" ? "#ff9f43" : "#ffd64d"; ctx.fill();
            ctx.fillStyle = "rgba(255,255,255,.9)";
            foreach (var c in clouds.Take(3)) { CloudShape(c, W, Math.min(c.y * H, horizon * 0.6), Math.min(W, H) * 0.06); ctx.fill(); }
            if (h == "water")
            {
                g = ctx.createLinearGradient(0, horizon, 0, H);
                g.addColorStop(0, "#5ec8f2"); g.addColorStop(1, "#2f7fcf");
                ctx.fillStyle = g; ctx.fillRect(0, horizon, W, H - horizon);
                ctx.strokeStyle = "rgba(255,255,255,.45)"; ctx.lineWidth = 4; ctx.lineCap = "round";
                for (int row = 0; row < 6; row++)
                {
                    double y = horizon + 24 + row * (H - horizon) / 6;
                    ctx.beginPath();
                    for (double x = -20; x < W + 40; x += 60) { double xx = x + ((t * 20 + row * 30) % 60); ctx.moveTo(xx, y); ctx.quadraticCurveTo(xx + 15, y - 8, xx + 30, y); }
                    ctx.stroke();
                }
                ctx.fillStyle = "#f5dc9b"; ctx.beginPath(); ctx.moveTo(0, H);
                for (double x = 0; x <= W + 20; x += 20) ctx.lineTo(x, H - 40 - SAFE_B * 0.5 + Math.sin(x / 70) * 8);
                ctx.lineTo(W, H); ctx.fill();
                return;
            }
            var ground = h == "zoo" ? new[] { "#f2cf74", "#e3b44f" } : h == "forest" ? new[] { "#6dbb6a", "#4f9f52" } : new[] { "#8fd77c", "#6cc35b" };
            if (h == "farm")
            {
                double bx = W * 0.78, bw = Math.min(W, H) * 0.22, bh = bw * 0.75, by = horizon - bh;
                ctx.fillStyle = "#d94a3f"; ctx.fillRect(bx - bw / 2, by, bw, bh);
                ctx.fillStyle = "#b8352c"; ctx.beginPath(); ctx.moveTo(bx - bw * 0.62, by + 2); ctx.lineTo(bx, by - bh * 0.5); ctx.lineTo(bx + bw * 0.62, by + 2); ctx.fill();
                ctx.fillStyle = "#fff"; ctx.fillRect(bx - bw * 0.18, by + bh * 0.35, bw * 0.36, bh * 0.65);
                ctx.strokeStyle = "#d94a3f"; ctx.lineWidth = 3; ctx.beginPath();
                ctx.moveTo(bx - bw * 0.18, by + bh * 0.35); ctx.lineTo(bx + bw * 0.18, by + bh); ctx.moveTo(bx + bw * 0.18, by + bh * 0.35); ctx.lineTo(bx - bw * 0.18, by + bh); ctx.stroke();
            }
            else if (h == "forest")
            {
                for (int i = 0; i < 9; i++)
                {
                    double x = (i + 0.3) * W / 8.5, th = Math.min(W, H) * (0.16 + (i % 3) * 0.05);
                    ctx.fillStyle = i % 2 == 1 ? "#2f7d43" : "#3d9150";
                    ctx.beginPath(); ctx.moveTo(x, horizon - th); ctx.lineTo(x + th * 0.35, horizon + 4); ctx.lineTo(x - th * 0.35, horizon + 4); ctx.fill();
                }
            }
            else if (h == "zoo")
            {
                double tx = W * 0.8, s = Math.min(W, H) * 0.2;
                ctx.fillStyle = "#8a5a35"; ctx.fillRect(tx - s * 0.05, horizon - s * 0.7, s * 0.1, s * 0.72);
                ctx.fillStyle = "#4f9a3f"; ctx.beginPath(); ctx.ellipse(tx, horizon - s * 0.75, s * 0.6, s * 0.16, 0, 0, Math.PI * 2); ctx.fill();
            }
            g = ctx.createLinearGradient(0, horizon, 0, H);
            g.addColorStop(0, ground[0]); g.addColorStop(1, ground[1]);
            ctx.fillStyle = g; ctx.fillRect(0, horizon, W, H - horizon);
            if (h == "farm")
            {
                ctx.fillStyle = "#fff6e5";
                for (double x = 10; x < W; x += 34) ctx.fillRect(x, horizon - 20, 8, 30);
                ctx.fillRect(0, horizon - 12, W, 6); ctx.fillRect(0, horizon - 2, W, 6);
            }
            ctx.fillStyle = "rgba(255,255,255,.18)";
            for (int i = 0; i < 18; i++) { double x = (i * 97) % W, y = horizon + 30 + ((i * 61) % Math.max(1, H - horizon - 40)); ctx.beginPath(); ctx.ellipse(x, y, 14, 4, 0, 0, Math.PI * 2); ctx.fill(); }
        }
    }
}
