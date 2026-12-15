using Meetup.Application.Models.Organizer;

namespace Meetup.Application.Services.Abstractions;

public interface IOrganizerApplicationService
{
    Task<OrganizerModel?> CreateOrganizerAsync(CreateOrganizerModel info, CancellationToken ct);
    Task<OrganizerModel?> GetOrganizerByIdAsync(Guid id, CancellationToken ct);
}