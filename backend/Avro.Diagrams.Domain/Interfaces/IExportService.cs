using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Enums;

namespace Avro.Diagrams.Domain.Interfaces;

public interface IExportService
{
    Task<byte[]> ExportAsync(Diagram diagram, ExportFormat format, CancellationToken cancellationToken = default);
    Task<string> GetContentType(ExportFormat format);
    Task<string> GetFileExtension(ExportFormat format);
}
