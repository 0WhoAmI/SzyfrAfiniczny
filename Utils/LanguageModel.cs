namespace SzyfrAfiniczny.Utils
{
    public static class LanguageModel
    {
        // Przybliżone rozkłady liter dla języka polskiego (w formie wielkich liter).
        public static readonly Dictionary<char, double> PolishLetterFrequencies = new()
        {
            ['A'] = 0.09, // ~9.0%
            ['Ą'] = 0.01,
            ['B'] = 0.015,
            ['C'] = 0.035,
            ['Ć'] = 0.005,
            ['D'] = 0.032,
            ['E'] = 0.076,
            ['Ę'] = 0.02,
            ['F'] = 0.002,
            ['G'] = 0.015,
            ['H'] = 0.010,
            ['I'] = 0.081,
            ['J'] = 0.022,
            ['K'] = 0.035,
            ['L'] = 0.045,
            ['Ł'] = 0.02,
            ['M'] = 0.032,
            ['N'] = 0.055,
            ['Ń'] = 0.002,
            ['O'] = 0.076,
            ['Ó'] = 0.02,
            ['P'] = 0.031,
            ['R'] = 0.045,
            ['S'] = 0.057,
            ['Ś'] = 0.01,
            ['T'] = 0.033,
            ['U'] = 0.025,
            ['W'] = 0.046,
            ['Y'] = 0.038,
            ['Z'] = 0.055,
            ['Ź'] = 0.002,
            ['Ż'] = 0.007
        };
    }
}