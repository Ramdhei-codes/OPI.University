using Microsoft.AspNetCore.Mvc;
using OPI.University.Application.DTOs.Enrollments;
using OPI.University.Application.Interfaces;

namespace OPI.University.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var enrollment = await enrollmentService.GetByIdAsync(id, ct);
        return enrollment is null ? NotFound() : Ok(enrollment);
    }

    [HttpGet("student/{studentId:guid}")]
    public async Task<IActionResult> GetByStudent(Guid studentId, CancellationToken ct)
        => Ok(await enrollmentService.GetByStudentIdAsync(studentId, ct));

    [HttpGet("course/{courseId:guid}")]
    public async Task<IActionResult> GetByCourse(Guid courseId, CancellationToken ct)
        => Ok(await enrollmentService.GetByCourseIdAsync(courseId, ct));

    [HttpPost]
    public async Task<IActionResult> Enroll([FromBody] CreateEnrollmentRequest request, CancellationToken ct)
    {
        try
        {
            var enrollment = await enrollmentService.EnrollAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = enrollment.Id }, enrollment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Unenroll(Guid id, CancellationToken ct)
    {
        var deleted = await enrollmentService.UnenrollAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
