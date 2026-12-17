using FluentAssertions;
using Meetup.ValueObjects;
using Xunit;

namespace Meetup.Domain.Tests.ValueObjects;

public class SeatCountTests
{
    [Fact]
    public void Operators_ShouldWorkCorrectly()
    {
        // Arrange
        var seats1 = new SeatCount(5);
        var seats2 = new SeatCount(3);

        // Act & Assert
        (seats1 + seats2).Value.Should().Be(8);
        (seats1 - seats2).Value.Should().Be(2);
        (seats1 > seats2).Should().BeTrue();
        (seats2 < seats1).Should().BeTrue();
    }
}
