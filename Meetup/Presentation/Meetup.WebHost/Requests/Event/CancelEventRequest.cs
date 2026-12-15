namespace Meetup.WebHost.Requests.Event;

public record class CancelEventRequest(Guid OrganizerId, Guid EventId);
