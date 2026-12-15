using Meetup.Application.Models.Base;
namespace Meetup.Application.Models.Event;

public record class CreateEventModel(
    string Title,
    string? Description,
    DateTime EventDate,
    string Location,
    int MaxAttendees,
    Guid OrganizerId,
    Guid EventTypeId) : ICreateModel;
