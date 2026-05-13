using Microsoft.EntityFrameworkCore;
using OPI.University.Application.Interfaces;
using OPI.University.Domain.Entities;

namespace OPI.University.Infrastructure.Persistence.Repositories;

public class CourseRepository(UniversityDbContext context) : Repository<Course>(context), ICourseRepository
{
    public async Task<IEnumerable<Course>> GetByTeacherIdAsync(Guid teacherId, CancellationToken ct = default)
        => await _dbSet.AsNoTracking().Where(c => c.TeacherId == teacherId).ToListAsync(ct);

    public async Task<Course?> GetWithEnrollmentsAsync(Guid id, CancellationToken ct = default)
        => await _dbSet
            .Include(c => c.Teacher)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
}
