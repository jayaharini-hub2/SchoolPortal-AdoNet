using System.ComponentModel.DataAnnotations;

namespace SchoolPortal.Api.DTOs;

/// <summary>Body for POST and PUT /api/courses.</summary>
public class CourseRequest
{
    [Required, StringLength(20, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, 10)]
    public int Credits { get; set; }
}
