namespace Avro.Diagrams.Domain.Entities;

public class Comment
{
    public Guid Id { get; private set; }
    public Guid DiagramId { get; private set; }
    public string Author { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    // Navigation property
    public Diagram Diagram { get; private set; } = null!;

    private Comment() { } // EF Core constructor

    public Comment(Guid diagramId, string author, string content)
    {
        Id = Guid.NewGuid();
        DiagramId = diagramId;
        Author = ValidateAuthor(author);
        Content = ValidateContent(content);
        CreatedAt = DateTime.UtcNow;
    }

    private static string ValidateAuthor(string author)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty", nameof(author));

        if (author.Length > 100)
            throw new ArgumentException("Author cannot exceed 100 characters", nameof(author));

        return author.Trim();
    }

    private static string ValidateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        if (content.Length > 2000)
            throw new ArgumentException("Content cannot exceed 2000 characters", nameof(content));

        return content.Trim();
    }
}
