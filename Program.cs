using System.Diagnostics;
using System.Text;
using SzyfrAfiniczny.Handlers;
using SzyfrAfiniczny.Interfaces;
using SzyfrAfiniczny.Utils;
using static SzyfrAfiniczny.AffineCipher;

namespace SzyfrAfiniczny
{
    internal class Program
    {
        private const string SearchTerm = "Walenie";
        private static List<string> MeasuringTimeResults = new List<string>();

        static void Main()
        {
            ExceptionHandler.Register();

            RunApp();
        }

        static void RunApp()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // aby poprawnie wyświetlać polskie litery

            MyTests();

            // Brute-force
            BruteForceDecodeFriendMessage();

            // Frequency
            BruteForceByFrequencyDecodeFriendMessage();

            foreach (string s in MeasuringTimeResults)
                Console.WriteLine(s);
        }

        static void MyTests()
        {
            ICipher cipher = new AffineCipher(AlphabetLanguage.Polish);
            const int a = 7;
            const int b = 15;

            string plainText = File.ReadAllText(AppPaths.MyDecoded, Encoding.UTF8);

            // Zaszyfruj
            string encoded = cipher.Encode(plainText, a, b);
            File.WriteAllText(AppPaths.MyEncoded, encoded, Encoding.UTF8);

            // Odszyfruj
            string decoded = cipher.Decode(encoded, a, b);

            if (decoded.Equals(plainText, StringComparison.InvariantCultureIgnoreCase))
            {
                Console.WriteLine("Operacja zakończona pomyślnie!");
            }
            else
            {
                Console.WriteLine("Nie udało się!");
                Console.WriteLine($"plainText - {plainText}\n");
                Console.WriteLine($"decoded - {decoded}");
            }
        }

        static void BruteForceDecodeFriendMessage()
        {
            Console.WriteLine("\n--- Brute force friend-message-to-decode ---");
            MeasuringTimeResults.Add("\n--- Brute force ---");

            AffineCipher affineCipher = new AffineCipher(AlphabetLanguage.Polish);
            string cipherText = File.ReadAllText(AppPaths.FriendMessageToDecode, Encoding.UTF8);
            PrintAndMeasuringTime(affineCipher, affineCipher.BruteForceDecode(cipherText), cipherText);


            string shortCipherText = cipherText.Substring(0, 10);
            PrintAndMeasuringTime(affineCipher, affineCipher.BruteForceDecode(shortCipherText), shortCipherText);
        }

        static void BruteForceByFrequencyDecodeFriendMessage()
        {
            Console.WriteLine("\n--- Brute force by frequency friend-message-to-decode ---");
            MeasuringTimeResults.Add("\n--- Brute force by frequency ---");

            AffineCipher affineCipher = new AffineCipher(AlphabetLanguage.Polish);
            string cipherText = File.ReadAllText(AppPaths.FriendMessageToDecode, Encoding.UTF8);
            PrintAndMeasuringTime(affineCipher, affineCipher.BruteForceDecodeByFrequency(cipherText), cipherText);

            string shortCipherText = cipherText.Substring(0, 10);
            PrintAndMeasuringTime(affineCipher, affineCipher.BruteForceDecodeByFrequency(shortCipherText), shortCipherText);
        }

        private static void PrintAndMeasuringTime(AffineCipher affineCipher, IEnumerable<BruteForceResult> bruteForceResults, string cipherText)
        {
            int i = 1;
            var sw = Stopwatch.StartNew();
            foreach (var result in bruteForceResults)
            {
                if (result.PlainText.Contains(SearchTerm, StringComparison.InvariantCultureIgnoreCase))
                {
                    Console.WriteLine($"{i}. a={result.A}, b={result.B}: {result.PlainText}\n");
                    sw.Stop();
                    break;
                }
                Console.WriteLine($"{i}. a={result.A}, b={result.B}: Not found searching term.");

                i++;
            }
            MeasuringTimeResults.Add($"Czas wykonania: {sw.Elapsed}. Dla {cipherText.Length} znaków.");
        }
    }
}
