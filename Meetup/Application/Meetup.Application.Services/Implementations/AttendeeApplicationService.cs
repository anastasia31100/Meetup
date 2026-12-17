using AutoMapper;
using Meetup.Application.Models.Attendee;
using Meetup.Application.Models.Event;
using Meetup.Application.Services.Abstractions;
using Meetup.Domain;
using Meetup.Domain.Repositories.Abstractions;
using Meetup.ValueObjects;

namespace Meetup.Application.Services.Implementations;

public class AttendeeApplicationService(
    IAttendeeRepository attendeeRepository,
    IEventRepository eventRepository,// Добавили репозиторий событий для регистрации
     IRegistrationRepository registrationRepository, 
    IMapper mapper) : IAttendeeApplicationService
{
    public async Task<AttendeeModel?> CreateAttendeeAsync(CreateAttendeeModel info, CancellationToken ct)
    {
        Attendee attendee = new(info.Id, new Username(info.Username));
        var created = await attendeeRepository.AddAsync(attendee, ct);
        return mapper.Map<AttendeeModel>(created);
    }

    public async Task<AttendeeModel?> GetAttendeeByIdAsync(Guid id, CancellationToken ct)
    {
        var attendee = await attendeeRepository.GetByIdAsync(id, ct);
        return attendee is null ? null : mapper.Map<AttendeeModel>(attendee);
    }

    public async Task<bool> RegisterForEventAsync(Guid attendeeId, Guid eventId, CancellationToken ct)
    {
        var attendee = await attendeeRepository.GetByIdAsync(attendeeId, ct);
        if (attendee is null) return false;

        var ev = await eventRepository.GetByIdAsync(eventId, ct);
        if (ev is null) return false;

        // Доменный метод создает регистрацию и обновляет счетчик мест в событии
        var registration = attendee.RegisterForEvent(ev);

        // Явно говорим EF Core: "Это НОВАЯ регистрация, сделай INSERT"
        // Заодно EF Core сохранит и обновленный CurrentAttendees в событии (ev)
        await registrationRepository.AddAsync(registration, ct);

        return true;
    }
    public async Task<bool> CancelRegistrationAsync(Guid attendeeId, Guid eventId, CancellationToken ct)
    {
        var attendee = await attendeeRepository.GetByIdAsync(attendeeId, ct);
        var ev = await eventRepository.GetByIdAsync(eventId, ct);
        if (attendee is null || ev is null) return false;

        attendee.CancelRegistration(ev); // Если ошибка, выбросит Exception, его поймает Middleware
        return await attendeeRepository.UpdateAsync(attendee, ct);
    }
    public async Task<IEnumerable<EventModel>> GetAttendeePlansAsync(Guid attendeeId, CancellationToken ct)
    {
        var regs = await attendeeRepository.GetAttendeeActiveRegistrationsAsync(attendeeId, ct);
        return regs.Select(r => mapper.Map<EventModel>(r.Event));
    }

    public async Task<IEnumerable<EventModel>> GetAttendeeHistoryAsync(Guid attendeeId, CancellationToken ct)
    {
        var regs = await attendeeRepository.GetAttendeeHistoryAsync(attendeeId, ct);
        return regs.Select(r => mapper.Map<EventModel>(r.Event));
    }
}