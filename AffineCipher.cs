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

        public IEnumerable<BruteForceResult> BruteForceDecodeByFrequency(
            string ciphertext,
            IReadOnlyDictionary<char, double>? plaintextModel = null,
            bool includeRemainingBs = true)
        {
            if (ciphertext is null) throw new ArgumentNullException(nameof(ciphertext));

            string alphabet = _alphabet;
            int m = _m;

            var model = (plaintextModel ?? LanguageModel.PolishLetterFrequencies);
            string normalizedCipher = ciphertext.ToUpperInvariant();

            // 1) Zliczamy wystąpienia
            var freq = new Dictionary<char, int>();
            foreach (char ch in normalizedCipher)
            {
                if (!alphabet.Contains(ch)) continue;
                freq[ch] = freq.TryGetValue(ch, out var c) ? c + 1 : 1;
            }

            // 2) Order cipher letters by descending frequency; if equal or absent, fall back to alphabet order
            var cipherByFreq = alphabet
                .ToCharArray()
                .OrderByDescending(c => freq.ContainsKey(c) ? freq[c] : 0)
                .ThenBy(c => alphabet.IndexOf(c)) // stable deterministic order when freq equal
                .ToList();

            // 3) Order plaintext letters by model frequency descending; fill missing letters with alphabet order
            var plainByFreq = model
                .OrderByDescending(kv => kv.Value)
                .Select(kv => kv.Key)
                .Where(c => alphabet.Contains(c))
                .ToList();

            // Ensure plainByFreq contains all alphabet letters (append missing)
            foreach (char c in alphabet)
                if (!plainByFreq.Contains(c))
                    plainByFreq.Add(c);

            // 4) For each valid 'a', try b's in mapped order: cipherByFreq[i] assumed -> plainByFreq[i]
            for (int a = 1; a < m; a++)
            {
                if (MathHelpers.Gcd(a, m) != 1) continue;

                var triedB = new HashSet<int>();

                // Heuristic order: map top cipher letter -> top plain letter, etc.
                for (int i = 0; i < m; i++)
                {
                    char cCipher = cipherByFreq[i];
                    char cPlain = plainByFreq[i];

                    int idxCipher = alphabet.IndexOf(cCipher);
                    int idxPlain = alphabet.IndexOf(cPlain);

                    // b = cipherIndex - a * plainIndex (mod m)
                    int b = (idxCipher - (a * idxPlain) % m + m) % m;

                    if (triedB.Contains(b)) continue;
                    triedB.Add(b);

                    string decoded = Decode(normalizedCipher, a, b);
                    yield return new BruteForceResult(a, b, decoded);
                }

                // Optionally try all remaining b values (to keep completeness)
                if (includeRemainingBs)
                {
                    for (int b = 0; b < m; b++)
                    {
                        if (triedB.Contains(b)) continue;
                        triedB.Add(b);

                        string decoded = Decode(normalizedCipher, a, b);
                        yield return new BruteForceResult(a, b, decoded);
                    }
                }
            }
        }

        private bool IsValidKey(int a, int m) => MathHelpers.Gcd(a, m) == 1;
    }
}
