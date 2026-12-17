using FluentValidation;
using Meetup.WebHost.Requests.Attendee;
using Meetup.WebHost.Validators.Base;

namespace Meetup.WebHost.Validators.Attendee;

public class CreateAttendeeValidator : AbstractValidator<CreateAttendeeRequest>
{
    public CreateAttendeeValidator()
    {
        // Проверяем, что ID не пустой (не нули)
        RuleFor(x => x.Id)
            .SetValidator(new GuidPresentationValidator());

        // Проверяем никнейм (от 3 до 50 символов, как в твоем домене)
        RuleFor(x => x.Username)
            .SetValidator(new UsernamePresentationValidator());
    }
}