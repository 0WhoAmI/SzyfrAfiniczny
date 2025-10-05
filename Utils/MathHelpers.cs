namespace SzyfrAfiniczny.Utils
{
    public static class MathHelpers
    {
        // Największy wspólny dzielnik
        public static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Odwrotność modularna
        public static int ModularInverse(int a, int m)
        {
            a %= m;
            for (int x = 1; x < m; x++)
                if ((a * x) % m == 1)
                    return x;
            throw new ArgumentException("No modular inverse exists for given 'a'.");
        }
    }
}
