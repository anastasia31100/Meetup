using FluentValidation;
using Meetup.WebHost.Requests.Event;
using Meetup.WebHost.Validators.Base;

namespace Meetup.WebHost.Validators.Event;

public class CancelEventValidator : AbstractValidator<CancelEventRequest>
{
    public CancelEventValidator()
    {
        RuleFor(x => x.OrganizerId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(x => x.EventId)
            .SetValidator(new GuidPresentationValidator());
    }
}