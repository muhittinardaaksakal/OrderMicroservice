using FluentValidation;
using Order.Application.Commands.CreateOrder;

namespace Order.Application.Common.Validators;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.TourProductId)
            .NotEmpty()
            .WithMessage("Tour product ID is required");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Notes cannot exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
