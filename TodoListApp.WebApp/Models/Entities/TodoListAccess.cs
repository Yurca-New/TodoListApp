namespace TodoListApp.WebApp.Models.Entities;

public class TodoListAccess
{
    public int TodoListId { get; set; }

    public TodoList TodoList { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;
}