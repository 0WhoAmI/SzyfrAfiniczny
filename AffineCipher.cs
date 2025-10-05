using System.Text;
using SzyfrAfiniczny.Interfaces;
using SzyfrAfiniczny.Utils;

namespace SzyfrAfiniczny
{
    public enum AlphabetLanguage
    {
        Polish,
        English
    }

    public class AffineCipher : ICipher
    {
        private readonly string _alphabet;
        private readonly int _m; // alphabet length

        public AffineCipher(AlphabetLanguage language = AlphabetLanguage.Polish)
        {
            _alphabet = AlphabetFactory.GetAlphabet(language);
            _m = _alphabet.Length;
        }

        // Szyfrowanie
        public string Encode(string plaintext, int a, int b)
        {
            if (MathHelpers.Gcd(a, _m) != 1)
                throw new ArgumentException($"Parameter 'a' must be coprime with alphabet length ({_m})."); // musi być względnie pierwsza

            plaintext = plaintext.ToUpperInvariant();
            StringBuilder result = new();

            foreach (char ch in plaintext)
            {
                int index = _alphabet.IndexOf(ch);
                if (index == -1)
                {
                    result.Append(ch);
                    continue;
                }

                int encodedIndex = ((a * index) + b) % _m;
                result.Append(_alphabet[encodedIndex]);
            }

            return result.ToString();
        }

        // Deszyfrowanie
        public string Decode(string ciphertext, int a, int b)
        {
            if (MathHelpers.Gcd(a, _m) != 1)
                throw new ArgumentException($"Parameter 'a' must be coprime with alphabet length ({_m})."); // musi być względnie pierwsza

            ciphertext = ciphertext.ToUpperInvariant();
            StringBuilder result = new();
            int aInverse = MathHelpers.ModularInverse(a, _m);

            foreach (char ch in ciphertext)
            {
                int index = _alphabet.IndexOf(ch);
                if (index == -1)
                {
                    result.Append(ch);
                    continue;
                }

                int decodedIndex = (aInverse * (index - b + _m)) % _m;
                result.Append(_alphabet[decodedIndex]);
            }

            return result.ToString();
        }

        // Try all possible keys
        public IEnumerable<string> BruteForceDecode(string ciphertext)
        {
            List<string> results = new();
            for (int a = 1; a < _m; a++)
            {
                if (MathHelpers.Gcd(a, _m) != 1) continue;

                for (int b = 0; b < _m; b++)
                {
                    string decoded = Decode(ciphertext, a, b);
                    results.Add($"a={a}, b={b}: {decoded}");
                }
            }

            return results;
        }
    }
}