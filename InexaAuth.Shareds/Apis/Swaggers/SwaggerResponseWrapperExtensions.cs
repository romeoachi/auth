using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace InexaAuth.Shareds.Apis.Swaggers;
public static class SwaggerResponseWrapperExtensions
{
	public static IServiceCollection AddSwaggerResponseWrapper(this IServiceCollection services)
	{
		services.AddSwaggerGen(c =>
		{
			c.SwaggerDoc("v1", new OpenApiInfo
			{
				Title = "API Atlantis",
				Version = "v1",
				Description = "API avec réponses standardisées via ResponseApi<T>"
			});

			c.OperationFilter<ResponseWrapperOperationFilter>();
			c.OperationFilter<ResponseExamplesOperationFilter>();
			c.SchemaFilter<ResponseApiSchemaFilter>();
		});

		return services;
	}

	public static IApplicationBuilder UseSwaggerResponseWrapperUI(this IApplicationBuilder app, string apiTitle = "API Atlantis", string swaggerEndpoint = "/swagger/v1/swagger.json")
	{
		app.UseSwagger();
		app.UseSwaggerUI(c =>
		{
			c.SwaggerEndpoint(swaggerEndpoint, apiTitle + " v1");
			c.RoutePrefix = string.Empty;
			c.DisplayRequestDuration();
			c.DefaultModelsExpandDepth(-1);
			c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
			c.EnableDeepLinking();
			c.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Example);
		});

		return app;
	}





}




