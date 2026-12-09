using TodoListApp.WebApp.Models.Enums;

namespace TodoListApp.WebApp.Models.Entities;

/// <summary>Represents a task belonging to a to-do list.</summary>
public class TodoTask
{
    /// <summary>Gets or sets the record identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the UTC creation time.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Gets or sets the task deadline.</summary>
    public DateTime DueDate { get; set; }

    /// <summary>Gets or sets the current task status.</summary>
    public TodoTaskStatus Status { get; set; }
        = TodoTaskStatus.NotStarted;

    /// <summary>Gets or sets the associated list identifier.</summary>
    public int TodoListId { get; set; }

    /// <summary>Gets or sets the associated list.</summary>
    public TodoList TodoList { get; set; } = null!;

    /// <summary>Gets or sets the assigned user's identifier.</summary>
    public string AssigneeId { get; set; } = string.Empty;

    /// <summary>Gets or sets the user assigned to the task.</summary>
    public ApplicationUser Assignee { get; set; } = null!;

    /// <summary>Gets the associations between tasks and tags.</summary>
    public ICollection<TodoTaskTag> TodoTaskTags { get; } = new List<TodoTaskTag>();

    /// <summary>Gets the related comments.</summary>
    public ICollection<Comment> Comments { get; } = new List<Comment>();
}
