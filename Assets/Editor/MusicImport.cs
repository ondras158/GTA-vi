using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Bublinky.EditorTools
{
    /// <summary>Background tracks: compressed in memory, loaded only when needed.</summary>
    public sealed class MusicImport : AssetPostprocessor
    {
        public override uint GetVersion() => 2;
        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("/Resources/Music/")) return;
            var a = (AudioImporter)assetImporter; a.loadInBackground = true;
            a.forceToMono = true; // half the download; keep the loudness as it was measured
            var so = new SerializedObject(a); var norm = so.FindProperty("m_Normalize"); if (norm != null) { norm.boolValue = false; so.ApplyModifiedPropertiesWithoutUndo(); }
            var s = a.defaultSampleSettings;
            s.loadType = AudioClipLoadType.CompressedInMemory; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = assetPath.Contains("/Music/bus/") ? 0.42f : 0.25f; // words must stay clear
             s.preloadAudioData = false;
            a.defaultSampleSettings = s;
        }
    }

    /// <summary>The lines of the animals in the phone: small, and loaded only when they are needed.</summary>
    public sealed class PhoneVoiceImport : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if (!assetPath.Contains("/Resources/PhoneVoice/")) return;
            var a = (AudioImporter)assetImporter; a.forceToMono = true; a.loadInBackground = true;
            var s = a.defaultSampleSettings; s.loadType = AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = 0.4f; s.preloadAudioData = false; a.defaultSampleSettings = s;
        }
    }

    /// <summary>Writes the list of tracks before every build.</summary>
    public sealed class MusicList : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;
        public void OnPreprocessBuild(BuildReport report) => Write();
        [MenuItem("Bublinky/Refresh music list")]
        public static void Write()
        {
            const string dir = "Assets/Resources/Music";
            if (!Directory.Exists(dir)) return;
            var names = Directory.GetFiles(dir).Where(f => f.EndsWith(".mp3") || f.EndsWith(".wav") || f.EndsWith(".ogg")).Select(Path.GetFileNameWithoutExtension).OrderBy(x => x);
            File.WriteAllText(dir + "/tracks.txt", string.Join("\n", names)); AssetDatabase.ImportAsset(dir + "/tracks.txt");
            Debug.Log("Bublinky: web music " + string.Join(", ", names));
        }
    }
}
