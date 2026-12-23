namespace Bublinky
{
    static class Txt { public static string Cap(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1); }
}
