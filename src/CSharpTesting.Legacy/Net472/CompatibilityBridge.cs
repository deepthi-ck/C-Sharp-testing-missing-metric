namespace CSharpTesting.Legacy.Net472
{
    /// <summary>
    /// Framework 4.7.2 compatibility surface for Testable identifier C#_net472.0
    /// (matrix verbatim: C# / .NET net472).
    /// </summary>
    public static class CompatibilityBridge
    {
        public static int Score(int openPoints, int blocked)
        {
            var risk = openPoints + (blocked * 5);
            return risk > 100 ? 100 : (risk < 0 ? 0 : risk);
        }
    }
}
