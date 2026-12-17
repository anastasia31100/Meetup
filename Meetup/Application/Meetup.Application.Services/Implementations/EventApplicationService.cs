using AutoMapper;
using Meetup.Application.Models.Attendee;
using Meetup.Application.Models.Event;
using Meetup.Application.Services.Abstractions;
using Meetup.Domain.Repositories.Abstractions;
using Meetup.ValueObjects;

namespace Meetup.Application.Services.Implementations;

public class EventApplicationService(
    IEventRepository eventRepository,
    IOrganizerRepository organizerRepository,
    IEventTypeRepository eventTypeRepository,
    IRegistrationRepository registrationRepository, 
    IMapper mapper) : IEventApplicationService
{
    public async Task<EventModel?> CreateEventAsync(CreateEventModel info, CancellationToken ct)
    {
        var organizer = await organizerRepository.GetByIdAsync(info.OrganizerId, ct);
        if (organizer is null) return null;

        var eventType = await eventTypeRepository.GetByIdAsync(info.EventTypeId, ct);
        if (eventType is null) return null;

        var newEvent = organizer.CreateEvent(
             new Title(info.Title),
             new EventDescription(info.Description),
             info.EventDate,
             new Location(info.Location),
             info.MaxAttendees,
             eventType);

        await eventRepository.AddAsync(newEvent, ct);

        return mapper.Map<EventModel>(newEvent);
    }

    public async Task<EventModel?> GetEventByIdAsync(Guid id, CancellationToken ct)
    {
        var ev = await eventRepository.GetByIdAsync(id, ct);
        return ev is null ? null : mapper.Map<EventModel>(ev);
    }

    public async Task<IEnumerable<EventModel>> GetUpcomingEventsAsync(CancellationToken ct)
        => (await eventRepository.GetUpcomingEventsAsync(ct)).Select(mapper.Map<EventModel>);

    public async Task<bool> CancelEventAsync(Guid organizerId, Guid eventId, CancellationToken ct)
    {
        var organizer = await organizerRepository.GetByIdAsync(organizerId, ct);
        if (organizer is null) return false;

        var ev = await eventRepository.GetByIdAsync(eventId, ct);
        if (ev is null) return false;

        organizer.CancelEvent(ev); // Если нет прав, выбросит AnotherOrganizerCancelEventException
        return await eventRepository.UpdateAsync(ev, ct);
    }
    public async Task<bool> EditEventAsync(Guid organizerId, Guid eventId, CreateEventModel info, CancellationToken ct)
    {
        var organizer = await organizerRepository.GetByIdAsync(organizerId, ct);
        var ev = await eventRepository.GetByIdAsync(eventId, ct);
        if (organizer is null || ev is null) return false;

        // Вызываем доменный метод. Если правит не тот организатор, вылетит Exception
        organizer.EditEvent(
            ev,
            new Title(info.Title),
            new EventDescription(info.Description),
            info.EventDate,
            new Location(info.Location),
            info.MaxAttendees);

        return await eventRepository.UpdateAsync(ev, ct);
    }
    public async Task<IEnumerable<EventModel>> GetOrganizerEventsAsync(Guid organizerId, CancellationToken ct)
    => (await eventRepository.GetEventsByOrganizerAsync(organizerId, ct)).Select(mapper.Map<EventModel>);
    public async Task<IEnumerable<AttendeeModel>> GetEventParticipantsAsync(Guid eventId, CancellationToken ct)
    {
        var registrations = await registrationRepository.GetRegistrationsByEventAsync(eventId, ct);
        return registrations.Select(r => mapper.Map<AttendeeModel>(r.Attendee));
    }
    public async Task<IEnumerable<EventModel>> SearchEventsAsync(string? title, DateTime? from, DateTime? to, string? location, CancellationToken ct)
    {
        var events = await eventRepository.SearchEventsAsync(title, from, to, location, ct);
        return events.Select(mapper.Map<EventModel>);
    }
}