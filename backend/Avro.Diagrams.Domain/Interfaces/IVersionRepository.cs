using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Domain.Interfaces;

public interface IVersionRepository
{
    Task<Avro.Diagrams.Domain.Entities.Version?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Avro.Diagrams.Domain.Entities.Version>> GetByDiagramIdAsync(Guid diagramId, CancellationToken cancellationToken = default);
    Task<Avro.Diagrams.Domain.Entities.Version> AddAsync(Avro.Diagrams.Domain.Entities.Version version, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
