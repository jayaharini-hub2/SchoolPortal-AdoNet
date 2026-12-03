using System.Data;
using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Data;

/// <summary>
/// ADO.NET implementation of ICourseRepository using STORED PROCEDURES.
/// Shows: SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter + DataSet,
/// and parameterized commands (no string concatenation, so no SQL injection).
/// </summary>
public class CourseRepository : ICourseRepository
{
    private readonly string _connectionString;

    public CourseRepository(IConfiguration configuration)
    {
        // Comes from "ConnectionStrings:DefaultConnection" in appsettings.json
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing in appsettings.json.");
    }

    /// <summary>
    /// DISCONNECTED access: SqlDataAdapter opens the connection, fills the DataSet,
    /// and closes the connection again. We then read rows from memory.
    /// (Fill has no async version, so this method completes synchronously.)
    /// </summary>
    public Task<IEnumerable<Course>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.sp_Courses_GetAll", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        using var adapter = new SqlDataAdapter(command);

        var dataSet = new DataSet();
        adapter.Fill(dataSet, "Courses");

        var courses = new List<Course>();
        foreach (DataRow row in dataSet.Tables["Courses"]!.Rows)
        {
            courses.Add(MapRow(row));
        }

        return Task.FromResult<IEnumerable<Course>>(courses);
    }

    /// <summary>CONNECTED access: SqlDataReader reads forward-only, read-only.</summary>
    public async Task<Course?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.sp_Courses_GetById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return MapReader(reader);
    }

    public async Task<int> CreateAsync(Course course)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.sp_Courses_Create", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Code", SqlDbType.NVarChar, 20).Value = course.Code;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)course.Description ?? DBNull.Value;
        command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;
        command.Parameters.Add("@CreatedByUserId", SqlDbType.Int).Value = course.CreatedByUserId;

        await connection.OpenAsync();
        var newId = await command.ExecuteScalarAsync();
        return Convert.ToInt32(newId);
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.sp_Courses_Update", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = course.Id;
        command.Parameters.Add("@Code", SqlDbType.NVarChar, 20).Value = course.Code;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)course.Description ?? DBNull.Value;
        command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;

        await connection.OpenAsync();
        var rowsAffected = Convert.ToInt32(await command.ExecuteScalarAsync());
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.sp_Courses_Delete", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        var rowsAffected = Convert.ToInt32(await command.ExecuteScalarAsync());
        return rowsAffected > 0;
    }

    // ---------- mapping helpers ----------

    private static Course MapRow(DataRow row) => new()
    {
        Id = (int)row["Id"],
        Code = (string)row["Code"],
        Title = (string)row["Title"],
        Description = row["Description"] == DBNull.Value ? null : (string)row["Description"],
        Credits = (int)row["Credits"],
        CreatedByUserId = (int)row["CreatedByUserId"],
        CreatedByName = row["CreatedByName"] == DBNull.Value ? null : (string)row["CreatedByName"],
        CreatedAt = (DateTime)row["CreatedAt"],
        UpdatedAt = row["UpdatedAt"] == DBNull.Value ? null : (DateTime)row["UpdatedAt"]
    };

    private static Course MapReader(SqlDataReader reader)
    {
        int descriptionOrdinal = reader.GetOrdinal("Description");
        int createdByNameOrdinal = reader.GetOrdinal("CreatedByName");
        int updatedAtOrdinal = reader.GetOrdinal("UpdatedAt");

        return new Course
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Code = reader.GetString(reader.GetOrdinal("Code")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Description = reader.IsDBNull(descriptionOrdinal) ? null : reader.GetString(descriptionOrdinal),
            Credits = reader.GetInt32(reader.GetOrdinal("Credits")),
            CreatedByUserId = reader.GetInt32(reader.GetOrdinal("CreatedByUserId")),
            CreatedByName = reader.IsDBNull(createdByNameOrdinal) ? null : reader.GetString(createdByNameOrdinal),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            UpdatedAt = reader.IsDBNull(updatedAtOrdinal) ? null : reader.GetDateTime(updatedAtOrdinal)
        };
    }
}
