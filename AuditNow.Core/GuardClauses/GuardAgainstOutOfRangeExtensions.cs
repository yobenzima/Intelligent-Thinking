using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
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
    /// Throws an <see cref="InvalidEnumArgumentException" /> if <paramref name="input"/> is not a valid enum value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not out of range.</returns>
    /// <exception cref="InvalidEnumArgumentException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static int EnumOutOfRange<T>(this IGuardClause guardClause, 
        int input, 
        string parameterName,
        string? message = null) where T : struct, Enum
#else
    public static int EnumOutOfRange<T>(this IGuardClause guardClause,
        int input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null) where T : struct, Enum
#endif
    {
        if(!Enum.IsDefined(typeof(T), input))
        {
            if(String.IsNullOrEmpty(message))
                throw new InvalidEnumArgumentException(parameterName, input, typeof(T));

            throw new ArgumentOutOfRangeException(message);
        }

        return input;
    }
    /// <summary>
    /// Throws an <see cref=InvalidEnumArgumentException /> if <paramref name=input/> is not  valid enum value.
    /// </summary>
    /// <typeparam name=T></typeparam>
    /// <param name=guardClause></param>
    /// <param name=input></param>
    /// <param name=parameterName></param>
    /// /// <param name=message>Optional. Custom error message</param>
    /// <returns><paramref name=input /> if the value is not out of range.</returns>
    /// <exception cref=InvalidEnumArgumentException></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static T EnumOutOfRange<T>(this IGuardClause guardClause, 
        T input, 
        string parameterName,
        string? message = null) where T : struct, Enum
#else
    public static T EnumOutOfRange<T>(this IGuardClause guardClause,
        T input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null) where T : struct, Enum
#endif
    {
        if(!Enum.IsDefined(typeof(T), input))
        {
            if(String.IsNullOrEmpty(message))
                throw new InvalidEnumArgumentException(parameterName, Convert.ToInt32(input), typeof(T));

            throw new ArgumentOutOfRangeException(message);
        }
        return input;
    }
    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException" /> if  any <paramref name="input"/>'s item is less than <paramref name="rangeFrom"/> or greater than <paramref name="rangeTo"/>.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="rangeFrom"></param>
    /// <param name="rangeTo"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if any item is not out of range.</returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static IEnumerable<T> OutOfRange<T>(this IGuardClause guardClause,
        IEnumerable<T> input,
        string parameterName,
        T rangeFrom,
        T rangeTo,
        string message = null) where T : IComparable, IComparable<T>
    {
        if(rangeFrom.CompareTo(rangeTo) > 0)
            throw new ArgumentException(message ?? $"{nameof(rangeFrom)} should be less than or equal to {nameof(rangeTo)}", parameterName);

        if(input.Any(x => x.CompareTo(rangeFrom) < 0 || x.CompareTo(rangeTo) > 0))
        {
            if(String.IsNullOrEmpty(message))
                throw new ArgumentOutOfRangeException(parameterName, $"Input {parameterName} had out of range item(s)");

            throw new ArgumentOutOfRangeException(message);
        }
 
        return input;
    }
    /// <summary>
    /// Throws an <see cref="ArgumentNullException" /> if <paramref name="input" /> is null.
    /// Throws an <see cref="ArgumentOutOfRangeException" /> if <paramref name="input" /> is not in the range of valid SqlDateTime values.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is in the range of valid SqlDateTime values.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static DateTime NullOrOutOfSQLDateRange(this IGuardClause guardClause, 
        [NotNull][ValidateNotNull] DateTime? input, 
        string parameterName,
        string? message = null)
#else
    public static DateTime NullOrOutOfSQLDateRange(this IGuardClause guardClause,
        [NotNull][ValidatedNotNull] DateTime? input,
        [CallerArgumentExpression(nameof(input))] string parameterName = null,
        string message = null)
#endif
    {
        guardClause.Null(input, parameterName);
        return OutOfSQLDateRange(guardClause, input.Value, parameterName, message);
    }
    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException" /> if <paramref name="input" /> is not in the range of valid SqlDateTime values.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is in the range of valid SqlDateTime values.</returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
#if NETSTANDARD || NETFRAMEWORK
    public static DateTime OutOfSQLDateRange(this IGuardClause guardClause, 
         DateTime input, 
         string parameterName,
         string? message = null)
#else
    public static DateTime OutOfSQLDateRange(this IGuardClause guardClause,
         DateTime input,
         [CallerArgumentExpression(nameof(input))] string parameterName = null,
         string message = null)
#endif
    {
        // System.Data is unavailable in .NET Standard so we can' use SqlDateTime.
        const long sqlMinDateTicks = 552877920000000000;
        const long sqlMaxDateTicks = 3155378975999970000;

        return NullOrOutOfRangeInternal<DateTime>(guardClause, input, parameterName, new DateTime(sqlMinDateTicks), new DateTime(sqlMaxDateTicks), message);
    }
    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException" /> if <paramref name="input"/> is less than <paramref name="rangeFrom"/> or greater than <paramref name="rangeTo"/>.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="rangeFrom"></param>
    /// <param name="rangeTo"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not out of range.</returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static T OutOfRange<T>(this IGuardClause guardClause,
         T input,
         string parameterName,
         [NotNull][ValidatedNotNull] T rangeFrom,
         [NotNull][ValidatedNotNull] T rangeTo,
         string message = null) where T : IComparable<T>
    {
        guardClause.Null(input, parameterName);
        return NullOrOutOfRangeInternal<T>(guardClause, input, parameterName, rangeFrom, rangeTo, message);
    }
    /// <summary>
    /// Throws an <see cref="ArgumentNullException" /> if <paramref name="input" /> is null.
    /// Throws an <see cref="ArgumentOutOfRangeException" /> if <paramref name="input"/> is less than <paramref name="rangeFrom"/> or greater than <paramref name="rangeTo"/>.
    /// </summary>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="rangeFrom"></param>
    /// <param name="rangeTo"></param>
    /// <param name="message">Optional. Custom error message</param>
    /// <returns><paramref name="input" /> if the value is not not null or out of range.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static T NullOrOutOfRange<T>(this IGuardClause guardClause,
         [NotNull][ValidatedNotNull] T input,
         string parameterName,
         [NotNull][ValidatedNotNull] T rangeFrom,
         [NotNull][ValidatedNotNull] T rangeTo,
         string message = null) where T : IComparable<T>
    {
        guardClause.Null(input, parameterName);
        return NullOrOutOfRangeInternal<T>(guardClause, input, parameterName, rangeFrom, rangeTo, message);
    }
    /// <summary>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="guardClause"></param>
    /// <param name="input"></param>
    /// <param name="parameterName"></param>
    /// <param name="rangeFrom"></param>
    /// <param name="rangeTo"></param>
    /// <param name="message"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    private static T NullOrOutOfRangeInternal<T>(this IGuardClause guardClause,
        [NotNull][ValidatedNotNull] T input,
        string parameterName,
        [NotNull][ValidatedNotNull] T rangeFrom,
        [NotNull][ValidatedNotNull] T rangeTo,
        string message = null) where T : IComparable<T>
    {
        // Values must be given
        Guard.Against.Null(input, nameof(input));
        Guard.Against.Null(parameterName, nameof(parameterName));
        Guard.Against.Null(rangeFrom, nameof(rangeFrom));
        Guard.Against.Null(rangeTo, nameof(rangeTo));

        // The starting value of the range must not be more bigger than the ending range value.
        if(rangeFrom.CompareTo(rangeTo) > 0)
            throw new ArgumentException(message ?? $"{nameof(rangeFrom)} should be less than or equal to {nameof(rangeTo)}", parameterName);

        // The input (i.e. value to be checked) must fall withing the start and end range.
        if(input.CompareTo(rangeFrom) < 0 || input.CompareTo(rangeTo) > 0)
        {
            if(String.IsNullOrEmpty(message))
                throw new ArgumentOutOfRangeException(parameterName, $"Input {parameterName} was out of range");
            
            throw new ArgumentOutOfRangeException(parameterName, message);
        }

        return input;
    }
}
