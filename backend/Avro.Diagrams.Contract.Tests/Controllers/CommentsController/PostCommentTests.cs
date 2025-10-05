using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.CommentsController;

public class PostCommentTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public PostCommentTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task PostComment_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = "This is a helpful comment about the diagram",
            PositionX = 100,
            PositionY = 200
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/comments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var location = response.Headers.Location;
        location.Should().NotBeNull();
        location!.ToString().Should().Match($"/api/diagrams/{diagramId}/comments/*");
    }

    [Fact]
    public async Task PostComment_WithEmptyContent_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = "",
            PositionX = 100,
            PositionY = 200
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/comments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostComment_WithLongContent_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = new string('A', 1001), // Exceeds max length
            PositionX = 100,
            PositionY = 200
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/comments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostComment_WithNegativePosition_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Content = "Valid comment content",
            PositionX = -10,
            PositionY = 200
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/comments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostComment_WithNonExistentDiagramId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentDiagramId = Guid.NewGuid();
        var request = new
        {
            Content = "This is a comment",
            PositionX = 100,
            PositionY = 200
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{nonExistentDiagramId}/comments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
