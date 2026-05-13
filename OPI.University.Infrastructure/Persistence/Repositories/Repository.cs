using Microsoft.EntityFrameworkCore;
using OPI.University.Application.Interfaces;
using OPI.University.Infrastructure.Persistence;

namespace OPI.University.Infrastructure.Persistence.Repositories;

public class Repository<T>(UniversityDbContext context) : IRepository<T> where T : class
{
    protected readonly UniversityDbContext _context = context;
    protected readonly DbSet<T> _dbSet = context.Set<T>();

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _dbSet.FindAsync([id], ct);

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        => await _dbSet.AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(T entity, CancellationToken ct = default)
        => await _dbSet.AddAsync(entity, ct);

    public void Update(T entity)
        => _context.Update(entity);

    public void Delete(T entity)
        => _dbSet.Remove(entity);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        => await _dbSet.FindAsync([id], ct) is not null;
}
