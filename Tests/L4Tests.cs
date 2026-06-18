namespace TpSintaxisSemantica
{
    public static class L4Tests
    {
        public static readonly (string Input, bool Expected)[] Cases = new (string, bool)[]
        {
            ("ab", true),
            ("abc", true),
            ("abcc", true),
            ("abab", true),
            ("ababc", true),
            ("ababb", true),
            ("ababab", true),
            ("abb", true),
            ("", false),
            ("a", false),
            ("b", false),
            ("c", false),
            ("abbc", false),
            ("abcb", false),
            ("AB", false)
        };
    }
}
