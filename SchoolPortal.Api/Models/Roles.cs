namespace SchoolPortal.Api.Models;

/// <summary>Role names used in the database, the JWT and [Authorize] attributes.</summary>
public static class Roles
{
    public const string Student = "Student";
    public const string Teacher = "Teacher";

    public static bool IsValid(string? role) => role == Student || role == Teacher;
}
