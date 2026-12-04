using System;
using System.Collections.Generic;
using System.Linq;

namespace Bublinky
{
    /// <summary>JavaScript's Math, so code ported from the web version reads the same.</summary>
    public static class Math
    {
        public const double PI = System.Math.PI;
        static readonly Random rng = new Random();
        public static double random() { lock (rng) return rng.NextDouble(); }
        public static double sin(double x) => System.Math.Sin(x);
        public static double cos(double x) => System.Math.Cos(x);
        public static double tan(double x) => System.Math.Tan(x);
        public static double atan2(double y, double x) => System.Math.Atan2(y, x);
        public static double atan(double x) => System.Math.Atan(x);
        public static double acos(double x) => System.Math.Acos(x);
        public static double asin(double x) => System.Math.Asin(x);
        public static double sqrt(double x) => System.Math.Sqrt(x);
        public static double abs(double x) => System.Math.Abs(x);
        public static double floor(double x) => System.Math.Floor(x);
        public static double ceil(double x) => System.Math.Ceiling(x);
        public static double round(double x) => System.Math.Floor(x + 0.5);
        public static double trunc(double x) => System.Math.Truncate(x);
        public static double sign(double x) => System.Math.Sign(x);
        public static double pow(double x, double y) => System.Math.Pow(x, y);
        public static double exp(double x) => System.Math.Exp(x);
        public static double log(double x) => System.Math.Log(x);
        public static double tanh(double x) => System.Math.Tanh(x);
        public static double hypot(double x, double y) => System.Math.Sqrt(x * x + y * y);
        public static double hypot(double x, double y, double z) => System.Math.Sqrt(x * x + y * y + z * z);
        public static double min(double a, double b) => a < b ? a : b;
        public static double max(double a, double b) => a > b ? a : b;
        public static double min(params double[] v) { double m = double.PositiveInfinity; foreach (var x in v) if (x < m) m = x; return m; }
        public static double max(params double[] v) { double m = double.NegativeInfinity; foreach (var x in v) if (x > m) m = x; return m; }
        public static int min(int a, int b) => a < b ? a : b;
        public static int max(int a, int b) => a > b ? a : b;
        public static int abs(int x) => System.Math.Abs(x);

        // .NET spellings for engine code that lives in this namespace
        public static double Sin(double x) => System.Math.Sin(x);
        public static double Cos(double x) => System.Math.Cos(x);
        public static double Sqrt(double x) => System.Math.Sqrt(x);
        public static double Abs(double x) => System.Math.Abs(x);
        public static double Max(double a, double b) => System.Math.Max(a, b);
        public static double Min(double a, double b) => System.Math.Min(a, b);
        public static int Max(int a, int b) => System.Math.Max(a, b);
        public static int Min(int a, int b) => System.Math.Min(a, b);
        public static double Floor(double x) => System.Math.Floor(x);
        public static double Pow(double x, double y) => System.Math.Pow(x, y);
        public static double Exp(double x) => System.Math.Exp(x);
        public static double Tanh(double x) => System.Math.Tanh(x);
        public static double Round(double x) => System.Math.Round(x);
        public static double Atan2(double y, double x) => System.Math.Atan2(y, x);
        public static double Acos(double x) => System.Math.Acos(x);
        public static double Ceiling(double x) => System.Math.Ceiling(x);
    }

    public static class JsExt
    {
        public static T pick<T>(this IList<T> a) => a[(int)(Math.random() * a.Count)];
        public static List<T> shuffle<T>(this IEnumerable<T> src)
        {
            var a = src.ToList();
            for (int i = a.Count - 1; i > 0; i--) { int j = (int)(Math.random() * (i + 1)); var t = a[i]; a[i] = a[j]; a[j] = t; }
            return a;
        }
        public static List<T> slice<T>(this IList<T> a, int start, int end = int.MaxValue)
        {
            if (start < 0) start = System.Math.Max(0, a.Count + start);
            if (end < 0) end = a.Count + end;
            end = System.Math.Min(end, a.Count);
            var r = new List<T>();
            for (int i = start; i < end; i++) r.Add(a[i]);
            return r;
        }
        public static void splice<T>(this List<T> a, int index, int count = 1) { if (index >= 0 && index < a.Count) a.RemoveRange(index, System.Math.Min(count, a.Count - index)); }
        public static T shift<T>(this List<T> a) { if (a.Count == 0) return default; var v = a[0]; a.RemoveAt(0); return v; }
        public static void push<T>(this List<T> a, params T[] v) => a.AddRange(v);
        public static T last<T>(this IList<T> a) => a.Count > 0 ? a[a.Count - 1] : default;
        public static int length<T>(this ICollection<T> a) => a.Count;
    }
}
