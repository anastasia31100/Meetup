using AutoMapper;
using Meetup.Application.Models.Organizer;
using Meetup.Application.Services.Abstractions;
using Meetup.WebHost.Requests.Organizer;
using Meetup.WebHost.Responses.Organizer;
using Microsoft.AspNetCore.Mvc;

namespace Meetup.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrganizersController(IOrganizerApplicationService organizerService, IMapper mapper) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(OrganizerShortResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateOrganizerRequest request, CancellationToken ct)
    {
        var model = mapper.Map<CreateOrganizerModel>(request);
        var createdOrg = await organizerService.CreateOrganizerAsync(model, ct);

        if (createdOrg is null) return BadRequest("Organizer could not be created");

        var response = mapper.Map<OrganizerShortResponse>(createdOrg);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrganizerShortResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var org = await organizerService.GetOrganizerByIdAsync(id, ct);
        if (org is null) return NotFound($"Organizer with id:{id} not found");

        return Ok(mapper.Map<OrganizerShortResponse>(org));
    }
}