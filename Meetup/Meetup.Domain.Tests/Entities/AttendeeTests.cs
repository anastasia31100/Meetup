using FluentAssertions;
using Meetup.Domain;
using Meetup.Domain.Exceptions;
using Meetup.ValueObjects;
using Xunit;

namespace Meetup.Domain.Tests.Entities;

public class AttendeeTests
{
    private Organizer CreateOrganizer() => new(new Username("org"), EntityType.Individual);
    private EventType CreateEventType() => new(new EventTypeName("IT"));
    private Event CreateEvent(Organizer organizer) => organizer.CreateEvent(new Title("Test"), new EventDescription("Desc"), DateTime.UtcNow.AddDays(1), new Location("Loc"), 10, CreateEventType());

    [Fact]
    public void CancelRegistration_ShouldThrowException_WhenNoRegistrationFound()
    {
        // Arrange
        var organizer = CreateOrganizer();
        var eventObj = CreateEvent(organizer);
        var attendee = new Attendee(new Username("user1"));

        // Act
        Action act = () => attendee.CancelRegistration(eventObj);

        // Assert
        act.Should().Throw<NoRegistrationFoundException>();
    }

    [Fact]
    public void CancelRegistration_ShouldCancelSuccessfully_WhenRegistered()
    {
        // Arrange
        var organizer = CreateOrganizer();
        var eventObj = CreateEvent(organizer);
        var attendee = new Attendee(new Username("user1"));
        attendee.RegisterForEvent(eventObj);

        // Act
        attendee.CancelRegistration(eventObj);

        // Assert
        eventObj.CurrentAttendees.Value.Should().Be(0);
        attendee.ActiveRegistrations.Should().BeEmpty();
        attendee.History.Should().NotBeEmpty();
    }

    [Fact]
    public void ChangeUsername_ShouldUpdateUsername_WhenNewIsValid()
    {
        // Arrange
        var attendee = new Attendee(new Username("old_name"));

        // Act
        var result = attendee.ChangeUsername(new Username("new_name"));

        // Assert
        result.Should().BeTrue();
        attendee.Username.Value.Should().Be("new_name");
    }
    [Fact]
    public void RegisterForEvent_ShouldThrow_WhenAlreadyRegistered()
    {
        var organizer = CreateOrganizer();
        var ev = CreateEvent(organizer);
        var attendee = new Attendee(new Username("user1"));
        attendee.RegisterForEvent(ev);

        Action act = () => attendee.RegisterForEvent(ev);
        act.Should().Throw<AlreadyRegisteredException>();
    }

    [Fact]
    public void RegisterForEvent_ShouldThrow_WhenEventIsCancelled()
    {
        var organizer = CreateOrganizer();
        var ev = CreateEvent(organizer);
        organizer.CancelEvent(ev);
        var attendee = new Attendee(new Username("user1"));

        Action act = () => attendee.RegisterForEvent(ev);
        act.Should().Throw<EventNotActiveException>();
    }

    [Fact]
    public void GetRegistrations_ShouldReturnCollection()
    {
        var attendee = new Attendee(new Username("user1"));
        attendee.Registrations.Should().NotBeNull();
    }
}