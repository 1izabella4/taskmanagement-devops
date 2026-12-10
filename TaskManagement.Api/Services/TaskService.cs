using System.Collections.Concurrent;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services;

public class TaskService : ITaskService
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

    public IReadOnlyCollection<TaskItem> GetAll()
    {
        return _tasks.Values.ToList();
    }

    public TaskItem? GetById(Guid id)
    {
        return _tasks.TryGetValue(id, out var task)
            ? task
            : null;
    }

    public TaskItem Create(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _tasks[task.Id] = task;

        return task;
    }

    public bool Complete(Guid id)
    {
        if (!_tasks.TryGetValue(id, out var task))
        {
            return false;
        }

        task.IsCompleted = true;

        return true;
    }

    public bool Delete(Guid id)
    {
        return _tasks.TryRemove(id, out _);
    }

    public TaskStatisticsDto GetStatistics()
    {
        var tasks = _tasks.Values.ToList();

        return new TaskStatisticsDto
        {
            TotalTasks = tasks.Count,
            CompletedTasks = tasks.Count(t => t.IsCompleted),
            PendingTasks = tasks.Count(t => !t.IsCompleted)
        };
    }
}