namespace OPI.University.Application.DTOs.Courses;

public class UpdateCourseRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public Guid? TeacherId { get; set; }
}
