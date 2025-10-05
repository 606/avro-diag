using FluentAssertions;
using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Domain.Tests;

public class VersionTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateVersion()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var content = "graph TD; A-->B; B-->C;";
        var changes = "Added connection";

        // Act
        var version = new Avro.Diagrams.Domain.Entities.Version(diagramId, content, changes);

        // Assert
        version.Id.Should().NotBeEmpty();
        version.DiagramId.Should().Be(diagramId);
        version.Content.Should().Be(content);
        version.Changes.Should().Be(changes);
        version.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        version.Diagram.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithNullChanges_ShouldCreateVersion()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var content = "graph TD; A-->B; B-->C;";

        // Act
        var version = new Avro.Diagrams.Domain.Entities.Version(diagramId, content, null);

        // Assert
        version.Id.Should().NotBeEmpty();
        version.DiagramId.Should().Be(diagramId);
        version.Content.Should().Be(content);
        version.Changes.Should().BeNull();
        version.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        version.Diagram.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithEmptyContent_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var changes = "Added connection";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Avro.Diagrams.Domain.Entities.Version(diagramId, "", changes))
            .Message.Should().Contain("Content cannot be empty");
    }

    [Fact]
    public void Constructor_WithNullContent_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var changes = "Added connection";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Avro.Diagrams.Domain.Entities.Version(diagramId, null!, changes))
            .Message.Should().Contain("Content cannot be empty");
    }

    [Fact]
    public void Constructor_WithWhitespaceContent_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var changes = "Added connection";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Avro.Diagrams.Domain.Entities.Version(diagramId, "   ", changes))
            .Message.Should().Contain("Content cannot be empty");
    }

    [Fact]
    public void Constructor_WithContentTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var content = new string('A', 100001); // 100,001 characters
        var changes = "Added connection";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Avro.Diagrams.Domain.Entities.Version(diagramId, content, changes))
            .Message.Should().Contain("Content cannot exceed 100,000 characters");
    }
}
