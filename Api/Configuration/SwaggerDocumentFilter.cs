using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Configuration;

/// <summary>
/// Filtro para personalizar el documento de Swagger
/// </summary>
public class SwaggerDocumentFilter : IDocumentFilter
{
    /// <summary>
    /// Aplica personalizaciones al documento de Swagger
    /// </summary>
    /// <param name="swaggerDoc">Documento de Swagger</param>
    /// <param name="context">Contexto del generador</param>
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        // Agregar información adicional al documento
        swaggerDoc.Info.TermsOfService = new Uri("https://listadebodas.com/terms");

        // Agregar servidores
        swaggerDoc.Servers = new List<OpenApiServer>
        {
            new OpenApiServer
            {
                Url = "https://localhost:7000",
                Description = "Servidor de Desarrollo (HTTPS)"
            },
            new OpenApiServer
            {
                Url = "http://localhost:5000",
                Description = "Servidor de Desarrollo (HTTP)"
            }
        };

        // Agregar tags personalizados
        swaggerDoc.Tags = new List<OpenApiTag>
        {
            new OpenApiTag
            {
                Name = "Users",
                Description = "Operaciones relacionadas con la gestión de usuarios"
            },
            new OpenApiTag
            {
                Name = "Roles",
                Description = "Operaciones relacionadas con la gestión de roles"
            },
            new OpenApiTag
            {
                Name = "Constants",
                Description = "Operaciones para obtener constantes del sistema"
            }
        };

        // Remover paths que no queremos documentar
        var pathsToRemove = swaggerDoc.Paths
            .Where(p => p.Key.Contains("_framework") || p.Key.Contains("health"))
            .Select(p => p.Key)
            .ToList();

        foreach (var path in pathsToRemove)
        {
            swaggerDoc.Paths.Remove(path);
        }
    }
}
