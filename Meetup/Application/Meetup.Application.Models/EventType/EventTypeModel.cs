using Meetup.Application.Models.Base;
namespace Meetup.Application.Models.EventType;
public record class EventTypeModel(Guid Id, string Name, string? Description) : IModel<Guid>;
