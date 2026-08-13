namespace CSharpTesting.Performance.Memory;

public static class BoundedProcessor
{
    public static IReadOnlyList<string> StreamRows(string payload, int maxRows)
    {
        var rows = new List<string>();
        using var reader = new StringReader(payload);
        string? line;
        while ((line = reader.ReadLine()) is not null && rows.Count < maxRows)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                rows.Add(line.Trim());
            }
        }

        return rows;
    }

    public static IReadOnlyList<TOut> BoundedMap<TIn, TOut>(IReadOnlyList<TIn> input, int max, Func<TIn, TOut> mapper)
    {
        var limit = Math.Min(input.Count, max);
        var output = new List<TOut>(limit);
        for (var i = 0; i < limit; i++)
        {
            output.Add(mapper(input[i]));
        }

        return output;
    }
}
