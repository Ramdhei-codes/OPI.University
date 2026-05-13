using Microsoft.AspNetCore.Mvc;
using OPI.University.Application.DTOs.Courses;
using OPI.University.Application.Interfaces;

namespace OPI.University.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await courseService.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);
        return course is null ? NotFound() : Ok(course);
    }

    [HttpGet("teacher/{teacherId:guid}")]
    public async Task<IActionResult> GetByTeacher(Guid teacherId, CancellationToken ct)
        => Ok(await courseService.GetByTeacherIdAsync(teacherId, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCourseRequest request, CancellationToken ct)
    {
        try
        {
            var course = await courseService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseRequest request, CancellationToken ct)
    {
        try
        {
            var course = await courseService.UpdateAsync(id, request, ct);
            return course is null ? NotFound() : Ok(course);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await courseService.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
