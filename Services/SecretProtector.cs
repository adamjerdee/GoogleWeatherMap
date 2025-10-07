using Microsoft.AspNetCore.DataProtection;
using System.Text;

public interface ISecretProtector
{
    byte[] Protect(string plaintext);
    string Unprotect(byte[] cipher);
}

public class SecretProtector : ISecretProtector
{
    private readonly IDataProtector _protector;
    public SecretProtector(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("AppSecrets.v1");
    }
    public byte[] Protect(string plaintext)
        => _protector.Protect(Encoding.UTF8.GetBytes(plaintext));
    public string Unprotect(byte[] cipher)
        => Encoding.UTF8.GetString(_protector.Unprotect(cipher));
}