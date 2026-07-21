using SpecimenCheckinApi.Application.Interfaces;
using SpecimenCheckinApi.Application.Services;

namespace SpecimenCheckinApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IManifestService, ManifestService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}