using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.VersionsController;

public class GetVersionsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public GetVersionsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetVersions_WithValidDiagramId_ReturnsVersionsArray()
    {
        // Arrange
        var diagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{diagramId}/versions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");

        var content = await response.Content.ReadFromJsonAsync<object>();
        content.Should().NotBeNull();
    }

    [Fact]
    public async Task GetVersions_WithNonExistentDiagramId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentDiagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{nonExistentDiagramId}/versions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetVersions_WithInvalidGuid_ReturnsBadRequest()
    {
        // Arrange
        var invalidId = "not-a-guid";

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{invalidId}/versions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetVersions_WithPaginationParameters_ReturnsOk()
    {
        // Arrange
        var diagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{diagramId}/versions?page=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }
}
