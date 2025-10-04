using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Serilog.Core;
using Serilog.Events;

namespace InexaAuth.Shareds.Loggins.Enrichers;

public class HttpRequestEnricher(IHttpContextAccessor httpContextAccessor) : ILogEventEnricher
{
	public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
	{
		var context = httpContextAccessor.HttpContext;
		if (context == null) return;

		// Host
		var host = context.Request.Host.HasValue ? context.Request.Host.Value : "unknown";
		logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("RequestHost", host));

		// Client IP
		var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
		logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("ClientIp", ip));

		// Action / endpoint
		var routeData = context.GetRouteData();
		var controller = routeData?.Values["controller"]?.ToString() ?? "unknown";
		var action = routeData?.Values["action"]?.ToString() ?? "unknown";
		logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("Action", $"{controller}/{action}"));
	}
}

