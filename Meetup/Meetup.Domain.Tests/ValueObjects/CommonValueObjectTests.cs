using FluentAssertions;
using Meetup.Domain;
using Meetup.ValueObjects;
using Xunit;

namespace Meetup.Domain.Tests.ValueObjects;

public class CommonValueObjectTests
{
    [Fact]
    public void CompanyName_ShouldBeValid()
    {
        var name = new CompanyName("ООО Ромашка");
        name.Value.Should().Be("ООО Ромашка");
    }

    [Fact]
    public void SeatCount_ShouldSupportComparisons()
    {
        var s1 = new SeatCount(5);
        var s2 = new SeatCount(5);

        (s1 <= s2).Should().BeTrue();
        (s1 >= s2).Should().BeTrue();
    }

    [Fact]
    public void Entities_ShouldBeEqual_WhenSameId()
    {
        var id = Guid.NewGuid();
        var attendee1 = new Attendee(id, new Username("user1"));
        var attendee2 = new Attendee(id, new Username("user2"));

        attendee1.Should().Be(attendee2);
        (attendee1 == attendee2).Should().BeTrue();
        attendee1.GetHashCode().Should().Be(attendee2.GetHashCode());
    }
}