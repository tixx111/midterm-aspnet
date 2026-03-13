using System.Collections.Concurrent;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public sealed class InMemoryTaskRepository(ILogger<InMemoryTaskRepository> logger) : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, BaseTask> _tasks = new();

    public T Add<T>(T task) where T : BaseTask
    {
        SubscribeToTask(task);
        _tasks[task.Id] = task;
        return task;
    }

    public IReadOnlyCollection<BaseTask> GetAll() => _tasks.Values
        .OrderByDescending(task => task.CreatedAt)
        .ToArray();

    public BaseTask? GetById(Guid id) => _tasks.TryGetValue(id, out var task)
        ? task
        : null;

    private void SubscribeToTask(BaseTask task) => task.OnTaskCompleted += HandleTaskCompleted;

    private void HandleTaskCompleted(BaseTask task) => logger.LogInformation(
        "Task completed. Id: {TaskId}, Title: {Title}, Type: {TaskType}",
        task.Id,
        task.Title,
        task.GetType().Name);
}