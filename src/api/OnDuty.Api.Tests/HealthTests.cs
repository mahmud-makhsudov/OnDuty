using System.Net;
using OnDuty.Api.Tests.Support;

namespace OnDuty.Api.Tests;

[Collection(ApiCollection.Name)]
public class HealthTests(ApiFixture api)
{
    [Fact]
    public async Task Running_API_reports_that_it_is_healthy()
    {
        var response = await api.CreateClient().GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
