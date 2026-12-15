using Meetup.Application.Models.EventType;
namespace Meetup.Application.Services.Abstractions;

public interface IEventTypeApplicationService
{
    Task<EventTypeModel?> CreateEventTypeAsync(CreateEventTypeModel info, CancellationToken ct);
    Task<IEnumerable<EventTypeModel>> GetAllEventTypesAsync(CancellationToken ct);
}