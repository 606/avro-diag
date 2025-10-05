using Avro.Diagrams.Application.Commands;
using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Interfaces;
using MediatR;

namespace Avro.Diagrams.Application.Handlers;

public class UpdateDiagramCommandHandler : IRequestHandler<UpdateDiagramCommand, Unit>
{
    private readonly IDiagramRepository _diagramRepository;

    public UpdateDiagramCommandHandler(IDiagramRepository diagramRepository)
    {
        _diagramRepository = diagramRepository;
    }

    public async Task<Unit> Handle(UpdateDiagramCommand request, CancellationToken cancellationToken)
    {
        // Validate the request first
        var diagram = Diagram.Create(request.Title, request.Content, request.DiagramType);

        // Then check if the diagram exists
        var existingDiagram = await _diagramRepository.GetByIdAsync(request.Id, cancellationToken);

        if (existingDiagram == null)
        {
            throw new KeyNotFoundException($"Diagram with ID {request.Id} not found");
        }

        existingDiagram.Update(request.Title, request.Content);

        await _diagramRepository.UpdateAsync(existingDiagram, cancellationToken);

        return Unit.Value;
    }
}
