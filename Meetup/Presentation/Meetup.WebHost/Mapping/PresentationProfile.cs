using AutoMapper;
using Meetup.Application.Models.Attendee;
using Meetup.Application.Models.Event;
using Meetup.Application.Models.EventType;
using Meetup.Application.Models.Organizer;
using Meetup.WebHost.Requests.Attendee;
using Meetup.WebHost.Requests.Event;
using Meetup.WebHost.Requests.EventType;
using Meetup.WebHost.Requests.Organizer;
using Meetup.WebHost.Responses.Attendee;
using Meetup.WebHost.Responses.Event;
using Meetup.WebHost.Responses.EventType;
using Meetup.WebHost.Responses.Organizer;

namespace Meetup.WebHost.Mapping;

public class PresentationProfile : Profile
{
    public PresentationProfile()
    {
        // Organizer
        CreateMap<CreateOrganizerRequest, CreateOrganizerModel>();
        CreateMap<OrganizerModel, OrganizerShortResponse>();

        // Attendee
        CreateMap<CreateAttendeeRequest, CreateAttendeeModel>();
        CreateMap<AttendeeModel, AttendeeShortResponse>();

        // Event
        CreateMap<CreateEventRequest, CreateEventModel>();
        CreateMap<EventModel, EventShortResponse>();
        CreateMap<EventModel, EventDetailedResponse>();

        CreateMap<CreateEventTypeRequest, CreateEventTypeModel>();
        CreateMap<EventTypeModel, EventTypeShortResponse>();
        CreateMap<EditEventRequest, CreateEventModel>();
    }
    
}