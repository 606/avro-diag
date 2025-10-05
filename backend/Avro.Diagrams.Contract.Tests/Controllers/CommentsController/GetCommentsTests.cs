using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.CommentsController;

public class GetCommentsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public GetCommentsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetComments_WithValidDiagramId_ReturnsCommentsArray()
    {
        // Arrange
        var diagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{diagramId}/comments");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");

        var content = await response.Content.ReadFromJsonAsync<object>();
        content.Should().NotBeNull();
    }

    [Fact]
    public async Task GetComments_WithNonExistentDiagramId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentDiagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{nonExistentDiagramId}/comments");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetComments_WithInvalidGuid_ReturnsBadRequest()
    {
        // Arrange
        var invalidId = "not-a-guid";

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{invalidId}/comments");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetComments_WithPaginationParameters_ReturnsOk()
    {
        // Arrange
        var diagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{diagramId}/comments?page=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    [Fact]
    public async Task GetComments_WithSortParameter_ReturnsOk()
    {
        // Arrange
        var diagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{diagramId}/comments?sort=createdAt");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }
}
