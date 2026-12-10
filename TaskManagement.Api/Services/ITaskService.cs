using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services;

public interface ITaskService
{
    IReadOnlyCollection<TaskItem> GetAll();

    TaskItem? GetById(Guid id);

    TaskItem Create(CreateTaskDto dto);

    bool Complete(Guid id);

    bool Delete(Guid id);

    TaskStatisticsDto GetStatistics();
}