using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace OTPGenerationApp.Filters // Update with your actual namespace
{
    public class SwaggerAnonymousTypeFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (IsAnonymousType(context.Type))
            {
                schema.AdditionalPropertiesAllowed = true;
                schema.Type = "object";
                schema.Properties.Clear();
            }
        }

        private static bool IsAnonymousType(Type type)
        {
            return type.Name.Contains("AnonymousType")
                && type.GetCustomAttributes(typeof(CompilerGeneratedAttribute), false).Length > 0;
        }
    }
}