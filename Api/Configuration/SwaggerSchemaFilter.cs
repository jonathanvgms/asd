using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Configuration;

/// <summary>
/// Filtro para personalizar los esquemas de datos en Swagger
/// </summary>
public class SwaggerSchemaFilter : ISchemaFilter
{
    /// <summary>
    /// Aplica personalizaciones a los esquemas de datos
    /// </summary>
    /// <param name="schema">Esquema de datos</param>
    /// <param name="context">Contexto del filtro</param>
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        // Personalizar esquemas basados en el tipo
        if (context.Type == typeof(DateTime) || context.Type == typeof(DateTime?))
        {
            schema.Example = new Microsoft.OpenApi.Any.OpenApiString("2024-01-01T00:00:00.000Z");
            schema.Format = "date-time";
        }

        // Personalizar propiedades de ID
        if (context.Type.Name.EndsWith("Dto") && schema.Properties != null)
        {
            foreach (var property in schema.Properties)
            {
                if (property.Key.Equals("id", StringComparison.OrdinalIgnoreCase))
                {
                    property.Value.Example = new Microsoft.OpenApi.Any.OpenApiInteger(1);
                    property.Value.Description = "Identificador único del recurso";
                }
                else if (property.Key.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                {
                    property.Value.Example = new Microsoft.OpenApi.Any.OpenApiInteger(1);
                    property.Value.Description = $"Identificador único de {property.Key.Replace("Id", "")}";
                }
            }
        }

        // Personalizar esquemas de respuesta comunes
        switch (context.Type.Name)
        {
            case "UserDto":
                AddUserDtoExamples(schema);
                break;
            case "RoleDto":
                AddRoleDtoExamples(schema);
                break;
            case "CreateUserDto":
                AddCreateUserDtoExamples(schema);
                break;
            case "CreateRoleDto":
                AddCreateRoleDtoExamples(schema);
                break;
        }

        // Ocultar propiedades internas
        if (schema.Properties != null)
        {
            var propsToRemove = schema.Properties.Keys
                .Where(k => k.StartsWith("_") || k.Equals("PasswordHash", StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var prop in propsToRemove)
            {
                schema.Properties.Remove(prop);
            }
        }
    }

    private static void AddUserDtoExamples(OpenApiSchema schema)
    {
        if (schema.Properties == null) return;

        if (schema.Properties.ContainsKey("email"))
            schema.Properties["email"].Example = new Microsoft.OpenApi.Any.OpenApiString("usuario@ejemplo.com");

        if (schema.Properties.ContainsKey("userName"))
            schema.Properties["userName"].Example = new Microsoft.OpenApi.Any.OpenApiString("usuario123");

        if (schema.Properties.ContainsKey("firstName"))
            schema.Properties["firstName"].Example = new Microsoft.OpenApi.Any.OpenApiString("Juan");

        if (schema.Properties.ContainsKey("lastName"))
            schema.Properties["lastName"].Example = new Microsoft.OpenApi.Any.OpenApiString("Pérez");

        if (schema.Properties.ContainsKey("status"))
            schema.Properties["status"].Example = new Microsoft.OpenApi.Any.OpenApiInteger(1);

        if (schema.Properties.ContainsKey("emailVerified"))
            schema.Properties["emailVerified"].Example = new Microsoft.OpenApi.Any.OpenApiBoolean(false);
    }

    private static void AddRoleDtoExamples(OpenApiSchema schema)
    {
        if (schema.Properties == null) return;

        if (schema.Properties.ContainsKey("name"))
            schema.Properties["name"].Example = new Microsoft.OpenApi.Any.OpenApiString("Usuario");

        if (schema.Properties.ContainsKey("description"))
            schema.Properties["description"].Example = new Microsoft.OpenApi.Any.OpenApiString("Usuario estándar del sistema");

        if (schema.Properties.ContainsKey("roleType"))
            schema.Properties["roleType"].Example = new Microsoft.OpenApi.Any.OpenApiInteger(2);

        if (schema.Properties.ContainsKey("isActive"))
            schema.Properties["isActive"].Example = new Microsoft.OpenApi.Any.OpenApiBoolean(true);
    }

    private static void AddCreateUserDtoExamples(OpenApiSchema schema)
    {
        if (schema.Properties == null) return;

        if (schema.Properties.ContainsKey("email"))
            schema.Properties["email"].Example = new Microsoft.OpenApi.Any.OpenApiString("nuevo@ejemplo.com");

        if (schema.Properties.ContainsKey("userName"))
            schema.Properties["userName"].Example = new Microsoft.OpenApi.Any.OpenApiString("nuevousuario");

        if (schema.Properties.ContainsKey("firstName"))
            schema.Properties["firstName"].Example = new Microsoft.OpenApi.Any.OpenApiString("María");

        if (schema.Properties.ContainsKey("lastName"))
            schema.Properties["lastName"].Example = new Microsoft.OpenApi.Any.OpenApiString("García");

        if (schema.Properties.ContainsKey("password"))
            schema.Properties["password"].Example = new Microsoft.OpenApi.Any.OpenApiString("MiPassword123!");
    }

    private static void AddCreateRoleDtoExamples(OpenApiSchema schema)
    {
        if (schema.Properties == null) return;

        if (schema.Properties.ContainsKey("name"))
            schema.Properties["name"].Example = new Microsoft.OpenApi.Any.OpenApiString("Moderador");

        if (schema.Properties.ContainsKey("description"))
            schema.Properties["description"].Example = new Microsoft.OpenApi.Any.OpenApiString("Moderador con permisos especiales");

        if (schema.Properties.ContainsKey("roleType"))
            schema.Properties["roleType"].Example = new Microsoft.OpenApi.Any.OpenApiInteger(3);
    }
}
