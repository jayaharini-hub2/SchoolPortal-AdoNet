using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Api.Controllers;

/// <summary>
/// CRUD for courses.
///   Student -> Read only (GET)
///   Teacher -> Create, Read, Update, Delete
/// Errors (400/404/500) are turned into JSON by ExceptionHandlingMiddleware.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]   // must be logged in (valid JWT) for everything here
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    /// <summary>GET api/courses</summary>
    [HttpGet]
    [Authorize(Roles = Roles.Student + "," + Roles.Teacher)]
    public async Task<ActionResult<IEnumerable<Course>>> GetAll()
    {
        var courses = await _courseService.GetAllAsync();
        return Ok(courses);
    }

    /// <summary>GET api/courses/5</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Student + "," + Roles.Teacher)]
    public async Task<ActionResult<Course>> GetById(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        return Ok(course);
    }

    /// <summary>POST api/courses  (Teacher only)</summary>
    [HttpPost]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<ActionResult<Course>> Create([FromBody] CourseRequest request)
    {
        // The teacher's id comes from the JWT, not from the request body.
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var teacherId))
        {
            return Unauthorized();
        }

        var created = await _courseService.CreateAsync(request, teacherId);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>PUT api/courses/5  (Teacher only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<ActionResult<Course>> Update(int id, [FromBody] CourseRequest request)
    {
        var updated = await _courseService.UpdateAsync(id, request);
        return Ok(updated);
    }

    /// <summary>DELETE api/courses/5  (Teacher only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Teacher)]
    public async Task<IActionResult> Delete(int id)
    {
        await _courseService.DeleteAsync(id);
        return NoContent();
    }
}
