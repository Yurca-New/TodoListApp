namespace TodoListApp.WebApp.Models.Entities;

/// <summary>Represents a user comment on a task.</summary>
public class Comment
{
    /// <summary>Gets or sets the record identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the comment text.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Gets or sets the UTC creation time.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Gets or sets the associated task identifier.</summary>
    public int TodoTaskId { get; set; }

    /// <summary>Gets or sets the associated task.</summary>
    public TodoTask TodoTask { get; set; } = null!;

    /// <summary>Gets or sets the comment author's identifier.</summary>
    public string AuthorId { get; set; } = string.Empty;

    /// <summary>Gets or sets the user who wrote the comment.</summary>
    public ApplicationUser Author { get; set; } = null!;
}
