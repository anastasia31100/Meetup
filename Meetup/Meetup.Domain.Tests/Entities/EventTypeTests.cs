using FluentAssertions;
using Meetup.Domain;
using Meetup.ValueObjects;
using Xunit;

namespace Meetup.Domain.Tests.Entities;

public class EventTypeTests
{
    [Fact]
    public void UpdateDetails_ShouldUpdateNameAndDescription()
    {
        var type = new EventType(new EventTypeName("Old"), new EventDescription("OldDesc"));
        var result = type.UpdateDetails(new EventTypeName("New"), new EventDescription("NewDesc"));

        result.Should().BeTrue();
        type.Name.Value.Should().Be("New");
        type.Description!.Value.Should().Be("NewDesc");
    }

    [Fact]
    public void GetEvents_ShouldReturnCollection()
    {
        var type = new EventType(new EventTypeName("Test"));
        type.Events.Should().NotBeNull();
    }
}