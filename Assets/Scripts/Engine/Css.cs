using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Bublinky
{
    /// <summary>CSS color strings ("#ff5a4e", "rgba(43,35,64,.15)", "hsl(200,80%,60%)") to Unity colors, cached.</summary>
    public static class Css
    {
        static readonly Dictionary<string, Color> cache = new Dictionary<string, Color>();

        public static Color Parse(string s)
        {
            if (s == null) return Color.clear;
            if (cache.TryGetValue(s, out var c)) return c;
            c = ParseRaw(s.Trim().ToLowerInvariant());
            if (cache.Count > 4000) cache.Clear();
            cache[s] = c;
            return c;
        }

        static float Hex(string s, int i, int n)
        {
            int v = Convert.ToInt32(s.Substring(i, n), 16);
            return n == 1 ? v * 17 / 255f : v / 255f;
        }

        static float Num(string s)
        {
            s = s.Trim();
            bool pct = s.EndsWith("%");
            if (pct) s = s.Substring(0, s.Length - 1);
            if (s.EndsWith("deg")) s = s.Substring(0, s.Length - 3);
            float v = float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
            return pct ? v / 100f : v;
        }

        static Color ParseRaw(string s)
        {
            try
            {
                if (s.StartsWith("#"))
                {
                    s = s.Substring(1);
                    if (s.Length == 3) return new Color(Hex(s, 0, 1), Hex(s, 1, 1), Hex(s, 2, 1), 1);
                    if (s.Length == 4) return new Color(Hex(s, 0, 1), Hex(s, 1, 1), Hex(s, 2, 1), Hex(s, 3, 1));
                    if (s.Length == 6) return new Color(Hex(s, 0, 2), Hex(s, 2, 2), Hex(s, 4, 2), 1);
                    if (s.Length == 8) return new Color(Hex(s, 0, 2), Hex(s, 2, 2), Hex(s, 4, 2), Hex(s, 6, 2));
                }
                int p = s.IndexOf('(');
                if (p > 0)
                {
                    string fn = s.Substring(0, p);
                    var parts = s.Substring(p + 1, s.LastIndexOf(')') - p - 1).Replace('/', ',').Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (fn.StartsWith("rgb"))
                    {
                        float a = parts.Length > 3 ? Num(parts[3]) : 1;
                        Func<string, float> ch = x => x.Trim().EndsWith("%") ? Num(x) : Num(x) / 255f;
                        return new Color(ch(parts[0]), ch(parts[1]), ch(parts[2]), a);
                    }
                    if (fn.StartsWith("hsl"))
                    {
                        float h = Num(parts[0]) / 360f, sat = Num(parts[1]), l = Num(parts[2]);
                        float a = parts.Length > 3 ? Num(parts[3]) : 1;
                        return Hsl(h, sat, l, a);
                    }
                }
                switch (s)
                {
                    case "white": return Color.white;
                    case "black": return Color.black;
                    case "transparent": return new Color(0, 0, 0, 0);
                    case "red": return new Color(1, 0, 0, 1);
                    case "gold": return new Color(1, 0.843f, 0, 1);
                }
            }
            catch (Exception) { }
            Debug.LogWarning("Bublinky: unknown color " + s);
            return Color.magenta;
        }

        public static Color Hsl(float h, float s, float l, float a)
        {
            h -= Mathf.Floor(h);
            float q = l < 0.5f ? l * (1 + s) : l + s - l * s, p = 2 * l - q;
            Func<float, float> f = t =>
            {
                if (t < 0) t += 1; if (t > 1) t -= 1;
                if (t < 1f / 6) return p + (q - p) * 6 * t;
                if (t < 0.5f) return q;
                if (t < 2f / 3) return p + (q - p) * (2f / 3 - t) * 6;
                return p;
            };
            return new Color(f(h + 1f / 3), f(h), f(h - 1f / 3), a);
        }
    }

    /// <summary>A canvas fill or stroke style: a flat color or a gradient. Strings convert implicitly.</summary>
    public sealed class Paint
    {
        public Color color;
        public Grad grad;
        public string css;
        static readonly Dictionary<string, Paint> cache = new Dictionary<string, Paint>();
        public static implicit operator Paint(string s)
        {
            if (s == null) return null;
            if (!cache.TryGetValue(s, out var p)) { p = new Paint { color = Css.Parse(s), css = s }; if (cache.Count > 4000) cache.Clear(); cache[s] = p; }
            return p;
        }
        public static implicit operator Paint(Grad g) => new Paint { grad = g, color = Color.white };
        public bool Opaque => grad == null ? color.a >= 0.999f : grad.Opaque;
        public override string ToString() => css ?? "gradient";
    }

    /// <summary>Linear or radial gradient, like CanvasGradient.</summary>
    public sealed class Grad
    {
        public bool radial;
        public double x0, y0, r0, x1, y1, r1;
        readonly List<(float, Color)> stops = new List<(float, Color)>();
        Texture2D tex; string texKey;
        static readonly Dictionary<string, Texture2D> texCache = new Dictionary<string, Texture2D>();

        public void addColorStop(double offset, string color) { stops.Add(((float)offset, Css.Parse(color))); tex = null; }

        public bool Opaque { get { foreach (var s in stops) if (s.Item2.a < 0.999f) return false; return true; } }

        public Texture2D Texture
        {
            get
            {
                if (tex != null) return tex;
                var sorted = new List<(float, Color)>(stops);
                sorted.Sort((a, b) => a.Item1.CompareTo(b.Item1));
                var sb = new System.Text.StringBuilder();
                foreach (var s in sorted) sb.Append(s.Item1.ToString(CultureInfo.InvariantCulture)).Append(':').Append(s.Item2.ToString()).Append(';');
                texKey = sb.ToString();
                if (texCache.TryGetValue(texKey, out tex) && tex != null) return tex;
                Gfx.Flush(); // no texture uploads inside an open batch
                tex = new Texture2D(256, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                var px = new Color[256];
                for (int i = 0; i < 256; i++)
                {
                    float t = i / 255f;
                    Color c;
                    if (sorted.Count == 0) c = Color.clear;
                    else if (t <= sorted[0].Item1) c = sorted[0].Item2;
                    else if (t >= sorted[sorted.Count - 1].Item1) c = sorted[sorted.Count - 1].Item2;
                    else
                    {
                        c = sorted[0].Item2;
                        for (int k = 1; k < sorted.Count; k++)
                            if (t <= sorted[k].Item1)
                            {
                                float a = sorted[k - 1].Item1, b = sorted[k].Item1;
                                c = Color.Lerp(sorted[k - 1].Item2, sorted[k].Item2, b > a ? (t - a) / (b - a) : 1);
                                break;
                            }
                    }
                    px[i] = c;
                }
                tex.SetPixels(px); tex.Apply(false, false);
                if (texCache.Count > 1200) texCache.Clear();
                texCache[texKey] = tex;
                return tex;
            }
        }
    }
}
