using Microsoft.Data.SqlClient;

namespace AuditNow.Data.Extensions;

public static class DataReaderExtensions
{
    public static string? GetNullableString(this SqlDataReader reader, string columnName)
    {
        int ordinal = reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetString(ordinal);
    }

    public static DateTime? GetNullableDateTime(this SqlDataReader reader, string columnName)
    {
        int ordinal =
            reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetDateTime(ordinal);
    }

    public static int? GetNullableInt32(this SqlDataReader reader, string columnName)
    {
        int ordinal =
            reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetInt32(ordinal);
    }

    public static decimal? GetNullableDecimal(this SqlDataReader reader, string columnName)
    {
        int ordinal =
            reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetDecimal(ordinal);
    }

    public static bool? GetNullableBoolean(this SqlDataReader reader, string columnName)
    {
        int ordinal =
            reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetBoolean(ordinal);
    }
}