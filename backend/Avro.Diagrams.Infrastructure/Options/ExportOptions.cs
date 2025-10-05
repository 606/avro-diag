namespace Avro.Diagrams.Infrastructure.Options;

public class ExportOptions
{
    public const string SectionName = "Export";

    public string[] SupportedFormats { get; set; } = new[] { "svg", "png", "pdf", "markdown" };
    public int MaxExportSize { get; set; } = 10 * 1024 * 1024; // 10MB
    public int ExportTimeoutSeconds { get; set; } = 60;
    public string DefaultFormat { get; set; } = "svg";
    public int PngResolution { get; set; } = 300; // DPI
    public string TempDirectory { get; set; } = "temp/exports";
}
