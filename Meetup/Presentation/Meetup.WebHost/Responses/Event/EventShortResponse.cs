namespace Meetup.WebHost.Responses.Event;

public record class EventShortResponse(Guid Id, string Title, DateTime EventDate);
