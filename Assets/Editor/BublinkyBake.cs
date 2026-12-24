using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Bublinky.EditorTools
{
    /// <summary>Bakes the downloaded Noto emoji PNGs into plain and sticker images, and the car logos into PNG files.</summary>
    public static class BublinkyBake
    {
        const string SrcDir = "emoji_dl";
        const string RawDir = "Assets/Resources/Emoji";
        const string StickerDir = "Assets/Resources/Sticker";

        /// <summary>One-time project setup: the scene, build list and player settings, then the baked images.</summary>
        [MenuItem("Bublinky/Setup project")]
        public static void Setup()
        {
            Directory.CreateDirectory("Assets/Scenes");
            const string scenePath = "Assets/Scenes/Main.unity";
            if (!File.Exists(scenePath))
            {
                var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
                UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, scenePath);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            PlayerSettings.companyName = "Bublinky";
            PlayerSettings.productName = "Bublinky";
            PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.showUnityLogo = false; // our own loading screen instead
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "cz.bublinky.hra");
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 800;
            PlayerSettings.resizableWindow = true;
            QualitySettings.antiAliasing = 4;
            BakeAll();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Batch build of a Windows player (for testing): -buildPath &lt;folder&gt;.</summary>
        public static void BuildWindows()
        {
            Setup();
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-buildPath");
            string dir = i >= 0 ? args[i + 1] : "Builds/Windows";
            var report = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Main.unity" }, Path.Combine(dir, "Bublinky.exe"), BuildTarget.StandaloneWindows64, BuildOptions.None);
            Debug.Log("Bublinky: build " + report.summary.result + " errors " + report.summary.totalErrors);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
        }

        /// <summary>Web version for GitHub Pages: gzip with decompression fallback (Pages sends no Content-Encoding),
        /// hashed file names so the offline cache notices a new build, and the Bublinky PWA template.</summary>
        [MenuItem("Bublinky/Build web version")]
        public static void BuildWeb()
        {
            Setup();
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-buildPath");
            string dir = i >= 0 ? args[i + 1] : "Builds/Web";
            PlayerSettings.WebGL.template = "PROJECT:Bublinky";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            PlayerSettings.WebGL.dataCaching = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
            PlayerSettings.runInBackground = false;
            var report = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Main.unity" }, dir, BuildTarget.WebGL, BuildOptions.None);
            Debug.Log("Bublinky: web build " + report.summary.result + " errors " + report.summary.totalErrors + " size " + report.summary.totalSize / 1048576 + " MB");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(1);
        }

        [MenuItem("Bublinky/Bake emoji and logos")]
        public static void BakeAll()
        {
            BakeEmoji();
            BakeLogos();
            AssetDatabase.Refresh();
            Debug.Log("Bublinky: bake done");
        }

        public static void BakeEmoji()
        {
            if (!Directory.Exists(SrcDir)) { Debug.LogError("Bublinky: no " + SrcDir + " folder next to Assets"); return; }
            Directory.CreateDirectory(RawDir); Directory.CreateDirectory(StickerDir);
            int q = Emoji.Q;
            foreach (var file in Directory.GetFiles(SrcDir, "*.png"))
            {
                string key = Path.GetFileNameWithoutExtension(file);
                var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                src.LoadImage(File.ReadAllBytes(file));
                var e = Resize(src, q); // premultiplied q x q
                UnityEngine.Object.DestroyImmediate(src);

                // plain: emoji centered with padding
                int R = Emoji.RawSize, off = (R - q) / 2;
                var rawPx = new Color[R * R];
                Blit(rawPx, R, e, q, off, off, 1f, null);
                Save(rawPx, R, Path.Combine(RawDir, key + ".png"));

                // sticker: soft shadow, white outline in 8 directions, then the emoji
                int S = Emoji.StickerSize; float o = Mathf.Max(2, q * 0.055f);
                int c0 = (S - q) / 2;
                var stk = new Color[S * S];
                var shadow = new Color(43 / 255f, 35 / 255f, 64 / 255f, 1);
                Blit(stk, S, e, q, c0, c0 + Mathf.RoundToInt(o * 1.6f), 0.28f, shadow);
                for (int a = 0; a < 8; a++)
                    Blit(stk, S, e, q, c0 + Mathf.RoundToInt(Mathf.Cos(a * Mathf.PI / 4) * o), c0 + Mathf.RoundToInt(Mathf.Sin(a * Mathf.PI / 4) * o), 1f, Color.white);
                Blit(stk, S, e, q, c0, c0, 1f, null);
                Save(stk, S, Path.Combine(StickerDir, key + ".png"));
            }
        }

        /// <summary>Area-average downscale to n x n, premultiplied, top row first.</summary>
        static Color[] Resize(Texture2D src, int n)
        {
            var px = src.GetPixels(); int w = src.width, h = src.height;
            var dst = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int sx0 = x * w / n, sx1 = Mathf.Max(sx0 + 1, (x + 1) * w / n), sy0 = y * h / n, sy1 = Mathf.Max(sy0 + 1, (y + 1) * h / n);
                    Color acc = Color.clear; int cnt = 0;
                    for (int yy = sy0; yy < sy1; yy++)
                        for (int xx = sx0; xx < sx1; xx++)
                        {
                            var c = px[(h - 1 - yy) * w + xx]; // GetPixels is bottom row first
                            acc.r += c.r * c.a; acc.g += c.g * c.a; acc.b += c.b * c.a; acc.a += c.a; cnt++;
                        }
                    dst[y * n + x] = acc / cnt;
                }
            return dst;
        }

        /// <summary>Composite premultiplied src (top-down, n x n) over dst (top-down, D x D) at (ox, oy). tint replaces the color.</summary>
        static void Blit(Color[] dst, int D, Color[] src, int n, int ox, int oy, float alpha, Color? tint)
        {
            for (int y = 0; y < n; y++)
            {
                int dy = y + oy; if (dy < 0 || dy >= D) continue;
                for (int x = 0; x < n; x++)
                {
                    int dx = x + ox; if (dx < 0 || dx >= D) continue;
                    var s = src[y * n + x];
                    float a = s.a * alpha;
                    if (a <= 0) continue;
                    Color sp = tint.HasValue ? new Color(tint.Value.r * a, tint.Value.g * a, tint.Value.b * a, a) : s * alpha;
                    var d = dst[dy * D + dx];
                    dst[dy * D + dx] = sp + d * (1 - a);
                }
            }
        }

        static void Save(Color[] premulTopDown, int n, string path)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var c = premulTopDown[y * n + x];
                    if (c.a > 0.0001f) c = new Color(c.r / c.a, c.g / c.a, c.b / c.a, c.a);
                    else c = new Color(1, 1, 1, 0);
                    px[(n - 1 - y) * n + x] = c;
                }
            t.SetPixels(px); t.Apply();
            File.WriteAllBytes(path, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
        }

        /// <summary>Car logos from the original logos.json (name -> data URL) into Resources/Logos.</summary>
        public static void BakeLogos()
        {
            string json = "_zdroj/logos.json";
            if (!File.Exists(json)) return;
            string dir = "Assets/Resources/Logos";
            Directory.CreateDirectory(dir);
            var text = File.ReadAllText(json, Encoding.UTF8);
            var index = new StringBuilder();
            int i = 0, pos = 0;
            while (true)
            {
                int k0 = text.IndexOf('"', pos); if (k0 < 0) break;
                int k1 = text.IndexOf('"', k0 + 1); if (k1 < 0) break;
                string name = text.Substring(k0 + 1, k1 - k0 - 1);
                int v0 = text.IndexOf('"', k1 + 1); int v1 = text.IndexOf('"', v0 + 1);
                string val = text.Substring(v0 + 1, v1 - v0 - 1);
                pos = v1 + 1;
                int comma = val.IndexOf(',');
                if (comma < 0) continue;
                byte[] bytes = Convert.FromBase64String(val.Substring(comma + 1));
                string ext = val.StartsWith("data:image/png") ? "png" : val.StartsWith("data:image/jpeg") ? "jpg" : "bin";
                if (ext == "bin") continue;
                string fn = "logo_" + i++;
                File.WriteAllBytes(Path.Combine(dir, fn + "." + ext), bytes);
                index.Append(name).Append('\t').Append(fn).Append('\n');
            }
            File.WriteAllText(Path.Combine(dir, "index.txt"), index.ToString(), new UTF8Encoding(false));
        }
    }

    /// <summary>Import settings for the baked images: clamped, mipmapped, high-quality compression.</summary>
    public class BublinkyImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Contains("Resources/Emoji") && !assetPath.Contains("Resources/Sticker") && !assetPath.Contains("Resources/Logos") && !assetPath.Contains("Resources/Food")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Default;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Trilinear;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.maxTextureSize = 512;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.sRGBTexture = true;
        }
    }
}
