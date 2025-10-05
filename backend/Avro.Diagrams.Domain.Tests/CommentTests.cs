using FluentAssertions;
using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Domain.Tests;

public class CommentTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateComment()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var author = "John Doe";
        var content = "This looks good!";

        // Act
        var comment = new Comment(diagramId, author, content);

        // Assert
        comment.Id.Should().NotBeEmpty();
        comment.DiagramId.Should().Be(diagramId);
        comment.Author.Should().Be(author);
        comment.Content.Should().Be(content);
        comment.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        comment.Diagram.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithEmptyAuthor_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var content = "This looks good!";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Comment(diagramId, "", content))
            .Message.Should().Contain("Author cannot be empty");
    }

    [Fact]
    public void Constructor_WithNullAuthor_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var content = "This looks good!";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Comment(diagramId, null!, content))
            .Message.Should().Contain("Author cannot be empty");
    }

    [Fact]
    public void Constructor_WithAuthorTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var author = new string('A', 101); // 101 characters
        var content = "This looks good!";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Comment(diagramId, author, content))
            .Message.Should().Contain("Author cannot exceed 100 characters");
    }

    [Fact]
    public void Constructor_WithEmptyContent_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var author = "John Doe";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Comment(diagramId, author, ""))
            .Message.Should().Contain("Content cannot be empty");
    }

    [Fact]
    public void Constructor_WithNullContent_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var author = "John Doe";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Comment(diagramId, author, null!))
            .Message.Should().Contain("Content cannot be empty");
    }

    [Fact]
    public void Constructor_WithContentTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var diagramId = Guid.NewGuid();
        var author = "John Doe";
        var content = new string('A', 2001); // 2001 characters

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Comment(diagramId, author, content))
            .Message.Should().Contain("Content cannot exceed 2000 characters");
    }
}
