using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Bublinky.G;
using static Bublinky.PetArt;
using static Bublinky.Scenes;

namespace Bublinky
{
    /// <summary>Telefon: dial a number or pick an animal and talk to it, answer when it calls, a parrot that repeats the child in a
    /// funny voice, and a phone to decorate. The talks are scripted; nothing the child says leaves the device.</summary>
    public sealed class Phone : Game
    {
        const double TAU = Math.PI * 2;
        /// <summary>True while somebody talks or listens: the music would be in the way.</summary>
        public static bool quiet;

        sealed class Friend { public string e, key; public double pitch; public string sky, ground; public Line hello; }
        static Friend F(string e, string key, string cz, string sk, double pitch, string sky, string ground) => new Friend { e = e, key = key, pitch = pitch, sky = sky, ground = ground, hello = new Line("ahoj_" + key, $"Ahoj! Tady je {cz}.", $"Ahoj! Tu je {sk}.") };
        static readonly Friend[] FRIENDS = {
            F("🐻", "medved", "medvídek", "medvedík", 0.9, "#ffe3a8", "#ff9d5c"), F("🐰", "kralik", "králíček", "králiček", 1.65, "#bfe9ff", "#7fd45c"),
            F("🐶", "pes", "pejsek", "psík", 1.1, "#ffd0dc", "#c98a5a"), F("🐱", "kocka", "kočička", "mačička", 1.45, "#d9ccff", "#ff9fc4"),
            F("🐸", "zaba", "žabka", "žabka", 1, "#c4f3e2", "#4fbf8a"), F("🐵", "opice", "opička", "opička", 1.3, "#fff0a6", "#63c95a"),
            F("🐄", "krava", "kravička", "kravička", 0.95, "#c9ecff", "#8bd455"), F("🐘", "slon", "slon", "slon", 0.87, "#ffe0c2", "#e0b56a") };

        // ---------- what the animals say ----------
        static Line L(string key, string cz, string sk) => new Line(key, cz, sk);
        /// <summary>An open question and what the animal says to any answer.</summary>
        static readonly (Line ask, Line re)[] TALKS = {
            (L("jaksemas", "Jak se máš?", "Ako sa máš?"), L("radost", "To mám radost!", "To mám radosť!")),
            (L("codelas", "Co dnes děláš?", "Čo dnes robíš?"), L("skvele", "To zní skvěle!", "To znie skvele!")),
            (L("barva", "Jakou máš nejradši barvu?", "Akú máš najradšej farbu?"), L("krasna", "Ta je krásná!", "Tá je krásna!")),
            (L("pocitej", "Počítej se mnou: jedna, dvě, tři!", "Počítaj so mnou: jeden, dva, tri!"), L("vyborne", "Výborně! Ty umíš počítat!", "Výborne! Ty vieš počítať!")),
            (L("pisnicka", "Zazpíváš mi písničku?", "Zaspievaš mi pesničku?"), L("krasne", "To bylo krásné!", "To bolo krásne!")),
            (L("smich", "Umíš se smát nahlas? Hahaha!", "Vieš sa nahlas smiať? Hahaha!"), L("legrace", "Hihihi! To je legrace!", "Hihihi! To je zábava!")),
            (L("kdo", "Kdo je tam s tebou?", "Kto je tam s tebou?"), L("pozdrav", "Pozdravuj ode mě!", "Pozdravuj odo mňa!")),
        };
        /// <summary>A question with two pictures to tap.</summary>
        static readonly (Line ask, string a, Line ra, string b, Line rb)[] PICKS = {
            (L("obed", "Co si dáme k jídlu?", "Čo si dáme na jedenie?"), "🍌", L("banan", "Mňam, banán!", "Mňam, banán!"), "🍓", L("jahoda", "Mňam, jahoda!", "Mňam, jahoda!")),
            (L("hracka", "S čím si budeme hrát?", "S čím sa budeme hrať?"), "⚽", L("mic", "Hurá, míč! Kopni!", "Hurá, lopta! Kopni!"), "🎈", L("balonek", "Hurá, balónek! Ten letí!", "Hurá, balónik! Ten letí!")),
            (L("vylet", "Čím pojedeme na výlet?", "Čím pôjdeme na výlet?"), "🚗", L("auto", "Autem! Brm, brm!", "Autom! Brm, brm!"), "🚀", L("raketa", "Raketou až ke hvězdám!", "Raketou až ku hviezdam!")),
            (L("host", "Koho pozveme na oslavu?", "Koho pozveme na oslavu?"), "🐧", L("tucnak", "Tučňáka! Ten umí tančit!", "Tučniaka! Ten vie tancovať!"), "🐢", L("zelva", "Želvičku! Přijde pomaličku.", "Korytnačku! Príde pomaličky.")),
            (L("svacina", "Na co máš chuť?", "Na čo máš chuť?"), "🍦", L("zmrzlina", "Zmrzlina! Ta studí!", "Zmrzlina! Tá studí!"), "🍎", L("jablko", "Jablíčko! Křup, křup!", "Jabĺčko! Chrum, chrum!")),
        };
        static readonly Line SOUND = L("zvuk", "Umíš dělat jako já?", "Vieš robiť ako ja?"), SOUND_RE = L("zvukre", "Přesně takhle!", "Presne takto!"),
            THERE = L("halo", "Haló, jsi tam?", "Haló, si tam?"), BYE = L("papa", "Tak ahoj! Zavolej mi zase!", "Tak ahoj! Zavolaj mi zase!"),
            REPEAT = L("opakuj", "Řekni něco! Já to zopakuju.", "Povedz niečo! Ja to zopakujem."), LAUGH = L("smiesne", "Hahaha! To bylo legrační!", "Hahaha! To bolo smiešne!"), AGAIN = L("esteraz", "Ještě jednou! Ještě jednou!", "Ešte raz! Ešte raz!"), MORE = L("haloo", "Haló! Řekni mi něco!", "Haló! Povedz mi niečo!"), WHO = L("komu", "Komu zavoláme?", "Komu zavoláme?"), WANTS = L("vola", "Někdo ti volá!", "Niekto ti volá!");
        static readonly Line[] NUMS = new[] { ("nula", "nula"), ("jedna", "jeden"), ("dvě", "dva"), ("tři", "tri"), ("čtyři", "štyri"), ("pět", "päť"), ("šest", "šesť"), ("sedm", "sedem"), ("osm", "osem"), ("devět", "deväť") }.Select((x, i) => L("c" + i, x.Item1, x.Item2)).ToArray();

        // ---------- the look of the phone (saved) ----------
        const string PREF = "bublinky-phone";
        static readonly string[] COLORS = { "#8b6cf5", "#ff6fa8", "#2fb4ff", "#ffb21f", "#43c95e", "#ff5f55" }, DECO = { "🌈", "🦋", "⭐", "🌸", "🐞", "🦄" };
        int color, pattern; List<string> deco = new List<string>();
        void load() { var a = PlayerPrefs.GetString(PREF, "0|0|").Split('|'); if (a.Length < 3 || !int.TryParse(a[0], out color) || !int.TryParse(a[1], out pattern)) { color = pattern = 0; return; } color = Mathf.Clamp(color, 0, 5); pattern = Mathf.Clamp(pattern, 0, 3); deco = a[2].Split(',').Where(DECO.Contains).ToList(); }
        void save() { PlayerPrefs.SetString(PREF, color + "|" + pattern + "|" + string.Join(",", deco)); PlayerPrefs.Save(); }

        // ---------- state ----------
        string mode = "dial", number = ""; Friend who = FRIENDS[0]; int lastDigit = -1, lastWho = -1, calls;
        double idle, nextRing, ringT, digitK, wave, happy, listenT, pressK; string pressed = ""; bool listening, incoming, demo; Line said; (string a, string b)? choice; int chosen; double chosenK;
        IEnumerator<Func<bool>> script; Func<bool> until; double gapUntil; int heard0; double playUntil; bool asked, spoke;

        public override void enter(bool demo) { this.demo = demo; load(); mode = "dial"; number = ""; lastDigit = -1; idle = 0; nextRing = rand(22, 32); incoming = false; stopTalk(); layout(); }
        public override void leave() { stopTalk(); Mic.Stop(); quiet = false; }
        public override void resize() { layout(); }
        void stopTalk() { script = null; until = null; Voice.Stop(); Mic.Listen(false); listening = false; choice = null; said = null; quiet = false; asked = false; playUntil = playing = 0; }
        /// <summary>The child has turned the microphone on. It then runs only during calls and with the parrot.</summary>
        bool micWanted;
        void go(string m) { stopTalk(); if (m != "parrot") Mic.Stop(); mode = m; if (m == "parrot" && micWanted && !Mic.On) Mic.Start(); idle = 0; incoming = false; number = ""; lastDigit = -1; }
        void run(IEnumerator<Func<bool>> s) { script = s; until = null; }

        Func<bool> say(Line l) { said = l; Voice.Say(l, who.key, who.pitch); return () => !Voice.Busy; }
        static Func<bool> pause(double sec) { double e = now() / 1000 + sec; return () => now() / 1000 >= e; }
        /// <summary>The child's turn: until it has spoken (microphone on), or for a while (off). A tap on the animal ends it too.</summary>
        Func<bool> listen(double patience)
        {
            listening = true; listenT = 0; heard0 = Mic.Heard; asked = false; Mic.Listen(true); double limit = Mic.On ? patience : 4.2;
            return () => { spoke = Mic.Heard != heard0; bool end = spoke || asked || (listenT > limit && !Mic.Hearing); if (end) { listening = false; Mic.Listen(false); } return end; };
        }

        IEnumerator<Func<bool>> talk()
        {
            yield return pause(0.25); wave = 1; happy = 1.2; voiceOf(who); yield return pause(1.3);
            wave = 1; yield return say(who.hello); yield return pause(0.3);
            var open = shuffle(TALKS); var picks = shuffle(PICKS); int extra = (int)(Math.random() * 2);
            for (int i = 0; i < 2; i++)
            {
                yield return say(open[i].ask); yield return listen(7);
                if (Mic.On && !spoke && !asked && i == 0) { yield return say(THERE); yield return listen(6); }
                happy = 1.6; chime(); yield return pause(0.25); yield return say(open[i].re); yield return pause(0.35);
                if (i == 1) break;
                var p = picks[0]; yield return say(p.ask); choice = (p.a, p.b); chosen = -1; double t0 = now();
                yield return () => chosen >= 0 || now() - t0 > 15000;
                if (chosen < 0) chosen = 0;
                happy = 1.8; yield return pause(0.5); yield return say(chosen == 0 ? p.ra : p.rb); yield return pause(0.4); choice = null;
                if (extra == 1) { yield return say(SOUND); voiceOf(who); yield return pause(1.6); yield return listen(7); happy = 1.5; yield return say(SOUND_RE); yield return pause(0.3); }
            }
            wave = 1; yield return say(BYE); yield return pause(0.5);
            finish();
        }
        static void voiceOf(Friend f) { var a = ANIMALS.FirstOrDefault(x => x.e == f.e); if (a != null) animalSound(a); }
        void finish() { go("dial"); hangTone(); calls++; confetti(3); if (calls % 2 == 0 && !demo) setTimeout(() => { if (inGame && Is("phone")) reward(); }, 500); }
        static void hangTone() { tone(480, 0.16, "soft", 0.14); tone(380, 0.24, "soft", 0.14, 0, 0.18); }

        IEnumerator<Func<bool>> calling() { for (int i = 0; i < 2; i++) { tone(440, 0.55, "sine", 0.13); tone(480, 0.55, "sine", 0.1); yield return pause(1.25); } popSound(620); mode = "talk"; if (micWanted) Mic.Start(); var s = talk(); while (s.MoveNext()) yield return s.Current; }
        void call(Friend f) { go("calling"); who = f; quiet = true; lastWho = Array.IndexOf(FRIENDS, f); run(calling()); }
        void ringIn() { var f = pick(FRIENDS.Where((x, i) => i != lastWho).ToArray()); go("ring"); who = f; incoming = true; ringT = 0; quiet = true; lastWho = Array.IndexOf(FRIENDS, f); }
        void take() { incoming = false; mode = "talk"; if (micWanted) Mic.Start(); popSound(620); run(talk()); }

        // ---------- the parrot ----------
        const int EFFECTS = 8; int effect, worn, rounds, bored; double flap, spin, playing;
        static void squawk() { tone(950, 0.1, "sawtooth", 0.07, 1500); tone(1500, 0.16, "sawtooth", 0.07, 700, 0.11); }
        void trick() { flap = 1.3; if (spin <= 0) spin = 1; }
        IEnumerator<Func<bool>> repeat(int e)
        {
            worn = e; said = null; yield return pause(0.12);
            double len = Mic.Play(e); playing = len; playUntil = now() / 1000 + len; yield return () => now() / 1000 >= playUntil - 0.02; playing = 0; yield return pause(0.15);
        }
        /// <summary>first = what to repeat before listening again: -1 nothing, otherwise a funny voice.</summary>
        IEnumerator<Func<bool>> parrot(int first)
        {
            if (first >= 0) { var r = repeat(first); while (r.MoveNext()) yield return r.Current; flap = 1; worn = effect; }
            else if (rounds == 0) { squawk(); trick(); yield return pause(0.5); yield return sayParrot(REPEAT); }
            while (true)
            {
                heard0 = Mic.Heard; listening = true; Mic.Listen(true); double t0 = now();
                yield return () => Mic.Heard != heard0 || !Mic.On || (now() - t0 > 14000 && !Mic.Hearing && bored < 3);
                listening = false; Mic.Listen(false); if (!Mic.On) yield break;
                if (Mic.Heard == heard0) { bored++; squawk(); trick(); yield return pause(0.5); yield return sayParrot(MORE); yield return pause(0.2); continue; }
                bored = 0; rounds++; var r = repeat(effect); while (r.MoveNext()) yield return r.Current;
                flap = 1.2; burst(scr.x + scr.w / 2, scr.y + scr.h * 0.3, "#ffd12e", 10, 220);
                if (rounds % 3 == 0)
                {   // a surprise: once more in a voice the child did not choose
                    trick(); squawk(); yield return pause(0.6); int e = (effect + 1 + (int)(Math.random() * (EFFECTS - 1))) % EFFECTS; r = repeat(e); while (r.MoveNext()) yield return r.Current; worn = effect; flap = 1;
                }
                else if (rounds % 3 == 1) { yield return sayParrot(rounds % 2 == 1 ? LAUGH : AGAIN); }
                else { squawk(); trick(); yield return pause(0.5); }
                yield return pause(0.25);
                if (rounds == 6 && !demo) { reward(); yield return pause(3); }
            }
        }
        Func<bool> sayParrot(Line l) { said = l; Voice.Say(l, "papagaj", 1.35); return () => !Voice.Busy; }
        /// <summary>Repeats the last thing again, or only shows off when nothing has been said yet.</summary>
        void again(int e)
        {
            trick(); if (Mic.State == 1) return; bool can = Mic.On && Mic.Heard > 0; Voice.Stop(); listening = false; Mic.Listen(false); playUntil = playing = 0;
            if (can) run(parrot(e)); else { squawk(); if (Mic.On) run(parrot(-1)); }
        }

        // ---------- layout ----------
        struct Rc { public double x, y, w, h; public Rc(double x, double y, double w, double h) { this.x = x; this.y = y; this.w = w; this.h = h; } public bool has(double px, double py) => px >= x && px <= x + w && py >= y && py <= y + h; }
        Rc body, scr, pad, tabs; bool wide; double bez;
        static readonly string[] TABS = { "dial", "friends", "parrot", "look" };
        void layout()
        {
            wide = W > H * 1.15; bool low = H < 520; double by = wide && low ? 8 : TOP + 4, bh = H - by - 10 - SAFE_B, left = wide && low ? 74 : 12, right = wide && low ? 134 : 12;
            double bw = wide ? Math.min(W - left - right, bh * 2) : Math.min(W - 16, bh * 0.68); body = new Rc(left + (W - left - right - bw) / 2, by, bw, bh);
            bez = Math.min(bw, bh) * 0.045; double g = bez * 0.7, x = body.x + bez, y = body.y + bez, w = bw - bez * 2, h = bh - bez * 2;
            if (wide) { double tw = Math.min(h * 0.235, w * 0.13), sw = (w - tw - g * 2) * 0.52; scr = new Rc(x, y, sw, h); pad = new Rc(x + sw + g, y, w - sw - tw - g * 2, h); tabs = new Rc(x + w - tw, y, tw, h); }
            else { double th = Math.min(h * 0.12, w * 0.22), sh = (h - th - g * 2) * 0.45; scr = new Rc(x, y, w, sh); pad = new Rc(x, y + sh + g, w, h - sh - th - g * 2); tabs = new Rc(x, y + h - th, w, th); }
        }
        Rc tab(int i) => wide ? new Rc(tabs.x, tabs.y + tabs.h * i / 4 + 3, tabs.w, tabs.h / 4 - 6) : new Rc(tabs.x + tabs.w * i / 4 + 3, tabs.y, tabs.w / 4 - 6, tabs.h);

        sealed class Btn { public string id; public double x, y, r; }
        static Btn B(string id, double x, double y, double r) => new Btn { id = id, x = x, y = y, r = r };
        List<Btn> grid(string[] ids, int cols, Rc a, double fill = 0.44)
        {
            int rows = (ids.Length + cols - 1) / cols; double cw = Math.min(a.w / cols, a.h / rows * 1.35), ch = Math.min(a.h / rows, cw * 1.2), r = Math.min(cw, ch) * fill, x0 = a.x + (a.w - cw * cols) / 2, y0 = a.y + (a.h - ch * rows) / 2;
            return ids.Select((id, i) => B(id, x0 + cw * (i % cols + 0.5 + (i / cols == rows - 1 ? (rows * cols - ids.Length) / 2.0 : 0)), y0 + ch * (i / cols + 0.5), r)).ToList();
        }
        Rc part(double a, double b) => new Rc(pad.x, pad.y + pad.h * a, pad.w, pad.h * (b - a));
        static readonly string[] KEYS = { "n1", "n2", "n3", "n4", "n5", "n6", "n7", "n8", "n9", "del", "n0", "call" }, WHOS = Enumerable.Range(0, 8).Select(i => "w" + i).ToArray(), FX = Enumerable.Range(0, EFFECTS).Select(i => "e" + i).ToArray();
        int friendCols => pad.w > pad.h * 1.3 ? 4 : pad.w > pad.h * 0.8 ? 3 : 2;
        List<Btn> buttons()
        {
            double cx = pad.x + pad.w / 2, cy = pad.y + pad.h / 2, k = Math.min(pad.w, pad.h);
            switch (mode)
            {
                case "dial": return grid(KEYS, 3, pad, 0.45);
                case "friends": return grid(WHOS, friendCols, pad, 0.46);
                case "calling": return new List<Btn> { B("hang", cx, cy, k * 0.2) };
                case "ring": return new List<Btn> { B("take", cx - pad.w * 0.23, cy, Math.min(pad.w * 0.2, k * 0.26)), B("hang", cx + pad.w * 0.25, cy, Math.min(pad.w * 0.15, k * 0.19)) };
                case "talk":
                    if (choice != null) { double r = Math.min(pad.w * 0.22, pad.h * 0.27); return new List<Btn> { B("o0", cx - pad.w * 0.25, pad.y + pad.h * 0.36, r), B("o1", cx + pad.w * 0.25, pad.y + pad.h * 0.36, r), B("hang", cx, pad.y + pad.h * 0.84, k * 0.13) }; }
                    return new List<Btn> { B("mic", cx, pad.y + pad.h * 0.36, k * 0.23), B("hang", cx, pad.y + pad.h * 0.84, k * 0.13) };
                case "parrot": { var l = grid(FX, 4, part(0.5, 1), 0.46); l.Insert(0, B("mic", cx, pad.y + pad.h * 0.25, Math.min(pad.w * 0.2, pad.h * 0.2))); return l; }
                default: { var l = grid(new[] { "k0", "k1", "k2", "k3", "k4", "k5" }, 6, part(0, 0.3), 0.42); l.AddRange(grid(new[] { "v0", "v1", "v2", "v3" }, 4, part(0.32, 0.62), 0.42)); l.AddRange(grid(DECO.Select((_, i) => "s" + i).ToArray(), 6, part(0.66, 1), 0.45)); return l; }
            }
        }

        // ---------- playing ----------
        public override void down(double x, double y, int id)
        {
            idle = 0;
            for (int i = 0; i < 4; i++) if (tab(i).has(x, y)) { if (mode == "ring" || mode == "calling" || mode == "talk") hangTone(); go(TABS[i]); popSound(420 + i * 70); press("t" + i); if (mode == "friends") say2(WHO); if (mode == "parrot") { quiet = true; rounds = bored = 0; worn = effect; squawk(); trick(); } return; }
            Btn best = null; double bd = 1e9; foreach (var b in buttons()) { double d = Math.hypot(x - b.x, y - b.y) - b.r * 1.12; if (d < 0 && d < bd) { bd = d; best = b; } }
            if (best != null) { press(best.id); tap(best); return; }
            if (scr.has(x, y))
            {
                happy = 1; wave = 1; burst(x, y, "#ffd12e", 5, 160); if (mode == "parrot") { again((worn + 1) % EFFECTS); return; }
                if (mode == "talk" && listening) asked = true; else if (mode == "ring") take(); else if (!Voice.Busy && playUntil == 0 && mode != "calling") voiceOf(who);
            }
        }
        void press(string id) { pressed = id; pressK = 1; }
        void say2(Line l) { said = l; Voice.Say(l, "deti", 1.15); }
        void tap(Btn b)
        {
            int n = b.id.Length > 1 && char.IsDigit(b.id[1]) ? b.id[1] - '0' : 0;
            switch (b.id)
            {
                case "del": number = number.Length > 0 ? number.Substring(0, number.Length - 1) : ""; lastDigit = -1; tone(300, 0.12, "soft", 0.14, 220); return;
                case "call": { int sum = number.Sum(c => c - '0'); call(number == "" ? pick(FRIENDS) : FRIENDS[(sum + 7) % 8]); return; }
                case "hang": hangTone(); go("dial"); return;
                case "take": take(); return;
                case "mic": mic(); return;
            }
            switch (b.id[0])
            {
                case 'n': if (number.Length >= 6) number = ""; number += n; lastDigit = n; digitK = 0; mallet(261.63 * Math.pow(2, new[] { -1, 0, 2, 4, 5, 7, 9, 11, 12, 14 }[n] / 12.0)); say2(NUMS[n]); return;
                case 'w': popSound(500 + n * 40); call(FRIENDS[n]); return;
                case 'e': popSound(480 + n * 45); effect = worn = n; again(n); return;
                case 'o': if (chosen < 0 && !Voice.Busy) { chosen = n; chosenK = 0; popSound(640 + n * 90); burst(b.x, b.y, "#ffd12e", 14, 240); } return;
                case 'k': color = n; save(); popSound(400 + n * 60); return;
                case 'v': pattern = n; save(); popSound(460 + n * 60); return;
                case 's': { string e = DECO[n]; if (!deco.Remove(e)) { if (deco.Count >= 4) deco.RemoveAt(0); deco.Add(e); sparkleSound(); } else tone(300, 0.12, "soft", 0.14, 220); save(); return; }
            }
        }
        void mic()
        {
            if (Mic.State == 1) return;
            if (Mic.On) { micWanted = false; Mic.Stop(); tone(420, 0.15, "soft", 0.14, 300); if (mode == "parrot") { script = null; listening = false; said = null; } return; }
            micWanted = true; Mic.Start(); popSound(560); if (mode == "talk" && listening) listenT = 0;
        }

        public override void update(double dt)
        {
            guide.until = 0; idle += dt; digitK += dt; chosenK += dt; pressK = Math.max(0, pressK - dt * 5); flap = Math.max(0, flap - dt); spin = Math.max(0, spin - dt * 1.5); wave = Math.max(0, wave - dt * 0.7); happy = Math.max(0, happy - dt);
            double n = now() / 1000; if (playUntil > 0 && n > playUntil) playUntil = 0;
            if (Mic.State >= 3) micWanted = false;
            if (listening) { listenT += dt; Mic.Listen(true); }
            if (mode == "parrot") { quiet = true; if (Mic.On && script == null) run(parrot(-1)); }
            if ((mode == "dial" || mode == "friends") && idle > nextRing && rewardFx == null && !demo) { nextRing = rand(25, 40); ringIn(); }
            if (mode == "ring")
            {
                double b = ringT; ringT += dt; if (ringT < 0.1 && b == 0 || Math.floor(ringT / 2) != Math.floor(b / 2)) { var fs = new[] { 659.25, 783.99, 1046.5, 783.99, 659.25, 1046.5 }; for (int i = 0; i < fs.Length; i++) { tone(fs[i], 0.3, "bell", 0.15, 0, i * 0.13); tone(fs[i] / 2, 0.2, "marimba", 0.13, 0, i * 0.13); } buzz(60); }
                if (ringT > 13) { go("dial"); nextRing = rand(30, 45); }
            }
            if (script != null && (until == null || until())) { var s = script; if (s.MoveNext()) { if (script == s) until = s.Current; } else if (script == s) script = null; }
            if (said != null && !Voice.Busy && !listening && choice == null && mode != "talk") said = mode == "parrot" && Mic.On ? said : null;
        }

        // ---------- drawing ----------
        static void disc(double x, double y, double r, string c)
        {
            flat(x, y + r * 0.13, r, r, "rgba(43,35,64,.22)"); flat(x, y + r * 0.07, r, r, Toon.deep(c, 0.2)); var g = ctx.createLinearGradient(0, y - r, 0, y + r); g.addColorStop(0, shade(c, 0.2)); g.addColorStop(1, c); ctx.beginPath(); ctx.arc(x, y, r * 0.97, 0, TAU); ctx.fillStyle = g; ctx.fill();
            flat(x - r * 0.38, y - r * 0.6, r * 0.24, r * 0.1, "rgba(255,255,255,.55)", -0.5);
        }
        public static void handset(double x, double y, double s, string c, double rot)
        {
            ctx.save(); ctx.translate(x, y); ctx.rotate(rot); ctx.beginPath(); ctx.moveTo(-s * 0.62, s * 0.16); ctx.bezierCurveTo(-s * 0.5, -s * 0.52, s * 0.5, -s * 0.52, s * 0.62, s * 0.16); ctx.lineWidth = s * 0.34; ctx.lineCap = "butt"; ctx.strokeStyle = c; ctx.stroke();
            foreach (var sd in new[] { -1, 1 }) { ctx.save(); ctx.translate(sd * s * 0.62, s * 0.2); ctx.rotate(sd * -0.12); box(-s * 0.25, -s * 0.18, s * 0.5, s * 0.42, s * 0.14, c); ctx.restore(); }
            ctx.restore();
        }
        static void micIcon(double x, double y, double s, string c) { box(x - s * 0.22, y - s * 0.62, s * 0.44, s * 0.78, s * 0.22, c); ctx.beginPath(); ctx.arc(x, y - s * 0.06, s * 0.42, 0.05 * Math.PI, 0.95 * Math.PI); ctx.lineWidth = s * 0.12; ctx.lineCap = "round"; ctx.strokeStyle = c; ctx.stroke(); line(c, s * 0.12, x, y + s * 0.38, x, y + s * 0.6); line(c, s * 0.12, x - s * 0.22, y + s * 0.62, x + s * 0.22, y + s * 0.62); }
        static void txt(string s, double x, double y, double fs, string c, string rim = null) { ctx.font = $"800 {fs}px \"Baloo 2\""; ctx.textAlign = "center"; ctx.textBaseline = "middle"; if (rim != null) { ctx.lineJoin = "round"; ctx.lineWidth = fs * 0.2; ctx.strokeStyle = rim; ctx.strokeText(s, x, y); } ctx.fillStyle = c; ctx.fillText(s, x, y); }
        void patternOn(Rc a, int p, double u, string c)
        {
            if (p == 0) return; int row = 0;
            for (double y = a.y + u * 0.5; y < a.y + a.h + u; y += u, row++) for (double x = a.x + (row % 2) * u * 0.5; x < a.x + a.w + u; x += u)
            {
                mark(x, y, p, u, c);
            }
        }
        static void mark(double x, double y, int p, double u, string c)
        {
            if (p == 1) { flat(x, y, u * 0.16, u * 0.16, c); return; }
            if (p == 2) { starPath(x, y, u * 0.2); ctx.fillStyle = c; ctx.fill(); return; }
            double r = u * 0.1; ctx.beginPath(); ctx.moveTo(x, y + r * 1.7); ctx.bezierCurveTo(x - r * 3.2, y - r * 0.4, x - r * 1.3, y - r * 2.4, x, y - r * 0.8); ctx.bezierCurveTo(x + r * 1.3, y - r * 2.4, x + r * 3.2, y - r * 0.4, x, y + r * 1.7); ctx.closePath(); ctx.fillStyle = c; ctx.fill();
        }
        void still()
        {
            vfill(0, 0, W, H, "#5cc4ff", "#d6f3ff"); for (int i = 0; i < 22; i++) { double r = 14 + (i * 37) % 46; flat((i * 0.271 + 0.05) % 1 * W, (i * 0.417 + 0.1) % 1 * H, r, r, "rgba(255,255,255,.16)"); }
            string c = COLORS[color]; double rr = bez * 2.4; box(body.x, body.y + 8, body.w, body.h, rr, "rgba(43,35,64,.22)"); box(body.x, body.y + 4, body.w, body.h, rr, Toon.deep(c, 0.25)); box(body.x, body.y, body.w, body.h, rr, c);
            ctx.save(); rrect(ctx, body.x, body.y, body.w, body.h, rr); ctx.clip(); patternOn(body, pattern, Math.max(34, bez * 2.6), "rgba(255,255,255,.3)"); ctx.restore();
            box(pad.x, pad.y, pad.w, pad.h, bez * 1.5, "rgba(255,255,255,.28)"); box(scr.x - 4, scr.y - 4, scr.w + 8, scr.h + 8, bez * 1.6, Toon.deep(c, 0.35));
            bool scene = mode != "dial"; bool jungle = mode == "parrot"; string sky = jungle ? "#a8ecd0" : scene ? who.sky : "#fffdf4", gr = jungle ? "#43b86a" : who.ground; ctx.save(); rrect(ctx, scr.x, scr.y, scr.w, scr.h, bez * 1.4); ctx.clip(); vfill(scr.x, scr.y, scr.w, scr.h, shade(sky, 0.35), sky);
            if (scene) { double k = Math.min(scr.w, scr.h); cloud(scr.x + scr.w * 0.12, scr.y + scr.h * 0.4, k * 0.07); cloud(scr.x + scr.w * 0.9, scr.y + scr.h * 0.52, k * 0.08); flat(scr.x + scr.w * 0.2, scr.y + scr.h * 1.1, scr.w * 0.6, scr.h * 0.34, shade(gr, 0.18)); flat(scr.x + scr.w * 0.75, scr.y + scr.h * 1.12, scr.w * 0.62, scr.h * 0.33, gr); if (jungle) foreach (var sd in new[] { -1, 1 }) for (int i = 0; i < 5; i++) { double lx = scr.x + (sd < 0 ? 0 : scr.w), ly = scr.y + scr.h * (0.16 + i * 0.17); flat(lx, ly, k * (0.2 - i % 2 * 0.05), k * 0.06, i % 2 == 0 ? "#2fae62" : "#5fd07f", sd * (0.5 - i * 0.12)); } }
            else patternOn(scr, 1, 46, "rgba(255,190,90,.2)");
            ctx.restore();
        }
        void bubble(string s)
        {
            double fs = Math.max(17, Math.min(34, Math.min(scr.w * 0.075, scr.h * 0.115))), max = scr.w * 0.88; var rows = new List<string>();
            for (; ; fs *= 0.92) { ctx.font = $"800 {fs}px \"Baloo 2\""; rows.Clear(); string cur = ""; foreach (var w in s.Split(' ')) { string q = cur == "" ? w : cur + " " + w; if (cur != "" && ctx.measureText(q).width > max - fs * 1.4) { rows.Add(cur); cur = w; } else cur = q; } rows.Add(cur); if (rows.Count <= 2 || fs < 14) break; }
            double bw = rows.Max(r => ctx.measureText(r).width) + fs * 1.4, bh = rows.Count * fs * 1.15 + fs * 0.7, x = scr.x + (scr.w - bw) / 2, y = scr.y + scr.h * 0.035;
            box(x, y + 4, bw, bh, fs * 0.9, "rgba(43,35,64,.14)"); poly("#fffdf7", 0, scr.x + scr.w / 2 - 11, y + bh - 2, scr.x + scr.w / 2, y + bh + 12, scr.x + scr.w / 2 + 11, y + bh - 2); box(x, y, bw, bh, fs * 0.9, "#fffdf7");
            for (int i = 0; i < rows.Count; i++) txt(rows[i], scr.x + scr.w / 2, y + fs * 0.42 + (i + 0.5) * fs * 1.15, fs, INK);
        }

        void screen()
        {
            double cx = scr.x + scr.w / 2, k = Math.min(scr.w, scr.h);
            if (mode == "dial")
            {
                if (lastDigit >= 0)
                {
                    double p = easeBack(Math.min(1, digitK / 0.35)); string c = KINDS[lastDigit % 6].color; bool two = lastDigit > 0; double fs = k * 0.62 * p, dx = two ? scr.w * 0.27 : scr.w * 0.5; txt(lastDigit.ToString(), scr.x + dx, scr.y + scr.h * 0.43, fs, c, "#ffffff");
                    int cols = lastDigit <= 4 ? 2 : 3, rows = (lastDigit + cols - 1) / cols; double u = Math.min(scr.w * 0.42 / cols, scr.h * 0.62 / Math.max(2, rows));
                    for (int i = 0; i < lastDigit; i++) { double q = Math.max(0, Math.min(1, (digitK - 0.15 - i * 0.09) / 0.25)); if (q > 0) foodArt("🍓", scr.x + scr.w * 0.7 + (i % cols - (cols - 1) / 2.0) * u, scr.y + scr.h * 0.43 + (i / cols - (rows - 1) / 2.0) * u, u * 0.86 * easeBack(q)); }
                }
                else { double s = Math.min(scr.h * 0.74, scr.w * 0.8); Toon.animal(who.e, cx, scr.y + scr.h * 0.79 - s * 0.5, s, wave); }
                double w = Math.min(scr.w * 0.8, k * 1.1), h = scr.h * 0.15, y = scr.y + scr.h * 0.81; box(cx - w / 2, y, w, h, h / 2, "#2f3f5c"); if (number != "") txt(string.Join(" ", number.ToCharArray()), cx, y + h * 0.54, h * 0.82, "#8dffb0"); else for (int i = 0; i < 4; i++) flat(cx + (i - 1.5) * h * 0.9, y + h / 2, h * 0.12, h * 0.12, "rgba(255,255,255,.35)");
                return;
            }
            if (mode == "parrot") { parrotScreen(cx); return; }
            bool text = said != null && mode != "calling"; double top = text || mode != "look" ? 0.24 : 0.06, size = Math.min(scr.h * (0.985 - top), scr.w * 0.72), ay = scr.y + scr.h * 0.985 - size * 0.5;
            double hop = happy > 0 ? Math.abs(Math.sin(t * 9)) * size * 0.05 : 0, sway = mode == "calling" ? 0 : Math.sin(t * 2.2) * 0.02; if (listening) sway += 0.09;
            if (mode == "ring" || mode == "calling") for (int i = 0; i < 3; i++) { double p = (t * 0.7 + i / 3.0) % 1; ctx.beginPath(); ctx.arc(cx, ay - size * 0.12, size * (0.35 + p * 0.5), 0, TAU); ctx.lineWidth = size * 0.03; ctx.strokeStyle = $"rgba(255,255,255,{(1 - p) * 0.85})"; ctx.stroke(); }
            double m = Voice.Mouth; 
            ctx.save(); ctx.translate(cx, ay + size * 0.5 - hop); ctx.rotate(sway + (mode == "ring" ? Math.sin(t * 26) * 0.04 * (ringT % 2 < 0.9 ? 1 : 0) : 0)); Toon.talk = m; Toon.phone = mode == "talk" ? COLORS[color == 0 ? 1 : color] : null; Toon.animal(who.e, 0, -size * 0.5, size, Math.max(wave, mode == "ring" ? 0.8 : 0)); Toon.talk = -1; Toon.phone = null; ctx.restore();
            if (listening) for (int i = 0; i < 3; i++) { double p = Mic.On ? Math.min(1, Mic.Level * 12) : 0.35 + 0.3 * Math.sin(t * 4 - i); ctx.beginPath(); ctx.arc(cx - size * 0.62 - i * size * 0.02, ay - size * 0.1, size * (0.07 + i * 0.075), -0.6, 0.6); ctx.lineWidth = size * 0.028; ctx.lineCap = "round"; ctx.strokeStyle = $"rgba(61,139,255,{0.3 + 0.7 * p})"; ctx.stroke(); }
            if (mode == "calling") bubble(new string('.', 1 + (int)(t * 3) % 3)); else if (mode == "ring") bubble(WANTS.shown); else if (listening && mode == "talk") bubble(Lang.sk ? "Teraz hovor ty!" : "Teď mluv ty!");
            else if (text) bubble(said.shown); else if (mode == "friends") bubble(WHO.shown);
        }
        void parrotScreen(double cx)
        {
            double size = Math.min(scr.h * 0.7, scr.w * 0.8), y = scr.y + scr.h * 0.6, bar = worn == 6 ? scr.y + scr.h * 0.3 : y + size * 0.41, m = playing > 0 ? Math.min(1, Math.max(0, Mic.Mouth) * 1.4) : Voice.Mouth;
            box(scr.x - 20, bar, scr.w + 40, size * 0.055, size * 0.027, "#a8683a"); flat(scr.x + scr.w * 0.2, bar + size * 0.015, scr.w * 0.12, size * 0.007, "rgba(255,255,255,.3)");
            if (worn == 5) for (int i = 0; i < 7; i++) { double p = (t * (0.25 + i % 3 * 0.08) + i * 0.37) % 1, r = size * (0.02 + i % 3 * 0.012); ctx.beginPath(); ctx.arc(cx + size * (0.45 * Math.sin(i * 2.4) + 0.02 * Math.sin(t * 3 + i)), bar - p * size * 1.05, r, 0, TAU); ctx.lineWidth = size * 0.008; ctx.strokeStyle = "rgba(255,255,255,.9)"; ctx.stroke(); }
            if (worn == 7 && playing > 0) for (int i = 0; i < 5; i++) { double p = (t * 0.6 + i * 0.2) % 1, a = i * 1.7; note(cx + size * (0.36 + p * 0.25) * (i % 2 == 0 ? 1 : -1), y - size * (0.1 + p * 0.5) + Math.sin(a + t * 4) * 6, size * 0.07, KINDS[i % 6].color); }
            if (worn == 4 && playing > 0) for (int i = 0; i < 3; i++) { double p = (t * 0.9 + i / 3.0) % 1; ctx.beginPath(); ctx.arc(cx, y - size * 0.05, size * (0.2 + p * 0.55), 0, TAU); ctx.lineWidth = size * 0.02; ctx.strokeStyle = $"rgba(255,255,255,{(1 - p) * 0.8})"; ctx.stroke(); }
            double f = Math.min(1, flap) * (0.55 + 0.45 * Math.sin(t * 26)), sway = playing > 0 ? Math.sin(t * 11) * 0.1 : listening ? 0.12 + Math.sin(t * 2) * 0.03 : Math.sin(t * 2) * 0.04, hop = playing > 0 ? Math.abs(Math.sin(t * 11)) * size * 0.05 : flap > 0 ? Math.min(1, flap) * size * 0.07 : 0, turn = spin > 0 ? (1 - spin) * (1 - spin) * (3 - 2 * (1 - spin)) * TAU : 0;
            ctx.save(); ctx.translate(cx, bar); if (worn == 6) { ctx.translate(0, size * 0.05); ctx.scale(0.8, -0.8); } ctx.rotate(sway); ctx.translate(0, -size * 0.4 - hop); if (turn != 0) ctx.rotate(turn); Toon.talk = m >= 0 ? m : -1; Toon.parrot(0, 0, size, playing > 0 ? 0.25 + 0.25 * Math.sin(t * 22) : f, worn); Toon.talk = -1; ctx.restore();
            if (listening) for (int i = 0; i < 3; i++) { double p = Math.min(1, Mic.Level * 12); ctx.beginPath(); ctx.arc(cx - size * 0.5 - i * size * 0.02, y - size * 0.1, size * (0.07 + i * 0.075), -0.6, 0.6); ctx.lineWidth = size * 0.028; ctx.lineCap = "round"; ctx.strokeStyle = $"rgba(61,139,255,{0.3 + 0.7 * p})"; ctx.stroke(); }
            if (!Mic.On) bubble(Mic.State == 1 ? (Lang.sk ? "Povoľ mi mikrofón…" : "Povol mi mikrofon…") : Mic.State == 3 ? (Lang.sk ? "Mikrofón je zakázaný. Povoľte ho v prehliadači." : "Mikrofon je zakázaný. Povolte ho v prohlížeči.") : Mic.State == 4 ? (Lang.sk ? "Mikrofón tu nefunguje." : "Mikrofon tu nefunguje.") : Lang.sk ? "Ťukni na mikrofón!" : "Ťukni na mikrofon!");
            else if (listening) bubble(Lang.sk ? "Hovor, počúvam!" : "Mluv, poslouchám!"); else if (said != null && Voice.Busy) bubble(said.shown);
        }

        static readonly string[] FXC = { "#a8ecd0", "#ffd0dc", "#ffe3a8", "#c4d3ea", "#ffb547", "#7fd3ff", "#d9ccff", "#ff8fc0" };
        static void note(double x, double y, double s, string c) { flat(x - s * 0.3, y + s * 0.55, s * 0.36, s * 0.27, c, -0.35); line(c, s * 0.16, x, y + s * 0.5, x, y - s * 0.75); line(c, s * 0.22, x, y - s * 0.72, x + s * 0.5, y - s * 0.4); }
        static void fxIcon(int n, double x, double y, double r)
        {
            switch (n)
            {
                case 0: Toon.parrot(x, y + r * 0.34, r * 2, 0, 0, true); return;
                case 1: Toon.face("🐭", x, y, r * 1.45); return;
                case 2: Toon.face("🐻", x, y, r * 1.45); return;
                case 3: line("#6b7890", r * 0.1, x, y - r * 0.5, x, y - r * 0.72); flat(x, y - r * 0.74, r * 0.11, r * 0.11, "#ff453a"); box(x - r * 0.56, y - r * 0.5, r * 1.12, r * 0.98, r * 0.24, "#7f8fab"); box(x - r * 0.44, y - r * 0.36, r * 0.88, r * 0.42, r * 0.16, "#2f3f5c"); foreach (var sd in new[] { -1, 1 }) flat(x + sd * r * 0.2, y - r * 0.15, r * 0.11, r * 0.11, "#8dffb0"); box(x - r * 0.28, y + r * 0.18, r * 0.56, r * 0.14, r * 0.06, "#ffffff"); return;
                case 4: poly("#8a5a3a", 0, x - r * 0.8, y + r * 0.5, x - r * 0.15, y - r * 0.55, x + r * 0.25, y + r * 0.5); for (int i = 0; i < 3; i++) { ctx.beginPath(); ctx.arc(x + r * 0.05, y - r * 0.05, r * (0.25 + i * 0.22), -0.7, 0.7); ctx.lineWidth = r * 0.11; ctx.lineCap = "round"; ctx.strokeStyle = "#ffffff"; ctx.stroke(); } return;
                case 5: Toon.animal("🐟", x, y, r * 1.5); return;
                case 6: ctx.beginPath(); ctx.arc(x, y + r * 0.05, r * 0.45, -2.4, 1.9); ctx.lineWidth = r * 0.18; ctx.lineCap = "round"; ctx.strokeStyle = "#7a4be0"; ctx.stroke(); poly("#7a4be0", 0, x - r * 0.68, y - r * 0.42, x - r * 0.1, y - r * 0.52, x - r * 0.42, y - r * 0.02); return;
                default: note(x - r * 0.08, y, r * 0.75, "#ffffff"); return;
            }
        }
        void button(Btn b)
        {
            double r = b.r * (1 - (pressed == b.id ? pressK * 0.12 : 0)); int n = b.id.Length > 1 && char.IsDigit(b.id[1]) ? b.id[1] - '0' : 0;
            switch (b.id)
            {
                case "del": disc(b.x, b.y, r, "#ff9a3d"); line("#ffffff", r * 0.2, b.x - r * 0.3, b.y - r * 0.3, b.x + r * 0.3, b.y + r * 0.3); line("#ffffff", r * 0.2, b.x + r * 0.3, b.y - r * 0.3, b.x - r * 0.3, b.y + r * 0.3); return;
                case "call": case "take": { double q = b.id == "take" || number.Length >= 3 ? 1 + Math.sin(t * 6) * 0.06 : 1; disc(b.x, b.y, r * q, "#35c759"); handset(b.x, b.y, r * 0.62, "#ffffff", -0.75 + (b.id == "take" ? Math.sin(t * 24) * 0.12 : 0)); return; }
                case "hang": disc(b.x, b.y, r, "#ff453a"); handset(b.x, b.y - r * 0.02, r * 0.62, "#ffffff", Math.PI * 0); return;
                case "mic":
                    if (Mic.On) { double lv = listening ? Math.min(1, Mic.Level * 9) : 0; flat(b.x, b.y, r * (1.12 + lv * 0.3), r * (1.12 + lv * 0.3), "rgba(255,255,255,.55)"); }
                    else if (mode == "parrot") { double p = (t * 0.8) % 1; ctx.beginPath(); ctx.arc(b.x, b.y, r * (1 + p * 0.3), 0, TAU); ctx.lineWidth = r * 0.07; ctx.strokeStyle = $"rgba(255,255,255,{1 - p})"; ctx.stroke(); }
                    disc(b.x, b.y, r, Mic.On ? listening ? "#ff453a" : "#ff9a3d" : "#9aa7bd"); micIcon(b.x, b.y, r * 0.72, "#ffffff"); if (!Mic.On && mode == "talk") line("#ffffff", r * 0.1, b.x - r * 0.45, b.y - r * 0.5, b.x + r * 0.45, b.y + r * 0.5); return;
            }
            switch (b.id[0])
            {
                case 'n': disc(b.x, b.y, r, KINDS[n % 6].color); txt(n.ToString(), b.x, b.y + r * 0.08, r * 1.25, "#ffffff"); return;
                case 'w': { disc(b.x, b.y, r, FRIENDS[n].sky); Toon.face(FRIENDS[n].e, b.x, b.y, r * 1.45); return; }
                case 'e': { if (effect == n) flat(b.x, b.y, r * 1.12, r * 1.12, "#ffffff"); disc(b.x, b.y, r, FXC[n]); fxIcon(n, b.x, b.y, r); return; }
                case 'o': { bool mine = chosen == n, other = chosen >= 0 && !mine; double z = mine ? 1.1 + Math.sin(chosenK * 9) * 0.04 : other ? 0.8 : 1 + Math.sin(t * 4 + n * 2) * 0.03; if (other) ctx.globalAlpha = 0.45; disc(b.x, b.y, r * z, "#fffaf0"); itemArt(n == 0 ? choice.Value.a : choice.Value.b, b.x, b.y, r * 1.25 * z); ctx.globalAlpha = 1; return; }
                case 'k': if (color == n) flat(b.x, b.y, r * 1.17, r * 1.17, "#ffffff"); disc(b.x, b.y, r, COLORS[n]); return;
                case 'v': if (pattern == n) flat(b.x, b.y, r * 1.14, r * 1.14, "#ffffff"); disc(b.x, b.y, r, COLORS[color]); if (n > 0) mark(b.x, b.y, n, r * 2.6, "#ffffff"); return;
                case 's': { bool on = deco.Contains(DECO[n]); disc(b.x, b.y, r, on ? "#ffe27a" : "#ffffff"); emoji(DECO[n], b.x, b.y, r * 1.2); return; }
            }
        }

        public override void draw()
        {
            cachedLayer("scene", $"phone|{color}|{pattern}|{(mode == "dial" || mode == "parrot" ? mode : who.e)}", still);
            ctx.save(); rrect(ctx, scr.x, scr.y, scr.w, scr.h, bez * 1.4); ctx.clip(); screen(); ctx.restore();
            double sr = bez * 1.5; for (int i = 0; i < deco.Count; i++) { double x = i % 2 == 0 ? body.x + sr * 0.9 : body.x + body.w - sr * 0.9, y = i == 0 || i == 3 ? body.y + sr * 0.75 : body.y + body.h - sr * 0.75; flat(x, y, sr * 1.02, sr * 1.02, "#ffffff"); emoji(deco[i], x, y, sr * 1.5); }
            foreach (var b in buttons()) button(b);
            string cur = mode == "calling" || mode == "talk" || mode == "ring" ? "dial" : mode; string[] tc = { "#35c759", "#ffb21f", "#3d8bff", "#ff6fa8" };
            for (int i = 0; i < 4; i++)
            {
                var a = tab(i); bool on = TABS[i] == cur; double q = Math.min(a.w, a.h), x = a.x + a.w / 2, y = a.y + a.h / 2 + (pressed == "t" + i ? pressK * 3 : 0); box(a.x, a.y + 4, a.w, a.h, q * 0.3, Toon.deep(tc[i], 0.25)); box(a.x, a.y, a.w, a.h, q * 0.3, on ? "#ffffff" : tc[i]); if (on) box(a.x + 4, a.y + 4, a.w - 8, a.h - 8, q * 0.26, shade(tc[i], 0.1));
                if (i == 0) handset(x, y, q * 0.3, "#ffffff", -0.75); else if (i == 1) { Toon.face("🐻", x - q * 0.17, y, q * 0.5); Toon.face("🐰", x + q * 0.2, y + q * 0.06, q * 0.5); } else if (i == 2) micIcon(x, y, q * 0.42, "#ffffff"); else { ctx.save(); ctx.translate(x, y); ctx.rotate(0.6); drawCrayon(0, 0, q * 0.24, q * 0.76, "#ffd12e", false); ctx.restore(); }
            }
        }

        /// <summary>dial, dial5, friends, look, parrot, ring, talk, ask (two pictures), listen</summary>
        public override void debug(string a)
        {
            guide.until = 0;
            switch (a)
            {
                case "dial5": foreach (var c in "125") tap(B("n" + c, 0, 0, 1)); break;
                case "p0": case "p1": case "p2": case "p3": case "p4": case "p5": case "p6": case "p7": go("parrot"); effect = worn = a[1] - '0'; playing = 1; playUntil = now() / 1000 + 1e6; flap = 1; break;
                case "friends": case "parrot": case "look": go(a); if (a == "look") { deco = new List<string> { "🌈", "🦋", "⭐" }; pattern = 2; color = 1; } break;
                case "ring": ringIn(); break;
                case "talk": who = FRIENDS[2]; mode = "talk"; quiet = true; said = who.hello; run(hold()); break;
                case "ask": who = FRIENDS[5]; mode = "talk"; said = PICKS[1].ask; choice = (PICKS[1].a, PICKS[1].b); chosen = -1; run(hold()); break;
                case "listen": who = FRIENDS[7]; mode = "talk"; listening = true; run(hold()); break;
                case "call": call(FRIENDS[1]); break;
                case "t0": case "t1": case "t2": case "t3": case "t4": case "t5": case "t6": case "t7": who = FRIENDS[a[1] - '0']; mode = "talk"; quiet = true; said = who.hello; run(hold()); break;
            }
        }
        static IEnumerator<Func<bool>> hold() { yield return () => false; }
    }
}
