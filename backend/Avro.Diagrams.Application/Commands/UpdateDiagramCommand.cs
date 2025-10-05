using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Domain.Enums;
using FluentValidation;
using MediatR;

namespace Avro.Diagrams.Application.Commands;

public record UpdateDiagramCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public DiagramType DiagramType { get; init; }
}

public class UpdateDiagramCommandValidator : AbstractValidator<UpdateDiagramCommand>
{
    public UpdateDiagramCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Diagram ID is required");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Content)
            .NotNull().WithMessage("Content is required")
            .MaximumLength(100000).WithMessage("Content cannot exceed 100,000 characters");

        RuleFor(x => x.DiagramType)
            .IsInEnum().WithMessage("Invalid diagram type");
    }
}
