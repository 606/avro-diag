using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Microsoft.EntityFrameworkCore;
using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Enums;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.DiagramsController;

public class GetDiagramTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public GetDiagramTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetDiagram_WithExistingDiagram_ReturnsOk()
    {
        // Arrange
        var diagramId = Guid.NewGuid();

        // Create the diagram directly in the database with the specific ID
        using (var scope = _factory.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<Avro.Diagrams.Infrastructure.Data.ApplicationDbContext>();
            var diagram = new Avro.Diagrams.Domain.Entities.Diagram("Test Diagram", "graph TD; A-->B;", DiagramType.Flowchart);
            // Use reflection to set the private Id property
            var idField = diagram.GetType().GetField("<Id>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            idField?.SetValue(diagram, diagramId);
            dbContext.Diagrams.Add(diagram);
            await dbContext.SaveChangesAsync();
        }

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{diagramId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<Avro.Diagrams.Application.Queries.DiagramResponse>();
        result.Should().NotBeNull();
        result!.Id.Should().Be(diagramId);
        result.Title.Should().Be("Test Diagram");
        result.Content.Should().Be("graph TD; A-->B;");
        result.DiagramType.Should().Be("Flowchart");
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        result.UpdatedAt.Should().NotBeNull();
        result.UpdatedAt.Should().BeCloseTo(result.CreatedAt, TimeSpan.FromMilliseconds(100));
    }

    [Fact]
    public async Task GetDiagram_WithNonExistingDiagram_ReturnsNotFound()
    {
        // Arrange
        var nonExistingDiagramId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/diagrams/{nonExistingDiagramId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
