using Asp.Versioning;
using InexaAuth.Shareds.Configurations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json.Serialization;

namespace InexaAuth.Shareds.Configurations;

public static class ApplicationServices
{
	public static void AddJsonOptions(this IMvcBuilder mvcBuilder)
	{
		mvcBuilder.AddJsonOptions(options =>
		{
			options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
		});
	}

	public static void AddHttpContextService(this IServiceCollection services)
	{
		services.AddHttpContextAccessor();
		services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
	}

	public static void ConfigureCors(this IServiceCollection services, string allowedOrigins) =>
		 services.AddCors(options =>
		 {
			 var origins = allowedOrigins.Split(';');
			 options.AddDefaultPolicy(builder =>
					builder
						 .WithOrigins(origins)
						 .AllowAnyMethod()
						 .AllowAnyHeader()
						 .WithExposedHeaders("X-Pagination", "ExecTime", "X-Authorization-Message"));
		 });

	public static void AddServiceVersioning(this IServiceCollection services)
	{
		services.AddApiVersioning(opt =>
		{
			opt.ReportApiVersions = true;
			opt.AssumeDefaultVersionWhenUnspecified = true;
			opt.DefaultApiVersion = new ApiVersion(1, 0);
			opt.ApiVersionReader = new HeaderApiVersionReader("api-version");
		});
	}

	public static void AddAddHstsSettings(this WebApplicationBuilder builder)
	{
		var env = builder.Environment;
		var services = builder.Services;

		// HTTPS redirection : Production et Test/Staging

		if (env.IsEnvironment("production"))
		{
			services.AddHsts(options =>
			{
				options.IncludeSubDomains = true;           // Sous-domaines sécurisés
				options.MaxAge = TimeSpan.FromDays(60);     // Durée de mémorisation
				options.Preload = true;                     // Pour liste HSTS préchargée
			});
		}

		if (!env.IsEnvironment("develop"))
		{
			services.AddHttpsRedirection(options =>
			{
				options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
				options.HttpsPort = 443;
			});
		}
	}
}