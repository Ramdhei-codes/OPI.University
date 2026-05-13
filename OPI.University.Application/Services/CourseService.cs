using OPI.University.Application.DTOs.Courses;
using OPI.University.Application.Interfaces;
using OPI.University.Domain.Entities;
using OPI.University.Domain.Enums;

namespace OPI.University.Application.Services;

public class CourseService(IUnitOfWork uow) : ICourseService
{
    public async Task<CourseResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var course = await uow.Courses.GetWithEnrollmentsAsync(id, ct);
        return course is null ? null : ToResponse(course);
    }

    public async Task<IEnumerable<CourseResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var courses = await uow.Courses.GetAllAsync(ct);
        return courses.Select(ToResponse);
    }

    public async Task<IEnumerable<CourseResponse>> GetByTeacherIdAsync(Guid teacherId, CancellationToken ct = default)
    {
        var courses = await uow.Courses.GetByTeacherIdAsync(teacherId, ct);
        return courses.Select(ToResponse);
    }

    public async Task<CourseResponse> CreateAsync(CreateCourseRequest request, CancellationToken ct = default)
    {
        var teacher = await uow.Users.GetByIdAsync(request.TeacherId, ct);
        if (teacher is null)
            throw new InvalidOperationException($"User '{request.TeacherId}' not found.");
        if (teacher.Role != UserRole.Teacher)
            throw new InvalidOperationException($"User '{request.TeacherId}' is not a Teacher.");

        var course = new Course
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            TeacherId = request.TeacherId
        };

        await uow.Courses.AddAsync(course, ct);
        await uow.SaveChangesAsync(ct);

        course.Teacher = teacher;
        return ToResponse(course);
    }

    public async Task<CourseResponse?> UpdateAsync(Guid id, UpdateCourseRequest request, CancellationToken ct = default)
    {
        var course = await uow.Courses.GetWithEnrollmentsAsync(id, ct);
        if (course is null) return null;

        if (request.Title is not null) course.Title = request.Title;
        if (request.Description is not null) course.Description = request.Description;

        if (request.TeacherId is not null)
        {
            var teacher = await uow.Users.GetByIdAsync(request.TeacherId.Value, ct);
            if (teacher is null)
                throw new InvalidOperationException($"User '{request.TeacherId}' not found.");
            if (teacher.Role != UserRole.Teacher)
                throw new InvalidOperationException($"User '{request.TeacherId}' is not a Teacher.");
            course.TeacherId = request.TeacherId.Value;
            course.Teacher = teacher;
        }

        uow.Courses.Update(course);
        await uow.SaveChangesAsync(ct);
        return ToResponse(course);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var course = await uow.Courses.GetByIdAsync(id, ct);
        if (course is null) return false;

        uow.Courses.Delete(course);
        await uow.SaveChangesAsync(ct);
        return true;
    }

    private static CourseResponse ToResponse(Course course) => new()
    {
        Id = course.Id,
        Title = course.Title,
        Description = course.Description,
        TeacherId = course.TeacherId,
        TeacherName = course.Teacher?.Name ?? string.Empty
    };
}
