using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Throws an <see cref="ArgumentException" /> if  <paramref name="input"/> doesn't match the <paramref name="regexPattern"/>.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="regexPattern"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static string InvalidFormat(this IGuardClause guardClause, 
        string input,
        string parameterName, 
        string regexPattern,
        string message = null)
    {
        var tMatch = Regex.Match(input, regexPattern);
        if (!tMatch.Success || input != tMatch.Value)
            throw new ArgumentException(message ?? $"Input {parameterName} was not in the required format.", parameterName);

        return input;
    }
    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if  <paramref name="input"/> doesn't satisfy the <paramref name="predicate"/> function.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="predicate"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static T InvalidInput<T>(this IGuardClause guardClause, 
        T input,
        string parameterName,
        Func<T, bool> predicate,
        string message = null)
    {
        if (!predicate(input))
            throw new ArgumentException(message ?? $"Input {parameterName} did not statify the options.", parameterName);
        
        return input;
    }
    /// <summary>
    /// Throws an <see cref="ArgumentException" /> if  <paramref name="input"/> doesn't satisfy the <paramref name="predicate"/> function.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="predicate"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static async Task<T> InvalidInputAsync<T>(this IGuardClause guardClause,
        T input,
        string parameterName,
        Func<T, Task<bool>> predicate,
        string message = null)
    {
        if(!await predicate(input))
            throw new ArgumentException(message ?? $"Input {parameterName} did not statify the options.", parameterName);

        return input;
    }
}
