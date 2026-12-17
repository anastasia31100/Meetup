using FluentValidation;
using Meetup.ValueObjects.Validators;
namespace Meetup.WebHost.Validators.Base;
public class UsernamePresentationValidator : AbstractValidator<string>
{
    public UsernamePresentationValidator()
    {
        RuleFor(x => x).NotNull().NotEmpty()
            .MinimumLength(UsernameValidator.MIN_LENGTH)
            .MaximumLength(UsernameValidator.MAX_LENGTH);
    }
}
