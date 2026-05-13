using OPI.University.Application.DTOs.Users;
using OPI.University.Domain.Enums;

namespace OPI.University.Application.Interfaces;

public interface IUserService
{
    Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken ct = default);
    Task<IEnumerable<UserResponse>> GetByRoleAsync(UserRole role, CancellationToken ct = default);
    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserResponse?> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
