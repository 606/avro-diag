using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Avro.Diagrams.Integration.Tests;

public class VersionHistoryTests : IAsyncLifetime
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public VersionHistoryTests()
    {
        _factory = new WebApplicationFactory<Program>();
    }

    public async Task InitializeAsync()
    {
        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _factory?.Dispose();
        _client?.Dispose();
    }

    [Fact]
    public async Task CreateVersion_StoresVersionHistory()
    {
        // Arrange
        var createDiagramRequest = new
        {
            title = "Test Diagram",
            content = "graph TD; A-->B;",
            diagramType = "Flowchart"
        };

        // Act
        var createResponse = await _client.PostAsJsonAsync("/api/diagrams", createDiagramRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var diagram = await createResponse.Content.ReadFromJsonAsync<DiagramResponse>();
        diagram.Should().NotBeNull();

        var createVersionRequest = new
        {
            content = "graph TD; A-->B; B-->C;",
            comment = "Added node C"
        };

        var versionResponse = await _client.PostAsJsonAsync($"/api/diagrams/{diagram.Id}/versions", createVersionRequest);
        versionResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Assert
        var versionsResponse = await _client.GetAsync($"/api/diagrams/{diagram.Id}/versions");
        versionsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var versions = await versionsResponse.Content.ReadFromJsonAsync<List<VersionResponse>>();
        versions.Should().HaveCount(1);
        versions[0].Comment.Should().Be("Added node C");
    }

    [Fact]
    public async Task GetVersionHistory_IncludesDiffInformation()
    {
        // Arrange
        var createDiagramRequest = new
        {
            title = "Test Diagram",
            content = "graph TD; A-->B;",
            diagramType = "Flowchart"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/diagrams", createDiagramRequest);
        var diagram = await createResponse.Content.ReadFromJsonAsync<DiagramResponse>();

        // Create multiple versions
        await _client.PostAsJsonAsync($"/api/diagrams/{diagram.Id}/versions", new { content = "graph TD; A-->B; B-->C;", comment = "Added C" });
        await _client.PostAsJsonAsync($"/api/diagrams/{diagram.Id}/versions", new { content = "graph TD; A-->B; B-->C; C-->D;", comment = "Added D" });

        // Act
        var historyResponse = await _client.GetAsync($"/api/diagrams/{diagram.Id}/versions");
        historyResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var versions = await historyResponse.Content.ReadFromJsonAsync<List<VersionResponse>>();

        // Assert
        versions.Should().HaveCount(2);
        versions.Should().BeInDescendingOrder(v => v.CreatedAt);
        versions.All(v => !string.IsNullOrEmpty(v.Diff)).Should().BeTrue();
    }

    private record DiagramResponse(Guid Id, string Title, string Content, string DiagramType, DateTime CreatedAt, DateTime? UpdatedAt);
    private record VersionResponse(Guid Id, string Content, string Comment, DateTime CreatedAt, string Diff);
}
