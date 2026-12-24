using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Bublinky
{
    /// <summary>A line an animal says, in both languages. key = the name of an optional family recording.</summary>
    public sealed class Line
    {
        public readonly string cz, sk, key;
        public Line(string key, string cz, string sk) { this.key = key; this.cz = cz; this.sk = sk; }
        public string shown => Lang.sk ? sk : cz;
    }

    /// <summary>Speech of the animals in the phone, always in Slovak. Every animal has its own recordings in Resources/PhoneVoice/(animal)
    /// (made by Tools/make_voices.py); a family recording PhoneVoice/(key).wav goes first, see VETY_NA_NAHRANIE.md.</summary>
    public static class Voice
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void BubVoiceInit();
        [DllImport("__Internal")] static extern int BubHash(byte[] buf, int size);
#else
        static void BubVoiceInit() { }
        static int BubHash(byte[] buf, int size) => 0;
#endif
        static double Now => Time.realtimeSinceStartupAsDouble;
        static double start, end, rate = 1, basePitch; static Line line; static AudioClip waiting;

        public static void Init() { BubVoiceInit(); }
        static readonly byte[] hash = new byte[128];
        /// <summary>The game asked for in the address (#hra=phone), once per change; otherwise null.</summary>
        public static string HashGame() => BubHash(hash, hash.Length) == 0 ? null : System.Text.Encoding.UTF8.GetString(hash, 0, Array.IndexOf(hash, (byte)0));

        /// <summary>who = the folder of the animal; pitch is used for family recordings and the babble.</summary>
        public static void Say(Line l, string who, double pitch)
        {
            Stop(); line = l; basePitch = pitch; start = Now; rate = 1;
            var clip = Resources.Load<AudioClip>("PhoneVoice/" + l.key); if (clip != null) rate = Math.Max(0.85, Math.Min(1.45, pitch)); else clip = Resources.Load<AudioClip>("PhoneVoice/" + who + "/" + l.key);
            if (clip == null) { Babble(); return; }
            waiting = clip; if (clip.loadState != AudioDataLoadState.Loaded) clip.LoadAudioData(); Begin();
        }
        /// <summary>The recording starts as soon as it is unpacked.</summary>
        static void Begin()
        {
            if (waiting.loadState == AudioDataLoadState.Loaded) { if (Synth.I) Synth.I.PlayClip(waiting, 1, "speech", rate); start = Now; end = start + 0.05 + waiting.length / rate; waiting = null; }
            else if (waiting.loadState == AudioDataLoadState.Failed || Now - start > 4) { waiting = null; Babble(); }
        }
        static void Babble()
        {
            int n = 0; bool v = false; foreach (char c in line.sk.ToLowerInvariant()) { bool w = "aáäeéiíoóôuúyý".IndexOf(c) >= 0; if (w && !v) n++; v = w; }
            n = Mathf.Clamp(n, 1, 16); double f = 330 * basePitch;
            for (int i = 0; i < n; i++) { double q = f * (0.85 + UnityEngine.Random.value * 0.4) * (i == n - 1 ? 1.15 : 1); G.tone(q, 0.15, "triangle", 0.16, q * (0.9 + UnityEngine.Random.value * 0.35), i * 0.17); }
            start = Now; end = start + n * 0.17 + 0.1;
        }
        public static bool Busy
        {
            get
            {
                if (line == null) return false;
                if (waiting != null) { Begin(); return true; }
                if (Now < end) return true;
                line = null; return false;
            }
        }
        /// <summary>How far the mouth is open now, 0 to 1; -1 = not speaking.</summary>
        public static double Mouth => !Busy || waiting != null ? -1 : Math.Max(0, Math.Min(1, 0.45 + 0.4 * Math.Sin(Now * 21) + 0.25 * Math.Sin(Now * 13.3)));
        public static void Stop() { if (line != null && Synth.I) Synth.I.StopGroup("speech"); waiting = null; line = null; }
    }

    /// <summary>The microphone for the parrot. The sound stays in the page's memory: it is never stored or sent.</summary>
    public static class Mic
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void BubMicStart();
        [DllImport("__Internal")] static extern void BubMicStop();
        [DllImport("__Internal")] static extern int BubMicState();
        [DllImport("__Internal")] static extern void BubMicListen(int on);
        [DllImport("__Internal")] static extern int BubMicHeard();
        [DllImport("__Internal")] static extern int BubMicHearing();
        [DllImport("__Internal")] static extern float BubMicLevel();
        [DllImport("__Internal")] static extern float BubMicPlay(int effect, float vol);
        [DllImport("__Internal")] static extern float BubMicMouth();
#else
        static void BubMicStart() { }
        static void BubMicStop() { }
        static int BubMicState() => 4;
        static void BubMicListen(int on) { }
        static int BubMicHeard() => 0;
        static int BubMicHearing() => 0;
        static float BubMicLevel() => 0;
        static float BubMicPlay(int effect, float vol) => 0;
        static float BubMicMouth() => -1;
#endif
        static bool used;
        /// <summary>0 off, 1 asking, 2 on, 3 refused, 4 not available here.</summary>
        public static int State => used ? BubMicState() : 0;
        public static bool On => State == 2;
        public static void Start() { used = true; BubMicStart(); }
        public static void Stop() { if (used) BubMicStop(); used = false; }
        public static void Listen(bool on) { if (used) BubMicListen(on ? 1 : 0); }
        /// <summary>Counts the things the child has said so far.</summary>
        public static int Heard => used ? BubMicHeard() : 0;
        public static bool Hearing => used && BubMicHearing() == 1;
        public static double Level => used ? BubMicLevel() : 0;
        /// <summary>Repeats the last thing in one of eight funny voices (see BubVoice.jslib); returns its length in seconds.</summary>
        public static double Play(int effect) => BubMicPlay(effect, Synth.soundOn ? 1 : 0);
        public static double Mouth => used ? BubMicMouth() : -1;
    }
}
