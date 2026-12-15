using Meetup.Application.Models.Attendee;
using Meetup.Application.Models.Event;

namespace Meetup.Application.Services.Abstractions;

public interface IEventApplicationService
{
    Task<EventModel?> CreateEventAsync(CreateEventModel info, CancellationToken ct);
    Task<EventModel?> GetEventByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<EventModel>> GetUpcomingEventsAsync(CancellationToken ct);
    Task<bool> CancelEventAsync(Guid organizerId, Guid eventId, CancellationToken ct);
    Task<bool> EditEventAsync(Guid organizerId, Guid eventId, CreateEventModel info, CancellationToken ct);
    Task<IEnumerable<EventModel>> GetOrganizerEventsAsync(Guid organizerId, CancellationToken ct);
    Task<IEnumerable<AttendeeModel>> GetEventParticipantsAsync(Guid eventId, CancellationToken ct);
    Task<IEnumerable<EventModel>> SearchEventsAsync(string? title, DateTime? from, DateTime? to, string? location, CancellationToken ct);
}
