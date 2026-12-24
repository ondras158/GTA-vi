using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Canvas-style text in Baloo 2 (OFL), the built-in font for the few signs it lacks; emoji inside text are drawn as images.</summary>
    public static class TextDraw
    {
        static Font font, plain;
        /// <summary>Baloo 2 has smaller letters than the built-in font the layouts were made for.</summary>
        const double Grow = 1.16;
        static readonly Dictionary<string, (double size, bool bold)> fontCache = new Dictionary<string, (double, bool)>();
        public const int RequestMax = 160;

        public static void Init()
        {
            if (font != null) return;
            try
            {
                font = Resources.Load<Font>("Fonts/Baloo2");
            }
            catch { font = null; }
            plain = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = plain;
        }

        /// <summary>Parse "800 24px Nunito" into a pixel size and boldness.</summary>
        public static (double size, bool bold) Parse(string f)
        {
            if (f == null) return (10, false);
            if (fontCache.TryGetValue(f, out var r)) return r;
            double size = 10; bool bold = f.Contains("bold");
            foreach (var part in f.Split(' '))
            {
                if (part.EndsWith("px") && double.TryParse(part.Substring(0, part.Length - 2), NumberStyles.Float, CultureInfo.InvariantCulture, out var s)) size = s;
                else if (int.TryParse(part, out var wgt) && wgt >= 600) bold = true;
            }
            r = (size, bold);
            if (fontCache.Count > 2000) fontCache.Clear();
            fontCache[f] = r;
            return r;
        }

        public static double Size(string f) => Parse(f).size;

        struct Run { public string text; public string emojiKey; public bool sign; }

        static readonly Dictionary<string, List<Run>> runCache = new Dictionary<string, List<Run>>();

        static List<Run> Runs(string s)
        {
            if (runCache.TryGetValue(s, out var runs)) return runs;
            runs = new List<Run>();
            var sb = new StringBuilder();
            int i = 0;
            while (i < s.Length)
            {
                int cp = char.ConvertToUtf32(s, i);
                int len = char.IsSurrogatePair(s, i) ? 2 : 1;
                if (Emoji.IsEmojiStart(cp))
                {
                    int j = i + len;
                    var key = new StringBuilder(cp.ToString("x"));
                    while (j < s.Length)
                    {
                        int c2 = char.ConvertToUtf32(s, j); int l2 = char.IsSurrogatePair(s, j) ? 2 : 1;
                        if (c2 == 0xFE0F) { j += l2; continue; }
                        if (c2 == 0x200D && j + 1 < s.Length) { int c3 = char.ConvertToUtf32(s, j + 1); int l3 = char.IsSurrogatePair(s, j + 1) ? 2 : 1; key.Append("_200d_").Append(c3.ToString("x")); j += 1 + l3; continue; }
                        if (c2 >= 0x1F3FB && c2 <= 0x1F3FF) { key.Append('_').Append(c2.ToString("x")); j += l2; continue; }
                        break;
                    }
                    var k = key.ToString();
                    if (Emoji.Has(k))
                    {
                        if (sb.Length > 0) { runs.Add(new Run { text = sb.ToString() }); sb.Clear(); }
                        runs.Add(new Run { emojiKey = k });
                        i = j; continue;
                    }
                }
                if (cp >= 0x2500 && cp != 0xFE0F)
                {
                    if (sb.Length > 0) { runs.Add(new Run { text = sb.ToString() }); sb.Clear(); }
                    runs.Add(new Run { text = s.Substring(i, len), sign = true });
                }
                else if (cp != 0xFE0F) sb.Append(s, i, len);
                i += len;
            }
            if (sb.Length > 0) runs.Add(new Run { text = sb.ToString() });
            if (runCache.Count > 3000) runCache.Clear();
            runCache[s] = runs;
            return runs;
        }

        const double EmojiAdvance = 1.18;

        public static double Measure(string text, string f)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            Init();
            var (size, bold) = Parse(f);
            double big = size * Grow; int req = Mathf.Clamp((int)System.Math.Round(big), 4, RequestMax);
            var style = bold ? FontStyle.Bold : FontStyle.Normal;
            double scale = big / req, w = 0;
            Gfx.Flush(); // new glyphs upload the font texture, which in the browser would replace the texture of an open batch
            foreach (var r in Runs(text))
            {
                if (r.emojiKey != null) { w += size * EmojiAdvance; continue; }
                var fo = r.sign ? plain : font;
                fo.RequestCharactersInTexture(r.text, req, style);
                foreach (char ch in r.text)
                    if (fo.GetCharacterInfo(ch, out var ci, req, style)) w += ci.advance * scale;
            }
            return w;
        }

        /// <summary>Draw text with its baseline-left at the origin of m (in device pixels).</summary>
        public static void Draw(string text, string f, Mat m, Color c, BlendMode blend, bool withEmoji)
        {
            Init();
            var (size, bold) = Parse(f);
            double big = size * Grow, dev = big * m.Scale;
            int req = Mathf.Clamp((int)System.Math.Round(dev), 4, RequestMax);
            var style = bold ? FontStyle.Bold : FontStyle.Normal;
            double k = big / req; // font pixels -> user units
            double x = 0;
            var runs = Runs(text);
            // make sure every glyph is in the texture before reading any coordinates
            Gfx.Flush();
            foreach (var r in runs) if (r.text != null) (r.sign ? plain : font).RequestCharactersInTexture(r.text, req, style);
            foreach (var r in runs)
            {
                if (r.emojiKey != null)
                {
                    if (withEmoji)
                    {
                        var img = Emoji.Raw(r.emojiKey);
                        if (img != null)
                        {
                            double es = size * 1.3; // raw emoji images carry 15% padding on each side
                            double cx = x + size * EmojiAdvance / 2, cy = -size * 0.36;
                            Gfx.Flush();
                            Gfx.State(img.tex, 0, blend == BlendMode.Normal ? BlendMode.Normal : blend, StencilMode.Draw);
                            var col = new Color(1, 1, 1, c.a);
                            Quad(m, cx - es / 2, cy - es / 2, cx + es / 2, cy + es / 2, col, 0, 1, 1, 0);
                        }
                    }
                    x += size * EmojiAdvance;
                    continue;
                }
                var fo = r.sign ? plain : font;
                Gfx.State(fo.material.mainTexture, 1, blend, StencilMode.Draw);
                foreach (char ch in r.text)
                {
                    if (!fo.GetCharacterInfo(ch, out var ci, req, style)) continue;
                    double x0 = x + ci.minX * k, x1 = x + ci.maxX * k, y0 = -ci.maxY * k, y1 = -ci.minY * k;
                    if (ci.maxX > ci.minX)
                    {
                        var a = m.Apply(x0, y0); var b = m.Apply(x1, y0); var d = m.Apply(x1, y1); var e = m.Apply(x0, y1);
                        Gfx.V(a, c, ci.uvTopLeft.x, ci.uvTopLeft.y); Gfx.V(b, c, ci.uvTopRight.x, ci.uvTopRight.y); Gfx.V(d, c, ci.uvBottomRight.x, ci.uvBottomRight.y);
                        Gfx.V(a, c, ci.uvTopLeft.x, ci.uvTopLeft.y); Gfx.V(d, c, ci.uvBottomRight.x, ci.uvBottomRight.y); Gfx.V(e, c, ci.uvBottomLeft.x, ci.uvBottomLeft.y);
                    }
                    x += ci.advance * k;
                }
            }
            Gfx.Flush(); // glyph uvs may move when the next string asks for new characters
        }

        static void Quad(Mat m, double x0, double y0, double x1, double y1, Color c, float u0, float v0, float u1, float v1)
        {
            var a = m.Apply(x0, y0); var b = m.Apply(x1, y0); var d = m.Apply(x1, y1); var e = m.Apply(x0, y1);
            Gfx.V(a, c, u0, v0); Gfx.V(b, c, u1, v0); Gfx.V(d, c, u1, v1);
            Gfx.V(a, c, u0, v0); Gfx.V(d, c, u1, v1); Gfx.V(e, c, u0, v1);
        }
    }
}
