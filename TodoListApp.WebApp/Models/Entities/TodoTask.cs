using TodoListApp.WebApp.Models.Enums;

namespace TodoListApp.WebApp.Models.Entities;

public class TodoTask
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime DueDate { get; set; }

    public TodoTaskStatus Status { get; set; }
        = TodoTaskStatus.NotStarted;

    public int TodoListId { get; set; }

    public TodoList TodoList { get; set; } = null!;

    public string AssigneeId { get; set; } = string.Empty;

    public ApplicationUser Assignee { get; set; } = null!;

    public ICollection<TodoTaskTag> TodoTaskTags { get; set; } = new List<TodoTaskTag>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}