using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using MermaidWhiteboardEditor.Contract.Tests;
using Xunit;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.DiagramsController;

public class PostDiagramTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public PostDiagramTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task PostDiagram_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = new
        {
            Title = "Test Diagram",
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var location = response.Headers.Location;
        location.Should().NotBeNull();
        location!.ToString().Should().Match("/api/diagrams/*");
    }

    [Fact]
    public async Task PostDiagram_WithEmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var request = new
        {
            Title = "",
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostDiagram_WithEmptyContent_ReturnsBadRequest()
    {
        // Arrange
        var request = new
        {
            Title = "Test Diagram",
            Content = "",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostDiagram_WithInvalidDiagramType_ReturnsBadRequest()
    {
        // Arrange
        var request = new
        {
            Title = "Test Diagram",
            Content = "graph TD; A-->B;",
            DiagramType = "invalid"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostDiagram_WithValidRequest_ReturnsDiagramWithId()
    {
        // Arrange
        var request = new
        {
            Title = "Test Diagram",
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var diagram = await response.Content.ReadFromJsonAsync<DiagramResponse>();
        diagram.Should().NotBeNull();
        diagram!.Id.Should().NotBeEmpty();
        diagram.Title.Should().Be(request.Title);
        diagram.Content.Should().Be(request.Content);
        diagram.DiagramType.Should().Be(request.DiagramType);
        diagram.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        diagram.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task PostDiagram_WithComplexMermaidContent_ReturnsCreated()
    {
        // Arrange
        var complexContent = @"graph TB
            A[Start] --> B{Decision}
            B -->|Yes| C[Process 1]
            B -->|No| D[Process 2]
            C --> E[End]
            D --> E";

        var request = new
        {
            Title = "Complex Flowchart",
            Content = complexContent,
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task PostDiagram_WithLongTitle_ReturnsBadRequest()
    {
        // Arrange
        var longTitle = new string('A', 201); // Assuming max length is 200
        var request = new
        {
            Title = longTitle,
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostDiagram_WithSpecialCharactersInTitle_ReturnsCreated()
    {
        // Arrange
        var request = new
        {
            Title = "Diagram with special chars: @#$%^&*()_+{}|:<>?[]\\;',./",
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/diagrams", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    private class DiagramResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string DiagramType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
