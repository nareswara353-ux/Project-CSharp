using Application.Common;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Extensions;

namespace Core.Tests.WebAPI.Extensions;

public class ResultExtensionsTests
{
    [Fact]
    public void ToActionResult_OfT_ShouldReturnOk_WhenSuccess()
    {
        var result = Result<int>.Success(42);

        var action = result.ToActionResult();

        var ok = action.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(42);
    }

    [Fact]
    public void ToActionResult_OfT_ShouldUseCustomOnSuccess_WhenProvided()
    {
        var result = Result<int>.Success(42);

        var action = result.ToActionResult(v => new CreatedResult("/test", v));

        var created = action.Should().BeOfType<CreatedResult>().Subject;
        created.Location.Should().Be("/test");
        created.Value.Should().Be(42);
    }

    [Theory]
    [InlineData(ErrorCodes.NotFound)]
    [InlineData(ErrorCodes.CustomerNotFound)]
    [InlineData(ErrorCodes.UserNotFound)]
    public void ToActionResult_OfT_ShouldReturnNotFound_WhenErrorCodeIndicates(string errorCode)
    {
        var result = Result<int>.Failure("not found", errorCode);

        var action = result.ToActionResult();

        action.Should().BeOfType<NotFoundObjectResult>();
    }

    [Theory]
    [InlineData(ErrorCodes.InvalidCredentials)]
    [InlineData(ErrorCodes.UserInactive)]
    [InlineData(ErrorCodes.InvalidToken)]
    public void ToActionResult_OfT_ShouldReturnUnauthorized_WhenErrorCodeIndicates(string errorCode)
    {
        var result = Result<int>.Failure("unauthorized", errorCode);

        var action = result.ToActionResult();

        action.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Theory]
    [InlineData(ErrorCodes.UsernameTaken)]
    [InlineData(ErrorCodes.EmailTaken)]
    [InlineData(ErrorCodes.BusinessRuleViolation)]
    public void ToActionResult_OfT_ShouldReturnConflict_WhenErrorCodeIndicates(string errorCode)
    {
        var result = Result<int>.Failure("conflict", errorCode);

        var action = result.ToActionResult();

        action.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public void ToActionResult_OfT_ShouldReturnBadRequest_ForUnknownErrorCode()
    {
        var result = Result<int>.Failure("bad input", "SOME_OTHER_CODE");

        var action = result.ToActionResult();

        action.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public void ToActionResult_NonGeneric_ShouldReturnNoContent_WhenSuccess()
    {
        var result = Result.Success();

        var action = result.ToActionResult();

        action.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public void ToActionResult_NonGeneric_ShouldReturnNotFound_WhenFailure()
    {
        var result = Result.Failure("not found", ErrorCodes.NotFound);

        var action = result.ToActionResult();

        action.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public void ToCreatedResult_ShouldReturnCreatedAtAction_WhenSuccess()
    {
        var result = Result<Guid>.Success(Guid.NewGuid());

        var action = result.ToCreatedResult("GetById", new { id = "123" });

        var created = action.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be("GetById");
    }

    [Fact]
    public void Match_OfT_ShouldCallOnSuccess_WhenResultSuccess()
    {
        var result = Result<int>.Success(42);
        var successCalled = false;
        var failureCalled = false;

        result.Match(
            onSuccess: () => { successCalled = true; return new OkResult(); },
            onFailure: () => { failureCalled = true; return new BadRequestResult(); });

        successCalled.Should().BeTrue();
        failureCalled.Should().BeFalse();
    }

    [Fact]
    public void Match_OfT_ShouldCallOnFailure_WhenResultFailure()
    {
        var result = Result<int>.Failure("error");
        var successCalled = false;
        var failureCalled = false;

        result.Match(
            onSuccess: () => { successCalled = true; return new OkResult(); },
            onFailure: () => { failureCalled = true; return new BadRequestResult(); });

        successCalled.Should().BeFalse();
        failureCalled.Should().BeTrue();
    }
}
