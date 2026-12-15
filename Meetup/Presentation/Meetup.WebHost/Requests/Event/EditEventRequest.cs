namespace Meetup.WebHost.Requests.Event;

public record class EditEventRequest(
    string Title,
    string? Description,
    DateTime EventDate,
    string Location,
    int MaxAttendees);