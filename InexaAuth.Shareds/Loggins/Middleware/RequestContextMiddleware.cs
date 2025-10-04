using InexaAuth.Shareds.Loggins.Context;
using Microsoft.AspNetCore.Http;

namespace InexaAuth.Shareds.Loggins.Middleware;

public class RequestContextMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext context)
	{
		var correlationId = context.TraceIdentifier ?? Guid.NewGuid().ToString("N");
		RequestContext.Set("CorrelationId", correlationId);

		try
		{
			await next(context);
		}
		finally
		{
			RequestContext.Clear();
		}
	}
}

