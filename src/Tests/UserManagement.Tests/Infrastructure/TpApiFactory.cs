// [Claude.Agent] TP-47 template. The plumbing in this file is complete; TODOs mark the decisions left to Minh.
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;
using Respawn;
using Respawn.Graph;
using Testcontainers.PostgreSql;

namespace Tp.UserManagement.Tests.Infrastructure;

/// <summary>
/// One throwaway PostgreSQL (Docker) + the real app (Program.cs) for the whole test run.
/// Shared by every test class in the <see cref="ApiCollection"/> — never create it yourself.
/// </summary>
public sealed class TpApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:17-alpine") // TODO(TP-47): same major version as the postgres image in compose.yaml
        .WithDatabase("travelplaner_test")
        .Build();

    private Respawner _respawner = null!;

    public string ConnectionString => _postgres.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        // Program.cs reads the connection string at the very top (builder.Configuration.GetConnectionString),
        // before WebApplicationFactory overrides are guaranteed to apply. Environment variables are read by
        // WebApplication.CreateBuilder itself, so they always win over appsettings.Development.json.
        // They are process-wide — fine, because there is exactly one test database.
        Environment.SetEnvironmentVariable("ConnectionStrings__Npgsql", ConnectionString);

        // SeedData.SeedIdentity needs an admin account. On your machine it comes from user-secrets,
        // which a clean machine or CI doesn't have.
        Environment.SetEnvironmentVariable("SAdmin__Email", "admin@test.local");
        Environment.SetEnvironmentVariable("SAdmin__Password", "Admin@12345678");

        // Touching Server boots Program.cs: in Development it runs Migrate() for UserDbContext,
        // GroupDbContext and TripDbContext, then seeds roles + the admin.
        _ = Server;

        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        _respawner = await Respawner.CreateAsync(conn, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["appuser", "appgroup", "apptour"],
            TablesToIgnore =
            [
                new Table("appuser", "__EFMigrationsHistory"), // used by UserDbContext AND GroupDbContext
                new Table("apptour", "__EFMigrationsHistory"),
                new Table("appuser", "AspNetRoles"),           // seeded once at startup; login needs a role
            ],
        });
    }

    /// <summary>Empties every table (keeps schema, migration history and roles). Runs before each test.</summary>
    public async Task ResetDbAsync()
    {
        await using var conn = new NpgsqlConnection(ConnectionString);
        await conn.OpenAsync();
        await _respawner.ResetAsync(conn);
    }

    /// <summary>A DI scope with the real DbContexts — for DbContext-level tests and for test data.</summary>
    public DbScope NewDbScope() => new(Services);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development"); // Program.cs only runs Migrate() in Development

        // TODO(TP-47): when external services appear (mail sender, Redis, RabbitMQ, Gemini…), replace them here, e.g.
        // builder.ConfigureTestServices(services =>
        // {
        //     services.RemoveAll<IEmailSender>();
        //     services.AddSingleton<IEmailSender, FakeEmailSender>();
        // });
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
