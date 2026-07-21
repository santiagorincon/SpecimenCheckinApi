using Microsoft.EntityFrameworkCore;
using SpecimenCheckinApi.Application.Interfaces;
using SpecimenCheckinApi.Domain.Interfaces;
using SpecimenCheckinApi.Infrastructure.Authentication;
using SpecimenCheckinApi.Infrastructure.Data;
using SpecimenCheckinApi.Infrastructure.Repositories;

namespace SpecimenCheckinApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IDiscrepancyRepository, DiscrepancyRepository>();
        services.AddScoped<IManifestRepository, ManifestRepository>();
        services.AddScoped<ISpecimenRepository, SpecimenRepository>();
        services.AddScoped<ILabRepository, LabRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
