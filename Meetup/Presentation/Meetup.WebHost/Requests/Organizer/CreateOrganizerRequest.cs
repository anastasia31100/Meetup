namespace Meetup.WebHost.Requests.Organizer;

public record class CreateOrganizerRequest(string Username, string EntityType, string? CompanyName);
