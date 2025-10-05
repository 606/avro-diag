using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Microsoft.EntityFrameworkCore;
using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Enums;

namespace MermaidWhiteboardEditor.Contract.Tests.Controllers.DiagramsController;

public class DeleteDiagramTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public DeleteDiagramTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task DeleteDiagram_WithExistingDiagram_ReturnsNoContent()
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
        var response = await _client.DeleteAsync($"/api/diagrams/{diagramId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify the diagram was actually deleted
        using (var scope = _factory.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<Avro.Diagrams.Infrastructure.Data.ApplicationDbContext>();
            var deletedDiagram = await dbContext.Diagrams.FindAsync(diagramId);
            deletedDiagram.Should().BeNull();
        }
    }

    [Fact]
    public async Task DeleteDiagram_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.DeleteAsync($"/api/diagrams/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteDiagram_WithInvalidGuid_ReturnsBadRequest()
    {
        // Arrange
        var invalidId = "not-a-guid";

        // Act
        var response = await _client.DeleteAsync($"/api/diagrams/{invalidId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteDiagram_WithEmptyId_ReturnsNotFound()
    {
        // Arrange
        var emptyId = Guid.Empty;

        // Act
        var response = await _client.DeleteAsync($"/api/diagrams/{emptyId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
