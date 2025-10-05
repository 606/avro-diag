using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.VersionsController;

public class PostVersionTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public PostVersionTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task PostVersion_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = "graph TD; A-->B; B-->C;",
            Comment = "Added new step"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/versions", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var location = response.Headers.Location;
        location.Should().NotBeNull();
        location!.ToString().Should().Match($"/api/diagrams/{diagramId}/versions/*");
    }

    [Fact]
    public async Task PostVersion_WithEmptyContent_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = "",
            Comment = "Empty content"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/versions", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostVersion_WithLongComment_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = "graph TD; A-->B;",
            Comment = new string('A', 501) // Exceeds max length
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/versions", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostVersion_WithComplexMermaidContent_ReturnsCreated()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = @"stateDiagram-v2
                [*] --> Still
                Still --> [*]
                Still --> Moving
                Moving --> Still
                Moving --> Crash
                Crash --> [*]",
            Comment = "Added state diagram with complex transitions"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/versions", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task PostVersion_WithNonExistentDiagramId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentDiagramId = Guid.NewGuid();
        var request = new
        {
            Content = "graph TD; A-->B;",
            Comment = "Test version"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{nonExistentDiagramId}/versions", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
