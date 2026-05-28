using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AuditNow.Core.Common;

public class Result<T>
{
    public bool IsSuccess { get; }

    public T? Value { get; }

    // Friendly message for UI
    public string? Message { get; }

    // Optional technical details
    public string? ErrorMessage { get; }

    // Machine-readable error
    public string? ErrorCode { get; }

    // Optional validation errors keyed by property name
    public Dictionary<string, string[]>? ValidationErrors { get; }

    // Optional HTTP status propagated across layers
    public int? HttpStatus { get; }

    // Correlation for tracing a request across service/API/UI
    public string? TraceId { get; }

    // UTC timestamp when the result was created
    public DateTimeOffset TimestampUtc { get; }

    [JsonIgnore]
    public bool HasValidationErrors => ValidationErrors is { Count: > 0 };

    [JsonIgnore]
    public string DisplayMessage => Message
        ?? ErrorMessage
        ?? "Unexpected response received.";

    [JsonConstructor]
    public Result(
        bool isSuccess,
        T? value,
        string? message,
        string? errorMessage,
        string? errorCode,
        Dictionary<string, string[]>? validationErrors = null,
        int? httpStatus = null,
        string? traceId = null,
        DateTimeOffset timestampUtc = default)
    {
        IsSuccess = isSuccess;
        Value = value;
        Message = message;
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        ValidationErrors = validationErrors;
        HttpStatus = httpStatus;
        TraceId = traceId;
        TimestampUtc = timestampUtc == default ? DateTimeOffset.UtcNow : timestampUtc;
    }

    // SUCCESS
    public static Result<T> Success(
        T value,
        string? message = null,
        int? httpStatus = 200,
        string? traceId = null)
    {
        return new Result<T>(
            true,
            value,
            message,
            null,
            null,
            null,
            httpStatus,
            traceId,
            DateTimeOffset.UtcNow);
    }

    // FAILURE
    public static Result<T> Failure(
        string message,
        string? errorCode = null,
        string? errorMessage = null,
        Dictionary<string, string[]>? validationErrors = null,
        int? httpStatus = null,
        string? traceId = null)
    {
        return new Result<T>(
            false,
            default,
            message,
            errorMessage,
            errorCode,
            validationErrors,
            httpStatus,
            traceId,
            DateTimeOffset.UtcNow);
    }
}