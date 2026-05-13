using OPI.University.Application.DTOs.Users;
using OPI.University.Application.Interfaces;
using OPI.University.Domain.Entities;
using OPI.University.Domain.Enums;

namespace OPI.University.Application.Services;

public class UserService(IUnitOfWork uow) : IUserService
{
    public async Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await uow.Users.GetByIdAsync(id, ct);
        return user is null ? null : ToResponse(user);
    }

    public async Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await uow.Users.GetAllAsync(ct);
        return users.Select(ToResponse);
    }

    public async Task<IEnumerable<UserResponse>> GetByRoleAsync(UserRole role, CancellationToken ct = default)
    {
        var users = await uow.Users.GetByRoleAsync(role, ct);
        return users.Select(ToResponse);
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var existing = await uow.Users.GetByEmailAsync(request.Email, ct);
        if (existing is not null)
            throw new InvalidOperationException($"A user with email '{request.Email}' already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            LastName = request.LastName,
            Email = request.Email,
            Role = request.Role
        };

        await uow.Users.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);
        return ToResponse(user);
    }

    public async Task<UserResponse?> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await uow.Users.GetByIdAsync(id, ct);
        if (user is null) return null;

        if (request.Name is not null) user.Name = request.Name;
        if (request.Role is not null) user.Role = request.Role.Value;

        if (request.Email is not null && request.Email != user.Email)
        {
            var existing = await uow.Users.GetByEmailAsync(request.Email, ct);
            if (existing is not null)
                throw new InvalidOperationException($"A user with email '{request.Email}' already exists.");
            user.Email = request.Email;
        }

        uow.Users.Update(user);
        await uow.SaveChangesAsync(ct);
        return ToResponse(user);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await uow.Users.GetByIdAsync(id, ct);
        if (user is null) return false;

        uow.Users.Delete(user);
        await uow.SaveChangesAsync(ct);
        return true;
    }

    private static UserResponse ToResponse(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Role = user.Role.ToString()
    };
}
