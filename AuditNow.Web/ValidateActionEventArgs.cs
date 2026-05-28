using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Web;

public class ValidateActionEventArgs<T> : EventArgs
{
    public ValidateActionEventArgs(T data, string actionKey)
    {
        Data = data;
        ActionKey = actionKey;
    }

    public void RegisterSuccess(string? message = null)
    {
        IsSuccess = true;
        Message = message ?? "Success!";
        Exception = null;
        IsComplete = true;
    }
    public void RegisterFailure(string? message = null, Exception? exception = null)
    {
        IsSuccess = false;
        Message = message ?? "Failure!";
        Exception = exception;
        IsComplete = true;
    }
    public void RegisterFailure(Exception? exception = null)
    {
        IsSuccess = false;
        Message = "Failure!";
        Exception = exception;
        IsComplete = true;
    }

    public T Data { get; }
    public string ActionKey { get; }

    [MemberNotNullWhen(true, nameof(Message))]
    public bool IsComplete { get; private set; }

    public bool IsSuccess { get; private set; }

    public string? Message { get; private set; }

    public Exception? Exception { get; private set; }
}
