using TaskTrackerApi.Models;

namespace TaskTrackerApi.Repositories;

public interface ITaskRepository
{
    IReadOnlyCollection<BaseTask> GetAll();

    BaseTask? GetById(Guid id);

    T Add<T>(T task) where T : BaseTask;
}