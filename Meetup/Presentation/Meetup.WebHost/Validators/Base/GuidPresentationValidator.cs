using FluentValidation;

namespace Meetup.WebHost.Validators.Base;

public class GuidPresentationValidator : AbstractValidator<Guid>
{
    public GuidPresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty(); // Проверяет, что Guid не равен 00000000-0000-0000-0000-000000000000
    }
}