using OPI.University.Application.DTOs.Enrollments;
using OPI.University.Application.Interfaces;
using OPI.University.Domain.Entities;
using OPI.University.Domain.Enums;

namespace OPI.University.Application.Services;

public class EnrollmentService(IUnitOfWork uow) : IEnrollmentService
{
    public async Task<EnrollmentResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var enrollment = await uow.Enrollments.GetByIdAsync(id, ct);
        return enrollment is null ? null : ToResponse(enrollment);
    }

    public async Task<IEnumerable<EnrollmentResponse>> GetByStudentIdAsync(Guid studentId, CancellationToken ct = default)
    {
        var enrollments = await uow.Enrollments.GetByStudentIdAsync(studentId, ct);
        return enrollments.Select(ToResponse);
    }

    public async Task<IEnumerable<EnrollmentResponse>> GetByCourseIdAsync(Guid courseId, CancellationToken ct = default)
    {
        var enrollments = await uow.Enrollments.GetByCourseIdAsync(courseId, ct);
        return enrollments.Select(ToResponse);
    }

    public async Task<EnrollmentResponse> EnrollAsync(CreateEnrollmentRequest request, CancellationToken ct = default)
    {
        var student = await uow.Users.GetByIdAsync(request.StudentId, ct);
        if (student is null)
            throw new InvalidOperationException($"User '{request.StudentId}' not found.");
        if (student.Role != UserRole.Student)
            throw new InvalidOperationException($"User '{request.StudentId}' is not a Student.");

        var course = await uow.Courses.GetByIdAsync(request.CourseId, ct);
        if (course is null)
            throw new InvalidOperationException($"Course '{request.CourseId}' not found.");

        var alreadyEnrolled = await uow.Enrollments.IsAlreadyEnrolledAsync(request.StudentId, request.CourseId, ct);
        if (alreadyEnrolled)
            throw new InvalidOperationException("This student is already enrolled in the selected course.");

        var enrollment = new Enrollment
        {
            Id = Guid.NewGuid(),
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            EnrolledAt = DateTime.UtcNow
        };

        await uow.Enrollments.AddAsync(enrollment, ct);
        await uow.SaveChangesAsync(ct);

        enrollment.Student = student;
        enrollment.Course = course;
        return ToResponse(enrollment);
    }

    public async Task<bool> UnenrollAsync(Guid enrollmentId, CancellationToken ct = default)
    {
        var enrollment = await uow.Enrollments.GetByIdAsync(enrollmentId, ct);
        if (enrollment is null) return false;

        uow.Enrollments.Delete(enrollment);
        await uow.SaveChangesAsync(ct);
        return true;
    }

    private static EnrollmentResponse ToResponse(Enrollment enrollment) => new()
    {
        Id = enrollment.Id,
        StudentId = enrollment.StudentId,
        StudentName = enrollment.Student?.Name ?? string.Empty,
        CourseId = enrollment.CourseId,
        CourseTitle = enrollment.Course?.Title ?? string.Empty,
        EnrolledAt = enrollment.EnrolledAt
    };
}
