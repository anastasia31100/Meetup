using Meetup.Application.Models.Attendee;
using Meetup.Application.Models.Event;
namespace Meetup.Application.Services.Abstractions;

public interface IAttendeeApplicationService
{
    Task<AttendeeModel?> CreateAttendeeAsync(CreateAttendeeModel info, CancellationToken ct);
    Task<AttendeeModel?> GetAttendeeByIdAsync(Guid id, CancellationToken ct);
    Task<bool> RegisterForEventAsync(Guid attendeeId, Guid eventId, CancellationToken ct);
    Task<bool> CancelRegistrationAsync(Guid attendeeId, Guid eventId, CancellationToken ct);
    Task<IEnumerable<EventModel>> GetAttendeePlansAsync(Guid attendeeId, CancellationToken ct);
    Task<IEnumerable<EventModel>> GetAttendeeHistoryAsync(Guid attendeeId, CancellationToken ct);
}
