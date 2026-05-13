using Microsoft.EntityFrameworkCore;
using OPI.University.Application.Interfaces;
using OPI.University.Domain.Entities;

namespace OPI.University.Infrastructure.Persistence.Repositories;

public class EnrollmentRepository(UniversityDbContext context) : Repository<Enrollment>(context), IEnrollmentRepository
{
    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(Guid studentId, CancellationToken ct = default)
        => await _dbSet.AsNoTracking()
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Course)
            .ToListAsync(ct);

    public async Task<IEnumerable<Enrollment>> GetByCourseIdAsync(Guid courseId, CancellationToken ct = default)
        => await _dbSet.AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .Include(e => e.Student)
            .ToListAsync(ct);

    public async Task<bool> IsAlreadyEnrolledAsync(Guid studentId, Guid courseId, CancellationToken ct = default)
        => await _dbSet.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId, ct);
}
