using AutoMapper;
using Meetup.Application.Models.EventType;
using Meetup.Application.Services.Abstractions;
using Meetup.Domain;
using Meetup.Domain.Repositories.Abstractions;
using Meetup.ValueObjects;

namespace Meetup.Application.Services.Implementations;

public class EventTypeApplicationService(IEventTypeRepository repo, IMapper mapper) : IEventTypeApplicationService
{
    public async Task<EventTypeModel?> CreateEventTypeAsync(CreateEventTypeModel info, CancellationToken ct)
    {
        var eventType = new EventType(
            new EventTypeName(info.Name),
            info.Description != null ? new EventDescription(info.Description) : null);

        var created = await repo.AddAsync(eventType, ct);
        return mapper.Map<EventTypeModel>(created);
    }

    public async Task<IEnumerable<EventTypeModel>> GetAllEventTypesAsync(CancellationToken ct)
        => (await repo.GetAllAsync(ct)).Select(mapper.Map<EventTypeModel>);
}