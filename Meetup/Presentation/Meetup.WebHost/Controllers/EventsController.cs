using AutoMapper;
using Meetup.Application.Models.Event;
using Meetup.Application.Services.Abstractions;
using Meetup.WebHost.Requests.Event;
using Meetup.WebHost.Responses.Attendee;
using Meetup.WebHost.Responses.Event;
using Microsoft.AspNetCore.Mvc;
namespace Meetup.WebHost.Controllers;
[ApiController]
[Route("api/v1/[controller]")]
public class EventsController(IEventApplicationService eventService, IMapper mapper) : ControllerBase
{
    [HttpGet("upcoming")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EventShortResponse>))]
    public async Task<IActionResult> GetUpcoming(CancellationToken ct)
    {
        var events = await eventService.GetUpcomingEventsAsync(ct);
        return Ok(mapper.Map<IEnumerable<EventShortResponse>>(events));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(EventDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var ev = await eventService.GetEventByIdAsync(id, ct);
        if (ev is null) return NotFound($"Event with id:{id} not found");
        return Ok(mapper.Map<EventDetailedResponse>(ev));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(EventShortResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateEventRequest request, CancellationToken ct)
    {
        var model = mapper.Map<CreateEventModel>(request);
        var createdEvent = await eventService.CreateEventAsync(model, ct);

        if (createdEvent is null)
            return BadRequest("Event could not be created (organizer or event type not found)");

        var response = mapper.Map<EventShortResponse>(createdEvent);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPost("cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> CancelEvent(CancelEventRequest request, CancellationToken ct)
    {
        var success = await eventService.CancelEventAsync(request.OrganizerId, request.EventId, ct);
        return success ? Ok() : BadRequest("Failed to cancel event");
    }
    [HttpPut("{id:guid}/edit/{organizerId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> EditEvent(Guid id, Guid organizerId, EditEventRequest request, CancellationToken ct)
    {
        var model = mapper.Map<CreateEventModel>(request);

        var success = await eventService.EditEventAsync(organizerId, id, model, ct);

        if (!success)
            return BadRequest("Failed to edit event. Organizer or event not found.");

        return Ok("Event successfully updated");
    }
    [HttpGet("organizer/{organizerId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EventShortResponse>))]
    public async Task<IActionResult> GetOrganizerEvents(Guid organizerId, CancellationToken ct)
    {
        var events = await eventService.GetOrganizerEventsAsync(organizerId, ct);
        return Ok(mapper.Map<IEnumerable<EventShortResponse>>(events));
    }
    [HttpGet("{eventId:guid}/participants")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AttendeeShortResponse>))]
    public async Task<IActionResult> GetParticipants(Guid eventId, CancellationToken ct)
    {
        var participants = await eventService.GetEventParticipantsAsync(eventId, ct);
        return Ok(mapper.Map<IEnumerable<AttendeeShortResponse>>(participants));
    }
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EventShortResponse>))]
    public async Task<IActionResult> Search(
    [FromQuery] string? title,
    [FromQuery] DateTime? from,
    [FromQuery] DateTime? to,
    [FromQuery] string? location,
    CancellationToken ct)
    {
        var events = await eventService.SearchEventsAsync(title, from, to, location, ct);
        return Ok(mapper.Map<IEnumerable<EventShortResponse>>(events));
    }
}
