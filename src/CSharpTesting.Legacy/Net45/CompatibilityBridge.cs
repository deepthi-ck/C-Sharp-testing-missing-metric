namespace CSharpTesting.Legacy.Net45
{
    /// <summary>
    /// Framework 4.5 / C# 5 compatibility surface for Testable identifier C#_net42.0
    /// (matrix verbatim TFM is net45; net42 is not a Microsoft target framework).
    /// </summary>
    public static class CompatibilityBridge
    {
        public static int Score(int openPoints, int blocked)
        {
            int risk = openPoints + (blocked * 5);
            if (risk > 100)
            {
                return 100;
            }

            if (risk < 0)
            {
                return 0;
            }

            return risk;
        }
    }
}
