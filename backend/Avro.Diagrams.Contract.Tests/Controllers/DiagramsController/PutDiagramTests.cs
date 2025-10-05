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

public class PutDiagramTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public PutDiagramTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task PutDiagram_WithValidRequest_ReturnsNoContent()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var updateRequest = new
        {
            Title = "Updated Diagram",
            Content = "graph TD; A-->B; B-->C;",
            DiagramType = "flowchart"
        };

        // Create the diagram directly in the database with the specific ID
        using (var scope = _factory.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<Avro.Diagrams.Infrastructure.Data.ApplicationDbContext>();
            var diagram = new Avro.Diagrams.Domain.Entities.Diagram("Original Diagram", "graph TD; A-->B;", DiagramType.Flowchart);
            // Use reflection to set the private Id property
            var idField = diagram.GetType().GetField("<Id>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            idField?.SetValue(diagram, diagramId);
            dbContext.Diagrams.Add(diagram);
            await dbContext.SaveChangesAsync();
        }

        // Act - Update the diagram
        var response = await _client.PutAsJsonAsync($"/api/diagrams/{diagramId}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task PutDiagram_WithEmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Title = "",
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/diagrams/{diagramId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutDiagram_WithEmptyContent_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Title = "Test Diagram",
            Content = "",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/diagrams/{diagramId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutDiagram_WithInvalidDiagramType_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Title = "Test Diagram",
            Content = "graph TD; A-->B;",
            DiagramType = "invalid-type"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/diagrams/{diagramId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutDiagram_WithLongTitle_ReturnsBadRequest()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Title = new string('A', 201), // Exceeds max length
            Content = "graph TD; A-->B;",
            DiagramType = "flowchart"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/diagrams/{diagramId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PutDiagram_WithComplexMermaidContent_ReturnsNoContent()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var request = new
        {
            Title = "Complex Diagram",
            Content = @"graph TB
                A[Start] --> B{Decision Point}
                B -->|Yes| C[Process 1]
                B -->|No| D[Process 2]
                C --> E[End]
                D --> E[End]
                E --> F[Final Step]",
            DiagramType = "flowchart"
        };

        // Create the diagram directly in the database with the specific ID
        using (var scope = _factory.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<Avro.Diagrams.Infrastructure.Data.ApplicationDbContext>();
            var diagram = new Avro.Diagrams.Domain.Entities.Diagram("Original Complex Diagram", "graph TD; A-->B;", DiagramType.Flowchart);
            // Use reflection to set the private Id property
            var idField = diagram.GetType().GetField("<Id>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            idField?.SetValue(diagram, diagramId);
            dbContext.Diagrams.Add(diagram);
            await dbContext.SaveChangesAsync();
        }

        // Act
        var response = await _client.PutAsJsonAsync($"/api/diagrams/{diagramId}", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
}
