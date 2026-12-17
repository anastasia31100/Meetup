using FluentAssertions;
using Meetup.Domain;
using Meetup.Domain.Exceptions;
using Meetup.ValueObjects;
using Xunit;

namespace Meetup.Domain.Tests.Entities;

public class OrganizerTests
{
    [Fact]
    public void ChangeUsername_ShouldUpdate_WhenNewIsDifferent()
    {
        var org = new Organizer(new Username("old_name"), EntityType.Individual);
        var result = org.ChangeUsername(new Username("new_name"));

        result.Should().BeTrue();
        org.Username.Value.Should().Be("new_name");
    }

    [Fact]
    public void ChangeUsername_ShouldReturnFalse_WhenSame()
    {
        var org = new Organizer(new Username("same_name"), EntityType.Individual);
        var result = org.ChangeUsername(new Username("same_name"));

        result.Should().BeFalse();
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenCompanyNameIsMissingForCompany()
    {
        Action act = () => new Organizer(new Username("org"), EntityType.Company, null);
        act.Should().Throw<ArgumentNullValueException>();
    }

    [Fact]
    public void GetEvents_ShouldReturnCollection()
    {
        var org = new Organizer(new Username("org"), EntityType.Individual);
        org.Events.Should().NotBeNull();
    }
}