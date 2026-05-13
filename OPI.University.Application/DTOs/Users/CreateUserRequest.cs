using OPI.University.Domain.Enums;

namespace OPI.University.Application.DTOs.Users;

public class CreateUserRequest
{
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public UserRole Role { get; set; }
}
