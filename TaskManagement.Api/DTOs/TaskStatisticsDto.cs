namespace TaskManagement.Api.DTOs;

public class TaskStatisticsDto
{
    public int TotalTasks { get; set; }

    public int CompletedTasks { get; set; }

    public int PendingTasks { get; set; }
}