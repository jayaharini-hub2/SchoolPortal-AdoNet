namespace SchoolPortal.Api.Models;

/// <summary>A row in dbo.Users.</summary>
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Designation { get; set; } = string.Empty;   // "Student" or "Teacher"
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
