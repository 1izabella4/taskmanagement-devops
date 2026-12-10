using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route(TasksController.BaseRoute)]
public class TasksController : ControllerBase
{
    public const string BaseRoute = "api/tasks";

    private const string IdRoute = "{id:guid}";
    private const string CompleteRoute = IdRoute + "/complete";
    private const string StatisticsRoute = "statistics";

    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    [HttpGet(IdRoute)]
    public IActionResult GetById(Guid id)
    {
        var task = _taskService.GetById(id);

        return task is null
            ? NotFound()
            : Ok(task);
    }

    [HttpPost]
    public IActionResult Create(CreateTaskDto dto)
    {
        var task = _taskService.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = task.Id },
            task);
    }

    [HttpPut(CompleteRoute)]
    public IActionResult Complete(Guid id)
    {
        return _taskService.Complete(id)
            ? NoContent()
            : NotFound();
    }

    [HttpDelete(IdRoute)]
    public IActionResult Delete(Guid id)
    {
        return _taskService.Delete(id)
            ? NoContent()
            : NotFound();
    }

    [HttpGet(StatisticsRoute)]
    public IActionResult GetStatistics()
    {
        return Ok(_taskService.GetStatistics());
    }
}