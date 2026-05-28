using AuditNow.Core.GuardClauses;
using AuditNow.Core.Infrastructure;

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace AuditNow.Core;
/// <summary>
/// Represents a class with common helper methods
/// </summary>
public static partial class CommonHelper
{
    #region Fields

    //We use EmailValidator from FluentValidation. So let's keep them sync - https://github.com/JeremySkinner/FluentValidation/blob/master/src/FluentValidation/Validators/EmailValidator.cs
    public const string EMAIL_EXPRESSION = @"^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-||_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+([a-z]+|\d|-|\.{0,1}|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])?([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))$";
    public static readonly Regex mEmailRegex;
    /// <summary>
    /// Decimal One (28 zeros after the dot) :: Divide by this constant to remove trailing zeros from decimals retrieved from databases.
    /// </summary>
    /// <remarks>Applies to <see cref="System.Decimal"/> Types Only</remarks>
    public const decimal HighPrecisionOne = 1.0000000000000000000000000000m; // 28 Zeros

    public const float Inch2Cm = 2.54f;

    public static readonly string CR = Environment.NewLine;
    public static readonly char[] WhitespaceChars =
    {
            '\t', '\n', '\v', '\f', '\r', ' ', '\u0085', '\u00A0', '\u1680', '\u2000', '\u2001', '\u2002', '\u2003', '\u2004', '\u2005', '\u2006', '\u2007', '\u2008', '\u2009', '\u200A', '\u200B', '\u2028', '\u2029', '\u3000', '\uFEFF',
        };

    /// <summary>
    /// File Separator
    /// </summary>
    public const char FS = '\x1C';
    /// <summary>
    /// Group Separator
    /// </summary>
    public const char GS = '\x1D';
    /// <summary>
    /// Record Separator
    /// </summary>
    public const char RS = '\x1E';
    /// <summary>
    /// Unit Separator
    /// </summary>
    public const char US = '\x1F';

    public const long TicksPerMillisecond = 10000L;
    public const long TicksPerSecond = 10000000L;
    public const long TicksPerMinute = 600000000L;
    public const long TicksPerHour = 36000000000L;
    public const long TicksPerDay = 864000000000L;

    public const int BarCodeWidth = 8;
    public const string BarCodeCharSet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public const string SortableDateTimeDisplayFormat = "yyyy-MM-dd HH:mm:ss";
    public const string DateTimeDisplayFormat = "yyyy-MMM-dd hh:mm:ss tt";
    public const string DateDisplayFormat = "yyyy-MMM-dd";
    // 26 Characters, 9 Digits => 5,429,503,678,976 Combinations
    public const string CodePalette = "34679ACDEFGHJKLMNPQRTUVWXY";

    public static readonly Regex BarCodeRegEx = new("^[A-Z][\u00D80-9A-Z]{7}$");
    public static readonly Regex HexStringRegEx = new("^[0-9A-Fa-f]*$");
    #endregion

    #region Ctor
    static CommonHelper()
    {
        mEmailRegex = GenerateRegex();
    }
    #endregion

    #region Methods
    /// <summary>
    /// Ensures the subscriber email or throw.
    /// </summary>
    /// <param name="email">The email.</param>
    /// <returns></returns>
    public static string EnsureSubscriberEmailOrThrow(string email)
    {
        //Ensure that email is not null
        Guard.Against.Null(email, nameof(email));

        //Trim email to remove leading/trailing white spaces
        var tOutput = email.Trim();
        tOutput = EnsureMaximumLength(tOutput, 255);

        // Ensure that email is valid
        Guard.Against.InvalidFormat(tOutput, nameof(email), mEmailRegex.ToString(), "Email is not valid.");

        return tOutput;
    }
    /// <summary>
    /// Ensure that a string doesn't exceed maximum allowed length
    /// </summary>
    /// <param name="str">Input string</param>
    /// <param name="maxLength">Maximum length</param>
    /// <param name="postfix">A string to add to the end if the original string was shorten</param>
    /// <returns>Input string if its length is OK; otherwise, truncated input string</returns>
    public static string EnsureMaximumLength(string str, int maxLength, string postFix = null)
    {
        if(String.IsNullOrEmpty(str))
            return str;

        // No need to truncate if the length is less than or equal the maximum length
        if(str.Length <= maxLength)
            return str;

        //We should remove the postfix from the max length if it's specified
        var tLen = postFix?.Length ?? 0;

        // Only get the part (substring) that fits into the max length (minus postfix length if provided (it will be 0 if not provided))
        var tResult = str.Substring(0, maxLength - tLen);

        // Append postfix if specified
        if(!String.IsNullOrEmpty(postFix))
            tResult += postFix;

        return tResult;
    }
    /// <summary>
    /// Ensure that a string is not null
    /// </summary>
    /// <param name="str">Input string</param>
    /// <returns>Result</returns>
    public static string EnsureNotNull(string str)
    {
        return str ?? string.Empty;
    }
    /// <summary>
    /// Ensures that a string only contains numeric values
    /// </summary>
    /// <param name="str">Input string</param>
    /// <returns>Input string with only numeric values, empty string if input is null/empty</returns>
    public static string EnsureNumericOnly(string str)
    {
        return string.IsNullOrEmpty(str) ? string.Empty : new string(str.Where(char.IsDigit).ToArray());
    }
    /// <summary>
    /// Indicates whether the specified strings are null or empty strings
    /// </summary>
    /// <param name="stringsToValidate">Array of strings to validate</param>
    /// <returns>Boolean</returns>
    public static bool AreNullOrEmpty(params string[] stringsToValidate)
    {
        return stringsToValidate.Any(string.IsNullOrEmpty);
    }
    /// <summary>
    /// Verifies that string is an valid IP-Address. 
    /// This manly checks if the string is not empty and contains 4 parts separated by a dot
    /// and would normally work with the simpler IPv4 (192.168.10.150) email address otherwise
    /// pass in False to use the IPAddress.TryParse built-in method that can handle 
    /// IPv6 (3002:0bd6:0000:0000:0000:ee00:0033:6778) as well.
    /// </summary>
    /// <param name="ipAddress">IPAddress to verify</param>
    /// <param name="manual">Determines if this must be done manually</param>
    /// <returns></returns>
    public static bool IsValidIPAddress(string ipAddress, bool manual = true)
    {
        if(string.IsNullOrEmpty(ipAddress))
            return false;

        if(!manual)
            return IsValidIpAddress(ipAddress);

        var tParts = ipAddress.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
        if(tParts.Length != 4)
            return false;

        foreach(var tPart in tParts)
        {
            if(!int.TryParse(tPart, out var tPartValue))
                return false;

            if(tPartValue < 0 || tPartValue > 255)
                return false;
        }

        return true;
    }
    /// <summary>
    /// Verifies that string is an valid IP-Address using IPAddress.TryParse built-in method.
    /// </summary>
    /// <param name="ipAddress">IPAddress to verify</param>
    /// <returns>true if the string is a valid IpAddress and false if it's not</returns>
    public static bool IsValidIpAddress(string ipAddress)
    {
        return IPAddress.TryParse(ipAddress, out var _);
    }
    public static string GenerateRandomDigitCode(int length, bool secure = false)
    {
        if(secure)
            return GenerateRandomDigitCodeSecure(length);

        var tRandom = new Random();
        var tBuilder = new StringBuilder(length);
        for(var i = 0; i < length; i++)
            tBuilder.Append(tRandom.Next(10).ToString());
        return tBuilder.ToString();
    }
    /// <summary>
    /// Generate a secure random digit code (uses RNGCryptoServiceProvider class)
    /// </summary>
    /// <param name="length"></param>
    /// <returns></returns>
    public static string GenerateRandomDigitCodeSecure(int length)
    {
        var tSecureRandom = new SecureRandomNumberGenerator();
        var tBuilder = new StringBuilder(length);
        for(var i = 0; i < length; i++)
            tBuilder.Append(tSecureRandom.Next(10).ToString());

        return tBuilder.ToString();
    }
    /// <summary>
    /// Generate a random integer
    /// </summary>
    /// <param name="min">Minimum number</param>
    /// <param name="max">Maximum number</param>
    /// <param name="secure">Whether it must be secure or not.</param>
    /// <returns>A random integer number (can be secure)</returns>
    public static int GenerateRandomInteger(int min, int max, bool secure = false)
    {
        if(secure)
            return GenerateRandomIntegerSecure(min, max);

        var tRandom = new Random();
        return tRandom.Next(min, max);
    }
    /// <summary>
    /// Generate a secure random integer
    /// </summary>
    /// <param name="min">Minimum number</param>
    /// <param name="max">Maximum number</param>
    /// <returns>A secure random integer number</returns>
    public static int GenerateRandomIntegerSecure(int min, int max)
    {
        using var tSecureRandom = new SecureRandomNumberGenerator();
        return tSecureRandom.Next(min, max);
    }
    /// <summary>
    /// Generate a random code using the specified palette
    /// </summary>
    /// <param name="length"></param>
    /// <returns></returns>
    private static string GenerateRandomCodeFromPalette(int length)
    {
        var tRandom = new Random();
        var tBuilder = new StringBuilder();
        for(int i = 0; i < length; i++)
        {
            int tIndex = tRandom.Next(CodePalette.Length);
            tBuilder.Append(CodePalette[tIndex]);
        }
        return tBuilder.ToString();
    }
    /// <summary>
    /// Generate a verification code
    /// </summary>
    /// <returns></returns>
    public static string GenerateVerificationCode()
    {
        return GenerateRandomCodeFromPalette(8);
    }
    /// <summary>
    /// Generate a password reset code
    /// </summary>
    /// <returns></returns>
    public static string GeneratePasswordResetCode()
    {
        return GenerateRandomCodeFromPalette(8);
    }
    /// <summary>
    /// Converts a value to a destination type.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <typeparam name="T">The type to convert the value to.</typeparam>
    /// <returns>The converted value.</returns>
    public static T To<T>(object value)
    {
        return (T)To(value, typeof(T));
    }
    /// <summary>
    /// Converts a value to a destination type.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <param name="destinationType">The type to convert the value to.</param>
    /// <returns>The converted value.</returns>
    public static object To(object value, Type destinationType)
    {
        return To(value, destinationType, CultureInfo.InvariantCulture);
    }
    /// <summary>
    /// Converts a value to a destination type.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <param name="destinationType">The type to convert the value to.</param>
    /// <param name="culture">Culture</param>
    /// <returns>The converted value.</returns>
    public static object To(object value, Type destinationType, CultureInfo culture)
    {
        if(value == null)
            return null;

        // If the value is already of the destination type, return it
        if(destinationType.IsInstanceOfType(value))
            return value;

        // Destination type converter
        var tDestinationConverter = TypeDescriptor.GetConverter(destinationType);
        // Try to convert using the destination type converter
        if(tDestinationConverter.CanConvertFrom(value.GetType()))
            return tDestinationConverter.ConvertFrom(null, culture, value);

        // Source type converter
        var tSourceConverter = TypeDescriptor.GetConverter(value.GetType());
        // Try to convert using the source type converter
        if(tSourceConverter.CanConvertTo(destinationType))
            return tSourceConverter.ConvertTo(value, destinationType);

        if(destinationType.IsEnum && value is int)
            return Enum.ToObject(destinationType, (int)value);

        if(destinationType.IsInstanceOfType(value))
            return Convert.ChangeType(value, destinationType);

        return value;
    }
    /// <summary>
    /// Convert enum for front-end
    /// </summary>
    /// <param name="str">Input string</param>
    /// <returns>Converted string</returns>
    public static string ConvertEnum(string value)
    {
        if(string.IsNullOrEmpty(value))
            return String.Empty;

        var tResult = String.Empty;
        foreach(var tChar in value)
        {
            if(tChar.ToString() != tChar.ToString().ToLowerInvariant())
                tResult += " " + tChar.ToString();
            else
            {
                tResult+=tChar.ToString();
            }
        }
        // Ensure that there are no spaces (e.g when the first letter is upper case)
        tResult = tResult.TrimStart();
        return tResult;
    }
    /// <summary>
    /// Get difference in years
    /// </summary>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    /// <returns></returns>
    public static int GetDifferenceInYears(DateTime startDate, DateTime endDate)
    {
        //Source: http://stackoverflow.com/questions/9/how-do-i-calculate-someones-age-in-c
        //This assumes you are looking for the western idea of age and not using East Asian reckoning.
        var tAge = endDate.Year - startDate.Year;
        if(startDate.Date > endDate.AddYears(-tAge))
            tAge--;

        return tAge;
    }
    /// <summary>
    /// Get DateTime to the specified year, month, and day using the conventions of the current thread culture
    /// </summary>
    /// <param name="year">The year</param>
    /// <param name="month">The month</param>
    /// <param name="day">The day</param>
    /// <returns>An instance of the Nullable<System.DateTime></returns>
    public static DateTime? ParseDate(int? year, int? month, int? day)
    {
        if(!year.HasValue || !month.HasValue || !day.HasValue)
            return null;

        DateTime? tDate = null;
        try
        {
            tDate = new DateTime(year.Value, month.Value, day.Value, CultureInfo.CurrentCulture.Calendar);
        }
        catch
        {
        }
        return tDate;
    }
    /// <summary>
    /// Compare two arrays
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="a1">Array 1</param>
    /// <param name="a2">Array 2</param>
    /// <returns>Result</returns>
    public static bool ArrayEquals<T>(T[] a1, T[] a2)
    {
        //also see Enumerable.SequenceEqual(a1, a2);
        //https://stackoverflow.com/questions/713341/comparing-arrays-in-c-sharp
        if(!ValidateArray(a1, a2))
            return false;

        var tComparer = EqualityComparer<T>.Default;
        // If any pair of elements are not equal, arrays are not equal
        //return !a1.Where((tItem, tIndex) => !tComparer.Equals(tItem, a2[tIndex])).Any();
        for(var i = 0; i < a1.Length; i++)
            if(!tComparer.Equals(a1[i], a2[i]))
                return false;
        return true;
    }
    /// <summary>
    /// Compare two arrays
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="a1"></param>
    /// <param name="a2"></param>
    /// <param name="useLing">Optional parameter on whether to use Linq or not (for loop)</param>
    /// <returns></returns>
    public static bool ArrayEquals<T>(T[] a1, T[] a2, bool useLing = true)
    {
        //also see Enumerable.SequenceEqual(a1, a2);
        //https://stackoverflow.com/questions/713341/comparing-arrays-in-c-sharp
        if(!ValidateArray(a1, a2))
            return false;

        if(!useLing)
            // Use for loop
            return ArrayEquals(a1, a2);

        // If any pair of elements are not equal, arrays are not equal
        var tComparer = EqualityComparer<T>.Default;
        return !a1.Where((tItem, tIndex) => !tComparer.Equals(tItem, a2[tIndex])).Any();
    }
    /// <summary>
    /// Validates the arrays making sure they are not null and have the same length before comparing them
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="a1"></param>
    /// <param name="a2"></param>
    /// <returns></returns>
    private static bool ValidateArray<T>(T[] a1, T[] a2)
    {
        //also see Enumerable.SequenceEqual(a1, a2);
        //https://stackoverflow.com/questions/713341/comparing-arrays-in-c-sharp
        if(ReferenceEquals(a1, a2))
            return true;

        // If both are null, they are equal
        if(a1 == null && a2 == null)
            return true;
        // If one is null, they are not equal
        if(a1 == null || a2 == null)
            return false;
        // If lengths are different, they are not equal
        if(a1.Length != a2.Length)
            return false;

        return true;
    }
    /// <summary>
    /// Using Tuple.CombineHashCodes
    /// </summary>
    public static int CombineHashCodes(int h1, int h2)
    {
        return (h1 << 5) + h1 ^ h2;
    }
    /// <summary>
    /// Gets the attributes of the assembly
    /// </summary>
    /// <param name="assembly"></param>
    /// <returns></returns>
    public static (
    string Product,
    string Title,
    string Description,
    string InformationalVersion,
    Version AssemblyVersion,
    string FileVersion,
    string Company,
    string Copyright) GetAttributes(this Assembly assembly)
    {
        string Product = null;
        string Title = null;
        string Description = null;
        string InformationalVersion = null;
        string FileVersion = null;
        string Company = null;
        string Copyright = null;

        var tAttributeList = assembly.GetCustomAttributes();
        foreach(Attribute tAttribute in tAttributeList)
        {
            switch(tAttribute)
            {
                case AssemblyProductAttribute tCustomAttribute:
                    Product = tCustomAttribute.Product;
                    break;
                case AssemblyTitleAttribute tCustomAttribute:
                    Title = tCustomAttribute.Title;
                    break;
                case AssemblyDescriptionAttribute tCustomAttribute:
                    Description = tCustomAttribute.Description;
                    break;
                case AssemblyInformationalVersionAttribute tCustomAttribute:
                    InformationalVersion = tCustomAttribute.InformationalVersion;
                    break;
                case AssemblyFileVersionAttribute tCustomAttribute:
                    FileVersion = tCustomAttribute.Version;
                    break;
                case AssemblyCompanyAttribute tCustomAttribute:
                    Company = tCustomAttribute.Company;
                    break;
                case AssemblyCopyrightAttribute tCustomAttribute:
                    Copyright = tCustomAttribute.Copyright;
                    break;
                case var x when x.IsDefaultAttribute():
                    break;
            }
        }

        Version AssemblyVersion = assembly.GetName().Version;

        return (Product, Title, Description, InformationalVersion, AssemblyVersion, FileVersion, Company, Copyright);
    }

    #region Text Operations

    public static string Prefix(string prefix, string? value)
    {
        if(!String.IsNullOrEmpty(value))
            return $"{prefix}{value}";
        return String.Empty;
    }
    public static string Suffix(string? value, string suffix)
    {
        if(!String.IsNullOrEmpty(value))
            return $"{value}{suffix}";
        return String.Empty;
    }
    public static string Wrap(string prefix, string? value, string suffix)
    {
        if(!String.IsNullOrEmpty(value))
            return $"{prefix}{value}{suffix}";
        return String.Empty;
    }
    public static string Concat(params string?[] values)
    {
        return Join(String.Empty, (IEnumerable<string?>)values);
    }
    public static string Concat(IEnumerable<string?> values)
    {
        return Join(String.Empty, values);
    }
    public static string Join(string delimiter, params string?[]? values)
    {
        return Join(delimiter, (IEnumerable<string?>?)values);
    }
    public static string Join(string delimiter, IEnumerable<string?>? values)
    {
        if(values is null)
            return String.Empty;

        var tResult = new StringBuilder();
        foreach(string? tValue in values)
            if(!String.IsNullOrEmpty(tValue))
            {
                if(tValue == delimiter)
                    tResult.Append(tValue);
                else if(tResult.Length == 0)
                    tResult.Append(tValue);
                else
                    tResult.Append(delimiter + tValue);
            }
        return tResult.ToString();
    }
    public static string Join2(string delimiter, string lastDelimiter, params string?[]? values)
    {
        return Join2(delimiter, lastDelimiter, (IEnumerable<string?>?)values);
    }
    public static string Join2(string delimiter, string lastDelimiter, IEnumerable<string?>? values)
    {
        if(values is null)
            return String.Empty;

        var tValueList = new List<string>();
        foreach(string? tValue in values)
            if(tValue is not null && !String.IsNullOrEmpty(tValue))
                tValueList.Add(tValue);

        int tFirstIndex = 0;
        int tLastIndex = tValueList.Count - 1;
        if(tLastIndex < 0)
            return String.Empty;
        if(tLastIndex == tFirstIndex)
            return tValueList[tFirstIndex];
        var tResult = new StringBuilder();
        for(int i = 0; i < tValueList.Count; i++)
            tResult.AppendFormat("{0}{1}", i == tLastIndex ? lastDelimiter : i > tFirstIndex ? delimiter : null, tValueList[i]);
        return tResult.ToString();
    }
    public static string WrapJoin(string delimiter, string prefix, string suffix, params string?[]? values)
    {
        return WrapJoin(delimiter, prefix, suffix, (IEnumerable<string?>?)values);
    }
    public static string WrapJoin(string delimiter, string prefix, string suffix, IEnumerable<string?>? values)
    {
        if(values is null)
            return String.Empty;

        var tResult = new StringBuilder();
        foreach(string? tValue in values)
            if(!String.IsNullOrEmpty(tValue))
            {
                if(tValue == delimiter)
                    tResult.Append(tValue);
                else if(tResult.Length == 0)
                    tResult.AppendFormat("{0}{1}{2}", prefix, tValue, suffix);
                else
                    tResult.AppendFormat("{0}{1}{2}{3}", delimiter, prefix, tValue, suffix);
            }
        return tResult.ToString();
    }
    public static string WrapJoin2(string delimiter, string lastDelimiter, string prefix, string suffix, params string?[]? values)
    {
        return WrapJoin2(delimiter, lastDelimiter, prefix, suffix, (IEnumerable<string?>?)values);
    }
    public static string WrapJoin2(string delimiter, string lastDelimiter, string prefix, string suffix, IEnumerable<string?>? values)
    {
        if(values is null)
            return String.Empty;

        var tValueList = new List<string>();
        foreach(string? tValue in values)
            if(tValue is not null && !String.IsNullOrEmpty(tValue))
                tValueList.Add(tValue);

        int tFirstIndex = 0;
        int tLastIndex = tValueList.Count - 1;
        if(tLastIndex < 0)
            return String.Empty;
        if(tLastIndex == tFirstIndex)
            return $"{prefix}{tValueList[tFirstIndex]}{suffix}";
        var tResult = new StringBuilder();
        for(int i = 0; i < tValueList.Count; i++)
            tResult.AppendFormat("{0}{1}{2}{3}", i == tLastIndex ? lastDelimiter : i > tFirstIndex ? delimiter : null, prefix, tValueList[i], suffix);
        return tResult.ToString();
    }
    public static string WrapSplit(char splitter, string prefix, string value, string suffix)
    {
        return !String.IsNullOrEmpty(value) ? WrapJoin(".", prefix, suffix, value.Split(splitter)) : String.Empty;
    }

    public static string Qty(int count, string singular, string plural)
    {
        return (Math.Abs(count) > 1) ? plural : singular;
    }

    public static bool Contains(this string text, string fragment, StringComparison comparisonType)
    {
        return text.IndexOf(fragment, 0, text.Length, comparisonType) >= 0;
    }
    /// <summary>
    /// Trims the blanks spaces from text.
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    [return: NotNullIfNotNull(nameof(text))]
    public static string? TrimBlanks(this string? text)
    {
        if(text is null)
            return null;
        return text.Trim().TrimStart('\t', '\r', '\n').TrimEnd('\t', '\r', '\n').Trim();
    }

    [return: NotNullIfNotNull(nameof(text))]
    public static string? TrimLength(this string? text, int maxLength)
    {
        if(text is null)
            return null;
        if(text.Length > maxLength)
            return text.Substring(0, maxLength);
        return text;
    }

    [return: NotNullIfNotNull(nameof(text))]
    public static string? TrimWithEllipsis(this string? text, int maxLength)
    {
        if(text is null)
            return null;
        if(maxLength < 5)
            throw new ArgumentException("MaxLength should be at least 5 to trim with ellipsis!", nameof(maxLength));
        if(text.Length > maxLength)
            return text.Substring(0, maxLength - 4) + " ...";
        return text;
    }

    public static string Repeat(string value, int count)
    {
        var tBuilder = new StringBuilder();
        string tValue = String.Empty + value;
        for(int i = 0; i < count; i++)
            tBuilder.Append(tValue);
        return tBuilder.ToString();
    }
    public static string TabIndent(this string multilineText, int count)
    {
        return Regex.Replace(multilineText, "^", new string('\t', count), RegexOptions.Multiline);
    }
    public static string RemoveIndent(this string multilineText)
    {
        string[] tSourceLines = Regex.Split(multilineText, "\r?\n").Select(s => s.TrimEnd()).SkipWhile(s => s.Length == 0).ToArray();
        if(tSourceLines.Length == 0)
            return String.Empty;

        int tMaxWhiteSpace = tSourceLines[0].TakeWhile(Char.IsWhiteSpace).Count();
        var tLineList = new List<string>(tSourceLines.Length);
        for(int i = 0; i < tSourceLines.Length; i++)
        {
            string tLine = new(tSourceLines[i].SkipWhile((c, n) => Char.IsWhiteSpace(c) && n < tMaxWhiteSpace).ToArray());
            tLineList.Add(tLine);
        }

        return Join(CR, tLineList);
    }
    public static string Spaced(this string name, params string[]? trimFragments)
    {
        string tActionText = name.Replace('_', ' ');
        if(trimFragments is not null)
        {
            bool tFoundMatch;
            do
            {
                tFoundMatch = false;
                for(int i = 0; i < trimFragments.Length; i++)
                {
                    string tFragment = trimFragments[i];
                    if(tActionText.StartsWith(tFragment, StringComparison.InvariantCultureIgnoreCase))
                    {
                        tActionText = tActionText[tFragment.Length..];
                        tFoundMatch = true;
                    }
                    if(tActionText.EndsWith(tFragment, StringComparison.InvariantCultureIgnoreCase))
                    {
                        tActionText = tActionText.Substring(0, tActionText.Length - tFragment.Length);
                        tFoundMatch = true;
                    }
                }
            } while(tFoundMatch);
        }
        tActionText = Regex.Replace(tActionText, "(Internal|Core)$", " [$1]", RegexOptions.Compiled);
        tActionText = Regex.Replace(tActionText, "([a-z0-9])([A-Z])", "$1 $2", RegexOptions.Compiled);
        tActionText = Regex.Replace(tActionText, "([A-Z0-9])([A-Z][a-z])", "$1 $2", RegexOptions.Compiled);
        return tActionText;
    }
    public static string FormatNumberPerPrecision(CultureInfo culture, decimal value)
    {
        int tDecimals = (Math.Truncate(value) != value) ? value.ToString(CultureInfo.InvariantCulture).Split('.')[1].TrimEnd('0').Length : 0;
        if(tDecimals > 4) tDecimals = 4;
        string tResult;
        if(tDecimals > culture.NumberFormat.CurrencyDecimalDigits)
            tResult = String.Format(culture, '{' + "0:n" + tDecimals + '}', value);
        else
            tResult = String.Format(culture, "{0:n}", value);
        return tResult;
    }
    public static string FormatCurrencyPerPrecision(CultureInfo culture, decimal value)
    {
        int tDecimals = (Math.Truncate(value) != value) ? value.ToString(CultureInfo.InvariantCulture).Split('.')[1].TrimEnd('0').Length : 0;
        if(tDecimals > 4) tDecimals = 4;
        string tResult;
        if(tDecimals > culture.NumberFormat.CurrencyDecimalDigits)
            tResult = String.Format(culture, '{' + "0:c" + tDecimals + '}', value);
        else
            tResult = String.Format(culture, "{0:c}", value);
        return tResult;
    }
    /// <summary>
    /// Convert Byte Array to Hex String
    /// </summary>
    /// <param name="data">Source Data Bytes</param>
    /// <param name="upperCase">Require Upper-Case</param>
    /// <param name="prefixText">Optional Prefix Text (Ex: "0x")</param>
    /// <returns>Hex String</returns>
    public static string ToHexString(this byte[] data, bool upperCase, string? prefixText = null)
    {
        if(data is null)
            throw new ArgumentNullException(nameof(data), "Byte Array is Required!");
        string tFormat = upperCase ? "X" : "x";
        var tBuilder = new StringBuilder(data.Length * 2);
        if(prefixText is not null) _ = tBuilder.Append(prefixText);
        for(int i = 0; i < data.Length; i++)
            tBuilder.Append(data[i].ToString(tFormat).PadLeft(2, '0'));
        return tBuilder.ToString();
    }
    /// <summary>
    /// Convert Hex String to Byte Array
    /// </summary>
    /// <param name="data">Source Hex String</param>
    /// <param name="prefixText">Optional Prefix Text to be Excluded (Ex: "0x")</param>
    /// <returns>Byte Array</returns>
    public static byte[] FromHexString(this string data, string? prefixText = null)
    {
        try
        {
            if(data is null)
                throw new ArgumentNullException(nameof(data), "Hex String is Required!");
            if(data.Length == 0)
                return Array.Empty<byte>();
            if(!HexStringRegEx.Match(data).Success)
                throw new ArgumentException("Invalid Hex String!", nameof(data));
            string tData = data.ToUpper();
            if(prefixText is not null)
            {
                if(!tData.StartsWith(prefixText))
                    throw new ArgumentNullException(nameof(data), $"Prefix '{prefixText}' Not Found!");
                tData = data[prefixText.Length..];
            }
            if((tData.Length % 2) == 1)
                tData = "0" + data;
            var tList = new List<byte>(tData.Length / 2);
            for(int i = 0; i < tData.Length; i += 2)
                tList.Add(Byte.Parse(tData.Substring(i, 2), NumberStyles.HexNumber));
            return tList.ToArray();
        }
        catch(Exception ex)
        {
            throw new Exception("Hex Decoding Failed!", ex);
        }
    }

    public static string RemoveAllSpaces(string text)
    {
        return Regex.Replace(text, @" +", String.Empty, RegexOptions.Compiled);
    }
    public static string RemoveAllDuplicateSpaces(string text)
    {
        return Regex.Replace(text, @" +", " ", RegexOptions.Compiled);
    }
    public static string Compress2Code(string name)
    {
        var tBuilder = new StringBuilder();
        foreach(char c in name)
        {
            if(c == '_')
                tBuilder.Append(c);
            else if(c is >= 'a' and <= 'z')
                tBuilder.Append(c);
            else if(c is >= 'A' and <= 'Z')
                tBuilder.Append(c);
            else if(c is >= '0' and <= '9' && (tBuilder.Length > 0))
                tBuilder.Append(c);
        }
        return tBuilder.ToString();
    }
    public static string AlphaNumericDigest(string name)
    {
        var tBuilder = new StringBuilder();
        string tName = name.ToLowerInvariant();
        foreach(char c in tName)
        {
            if(c is >= '0' and <= '9')
                tBuilder.Append(c);
            else if(c is >= 'a' and <= 'z')
                tBuilder.Append(c);
        }
        return tBuilder.ToString();
    }
    public static bool MatchAlphaNumericDigest(string left, string right)
    {
        // Case is Already Ignored, as AlphaNumericDigest Returns Lower Case
        return String.Compare(AlphaNumericDigest(left), AlphaNumericDigest(right), StringComparison.InvariantCulture) == 0;
    }
    #endregion

    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets the default file provider
    /// </summary>
    public static IAxiosFileProvider DefaultFileProvider { get; set; }

    [GeneratedRegex(EMAIL_EXPRESSION, RegexOptions.IgnoreCase, "en-ZA")]
    private static partial Regex GenerateRegex();
    #endregion
}
