using TodoListApp.WebApp.Models.Enums;

namespace TodoListApp.WebApp.Models.Entities;

/// <summary>Grants a user access to a specific to-do list.</summary>
public class TodoListAccess
{
    /// <summary>Gets or sets the associated list identifier.</summary>
    public int TodoListId { get; set; }

    /// <summary>Gets or sets the associated list.</summary>
    public TodoList TodoList { get; set; } = null!;

    /// <summary>Gets or sets the identifier of the user receiving access.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Gets or sets the user receiving access.</summary>
    public ApplicationUser User { get; set; } = null!;

    /// <summary>Gets or sets the level of access granted.</summary>
    public TodoListAccessType AccessType { get; set; }
        = TodoListAccessType.Viewer;
}
