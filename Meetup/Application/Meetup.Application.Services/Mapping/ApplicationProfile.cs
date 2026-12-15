using AutoMapper;
using Meetup.Application.Models.Attendee;
using Meetup.Application.Models.Event;
using Meetup.Application.Models.EventType;
using Meetup.Application.Models.Organizer;
using Meetup.Domain;
using Meetup.ValueObjects;

namespace Meetup.Application.Services.Mapping;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        CreateMap<SeatCount, int>().ConvertUsing(src => src.Value);
        CreateMap<int, SeatCount>().ConvertUsing(src => new SeatCount(src));
        CreateMap<Organizer, OrganizerModel>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username.Value))
            .ForMember(dest => dest.EntityType, opt => opt.MapFrom(src => src.EntityType.Value))
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.CompanyName != null ? src.CompanyName.Value : null));

        CreateMap<Attendee, AttendeeModel>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username.Value));

        CreateMap<Event, EventModel>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.Value))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description != null ? src.Description.Value : null))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location.Value))
            .ForMember(dest => dest.MaxAttendees, opt => opt.MapFrom(src => src.MaxAttendees.Value))
            .ForMember(dest => dest.CurrentAttendees, opt => opt.MapFrom(src => src.CurrentAttendees.Value))
            .ForMember(dest => dest.OrganizerId, opt => opt.MapFrom(src => src.Organizer.Id))
            .ForMember(dest => dest.EventTypeId, opt => opt.MapFrom(src => src.EventType.Id));
        CreateMap<EventType, EventTypeModel>()
        .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Value))
        .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description != null ? src.Description.Value : null));
    }
}
