using System.Net;
using System.Net.Http.Json;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.AspNetCore.Http.Connections.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Avro.Diagrams.Integration.Tests;

public class TestDelegatingHandler : DelegatingHandler
{
    public TestDelegatingHandler(HttpMessageHandler innerHandler) : base(innerHandler) { }
}

public class CollaborationTests : IAsyncLifetime
{
    private readonly IContainer _postgresContainer;
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public CollaborationTests()
    {
        _postgresContainer = new ContainerBuilder()
            .WithImage("postgres:16-alpine")
            .WithPortBinding(5432, true)
            .WithEnvironment("POSTGRES_DB", "avro_diagrams_test")
            .WithEnvironment("POSTGRES_USER", "testuser")
            .WithEnvironment("POSTGRES_PASSWORD", "testpass")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(5432))
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();

        var postgresPort = _postgresContainer.GetMappedPublicPort(5432);

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Override the database connection string for testing
                    var connectionString = $"Host=localhost;Port={postgresPort};Database=avro_diagrams_test;Username=testuser;Password=testpass;SSL Mode=Disable";
                    services.AddSingleton(new TestDatabaseConfiguration(connectionString));
                });
            });

        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        await _postgresContainer.DisposeAsync();
        _factory?.Dispose();
        _client?.Dispose();
    }

    [Fact]
    public async Task DiagramHub_BroadcastsDiagramUpdate_ToAllConnectedClients()
    {
        // Arrange
        var hubUrl = "http://localhost/diagramHub";

        // Create two client connections using the test server's message handler
        var connection1 = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .WithAutomaticReconnect()
            .Build();

        var connection2 = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .WithAutomaticReconnect()
            .Build();

        var receivedUpdates1 = new List<string>();
        var receivedUpdates2 = new List<string>();

        connection1.On<string>("DiagramUpdated", update => receivedUpdates1.Add(update));
        connection2.On<string>("DiagramUpdated", update => receivedUpdates2.Add(update));

        // Act
        await connection1.StartAsync();
        await connection2.StartAsync();

        // Send update from connection1
        await connection1.InvokeAsync("UpdateDiagram", "diagram123", "updated content");

        // Wait for broadcast
        await Task.Delay(1000);

        // Assert
        receivedUpdates1.Should().Contain("updated content");
        receivedUpdates2.Should().Contain("updated content");

        await connection1.StopAsync();
        await connection2.StopAsync();
    }

    [Fact]
    public async Task DiagramHub_BroadcastsCursorMovement_ToOtherClients()
    {
        // Arrange
        var hubUrl = "http://localhost/diagramHub";

        var connection1 = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .Build();

        var connection2 = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .Build();

        var receivedCursors = new List<(string userId, int x, int y)>();

        connection2.On<string, int, int>("CursorMoved", (userId, x, y) =>
            receivedCursors.Add((userId, x, y)));

        // Act
        await connection1.StartAsync();
        await connection2.StartAsync();

        await connection1.InvokeAsync("MoveCursor", "user1", 100, 200);

        await Task.Delay(500);

        // Assert
        receivedCursors.Should().Contain(("user1", 100, 200));

        await connection1.StopAsync();
        await connection2.StopAsync();
    }
}
