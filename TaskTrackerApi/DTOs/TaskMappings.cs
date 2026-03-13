using TaskTrackerApi.Models;

namespace TaskTrackerApi.DTOs;

public static class TaskMappings
{
    public static TaskResponseDto ToDto(this BaseTask task) => task switch
    {
        BugReportTask bug => new TaskResponseDto(
            bug.Id,
            bug.Title,
            bug.CreatedAt,
            bug.IsCompleted,
            nameof(BugReportTask),
            bug.SeverityLevel,
            null),
        FeatureRequestTask feature => new TaskResponseDto(
            feature.Id,
            feature.Title,
            feature.CreatedAt,
            feature.IsCompleted,
            nameof(FeatureRequestTask),
            null,
            feature.EstimatedHours),
        _ => throw new ArgumentOutOfRangeException(nameof(task), $"Unsupported task type: {task.GetType().Name}")
    };
}