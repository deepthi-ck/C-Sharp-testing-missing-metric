namespace CSharpTesting.Legacy.Net48
{
    /// <summary>
    /// Framework 4.8 compatibility surface for Testable identifier C#_net648.0
    /// (matrix verbatim TFM is net48; net648 is not a Microsoft target framework).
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
