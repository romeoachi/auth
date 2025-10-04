using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace InexaAuth.Shareds.Apis.Swaggers;
public class ResponseExamplesOperationFilter : IOperationFilter
{
	public void Apply(OpenApiOperation operation, OperationFilterContext context)
	{
		foreach (var response in operation.Responses)
		{
			foreach (var content in response.Value.Content)
			{
				if (response.Key == "200")
				{
					content.Value.Example = new OpenApiObject
					{
						["status"] = new OpenApiInteger(200),
						["payload"] = new OpenApiObject
						{
							["id"] = new OpenApiInteger(1),
							["name"] = new OpenApiString("Ray"),
							["role"] = new OpenApiString("Admin")
						},
						["isError"] = new OpenApiBoolean(false),
						["timestamp"] = new OpenApiString("2025-10-02T03:15:00Z"),
						["correlationId"] = new OpenApiString("abc123-xyz")
					};
				}
				else if (response.Key.StartsWith("4") || response.Key.StartsWith("5"))
				{
					content.Value.Example = new OpenApiObject
					{
						["status"] = new OpenApiInteger(int.Parse(response.Key)),
						["payload"] = new OpenApiObject
						{
							["type"] = new OpenApiString($"https://httpstatuses.com/{response.Key}"),
							["title"] = new OpenApiString("Erreur"),
							["detail"] = new OpenApiString("Une erreur est survenue."),
							["correlationId"] = new OpenApiString("abc123-xyz")
						},
						["isError"] = new OpenApiBoolean(true),
						["timestamp"] = new OpenApiString("2025-10-02T03:15:01Z"),
						["correlationId"] = new OpenApiString("abc123-xyz")
					};
				}
			}
		}
	}
}


