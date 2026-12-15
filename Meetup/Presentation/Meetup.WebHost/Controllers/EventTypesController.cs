using AutoMapper;
using Meetup.Application.Models.EventType;
using Meetup.Application.Services.Abstractions;
using Meetup.WebHost.Requests.EventType;
using Meetup.WebHost.Responses.EventType;
using Microsoft.AspNetCore.Mvc;

namespace Meetup.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EventTypesController(IEventTypeApplicationService eventTypeService, IMapper mapper) : ControllerBase
{
    // Создание нового типа мероприятия
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(EventTypeShortResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> Create(CreateEventTypeRequest request, CancellationToken ct)
    {
        // Превращаем Request в Application-модель
        var model = mapper.Map<CreateEventTypeModel>(request);

        // Вызываем сервис
        var createdType = await eventTypeService.CreateEventTypeAsync(model, ct);

        if (createdType is null)
            return BadRequest("Event type could not be created");

        // Превращаем модель в Response
        var response = mapper.Map<EventTypeShortResponse>(createdType);

        // Возвращаем 201 Created
        return Ok(response); // Для простоты возвращаем Ok, либо можно CreatedAtAction
    }

    // Получение списка всех типов (чтобы потом брать оттуда EventTypeId)
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<EventTypeShortResponse>))]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var types = await eventTypeService.GetAllEventTypesAsync(ct);
        return Ok(mapper.Map<IEnumerable<EventTypeShortResponse>>(types));
    }
}