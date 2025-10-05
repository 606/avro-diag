using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Avro.Diagrams.Integration.Tests;

public class ExportTests : IAsyncLifetime
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public ExportTests()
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
    public async Task ExportDiagram_AsSvg_ReturnsValidSvgContent()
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

        // Act
        var exportResponse = await _client.PostAsJsonAsync($"/api/diagrams/{diagram.Id}/export", new { format = "svg" });
        exportResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await exportResponse.Content.ReadAsStringAsync();

        // Assert
        content.Should().Contain("<svg");
        content.Should().Contain("</svg>");
        exportResponse.Content.Headers.ContentType.MediaType.Should().Be("image/svg+xml");
    }

    [Fact]
    public async Task ExportDiagram_AsPng_ReturnsBinaryContent()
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

        // Act
        var exportResponse = await _client.PostAsJsonAsync($"/api/diagrams/{diagram.Id}/export", new { format = "png" });
        exportResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await exportResponse.Content.ReadAsByteArrayAsync();

        // Assert
        content.Should().NotBeEmpty();
        exportResponse.Content.Headers.ContentType.MediaType.Should().Be("image/png");
    }

    [Fact]
    public async Task ExportDiagram_AsPdf_ReturnsPdfContent()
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

        // Act
        var exportResponse = await _client.PostAsJsonAsync($"/api/diagrams/{diagram.Id}/export", new { format = "pdf" });
        exportResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await exportResponse.Content.ReadAsByteArrayAsync();

        // Assert
        content.Should().NotBeEmpty();
        content.Should().StartWith(new byte[] { 0x25, 0x50, 0x44, 0x46 }); // PDF magic number
        exportResponse.Content.Headers.ContentType.MediaType.Should().Be("application/pdf");
    }

    [Fact]
    public async Task ExportDiagram_WithInvalidFormat_ReturnsBadRequest()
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

        // Act
        var exportResponse = await _client.PostAsJsonAsync($"/api/diagrams/{diagram.Id}/export", new { format = "invalid" });

        // Assert
        exportResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private record DiagramResponse(Guid Id, string Title, string Content, string DiagramType, DateTime CreatedAt, DateTime? UpdatedAt);
}
