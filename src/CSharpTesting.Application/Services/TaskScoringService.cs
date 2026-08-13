using CSharpTesting.Domain.Entities;

namespace CSharpTesting.Application.Services;

/// <summary>
/// Linear O(n) scoring. One loop, cyclomatic complexity well under 15 (lizard gate).
/// </summary>
public sealed class TaskScoringService
{
    public int BacklogRisk(IReadOnlyList<TaskItem> tasks)
    {
        if (tasks.Count == 0)
        {
            return 0;
        }

        var openPoints = 0;
        var blocked = 0;
        var highPriority = 0;
        foreach (var task in tasks)
        {
            if (task.Status is "OPEN" or "IN_PROGRESS")
            {
                openPoints += task.StoryPoints;
            }

            if (task.Status == "BLOCKED")
            {
                blocked += 1;
            }

            if (task.Priority <= 2)
            {
                highPriority += 1;
            }
        }

        var risk = openPoints + blocked * 5 + highPriority * 2;
        if (risk > 100)
        {
            return 100;
        }

        return Math.Max(risk, 0);
    }

    public string SlaBand(int risk, bool criticalProject, bool executiveSponsor)
    {
        if (risk >= 80 && criticalProject)
        {
            return "P1";
        }

        if (risk >= 50 || executiveSponsor)
        {
            return "P2";
        }

        if (risk >= 20)
        {
            return "P3";
        }

        return "P4";
    }
}
