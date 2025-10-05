namespace SzyfrAfiniczny.Interfaces
{
    public interface ICipher
    {
        string Encode(string plainText, int a, int b);
        string Decode(string cipherText, int a, int b);
    }
}
