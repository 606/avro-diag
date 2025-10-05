namespace Avro.Diagrams.Infrastructure.Options;

public class RedisOptions
{
    public const string SectionName = "Redis";

    public string ConnectionString { get; set; } = "localhost:6379";
    public int DefaultDatabase { get; set; } = 0;
    public string KeyPrefix { get; set; } = "avro_diagrams";
    public TimeSpan SessionTimeout { get; set; } = TimeSpan.FromHours(24);
    public TimeSpan CacheTimeout { get; set; } = TimeSpan.FromMinutes(30);
    public bool EnableCompression { get; set; } = true;
}
