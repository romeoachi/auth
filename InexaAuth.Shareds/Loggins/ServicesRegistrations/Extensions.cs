using InexaAuth.Shareds.Loggins.Enrichers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Exceptions;
using Serilog.Sinks.Elasticsearch;

using System.Reflection;

namespace InexaAuth.Shareds.Loggins.ServicesRegistrations;

public static class ApplicationConfiguration
{
	public static Logger AddSerilogConfiguration(this WebApplicationBuilder builder)
	{
		var assemblyName = Assembly.GetExecutingAssembly().GetName().Name!.ToLower().Replace(".", "-");
		var env = builder.Environment.EnvironmentName.ToLower().Replace(".", "-");
		var configuration = builder.Configuration;

		var loggerConfig = new LoggerConfiguration()
			.ReadFrom.Configuration(configuration)
			.Enrich.FromLogContext()
			.Enrich.With<CorrelationIdEnricher>()
			.Enrich.With<RequestContextEnricher>()
			.Enrich.WithExceptionDetails()
			.Enrich.WithProperty("Application", configuration.GetValue<string>("Application"));

		// HTTP enricher
		var httpAccessor = builder.Services.BuildServiceProvider().GetRequiredService<IHttpContextAccessor>();
		loggerConfig = loggerConfig.Enrich.With(new HttpRequestEnricher(httpAccessor));

		// Elasticsearch
		var esSection = configuration.GetSection("Serilog:WriteTo")
			.GetChildren()
			.FirstOrDefault(s => s["Name"] == "Elasticsearch");

		if (esSection != null)
		{
			var esUri = esSection["Args:nodeUris"];
			var esUser = esSection["Args:connectionUsername"] ?? "dev2";
			var esPassword = esSection["Args:connectionPassword"] ?? "Lecavalier@01";
			var indexFormatTemplate = esSection["Args:indexFormat"] ?? "{AssemblyName}-logs-{Environment}-{Date:yyyy-MM}";
			var indexFormat = indexFormatTemplate
				.Replace("{AssemblyName}", assemblyName)
				.Replace("{Environment}", env)
				.Replace("{Date:yyyy-MM}", DateTime.UtcNow.ToString("yyyy-MM"));

			loggerConfig = loggerConfig.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(esUri!))
			{
				IndexFormat = indexFormat,
				AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv8,
				DetectElasticsearchVersion = true,
				NumberOfReplicas = int.Parse(esSection["Args:numberOfReplicas"] ?? "2"),
				NumberOfShards = int.Parse(esSection["Args:numberOfShards"] ?? "1"),
				InlineFields = true,
				ModifyConnectionSettings = conn => conn.BasicAuthentication(esUser, esPassword)
			});
		}
		else
		{
			loggerConfig = loggerConfig.WriteTo.Console();
		}

		// Crée et retourne le logger Serilog
		var serilogLogger = loggerConfig.CreateLogger();

		// Branche Serilog sur ILogger Microsoft
		builder.Logging.ClearProviders();
		builder.Logging.AddSerilog(serilogLogger, dispose: true);

		// Met Serilog global pour tout le projet
		Log.Logger = serilogLogger;

		return serilogLogger;
	}
}
