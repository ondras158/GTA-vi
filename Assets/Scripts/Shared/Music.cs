using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Background music from recorded tracks (Resources/Music, not in the repository: see .gitignore).
    /// Every game has its mood; when a track ends another one follows, so it never keeps repeating.
    /// Without any tracks the game falls back to the synthesized tune in Shell.cs.</summary>
    public static class Music
    {
        static readonly string[] ALL = { "menu", "jazda", "zvieratka", "kreslenie", "voda", "zima", "tanec" };
        static readonly Dictionary<string, string> MOOD = new Dictionary<string, string> {
            { "ride", "jazda" }, { "cars", "jazda" }, { "brandsSmall", "jazda" },
            { "animals", "zvieratka" }, { "feed", "zvieratka" }, { "peek", "zvieratka" }, { "garden", "zvieratka" }, { "phone", "zvieratka" }, { "build", "jazda" },
            { "paint", "kreslenie" }, { "drawlearn", "kreslenie" }, { "colors", "kreslenie" },
            { "bath", "voda" }, { "wash", "voda" }, { "bubbles", "voda" },
            { "memory", "zvieratka" }, { "sortCats", "zvieratka" }, { "shadows", "voda" }, { "puzzle", "voda" }, { "dots", "tanec" }, { "count", "tanec" }, { "sortColors", "tanec" },
            { "snowman", "zima" }, { "dress", "tanec" }, { "doctor", "tanec" } };
        /// <summary>Evens out the tracks: gain to -17 LUFS, from their measured loudness.</summary>
        static readonly Dictionary<string, float> GAIN = new Dictionary<string, float> {
            { "menu", 0.56f }, { "jazda", 0.82f }, { "zvieratka", 0.77f }, { "kreslenie", 0.93f }, { "voda", 0.72f }, { "zima", 0.6f }, { "tanec", 0.62f } };
        /// <summary>Too sleepy, never played; and the calm ones that play only in their own games.</summary>
        static readonly HashSet<string> RETIRED = new HashSet<string> { "hlavolam" }, CALM = new HashSet<string> { "zima", "kreslenie" };
        static float curGain = 1, oldGain = 1;
        const float VOL = 0.4f, FADE = 1.2f;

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
            if (list != null) foreach (var l in list.text.Split('\n')) if (l.Trim() != "" && !RETIRED.Contains(MoodOf(l.Trim()))) have.Add(l.Trim());
            if (have.Count == 0) return;
            var go = new GameObject("Music"); Object.DontDestroyOnLoad(go);
            cur = go.AddComponent<AudioSource>(); old = go.AddComponent<AudioSource>();
            foreach (var s in new[] { cur, old }) { s.playOnAwake = false; s.loop = false; s.spatialBlend = 0; s.volume = 0; }
        }
        static string MoodOf(string t) => t.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
        static string Pick(string m, bool first)
        {
            // the game's own mood first, then anything else that was not heard lately
            var own = have.FindAll(x => MoodOf(x) == m && !recent.Contains(x));
            if (first && own.Count == 0) own = have.FindAll(x => MoodOf(x) == m);
            var pool = first && own.Count > 0 ? own : have.FindAll(x => !recent.Contains(x) && (MoodOf(x) == m || !CALM.Contains(MoodOf(x))));
            if (pool.Count == 0) pool = have.FindAll(x => x != track);
            if (pool.Count == 0) pool = have;
            return pool[Random.Range(0, pool.Count)];
        }
        static void Start(string t) { loading = t; req = Resources.LoadAsync<AudioClip>("Music/" + t); }

        /// <summary>Returns false when there are no recorded tracks.</summary>
        public static bool Tick(string game, bool on)
        {
            if (have == null) Init();
            if (have.Count == 0) return false;
            float dt = Mathf.Min(0.5f, Time.unscaledDeltaTime);
            string want = game == "" ? "menu" : MOOD.TryGetValue(game, out var m) ? m : "tanec";
            if (System.Array.IndexOf(ALL, want) < 0) want = "menu";

            if (on && loading == null)
            {
                bool ended = cur.clip != null && curVol > 0 && !cur.isPlaying && Application.isFocused;
                bool ending = cur.isPlaying && cur.clip.length - cur.time < 15; // load the next one ahead, so there is no gap
                if (want != mood || cur.clip == null) { bool keep = cur.clip != null && MoodOf(track) == want; mood = want; ahead = false; if (!keep) Start(Pick(want, true)); }
                else if (ended || ending) { Start(Pick(mood, false)); ahead = true; }
            }
            // a track loaded ahead waits for the end of the playing one; another game does not wait
            bool wait = ahead && cur.isPlaying && cur.clip.length - cur.time > FADE;
            if (wait && on && want != mood) { if (req.isDone && req.asset is AudioClip left && left != cur.clip) left.UnloadAudioData(); ahead = false; mood = want; loading = null; if (MoodOf(track) != want) Start(Pick(want, true)); }
            if (loading != null && req.isDone)
            {
                var clip = req.asset as AudioClip;
                if (clip == null) { have.Remove(loading); loading = null; return have.Count > 0; }
                if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
                if (clip.loadState == AudioDataLoadState.Failed) { have.Remove(loading); loading = null; return have.Count > 0; }
                if (clip.loadState == AudioDataLoadState.Loaded && on && !wait)
                {
                    DropOld(clip);
                    var s = old; old = cur; oldVol = curVol; oldGain = curGain; oldClip = cur.clip; cur = s;
                    cur.clip = clip; curVol = 0; cur.volume = 0; cur.Play();
                    track = loading; loading = null; curGain = GAIN.TryGetValue(track, out var g) ? g : 0.7f;
                    recent.Add(track); while (recent.Count > Mathf.Max(0, Mathf.Min(4, have.Count - 2))) recent.RemoveAt(0);
                }
            }
            // fades; the browser pauses sound of a hidden page by itself
            float target = on ? (Time.realtimeSinceStartupAsDouble < duckUntil ? VOL * 0.35f : VOL) : 0;
            curVol = Mathf.MoveTowards(curVol, target, VOL * dt / (on && curVol < target ? FADE : 0.4f)); cur.volume = curVol * curGain;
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
