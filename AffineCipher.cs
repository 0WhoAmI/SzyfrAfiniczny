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
        private readonly AlphabetLanguage _language;
        private readonly string _alphabet;
        private readonly int _m; // alphabet length

        public AffineCipher(AlphabetLanguage language = AlphabetLanguage.Polish)
        {
            _language = language;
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

        public record BruteForceResult(int A, int B, string PlainText);
        public IEnumerable<BruteForceResult> BruteForceDecode(string ciphertext)
        {
            for (int a = 1; a < _m; a++)
            {
                if (!IsValidKey(a, _m)) continue;

                for (int b = 0; b < _m; b++)
                    yield return new BruteForceResult(a, b, Decode(ciphertext, a, b));
            }
        }

        public IEnumerable<BruteForceResult> BruteForceDecodeByFrequency(string ciphertext, int? topLetters = null)
        {
            if (string.IsNullOrWhiteSpace(ciphertext))
                yield break;

            topLetters ??= _m;
            ciphertext = ciphertext.ToUpperInvariant();

            // Tworzymy mapę znak → indeks dla szybszego dostępu
            var charToIndex = new Dictionary<char, int>(_alphabet.Length);
            for (int i = 0; i < _alphabet.Length; i++)
                charToIndex[_alphabet[i]] = i;

            // Zliczamy tylko znaki z alfabetu
            var counts = ciphertext
                .Where(charToIndex.ContainsKey)
                .GroupBy(c => c)
                .ToDictionary(g => g.Key, g => g.Count());

            if (counts.Count == 0)
                yield break;

            // Najczęstsze litery w szyfrogramie
            var cipherLettersByFreq = counts
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => kv.Key)
                .Select(kv => kv.Key)
                .Take(topLetters.Value)
                .ToList();

            // Wybór modelu języka na podstawie alfabetu
            var model = _language == AlphabetLanguage.Polish
                ? LanguageModel.PolishLetterFrequencies
                : LanguageModel.EnglishLetterFrequencies;

            var plainLettersByFreq = model
                .OrderByDescending(kv => kv.Value)
                .Select(kv => kv.Key)
                .Where(charToIndex.ContainsKey)
                .Take(topLetters.Value)
                .ToList();

            if (plainLettersByFreq.Count == 0)
                yield break;

            static int Mod(int x, int m) => (x % m + m) % m;

            var seen = new HashSet<(int a, int b)>();

            // Testujemy wszystkie a, ale priorytetujemy b wg dopasowania częstotliwości
            foreach (int a in Enumerable.Range(1, _m - 1))
            {
                if (!IsValidKey(a, _m)) continue;

                foreach (var cipherChar in cipherLettersByFreq)
                {
                    int cIndex = charToIndex[cipherChar];

                    foreach (var plainChar in plainLettersByFreq)
                    {
                        int pIndex = charToIndex[plainChar];
                        int b = Mod(cIndex - a * pIndex, _m);

                        if (!seen.Add((a, b)))
                            continue;

                        string decoded = Decode(ciphertext, a, b);
                        yield return new BruteForceResult(a, b, decoded);
                    }
                }
            }
        }

        private bool IsValidKey(int a, int m) => MathHelpers.Gcd(a, m) == 1;
    }
}
