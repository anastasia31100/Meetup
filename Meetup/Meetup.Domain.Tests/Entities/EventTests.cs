using FluentAssertions;
using Meetup.Domain;
using Meetup.Domain.Exceptions;
using Meetup.ValueObjects;
using Xunit;

namespace Meetup.Domain.Tests.Entities;

public class EventTests
{
    // Вспомогательные методы, чтобы не дублировать код
    private Organizer CreateOrganizer() => new(new Username("organizer"), EntityType.Individual);
    private EventType CreateEventType() => new(new EventTypeName("IT"));
    private Attendee CreateAttendee(string username) => new(new Username(username));

    [Fact]
    public void RegisterAttendee_ShouldIncreaseCount_WhenSeatsAvailable()
    {
        // Arrange (Подготовка)
        var organizer = CreateOrganizer();
        var eventType = CreateEventType();
        var eventObj = organizer.CreateEvent(new Title("Test"), new EventDescription("Desc"), DateTime.UtcNow.AddDays(1), new Location("Loc"), 2, eventType);
        var attendee = CreateAttendee("user1");

        // Act (Действие)
        eventObj.RegisterAttendee(attendee);

        // Assert (Проверка)
        eventObj.CurrentAttendees.Value.Should().Be(1);
        eventObj.AvailableSeats().Should().Be(1);
    }

    [Fact]
    public void RegisterAttendee_ShouldThrowEventFullException_WhenNoSeatsLeft()
    {
        // Arrange
        var organizer = CreateOrganizer();
        var eventType = CreateEventType();
        // Создаем событие ровно на 1 место
        var eventObj = organizer.CreateEvent(new Title("Test"), new EventDescription("Desc"), DateTime.UtcNow.AddDays(1), new Location("Loc"), 1, eventType);
        var attendee1 = CreateAttendee("user1");
        var attendee2 = CreateAttendee("user2");

        eventObj.RegisterAttendee(attendee1); // Занимаем единственное место

        // Act
        Action act = () => eventObj.RegisterAttendee(attendee2);

        // Assert
        act.Should().Throw<EventFullException>();
    }

    [Fact]
    public void EditEvent_ShouldThrowException_WhenAnotherOrganizerTriesToEdit()
    {
        // Arrange
        var org1 = CreateOrganizer();
        var org2 = new Organizer(new Username("org2"), EntityType.Individual);
        var eventObj = org1.CreateEvent(new Title("Test"), new EventDescription("Desc"), DateTime.UtcNow.AddDays(1), new Location("Loc"), 10, CreateEventType());

        // Act
        Action act = () => org2.EditEvent(eventObj, new Title("New"), new EventDescription("New"), DateTime.UtcNow.AddDays(2), new Location("New"), 20);

        // Assert
        act.Should().Throw<AnotherOrganizerEditEventException>();
    }
    [Fact]
    public void CancelEvent_ShouldSetIsCancelled_WhenOrganizerCancels()
    {
        // Arrange
        var organizer = CreateOrganizer();
        var eventObj = organizer.CreateEvent(new Title("Test"), new EventDescription("Desc"), DateTime.UtcNow.AddDays(1), new Location("Loc"), 10, CreateEventType());

        // Act
        organizer.CancelEvent(eventObj);

        // Assert
        eventObj.IsCancelled.Should().BeTrue();
        eventObj.IsActive.Should().BeFalse();
    }

    [Fact]
    public void CancelEvent_ShouldThrowException_WhenAnotherOrganizerTriesToCancel()
    {
        // Arrange
        var org1 = CreateOrganizer();
        var org2 = new Organizer(new Username("org2"), EntityType.Individual);
        var eventObj = org1.CreateEvent(new Title("Test"), new EventDescription("Desc"), DateTime.UtcNow.AddDays(1), new Location("Loc"), 10, CreateEventType());

        // Act
        Action act = () => org2.CancelEvent(eventObj);

        // Assert
        act.Should().Throw<AnotherOrganizerCancelEventException>();
    }
    [Fact]
    public void EditEvent_ShouldUpdateFields_WhenOrganizerIsValid()
    {
        // Arrange
        var organizer = CreateOrganizer();
        var ev = organizer.CreateEvent(new Title("Old"), new EventDescription("Old"), DateTime.UtcNow.AddDays(1), new Location("Old"), 10, CreateEventType());

        // Act
        var result = organizer.EditEvent(ev, new Title("New"), new EventDescription("New"), DateTime.UtcNow.AddDays(2), new Location("New"), 20);

        // Assert
        result.Should().BeTrue();
        ev.Title.Value.Should().Be("New");
        ev.MaxAttendees.Value.Should().Be(20);
    }

    [Fact]
    public void EditEvent_ShouldThrow_WhenNewMaxAttendeesIsLessThanCurrent()
    {
        // Arrange
        var organizer = CreateOrganizer();
        var ev = organizer.CreateEvent(new Title("T"), new EventDescription("D"), DateTime.UtcNow.AddDays(1), new Location("L"), 10, CreateEventType());
        ev.RegisterAttendee(new Attendee(new Username("user1"))); // Занимаем 1 место

        // Act
        Action act = () => organizer.EditEvent(ev, new Title("T"), new EventDescription("D"), DateTime.UtcNow.AddDays(2), new Location("L"), 0);

        // Assert
        act.Should().Throw<InvalidMaxAttendeesException>();
    }

    [Fact]
    public void CancelEvent_ShouldCancelAllRegistrations()
    {
        // Arrange
        var organizer = CreateOrganizer();
        var ev = organizer.CreateEvent(new Title("T"), new EventDescription("D"), DateTime.UtcNow.AddDays(1), new Location("L"), 10, CreateEventType());
        var attendee = new Attendee(new Username("user1"));
        var reg = attendee.RegisterForEvent(ev);

        // Act
        organizer.CancelEvent(ev);

        // Assert
        ev.IsCancelled.Should().BeTrue();
        reg.IsCancelled.Should().BeTrue(); // Покрывает внутренний метод Cancel() в Registration
    }

    [Fact]
    public void GetRegistrations_ShouldReturnCollection()
    {
        var ev = CreateOrganizer().CreateEvent(new Title("T"), new EventDescription("D"), DateTime.UtcNow.AddDays(1), new Location("L"), 10, CreateEventType());
        ev.Registrations.Should().NotBeNull();
    }
}