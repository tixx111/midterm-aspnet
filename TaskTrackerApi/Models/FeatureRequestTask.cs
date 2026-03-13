namespace TaskTrackerApi.Models;

public sealed class FeatureRequestTask(string title, int estimatedHours) : BaseTask(title)
{
    public int EstimatedHours { get; private init; } = estimatedHours > 0
        ? estimatedHours
        : throw new ArgumentOutOfRangeException(nameof(estimatedHours), "Estimated hours must be greater than zero.");
}