using InexaAuth.Shareds.Exceptions;
using InexaAuth.Shareds.HttpStatus;
using InexaAuth.Shareds.Loggins.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using Serilog;

using System.Text.Json;

namespace InexaAuth.Shareds.Middlewares;

public class AdvancedExceptionMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext context)
	{
		var correlationId = RequestContext.Get<string>("CorrelationId") ?? Guid.NewGuid().ToString("N");

		try
		{
			await next(context);
		}
		catch (ExceptionApplication ex)
		{
			await HandleCustomExceptionAsync(context, ex, correlationId);
		}
		catch (Exception ex)
		{
			await HandleGenericExceptionAsync(context, ex, correlationId);
		}
	}

	private static Task HandleCustomExceptionAsync(HttpContext context, ExceptionApplication ex, string correlationId)
	{
		Log.Error(ex, "{typeException} détectée.", ex.GetType());

		var httpStatus = HttpStatusMapper.MapToHttpStatus(ex.Status);

		var problem = new ProblemDetails
		{
			Status = httpStatus,
			Title = RequestContext.Get<string>("Title") ?? "Erreur",
			Detail = RequestContext.Get<string>("ErrorMessage") ?? "Une erreur est survenue.",
			Type = $"https://httpstatuses.com/{httpStatus}"
		};
		problem.Extensions["correlationId"] = correlationId;

		context.Response.StatusCode = httpStatus;
		context.Response.ContentType = "application/problem+json";

		return context.Response.WriteAsync(JsonSerializer.Serialize(problem));
	}

	private static Task HandleGenericExceptionAsync(HttpContext context, Exception ex, string correlationId)
	{
		Log.Error(ex, "{typeException} type:  non prévue", ex.GetType());

		var problem = new ProblemDetails
		{
			Status = 500,
			Title = "Erreur interne",
			Detail = "Une erreur inattendue est survenue. Veuillez réessayer plus tard.",
			Type = "https://httpstatuses.com/500"
		};
		problem.Extensions["correlationId"] = correlationId;

		context.Response.StatusCode = 500;
		context.Response.ContentType = "application/problem+json";

		return context.Response.WriteAsync(JsonSerializer.Serialize(problem));
	}
}
