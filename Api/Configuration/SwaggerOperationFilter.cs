using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Configuration;

/// <summary>
/// Filtro para personalizar las operaciones en Swagger
/// </summary>
public class SwaggerOperationFilter : IOperationFilter
{
    /// <summary>
    /// Aplica personalizaciones a las operaciones de la API
    /// </summary>
    /// <param name="operation">Operación de la API</param>
    /// <param name="context">Contexto del filtro</param>
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Agregar respuestas comunes a todas las operaciones
        AddCommonResponses(operation);

        // Personalizar operaciones específicas por método HTTP
        switch (context.ApiDescription.HttpMethod?.ToUpper())
        {
            case "GET":
                PersonalizeGetOperation(operation, context);
                break;
            case "POST":
                PersonalizePostOperation(operation, context);
                break;
            case "PUT":
                PersonalizePutOperation(operation, context);
                break;
            case "DELETE":
                PersonalizeDeleteOperation(operation, context);
                break;
        }

        // Personalizar por controlador
        var controllerName = context.ApiDescription.ActionDescriptor.RouteValues["controller"];
        switch (controllerName?.ToLower())
        {
            case "users":
                PersonalizeUsersController(operation, context);
                break;
            case "roles":
                PersonalizeRolesController(operation, context);
                break;
            case "constants":
                PersonalizeConstantsController(operation, context);
                break;
        }

        // Agregar información de seguridad si es necesario
        AddSecurityInformation(operation, context);
    }

    private static void AddCommonResponses(OpenApiOperation operation)
    {
        // Respuesta 500 - Error interno del servidor
        if (!operation.Responses.ContainsKey("500"))
        {
            operation.Responses.Add("500", new OpenApiResponse
            {
                Description = "Error interno del servidor",
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/json"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>
                            {
                                ["error"] = new OpenApiSchema { Type = "string", Example = new Microsoft.OpenApi.Any.OpenApiString("Error interno del servidor") },
                                ["details"] = new OpenApiSchema { Type = "string", Example = new Microsoft.OpenApi.Any.OpenApiString("Descripción detallada del error") }
                            }
                        }
                    }
                }
            });
        }
    }

    private static void PersonalizeGetOperation(OpenApiOperation operation, OperationFilterContext context)
    {
        // Respuesta 404 para operaciones GET con parámetros
        if (context.ApiDescription.ParameterDescriptions.Any(p => p.Name.Equals("id", StringComparison.OrdinalIgnoreCase)))
        {
            if (!operation.Responses.ContainsKey("404"))
            {
                operation.Responses.Add("404", new OpenApiResponse
                {
                    Description = "Recurso no encontrado"
                });
            }
        }
    }

    private static void PersonalizePostOperation(OpenApiOperation operation, OperationFilterContext context)
    {
        // Respuesta 400 para validación
        if (!operation.Responses.ContainsKey("400"))
        {
            operation.Responses.Add("400", new OpenApiResponse
            {
                Description = "Datos de entrada inválidos",
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/json"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>
                            {
                                ["errors"] = new OpenApiSchema
                                {
                                    Type = "object",
                                    Example = new Microsoft.OpenApi.Any.OpenApiObject
                                    {
                                        ["Email"] = new Microsoft.OpenApi.Any.OpenApiArray
                                        {
                                            new Microsoft.OpenApi.Any.OpenApiString("El email es requerido")
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            });
        }

        // Cambiar respuesta por defecto de 200 a 201 para POST
        if (operation.Responses.ContainsKey("200") && !operation.Responses.ContainsKey("201"))
        {
            var response200 = operation.Responses["200"];
            operation.Responses.Remove("200");
            operation.Responses.Add("201", new OpenApiResponse
            {
                Description = "Recurso creado exitosamente",
                Content = response200.Content
            });
        }
    }

    private static void PersonalizePutOperation(OpenApiOperation operation, OperationFilterContext context)
    {
        // Respuestas comunes para PUT
        if (!operation.Responses.ContainsKey("400"))
        {
            operation.Responses.Add("400", new OpenApiResponse
            {
                Description = "Datos de entrada inválidos"
            });
        }

        if (!operation.Responses.ContainsKey("404"))
        {
            operation.Responses.Add("404", new OpenApiResponse
            {
                Description = "Recurso no encontrado"
            });
        }
    }

    private static void PersonalizeDeleteOperation(OpenApiOperation operation, OperationFilterContext context)
    {
        // Respuestas comunes para DELETE
        if (!operation.Responses.ContainsKey("404"))
        {
            operation.Responses.Add("404", new OpenApiResponse
            {
                Description = "Recurso no encontrado"
            });
        }

        // Cambiar respuesta por defecto a 204 No Content
        if (operation.Responses.ContainsKey("200"))
        {
            operation.Responses.Remove("200");
            operation.Responses.Add("204", new OpenApiResponse
            {
                Description = "Recurso eliminado exitosamente"
            });
        }
    }

    private static void PersonalizeUsersController(OpenApiOperation operation, OperationFilterContext context)
    {
        // Agregar información específica para el controlador de usuarios
        var actionName = context.ApiDescription.ActionDescriptor.RouteValues["action"]?.ToLower();

        switch (actionName)
        {
            case "getuserroles":
                operation.Summary = "Obtener roles asignados a un usuario";
                operation.Description = "Retorna la lista de roles que tiene asignado un usuario específico";
                break;
            case "assignrole":
                operation.Summary = "Asignar rol a usuario";
                operation.Description = "Asigna un rol específico a un usuario";
                break;
            case "removerole":
                operation.Summary = "Remover rol de usuario";
                operation.Description = "Remueve un rol específico de un usuario";
                break;
        }
    }

    private static void PersonalizeRolesController(OpenApiOperation operation, OperationFilterContext context)
    {
        // Agregar información específica para el controlador de roles
        var actionName = context.ApiDescription.ActionDescriptor.RouteValues["action"]?.ToLower();

        switch (actionName)
        {
            case "getroleusers":
                operation.Summary = "Obtener usuarios con rol específico";
                operation.Description = "Retorna la lista de usuarios que tienen asignado un rol específico";
                break;
        }
    }

    private static void PersonalizeConstantsController(OpenApiOperation operation, OperationFilterContext context)
    {
        // Agregar información específica para el controlador de constantes
        var actionName = context.ApiDescription.ActionDescriptor.RouteValues["action"]?.ToLower();

        switch (actionName)
        {
            case "getroletypes":
                operation.Summary = "Obtener tipos de rol disponibles";
                operation.Description = "Retorna los tipos de rol predefinidos en el sistema";
                break;
            case "getuserstatuses":
                operation.Summary = "Obtener estados de usuario disponibles";
                operation.Description = "Retorna los estados de usuario predefinidos en el sistema";
                break;
        }
    }

    private static void AddSecurityInformation(OpenApiOperation operation, OperationFilterContext context)
    {
        // Por ahora no agregamos seguridad, pero aquí se podría agregar información de JWT, API Keys, etc.
        // operation.Security = new List<OpenApiSecurityRequirement>();
    }
}
