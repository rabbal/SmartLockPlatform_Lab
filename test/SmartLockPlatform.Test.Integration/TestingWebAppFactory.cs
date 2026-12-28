using System.Security.Cryptography;
using FakeItEasy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using SmartLockPlatform.Application.External;
using SmartLockPlatform.Infrastructure.Hosing;
using Testcontainers.PostgreSql;

namespace SmartLockPlatform.Test.Integration;

[CollectionDefinition(nameof(IntegrationTestFixture))]
public class TestFixtureCollection : ICollectionFixture<IntegrationTestFixture> {}

public class IntegrationTestFixture
{
}

public class TestingWebAppFactory<TProgram> : WebApplicationFactory<TProgram>, IAsyncLifetime where TProgram : class
{
    private readonly string _signingKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    private readonly string _database = $"smartlock_test_{Guid.NewGuid():N}";
    private PostgreSqlContainer? _container;
    private string? _adminConnection;
    private string _connectionString = null!;

    public async Task InitializeAsync()
    {
        var local = Environment.GetEnvironmentVariable("SMARTLOCK_TEST_POSTGRES");
        if (string.IsNullOrWhiteSpace(local))
        {
            _container = new PostgreSqlBuilder("postgres:17-alpine").Build();
            await _container.StartAsync();
            _connectionString = _container.GetConnectionString();
            return;
        }

        // Always create a separate database, even if a database was specified in the connection string.
        var settings = new NpgsqlConnectionStringBuilder(local) { Database = "postgres", Pooling = false };
        await using var connection = new NpgsqlConnection(settings.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand($"CREATE DATABASE {_database}", connection);
        await command.ExecuteNonQueryAsync();
        _adminConnection = settings.ConnectionString;
        settings.Database = _database;
        _connectionString = settings.ConnectionString;
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(config =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Npgsql"] = _connectionString,
                ["Authentication:SigningKey"] = _signingKey
            }));

        var host = base.CreateHost(builder);
        host.InitializeDb();
        return host;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services => services.AddSingleton(A.Fake<ISmartMqttClient>()));
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        try
        {
            await base.DisposeAsync();
        }
        finally
        {
            if (_container != null)
                await _container.DisposeAsync();

            if (_adminConnection != null)
            {
                await using var connection = new NpgsqlConnection(_adminConnection);
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand($"DROP DATABASE {_database}", connection);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
