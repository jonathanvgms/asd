using Microsoft.OpenApi.Models;
using System.Reflection;

namespace Api.Configuration;

/// <summary>
/// Configuración de Swagger/OpenAPI para la documentación de la API
/// </summary>
public static class SwaggerConfiguration
{
    /// <summary>
    /// Configura los servicios de Swagger para la generación de documentación
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <returns>Colección de servicios configurada</returns>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            // Configuración básica del documento
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "Lista de Bodas API",
                Description = "API REST para la gestión de usuarios y roles en el sistema Lista de Bodas",
                Contact = new OpenApiContact
                {
                    Name = "Equipo de Desarrollo",
                    Email = "desarrollo@listadebodas.com"
                },
                License = new OpenApiLicense
                {
                    Name = "MIT License",
                    Url = new Uri("https://opensource.org/licenses/MIT")
                }
            });

            // Incluir comentarios XML para documentación detallada
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            // Configurar esquemas de ejemplo
            options.EnableAnnotations();

            // Configurar filtros personalizados
            options.DocumentFilter<SwaggerDocumentFilter>();
            options.SchemaFilter<SwaggerSchemaFilter>();

            // Configurar operaciones con tags
            options.TagActionsBy(api => new[] { GetControllerName(api) });

            // Configurar respuestas por defecto
            options.OperationFilter<SwaggerOperationFilter>();
        });

        return services;
    }

    /// <summary>
    /// Configura el middleware de Swagger en el pipeline de la aplicación
    /// </summary>
    /// <param name="app">Aplicación web</param>
    /// <returns>Aplicación web configurada</returns>
    public static WebApplication UseSwaggerConfiguration(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger(options =>
            {
                options.RouteTemplate = "swagger/{documentName}/swagger.json";
            });

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Lista de Bodas API v1");
                options.RoutePrefix = string.Empty; // Swagger UI en la raíz de la aplicación

                // Configuraciones adicionales de la interfaz
                options.DocumentTitle = "Lista de Bodas API - Documentación";
                options.DefaultModelsExpandDepth(2);
                options.DefaultModelExpandDepth(2);
                options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
                options.EnableDeepLinking();
                options.DisplayOperationId();
                options.DisplayRequestDuration();

                // Inyectar CSS personalizado
                options.InjectStylesheet("/swagger-ui/custom.css");
            });
        }

        return app;
    }

    /// <summary>
    /// Obtiene el nombre del controlador para agrupar las operaciones
    /// </summary>
    /// <param name="api">Descriptor de la API</param>
    /// <returns>Nombre del controlador</returns>
    private static string GetControllerName(Microsoft.AspNetCore.Mvc.ApiExplorer.ApiDescription api)
    {
        return api.ActionDescriptor.RouteValues["controller"] ?? "Unknown";
    }
}
