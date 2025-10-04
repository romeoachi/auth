using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

using System.Security.Claims;

namespace InexaAuth.Shareds.CurrentUsers;

internal class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
	public string Email => httpContextAccessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Email) ?? "";
	public bool IsAuthenticated => httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
