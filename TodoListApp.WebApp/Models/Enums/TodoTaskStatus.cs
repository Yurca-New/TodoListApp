namespace TodoListApp.WebApp.Models.Enums;

/// <summary>Defines the possible statuses of a task.</summary>
public enum TodoTaskStatus
{
    /// <summary>Work on the task has yet to begin.</summary>
    NotStarted = 0,

    /// <summary>Work on the task is underway.</summary>
    InProgress = 1,

    /// <summary>Work on the task is complete.</summary>
    Completed = 2,
}
