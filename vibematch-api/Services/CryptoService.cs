using Microsoft.AspNetCore.DataProtection;
using vibematch_api.Interfaces;

namespace vibematch_api.Services;

public class CryptoService(IDataProtectionProvider provider) : ICryptoService
{
    private readonly IDataProtector _protector = provider.CreateProtector("SpotifyRefreshTokenProtector");
    
    public string Encrypt(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext))
            throw new ArgumentNullException(nameof(plaintext));

        return _protector.Protect(plaintext);
    }

    public string Decrypt(string ciphertext)
    {
        if (string.IsNullOrEmpty(ciphertext))
            throw new ArgumentNullException(nameof(ciphertext));

        return _protector.Unprotect(ciphertext);
    }
}