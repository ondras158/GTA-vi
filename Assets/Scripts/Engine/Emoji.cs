using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Emoji images (Noto Emoji, Apache 2.0) baked into Resources: plain and die-cut sticker versions.</summary>
    public static class Emoji
    {
        public const int Q = 160;           // emoji size inside the baked images
        public const int RawSize = 208;     // plain image: emoji centered with 15% padding (q * 1.3)
        public const int StickerSize = 244; // sticker: white outline and shadow around it (q * 1.3 + outline * 4)

        static readonly Dictionary<string, Img> raw = new Dictionary<string, Img>(), food = new Dictionary<string, Img>(), sticker = new Dictionary<string, Img>();
        static readonly Dictionary<string, string> keyOf = new Dictionary<string, string>();

        public static bool IsEmojiStart(int cp) =>
            (cp >= 0x1F000 && cp <= 0x1FAFF) || (cp >= 0x2600 && cp <= 0x27BF) || (cp >= 0x2B00 && cp <= 0x2BFF) || cp == 0x2122 || cp == 0x2139 || (cp >= 0x2190 && cp <= 0x21FF && false);

        /// <summary>Noto file key for an emoji string: code points in hex, without FE0F, joined by "_".</summary>
        public static string Key(string e)
        {
            if (keyOf.TryGetValue(e, out var k)) return k;
            var sb = new StringBuilder();
            for (int i = 0; i < e.Length; i += char.IsSurrogatePair(e, i) ? 2 : 1)
            {
                int cp = char.ConvertToUtf32(e, i);
                if (cp == 0xFE0F) continue;
                if (sb.Length > 0) sb.Append('_');
                sb.Append(cp.ToString("x"));
            }
            k = sb.ToString(); keyOf[e] = k;
            return k;
        }

        public static bool Has(string key) => Raw(key) != null;

        public static Img Raw(string key)
        {
            if (raw.TryGetValue(key, out var img)) return img;
            Gfx.Flush(); var t = Resources.Load<Texture2D>("Emoji/" + key);
            img = t ? new Img(t) { d = RawSize } : null;
            raw[key] = img;
            return img;
        }

        /// <summary>Glossy pictures of food and plants (Fluent Emoji by Microsoft, MIT licence); null when there is none.</summary>
        public static Img Food(string key)
        {
            if (food.TryGetValue(key, out var img)) return img;
            Gfx.Flush(); var t = Resources.Load<Texture2D>("Food/" + key);
            img = t ? new Img(t) : null;
            food[key] = img;
            return img;
        }

        public static Img Sticker(string key)
        {
            if (sticker.TryGetValue(key, out var img)) return img;
            Gfx.Flush(); var t = Resources.Load<Texture2D>("Sticker/" + key);
            img = t ? new Img(t) : null;
            sticker[key] = img;
            return img;
        }
    }
}
