using Application.Common;
using FluentAssertions;

namespace Core.Tests.Application.Common;

public class ResultTests
{
    [Fact]
    public void ResultOfT_Success_ShouldSetValueAndIsSuccess()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be(42);
        result.Error.Should().BeNull();
        result.ErrorCode.Should().BeNull();
    }

    [Fact]
    public void ResultOfT_Failure_ShouldSetErrorAndIsFailure()
    {
        var result = Result<int>.Failure("not found", "NOT_FOUND");

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Value.Should().Be(default(int));
        result.Error.Should().Be("not found");
        result.ErrorCode.Should().Be("NOT_FOUND");
    }

    [Fact]
    public void ResultOfT_Failure_WithoutErrorCode_ShouldAllowNull()
    {
        var result = Result<int>.Failure("something failed");

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("something failed");
        result.ErrorCode.Should().BeNull();
    }

    [Fact]
    public void ResultOfT_ImplicitConversion_ShouldWrapValue()
    {
        Result<string> result = "hello";

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello");
    }

    [Fact]
    public void Result_Success_ShouldSetIsSuccess()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Result_Failure_ShouldSetErrorAndIsFailure()
    {
        var result = Result.Failure("boom", "BOOM_ERROR");

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("boom");
        result.ErrorCode.Should().Be("BOOM_ERROR");
    }

    [Fact]
    public void ToResult_ShouldWrapValueIntoResultOfT()
    {
        var value = 123;
        var result = value.ToResult();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(123);
    }

    [Fact]
    public void ResultOfT_WithNullValue_ShouldStillBeSuccess()
    {
        var result = Result<string?>.Success(null);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeNull();
    }
}
