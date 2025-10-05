namespace Avro.Diagrams.Domain.Entities;

public class Version
{
    public Guid Id { get; private set; }
    public Guid DiagramId { get; private set; }
    public string Content { get; private set; } = null!;
    public string? Changes { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Navigation property
    public Diagram Diagram { get; private set; } = null!;

    private Version() { } // EF Core constructor

    public Version(Guid diagramId, string content, string? changes = null)
    {
        Id = Guid.NewGuid();
        DiagramId = diagramId;
        Content = ValidateContent(content);
        Changes = changes?.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    private static string ValidateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        if (content.Length > 100000) // ~100KB limit
            throw new ArgumentException("Content cannot exceed 100,000 characters", nameof(content));

        return content;
    }
}
