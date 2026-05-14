using System.Security.Cryptography;
using System.Text;

namespace BookStoreMvc.Helpers;

public static class PasswordHelper
{
    public static string HashPassword(string password)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(hash).ToLower();
    }
}
