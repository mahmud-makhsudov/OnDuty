namespace OnDuty.Application.Tests.Support;

/// <summary>Test classes marked with [Collection(DatabaseCollection.Name)] share one database.</summary>
[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
