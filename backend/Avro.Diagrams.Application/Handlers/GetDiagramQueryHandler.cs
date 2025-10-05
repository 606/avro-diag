using Avro.Diagrams.Application.Queries;
using Avro.Diagrams.Domain.Interfaces;
using MediatR;

namespace Avro.Diagrams.Application.Handlers;

public class GetDiagramQueryHandler : IRequestHandler<GetDiagramQuery, DiagramResponse>
{
    private readonly IDiagramRepository _diagramRepository;

    public GetDiagramQueryHandler(IDiagramRepository diagramRepository)
    {
        _diagramRepository = diagramRepository;
    }

    public async Task<DiagramResponse> Handle(GetDiagramQuery request, CancellationToken cancellationToken)
    {
        var diagram = await _diagramRepository.GetByIdAsync(request.Id, cancellationToken);

        if (diagram == null)
        {
            throw new KeyNotFoundException($"Diagram with ID {request.Id} not found");
        }

        return new DiagramResponse(
            diagram.Id,
            diagram.Title,
            diagram.Content,
            diagram.DiagramType.ToString(),
            diagram.CreatedAt,
            diagram.UpdatedAt
        );
    }
}
