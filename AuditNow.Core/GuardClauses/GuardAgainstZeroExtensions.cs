using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AuditNow.Core.GuardClauses;
/// <summary>
/// A collection of common guard clauses, implemented as extensions.
/// </summary>
/// <example>
/// Guard.Against.Null(input, nameof(input));
/// </example>
public static partial class GuardClauseExtensions
{
    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if <paramref name="input" /> is zero.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not zero.</returns>
    /// <exception cref="ArgumentException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static int Zero(this IGuardClause guardClause,
        int input,
        string parameterName,
        string? message = null)
#else
    public static int Zero(this IGuardClause guardClause,
        int input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null)
#endif
    {
        return Zero<int>(guardClause, input, parameterName!, message);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if <paramref name="input" /> is zero.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not zero.</returns>
    /// <exception cref="ArgumentException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static long Zero(this IGuardClause guardClause,
        long input,
        string parameterName,
        string? message = null)
#else
    public static long Zero(this IGuardClause guardClause,
        long input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null)
#endif
    {
        return Zero<long>(guardClause, input, parameterName!, message);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if <paramref name="input" /> is zero.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not zero.</returns>
    /// <exception cref="ArgumentException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static decimal Zero(this IGuardClause guardClause,
        decimal input,
        string parameterName,
        string? message = null)
#else
    public static decimal Zero(this IGuardClause guardClause,
        decimal input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null)
#endif
    {
        return Zero<decimal>(guardClause, input, parameterName!, message);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if <paramref name="input" /> is zero.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not zero.</returns>
    /// <exception cref="ArgumentException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static float Zero(this IGuardClause guardClause,
        float input,
        string parameterName,
        string? message = null)
#else
    public static float Zero(this IGuardClause guardClause,
        float input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null)
#endif
    {
        return Zero<float>(guardClause, input, parameterName!, message);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if <paramref name="input" /> is zero.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not zero.</returns>
    /// <exception cref="ArgumentException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static double Zero(this IGuardClause guardClause,
        double input,
        string parameterName,
        string? message = null)
#else
    public static double Zero(this IGuardClause guardClause,
        double input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null)
#endif
    {
        return Zero<double>(guardClause, input, parameterName!, message);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if <paramref name="input" /> is zero.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <returns><paramref name="input" /> if the value is not zero.</returns>
    /// <exception cref="ArgumentException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static TimeSpan Zero(this IGuardClause guardClause,
        TimeSpan input,
        string parameterName)
#else
    public static TimeSpan Zero(this IGuardClause guardClause,
        TimeSpan input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null)
#endif
    {
        return Zero<TimeSpan>(guardClause, input, parameterName!);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if <paramref name="input" /> is zero.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not zero.</returns>
    /// <exception cref="ArgumentException"></exception>
    private static T Zero<T>(this IGuardClause guardClause, T input, string parameterName, string message = null) where T : struct
    {
        if(EqualityComparer<T>.Default.Equals(input, default))
            throw new ArgumentException(message ?? $"Required input {parameterName} cannot be zero.", parameterName);

        return input;
    }
}