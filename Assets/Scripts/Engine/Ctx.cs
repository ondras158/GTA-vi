using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>Something drawImage can draw: a texture plus how its alpha is stored.</summary>
    public class Img
    {
        public Texture tex;
        public bool premul;
        public int width, height; // pixels, like canvas.width
        public double d; // css size (silhouette helpers use .d)
        public Rect uv = new Rect(0, 0, 1, 1);
        public bool sil; public string silColor = "#3a3350"; // draw only the shape, in one dark color
        public Img() { }
        public Img(Texture t, bool premul = false) { tex = t; this.premul = premul; width = t ? t.width : 1; height = t ? t.height : 1; }
    }

    /// <summary>An offscreen canvas: a render texture with its own 2D context.</summary>
    public sealed class Layer : Img
    {
        public readonly RenderTexture rt;
        public readonly Ctx x;
        public Layer(int w, int h, int msaa = 4)
        {
            rt = Gfx.NewTarget(w, h, msaa);
            tex = rt; premul = true; width = rt.width; height = rt.height;
            x = new Ctx(this);
        }
        public Ctx getContext() => x;
        RenderTexture frozen;
        public void Release() { if (rt) { rt.Release(); UnityEngine.Object.Destroy(rt); } if (frozen) { frozen.Release(); UnityEngine.Object.Destroy(frozen); } }

        /// <summary>Copy the finished drawing into a plain texture and free the multisampled target (for caches that never change).</summary>
        public Img Freeze()
        {
            if (frozen) return this;
            Gfx.Invalidate();
            frozen = new RenderTexture(rt.width, rt.height, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, useMipMap = false };
            frozen.Create();
            Graphics.Blit(rt, frozen);
            rt.Release(); UnityEngine.Object.Destroy(rt);
            tex = frozen;
            return this;
        }
    }

    public sealed class TextMetrics { public double width; }

    /// <summary>A port of the HTML canvas 2D context, drawn with GL into a render texture.</summary>
    public sealed class Ctx
    {
        class State
        {
            public Mat m = Mat.Identity;
            public Paint fill = "#000000", stroke = "#000000";
            public double lineWidth = 1, globalAlpha = 1, miterLimit = 10;
            public string lineCap = "butt", lineJoin = "miter", textAlign = "start", textBaseline = "alphabetic", font = "10px sans-serif", comp = "source-over";
            public double[] dash = null; public double dashOffset;
            public List<ClipEntry> clips = new List<ClipEntry>();
            public State Clone()
            {
                var s = (State)MemberwiseClone();
                s.clips = new List<ClipEntry>(clips);
                return s;
            }
        }
        class ClipEntry { public List<SubPath> subs; public bool evenOdd; }

        public readonly Layer layer; // null for the main screen
        public RenderTexture Target => layer != null ? layer.rt : App.screenRT;
        State st = new State();
        readonly Stack<State> stack = new Stack<State>();
        readonly PathSink path = new PathSink();
        public Ctx(Layer l) { layer = l; }
        /// <summary>Colouring-book mode: outlines and dark spots stay as ink, every light surface becomes a see-through hole.</summary>
        public static bool lineArt;
        static readonly Color Ink = new Color(0.23f, 0.18f, 0.33f, 1);
        static float Luma(Color c) => c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;

        // ---------- state ----------
        public Paint fillStyle { get => st.fill; set { if (value != null) st.fill = value; } }
        public Paint strokeStyle { get => st.stroke; set { if (value != null) st.stroke = value; } }
        public double lineWidth { get => st.lineWidth; set { if (value > 0 && !double.IsInfinity(value) && !double.IsNaN(value)) st.lineWidth = value; } }
        public double globalAlpha { get => st.globalAlpha; set { if (value >= 0 && value <= 1) st.globalAlpha = value; else if (value > 1) st.globalAlpha = 1; } }
        public string lineCap { get => st.lineCap; set => st.lineCap = value; }
        public string lineJoin { get => st.lineJoin; set => st.lineJoin = value; }
        public double miterLimit { get => st.miterLimit; set => st.miterLimit = value; }
        public string textAlign { get => st.textAlign; set => st.textAlign = value; }
        public string textBaseline { get => st.textBaseline; set => st.textBaseline = value; }
        public string font { get => st.font; set => st.font = value; }
        public string globalCompositeOperation { get => st.comp; set => st.comp = value; }
        public double lineDashOffset { get => st.dashOffset; set => st.dashOffset = value; }
        public void setLineDash(double[] d) { st.dash = d == null || d.Length == 0 ? null : (d.Length % 2 == 1 ? Concat(d, d) : (double[])d.Clone()); }
        public void setLineDash(int[] d) { var a = new double[d.Length]; for (int i = 0; i < d.Length; i++) a[i] = d[i]; setLineDash(a); }
        static double[] Concat(double[] a, double[] b) { var r = new double[a.Length + b.Length]; a.CopyTo(r, 0); b.CopyTo(r, a.Length); return r; }

        public void save() { stack.Push(st.Clone()); }
        public void restore()
        {
            if (stack.Count == 0) return;
            var prev = st; st = stack.Pop();
            if (prev.clips.Count != st.clips.Count) RebuildClip();
        }
        /// <summary>Drop all saved states and clips (used at the start of each frame).</summary>
        public void ResetState() { stack.Clear(); st = new State(); path.Clear(); }

        public void translate(double x, double y) { st.m = st.m.Mul(new Mat(1, 0, 0, 1, x, y)); }
        public void scale(double x, double y) { st.m = st.m.Mul(new Mat(x, 0, 0, y, 0, 0)); }
        public void rotate(double a) { double c = System.Math.Cos(a), s = System.Math.Sin(a); st.m = st.m.Mul(new Mat(c, s, -s, c, 0, 0)); }
        public void transform(double a, double b, double c, double d, double e, double f) { st.m = st.m.Mul(new Mat(a, b, c, d, e, f)); }
        public void setTransform(double a, double b, double c, double d, double e, double f) { st.m = new Mat(a, b, c, d, e, f); }
        public void resetTransform() { st.m = Mat.Identity; }
        public Mat getTransform() => st.m;
        public void setTransform(Mat m) { st.m = m; }

        // ---------- path ----------
        public void beginPath() { path.Clear(); }
        public void moveTo(double x, double y) { path.m = st.m; path.moveTo(x, y); }
        public void lineTo(double x, double y) { path.m = st.m; path.lineTo(x, y); }
        public void closePath() { path.closePath(); }
        public void rect(double x, double y, double w, double h) { path.m = st.m; path.rect(x, y, w, h); }
        public void roundRect(double x, double y, double w, double h, double r) { path.m = st.m; path.roundRect(x, y, w, h, r); }
        public void quadraticCurveTo(double a, double b, double x, double y) { path.m = st.m; path.quadraticCurveTo(a, b, x, y); }
        public void bezierCurveTo(double a, double b, double c, double d, double x, double y) { path.m = st.m; path.bezierCurveTo(a, b, c, d, x, y); }
        public void arc(double x, double y, double r, double a0, double a1, bool ccw = false) { path.m = st.m; path.arc(x, y, System.Math.Max(0, r), a0, a1, ccw); }
        public void ellipse(double x, double y, double rx, double ry, double rot, double a0, double a1, bool ccw = false) { path.m = st.m; path.ellipse(x, y, System.Math.Max(0, rx), System.Math.Max(0, ry), rot, a0, a1, ccw); }
        public void arcTo(double x1, double y1, double x2, double y2, double r) { path.m = st.m; path.arcTo(x1, y1, x2, y2, r); }

        readonly PathSink tmp = new PathSink();
        List<SubPath> Resolve(Path2D p)
        {
            if (p == null) return path.subs;
            tmp.Clear(); tmp.m = st.m; p.Replay(tmp);
            return tmp.subs;
        }

        // ---------- composite ----------
        BlendMode Blend(bool premulSource)
        {
            switch (st.comp)
            {
                case "destination-out": return BlendMode.Erase;
                case "source-in": return BlendMode.SourceIn;
                case "copy": return BlendMode.Premul;
                default: return premulSource ? BlendMode.Premul : BlendMode.Normal;
            }
        }

        void Activate() { Gfx.Target(Target); }

        Color PaintColor(Paint p, out Texture tex, out int mode, out float r0, out Mat inv)
        {
            float ga = (float)st.globalAlpha;
            inv = Mat.Identity; r0 = 0;
            if (p.grad == null) { tex = null; mode = 0; var c = p.color; c.a *= ga; return c; }
            tex = p.grad.Texture; mode = p.grad.radial ? 3 : 2; inv = st.m.Inverse();
            if (p.grad.radial) r0 = p.grad.r1 > 0 ? (float)(p.grad.r0 / p.grad.r1) : 0;
            return new Color(1, 1, 1, ga);
        }

        void Vtx(Vector2 v, Color c, Paint p, Mat inv)
        {
            if (p.grad == null) { Gfx.V(v, c, 0, 0); return; }
            var g = p.grad;
            var u = inv.Apply(v.x, v.y);
            if (!g.radial)
            {
                double dx = g.x1 - g.x0, dy = g.y1 - g.y0, l2 = dx * dx + dy * dy;
                double t = l2 > 0 ? ((u.x - g.x0) * dx + (u.y - g.y0) * dy) / l2 : 0;
                Gfx.V(v, c, (float)t, 0.5f);
            }
            else
            {
                double r = g.r1 > 0 ? g.r1 : 1;
                Gfx.V(v, c, (float)((u.x - g.x1) / r), (float)((u.y - g.y1) / r));
            }
        }

        static void Bounds(List<SubPath> subs, out float x0, out float y0, out float x1, out float y1)
        {
            x0 = y0 = float.MaxValue; x1 = y1 = float.MinValue;
            foreach (var s in subs) foreach (var p in s.pts) { if (p.x < x0) x0 = p.x; if (p.y < y0) y0 = p.y; if (p.x > x1) x1 = p.x; if (p.y > y1) y1 = p.y; }
            x0 -= 1; y0 -= 1; x1 += 1; y1 += 1;
        }

        void Fan(List<Vector2> p, Color c, Paint paint, Mat inv)
        {
            for (int i = 1; i + 1 < p.Count; i++) { Vtx(p[0], c, paint, inv); Vtx(p[i], c, paint, inv); Vtx(p[i + 1], c, paint, inv); }
        }

        void Quad(float x0, float y0, float x1, float y1, Color c, Paint paint, Mat inv)
        {
            var a = new Vector2(x0, y0); var b = new Vector2(x1, y0); var d = new Vector2(x1, y1); var e = new Vector2(x0, y1);
            Vtx(a, c, paint, inv); Vtx(b, c, paint, inv); Vtx(d, c, paint, inv);
            Vtx(a, c, paint, inv); Vtx(d, c, paint, inv); Vtx(e, c, paint, inv);
        }

        /// <summary>Fill device-space polygons with the given paint (nonzero or evenodd), clipped by the current clip.</summary>
        void FillSubs(List<SubPath> subs, Paint paint, bool evenOdd)
        {
            int nonEmpty = 0;
            foreach (var s in subs) if (s.pts.Count >= 3) nonEmpty++;
            if (nonEmpty == 0) return;
            Activate();
            var c = PaintColor(paint, out var tex, out var mode, out var r0, out var inv);
            if (c.a <= 0 && st.comp != "destination-out" && st.comp != "copy") return;
            var blend = Blend(false);
            if (lineArt)
            {
                if (paint.grad == null && c.a < 0.9f) return;
                bool dark = paint.grad == null && Luma(c) < 0.27f; if (!dark) blend = BlendMode.Erase;
                paint = "#fff"; tex = null; mode = 0; r0 = 0; inv = Mat.Identity; c = dark ? Ink : Color.white;
            }
            bool simple = true; int orient = 0;
            foreach (var s in subs)
            {
                if (s.pts.Count < 3) continue;
                if (!Geo.Convex(s.pts)) { simple = false; break; }
                int o = Geo.SignedArea(s.pts) >= 0 ? 1 : -1;
                if (orient == 0) orient = o; else if (o != orient) { simple = false; break; }
            }
            if (simple && nonEmpty > 1 && (evenOdd || !(paint.Opaque && st.globalAlpha >= 0.999) || blend != BlendMode.Normal)) simple = false;
            if (simple)
            {
                Gfx.State(tex, mode, blend, StencilMode.Draw, r0);
                foreach (var s in subs) if (s.pts.Count >= 3) Fan(s.pts, c, paint, inv);
                return;
            }
            // stencil, then cover
            Gfx.State(null, 0, BlendMode.Normal, evenOdd ? StencilMode.WindEO : StencilMode.WindNZ);
            foreach (var s in subs) if (s.pts.Count >= 3) Fan(s.pts, Color.white, (Paint)"#fff", Mat.Identity);
            Bounds(subs, out var x0, out var y0, out var x1, out var y1);
            Gfx.State(tex, mode, blend, evenOdd ? StencilMode.CoverEO : StencilMode.CoverNZ, r0);
            Quad(x0, y0, x1, y1, c, paint, inv);
        }

        public void fill() => FillSubs(path.subs, st.fill, false);
        public void fill(string rule) => FillSubs(path.subs, st.fill, rule == "evenodd");
        public void fill(Path2D p, string rule = "nonzero") => FillSubs(Resolve(p), st.fill, rule == "evenodd");

        public void fillRect(double x, double y, double w, double h)
        {
            var sink = new PathSink { m = st.m };
            sink.rect(x, y, w, h);
            FillSubs(sink.subs, st.fill, false);
        }

        public void clearRect(double x, double y, double w, double h)
        {
            var sink = new PathSink { m = st.m };
            sink.rect(x, y, w, h);
            if (sink.subs[0].pts.Count < 3) return;
            Activate();
            Gfx.State(null, 0, BlendMode.Clear, StencilMode.Draw);
            Fan(sink.subs[0].pts, Color.clear, (Paint)"#fff", Mat.Identity);
        }

        public void strokeRect(double x, double y, double w, double h)
        {
            var sink = new PathSink { m = st.m };
            sink.rect(x, y, w, h);
            StrokeSubs(sink.subs);
        }

        // ---------- clip ----------
        public void clip() => clip((Path2D)null, "nonzero");
        public void clip(string rule) => clip((Path2D)null, rule);
        public void clip(Path2D p, string rule = "nonzero")
        {
            var subs = Resolve(p);
            var copy = new List<SubPath>();
            foreach (var s in subs) { var n = new SubPath { closed = s.closed }; n.pts.AddRange(s.pts); copy.Add(n); }
            var e = new ClipEntry { subs = copy, evenOdd = rule == "evenodd" };
            st.clips.Add(e);
            ApplyClip(e);
        }

        void ApplyClip(ClipEntry e)
        {
            Activate();
            Gfx.State(null, 0, BlendMode.Normal, e.evenOdd ? StencilMode.WindEO : StencilMode.WindNZ);
            foreach (var s in e.subs) if (s.pts.Count >= 3) Fan(s.pts, Color.white, (Paint)"#fff", Mat.Identity);
            var rt = Target;
            Gfx.State(null, 0, BlendMode.Normal, StencilMode.ClipSet);
            Quad(-1, -1, rt.width + 1, rt.height + 1, Color.white, (Paint)"#fff", Mat.Identity);
            Bounds(e.subs, out var x0, out var y0, out var x1, out var y1);
            Gfx.State(null, 0, BlendMode.Normal, StencilMode.ResetLow);
            Quad(x0, y0, x1, y1, Color.white, (Paint)"#fff", Mat.Identity);
        }

        void RebuildClip()
        {
            Activate();
            var rt = Target;
            Gfx.State(null, 0, BlendMode.Normal, StencilMode.ClipReset);
            Quad(-1, -1, rt.width + 1, rt.height + 1, Color.white, (Paint)"#fff", Mat.Identity);
            foreach (var e in st.clips) ApplyClip(e);
        }

        /// <summary>Forget any clip left in the stencil buffer (frame start).</summary>
        public void ResetClipStencil()
        {
            Activate();
            var rt = Target;
            Gfx.State(null, 0, BlendMode.Normal, StencilMode.ClipReset);
            Quad(-1, -1, rt.width + 1, rt.height + 1, Color.white, (Paint)"#fff", Mat.Identity);
            Gfx.State(null, 0, BlendMode.Normal, StencilMode.ResetLow);
            Quad(-1, -1, rt.width + 1, rt.height + 1, Color.white, (Paint)"#fff", Mat.Identity);
        }

        public bool isPointInPath(double x, double y, string rule = "nonzero")
        {
            var p = st.m.Apply(x, y);
            return Geo.Winding(path.subs, p.x, p.y, rule == "evenodd") != 0;
        }
        public bool isPointInPath(Path2D path2, double x, double y, string rule = "nonzero")
        {
            var subs = Resolve(path2);
            return Geo.Winding(subs, (float)x, (float)y, rule == "evenodd") != 0;
        }

        // ---------- stroke ----------
        public void stroke() => StrokeSubs(path.subs);
        public void stroke(Path2D p) => StrokeSubs(Resolve(p));

        readonly List<Vector2> tris = new List<Vector2>(4096);

        void StrokeSubs(List<SubPath> subs)
        {
            double sc = st.m.Scale;
            float hw = (float)(st.lineWidth * sc / 2);
            if (hw <= 0.0001f) return;
            if (hw < 0.35f) hw = 0.35f; // hairlines stay visible
            tris.Clear();
            foreach (var s in subs)
            {
                if (st.dash != null) { foreach (var piece in Dash(s, (float)sc)) StrokePoly(piece, false, true, hw); }
                else StrokePoly(s.pts, s.closed, s.hasSeg, hw);
            }
            if (tris.Count == 0) return;
            Activate();
            var paint = st.stroke;
            var c = PaintColor(paint, out var tex, out var mode, out var r0, out var inv);
            if (c.a <= 0 && st.comp != "destination-out") return;
            if (lineArt && st.comp != "destination-out") { if (paint.grad != null || c.a < 0.6f || Luma(c) > 0.78f) return; paint = "#fff"; tex = null; mode = 0; r0 = 0; inv = Mat.Identity; c = Ink; }
            var blend = Blend(false);
            bool opaque = paint.Opaque && st.globalAlpha >= 0.999 && blend == BlendMode.Normal;
            if (opaque)
            {
                Gfx.State(tex, mode, blend, StencilMode.Draw, r0);
                for (int i = 0; i < tris.Count; i++) Vtx(tris[i], c, paint, inv);
                return;
            }
            Gfx.State(tex, mode, blend, StencilMode.Once, r0);
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            for (int i = 0; i < tris.Count; i++)
            {
                var v = tris[i]; Vtx(v, c, paint, inv);
                if (v.x < x0) x0 = v.x; if (v.y < y0) y0 = v.y; if (v.x > x1) x1 = v.x; if (v.y > y1) y1 = v.y;
            }
            Gfx.State(null, 0, BlendMode.Normal, StencilMode.ResetLow);
            Quad(x0 - 1, y0 - 1, x1 + 1, y1 + 1, Color.white, (Paint)"#fff", Mat.Identity);
        }

        List<List<Vector2>> Dash(SubPath s, float sc)
        {
            var res = new List<List<Vector2>>();
            var pts = new List<Vector2>(s.pts);
            if (s.closed && pts.Count > 1) pts.Add(pts[0]);
            var d = st.dash; double total = 0; foreach (var x in d) total += x;
            if (total <= 0) { res.Add(pts); return res; }
            int idx = 0; double left = d[0] * sc; bool on = true;
            double off = (st.dashOffset * sc) % (total * sc);
            while (off > 0) { if (off >= left) { off -= left; idx = (idx + 1) % d.Length; left = d[idx] * sc; on = !on; } else { left -= off; off = 0; } }
            List<Vector2> cur = on ? new List<Vector2> { pts[0] } : null;
            for (int i = 1; i < pts.Count; i++)
            {
                Vector2 a = pts[i - 1], b = pts[i];
                float segLen = Vector2.Distance(a, b), pos = 0;
                while (segLen - pos > 1e-4f)
                {
                    float step = Mathf.Min((float)left, segLen - pos);
                    pos += step; left -= step;
                    var p = Vector2.Lerp(a, b, pos / segLen);
                    if (on) cur.Add(p);
                    if (left <= 1e-4)
                    {
                        if (on) { if (cur.Count > 1) res.Add(cur); cur = null; }
                        else cur = new List<Vector2> { p };
                        on = !on; idx = (idx + 1) % d.Length; left = d[idx] * sc;
                        if (left <= 0) left = 1e-3;
                    }
                }
            }
            if (on && cur != null && cur.Count > 1) res.Add(cur);
            return res;
        }

        void T(Vector2 a, Vector2 b, Vector2 c) { tris.Add(a); tris.Add(b); tris.Add(c); }

        void Disc(Vector2 c, float r, float a0, float a1)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Abs(a1 - a0) * Mathf.Sqrt(r) * 0.9f), 2, 48);
            Vector2 prev = c + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * r;
            for (int i = 1; i <= n; i++)
            {
                float a = a0 + (a1 - a0) * i / n;
                var p = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                T(c, prev, p); prev = p;
            }
        }

        void StrokePoly(List<Vector2> src, bool closed, bool hasSeg, float hw)
        {
            int n = src.Count;
            if (n == 0) return;
            if (n == 1)
            {
                if (hasSeg && st.lineCap == "round") Disc(src[0], hw, 0, Mathf.PI * 2);
                else if (hasSeg && st.lineCap == "square") { var p = src[0]; T(p + new Vector2(-hw, -hw), p + new Vector2(hw, -hw), p + new Vector2(hw, hw)); T(p + new Vector2(-hw, -hw), p + new Vector2(hw, hw), p + new Vector2(-hw, hw)); }
                return;
            }
            var pts = src;
            if (closed && n > 2 && (pts[0] - pts[n - 1]).sqrMagnitude < 0.0001f) { pts = new List<Vector2>(src); pts.RemoveAt(pts.Count - 1); n--; }
            if (n < 2) return;
            int segs = closed ? n : n - 1;
            string cap = st.lineCap, join = st.lineJoin;
            for (int i = 0; i < segs; i++)
            {
                Vector2 a = pts[i], b = pts[(i + 1) % n];
                var dir = b - a; float len = dir.magnitude;
                if (len < 1e-5f) continue;
                dir /= len;
                var nrm = new Vector2(-dir.y, dir.x) * hw;
                if (!closed && cap == "square")
                {
                    if (i == 0) a -= dir * hw;
                    if (i == segs - 1) b += dir * hw;
                }
                T(a + nrm, b + nrm, b - nrm); T(a + nrm, b - nrm, a - nrm);
            }
            // joins
            int jStart = closed ? 0 : 1, jEnd = closed ? n : n - 1;
            for (int i = jStart; i < jEnd; i++)
            {
                Vector2 p = pts[i], prev = pts[(i - 1 + n) % n], next = pts[(i + 1) % n];
                var d0 = (p - prev); var d1 = (next - p);
                if (d0.sqrMagnitude < 1e-10f || d1.sqrMagnitude < 1e-10f) continue;
                d0.Normalize(); d1.Normalize();
                float cross = d0.x * d1.y - d0.y * d1.x, dot = Vector2.Dot(d0, d1);
                if (Mathf.Abs(cross) < 1e-6f && dot > 0) continue;
                float s = cross > 0 ? -1 : 1; // outer side
                var n0 = new Vector2(-d0.y, d0.x) * hw * s; var n1 = new Vector2(-d1.y, d1.x) * hw * s;
                if (join == "round")
                {
                    float a0 = Mathf.Atan2(n0.y, n0.x), a1 = Mathf.Atan2(n1.y, n1.x);
                    float da = Mathf.DeltaAngle(a0 * Mathf.Rad2Deg, a1 * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                    Disc(p, hw, a0, a0 + da);
                }
                else if (join == "miter")
                {
                    var mid = (n0 + n1); float ml = mid.magnitude;
                    float cosHalf = ml > 1e-6f ? Vector2.Dot(mid / ml, n0 / hw) : 0;
                    if (cosHalf > 1e-3f && 1 / cosHalf <= st.miterLimit)
                    {
                        var mp = p + mid / ml * (hw / cosHalf);
                        T(p, p + n0, mp); T(p, mp, p + n1);
                    }
                    else T(p, p + n0, p + n1);
                }
                else T(p, p + n0, p + n1);
            }
            if (!closed && cap == "round")
            {
                var d0 = (pts[1] - pts[0]).normalized; var d1 = (pts[n - 1] - pts[n - 2]).normalized;
                float a0 = Mathf.Atan2(d0.y, d0.x);
                Disc(pts[0], hw, a0 + Mathf.PI / 2, a0 + Mathf.PI * 1.5f);
                float a1 = Mathf.Atan2(d1.y, d1.x);
                Disc(pts[n - 1], hw, a1 - Mathf.PI / 2, a1 + Mathf.PI / 2);
            }
        }

        // ---------- images ----------
        public void drawImage(Img img, double x, double y) => drawImage(img, x, y, img.width, img.height);

        public void drawImage(Img img, double x, double y, double w, double h)
        {
            if (img == null || img.tex == null) return;
            if (img.sil) { drawTinted(img, x, y, w, h, img.silColor); return; }
            DrawImageQuad(img, img.uv, x, y, w, h);
        }

        public void drawImage(Img img, double sx, double sy, double sw, double sh, double x, double y, double w, double h)
        {
            if (img == null || img.tex == null) return;
            var r = new Rect(img.uv.x + (float)(sx / img.width) * img.uv.width, img.uv.y + (float)(sy / img.height) * img.uv.height,
                (float)(sw / img.width) * img.uv.width, (float)(sh / img.height) * img.uv.height);
            DrawImageQuad(img, r, x, y, w, h);
        }

        /// <summary>Draw only the image's shape, filled with a flat color (like source-in tinting).</summary>
        public void drawTinted(Img img, double x, double y, double w, double h, string color)
        {
            if (img == null || img.tex == null) return;
            Activate();
            var c = Css.Parse(color); c.a *= (float)st.globalAlpha;
            Gfx.State(img.tex, 1, Blend(false), StencilMode.Draw);
            QuadUV(img.uv, x, y, w, h, c, img.tex is RenderTexture);
        }

        void DrawImageQuad(Img img, Rect uv, double x, double y, double w, double h)
        {
            Activate();
            float ga = (float)st.globalAlpha;
            var blend = Blend(img.premul);
            Color c = img.premul ? new Color(ga, ga, ga, ga) : new Color(1, 1, 1, ga);
            if (blend == BlendMode.Erase) c = new Color(1, 1, 1, ga);
            Gfx.State(img.tex, 0, blend, StencilMode.Draw);
            QuadUV(uv, x, y, w, h, c, img.tex is RenderTexture);
        }

        void QuadUV(Rect uv, double x, double y, double w, double h, Color c, bool flipY)
        {
            var a = st.m.Apply(x, y); var b = st.m.Apply(x + w, y); var d = st.m.Apply(x + w, y + h); var e = st.m.Apply(x, y + h);
            float u0 = uv.xMin, u1 = uv.xMax;
            // textures are stored bottom-up; render textures drawn by us are top-down
            float vTop = flipY ? uv.yMin : 1 - uv.yMin, vBot = flipY ? uv.yMax : 1 - uv.yMax;
            if (flipY && !App.rtFlipped) { vTop = 1 - uv.yMin; vBot = 1 - uv.yMax; }
            Gfx.V(a, c, u0, vTop); Gfx.V(b, c, u1, vTop); Gfx.V(d, c, u1, vBot);
            Gfx.V(a, c, u0, vTop); Gfx.V(d, c, u1, vBot); Gfx.V(e, c, u0, vBot);
        }

        // ---------- text ----------
        public TextMetrics measureText(string text) => new TextMetrics { width = TextDraw.Measure(Lang.T(text), st.font) };

        public void fillText(string text, double x, double y, double maxWidth = 0) => TextAt(Lang.T(text), x, y, maxWidth, false);
        public void strokeText(string text, double x, double y, double maxWidth = 0) => TextAt(Lang.T(text), x, y, maxWidth, true);

        void TextAt(string text, double x, double y, double maxWidth, bool strokeIt)
        {
            if (string.IsNullOrEmpty(text)) return;
            Activate();
            var paint = strokeIt ? st.stroke : st.fill;
            Color c = paint.grad != null ? Color.white : paint.color; c.a *= (float)st.globalAlpha;
            double w = TextDraw.Measure(text, st.font);
            double sx = 1;
            if (maxWidth > 0 && w > maxWidth) { sx = maxWidth / w; w = maxWidth; }
            string al = st.textAlign;
            double ox = al == "center" ? -w / 2 : (al == "right" || al == "end") ? -w : 0;
            double size = TextDraw.Size(st.font);
            double oy;
            switch (st.textBaseline)
            {
                case "top": oy = size * 0.82; break;
                case "hanging": oy = size * 0.72; break;
                case "middle": oy = size * 0.33; break;
                case "bottom": case "ideographic": oy = -size * 0.22; break;
                default: oy = 0; break;
            }
            var m = st.m.Mul(new Mat(1, 0, 0, 1, x, y)).Mul(new Mat(sx, 0, 0, 1, ox * (1 / sx), oy));
            if (strokeIt)
            {
                double r = st.lineWidth / 2;
                int n = r * st.m.Scale > 5 ? 28 : 12; for (int k = 0; k < n; k++)
                {
                    double a = k * 2 * System.Math.PI / n;
                    TextDraw.Draw(text, st.font, m.Mul(new Mat(1, 0, 0, 1, System.Math.Cos(a) * r, System.Math.Sin(a) * r)), c, Blend(false), false);
                }
                TextDraw.Draw(text, st.font, m, c, Blend(false), false);
            }
            else TextDraw.Draw(text, st.font, m, c, Blend(false), true);
        }

        // ---------- gradients ----------
        public Grad createLinearGradient(double x0, double y0, double x1, double y1) => new Grad { x0 = x0, y0 = y0, x1 = x1, y1 = y1 };
        public Grad createRadialGradient(double x0, double y0, double r0, double x1, double y1, double r1) => new Grad { radial = true, x0 = x0, y0 = y0, r0 = r0, x1 = x1, y1 = y1, r1 = r1 };
    }
}
