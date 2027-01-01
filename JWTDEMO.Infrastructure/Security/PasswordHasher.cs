using JWTDEMO.Application.Security;

namespace JWTDEMO.Infrastructure.Security;

//public class PasswordHasher:IPasswordHasher
//{
//    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);
//    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
//}

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
        {
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Triggers if the stored hash in the DB was truncated or corrupted
            return false;
        }
    }
}
