using InexaAuth.Shareds.AppSettings;
using InexaAuth.Shareds.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace InexaAuth.Shareds.Middlewares;

public class JwtValidationMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext httpContext, ISecureAppSettingsService settings)
	{
		var auth = httpContext.Request.Headers.Authorization.ToString();
		if (string.IsNullOrWhiteSpace(auth) || !auth.StartsWith("Bearer ")) { await next(httpContext); return; }

		var token = auth["Bearer ".Length..].Trim();
		var secret = Convert.FromBase64String(await settings.GetValueAsync(AppSettingKeys.JwtToken.SecretBase64));
		var parameters = new TokenValidationParameters
		{
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(secret),
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidIssuer = await settings.GetValueAsync(AppSettingKeys.JwtToken.Issuer),
			ValidAudience = await settings.GetValueAsync(AppSettingKeys.JwtToken.Audience),
			ClockSkew = TimeSpan.Zero
		};

		var handler = new JwtSecurityTokenHandler();
		try
		{
			var principal = handler.ValidateToken(token, parameters, out var validatedToken);
			httpContext.User = principal;

			var jwt = (JwtSecurityToken)validatedToken;
			var exp = long.Parse(jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Exp).Value);
			var expDate = DateTimeOffset.FromUnixTimeSeconds(exp);
			var refreshWindow = int.Parse(await settings.GetValueAsync(AppSettingKeys.JwtToken.RefreshWindowMinutes) ?? "15");
			if (expDate - DateTimeOffset.UtcNow <= TimeSpan.FromMinutes(refreshWindow))
				httpContext.Response.Headers["X-Token-Expiring"] = "true";
		}
		catch
		{
			httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
			return;
		}

		await next(httpContext);
	}
}
