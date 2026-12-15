namespace Meetup.WebHost.Requests.Event;

public record class CreateEventRequest(string Title, string? Description, DateTime EventDate, string Location, int MaxAttendees, Guid OrganizerId, Guid EventTypeId);