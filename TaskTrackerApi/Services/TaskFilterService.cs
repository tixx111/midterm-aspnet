using TaskTrackerApi.DTOs;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

public static class TaskFilterService
{
    public static TaskFilterResult AnalyzeTasks(IEnumerable<BaseTask> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);

        var highPriorityIncompleteBugReports = tasks
            .OfType<BugReportTask>()
            .Where(task => !task.IsCompleted && task.SeverityLevel is SeverityLevel.High or SeverityLevel.Critical)
            .OrderByDescending(task => task.CreatedAt)
            .ToArray();

        var totalEstimatedHoursForIncompleteFeatureRequests = tasks
            .OfType<FeatureRequestTask>()
            .Where(task => !task.IsCompleted)
            .Sum(task => task.EstimatedHours);

        return new TaskFilterResult(
            highPriorityIncompleteBugReports,
            totalEstimatedHoursForIncompleteFeatureRequests);
    }
}