using FluentAssertions;
using Meetup.ValueObjects;
using Meetup.ValueObjects.Exceptions;
using Xunit;

namespace Meetup.Domain.Tests.ValueObjects;

public class UsernameTests
{
    [Fact]
    public void Username_ShouldBeCreated_WhenValid()
    {
        var username = new Username("valid_user");
        username.Value.Should().Be("valid_user");
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")] // Слишком короткий
    [InlineData("very_long_username_that_exceeds_fifty_characters_limit_for_sure")] // Слишком длинный
    public void Username_ShouldThrowException_WhenInvalid(string value)
    {
        Action act = () => new Username(value);
        act.Should().Throw<Exception>();
    }
}