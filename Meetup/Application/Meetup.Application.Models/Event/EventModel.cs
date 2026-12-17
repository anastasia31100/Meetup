using Meetup.Application.Models.Base;
namespace Meetup.Application.Models.Event;

public record class EventModel(
Guid Id,
string Title,
string? Description,
DateTime EventDate,
string Location,
int MaxAttendees,
int CurrentAttendees,
bool IsActive,
bool IsCancelled,
Guid OrganizerId,
Guid EventTypeId) : IModel<Guid>;
