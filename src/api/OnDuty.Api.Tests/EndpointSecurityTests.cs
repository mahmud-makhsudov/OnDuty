using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using OnDuty.Api.Authentication;
using OnDuty.Api.Tests.Support;

namespace OnDuty.Api.Tests;

[Collection(ApiCollection.Name)]
public class EndpointSecurityTests(ApiFixture api)
{
    [Fact]
    public void Only_these_endpoints_are_open_to_everyone()
    {
        var open = ApiEndpoints()
            .Where(endpoint => endpoint.Metadata.GetMetadata<IAuthorizeData>() is null)
            .Select(endpoint => endpoint.RoutePattern.RawText)
            .Order();

        Assert.Equal(["/api/auth/sign-in", "/api/auth/sign-out", "/api/health"], open);
    }

    [Fact]
    public void Everything_about_one_restaurant_is_behind_the_lock()
    {
        var unlocked = ApiEndpoints()
            .Where(endpoint => endpoint.RoutePattern.RawText!.StartsWith("/api/restaurants/{", StringComparison.Ordinal))
            .Where(endpoint => endpoint.Metadata
                .GetOrderedMetadata<IAuthorizeData>()
                .All(rule => rule.Policy != RestaurantAccessRequirement.PolicyName))
            .Select(endpoint => endpoint.RoutePattern.RawText);

        Assert.Empty(unlocked);
    }

    private IEnumerable<RouteEndpoint> ApiEndpoints() => api.Services
        .GetRequiredService<EndpointDataSource>()
        .Endpoints
        .OfType<RouteEndpoint>()
        .Where(endpoint => endpoint.RoutePattern.RawText!.StartsWith("/api/", StringComparison.Ordinal));
}
