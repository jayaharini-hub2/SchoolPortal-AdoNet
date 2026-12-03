using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Data;

/// <summary>Data Access Layer contract for users (accounts).</summary>
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<int> CreateAsync(User user);           // returns new Id
}
