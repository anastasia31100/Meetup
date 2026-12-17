using FluentValidation;
using Meetup.WebHost.Requests.Event;
using Meetup.WebHost.Validators.Base;
using Meetup.ValueObjects.Validators;

namespace Meetup.WebHost.Validators.Event;

public class EditEventValidator : AbstractValidator<EditEventRequest>
{
    public EditEventValidator()
    {
        RuleFor(x => x.Title)
            .NotNull()
            .NotEmpty()
            .MaximumLength(TitleValidator.MAX_LENGTH);

        RuleFor(x => x.Location)
            .NotNull()
            .NotEmpty()
            .MaximumLength(LocationValidator.MAX_LENGTH);

        RuleFor(x => x.EventDate)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow);

        RuleFor(x => x.MaxAttendees)
            .GreaterThan(0);
    }
}