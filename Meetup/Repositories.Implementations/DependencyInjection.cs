using Meetup.Domain.Repositories.Abstractions;
using Meetup.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositories.Implementations.EF;
namespace Repositories.Implementations;
 

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Настраиваем DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, sqlOptions =>
                sqlOptions.MigrationsAssembly("Meetup.Infrastructure.EntityFramework")));

        // Регистрируем репозитории
        services.AddScoped<IOrganizerRepository, EfOrganizerRepository>();
        services.AddScoped<IAttendeeRepository, EfAttendeeRepository>();
        services.AddScoped<IEventRepository, EfEventRepository>();
        services.AddScoped<IEventTypeRepository, EfEventTypeRepository>();
        services.AddScoped<IRegistrationRepository, EfRegistrationRepository>();

        return services;
    }
}