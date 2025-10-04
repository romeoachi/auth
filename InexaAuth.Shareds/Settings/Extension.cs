using InexaAuth.Shareds.Services.Redis;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Data;

namespace InexaAuth.Shareds.Settings;

public static class Extension
{
	public static void AddRedisSettings(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddSingleton<IConnectionMultiplexer>(sp =>
			ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!));
		services.AddScoped<IRedisService, RedisService>();
	}

	public static IServiceCollection AddDapperSettings(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddHttpClient();
		services.AddScoped<IDbConnection>(sp => new SqlConnection(configuration.GetConnectionString("NotificationConnection")));

		return services;
	}
}
