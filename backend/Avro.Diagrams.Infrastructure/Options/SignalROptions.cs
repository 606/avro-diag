namespace Avro.Diagrams.Infrastructure.Options;

public class SignalROptions
{
    public const string SectionName = "SignalR";

    public int KeepAliveInterval { get; set; } = 15; // seconds
    public int ClientTimeoutInterval { get; set; } = 30; // seconds
    public int HandshakeTimeout { get; set; } = 15; // seconds
    public long MaximumReceiveMessageSize { get; set; } = 32 * 1024; // 32KB
    public bool EnableDetailedErrors { get; set; } = false;
    public string[] AllowedTransports { get; set; } = new[] { "WebSockets", "ServerSentEvents", "LongPolling" };
}
