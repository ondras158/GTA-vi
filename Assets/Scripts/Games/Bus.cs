using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;
using static Bublinky.Build;

namespace Bublinky
{
    /// <summary>Školní autobus: a street with three games about a yellow school bus.</summary>
    public sealed class Bus : Build
    {
        /// <summary>The game with the bus song brings its own music.</summary>
        public static bool quiet;
        static readonly Entry[] GAMES = { E("school", "Do školy", () => new SchoolSite()), E("play", "Písnička", () => new BusSongSite()), E("garage", "Autobusová dílna", () => new BusGarageSite()) };
        protected override Entry[] SITES => GAMES;
        protected override string PREF => "bublinky-busgames";
        protected override string ask => "Co podnikneme s autobusem?";
        protected override void paintYard() => BuildArt.busYard(wide);
        protected override void paintIcon(string id) => BuildArt.busIcon(id);
        public override void leave() { hush(); base.leave(); }
        /// <summary>Stops the sung song and lets the background music play again.</summary>
        public static void hush() { if (!quiet) return; quiet = false; Synth.I?.StopGroup("bussong"); BusSongSite.unload(); }

        public static readonly string[] CREW = { "🐶", "🐱", "🐰", "🐷", "🐭", "🐸", "🐼", "🦊", "🐵", "🐯", "🐑", "🐥", "🐮", "🦁", "🐧" };
        public static readonly string[] DRIVERS = { "🐻", "🦊", "🐼", "🐶" };
        public static List<string> crew(int n, string not) => shuffle(CREW.Where(e => Toon.Has(e) && e != not)).Take(n).ToList();
        public static void honk() { if (!playReal("horn", 0.75)) { tone(311, 0.4, "sawtooth", 0.1); tone(392, 0.4, "sawtooth", 0.1); } }
        public static void hiss() { noise(0.35, 0.16, 2600); tone(180, 0.16, "sine", 0.12, 120, 0.22); }
        public static string nameOf(string e) => ART_BY_EMOJI.TryGetValue(e, out var n) ? n : "";
        /// <summary>A ring that calls for a tap.</summary>
        public static void ring(double x, double y, double r) { double k = t * 0.9 % 1; ctx.globalAlpha = (1 - k) * 0.95; ctx.beginPath(); ctx.arc(x, y, r * (0.8 + k * 0.45), 0, Math.PI * 2); ctx.lineWidth = 7 * U; ctx.strokeStyle = "#ffffff"; ctx.stroke(); ctx.globalAlpha = 1; }
        /// <summary>A hand that taps the place.</summary>
        public static void tapHand(double x, double y) { double k = Math.abs(Math.sin(t * 3)); BuildArt.hand(x + 8 * k * U, y + 12 * k * U); }
        public static void button(double x, double y, double r, string c, double press = 0) { flat(x, y + r * 0.12, r, r, "rgba(43,35,64,.25)"); flat(x, y, r, r, "#ffffff"); flat(x, y, r * 0.88, r * 0.88, c); flat(x - r * 0.3, y - r * 0.45, r * 0.3, r * 0.16, "rgba(255,255,255,.45)", -0.5); }
    }

    /// <summary>Do školy: hold a finger to drive, pick up the animals at three stops, let the ducks cross, then count everybody out at the school.
    /// The bus brakes by itself wherever something waits, so nothing can be missed.</summary>
    public sealed class SchoolSite : Site
    {
        sealed class Ev { public double at; public string kind; public List<string> kids = new List<string>(); public bool done, said; }
        sealed class Kid { public string e; public double x, y, k = -1; public int seat = -1; public bool walk; public double tx; }
        readonly List<Ev> evs = new List<Ev>(); readonly List<Kid> kids = new List<Kid>(); BusLook bus; double pos, v, S, busX, gy, wait, rain, rainT, bow, wipeT, lampT, hopV, bell, duckT = -1, outT; int fingers, cur, aboard, count; bool opened, leaving, wipers; double[] press = new double[3];
        const double VMAX = 460, BRAKE = 430, FEET = 62; static readonly string[] NUM = { "", "Jedna!", "Dvě!", "Tři!", "Čtyři!", "Pět!" };
        Ev ev => cur < evs.Count ? evs[cur] : null; bool atStop; readonly HashSet<int> held = new HashSet<int>();
        public override double show => 6.5;
        // every ride is different: the season changes each time, the place only repeats with another season, what happens on the way is drawn by lot
        const string RIDES = "bublinky-busrides"; int ride, seed; string goalKind = "school"; double tunA = 1e9, tunB = 1e9, dry = 1, splash = -1, splashAt = 1e9, heapLeft = 4, darkAsk; readonly List<(double u, double v, string c)> loons = new List<(double, double, string)>(); int popped;
        const double TUNNEL = 900; static bool passing(string k) => k == "rain" || k == "sun" || k == "tunnel" || k == "puddle" || k == "dark";
        static readonly (string a, string b, string ask, string thanks)[] WALK = { ("🦆", "🐥", "Kačenky! Zatrub jim.", "Děkujeme, kačenky!"), ("🐔", "🐥", "Slepička s kuřátky! Zatrub jim.", "Děkujeme!"), ("🐑", "🐑", "Ovečky! Zatrub jim.", "Děkujeme!"), ("🦔", "🦔", "Ježečci! Zatrub jim.", "Děkujeme!"), ("🐷", "🐷", "Prasátka! Zatrub jim.", "Děkujeme!") }; int walk;
        static readonly Dictionary<string, (string go, string here, string end)> GOALS = new Dictionary<string, (string, string, string)> { { "school", ("Jedeme do školy! Podrž prst.", "Jsme ve škole! Ťukni na dveře.", "Zvoní! Hurá do školy!") }, { "zoo", ("Jedeme do zoo! Podrž prst.", "Jsme v zoo! Ťukni na dveře.", "Hurá za zvířátky!") }, { "park", ("Jedeme na hřiště! Podrž prst.", "Jsme na hřišti! Ťukni na dveře.", "Hurá na hřiště!") }, { "beach", ("Jedeme k moři! Podrž prst.", "Jsme u moře! Ťukni na dveře.", "Hurá do vody!") } };

        public override void start()
        {
            ride = PlayerPrefs.GetInt(RIDES, 0); PlayerPrefs.SetInt(RIDES, ride + 1); PlayerPrefs.Save(); plan(ride);
        }
        void plan(int n)
        {
            evs.Clear(); kids.Clear(); pos = v = 0; cur = aboard = count = 0; BuildArt.season = n % 4; int g = (n + n / 4) % 4; goalKind = new[] { "school", "zoo", "park", "beach" }[g]; if (goalKind == "beach" && BuildArt.season == BuildArt.WINTER) goalKind = "school"; seed = n * 3 % 7;
            bus = BusLook.load(); bus.driver = Bus.DRIVERS[n % 4]; var c = Bus.crew(5, bus.driver); int m = 0; double at = 0; walk = n == 0 ? 0 : (int)(Math.random() * WALK.Length); if (!Toon.Has(WALK[walk].a)) walk = 0;
            // the first ride is the simple one; later three surprises out of six and sometimes rain or snow
            var order = new List<string>(); var extra = n == 0 ? new List<string> { "light", "walk" } : shuffle(new[] { "light", "walk", "loons", "heap", "tunnel", "puddle" }).Take(3).ToList(); if (BuildArt.season == BuildArt.WINTER) for (int i = 0; i < extra.Count; i++) if (extra[i] == "puddle") extra[i] = new[] { "heap", "loons", "light", "walk" }.First(z => !extra.Contains(z));
            var stops = shuffle(new[] { 1, 2, 2 }).ToList(); bool first = n > 0 && Math.random() < 0.4; if (BuildArt.season == BuildArt.EVENING) order.Add("dark");
            for (int i = 0; i < 3; i++) { if (first && i < extra.Count) order.Add(extra[i]); order.Add("stop" + stops[i]); if (!first && i < extra.Count) order.Add(extra[i]); }
            if (n == 0 || BuildArt.season != BuildArt.EVENING && Math.random() < 0.6) { int k = 1 + (int)(Math.random() * 3); order.Insert(k, "rain"); order.Insert(Math.min(order.Count, k + 3), "sun"); } order.Add("goal");
            double free = 0; foreach (var o in order) { at += (o == "rain" || o == "sun" || o == "dark" ? 500 : 1350) + free; free = o == "tunnel" ? TUNNEL + 100 : 0; var e = new Ev { at = at, kind = o.StartsWith("stop") ? "stop" : o }; if (e.kind == "stop") for (int i = 0; i < o[4] - '0'; i++) e.kids.Add(c[m++]); if (o == "tunnel") { tunA = at + 420; tunB = tunA + TUNNEL; } if (o == "puddle") splashAt = at; evs.Add(e); }
            for (int i = 0; i < 5; i++) loons.Add((0.16 + i * 0.17, 0.34 + i * 53 % 3 * 0.17, BuildArt.BUS_COLORS[i + 1])); Debug.Log("Bublinky: ride " + n + " " + string.Join(" ", order)); say(GOALS[goalKind].go, true); idle = 2;
        }
        public override void layout() { S = wide ? Math.min(W * 0.56 / 470, H * 0.47 / 262) : Math.min(W * 0.84 / 470, H * 0.36 / 262); busX = W * (wide ? 0.4 : 0.42); gy = H - Math.max(96, H * (wide ? 0.22 : 0.29)) - SAFE_B; }
        double sx(double u) => busX + (u - pos) * S;
        (double x, double y, double r) btn(int i) { double r = Math.max(27, Math.min(40, Math.min(W, H) * 0.052)); return (r + 14 + i * (r * 2 + 12), H - r - 12 - SAFE_B, r); }

        void arrive()
        {
            atStop = true; v = 0; wait = 0; opened = false; leaving = false; idle = 0; var e = ev;
            switch (e.kind)
            {
                case "stop": Bus.hiss(); say("Zastávka! Ťukni na dveře.", true); kids.Clear(); break;
                case "light": say("Červená. Počkáme.", true); tone(392, 0.25, "soft", 0.12); break;
                case "walk": say(WALK[walk].ask, true); duckT = -1; break;
                case "loons": say("Balónky! Praskni je.", true); break;
                case "heap": say(BuildArt.season == BuildArt.AUTUMN ? "Listí na cestě! Ťukej." : BuildArt.season == BuildArt.WINTER ? "Sníh na cestě! Ťukej." : "Krabice na cestě! Ťukej.", true); break;
                case "goal": Bus.hiss(); say(GOALS[goalKind].here, true); break;
            }
        }
        void go(string text) { atStop = false; ev.done = true; cur++; idle = 0; if (text != null) say(text, true); }
        void openDoor() { opened = true; Bus.hiss(); buzz(15); idle = 0; if (ev.kind == "stop") { say("Nastupujeme!", true); } else outT = 0.5; }
        void board(int i)
        {
            var e = ev; if (kids.Any(k => k.seat == i + 100)) return; idle = 0; int seat = aboard++; kids.Add(new Kid { e = e.kids[i], x = 158 + i * 92, y = FEET, k = 0, seat = i + 100, tx = seat }); popSound(440 + seat * 60);
        }
        void horn() { press[0] = 1; Bus.honk(); hopV = 120; buzz(20); if (atStop && ev.kind == "walk" && duckT < 0) { duckT = 0; idle = 0; var d = ANIMALS.FirstOrDefault(a => a.e == WALK[walk].a); if (d != null) setTimeout(() => animalSound(d), 350); } }
        public override void down(double x, double y, int id)
        {
            if (won >= 0) { burst(x, y, "#ffd12e", 8, 200); return; }
            for (int i = 0; i < 3; i++) { var b = btn(i); if (hitR(x, y, b.x, b.y, b.r * 1.15)) { if (i == 0) horn(); else if (i == 1) { press[1] = 1; wipers = !wipers; wipeT = 0; popSound(600); } else { press[2] = 1; bus.lights = !bus.lights; popSound(700); } return; } }
            if (atStop)
            {
                var e = ev; double ux = (x - busX) / S, uy = (y - gy) / S;
                if ((e.kind == "stop" || e.kind == "goal") && !opened) { if (Math.abs(ux - BuildArt.DOOR) < 75 && uy > -250 && uy < 60) openDoor(); else if (ux > -240 && ux < 240 && uy > -260) { hopV = 90; popSound(330); idle = 9; } return; }
                if (e.kind == "stop" && opened) { int best = -1; double bd = 95; for (int i = 0; i < e.kids.Count; i++) if (!kids.Any(k => k.seat == i + 100)) { double d = Math.hypot(ux - (158 + i * 92), uy - (FEET - 55)); if (d < bd) { bd = d; best = i; } } if (best < 0 && Math.abs(ux - BuildArt.DOOR) < 45 && uy < 30) best = Enumerable.Range(0, e.kids.Count).Where(i => !kids.Any(k => k.seat == i + 100)).DefaultIfEmpty(-1).First(); if (best >= 0) board(best); return; }
                if (e.kind == "walk" && duckT < 0 && (wide ? ux > 190 && uy > -120 : ux > 60 && uy > -60 && uy < 110)) { horn(); return; }
                if (e.kind == "light") { hopV = 60; return; }
                if (e.kind == "loons") { int b = -1; double bd = 1e9; for (int i = 0; i < 5; i++) if ((popped >> i & 1) == 0) { var l = loon(i); double d = Math.hypot(x - l.x, y - l.y); if (d < bd) { bd = d; b = i; } } if (b >= 0 && bd < 78 * S) { var l = loon(b); popped |= 1 << b; burst(l.x, l.y, loons[b].c, 14, 260); noise(0.07, 0.3, 1800); popSound(420 + b * 70); buzz(15); idle = 0; if (popped == 31) { chime(); go("Paráda! Jedeme dál."); } } return; }
                if (e.kind == "heap") { if (Math.hypot(ux - heapX, uy + 50) < 150) { heapLeft = Math.max(0, Math.ceil(heapLeft - 0.01) - 1); burst(busX + heapX * S, gy - 50 * S, BuildArt.season == BuildArt.AUTUMN ? "#f0832c" : BuildArt.season == BuildArt.WINTER ? "#ffffff" : "#e0a468", 18, 300); noise(0.16, 0.2, 1300); popSound(360 + (4 - heapLeft) * 80); buzz(15); idle = 0; if (heapLeft <= 0) { chime(); go("Hotovo! Cesta je volná."); } } return; }
                return;
            }
            held.Add(id);
        }
        double heapX => wide ? 330 : 268;
        (double x, double y) loon(int i) { var l = loons[i]; return (W * l.u + Math.sin(t * 0.9 + i * 2) * 12 * S, H * 0.1 + (gy - 60 * S - H * 0.1) * l.v + Math.sin(t * 1.5 + i) * 9 * S); }
        public override void up(int id) { held.Remove(id); }

        public override void update(double dt)
        {
            for (int i = 0; i < 3; i++) press[i] = Math.max(0, press[i] - dt * 4); idle += dt; var e = ev;
            bus.hop += hopV * dt; hopV -= 700 * dt; if (bus.hop <= 0) { bus.hop = 0; hopV = 0; }
            bool drive = held.Count > 0 && !atStop && won < 0;
            if (drive) idle = 0;
            if (!atStop && e != null)
            {
                if (passing(e.kind)) { if (pos >= e.at) { bool snow = BuildArt.season == BuildArt.WINTER; switch (e.kind) {
                    case "rain": rainT = 1; go(snow ? "Sněží! Zapni stěrače." : "Prší! Zapni stěrače."); break;
                    case "sun": rainT = 0; if (rain > 0.1) { if (!snow) bow = 1; go(snow ? "Už nesněží. Jedeme dál!" : "Už neprší. Podívej, duha!"); } else go(null); setTimeout(() => wipers = false, 1200); break;
                    case "tunnel": go(bus.lights ? "Tunel! Jedeme skrz." : "Tunel! Rozsviť světla."); darkAsk = tunB + 300; break;
                    case "dark": go(bus.lights ? null : "Je večer. Rozsviť světla!"); darkAsk = pos + 2200; break;
                    default: splash = 0; go("Šplouch!"); bus.hop = Math.max(bus.hop, 7); hopV = 110; noise(0.5, 0.3, 900); for (int i = 0; i < 26; i++) particles.Add(new Particle { x = busX + (152 + rand(-50, 50)) * S, y = gy - 6 * S, vx = rand(-260, 260) * S, vy = rand(-460, -180) * S, life = 0.9, g = 900 * S, size = rand(6, 14) * S, color = i % 3 == 0 ? "#c79a6c" : "#a97b50" }); break; } e = ev; } }
                double lim = Math.sqrt(2 * BRAKE * Math.max(0, stopAt() - pos)); if (drive) { v = Math.min(VMAX, v + 300 * dt); lim = Math.max(lim, 42); } else v = Math.max(0, v - 330 * dt); v = Math.min(v, lim);
                double was = pos; pos += v * dt; double sa = stopAt(); if (pos >= sa - 1.5) { pos = sa; if (cur < evs.Count && !passing(evs[cur].kind)) arrive(); }
                bus.spin += (pos - was) / BuildArt.WR; if (v > 60 && (int)(t * 9) != (int)((t - dt) * 9)) bus.hop = Math.max(bus.hop, 1.6);
                engine(drive);
            }
            bool halt = atStop && (e?.kind == "stop" || e?.kind == "goal"); double q = Math.min(1, dt * 7); bus.stop += ((halt && !leaving ? 1 : 0) - bus.stop) * q; bus.blinkers = halt && !leaving; bus.door += ((opened && !leaving ? 1 : 0) - bus.door) * q; bus.tilt += ((drive ? -0.012 : 0) - bus.tilt) * Math.min(1, dt * 5);
            rain += (rainT - rain) * Math.min(1, dt * 1.6); if (rainT == 0) bow = Math.max(0, bow - dt * 0.16); if (wipers) { wipeT += dt; bus.wiper += dt * 6; if ((int)(wipeT * 6 / Math.PI) != (int)((wipeT - dt) * 6 / Math.PI)) noise(0.12, 0.05, 1500); } else bus.wiper += (Math.round(bus.wiper / (Math.PI * 2)) * Math.PI * 2 - bus.wiper) * q;
            for (int i = 0; i < 5; i++) if (bus.seats[i] != null) bus.pop[i] = Math.min(1, bus.pop[i] + dt * 3);
            bell = Math.max(0, bell - dt); if (splash >= 0) splash += dt * 0.9;
            if (atStop && won < 0)
            {
                wait += dt;
                if (e.kind == "light" && wait > 3.2) { chime(); go("Zelená! Jedeme."); }
                else if (e.kind == "walk" && duckT >= 0) { duckT += dt; if (duckT > 2.1) go(WALK[walk].thanks); }
                else if (e.kind == "stop" && opened)
                {
                    foreach (var k in kids) if (k.k >= 0 && k.k < 1) { k.k += dt / 0.8; if (k.k >= 1) { int s = (int)k.tx; bus.seats[s] = k.e; bus.pop[s] = 0; mallet(392 * Math.pow(2, new[] { 0, 2, 4, 5, 7 }[s] / 12.0)); say(Bus.nameOf(k.e) + "!", true); var a = ANIMALS.FirstOrDefault(z => z.e == k.e); if (a != null) animalSound(a); bus.hop = 5; } }
                    if (!leaving && kids.Count == e.kids.Count && kids.All(k => k.k >= 1)) { leaving = true; wait = 0; } if (leaving && wait > 1.1) { if (!bus.seats.Contains(null)) go("Všichni jedou! Hurá!"); else go("Jedeme dál!"); }
                }
                else if (e.kind == "goal" && opened)
                {
                    if (count < 5) { outT -= dt; if (outT <= 0) { outT = 1.05; string w = bus.seats[count]; bus.seats[count] = null; kids.Add(new Kid { e = w, walk = true, x = BuildArt.DOOR, y = 6, k = 0, tx = -190 + count * 95 }); count++; if (count == 1) kids.RemoveAll(k => !k.walk); say(NUM[count], true); mallet(392 * Math.pow(2, new[] { 0, 2, 4, 5, 7 }[count - 1] / 12.0)); } }
                    else if (kids.All(k => !k.walk || k.k >= 1)) { if (goalKind == "school") { bell = 2.4; for (int i = 0; i < 12; i++) tone(i % 2 == 0 ? 1568 : 1318.5, 0.3, "bell", 0.09, 0, i * 0.14); } else if (goalKind == "zoo") { var z = ANIMALS.FirstOrDefault(q2 => q2.e == "🐘"); if (z != null) setTimeout(() => animalSound(z), 500); } else if (goalKind == "beach") noise(1.6, 0.1, 700); say(GOALS[goalKind].end, true); Debug.Log("Bublinky: ride " + goalKind + " done"); win(); }
                }
            }
            foreach (var k in kids) if (k.walk) k.k = Math.min(1, k.k + dt / 0.9);
        }
        double stopAt() { for (int i = cur; i < evs.Count; i++) if (!passing(evs[i].kind)) return evs[i].at; return pos + 1000; }
        double puff; void engine(bool on) { puff -= 0.016; if (on && puff <= 0) { puff = v < 200 ? 0.16 : 0.22; tone(62 + v * 0.07, 0.24, "soft", 0.05, 58 + v * 0.07); if (Math.random() < 0.5) particles.Add(new Particle { x = busX - 235 * S, y = gy - 40 * S, vx = -60, vy = -20, life = 0.7, g = -40, size = rand(7, 13), color = "rgba(255,255,255,.6)" }); } }

        public override void draw()
        {
            double k = S, cam = pos * S, far = gy - 66 * k;
            cachedLayer("scene", "busway" + BuildArt.season, BuildArt.tripSky); bool eve = BuildArt.season == BuildArt.EVENING;
            // the sun hides while it rains
            if (eve) BuildArt.moon(W * 0.62, Math.max(60, H * 0.12), Math.min(W, H) * 0.06); else sunFace(W * 0.62, Math.max(64, H * 0.13) - rain * H * 0.34, Math.min(W, H) * 0.055); if (rain > 0.02) { ctx.globalAlpha = rain; vfill(0, 0, W, far, "#8fa9c9", "#cfdeea"); ctx.globalAlpha = 1; } BuildArt.rainbow(W * 0.5, far - 40 * k, Math.min(W * 0.42, far * 0.8), Math.min(1, bow * 2));
            for (int i = 0; i < 5; i++) { double x = wrap(i * W * 0.29 - cam * 0.05 - t * 5, W * 1.44) - W * 0.2; cloud(x, H * (0.11 + i * 37 % 4 * 0.05), Math.min(W, H) * (0.05 + i % 2 * 0.018) * (1 + rain * 0.5), eve ? "rgba(255,215,235,.55)" : rain > 0.5 ? "#dfe8f5" : "#ffffff"); }
            double school = evs[evs.Count - 1].at, schoolX = busX + (school - pos) * S * 0.72 + (wide ? 190 * k : 20 * k); bool free(double x) => !evs.Any(z => (z.kind == "light" || z.kind == "goal") && Math.abs(x - sx(z.at) - 220 * k) < 230 * k) && (x < sx(tunA) - 160 * k || x > sx(tunB) + 160 * k);
            BuildArt.town(far, k, cam, schoolX, 440 * k, seed);
            if (schoolX < W + 440 * k) { double sway = bell > 0 ? Math.sin(t * 40) * 0.004 : 0; treePic(4, schoolX - 336 * k, far + 8 * k, 1.2 * k); treePic(1, schoolX + 336 * k, far + 8 * k, 1.2 * k); ctx.save(); ctx.translate(schoolX, far + 5 * k); ctx.rotate(sway); BuildArt.goal(goalKind, 0, 0, Math.min(1.12 * k, far / 390), won >= 0 ? 1 : 0); ctx.restore(); }
            BuildArt.street(gy, k, cam); BuildArt.lamps(gy, k, cam, free);
            BuildArt.nightfall(far, k, cam, schoolX, 440 * k, seed, gy, free); BuildArt.lampGlow(gy, k, cam, free);
            if (splashAt < 1e8) BuildArt.puddle(sx(splashAt) + 152 * k, gy - 2 * k, k, splash); BuildArt.tunnelBack(sx(tunA), sx(tunB), gy, k);
            foreach (var e in evs) if (e.kind == "light") { double x = sx(e.at); if (x > -W * 0.6 && x < W * 1.6) BuildArt.trafficLight(x + 268 * k, gy - 44 * k, 1.0 * k, e.done ? 2 : e == ev && atStop && wait > 2.4 ? 1 : 0); }
            if (won < 0 && ev?.kind == "walk") ducks(sx(ev.at));
            if (won < 0 && ev?.kind == "heap") BuildArt.heap(sx(ev.at) + heapX * k, gy + 8 * k, k * (wide ? 1 : 0.8), heapLeft);
            BuildArt.bus(bus, busX, gy, S); BuildArt.tunnelFront(sx(tunA), sx(tunB), gy, k, bus.lights ? 1 : 0);
            // everybody who waits, gets on or gets off stands on the pavement in front of the bus
            foreach (var e in evs) if (e.kind == "stop") { double x = sx(e.at); if (x < -W || x > W * 1.8) continue; double side = 158 + e.kids.Count * 92; BuildArt.busStop(x + (side + 86) * k, gy + (FEET - 14) * k, k); BuildArt.busStopSign(x + (wide ? side + 226 : e.kids.Count > 1 ? 204 : 262) * k, gy + (FEET - (wide ? 8 : 22)) * k, k * 0.95); for (int i = 0; i < e.kids.Count; i++) if (!e.done && !(e == ev && kids.Any(z => z.seat == i + 100))) { double near = Math.abs(x - busX) < W * 0.7 ? 0.5 + 0.5 * Math.sin(t * 5 + i) : 0; animal(e.kids[i], x + (158 + i * 92) * k, gy + (FEET - Math.abs(Math.sin(t * 3 + i * 1.3)) * 5) * k, 112 * k, near); } }
            foreach (var c in kids)
            {
                if (c.walk) { double q = Ease.S(c.k), jump = won >= 0 ? Math.abs(Math.sin(won * 5 + c.tx)) * 26 : Math.sin(Math.min(1, c.k) * Math.PI) * 34; animal(c.e, busX + Ease.L(BuildArt.DOOR, c.tx, q) * k, gy + (Ease.L(-20, FEET + 6, q) - jump) * k, Ease.L(76, 112, q) * k, won >= 0 ? 1 : 0.3); }
                else if (c.k < 1 && atStop) { double q = Ease.S(c.k); animal(c.e, busX + Ease.L(c.x, BuildArt.DOOR, Math.min(1, q * 1.25)) * k, gy + (Ease.L(FEET, -46, q) - Math.sin(q * Math.PI) * 46) * k, Ease.L(112, 74, q) * k, 1); }
            }
            bool inside = pos > tunA - 330 && pos < tunB + 60; dry += ((inside ? 0 : 1) - dry) * 0.12; BuildArt.rain(rain * dry); BuildArt.falling((rain > 0.1 ? 0.6 : 0.45) * dry, cam);
            if (won < 0 && atStop && ev.kind == "loons") for (int i = 0; i < 5; i++) if ((popped >> i & 1) == 0) { var l = loon(i); double q = easeBack(Math.min(1, wait * 2.2 - i * 0.15)); if (q > 0) BuildArt.balloon(l.x, l.y, S * 0.95 * q, loons[i].c); }
            if (won < 0) controls();
        }
        static double wrap(double x, double m) => (x % m + m) % m;
        static void animal(string e, double x, double feet, double s, double wave) { flat(x, feet, s * 0.32, s * 0.06, "rgba(60,50,40,.22)"); Toon.animal(e, x, feet - s * 0.49, s, wave); }
        static void treePic(int c, double x, double y, double s) => BuildArt.treeAt(c, x, y, s);
        void ducks(double x)
        {
            for (int i = 0; i < 4; i++)
            {
                double q = Math.max(0, duckT - 0.35 - i * 0.12), s = (i == 0 ? 84 : 52) * S, u = wide ? 300 + i * 62 - (i > 0 ? 6 : 0) : 262 - i * 50 - (i > 0 ? 14 : 0), w = duckT < 0 ? Math.sin(t * 2 + i) * 6 : q * 260, y = (wide ? 14 : 62) + (duckT >= 0 ? q * 130 : 0), hop = Math.abs(Math.sin(t * (duckT >= 0 ? 16 : 5) + i)) * (duckT >= 0 ? 12 : 4);
                Toon.animal(i == 0 ? WALK[walk].a : WALK[walk].b, x + (u + w) * S, gy + (y - hop) * S - s * 0.5, s, duckT >= 0 ? 1 : 0.1);
            }
        }
        void controls()
        {
            string need = atStop && ev.kind == "walk" && duckT < 0 ? "horn" : rain > 0.4 && rainT > 0 && !wipers ? "wipe" : pos < darkAsk && !bus.lights ? "lamp" : null;
            for (int i = 0; i < 3; i++)
            {
                var b = btn(i); double r = b.r * (1 - press[i] * 0.12); bool hot = i == 0 && need == "horn" || i == 1 && need == "wipe" || i == 2 && need == "lamp"; if (hot) Bus.ring(b.x, b.y, r * 1.25); Bus.button(b.x, b.y, r, i == 0 ? "#ff6b5c" : i == 1 ? (wipers ? "#1f8fe0" : "#5cc0f5") : bus.lights ? "#ffb21f" : "#a9b4d0"); ctx.save(); ctx.translate(b.x, b.y); ctx.scale(r / 40, r / 40);
                if (i == 0) { shape("#ffffff", -17, -6, -7, -6, 9, -17, 9, 17, -7, 6, -17, 6); foreach (var q in new[] { 9.0, 16.0 }) { ctx.beginPath(); ctx.arc(9, 0, q, -0.7, 0.7); ctx.lineWidth = 4; ctx.lineCap = "round"; ctx.strokeStyle = "#ffffff"; ctx.stroke(); } }
                else if (i == 1) { ctx.beginPath(); ctx.arc(0, 15, 28, Math.PI * 1.17, Math.PI * 1.83); ctx.lineWidth = 4; ctx.lineCap = "round"; ctx.strokeStyle = "#ffffff"; ctx.stroke(); double w = wipers ? Math.sin(bus.wiper) * 0.7 : 0.45; line("#ffffff", 5, 0, 16, Math.sin(w) * 27, 16 - Math.cos(w) * 27); flat(0, 16, 5, 5, "#ffffff"); }
                else { ctx.beginPath(); ctx.arc(-3, 0, 14, Math.PI * 0.5, Math.PI * 1.5); ctx.closePath(); ctx.fillStyle = "#ffffff"; ctx.fill(); foreach (var y in new[] { -10.0, 0.0, 10.0 }) line("#ffffff", 4, 5, y, 18, y + y * 0.3); }
                ctx.restore(); if (hot && idle > 1.5) Bus.tapHand(b.x, b.y);
            }
            // the pedal: only a hint, the whole picture drives
            double pr = Math.max(38, Math.min(62, Math.min(W, H) * 0.085)), px = W - pr - 18, py = H - pr - 14 - SAFE_B;
            if (!atStop) { bool on = held.Count > 0; double k = on ? 0.92 : 1 + Math.sin(t * 4) * 0.04; if (!on) Bus.ring(px, py, pr * 1.15); Bus.button(px, py, pr * k, on ? "#2aa653" : "#3ed05a"); shape("#ffffff", px - pr * 0.28, py - pr * 0.42, px + pr * 0.46, py, px - pr * 0.28, py + pr * 0.42); if (!on && idle > 3) BuildArt.hand(px + 4, py + 8 + Math.sin(t * 3) * 3); }
            else if (ev.kind == "loons") { if (idle > 2.5) { int i = Enumerable.Range(0, 5).FirstOrDefault(z => (popped >> z & 1) == 0); var l = loon(i); Bus.tapHand(l.x, l.y); } }
            else if (ev.kind == "heap") { double x = busX + heapX * S, y = gy - 45 * S; Bus.ring(x, y, 60 * S); if (idle > 2) Bus.tapHand(x, y); }
            else if ((ev.kind == "stop" || ev.kind == "goal") && !opened) { double x = busX + BuildArt.DOOR * S, y = gy - 120 * S; Bus.ring(x, y, 44 * S); if (idle > 2.5) Bus.tapHand(x, y); }
            else if (ev.kind == "stop" && opened && idle > 2.5) { int i = Enumerable.Range(0, ev.kids.Count).Where(z => !kids.Any(q => q.seat == z + 100)).DefaultIfEmpty(-1).First(); if (i >= 0) Bus.tapHand(busX + (158 + i * 92) * S, gy + (FEET - 45) * S); }
        }
        /// <summary>For pictures and tests: s = at the first stop with an open door, l = the traffic light, d = somebody crossing, b = balloons, h = the heap, t = in the tunnel, p = the puddle, r = in the rain, e = at the end.
        /// A digit behind it picks the ride, for example e5.</summary>
        public override void debug(string a)
        {
            string want = new Dictionary<char, string> { { 's', "stop" }, { 'l', "light" }, { 'd', "walk" }, { 'b', "loons" }, { 'h', "heap" }, { 't', "tunnel" }, { 'p', "puddle" }, { 'r', "rain" }, { 'g', "" } }.TryGetValue(a[0], out var w) ? w : "goal"; int seat = 0; if (a.Length > 1 && int.TryParse(a.Substring(1), out int n)) for (int i = 0; i < 300; i++) { tunA = tunB = splashAt = 1e9; loons.Clear(); plan(n); if (want == "" || evs.Any(e => e.kind == want)) break; }
            if (want == "" || !evs.Any(e => e.kind == want)) return;
            while (cur < evs.Count && ev.kind != want) { foreach (var e in ev.kids) { bus.seats[seat] = e; bus.pop[seat++] = 1; } aboard = seat; ev.done = true; cur++; }
            if (want == "rain") { pos = ev.at + 1; rainT = rain = 1; go("Prší! Zapni stěrače."); wipers = true; bus.lights = true; } else if (want == "tunnel") { pos = tunA + 330; bus.lights = true; go("Tunel! Jedeme skrz."); } else if (want == "puddle") pos = ev.at - 60; else { pos = ev.at; arrive(); if (a[0] == 's' || a[0] == 'e') { openDoor(); bus.door = 1; bus.stop = 1; } }
        }
    }

    /// <summary>Písnička: a big bus where every part does something and sings its verse of The Wheels on the Bus; the whole song comes at the end.
    /// The sung verses are in Resources/Music/bus (not in the repository, like all recorded tracks); without them the synthesizer plays the tune.</summary>
    public sealed class BusSongSite : Site
    {
        static readonly int[] NOTES = { 0, 3, 3, 3, 3, 5, 7, 5, 3, 4, 2, 0, 7, 5, 3, 0, 3, 3, 3, 3, 5, 7, 5, 3, 4, 0, 0, 3 };
        static readonly double[] LEN = { 0.5, 1, 0.5, 0.5, 1, 1, 1, 1, 2, 1, 1, 2, 1, 1, 2, 0.5, 1, 0.5, 0.5, 1, 1, 1, 1, 2, 2, 1.5, 0.5, 3 }, C = { 261.63, 293.66, 329.63, 349.23, 392, 440, 493.88, 523.25 };
        const double BEAT = 0.3164, VERSE = 10.12, INTRO = 5.0; const int PARTS = 6;
        // which verse a part sings, and which part moves in each verse of the whole song
        static readonly int[] SUNG = { 0, 3, 1, 2, 4, 7 }, MOVES = { 0, 2, 3, 1, 4, 5, 5, 5 }; static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioClip song; bool waiting; double waited; int verse;
        static AudioClip clip(string name) { if (!clips.TryGetValue(name, out var c)) { c = Resources.Load<AudioClip>("Music/bus/" + name); if (c != null && c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData(); clips[name] = c; } return c; }
        public static void unload() { foreach (var c in clips.Values) if (c != null) c.UnloadAudioData(); clips.Clear(); }
        /// <summary>The recording may still be loading: the part starts together with it.</summary>
        void begin(string name) { song = clip(name); waiting = song != null; waited = 0; Synth.I?.StopGroup("bussong"); } static readonly string[] WORDS = { "Kola se točí dokola!", "Dveře: otevřít, zavřít!", "Stěrače: šup, šup, šup!", "Klakson dělá tú tú tú!", "Světla blikají: blik, blik!", "Zvířátka skáčou: hop, hop!" };
        BusLook bus; double S, bx, gy, T = -1, rain, hopV, wave; int part = -1, note, found; bool all; double[] on = new double[PARTS];
        public override double show => 6;
        public override void start() { Bus.quiet = true; bus = BusLook.load(); bus.driver = Bus.DRIVERS[(round + 1) % 4]; bus.seats = Bus.crew(5, bus.driver).ToArray(); for (int i = 0; i < 5; i++) bus.pop[i] = 1; foreach (int v in SUNG) clip("v" + v); say("Ťukej na autobus!", true); }
        public override void layout() { S = Math.min(W * 0.93 / 480, (H - TOP) * 0.66 / 262); bx = W * 0.5; gy = Math.min(H - 70 - SAFE_B, H * 0.5 + 160 * S + 20); }
        (double x, double y) spot(int p) => p == 0 ? (BuildArt.BW0, -37) : p == 1 ? (BuildArt.DOOR, -120) : p == 2 ? (133, -176) : p == 3 ? (184, -100) : p == 4 ? (-188, -246) : (BuildArt.seatX(2), -176);
        int hit(double x, double y)
        {
            if (y > 25 || y < -290 || Math.abs(x) > 262) return -1;
            if (y < -210) return 4; if (Math.hypot(x - BuildArt.BW0, y + 37) < 56 || Math.hypot(x - BuildArt.BW1, y + 37) < 54) return 0;
            if (x > 200 && y < -66) return 4; if (x > 109 && y < -142) return 2; if (Math.abs(x - BuildArt.DOOR) < 31) return 1; if (x > 109) return 3; if (y < -140) return 5; return x > -10 && y < -92 ? 1 : 0;
        }
        void whole() { all = true; T = 0; note = 0; verse = part = -1; begin("all"); say("A teď celá písnička!", true); }
        void finish()
        {
            T = -1; idle = 0; song = null; part = -1; if (all) { all = false; win(); return; }
            found = on.Count(z => z > 0); if (found == PARTS) whole(); else if (found == 3) say("Co ještě umí autobus?", true);
        }
        void sing(int p)
        {
            part = p; T = 0; note = 0; all = false; begin("v" + SUNG[p]); idle = 0; if (on[p] == 0) on[p] = 0.01; say(WORDS[p], true); buzz(15); effect(p, song == null); if (song != null) popSound(440 + p * 50);
        }
        void effect(int p, bool loud = true)
        {
            var c = spot(p); double x = bx + c.x * S, y = gy + c.y * S; burst(x, y, "#ffd12e", 10, 220);
            if (p == 3) hopV = 150; else if (p == 0) hopV = 130; if (!loud) return;
            if (p == 1) Bus.hiss(); else if (p == 3) Bus.honk(); else if (p == 5) { int i = (int)(Math.random() * 5); var a = ANIMALS.FirstOrDefault(z => z.e == bus.seats[i]); if (a != null) animalSound(a); } else if (p == 2) noise(0.3, 0.1, 1600);
        }
        public override void down(double x, double y, int id)
        {
            if (all && won < 0) { int q = hit((x - bx) / S, (y - gy) / S); if (q >= 0) { effect(q, false); popSound(440 + q * 50); return; } }
            if (all || won >= 0) { burst(x, y, "#ffd12e", 8, 200); hopV = Math.max(hopV, 80); return; }
            int p = hit((x - bx) / S, (y - gy) / S); if (p < 0) { popSound(300 + x / W * 400); return; } if (p == part && T >= 0) { effect(p, song == null); popSound(440 + p * 50); return; } sing(p);
        }
        public override void update(double dt)
        {
            idle += dt; bus.hop += hopV * dt; hopV -= 800 * dt; if (bus.hop <= 0) { bus.hop = 0; hopV = 0; } for (int i = 0; i < PARTS; i++) if (on[i] > 0) on[i] = Math.min(1, on[i] + dt * 3);
            bool play = T >= 0;
            if (play && waiting)
            {
                waited += dt; if (song.loadState == AudioDataLoadState.Loaded) { waiting = false; Synth.I?.PlayClip(song, 0.85, "bussong"); } else if (song.loadState == AudioDataLoadState.Failed || waited > 4) { waiting = false; song = null; }
            }
            else if (play && song != null)
            {
                if (!Synth.soundOn) Synth.I?.StopGroup("bussong"); double was = T; T += dt; if (all) { int v = (int)Math.floor((T - INTRO) / VERSE); if (v != verse && v >= 0 && v < 8) { verse = v; part = MOVES[v]; if (v < 6) say(v == 4 ? WORDS[4] : WORDS[part], true); } if (T > INTRO + VERSE * 8) part = -2; }
                int b0 = (int)(was / BEAT / 2), b1 = (int)(T / BEAT / 2); if (b1 != b0) { hopV = Math.max(hopV, 60); if (b1 % 2 == 0) { var c = spot(part >= 0 ? part : b1 / 2 % PARTS); noteFloat(bx + c.x * S, gy + (c.y - 40) * S, KINDS[b1 / 2 % KINDS.Length].color); } }
                if (T > song.length + 0.25) finish();
            }
            else if (play)
            {
                T += dt; double at = 0; for (int i = 0; i < note; i++) at += LEN[i] * BEAT; int n = all ? NOTES.Length : 15;
                if (note < n && T >= at + 0.35)
                {
                    double f = C[NOTES[note]], b = LEN.Take(note).Sum(); tone(f, 1.2, "marimba", 0.34); tone(f * 2, 0.6, "bell", 0.045); tone(f, 0.5, "pluck", 0.09); if (LEN[note] >= 1) { bool dom = note >= 9 && note <= 11 || note >= 24 && note <= 26; tone((dom ? 130.81 : 174.61), 0.6, "pluck", 0.13); }
                    hopV = Math.max(hopV, 70); if (note % 2 == 0) { var c = spot(all ? note / 2 % PARTS : part); noteFloat(bx + c.x * S, gy + (c.y - 40) * S, KINDS[note % KINDS.Length].color); } note++;
                }
                if (note >= n && T > at + 1.1) finish();
            }
            play = T >= 0; bool is_(int p) => play && !waiting && (part == p || all && (song == null || part < 0)) || won >= 0; double q = Math.min(1, dt * 8), beat = Math.max(0, T - (song != null ? 0 : 0.35)) / BEAT;
            if (is_(0)) { bus.spin += dt * 9; wave += dt * 260; } bus.door += ((is_(1) && beat % 4 < 2 ? 1 : 0) - bus.door) * q; if (is_(2) && won < 0) { bus.wiper += dt * Math.PI / BEAT / 2; } else bus.wiper += (Math.round(bus.wiper / (Math.PI * 2)) * Math.PI * 2 - bus.wiper) * q; rain += ((is_(2) && won < 0 ? 0.8 : 0) - rain) * Math.min(1, dt * 3);
            bus.stop += ((is_(1) ? 1 : 0) - bus.stop) * q; bus.blinkers = is_(4); bus.lights = is_(4) && t * 2.4 % 1 > 0.5; bus.tilt = is_(5) ? Math.sin(beat * Math.PI / 2) * 0.016 : bus.tilt * 0.9;
        }
        public override void draw()
        {
            cachedLayer("scene", "bussong", () => { BuildArt.season = 0; double m = Math.min(W, H); vfill(0, 0, W, H, "#4fbcff", "#e2f7ff"); glow(W * 0.8, H * 0.1, m * 0.5, m * 0.4, "255,255,255", 0.6); }); sunFace(W * 0.62, Math.max(64, H * 0.13), Math.min(W, H) * 0.055, won >= 0 ? 1 : 0); for (int i = 0; i < 4; i++) cloud(((i * W * 0.36 + t * 5) % (W * 1.44)) - W * 0.2, H * (0.13 + i * 37 % 4 * 0.05), Math.min(W, H) * (0.05 + i % 2 * 0.018)); BuildArt.town(gy - 66 * S * 0.9, S * 0.9, (wave + 150) * S); BuildArt.street(gy, S * 0.9, (wave + 150) * S); bool hop = T >= 0 && (part == 5 || all && (song == null || part < 0)) || won >= 0; var keep = bus.pop.ToArray(); if (hop) for (int i = 0; i < 5; i++) bus.pop[i] = 0.62 + 0.38 * Math.abs(Math.sin(t * 5 + i * 0.9));
            BuildArt.bus(bus, bx, gy, S); for (int i = 0; i < 5; i++) bus.pop[i] = keep[i]; BuildArt.rain(rain);
            // six little notes fill up
            double r = Math.max(13, Math.min(20, Math.min(W, H) * 0.028)), x0 = W / 2 - 2.5 * r * 2.7, y0 = H - r - 14 - SAFE_B; rrect(ctx, x0 - r * 1.7, y0 - r * 1.35, r * 2.7 * 5 + r * 3.4, r * 2.7, r * 1.35); ctx.fillStyle = "rgba(255,255,255,.9)"; ctx.fill();
            for (int i = 0; i < PARTS; i++) { double x = x0 + i * r * 2.7, k = on[i] > 0 ? easeBack(on[i]) : 1; string c = on[i] > 0 ? new[] { "#ff5a4e", "#ff9a3d", "#ffc21a", "#3cc46e", "#3d8bff", "#a066ff" }[i] : "#d5dcec"; flat(x, y0, r * k, r * k, c); flat(x - r * 0.2, y0 + r * 0.35, r * 0.28, r * 0.22, "#ffffff", -0.3); line("#ffffff", r * 0.16, x + r * 0.03, y0 + r * 0.32, x + r * 0.03, y0 - r * 0.45); line("#ffffff", r * 0.2, x + r * 0.03, y0 - r * 0.42, x + r * 0.4, y0 - r * 0.22); }
            if (T < 0 && won < 0) { int p = Array.FindIndex(on, z => z == 0); if (p >= 0) { var c = spot(p); double x = bx + c.x * S, y = gy + c.y * S; Bus.ring(x, y, (p == 0 ? 48 : 36) * S); if (idle > 3) Bus.tapHand(x, y); } }
        }
        public override void debug(string a) { int p = a[0] - 'a'; if (p < PARTS) { sing(p); T = 1.2; } else { for (int i = 0; i < PARTS; i++) on[i] = 1; whole(); } }
    }

    /// <summary>Autobusová dílna: wash the bus, pump its tyres, fill the tank, choose a colour and stickers, and off it goes. Colour and stickers stay for the other games.</summary>
    public sealed class BusGarageSite : Site
    {
        sealed class Blob { public double x, y, r, a = 1, foam; public int k; }
        BusLook bus; readonly List<Blob> dirt = new List<Blob>(); double S, bx, gy, slide = 1, hopV, press, fuel, done, away, pause, gx, gy2, stepT; int step, pid = -1; double px, py; bool drag, hooked; int pick_ = -1; readonly double[] shown = { 1, 0.15, 0.15 };
        static readonly string[] ASK = { "Autobus je špinavý. Umyjeme ho!", "Nafoukneme pneumatiky! Ťukej na pumpu.", "Natankujeme! Dej hadici k nádrži.", "Jakou bude mít barvu?", "Nalepíme samolepky!", "Hotovo! Ťukni, ať vyjede." };
        const double CAPX = -186, CAPY = -68; static readonly (double, double)[] AUTO = { (-62, -65), (-10, -65), (180, -114), (30, -65), (-196, -112) };
        public override double show => 4.5;
        public override void start()
        {
            bus = new BusLook { driver = Bus.DRIVERS[(round + 2) % 4] }; bus.air[0] = bus.air[1] = 0.1; var c = new[] { (-190, -200), (-115, -150), (-150, -95), (-60, -190), (-40, -100), (30, -160), (0, -60), (95, -110), (190, -100), (-80, -60), (130, -215) }; int k = 0; foreach (var (x, y) in c) dirt.Add(new Blob { x = x + rand(-8, 8), y = y + rand(-6, 6), r = rand(27, 37), k = k++ }); say(ASK[0], true);
        }
        public override void layout() { S = Math.min(area.w * 0.95 / 480, area.h * 0.7 / 262); bx = area.cx; gy = area.y + area.h * (wide ? 0.86 : 0.76); }
        (double x, double y) at(double x, double y) => (bx + x * S, gy + y * S);
        void next() { step++; stepT = 0; idle = 0; drag = false; pid = -1; chime(); sparkleSound(); burst(bx, gy - 120 * S, "#ffd12e", 18, 300); if (step < 6) say(ASK[step], true); }
        (double x, double y, double s) slot(int i, int n) { var r = Build.tray; if (n == 1) return (r.cx, r.cy, Math.min(r.w / 130, r.h / 170)); int cols = wide ? 2 : 6, rows = n / cols; double cw = r.w / cols, ch = r.h / rows; return (r.x + cw * (i % cols + 0.5), r.y + ch * (i / cols + 0.5), Math.min(cw / 78, ch / 90)); }
        (double x, double y, double r) ok => (area.x + area.w - 54, Math.min(H - 60 - SAFE_B, area.y + area.h - 50), 40);
        void pumpIt() { press = 1; int i = bus.air[0] < 1 ? 0 : 1; noise(0.22, 0.2, 1900); tone(200 + bus.air[i] * 260, 0.2, "sine", 0.14, 320 + bus.air[i] * 260); bus.air[i] = Math.min(1, bus.air[i] + 0.3); idle = 0; hopV = 50; if (bus.air[i] >= 1) { boingSound(); var c = at(i == 0 ? BuildArt.BW0 : BuildArt.BW1, -37); burst(c.x, c.y, "#ffffff", 14, 240); if (i == 1) pause = 0.8; } }
        void paint(int i) { bus.col2 = BuildArt.BUS_COLORS[i]; bus.reveal = 0.01; idle = 0; noise(0.7, 0.14, 3200); popSound(420 + i * 60); }
        void stick(int k, double x, double y) { if (bus.stickers.Count > 9) bus.stickers.RemoveAt(0); bus.stickers.Add(new BusLook.Sticker { k = k, x = x, y = y, s = 0.05 }); mallet(392 * Math.pow(2, new[] { 0, 2, 4, 5, 7, 9, 11, 12 }[bus.stickers.Count % 8] / 12.0)); var c = at(x, y); burst(c.x, c.y, "#ffd12e", 10, 200); idle = 0; }
        public override void down(double x, double y, int id)
        {
            if (won >= 0 || slide > 0.3 || pause > 0) return; px = x; py = y; idle = 0; var o = ok;
            if ((step == 3 || step == 4) && hitR(x, y, o.x, o.y, o.r * 1.25)) { finishColor(); next(); return; }
            if (step == 0 || step == 2) { if (!hooked) { drag = true; pid = id; popSound(500); } }
            else if (step == 1) { var c = slot(0, 1); if (Build.tray.has(x, y) || Math.hypot(x - at(BuildArt.BW0, -37).x, y - at(0, -37).y) < 70 * S || Math.hypot(x - at(BuildArt.BW1, -37).x, y - at(0, -37).y) < 70 * S) pumpIt(); }
            else if (step == 3 || step == 4) { for (int i = 0; i < 6; i++) { var c = slot(i, 6); if (Math.abs(x - c.x) < 42 * c.s && Math.abs(y - c.y) < 48 * c.s) { if (step == 3) { finishColor(); paint(i); } else { pick_ = i; pid = id; gx = x; gy2 = y; drag = true; popSound(480 + i * 40); } return; } } }
            else if (step == 5) { step = 6; Bus.honk(); say("Šťastnou cestu!", true); }
        }
        void finishColor() { if (bus.col2 != null) { bus.col = bus.col2; bus.col2 = null; bus.reveal = 0; } }
        public override void move(double x, double y, int id)
        {
            if (!drag || id != pid) return; double d = Math.hypot(x - px, y - py), ox = (px - bx) / S, oy = (py - gy) / S; px = x; py = y; idle = 0;
            if (step == 0)
            {
                double ux = (x - bx) / S, uy = (y - gy) / S; bool rub = false; double lx = ux - ox, ly = uy - oy, l2 = Math.max(1e-6, lx * lx + ly * ly);
                // the whole stroke counts, so that a quick swipe does not jump over the mud
                foreach (var b in dirt) { if (b.a <= 0) continue; double q = Math.max(0, Math.min(1, ((b.x - ox) * lx + (b.y - oy) * ly) / l2)); if (Math.hypot(ox + lx * q - b.x, oy + ly * q - b.y) >= b.r + 34) continue; b.a -= Math.min(d / S, 130) / 260; b.foam = 1; rub = true; if (b.a <= 0) { b.a = 0; popSound(500 + b.k * 45); var c = at(b.x, b.y); burst(c.x, c.y, "#dff4ff", 12, 200); } }
                if (rub && Math.random() < 0.25) { noise(0.09, 0.07, 2400); particles.Add(new Particle { x = x + rand(-20, 20), y = y, vx = rand(-60, 60), vy = rand(-90, -20), life = 0.9, g = -30, size = rand(8, 16), color = "rgba(255,255,255,.85)" }); }
            }
            else if (step == 2) { var c = at(CAPX, CAPY); if (Math.hypot(x - c.x, y - c.y) < 66 * Math.max(S, 0.9)) { hooked = true; drag = false; mallet(523); buzz(25); } }
        }
        public override void up(int id)
        {
            if (id != pid) return; pid = -1; bool was = drag; drag = false;
            if (step == 4 && was && pick_ >= 0) { double ux = (px - bx) / S, uy = (py - gy) / S; if (ux > -215 && ux < 215 && uy > -232 && uy < -46 && (ux < 104 || uy < 0)) stick(pick_, ux, uy < -140 && ux > 112 ? -120 : uy); else { var a = AUTO[bus.stickers.Count % AUTO.Length]; stick(pick_, a.Item1, a.Item2); } } pick_ = -1;
        }
        public override void update(double dt)
        {
            idle += dt; stepT += dt; press = Math.max(0, press - dt * 5); if (slide > 0) { double w = slide; slide = Math.max(0, slide - dt / 1.5); bus.spin += (Ease.S(w) - Ease.S(slide)) * 700 / BuildArt.WR; if (slide == 0) { Bus.hiss(); idle = 0; } }
            bus.hop += hopV * dt; hopV -= 700 * dt; if (bus.hop <= 0) { bus.hop = 0; hopV = 0; } foreach (var s in bus.stickers) s.s = Math.min(1, s.s + dt * 4); foreach (var b in dirt) if (b.a <= 0) b.foam = Math.max(0, b.foam - dt * 0.8);
            if (bus.col2 != null && bus.reveal < 1) { bus.reveal = Math.min(1, bus.reveal + dt * 1.4); var c = at(-240 + 480 * bus.reveal, -rand(60, 220)); if (Math.random() < 0.7) particles.Add(new Particle { x = c.x, y = c.y, vx = rand(-40, 60), vy = rand(-60, 20), life = 0.7, g = 40, size = rand(8, 18), color = bus.col2 }); if (bus.reveal >= 1) { finishColor(); sparkleSound(); hopV = 90; } }
            if (pause > 0) { pause -= dt; if (pause <= 0) next(); return; }
            if (step == 0 && dirt.All(b => b.a <= 0)) { pause = 1.1; say("Krásně čistý!", true); }
            if (step == 2 && hooked) { double w = fuel; fuel = Math.min(1, fuel + dt / 2.6); if ((int)(w * 9) != (int)(fuel * 9)) { tone(180 + fuel * 260, 0.16, "sine", 0.16, 260 + fuel * 260); buzz(8); } if (fuel >= 1 && w < 1) { pause = 0.7; } }
            if (step > 2 && hooked) hooked = false;
            if (step == 6) { away += dt * (0.4 + away * 1.6); bus.spin += dt * (4 + away * 12); bus.lights = true; if (away > 1.25) { step = 7; bus.save(); win(); } }
        }
        public override void draw()
        {
            double fl = gy - 60 * S; cachedLayer("scene", "busgarage", () => BuildArt.garage(fl)); double x = bx - Ease.S(slide) * (W * 0.8 + 260 * S) + (won >= 0 ? 0 : away * away * W * 0.8);
            if (won >= 0) { double q = Ease.S(won * 1.4); x = bx - (1 - q) * (W * 0.8 + 250 * S); bus.hop = Math.max(bus.hop, Math.abs(Math.sin(won * 6)) * 12); bus.lights = false; }
            flat(bx, gy + 4 * S, 285 * S, 30 * S, "rgba(255,255,255,.18)"); BuildArt.bus(bus, x, gy, S); double ox = x, k = S;
            foreach (var b in dirt)
            {
                double cx = ox + b.x * k, cy = gy + (b.y - bus.hop) * k; if (b.a > 0) { ctx.globalAlpha = 0.35 + b.a * 0.6; BuildArt.mud(cx, cy, b.r * k, b.k); ctx.globalAlpha = 1; }
                if (b.foam > 0) { ctx.globalAlpha = Math.min(1, b.foam); for (int i = 0; i < 6; i++) { double a = i * 1.05 + b.k; BuildArt.bubble(cx + Math.cos(a) * b.r * 0.6 * k, cy + Math.sin(a) * b.r * 0.5 * k, (9 + i * 37 % 9) * k * (1.3 - b.a * 0.5)); } ctx.globalAlpha = 1; }
            }
            if (step == 2) { var c = at(CAPX, CAPY); flat(c.x, c.y, 17 * k, 17 * k, "#3a3350"); flat(c.x, c.y, 13 * k, 13 * k, hooked ? "#2f2a44" : "#ffffff"); if (!hooked) { flat(c.x, c.y, 6 * k, 6 * k, "#3cc46e"); Bus.ring(c.x, c.y, 34 * k); } gauge(at(120, -288)); }
            if (won < 0) shelf(); pips();
        }
        void gauge((double x, double y) c) { double w = 230 * S, h = 34 * S; c.y = Math.max(c.y, TOP + h); rrect(ctx, c.x - w / 2, c.y - h / 2, w, h, h / 2); ctx.fillStyle = "#ffffff"; ctx.fill(); rrect(ctx, c.x - w / 2 + 5 * S, c.y - h / 2 + 5 * S, w - 10 * S, h - 10 * S, h / 2); ctx.fillStyle = "#d5dcec"; ctx.fill(); if (fuel > 0.02) { rrect(ctx, c.x - w / 2 + 5 * S, c.y - h / 2 + 5 * S, Math.max(h - 10 * S, (w - 10 * S) * fuel), h - 10 * S, h / 2); ctx.fillStyle = fuel < 0.35 ? "#ff6b5c" : fuel < 0.7 ? "#ffc21a" : "#3cc46e"; ctx.fill(); } }
        void hose(double x0, double y0, double x1, double y1, string c) { foreach (var (w, q) in new[] { (12.0, Toon.deep(c, 0.25)), (7.0, c) }) { ctx.beginPath(); ctx.moveTo(x0, y0); ctx.bezierCurveTo(x0 - 60, y0 + 140 * S, x1 - 80 * S, Math.max(y0, y1) + 90 * S, x1, y1); ctx.lineWidth = w * Math.max(0.7, S); ctx.lineCap = "round"; ctx.strokeStyle = q; ctx.stroke(); } }
        void shelf()
        {
            if (slide > 0 || step > 4) { if (step == 5) { var c = at(0, -110); Bus.ring(c.x, c.y, 80 * S); if (idle > 2.5) Bus.tapHand(c.x, c.y); } return; }
            var r = Build.tray; rrect(ctx, r.x, r.y + 5, r.w, r.h, 24); ctx.fillStyle = "rgba(43,35,64,.18)"; ctx.fill(); rrect(ctx, r.x, r.y, r.w, r.h, 24); ctx.fillStyle = "rgba(255,253,247,.95)"; ctx.fill(); var one = slot(0, 1); double g = Math.min(1, idle % 2.8 / 1.6), q = Ease.S(g);
            switch (step)
            {
                case 0: if (drag) BuildArt.sponge(px, py - 10, 1.15 * Math.max(0.8, S)); else { BuildArt.sponge(one.x, one.y + Math.sin(t * 2.4) * 3, one.s); if (idle > 2.5 && pause <= 0) { var b = dirt.FirstOrDefault(z => z.a > 0); if (b != null) { var c = at(b.x, b.y); BuildArt.hand(Ease.L(one.x, c.x, q), Ease.L(one.y, c.y, q)); } } } break;
                case 1: { int i = bus.air[0] < 1 ? 0 : 1; var c = at(i == 0 ? BuildArt.BW0 : BuildArt.BW1, -14); hose(one.x, one.y + 30 * one.s, c.x, c.y, "#ff6b5c"); BuildArt.pump(one.x, one.y, one.s, press); if (pause <= 0) Bus.ring(at(i == 0 ? BuildArt.BW0 : BuildArt.BW1, -37).x, at(0, -37).y, 50 * S); if (idle > 2) Bus.tapHand(one.x, one.y - 40 * one.s); } break;
                case 2: { var c = at(CAPX, CAPY); double s = Math.max(0.9, S) * 0.95, x = hooked ? c.x + 38 * s : drag ? px : one.x, y = hooked ? c.y : drag ? py : one.y; hose(r.cx, r.y + r.h - 20, x + 28 * s, y + 40 * s, "#5b6785"); BuildArt.nozzle(x, y, drag || hooked ? s : one.s); if (idle > 2.5 && !hooked && !drag) BuildArt.hand(Ease.L(one.x, c.x, q), Ease.L(one.y, c.y, q)); } break;
                case 3: for (int i = 0; i < 6; i++) { var c = slot(i, 6); BuildArt.pot(c.x, c.y + Math.sin(t * 2.2 + i) * 2, c.s * 0.95, BuildArt.BUS_COLORS[i]); } check(3.5); if (idle > 4 && stepT < 8) { var c = slot(0, 6); Bus.tapHand(c.x, c.y); } break;
                case 4: for (int i = 0; i < 6; i++) if (!(drag && pick_ == i)) { var c = slot(i, 6); BuildArt.sticker(i, c.x, c.y + Math.sin(t * 2.2 + i) * 2, 29 * c.s); } if (drag && pick_ >= 0) BuildArt.sticker(pick_, px, py, 24 * Math.max(0.9, S)); check(5); break;
            }
        }
        void check(double after) { var o = ok; Bus.button(o.x, o.y, o.r, "#3ed05a"); line("#ffffff", 8, o.x - 16, o.y + 1, o.x - 4, o.y + 13, o.x + 17, o.y - 12); if (idle > after && stepT > 8 - after * 0.5 && !drag) { Bus.ring(o.x, o.y, o.r * 1.2); Bus.tapHand(o.x, o.y); } }
        void pips() { if (won >= 0) return; double r = 7 * Math.max(1, U), x = area.cx - r * 6; for (int i = 0; i < 5; i++) flat(x + i * r * 3, area.y + area.h + (wide ? -14 : -2), r, r, i < step ? "#3cc46e" : i == step ? "#ffffff" : "rgba(255,255,255,.45)"); }
        /// <summary>For pictures: a to f = the step, g = driving off; capital letters leave everything ready to finish.</summary>
        public override void debug(string a)
        {
            slide = 0; int st = a[0] - 'a'; if (st > 0) foreach (var b in dirt) b.a = b.foam = 0; else for (int i = 0; i < 5; i++) { dirt[i].a = i < 3 ? 0 : 0.5; dirt[i].foam = 1; }
            if (st > 1) bus.air[0] = bus.air[1] = 1; else if (st == 1) bus.air[0] = 1; if (st == 2) { hooked = true; fuel = 0.4; } step = st; if (st == 3) { bus.col2 = "#3d8bff"; bus.reveal = 0.4; } if (st >= 4) { stick(0, -62, -65); stick(1, -10, -65); stick(2, 180, -114); stick(3, -140, -112); stick(4, -60, -190); stick(5, 30, -112); } if (st < 6) say(ASK[st], true);
        }
    }
}
