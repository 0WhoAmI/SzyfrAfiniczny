namespace SzyfrAfiniczny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // aby poprawnie wyświetlać polskie litery

            // 🔹 Przykład z polskim alfabetem
            var polishCipher = new AffineCipher(AlphabetLanguage.Polish);
            const int a1 = 5, b1 = 8;
            const string polishText = "POLSKA";

            Console.WriteLine("=== POLISH ALPHABET ===");
            Console.WriteLine($"Plaintext:  {polishText}");
            string encodedPolish = polishCipher.Encode(polishText, a1, b1);
            Console.WriteLine($"Encoded:    {encodedPolish}");
            string decodedPolish = polishCipher.Decode(encodedPolish, a1, b1);
            Console.WriteLine($"Decoded:    {decodedPolish}");

            // 🔹 Przykład z angielskim alfabetem
            var englishCipher = new AffineCipher(AlphabetLanguage.English);
            const int a2 = 7, b2 = 3;
            const string englishText = "HELLOWORLD";

            Console.WriteLine("\n=== ENGLISH ALPHABET ===");
            Console.WriteLine($"Plaintext:  {englishText}");
            string encodedEnglish = englishCipher.Encode(englishText, a2, b2);
            Console.WriteLine($"Encoded:    {encodedEnglish}");
            string decodedEnglish = englishCipher.Decode(encodedEnglish, a2, b2);
            Console.WriteLine($"Decoded:    {decodedEnglish}");

            // 🔹 Brute-force demo (skrócony)
            Console.WriteLine("\n--- Brute force decoding (first 5 results) ---");
            var examples = englishCipher.BruteForceDecode(encodedEnglish).Take(5);
            foreach (var result in examples)
                Console.WriteLine(result);
        }
    }
}
