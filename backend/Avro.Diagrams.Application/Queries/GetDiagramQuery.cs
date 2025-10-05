using MediatR;

namespace Avro.Diagrams.Application.Queries;

public record GetDiagramQuery : IRequest<DiagramResponse>
{
    public Guid Id { get; init; }
}

public record DiagramResponse(
    Guid Id,
    string Title,
    string Content,
    string DiagramType,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
