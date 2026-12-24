using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Recorded animal voices (Resources/AnimalSounds – see THIRD_PARTY_NOTICES.txt). Every file is a short cut that is
    /// already cleaned, faded and levelled, so it is played as it is. An animal without a file keeps its synthesized sound.</summary>
    public static partial class G
    {
        static readonly Dictionary<string, string> VOICES = new Dictionary<string, string>
        {
            ["🐄"] = "cow", ["🐷"] = "pig", ["🐑"] = "sheep", ["🐐"] = "goat", ["🐔"] = "hen", ["🐴"] = "horse", ["🐶"] = "dog", ["🐱"] = "cat", ["🦆"] = "duck", ["🐰"] = "hop",
            ["🦉"] = "owl", ["🐻"] = "bear", ["🦔"] = "hedgehog", ["🐿️"] = "squirrel", ["🦊"] = "fox", ["🐺"] = "wolf", ["🐝"] = "bee", ["🐭"] = "mouse",
            ["🐘"] = "elephant", ["🦁"] = "lion", ["🐵"] = "monkey", ["🦒"] = "munch", ["🦓"] = "zebra", ["🐯"] = "tiger", ["🦛"] = "hippo", ["🐊"] = "croc",
            ["🐟"] = "bubbles", ["🐸"] = "frog", ["🐙"] = "bubbles", ["🐳"] = "whale", ["🐢"] = "munch", ["🦀"] = "claws", ["🐧"] = "penguin", ["🐬"] = "dolphin",
        };
        static readonly Dictionary<string, AudioClip> voiceClips = new Dictionary<string, AudioClip>();

        static AudioClip voiceClip(string name)
        {
            if (!voiceClips.TryGetValue(name, out var clip))
            {
                clip = Resources.Load<AudioClip>("AnimalSounds/" + name);
                if (clip != null && clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
                voiceClips[name] = clip;
            }
            return clip;
        }

        /// <summary>Load the voices one by one in the background, so the first tap on an animal answers at once.</summary>
        public static IEnumerator warmVoices()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            foreach (var n in VOICES.Values) if (!voiceClips.ContainsKey(n)) { voiceClip(n); yield return new WaitForSecondsRealtime(0.08f); }
        }

        /// <summary>Play the recorded voice; false when the animal has none. A new voice ends the one before, so quick tapping stays pleasant.</summary>
        public static bool playVoice(string emoji)
        {
            if (Synth.I == null || !VOICES.TryGetValue(emoji, out var name)) return false;
            var clip = voiceClip(name); if (clip == null) return false;
            if (Synth.soundOn) { Synth.I.PlayClip(clip, 0.9, "voice"); Music.Duck(clip.length); }
            return true;
        }
        public static IEnumerable<string> voiceAnimals => VOICES.Keys;
    }
}
