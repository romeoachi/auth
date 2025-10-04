using InexaAuth.Shareds.Messages;
using Microsoft.OpenApi.Models;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace InexaAuth.Shareds.Apis.Swaggers;
public class ResponseApiSchemaFilter : ISchemaFilter
{
	public void Apply(OpenApiSchema schema, SchemaFilterContext context)
	{
		if (context.Type.IsGenericType && context.Type.GetGenericTypeDefinition() == typeof(ResponseApi<>))
		{
			var innerType = context.Type.GetGenericArguments()[0];
			var innerSchemaRef = context.SchemaGenerator.GenerateSchema(innerType, context.SchemaRepository);

			schema.Type = "object";
			schema.Properties.Clear();

			schema.Properties.Add("status", new OpenApiSchema { Type = "integer" });
			schema.Properties.Add("payload", innerSchemaRef.Reference != null
				? new OpenApiSchema { Reference = innerSchemaRef.Reference, Nullable = true }
				: innerSchemaRef);
			schema.Properties.Add("isError", new OpenApiSchema { Type = "boolean" });
			schema.Properties.Add("timestamp", new OpenApiSchema { Type = "string", Format = "date-time" });
			schema.Properties.Add("correlationId", new OpenApiSchema { Type = "string" });
		}
	}
}