using Avro.Diagrams.Domain.Enums;

namespace Avro.Diagrams.Domain.Entities;

public class Diagram
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public DiagramType DiagramType { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation properties
    public ICollection<Version> Versions { get; private set; } = new List<Version>();
    public ICollection<Comment> Comments { get; private set; } = new List<Comment>();

    private Diagram() { } // EF Core constructor

    public Diagram(string title, string content, DiagramType diagramType)
    {
        Id = Guid.NewGuid();
        Title = ValidateTitle(title);
        Content = ValidateContent(content);
        DiagramType = diagramType;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void Update(string title, string content)
    {
        Title = ValidateTitle(title);
        Content = ValidateContent(content);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateContent(string content)
    {
        Content = ValidateContent(content);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTitle(string title)
    {
        Title = ValidateTitle(title);
        UpdatedAt = DateTime.UtcNow;
    }

    public Version CreateVersion(string content, string? changes = null)
    {
        var version = new Version(Id, content, changes);
        Versions.Add(version);
        return version;
    }

    public Comment AddComment(string author, string content)
    {
        var comment = new Comment(Id, author, content);
        Comments.Add(comment);
        return comment;
    }

    private static string ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        if (title.Length > 200)
            throw new ArgumentException("Title cannot exceed 200 characters", nameof(title));

        return title.Trim();
    }

    private static string ValidateContent(string content)
    {
        if (content == null)
            throw new ArgumentNullException(nameof(content));

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        if (content.Length > 100000) // ~100KB limit
            throw new ArgumentException("Content cannot exceed 100,000 characters", nameof(content));

        return content;
    }

    // Factory method for EF Core
    public static Diagram Create(string title, string content, DiagramType diagramType)
    {
        return new Diagram(title, content, diagramType);
    }
}
