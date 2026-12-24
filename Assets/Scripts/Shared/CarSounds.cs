using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Recorded vehicle sounds (Resources/CarSounds, from Wikimedia Commons – see THIRD_PARTY_NOTICES.txt).
    /// The recordings are already cut to their loudest stretch, faded and normalized, so they are played as they are.
    /// They are played straight from the AudioClip: reading the samples (AudioClip.GetData) does not work in the
    /// browser build, which is why the cars were silent on the web version.</summary>
    public static partial class G
    {
        static readonly string[] REAL = { "horn", "drive", "siren", "police", "amb", "moto", "tractor", "bus", "plane", "heli" };
        static readonly Dictionary<string, AudioClip> realClips = new Dictionary<string, AudioClip>();

        static AudioClip realClip(string name)
        {
            if (!realClips.TryGetValue(name, out var clip))
            {
                clip = System.Array.IndexOf(REAL, name) >= 0 ? Resources.Load<AudioClip>("CarSounds/" + name) : null;
                if (clip != null && clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
                realClips[name] = clip;
            }
            return clip;
        }

        /// <summary>Load every recording in the background, so the first tap plays at once.</summary>
        public static void warmReal() { foreach (var k in REAL) realClip(k); }

        /// <summary>Play a recorded vehicle sound; false when there is no recording (callers then fall back to the synthesized one).</summary>
        public static bool playReal(string name, double vol = 0.9)
        {
            if (Synth.I == null) return false;
            var clip = realClip(name);
            if (clip == null) return false;
            if (Synth.soundOn) { Synth.I.PlayClip(clip, vol, "veh_" + name); Music.Duck(clip.length); }
            return true;
        }

        public static IEnumerable<string> realNames => REAL;
    }
}
