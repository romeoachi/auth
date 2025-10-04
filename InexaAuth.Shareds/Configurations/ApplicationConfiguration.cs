using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace InexaAuth.Shareds.Configurations;

public static class ApplicationConfiguration
{
	#region Configurations
	public static void AddConfigurations(this WebApplicationBuilder builder)
	{
		var env = builder.Environment;
		builder.Configuration
			 .SetBasePath(env.ContentRootPath)
			 .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
			 .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
			 .AddEnvironmentVariables()
			 .Build();

		if (!env.IsEnvironment("develop") || !env.IsEnvironment("test")) return;
		Assembly.Load(new AssemblyName(env.ApplicationName));
	}

	#endregion
}