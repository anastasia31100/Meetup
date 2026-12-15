namespace Meetup.WebHost.Responses.Event;

public record class EventDetailedResponse(Guid Id, string Title, string? Description, DateTime EventDate, string Location, int MaxAttendees, int CurrentAttendees, bool IsActive, Guid OrganizerId, Guid EventTypeId);
