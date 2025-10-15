namespace Northwind.Api.Auth;

public static class NorthwindAuthorization
{
    public static IServiceCollection AddNorthwindAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.ReadAccess, policy =>
                policy.RequireAssertion(context =>
                    context.User.HasClaim(c => c.Type == "scope" && c.Value == "customers:read")
                    || context.User.IsInRole("Admin")));

            options.AddPolicy(Policies.WriteAccess, policy =>
                policy.RequireAssertion(context =>
                    context.User.HasClaim(c => c.Type == "scope" && c.Value == "customers:write")
                    || context.User.IsInRole("Admin")));
        });

        return services;
    }
}