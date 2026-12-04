using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bublinky
{
    /// <summary>2D affine transform in canvas order: x' = a*x + c*y + e, y' = b*x + d*y + f.</summary>
    public struct Mat
    {
        public double a, b, c, d, e, f;
        public static readonly Mat Identity = new Mat { a = 1, d = 1 };
        public Mat(double a, double b, double c, double d, double e, double f) { this.a = a; this.b = b; this.c = c; this.d = d; this.e = e; this.f = f; }
        public Vector2 Apply(double x, double y) => new Vector2((float)(a * x + c * y + e), (float)(b * x + d * y + f));
        /// <summary>this * m (m applied first).</summary>
        public Mat Mul(Mat m) => new Mat(a * m.a + c * m.b, b * m.a + d * m.b, a * m.c + c * m.d, b * m.c + d * m.d, a * m.e + c * m.f + e, b * m.e + d * m.f + f);
        public double Scale => System.Math.Sqrt(System.Math.Abs(a * d - b * c));
        public Mat Inverse()
        {
            double det = a * d - b * c;
            if (System.Math.Abs(det) < 1e-12) return Identity;
            double id = 1 / det;
            return new Mat(d * id, -b * id, -c * id, a * id, (c * f - d * e) * id, (b * e - a * f) * id);
        }
    }

    public sealed class SubPath
    {
        public readonly List<Vector2> pts = new List<Vector2>();
        public bool closed;
        public bool hasSeg; // a lineTo/curve was added (a zero-length line still gets round caps)
    }

    /// <summary>Collects a path as flattened polylines in device pixels, using the transform current at each call (canvas semantics).</summary>
    public sealed class PathSink
    {
        public readonly List<SubPath> subs = new List<SubPath>();
        public Mat m = Mat.Identity;
        SubPath cur;
        double lx, ly; bool hasLast; // last point in user space
        double sx, sy; // start of current subpath in user space

        public void Clear() { subs.Clear(); cur = null; hasLast = false; }
        double Tol => 0.3 / System.Math.Max(1e-6, m.Scale); // flattening tolerance in user units

        void Add(double x, double y)
        {
            var p = m.Apply(x, y);
            if (cur.pts.Count > 0)
            {
                var q = cur.pts[cur.pts.Count - 1];
                if (Mathf.Abs(q.x - p.x) < 0.01f && Mathf.Abs(q.y - p.y) < 0.01f) { lx = x; ly = y; return; }
            }
            cur.pts.Add(p); lx = x; ly = y; hasLast = true;
        }

        public void moveTo(double x, double y)
        {
            cur = new SubPath(); subs.Add(cur);
            sx = x; sy = y; Add(x, y);
        }

        void Ensure(double x, double y) { if (cur == null || cur.closed) { if (cur != null && cur.closed) { moveTo(sx, sy); } else moveTo(x, y); } }

        public void lineTo(double x, double y)
        {
            if (cur == null) { moveTo(x, y); return; }
            if (cur.closed) moveTo(sx, sy);
            cur.hasSeg = true; Add(x, y);
        }

        public void closePath()
        {
            if (cur == null) return;
            cur.closed = true;
            lx = sx; ly = sy;
        }

        public void rect(double x, double y, double w, double h)
        {
            moveTo(x, y); lineTo(x + w, y); lineTo(x + w, y + h); lineTo(x, y + h); closePath();
        }

        public void quadraticCurveTo(double cx, double cy, double x, double y)
        {
            if (cur == null) moveTo(cx, cy);
            else if (cur.closed) moveTo(sx, sy);
            double x0 = lx, y0 = ly;
            double len = Hyp(cx - x0, cy - y0) + Hyp(x - cx, y - cy);
            int n = Steps(len);
            cur.hasSeg = true;
            for (int i = 1; i <= n; i++)
            {
                double t = (double)i / n, u = 1 - t;
                Add(u * u * x0 + 2 * u * t * cx + t * t * x, u * u * y0 + 2 * u * t * cy + t * t * y);
            }
        }

        public void bezierCurveTo(double c1x, double c1y, double c2x, double c2y, double x, double y)
        {
            if (cur == null) moveTo(c1x, c1y);
            else if (cur.closed) moveTo(sx, sy);
            double x0 = lx, y0 = ly;
            double len = Hyp(c1x - x0, c1y - y0) + Hyp(c2x - c1x, c2y - c1y) + Hyp(x - c2x, y - c2y);
            int n = Steps(len);
            cur.hasSeg = true;
            for (int i = 1; i <= n; i++)
            {
                double t = (double)i / n, u = 1 - t;
                double a = u * u * u, b = 3 * u * u * t, c = 3 * u * t * t, d = t * t * t;
                Add(a * x0 + b * c1x + c * c2x + d * x, a * y0 + b * c1y + c * c2y + d * y);
            }
        }

        int Steps(double len)
        {
            double dev = len * m.Scale;
            return Mathf.Clamp((int)System.Math.Ceiling(System.Math.Sqrt(dev) * 1.4), 2, 80);
        }

        static double Hyp(double x, double y) => System.Math.Sqrt(x * x + y * y);

        public void arc(double x, double y, double r, double a0, double a1, bool ccw = false) => ellipse(x, y, r, r, 0, a0, a1, ccw);

        public void ellipse(double x, double y, double rx, double ry, double rot, double a0, double a1, bool ccw = false)
        {
            if (rx < 0 || ry < 0) { rx = System.Math.Abs(rx); ry = System.Math.Abs(ry); }
            const double TAU = System.Math.PI * 2;
            double sweep;
            if (!ccw)
            {
                sweep = a1 - a0;
                if (sweep >= TAU) sweep = TAU;
                else if (sweep < 0) { sweep = sweep % TAU; if (sweep < 0) sweep += TAU; if (a1 - a0 <= -TAU) sweep = TAU; }
            }
            else
            {
                sweep = a1 - a0;
                if (sweep <= -TAU) sweep = -TAU;
                else if (sweep > 0) { sweep = sweep % TAU; if (sweep > 0) sweep -= TAU; if (a1 - a0 >= TAU) sweep = -TAU; }
            }
            double rDev = System.Math.Max(rx, ry) * m.Scale;
            int n;
            if (rDev < 0.5) n = 4;
            else
            {
                double step = 2 * System.Math.Acos(System.Math.Max(-1, 1 - 0.3 / rDev));
                n = (int)System.Math.Ceiling(System.Math.Abs(sweep) / System.Math.Max(step, 0.02));
            }
            n = Mathf.Clamp(n, 1, 360);
            double cr = System.Math.Cos(rot), sr = System.Math.Sin(rot);
            for (int i = 0; i <= n; i++)
            {
                double a = a0 + sweep * i / n;
                double px = System.Math.Cos(a) * rx, py = System.Math.Sin(a) * ry;
                double X = x + px * cr - py * sr, Y = y + px * sr + py * cr;
                if (i == 0)
                {
                    if (cur == null || cur.closed) { if (cur != null && cur.closed) { } moveTo(X, Y); }
                    else { cur.hasSeg = true; Add(X, Y); }
                }
                else { cur.hasSeg = true; Add(X, Y); }
            }
        }

        public void arcTo(double x1, double y1, double x2, double y2, double r)
        {
            if (cur == null) { moveTo(x1, y1); }
            if (cur.closed) moveTo(sx, sy);
            double x0 = lx, y0 = ly;
            double dx0 = x0 - x1, dy0 = y0 - y1, dx2 = x2 - x1, dy2 = y2 - y1;
            double l0 = Hyp(dx0, dy0), l2 = Hyp(dx2, dy2);
            if (r <= 0 || l0 < 1e-9 || l2 < 1e-9) { lineTo(x1, y1); return; }
            dx0 /= l0; dy0 /= l0; dx2 /= l2; dy2 /= l2;
            double cos = dx0 * dx2 + dy0 * dy2;
            if (System.Math.Abs(cos) > 0.999999) { lineTo(x1, y1); return; }
            double ang = System.Math.Acos(cos);
            double dist = r / System.Math.Tan(ang / 2);
            double tx0 = x1 + dx0 * dist, ty0 = y1 + dy0 * dist, tx2 = x1 + dx2 * dist, ty2 = y1 + dy2 * dist;
            double bx = dx0 + dx2, by = dy0 + dy2, bl = Hyp(bx, by);
            double cd = r / System.Math.Sin(ang / 2);
            double cx = x1 + bx / bl * cd, cy = y1 + by / bl * cd;
            double as0 = System.Math.Atan2(ty0 - cy, tx0 - cx), as1 = System.Math.Atan2(ty2 - cy, tx2 - cx);
            double dd = as1 - as0;
            while (dd > System.Math.PI) dd -= System.Math.PI * 2;
            while (dd <= -System.Math.PI) dd += System.Math.PI * 2;
            lineTo(tx0, ty0);
            ellipse(cx, cy, r, r, 0, as0, as0 + dd, dd < 0); // the short way round the corner
        }

        public void roundRect(double x, double y, double w, double h, double r)
        {
            r = System.Math.Min(r, System.Math.Min(System.Math.Abs(w) / 2, System.Math.Abs(h) / 2));
            moveTo(x + r, y);
            arcTo(x + w, y, x + w, y + h, r); arcTo(x + w, y + h, x, y + h, r);
            arcTo(x, y + h, x, y, r); arcTo(x, y, x + w, y, r); closePath();
        }
    }

    /// <summary>A reusable path recorded in user space (like Path2D); flattened with the transform current when used.</summary>
    public sealed class Path2D
    {
        readonly List<Action<PathSink>> cmds = new List<Action<PathSink>>();
        public void moveTo(double x, double y) => cmds.Add(s => s.moveTo(x, y));
        public void lineTo(double x, double y) => cmds.Add(s => s.lineTo(x, y));
        public void closePath() => cmds.Add(s => s.closePath());
        public void rect(double x, double y, double w, double h) => cmds.Add(s => s.rect(x, y, w, h));
        public void quadraticCurveTo(double a, double b, double x, double y) => cmds.Add(s => s.quadraticCurveTo(a, b, x, y));
        public void bezierCurveTo(double a, double b, double c, double d, double x, double y) => cmds.Add(s => s.bezierCurveTo(a, b, c, d, x, y));
        public void arc(double x, double y, double r, double a0, double a1, bool ccw = false) => cmds.Add(s => s.arc(x, y, r, a0, a1, ccw));
        public void ellipse(double x, double y, double rx, double ry, double rot, double a0, double a1, bool ccw = false) => cmds.Add(s => s.ellipse(x, y, rx, ry, rot, a0, a1, ccw));
        public void arcTo(double x1, double y1, double x2, double y2, double r) => cmds.Add(s => s.arcTo(x1, y1, x2, y2, r));
        public void addPath(Path2D p) => cmds.AddRange(p.cmds);
        public void Replay(PathSink s) { foreach (var c in cmds) c(s); }
    }

    public static class Geo
    {
        public static double SignedArea(List<Vector2> p)
        {
            double a = 0;
            for (int i = 0, j = p.Count - 1; i < p.Count; j = i++) a += (double)p[j].x * p[i].y - (double)p[i].x * p[j].y;
            return a * 0.5;
        }

        /// <summary>True for a simple convex polygon (turning one full time, never back).</summary>
        public static bool Convex(List<Vector2> p)
        {
            int n = p.Count;
            if (n < 3) return true;
            int sign = 0; double turn = 0;
            for (int i = 0; i < n; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % n], c = p[(i + 2) % n];
                float d1x = b.x - a.x, d1y = b.y - a.y, d2x = c.x - b.x, d2y = c.y - b.y;
                float cr = d1x * d2y - d1y * d2x;
                if (Mathf.Abs(cr) > 1e-4f * (Mathf.Abs(d1x) + Mathf.Abs(d1y)) * (Mathf.Abs(d2x) + Mathf.Abs(d2y)))
                {
                    int s = cr > 0 ? 1 : -1;
                    if (sign == 0) sign = s; else if (s != sign) return false;
                }
                turn += System.Math.Atan2(cr, d1x * d2x + d1y * d2y);
            }
            return System.Math.Abs(System.Math.Abs(turn) - System.Math.PI * 2) < 0.5;
        }

        public static int Winding(List<SubPath> subs, float x, float y, bool evenOdd)
        {
            int w = 0, cross = 0;
            foreach (var s in subs)
            {
                var p = s.pts; int n = p.Count;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    Vector2 a = p[j], b = p[i];
                    if (a.y <= y)
                    {
                        if (b.y > y && (b.x - a.x) * (y - a.y) - (x - a.x) * (b.y - a.y) > 0) { w++; cross++; }
                    }
                    else if (b.y <= y && (b.x - a.x) * (y - a.y) - (x - a.x) * (b.y - a.y) < 0) { w--; cross++; }
                }
            }
            return evenOdd ? (cross & 1) : w;
        }
    }
}
