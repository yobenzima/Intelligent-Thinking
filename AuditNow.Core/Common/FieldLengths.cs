using System;
using System.Collections.Generic;
using System.Text;

namespace AuditNow.Core.Common;

/// <summary>
/// Defines acceptable field lengths for various types of text fields in the application.
/// For example, ShortText can be used for names and titles, MediumText for descriptions, and LongText for larger content like SQL queries or comments.
///  - LongText is set to 8000 characters, which is a common maximum length for text fields in databases like SQL Server e.g varchar (max). 
///    This allows for storing large amounts of text without hitting typical database limits.
/// </summary>
public static class FieldLengths
{
    public const int ShortText = 250;
    public const int MediumText = 2000;
    public const int LongText = 8000;
}
