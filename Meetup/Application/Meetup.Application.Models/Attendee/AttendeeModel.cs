using Meetup.Application.Models.Base;
namespace Meetup.Application.Models.Attendee;

public record class AttendeeModel(Guid Id, string Username) : IModel<Guid>;
