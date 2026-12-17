using Meetup.Application.Models.Base;

namespace Meetup.Application.Models.Organizer;

public record class CreateOrganizerModel(string Username, string EntityType, string? CompanyName) : ICreateModel;
