using AutoMapper;
using Meetup.Application.Models.Attendee;
using Meetup.Application.Services.Abstractions;
using Meetup.WebHost.Requests.Attendee;
using Meetup.WebHost.Responses.Attendee;
using Meetup.WebHost.Responses.Event;
using Microsoft.AspNetCore.Mvc;

namespace Meetup.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AttendeesController(IAttendeeApplicationService attendeeService, IMapper mapper) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(AttendeeShortResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateAttendeeRequest request, CancellationToken ct)
    {
        var model = mapper.Map<CreateAttendeeModel>(request);
        var created = await attendeeService.CreateAttendeeAsync(model, ct);

        if (created is null) return BadRequest("Attendee could not be created");

        var response = mapper.Map<AttendeeShortResponse>(created);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AttendeeShortResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var attendee = await attendeeService.GetAttendeeByIdAsync(id, ct);
        if (attendee is null) return NotFound($"Attendee with id:{id} not found");

        return Ok(mapper.Map<AttendeeShortResponse>(attendee));
    }

    [HttpPost("{id:guid}/register/{eventId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> RegisterForEvent(Guid id, Guid eventId, CancellationToken ct)
    {
        var success = await attendeeService.RegisterForEventAsync(id, eventId, ct);
        return success ? Ok("Successfully registered") : BadRequest("Failed to register (event full, already registered or not found)");
    }
    [HttpDelete("{id:guid}/cancel-registration/{eventId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> CancelRegistration(Guid id, Guid eventId, CancellationToken ct)
    {
        var success = await attendeeService.CancelRegistrationAsync(id, eventId, ct);
        if (!success) return BadRequest("Registration not found or attendee/event does not exist");

        return Ok("Registration successfully cancelled");
    }
    [HttpGet("{id:guid}/plans")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EventShortResponse>))]
    public async Task<IActionResult> GetPlans(Guid id, CancellationToken ct)
    {
        var plans = await attendeeService.GetAttendeePlansAsync(id, ct);
        return Ok(mapper.Map<IEnumerable<EventShortResponse>>(plans));
    }

    [HttpGet("{id:guid}/history")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EventShortResponse>))]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken ct)
    {
        var history = await attendeeService.GetAttendeeHistoryAsync(id, ct);
        return Ok(mapper.Map<IEnumerable<EventShortResponse>>(history));
    }
}