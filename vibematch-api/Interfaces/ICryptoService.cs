namespace vibematch_api.Interfaces;

public interface ICryptoService
{
    string Encrypt(string plainText);
    string Decrypt(string ciphertext);
}