using TaskTrackerApi.Models;

namespace TaskTrackerApi.DTOs;

public sealed record TaskFilterResult(
    IReadOnlyList<BugReportTask> HighPriorityIncompleteBugReports,
    int TotalEstimatedHoursForIncompleteFeatureRequests);