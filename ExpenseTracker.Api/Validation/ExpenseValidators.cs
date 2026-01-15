using ExpenseTracker.Api.Dtos;
using ExpenseTracker.Domain.Entities;
using FluentValidation;

namespace ExpenseTracker.Api.Validation;

public class ExpenseCreateDtoValidator : AbstractValidator<ExpenseCreateDto>
{
    public ExpenseCreateDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.Currency)
            .NotEmpty()
            .WithMessage("Currency is required.")
            .Length(3, 6)
            .WithMessage("Currency must be 3–6 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(256)
            .WithMessage("Description must be at most 256 characters.");

        RuleFor(x => x.Category)
            .Must(v => Enum.IsDefined(typeof(ExpenseCategory), v))
            .WithMessage("Invalid category value.");

        // Optional: Date sanity check (comment out if you don't care)
        // RuleFor(x => x.Date)
        //     .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
        //     .WithMessage("Date looks invalid (too far in the future).");
    }
}

public class ExpenseUpdateDtoValidator : AbstractValidator<ExpenseUpdateDto>
{
    public ExpenseUpdateDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.Currency)
            .NotEmpty()
            .WithMessage("Currency is required.")
            .Length(3, 6)
            .WithMessage("Currency must be 3–6 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(256)
            .WithMessage("Description must be at most 256 characters.");

        RuleFor(x => x.Category)
            .Must(v => Enum.IsDefined(typeof(ExpenseCategory), v))
            .WithMessage("Invalid category value.");

        // Optional: Date sanity check
        // RuleFor(x => x.Date)
        //     .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
        //     .WithMessage("Date looks invalid (too far in the future).");
    }
}

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email format is invalid.")
            .MaximumLength(256)
            .WithMessage("Email must be at most 256 characters.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(6)
            .WithMessage("Password must be at least 6 characters.")
            .MaximumLength(128)
            .WithMessage("Password must be at most 128 characters.");
    }
}

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email format is invalid.")
            .MaximumLength(256)
            .WithMessage("Email must be at most 256 characters.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}
