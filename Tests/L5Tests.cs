namespace TpSintaxisSemantica
{
    public static class L5Tests
    {
        public static readonly (string Input, bool Expected)[] Cases = new (string, bool)[]
        {
            ("c", true),
            ("bc", true),
            ("ccc", true),
            ("ac", true),
            ("abc", true),
            ("aaacb", true),
            ("abbbbcbb", true),
            ("a", false),
            ("abb", false),
            ("cc", false),
            ("aaacbc", false),
            ("abcac", false),
            ("abcab", false),
            ("C", false)
        };
    }
}
