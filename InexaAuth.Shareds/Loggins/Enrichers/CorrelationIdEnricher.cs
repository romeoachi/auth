using Serilog.Core;
using Serilog.Events;

namespace InexaAuth.Shareds.Loggins.Enrichers;

public class CorrelationIdEnricher : ILogEventEnricher
{
	private readonly string _correlationId;

	public CorrelationIdEnricher()
	{
		_correlationId = Guid.NewGuid().ToString("N");
	}

	public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
	{
		var property = propertyFactory.CreateProperty("CorrelationId", _correlationId);
		logEvent.AddPropertyIfAbsent(property);
	}
}
