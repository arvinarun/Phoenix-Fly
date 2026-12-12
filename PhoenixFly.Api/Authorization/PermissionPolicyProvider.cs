
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace PhoenixFly.Api.Authorization
{
    public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
    {
        public PermissionPolicyProvider(
            IOptions<AuthorizationOptions> options)
            : base(options)
        {
        }

        public override Task<AuthorizationPolicy?> GetPolicyAsync(
            string policyName)
        {
            const string prefix = "Permission.";

            if (!policyName.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase))
            {
                return base.GetPolicyAsync(policyName);
            }

            var permissionCode = policyName.Substring(prefix.Length);

            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireAssertion(context =>
                    !string.Equals(
                        context.User.FindFirst("MustChangePassword")?.Value,
                        "true",
                        StringComparison.OrdinalIgnoreCase
                    ))
                .AddRequirements(
                    new PermissionRequirement(permissionCode)
                )
                .Build();

            return Task.FromResult<AuthorizationPolicy?>(policy);
        }
    }
}
