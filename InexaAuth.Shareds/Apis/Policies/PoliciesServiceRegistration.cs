namespace Inexa.Auth.Identity.API.Policies;

public static partial class PoliciesServiceRegistration
{
    public static void AddPoliciesAuthorization(this IServiceCollection services)
    {
        GetAuthentifcationPolicies(services);
        GetUserAccountPolicies(services);
        GetRolesPolicies(services);
        GetClaimsPolicies(services);
    }
    static partial void GetAuthentifcationPolicies(IServiceCollection services);
    static partial void GetUserAccountPolicies(IServiceCollection services);
    static partial void GetRolesPolicies(IServiceCollection services);
    static partial void GetClaimsPolicies(IServiceCollection services);
}


