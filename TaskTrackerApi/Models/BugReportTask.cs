namespace TaskTrackerApi.Models;

public sealed class BugReportTask(string title, SeverityLevel severityLevel) : BaseTask(title)
{
    public SeverityLevel SeverityLevel { get; private init; } = severityLevel;
}