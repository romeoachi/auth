using Inexa.Auth.Identity.Model.DomainEnums;
using Microsoft.Extensions.DependencyInjection;

namespace Inexa.Auth.Identity.API.Policies;

public static partial class PoliciesServiceRegistration
{
    static partial void GetAuthentifcationPolicies(IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("RevokeTokenPolicy", policy => policy.RequireClaim(EnumFeature.Authentication.ToString(), EnumFeatureAction.RevokeToken.ToString()));
        });
    }
}
