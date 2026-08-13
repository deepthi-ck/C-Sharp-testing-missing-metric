namespace CSharpTesting.Performance.Algorithms;

public static class SearchSupport
{
    public static IReadOnlyList<string> FilterAndSort(IEnumerable<string> titles, string query)
    {
        var needle = query ?? string.Empty;
        var matches = new List<string>();
        foreach (var title in titles)
        {
            if (title.Contains(needle, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(title);
            }
        }

        matches.Sort(StringComparer.Ordinal);
        return matches;
    }

    public static int BinarySearch(IReadOnlyList<string> sorted, string target)
    {
        var index = 0;
        var end = sorted.Count - 1;
        while (index <= end)
        {
            var mid = (index + end) / 2;
            var cmp = string.CompareOrdinal(sorted[mid], target);
            if (cmp == 0)
            {
                return mid;
            }

            if (cmp < 0)
            {
                index = mid + 1;
            }
            else
            {
                end = mid - 1;
            }
        }

        return -1;
    }
}
