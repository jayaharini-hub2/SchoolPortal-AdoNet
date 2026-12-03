namespace SchoolPortal.Api.Services;

/// <summary>
/// Wrapper around BCrypt. Having an interface lets unit tests mock hashing.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}

public class BcryptPasswordHasher : IPasswordHasher
{
    // BCrypt adds a random salt automatically and stores it inside the hash string.
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    public bool Verify(string password, string passwordHash) => BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
