namespace OPI.University.Application.DTOs.Enrollments;

public class CreateEnrollmentRequest
{
    public Guid StudentId { get; set; }
    public Guid CourseId { get; set; }
}
