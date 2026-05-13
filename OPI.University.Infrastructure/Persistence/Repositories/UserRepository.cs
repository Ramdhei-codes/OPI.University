using Microsoft.EntityFrameworkCore;
using OPI.University.Application.Interfaces;
using OPI.University.Domain.Entities;
using OPI.University.Domain.Enums;

namespace OPI.University.Infrastructure.Persistence.Repositories;

public class UserRepository(UniversityDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _dbSet.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default)
        => await _dbSet.AsNoTracking().Where(u => u.Role == role).ToListAsync(ct);

    public async Task<User?> GetWithCoursesAsync(Guid id, CancellationToken ct = default)
        => await _dbSet.Include(u => u.TaughtCourses).FirstOrDefaultAsync(u => u.Id == id, ct);
}
