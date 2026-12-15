using Meetup.Application.Models.Base;
namespace Meetup.Application.Models.Attendee;

public record class CreateAttendeeModel(Guid Id, string Username) : ICreateModel;

