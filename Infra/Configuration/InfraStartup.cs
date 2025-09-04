using Domain.Interfaces;
using Domain.Models;
using Infra.Database;
using Infra.Repositories;
using Infra.Services.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infra.Configuration;

public static class InfraStartup
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure PostgreSQL Database
        services.AddPostgreSqlDatabase(configuration);

        // Configure additional PostgreSQL services
        //services.AddPostgreSqlServices(configuration);

        // Register repositories
        AddRepositories(services);

        // Register additional infrastructure services
        AddInfrastructureConfiguration(services, configuration);

        return services;
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();

        // Register additional repositories here
        // services.AddScoped<IProductRepository, ProductRepository>();
    }

    private static void AddInfrastructureConfiguration(IServiceCollection services, IConfiguration configuration)
    {
        // Configure Email Settings
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

        // Register Email Services
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<IEmailTemplateService, EmailTemplateService>();

        // Register infrastructure-specific services
        // services.AddScoped<IFileStorage, AzureBlobStorage>();

        // Configure external services
        // services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettings"));
        // services.Configure<StorageSettings>(configuration.GetSection("StorageSettings"));
    }
}
