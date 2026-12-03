using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Data;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Exceptions;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Services;

public interface ICourseService
{
    Task<IEnumerable<Course>> GetAllAsync();
    Task<Course> GetByIdAsync(int id);
    Task<Course> CreateAsync(CourseRequest? request, int createdByUserId);
    Task<Course> UpdateAsync(int id, CourseRequest? request);
    Task DeleteAsync(int id);
}

/// <summary>
/// Business logic for courses: validates input, calls the ADO.NET repository,
/// and turns SqlException into a DataAccessException with a safe message.
/// THIS is the class the xUnit + Moq tests focus on.
/// </summary>
public class CourseService : ICourseService
{
    private readonly ICourseRepository _repository;

    public CourseService(ICourseRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Course>> GetAllAsync() =>
        RunAsync(() => _repository.GetAllAsync(), "Could not load courses.");

    public async Task<Course> GetByIdAsync(int id)
    {
        ValidateId(id);

        var course = await RunAsync(() => _repository.GetByIdAsync(id), "Could not load the course.");
        return course ?? throw new NotFoundException($"Course with id {id} was not found.");
    }

    public async Task<Course> CreateAsync(CourseRequest? request, int createdByUserId)
    {
        var valid = ValidateRequest(request);
        if (createdByUserId <= 0)
            throw new BadRequestException("A valid teacher id is required.");

        var course = new Course
        {
            Code = valid.Code,
            Title = valid.Title,
            Description = valid.Description,
            Credits = valid.Credits,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow
        };

        course.Id = await RunAsync(() => _repository.CreateAsync(course), "Could not create the course. The course code may already exist.");
        return course;
    }

    public async Task<Course> UpdateAsync(int id, CourseRequest? request)
    {
        ValidateId(id);
        var valid = ValidateRequest(request);

        var course = new Course
        {
            Id = id,
            Code = valid.Code,
            Title = valid.Title,
            Description = valid.Description,
            Credits = valid.Credits,
            UpdatedAt = DateTime.UtcNow
        };

        var updated = await RunAsync(() => _repository.UpdateAsync(course), "Could not update the course.");
        if (!updated)
            throw new NotFoundException($"Course with id {id} was not found.");

        return course;
    }

    public async Task DeleteAsync(int id)
    {
        ValidateId(id);

        var deleted = await RunAsync(() => _repository.DeleteAsync(id), "Could not delete the course.");
        if (!deleted)
            throw new NotFoundException($"Course with id {id} was not found.");
    }

    // ---------- helpers ----------

    private static void ValidateId(int id)
    {
        if (id <= 0)
            throw new BadRequestException("Id must be a positive number.");
    }

    /// <summary>Checks the request and returns a trimmed copy.</summary>
    private static CourseRequest ValidateRequest(CourseRequest? request)
    {
        if (request is null)
            throw new BadRequestException("Course data is required.");

        var code = request.Code?.Trim() ?? string.Empty;
        var title = request.Title?.Trim() ?? string.Empty;
        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        if (code.Length == 0)
            throw new BadRequestException("Course code is required.");
        if (code.Length > 20)
            throw new BadRequestException("Course code must be 20 characters or fewer.");
        if (title.Length == 0)
            throw new BadRequestException("Course title is required.");
        if (title.Length > 150)
            throw new BadRequestException("Course title must be 150 characters or fewer.");
        if (description is { Length: > 1000 })
            throw new BadRequestException("Description must be 1000 characters or fewer.");
        if (request.Credits < 1 || request.Credits > 10)
            throw new BadRequestException("Credits must be between 1 and 10.");

        return new CourseRequest
        {
            Code = code.ToUpperInvariant(),
            Title = title,
            Description = description,
            Credits = request.Credits
        };
    }

    /// <summary>Runs a repository call and converts SqlException into DataAccessException.</summary>
    private static async Task<T> RunAsync<T>(Func<Task<T>> operation, string errorMessage)
    {
        try
        {
            return await operation();
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(errorMessage, ex);
        }
    }
}
