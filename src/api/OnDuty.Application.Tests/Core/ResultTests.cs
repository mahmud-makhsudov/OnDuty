using OnDuty.Application.Core;

namespace OnDuty.Application.Tests.Core;

public class ResultTests
{
    private static readonly Error _error = new(ErrorKind.NotFound, "There is no draft for this week.");

    [Fact]
    public void Success_has_the_value_and_no_error()
    {
        var result = Result<int>.Success(5);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_has_the_error_and_is_not_a_success()
    {
        var result = Result<int>.Failure(_error);

        Assert.False(result.IsSuccess);
        Assert.Equal(_error, result.Error);
    }

    [Fact]
    public void Value_of_a_failure_cannot_be_read()
    {
        var result = Result<int>.Failure(_error);

        Assert.Throws<InvalidOperationException>(() => result.Value);
    }
}
