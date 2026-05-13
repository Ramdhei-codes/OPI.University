using OPI.University.Application.Interfaces;
using OPI.University.Infrastructure.Persistence.Repositories;

namespace OPI.University.Infrastructure.Persistence;

public class UnitOfWork(UniversityDbContext context) : IUnitOfWork
{
    private readonly UniversityDbContext _context = context;

    public IUserRepository Users { get; } = new UserRepository(context);
    public ICourseRepository Courses { get; } = new CourseRepository(context);
    public IEnrollmentRepository Enrollments { get; } = new EnrollmentRepository(context);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);

    public void Dispose()
        => _context.Dispose();
}
