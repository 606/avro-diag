namespace Avro.Diagrams.Infrastructure.Options;

public class DiagramOptions
{
    public const string SectionName = "Diagram";

    public int MaxNodesPerDiagram { get; set; } = 500;
    public int MaxTitleLength { get; set; } = 200;
    public int MaxContentLength { get; set; } = 1048576; // 1MB
    public string[] SupportedDiagramTypes { get; set; } = new[]
    {
        "flowchart", "sequence", "class", "state", "er", "gantt", "pie", "journey", "gitgraph", "mindmap", "timeline", "architecture"
    };
    public int AutoSaveIntervalSeconds { get; set; } = 30;
    public int MaxVersionsPerDiagram { get; set; } = 100;
}
