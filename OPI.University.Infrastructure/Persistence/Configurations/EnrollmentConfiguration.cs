using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OPI.University.Domain.Entities;

namespace OPI.University.Infrastructure.Persistence.Configurations;

public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.StudentId).IsRequired();
        builder.Property(e => e.CourseId).IsRequired();
        builder.Property(e => e.EnrolledAt).IsRequired();

        builder.HasIndex(e => new { e.StudentId, e.CourseId })
            .IsUnique();
    }
}
