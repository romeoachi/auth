using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InexaAuth.Shareds.Apis.Policies.MultiplePolicies;

public class AuthorizeMultiplePoliciesFilter(string policies, bool isAnd, IAuthorizationService authorization) : IAsyncAuthorizationFilter
{
	public string Policies { get; } = policies;
	public bool IsAnd { get; } = isAnd;

	private const string NotAuthorizationMessage = "Des authorisations sont requises pour effectuer cette action.";
	private const string NotAuthorizationKey = "X-Authorization-Message";

	public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
	{
		var policies = Policies.Split(",", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
		if (IsAnd)
		{
			foreach (var policy in policies)
			{
				var authorized = await authorization.AuthorizeAsync(context.HttpContext.User, policy);
				if (authorized.Succeeded) continue;

				context.HttpContext.Response.Headers.Append(NotAuthorizationKey, NotAuthorizationMessage);
				context.Result = new ForbidResult();
				return;
			}
		}
		else
		{
			foreach (var policy in policies)
			{
				var authorized = await authorization.AuthorizeAsync(context.HttpContext.User, policy);
				if (authorized.Succeeded) return;
			}

			context.HttpContext.Response.Headers.Append(NotAuthorizationKey, NotAuthorizationMessage);
			context.Result = new ForbidResult();
		}
	}
}