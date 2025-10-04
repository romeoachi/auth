using InexaAuth.Shareds.Messages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InexaAuth.Shareds.Apis.Filters.Actions;
public sealed class ResponseWrapperFilter(int order, IHttpContextAccessor httpContextAccessor) : IActionFilter, IOrderedFilter
{
	public void OnActionExecuting(ActionExecutingContext context) { }

	public void OnActionExecuted(ActionExecutedContext context)
	{
		var correlationId = httpContextAccessor.HttpContext?.TraceIdentifier;

		if (context.Exception != null) return;

		switch (context.Result)
		{
			case OkObjectResult ok:
				ok.Value = ResponseApi<object>.Ok(ok.Value, ok.StatusCode ?? 200, correlationId);
				break;
			case ObjectResult obj when obj.StatusCode >= 200 && obj.StatusCode < 300:
				obj.Value = ResponseApi<object>.Ok(obj.Value, obj.StatusCode ?? 200, correlationId);
				break;
			case NoContentResult _:
				context.Result = new ObjectResult(ResponseApi<string>.Ok("No content", 204, correlationId))
				{ StatusCode = 204 };
				break;
			case CreatedResult created:
				created.Value = ResponseApi<object>.Ok(created.Value, 201, correlationId);
				break;
			case ObjectResult errorObj when errorObj.StatusCode >= 400:
				errorObj.Value = ResponseApi<object>.Fail(errorObj.Value, errorObj.StatusCode ?? 500, correlationId);
				break;
		}
	}

	public int Order { get; } = order;
}
