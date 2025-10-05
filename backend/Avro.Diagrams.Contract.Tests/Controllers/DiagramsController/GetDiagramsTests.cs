using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.DiagramsController;

public class GetDiagramsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public GetDiagramsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetDiagrams_ReturnsOkWithDiagramsArray()
    {
        // Act
        var response = await _client.GetAsync("/api/diagrams");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");

        var content = await response.Content.ReadFromJsonAsync<object>();
        content.Should().NotBeNull();
        // Could be an empty array or array with diagrams
    }

    [Fact]
    public async Task GetDiagrams_WithPaginationParameters_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/api/diagrams?page=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    [Fact]
    public async Task GetDiagrams_WithInvalidPageParameter_ReturnsBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/diagrams?page=-1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetDiagrams_WithInvalidPageSizeParameter_ReturnsBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/diagrams?pageSize=0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetDiagrams_WithSearchParameter_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/api/diagrams?search=test");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    [Fact]
    public async Task GetDiagrams_WithSortParameter_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/api/diagrams?sort=title");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }
}
