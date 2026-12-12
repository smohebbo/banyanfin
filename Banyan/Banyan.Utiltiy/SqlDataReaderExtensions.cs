using System.Data.Common;

namespace Banyan.Utiltiy;

public static class SqlDataReaderExtensions
{
    public static T ReadRequired<T>(
        this DbDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
    {
        if (!ordinals.TryGetValue(columnName, out var ordinal) || reader.IsDBNull(ordinal))
        {
            throw new InvalidOperationException($"The SQL result is missing required column '{columnName}'.");
        }

        return reader.GetFieldValue<T>(ordinal);
    }

    public static T? ReadNullable<T>(
        this DbDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
        where T : struct
    {
        return ordinals.TryGetValue(columnName, out var ordinal) && !reader.IsDBNull(ordinal)
            ? reader.GetFieldValue<T>(ordinal)
            : null;
    }

    public static string? ReadNullableString(
        this DbDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
    {
        return ordinals.TryGetValue(columnName, out var ordinal) && !reader.IsDBNull(ordinal)
            ? reader.GetString(ordinal)
            : null;
    }

    public static DateOnly? ReadNullableDate(
        this DbDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
    {
        return ordinals.TryGetValue(columnName, out var ordinal) && !reader.IsDBNull(ordinal)
            ? DateOnly.FromDateTime(reader.GetDateTime(ordinal))
            : null;
    }
}
