using System.Net;
using System.Net.Http.Json;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Avro.Diagrams.Integration.Tests;

public class DiagramFlowTests : IAsyncLifetime
{
    private readonly IContainer _postgresContainer;
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public DiagramFlowTests()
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
        _client?.Dispose();
        _factory?.Dispose();
        await _postgresContainer.StopAsync();
    }

    [Fact]
    public async Task CreateAndRetrieveDiagram_EndToEndFlow_ShouldWork()
    {
        // Arrange
        var createRequest = new
        {
            Title = "Integration Test Diagram",
            Content = "graph TD; A-->B; B-->C;",
            DiagramType = "flowchart"
        };

        // Act - Create diagram
        var createResponse = await _client.PostAsJsonAsync("/api/diagrams", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var location = createResponse.Headers.Location;
        location.Should().NotBeNull();

        var diagramId = Guid.Parse(location!.ToString().Split('/').Last());

        // Act - Retrieve diagram
        var getResponse = await _client.GetAsync($"/api/diagrams/{diagramId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var retrievedDiagram = await getResponse.Content.ReadFromJsonAsync<DiagramResponse>();
        retrievedDiagram.Should().NotBeNull();

        // Assert
        retrievedDiagram!.Id.Should().Be(diagramId);
        retrievedDiagram.Title.Should().Be(createRequest.Title);
        retrievedDiagram.Content.Should().Be(createRequest.Content);
        retrievedDiagram.DiagramType.Should().Be(createRequest.DiagramType);
        retrievedDiagram.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        retrievedDiagram.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task CreateDiagramThenUpdateAndRetrieve_ShouldReflectChanges()
    {
        // Arrange
        var createRequest = new
        {
            Title = "Original Diagram",
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act - Create diagram
        var createResponse = await _client.PostAsJsonAsync("/api/diagrams", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var location = createResponse.Headers.Location;
        var diagramId = Guid.Parse(location!.ToString().Split('/').Last());

        // Act - Update diagram
        var updateRequest = new
        {
            Title = "Updated Diagram",
            Content = "graph TD; A-->B; B-->C; C-->D;",
            DiagramType = "flowchart"
        };

        var updateResponse = await _client.PutAsJsonAsync($"/api/diagrams/{diagramId}", updateRequest);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Act - Retrieve updated diagram
        var getResponse = await _client.GetAsync($"/api/diagrams/{diagramId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var retrievedDiagram = await getResponse.Content.ReadFromJsonAsync<DiagramResponse>();
        retrievedDiagram.Should().NotBeNull();

        // Assert
        retrievedDiagram!.Id.Should().Be(diagramId);
        retrievedDiagram.Title.Should().Be(updateRequest.Title);
        retrievedDiagram.Content.Should().Be(updateRequest.Content);
        retrievedDiagram.UpdatedAt.Should().BeAfter(retrievedDiagram.CreatedAt);
    }

    [Fact]
    public async Task CreateMultipleDiagramsThenList_ShouldReturnAll()
    {
        // Arrange
        var diagrams = new[]
        {
            new { Title = "Diagram 1", Content = "graph TD; A1-->B1;", DiagramType = "flowchart" },
            new { Title = "Diagram 2", Content = "graph TD; A2-->B2;", DiagramType = "flowchart" },
            new { Title = "Diagram 3", Content = "graph TD; A3-->B3;", DiagramType = "flowchart" }
        };

        var createdIds = new List<Guid>();

        // Act - Create multiple diagrams
        foreach (var diagram in diagrams)
        {
            var createResponse = await _client.PostAsJsonAsync("/api/diagrams", diagram);
            createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            var location = createResponse.Headers.Location;
            var diagramId = Guid.Parse(location!.ToString().Split('/').Last());
            createdIds.Add(diagramId);
        }

        // Act - List all diagrams
        var listResponse = await _client.GetAsync("/api/diagrams");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var diagramList = await listResponse.Content.ReadFromJsonAsync<List<DiagramSummary>>();
        diagramList.Should().NotBeNull();

        // Assert
        diagramList!.Count.Should().BeGreaterThanOrEqualTo(diagrams.Length);

        foreach (var createdId in createdIds)
        {
            var diagramInList = diagramList.FirstOrDefault(d => d.Id == createdId);
            diagramInList.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task CreateDiagramThenDelete_ShouldNotBeRetrievable()
    {
        // Arrange
        var createRequest = new
        {
            Title = "Diagram to Delete",
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act - Create diagram
        var createResponse = await _client.PostAsJsonAsync("/api/diagrams", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var location = createResponse.Headers.Location;
        var diagramId = Guid.Parse(location!.ToString().Split('/').Last());

        // Verify diagram exists
        var getBeforeDeleteResponse = await _client.GetAsync($"/api/diagrams/{diagramId}");
        getBeforeDeleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act - Delete diagram
        var deleteResponse = await _client.DeleteAsync($"/api/diagrams/{diagramId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Act - Try to retrieve deleted diagram
        var getAfterDeleteResponse = await _client.GetAsync($"/api/diagrams/{diagramId}");
        getAfterDeleteResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

// DTOs for test responses
public record DiagramResponse(
    Guid Id,
    string Title,
    string Content,
    string DiagramType,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record DiagramSummary(
    Guid Id,
    string Title,
    string DiagramType,
    DateTime UpdatedAt
);

// Configuration class for test database
public class TestDatabaseConfiguration
{
    public string ConnectionString { get; }

    public TestDatabaseConfiguration(string connectionString)
    {
        ConnectionString = connectionString;
    }
}
