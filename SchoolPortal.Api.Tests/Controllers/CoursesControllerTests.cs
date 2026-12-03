using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolPortal.Api.Controllers;
using SchoolPortal.Api.DTOs;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Api.Tests.Controllers;

/// <summary>
/// Controller tests: the service is mocked, so we only check HTTP results and role rules.
/// </summary>
public class CoursesControllerTests
{
    private readonly Mock<ICourseService> _serviceMock = new();

    /// <summary>Creates the controller with a fake logged-in user (like a decoded JWT).</summary>
    private CoursesController CreateController(int? userId = 5, string role = Roles.Teacher)
    {
        var claims = new List<Claim> { new(ClaimTypes.Role, role) };
        if (userId.HasValue)
            claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));

        return new CoursesController(_serviceMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"))
                }
            }
        };
    }

    // ================= HTTP results =================

    [Fact]
    public async Task GetAll_ReturnsOkWithCourses()
    {
        _serviceMock.Setup(s => s.GetAllAsync())
            .ReturnsAsync(new List<Course> { new() { Id = 1, Code = "CS101" } });

        var result = await CreateController(role: Roles.Student).GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var courses = Assert.IsAssignableFrom<IEnumerable<Course>>(ok.Value);
        Assert.Single(courses);
    }

    [Fact]
    public async Task Create_AsTeacher_ReturnsCreatedAtAction_UsingIdFromToken()
    {
        var request = new CourseRequest { Code = "CS101", Title = "Intro", Credits = 3 };
        _serviceMock.Setup(s => s.CreateAsync(request, 5))
            .ReturnsAsync(new Course { Id = 10, Code = "CS101", CreatedByUserId = 5 });

        var result = await CreateController(userId: 5).Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(CoursesController.GetById), created.ActionName);
        Assert.Equal(10, created.RouteValues!["id"]);
        _serviceMock.Verify(s => s.CreateAsync(request, 5), Times.Once);
    }

    [Fact]
    public async Task Create_WithoutUserIdInToken_ReturnsUnauthorized()
    {
        var result = await CreateController(userId: null).Create(new CourseRequest());

        Assert.IsType<UnauthorizedResult>(result.Result);
        _serviceMock.Verify(s => s.CreateAsync(It.IsAny<CourseRequest>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task Update_ReturnsOkWithUpdatedCourse()
    {
        var request = new CourseRequest { Code = "CS101", Title = "Intro v2", Credits = 4 };
        _serviceMock.Setup(s => s.UpdateAsync(1, request)).ReturnsAsync(new Course { Id = 1, Title = "Intro v2" });

        var result = await CreateController().Update(1, request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal("Intro v2", Assert.IsType<Course>(ok.Value).Title);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        _serviceMock.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);

        var result = await CreateController().Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    // ================= ROLE-BASED ACCESS =================
    // [Authorize] is enforced by ASP.NET Core's pipeline, not by calling the method directly,
    // so we check that each action carries the right attribute.

    private static string? RolesOn(string actionName) =>
        typeof(CoursesController).GetMethod(actionName)!
            .GetCustomAttribute<AuthorizeAttribute>()?.Roles;

    [Fact]
    public void Controller_RequiresAuthentication()
    {
        Assert.NotNull(typeof(CoursesController).GetCustomAttribute<AuthorizeAttribute>());
    }

    [Theory]
    [InlineData(nameof(CoursesController.Create))]
    [InlineData(nameof(CoursesController.Update))]
    [InlineData(nameof(CoursesController.Delete))]
    public void WriteActions_AreTeacherOnly_StudentCannotPerformThem(string actionName)
    {
        var roles = RolesOn(actionName);

        Assert.Equal(Roles.Teacher, roles);
        Assert.DoesNotContain(Roles.Student, roles);
    }

    [Theory]
    [InlineData(nameof(CoursesController.GetAll))]
    [InlineData(nameof(CoursesController.GetById))]
    public void ReadActions_AllowStudentsAndTeachers(string actionName)
    {
        var roles = RolesOn(actionName)!.Split(',');

        Assert.Contains(Roles.Student, roles);
        Assert.Contains(Roles.Teacher, roles);
    }
}
