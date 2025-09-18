using FluentValidation;
using Order.Application.Commands.AddPaxToOrder;

namespace Order.Application.Common.Validators;

public class AddPaxToOrderCommandValidator : AbstractValidator<AddPaxToOrderCommand>
{
    public AddPaxToOrderCommandValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("Order ID is required");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("First name is required")
            .MaximumLength(100)
            .WithMessage("First name cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Last name is required")
            .MaximumLength(100)
            .WithMessage("Last name cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Email must be a valid email address")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters");

        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .WithMessage("Birth date is required")
            .Must(BeValidDate)
            .WithMessage("Birth date must be a valid date in YYYY-MM-DD format");
    }

    private static bool BeValidDate(string dateString)
    {
        return DateOnly.TryParse(dateString, out _);
    }
}
