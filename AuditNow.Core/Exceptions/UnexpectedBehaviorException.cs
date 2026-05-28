using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AuditNow.Core.Exceptions;

public class UnexpectedBehaviorException : Exception
{
    public UnexpectedBehaviorException() { }
    public UnexpectedBehaviorException(string message) : base(message) { }
    public UnexpectedBehaviorException(string message, Exception inner) : base(message, inner) { }
    
    /// <summary>Throws an <see cref="UnexpectedBehaviorException"/> if <paramref name="argument"/> is null.</summary>
    /// <param name="argument">The reference type argument to validate as non-null.</param>
    /// <param name="paramName">The name of the parameter with which <paramref name="argument"/> corresponds.</param>
    public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
    {
        if(argument is null)
        {
            throw new ArgumentNullException(paramName);
        }
    }
}
