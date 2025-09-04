using App.Interfaces;
using App.Services;
using Microsoft.Extensions.DependencyInjection;

namespace App.Configuration;

public static class AppStartup
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register application services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<NotificationService>();

        // Register additional application services here
        // services.AddScoped<IAuthenticationService, AuthenticationService>();

        return services;
    }

    public static IServiceCollection AddApplicationConfiguration(this IServiceCollection services)
    {
        // Add application-specific configurations
        // services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        // services.Configure<AuthSettings>(configuration.GetSection("AuthSettings"));

        return services;
    }
}
