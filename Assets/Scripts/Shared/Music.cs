using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Background music from recorded tracks (Resources/Music, not in the repository: see .gitignore).
    /// When a track ends another one follows, so it never keeps repeating.
    /// Without any tracks the game falls back to the synthesized tune in Shell.cs.</summary>
    public static class Music
    {
        // The menu always has its own tune. Every game has a list of tracks that suit it. Opening a game always starts another one, and they take turns while playing.
        const string FAST = "km_the_builder km_happy_bee km_merry_go km_monkeys_spinning_monkeys km_life_of_riley km_jaunty_gumption km_quirky_dog",
            EASY = "km_carefree km_wallpaper km_cheery_monday km_life_of_riley km_jaunty_gumption km_fluffing_a_duck km_merry_go",
            FUNNY = "km_fluffing_a_duck km_monkeys_spinning_monkeys km_quirky_dog km_carefree km_happy_boy_theme km_cheery_monday km_happy_bee",
            PARTY = "km_happy_boy_theme km_merry_go km_cheery_monday km_monkeys_spinning_monkeys km_wallpaper km_happy_bee km_the_builder",
            WINTER = "zima km_carefree km_cheery_monday km_merry_go km_wallpaper km_fluffing_a_duck";
        static readonly Dictionary<string, string> LISTS = new Dictionary<string, string> {
            { "ride", FAST }, { "cars", FAST }, { "brandsSmall", FAST }, { "build", FAST }, { "wash", FAST },
            { "animals", FUNNY }, { "feed", FUNNY }, { "peek", FUNNY }, { "garden", FUNNY }, { "phone", FUNNY }, { "memory", FUNNY }, { "bubbles", FUNNY }, { "sortCats", FUNNY },
            { "paint", EASY }, { "drawlearn", EASY }, { "colors", EASY }, { "bath", EASY }, { "shadows", EASY }, { "puzzle", EASY }, { "dots", EASY }, { "count", EASY }, { "sortColors", EASY },
            { "snowman", WINTER } };
        /// <summary>Evens out the tracks, from their measured loudness.</summary>
        static readonly Dictionary<string, float> GAIN = new Dictionary<string, float> {
            { "menu", 0.56f }, { "zima", 0.6f }, { "km_carefree", 1.75f }, { "km_cheery_monday", 0.56f }, { "km_fluffing_a_duck", 1.1f }, { "km_happy_bee", 0.48f }, { "km_happy_boy_theme", 0.44f }, { "km_jaunty_gumption", 0.67f },
            { "km_life_of_riley", 1.17f }, { "km_merry_go", 1.58f }, { "km_monkeys_spinning_monkeys", 1.56f }, { "km_quirky_dog", 0.48f }, { "km_the_builder", 1.11f }, { "km_wallpaper", 0.44f } };
        static float curGain = 1, oldGain = 1;
        const float VOL = 0.4f, FADE = 1.2f, TAIL = 2.5f;
        const int REST = 5; // a track may come back only after this many others

        static List<string> have;
        static AudioSource cur, old; static float curVol, oldVol; static AudioClip oldClip;
        static bool ahead; static string mood = "", track = "", loading; static ResourceRequest req; static double duckUntil;
        static readonly List<string> recent = new List<string>();

        /// <summary>Make the music quieter for a while, so a recorded sound can be heard.</summary>
        public static void Duck(double seconds) { duckUntil = System.Math.Max(duckUntil, Time.realtimeSinceStartupAsDouble + System.Math.Min(seconds, 6)); }

        static void Init()
        {
            have = new List<string>();
            var list = Resources.Load<TextAsset>("Music/tracks"); // written by the build from the files that are there
            if (list != null) foreach (var l in list.text.Split('\n')) if (GAIN.ContainsKey(l.Trim())) have.Add(l.Trim());
            foreach (var l in PlayerPrefs.GetString("bublinky-music", "").Split(',')) if (have.Contains(l)) recent.Add(l); // the next visit does not start with the same one either
            if (have.Count == 0) return;
            var go = new GameObject("Music"); Object.DontDestroyOnLoad(go);
            cur = go.AddComponent<AudioSource>(); old = go.AddComponent<AudioSource>();
            foreach (var s in new[] { cur, old }) { s.playOnAwake = false; s.loop = false; s.spatialBlend = 0; s.volume = 0; }
        }
        static string Pick(string game)
        {
            if (game == "menu" && have.Contains("menu")) return "menu";
            var list = (LISTS.TryGetValue(game, out var l) ? l : PARTY).Split(' ');
            var pool = have.FindAll(x => System.Array.IndexOf(list, x) >= 0 && x != track); if (pool.Count == 0) pool = have.FindAll(x => x != "menu"); if (pool.Count == 0) pool = have;
            var fresh = pool.FindAll(x => !recent.Contains(x)); if (fresh.Count > 0) return fresh[Random.Range(0, fresh.Count)];
            foreach (var x in recent) if (pool.Contains(x)) return x; // all were heard lately: the one that rested the longest
            return pool[0];
        }
        static float Left => cur.clip == null ? 0 : cur.clip.length - cur.time;
        static void Start(string t) { loading = t; req = Resources.LoadAsync<AudioClip>("Music/" + t); }

        /// <summary>Returns false when there are no recorded tracks.</summary>
        public static bool Tick(string game, bool on)
        {
            if (have == null) Init();
            if (have.Count == 0) return false;
            float dt = Mathf.Min(0.5f, Time.unscaledDeltaTime);
            // opening a game starts another track, coming back starts the tune of the menu
            string want = game == "" ? "menu" : game;
            bool wait = ahead && cur.isPlaying && Left > FADE + 0.3f;
            if (on && loading == null)
            {
                bool ended = cur.clip != null && curVol > 0 && !cur.isPlaying && Application.isFocused;
                if (want != mood || cur.clip == null) { mood = want; ahead = false; Start(Pick(want)); }
                else if (ended || cur.isPlaying && Left < 15) { Start(Pick(mood)); ahead = true; } // loaded ahead, so there is no gap
            }
            else if (on && wait && want != mood)
            {
                // a track waits for the end of the playing one, but the child opened something else
                mood = want; if (req.isDone && req.asset is AudioClip left && left != cur.clip) left.UnloadAudioData(); ahead = false; Start(Pick(want));
            }
            wait = ahead && cur.isPlaying && Left > FADE + 0.3f;
            if (loading != null && req.isDone)
            {
                var clip = req.asset as AudioClip;
                if (clip == null) { have.Remove(loading); loading = null; return have.Count > 0; }
                if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
                if (clip.loadState == AudioDataLoadState.Failed) { have.Remove(loading); loading = null; return have.Count > 0; }
                if (clip.loadState == AudioDataLoadState.Loaded && on && !wait)
                {
                    DropOld(clip);
                    var s = old; old = cur; oldVol = curVol * (cur.clip != null ? Mathf.Clamp01((Left - 0.1f) / TAIL) : 0); oldGain = curGain; oldClip = cur.clip; cur = s;
                    cur.clip = clip; curVol = 0; cur.volume = 0; cur.Play();
                    track = loading; loading = null; curGain = GAIN.TryGetValue(track, out var g) ? g : 0.7f;
                    if (track != "menu") { recent.Remove(track); recent.Add(track); } while (recent.Count > REST) recent.RemoveAt(0);
                    PlayerPrefs.SetString("bublinky-music", string.Join(",", recent));
                }
            }
            // fades; the browser pauses sound of a hidden page by itself
            float target = on ? (Time.realtimeSinceStartupAsDouble < duckUntil ? VOL * 0.35f : VOL) : 0;
            curVol = Mathf.MoveTowards(curVol, target, VOL * dt / (on && curVol < target ? FADE : 0.4f)); cur.volume = curVol * curGain * (cur.isPlaying ? Mathf.Clamp01((Left - 0.1f) / TAIL) : 1); // the tracks are cut, so they fade out
            oldVol = Mathf.MoveTowards(oldVol, 0, VOL * dt / FADE); old.volume = oldVol * oldGain;
            if (oldVol <= 0 && oldClip != null) DropOld(cur.clip);
            if (!on && curVol <= 0 && cur.isPlaying) cur.Pause();
            else if (on && cur.clip != null && !cur.isPlaying && cur.time > 0 && cur.time < cur.clip.length - 0.1f) cur.UnPause();
            return true;
        }
        static void DropOld(AudioClip keep)
        {
            old.Stop(); old.clip = null; oldVol = 0;
            if (oldClip != null && oldClip != keep) oldClip.UnloadAudioData(); // tracks are big: only the playing one stays in memory
            oldClip = null;
        }
    }
}
