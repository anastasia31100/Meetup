using AutoMapper;
using Meetup.Application.Models.Organizer;
using Meetup.Application.Services.Abstractions;
using Meetup.Domain;
using Meetup.Domain.Repositories.Abstractions;
using Meetup.ValueObjects;

namespace Meetup.Application.Services.Implementations;

public class OrganizerApplicationService(IOrganizerRepository repository, IMapper mapper) : IOrganizerApplicationService
{
    public async Task<OrganizerModel?> CreateOrganizerAsync(CreateOrganizerModel info, CancellationToken ct)
    {
        Organizer organizer = new(
            new Username(info.Username),
            new EntityType(info.EntityType),
            info.CompanyName != null ? new CompanyName(info.CompanyName) : null
        );
        var created = await repository.AddAsync(organizer, ct);
        return mapper.Map<OrganizerModel>(created);
    }

    public async Task<OrganizerModel?> GetOrganizerByIdAsync(Guid id, CancellationToken ct)
    {
        var org = await repository.GetByIdAsync(id, ct);
        return org is null ? null : mapper.Map<OrganizerModel>(org);
    }
}

