namespace TodoListApp.WebApp.Models.Entities;

/// <summary>Represents a label that can be assigned to tasks.</summary>
public class Tag
{
    /// <summary>Gets or sets the record identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the tag name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets the associations between tasks and tags.</summary>
    public ICollection<TodoTaskTag> TodoTaskTags { get; }
        = new List<TodoTaskTag>();
}
