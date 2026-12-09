namespace TodoListApp.WebApp.Models.Entities;

public class TodoList
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; } = null!;

    public ICollection<TodoTask> Tasks { get; set; }
        = new List<TodoTask>();

    public ICollection<TodoListAccess> SharedAccess { get; set; }
        = new List<TodoListAccess>();
}