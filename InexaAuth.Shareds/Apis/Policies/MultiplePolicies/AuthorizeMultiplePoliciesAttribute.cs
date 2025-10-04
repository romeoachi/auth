using Microsoft.AspNetCore.Mvc;

namespace InexaAuth.Shareds.Apis.Policies.MultiplePolicies;

public class AuthorizeMultiplePoliciesAttribute : TypeFilterAttribute
{
    public AuthorizeMultiplePoliciesAttribute(string policies, bool isAnd = false) : base(typeof(AuthorizeMultiplePoliciesFilter))
    {
        Arguments = new object[] { policies, isAnd };
    }
}
