using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Common;

public static class ErrorCodes
{
    public const string InvalidRequest = "INVALID_REQUEST";
    public const string DuplicateName = "DUPLICATE_NAME";
    public const string DatabaseError = "DATABASE_ERROR";
    public const string InsertFailed = "INSERT_FAILED";
    public const string ConcurrencyError = "CONCURRENCY_ERROR";
    public const string NotFound = "NOT_FOUND";
    public const string UpdateFailed = "UPDATE_FAILED";
    public const string DBUpdateError = "DB_UPDATE_ERROR";
    public const string DeleteFailed = "DELETE_FAILED";
    public const string ValidationError = "VALIDATION_ERROR";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string Forbidden = "FORBIDDEN";
    public const string IDMismatch = "ID_MISMATCH";
    public const string QueryExecutionFailed = "QUERY_EXECUTION_FAILED";
    public const string UnexpectedResponse = "UNEXPECTED_RESPONSE";
    public const string InternalError = "INTERNAL_ERROR";
}
