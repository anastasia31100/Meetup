using Meetup.Application.Models.Base;
namespace Meetup.Application.Models.EventType;
public record class CreateEventTypeModel(string Name, string? Description) : ICreateModel;