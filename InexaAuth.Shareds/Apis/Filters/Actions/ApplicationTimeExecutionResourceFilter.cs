using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InexaAuth.Shareds.Apis.Filters.Actions;

public sealed class ApplicationTimeExecutionResourceFilter : IActionFilter
{
	private Stopwatch? _benckmark;

	public void OnActionExecuting(ActionExecutingContext context)
	{
		_benckmark = Stopwatch.StartNew();
		_benckmark.Start();
	}

	public void OnActionExecuted(ActionExecutedContext context)
	{
		_benckmark?.Stop();
		context.HttpContext.Response.Headers.Append("ExecTime", $"{_benckmark?.ElapsedMilliseconds} ms");
	}
}