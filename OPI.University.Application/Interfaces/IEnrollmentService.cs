using OPI.University.Application.DTOs.Enrollments;

namespace OPI.University.Application.Interfaces;

public interface IEnrollmentService
{
    Task<EnrollmentResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<EnrollmentResponse>> GetByStudentIdAsync(Guid studentId, CancellationToken ct = default);
    Task<IEnumerable<EnrollmentResponse>> GetByCourseIdAsync(Guid courseId, CancellationToken ct = default);
    Task<EnrollmentResponse> EnrollAsync(CreateEnrollmentRequest request, CancellationToken ct = default);
    Task<bool> UnenrollAsync(Guid enrollmentId, CancellationToken ct = default);
}
