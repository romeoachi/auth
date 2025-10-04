using Microsoft.OpenApi.Models;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace InexaAuth.Shareds.Apis.Swaggers;
public class ResponseWrapperOperationFilter : IOperationFilter
{
	public void Apply(OpenApiOperation operation, OperationFilterContext context)
	{
		var existingResponses = operation.Responses.ToList();
		foreach (var response in existingResponses)
		{
			foreach (var content in response.Value.Content)
			{
				var schema = content.Value.Schema;
				var wrapperSchema = new OpenApiSchema
				{
					Type = "object",
					Properties = new Dictionary<string, OpenApiSchema>
					{
						["status"] = new OpenApiSchema { Type = "integer" },
						["payload"] = schema,
						["isError"] = new OpenApiSchema { Type = "boolean" },
						["timestamp"] = new OpenApiSchema { Type = "string", Format = "date-time" },
						["correlationId"] = new OpenApiSchema { Type = "string" }
					}
				};
				content.Value.Schema = wrapperSchema;
			}
		}
	}
}