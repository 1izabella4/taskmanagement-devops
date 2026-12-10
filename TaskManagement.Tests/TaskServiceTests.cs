using TaskManagement.Api.DTOs;
using TaskManagement.Api.Services;
using Xunit;

namespace TaskManagement.Tests;

public class TaskServiceTests
{
    private const string TaskTitle = "Configure CI/CD pipeline";
    private const string TaskDescription = "Automate deployment";

    private readonly TaskService _service = new();

    private CreateTaskDto CreateSampleDto()
    {
        return new CreateTaskDto
        {
            Title = TaskTitle,
            Description = TaskDescription
        };
    }

    [Fact]
    public void Create_ShouldReturnNewTask()
    {
        // Arrange
        var dto = CreateSampleDto();

        // Act
        var task = _service.Create(dto);

        // Assert
        Assert.NotEqual(Guid.Empty, task.Id);
        Assert.Equal(TaskTitle, task.Title);
        Assert.Equal(TaskDescription, task.Description);
        Assert.False(task.IsCompleted);
    }

    [Fact]
    public void GetAll_ShouldReturnAllTasks()
    {
        // Arrange
        _service.Create(CreateSampleDto());
        _service.Create(CreateSampleDto());

        // Act
        var tasks = _service.GetAll();

        // Assert
        Assert.Equal(2, tasks.Count);
    }

    [Fact]
    public void GetById_ShouldReturnExistingTask()
    {
        // Arrange
        var createdTask = _service.Create(CreateSampleDto());

        // Act
        var task = _service.GetById(createdTask.Id);

        // Assert
        Assert.NotNull(task);
        Assert.Equal(createdTask.Id, task.Id);
    }

    [Fact]
    public void GetById_ShouldReturnNullForUnknownId()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var task = _service.GetById(unknownId);

        // Assert
        Assert.Null(task);
    }

    [Fact]
    public void Complete_ShouldMarkTaskAsCompleted()
    {
        // Arrange
        var task = _service.Create(CreateSampleDto());

        // Act
        var result = _service.Complete(task.Id);

        // Assert
        Assert.True(result);
        Assert.True(task.IsCompleted);
    }

    [Fact]
    public void Complete_ShouldReturnFalseForUnknownId()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var result = _service.Complete(unknownId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Delete_ShouldRemoveTask()
    {
        // Arrange
        var task = _service.Create(CreateSampleDto());

        // Act
        var result = _service.Delete(task.Id);

        // Assert
        Assert.True(result);
        Assert.Null(_service.GetById(task.Id));
    }

    [Fact]
    public void Delete_ShouldReturnFalseForUnknownId()
    {
        // Arrange
        var unknownId = Guid.NewGuid();

        // Act
        var result = _service.Delete(unknownId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetStatistics_ShouldReturnCorrectCounts()
    {
        // Arrange
        var firstTask = _service.Create(CreateSampleDto());

        _service.Create(CreateSampleDto());
        _service.Create(CreateSampleDto());
        _service.Complete(firstTask.Id);

        // Act
        var statistics = _service.GetStatistics();

        // Assert
        Assert.Equal(3, statistics.TotalTasks);
        Assert.Equal(1, statistics.CompletedTasks);
        Assert.Equal(2, statistics.PendingTasks);
    }

    [Fact]
    public void GetStatistics_ShouldReturnZeroForEmptyCollection()
    {
        // Act
        var statistics = _service.GetStatistics();

        // Assert
        Assert.Equal(0, statistics.TotalTasks);
        Assert.Equal(0, statistics.CompletedTasks);
        Assert.Equal(0, statistics.PendingTasks);
    }
}