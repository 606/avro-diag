using Avro.Diagrams.Application.Commands;
using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Interfaces;
using MediatR;

namespace Avro.Diagrams.Application.Handlers;

public class CreateDiagramCommandHandler : IRequestHandler<CreateDiagramCommand, Diagram>
{
    private readonly IDiagramRepository _diagramRepository;

    public CreateDiagramCommandHandler(IDiagramRepository diagramRepository)
    {
        _diagramRepository = diagramRepository;
    }

    public async Task<Diagram> Handle(CreateDiagramCommand request, CancellationToken cancellationToken)
    {
        var diagram = Diagram.Create(request.Title, request.Content, request.DiagramType);

        return await _diagramRepository.AddAsync(diagram, cancellationToken);
    }
}
