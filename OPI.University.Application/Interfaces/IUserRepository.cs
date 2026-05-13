using OPI.University.Domain.Entities;
using OPI.University.Domain.Enums;

namespace OPI.University.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<IEnumerable<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default);
    Task<User?> GetWithCoursesAsync(Guid id, CancellationToken ct = default);
}
