using Inexa.Auth.Identity.Model.DomainEnums;

namespace Inexa.Auth.Identity.API.Policies;

public static partial class PoliciesServiceRegistration
{
    static partial void GetClaimsPolicies(IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("ReadClaimsPolicy", policy => policy.RequireClaim(EnumFeature.Claims.ToString(), EnumFeatureAction.Read.ToString(), EnumFeatureAction.Update.ToString()));
            options.AddPolicy("UpdateClaimsToRolesPolicy", policy => policy.RequireClaim(EnumFeature.Claims.ToString(), EnumFeatureAction.Update.ToString()));
        });
    }
}