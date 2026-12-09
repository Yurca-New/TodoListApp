namespace TodoListApp.WebApp.Models.Entities;

/// <summary>Links a task to one of its tags.</summary>
public class TodoTaskTag
{
    /// <summary>Gets or sets the associated task identifier.</summary>
    public int TodoTaskId { get; set; }

    /// <summary>Gets or sets the associated task.</summary>
    public TodoTask TodoTask { get; set; } = null!;

    /// <summary>Gets or sets the associated tag identifier.</summary>
    public int TagId { get; set; }

    /// <summary>Gets or sets the associated tag.</summary>
    public Tag Tag { get; set; } = null!;
}
