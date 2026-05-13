using OPI.University.Domain.Entities;

namespace OPI.University.Application.Interfaces;

public interface IEnrollmentRepository : IRepository<Enrollment>
{
    Task<IEnumerable<Enrollment>> GetByStudentIdAsync(Guid studentId, CancellationToken ct = default);
    Task<IEnumerable<Enrollment>> GetByCourseIdAsync(Guid courseId, CancellationToken ct = default);
    Task<bool> IsAlreadyEnrolledAsync(Guid studentId, Guid courseId, CancellationToken ct = default);
}
