using System.Data;
using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Data;

/// <summary>
/// ADO.NET implementation of IUserRepository using INLINE PARAMETERIZED SQL
/// (CourseRepository uses stored procedures, so the project shows both styles).
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing in appsettings.json.");
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"
            SELECT Id, Name, DateOfBirth, Designation, Email, PasswordHash, CreatedAt
            FROM dbo.Users
            WHERE Email = @Email;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        // @Email is a parameter -> the value is never pasted into the SQL text
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new User
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DateOfBirth")),
            Designation = reader.GetString(reader.GetOrdinal("Designation")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"
            INSERT INTO dbo.Users (Name, DateOfBirth, Designation, Email, PasswordHash)
            OUTPUT INSERTED.Id
            VALUES (@Name, @DateOfBirth, @Designation, @Email, @PasswordHash);";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
        command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = user.DateOfBirth.Date;
        command.Parameters.Add("@Designation", SqlDbType.NVarChar, 10).Value = user.Designation;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = user.Email;
        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = user.PasswordHash;

        await connection.OpenAsync();
        var newId = await command.ExecuteScalarAsync();
        return Convert.ToInt32(newId);
    }
}
