namespace TodoListApp.WebApp.Models.Entities;

/// <summary>Represents a to-do list owned by an application user.</summary>
public class TodoList
{
    /// <summary>Gets or sets the record identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the list owner's identifier.</summary>
    public string OwnerId { get; set; } = string.Empty;

    /// <summary>Gets or sets the user who owns the list.</summary>
    public ApplicationUser Owner { get; set; } = null!;

    /// <summary>Gets the tasks in this list.</summary>
    public ICollection<TodoTask> Tasks { get; }
        = new List<TodoTask>();

    /// <summary>Gets the access grants for this list.</summary>
    public ICollection<TodoListAccess> SharedAccess { get; }
        = new List<TodoListAccess>();
}
