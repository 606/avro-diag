using FluentAssertions;
using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Enums;

namespace Avro.Diagrams.Domain.Tests;

public class DiagramTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateDiagram()
    {
        // Arrange
        var title = "Test Diagram";
        var content = "graph TD; A-->B;";
        var diagramType = DiagramType.Flowchart;

        // Act
        var diagram = new Diagram(title, content, diagramType);

        // Assert
        diagram.Id.Should().NotBeEmpty();
        diagram.Title.Should().Be(title);
        diagram.Content.Should().Be(content);
        diagram.DiagramType.Should().Be(diagramType);
        diagram.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        diagram.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        diagram.Versions.Should().NotBeNull().And.BeEmpty();
        diagram.Comments.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void Constructor_WithEmptyTitle_ShouldThrowArgumentException()
    {
        // Arrange
        var content = "graph TD; A-->B;";
        var diagramType = DiagramType.Flowchart;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Diagram("", content, diagramType))
            .Message.Should().Contain("Title cannot be empty");
    }

    [Fact]
    public void Constructor_WithNullTitle_ShouldThrowArgumentException()
    {
        // Arrange
        var content = "graph TD; A-->B;";
        var diagramType = DiagramType.Flowchart;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Diagram(null!, content, diagramType))
            .Message.Should().Contain("Title cannot be empty");
    }

    [Fact]
    public void Constructor_WithTitleTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var title = new string('A', 201); // 201 characters
        var content = "graph TD; A-->B;";
        var diagramType = DiagramType.Flowchart;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Diagram(title, content, diagramType))
            .Message.Should().Contain("Title cannot exceed 200 characters");
    }

    [Fact]
    public void Constructor_WithNullContent_ShouldThrowArgumentNullException()
    {
        // Arrange
        var title = "Test Diagram";
        var diagramType = DiagramType.Flowchart;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Diagram(title, null!, diagramType));
    }

    [Fact]
    public void Constructor_WithContentTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var title = "Test Diagram";
        var content = new string('A', 100001); // 100,001 characters
        var diagramType = DiagramType.Flowchart;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Diagram(title, content, diagramType))
            .Message.Should().Contain("Content cannot exceed 100,000 characters");
    }

    [Fact]
    public void Update_WithValidParameters_ShouldUpdateDiagram()
    {
        // Arrange
        var diagram = new Diagram("Original Title", "graph TD; A-->B;", DiagramType.Flowchart);
        var originalUpdatedAt = diagram.UpdatedAt;

        // Act
        diagram.Update("Updated Title", "graph TD; A-->B; B-->C;");

        // Assert
        diagram.Title.Should().Be("Updated Title");
        diagram.Content.Should().Be("graph TD; A-->B; B-->C;");
        diagram.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public void UpdateTitle_WithValidTitle_ShouldUpdateTitle()
    {
        // Arrange
        var diagram = new Diagram("Original Title", "graph TD; A-->B;", DiagramType.Flowchart);
        var originalUpdatedAt = diagram.UpdatedAt;

        // Act
        diagram.UpdateTitle("New Title");

        // Assert
        diagram.Title.Should().Be("New Title");
        diagram.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public void UpdateContent_WithValidContent_ShouldUpdateContent()
    {
        // Arrange
        var diagram = new Diagram("Test Diagram", "graph TD; A-->B;", DiagramType.Flowchart);
        var originalUpdatedAt = diagram.UpdatedAt;

        // Act
        diagram.UpdateContent("graph TD; A-->B; B-->C;");

        // Assert
        diagram.Content.Should().Be("graph TD; A-->B; B-->C;");
        diagram.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public void CreateVersion_ShouldAddVersionToDiagram()
    {
        // Arrange
        var diagram = new Diagram("Test Diagram", "graph TD; A-->B;", DiagramType.Flowchart);

        // Act
        var version = diagram.CreateVersion("graph TD; A-->B; B-->C;", "Added connection");

        // Assert
        diagram.Versions.Should().HaveCount(1);
        diagram.Versions.First().Should().Be(version);
        version.DiagramId.Should().Be(diagram.Id);
        version.Content.Should().Be("graph TD; A-->B; B-->C;");
        version.Changes.Should().Be("Added connection");
    }

    [Fact]
    public void AddComment_ShouldAddCommentToDiagram()
    {
        // Arrange
        var diagram = new Diagram("Test Diagram", "graph TD; A-->B;", DiagramType.Flowchart);

        // Act
        var comment = diagram.AddComment("John Doe", "This looks good!");

        // Assert
        diagram.Comments.Should().HaveCount(1);
        diagram.Comments.First().Should().Be(comment);
        comment.DiagramId.Should().Be(diagram.Id);
        comment.Author.Should().Be("John Doe");
        comment.Content.Should().Be("This looks good!");
    }

    [Fact]
    public void Create_WithValidParameters_ShouldCreateDiagram()
    {
        // Arrange
        var title = "Test Diagram";
        var content = "graph TD; A-->B;";
        var diagramType = DiagramType.Sequence;

        // Act
        var diagram = Diagram.Create(title, content, diagramType);

        // Assert
        diagram.Title.Should().Be(title);
        diagram.Content.Should().Be(content);
        diagram.DiagramType.Should().Be(diagramType);
    }
}
