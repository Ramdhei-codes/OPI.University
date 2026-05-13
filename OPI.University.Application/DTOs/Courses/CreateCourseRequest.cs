namespace OPI.University.Application.DTOs.Courses;

public class CreateCourseRequest
{
    public required string Title { get; set; }
    public required string Description { get; set; }
    public Guid TeacherId { get; set; }
}
