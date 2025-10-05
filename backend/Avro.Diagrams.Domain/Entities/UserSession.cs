namespace Avro.Diagrams.Domain.Entities;

public class UserSession
{
    public Guid Id { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime LastActivity { get; set; }
    public string? UserAgent { get; set; }
}
