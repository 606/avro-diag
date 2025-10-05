using FluentValidation;
using MediatR;

namespace Avro.Diagrams.Application.Commands;

public record DeleteDiagramCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
}

public class DeleteDiagramCommandValidator : AbstractValidator<DeleteDiagramCommand>
{
    public DeleteDiagramCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Diagram ID is required");
    }
}
