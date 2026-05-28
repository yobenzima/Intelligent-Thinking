using AuditNow.Core.Common;

using FluentValidation.Results;
using FluentValidation;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditNow.Services.API.Helpers;

public static class ResultPipelineHelper
{
    public static async Task<IActionResult> ExecuteWritePipelineAsync<TRequest, TResult>(
        this ControllerBase controller,
        TRequest? request,
        IValidator<TRequest> validator,
        Func<TRequest, Task<Result<TResult>>> executor,
        ILogger logger,
        string operationName,
        string unexpectedErrorMessage)
        where TRequest : class
    {
        if (request is null)
        {
            return controller.ToActionResult(controller.FailureResult<TResult>(
                "Invalid data received.",
                ErrorCodes.InvalidRequest,
                $"{operationName} request payload was null."));
        }

        try
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                logger.LogWarning("{Operation} validation failed.", operationName);
                return controller.ToActionResult(controller.ValidationFailureResult<TResult>(validationResult));
            }

            var result = await executor(request);
            return controller.ToActionResult(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Operation} failed unexpectedly.", operationName);
            return controller.ToActionResult(controller.FailureResult<TResult>(
                unexpectedErrorMessage,
                ErrorCodes.InternalError,
                ex.Message));
        }
    }

    public static Result<T> SuccessResult<T>(this ControllerBase controller, T value, string? message = null)
    {
        return Result<T>.Success(value, message, StatusCodes.Status200OK, controller.HttpContext.TraceIdentifier);
    }

    public static Result<T> FailureResult<T>(
        this ControllerBase controller,
        string message,
        string errorCode,
        string? errorMessage = null,
        Dictionary<string, string[]>? validationErrors = null)
    {
        return Result<T>.Failure(
            message,
            errorCode,
            errorMessage,
            validationErrors,
            GetStatusCodeFromError(errorCode),
            controller.HttpContext.TraceIdentifier);
    }

    public static Result<T> ValidationFailureResult<T>(this ControllerBase controller, ValidationResult validationResult)
    {
        var validationErrors = validationResult.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        var summary = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));

        return controller.FailureResult<T>(
            "Validation failed.",
            ErrorCodes.ValidationError,
            summary,
            validationErrors);
    }

    public static IActionResult ToActionResult<T>(this ControllerBase controller, Result<T> result)
    {
        if (result.IsSuccess)
        {
            var wrappedSuccess = new Result<T>(
                true,
                result.Value,
                result.Message,
                null,
                null,
                null,
                StatusCodes.Status200OK,
                controller.HttpContext.TraceIdentifier);

            return controller.Ok(wrappedSuccess);
        }

        var statusCode = result.HttpStatus ?? GetStatusCodeFromError(result.ErrorCode);
        var wrappedFailure = new Result<T>(
            false,
            default,
            result.Message,
            result.ErrorMessage,
            result.ErrorCode,
            result.ValidationErrors,
            statusCode,
            controller.HttpContext.TraceIdentifier);

        return controller.StatusCode(statusCode, wrappedFailure);
    }

    private static int GetStatusCodeFromError(string? errorCode)
    {
        return errorCode switch
        {
            ErrorCodes.ValidationError => StatusCodes.Status400BadRequest,
            ErrorCodes.InvalidRequest => StatusCodes.Status400BadRequest,
            ErrorCodes.IDMismatch => StatusCodes.Status400BadRequest,
            ErrorCodes.NotFound => StatusCodes.Status404NotFound,
            ErrorCodes.DuplicateName => StatusCodes.Status409Conflict,
            ErrorCodes.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorCodes.Forbidden => StatusCodes.Status403Forbidden,
            ErrorCodes.DatabaseError => StatusCodes.Status500InternalServerError,
            ErrorCodes.DBUpdateError => StatusCodes.Status500InternalServerError,
            ErrorCodes.InsertFailed => StatusCodes.Status500InternalServerError,
            ErrorCodes.UpdateFailed => StatusCodes.Status500InternalServerError,
            ErrorCodes.InternalError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };
    }
}
