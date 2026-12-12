using FluentValidation;
using UI.Contracts;

namespace UI.Validators
{
    public class IdentityRegisterRequestValidator
        : AbstractValidator<IdentityRegisterRequest>
    {
        public IdentityRegisterRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Display name is required.")
                .MinimumLength(3)
                .MaximumLength(30)
                .WithMessage("Display name must contain between 3 and 30 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Enter a valid email address.");

            RuleFor(x => x.Login)
                .NotEmpty()
                .WithMessage("Login is required.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .Equal(x => x.Password)
                .WithMessage("Passwords do not match.");

            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage("City is required.");

            RuleFor(x => x.FavoriteGenre)
                .NotEmpty()
                .WithMessage("Favorite genre is required.");
        }
    }
}
