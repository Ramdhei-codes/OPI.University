using OPI.University.Domain.Enums;

namespace OPI.University.Application.DTOs.Users;

public class UpdateUserRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public UserRole? Role { get; set; }
}
