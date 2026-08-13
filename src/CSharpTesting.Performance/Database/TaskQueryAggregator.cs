using CSharpTesting.Domain.Entities;

namespace CSharpTesting.Performance.Database;

/// <summary>
/// Query aggregation after a single prefetch — never calls a repository inside the loop.
/// </summary>
public static class TaskQueryAggregator
{
    public static IReadOnlyDictionary<string, int> PointsByStatus(IReadOnlyList<TaskItem> loaded)
    {
        var totals = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var task in loaded)
        {
            if (!totals.ContainsKey(task.Status))
            {
                totals[task.Status] = 0;
            }

            totals[task.Status] += task.StoryPoints;
        }

        return totals;
    }
}
