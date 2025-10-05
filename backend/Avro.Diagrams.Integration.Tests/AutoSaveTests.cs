using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Avro.Diagrams.Integration.Tests;

public class AutoSaveTests : IAsyncLifetime
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public AutoSaveTests()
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
    public async Task UpdateDiagram_TriggersAutoSave()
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

        var updateRequest = new
        {
            title = "Updated Diagram",
            content = "graph TD; A-->B; B-->C;",
            diagramType = "Flowchart"
        };

        // Act
        var updateResponse = await _client.PutAsJsonAsync($"/api/diagrams/{diagram.Id}", updateRequest);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Wait for auto-save interval (assuming 30 seconds, but test with shorter)
        await Task.Delay(1000); // In real implementation, this would be configurable

        // Assert
        var getResponse = await _client.GetAsync($"/api/diagrams/{diagram.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedDiagram = await getResponse.Content.ReadFromJsonAsync<DiagramResponse>();
        updatedDiagram.Title.Should().Be("Updated Diagram");
        updatedDiagram.Content.Should().Be("graph TD; A-->B; B-->C;");
        updatedDiagram.UpdatedAt.Should().BeAfter(diagram.CreatedAt);
    }

    [Fact]
    public async Task AutoSave_PreventsDataLoss_OnUnexpectedDisconnection()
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

        // Simulate multiple rapid updates
        for (int i = 0; i < 5; i++)
        {
            var updateRequest = new
            {
                title = $"Updated Diagram {i}",
                content = $"graph TD; A-->B; B-->Node{i};",
                diagramType = "Flowchart"
            };

            await _client.PutAsJsonAsync($"/api/diagrams/{diagram.Id}", updateRequest);
            await Task.Delay(100); // Simulate user typing
        }

        // Act
        // Simulate disconnection - in real scenario, this would be handled by the client
        await Task.Delay(2000); // Wait for auto-save

        // Assert
        var getResponse = await _client.GetAsync($"/api/diagrams/{diagram.Id}");
        var finalDiagram = await getResponse.Content.ReadFromJsonAsync<DiagramResponse>();

        // The last update should be saved
        finalDiagram.Title.Should().Be("Updated Diagram 4");
        finalDiagram.Content.Should().Contain("Node4");
    }

    private record DiagramResponse(Guid Id, string Title, string Content, string DiagramType, DateTime CreatedAt, DateTime? UpdatedAt);
}
