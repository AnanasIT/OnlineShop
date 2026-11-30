using System.Security.Cryptography;
using System.Text.Unicode;
using System.Text.Encodings;
using System.Text;

namespace OnlineShop.Implementations.HashPasswordService;

public static class HashPasswordServ
{
    public static async Task<string> PasswordHashAsync (string password, CancellationToken ct = default)
    {
        SHA256 sha256 = SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(password);
        
        using (MemoryStream memoryStream = new MemoryStream(bytes))
        {
            var hash = await sha256.ComputeHashAsync(memoryStream, ct);
            return Convert.ToBase64String(hash); 
        }
    }


    public static async Task<bool> VerifyPasswordAsync(string password, string hashPassword)
    {
        var hashNew = await PasswordHashAsync(password);
        return hashPassword == hashNew;
    }
}