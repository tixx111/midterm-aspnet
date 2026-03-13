namespace TaskTrackerApi.Models;

public abstract class BaseTask
{
    protected BaseTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title is required.", nameof(title));
        }

        Id = Guid.NewGuid();
        Title = title.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public delegate void TaskCompletedHandler(BaseTask task);

    public event TaskCompletedHandler? OnTaskCompleted;

    public Guid Id { get; }

    public string Title { get; private init; }

    public DateTime CreatedAt { get; }

    public bool IsCompleted { get; private set; }

    public void CompleteTask()
    {
        if (IsCompleted)
        {
            return;
        }

        IsCompleted = true;
        OnTaskCompleted?.Invoke(this);
    }
}