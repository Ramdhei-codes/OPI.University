using OPI.University.Domain.Entities;

namespace OPI.University.Application.Interfaces;

public interface ICourseRepository : IRepository<Course>
{
    Task<IEnumerable<Course>> GetByTeacherIdAsync(Guid teacherId, CancellationToken ct = default);
    Task<Course?> GetWithEnrollmentsAsync(Guid id, CancellationToken ct = default);
}
