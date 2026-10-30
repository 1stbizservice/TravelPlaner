using Xunit.Abstractions;

namespace Tp.UserManagement.Tests.Infrastructure;

/// <summary>
/// Every test class that touches the database joins this collection:
/// one container + one app for the whole run, and tests run one after another
/// (they share one database, so they must not run in parallel).
/// </summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<TestFactory>
{
    public const string Name = "api";
}

/// <summary>
/// Base class for DB-backed tests: wipes the database before every test, so each test
/// starts from zero and never depends on what another test left behind.
/// <code>
/// [Collection(ApiCollection.Name)]
/// public class MyTests(TpApiFactory app) : DbTestBase(app) { ... }
/// </code>
/// </summary>
public abstract class DbTestBase(TestFactory app) : IAsyncLifetime
{
    protected TestFactory App { get; } = app;

    public virtual Task InitializeAsync() => App.ResetDbAsync();

    public virtual Task DisposeAsync() => Task.CompletedTask;
}
