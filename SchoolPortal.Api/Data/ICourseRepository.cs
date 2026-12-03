using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Data;

/// <summary>
/// Data Access Layer contract for courses.
/// The service depends on this interface, so unit tests can mock it with Moq
/// and never touch SQL Server.
/// </summary>
public interface ICourseRepository
{
    Task<IEnumerable<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<int> CreateAsync(Course course);       // returns new Id
    Task<bool> UpdateAsync(Course course);      // false = not found
    Task<bool> DeleteAsync(int id);             // false = not found
}
