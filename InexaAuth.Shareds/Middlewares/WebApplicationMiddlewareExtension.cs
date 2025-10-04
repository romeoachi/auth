using InexaAuth.Shareds.Apis.Swaggers;
using InexaAuth.Shareds.Loggins.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace InexaAuth.Shareds.Middlewares;
public static class WebApplicationMiddlewareExtension
{
	public static WebApplication UseAppMiddleware(this WebApplication app)
	{
		// Middlewares
		app.UseMiddleware<RequestContextMiddleware>();
		app.UseMiddleware<AdvancedExceptionMiddleware>();

		// Middleware HTTPS redirection : Production et Test/Staging
		if (app.Environment.IsEnvironment("production"))
		{
			app.UseHsts();
			app.UseHttpsRedirection();
		}

		if (app.Environment.IsEnvironment("develop"))
		{
			app.UseDeveloperExceptionPage();
		}

		app.UseRouting();
		app.UseAuthentication();

		app.UseMiddleware<JwtValidationMiddleware>();

		app.UseAuthorization();

		if (!app.Environment.IsEnvironment("production"))
		{
			app.UseSwaggerResponseWrapperUI();
		}

		app.MapControllers();

		return app;
	}
}
