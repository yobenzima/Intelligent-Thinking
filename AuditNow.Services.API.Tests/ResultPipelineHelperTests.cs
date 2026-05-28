using AuditNow.Core.Common;
using AuditNow.Services.API.Helpers;

using FluentValidation.Results;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditNow.Services.API.Tests;

public class ResultPipelineHelperTests
{
    [Fact]
    public void ToActionResult_WithSuccess_ReturnsOkWithTraceId()
    {
        var controller = CreateController("trace-success");
        var result = Result<string>.Success("payload", "done", StatusCodes.Status200OK, "ignored-original");

        var actionResult = controller.ToActionResult(result);

        var ok = Assert.IsType<OkObjectResult>(actionResult);
        var wrapped = Assert.IsType<Result<string>>(ok.Value);
        Assert.True(wrapped.IsSuccess);
        Assert.Equal("payload", wrapped.Value);
        Assert.Equal("trace-success", wrapped.TraceId);
        Assert.Equal(StatusCodes.Status200OK, wrapped.HttpStatus);
    }

    [Fact]
    public void ValidationFailureResult_BuildsValidationDictionary()
    {
        var controller = CreateController("trace-validation");
        var validation = new ValidationResult(new[]
        {
            new ValidationFailure("Name", "Name is required"),
            new ValidationFailure("Name", "Name is too short"),
            new ValidationFailure("Code", "Code is invalid")
        });

        var failure = controller.ValidationFailureResult<string>(validation);

        Assert.False(failure.IsSuccess);
        Assert.Equal(ErrorCodes.ValidationError, failure.ErrorCode);
        Assert.NotNull(failure.ValidationErrors);
        Assert.Equal(2, failure.ValidationErrors!["Name"].Length);
        Assert.Single(failure.ValidationErrors["Code"]);
        Assert.Equal("trace-validation", failure.TraceId);
        Assert.Equal(StatusCodes.Status400BadRequest, failure.HttpStatus);
    }

    [Fact]
    public async Task ExecuteWritePipelineAsync_WhenValidatorFails_ReturnsBadRequest()
    {
        var controller = CreateController("trace-pipeline");
        var validator = new AlwaysInvalidValidator();

        var actionResult = await controller.ExecuteWritePipelineAsync(
            request: new SampleRequest("x"),
            validator: validator,
            executor: _ => Task.FromResult(Result<string>.Success("never")),
            logger: NullLogger.Instance,
            operationName: "CreateSample",
            unexpectedErrorMessage: "Unexpected");

        var objectResult = Assert.IsType<ObjectResult>(actionResult);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);

        var payload = Assert.IsType<Result<string>>(objectResult.Value);
        Assert.False(payload.IsSuccess);
        Assert.Equal(ErrorCodes.ValidationError, payload.ErrorCode);
        Assert.Equal("trace-pipeline", payload.TraceId);
    }

    private static ControllerBase CreateController(string traceId)
    {
        var controller = new FakeController();
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { TraceIdentifier = traceId }
        };

        return controller;
    }

    private sealed class FakeController : ControllerBase;

    private sealed record SampleRequest(string Name);

    private sealed class AlwaysInvalidValidator : FluentValidation.AbstractValidator<SampleRequest>
    {
        public override Task<FluentValidation.Results.ValidationResult> ValidateAsync(
            FluentValidation.ValidationContext<SampleRequest> context,
            CancellationToken cancellation = default)
        {
            var failures = new[]
            {
                new ValidationFailure(nameof(SampleRequest.Name), "Name must be valid")
            };

            return Task.FromResult(new ValidationResult(failures));
        }
    }
}
