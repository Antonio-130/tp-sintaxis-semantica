namespace TpSintaxisSemantica
{
    public static class L3Tests
    {
        public static readonly (string Input, bool Expected)[] Cases = new (string, bool)[]
        {
            ("b", true),
            ("ab", true),
            ("aaaab", true),
            ("a", false),
            ("abb", false),
            ("aba", false),
            ("", false),
            ("B", false),
            ("aB", false)
        };
    }
}
