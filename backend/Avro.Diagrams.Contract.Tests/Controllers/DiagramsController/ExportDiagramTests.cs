using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.DiagramsController;

public class ExportDiagramTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ExportDiagramTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task ExportDiagram_WithValidSvgRequest_ReturnsOk()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Format = "svg"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/export", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("image/svg+xml");
        response.Content.Headers.ContentDisposition?.DispositionType.Should().Be("attachment");
        response.Content.Headers.ContentDisposition?.FileName.Should().EndWith(".svg");
    }

    [Fact]
    public async Task ExportDiagram_WithValidPngRequest_ReturnsOk()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Format = "png"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/export", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("image/png");
        response.Content.Headers.ContentDisposition?.DispositionType.Should().Be("attachment");
        response.Content.Headers.ContentDisposition?.FileName.Should().EndWith(".png");
    }

    [Fact]
    public async Task ExportDiagram_WithValidPdfRequest_ReturnsOk()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Format = "pdf"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/export", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/pdf");
        response.Content.Headers.ContentDisposition?.DispositionType.Should().Be("attachment");
        response.Content.Headers.ContentDisposition?.FileName.Should().EndWith(".pdf");
    }

    [Fact]
    public async Task ExportDiagram_WithInvalidFormat_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Format = "invalid-format"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/export", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExportDiagram_WithNonExistentDiagramId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentDiagramId = Guid.NewGuid();
        var request = new
        {
            Format = "svg"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{nonExistentDiagramId}/export", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ExportDiagram_WithInvalidGuid_ReturnsBadRequest()
    {
        // Arrange
        var invalidId = "not-a-guid";
        var request = new
        {
            Format = "svg"
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{invalidId}/export", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ExportDiagram_WithEmptyFormat_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Format = ""
        };

        // Act
        var response = await _client.PostAsJsonAsync($"/api/diagrams/{diagramId}/export", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
