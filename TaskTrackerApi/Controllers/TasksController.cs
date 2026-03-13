using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.DTOs;
using TaskTrackerApi.Models;
using TaskTrackerApi.Repositories;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController(ITaskRepository taskRepository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyCollection<TaskResponseDto>> GetAllTasks()
    {
        var tasks = taskRepository.GetAll()
            .Select(task => task.ToDto())
            .ToArray();

        return Ok(tasks);
    }

    [HttpPost("bug")]
    public ActionResult<TaskResponseDto> CreateBugReportTask(CreateBugReportTaskRequest request)
    {
        var task = taskRepository.Add(new BugReportTask(request.Title, request.SeverityLevel));

        return Created($"/api/tasks/{task.Id}", task.ToDto());
    }

    [HttpPut("{id:guid}/complete")]
    public ActionResult<TaskResponseDto> CompleteTask(Guid id)
    {
        var task = taskRepository.GetById(id);

        if (task is null)
        {
            return NotFound();
        }

        task.CompleteTask();

        return Ok(task.ToDto());
    }
}