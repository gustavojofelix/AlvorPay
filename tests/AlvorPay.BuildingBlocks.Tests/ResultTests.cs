using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.BuildingBlocks.Tests;

public sealed class ResultTests
{
    private static readonly Error Failure = new("SOMETHING_WRONG", "Something is wrong.", ErrorType.Conflict);

    [Fact]
    public void A_success_has_a_value_and_no_error()
    {
        Result<int> result = Result.Success(5);

        Assert.True(result.IsSuccess);
        Assert.Equal(5, result.Value);
        Assert.Throws<InvalidOperationException>(() => result.Error);
    }

    [Fact]
    public void A_failure_has_an_error_and_no_value()
    {
        Result<int> result = Result.Failure<int>(Failure);

        Assert.False(result.IsSuccess);
        Assert.Equal(Failure, result.Error);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }
}
