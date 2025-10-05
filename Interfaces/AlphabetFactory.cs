namespace SzyfrAfiniczny.Interfaces
{
    public static class AlphabetFactory
    {
        public static string GetAlphabet(AlphabetLanguage language) => language switch
        {
            AlphabetLanguage.English => "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
            AlphabetLanguage.Polish => "AĄBCĆDEĘFGHIJKLŁMNŃOÓPRSŚTUVWXYZŹŻ",
            _ => throw new ArgumentOutOfRangeException(nameof(language))
        };
    }
}
