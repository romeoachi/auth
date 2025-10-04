using InexaAuth.Shareds.Loggins.Context;
using Serilog.Core;
using Serilog.Events;

namespace InexaAuth.Shareds.Loggins.Enrichers;

public class RequestContextEnricher : ILogEventEnricher
{
	public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
	{
		foreach (var kv in RequestContext.GetAll())
		{
			if (kv.Value != null)
				logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(kv.Key, kv.Value, destructureObjects: true));
		}
	}
}

