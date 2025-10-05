using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Domain.Interfaces;

public interface IDiagramRepository
{
    Task<Diagram?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Diagram>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Diagram> AddAsync(Diagram diagram, CancellationToken cancellationToken = default);
    Task UpdateAsync(Diagram diagram, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
