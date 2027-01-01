namespace OnDuty.Api.Tests.Support;

/// <summary>Test classes marked with [Collection(ApiCollection.Name)] share one running API.</summary>
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<ApiFixture>
{
    public const string Name = "Api";
}
