using Microsoft.Extensions.DependencyInjection;

namespace Inexa.Auth.Identity.API.Policies;

public static partial class PoliciesServiceRegistration
{
	static partial void GetUserAccountPolicies(IServiceCollection services)
	{
		services.AddAuthorization(options =>
		{
			options.AddPolicy("ReadUserAccountPolicy", policy => policy.RequireClaim(EnumFeature.UserAccount.ToString(), EnumFeatureAction.Read.ToString(), EnumFeatureAction.Create.ToString(), EnumFeatureAction.Update.ToString(), EnumFeatureAction.Delete.ToString()));
			options.AddPolicy("CreateUserAccountPolicy", policy => policy.RequireClaim(EnumFeature.UserAccount.ToString(), EnumFeatureAction.Create.ToString()));
			options.AddPolicy("ChangeUserMailPolicy", policy => policy.RequireClaim(EnumFeature.UserAccount.ToString(), EnumFeatureAction.UpdateUserMail.ToString()));
			options.AddPolicy("UpdateUserAccountPolicy", policy => policy.RequireClaim(EnumFeature.UserAccount.ToString(), EnumFeatureAction.Update.ToString()));
			options.AddPolicy("LockUserAccountPolicy", policy => policy.RequireClaim(EnumFeature.UserAccount.ToString(), EnumFeatureAction.Lock.ToString()));
			options.AddPolicy("UnlockUserAccountPolicy", policy => policy.RequireClaim(EnumFeature.UserAccount.ToString(), EnumFeatureAction.Unlock.ToString()));
			options.AddPolicy("DeleteUserAccountPolicy", policy => policy.RequireClaim(EnumFeature.UserAccount.ToString(), EnumFeatureAction.Delete.ToString()));
		});
	}
}
