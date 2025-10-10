using System.Diagnostics;
using System.Text;
using SzyfrAfiniczny.Handlers;
using SzyfrAfiniczny.Interfaces;
using SzyfrAfiniczny.Utils;

namespace SzyfrAfiniczny
{
    internal class Program
    {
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
        }

        static void MyTests()
        {
            ICipher cipher = new AffineCipher(AlphabetLanguage.Polish);
            const int a = 5;
            const int b = 8;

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

            AffineCipher affineCipher = new AffineCipher(AlphabetLanguage.Polish);
            string cipherText = File.ReadAllText(AppPaths.FriendMessageToDecode, Encoding.UTF8);
            const string searchTerm = "Walenie";

            var sw = Stopwatch.StartNew();
            foreach (var decodedText in affineCipher.BruteForceDecode(cipherText))
            {
                if (decodedText.Contains(searchTerm, StringComparison.InvariantCultureIgnoreCase))
                {
                    Console.WriteLine($"{decodedText}\n");
                    sw.Stop();
                    break;
                }
            }
            Console.WriteLine($"Czas wykonania: {sw.Elapsed}. Dla {cipherText.Length} znaków.");

            string shortCipherText = cipherText.Substring(0, 10);
            foreach (var decodedText in affineCipher.BruteForceDecode(shortCipherText))
            {
                if (decodedText.Contains(searchTerm, StringComparison.InvariantCultureIgnoreCase))
                {
                    Console.WriteLine($"{decodedText}\n");
                    sw.Stop();
                    break;
                }
            }
            Console.WriteLine($"Czas wykonania: {sw.Elapsed}. Dla {shortCipherText.Length} znaków.");
        }

        /*
         * Wnioski:
         *  - Długość tekstu przy BruteForce nie ma znaczenia
         *
         */
    }
}
