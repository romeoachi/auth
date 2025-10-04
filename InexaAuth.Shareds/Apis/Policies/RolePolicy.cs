using Microsoft.Extensions.DependencyInjection;

namespace Inexa.Auth.Identity.API.Policies;

public static partial class PoliciesServiceRegistration
{
	static partial void GetRolesPolicies(IServiceCollection services)
	{
		services.AddAuthorization(options =>
		{
			//options.AddPolicy("ReadRolePolicy", policy => policy.RequireClaim(EnumFeature.Role.ToString(),EnumFeatureAction.Read.ToString(), EnumFeatureAction.Create.ToString(), EnumFeatureAction.Update.ToString(), EnumFeatureAction.Delete.ToString(), EnumFeatureAction.HandleUsertoRole.ToString()));
			//options.AddPolicy("AddRolePolicy", policy => policy.RequireClaim(EnumFeature.Role.ToString(),EnumFeatureAction.Create.ToString()));
			//options.AddPolicy("UpdateRolePolicy", policy => policy.RequireClaim(EnumFeature.Role.ToString(),EnumFeatureAction.Update.ToString()));
			//options.AddPolicy("DeleteRolePolicy", policy => policy.RequireClaim(EnumFeature.Role.ToString(),EnumFeatureAction.Delete.ToString()));
			//options.AddPolicy("HandleUserRolePolicy", policy => policy.RequireClaim(EnumFeature.Role.ToString(),EnumFeatureAction.HandleUsertoRole.ToString()));
		});
	}
}