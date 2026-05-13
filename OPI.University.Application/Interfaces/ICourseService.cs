using OPI.University.Application.DTOs.Courses;

namespace OPI.University.Application.Interfaces;

public interface ICourseService
{
    Task<CourseResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<CourseResponse>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<CourseResponse>> GetByTeacherIdAsync(Guid teacherId, CancellationToken ct = default);
    Task<CourseResponse> CreateAsync(CreateCourseRequest request, CancellationToken ct = default);
    Task<CourseResponse?> UpdateAsync(Guid id, UpdateCourseRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
