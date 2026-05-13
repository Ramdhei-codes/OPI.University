using Microsoft.Extensions.DependencyInjection;
using OPI.University.Application.Interfaces;
using OPI.University.Application.Services;

namespace OPI.University.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        return services;
    }
}
