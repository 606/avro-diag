using Avro.Diagrams.Application.Commands;
using Avro.Diagrams.Domain.Interfaces;
using MediatR;

namespace Avro.Diagrams.Application.Handlers;

public class DeleteDiagramCommandHandler : IRequestHandler<DeleteDiagramCommand, Unit>
{
    private readonly IDiagramRepository _diagramRepository;

    public DeleteDiagramCommandHandler(IDiagramRepository diagramRepository)
    {
        _diagramRepository = diagramRepository;
    }

    public async Task<Unit> Handle(DeleteDiagramCommand request, CancellationToken cancellationToken)
    {
        // Check if the diagram exists
        var existingDiagram = await _diagramRepository.GetByIdAsync(request.Id, cancellationToken);

        if (existingDiagram == null)
        {
            throw new KeyNotFoundException($"Diagram with ID {request.Id} not found");
        }

        await _diagramRepository.DeleteAsync(request.Id, cancellationToken);

        return Unit.Value;
    }
}
