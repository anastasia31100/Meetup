using Meetup.Application.Models.Base;
namespace Meetup.Application.Models.Organizer;

public record class OrganizerModel(Guid Id, string Username, string EntityType, string? CompanyName) : IModel<Guid>;
